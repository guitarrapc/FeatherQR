using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The windows the edge-list kernel refuses before its follow-ups, held to the follow-ups themselves: a window refused early is one they refuse.
/// <see cref="FinderRowKernelParityTest"/> sees a wrong refusal only where it costs a candidate a hit. Here each window is judged on its own.
/// </summary>
public class FinderRowRefusalsTest
{
    private const int Scenes = 200;

    [Test]
    public async Task CertainRefusal_IsAWindowTheCrossChecksRefuse()
    {
        if (!FinderPatternFinder.IsEdgeListKernelSupported)
        {
            Skip.Test("The vector edge list needs accelerated 128-bit vectors.");
            return;
        }

        string? first = null;
        int refused = 0, refusable = 0, accepted = 0;
        for (var seed = 0; seed < Scenes; seed++)
        {
            var image = FinderTextureRenderer.Render(seed, out var width, out var height);
            var threshold = Binarizer.ComputeOtsuThreshold(image, out var greyLevels);
            foreach (var grey in new[] { greyLevels, default })
            {
                foreach (var (starts, ends, window, y) in Windows(image, width, height, threshold))
                {
                    var runs = Runs(starts, ends, window);
                    if (!FinderPatternFinder.IsFinderRatio(runs))
                        continue;
                    var early = FinderPatternFinder.IsCertainRefusal(ref image[0], width, height, threshold, grey.IsEnabled, ref starts[window], ref ends[window], y);
                    var refuses = CrossChecksRefuse(image, width, height, threshold, grey, runs, ends[window + 2], y);
                    if (early && !refuses)
                        first ??= $"seed {seed}, grey {grey.IsEnabled}, row {y}, runs [{string.Join(",", runs)}] ending at {ends[window + 2]}";
                    if (early)
                        refused++;
                    var centreX = starts[window + 1] + runs[2] / 2;
                    if (refuses && runs.Sum() <= FinderPatternFinder.LongestRefusedWindow && y >= 16 && y + 16 <= height && centreX >= 16 && centreX + 16 <= width)
                        refusable++;
                    if (!refuses)
                        accepted++;
                }
            }
        }

        await Assert.That(first).IsNull();
        await Assert.That(accepted).IsGreaterThan(2_000);
        // Refusing nothing would pass too, and cost what the refusals save
        await Assert.That(refused).IsGreaterThan(refusable * 2 / 3);
        await Assert.That(refusable).IsGreaterThan(20_000);
    }

    /// <summary>
    /// The masks hold sixteen pixels before the centre and fifteen after it, so a window is judged only where all of them are in the image, up to its first and last row and column. A row more would be memory outside it.
    /// </summary>
    [Test]
    public async Task CertainRefusal_IsAskedOnlyWhereTheMasksLieInTheImage()
    {
        if (!FinderPatternFinder.IsEdgeListKernelSupported)
        {
            Skip.Test("The vector edge list needs accelerated 128-bit vectors.");
            return;
        }

        const int Width = 50, Height = 44;
        for (var y = 0; y < Height; y++)
        {
            for (var centreX = 7; centreX < Width - 7; centreX++)
            {
                // Rows dark and light in turn: every column reads a pixel a run, far too short for the window's 14
                var image = new byte[Width * Height];
                for (var row = 0; row < Height; row++)
                    image.AsSpan(row * Width, Width).Fill((row - y) % 2 == 0 ? (byte)0 : (byte)255);
                short[] starts = [(short)(centreX - 7), (short)(centreX - 3), (short)(centreX + 5)];
                short[] ends = [(short)(centreX - 5), (short)(centreX + 3), (short)(centreX + 7)];
                var refused = FinderPatternFinder.IsCertainRefusal(ref image[0], Width, Height, 128, greyOn: false, ref starts[0], ref ends[0], y);
                await Assert.That(refused).IsEqualTo(y >= 16 && y + 15 <= Height - 1 && centreX >= 16 && centreX + 15 <= Width - 1).Because($"row {y}, centre {centreX}");
            }
        }
    }

    [Test]
    public async Task CertainlyUnrepeated_IsAWindowNoNeighbouringRowRepeats()
    {
        if (!FinderPatternFinder.IsEdgeListKernelSupported)
        {
            Skip.Test("The vector edge list needs accelerated 128-bit vectors.");
            return;
        }

        string? first = null;
        int unrepeated = 0, repeated = 0, atAnEdge = 0;
        for (var seed = 0; seed < Scenes; seed++)
        {
            var image = FinderTextureRenderer.Render(seed, out var width, out var height);
            var threshold = Binarizer.ComputeOtsuThreshold(image, out _);
            foreach (var (starts, ends, window, y) in Windows(image, width, height, threshold))
            {
                var runs = Runs(starts, ends, window);
                if (!FinderPatternFinder.IsSmallCrispFinderRuns(runs[0], runs[1], runs[2], runs[3], runs[4]))
                    continue;
                int start = starts[window], end = ends[window + 2];
                var early = FinderPatternFinder.IsCertainlyUnrepeated(ref image[0], width, height, threshold, start, end, y);
                // Sixteen pixels are compared at once, so a window closer to an edge than that is left to the follow-up
                var inside = y > 0 && y + 1 < height && start + 16 <= width;
                var repeats = Repeats(image, width, height, threshold, start, end, y, y - 1) || Repeats(image, width, height, threshold, start, end, y, y + 1);
                if (early != (inside && !repeats))
                    first ??= $"seed {seed}, row {y}, pixels {start} to {end}: {early}";
                if (!inside)
                    atAnEdge++;
                else if (repeats)
                    repeated++;
                else
                    unrepeated++;
            }
        }

        await Assert.That(first).IsNull();
        await Assert.That(unrepeated).IsGreaterThan(10_000);
        await Assert.That(repeated).IsGreaterThan(1_000);
        await Assert.That(atAnEdge).IsGreaterThan(100);
    }

    /// <summary>
    /// Finders against every edge of the image, where a window has less than its reach of column or row. The pixels past an edge are another row of the image, or memory outside it: dark before it and not readable after it.
    /// </summary>
    [Test]
    public async Task FindersAtTheImageEdges_AreFoundAsTheScalarKernelFindsThem()
    {
        if (!FinderPatternFinder.IsEdgeListKernelSupported || !PageEndMemory.IsSupported)
        {
            Skip.Test("The vector edge list needs accelerated 128-bit vectors, and the memory a system call this platform lacks.");
            return;
        }

        const int Side = 60;
        using var memory = new PageEndMemory();
        var reference = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var actual = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var found = 0;
        foreach (var module in new[] { 1, 2 })
        {
            for (var inset = 0; inset < 4; inset++)
            {
                for (var shift = 0; shift < 3; shift++)
                {
                    var managed = new byte[Side * Side];
                    managed.AsSpan().Fill(255);
                    var far = Side - 7 * module - inset;
                    foreach (var (left, top) in new[] { (inset, inset), (far, inset + shift), (inset, far), (far, far - shift), (23, inset), (23, far), (inset, 23 + shift), (far, 23) })
                        WriteFinder(managed, Side, left, top, module);

                    var (expected, count) = Compare(memory, managed, reference, actual);
                    found += expected;
                    await Assert.That(count).IsEqualTo(expected).Because($"module {module}, inset {inset}, shift {shift}");
                    for (var i = 0; i < expected; i++)
                        await Assert.That((actual[i].X, actual[i].Y, actual[i].ModuleSize, actual[i].Count)).IsEqualTo((reference[i].X, reference[i].Y, reference[i].ModuleSize, reference[i].Count)).Because($"module {module}, inset {inset}, shift {shift}, candidate {i}");
                }
            }
        }
        await Assert.That(found).IsGreaterThanOrEqualTo(8 * 24);

        static (int Expected, int Count) Compare(PageEndMemory memory, byte[] managed, FinderPattern[] reference, FinderPattern[] actual)
            => (FinderPatternFinder.FindCandidatesWith(managed, Side, Side, 128, reference, default, 1, FinderRowKernel.Scalar),
                FinderPatternFinder.FindCandidatesWith(memory.AtPageEnd(managed), Side, Side, 128, actual, default, 1, FinderRowKernel.EdgeList));
    }

    private static void WriteFinder(byte[] image, int width, int left, int top, int module)
    {
        for (var y = 0; y < 7 * module; y++)
        {
            for (var x = 0; x < 7 * module; x++)
            {
                var ring = Math.Max(Math.Abs(x / module - 3), Math.Abs(y / module - 3));
                image[(top + y) * width + left + x] = ring == 2 ? (byte)255 : (byte)0;
            }
        }
    }

    /// <summary>Every window of every row: the row's dark runs, the window's first run and the row.</summary>
    private static IEnumerable<(short[] Starts, short[] Ends, int Window, int Y)> Windows(byte[] image, int width, int height, byte threshold)
    {
        var starts = new short[FinderPatternFinder.EdgeRunCapacity(width)];
        var ends = new short[FinderPatternFinder.EdgeRunCapacity(width)];
        for (var y = 0; y < height; y++)
        {
            var count = FinderPatternFinder.ExtractRowEdgesScalar(image.AsSpan(y * width, width), threshold, starts, ends);
            for (var window = 0; window + 2 < count; window++)
                yield return (starts, ends, window, y);
        }
    }

    private static int[] Runs(short[] starts, short[] ends, int window) =>
    [
        ends[window] - starts[window],
        starts[window + 1] - ends[window],
        ends[window + 1] - starts[window + 1],
        starts[window + 2] - ends[window + 1],
        ends[window + 2] - starts[window + 2],
    ];

    private static bool Repeats(byte[] image, int width, int height, byte threshold, int start, int end, int y, int otherY)
    {
        if (otherY < 0 || otherY >= height)
            return false;
        for (var x = start; x < end; x++)
        {
            if (image[y * width + x] < threshold != image[otherY * width + x] < threshold)
                return false;
        }
        return true;
    }

    /// <summary>The column and the row through its centre, asked through the pixel by pixel reference walks as the follow-ups ask them: for the ratios, and for a small crisp window's whole pattern.</summary>
    private static bool CrossChecksRefuse(byte[] image, int width, int height, byte threshold, GreyLevels grey, int[] runs, int end, int y)
    {
        var total = runs.Sum();
        var centreX = (int)(end - runs[4] - runs[3] - runs[2] / 2f);
        var shift = FinderPatternFinder.LikeEdgeShiftSign(runs);
        var column = FinderPatternFinder.CrossCheck(image, width, height, threshold, grey, centreX, y, vertical: true, total, shift, referenceWalk: true, out _, out _, out var columnCentre, default);
        if (!float.IsNaN(column))
        {
            // A centre of 12 px or more has the rows beside its middle read in its place
            if (columnCentre >= 12)
                return false;
            if (!float.IsNaN(FinderPatternFinder.CrossCheck(image, width, height, threshold, grey, centreX, (int)column, vertical: false, total, shift, referenceWalk: true, out _, out _, out _, default)))
                return false;
        }
        if (!FinderPatternFinder.IsSmallCrispFinderRuns(runs[0], runs[1], runs[2], runs[3], runs[4]))
            return true;

        Span<int> crisp = stackalloc int[5];
        column = FinderPatternFinder.CrossCheck(image, width, height, threshold, default, centreX, y, vertical: true, total, 0, referenceWalk: true, out _, out _, out _, crisp);
        return float.IsNaN(column)
            || float.IsNaN(FinderPatternFinder.CrossCheck(image, width, height, threshold, default, centreX, (int)column, vertical: false, total, 0, referenceWalk: true, out _, out _, out _, crisp));
    }
}
