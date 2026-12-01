using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// Where a sampler reads when a module's coordinate is not a pixel: every tier takes the same pixel, whatever the runtime's cast
/// does with NaN or a value past the int range (CoreCLR saturates from .NET 9 on, but .NET 8 on x64 and the WebAssembly interpreter
/// write <see cref="int.MinValue"/>). Past the right edge reads the last column, anything left of it or NaN the first.
/// </summary>
/// <remarks>
/// Every module of a grid maps to the same x (the transform ignores the grid), and the image is dark in exactly the column the
/// sampler must read, so any other column shows as a light module.
/// </remarks>
public class PixelCoordinateEdgeTest
{
    private const int Width = 16;
    private const int Height = 4;

    public static IEnumerable<(float X, int Column)> Coordinates() =>
    [
        (float.NaN, 0),
        (float.NegativeInfinity, 0),
        (-1e20f, 0),
        (-2147483904f, 0),
        (-3.5f, 0),
        (-0.5f, 0),
        (0f, 0),
        (3.7f, 3),
        (15.99f, 15),
        (16f, 15),
        (1e6f, 15),
        (2147483648f, 15),
        (1e20f, 15),
        (float.PositiveInfinity, 15),
    ];

    private static byte[] DarkColumn(int column)
    {
        var luminance = new byte[Width * Height];
        luminance.AsSpan().Fill(255);
        for (var y = 0; y < Height; y++)
            luminance[y * Width + column] = 0;
        return luminance;
    }

    [Test]
    [MethodDataSource(nameof(Coordinates))]
    public async Task StandardQRSamplers_ReadTheEdgeColumn(float x, int column)
    {
        var luminance = DarkColumn(column);
        var transform = PerspectiveTransform.FromCoefficients(0f, 0f, x, 0f, 0f, 1.5f, 0f, 0f, 1f);
        const int Dimension = 21;

        var scalar = new byte[Dimension * Dimension];
        PerspectiveGridSampler.SampleScalar(luminance, Width, Height, 128, transform, Dimension, scalar);
        await Assert.That(scalar.All(m => m == 1)).IsTrue().Because($"scalar, x = {x:R}");
#if NET8_0_OR_GREATER
        if (System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated)
        {
            var vector = new byte[Dimension * Dimension];
            PerspectiveGridSampler.SampleVector128(luminance, Width, Height, 128, transform, Dimension, vector);
            await Assert.That(vector.All(m => m == 1)).IsTrue().Because($"128-bit, x = {x:R}");
        }
        if (System.Runtime.Intrinsics.Vector256.IsHardwareAccelerated)
        {
            var vector = new byte[Dimension * Dimension];
            PerspectiveGridSampler.SampleVector256(luminance, Width, Height, 128, transform, Dimension, vector);
            await Assert.That(vector.All(m => m == 1)).IsTrue().Because($"256-bit, x = {x:R}");
        }
#endif
    }

    [Test]
    [MethodDataSource(nameof(Coordinates))]
    public async Task MicroQRSamplers_ReadTheEdgeColumn(float x, int column)
    {
        var luminance = DarkColumn(column);
        const int Size = 11;

        var scalar = new byte[Size * Size];
        MicroQRImageDecoder.SampleGridScalar(luminance, Width, Height, 128, x, 1.5f, 0f, 0f, 0f, 0f, Size, scalar);
        await Assert.That(scalar.All(m => m == 1)).IsTrue().Because($"scalar, x = {x:R}");
#if NET8_0_OR_GREATER
        if (System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated)
        {
            var vector = new byte[Size * Size];
            MicroQRImageDecoder.SampleGridVector128(luminance, Width, Height, 128, x, 1.5f, 0f, 0f, 0f, 0f, Size, vector);
            await Assert.That(vector.All(m => m == 1)).IsTrue().Because($"128-bit, x = {x:R}");
        }
#endif
    }

    [Test]
    [MethodDataSource(nameof(Coordinates))]
    public async Task RmQRSamplers_ReadTheEdgeColumn(float x, int column)
    {
        var luminance = DarkColumn(column);
        const int Columns = 27;
        const int Rows = 7;

        // Projective (a33 other than 1) and affine: the 128-bit sampler has a variant for each
        foreach (var transform in new[]
        {
            PerspectiveTransform.FromCoefficients(0f, 0f, x, 0f, 0f, 1.5f, 0f, 0f, 1f),
            PerspectiveTransform.FromCoefficients(0f, 0f, x * 2f, 0f, 0f, 3f, 0f, 0f, 2f),
        })
        {
            var scalar = new byte[Columns * Rows];
            RmQRImageDecoder.SampleGridScalar(luminance, Width, Height, 128, transform, Columns, Rows, scalar);
            await Assert.That(scalar.All(m => m == 1)).IsTrue().Because($"scalar, x = {x:R}, a33 = {transform.a33}");
#if NET8_0_OR_GREATER
            if (System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated)
            {
                var vector = new byte[Columns * Rows];
                RmQRImageDecoder.SampleGridSimd128(luminance, Width, Height, 128, transform, Columns, Rows, vector);
                await Assert.That(vector.All(m => m == 1)).IsTrue().Because($"128-bit, x = {x:R}, a33 = {transform.a33}");
            }
#endif
        }
    }

    /// <summary>
    /// Sides from 2^24 on, where a float stops holding every column. The last column of 16,777,218 rounds down to another column, and that
    /// of 16,777,220 rounds up to the width itself.
    /// </summary>
    public static IEnumerable<(int Side, bool Tall)> SidesPastExactFloats() =>
    [
        (1 << 24, false),
        ((1 << 24) + 2, false),
        ((1 << 24) + 4, false),
        (1 << 24, true),
        ((1 << 24) + 2, true),
        ((1 << 24) + 4, true),
    ];

    // Past every side above, so each sampler must clamp it to the last pixel
    private const float PastTheSide = 1 << 25;

    /// <summary>
    /// One pixel thick and light but for its last pixel. The array goes on past the image, light too, so a read past the image is a light
    /// module and stays inside the array.
    /// </summary>
    private static byte[] DarkLastPixel(int side)
    {
        var pixels = new byte[side + 64];
        pixels.AsSpan().Fill(255);
        pixels[side - 1] = 0;
        return pixels;
    }

    [Test]
    [MethodDataSource(nameof(SidesPastExactFloats))]
    public async Task StandardQRSampler_SidePastExactFloats_ReadsTheLastPixel(int side, bool tall)
    {
        var pixels = DarkLastPixel(side);
        var (width, height) = tall ? (1, side) : (side, 1);
        var transform = PerspectiveTransform.FromCoefficients(0f, 0f, PastTheSide, 0f, 0f, PastTheSide, 0f, 0f, 1f);
        const int Dimension = 21;

        var modules = new byte[Dimension * Dimension];
        PerspectiveGridSampler.Sample(pixels.AsSpan(0, side), width, height, 128, transform, Dimension, modules);
        await Assert.That(modules.All(m => m == 1)).IsTrue().Because($"{width} x {height}");
    }

    [Test]
    [MethodDataSource(nameof(SidesPastExactFloats))]
    public async Task MicroQRSampler_SidePastExactFloats_ReadsTheLastPixel(int side, bool tall)
    {
        var pixels = DarkLastPixel(side);
        var (width, height) = tall ? (1, side) : (side, 1);
        const int Size = 11;

        var modules = new byte[Size * Size];
        MicroQRImageDecoder.SampleGrid(pixels.AsSpan(0, side), width, height, 128, PastTheSide, PastTheSide, 0f, 0f, 0f, 0f, Size, modules);
        await Assert.That(modules.All(m => m == 1)).IsTrue().Because($"{width} x {height}");
    }

    [Test]
    [MethodDataSource(nameof(SidesPastExactFloats))]
    public async Task RmQRSampler_SidePastExactFloats_ReadsTheLastPixel(int side, bool tall)
    {
        var pixels = DarkLastPixel(side);
        var (width, height) = tall ? (1, side) : (side, 1);
        const int Columns = 27;
        const int Rows = 7;

        // Affine and projective (a33 other than 1): the 128-bit sampler has a variant for each, and neither checks its reads
        foreach (var transform in new[]
        {
            PerspectiveTransform.FromCoefficients(0f, 0f, PastTheSide, 0f, 0f, PastTheSide, 0f, 0f, 1f),
            PerspectiveTransform.FromCoefficients(0f, 0f, PastTheSide * 2f, 0f, 0f, PastTheSide * 2f, 0f, 0f, 2f),
        })
        {
            var modules = new byte[Columns * Rows];
            RmQRImageDecoder.SampleGrid(pixels.AsSpan(0, side), width, height, 128, transform, Columns, Rows, modules);
            await Assert.That(modules.All(m => m == 1)).IsTrue().Because($"{width} x {height}, a33 = {transform.a33}");
#if NET8_0_OR_GREATER
            if (System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated)
            {
                modules.AsSpan().Clear();
                RmQRImageDecoder.SampleGridSimd128(pixels.AsSpan(0, side), width, height, 128, transform, Columns, Rows, modules);
                await Assert.That(modules.All(m => m == 1)).IsTrue().Because($"128-bit, {width} x {height}, a33 = {transform.a33}");
            }
#endif
        }
    }

    /// <summary>The Standard QR timing check reads one point at a time and takes the same pixel as the grid.</summary>
    [Test]
    [MethodDataSource(nameof(Coordinates))]
    public async Task StandardQRPointReader_ReadsTheEdgeColumn(float x, int column)
    {
        var luminance = DarkColumn(column);
        var transform = PerspectiveTransform.FromCoefficients(0f, 0f, x, 0f, 0f, 1.5f, 0f, 0f, 1f);

        await Assert.That(Internals.StandardQR.QRImageDecoder.IsDarkAt(luminance, Width, Height, 128, default, transform, 0.5f, 0.5f)).IsTrue().Because($"x = {x:R}");
    }

    /// <summary>The rMQR format and timing checks read one point at a time: NaN reads light, anything else the pixel the grid takes.</summary>
    [Test]
    [MethodDataSource(nameof(Coordinates))]
    public async Task RmQRPointReader_ReadsTheEdgeColumn(float x, int column)
    {
        var luminance = DarkColumn(column);
        foreach (var transform in new[]
        {
            PerspectiveTransform.FromCoefficients(0f, 0f, x, 0f, 0f, 1.5f, 0f, 0f, 1f),
            PerspectiveTransform.FromCoefficients(0f, 0f, x * 2f, 0f, 0f, 3f, 0f, 0f, 2f),
        })
        {
            var dark = RmQRImageDecoder.SampleDark(luminance, Width, Height, 128, transform, 0.5f, 0.5f);
            await Assert.That(dark).IsEqualTo(!float.IsNaN(x)).Because($"x = {x:R}, a33 = {transform.a33}");
        }
    }

    /// <summary>The Micro QR timing-line fit reads a point only inside the image: NaN, left of it and past its right edge are outside.</summary>
    [Test]
    [MethodDataSource(nameof(Coordinates))]
    public async Task MicroQRPointReader_ReadsInsideTheImageOnly(float x, int column)
    {
        var luminance = DarkColumn(column);
        var inside = MicroQRImageDecoder.IsDarkAt(luminance, Width, Height, 128, x, 1.5f, out var dark);

        var expected = x >= 0f && x < Width;
        await Assert.That(inside).IsEqualTo(expected).Because($"x = {x:R}");
        await Assert.That(dark).IsEqualTo(expected).Because($"x = {x:R}");
    }

    /// <summary>A lattice point at NaN is neither inside nor outside the image: it is skipped, not read, on every tier.</summary>
    [Test]
    public async Task SubFinderLattice_SkipsNaNPoints()
    {
        var luminance = DarkColumn(0);
        var dark = new ulong[RmQRImageDecoder.MaxSubFinderScreenRows];
        var light = new ulong[RmQRImageDecoder.MaxSubFinderScreenRows];

        RmQRImageDecoder.ClassifySubFinderLatticeScalar(luminance, Width, Height, 128, float.NaN, 1.5f, 1f, 0f, 0f, 1f, 9, 0.1f, 0.1f, dark, light);
        await Assert.That(dark.All(b => b == 0) && light.All(b => b == 0)).IsTrue().Because("scalar");
#if NET8_0_OR_GREATER
        if (System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated)
        {
            Array.Clear(dark);
            Array.Clear(light);
            RmQRImageDecoder.ClassifySubFinderLatticeVector128(luminance, Width, Height, 128, float.NaN, 1.5f, 1f, 0f, 0f, 1f, 9, 0.1f, 0.1f, dark, light);
            await Assert.That(dark.All(b => b == 0) && light.All(b => b == 0)).IsTrue().Because("128-bit");
        }
#endif
    }
}
