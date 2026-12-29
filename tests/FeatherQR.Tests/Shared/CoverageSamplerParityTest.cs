using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;
using FeatherQR.Internals.RmQR;
using TUnit.Assertions.Enums;

namespace FeatherQR.Tests;

/// <summary>
/// The grid sampled by coverage against the loop it was before its modules were sampled together, transcribed: the same modules, and the same answer to whether one changed, on every tier and through every grid a decoder samples by it.
/// </summary>
/// <remarks>A module that differs would be decoded where it was not, so the read of a damaged symbol could change.</remarks>
public class CoverageSamplerParityTest
{
    /// <summary>The tier the library takes, beside the ones called directly: 0 scalar, 128 and 256.</summary>
    private const int Dispatch = -1;

    /// <summary>Micro QR's sizes, the rMQR widths, two of Standard QR's sizes, and widths that leave a vector step every remainder.</summary>
    private static readonly (int Columns, int Rows)[] Grids =
    [
        (11, 11), (13, 13), (15, 15), (17, 17),
        (27, 11), (43, 7), (59, 9), (77, 13), (99, 15), (139, 17),
        (21, 21), (45, 45),
        (8, 3), (9, 2), (10, 3), (12, 2), (14, 5), (16, 1),
    ];

    /// <summary>Which of the decoders' grids maps the modules.</summary>
    private const int GridKinds = 4;

    [Test]
    [Arguments(Dispatch)]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Sample_MatchesTheLoop(int tier)
    {
        if (!IsAccelerated(tier))
        {
            Skip.Test($"Vector{tier} not accelerated on this machine");
            return;
        }

        var random = new Random(21);
        var mismatches = 0;
        var first = "";
        int dark = 0, light = 0, ties = 0, pastEdge = 0, noNumber = 0, changedGrids = 0, unchangedGrids = 0;
        for (var i = 0; i < 40 * Grids.Length * GridKinds; i++)
        {
            var (columns, rows) = Grids[i % Grids.Length];
            var kind = i / Grids.Length % GridKinds;
            var variant = i / (Grids.Length * GridKinds);
            var (luminance, width, height) = Image(random, variant);
            var frame = Frame.Build(random, width, height, columns, rows, degenerate: variant % 5 == 4, projective: kind != 0);

            // Every other variant splits at the very level of one of the modules, which is then light, unless that module's point is no number
            var levels = Reference(luminance, width, height, frame, columns, rows);
            var tie = levels[random.Next(levels.Length)];
            var midpoint = (variant & 1) == 0 && !float.IsNaN(tie) ? tie : random.Next(1, 255) + 0.5f;
            var want = new byte[columns * rows];
            for (var k = 0; k < want.Length; k++)
            {
                want[k] = levels[k] < midpoint ? (byte)1 : (byte)0;
                dark += want[k];
                light += 1 - want[k];
                ties += levels[k] == midpoint ? 1 : 0;
                noNumber += float.IsNaN(levels[k]) ? 1 : 0;
            }
            pastEdge += frame.PointsPastTheEdge(width, height, columns, rows);

            // Sampled before as noise, as the same grid, and as one off in a single module
            for (var before = 0; before < 3; before++)
            {
                var modules = new byte[want.Length + 16];
                modules.AsSpan().Fill(0xEE);
                want.CopyTo(modules, 0);
                if (before == 0)
                {
                    for (var k = 0; k < want.Length; k++)
                        modules[k] = (byte)random.Next(2);
                }
                else if (before == 2)
                {
                    modules[random.Next(want.Length)] ^= 1;
                }
                var wantChanged = !modules.AsSpan(0, want.Length).SequenceEqual(want);
                var gotChanged = Sample(tier, kind, frame, luminance, width, height, midpoint, columns, rows, modules);
                if (wantChanged)
                    changedGrids++;
                else
                    unchangedGrids++;

                var same = modules.AsSpan(0, want.Length).SequenceEqual(want);
                var outside = modules.AsSpan(want.Length).IndexOfAnyExcept((byte)0xEE) >= 0;
                if ((!same || gotChanged != wantChanged || outside) && mismatches++ == 0)
                {
                    var at = modules.AsSpan(0, want.Length).CommonPrefixLength(want);
                    first = $"case {i}, {columns}x{rows} by grid {kind} on {width}x{height}, before {before}: "
                        + (same ? $"changed {gotChanged}, by the loop {wantChanged}, wrote past the grid {outside}" : $"module ({at % columns}, {at / columns}), level {levels[at]:R} against {midpoint:R}");
                }
            }
        }

        await Assert.That(mismatches).IsEqualTo(0).Because(first);
        await Assert.That(dark).IsGreaterThan(50_000);
        await Assert.That(light).IsGreaterThan(50_000);
        await Assert.That(ties).IsGreaterThan(500).Because("a module at the very level of the split is light, and has to be met");
        await Assert.That(pastEdge).IsGreaterThan(10_000).Because("the edge pixels stand for the points past them, and those have to be met");
        await Assert.That(noNumber).IsGreaterThan(5_000).Because("a point that is no number is light, and has to be met");
        await Assert.That(changedGrids).IsGreaterThan(1_000);
        await Assert.That(unchangedGrids).IsGreaterThan(1_000);
    }

    /// <summary>
    /// The line a projective grid sends to infinity runs through the centres of a column, so its modules divide by exactly 0: to either infinity, or to no number where the numerator is 0 too. The columns past it have a denominator of the other sign.
    /// </summary>
    [Test]
    [Arguments(Dispatch)]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Sample_ZeroDenominator_MatchesTheLoop(int tier)
    {
        if (!IsAccelerated(tier))
        {
            Skip.Test($"Vector{tier} not accelerated on this machine");
            return;
        }

        var random = new Random(31);
        var mismatches = new List<string>();
        int positive = 0, negative = 0, noNumber = 0, belowZero = 0;
        foreach (var (columns, rows) in Grids)
        {
            var (luminance, width, height) = Image(random, variant: 0);
            for (var column = 0; column < columns; column++)
            {
                var pole = column + 0.5f;
                foreach (var sign in new[] { 1f, -1f })
                {
                    // The x numerator, the y numerator, then neither is 0 along the line as well
                    foreach (var transform in new[]
                    {
                        PerspectiveTransform.FromCoefficients(width, 0f, -width * pole, 3f, height, 2f, sign, 0f, -sign * pole),
                        PerspectiveTransform.FromCoefficients(3f, width, 2f, height, 0f, -height * pole, sign, 0f, -sign * pole),
                        PerspectiveTransform.FromCoefficients(width, 1f, 5f, -1f, -height, 2f, sign, 0f, -sign * pole),
                    })
                    {
                        var frame = new Frame(transform);
                        for (var row = 0; row < rows; row++)
                        {
                            frame.Map(pole, row + 0.5f, out var x, out var y);
                            positive += float.IsPositiveInfinity(x) || float.IsPositiveInfinity(y) ? 1 : 0;
                            negative += float.IsNegativeInfinity(x) || float.IsNegativeInfinity(y) ? 1 : 0;
                            noNumber += float.IsNaN(x) || float.IsNaN(y) ? 1 : 0;
                        }
                        belowZero += sign > 0 ? column : columns - 1 - column;

                        var want = Reference(luminance, width, height, frame, columns, rows).Select(level => level < 127.5f ? (byte)1 : (byte)0).ToArray();
                        for (var kind = 1; kind < GridKinds; kind++)
                        {
                            var modules = want.Select(m => (byte)(1 - m)).ToArray();
                            if (!Sample(tier, kind, frame, luminance, width, height, 127.5f, columns, rows, modules) || !modules.AsSpan().SequenceEqual(want))
                                mismatches.Add($"{columns}x{rows} by grid {kind}, zero at column {column}, sign {sign}");
                        }
                    }
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
        await Assert.That(positive).IsGreaterThan(1_000);
        await Assert.That(negative).IsGreaterThan(1_000);
        await Assert.That(noNumber).IsGreaterThan(1_000);
        await Assert.That(belowZero).IsGreaterThan(1_000);
    }

    /// <summary>One module changed, at every place of the grid: a step that drops a lane's change, or the last step's, would leave a grid undecoded.</summary>
    [Test]
    [Arguments(Dispatch)]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Sample_SaysThatOneModuleChanged_WhereverItLies(int tier)
    {
        if (!IsAccelerated(tier))
        {
            Skip.Test($"Vector{tier} not accelerated on this machine");
            return;
        }

        var random = new Random(4);
        var missed = new List<string>();
        foreach (var (columns, rows) in Grids)
        {
            var (luminance, width, height) = Image(random, variant: 0);
            var frame = Frame.Build(random, width, height, columns, rows, degenerate: false, projective: false);
            var want = Reference(luminance, width, height, frame, columns, rows).Select(level => level < 100.5f ? (byte)1 : (byte)0).ToArray();
            for (var k = 0; k < want.Length; k++)
            {
                var modules = want.ToArray();
                modules[k] ^= 1;
                if (!Sample(tier, 0, frame, luminance, width, height, 100.5f, columns, rows, modules) || !modules.AsSpan().SequenceEqual(want))
                    missed.Add($"{columns}x{rows} at ({k % columns}, {k / columns})");
            }
        }

        await Assert.That(missed).IsEmpty();
    }

    /// <summary>
    /// Points on and past the last row of centres, split at the very level of each module in turn. A tier that stopped a row short, as it does a column, would blend the two rows with share 1, and a + (b - a) · 1 is not always b between two values that are not whole.
    /// </summary>
    [Test]
    [Arguments(Dispatch)]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Sample_OnTheLastRow_SplitsAtTheVeryLevel(int tier)
    {
        if (!IsAccelerated(tier))
        {
            Skip.Test($"Vector{tier} not accelerated on this machine");
            return;
        }

        const int Columns = 21, Rows = 4, Width = 40, Height = 6;
        var random = new Random(37);
        var mismatches = new List<string>();
        var blendsApart = 0;
        for (var trial = 0; trial < 20; trial++)
        {
            var luminance = new byte[Width * Height];
            random.NextBytes(luminance);
            var frame = new Frame(PerspectiveTransform.FromCoefficients(1.7f + (float)random.NextDouble() * 0.1f, 0f, 0.3f, 0f, 0.5f, Height - 0.75f, 0f, 0f, 1f));
            var levels = Reference(luminance, Width, Height, frame, Columns, Rows);
            var rowAbove = Reference(luminance.AsSpan(0, Width * (Height - 1)), Width, Height - 1, frame, Columns, Rows);
            for (var k = 0; k < levels.Length; k++)
            {
                blendsApart += rowAbove[k] + (levels[k] - rowAbove[k]) < levels[k] ? 1 : 0;
                var want = levels.Select(level => level < levels[k] ? (byte)1 : (byte)0).ToArray();
                for (var kind = 0; kind < GridKinds; kind++)
                {
                    var modules = new byte[want.Length];
                    Sample(tier, kind, frame, luminance, Width, Height, levels[k], Columns, Rows, modules);
                    if (!modules.AsSpan().SequenceEqual(want))
                        mismatches.Add($"trial {trial} by grid {kind}, split at the level of module {k}");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
        await Assert.That(blendsApart).IsGreaterThan(20).Because("a blend of the two rows that falls below the last row's level has to be met");
    }

    /// <summary>Images and grids too small for a vector tier, which the dispatch gives a lower one: one pixel wide, where a pixel has no right neighbour, and under eight and four columns.</summary>
    [Test]
    public async Task Sample_TooSmallForAVectorTier_MatchesTheLoop()
    {
        var random = new Random(9);
        var mismatches = new List<string>();
        foreach (var (width, height) in new[] { (1, 1), (1, 9), (2, 1), (2, 2), (3, 1), (9, 1), (40, 40) })
        {
            foreach (var (columns, rows) in new[] { (1, 1), (2, 2), (3, 5), (4, 4), (5, 3), (7, 7), (8, 8), (11, 11) })
            {
                for (var trial = 0; trial < 20; trial++)
                {
                    var luminance = new byte[width * height];
                    random.NextBytes(luminance);
                    var frame = Frame.Build(random, width, height, columns, rows, degenerate: false, projective: false);
                    var want = Reference(luminance, width, height, frame, columns, rows).Select(level => level < 127.5f ? (byte)1 : (byte)0).ToArray();
                    var modules = want.Select(m => (byte)(1 - m)).ToArray();
                    if (!Sample(Dispatch, 0, frame, luminance, width, height, 127.5f, columns, rows, modules) || !modules.AsSpan().SequenceEqual(want))
                        mismatches.Add($"{columns}x{rows} on {width}x{height}, trial {trial}");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>
    /// Sides about 2^24, past which a float no longer holds every column and the dispatch leaves the vector tiers: their clamp to the last pixel would take another, or one past the image.
    /// The pixels alternate between dark and light along the side, so a tier that takes the neighbour of the loop's pixel shows.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Sample_SidesPastExactFloats_MatchesTheLoop(bool tall)
    {
        const int Columns = 11, Rows = 11;
        var mismatches = new List<string>();
        // Two pixels wide where it is tall, as an image one pixel wide is off the vector tiers for its width
        var across = tall ? 2 : 1;
        // The array goes on past the image, so that a read past it stays inside the array
        var pixels = new byte[across * ((1 << 24) + 64)];
        for (var i = 0; i < pixels.Length; i++)
            pixels[i] = (i / across & 1) == 0 ? (byte)40 : (byte)200;
        var pastTheSide = new Frame(PerspectiveTransform.FromCoefficients(0f, 0f, 1 << 25, 0f, 0f, 1 << 25, 0f, 0f, 1f));
        for (var side = 1 << 24; side <= (1 << 24) + 4; side++)
        {
            var (width, height) = tall ? (across, side) : (side, across);
            var luminance = pixels.AsSpan(0, width * height);
            var want = Reference(luminance, width, height, pastTheSide, Columns, Rows).Select(level => level < 127.5f ? (byte)1 : (byte)0).ToArray();
            for (var kind = 0; kind < GridKinds; kind++)
            {
                var modules = new byte[want.Length];
                Sample(Dispatch, kind, pastTheSide, luminance, width, height, 127.5f, Columns, Rows, modules);
                if (!modules.AsSpan().SequenceEqual(want))
                    mismatches.Add($"{width}x{height} by grid {kind}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>
    /// The image and the grid each end where writable memory does, and the points run from just inside the last pixel's centre to past the image's far corner: a read of a pixel's right neighbour past the last column, or a step past the last module, takes the process down.
    /// </summary>
    [Test]
    [Arguments(Dispatch)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Sample_AtTheImagesEnd_StaysInside(int tier)
    {
        if (!PageEndMemory.IsSupported || !IsAccelerated(tier))
        {
            Skip.Test("No protected page, or the tier is not accelerated on this machine");
            return;
        }

        var random = new Random(13);
        using var imageMemory = new PageEndMemory();
        using var gridMemory = new PageEndMemory();
        var mismatches = new List<string>();
        foreach (var (columns, rows) in Grids)
        {
            foreach (var (width, height) in new[] { (2, 1), (2, 2), (37, 1), (40, 31) })
            {
                var pixels = new byte[width * height];
                random.NextBytes(pixels);
                // From just inside the last pixel's centre to past the corner
                var frame = new Frame(PerspectiveTransform.FromCoefficients(0.02f, 0f, width - 0.7f, 0f, 0.05f, height - 0.7f, 0f, 0f, 1f));
                var want = Reference(pixels, width, height, frame, columns, rows).Select(level => level < 127.5f ? (byte)1 : (byte)0).ToArray();
                var modules = gridMemory.AtPageEnd(want.Length);
                modules.Clear();
                Sample(tier, 0, frame, imageMemory.AtPageEnd(pixels), width, height, 127.5f, columns, rows, modules);
                if (!modules.SequenceEqual(want))
                    mismatches.Add($"{columns}x{rows} on {width}x{height}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    private static bool IsAccelerated(int tier) => tier switch
    {
        128 => Vector128.IsHardwareAccelerated,
        256 => Vector256.IsHardwareAccelerated,
        _ => true,
    };

    private static bool Sample(int tier, int kind, Frame frame, ReadOnlySpan<byte> luminance, int width, int height, float midpoint, int columns, int rows, Span<byte> modules)
    {
        var t = frame.Transform;
        return kind switch
        {
            0 => Sample(tier, new MicroQRImageDecoder.BothWays<MicroQRImageDecoder.AffineGrid>(new MicroQRImageDecoder.AffineGrid(t.a31, t.a32, t.a11, t.a12, t.a21, t.a22), columns), luminance, width, height, midpoint, columns, rows, modules),
            1 => Sample(tier, new MicroQRImageDecoder.BothWays<MicroQRImageDecoder.ProjectiveGrid>(new MicroQRImageDecoder.ProjectiveGrid(t), columns), luminance, width, height, midpoint, columns, rows, modules),
            2 => Sample(tier, new RmQRImageDecoder.TransformGrid(t, columns, rows, budgetLeft: true), luminance, width, height, midpoint, columns, rows, modules),
            // Standard QR hands the transform itself over
            _ => Sample(tier, t, luminance, width, height, midpoint, columns, rows, modules),
        };
    }

    private static bool Sample<TMap>(int tier, in TMap map, ReadOnlySpan<byte> luminance, int width, int height, float midpoint, int columns, int rows, Span<byte> modules)
        where TMap : struct, IGridMap
        => tier switch
        {
            0 => CoverageSampler.SampleScalar(map, luminance, width, height, midpoint, columns, rows, modules),
            128 => CoverageSampler.SampleVector128(map, luminance, width, height, midpoint, columns, rows, modules),
            256 => CoverageSampler.SampleVector256(map, luminance, width, height, midpoint, columns, rows, modules),
            _ => CoverageSampler.Sample(map, luminance, width, height, midpoint, columns, rows, modules),
        };

    /// <summary>Each module's level, by the loop and the interpolation as they were. An affine frame is mapped as Micro QR's affine grid was, which adds in another order.</summary>
    private static float[] Reference(ReadOnlySpan<byte> luminance, int width, int height, Frame frame, int columns, int rows)
    {
        var levels = new float[columns * rows];
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                frame.Map(column + 0.5f, row + 0.5f, out var x, out var y);
                x = Math.Max(Math.Min(x - 0.5f, width - 1f), 0f);
                y = Math.Max(Math.Min(y - 0.5f, height - 1f), 0f);
                if (float.IsNaN(x) || float.IsNaN(y))
                {
                    levels[row * columns + column] = float.NaN;
                    continue;
                }
                var x0 = Math.Min((int)Math.Floor(x), width - 1);
                var y0 = Math.Min((int)Math.Floor(y), height - 1);
                var fx = x - x0;
                var fy = y - y0;
                var x1 = Math.Min(x0 + 1, width - 1);
                var y1 = Math.Min(y0 + 1, height - 1);
                int topLeft = luminance[y0 * width + x0], topRight = luminance[y0 * width + x1];
                int bottomLeft = luminance[y1 * width + x0], bottomRight = luminance[y1 * width + x1];
                var upper = topLeft + (topRight - topLeft) * fx;
                var lower = bottomLeft + (bottomRight - bottomLeft) * fx;
                levels[row * columns + column] = upper + (lower - upper) * fy;
            }
        }
        return levels;
    }

    /// <summary>Noise, a ramp with a little noise, and dark and light blocks with grey between, on images down to two pixels wide and one high.</summary>
    private static (byte[] Luminance, int Width, int Height) Image(Random random, int variant)
    {
        var (width, height) = (variant % 4) switch
        {
            0 => (random.Next(60, 300), random.Next(60, 300)),
            1 => (random.Next(2, 12), random.Next(1, 12)),
            2 => (random.Next(20, 80), random.Next(20, 80)),
            _ => (random.Next(2, 200), random.Next(1, 200)),
        };
        var luminance = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                luminance[y * width + x] = (variant % 3) switch
                {
                    0 => (byte)random.Next(256),
                    1 => (byte)Math.Clamp(x * 200 / width + y * 50 / height + random.Next(-4, 5), 0, 255),
                    _ => (x * 7 % 5) switch { 0 => 128, 1 => 77, _ => ((x / 3 + y / 3) & 1) == 0 ? (byte)0 : (byte)255 },
                };
            }
        }
        return (luminance, width, height);
    }

    /// <summary>Where a grid lies in the image.</summary>
    private sealed class Frame(PerspectiveTransform transform)
    {
        public PerspectiveTransform Transform { get; } = transform;

        private readonly bool _affine = transform is { a13: 0f, a23: 0f, a33: 1f };

        public void Map(float u, float v, out float x, out float y)
        {
            if (_affine)
            {
                x = Transform.a31 + u * Transform.a11 + v * Transform.a21;
                y = Transform.a32 + u * Transform.a12 + v * Transform.a22;
                return;
            }
            var denominator = Transform.a13 * u + Transform.a23 * v + Transform.a33;
            x = (Transform.a11 * u + Transform.a21 * v + Transform.a31) / denominator;
            y = (Transform.a12 * u + Transform.a22 * v + Transform.a32) / denominator;
        }

        public int PointsPastTheEdge(int width, int height, int columns, int rows)
        {
            var past = 0;
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    Map(column + 0.5f, row + 0.5f, out var x, out var y);
                    past += x < 0.5f || y < 0.5f || x > width - 0.5f || y > height - 0.5f ? 1 : 0;
                }
            }
            return past;
        }

        /// <summary>A grid turned a little and about as large as the image, so that some of it lies past the edges, or, degenerate, one with a coefficient that is huge, infinite or no number, the denominator's included where the grid has one.</summary>
        public static Frame Build(Random random, int width, int height, int columns, int rows, bool degenerate, bool projective)
        {
            float Near(float value, float spread) => value + (float)(random.NextDouble() * 2 - 1) * spread;
            var pitchX = (float)width / columns;
            var pitchY = (float)height / rows;
            float[] c =
            [
                Near(pitchX, pitchX * 0.3f), Near(0f, pitchX * 0.2f), Near(0f, width * 0.1f),
                Near(0f, pitchY * 0.2f), Near(pitchY, pitchY * 0.3f), Near(0f, height * 0.1f),
                // Never exactly 0, which an affine frame's are
                projective ? Near(0.0021f / columns, 0.002f / columns) : 0f, projective ? Near(0.0021f / rows, 0.002f / rows) : 0f, 1f,
            ];
            if (degenerate)
            {
                c[random.Next(projective ? 9 : 6)] = random.Next(4) switch
                {
                    0 => float.NaN,
                    1 => float.PositiveInfinity,
                    2 => float.NegativeInfinity,
                    _ => Near(0f, 1e12f),
                };
            }
            return new Frame(PerspectiveTransform.FromCoefficients(c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], c[8]));
        }
    }
}
