using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
#endif

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Regional binarization for a symbol lit unevenly: each pixel is read against its neighbourhood's level instead of one global threshold.
/// </summary>
/// <remarks>
/// <para>
/// An 8 × 8 block's black point is its mean, or for a flat block half its minimum, raised to the 1:2:1 mean of its top, left and top-left neighbours when its minimum is below that mean (off the first block row and column). Each pixel is read against the mean black point of the 5 × 5 blocks around its block.
/// </para>
/// <para>
/// A block is flat by its range, and by the levels of the 5 × 5 blocks around it. A block of up to <see cref="MinDynamicRange"/> is flat: its levels are noise beside the contrast nearby, which its neighbours' black points carry.
/// Where the blocks around are dim, at or below <see cref="DimLevel"/>, and span no more than <see cref="QuietRange"/>, as around a symbol whose ink and paper lie close in a dim part of the image, only a block of up to <see cref="LowContrastRange"/> is flat, so the symbol's modules are read against their own mean.
/// </para>
/// <para>
/// The pixels are read twice. The first pass takes each block's sum, minimum and maximum, which hold for both polarities: the negative's are 255 less the positive's, exchanged. The second pass writes a row at a time against one threshold a pixel, and counts as it writes.
/// A caller that binarizes both polarities of one image keeps the statistics between the two calls, so the second reads the pixels once.
/// </para>
/// </remarks>
internal static partial class LocalBinarizer
{
    internal const int BlockSize = 8;

    /// <summary>A block's range at or below this is read as flat, except among dim blocks (<see cref="WidenDimBlocks"/>).</summary>
    internal const int MinDynamicRange = 24;

    /// <summary>A block's range at or below this is read as flat among blocks at or below <see cref="DimLevel"/> that span no more than <see cref="QuietRange"/>.</summary>
    internal const int LowContrastRange = 16;

    /// <summary>The highest level of the blocks around a block, on the positive, for it to be read at <see cref="LowContrastRange"/>.</summary>
    internal const int DimLevel = 64;

    /// <summary>The most the blocks around a block may span for it to be read at <see cref="LowContrastRange"/>.</summary>
    internal const int QuietRange = 40;

    /// <summary>Blocks each side of a block whose levels decide which floor it is read at.</summary>
    private const int FlatRadius = 2;

    /// <summary>Blocks each side of a block that its threshold averages over.</summary>
    private const int Radius = 2;

    private const int Neighbourhood = (2 * Radius + 1) * (2 * Radius + 1);

    /// <summary>Luminance a pixel is written with when dark and when light. The histogram of the output holds these two bins only.</summary>
    internal const byte Dark = 0;
    internal const byte Light = 255;

    // A block's statistics in one int: its sum in the low 14 bits (64 pixels of 255 are 16,320), then its minimum, then its maximum
    private const int SumMask = (1 << MinShift) - 1;
    private const int MinShift = 14;
    private const int MaxShift = 22;
    private const int BlockPixels = BlockSize * BlockSize;

    /// <summary>The form a binarization runs in.</summary>
    private enum Kernel
    {
        /// <summary>The scalar form, whatever the hardware, and the reference the vector forms are held to.</summary>
        Scalar,

        /// <summary>Two blocks and sixteen pixels a step.</summary>
        Vector128,

        /// <summary>Four blocks and 32 pixels a step.</summary>
        Vector256,
    }

    /// <summary>The number of ints <see cref="TryBinarize(ReadOnlySpan{byte}, int, int, bool, byte, Span{byte}, Span{int}, out int)"/> needs as scratch, or 0 when the image is under 5 blocks a side, where there is no neighbourhood to average.</summary>
    internal static int ScratchLength(int width, int height)
    {
        var columns = (width + BlockSize - 1) / BlockSize;
        var rows = (height + BlockSize - 1) / BlockSize;
        if (columns < 2 * Radius + 1 || rows < 2 * Radius + 1)
            return 0;
        // Statistics and black points a block, column sums and thresholds a block column, and one row of thresholds a pixel
        return 2 * columns * rows + 2 * columns + (width + sizeof(int) - 1) / sizeof(int);
    }

    /// <summary>
    /// Writes the regional binarization of <paramref name="luminance"/> as <see cref="Dark"/> and <see cref="Light"/> pixels.
    /// </summary>
    /// <param name="luminance">Grayscale pixels, row-major.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="negative">Binarize the negative: each pixel is read as 255 minus its value, and the negative is never written out.</param>
    /// <param name="globalThreshold">The global threshold the decoder already failed on in that polarity (dark: luminance &lt; threshold).</param>
    /// <param name="binarized">Receives one byte a pixel. May not alias <paramref name="luminance"/>.</param>
    /// <param name="scratch"><see cref="ScratchLength"/> ints.</param>
    /// <param name="darkCount">Pixels written <see cref="Dark"/>.</param>
    /// <returns>
    /// <see langword="false"/> when the image is under five blocks a side, or no pixel leaves the class the global threshold put it in.
    /// </returns>
    internal static bool TryBinarize(ReadOnlySpan<byte> luminance, int width, int height, bool negative, byte globalThreshold, Span<byte> binarized, Span<int> scratch, out int darkCount)
    {
        var measured = false;
        return TryBinarize(luminance, width, height, negative, globalThreshold, binarized, scratch, ref measured, out darkCount);
    }

    /// <summary>
    /// <see cref="TryBinarize(ReadOnlySpan{byte}, int, int, bool, byte, Span{byte}, Span{int}, out int)"/> for a caller that binarizes one image more than once, in both polarities.
    /// </summary>
    /// <remarks>
    /// <paramref name="measured"/> is whether <paramref name="scratch"/> holds the block statistics of this image already. A call that finds it false reads them from the pixels and sets it.
    /// The caller starts it false and passes the same scratch, untouched, with the same image each time.
    /// <paramref name="widensDimBlocks"/> false leaves out <see cref="WidenDimBlocks"/>, so a dim block between the floors reads as flat. The statistics kept in the scratch are measured that way, so the caller passes the same value each time.
    /// </remarks>
    internal static bool TryBinarize(ReadOnlySpan<byte> luminance, int width, int height, bool negative, byte globalThreshold, Span<byte> binarized, Span<int> scratch, ref bool measured, out int darkCount, bool widensDimBlocks = true)
    {
#if NET8_0_OR_GREATER
        if (Vector256.IsHardwareAccelerated)
            return TryBinarizeVector256(luminance, width, height, negative, globalThreshold, binarized, scratch, ref measured, out darkCount, widensDimBlocks);
        if (Vector128.IsHardwareAccelerated)
            return TryBinarizeVector128(luminance, width, height, negative, globalThreshold, binarized, scratch, ref measured, out darkCount, widensDimBlocks);
#endif
        return TryBinarizeScalar(luminance, width, height, negative, globalThreshold, binarized, scratch, ref measured, out darkCount, widensDimBlocks);
    }

    /// <summary>The scalar form of <see cref="TryBinarize(ReadOnlySpan{byte}, int, int, bool, byte, Span{byte}, Span{int}, ref bool, out int, bool)"/>, and the reference its vector forms are held to.</summary>
    internal static bool TryBinarizeScalar(ReadOnlySpan<byte> luminance, int width, int height, bool negative, byte globalThreshold, Span<byte> binarized, Span<int> scratch, ref bool measured, out int darkCount, bool widensDimBlocks = true)
        => TryBinarizeCore(luminance, width, height, negative, globalThreshold, binarized, scratch, Kernel.Scalar, ref measured, out darkCount, widensDimBlocks);

#if NET8_0_OR_GREATER
    /// <summary><see cref="TryBinarize(ReadOnlySpan{byte}, int, int, bool, byte, Span{byte}, Span{int}, ref bool, out int, bool)"/> on 128-bit vectors.</summary>
    internal static bool TryBinarizeVector128(ReadOnlySpan<byte> luminance, int width, int height, bool negative, byte globalThreshold, Span<byte> binarized, Span<int> scratch, ref bool measured, out int darkCount, bool widensDimBlocks = true)
        => TryBinarizeCore(luminance, width, height, negative, globalThreshold, binarized, scratch, Kernel.Vector128, ref measured, out darkCount, widensDimBlocks);

    /// <summary><see cref="TryBinarize(ReadOnlySpan{byte}, int, int, bool, byte, Span{byte}, Span{int}, ref bool, out int, bool)"/> on 256-bit vectors.</summary>
    internal static bool TryBinarizeVector256(ReadOnlySpan<byte> luminance, int width, int height, bool negative, byte globalThreshold, Span<byte> binarized, Span<int> scratch, ref bool measured, out int darkCount, bool widensDimBlocks = true)
        => TryBinarizeCore(luminance, width, height, negative, globalThreshold, binarized, scratch, Kernel.Vector256, ref measured, out darkCount, widensDimBlocks);
#endif

    private static bool TryBinarizeCore(ReadOnlySpan<byte> luminance, int width, int height, bool negative, byte globalThreshold, Span<byte> binarized, Span<int> scratch, Kernel kernel, ref bool measured, out int darkCount, bool widensDimBlocks)
    {
        darkCount = 0;
        if (ScratchLength(width, height) == 0)
            return false;

        var columns = (width + BlockSize - 1) / BlockSize;
        var rows = (height + BlockSize - 1) / BlockSize;
        var blocks = columns * rows;
        var pixelCount = width * height;
        luminance = luminance.Slice(0, pixelCount);
        binarized = binarized.Slice(0, pixelCount);
        var statistics = scratch.Slice(0, blocks);
        var blackPoints = scratch.Slice(blocks, blocks);
        var columnSums = scratch.Slice(2 * blocks, columns);
        var thresholds = scratch.Slice(2 * blocks + columns, columns);
        var thresholdRow = MemoryMarshal.AsBytes(scratch.Slice(2 * blocks + 2 * columns)).Slice(0, width);

        if (!measured)
        {
            for (var blockY = 0; blockY < rows; blockY++)
            {
                var top = Math.Min(blockY * BlockSize, height - BlockSize);
                var packed = statistics.Slice(blockY * columns, columns);
#if NET8_0_OR_GREATER
                if (kernel == Kernel.Vector256)
                    MeasureBlocksVector256(luminance, width, top, packed);
                else if (kernel == Kernel.Vector128)
                    MeasureBlocksVector128(luminance, width, top, packed);
                else
#endif
                    MeasureBlocksScalar(luminance, width, top, packed);
            }
            // The black points, column sums and thresholds are not written yet, so their space holds the blocks found and a block row's column spans
            if (widensDimBlocks)
                WidenDimBlocks(statistics, blackPoints, scratch.Slice(2 * blocks, columns + 2 * FlatRadius), columns, rows, kernel);
            measured = true;
        }

        ComputeBlackPoints(statistics, blackPoints, columns, rows, negative);

        // The last block row and column start where their eight pixels end at the image's edge, over the ones before them.
        // A pixel under two blocks takes the later one's threshold, so each row is written once: the rows of a block row that the last one does not cover.
        var flip = negative ? (byte)0xFF : (byte)0;
        var light = 0;
        var differs = false;
        var thresholdsOf = -1;
        for (var blockY = 0; blockY < rows; blockY++)
        {
            var top = Math.Min(blockY * BlockSize, height - BlockSize);
            var bottom = blockY == rows - 1 ? height : Math.Min(top + BlockSize, height - BlockSize);

            var centreY = Math.Min(Math.Max(blockY, Radius), rows - Radius - 1);
            if (centreY != thresholdsOf)
            {
                thresholdsOf = centreY;
#if NET8_0_OR_GREATER
                if (kernel == Kernel.Vector256)
                    ComputeThresholdsVector256(blackPoints, columns, centreY, columnSums, thresholds);
                else
#endif
                    ComputeThresholdsScalar(blackPoints, columns, centreY, columnSums, thresholds);
                SpreadThresholds(thresholds, width, thresholdRow);
            }

#if NET8_0_OR_GREATER
            if (kernel == Kernel.Vector256)
                WriteRowsVector256(luminance, binarized, width, top, bottom, flip, globalThreshold, thresholdRow, ref light, ref differs);
            else if (kernel == Kernel.Vector128)
                WriteRowsVector128(luminance, binarized, width, top, bottom, flip, globalThreshold, thresholdRow, ref light, ref differs);
            else
#endif
                WriteRowsScalar(luminance, binarized, width, top, bottom, flip, globalThreshold, thresholdRow, ref light, ref differs);
        }

        darkCount = pixelCount - light;
        return differs;
    }

    /// <summary>One block row's statistics, each block's sum, minimum and maximum of the pixels as they are stored, in one int.</summary>
    private static void MeasureBlocksScalar(ReadOnlySpan<byte> luminance, int width, int top, Span<int> packed)
    {
        for (var blockX = 0; blockX < packed.Length; blockX++)
            packed[blockX] = MeasureBlockScalar(luminance, width, top, Math.Min(blockX * BlockSize, width - BlockSize));
    }

    private static int MeasureBlockScalar(ReadOnlySpan<byte> luminance, int width, int top, int left)
    {
        // A block row is one word, and the minima and maxima are kept a byte a column.
        // Each pair of rows is ordered with one compare, which gives the pair's minima and maxima together.
        // Across the word the minima and the complemented maxima share a word, so that one minimum takes both from four bytes to one:
        //
        //   after the halves   min0 min1 min2 min3 | ~max0 ~max1 ~max2 ~max3      byte 0 first
        //   then by 16 bits    byte 0 = min(min0, min2), byte 4 = min(~max0, ~max2), and so on
        //   then by 8 bits     byte 0 = the block's minimum, byte 4 = the complement of its maximum
        if ((long)(top + BlockSize - 1) * width + left + BlockSize > luminance.Length || left < 0 || top < 0)
            throw new ArgumentOutOfRangeException(nameof(top));
        ref var origin = ref Unsafe.Add(ref MemoryMarshal.GetReference(luminance), top * width + left);
        ulong min = 0, max = 0, sums = 0;
        for (var y = 0; y < BlockSize; y += 2)
        {
            var upper = ByteWords.Read(ref Unsafe.Add(ref origin, y * width));
            var lower = ByteWords.Read(ref Unsafe.Add(ref origin, (y + 1) * width));
            var upperLess = ByteWords.Spread(ByteWords.LessThan(upper, lower));
            var pairMin = (upper & upperLess) | (lower & ~upperLess);
            var pairMax = (lower & upperLess) | (upper & ~upperLess);
            min = y == 0 ? pairMin : ByteWords.Min(min, pairMin);
            max = y == 0 ? pairMax : ByteWords.Max(max, pairMax);
            sums += ByteWords.PairSums(upper) + ByteWords.PairSums(lower);
        }

        min = ByteWords.Min(min, min >> 32);
        max = ByteWords.Max(max, max >> 32);
        var both = (min & 0xFFFFFFFFul) | (~max << 32);
        both = ByteWords.Min(both, both >> 16);
        both = ByteWords.Min(both, both >> 8);
        var sum = (int)((sums * 0x0001000100010001ul) >> 48);
        return sum | (int)(both & 0xFF) << MinShift | (int)(~(both >> 32) & 0xFF) << MaxShift;
    }

    /// <summary>
    /// Turns the statistics into the black points of one polarity. A flat block reads its top, left and top-left neighbours, which are final by then, so the blocks are taken in order.
    /// </summary>
    private static void ComputeBlackPoints(ReadOnlySpan<int> statistics, Span<int> blackPoints, int columns, int rows, bool negative)
    {
        for (var blockY = 0; blockY < rows; blockY++)
        {
            var packed = statistics.Slice(blockY * columns, columns);
            var current = blackPoints.Slice(blockY * columns, columns);
            // The first block row and column have no neighbours to read
            var above = blockY == 0 ? default : blackPoints.Slice((blockY - 1) * columns, columns);
            var left = 0;
            for (var blockX = 0; blockX < current.Length; blockX++)
            {
                left = BlackPoint(packed[blockX], negative, above, blockX, left);
                current[blockX] = left;
            }
        }
    }

    /// <summary>
    /// Gives each dim block between the floors that sits among dim blocks (<see cref="AmongDimBlocks"/>) the full range, so neither polarity reads it as flat. A block that is not flat takes its mean, which the range leaves alone.
    /// <paramref name="found"/>, an int a block, holds the blocks found until all are, so each is judged by the ranges as measured. <paramref name="spans"/>, an int a block column and <see cref="FlatRadius"/> more each side, holds the column spans of the block row searched (<see cref="MeasureColumnSpansScalar"/>), measured only for a row that holds a dim block between the floors.
    /// </summary>
    private static void WidenDimBlocks(Span<int> statistics, Span<int> found, Span<int> spans, int columns, int rows, Kernel kernel)
    {
        spans.Slice(0, FlatRadius).Fill(Unspanned);
        spans.Slice(FlatRadius + columns).Fill(Unspanned);
        var count = 0;
        for (var blockY = 0; blockY < rows; blockY++)
        {
#if NET8_0_OR_GREATER
            if (kernel == Kernel.Vector256 && columns >= Vector256<int>.Count)
                count = FindDimBlocksVector256(statistics, found, spans, columns, rows, blockY, count);
            else if (kernel == Kernel.Vector128 && columns >= Vector128<int>.Count)
                count = FindDimBlocksVector128(statistics, found, spans, columns, rows, blockY, count);
            else
#endif
                count = FindDimBlocksScalar(statistics, found, spans, columns, rows, blockY, count);
        }
        foreach (var i in found.Slice(0, count))
            statistics[i] = (statistics[i] & SumMask) | 0xFF << MaxShift;
    }

    // The maximum is the top field, so a block's statistics below this are a dim block's
    private const int Bright = (DimLevel + 1) << MaxShift;

    // A span in one int: the lowest minimum in the low 16 bits and 255 less the highest maximum in the high 16, so that one minimum a field takes both.
    // Past the image's edge a span is 255 in both fields, which leaves a window's span as it is.
    private const int Unspanned = 0x00FF_00FF;

    /// <summary>Adds to <paramref name="found"/>, after its first <paramref name="count"/>, the blocks of block row <paramref name="blockY"/> that <see cref="WidenDimBlocks"/> widens, and returns the new count. The row's first dim block between the floors measures its column spans.</summary>
    private static int FindDimBlocksScalar(ReadOnlySpan<int> statistics, Span<int> found, Span<int> spans, int columns, int rows, int blockY, int count)
    {
        var row = statistics.Slice(blockY * columns, columns);
        var measured = false;
        for (var blockX = 0; blockX < row.Length; blockX++)
        {
            var block = row[blockX];
            var range = (block >> MaxShift) - ((block >> MinShift) & 0xFF);
            if (block >= Bright || range <= LowContrastRange || range > MinDynamicRange)
                continue;
            if (!measured)
            {
                MeasureColumnSpansScalar(statistics, spans, columns, rows, blockY);
                measured = true;
            }
            if (AmongDimBlocks(spans.Slice(blockX, 2 * FlatRadius + 1)))
                found[count++] = blockY * columns + blockX;
        }
        return count;
    }

    /// <summary>Writes from <see cref="FlatRadius"/> on in <paramref name="spans"/> each block column's span (<see cref="Unspanned"/>) over the blocks from <see cref="FlatRadius"/> rows above block row <paramref name="blockY"/> to as many below, those past the image's edge left out. Two columns a word.</summary>
    private static void MeasureColumnSpansScalar(ReadOnlySpan<int> statistics, Span<int> spans, int columns, int rows, int blockY)
    {
        var first = Math.Max(blockY - FlatRadius, 0);
        var last = Math.Min(blockY + FlatRadius, rows - 1);
        var pairs = columns / 2;
        var output = MemoryMarshal.Cast<int, ulong>(spans.Slice(FlatRadius, 2 * pairs));
        var row = MemoryMarshal.Cast<int, ulong>(statistics.Slice(first * columns, 2 * pairs));
        for (var pair = 0; pair < row.Length; pair++)
            output[pair] = Spans(row[pair]);
        for (var y = first + 1; y <= last; y++)
        {
            row = MemoryMarshal.Cast<int, ulong>(statistics.Slice(y * columns, 2 * pairs));
            for (var pair = 0; pair < row.Length; pair++)
                output[pair] = FieldMin(output[pair], Spans(row[pair]));
        }

        if (columns % 2 == 0)
            return;
        var span = (ulong)Unspanned;
        for (var y = first; y <= last; y++)
            span = FieldMin(span, Spans((uint)statistics[y * columns + columns - 1]));
        spans[FlatRadius + columns - 1] = (int)span;
    }

    /// <summary>The spans (<see cref="Unspanned"/>) of the one or two blocks in <paramref name="blocks"/>, each in its own 32 bits.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong Spans(ulong blocks)
    {
        const ulong Low = 0x0000_00FF_0000_00FF;
        return ((blocks >> MinShift) & Low) | (((blocks >> MaxShift) & Low) ^ Low) << 16;
    }

    /// <summary>The smaller of each pair of 16-bit fields, each at most 255.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong FieldMin(ulong left, ulong right)
    {
        // The guard bit above each field stays set where the left field is not below the right
        var takeRight = ((((left | 0x0100_0100_0100_0100) - right) >> 8) & 0x0001_0001_0001_0001) * 0xFF;
        return left ^ ((left ^ right) & takeRight);
    }

    /// <summary>Whether the 5 × 5 blocks around a block, read from the column spans of its row from <see cref="FlatRadius"/> columns before it to as many after, are all at or below <see cref="DimLevel"/> and span no more than <see cref="QuietRange"/>.</summary>
    private static bool AmongDimBlocks(ReadOnlySpan<int> window)
    {
        var span = (ulong)Unspanned;
        foreach (var column in window)
            span = FieldMin(span, (uint)column);
        var min = (int)span & 0xFF;
        var max = 0xFF ^ (int)(span >> 16);
        return max <= DimLevel && max - min <= QuietRange;
    }

    /// <summary>One block's black point from its statistics. <paramref name="above"/> is the block row above, empty for the first, and <paramref name="left"/> the black point of the block before it.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int BlackPoint(int block, bool negative, ReadOnlySpan<int> above, int blockX, int left)
    {
        var sum = block & SumMask;
        var min = (block >> MinShift) & 0xFF;
        var max = (block >> MaxShift) & 0xFF;
        if (negative)
        {
            var positiveMin = min;
            min = 255 - max;
            max = 255 - positiveMin;
            sum = BlockPixels * 255 - sum;
        }

        // Nothing here is negative, so the divisions are shifts
        var blackPoint = sum >> 6;
        if (max - min <= MinDynamicRange)
        {
            blackPoint = min >> 1;
            if ((uint)(blockX - 1) < (uint)above.Length)
            {
                var neighbours = (above[blockX] + 2 * left + above[blockX - 1]) >> 2;
                if (min < neighbours)
                    blackPoint = neighbours;
            }
        }
        return blackPoint;
    }

    /// <summary>
    /// One block row's thresholds: the mean of the 25 black points around each block, the window held inside the image at the edges.
    /// The five rows are summed a column first, so a block adds five sums where it would add 25 black points.
    /// </summary>
    private static void ComputeThresholdsScalar(ReadOnlySpan<int> blackPoints, int columns, int centreY, Span<int> columnSums, Span<int> thresholds)
    {
        var rows = blackPoints.Slice((centreY - Radius) * columns, (2 * Radius + 1) * columns);
        for (var blockX = 0; blockX < columnSums.Length; blockX++)
            columnSums[blockX] = rows[blockX] + rows[columns + blockX] + rows[2 * columns + blockX] + rows[3 * columns + blockX] + rows[4 * columns + blockX];

        for (var blockX = Radius; blockX < columnSums.Length - Radius; blockX++)
            thresholds[blockX] = (columnSums[blockX - 2] + columnSums[blockX - 1] + columnSums[blockX] + columnSums[blockX + 1] + columnSums[blockX + 2]) / Neighbourhood;
        SpreadEdgeThresholds(thresholds);
    }

    /// <summary>The two block columns at each edge take the threshold of the nearest block whose window fits.</summary>
    private static void SpreadEdgeThresholds(Span<int> thresholds)
    {
        thresholds[0] = thresholds[1] = thresholds[Radius];
        thresholds[thresholds.Length - 1] = thresholds[thresholds.Length - 2] = thresholds[thresholds.Length - Radius - 1];
    }

    /// <summary>One threshold a pixel of a row, from one a block: each block's over its eight pixels, the last block's written last.</summary>
    private static void SpreadThresholds(ReadOnlySpan<int> thresholds, int width, Span<byte> thresholdRow)
    {
        // Thresholds are means of bytes, so they fit a byte
        var aligned = width / BlockSize;
        var whole = MemoryMarshal.Cast<byte, ulong>(thresholdRow.Slice(0, aligned * BlockSize));
        var own = thresholds.Slice(0, whole.Length);
        for (var blockX = 0; blockX < own.Length; blockX++)
            whole[blockX] = (ulong)own[blockX] * 0x0101010101010101UL;
        if (aligned != thresholds.Length)
            BinaryPrimitives.WriteUInt64LittleEndian(thresholdRow.Slice(width - BlockSize, BlockSize), (ulong)thresholds[aligned] * 0x0101010101010101UL);
    }

    /// <summary>
    /// Writes the rows from <paramref name="top"/> to <paramref name="bottom"/>, each pixel against its threshold, and counts the light ones and whether any lands in the other class than the global threshold puts it.
    /// </summary>
    private static void WriteRowsScalar(ReadOnlySpan<byte> luminance, Span<byte> binarized, int width, int top, int bottom, byte flip, byte globalThreshold, ReadOnlySpan<byte> thresholdRow, ref int light, ref bool differs)
    {
        // Accumulate disagreements across a chunk so one test can skip global comparisons in later full-word chunks of this band.
        var lightCount = 0;
        var anyDiffers = false;
        var flips = flip * ByteWords.Ones;
        var globalAddend = ByteWords.BelowAddend(globalThreshold);
        var globalUpperHalf = globalThreshold >= 128;
        var words = thresholdRow.Length & ~7;
        ref var thresholdOrigin = ref MemoryMarshal.GetReference(thresholdRow);
        for (var y = top; y < bottom; y++)
        {
            var source = luminance.Slice(y * width, thresholdRow.Length);
            var target = binarized.Slice(y * width, thresholdRow.Length);
            ref var sourceOrigin = ref MemoryMarshal.GetReference(source);
            ref var targetOrigin = ref MemoryMarshal.GetReference(target);
            var x = 0;
            while (x < words)
            {
                // Light pixels are counted a byte lane each, and the lanes are added up before any can pass 255
                var chunkEnd = Math.Min(words, x + 8 * 255);
                var lanes = 0ul;
                if (anyDiffers)
                {
                    for (; x < chunkEnd; x += 8)
                    {
                        var pixels = ByteWords.Read(ref Unsafe.Add(ref sourceOrigin, x)) ^ flips;
                        var isLight = ByteWords.LessThan(ByteWords.Read(ref Unsafe.Add(ref thresholdOrigin, x)), pixels);
                        ByteWords.Write(ref Unsafe.Add(ref targetOrigin, x), ByteWords.Spread(isLight));
                        lanes += isLight >> 7;
                    }
                }
                else
                {
                    var differing = 0ul;
                    for (; x < chunkEnd; x += 8)
                    {
                        var pixels = ByteWords.Read(ref Unsafe.Add(ref sourceOrigin, x)) ^ flips;
                        var isLight = ByteWords.LessThan(ByteWords.Read(ref Unsafe.Add(ref thresholdOrigin, x)), pixels);
                        ByteWords.Write(ref Unsafe.Add(ref targetOrigin, x), ByteWords.Spread(isLight));
                        lanes += isLight >> 7;
                        differing |= ~(isLight ^ ByteWords.Below(pixels, globalAddend, globalUpperHalf));
                    }
                    anyDiffers = (differing & ByteWords.High) != 0;
                }
                lightCount += ByteWords.SumBytes(lanes);
            }
            for (x = words; x < thresholdRow.Length; x++)
            {
                var pixel = source[x] ^ flip;
                var isLight = pixel > thresholdRow[x];
                target[x] = isLight ? Light : Dark;
                lightCount += isLight ? 1 : 0;
                anyDiffers |= isLight == pixel < globalThreshold;
            }
        }
        light += lightCount;
        differs |= anyDiffers;
    }
}
