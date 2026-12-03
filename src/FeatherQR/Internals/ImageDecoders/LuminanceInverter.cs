using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
#endif

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Reflectance reversal: writes the photographic negative of a luminance buffer, so a light-on-dark symbol can be retried as dark-on-light.
/// </summary>
/// <remarks>
/// Shared by all three image decoders, and paid on every image that fails to decode in its first polarity, which makes it a fixed cost of the failure path rather than of the success path.
/// <c>255 - x</c> on a byte is the ones' complement, so the vector form is a single NOT per lane.
/// Two vector widths rather than one: 256-bit where it is accelerated, otherwise 128-bit, which keeps ARM64 (NEON is 128-bit, so <c>Vector256.IsHardwareAccelerated</c> is false there) off the scalar loop.
/// Without vectors, eight bytes a step in one 64-bit word.
/// </remarks>
internal static class LuminanceInverter
{
    /// <summary>Writes <c>255 - source[i]</c> for every byte of <paramref name="destination"/>.</summary>
    /// <param name="source">Luminance to negate. Must be at least as long as <paramref name="destination"/>.</param>
    /// <param name="destination">Receives the negated bytes. May alias <paramref name="source"/> exactly.</param>
    /// <exception cref="ArgumentException"><paramref name="source"/> is shorter than <paramref name="destination"/>.</exception>
    internal static void Invert(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        // The vector paths address both spans through unchecked offsets bounded by
        // destination.Length, so the one precondition they cannot re-derive is checked
        // once here rather than per element.
        if (source.Length < destination.Length)
            throw new ArgumentException("Source must be at least as long as destination.", nameof(source));

        var i = 0;
        ref var src = ref MemoryMarshal.GetReference(source);
        ref var dst = ref MemoryMarshal.GetReference(destination);
#if NET8_0_OR_GREATER
        // The tail is scalar rather than an overlapping final vector. An overlapping vector
        // re-reads bytes the loop has already written, which inverts them a second time
        // when the caller passes the same buffer for both spans.
        if (Vector256.IsHardwareAccelerated && destination.Length >= Vector256<byte>.Count)
        {
            var last = destination.Length - Vector256<byte>.Count;
            for (; i <= last; i += Vector256<byte>.Count)
            {
                Vector256.OnesComplement(Vector256.LoadUnsafe(ref src, (nuint)i)).StoreUnsafe(ref dst, (nuint)i);
            }
        }
        else if (Vector128.IsHardwareAccelerated && destination.Length >= Vector128<byte>.Count)
        {
            var last = destination.Length - Vector128<byte>.Count;
            for (; i <= last; i += Vector128<byte>.Count)
            {
                Vector128.OnesComplement(Vector128.LoadUnsafe(ref src, (nuint)i)).StoreUnsafe(ref dst, (nuint)i);
            }
        }
        else
#endif
        {
            // The complement of a word is the complement of each byte, whatever their order
            for (; i <= destination.Length - sizeof(ulong); i += sizeof(ulong))
                Unsafe.WriteUnaligned(ref Unsafe.Add(ref dst, i), ~Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref src, i)));
        }
        for (; i < destination.Length; i++)
        {
            destination[i] = (byte)(255 - source[i]);
        }
    }
}
