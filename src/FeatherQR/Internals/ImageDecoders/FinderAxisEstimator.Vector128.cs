#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.ImageDecoders;

// The angular sweep with a line in each lane. Every lane does the scalar walk's float operations in the scalar walk's order, so the
// sizes, the fitted angle and the frames have the same bits.
//
// There is no 256-bit form. A step reads its pixels one by one whatever the width, and the walk lasts as long as the longest line of
// a vector, so wider vectors only lengthen the walk to the longest of more lines.
internal static partial class FinderAxisEstimator
{
    /// <summary><see cref="Sweep"/> for rays that all stay inside the image (<see cref="RaysStayInside"/>).</summary>
    private static void SweepInside(ReadOnlySpan<byte> luminance, int width, byte threshold, float centerX, float centerY, float maxRunLength, Span<float> uSizes, Span<float> vSizes)
    {
        var x = Vector128.Create(centerX);
        var y = Vector128.Create(centerY);
        for (var degrees = 0; degrees < SweepDirections; degrees += Vector128<float>.Count)
        {
            // The last step ends on the last direction, over some the step before it measured
            var at = Math.Min(degrees, SweepDirections - Vector128<float>.Count);
            var cos = Vector128.Create(SweepCos.AsSpan(at));
            var sin = Vector128.Create(SweepSin.AsSpan(at));
            MeasureAxes(luminance, width, threshold, x, y, cos, sin, maxRunLength).CopyTo(uSizes.Slice(at));
            MeasureAxes(luminance, width, threshold, x, y, -sin, cos, maxRunLength).CopyTo(vSizes.Slice(at));
        }
    }

    /// <summary><see cref="MeasureAxisOffCenter"/> for rays that all stay inside the image, its four lines together.</summary>
    private static float MeasureAxisOffCenterInside(ReadOnlySpan<byte> luminance, int width, byte threshold, float centerX, float centerY, float dirX, float dirY, float centerSize, float maxRunLength)
    {
        var offsets = Vector128.Create(0.5f, -0.5f, 1f, -1f) * Vector128.Create(centerSize);
        var x = Vector128.Create(dirX);
        var y = Vector128.Create(dirY);
        var sizes = MeasureAxes(luminance, width, threshold, Vector128.Create(centerX) - y * offsets, Vector128.Create(centerY) + x * offsets, x, y, maxRunLength);
        var sum = 0f;
        var count = 0;
        for (var i = 0; i < Vector128<float>.Count; i++)
        {
            var size = sizes.GetElement(i);
            if (IsMeasured(size))
            {
                sum += size;
                count++;
            }
        }
        return count == 0 ? centerSize : sum / count;
    }

    /// <summary><see cref="MeasureAxis"/> for a line a lane, NaN where either walk does not end.</summary>
    private static Vector128<float> MeasureAxes(ReadOnlySpan<byte> luminance, int width, byte threshold, Vector128<float> startX, Vector128<float> startY, Vector128<float> dirX, Vector128<float> dirY, float maxRunLength)
    {
        WalkInside(luminance, width, threshold, startX, startY, dirX, dirY, maxRunLength, out var forwardInner, out var forwardOuter);
        WalkInside(luminance, width, threshold, startX, startY, -dirX, -dirY, maxRunLength, out var backwardInner, out var backwardOuter);
        return (forwardInner + backwardOuter + backwardInner + forwardOuter) / Vector128.Create(12f);
    }

    /// <summary><see cref="TryDarkLightDarkRun"/> for a line a lane, its outer edge NaN where that returns false.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WalkInside(ReadOnlySpan<byte> luminance, int width, byte threshold, Vector128<float> startX, Vector128<float> startY, Vector128<float> dirX, Vector128<float> dirY, float maxRunLength, out Vector128<float> inner, out Vector128<float> outer)
    {
        // The phase of the scalar walk as three lane masks: in the centre square, in the light ring, in the dark ring.
        // A lane whose walk has ended is in none of them.
        var rowLength = Vector128.Create(width);
        var limit = Vector128.Create((int)threshold);
        var centre = Vector128<int>.AllBitsSet;
        var light = Vector128<int>.Zero;
        var ring = Vector128<int>.Zero;
        inner = Vector128<float>.Zero;
        outer = Vector128.Create(float.NaN);
        for (var step = 1f; step <= maxRunLength; step += 1f)
        {
            var steps = Vector128.Create(step);
            var column = VectorCast.ToInt32Native(startX + dirX * steps);
            var row = VectorCast.ToInt32Native(startY + dirY * steps);
            var index = row * rowLength + column;
            var dark = Vector128.LessThan(Vector128.Create(luminance[index.GetElement(0)], luminance[index.GetElement(1)], luminance[index.GetElement(2)], (int)luminance[index.GetElement(3)]), limit);

            var leavesCentre = Vector128.AndNot(centre, dark);
            var entersRing = light & dark;
            var leavesRing = Vector128.AndNot(ring, dark);
            var edge = Vector128.Create(step - 0.5f);
            inner = Vector128.ConditionalSelect(entersRing.AsSingle(), edge, inner);
            outer = Vector128.ConditionalSelect(leavesRing.AsSingle(), edge, outer);
            centre ^= leavesCentre;
            light = (light ^ entersRing) | leavesCentre;
            ring = (ring ^ leavesRing) | entersRing;
            if ((centre | light | ring) == Vector128<int>.Zero)
                return;
        }
    }

    /// <summary>
    /// <see cref="SquareSpanShape"/> at whole degrees from 89 down to -93: consecutive entries from 89 - d on are direction d's offsets from trial angles 0, 1, 2, ...
    /// </summary>
    private static readonly float[] DescendingSpanShape = CreateDescendingSpanShape();

    private static float[] CreateDescendingSpanShape()
    {
        var shape = new float[2 * SweepDirections + Vector128<float>.Count - 1];
        for (var i = 0; i < shape.Length; i++)
        {
            // Not read from SquareSpanShape: the fields of a partial class are initialized in no set order across its files
            shape[i] = SquareSpan((3 * SweepDirections - 1 - i) % SweepDirections * FitStepsPerDegree);
        }
        return shape;
    }

    /// <summary>The whole-degree half of <see cref="TryFitAxis"/>, a trial angle a lane. A lane adds the directions in the scalar fit's order, so its sums are the scalar sums.</summary>
    private static void FitWholeDegrees(ReadOnlySpan<float> uSizes, ReadOnlySpan<float> vSizes, out int bestStep, out float bestResidual, out float bestSize)
    {
        bestStep = 0;
        bestResidual = float.MaxValue;
        bestSize = 0f;
        for (var trial = 0; trial < SweepDirections; trial += Vector128<float>.Count)
        {
            ref var shapes = ref MemoryMarshal.GetReference(DescendingSpanShape.AsSpan(trial, SweepDirections + Vector128<float>.Count - 1));
            var sumFG = Vector128<float>.Zero;
            var sumGG = Vector128<float>.Zero;
            var sumFF = 0f;
            for (var direction = 0; direction < SweepDirections; direction++)
            {
                var g = Vector128.LoadUnsafe(ref shapes, (nuint)(SweepDirections - 1 - direction));
                Accumulate(uSizes[direction], g, ref sumFG, ref sumGG, ref sumFF);
                Accumulate(vSizes[direction], g, ref sumFG, ref sumGG, ref sumFF);
            }
            var residuals = Vector128.Create(sumFF) - sumFG * sumFG / sumGG;
            var sizes = sumFG / sumGG;
            for (var lane = 0; lane < Vector128<float>.Count && trial + lane < SweepDirections; lane++)
            {
                if (residuals.GetElement(lane) < bestResidual)
                {
                    bestResidual = residuals.GetElement(lane);
                    bestStep = (trial + lane) * FitStepsPerDegree;
                    bestSize = sizes.GetElement(lane);
                }
            }
        }

        static void Accumulate(float value, Vector128<float> g, ref Vector128<float> sumFG, ref Vector128<float> sumGG, ref float sumFF)
        {
            if (!IsMeasured(value))
                return;
            sumFG += Vector128.Create(value) * g;
            sumGG += g * g;
            sumFF += value * value;
        }
    }
}
#endif
