using System.Collections.Concurrent;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// An rMQR symbol on a card bent about the symbol's long axis: its rows stay nearly straight and its columns bow, so a tall symbol's middle rows drift off the grid moved column by column onto the top and bottom rows.
/// The left and right columns are timing patterns down their height, and the grid moved row by row onto them as well reads it.
/// </summary>
public class RmQRLongAxisBendDecodeTest
{
    private static readonly ConcurrentDictionary<(RmQRVersion, float, float, float, float, float, bool), Lazy<(CameraRenderer.Photograph, RmQRCodeData, string)>> Shots = new();

    public static IEnumerable<Func<(RmQRVersion, float, float, float, float, float)>> BentCards()
    {
        yield return () => (RmQRVersion.R15x99, 5.7658834f, 15.554022f, 13.033374f, 125.58478f, -7.498749f);
        yield return () => (RmQRVersion.R17x59, 3.827932f, 12.6907215f, 353.35953f, 52.034256f, -6.4595137f);
        yield return () => (RmQRVersion.R17x99, 4.177667f, 16.678621f, 39.832344f, 340.1462f, -5.012855f);
        yield return () => (RmQRVersion.R17x139, 4.517479f, 18.326216f, 217.4854f, 240.8062f, -4.9670177f);
        yield return () => (RmQRVersion.R11x77, 3.0756197f, 18.66046f, 8.311034f, 95.00775f, 7.7250214f);
        yield return () => (RmQRVersion.R11x139, 3.3730094f, 17.88609f, 355.35434f, 262.25058f, 5.5257263f);
    }

    [Test]
    [MethodDataSource(nameof(BentCards))]
    public async Task SymbolBentAboutItsLongAxis_ReadsThroughItsFourEdges(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules)
    {
        var (photograph, symbol, text) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData: false);
        await Assert.That(ColumnsMovedOntoTheDrawnRowsRead(photograph, symbol)).IsFalse().Because("the premise: the grid moved onto the top and bottom rows alone misses the middle rows");

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(info.Version).IsEqualTo(version);
        await AssertCornerError(photograph, symbol, info.Corners, pixelsPerModule);
    }

    /// <summary>
    /// The cards read at <see cref="ImageDecodeEffort.Fast"/> too: the grid that fails at their data is the symbol's flat one, and the decode the fast effort leaves its candidate
    /// (<see cref="FeatherQR.Internals.RmQR.RmQRImageDecoder.DecodesLeftAfterConfirmedGrid"/>) is the bent grid's.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(BentCards))]
    public async Task SymbolBentAboutItsLongAxis_ReadsAtTheFastEffort(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules)
    {
        var (photograph, _, text) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData: false);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(text);
    }

    /// <summary>
    /// A card whose bottom row the trace from the decoder's first frame follows to neither corner: a column moves the grid only between two corners the rows met, so that frame's columns move nothing, and the shot reads.
    /// </summary>
    [Test]
    [Arguments(RmQRVersion.R13x139, 3.8069484f, 19.830914f, 247.0605f, 76.37271f, 7.7727404f)]
    public async Task SymbolBentAboutItsLongAxis_RowCornerMissed_Reads(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules)
    {
        var (photograph, symbol, text) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData: false);
        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(text);
        await AssertCornerError(photograph, symbol, info.Corners, pixelsPerModule);
    }

    /// <summary>The negative the bend must not admit: the same cards with their data modules drawn at random read nothing.</summary>
    [Test]
    [MethodDataSource(nameof(BentCards))]
    public async Task SymbolBentAboutItsLongAxis_RandomData_ReadsNothing(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules)
    {
        var (photograph, _, _) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData: true);

        await Assert.That(RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out _)).IsFalse();
    }

    /// <summary>The left column's row boundaries past the finder, met by the trace, lie within 0.3 of a module of where they were drawn on its centre line, and the last one is met.</summary>
    [Test]
    [MethodDataSource(nameof(BentCards))]
    public async Task TryTracePerimeter_SymbolBentAboutItsLongAxis_LeftColumnPointsOnTheDrawnBoundaries(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules)
    {
        var (photograph, symbol, _) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData: false);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];

        await Assert.That(Trace(photograph, symbol, edges, out _, out _, out _, out _, out _, out _, out _, out var level)).IsTrue();

        var left = edges.AsSpan(RmQRImageDecoder.LeftEdgeOffset).ToArray();
        await Assert.That(float.IsNaN(left[2 * symbol.Height])).IsFalse().Because("the left column's last boundary");
        var error = LargestColumnError(left, 8, symbol.Height, 0.5f, photograph, symbol) / pixelsPerModule;
        await Assert.That(error < 0.3f).IsTrue().Because($"The left edge error is {error} modules.");
    }

    /// <summary>The grid bent onto the four edges puts every row boundary of the left and right columns within 0.3 of a module of where it was drawn on the column's centre line.</summary>
    [Test]
    [MethodDataSource(nameof(BentCards))]
    public async Task TryBendToEdges_SymbolBentAboutItsLongAxis_GridOnTheDrawnColumns(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules)
    {
        var (photograph, symbol, _) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData: false);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];
        await Assert.That(Trace(photograph, symbol, edges, out var transform, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY, out var level)).IsTrue();

        await Assert.That(RmQRImageDecoder.TryBendToEdges(photograph.Luminance, photograph.Width, photograph.Height, level, transform, edges, version, centerX, centerY, uX, uY, vX, vY)).IsTrue();

        var worst = 0f;
        foreach (var u in new[] { 0.5f, symbol.Width - 0.5f })
        {
            for (var boundary = 0; boundary <= symbol.Height; boundary++)
            {
                RmQRImageDecoder.BentPoint(transform, edges, symbol.Width, symbol.Height, u, boundary, out var x, out var y);
                var (drawnX, drawnY) = ToPixel(photograph, symbol, u, boundary);
                worst = Math.Max(worst, MathF.Sqrt((x - drawnX) * (x - drawnX) + (y - drawnY) * (y - drawnY)));
            }
        }
        var error = worst / pixelsPerModule;
        await Assert.That(error < 0.3f).IsTrue().Because($"The bent grid edge error is {error} modules.");
    }

    /// <summary>
    /// The renderer curves along the card's width. A quarter turn makes that direction run down the symbol's columns.
    /// </summary>
    private static (CameraRenderer.Photograph, RmQRCodeData, string) Render(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float bowModules, bool destroyData)
        => Shots.GetOrAdd((version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, bowModules, destroyData), key => new(() =>
        {
            var text = $"RMQR LONG AXIS {key.Item1}";
            var symbol = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = key.Item1, QuietZoneSize = 0 });
            int width = symbol.Width, height = symbol.Height;
            var random = new Random(8642);
            var dark = new bool[height, width];
            for (var row = 0; row < height; row++)
                for (var column = 0; column < width; column++)
                    dark[row, column] = key.Item7 && !RmQRModulePlacer.IsFunctionModule(key.Item1, row, column) ? random.Next(2) == 0 : symbol[row, column];
            var shot = new CameraRenderer.Shot(key.Item2, key.Item3, key.Item4, key.Item5, BowModules: key.Item6, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: 11);
            return (CameraRenderer.Render((row, column) => dark[height - 1 - column, row], height, width, 2, shot), symbol, text);
        })).Value;

    /// <summary>Symbol grid point (<paramref name="u"/>, <paramref name="v"/>) in the photograph of the card turned a quarter.</summary>
    private static (float X, float Y) ToPixel(CameraRenderer.Photograph photograph, RmQRCodeData symbol, double u, double v)
        => photograph.ToPixel(symbol.Height - v, u);

    /// <summary>The trace from the frame drawn at the finder centre, as a measured outline gives it, at the level the decoder reads edges at.</summary>
    private static bool Trace(CameraRenderer.Photograph photograph, RmQRCodeData symbol, float[] edges, out PerspectiveTransform transform, out float centerX, out float centerY, out float uX, out float uY, out float vX, out float vY, out float level)
    {
        (centerX, centerY) = ToPixel(photograph, symbol, 3.5, 3.5);
        var (rightX, rightY) = ToPixel(photograph, symbol, 4, 3.5);
        var (leftX, leftY) = ToPixel(photograph, symbol, 3, 3.5);
        var (downX, downY) = ToPixel(photograph, symbol, 3.5, 4);
        var (upX, upY) = ToPixel(photograph, symbol, 3.5, 3);
        uX = rightX - leftX;
        uY = rightY - leftY;
        vX = downX - upX;
        vY = downY - upY;
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        level = grey.EdgeLevel(threshold);
        return RmQRImageDecoder.TryTracePerimeter(photograph.Luminance, photograph.Width, photograph.Height, level, centerX, centerY, uX, uY, vX, vY, symbol.Version, edges, out transform);
    }

    /// <summary>The largest distance, in pixels, between a column's row boundary met, from <paramref name="first"/> to <paramref name="last"/>, and that boundary drawn on the column's centre line <paramref name="u"/>.</summary>
    private static float LargestColumnError(float[] points, int first, int last, float u, CameraRenderer.Photograph photograph, RmQRCodeData symbol)
    {
        var worst = 0f;
        for (var boundary = first; boundary <= last; boundary++)
        {
            if (float.IsNaN(points[2 * boundary]))
                continue;
            var (x, y) = ToPixel(photograph, symbol, u, boundary);
            worst = Math.Max(worst, MathF.Sqrt((points[2 * boundary] - x) * (points[2 * boundary] - x) + (points[2 * boundary + 1] - y) * (points[2 * boundary + 1] - y)));
        }
        return worst;
    }

    /// <summary>Whether the grid moved column by column onto the drawn centres of the top and bottom rows, each column straight between the two, reads the shot.</summary>
    private static bool ColumnsMovedOntoTheDrawnRowsRead(CameraRenderer.Photograph photograph, RmQRCodeData symbol)
    {
        int width = symbol.Width, height = symbol.Height;
        var values = new float[width * height];
        for (var column = 0; column < width; column++)
        {
            var top = ToPixel(photograph, symbol, column + 0.5, 0.5);
            var bottom = ToPixel(photograph, symbol, column + 0.5, height - 0.5);
            for (var row = 0; row < height; row++)
            {
                var f = row / (float)(height - 1);
                values[row * width + column] = LuminanceSampler.Bilinear(photograph.Luminance, photograph.Width, photograph.Height, top.X + (bottom.X - top.X) * f, top.Y + (bottom.Y - top.Y) * f);
            }
        }
        var sorted = values.Order().ToArray();
        var threshold = (sorted[sorted.Length / 10] + sorted[sorted.Length * 9 / 10]) / 2f;
        var modules = values.Select(v => v < threshold ? (byte)1 : (byte)0).ToArray();
        return RmQRCodeDecoder.TryDecode(modules, width, height, out _, out _);
    }

    private static async Task AssertCornerError(CameraRenderer.Photograph photograph, RmQRCodeData symbol, SymbolCorners corners, float pixelsPerModule)
    {
        ImagePoint[] reported = [corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft];
        (double U, double V)[] grid = [(0, 0), (symbol.Width, 0), (symbol.Width, symbol.Height), (0, symbol.Height)];
        var worst = 0f;
        for (var i = 0; i < 4; i++)
        {
            var (x, y) = ToPixel(photograph, symbol, grid[i].U, grid[i].V);
            worst = Math.Max(worst, MathF.Sqrt((reported[i].X - x) * (reported[i].X - x) + (reported[i].Y - y) * (reported[i].Y - y)));
        }
        var error = worst / pixelsPerModule;
        await Assert.That(error < 1f).IsTrue().Because($"The corner error is {error} modules.");
    }
}
