using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// Standard QR's two re-reads of a failed grid against the loops they were before their modules were sampled together, transcribed: the sums of nine samples a module the module-space read compares, on every tier, and the grids both reads give.
/// </summary>
/// <remarks>A module that differs would be decoded where it was not, so the read of a damaged symbol could change.</remarks>
public class ModuleLevelsParityTest
{
    /// <summary>The tier the library takes, beside the ones called directly: 0 scalar, 128 and 256.</summary>
    private const int Dispatch = -1;

    /// <summary>Standard QR's sizes leave a vector step one module or five. The others leave every remainder.</summary>
    private static readonly int[] Dimensions = [21, 25, 29, 45, 57, 8, 9, 10, 11, 12, 13, 14, 15, 16];

    [Test]
    [Arguments(Dispatch)]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task ModuleLevels_MatchesTheLoop(int tier)
    {
        if (!IsAccelerated(tier))
        {
            Skip.Test($"Vector{tier} not accelerated on this machine");
            return;
        }

        var random = new Random(17);
        var mismatches = 0;
        var first = "";
        int pastEdge = 0, noNumber = 0, noNumberNearest = 0;
        foreach (var dimension in Dimensions)
        {
            // Every kind of grid with every kind of image, each way of sampling and each polarity
            for (var i = 0; i < 5 * 4 * 4 * 2; i++)
            {
                var nearest = (i & 1) != 0;
                var negative = (i & 2) != 0;
                var (luminance, width, height) = Image(random, i / 4 % 4);
                var transform = Grid(random, i / 16 % 5, width, height, dimension);
                var want = Reference(luminance, width, height, transform, dimension, nearest, negative, ref pastEdge, ref nearest ? ref noNumberNearest : ref noNumber);

                var levels = new int[want.Length + 8];
                levels.AsSpan().Fill(-7);
                ModuleLevels(tier, luminance, width, height, transform, dimension, nearest, negative, levels.AsSpan(0, want.Length));
                var at = levels.AsSpan(0, want.Length).CommonPrefixLength(want);
                if ((at < want.Length || levels.AsSpan(want.Length).IndexOfAnyExcept(-7) >= 0) && mismatches++ == 0)
                    first = $"{dimension} modules, case {i} on {width}x{height}, nearest {nearest}, negative {negative}: " + (at < want.Length ? $"module ({at % dimension}, {at / dimension}) sums to {levels[at]}, by the loop {want[at]}" : "wrote past the grid");
            }
        }

        await Assert.That(mismatches).IsEqualTo(0).Because(first);
        await Assert.That(pastEdge).IsGreaterThan(50_000).Because("the edge pixels stand for the points past them, and those have to be met");
        await Assert.That(noNumber).IsGreaterThan(2_000).Because("a sum that is no number is 0, and has to be met");
        await Assert.That(noNumberNearest).IsGreaterThan(2_000).Because("a coordinate that is no number is clamped to 0 without the other one, and has to be met");
    }

    /// <summary>One pixel wide, where a pixel has no right neighbour, and grids under eight and four modules a side, which the dispatch gives a lower tier.</summary>
    [Test]
    public async Task ModuleLevels_TooSmallForAVectorTier_MatchesTheLoop()
    {
        var random = new Random(5);
        var mismatches = new List<string>();
        var ignored = 0;
        foreach (var (width, height) in new[] { (1, 1), (1, 9), (2, 1), (2, 2), (3, 1), (40, 40) })
        {
            foreach (var dimension in new[] { 1, 3, 4, 5, 7, 8, 21 })
            {
                for (var trial = 0; trial < 20; trial++)
                {
                    var luminance = new byte[width * height];
                    random.NextBytes(luminance);
                    var transform = Grid(random, 1, width, height, dimension);
                    var want = Reference(luminance, width, height, transform, dimension, (trial & 1) != 0, negative: false, ref ignored, ref ignored);
                    var levels = new int[want.Length];
                    ModuleLevels(Dispatch, luminance, width, height, transform, dimension, (trial & 1) != 0, negative: false, levels);
                    if (!levels.AsSpan().SequenceEqual(want))
                        mismatches.Add($"{dimension} modules on {width}x{height}, trial {trial}");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>The image ends where readable memory does, under samples from just inside the last pixel's centre to past the image's far corner: a read past it takes the process down.</summary>
    /// <remarks>The sums are managed memory, since every tier writes them through bounds-checked spans.</remarks>
    [Test]
    [Arguments(Dispatch)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task ModuleLevels_AtTheImagesEnd_StaysInside(int tier)
    {
        if (!PageEndMemory.IsSupported || !IsAccelerated(tier))
        {
            Skip.Test("No protected page, or the tier is not accelerated on this machine");
            return;
        }

        var random = new Random(13);
        using var imageMemory = new PageEndMemory();
        var mismatches = new List<string>();
        var ignored = 0;
        foreach (var dimension in Dimensions)
        {
            foreach (var (width, height) in new[] { (2, 1), (2, 2), (37, 1), (40, 31) })
            {
                foreach (var nearest in new[] { false, true })
                {
                    var pixels = new byte[width * height];
                    random.NextBytes(pixels);
                    var transform = PerspectiveTransform.FromCoefficients(0.02f, 0f, width - 0.7f, 0f, 0.05f, height - 0.7f, 0f, 0f, 1f);
                    var want = Reference(pixels, width, height, transform, dimension, nearest, negative: false, ref ignored, ref ignored);
                    var levels = new int[want.Length];
                    ModuleLevels(tier, imageMemory.AtPageEnd(pixels), width, height, transform, dimension, nearest, negative: false, levels);
                    if (!levels.AsSpan().SequenceEqual(want))
                        mismatches.Add($"{dimension} modules on {width}x{height}, nearest {nearest}");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>
    /// Sides about 2^24, past which a float no longer holds every column and the dispatch leaves the vector tiers: their clamp to the last pixel would take another, or one past the image.
    /// The pixels alternate along the side, so a tier that takes the neighbour of the loop's pixel shows.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ModuleLevels_SidesPastExactFloats_MatchesTheLoop(bool tall)
    {
        const int Dimension = 21;
        var mismatches = new List<string>();
        var ignored = 0;
        // Two pixels wide where it is tall, as an image one pixel wide is off the vector tiers for its width
        var across = tall ? 2 : 1;
        // The array goes on past the image, so that a read past it stays inside the array
        var pixels = new byte[across * ((1 << 24) + 64)];
        for (var i = 0; i < pixels.Length; i++)
            pixels[i] = (i / across & 1) == 0 ? (byte)40 : (byte)200;
        var pastTheSide = PerspectiveTransform.FromCoefficients(0f, 0f, 1 << 25, 0f, 0f, 1 << 25, 0f, 0f, 1f);
        for (var side = 1 << 24; side <= (1 << 24) + 4; side++)
        {
            var (width, height) = tall ? (across, side) : (side, across);
            foreach (var nearest in new[] { false, true })
            {
                var luminance = pixels.AsSpan(0, width * height);
                var want = Reference(luminance, width, height, pastTheSide, Dimension, nearest, negative: false, ref ignored, ref ignored);
                var levels = new int[want.Length];
                ModuleLevels(Dispatch, luminance, width, height, pastTheSide, Dimension, nearest, negative: false, levels);
                if (!levels.AsSpan().SequenceEqual(want))
                    mismatches.Add($"{width}x{height}, nearest {nearest}: {levels[0]}, by the loop {want[0]}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>The module-space grid as a whole: a module is dark when its sum is no more than the mean of the sums in the window around it, taken here module by module.</summary>
    [Test]
    public async Task SampleGridInModuleSpace_MatchesTheLoop()
    {
        var random = new Random(23);
        var mismatches = new List<string>();
        var ignored = 0;
        var dark = 0;
        foreach (var dimension in new[] { 21, 25, 45, 57 })
        {
            for (var i = 0; i < 16; i++)
            {
                var nearest = (i & 1) != 0;
                var negative = (i & 2) != 0;
                var (luminance, width, height) = Image(random, i / 4);
                var transform = Grid(random, 1, width, height, dimension);
                var levels = Reference(luminance, width, height, transform, dimension, nearest, negative, ref ignored, ref ignored);
                var reach = Math.Max(4, dimension / 8);
                var want = new byte[levels.Length];
                for (var v = 0; v < dimension; v++)
                {
                    for (var u = 0; u < dimension; u++)
                    {
                        long total = 0;
                        var count = 0;
                        for (var y = Math.Max(0, v - reach); y <= Math.Min(dimension - 1, v + reach); y++)
                        {
                            for (var x = Math.Max(0, u - reach); x <= Math.Min(dimension - 1, u + reach); x++)
                            {
                                total += levels[y * dimension + x];
                                count++;
                            }
                        }
                        want[v * dimension + u] = (long)levels[v * dimension + u] * count <= total ? (byte)1 : (byte)0;
                        dark += want[v * dimension + u];
                    }
                }

                var modules = new byte[want.Length];
                QRImageDecoder.SampleGridInModuleSpace(luminance, width, height, transform, dimension, nearest, negative, new int[QRImageDecoder.ModuleSpaceScratchLength(dimension)], modules);
                if (!modules.AsSpan().SequenceEqual(want))
                    mismatches.Add($"{dimension} modules, case {i}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
        await Assert.That(dark).IsGreaterThan(10_000);
    }

    /// <summary>The coverage re-read as this decoder calls the shared sampler, whose tiers <see cref="CoverageSamplerParityTest"/> compares.</summary>
    [Test]
    public async Task SampleGridByCoverage_MatchesTheLoop()
    {
        var random = new Random(29);
        var mismatches = new List<string>();
        var dark = 0;
        var total = 0;
        foreach (var dimension in new[] { 21, 25, 45, 57, 177 })
        {
            for (var i = 0; i < 20; i++)
            {
                var (luminance, width, height) = Image(random, i % 4);
                var transform = Grid(random, i / 4, width, height, dimension);
                var midpoint = random.Next(60, 196) + 0.5f;
                var want = new byte[dimension * dimension];
                for (var v = 0; v < dimension; v++)
                {
                    for (var u = 0; u < dimension; u++)
                    {
                        Map(transform, u + 0.5f, v + 0.5f, out var x, out var y);
                        want[v * dimension + u] = Bilinear(luminance, width, height, x, y) < midpoint ? (byte)1 : (byte)0;
                        dark += want[v * dimension + u];
                    }
                }
                total += want.Length;

                // The buffer holds another grid's re-read, not 0 and 1 alone
                var modules = new byte[want.Length];
                random.NextBytes(modules);
                QRImageDecoder.SampleGridByCoverage(luminance, width, height, midpoint, transform, dimension, modules);
                if (!modules.AsSpan().SequenceEqual(want))
                    mismatches.Add($"{dimension} modules, case {i}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
        await Assert.That(dark).IsBetween(total / 5, total * 4 / 5);
    }

    private static bool IsAccelerated(int tier) => tier switch
    {
        128 => Vector128.IsHardwareAccelerated,
        256 => Vector256.IsHardwareAccelerated,
        _ => true,
    };

    private static void ModuleLevels(int tier, ReadOnlySpan<byte> luminance, int width, int height, in PerspectiveTransform transform, int dimension, bool nearest, bool negative, Span<int> levels)
    {
        switch (tier)
        {
            case 0:
                QRImageDecoder.ModuleLevelsScalar(luminance, width, height, transform, dimension, nearest, negative, levels);
                break;
            case 128:
                QRImageDecoder.ModuleLevelsVector128(luminance, width, height, transform, dimension, nearest, negative, levels);
                break;
            case 256:
                QRImageDecoder.ModuleLevelsVector256(luminance, width, height, transform, dimension, nearest, negative, levels);
                break;
            default:
                QRImageDecoder.ModuleLevels(luminance, width, height, transform, dimension, nearest, negative, levels);
                break;
        }
    }

    /// <summary>Each module's sum by the loop as it was: nine samples 0.15 of a module apart, row by row, with a sum that is no number at 0.</summary>
    private static int[] Reference(ReadOnlySpan<byte> luminance, int width, int height, in PerspectiveTransform transform, int dimension, bool nearest, bool negative, ref int pastEdge, ref int noNumber)
    {
        const float Step = 0.3f / 2;
        var levels = new int[dimension * dimension];
        for (var v = 0; v < dimension; v++)
        {
            for (var u = 0; u < dimension; u++)
            {
                Map(transform, u + 0.5f, v + 0.5f, out var x, out var y);
                Map(transform, u + 0.5f + Step, v + 0.5f, out var ux, out var uy);
                Map(transform, u + 0.5f, v + 0.5f + Step, out var vx, out var vy);
                ux -= x;
                uy -= y;
                vx -= x;
                vy -= y;
                pastEdge += x < 0.5f || y < 0.5f || x > width - 0.5f || y > height - 0.5f ? 1 : 0;
                noNumber += float.IsNaN(x) || float.IsNaN(y) ? 1 : 0;
                var level = 0f;
                for (var j = -1; j <= 1; j++)
                {
                    for (var i = -1; i <= 1; i++)
                    {
                        var sx = x + i * ux + j * vx;
                        var sy = y + i * uy + j * vy;
                        level += nearest ? luminance[Pixel(sy, height) * width + Pixel(sx, width)] : Bilinear(luminance, width, height, sx, sy);
                    }
                }
                var sum = float.IsNaN(level) ? 0 : (int)(level + 0.5f);
                levels[v * dimension + u] = negative ? 9 * 255 - sum : sum;
            }
        }
        return levels;

        static int Pixel(float at, int side) => float.IsNaN(at) || at < 0f ? 0 : at >= side ? side - 1 : (int)at;
    }

    private static void Map(in PerspectiveTransform t, float u, float v, out float x, out float y)
    {
        var denominator = t.a13 * u + t.a23 * v + t.a33;
        x = (t.a11 * u + t.a21 * v + t.a31) / denominator;
        y = (t.a12 * u + t.a22 * v + t.a32) / denominator;
    }

    private static float Bilinear(ReadOnlySpan<byte> luminance, int width, int height, float x, float y)
    {
        x = Math.Max(Math.Min(x - 0.5f, width - 1f), 0f);
        y = Math.Max(Math.Min(y - 0.5f, height - 1f), 0f);
        if (float.IsNaN(x) || float.IsNaN(y))
            return float.NaN;
        var x0 = Math.Min((int)Math.Floor(x), width - 1);
        var y0 = Math.Min((int)Math.Floor(y), height - 1);
        var x1 = Math.Min(x0 + 1, width - 1);
        var y1 = Math.Min(y0 + 1, height - 1);
        int topLeft = luminance[y0 * width + x0], topRight = luminance[y0 * width + x1];
        int bottomLeft = luminance[y1 * width + x0], bottomRight = luminance[y1 * width + x1];
        var upper = topLeft + (topRight - topLeft) * (x - x0);
        var lower = bottomLeft + (bottomRight - bottomLeft) * (x - x0);
        return upper + (lower - upper) * (y - y0);
    }

    /// <summary>Noise and blocks with a little noise, on images down to two pixels wide and one high.</summary>
    private static (byte[] Luminance, int Width, int Height) Image(Random random, int variant)
    {
        var (width, height) = variant switch
        {
            0 or 1 => (random.Next(60, 300), random.Next(60, 300)),
            2 => (random.Next(2, 12), random.Next(1, 12)),
            _ => (random.Next(20, 80), random.Next(20, 80)),
        };
        var luminance = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                luminance[y * width + x] = variant == 1 ? (byte)Math.Clamp((((x / 5 + y / 5) & 1) * 190) + 30 + random.Next(-20, 21), 0, 255) : (byte)random.Next(256);
        }
        return (luminance, width, height);
    }

    /// <summary>
    /// A grid about as large as the image: 0 flat and 1 in perspective, some of it past the edges, 2 with a coefficient that is huge, infinite or no number,
    /// 3 with the line it sends to infinity through the centres of a column and the x numerator 0 there too, 4 with that line through a row.
    /// </summary>
    private static PerspectiveTransform Grid(Random random, int kind, int width, int height, int dimension)
    {
        float Near(float value, float spread) => value + (float)(random.NextDouble() * 2 - 1) * spread;
        float pitchX = (float)width / dimension, pitchY = (float)height / dimension;
        var pole = random.Next(dimension) + 0.5f;
        if (kind == 3)
            return PerspectiveTransform.FromCoefficients(width, 0f, -width * pole, 3f, height, 2f, 1f, 0f, -pole);
        if (kind == 4)
            return PerspectiveTransform.FromCoefficients(width, 3f, 2f, 0f, height, -height * pole, 0f, -1f, pole);
        float[] c =
        [
            Near(pitchX, pitchX * 0.3f), Near(0f, pitchX * 0.2f), Near(0f, width * 0.1f),
            Near(0f, pitchY * 0.2f), Near(pitchY, pitchY * 0.3f), Near(0f, height * 0.1f),
            kind == 0 ? 0f : Near(0f, 0.004f), kind == 0 ? 0f : Near(0f, 0.004f), 1f,
        ];
        if (kind == 2)
            c[random.Next(9)] = random.Next(4) switch { 0 => float.NaN, 1 => float.PositiveInfinity, 2 => float.NegativeInfinity, _ => Near(0f, 1e12f) };
        return PerspectiveTransform.FromCoefficients(c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], c[8]);
    }
}
