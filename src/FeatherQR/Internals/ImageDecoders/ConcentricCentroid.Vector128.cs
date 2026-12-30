#if NET8_0_OR_GREATER
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.ImageDecoders;

internal static partial class ConcentricCentroid
{
    /// <summary>
    /// 128-bit tier: <see cref="SumRowScalar"/>'s sums, 16 pixels a step, the same to the last digit as they are whole numbers.
    /// </summary>
    internal static void SumRowVector128(ReadOnlySpan<byte> row, int light, int range, out int weight, out int moment)
    {
        ref var pixels = ref MemoryMarshal.GetReference(row);
        var lights = Vector128.Create((byte)light);
        var ranges = Vector128.Create((byte)range);
        var lowOffsets = Vector128.Create((ushort)0, 1, 2, 3, 4, 5, 6, 7);
        var highOffsets = Vector128.Create((ushort)8, 9, 10, 11, 12, 13, 14, 15);
        var weights = Vector128<uint>.Zero;
        var moments = Vector128<uint>.Zero;
        // The weights of the steps so far, added once a step: a pixel's weight is in it once for every step after its own
        var weightsOfSteps = Vector128<uint>.Zero;
        var i = 0;
        for (; i <= row.Length - Vector128<byte>.Count; i += Vector128<byte>.Count)
        {
            // max(light, pixel) - pixel is the darkness, 0 where the pixel is lighter
            var pixel = Vector128.LoadUnsafe(ref pixels, (nuint)i);
            var darkness = Vector128.Min(Vector128.Max(lights, pixel) - pixel, ranges);
            var (low, high) = Vector128.Widen(darkness);
            // 510 a lane at most, and 255 · (7 + 15) for the moments within the step
            var (weightLow, weightHigh) = Vector128.Widen(low + high);
            var (momentLow, momentHigh) = Vector128.Widen(low * lowOffsets + high * highOffsets);
            weightsOfSteps += weights;
            weights += weightLow + weightHigh;
            moments += momentLow + momentHigh;
        }

        var weighed = (int)Vector128.Sum(weights);
        // Counted from the start of the row: the pixels of step s move by 16 · s, and weightsOfSteps holds each step's weight (steps - 1 - s) times
        var steps = i / Vector128<byte>.Count;
        moment = (int)Vector128.Sum(moments) + Vector128<byte>.Count * ((steps - 1) * weighed - (int)Vector128.Sum(weightsOfSteps));
        weight = weighed;
        SumRowScalar(row.Slice(i), light, range, out var restWeight, out var restMoment);
        weight += restWeight;
        moment += restMoment + restWeight * i;
    }
}
#endif
