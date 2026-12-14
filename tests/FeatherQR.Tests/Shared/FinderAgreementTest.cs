using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// How many of a finder's 49 module centres a frame reads as the pattern (<see cref="FinderShapeProbe.Agreement"/>), and the rule that spares a single-finder candidate's square frames when none of them reads enough (<see cref="FinderShapeProbe.SquareFramesFollow"/>).
/// </summary>
public class FinderAgreementTest
{
    private const int Side = 64;
    private const byte Dark = 30;
    private const byte Light = 220;
    private const byte Threshold = 128;

    /// <summary>The finder's module centres in row order, as (row, column) from −3 to 3.</summary>
    private static readonly (int Row, int Column)[] Modules = [.. Enumerable.Range(0, 49).Select(i => (i / 7 - 3, i % 7 - 3))];

    [Test]
    [Arguments(2)]
    [Arguments(3)]
    [Arguments(5)]
    public async Task DrawnFinder_OnItsOwnAxes_ReadsEveryModule(int pixelsPerModule)
    {
        var (luminance, x, y) = Draw(pixelsPerModule, 10, flipped: 0);

        await Assert.That(Agreement(luminance, x, y, pixelsPerModule, 0f, 0f, pixelsPerModule)).IsEqualTo(49);
    }

    /// <summary>Each module drawn the other way is one centre fewer, the light ring's as well as the dark ones'.</summary>
    [Test]
    [Arguments(1)]
    [Arguments(10)]
    [Arguments(11)]
    [Arguments(30)]
    public async Task FlippedModules_EachReadOneFewer(int flipped)
    {
        var (luminance, x, y) = Draw(3, 10, flipped);

        await Assert.That(Agreement(luminance, x, y, 3f, 0f, 0f, 3f)).IsEqualTo(49 - flipped);
    }

    /// <summary>A finder light on dark has every centre on the wrong side.</summary>
    [Test]
    public async Task InvertedFinder_ReadsNone()
    {
        var (luminance, x, y) = Draw(3, 10, flipped: 49);

        await Assert.That(Agreement(luminance, x, y, 3f, 0f, 0f, 3f)).IsEqualTo(0);
    }

    /// <summary>A finder whose top row and left column of modules lie off the image: those 13 centres count against it.</summary>
    [Test]
    public async Task CentresOffTheImage_CountAgainst()
    {
        var (luminance, x, y) = Draw(3, -3, flipped: 0);

        await Assert.That(Agreement(luminance, x, y, 3f, 0f, 0f, 3f)).IsEqualTo(36);
    }

    /// <summary>
    /// A frame on the image axes reads what a plain count of its 49 centres reads, and so does a turned one, wherever it lies: on the image, across an edge or a corner, and off it, at a whole pixel as between two, with a module under a pixel and one of several.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RandomFrames_AreTheCountOfTheirCentres(bool turned)
    {
        const int Width = 80;
        const int Height = 60;
        var random = new Random(20261213);
        var luminance = new byte[Width * Height];
        int whole = 0, across = 0, off = 0;
        for (var i = 0; i < 60_000; i++)
        {
            if (i % 500 == 0)
                random.NextBytes(luminance);
            var (x, y) = (random.NextSingle() * 100 - 10, random.NextSingle() * 80 - 10);
            var (uX, vY) = (random.NextSingle() * 10, random.NextSingle() * 10);
            if (i % 3 == 0)
                (x, y, uX, vY) = (MathF.Round(x), MathF.Round(y), MathF.Round(uX), MathF.Round(vY));
            // Turned, or with one axis still square to the image
            var (uY, vX) = turned ? (i % 4 == 1 ? 0f : random.NextSingle() * 3, i % 4 == 2 ? 0f : -random.NextSingle() * 3) : (0f, 0f);
            var threshold = (byte)random.Next(256);

            var expected = CountCentres(luminance, Width, Height, threshold, x, y, uX, uY, vX, vY, out var onImage);
            var actual = FinderShapeProbe.Agreement(new ImageView(luminance, Width, Height, threshold, default), x, y, uX, uY, vX, vY);
            if (actual != expected)
                await Assert.That(actual).IsEqualTo(expected).Because($"({x}, {y}), u ({uX}, {uY}), v ({vX}, {vY}), threshold {threshold}");
            if (onImage == 49)
                whole++;
            else if (onImage > 0)
                across++;
            else
                off++;
        }

        await Assert.That(whole).IsGreaterThan(1000);
        await Assert.That(across).IsGreaterThan(1000);
        await Assert.That(off).IsGreaterThan(100);
    }

    /// <summary>The centres on the side of the threshold the pattern puts them, each located and judged on its own.</summary>
    private static int CountCentres(byte[] luminance, int width, int height, byte threshold, float x, float y, float uX, float uY, float vX, float vY, out int onImage)
    {
        var agreeing = 0;
        onImage = 0;
        foreach (var (row, column) in Modules)
        {
            var px = (int)Math.Floor(x + column * uX + row * vX);
            var py = (int)Math.Floor(y + column * uY + row * vY);
            if (px < 0 || py < 0 || px >= width || py >= height)
                continue;
            onImage++;
            var dark = Math.Max(Math.Abs(row), Math.Abs(column)) != 2;
            if (luminance[py * width + px] < threshold == dark)
                agreeing++;
        }
        return agreeing;
    }

    /// <summary>The bound: 39 centres follow and 38 do not, at the size judged first and above.</summary>
    [Test]
    [Arguments(10, 1.5f, true)]
    [Arguments(11, 1.5f, false)]
    [Arguments(10, 3f, true)]
    [Arguments(11, 3f, false)]
    public async Task Follows_FromTheBound(int flipped, float moduleSize, bool expected)
    {
        var (luminance, x, y) = Draw(3, 10, flipped);

        await Assert.That(Follows(luminance, x, y, moduleSize)).IsEqualTo(expected);
    }

    /// <summary>Under the size judged, any frame follows, one that reads no centre too.</summary>
    [Test]
    [Arguments(1.49f, true)]
    [Arguments(1.5f, false)]
    public async Task Follows_UnderTheJudgedSize_Always(float moduleSize, bool expected)
    {
        var (luminance, x, y) = Draw(3, 10, flipped: 49);

        await Assert.That(Follows(luminance, x, y, moduleSize)).IsEqualTo(expected);
    }

    /// <summary>An upright finder follows on the image axes, so the angular sweep is not run for it.</summary>
    [Test]
    public async Task UprightFinder_FollowsWithoutTheSweep()
    {
        var (luminance, x, y) = Draw(3, 10, flipped: 0);

        var follows = SquareFramesFollow(luminance, Side, Side, Threshold, default, new FinderPattern { X = x, Y = y, ModuleSize = 3f }, 3f, 3f, out var orientationCount);

        await Assert.That(follows).IsTrue();
        await Assert.That(orientationCount).IsEqualTo(-1);
    }

    /// <summary>A turned finder reads few centres on the image axes and follows on one of the sweep's, whose count it returns.</summary>
    [Test]
    [Arguments(2f, 30f)]
    [Arguments(3f, 45f)]
    [Arguments(4f, 20f)]
    [Arguments(4f, 60f)]
    public async Task TurnedFinder_FollowsOnTheSweepsFrame(float pixelsPerModule, float degrees)
    {
        var (luminance, width, height, finder, distance) = TurnedFinder(pixelsPerModule, degrees);
        FinderAxisEstimator.RefineModuleSize(luminance, width, height, Threshold, finder, out var horizontal, out var vertical);
        ConcentricCentroid.TryRefine(luminance, width, height, default, horizontal, 0f, 0f, vertical, 2f, 9f, 0.75f, ref finder.X, ref finder.Y, out _);
        // The premises: the scan finds the drawn finder, and its frame on the image axes does not follow
        await Assert.That(distance).IsLessThan(pixelsPerModule);
        await Assert.That(AxisFrameFollows(luminance, width, height, finder, horizontal, vertical)).IsFalse();

        var follows = SquareFramesFollow(luminance, width, height, Threshold, default, finder, horizontal, vertical, out var orientationCount);

        await Assert.That(follows).IsTrue();
        await Assert.That(orientationCount).IsGreaterThan(0);
    }

    /// <summary>
    /// An rMQR finder photographed tilted 44° and 59°: on none of the sweep's frames does it read 39 centres from the candidate as found, and on one it does from the centre refined along that frame.
    /// </summary>
    [Test]
    [Arguments(2.5001206f, 43.897797f, 60.470165f, 153.43803f, 839713498)]
    [Arguments(5.1293964f, 59.33619f, 117.83439f, 245.73341f, 1689918969)]
    public async Task TiltedFinder_FollowsFromTheCentreRefinedOnItsFrame(float pitch, float tilt, float axis, float roll, int seed)
    {
        var symbol = RmQRCodeGenerator.Create("TILT7", RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R11x59, QuietZoneSize = 0 });
        var photograph = CameraRenderer.Render((row, column) => symbol[row, column], symbol.Width, symbol.Height, 2, new CameraRenderer.Shot(pitch, tilt, axis, roll, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: seed));
        var (luminance, width, height) = (photograph.Luminance, photograph.Width, photograph.Height);
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, candidates, grey);
        var (x, y) = photograph.ToPixel(3.5, 3.5);
        var finder = candidates[0];
        FinderAxisEstimator.RefineModuleSize(luminance, width, height, threshold, finder, out var horizontal, out var vertical);
        ConcentricCentroid.TryRefine(luminance, width, height, grey, horizontal, 0f, 0f, vertical, 2f, 9f, 0.75f, ref finder.X, ref finder.Y, out _);
        // The premises: the scan's first candidate is the drawn finder, and no frame follows from it as found
        await Assert.That(count).IsGreaterThan(0);
        await Assert.That(MathF.Sqrt((finder.X - x) * (finder.X - x) + (finder.Y - y) * (finder.Y - y))).IsLessThan(1f);
        await Assert.That(AnyFrameFollowsUnrefined(luminance, width, height, threshold, grey, finder, horizontal, vertical)).IsFalse();

        var follows = SquareFramesFollow(luminance, width, height, threshold, grey, finder, horizontal, vertical, out _);

        await Assert.That(follows).IsTrue();
    }

    /// <summary>
    /// Dim noise of two grey levels, in grains of two pixels, gives the row scan candidates of a module the decoders judge.
    /// Here each reads as texture on every square frame, so none is worth its frames. Noise can reach the bound: a larger frame of it gives a few candidates near 1.7 px that do.
    /// </summary>
    [Test]
    public async Task DimNoiseCandidates_DoNotFollow()
    {
        const int Width = 1280;
        const int Height = 960;
        var luminance = DimNoise(Width, Height, 2, 5);
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, Width, Height, threshold, candidates, grey);

        var judged = 0;
        var following = 0;
        for (var i = 0; i < count; i++)
        {
            var finder = candidates[i];
            FinderAxisEstimator.RefineModuleSize(luminance, Width, Height, threshold, finder, out var horizontal, out var vertical);
            if (!(horizontal >= 1f) || !(vertical >= 1f) || Math.Max(horizontal, vertical) < FinderShapeProbe.MinJudgedModuleSize)
                continue;
            ConcentricCentroid.TryRefine(luminance, Width, Height, grey, horizontal, 0f, 0f, vertical, 2f, 9f, 0.75f, ref finder.X, ref finder.Y, out _);
            judged++;
            if (SquareFramesFollow(luminance, Width, Height, threshold, grey, finder, horizontal, vertical, out _))
                following++;
        }

        // The premise: the scan finds candidates of a size that is judged
        await Assert.That(judged).IsGreaterThanOrEqualTo(10).Because($"{count} candidates");
        await Assert.That(following).IsEqualTo(0);
    }

    /// <summary>A finder with light past it reads the 49 centres and the 15 of the separator past its right and lower sides.</summary>
    [Test]
    [Arguments(2)]
    [Arguments(3)]
    [Arguments(5)]
    public async Task DrawnFinder_ReadsItsCorner(int pixelsPerModule)
    {
        var (luminance, x, y) = Draw(pixelsPerModule, 10, flipped: 0);

        await Assert.That(CornerAgreement(luminance, x, y, pixelsPerModule)).IsEqualTo(64);
    }

    /// <summary>Each finder module drawn the other way is one fewer of the corner's 64.</summary>
    [Test]
    [Arguments(1)]
    [Arguments(11)]
    [Arguments(49)]
    public async Task FlippedModules_EachReadOneFewerOfTheCorner(int flipped)
    {
        var (luminance, x, y) = Draw(3, 10, flipped);

        await Assert.That(CornerAgreement(luminance, x, y, 3)).IsEqualTo(64 - flipped);
    }

    /// <summary>Each separator module drawn dark is one fewer: the eight past the right side, the corner's included, then the seven past the lower side.</summary>
    [Test]
    [Arguments(1)]
    [Arguments(8)]
    [Arguments(9)]
    [Arguments(15)]
    public async Task DarkSeparatorModules_EachReadOneFewer(int dark)
    {
        var (luminance, x, y) = Draw(3, 10, flipped: 0);
        for (var i = 0; i < dark; i++)
        {
            var (row, column) = i < 8 ? (i - 3, 4) : (4, i - 11);
            Paint(luminance, 3, 10, row, column);
        }

        await Assert.That(CornerAgreement(luminance, x, y, 3)).IsEqualTo(64 - dark);
    }

    /// <summary>Dark modules past the finder's left and upper sides are no part of the corner.</summary>
    [Test]
    public async Task DarkModulesPastTheOtherSides_AreNotCounted()
    {
        var (luminance, x, y) = Draw(3, 10, flipped: 0);
        for (var i = -4; i <= 4; i++)
        {
            Paint(luminance, 3, 10, i, -4);
            Paint(luminance, 3, 10, -4, i);
        }
        Paint(luminance, 3, 10, 5, 0);
        Paint(luminance, 3, 10, 0, 5);

        await Assert.That(CornerAgreement(luminance, x, y, 3)).IsEqualTo(64);
    }

    /// <summary>A separator off the image is the quiet zone a symbol at the image's edge has, and agrees. Finder centres off it count against, as in the 49.</summary>
    [Test]
    [Arguments(43, 64)]
    [Arguments(-3, 51)]
    public async Task SeparatorOffTheImage_Agrees(int origin, int expected)
    {
        var (luminance, x, y) = Draw(3, origin, flipped: 0);

        await Assert.That(CornerAgreement(luminance, x, y, 3)).IsEqualTo(expected);
    }

    /// <summary>The corner's bound: 40 of the 64 follow and 39 do not, at the size judged first and above. Under it any frame follows.</summary>
    [Test]
    [Arguments(24, 1.5f, true)]
    [Arguments(25, 1.5f, false)]
    [Arguments(24, 3f, true)]
    [Arguments(25, 3f, false)]
    [Arguments(49, 1.49f, true)]
    public async Task CornerFollows_FromTheBound(int flipped, float moduleSize, bool expected)
    {
        var (luminance, x, y) = Draw(3, 10, flipped);

        var follows = FinderShapeProbe.CornerFollows(new ImageView(luminance, Side, Side, Threshold, default), x, y, 3f, 0f, 0f, 3f, moduleSize);

        await Assert.That(follows).IsEqualTo(expected);
    }

    /// <summary>A frame's corner reads what a plain count of its 64 centres reads, on the image axes and turned, on the image, across its edges and off it.</summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RandomFrames_AreTheCountOfTheirCorner(bool turned)
    {
        const int Width = 80;
        const int Height = 60;
        var random = new Random(20261214);
        var luminance = new byte[Width * Height];
        for (var i = 0; i < 20_000; i++)
        {
            if (i % 500 == 0)
                random.NextBytes(luminance);
            var (x, y) = (random.NextSingle() * 100 - 10, random.NextSingle() * 80 - 10);
            var (uX, vY) = (random.NextSingle() * 6, random.NextSingle() * 6);
            var (uY, vX) = turned ? (random.NextSingle() * 3, -random.NextSingle() * 3) : (0f, 0f);
            var threshold = (byte)random.Next(256);

            var expected = 0;
            for (var row = -3; row <= 4; row++)
            {
                for (var column = -3; column <= 4; column++)
                {
                    var ring = Math.Max(Math.Abs(row), Math.Abs(column));
                    var px = (int)Math.Floor(x + column * uX + row * vX);
                    var py = (int)Math.Floor(y + column * uY + row * vY);
                    if (px < 0 || py < 0 || px >= Width || py >= Height)
                        expected += ring == 4 ? 1 : 0;
                    else if (luminance[py * Width + px] < threshold == (ring <= 1 || ring == 3))
                        expected++;
                }
            }
            var actual = FinderShapeProbe.CornerAgreement(new ImageView(luminance, Width, Height, threshold, default), x, y, uX, uY, vX, vY);
            if (actual != expected)
                await Assert.That(actual).IsEqualTo(expected).Because($"({x}, {y}), u ({uX}, {uY}), v ({vX}, {vY}), threshold {threshold}");
        }
    }

    private static int CornerAgreement(byte[] luminance, float x, float y, int pixelsPerModule)
        => FinderShapeProbe.CornerAgreement(new ImageView(luminance, Side, Side, Threshold, default), x, y, pixelsPerModule, 0f, 0f, pixelsPerModule);

    /// <summary>Draws the module at (<paramref name="row"/>, <paramref name="column"/>) from the finder's centre module dark.</summary>
    private static void Paint(byte[] luminance, int pixelsPerModule, int origin, int row, int column)
    {
        for (var dy = 0; dy < pixelsPerModule; dy++)
        {
            for (var dx = 0; dx < pixelsPerModule; dx++)
                luminance[(origin + (row + 3) * pixelsPerModule + dy) * Side + origin + (column + 3) * pixelsPerModule + dx] = Dark;
        }
    }

    private static int Agreement(byte[] luminance, float x, float y, float uX, float uY, float vX, float vY)
        => FinderShapeProbe.Agreement(new ImageView(luminance, Side, Side, Threshold, default), x, y, uX, uY, vX, vY);

    private static bool Follows(byte[] luminance, float x, float y, float moduleSize)
        => FinderShapeProbe.Follows(new ImageView(luminance, Side, Side, Threshold, default), x, y, 3f, 0f, 0f, 3f, moduleSize);

    private static bool AxisFrameFollows(byte[] luminance, int width, int height, FinderPattern finder, float horizontal, float vertical)
        => FinderShapeProbe.Follows(new ImageView(luminance, width, height, Threshold, default), finder.X, finder.Y, horizontal, 0f, 0f, vertical, Math.Max(horizontal, vertical));

    /// <summary>Whether the frame on the image axes or any of the sweep's follows from the candidate as it stands.</summary>
    private static bool AnyFrameFollowsUnrefined(byte[] luminance, int width, int height, byte threshold, GreyLevels grey, FinderPattern finder, float horizontal, float vertical)
    {
        var image = new ImageView(luminance, width, height, threshold, grey);
        if (FinderShapeProbe.Follows(image, finder.X, finder.Y, horizontal, 0f, 0f, vertical, Math.Max(horizontal, vertical)))
            return true;
        var orientations = new OrientationCandidate[FinderAxisEstimator.MaxOrientationCandidates];
        var count = FinderAxisEstimator.FindOrientationCandidates(luminance, width, height, threshold, finder, orientations);
        for (var i = 0; i < count; i++)
        {
            var frame = orientations[i];
            if (FinderShapeProbe.Follows(image, finder.X, finder.Y, frame.UX, frame.UY, frame.VX, frame.VY, Math.Max(frame.USize, frame.VSize)))
                return true;
        }
        return false;
    }

    internal static bool SquareFramesFollow(byte[] luminance, int width, int height, byte threshold, GreyLevels grey, FinderPattern finder, float horizontal, float vertical, out int orientationCount)
    {
        var orientations = new OrientationCandidate[FinderAxisEstimator.MaxOrientationCandidates];
        return FinderShapeProbe.SquareFramesFollow(new ImageView(luminance, width, height, threshold, grey), finder, horizontal, vertical, orientations, out orientationCount);
    }

    /// <summary>Noise of the two grey levels 20 and 40, each grain <paramref name="grain"/> pixels square.</summary>
    internal static byte[] DimNoise(int width, int height, int grain, int seed)
    {
        var random = new Random(seed);
        var columns = (width + grain - 1) / grain;
        var rows = (height + grain - 1) / grain;
        var levels = new byte[columns * rows];
        for (var i = 0; i < levels.Length; i++)
            levels[i] = random.Next(2) == 0 ? (byte)20 : (byte)40;
        var luminance = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                luminance[y * width + x] = levels[y / grain * columns + x / grain];
        }
        return luminance;
    }

    /// <summary>A finder dark on light, its top-left module at <paramref name="origin"/> on both axes, with the first <paramref name="flipped"/> modules in row order drawn the other way.</summary>
    private static (byte[] Luminance, float X, float Y) Draw(int pixelsPerModule, int origin, int flipped)
    {
        var luminance = new byte[Side * Side];
        Array.Fill(luminance, Light);
        for (var i = 0; i < Modules.Length; i++)
        {
            var (row, column) = Modules[i];
            var dark = Math.Max(Math.Abs(row), Math.Abs(column)) != 2;
            if (i < flipped)
                dark = !dark;
            for (var dy = 0; dy < pixelsPerModule; dy++)
            {
                for (var dx = 0; dx < pixelsPerModule; dx++)
                {
                    var px = origin + (column + 3) * pixelsPerModule + dx;
                    var py = origin + (row + 3) * pixelsPerModule + dy;
                    if (px >= 0 && py >= 0 && px < Side && py < Side)
                        luminance[py * Side + px] = dark ? Dark : Light;
                }
            }
        }
        var centre = origin + 3.5f * pixelsPerModule;
        return (luminance, centre, centre);
    }

    /// <summary>A lone finder with a light ring round it, supersampled at a turn, and the scan's candidate nearest its centre with its distance from it.</summary>
    private static (byte[] Luminance, int Width, int Height, FinderPattern Finder, float Distance) TurnedFinder(float pixelsPerModule, float degrees)
    {
        const int Grid = 15;
        static bool IsDark(int row, int column)
        {
            int r = row - 7, c = column - 7;
            var ring = Math.Max(Math.Abs(r), Math.Abs(c));
            return ring <= 3 && ring != 2;
        }
        var (luminance, width, height) = SupersampledRenderer.Render(IsDark, Grid, Grid, pixelsPerModule, degrees, 0f);
        SupersampledGeometry.GridToPixel(Grid, Grid, pixelsPerModule, degrees, 0f).Transform(7.5f, 7.5f, out var x, out var y);
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, Threshold, candidates, default);
        var best = candidates[0];
        var bestDistance = float.MaxValue;
        for (var i = 0; i < count; i++)
        {
            var distance = (candidates[i].X - x) * (candidates[i].X - x) + (candidates[i].Y - y) * (candidates[i].Y - y);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = candidates[i];
            }
        }
        return (luminance, width, height, best, MathF.Sqrt(bestDistance));
    }
}
