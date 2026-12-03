#if NET8_0_OR_GREATER
using System.Numerics;
#endif
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// The edge-list row kernel for targets without vectors: the netstandard builds, and runtimes that do not accelerate 128-bit vectors.
/// </summary>
/// <remarks>
/// The pixel walk branches on every pixel. This kernel makes 64 pixels one dark word from eight 8-byte reads, takes the word's edges by trailing-zero counts, and judges a window at the end of every dark run from its five run lengths, as the walk does.
/// The checks are the walk's own, in its order, so the candidates are the walk's bit for bit (<c>FinderRowKernelParityTest</c>).
/// </remarks>
internal static partial class FinderPatternFinder
{
    /// <summary>
    /// The dark runs of a row, without vectors: where each starts into <paramref name="starts"/>, the pixel after each into <paramref name="ends"/>.
    /// </summary>
    /// <returns>The number of dark runs.</returns>
    /// <remarks>
    /// Ends are exclusive, and a run reaching the end of the row ends at the row's length.
    /// Both spans need room for <see cref="EdgeRunCapacity"/> runs, and the row has to be shorter than <see cref="EdgeListWidthLimit"/>. Nothing is written past the count.
    /// </remarks>
    internal static int ExtractRowEdgesScalar(ReadOnlySpan<byte> row, byte threshold, Span<short> starts, Span<short> ends)
    {
        // The edges of a word are found as the vector kernel finds them (ExtractRowEdges): the word against itself one pixel later.
        //      previous = (word << 1) | carry      carry: the last pixel of the word before
        //      rising   = word & ~previous         a run starts here
        //      falling  = ~word & previous         a run ended just before here
        var width = row.Length;
        if (width >= EdgeListWidthLimit || starts.Length < EdgeRunCapacity(width) || ends.Length < EdgeRunCapacity(width))
            throw new ArgumentException($"A row of {width} needs {EdgeRunCapacity(width)} starts and ends and has to be shorter than {EdgeListWidthLimit}");

        ref var pixels = ref MemoryMarshal.GetReference(row);
        ref var start = ref MemoryMarshal.GetReference(starts);
        ref var end = ref MemoryMarshal.GetReference(ends);
        var startCount = 0;
        var endCount = 0;
        var carry = 0ul;
        var addend = ByteWords.BelowAddend(threshold);
        var upperHalf = threshold >= 128;

        for (var x = 0; x < width; x += 64)
        {
            var word = DarkWordScalar(ref pixels, x, width, threshold, addend, upperHalf);
            var previous = (word << 1) | carry;
            carry = word >> 63;
            var rising = word & ~previous;
            var falling = ~word & previous;
            while (rising != 0)
            {
                Unsafe.Add(ref start, startCount++) = (short)(x + TrailingZeroCount(rising));
                rising &= rising - 1;
            }
            while (falling != 0)
            {
                Unsafe.Add(ref end, endCount++) = (short)(x + TrailingZeroCount(falling));
                falling &= falling - 1;
            }
        }
        if (carry != 0)
            Unsafe.Add(ref end, endCount++) = (short)width;

        return endCount;
    }

    /// <summary>Bit i set where pixel x + i is dark, for the 64 pixels at <paramref name="x"/>. Bits past the row stay 0.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong DarkWordScalar(ref byte pixels, int x, int width, byte threshold, ulong addend, bool upperHalf)
    {
        ulong word = 0;
        var i = x;
        var shift = 0;
        var limit = Math.Min(x + 64, width);
        for (; i + 8 <= limit; i += 8, shift += 8)
        {
            word |= ByteWords.Gather(ByteWords.Below(ByteWords.Read(ref Unsafe.Add(ref pixels, i)), addend, upperHalf)) << shift;
        }
        for (; i < limit; i++, shift++)
        {
            if (Unsafe.Add(ref pixels, i) < threshold)
                word |= 1ul << shift;
        }
        return word;
    }

    /// <summary>The row through the edge list without vectors: every window judged at the end of its third dark run by the checks the pixel walk runs, in its order.</summary>
    private static void ScanRowEdgesScalar(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, int y, Span<short> edges, Span<FinderPattern> candidates, ref int candidateCount)
    {
        var half = EdgeHalfLength(width);
        if (edges.Length < 2 * half || (uint)y >= (uint)height || (long)width * height > luminance.Length)
            throw new ArgumentException($"Edge buffer of {edges.Length} for a row of {width}, or row {y} outside the {width} x {height} image");

        var endCount = ExtractRowEdgesScalar(luminance.Slice(y * width, width), threshold, edges.Slice(0, half), edges.Slice(half, half));
        ref var starts = ref MemoryMarshal.GetReference(edges);
        ref var ends = ref Unsafe.Add(ref starts, half);

        Span<int> runs = stackalloc int[5];
        for (var k = 0; k + 2 < endCount; k++)
        {
            ref var windowStarts = ref Unsafe.Add(ref starts, k);
            ref var windowEnds = ref Unsafe.Add(ref ends, k);
            int q0 = windowEnds - windowStarts;
            int q1 = Unsafe.Add(ref windowStarts, 1) - windowEnds;
            int q2 = Unsafe.Add(ref windowEnds, 1) - Unsafe.Add(ref windowStarts, 1);
            int q3 = Unsafe.Add(ref windowStarts, 2) - Unsafe.Add(ref windowEnds, 1);
            int q4 = Unsafe.Add(ref windowEnds, 2) - Unsafe.Add(ref windowStarts, 2);
            int end = Unsafe.Add(ref windowEnds, 2);

            // Nearly every window fails all three checks, and a chain of early exits mispredicts on them. So one branch first asks whether any check can hold
            if (!MayBeFinderRuns(q0, q1, q2, q3, q4))
                continue;
            if (IsFinderRatio(q0, q1, q2, q3, q4)
                || (grey.IsEnabled && IsNearFinderRatio(q0, q1, q2, q3, q4) && IsFinderRatioByCoverage(luminance, width, height, grey, q0, q1, q2, q3, q4, end, y, 1, 0))
                || IsRepeatedNearFinderRatio(luminance, width, height, threshold, q0, q1, q2, q3, q4, end, y))
            {
                runs[0] = q0;
                runs[1] = q1;
                runs[2] = q2;
                runs[3] = q3;
                runs[4] = q4;
                TryAddCandidate(luminance, width, height, threshold, grey, runs, end, y, referenceWalk: false, candidates, ref candidateCount);
            }
        }
    }

    /// <summary>
    /// Whether any of the walk's three checks can hold for these runs, none of which is 0: the strict ratio, the near miss or the small crisp runs.
    /// </summary>
    /// <remarks>
    /// The three are the integer forms the vector kernel classifies with, each a run of conditions that all have to be negative, so the AND of the terms is negative exactly when one check holds:
    /// <code>
    /// strict   |total - 7 r| &lt; (total + 1) / 2 for the outer runs, |3 total - 7 r2| &lt; (3 total + 1) / 2, total &gt;= 7
    /// near     every one of those differences &lt;= <see cref="NearMissSevenths"/>, total &gt;= 7
    /// crisp    r2 in 3..5, every other run in 1..2
    /// </code>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool MayBeFinderRuns(int r0, int r1, int r2, int r3, int r4)
    {
        var total = r0 + r1 + r2 + r3 + r4;
        var total3 = 3 * total;
        var d0 = Abs(total - 7 * r0);
        var d1 = Abs(total - 7 * r1);
        var d2 = Abs(total3 - 7 * r2);
        var d3 = Abs(total - 7 * r3);
        var d4 = Abs(total - 7 * r4);
        var half = (total + 1) >> 1;
        var half3 = (total3 + 1) >> 1;
        var enough = 6 - total;
        var strict = enough & (d0 - half) & (d1 - half) & (d2 - half3) & (d3 - half) & (d4 - half);
        const int NearLimit = NearMissSevenths + 1;
        var near = enough & (d0 - NearLimit) & (d1 - NearLimit) & (d2 - NearLimit) & (d3 - NearLimit) & (d4 - NearLimit);
        var crisp = (r2 - 6) & (2 - r2) & (r0 - 3) & (r1 - 3) & (r3 - 3) & (r4 - 3);
        return (strict | near | crisp) < 0;

        static int Abs(int value)
        {
            var sign = value >> 31;
            return (value ^ sign) - sign;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int TrailingZeroCount(ulong value)
    {
#if NET8_0_OR_GREATER
        return BitOperations.TrailingZeroCount(value);
#else
        // The lowest set bit times a de Bruijn sequence puts a distinct pattern in the top six bits
        return DeBruijnPositions[(int)(((value & (0 - value)) * 0x03F79D71B4CB0A89ul) >> 58)];
#endif
    }

#if !NET8_0_OR_GREATER
    private static ReadOnlySpan<byte> DeBruijnPositions =>
    [
        0, 1, 48, 2, 57, 49, 28, 3, 61, 58, 50, 42, 38, 29, 17, 4,
        62, 55, 59, 36, 53, 51, 43, 22, 45, 39, 33, 30, 24, 18, 12, 5,
        63, 47, 56, 27, 60, 41, 37, 16, 54, 35, 52, 21, 44, 32, 23, 11,
        46, 26, 40, 15, 34, 20, 31, 10, 25, 14, 19, 9, 13, 8, 7, 6,
    ];
#endif
}
