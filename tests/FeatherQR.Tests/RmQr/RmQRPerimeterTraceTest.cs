using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// The rMQR grid traced round the symbol's edges from a frame at the finder, against the grid it was drawn with, and the edges it must not trace.
/// </summary>
public class RmQRPerimeterTraceTest
{
    private const string Content = "RMQR 43";

    /// <summary>Every width, heights 7 to 17, narrowed 20 % along the short axis, the long axis and toward a corner, turned.</summary>
    public static IEnumerable<(RmQRVersion Version, float Tilt, float Degrees)> Symbols()
    {
        foreach (var version in new[] { RmQRVersion.R7x43, RmQRVersion.R11x27, RmQRVersion.R9x59, RmQRVersion.R13x77, RmQRVersion.R15x99, RmQRVersion.R7x139, RmQRVersion.R17x139 })
        {
            foreach (var (tilt, degrees) in new[] { (0f, 17f), (90f, 200f), (45f, 290f) })
                yield return (version, tilt, degrees);
        }
    }

    /// <summary>From the drawn frame at the finder, every module centre within 0.3 of a module of where it was drawn, the far end of the widest symbol included.</summary>
    [Test]
    [MethodDataSource(nameof(Symbols))]
    public async Task TryTracePerimeter_StrongKeystone_MatchesTheDrawnGrid(RmQRVersion version, float tilt, float degrees)
    {
        const float PixelsPerModule = 4f;
        var qr = Symbol(version);
        var (luminance, side, _) = SupersampledRenderer.Render((row, column) => qr[row, column], qr.Width, qr.Height, PixelsPerModule, degrees, 0.2f, tilt);
        var drawn = SupersampledGeometry.GridToPixel(qr.Width, qr.Height, PixelsPerModule, degrees, 0.2f, tilt);
        var level = Level(luminance);
        Frame(drawn, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY);

        var traced = RmQRImageDecoder.TryTracePerimeter(luminance, side, side, level, centerX, centerY, uX, uY, vX, vY, version, new float[RmQRImageDecoder.TracedEdgesLength], out var transform);

        await Assert.That(traced).IsTrue();
        await Assert.That(LargestModuleError(drawn, transform, qr.Width, qr.Height, PixelsPerModule)).IsLessThan(0.3f);
    }

    /// <summary>Every column boundary the trace met on the top and bottom rows within 0.3 of a module of where it was drawn, the last one of each row met, and none under the finder on the top row.</summary>
    [Test]
    [MethodDataSource(nameof(Symbols))]
    public async Task TryTracePerimeter_StrongKeystone_EdgePointsOnTheDrawnBoundaries(RmQRVersion version, float tilt, float degrees)
    {
        const float PixelsPerModule = 4f;
        var qr = Symbol(version);
        var (luminance, side, _) = SupersampledRenderer.Render((row, column) => qr[row, column], qr.Width, qr.Height, PixelsPerModule, degrees, 0.2f, tilt);
        var drawn = SupersampledGeometry.GridToPixel(qr.Width, qr.Height, PixelsPerModule, degrees, 0.2f, tilt);
        Frame(drawn, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];

        var traced = RmQRImageDecoder.TryTracePerimeter(luminance, side, side, Level(luminance), centerX, centerY, uX, uY, vX, vY, version, edges, out _);

        await Assert.That(traced).IsTrue();
        await Assert.That(LargestEdgeError(edges, qr.Width, qr.Height, (u, v) => { drawn.Transform(u, v, out var x, out var y); return (x, y); }) / PixelsPerModule).IsLessThan(0.3f);
        await Assert.That(float.IsNaN(edges[2 * qr.Width])).IsFalse().Because("the top row's last boundary");
        await Assert.That(float.IsNaN(edges[EdgeIndex(bottom: true, qr.Width)])).IsFalse().Because("the bottom row's last boundary");
        for (var boundary = 0; boundary < 8; boundary++)
            await Assert.That(float.IsNaN(edges[2 * boundary])).IsTrue().Because($"top boundary {boundary}, under the finder");
    }

    /// <summary>
    /// Through a lens the pitch shrinks toward a wide symbol's ends, faster than the step a trace carries follows, and the sub-finder's bottom edge, the bottom row's last run, ends short of the window the step puts round it.
    /// The trace looks again where the pitch between the last two near ends puts it, and meets the corner.
    /// </summary>
    [Test]
    public async Task TryTracePerimeter_LensShrinksTheCornerRun_MeetsItsEnd()
    {
        var (photograph, qr, _) = RmQRLensDistortionDecodeTest.Render(RmQRVersion.R9x59, 3.5f, 12f, 120f, 250f, -0.15f, 0f, destroyData: false);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];

        var traced = RmQRLensDistortionDecodeTest.TraceFromTheDrawnFrame(photograph, RmQRVersion.R9x59, edges, out _, out _, out _, out _, out _, out _, out _);

        await Assert.That(traced).IsTrue();
        var (x, y) = photograph.ToPixel(qr.Width, qr.Height - 0.5);
        var at = EdgeIndex(bottom: true, qr.Width);
        await Assert.That(float.IsNaN(edges[at])).IsFalse().Because("the corner run met");
        await Assert.That(MathF.Sqrt((edges[at] - x) * (edges[at] - x) + (edges[at + 1] - y) * (edges[at + 1] - y)) / 3.5f).IsLessThan(0.3f);
        await Assert.That(LargestEdgeError(edges, qr.Width, qr.Height, (u, v) => { var (px, py) = photograph.ToPixel(u, v); return (px, py); }) / 3.5f).IsLessThan(0.3f);
    }

    /// <summary>
    /// Dark runs of the top row painted light in a row, timing modules of an R13x77 from column <paramref name="from"/> on, clear of its alignment patterns.
    /// Past two the row is lost, and looked for again where the near ends met before lead: met again within 16 modules of the last run met, the trace goes on, its points on the drawn boundaries and none where the paint is.
    /// Lost for longer it ends, and so does a row lost to its end, its corner unmet, and a row with fewer than three near ends before the stretch to lead.
    /// </summary>
    [Test]
    [Arguments(30, 2, true)]
    [Arguments(30, 3, true)]
    [Arguments(30, 7, true)]
    [Arguments(30, 8, false)]
    [Arguments(64, 7, false)]
    [Arguments(14, 3, true)]
    [Arguments(12, 3, false)]
    public async Task TryTracePerimeter_TopRowStretchLost_LooksAgainWhereItsTrendLeads(int from, int missing, bool traces)
    {
        var qr = Symbol(RmQRVersion.R13x77);
        var past = from + 2 * missing;
        bool IsDark(int row, int column) => qr[row, column] && !(row == 0 && column >= from && column < past);
        var (luminance, side, _) = SupersampledRenderer.Render(IsDark, qr.Width, qr.Height, 4f, 17f, 0.1f);
        var drawn = SupersampledGeometry.GridToPixel(qr.Width, qr.Height, 4f, 17f, 0.1f);
        Frame(drawn, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];

        var traced = RmQRImageDecoder.TryTracePerimeter(luminance, side, side, Level(luminance), centerX, centerY, uX, uY, vX, vY, RmQRVersion.R13x77, edges, out var transform);

        await Assert.That(traced).IsEqualTo(traces);
        if (!traced)
            return;
        await Assert.That(LargestModuleError(drawn, transform, qr.Width, qr.Height, 4f)).IsLessThan(0.3f);
        await Assert.That(LargestEdgeError(edges, qr.Width, qr.Height, (u, v) => { drawn.Transform(u, v, out var x, out var y); return (x, y); }) / 4f).IsLessThan(0.3f);
        for (var boundary = from; boundary < past; boundary++)
            await Assert.That(float.IsNaN(edges[2 * boundary])).IsTrue().Because($"top boundary {boundary}, painted");
        await Assert.That(float.IsNaN(edges[2 * past])).IsFalse().Because("the run past the stretch");
    }

    /// <summary>
    /// Through a lens, the top row's runs past eight modules scuffed off 14 from its far end.
    /// The near ends before them span 20 modules or more, and their trend is a cubic: it follows the pitch through its turn at the symbol's centre, where a quadratic keeps on and meets the run beside each.
    /// </summary>
    [Test]
    [Arguments(RmQRVersion.R7x59, 5f, 5f, 0f, 110f)]
    [Arguments(RmQRVersion.R7x43, 5f, 5f, 200f, 110f)]
    public async Task TryTracePerimeter_LensAndTopRowFarEndLost_MeetsTheRunsPastIt(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
        => await TopRowRunsPastTheStretch(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, farEnd: true);

    /// <summary>
    /// The same eight modules through the middle of a narrow symbol: the near ends before them span less than 20 modules, on which a cubic swings off the row, and their trend is a quadratic.
    /// </summary>
    [Test]
    [Arguments(RmQRVersion.R9x43, 4f, 5f, 90f, 20f)]
    [Arguments(RmQRVersion.R7x59, 4f, 5f, 0f, 20f)]
    public async Task TryTracePerimeter_LensAndNarrowTopRowMiddleLost_MeetsTheRunsPastIt(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
        => await TopRowRunsPastTheStretch(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, farEnd: false);

    /// <summary>The trace from the drawn frame meets the top row's runs past the stretch on their drawn boundaries, up to its last, and none where the paint is.</summary>
    private static async Task TopRowRunsPastTheStretch(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, bool farEnd)
    {
        var (photograph, _) = RmQRLensDistortionDecodeTest.RenderStretchLost(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, -0.15f, top: true, bottom: false, farEnd, destroyData: false);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];

        var traced = RmQRLensDistortionDecodeTest.TraceFromTheDrawnFrame(photograph, version, edges, out _, out _, out _, out _, out _, out _, out _);

        await Assert.That(traced).IsTrue();
        var width = RmQRConstants.GetWidth(version);
        var from = RmQRLensDistortionDecodeTest.StretchStart(width, farEnd);
        var past = from + RmQRLensDistortionDecodeTest.StretchLength;
        for (var boundary = from + 1; boundary < past; boundary++)
            await Assert.That(float.IsNaN(edges[2 * boundary])).IsTrue().Because($"top boundary {boundary}, painted");
        await Assert.That(float.IsNaN(edges[2 * width])).IsFalse().Because("the top row's last boundary");
        var worst = 0f;
        for (var boundary = past; boundary <= width; boundary++)
        {
            if (float.IsNaN(edges[2 * boundary]))
                continue;
            var (x, y) = photograph.ToPixel(boundary, 0.5);
            worst = Math.Max(worst, MathF.Sqrt((edges[2 * boundary] - (float)x) * (edges[2 * boundary] - (float)x) + (edges[2 * boundary + 1] - (float)y) * (edges[2 * boundary + 1] - (float)y)));
        }
        await Assert.That(worst / pixelsPerModule).IsLessThan(0.3f);
    }

    /// <summary>Traced as the next width up, the top row runs off the symbol into the quiet zone and the trace ends there.</summary>
    [Test]
    [Arguments(RmQRVersion.R13x77, RmQRVersion.R13x99)]
    [Arguments(RmQRVersion.R7x43, RmQRVersion.R7x59)]
    public async Task TryTracePerimeter_WiderVersionThanDrawn_Fails(RmQRVersion drawnVersion, RmQRVersion tracedVersion)
    {
        var qr = Symbol(drawnVersion);
        var (luminance, side, _) = SupersampledRenderer.Render((row, column) => qr[row, column], qr.Width, qr.Height, 4f, 17f, 0.1f);
        var drawn = SupersampledGeometry.GridToPixel(qr.Width, qr.Height, 4f, 17f, 0.1f);
        Frame(drawn, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY);
        await Assert.That(RmQRImageDecoder.TryTracePerimeter(luminance, side, side, Level(luminance), centerX, centerY, uX, uY, vX, vY, drawnVersion, new float[RmQRImageDecoder.TracedEdgesLength], out _)).IsTrue().Because("its own version traces");

        await Assert.That(RmQRImageDecoder.TryTracePerimeter(luminance, side, side, Level(luminance), centerX, centerY, uX, uY, vX, vY, tracedVersion, new float[RmQRImageDecoder.TracedEdgesLength], out _)).IsFalse();
    }

    /// <summary>
    /// An anti-aliased R17x99 at 1.31 px/module: the grid traced from its frame gets past the format information and fails in the data, and the anisotropic grid reads it afterwards.
    /// A failed trace counted as the frame's result would end the search over scales before that grid.
    /// </summary>
    [Test]
    public async Task Decode_LowDensityTraceFails_AnchoredGridStillReads()
    {
        const string content = "QKDRSVtoGExL/eYnEKj3I1=9/UUlX_8fPY??-e?=a?AW3wZznDEAkCG5MKW&aiIMNr?nh1uANl";
        var qr = RmQRCodeGenerator.Create(content, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R17x99, QuietZoneSize = 2 });
        var (luminance, width, height) = AntiAliasedRenderer.Render((row, column) => qr[row, column], qr.Width, qr.Height, 1.3149171f, 0.9328947f, 0.05425163f);

        var success = RmQRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out var info);

        await Assert.That(success).IsTrue().Because($"{info.Status}");
        await Assert.That(text).IsEqualTo(content);
    }

    private static RmQRCodeData Symbol(RmQRVersion version)
        => RmQRCodeGenerator.Create(Content, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });

    /// <summary>As the decoder reads it: halfway between the two levels.</summary>
    private static float Level(byte[] luminance)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        return grey.EdgeLevel(threshold);
    }

    /// <summary>The drawn frame at the finder centre, as a measured outline gives it: the centre and one module along each grid axis.</summary>
    private static void Frame(in PerspectiveTransform drawn, out float centerX, out float centerY, out float uX, out float uY, out float vX, out float vY)
    {
        drawn.Transform(3.5f, 3.5f, out centerX, out centerY);
        drawn.Transform(4f, 3.5f, out var x1, out var y1);
        drawn.Transform(3f, 3.5f, out var x0, out var y0);
        uX = x1 - x0;
        uY = y1 - y0;
        drawn.Transform(3.5f, 4f, out x1, out y1);
        drawn.Transform(3.5f, 3f, out x0, out y0);
        vX = x1 - x0;
        vY = y1 - y0;
    }

    /// <summary>Where boundary <paramref name="boundary"/> of the top or bottom row sits in a trace's edge points.</summary>
    private static int EdgeIndex(bool bottom, int boundary) => (bottom ? RmQRImageDecoder.TracedEdgesLength / 2 : 0) + 2 * boundary;

    /// <summary>The largest distance, in pixels, between an edge point the trace met and its boundary on the row's centre line as <paramref name="toPixel"/> draws it.</summary>
    private static float LargestEdgeError(float[] edges, int width, int height, Func<float, float, (float X, float Y)> toPixel)
    {
        var worst = 0f;
        foreach (var bottom in new[] { false, true })
        {
            for (var boundary = 0; boundary <= width; boundary++)
            {
                var at = EdgeIndex(bottom, boundary);
                if (float.IsNaN(edges[at]))
                    continue;
                var (x, y) = toPixel(boundary, bottom ? height - 0.5f : 0.5f);
                worst = Math.Max(worst, MathF.Sqrt((edges[at] - x) * (edges[at] - x) + (edges[at + 1] - y) * (edges[at + 1] - y)));
            }
        }
        return worst;
    }

    private static float LargestModuleError(in PerspectiveTransform drawn, in PerspectiveTransform traced, int width, int height, float pixelsPerModule)
    {
        var worst = 0f;
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                drawn.Transform(column + 0.5f, row + 0.5f, out var x0, out var y0);
                traced.Transform(column + 0.5f, row + 0.5f, out var x1, out var y1);
                worst = Math.Max(worst, MathF.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)));
            }
        }
        // In modules at the density the render is drawn at, which a keystone shrinks toward the far edge
        return worst / pixelsPerModule;
    }
}
