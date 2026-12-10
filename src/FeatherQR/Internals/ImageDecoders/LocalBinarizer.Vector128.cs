#if NET8_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.ImageDecoders;

internal static partial class LocalBinarizer
{
    // Loaded at the count of pixels left: the lanes the last, overlapping step of a row is the first to reach
    private static ReadOnlySpan<byte> TailLanes128 =>
    [
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
    ];

    /// <summary>
    /// One block row's statistics, two blocks and sixteen pixels a step. A block a whole step does not reach is taken by a step that ends on it, and the last block, when it starts off its own column, by one that ends at the row's end.
    /// </summary>
    private static void MeasureBlocksVector128(ReadOnlySpan<byte> luminance, int width, int top, Span<int> packed)
    {
        // Five block columns at least, so sixteen pixels and two blocks on their own columns are there
        ref var origin = ref MemoryMarshal.GetReference(luminance.Slice(top * width, (BlockSize - 1) * width + width));
        var stride = (nuint)width;
        var aligned = width / BlockSize;
        var blockX = 0;
        for (; blockX + 2 <= aligned; blockX += 2)
            MeasureTwoBlocks(ref origin, (nuint)(blockX * BlockSize), stride, out packed[blockX], out packed[blockX + 1]);
        if (blockX != aligned)
            MeasureTwoBlocks(ref origin, (nuint)((aligned - 2) * BlockSize), stride, out _, out packed[aligned - 1]);
        if (aligned != packed.Length)
            MeasureTwoBlocks(ref origin, (nuint)(width - 2 * BlockSize), stride, out _, out packed[aligned]);
    }

    /// <summary>Two blocks side by side: lane-wise minimum, maximum and widened sums over the eight rows, then each half folded to one value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void MeasureTwoBlocks(ref byte origin, nuint offset, nuint stride, out int first, out int second)
    {
        var row = Vector128.LoadUnsafe(ref origin, offset);
        var min = row;
        var max = row;
        var sumLow = Vector128.WidenLower(row);
        var sumHigh = Vector128.WidenUpper(row);
        for (var y = 1; y < BlockSize; y++)
        {
            offset += stride;
            row = Vector128.LoadUnsafe(ref origin, offset);
            min = Vector128.Min(min, row);
            max = Vector128.Max(max, row);
            sumLow += Vector128.WidenLower(row);
            sumHigh += Vector128.WidenUpper(row);
        }
        // Each 8-byte half folded onto its lowest byte: the shifts stay inside a 64-bit lane
        var minFold = min.AsUInt64();
        var maxFold = max.AsUInt64();
        for (var shift = 32; shift >= 8; shift >>= 1)
        {
            minFold = Vector128.Min(minFold.AsByte(), Vector128.ShiftRightLogical(minFold, shift).AsByte()).AsUInt64();
            maxFold = Vector128.Max(maxFold.AsByte(), Vector128.ShiftRightLogical(maxFold, shift).AsByte()).AsUInt64();
        }
        first = Vector128.Sum(sumLow) | (int)(minFold.GetElement(0) & 0xFF) << MinShift | (int)(maxFold.GetElement(0) & 0xFF) << MaxShift;
        second = Vector128.Sum(sumHigh) | (int)(minFold.GetElement(1) & 0xFF) << MinShift | (int)(maxFold.GetElement(1) & 0xFF) << MaxShift;
    }

    /// <summary>
    /// <see cref="WriteRowsScalar"/> sixteen pixels a step. A row's last step ends at its last pixel, over the step before it, and counts only the pixels that one did not reach.
    /// </summary>
    private static void WriteRowsVector128(ReadOnlySpan<byte> luminance, Span<byte> binarized, int width, int top, int bottom, byte flip, byte globalThreshold, ReadOnlySpan<byte> thresholdRow, ref int light, ref bool differs)
    {
        // Five block columns at least, so a row holds a whole step
        ref var source = ref MemoryMarshal.GetReference(luminance.Slice(top * width, (bottom - top) * width));
        ref var target = ref MemoryMarshal.GetReference(binarized.Slice(top * width, (bottom - top) * width));
        ref var thresholds = ref MemoryMarshal.GetReference(thresholdRow.Slice(0, width));
        var flipLanes = Vector128.Create(flip);
        // luminance < g is min(luminance, g - 1) == luminance, with nothing dark at g = 0
        var globalMinus1 = Vector128.Create((byte)Math.Max(globalThreshold - 1, 0));
        var globalNone = globalThreshold == 0 ? Vector128<byte>.AllBitsSet : Vector128<byte>.Zero;
        var mismatch = Vector128<byte>.Zero;
        var darkCount = 0;
        var lastStep = width - Vector128<byte>.Count;
        var tail = width % Vector128<byte>.Count;
        var tailLanes = Vector128.LoadUnsafe(ref MemoryMarshal.GetReference(TailLanes128), (nuint)tail);

        nuint rowStart = 0;
        for (var y = top; y < bottom; y++, rowStart += (nuint)width)
        {
            var x = 0;
            while (x <= lastStep)
            {
                // Byte counters hold 255 steps before they are widened out
                var counts = Vector128<byte>.Zero;
                var stop = Math.Min(lastStep, x + 254 * Vector128<byte>.Count);
                for (; x <= stop; x += Vector128<byte>.Count)
                {
                    var pixels = Vector128.LoadUnsafe(ref source, rowStart + (nuint)x) ^ flipLanes;
                    // Dark is luminance <= threshold
                    var isDark = Vector128.Equals(Vector128.Min(pixels, Vector128.LoadUnsafe(ref thresholds, (nuint)x)), pixels);
                    Vector128.OnesComplement(isDark).StoreUnsafe(ref target, rowStart + (nuint)x);
                    counts -= isDark; // all bits set is -1
                    mismatch |= isDark ^ Vector128.AndNot(Vector128.Equals(Vector128.Min(pixels, globalMinus1), pixels), globalNone);
                }
                darkCount += Vector128.Sum(Vector128.WidenLower(counts)) + Vector128.Sum(Vector128.WidenUpper(counts));
            }

            if (tail != 0)
            {
                var pixels = Vector128.LoadUnsafe(ref source, rowStart + (nuint)lastStep) ^ flipLanes;
                var isDark = Vector128.Equals(Vector128.Min(pixels, Vector128.LoadUnsafe(ref thresholds, (nuint)lastStep)), pixels);
                Vector128.OnesComplement(isDark).StoreUnsafe(ref target, rowStart + (nuint)lastStep);
                var counts = Vector128<byte>.Zero - (isDark & tailLanes);
                mismatch |= isDark ^ Vector128.AndNot(Vector128.Equals(Vector128.Min(pixels, globalMinus1), pixels), globalNone);
                darkCount += Vector128.Sum(Vector128.WidenLower(counts)) + Vector128.Sum(Vector128.WidenUpper(counts));
            }
        }

        light += (bottom - top) * width - darkCount;
        differs |= mismatch != Vector128<byte>.Zero;
    }

    /// <summary><see cref="FindDimBlocksScalar"/> four blocks a step, lane-wise, the last step overlapping the one before with the lanes already searched left out. Needs at least four block columns.</summary>
    private static int FindDimBlocksVector128(ReadOnlySpan<int> statistics, Span<int> found, Span<int> spans, int columns, int rows, int blockY, int count)
    {
        ref var row = ref Unsafe.Add(ref MemoryMarshal.GetReference(statistics), blockY * columns);
        ref var around = ref MemoryMarshal.GetReference(spans);
        var measured = false;
        for (var next = 0; next < columns; next += Vector128<int>.Count)
        {
            var start = Math.Min(next, columns - Vector128<int>.Count);
            var blocks = Vector128.LoadUnsafe(ref row, (nuint)start);
            var range = Vector128.ShiftRightLogical(blocks, MaxShift) - (Vector128.ShiftRightLogical(blocks, MinShift) & Vector128.Create(0xFF));
            var candidates = Vector128.GreaterThan(range, Vector128.Create(LowContrastRange)) & Vector128.LessThanOrEqual(range, Vector128.Create(MinDynamicRange))
                & Vector128.LessThan(blocks, Vector128.Create(Bright)) & Vector128.GreaterThanOrEqual(Vector128<int>.Indices + Vector128.Create(start), Vector128.Create(next));
            if (candidates == Vector128<int>.Zero)
                continue;
            if (!measured)
            {
                MeasureColumnSpansVector128(statistics, spans, columns, rows, blockY);
                measured = true;
            }
            var span = Vector128.LoadUnsafe(ref around, (nuint)start).AsUInt16();
            for (var offset = 1; offset <= 2 * FlatRadius; offset++)
                span = Vector128.Min(span, Vector128.LoadUnsafe(ref around, (nuint)(start + offset)).AsUInt16());
            var min = span.AsInt32() & Vector128.Create(0xFF);
            var max = Vector128.ShiftRightLogical(span.AsInt32(), 16) ^ Vector128.Create(0xFF);
            var widened = candidates & Vector128.LessThanOrEqual(max, Vector128.Create(DimLevel)) & Vector128.LessThanOrEqual(max - min, Vector128.Create(QuietRange));
            for (var lanes = widened.ExtractMostSignificantBits(); lanes != 0; lanes &= lanes - 1)
                found[count++] = blockY * columns + start + BitOperations.TrailingZeroCount(lanes);
        }
        return count;
    }

    /// <summary><see cref="MeasureColumnSpansScalar"/> four block columns a step, the last step overlapping the one before. Needs at least four block columns.</summary>
    private static void MeasureColumnSpansVector128(ReadOnlySpan<int> statistics, Span<int> spans, int columns, int rows, int blockY)
    {
        ref var first = ref MemoryMarshal.GetReference(statistics);
        ref var output = ref MemoryMarshal.GetReference(spans);
        var top = Math.Max(blockY - FlatRadius, 0);
        var bottom = Math.Min(blockY + FlatRadius, rows - 1);
        for (var next = 0; next < columns; next += Vector128<int>.Count)
        {
            var start = Math.Min(next, columns - Vector128<int>.Count);
            var min = Vector128.Create(255);
            var max = Vector128<int>.Zero;
            for (var y = top; y <= bottom; y++)
            {
                var blocks = Vector128.LoadUnsafe(ref first, (nuint)(y * columns + start));
                min = Vector128.Min(min, Vector128.ShiftRightLogical(blocks, MinShift) & Vector128.Create(0xFF));
                max = Vector128.Max(max, Vector128.ShiftRightLogical(blocks, MaxShift));
            }
            (min | Vector128.ShiftLeft(max ^ Vector128.Create(0xFF), 16)).StoreUnsafe(ref output, (nuint)(FlatRadius + start));
        }
    }
}
#endif
