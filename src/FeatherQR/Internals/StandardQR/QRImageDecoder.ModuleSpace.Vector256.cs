#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.StandardQR;

internal static partial class QRImageDecoder
{
    /// <summary><see cref="ModuleLevelsVector128"/> eight modules at a time, for a grid of eight modules a side or more.</summary>
    internal static void ModuleLevelsVector256(ReadOnlySpan<byte> luminance, int width, int height, in PerspectiveTransform transform, int dimension, bool nearest, bool negative, Span<int> levels)
    {
        ref var pixels = ref MemoryMarshal.GetReference(luminance);
        for (var v = 0; v < dimension; v++)
        {
            var row = levels.Slice(v * dimension, dimension);
            for (var column = 0; column < dimension; column += 8)
            {
                var u = Math.Min(column, dimension - 8);
                var sum = nearest
                    ? SumEightNearest(ref pixels, width, height, transform, u, v)
                    : SumEightInterpolated(ref pixels, width, height, transform, u, v);
                if (negative)
                    sum = Vector256.Create(ModuleSamplesPerSide * ModuleSamplesPerSide * byte.MaxValue) - sum;
                sum.CopyTo(row.Slice(u));
            }
        }
    }

    private static Vector256<int> SumEightInterpolated(ref byte pixels, int width, int height, in PerspectiveTransform transform, int u, int v)
    {
        ModuleAxes(transform, u, v, out Vector256<float> x, out var y, out var ux, out var uy, out var vx, out var vy);
        var level = Vector256<float>.Zero;
        for (var j = -(ModuleSamplesPerSide / 2); j <= ModuleSamplesPerSide / 2; j++)
        {
            for (var i = -(ModuleSamplesPerSide / 2); i <= ModuleSamplesPerSide / 2; i++)
                level += CoverageSampler.Interpolate(ref pixels, width, height, x + (float)i * ux + (float)j * vx, y + (float)i * uy + (float)j * vy);
        }
        // A sum that is no number is 0
        return VectorCast.ToInt32Native(level + Vector256.Create(0.5f)) & Vector256.Equals(level, level).AsInt32();
    }

    private static Vector256<int> SumEightNearest(ref byte pixels, int width, int height, in PerspectiveTransform transform, int u, int v)
    {
        ModuleAxes(transform, u, v, out Vector256<float> x, out var y, out var ux, out var uy, out var vx, out var vy);
        var lastColumn = Vector256.Create((float)(width - 1));
        var lastRow = Vector256.Create((float)(height - 1));
        var stride = Vector256.Create(width);
        var sum = Vector256<int>.Zero;
        for (var j = -(ModuleSamplesPerSide / 2); j <= ModuleSamplesPerSide / 2; j++)
        {
            for (var i = -(ModuleSamplesPerSide / 2); i <= ModuleSamplesPerSide / 2; i++)
            {
                var sx = x + (float)i * ux + (float)j * vx;
                var sy = y + (float)i * uy + (float)j * vy;
                sum += PixelsAt(ref pixels, VectorCast.ToPixel(sy, lastRow) * stride + VectorCast.ToPixel(sx, lastColumn));
            }
        }
        return sum;
    }

    /// <summary>The centres of the eight modules of row <paramref name="v"/> from <paramref name="u"/> on, and the step along each axis there from one sample to the next.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ModuleAxes(in PerspectiveTransform transform, int u, int v, out Vector256<float> x, out Vector256<float> y, out Vector256<float> ux, out Vector256<float> uy, out Vector256<float> vx, out Vector256<float> vy)
    {
        const float Step = ModuleSampleSpan / (ModuleSamplesPerSide - 1);
        var columns = Vector256.Create(0.5f, 1.5f, 2.5f, 3.5f, 4.5f, 5.5f, 6.5f, 7.5f) + Vector256.Create((float)u);
        var row = Vector256.Create(v + 0.5f);
        transform.Transform(columns, row, out x, out y);
        transform.Transform(columns + Vector256.Create(Step), row, out ux, out uy);
        transform.Transform(columns, Vector256.Create(v + 0.5f + Step), out vx, out vy);
        ux -= x;
        uy -= y;
        vx -= x;
        vy -= y;
    }

    /// <summary>The pixel at each index, which the caller has clamped into the image.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector256<int> PixelsAt(ref byte pixels, Vector256<int> at)
    {
        // Each half is taken once, since reading lane by lane from the whole vector extracts the upper half again for each of its lanes
        var low = at.GetLower();
        var high = at.GetUpper();
        return Vector256.Create(
            Vector128.Create(Unsafe.Add(ref pixels, low.GetElement(0)), Unsafe.Add(ref pixels, low.GetElement(1)), Unsafe.Add(ref pixels, low.GetElement(2)), (int)Unsafe.Add(ref pixels, low.GetElement(3))),
            Vector128.Create(Unsafe.Add(ref pixels, high.GetElement(0)), Unsafe.Add(ref pixels, high.GetElement(1)), Unsafe.Add(ref pixels, high.GetElement(2)), (int)Unsafe.Add(ref pixels, high.GetElement(3))));
    }
}
#endif
