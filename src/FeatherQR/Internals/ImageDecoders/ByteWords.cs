using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Eight pixels in one 64-bit word, for the scalar forms of the image kernels: byte i of a word is the pixel at offset i.
/// </summary>
internal static class ByteWords
{
    /// <summary>The top bit of every byte.</summary>
    internal const ulong High = 0x8080808080808080ul;

    /// <summary>One in every byte. A byte value times this fills the word with it.</summary>
    internal const ulong Ones = 0x0101010101010101ul;

    /// <summary>The eight bytes at <paramref name="source"/>, the first in the low byte.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong Read(ref byte source)
    {
        var word = Unsafe.ReadUnaligned<ulong>(ref source);
        return BitConverter.IsLittleEndian ? word : BinaryPrimitives.ReverseEndianness(word);
    }

    /// <summary>Writes the word's eight bytes at <paramref name="destination"/>, the low byte first.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Write(ref byte destination, ulong word)
        => Unsafe.WriteUnaligned(ref destination, BitConverter.IsLittleEndian ? word : BinaryPrimitives.ReverseEndianness(word));

    /// <summary>The top bit of byte i set where byte i of <paramref name="left"/> is below byte i of <paramref name="right"/>, as unsigned bytes. Every other bit is 0.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong LessThan(ulong left, ulong right)
    {
        // lowAtLeast: (l | 0x80) - (r & 0x7F) in each byte never borrows from the next, and its top bit says l's low seven bits are at least r's.
        // Where the top bits differ, l < r exactly when r has it. Where they agree, when l's low bits are not at least r's.
        var lowAtLeast = (left | High) - (right & ~High);
        return ((~left & right) | (~(left ^ right) & ~lowAtLeast)) & High;
    }

    /// <summary>The addend <see cref="Below"/> compares with <paramref name="threshold"/> by.</summary>
    internal static ulong BelowAddend(byte threshold) => (ulong)(128 - (threshold & 0x7F)) * Ones;

    /// <summary>
    /// The top bit of byte i set where byte i of <paramref name="pixels"/> is below one threshold, as <see cref="LessThan"/> gives it against that threshold in every byte, in fewer steps.
    /// <paramref name="addend"/> is <see cref="BelowAddend"/> of the threshold and <paramref name="upperHalf"/> whether it is 128 or more.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong Below(ulong pixels, ulong addend, bool upperHalf)
    {
        // Each byte's low seven bits plus 128 - (t & 0x7F) never carry out of the byte, and set its top bit exactly when they are at least t & 0x7F.
        // Under 128 a pixel is below t when its top bit is clear and its low bits are below t. From 128 on, when its top bit is clear or its low bits are below t - 128.
        var low = (pixels & ~High) + addend;
        return (upperHalf ? ~(low & pixels) : ~(low | pixels)) & High;
    }

    /// <summary>Each byte all ones where its top bit is set in <paramref name="topBits"/>, 0 elsewhere. <paramref name="topBits"/> has no other bit set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong Spread(ulong topBits) => (topBits >> 7) * 0xFF;

    /// <summary>Bit i set where byte i has its top bit set in <paramref name="topBits"/>, which has no other bit set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong Gather(ulong topBits)
        // The multiplier moves byte i's bit to bit 56 + i, and no two products land on one bit, so nothing carries
        => ((topBits >> 7) * 0x0102040810204080ul) >> 56;

    /// <summary>Each pair of neighbouring bytes added into a 16-bit lane: four lanes of at most 510.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong PairSums(ulong word)
    {
        const ulong EvenBytes = 0x00FF00FF00FF00FFul;
        return (word & EvenBytes) + ((word >> 8) & EvenBytes);
    }

    /// <summary>The sum of the eight bytes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int SumBytes(ulong word) => (int)((PairSums(word) * 0x0001000100010001ul) >> 48);

    /// <summary>The smaller of each pair of bytes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong Min(ulong left, ulong right)
    {
        var takeLeft = Spread(LessThan(left, right));
        return (left & takeLeft) | (right & ~takeLeft);
    }

    /// <summary>The larger of each pair of bytes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ulong Max(ulong left, ulong right)
    {
        var takeRight = Spread(LessThan(left, right));
        return (right & takeRight) | (left & ~takeRight);
    }
}
