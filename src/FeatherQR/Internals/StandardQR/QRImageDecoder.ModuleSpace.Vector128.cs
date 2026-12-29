#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.StandardQR;

internal static partial class QRImageDecoder
{
    /// <summary><see cref="ModuleLevelsScalar"/> four modules at a time, for a grid of four modules a side or more on an image two pixels wide or more.</summary>
    /// <remarks>
    /// Each sum is the scalar form's to the bit: the same operations in the same order, none contracted, and the nine samples added in the order it adds them, since the sum of interpolated levels depends on it.
    /// The last step of a row starts early and overlaps the one before it, where it writes the same sums again.
    /// </remarks>
    internal static void ModuleLevelsVector128(ReadOnlySpan<byte> luminance, int width, int height, in PerspectiveTransform transform, int dimension, bool nearest, bool negative, Span<int> levels)
    {
        ref var pixels = ref MemoryMarshal.GetReference(luminance);
        for (var v = 0; v < dimension; v++)
        {
            var row = levels.Slice(v * dimension, dimension);
            for (var column = 0; column < dimension; column += 4)
            {
                var u = Math.Min(column, dimension - 4);
                var sum = nearest
                    ? SumFourNearest(ref pixels, width, height, transform, u, v)
                    : SumFourInterpolated(ref pixels, width, height, transform, u, v);
                if (negative)
                    sum = Vector128.Create(ModuleSamplesPerSide * ModuleSamplesPerSide * byte.MaxValue) - sum;
                sum.CopyTo(row.Slice(u));
            }
        }
    }

    private static Vector128<int> SumFourInterpolated(ref byte pixels, int width, int height, in PerspectiveTransform transform, int u, int v)
    {
        ModuleAxes(transform, u, v, out Vector128<float> x, out var y, out var ux, out var uy, out var vx, out var vy);
        var level = Vector128<float>.Zero;
        for (var j = -(ModuleSamplesPerSide / 2); j <= ModuleSamplesPerSide / 2; j++)
        {
            for (var i = -(ModuleSamplesPerSide / 2); i <= ModuleSamplesPerSide / 2; i++)
                level += CoverageSampler.Interpolate(ref pixels, width, height, x + (float)i * ux + (float)j * vx, y + (float)i * uy + (float)j * vy);
        }
        // A sum that is no number is 0
        return VectorCast.ToInt32Native(level + Vector128.Create(0.5f)) & Vector128.Equals(level, level).AsInt32();
    }

    private static Vector128<int> SumFourNearest(ref byte pixels, int width, int height, in PerspectiveTransform transform, int u, int v)
    {
        ModuleAxes(transform, u, v, out Vector128<float> x, out var y, out var ux, out var uy, out var vx, out var vy);
        var lastColumn = Vector128.Create((float)(width - 1));
        var lastRow = Vector128.Create((float)(height - 1));
        var stride = Vector128.Create(width);
        var sum = Vector128<int>.Zero;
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

    /// <summary>The centres of the four modules of row <paramref name="v"/> from <paramref name="u"/> on, and the step along each axis there from one sample to the next.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ModuleAxes(in PerspectiveTransform transform, int u, int v, out Vector128<float> x, out Vector128<float> y, out Vector128<float> ux, out Vector128<float> uy, out Vector128<float> vx, out Vector128<float> vy)
    {
        const float Step = ModuleSampleSpan / (ModuleSamplesPerSide - 1);
        var columns = Vector128.Create(0.5f, 1.5f, 2.5f, 3.5f) + Vector128.Create((float)u);
        var row = Vector128.Create(v + 0.5f);
        transform.Transform(columns, row, out x, out y);
        transform.Transform(columns + Vector128.Create(Step), row, out ux, out uy);
        transform.Transform(columns, Vector128.Create(v + 0.5f + Step), out vx, out vy);
        ux -= x;
        uy -= y;
        vx -= x;
        vy -= y;
    }

    /// <summary>The pixel at each index, which the caller has clamped into the image.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<int> PixelsAt(ref byte pixels, Vector128<int> at)
    {
        return Vector128.Create(Unsafe.Add(ref pixels, at.GetElement(0)), Unsafe.Add(ref pixels, at.GetElement(1)), Unsafe.Add(ref pixels, at.GetElement(2)), (int)Unsafe.Add(ref pixels, at.GetElement(3)));
    }
}
#endif
