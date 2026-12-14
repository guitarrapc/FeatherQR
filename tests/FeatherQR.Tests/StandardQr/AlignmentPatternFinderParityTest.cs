using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// Both alignment pattern row scans, the vector mask walk (net8.0+: AVX2, NEON, or any 128-bit acceleration) and the scalar walk, against a search without shortcuts.
/// Each must return what the reference returns, found or not and the same centre to the bit: all three take a hit's centre from the same run boundaries and the same cross check.
/// The scenes are QR-like data around one pattern at every offset, several patterns around the prediction, and noise over window lengths that cross every block of the mask build.
/// </summary>
public class AlignmentPatternFinderParityTest
{
    private const int Ppm = 8;
    private const byte Threshold = 128;

    [Test]
    public async Task RowScans_MatchTheReference()
    {
        var mismatches = new List<string>();
        foreach (var seed in new[] { 1, 7, 42, 1234, 20260712 })
        {
            for (var offset = -3; offset <= 4; offset++)
            {
                foreach (var include in new[] { true, false })
                {
                    var scene = BuildScene(Ppm, include, offset, seed, out var size, out var expectedX, out var expectedY);

                    var reference = Sweep(scene, size, expectedX, expectedY, Kernel.Reference);
                    foreach (var kernel in new[] { Kernel.Vector, Kernel.Scalar })
                    {
                        var result = Sweep(scene, size, expectedX, expectedY, kernel);
                        if (result != reference)
                            mismatches.Add($"seed {seed}, offset {offset}, pattern {include}: {kernel} {result}, reference {reference}");
                    }
                    if (include && !reference.Found)
                        mismatches.Add($"seed {seed}, offset {offset}: the drawn pattern is not found");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>
    /// One to three patterns at any pixel within ten modules of the prediction, among data modules, at 2 to 8 px a module and each window the corner search widens to.
    /// The scans drop candidates by their distance from the prediction, so patterns lie on both sides of it and in rows scanned before and after one another.
    /// </summary>
    [Test]
    public async Task RowScans_MatchTheReference_SeveralPatterns()
    {
        const int Modules = 60;
        var random = new Random(20261215);
        var mismatches = new List<string>();
        var found = 0;
        for (var index = 0; index < 3000; index++)
        {
            var ppm = random.Next(2, 9);
            var size = Modules * ppm;
            var scene = new byte[size * size];
            scene.AsSpan().Fill(255);
            for (var my = 0; my < Modules; my++)
            {
                for (var mx = 0; mx < Modules; mx++)
                {
                    if (random.Next(100) < 30)
                        FillModule(scene, size, ppm, mx, my, 0);
                }
            }

            var expectedX = size / 2f + (float)random.NextDouble() * ppm;
            var expectedY = size / 2f + (float)random.NextDouble() * ppm;
            var patterns = random.Next(1, 4);
            for (var p = 0; p < patterns; p++)
            {
                var x = (int)(expectedX + (random.NextDouble() * 2 - 1) * 10 * ppm);
                var y = (int)(expectedY + (random.NextDouble() * 2 - 1) * 10 * ppm);
                DrawPattern(scene, size, ppm, x, y);
            }
            var allowance = new[] { 4f, 8f, 16f }[random.Next(3)];

            var reference = AlignmentPatternReferenceSearch.Find(scene, size, size, Threshold, expectedX, expectedY, ppm, (ppm, 0f), (0f, ppm), allowance);
            var vectorFound = AlignmentPatternFinder.TryFind(scene, size, size, Threshold, expectedX, expectedY, ppm, (ppm, 0f), (0f, ppm), allowance, out var vectorX, out var vectorY);
            var scalarFound = AlignmentPatternFinder.TryFindScalar(scene, size, size, Threshold, expectedX, expectedY, ppm, (ppm, 0f), (0f, ppm), allowance, out var scalarX, out var scalarY);
            var vector = vectorFound ? (true, vectorX, vectorY) : (false, 0f, 0f);
            var scalar = scalarFound ? (true, scalarX, scalarY) : (false, 0f, 0f);
            if (vector != reference)
                mismatches.Add($"scene {index}: vector {vector}, reference {reference}");
            if (scalar != reference)
                mismatches.Add($"scene {index}: scalar {scalar}, reference {reference}");
            if (reference.Found)
                found++;
        }

        await Assert.That(mismatches).IsEmpty();
        await Assert.That(found).IsGreaterThan(1500);
    }

    [Test]
    public async Task RowScans_MatchTheReference_NoiseWindowsAndThresholds()
    {
        // Random noise with window lengths crossing every mask-build block boundary
        // (scalar-only < 16, exactly one 16-px step, one 64-px block, 64+tail) and
        // threshold extremes (0 = nothing dark, 255 = everything below max). The scene
        // width IS the window: a huge allowance clamps [minX, maxX] to the full row.
        const float ModuleSize = 4f;
        const int Height = 40;
        var mismatches = new List<string>();

        foreach (var windowLength in new[] { 15, 16, 17, 33, 63, 64, 65, 79, 96, 127, 129 })
        {
            foreach (var threshold in new byte[] { 0, 1, 128, 255 })
            {
                var random = new Random(windowLength * 31 + threshold);
                var scene = new byte[windowLength * Height];
                random.NextBytes(scene);

                var expectedX = windowLength / 2f;
                var expectedY = Height / 2f;

                var reference = AlignmentPatternReferenceSearch.Find(scene, windowLength, Height, threshold, expectedX, expectedY, ModuleSize, (ModuleSize, 0f), (0f, ModuleSize), allowanceModules: 100f);
                var vectorFound = AlignmentPatternFinder.TryFind(scene, windowLength, Height, threshold, expectedX, expectedY, ModuleSize, (ModuleSize, 0f), (0f, ModuleSize), allowanceModules: 100f, out var vectorX, out var vectorY);
                var scalarFound = AlignmentPatternFinder.TryFindScalar(scene, windowLength, Height, threshold, expectedX, expectedY, ModuleSize, (ModuleSize, 0f), (0f, ModuleSize), allowanceModules: 100f, out var scalarX, out var scalarY);
                var vector = vectorFound ? (true, vectorX, vectorY) : (false, 0f, 0f);
                var scalar = scalarFound ? (true, scalarX, scalarY) : (false, 0f, 0f);
                if (vector != reference)
                    mismatches.Add($"window {windowLength}, threshold {threshold}: vector {vector}, reference {reference}");
                if (scalar != reference)
                    mismatches.Add($"window {windowLength}, threshold {threshold}: scalar {scalar}, reference {reference}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    /// <summary>
    /// The dark mask the vector row scan walks, bit for bit against a plain compare, at every row length the vector scan takes up to past four mask words.
    /// Each block width, its last partial block and the mask's word boundaries are crossed, and no bit past the row may be set.
    /// The mask holds a word for every 64 pixels and no more, so no load may write past it.
    /// </summary>
    [Test]
    public async Task DarkMask_MatchesAPlainCompare()
    {
        var random = new Random(20261214);
        var mismatches = new List<string>();
        foreach (var threshold in new byte[] { 0, 1, 128, 255 })
        {
            for (var length = 16; length <= 260; length++)
            {
                var row = new byte[length];
                random.NextBytes(row);
                var mask = new ulong[(length + 63) >> 6];
                var expected = new ulong[mask.Length];
                for (var i = 0; i < length; i++)
                {
                    if (row[i] < threshold)
                        expected[i >> 6] |= 1ul << (i & 63);
                }

                try
                {
                    AlignmentPatternFinder.BuildDarkMask(row, threshold, mask);
                }
                catch (IndexOutOfRangeException)
                {
                    mismatches.Add($"length {length}, threshold {threshold}: wrote past the mask");
                    continue;
                }

                if (!mask.AsSpan().SequenceEqual(expected))
                    mismatches.Add($"length {length}, threshold {threshold}");
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    private enum Kernel
    {
        Reference,
        Vector,
        Scalar,
    }

    private static (bool Found, float X, float Y) Sweep(byte[] scene, int size, float expectedX, float expectedY, Kernel kernel)
    {
        foreach (var allowance in (Span<float>)[4f, 8f, 16f])
        {
            float x = 0, y = 0;
            var found = kernel switch
            {
                Kernel.Reference => AlignmentPatternReferenceSearch.Find(scene, size, size, Threshold, expectedX, expectedY, Ppm, (Ppm, 0f), (0f, Ppm), allowance) is (true, var rx, var ry) && Take(rx, ry, out x, out y),
                Kernel.Vector => AlignmentPatternFinder.TryFind(scene, size, size, Threshold, expectedX, expectedY, Ppm, (Ppm, 0f), (0f, Ppm), allowance, out x, out y),
                _ => AlignmentPatternFinder.TryFindScalar(scene, size, size, Threshold, expectedX, expectedY, Ppm, (Ppm, 0f), (0f, Ppm), allowance, out x, out y),
            };
            if (found)
                return (true, x, y);
        }
        return (false, 0, 0);

        static bool Take(float fromX, float fromY, out float x, out float y)
        {
            (x, y) = (fromX, fromY);
            return true;
        }
    }

    /// <summary>A 5×5-module alignment pattern centred on pixel (<paramref name="centerX"/>, <paramref name="centerY"/>), clipped to the scene.</summary>
    private static void DrawPattern(byte[] scene, int size, int ppm, int centerX, int centerY)
    {
        var left = centerX - 5 * ppm / 2;
        var top = centerY - 5 * ppm / 2;
        for (var y = Math.Max(0, top); y < Math.Min(size, top + 5 * ppm); y++)
        {
            for (var x = Math.Max(0, left); x < Math.Min(size, left + 5 * ppm); x++)
            {
                var ring = Math.Max(Math.Abs((x - left) / ppm - 2), Math.Abs((y - top) / ppm - 2));
                scene[y * size + x] = ring == 1 ? (byte)255 : (byte)0;
            }
        }
    }

    /// <summary>
    /// QR-like scene: white background, ~45% random dark modules (isolated dark
    /// modules included, the false candidates), optional 5×5 alignment pattern
    /// at prediction + offset with a guard zone keeping exactly one true match.
    /// </summary>
    private static byte[] BuildScene(int ppm, bool includePattern, int offsetModules, int seed, out int size, out float expectedX, out float expectedY)
    {
        const int SceneModules = 48;
        size = SceneModules * ppm;
        var scene = new byte[size * size];
        scene.AsSpan().Fill(255);

        var centerModule = SceneModules / 2;
        expectedX = (centerModule + 0.5f) * ppm;
        expectedY = (centerModule + 0.5f) * ppm;
        var patternX = centerModule + offsetModules;
        var patternY = centerModule + offsetModules;

        var random = new Random(seed);
        for (var my = 0; my < SceneModules; my++)
        {
            for (var mx = 0; mx < SceneModules; mx++)
            {
                if (Math.Abs(mx - patternX) <= 3 && Math.Abs(my - patternY) <= 3)
                    continue;
                if (random.Next(100) < 45)
                    FillModule(scene, size, ppm, mx, my, 0);
            }
        }

        if (includePattern)
        {
            for (var dy = -2; dy <= 2; dy++)
            {
                for (var dx = -2; dx <= 2; dx++)
                {
                    var ring = Math.Max(Math.Abs(dx), Math.Abs(dy));
                    FillModule(scene, size, ppm, patternX + dx, patternY + dy, ring == 1 ? (byte)255 : (byte)0);
                }
            }
        }

        return scene;
    }

    private static void FillModule(byte[] scene, int size, int ppm, int moduleX, int moduleY, byte value)
    {
        for (var y = moduleY * ppm; y < (moduleY + 1) * ppm; y++)
        {
            scene.AsSpan(y * size + moduleX * ppm, ppm).Fill(value);
        }
    }
}
