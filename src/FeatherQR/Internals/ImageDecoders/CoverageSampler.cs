#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
#endif

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Where each point of a grid lies in the image, a point at a time and a vector of points at a time.
/// </summary>
/// <remarks>The vector forms take a point a lane and give each lane what the scalar form gives that point, to the bit: the same operations in the same order, none contracted.</remarks>
internal partial interface IGridMap
{
    /// <summary>The image position of grid point (<paramref name="u"/>, <paramref name="v"/>), in modules from the grid's corner.</summary>
    void Map(float u, float v, out float x, out float y);
}

/// <summary>
/// A grid sampled by coverage: each module's luminance interpolated between the four pixel centres around its own centre (<see cref="LuminanceSampler.Bilinear"/>) and split at a level.
/// </summary>
internal static partial class CoverageSampler
{
    /// <summary>
    /// Samples a <paramref name="columns"/> × <paramref name="rows"/> grid over <paramref name="modules"/>, 1 where the interpolated luminance is below <paramref name="midpoint"/>, and says whether that changed a module.
    /// </summary>
    /// <param name="map">Where the grid's points lie in the image.</param>
    /// <param name="luminance">Grayscale pixels, row-major, exactly <paramref name="width"/> × <paramref name="height"/> bytes: the vector tiers read them unchecked.</param>
    /// <param name="width">The image's width.</param>
    /// <param name="height">The image's height.</param>
    /// <param name="midpoint">The level a module is split at.</param>
    /// <param name="columns">Modules across the grid.</param>
    /// <param name="rows">Modules down the grid.</param>
    /// <param name="modules">The grid as sampled before, 0 or 1 a module, <paramref name="columns"/> a row. It is written over.</param>
    internal static bool Sample<TMap>(in TMap map, ReadOnlySpan<byte> luminance, int width, int height, float midpoint, int columns, int rows, Span<byte> modules)
        where TMap : struct, IGridMap
    {
#if NET8_0_OR_GREATER
        // The vector tiers read a pixel together with its right neighbour, which an image one pixel wide has none of
        if (width >= 2 && width <= VectorCast.MaxExactFloatSide && height <= VectorCast.MaxExactFloatSide)
        {
            if (Vector256.IsHardwareAccelerated && columns >= 8)
                return SampleVector256(map, luminance, width, height, midpoint, columns, rows, modules);
            if (Vector128.IsHardwareAccelerated && columns >= 4)
                return SampleVector128(map, luminance, width, height, midpoint, columns, rows, modules);
        }
#endif
        return SampleScalar(map, luminance, width, height, midpoint, columns, rows, modules);
    }

    internal static bool SampleScalar<TMap>(in TMap map, ReadOnlySpan<byte> luminance, int width, int height, float midpoint, int columns, int rows, Span<byte> modules)
        where TMap : struct, IGridMap
    {
        var changed = false;
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                map.Map(column + 0.5f, row + 0.5f, out var x, out var y);
                var dark = LuminanceSampler.Bilinear(luminance, width, height, x, y) < midpoint ? (byte)1 : (byte)0;
                changed |= modules[row * columns + column] != dark;
                modules[row * columns + column] = dark;
            }
        }
        return changed;
    }
}
