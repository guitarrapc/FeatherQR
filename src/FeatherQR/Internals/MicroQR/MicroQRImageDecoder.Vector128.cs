#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.MicroQR;

internal static partial class MicroQRImageDecoder
{
    internal static void SampleGridVector128(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float originX, float originY, float uX, float uY, float vX, float vY, int size, Span<byte> modules)
    {
        var laneCentres = Vector128.Create(0.5f, 1.5f, 2.5f, 3.5f);
        var columnX = Vector128.Create(uX);
        var columnY = Vector128.Create(uY);
        var lastX = Vector128.Create((float)(width - 1));
        var lastY = Vector128.Create((float)(height - 1));
        var stride = Vector128.Create(width);
        Span<int> indices = stackalloc int[4];
        for (var v = 0; v < size; v++)
        {
            var gridV = v + 0.5f;
            var rowX = originX + gridV * vX;
            var rowY = originY + gridV * vY;
            var rowXs = Vector128.Create(rowX);
            var rowYs = Vector128.Create(rowY);
            var rowBase = v * size;

            var u = 0;
            for (; u + 4 <= size; u += 4)
            {
                // u + lane + 0.5 is exact, as the scalar gridU is
                var gridU = laneCentres + Vector128.Create((float)u);
                var px = VectorCast.ToPixel(rowXs + gridU * columnX, lastX);
                var py = VectorCast.ToPixel(rowYs + gridU * columnY, lastY);
                (py * stride + px).CopyTo(indices);
                modules[rowBase + u] = luminance[indices[0]] < threshold ? (byte)1 : (byte)0;
                modules[rowBase + u + 1] = luminance[indices[1]] < threshold ? (byte)1 : (byte)0;
                modules[rowBase + u + 2] = luminance[indices[2]] < threshold ? (byte)1 : (byte)0;
                modules[rowBase + u + 3] = luminance[indices[3]] < threshold ? (byte)1 : (byte)0;
            }

            for (; u < size; u++)
            {
                var gridU = u + 0.5f;
                var px = PixelIndex.Clamp(rowX + gridU * uX, width);
                var py = PixelIndex.Clamp(rowY + gridU * uY, height);
                modules[rowBase + u] = luminance[py * width + px] < threshold ? (byte)1 : (byte)0;
            }
        }
    }

    internal partial struct BothWays<TGrid>
    {
        public readonly void Map(Vector128<float> u, Vector128<float> v, out Vector128<float> x, out Vector128<float> y) => grid.Map(u, v, out x, out y);
    }

    internal readonly partial struct AffineGrid
    {
        public void Map(Vector128<float> u, Vector128<float> v, out Vector128<float> x, out Vector128<float> y)
        {
            x = Vector128.Create(originX) + u * uX + v * vX;
            y = Vector128.Create(originY) + u * uY + v * vY;
        }
    }

    internal readonly partial struct ProjectiveGrid
    {
        public void Map(Vector128<float> u, Vector128<float> v, out Vector128<float> x, out Vector128<float> y) => _transform.Transform(u, v, out x, out y);
    }
}
#endif
