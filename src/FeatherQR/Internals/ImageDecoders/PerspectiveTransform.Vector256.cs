#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.ImageDecoders;

internal readonly partial struct PerspectiveTransform
{
    /// <summary><see cref="Transform(float, float, out float, out float)"/> a point a lane, to the bit: the same operations in the same order.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Transform(Vector256<float> x, Vector256<float> y, out Vector256<float> xOut, out Vector256<float> yOut)
    {
        var denominator = a13 * x + a23 * y + Vector256.Create(a33);
        xOut = (a11 * x + a21 * y + Vector256.Create(a31)) / denominator;
        yOut = (a12 * x + a22 * y + Vector256.Create(a32)) / denominator;
    }
}
#endif
