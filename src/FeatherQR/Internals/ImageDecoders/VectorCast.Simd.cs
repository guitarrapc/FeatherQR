#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Wasm;
using System.Runtime.Intrinsics.X86;

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Float lanes to pixel indices for the samplers and the sub-finder lattice.
/// </summary>
/// <remarks>
/// <see cref="Vector128.ConvertToInt32(Vector128{float})"/> saturates from .NET 9 on, which a default NativeAOT publish on x64 (portable
/// vectors compiled for SSE2 alone) and WebAssembly lower to a loop slower than converting lane by lane. Here the conversion only meets
/// values it takes exactly, or lanes the caller does not read, so the plain instruction does.
/// </remarks>
internal static class VectorCast
{
    /// <summary>
    /// The longest image side whose every column is exact as a float, which a float clamp to the last one relies on. Past it the last column
    /// can round up to the side, outside the image, so a longer side takes a scalar tier.
    /// </summary>
    internal const int MaxExactFloatSide = 1 << 24;

    /// <summary>
    /// The pixel each lane falls in, as <see cref="PixelIndex.Clamp(float, int)"/> finds it: truncated and clamped to [0, <paramref name="last"/>],
    /// NaN at 0. <paramref name="last"/> is the last column (or row) of a side up to <see cref="MaxExactFloatSide"/>, a whole number.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector128<int> ToPixel(Vector128<float> coordinate, Vector128<float> last)
    {
        // SSE2 has no unsigned conversion: both edges are clamped first, and the max's operand order sends NaN to 0
        if (Sse2.IsSupported)
            return Sse2.ConvertToVector128Int32WithTruncation(Sse.Min(Sse.Max(coordinate, Vector128<float>.Zero), last));
        // The unsigned conversion takes NaN and the near side to 0 itself, and the min caps the far side and keeps NaN
        if (PackedSimd.IsSupported)
            return PackedSimd.ConvertToUInt32Saturate(PackedSimd.PseudoMin(coordinate, last)).AsInt32();
        return Vector128.ConvertToUInt32(Vector128.Min(coordinate, last)).AsInt32();
    }

    /// <inheritdoc cref="ToPixel(Vector128{float}, Vector128{float})"/>
    /// <remarks>On x64, 256-bit vectors need AVX2, so the AVX2 check is the one a caller on them passes.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector256<int> ToPixel(Vector256<float> coordinate, Vector256<float> last)
    {
        // As on SSE2: both edges clamped first, and the max's operand order sends NaN to 0
        if (Avx2.IsSupported)
            return Avx.ConvertToVector256Int32WithTruncation(Avx.Min(Avx.Max(coordinate, Vector256<float>.Zero), last));
        return Vector256.ConvertToUInt32(Vector256.Min(coordinate, last)).AsInt32();
    }

    /// <summary>Each lane clamped to [0, 1], a lane that is no number left as it is.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector128<float> ToUnit(Vector128<float> value)
    {
        // SSE's min and max give their second operand where either is no number, WebAssembly's pseudo-min and pseudo-max their first.
        // The portable ones keep NaN too, in several instructions on x64
        if (Sse2.IsSupported)
            return Sse.Min(Vector128<float>.One, Sse.Max(Vector128<float>.Zero, value));
        if (PackedSimd.IsSupported)
            return PackedSimd.PseudoMin(PackedSimd.PseudoMax(value, Vector128<float>.Zero), Vector128<float>.One);
        return Vector128.Min(Vector128.Max(value, Vector128<float>.Zero), Vector128<float>.One);
    }

    /// <inheritdoc cref="ToUnit(Vector128{float})"/>
    /// <remarks>On x64, 256-bit vectors need AVX2, so the AVX2 check is the one a caller on them passes.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector256<float> ToUnit(Vector256<float> value)
    {
        if (Avx2.IsSupported)
            return Avx.Min(Vector256<float>.One, Avx.Max(Vector256<float>.Zero, value));
        return Vector256.Min(Vector256.Max(value, Vector256<float>.Zero), Vector256<float>.One);
    }

    /// <summary>
    /// Truncated toward zero, exact from -1 (exclusive) up to 2^31. Outside that range or at NaN the lane depends on the platform,
    /// for callers that do not read such lanes.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector128<int> ToInt32Native(Vector128<float> value)
    {
        if (Sse2.IsSupported)
            return Sse2.ConvertToVector128Int32WithTruncation(value);
        if (PackedSimd.IsSupported)
            return PackedSimd.ConvertToInt32Saturate(value);
        return Vector128.ConvertToInt32(value);
    }

    /// <inheritdoc cref="ToInt32Native(Vector128{float})"/>
    /// <remarks>On x64, 256-bit vectors need AVX2, so the AVX2 check is the one a caller on them passes.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector256<int> ToInt32Native(Vector256<float> value)
    {
        if (Avx2.IsSupported)
            return Avx.ConvertToVector256Int32WithTruncation(value);
        return Vector256.ConvertToInt32(value);
    }
}
#endif
