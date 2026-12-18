#if NET8_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

namespace FeatherQR.Internals.ImageDecoders;

internal static partial class FinderPatternFinder
{
    /// <summary>
    /// The dark runs of a row: where each starts into <paramref name="starts"/>, the pixel after each into <paramref name="ends"/>. A run reaching the end of the row ends at the row's length.
    /// </summary>
    /// <returns>The number of dark runs.</returns>
    /// <remarks>
    /// Ends are exclusive: run k is ends[k] - starts[k] pixels long, and the light gap after it is starts[k + 1] - ends[k].
    /// Both spans need room for <see cref="EdgeRunCapacity"/> runs, and the row has to be shorter than <see cref="EdgeListWidthLimit"/>: positions are stored in sixteen bits.
    /// </remarks>
    // Inlined into the row kernel it gives back most of what it saves, so it stays a call
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static int ExtractRowEdges(ReadOnlySpan<byte> row, byte threshold, Span<short> starts, Span<short> ends)
    {
        // Edges come from a word of 64 dark bits and the same word one pixel later. The word is used at once and never stored,
        // so there is no mask buffer to clear, write and read back.
        //      previous = (word << 1) | carry      bit i = pixel x + i - 1 is dark. The carry is the last pixel of the word before,
        //                                          so a run is followed across words. It begins at 0: a row that starts dark starts a run at 0.
        //      rising   = word & ~previous         dark, and the pixel before it light: a run starts here
        //      falling  = ~word & previous         light, and the pixel before it dark: a run ended just before here
        //
        //    pixels    0 0 1 1 1 0 0 0 1 1 1 1 1 1 1 1 1 0 0 0 1 1 1 0 0 1 1 0 0 0 0 0      (1 = dark)
        //    rising        ^           ^                       ^         ^                  starts 2, 8, 20, 25
        //    falling             ^                       ^           ^       ^              ends   5, 17, 23, 27
        //
        // Starts and ends go to their own arrays: a window is three consecutive starts and ends, so six loads give a step of
        // windows. Taking every edge from one set (word ^ previous) and dealing them out to the two arrays is no faster,
        // because every edge then pays for working out where it goes.
        //
        // Most words of a photograph hold no edge, and the rest a few. A loop that takes one edge a turn
        // mispredicts its exit on nearly every word that has one, so a word with an edge has its first four of each kind written
        // without a branch, and only a fifth loops. A position written for an edge the word does not have is past the count,
        // and the next word writes over it. The two kinds are two chains of bit clears, which overlap.
        //
        // Dithering, a 1-bit scan and fine noise have an edge at nearly every other pixel, twenty or thirty a word, and the loop
        // then takes most of them one at a time. A word with more than sixteen edges is written a byte of its bits at a time instead:
        // a table holds the positions of each byte's set bits, eight are stored whatever the count, and the next byte's go after
        // the count. Sixteen stores a word, with no branch, however many edges it holds.
        //
        //    rising byte k   0b0100_1001              bits 0, 3, 6
        //    table           0 3 6 . . . . .          positions in the byte, the rest unused
        //    stored          x+8k+0, x+8k+3, x+8k+6, then five past the count, which the next byte writes over
        //
        // A run that reaches the end of the row still needs its end. In a last word that is not full the bits past the row are 0,
        // so the end falls out as the falling edge at the row's length. When the length is a multiple of 64 no word holds that bit,
        // and the carry left after the loop says the run is still open.
        //
        // The worst case for the two arrays is a row that alternates every pixel: (length + 1) / 2 runs.

        var width = row.Length;
        if (width >= EdgeListWidthLimit || starts.Length < EdgeRunCapacity(width) || ends.Length < EdgeRunCapacity(width))
            throw new ArgumentException($"A row of {width} needs {EdgeRunCapacity(width)} starts and ends and has to be shorter than {EdgeListWidthLimit}");

        ref var pixels = ref MemoryMarshal.GetReference(row);
        ref var start = ref MemoryMarshal.GetReference(starts);
        ref var end = ref MemoryMarshal.GetReference(ends);
        nint startCount = 0;
        nint endCount = 0;
        var carry = 0ul;

        for (var x = 0; x < width; x += 64)
        {
            var word = DarkWord(ref pixels, x, width, threshold);

            var previous = (word << 1) | carry;
            carry = word >> 63;
            var rising = word & ~previous;
            var falling = ~word & previous;
            if ((rising | falling) == 0)
                continue;

            // Lowest set bit first, so positions come out in row order
            var risingCount = BitOperations.PopCount(rising);
            var fallingCount = BitOperations.PopCount(falling);
            if (risingCount + fallingCount > DenseWordEdges)
            {
                WriteDenseEdges(rising, x, ref Unsafe.Add(ref start, startCount));
                WriteDenseEdges(falling, x, ref Unsafe.Add(ref end, endCount));
                startCount += risingCount;
                endCount += fallingCount;
                continue;
            }
            Unsafe.Add(ref start, startCount) = (short)(x + BitOperations.TrailingZeroCount(rising));
            Unsafe.Add(ref end, endCount) = (short)(x + BitOperations.TrailingZeroCount(falling));
            rising &= rising - 1;
            falling &= falling - 1;
            Unsafe.Add(ref start, startCount + 1) = (short)(x + BitOperations.TrailingZeroCount(rising));
            Unsafe.Add(ref end, endCount + 1) = (short)(x + BitOperations.TrailingZeroCount(falling));
            rising &= rising - 1;
            falling &= falling - 1;
            Unsafe.Add(ref start, startCount + 2) = (short)(x + BitOperations.TrailingZeroCount(rising));
            Unsafe.Add(ref end, endCount + 2) = (short)(x + BitOperations.TrailingZeroCount(falling));
            rising &= rising - 1;
            falling &= falling - 1;
            Unsafe.Add(ref start, startCount + 3) = (short)(x + BitOperations.TrailingZeroCount(rising));
            Unsafe.Add(ref end, endCount + 3) = (short)(x + BitOperations.TrailingZeroCount(falling));
            rising &= rising - 1;
            falling &= falling - 1;
            for (var next = startCount + 4; rising != 0; next++)
            {
                Unsafe.Add(ref start, next) = (short)(x + BitOperations.TrailingZeroCount(rising));
                rising &= rising - 1;
            }
            for (var next = endCount + 4; falling != 0; next++)
            {
                Unsafe.Add(ref end, next) = (short)(x + BitOperations.TrailingZeroCount(falling));
                falling &= falling - 1;
            }
            startCount += risingCount;
            endCount += fallingCount;
        }
        if (carry != 0)
            Unsafe.Add(ref end, endCount++) = (short)width;

        return (int)endCount;
    }

    /// <summary>Edges in a word past which <see cref="WriteDenseEdges"/> writes them: below it the branch-free four and the loop are faster. A symbol of three pixels a module has about ten a word.</summary>
    private const int DenseWordEdges = 16;

    /// <summary>
    /// Writes the positions of the set bits of <paramref name="bits"/>, plus <paramref name="x"/>, in order from <paramref name="destination"/> on, eight a byte from <see cref="BytePositions"/>.
    /// Up to eight positions past the last are written too.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteDenseEdges(ulong bits, int x, ref short destination)
    {
        ref var table = ref MemoryMarshal.GetReference(BytePositions);
        nint written = 0;
        for (var k = 0; k < 8; k++)
        {
            var b = (int)(bits >> (8 * k)) & 0xFF;
            var positions = Vector128.WidenLower(Vector128.CreateScalarUnsafe(Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref table, 8 * b))).AsByte());
            (positions + Vector128.Create((ushort)(x + 8 * k))).AsInt16().StoreUnsafe(ref Unsafe.Add(ref destination, written));
            written += BitOperations.PopCount((uint)b);
        }
    }

    /// <summary>For each byte value, the positions of its set bits in ascending order, eight bytes an entry and the rest 0.</summary>
    private static ReadOnlySpan<byte> BytePositions => [
        0, 0, 0, 0, 0, 0, 0, 0,  0, 0, 0, 0, 0, 0, 0, 0,  1, 0, 0, 0, 0, 0, 0, 0,  0, 1, 0, 0, 0, 0, 0, 0,
        2, 0, 0, 0, 0, 0, 0, 0,  0, 2, 0, 0, 0, 0, 0, 0,  1, 2, 0, 0, 0, 0, 0, 0,  0, 1, 2, 0, 0, 0, 0, 0,
        3, 0, 0, 0, 0, 0, 0, 0,  0, 3, 0, 0, 0, 0, 0, 0,  1, 3, 0, 0, 0, 0, 0, 0,  0, 1, 3, 0, 0, 0, 0, 0,
        2, 3, 0, 0, 0, 0, 0, 0,  0, 2, 3, 0, 0, 0, 0, 0,  1, 2, 3, 0, 0, 0, 0, 0,  0, 1, 2, 3, 0, 0, 0, 0,
        4, 0, 0, 0, 0, 0, 0, 0,  0, 4, 0, 0, 0, 0, 0, 0,  1, 4, 0, 0, 0, 0, 0, 0,  0, 1, 4, 0, 0, 0, 0, 0,
        2, 4, 0, 0, 0, 0, 0, 0,  0, 2, 4, 0, 0, 0, 0, 0,  1, 2, 4, 0, 0, 0, 0, 0,  0, 1, 2, 4, 0, 0, 0, 0,
        3, 4, 0, 0, 0, 0, 0, 0,  0, 3, 4, 0, 0, 0, 0, 0,  1, 3, 4, 0, 0, 0, 0, 0,  0, 1, 3, 4, 0, 0, 0, 0,
        2, 3, 4, 0, 0, 0, 0, 0,  0, 2, 3, 4, 0, 0, 0, 0,  1, 2, 3, 4, 0, 0, 0, 0,  0, 1, 2, 3, 4, 0, 0, 0,
        5, 0, 0, 0, 0, 0, 0, 0,  0, 5, 0, 0, 0, 0, 0, 0,  1, 5, 0, 0, 0, 0, 0, 0,  0, 1, 5, 0, 0, 0, 0, 0,
        2, 5, 0, 0, 0, 0, 0, 0,  0, 2, 5, 0, 0, 0, 0, 0,  1, 2, 5, 0, 0, 0, 0, 0,  0, 1, 2, 5, 0, 0, 0, 0,
        3, 5, 0, 0, 0, 0, 0, 0,  0, 3, 5, 0, 0, 0, 0, 0,  1, 3, 5, 0, 0, 0, 0, 0,  0, 1, 3, 5, 0, 0, 0, 0,
        2, 3, 5, 0, 0, 0, 0, 0,  0, 2, 3, 5, 0, 0, 0, 0,  1, 2, 3, 5, 0, 0, 0, 0,  0, 1, 2, 3, 5, 0, 0, 0,
        4, 5, 0, 0, 0, 0, 0, 0,  0, 4, 5, 0, 0, 0, 0, 0,  1, 4, 5, 0, 0, 0, 0, 0,  0, 1, 4, 5, 0, 0, 0, 0,
        2, 4, 5, 0, 0, 0, 0, 0,  0, 2, 4, 5, 0, 0, 0, 0,  1, 2, 4, 5, 0, 0, 0, 0,  0, 1, 2, 4, 5, 0, 0, 0,
        3, 4, 5, 0, 0, 0, 0, 0,  0, 3, 4, 5, 0, 0, 0, 0,  1, 3, 4, 5, 0, 0, 0, 0,  0, 1, 3, 4, 5, 0, 0, 0,
        2, 3, 4, 5, 0, 0, 0, 0,  0, 2, 3, 4, 5, 0, 0, 0,  1, 2, 3, 4, 5, 0, 0, 0,  0, 1, 2, 3, 4, 5, 0, 0,
        6, 0, 0, 0, 0, 0, 0, 0,  0, 6, 0, 0, 0, 0, 0, 0,  1, 6, 0, 0, 0, 0, 0, 0,  0, 1, 6, 0, 0, 0, 0, 0,
        2, 6, 0, 0, 0, 0, 0, 0,  0, 2, 6, 0, 0, 0, 0, 0,  1, 2, 6, 0, 0, 0, 0, 0,  0, 1, 2, 6, 0, 0, 0, 0,
        3, 6, 0, 0, 0, 0, 0, 0,  0, 3, 6, 0, 0, 0, 0, 0,  1, 3, 6, 0, 0, 0, 0, 0,  0, 1, 3, 6, 0, 0, 0, 0,
        2, 3, 6, 0, 0, 0, 0, 0,  0, 2, 3, 6, 0, 0, 0, 0,  1, 2, 3, 6, 0, 0, 0, 0,  0, 1, 2, 3, 6, 0, 0, 0,
        4, 6, 0, 0, 0, 0, 0, 0,  0, 4, 6, 0, 0, 0, 0, 0,  1, 4, 6, 0, 0, 0, 0, 0,  0, 1, 4, 6, 0, 0, 0, 0,
        2, 4, 6, 0, 0, 0, 0, 0,  0, 2, 4, 6, 0, 0, 0, 0,  1, 2, 4, 6, 0, 0, 0, 0,  0, 1, 2, 4, 6, 0, 0, 0,
        3, 4, 6, 0, 0, 0, 0, 0,  0, 3, 4, 6, 0, 0, 0, 0,  1, 3, 4, 6, 0, 0, 0, 0,  0, 1, 3, 4, 6, 0, 0, 0,
        2, 3, 4, 6, 0, 0, 0, 0,  0, 2, 3, 4, 6, 0, 0, 0,  1, 2, 3, 4, 6, 0, 0, 0,  0, 1, 2, 3, 4, 6, 0, 0,
        5, 6, 0, 0, 0, 0, 0, 0,  0, 5, 6, 0, 0, 0, 0, 0,  1, 5, 6, 0, 0, 0, 0, 0,  0, 1, 5, 6, 0, 0, 0, 0,
        2, 5, 6, 0, 0, 0, 0, 0,  0, 2, 5, 6, 0, 0, 0, 0,  1, 2, 5, 6, 0, 0, 0, 0,  0, 1, 2, 5, 6, 0, 0, 0,
        3, 5, 6, 0, 0, 0, 0, 0,  0, 3, 5, 6, 0, 0, 0, 0,  1, 3, 5, 6, 0, 0, 0, 0,  0, 1, 3, 5, 6, 0, 0, 0,
        2, 3, 5, 6, 0, 0, 0, 0,  0, 2, 3, 5, 6, 0, 0, 0,  1, 2, 3, 5, 6, 0, 0, 0,  0, 1, 2, 3, 5, 6, 0, 0,
        4, 5, 6, 0, 0, 0, 0, 0,  0, 4, 5, 6, 0, 0, 0, 0,  1, 4, 5, 6, 0, 0, 0, 0,  0, 1, 4, 5, 6, 0, 0, 0,
        2, 4, 5, 6, 0, 0, 0, 0,  0, 2, 4, 5, 6, 0, 0, 0,  1, 2, 4, 5, 6, 0, 0, 0,  0, 1, 2, 4, 5, 6, 0, 0,
        3, 4, 5, 6, 0, 0, 0, 0,  0, 3, 4, 5, 6, 0, 0, 0,  1, 3, 4, 5, 6, 0, 0, 0,  0, 1, 3, 4, 5, 6, 0, 0,
        2, 3, 4, 5, 6, 0, 0, 0,  0, 2, 3, 4, 5, 6, 0, 0,  1, 2, 3, 4, 5, 6, 0, 0,  0, 1, 2, 3, 4, 5, 6, 0,
        7, 0, 0, 0, 0, 0, 0, 0,  0, 7, 0, 0, 0, 0, 0, 0,  1, 7, 0, 0, 0, 0, 0, 0,  0, 1, 7, 0, 0, 0, 0, 0,
        2, 7, 0, 0, 0, 0, 0, 0,  0, 2, 7, 0, 0, 0, 0, 0,  1, 2, 7, 0, 0, 0, 0, 0,  0, 1, 2, 7, 0, 0, 0, 0,
        3, 7, 0, 0, 0, 0, 0, 0,  0, 3, 7, 0, 0, 0, 0, 0,  1, 3, 7, 0, 0, 0, 0, 0,  0, 1, 3, 7, 0, 0, 0, 0,
        2, 3, 7, 0, 0, 0, 0, 0,  0, 2, 3, 7, 0, 0, 0, 0,  1, 2, 3, 7, 0, 0, 0, 0,  0, 1, 2, 3, 7, 0, 0, 0,
        4, 7, 0, 0, 0, 0, 0, 0,  0, 4, 7, 0, 0, 0, 0, 0,  1, 4, 7, 0, 0, 0, 0, 0,  0, 1, 4, 7, 0, 0, 0, 0,
        2, 4, 7, 0, 0, 0, 0, 0,  0, 2, 4, 7, 0, 0, 0, 0,  1, 2, 4, 7, 0, 0, 0, 0,  0, 1, 2, 4, 7, 0, 0, 0,
        3, 4, 7, 0, 0, 0, 0, 0,  0, 3, 4, 7, 0, 0, 0, 0,  1, 3, 4, 7, 0, 0, 0, 0,  0, 1, 3, 4, 7, 0, 0, 0,
        2, 3, 4, 7, 0, 0, 0, 0,  0, 2, 3, 4, 7, 0, 0, 0,  1, 2, 3, 4, 7, 0, 0, 0,  0, 1, 2, 3, 4, 7, 0, 0,
        5, 7, 0, 0, 0, 0, 0, 0,  0, 5, 7, 0, 0, 0, 0, 0,  1, 5, 7, 0, 0, 0, 0, 0,  0, 1, 5, 7, 0, 0, 0, 0,
        2, 5, 7, 0, 0, 0, 0, 0,  0, 2, 5, 7, 0, 0, 0, 0,  1, 2, 5, 7, 0, 0, 0, 0,  0, 1, 2, 5, 7, 0, 0, 0,
        3, 5, 7, 0, 0, 0, 0, 0,  0, 3, 5, 7, 0, 0, 0, 0,  1, 3, 5, 7, 0, 0, 0, 0,  0, 1, 3, 5, 7, 0, 0, 0,
        2, 3, 5, 7, 0, 0, 0, 0,  0, 2, 3, 5, 7, 0, 0, 0,  1, 2, 3, 5, 7, 0, 0, 0,  0, 1, 2, 3, 5, 7, 0, 0,
        4, 5, 7, 0, 0, 0, 0, 0,  0, 4, 5, 7, 0, 0, 0, 0,  1, 4, 5, 7, 0, 0, 0, 0,  0, 1, 4, 5, 7, 0, 0, 0,
        2, 4, 5, 7, 0, 0, 0, 0,  0, 2, 4, 5, 7, 0, 0, 0,  1, 2, 4, 5, 7, 0, 0, 0,  0, 1, 2, 4, 5, 7, 0, 0,
        3, 4, 5, 7, 0, 0, 0, 0,  0, 3, 4, 5, 7, 0, 0, 0,  1, 3, 4, 5, 7, 0, 0, 0,  0, 1, 3, 4, 5, 7, 0, 0,
        2, 3, 4, 5, 7, 0, 0, 0,  0, 2, 3, 4, 5, 7, 0, 0,  1, 2, 3, 4, 5, 7, 0, 0,  0, 1, 2, 3, 4, 5, 7, 0,
        6, 7, 0, 0, 0, 0, 0, 0,  0, 6, 7, 0, 0, 0, 0, 0,  1, 6, 7, 0, 0, 0, 0, 0,  0, 1, 6, 7, 0, 0, 0, 0,
        2, 6, 7, 0, 0, 0, 0, 0,  0, 2, 6, 7, 0, 0, 0, 0,  1, 2, 6, 7, 0, 0, 0, 0,  0, 1, 2, 6, 7, 0, 0, 0,
        3, 6, 7, 0, 0, 0, 0, 0,  0, 3, 6, 7, 0, 0, 0, 0,  1, 3, 6, 7, 0, 0, 0, 0,  0, 1, 3, 6, 7, 0, 0, 0,
        2, 3, 6, 7, 0, 0, 0, 0,  0, 2, 3, 6, 7, 0, 0, 0,  1, 2, 3, 6, 7, 0, 0, 0,  0, 1, 2, 3, 6, 7, 0, 0,
        4, 6, 7, 0, 0, 0, 0, 0,  0, 4, 6, 7, 0, 0, 0, 0,  1, 4, 6, 7, 0, 0, 0, 0,  0, 1, 4, 6, 7, 0, 0, 0,
        2, 4, 6, 7, 0, 0, 0, 0,  0, 2, 4, 6, 7, 0, 0, 0,  1, 2, 4, 6, 7, 0, 0, 0,  0, 1, 2, 4, 6, 7, 0, 0,
        3, 4, 6, 7, 0, 0, 0, 0,  0, 3, 4, 6, 7, 0, 0, 0,  1, 3, 4, 6, 7, 0, 0, 0,  0, 1, 3, 4, 6, 7, 0, 0,
        2, 3, 4, 6, 7, 0, 0, 0,  0, 2, 3, 4, 6, 7, 0, 0,  1, 2, 3, 4, 6, 7, 0, 0,  0, 1, 2, 3, 4, 6, 7, 0,
        5, 6, 7, 0, 0, 0, 0, 0,  0, 5, 6, 7, 0, 0, 0, 0,  1, 5, 6, 7, 0, 0, 0, 0,  0, 1, 5, 6, 7, 0, 0, 0,
        2, 5, 6, 7, 0, 0, 0, 0,  0, 2, 5, 6, 7, 0, 0, 0,  1, 2, 5, 6, 7, 0, 0, 0,  0, 1, 2, 5, 6, 7, 0, 0,
        3, 5, 6, 7, 0, 0, 0, 0,  0, 3, 5, 6, 7, 0, 0, 0,  1, 3, 5, 6, 7, 0, 0, 0,  0, 1, 3, 5, 6, 7, 0, 0,
        2, 3, 5, 6, 7, 0, 0, 0,  0, 2, 3, 5, 6, 7, 0, 0,  1, 2, 3, 5, 6, 7, 0, 0,  0, 1, 2, 3, 5, 6, 7, 0,
        4, 5, 6, 7, 0, 0, 0, 0,  0, 4, 5, 6, 7, 0, 0, 0,  1, 4, 5, 6, 7, 0, 0, 0,  0, 1, 4, 5, 6, 7, 0, 0,
        2, 4, 5, 6, 7, 0, 0, 0,  0, 2, 4, 5, 6, 7, 0, 0,  1, 2, 4, 5, 6, 7, 0, 0,  0, 1, 2, 4, 5, 6, 7, 0,
        3, 4, 5, 6, 7, 0, 0, 0,  0, 3, 4, 5, 6, 7, 0, 0,  1, 3, 4, 5, 6, 7, 0, 0,  0, 1, 3, 4, 5, 6, 7, 0,
        2, 3, 4, 5, 6, 7, 0, 0,  0, 2, 3, 4, 5, 6, 7, 0,  1, 2, 3, 4, 5, 6, 7, 0,  0, 1, 2, 3, 4, 5, 6, 7,
    ];

    /// <summary>Bit i set where pixel x + i is dark, for the 64 pixels at <paramref name="x"/>. Bits past the row stay 0.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong DarkWord(ref byte pixels, int x, int width, byte threshold)
    {
        // How 64 pixels become one word, bit i set where pixel x + i is dark, that is v < threshold as unsigned bytes.
        //
        // x64: there is no unsigned byte compare below AVX-512, and min(v, t - 1) == v says the same thing: v is below t exactly
        //      when clamping it to t - 1 changes nothing. Two 32-byte compares give the two halves of the word as their sign
        //      bits, one movemask each, and the high half is shifted up by 32.
        //
        // ARM64: byte-lane LessThan is the unsigned compare (cmhi), but there is no movemask, so the word is folded out of the
        //      compare masks. Each of the four 16-lane masks is ANDed with the weights 1, 2, 4, ..., 128, 1, 2, ..., 128, so a dark
        //      lane holds the bit its pixel has inside its byte of the word. Three pairwise adds then merge neighbouring lanes,
        //      64 to 32 to 16 to 8 bytes. A lane pair never shares a bit, so no add carries:
        //
        //        pixels    0 1 2 3 4 5 6 7 | 8 .. 15 | 16 .. 31 | 32 .. 63       four compares, a weight kept where dark
        //        add 1     (0+1) (2+3) (4+5) (6+7) (8+9) ...                       32 bytes, two pixels' bits each
        //        add 2     (0..3) (4..7) (8..11) ...                               16 bytes, four pixels' bits each
        //        add 3     (0..7) (8..15) ... (56..63)                              8 bytes: the word, low byte first
        //
        //      The third add pairs the vector with itself, so its low 64 bits are the word and the high 64 a copy.
        //
        // Other 128-bit targets (x64 without AVX, WebAssembly): four 16-byte compares, a movemask each, shifted into place.
        //
        // The last word of a row is partial: what is left is taken a vector at a time where a vector fits, then pixel by pixel,
        // and the bits past the row stay 0, which is what lets a run that reaches the end of the row end there.
        //
        // At a threshold of 0 nothing is dark. The x64 identity would say the opposite, t - 1 wraps to 255, so it is answered first.
        if (threshold == 0)
            return 0;

        if (Vector256.IsHardwareAccelerated)
        {
            // x64: the min identity, two halves
            var thresholdMinus1 = Vector256.Create((byte)(threshold - 1));
            if (x + 64 <= width)
            {
                var low = Vector256.LoadUnsafe(ref pixels, (nuint)x);
                var high = Vector256.LoadUnsafe(ref pixels, (nuint)x + 32);
                return Vector256.Equals(Vector256.Min(low, thresholdMinus1), low).ExtractMostSignificantBits()
                    | (ulong)Vector256.Equals(Vector256.Min(high, thresholdMinus1), high).ExtractMostSignificantBits() << 32;
            }

            // The last, partial word: one more vector if 32 pixels are left, then pixel by pixel
            ulong word = 0;
            var i = x;
            if (i + 32 <= width)
            {
                var low = Vector256.LoadUnsafe(ref pixels, (nuint)i);
                word = Vector256.Equals(Vector256.Min(low, thresholdMinus1), low).ExtractMostSignificantBits();
                i += 32;
            }
            for (; i < width; i++)
            {
                if (Unsafe.Add(ref pixels, i) < threshold)
                    word |= 1ul << (i - x);
            }
            return word;
        }
        else
        {
            var thr = Vector128.Create(threshold);
            if (x + 64 <= width)
            {
                if (AdvSimd.Arm64.IsSupported)
                {
                    // ARM64: the fold
                    var d0 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)x), thr) & NeonBitWeights;
                    var d1 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)(x + 16)), thr) & NeonBitWeights;
                    var d2 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)(x + 32)), thr) & NeonBitWeights;
                    var d3 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)(x + 48)), thr) & NeonBitWeights;
                    var s = AdvSimd.Arm64.AddPairwise(AdvSimd.Arm64.AddPairwise(d0, d1), AdvSimd.Arm64.AddPairwise(d2, d3));
                    s = AdvSimd.Arm64.AddPairwise(s, s);
                    return s.AsUInt64().ToScalar();
                }

                // 128-bit vectors elsewhere: a movemask each 16 pixels
                ulong m0 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)x), thr).ExtractMostSignificantBits();
                ulong m1 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)(x + 16)), thr).ExtractMostSignificantBits();
                ulong m2 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)(x + 32)), thr).ExtractMostSignificantBits();
                ulong m3 = Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)(x + 48)), thr).ExtractMostSignificantBits();
                return m0 | m1 << 16 | m2 << 32 | m3 << 48;
            }

            // The last, partial word: 16 pixels at a time, then pixel by pixel
            ulong word = 0;
            var i = x;
            for (; i + 16 <= width; i += 16)
                word |= (ulong)Vector128.LessThan(Vector128.LoadUnsafe(ref pixels, (nuint)i), thr).ExtractMostSignificantBits() << (i - x);
            for (; i < width; i++)
            {
                if (Unsafe.Add(ref pixels, i) < threshold)
                    word |= 1ul << (i - x);
            }
            return word;
        }
    }

    /// <summary>
    /// The three integer checks on the <see cref="ClassifyWindowLanes"/> windows that begin at dark runs <paramref name="k"/> on: one bit a window in each result.
    /// </summary>
    /// <remarks>
    /// Window j is runs starts[j]..ends[j], ends[j]..starts[j + 1], starts[j + 1]..ends[j + 1], ends[j + 1]..starts[j + 2], starts[j + 2]..ends[j + 2]. Two more starts and ends than lanes are read from <paramref name="k"/> on, whatever they hold.
    /// <paramref name="strict"/> is <see cref="IsFinderRatio(int, int, int, int, int)"/>, <paramref name="near"/> is <see cref="IsNearFinderRatio"/>, <paramref name="crisp"/> is <see cref="IsSmallCrispFinderRuns"/>, for runs below <see cref="EdgeListWidthLimit"/> in total.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ClassifyWindows(ref short starts, ref short ends, nuint k, out uint strict, out uint near, out uint crisp)
    {
        if (!Vector256.IsHardwareAccelerated)
        {
            ClassifyWindows8(ref starts, ref ends, k, out var strictLanes, out var nearLanes, out var crispLanes);
            strict = LaneBits(strictLanes);
            near = LaneBits(nearLanes);
            crisp = LaneBits(crispLanes);
            return;
        }
        ClassifyWindows16(ref starts, ref ends, k, out strict, out near, out crisp);
    }

    private static readonly Vector64<byte> LaneWeights8 = Vector64.Create((byte)1, 2, 4, 8, 16, 32, 64, 128);

    /// <summary>Eight verdict lanes (0 or all bits) to eight bits, bit j for lane j.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint LaneBits(Vector128<short> lanes)
    {
        // ExtractMostSignificantBits is one instruction on x64 and a sequence on ARM64, where three instructions do the same
        // for lanes that are 0 or all bits: narrow each short to its low byte (0x00 or 0xFF), keep one bit a lane with the
        // weights 1, 2, 4, ..., 128, and add the eight bytes across. No two lanes keep the same bit, so the sum is the mask
        // and never carries.
        //
        //   lanes      -1    0    0   -1   -1    0    0    0
        //   narrowed   FF   00   00   FF   FF   00   00   00
        //   weighted    1    0    0    8   16    0    0    0      sum 25 = 0b00011001: lanes 0, 3 and 4
        if (AdvSimd.Arm64.IsSupported)
            return AdvSimd.Arm64.AddAcross(AdvSimd.ExtractNarrowingLower(lanes).AsByte() & LaneWeights8).ToScalar();
        return lanes.ExtractMostSignificantBits();
    }

    /// <summary>One bit for each window of a step that is short enough for <see cref="CertainRefusals"/> to read, the first at <paramref name="starts"/> and <paramref name="ends"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint ShortWindows(ref short starts, ref short ends)
        => Vector256.IsHardwareAccelerated ? ShortWindows16(ref starts, ref ends) : LaneBits(ShortWindows8(ref starts, ref ends));

    private static bool ScanRowEdges(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, int y, Span<short> edges, Span<FinderPattern> candidates, ref int candidateCount)
    {
        var half = EdgeHalfLength(width);
        if (edges.Length < 2 * half || (uint)y >= (uint)height || (long)width * height > luminance.Length)
            throw new ArgumentException($"Edge buffer of {edges.Length} for a row of {width}, or row {y} outside the {width} x {height} image");

        //   starts   s0   s1   s2   s3 ...      window k is dark runs k, k + 1 and k + 2 and the two gaps between:
        //   ends     e0   e1   e2   e3 ...      e[k] - s[k], s[k+1] - e[k], e[k+1] - s[k+1], s[k+2] - e[k+1], e[k+2] - s[k+2]
        //
        // The near-miss bits are masked off while the grey levels are off, because the mask walk skips that check then.
        // Only flagged windows run scalar code, in row order, through the follow-ups the mask walk runs.
        var endCount = ExtractRowEdges(luminance.Slice(y * width, width), threshold, edges.Slice(0, half), edges.Slice(half, half));
        ref var starts = ref MemoryMarshal.GetReference(edges);
        ref var ends = ref Unsafe.Add(ref starts, half);

        // A window is judged where the mask walk judges it: at the end of its third dark run
        var windows = endCount - 2;
        if (windows <= 0)
            return false;

        var lanes = ClassifyWindowLanes;
        var allLanes = (1u << lanes) - 1;
        var greyOn = grey.IsEnabled ? allLanes : 0u;

        ref var pixels = ref MemoryMarshal.GetReference(luminance);
        Span<int> runs = stackalloc int[5];
        var hit = false;
        for (var k = 0; k < windows; k += lanes)
        {
            // Lanes past the last window hold whatever the buffer held
            var live = k + lanes > windows ? (1u << (windows - k)) - 1 : allLanes;
            uint strictBits, nearBits, crispBits;
            if (Vector256.IsHardwareAccelerated)
            {
                ClassifyWindows16(ref starts, ref ends, (nuint)k, out strictBits, out nearBits, out crispBits);
            }
            else
            {
                // Nearly every step flags nothing, and on ARM64 lanes become bits by a sequence: one for the OR of the three first
                ClassifyWindows8(ref starts, ref ends, (nuint)k, out var strictLanes, out var nearLanes, out var crispLanes);
                if ((LaneBits(strictLanes | nearLanes | crispLanes) & live) == 0)
                    continue;
                strictBits = LaneBits(strictLanes);
                nearBits = LaneBits(nearLanes);
                crispBits = LaneBits(crispLanes);
            }
            strictBits &= live;
            nearBits &= live & greyOn;
            crispBits &= live;
            var flagged = strictBits | nearBits | crispBits;
            if (flagged == 0)
                continue;
            var shortStrict = strictBits & ShortWindows(ref Unsafe.Add(ref starts, k), ref Unsafe.Add(ref ends, k));
            var crispOnly = crispBits & ~strictBits & ~nearBits;
            if ((shortStrict | crispOnly) != 0)
                flagged &= ~CertainRefusals(ref pixels, width, height, threshold, grey.IsEnabled, ref Unsafe.Add(ref starts, k), ref Unsafe.Add(ref ends, k), y, shortStrict, crispOnly);
            while (flagged != 0)
            {
                var lane = BitOperations.TrailingZeroCount(flagged);
                flagged &= flagged - 1;
                ref var windowStarts = ref Unsafe.Add(ref starts, k + lane);
                ref var windowEnds = ref Unsafe.Add(ref ends, k + lane);
                var q0 = windowEnds - windowStarts;
                var q1 = Unsafe.Add(ref windowStarts, 1) - windowEnds;
                var q2 = Unsafe.Add(ref windowEnds, 1) - Unsafe.Add(ref windowStarts, 1);
                var q3 = Unsafe.Add(ref windowStarts, 2) - Unsafe.Add(ref windowEnds, 1);
                var q4 = Unsafe.Add(ref windowEnds, 2) - Unsafe.Add(ref windowStarts, 2);
                int end = Unsafe.Add(ref windowEnds, 2);

                // The order of the mask walk's condition: strict, else the grey second look on a near miss, else small crisp runs a neighbouring row repeats
                var bit = 1u << lane;
                if ((strictBits & bit) != 0
                    || ((nearBits & bit) != 0 && IsFinderRatioByCoverage(luminance, width, height, grey, q0, q1, q2, q3, q4, end, y, 1, 0))
                    || ((crispBits & bit) != 0 && IsRepeatedNearFinderRatio(luminance, width, height, threshold, q0, q1, q2, q3, q4, end, y)))
                {
                    runs[0] = q0;
                    runs[1] = q1;
                    runs[2] = q2;
                    runs[3] = q3;
                    runs[4] = q4;
                    hit |= TryAddCandidate(luminance, width, height, threshold, grey, runs, end, y, referenceWalk: false, candidates, ref candidateCount);
                }
            }
        }
        return hit;
    }
}
#endif
