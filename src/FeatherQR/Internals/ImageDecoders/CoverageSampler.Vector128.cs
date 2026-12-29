#if NET8_0_OR_GREATER
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace FeatherQR.Internals.ImageDecoders;

internal partial interface IGridMap
{
    /// <inheritdoc cref="Map(float, float, out float, out float)"/>
    void Map(Vector128<float> u, Vector128<float> v, out Vector128<float> x, out Vector128<float> y);
}

internal static partial class CoverageSampler
{
    /// <summary><see cref="SampleScalar"/> four modules at a time, for a grid of four columns or more on an image two pixels wide or more.</summary>
    /// <remarks>
    /// Exact by construction, though it reads other pixels than the scalar form at the edges:
    /// <list type="bullet">
    /// <item>The left pixel stops one short of the last column, so that its right neighbour is always in the image. A point past the last centre then has share 1 of that neighbour, and p + (q - p) · 1 is q for whole p and q, the pixel the scalar form takes twice.</item>
    /// <item>The rows cannot stop short the same way, since the two interpolated values are not whole. On the last row the lower pair is the upper one again, as in the scalar form.</item>
    /// <item>The scalar form clamps the position, this one the share of the next pixel, to 0 and 1. Inside the image neither changes anything, and outside both leave the edge pixel.</item>
    /// <item>A point that is no number has a share that is none, and its module is light.</item>
    /// </list>
    /// Where the columns are no multiple of four, the last step of a row starts early and overlaps the one before it. The modules both take map to the same points, so the second time writes them as they are and finds no change in them. The rest it is the first to sample.
    /// The pixel indices are clamped into the image, so the reads need no bounds check.
    /// </remarks>
    internal static bool SampleVector128<TMap>(in TMap map, ReadOnlySpan<byte> luminance, int width, int height, float midpoint, int columns, int rows, Span<byte> modules)
        where TMap : struct, IGridMap
    {
        ref var pixels = ref MemoryMarshal.GetReference(luminance);
        ref var grid = ref MemoryMarshal.GetReference(modules);
        var changed = 0u;
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column += 4)
            {
                var start = Math.Min(column, columns - 4);
                changed |= SampleFour(map, ref pixels, width, height, midpoint, start, row, ref Unsafe.Add(ref grid, row * columns + start));
            }
        }
        return changed != 0;
    }

    /// <summary>The four modules of <paramref name="row"/> from <paramref name="column"/> on, written over <paramref name="destination"/>. The bits that changed are returned.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint SampleFour<TMap>(in TMap map, ref byte pixels, int width, int height, float midpoint, int column, int row, ref byte destination)
        where TMap : struct, IGridMap
    {
        var u = Vector128.Create(0.5f, 1.5f, 2.5f, 3.5f) + Vector128.Create((float)column);
        map.Map(u, Vector128.Create(row + 0.5f), out var x, out var y);
        var dark = Vector128.LessThan(Interpolate(ref pixels, width, height, x, y), Vector128.Create(midpoint)).AsUInt32() & Vector128<uint>.One;

        var words = Vector128.Narrow(dark, dark);
        var written = Vector128.Narrow(words, words).AsUInt32().ToScalar();
        var changed = Unsafe.ReadUnaligned<uint>(ref destination) ^ written;
        Unsafe.WriteUnaligned(ref destination, written);
        return changed;
    }

    /// <summary>The luminance at four points, each lane <see cref="LuminanceSampler.Bilinear"/> of its point to the bit, on an image two pixels wide or more with sides up to <see cref="VectorCast.MaxExactFloatSide"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Vector128<float> Interpolate(ref byte pixels, int width, int height, Vector128<float> x, Vector128<float> y)
    {
        x -= Vector128.Create(0.5f);
        y -= Vector128.Create(0.5f);
        var left = VectorCast.ToPixel(x, Vector128.Create((float)(width - 2)));
        var top = VectorCast.ToPixel(y, Vector128.Create((float)(height - 1)));
        var shareRight = VectorCast.ToUnit(x - Vector128.ConvertToSingle(left));
        var shareBelow = VectorCast.ToUnit(y - Vector128.ConvertToSingle(top));
        var stride = Vector128.Create(width);
        var above = top * stride + left;
        var below = above + (Vector128.LessThan(top, Vector128.Create(height - 1)) & stride);
        var four = Vector128.Create(
            FourPixels(ref pixels, above.GetElement(0), below.GetElement(0)),
            FourPixels(ref pixels, above.GetElement(1), below.GetElement(1)),
            FourPixels(ref pixels, above.GetElement(2), below.GetElement(2)),
            FourPixels(ref pixels, above.GetElement(3), below.GetElement(3))).AsInt32();

        var low = Vector128.Create(0xFF);
        var topLeft = four & low;
        var topRight = Vector128.ShiftRightLogical(four, 8) & low;
        var bottomLeft = Vector128.ShiftRightLogical(four, 16) & low;
        var bottomRight = Vector128.ShiftRightLogical(four, 24);
        var upper = Vector128.ConvertToSingle(topLeft) + Vector128.ConvertToSingle(topRight - topLeft) * shareRight;
        var lower = Vector128.ConvertToSingle(bottomLeft) + Vector128.ConvertToSingle(bottomRight - bottomLeft) * shareRight;
        return upper + (lower - upper) * shareBelow;
    }

    /// <summary>The pixels at <paramref name="above"/> and <paramref name="below"/>, each with its right neighbour: from the low byte up top left, top right, bottom left, bottom right.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint FourPixels(ref byte pixels, int above, int below)
    {
        var upper = Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref pixels, above));
        var lower = Unsafe.ReadUnaligned<ushort>(ref Unsafe.Add(ref pixels, below));
        if (!BitConverter.IsLittleEndian)
        {
            upper = BinaryPrimitives.ReverseEndianness(upper);
            lower = BinaryPrimitives.ReverseEndianness(lower);
        }
        return upper | (uint)lower << 16;
    }
}
#endif
