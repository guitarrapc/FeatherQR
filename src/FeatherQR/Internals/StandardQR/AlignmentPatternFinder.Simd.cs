#if NET8_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

namespace FeatherQR.Internals.StandardQR;

internal static partial class AlignmentPatternFinder
{
    /// <summary>Per-byte bit weights [1,2,4,...,128] repeated: dark byte i contributes bit (i mod 8) of its half.</summary>
    private static readonly Vector128<byte> NeonBitWeights = Vector128.Create(
        (byte)1, 2, 4, 8, 16, 32, 64, 128, 1, 2, 4, 8, 16, 32, 64, 128);

    /// <summary>
    /// Mask-based row scan: vector compares (32 px AVX2, 64 px NEON fold, 16 px otherwise) produce a dark bitmask. Runs are walked via trailing-zero counts, evaluating the same (light, dark, light) triple at every light→dark transition as the scalar walk.
    /// </summary>
    private static void ScanRowMask(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int y, in RowWindow window, ExpectedRuns expected, (float X, float Y) axisX, (float X, float Y) axisY, ref NearestHit best)
    {
        var length = window.End - window.Start + 1;
        Span<ulong> mask = stackalloc ulong[(length + 63) >> 6];
        BuildDarkMask(luminance.Slice(y * width + window.Start, length), threshold, mask);

        // Walk dark runs. A leading dark run is skipped (the scalar walk waits for the first light pixel before opening a window).
        var pos = NextBit(mask, 0, length, set: false);
        var lightStart = pos;
        var previousDarkLength = 0;
        var previousGap = 0;

        while (true)
        {
            var darkStart = NextBit(mask, pos, length, set: true);
            if (darkStart >= length)
                break;
            var darkEnd = NextBit(mask, darkStart, length, set: false);

            var gap = darkStart - lightStart; // light run before this dark run
            var x = window.Start + darkStart;
            var candidateX = x - gap - previousDarkLength / 2f;
            if (previousDarkLength > 0
                && window.HoldsColumn(candidateX)
                && IsAlignmentRatio(previousGap, previousDarkLength, gap, expected.Row)
                && best.CouldTake(candidateX)
                && TryCrossCheck(luminance, width, height, threshold, candidateX, y, expected.Column, axisX, axisY, out var centerX, out var centerY)
                && window.HoldsRow(centerY))
                best.Offer(centerX, centerY);

            previousGap = gap;
            previousDarkLength = darkEnd - darkStart;
            lightStart = darkEnd;
            pos = darkEnd;
        }
    }

    /// <summary>
    /// Sets bit i of <paramref name="mask"/> where pixel i of <paramref name="row"/> is dark: vector compares of 32 px (AVX2), 64 px (NEON fold) or 16 px.
    /// The mask starts zeroed and holds a word for every 64 pixels. A row of at least 16 px ends in one vector load that ends at its last pixel.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void BuildDarkMask(ReadOnlySpan<byte> row, byte threshold, Span<ulong> mask)
    {
        // Nothing is dark below threshold 0.
        if (threshold == 0)
            return;

        var length = row.Length;
        var i = 0;
        ref var rowRef = ref MemoryMarshal.GetReference(row);
        if (Vector256.IsHardwareAccelerated && length >= 32)
        {
            // x64 has no unsigned byte compare: unsigned v < t ⟺ min(v, t-1) == v
            var thresholdMinus1 = Vector256.Create((byte)(threshold - 1));
            for (; i + 32 <= length; i += 32)
                OrBits(mask, i, Dark(Vector256.LoadUnsafe(ref rowRef, (nuint)i), thresholdMinus1), 32);
            // The last pixels as one load that ends at the row's end. Bits it shares with the last block are set again, which changes nothing.
            if (i < length)
                OrBits(mask, length - 32, Dark(Vector256.LoadUnsafe(ref rowRef, (nuint)(length - 32)), thresholdMinus1), 32);
            return;
        }

        // 128-bit lanes: LessThan on byte lanes is an unsigned compare (cmhi on NEON), so no min-trick is needed.
        var thr = Vector128.Create(threshold);
        if (AdvSimd.Arm64.IsSupported)
        {
            // NEON has no movemask, so fold 64 pixels straight into one mask word instead: 4 compares select per-byte bit weights, then a chain of pairwise adds reduces them (the bulk-movemask shape).
            for (; i + 64 <= length; i += 64)
            {
                var d0 = Vector128.LessThan(Vector128.LoadUnsafe(ref rowRef, (nuint)i), thr) & NeonBitWeights;
                var d1 = Vector128.LessThan(Vector128.LoadUnsafe(ref rowRef, (nuint)(i + 16)), thr) & NeonBitWeights;
                var d2 = Vector128.LessThan(Vector128.LoadUnsafe(ref rowRef, (nuint)(i + 32)), thr) & NeonBitWeights;
                var d3 = Vector128.LessThan(Vector128.LoadUnsafe(ref rowRef, (nuint)(i + 48)), thr) & NeonBitWeights;
                var s = AdvSimd.Arm64.AddPairwise(AdvSimd.Arm64.AddPairwise(d0, d1), AdvSimd.Arm64.AddPairwise(d2, d3));
                s = AdvSimd.Arm64.AddPairwise(s, s);
                // i is a multiple of 64 here, so this writes the whole word
                mask[i >> 6] = s.AsUInt64().ToScalar();
            }
        }
        if (length >= 16)
        {
            for (; i + 16 <= length; i += 16)
                OrBits(mask, i, Vector128.LessThan(Vector128.LoadUnsafe(ref rowRef, (nuint)i), thr).ExtractMostSignificantBits(), 16);
            if (i < length)
                OrBits(mask, length - 16, Vector128.LessThan(Vector128.LoadUnsafe(ref rowRef, (nuint)(length - 16)), thr).ExtractMostSignificantBits(), 16);
            return;
        }

        for (; i < length; i++)
        {
            if (row[i] < threshold)
                mask[i >> 6] |= 1ul << (i & 63);
        }
    }

    private static uint Dark(Vector256<byte> v, Vector256<byte> thresholdMinus1)
        => Vector256.Equals(Vector256.Min(v, thresholdMinus1), v).ExtractMostSignificantBits();

    /// <summary>ORs the <paramref name="count"/> bits for the pixels from <paramref name="start"/> into the mask, into the next word only where those pixels reach it.</summary>
    private static void OrBits(Span<ulong> mask, int start, uint bits, int count)
    {
        var shift = start & 63;
        mask[start >> 6] |= (ulong)bits << shift;
        if (shift + count > 64)
            mask[(start >> 6) + 1] |= (ulong)bits >> (64 - shift);
    }

    /// <summary>Index of the next set (or clear) bit at or after <paramref name="from"/>, or <paramref name="length"/>.</summary>
    private static int NextBit(ReadOnlySpan<ulong> mask, int from, int length, bool set)
    {
        while (from < length)
        {
            var word = mask[from >> 6];
            if (!set)
                word = ~word;
            word &= ulong.MaxValue << (from & 63);
            if (word != 0)
            {
                var index = (from & ~63) + BitOperations.TrailingZeroCount(word);
                return Math.Min(index, length);
            }
            from = (from & ~63) + 64;
        }
        return length;
    }
}
#endif
