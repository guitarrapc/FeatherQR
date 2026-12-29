#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.MicroQR;

internal static partial class MicroQRImageDecoder
{
    internal partial struct BothWays<TGrid>
    {
        public readonly void Map(Vector256<float> u, Vector256<float> v, out Vector256<float> x, out Vector256<float> y) => grid.Map(u, v, out x, out y);
    }

    internal readonly partial struct AffineGrid
    {
        public void Map(Vector256<float> u, Vector256<float> v, out Vector256<float> x, out Vector256<float> y)
        {
            x = Vector256.Create(originX) + u * uX + v * vX;
            y = Vector256.Create(originY) + u * uY + v * vY;
        }
    }

    internal readonly partial struct ProjectiveGrid
    {
        public void Map(Vector256<float> u, Vector256<float> v, out Vector256<float> x, out Vector256<float> y) => _transform.Transform(u, v, out x, out y);
    }
}
#endif
