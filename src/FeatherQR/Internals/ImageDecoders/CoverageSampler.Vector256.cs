#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.ImageDecoders;

internal partial interface IGridMap
{
    /// <inheritdoc cref="Map(float, float, out float, out float)"/>
    void Map(Vector256<float> u, Vector256<float> v, out Vector256<float> x, out Vector256<float> y);
}

internal static partial class CoverageSampler
{
    /// <summary><see cref="SampleVector128"/> eight modules at a time, for a grid of eight columns or more.</summary>
    internal static bool SampleVector256<TMap>(in TMap map, ReadOnlySpan<byte> luminance, int width, int height, float midpoint, int columns, int rows, Span<byte> modules)
        where TMap : struct, IGridMap
    {
        ref var pixels = ref MemoryMarshal.GetReference(luminance);
        ref var grid = ref MemoryMarshal.GetReference(modules);
        var changed = 0ul;
        for (var row = 0; row < rows; row++)
        {
            ref var line = ref Unsafe.Add(ref grid, row * columns);
            var column = 0;
            for (; column + 8 <= columns; column += 8)
                changed |= SampleEight(map, ref pixels, width, height, midpoint, column, row, ref Unsafe.Add(ref line, column));
            // Most widths leave one or three columns, for which four lanes are enough
            if (columns - column > 4)
                changed |= SampleEight(map, ref pixels, width, height, midpoint, columns - 8, row, ref Unsafe.Add(ref line, columns - 8));
            else if (columns > column)
                changed |= SampleFour(map, ref pixels, width, height, midpoint, columns - 4, row, ref Unsafe.Add(ref line, columns - 4));
        }
        return changed != 0;
    }

    /// <summary><see cref="SampleFour"/> for eight modules.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong SampleEight<TMap>(in TMap map, ref byte pixels, int width, int height, float midpoint, int column, int row, ref byte destination)
        where TMap : struct, IGridMap
    {
        var u = Vector256.Create(0.5f, 1.5f, 2.5f, 3.5f, 4.5f, 5.5f, 6.5f, 7.5f) + Vector256.Create((float)column);
        map.Map(u, Vector256.Create(row + 0.5f), out var x, out var y);
        var dark = Vector256.LessThan(Interpolate(ref pixels, width, height, x, y), Vector256.Create(midpoint)).AsUInt32() & Vector256<uint>.One;

        var words = Vector128.Narrow(dark.GetLower(), dark.GetUpper());
        var written = Vector128.Narrow(words, words).AsUInt64().ToScalar();
        var changed = Unsafe.ReadUnaligned<ulong>(ref destination) ^ written;
        Unsafe.WriteUnaligned(ref destination, written);
        return changed;
    }

    /// <summary><see cref="Interpolate(ref byte, int, int, Vector128{float}, Vector128{float})"/> for eight points.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector256<float> Interpolate(ref byte pixels, int width, int height, Vector256<float> x, Vector256<float> y)
    {
        x -= Vector256.Create(0.5f);
        y -= Vector256.Create(0.5f);
        var left = VectorCast.ToPixel(x, Vector256.Create((float)(width - 2)));
        var top = VectorCast.ToPixel(y, Vector256.Create((float)(height - 1)));
        var shareRight = VectorCast.ToUnit(x - Vector256.ConvertToSingle(left));
        var shareBelow = VectorCast.ToUnit(y - Vector256.ConvertToSingle(top));
        var stride = Vector256.Create(width);
        var above = top * stride + left;
        var below = above + (Vector256.LessThan(top, Vector256.Create(height - 1)) & stride);
        // Each half is taken once, since reading lane by lane from the whole vector extracts the upper half again for each of its lanes
        var aboveLow = above.GetLower();
        var aboveHigh = above.GetUpper();
        var belowLow = below.GetLower();
        var belowHigh = below.GetUpper();
        var four = Vector256.Create(
            Vector128.Create(
                FourPixels(ref pixels, aboveLow.GetElement(0), belowLow.GetElement(0)),
                FourPixels(ref pixels, aboveLow.GetElement(1), belowLow.GetElement(1)),
                FourPixels(ref pixels, aboveLow.GetElement(2), belowLow.GetElement(2)),
                FourPixels(ref pixels, aboveLow.GetElement(3), belowLow.GetElement(3))),
            Vector128.Create(
                FourPixels(ref pixels, aboveHigh.GetElement(0), belowHigh.GetElement(0)),
                FourPixels(ref pixels, aboveHigh.GetElement(1), belowHigh.GetElement(1)),
                FourPixels(ref pixels, aboveHigh.GetElement(2), belowHigh.GetElement(2)),
                FourPixels(ref pixels, aboveHigh.GetElement(3), belowHigh.GetElement(3)))).AsInt32();

        var low = Vector256.Create(0xFF);
        var topLeft = four & low;
        var topRight = Vector256.ShiftRightLogical(four, 8) & low;
        var bottomLeft = Vector256.ShiftRightLogical(four, 16) & low;
        var bottomRight = Vector256.ShiftRightLogical(four, 24);
        var upper = Vector256.ConvertToSingle(topLeft) + Vector256.ConvertToSingle(topRight - topLeft) * shareRight;
        var lower = Vector256.ConvertToSingle(bottomLeft) + Vector256.ConvertToSingle(bottomRight - bottomLeft) * shareRight;
        return upper + (lower - upper) * shareBelow;
    }
}
#endif
