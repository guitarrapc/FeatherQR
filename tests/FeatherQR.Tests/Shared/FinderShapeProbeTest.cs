using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;

namespace FeatherQR.Tests;

/// <summary>
/// The probe that counts how many of a candidate's 49 modules read as the finder pattern (<see cref="FinderShapeProbe"/>).
/// A drawn finder keeps the count Micro QR's decoder asks for at every density, turn and keystone here. Speckle around the threshold does not reach it.
/// </summary>
public class FinderShapeProbeTest
{
    private const int Width = 1280;
    private const int Height = 720;

    public static IEnumerable<(MicroQRVersion Version, float PixelsPerModule, float Degrees, float Keystone)> Renders()
    {
        foreach (var version in (MicroQRVersion[])[MicroQRVersion.M1, MicroQRVersion.M4])
        {
            foreach (var pixelsPerModule in (float[])[2f, 2.5f, 3f, 4f, 6f])
            {
                foreach (var degrees in (float[])[0f, 10f, 22.5f, 45f, 70f])
                {
                    yield return (version, pixelsPerModule, degrees, 0f);
                    yield return (version, pixelsPerModule, degrees, 0.08f);
                }
            }
        }
    }

    /// <summary>The finder of a drawn symbol reads as a finder on the leading axes found for it.</summary>
    [Test]
    [MethodDataSource(nameof(Renders))]
    public async Task DrawnFinder_ReachesTheCountTheDecoderAsksFor(MicroQRVersion version, float pixelsPerModule, float degrees, float keystone)
    {
        const int QuietZone = 2;
        var text = version == MicroQRVersion.M1 ? "12345" : "MICRO QR CODE M4 TEST";
        var data = MicroQRCodeGenerator.Create(text, version == MicroQRVersion.M1 ? MicroQREccLevel.ErrorDetectionOnly : MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var size = data.Size;
        var grid = size + 2 * QuietZone;
        bool IsDark(int row, int col) => row >= QuietZone && row < QuietZone + size && col >= QuietZone && col < QuietZone + size && data[row - QuietZone, col - QuietZone];
        var (luminance, width, height) = SupersampledRenderer.Render(IsDark, grid, grid, pixelsPerModule, degrees, keystone);
        SupersampledGeometry.GridToPixel(grid, grid, pixelsPerModule, degrees, keystone).Transform(QuietZone + 3.5f, QuietZone + 3.5f, out var x, out var y);

        var threshold = Threshold(luminance, out var grey);
        var candidates = new FinderPattern[64];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, candidates, grey);
        var best = -1;
        var bestDistance = float.MaxValue;
        for (var i = 0; i < count; i++)
        {
            var distance = (candidates[i].X - x) * (candidates[i].X - x) + (candidates[i].Y - y) * (candidates[i].Y - y);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        // The premise: the scan found the drawn finder and axes for it
        await Assert.That(best >= 0 && bestDistance <= 4f * candidates[best].ModuleSize * candidates[best].ModuleSize).IsTrue();
        var orientations = new OrientationCandidate[FinderAxisEstimator.MaxOrientationCandidates];
        var orientationCount = FinderAxisEstimator.FindOrientationCandidates(luminance, width, height, threshold, candidates[best], orientations);
        await Assert.That(orientationCount).IsGreaterThan(0);

        var matching = Matching(luminance, width, height, threshold, grey, candidates[best], orientations[0]);

        await Assert.That(matching).IsGreaterThanOrEqualTo(MicroQRImageDecoder.MinFinderShapeModules);
    }

    /// <summary>
    /// A frame of noise around one level gives the scan candidates. None of them reads as a finder.
    /// </summary>
    [Test]
    public async Task Speckle_DoesNotReachTheCount()
    {
        var luminance = Noise();
        var threshold = Threshold(luminance, out var grey);
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, Width, Height, threshold, candidates, grey);
        var orientations = new OrientationCandidate[FinderAxisEstimator.MaxOrientationCandidates];

        var probed = 0;
        var highest = 0;
        for (var i = 0; i < count; i++)
        {
            if (FinderAxisEstimator.FindOrientationCandidates(luminance, Width, Height, threshold, candidates[i], orientations) == 0)
                continue;

            probed++;
            highest = Math.Max(highest, Matching(luminance, Width, Height, threshold, grey, candidates[i], orientations[0]));
        }

        // The premise: the noise gives candidates with axes
        await Assert.That(probed).IsGreaterThanOrEqualTo(10);
        await Assert.That(highest).IsLessThan(MicroQRImageDecoder.MinFinderShapeModules);
    }

    /// <summary>The noise reads as no symbol, so the search its candidates are spared changes the time only.</summary>
    [Test]
    public async Task Speckle_ReadsNothing()
    {
        var luminance = Noise();

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, Width, Height, out _, out _);

        await Assert.That(read).IsFalse();
        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, Width, Height).Length).IsEqualTo(0);
    }

    /// <summary>
    /// A blot of ink on the finder takes it under the count. The symbol is still read: the count alone spares no candidate the search.
    /// </summary>
    [Test]
    [Arguments(3f, 22.5f)]
    [Arguments(3f, 45f)]
    [Arguments(4f, 10f)]
    [Arguments(4f, 22.5f)]
    [Arguments(4f, 45f)]
    [Arguments(6f, 10f)]
    [Arguments(6f, 22.5f)]
    public async Task DamagedFinder_UnderTheCount_IsStillRead(float pixelsPerModule, float degrees)
    {
        const string Text = "HELLO";
        var data = MicroQRCodeGenerator.Create(Text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var cells = data.Size * 2;

        // Half-module cells, so the blot sits off the module grid: two modules a side, from row 5 and column 1.5
        bool IsDark(int row, int col) => (row >= 10 && row < 14 && col >= 3 && col < 7) || data[row / 2, col / 2];
        var (luminance, width, height) = SupersampledRenderer.Render(IsDark, cells, cells, pixelsPerModule / 2f, degrees);
        SupersampledGeometry.GridToPixel(cells, cells, pixelsPerModule / 2f, degrees, 0f).Transform(7f, 7f, out var x, out var y);

        var threshold = Threshold(luminance, out var grey);
        var candidates = new FinderPattern[64];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, candidates, grey);
        var best = -1;
        var bestDistance = float.MaxValue;
        for (var i = 0; i < count; i++)
        {
            var distance = (candidates[i].X - x) * (candidates[i].X - x) + (candidates[i].Y - y) * (candidates[i].Y - y);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        // The premise: the scan found the blotted finder, and it counts under what the decoder asks for
        await Assert.That(best >= 0 && bestDistance <= 4f * pixelsPerModule * pixelsPerModule).IsTrue();
        var orientations = new OrientationCandidate[FinderAxisEstimator.MaxOrientationCandidates];
        await Assert.That(FinderAxisEstimator.FindOrientationCandidates(luminance, width, height, threshold, candidates[best], orientations)).IsGreaterThan(0);
        await Assert.That(Matching(luminance, width, height, threshold, grey, candidates[best], orientations[0])).IsLessThan(MicroQRImageDecoder.MinFinderShapeModules);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out _);

        await Assert.That(read).IsTrue();
        await Assert.That(decoded).IsEqualTo(Text);
    }

    /// <summary>A centre off the image leaves modules unread. They do not count.</summary>
    [Test]
    public async Task ModulesOffTheImage_DoNotCount()
    {
        var luminance = new byte[16 * 16];
        var image = new ImageView(luminance, 16, 16, 128, default);

        var matching = FinderShapeProbe.CountMatchingModules(image, new FinderPattern { X = -40f, Y = -40f, ModuleSize = 2f }, new OrientationCandidate(2f, 0f, 0f, 2f, 2f, 2f));

        await Assert.That(matching).IsEqualTo(0);
    }

    private static int Matching(byte[] luminance, int width, int height, byte threshold, GreyLevels grey, FinderPattern finder, OrientationCandidate axes)
        => FinderShapeProbe.CountMatchingModules(new ImageView(luminance, width, height, threshold, grey), finder, axes);

    /// <summary>One grey level with noise of a few levels either way, so the threshold falls inside the noise.</summary>
    private static byte[] Noise()
    {
        var random = new Random(1234);
        var luminance = new byte[Width * Height];
        for (var i = 0; i < luminance.Length; i++)
            luminance[i] = (byte)(120 + random.Next(-6, 7));
        return luminance;
    }

    private static byte Threshold(byte[] luminance, out GreyLevels grey)
    {
        var histogram = new int[Binarizer.HistogramBins];
        Binarizer.FillHistogram(luminance, histogram);
        return Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out grey);
    }
}
