using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
#endif

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Global image binarization, shared by all three image decoders.
/// </summary>
internal static partial class Binarizer
{
    /// <summary>
    /// <see cref="ComputeOtsuThreshold(ReadOnlySpan{byte}, out GreyLevels)"/> for callers with no use for the grey levels.
    /// </summary>
    internal static byte ComputeOtsuThreshold(ReadOnlySpan<byte> luminance)
        => ComputeOtsuThreshold(luminance, out _);

    /// <summary>
    /// Otsu's method: picks the threshold that maximizes between-class variance of the luminance histogram, and the grey levels of the two classes it separates, from the same histogram.
    /// Suits clean inputs with clear bimodal contrast.
    /// </summary>
    /// <param name="luminance">Grayscale pixels.</param>
    /// <param name="grey">The levels a pixel between the two classes is read against. Disabled when the image holds no such pixel.</param>
    /// <returns>The threshold: a pixel is dark when its luminance is below it.</returns>
    internal static byte ComputeOtsuThreshold(ReadOnlySpan<byte> luminance, out GreyLevels grey)
    {
        Span<int> histogram = stackalloc int[HistogramBins];
        FillHistogram(luminance, histogram);
        return ComputeOtsuThresholdFromHistogram(histogram, out grey);
    }

    /// <summary>
    /// The threshold and the grey levels of <see cref="ComputeOtsuThreshold(ReadOnlySpan{byte}, out GreyLevels)"/> from a histogram already filled: both are functions of the bins alone.
    /// </summary>
    /// <param name="histogram">Counts per luminance, as <see cref="FillHistogram"/> leaves them.</param>
    /// <param name="grey">The levels a pixel between the two classes is read against. Disabled when the image holds no such pixel.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="histogram"/> holds fewer than 256 bins.</exception>
    internal static byte ComputeOtsuThresholdFromHistogram(ReadOnlySpan<int> histogram, out GreyLevels grey)
    {
        histogram = histogram.Slice(0, HistogramBins);

        long total = 0;
        long sumAll = 0;
        for (var i = 0; i < 256; i++)
        {
            total += histogram[i];
            sumAll += (long)i * histogram[i];
        }

        long sumBackground = 0;
        long weightBackground = 0;
        var bestVariance = -1.0;
        var bestThreshold = 128;

        for (var t = 0; t < histogram.Length; t++)
        {
            // An empty bin splits as the one before it, and the first of equal splits is kept
            var count = histogram[t];
            if (count == 0)
                continue;
            weightBackground += count;
            var weightForeground = total - weightBackground;
            if (weightForeground == 0)
                break;

            sumBackground += (long)t * count;
            var meanBackground = (double)sumBackground / weightBackground;
            var meanForeground = (double)(sumAll - sumBackground) / weightForeground;
            var diff = meanBackground - meanForeground;
            var variance = weightBackground * (double)weightForeground * diff * diff;

            if (variance > bestVariance)
            {
                bestVariance = variance;
                bestThreshold = t + 1; // dark: luminance < threshold
            }
        }

        // At t = 255 the background holds every pixel and the loop stops, so the threshold is at most 255.
        grey = GreyLevels.FromHistogram(histogram, bestThreshold);
        return (byte)bestThreshold;
    }

    /// <summary>Bins in a luminance histogram, and what a caller that keeps one between two calls allocates.</summary>
    internal const int HistogramBins = 256;

    /// <summary>
    /// Turns an image's histogram into its negative's, in place: a pixel of value v is 255 − v there, so bin i moves to 255 − i.
    /// The inverted retry gets its thresholds from this instead of counting the negative's pixels.
    /// </summary>
    /// <remarks>
    /// The threshold is searched again on the result, not mirrored: splits that tie keep the first one found, and the first from the other end is a different split.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="histogram"/> holds fewer than 256 bins.</exception>
    internal static void InvertHistogram(Span<int> histogram)
        => histogram.Slice(0, HistogramBins).Reverse();

    /// <summary>
    /// Counts the pixels per luminance into <paramref name="histogram"/>, overwriting its first 256 bins.
    /// </summary>
    /// <remarks>
    /// A per-pixel <c>histogram[value]++</c> serializes on store-forwarding whenever consecutive pixels hit the same bin, and a rendered symbol is two values in long runs.
    /// The vector tier never sends those two values through memory. The scalar tier folds a uniform group of eight into one addition, which pays only where runs happen to start on a multiple of eight pixels.
    /// ARM64 has its own tier: the same blocks without a movemask, and the dense blocks spread over four sub-histograms, which fit its larger L1 and not x64's.
    /// Every tier produces the same 256 bins, and the threshold and the grey levels are functions of the bins alone.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="histogram"/> holds fewer than 256 bins.</exception>
    internal static void FillHistogram(ReadOnlySpan<byte> luminance, Span<int> histogram)
    {
#if NET8_0_OR_GREATER
        // No 512-bit tier: it would be the library's only one, and no CI runner is sure to execute it.
        if (Vector256.IsHardwareAccelerated)
        {
            FillHistogramVector256(luminance, histogram);
            return;
        }
        if (AdvSimd.Arm64.IsSupported)
        {
            FillHistogramAdvSimd(luminance, histogram);
            return;
        }
        if (Vector128.IsHardwareAccelerated)
        {
            FillHistogramVector128(luminance, histogram);
            return;
        }
#endif
        FillHistogramScalar(luminance, histogram);
    }

    /// <summary>
    /// Scalar tier: eight pixels off one load, a uniform group folded into one <c>+= 8</c>.
    /// </summary>
    internal static void FillHistogramScalar(ReadOnlySpan<byte> luminance, Span<int> histogram)
    {
        ref var h = ref ClearedBins(histogram);
        ref var p = ref MemoryMarshal.GetReference(luminance);
        var offset = 0;
        for (; offset + 8 <= luminance.Length; offset += 8)
        {
            CountGroup(ref h, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref p, offset)));
        }
        for (; offset < luminance.Length; offset++)
        {
            Unsafe.Add(ref h, Unsafe.Add(ref p, offset))++;
        }
    }

#if NET8_0_OR_GREATER
    // A block with more pixels than this that are neither 0 nor 255 goes to the scalar groups: walking a full
    // mask costs more a pixel than the increment it replaces. A cut-over much lower sends blocks rich in the
    // two counted values back through memory.
    private const int DenseBlock = 12;

    // After two blocks in a row holding neither counted value, this many blocks are taken untested: a photo-like
    // image is such blocks end to end, and the test in front of every one is cost with no gain there. A rendered
    // or resampled symbol almost never has such a block, so a stretch does not start on one.
    private const int UntestedBlocks = 31;
#endif

    /// <summary>
    /// One group of eight pixels. Bin order is irrelevant to a histogram, so the load is endian-safe.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CountGroup(ref int h, ulong v)
    {
        // All 8 bytes equal ⟺ rotating by one byte is a fixed point
        // (netstandard has no BitOperations.RotateRight, but the JIT emits ror)
        if (v == ((v >> 8) | (v << 56)))
        {
            Unsafe.Add(ref h, (byte)v) += 8;
            return;
        }

        Unsafe.Add(ref h, (byte)v)++;
        Unsafe.Add(ref h, (byte)(v >> 8))++;
        Unsafe.Add(ref h, (byte)(v >> 16))++;
        Unsafe.Add(ref h, (byte)(v >> 24))++;
        Unsafe.Add(ref h, (byte)(v >> 32))++;
        Unsafe.Add(ref h, (byte)(v >> 40))++;
        Unsafe.Add(ref h, (byte)(v >> 48))++;
        Unsafe.Add(ref h, (byte)(v >> 56))++;
    }

    /// <summary>
    /// <see cref="CountGroup"/> over four sub-histograms: pixel i into lane i % 4, a uniform group into lane 0.
    /// Each lane through its own reference: an offset from one base makes the JIT sign-extend the sum on the way to every load.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void CountGroupLaned(ref int l0, ref int l1, ref int l2, ref int l3, ulong v)
    {
        if (v == ((v >> 8) | (v << 56)))
        {
            Unsafe.Add(ref l0, (byte)v) += 8;
            return;
        }

        Unsafe.Add(ref l0, (byte)v)++;
        Unsafe.Add(ref l1, (byte)(v >> 8))++;
        Unsafe.Add(ref l2, (byte)(v >> 16))++;
        Unsafe.Add(ref l3, (byte)(v >> 24))++;
        Unsafe.Add(ref l0, (byte)(v >> 32))++;
        Unsafe.Add(ref l1, (byte)(v >> 40))++;
        Unsafe.Add(ref l2, (byte)(v >> 48))++;
        Unsafe.Add(ref l3, (byte)(v >> 56))++;
    }

    /// <summary>The bins are indexed by a byte through an unchecked reference, which 256 of them make safe. The slice is what refuses fewer.</summary>
    private static ref int ClearedBins(Span<int> histogram)
    {
        histogram = histogram.Slice(0, HistogramBins);
        histogram.Clear();
        return ref MemoryMarshal.GetReference(histogram);
    }
}
