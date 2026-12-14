using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The angular sweep around a lone finder and the frames picked from it, written plainly: one line walked at a time, the fit added up one trial angle at a time, every choice made over a list. What <see cref="FinderAxisEstimator.FindOrientationCandidates"/> has to return bit for bit, and the finders to ask it about.
/// </summary>
/// <remarks>No test framework here: the parity checks of the native and WebAssembly builds link this file.</remarks>
internal static class FinderAxisReference
{
    /// <summary>The first frame of <paramref name="actual"/> that differs from the reference's, or null.</summary>
    internal static string? FrameMismatch(ReadOnlySpan<OrientationCandidate> actual, List<OrientationCandidate> expected)
    {
        if (actual.Length != expected.Count)
            return $"{actual.Length} frames, expected {expected.Count}";
        for (var i = 0; i < actual.Length; i++)
        {
            var (a, e) = (actual[i], expected[i]);
            if (!Same(a.UX, e.UX) || !Same(a.UY, e.UY) || !Same(a.VX, e.VX) || !Same(a.VY, e.VY) || !Same(a.USize, e.USize) || !Same(a.VSize, e.VSize))
                return $"frame {i}: ({a.UX}, {a.UY}, {a.VX}, {a.VY}, {a.USize}, {a.VSize}), expected ({e.UX}, {e.UY}, {e.VX}, {e.VY}, {e.USize}, {e.VSize})";
        }
        return null;
    }

    /// <summary>Found and drawn finders, with their true centre and module size and with ones a little off, and centres on plain texture.</summary>
    internal static IEnumerable<(byte[] Image, int Width, int Height, byte Threshold, FinderPattern Finder, string Label)> Finders(int scenes)
    {
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        for (var seed = 0; seed < scenes; seed++)
        {
            var image = FinderTextureRenderer.Render(seed, out var width, out var height);
            var random = new Random(seed);
            for (var drawn = 0; drawn < 20; drawn++)
            {
                double module = 1 + random.NextDouble() * 6, turn = random.NextDouble() * Math.PI / 2;
                float x = (float)(random.NextDouble() * width), y = (float)(random.NextDouble() * height);
                DrawFinder(image, width, height, x, y, module, turn);
                var threshold = (byte)random.Next(100, 150);
                yield return (image, width, height, threshold, new FinderPattern { X = x, Y = y, ModuleSize = (float)module, Count = 3 }, $"scene {seed}, finder {drawn}");
                yield return (image, width, height, threshold, new FinderPattern { X = x + random.NextSingle() * 2 - 1, Y = y + random.NextSingle() * 2 - 1, ModuleSize = (float)(module * (0.7 + random.NextDouble() * 0.6)), Count = 1 }, $"scene {seed}, off finder {drawn}");
                yield return (image, width, height, threshold, new FinderPattern { X = random.NextSingle() * width, Y = random.NextSingle() * height, ModuleSize = 1 + random.NextSingle() * 5, Count = 1 }, $"scene {seed}, texture {drawn}");
            }
            // Taken for less than half its size, a finder's ring lies at the end of the reach, and the lines beside its centre go past it. The centre is as near to an edge as the reach lets it be.
            for (var edge = 0; edge < 4; edge++)
            {
                double module = 10 + random.NextDouble() * 4, turn = random.NextDouble() * Math.PI / 2;
                var size = (float)(module * (0.44 + random.NextDouble() * 0.06));
                var near = 1 + 8 * size + random.NextSingle();
                var (x, y) = edge switch { 0 => (near, height / 2f), 1 => (width / 2f, near), 2 => (width - 1 - near, height / 2f), _ => (width / 2f, height - 1 - near) };
                DrawFinder(image, width, height, x, y, module, turn);
                yield return (image, width, height, 128, new FinderPattern { X = x, Y = y, ModuleSize = size, Count = 3 }, $"scene {seed}, edge {edge}");
            }
            var found = FinderPatternFinder.FindCandidatesFullSweep(image, width, height, 128, candidates, default);
            for (var i = 0; i < found; i++)
                yield return (image, width, height, 128, candidates[i], $"scene {seed}, candidate {i}");
        }
    }

    private static void DrawFinder(byte[] image, int width, int height, double centreX, double centreY, double module, double turn)
    {
        var (sin, cos) = Math.SinCos(turn);
        var reach = (int)(6.4 * module) + 1;
        for (var y = Math.Max(0, (int)centreY - reach); y < Math.Min(height, centreY + reach); y++)
        {
            for (var x = Math.Max(0, (int)centreX - reach); x < Math.Min(width, centreX + reach); x++)
            {
                double dx = x + 0.5 - centreX, dy = y + 0.5 - centreY;
                var ring = Math.Max(Math.Abs(dx * cos + dy * sin), Math.Abs(dy * cos - dx * sin)) / module;
                if (ring < 4.5)
                    image[y * width + x] = ring < 1.5 || ring is >= 2.5 and < 3.5 ? (byte)10 : (byte)240;
            }
        }
    }

    /// <summary>The same bits, or not a number both, whichever one.</summary>
    internal static bool Same(float a, float b) => BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b) || (float.IsNaN(a) && float.IsNaN(b));

    /// <summary>The sizes of the angular sweep, one line walked at a time.</summary>
    internal static (float[] U, float[] V) Sweep(byte[] image, int width, int height, byte threshold, FinderPattern finder, float maxRunLength)
    {
        var u = new float[90];
        var v = new float[90];
        for (var degrees = 0; degrees < 90; degrees++)
        {
            var radians = degrees * (Math.PI / 180d);
            var (sin, cos) = ((float)Math.Sin(radians), (float)Math.Cos(radians));
            u[degrees] = FinderAxisEstimator.MeasureAxis(image, width, height, threshold, finder.X, finder.Y, cos, sin, maxRunLength);
            v[degrees] = FinderAxisEstimator.MeasureAxis(image, width, height, threshold, finder.X, finder.Y, -sin, cos, maxRunLength);
        }
        return (u, v);
    }

    /// <summary>The fitted axis, then the smallest spans at least two degrees from every one before, each measured on four lines beside the centre.</summary>
    internal static List<OrientationCandidate> Frames(byte[] image, int width, int height, byte threshold, FinderPattern finder)
    {
        var maxRunLength = 8f * finder.ModuleSize;
        var (u, v) = Sweep(image, width, height, threshold, finder, maxRunLength);
        var frames = new List<OrientationCandidate>();
        var taken = new List<float>();

        if (u.Concat(v).Count(size => size >= 1f) >= 90)
        {
            var best = (Step: 0, Residual: float.MaxValue, Size: 0f);
            for (var step = 0; step < 360; step += 4)
                Fit(step);
            var coarse = best.Step;
            for (var step = coarse - 3; step <= coarse + 3; step++)
            {
                if (step != coarse)
                    Fit((step + 360) % 360);
            }
            if (TryFrame(best.Step / 4f, best.Size, best.Size))
                taken.Add(best.Step / 4f);

            // The least-squares size of a square turned by step quarter degrees, and what the spans still differ by
            void Fit(int step)
            {
                float fg = 0f, gg = 0f, ff = 0f;
                for (var d = 0; d < 90; d++)
                {
                    var offset = (d * 4 - step + 360) % 360 * Math.PI / 720d;
                    var g = (float)(1d / Math.Max(Math.Abs(Math.Cos(offset)), Math.Abs(Math.Sin(offset))));
                    foreach (var size in new[] { u[d], v[d] })
                    {
                        if (!(size >= 1f))
                            continue;
                        fg += size * g;
                        gg += g * g;
                        ff += size * size;
                    }
                }
                var residual = ff - fg * fg / gg;
                if (residual < best.Residual)
                    best = (step, residual, fg / gg);
            }
        }

        while (frames.Count < FinderAxisEstimator.MaxOrientationCandidates)
        {
            var free = Enumerable.Range(0, 90).Where(d => u[d] >= 1f && v[d] >= 1f && taken.TrueForAll(t => Math.Min(Math.Abs(d - t), 90 - Math.Abs(d - t)) >= 2)).ToList();
            if (free.Count == 0)
                break;
            var degrees = free.MinBy(d => u[d] + v[d]);
            taken.Add(degrees);
            if (!TryFrame(degrees, u[degrees], v[degrees]))
                break;
        }
        return frames;

        bool TryFrame(float degrees, float uFallback, float vFallback)
        {
            var radians = degrees * (Math.PI / 180d);
            var (sin, cos) = ((float)Math.Sin(radians), (float)Math.Cos(radians));
            var uSize = BesideCentre(cos, sin, uFallback);
            var vSize = BesideCentre(-sin, cos, vFallback);
            if (!(uSize >= 1f && vSize >= 1f))
                return false;
            frames.Add(new OrientationCandidate(cos * uSize, sin * uSize, -sin * vSize, cos * vSize, uSize, vSize));
            return true;
        }

        float BesideCentre(float dirX, float dirY, float fallback)
        {
            var sum = 0f;
            var count = 0;
            foreach (var side in new[] { 0.5f, -0.5f, 1f, -1f })
            {
                var offset = side * fallback;
                var size = FinderAxisEstimator.MeasureAxis(image, width, height, threshold, finder.X - dirY * offset, finder.Y + dirX * offset, dirX, dirY, maxRunLength);
                if (!(size >= 1f))
                    continue;
                sum += size;
                count++;
            }
            return count == 0 ? fallback : sum / count;
        }
    }
}
