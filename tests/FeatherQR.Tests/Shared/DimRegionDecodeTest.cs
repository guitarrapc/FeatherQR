using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// A symbol on a paper label in the dim part of a photograph whose other part is lit: its ink and paper lie closer than the regional binarization's flat floor, and the lit part sets the global threshold above them both.
/// </summary>
public class DimRegionDecodeTest
{
    internal const string Content = "FQR 2.0 DIM REGION";

    // Near the levels of a photograph of labels on a dark board beside a torch's spot: ink and paper 18 apart, the board as dark as the ink
    private const byte Lit = 200;
    private const byte DimSurround = 2;
    private const byte DimInk = 2;
    private const byte DimPaper = 20;

    public static IEnumerable<(float, float)> Shapes()
    {
        foreach (var pixelsPerModule in new[] { 3f, 4f, 6f })
        {
            yield return (pixelsPerModule, 0f);
            yield return (pixelsPerModule, 30f);
        }
    }

    [Test]
    [MethodDataSource(nameof(Shapes))]
    public async Task StandardQR_SymbolInDimRegion_Decodes(float pixelsPerModule, float turnDegrees)
    {
        var qr = QRCodeGenerator.Create(Content, QREccLevel.M, new QRCodeGeneratorOptions { Version = 3 });
        var scene = Render((row, column) => qr[row, column], qr.Size, pixelsPerModule, turnDegrees);

        await Assert.That(UnevenLightingDecodeTest.GlobalAttemptsRead(UnevenLightingDecodeTest.Symbology.StandardQR, scene.Luminance, scene.Width, scene.Height)).IsFalse().Because("the case needs the regional pass");

        var success = QRCodeDecoder.TryDecodeImage(scene.Luminance, scene.Width, scene.Height, out var text, out var info);

        await Assert.That(success).IsTrue().Because($"{info.Status}");
        await Assert.That(text).IsEqualTo(Content);
        await AssertCorners(info.Corners, scene, pixelsPerModule);
    }

    /// <summary>The same scene with the symbol's data replaced by noise, its finders, timing patterns and format information kept: nothing reads, and the regional pass finds the symbol and refuses its data.</summary>
    [Test]
    [MethodDataSource(nameof(Shapes))]
    public async Task StandardQR_SymbolInDimRegionDataDestroyed_DoesNotDecode(float pixelsPerModule, float turnDegrees)
    {
        var qr = QRCodeGenerator.Create(Content, QREccLevel.M, new QRCodeGeneratorOptions { Version = 3 });
        var core = qr.Size - 8;
        var random = new Random(1234);
        var noise = new bool[qr.Size, qr.Size];
        for (var row = 0; row < qr.Size; row++)
        {
            for (var column = 0; column < qr.Size; column++)
                noise[row, column] = random.Next(2) == 0;
        }
        bool IsDark(int row, int column)
        {
            var r = row - 4;
            var c = column - 4;
            var kept = r < 0 || c < 0 || r >= core || c >= core
                || (r < 9 && c < 9) || (r < 9 && c >= core - 8) || (r >= core - 8 && c < 9)
                || r == 6 || c == 6;
            return kept ? qr[row, column] : noise[row, column];
        }
        var scene = Render(IsDark, qr.Size, pixelsPerModule, turnDegrees);

        var success = QRCodeDecoder.TryDecodeImage(scene.Luminance, scene.Width, scene.Height, out _, out var info);

        await Assert.That(success).IsFalse().Because($"{info.Status}");
        await Assert.That(RegionalStatus(scene.Luminance, scene.Width, scene.Height)).IsEqualTo(DecodeStatus.DataUncorrectable);
    }

    /// <summary>The positive regional binarization decoded as the regional pass decodes it, with the grey image it was made from.</summary>
    private static DecodeStatus RegionalStatus(byte[] luminance, int width, int height)
    {
        var binarized = new byte[luminance.Length];
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out _);
        if (!LocalBinarizer.TryBinarize(luminance, width, height, negative: false, threshold, binarized, new int[LocalBinarizer.ScratchLength(width, height)], out var darkCount))
            return DecodeStatus.NotDetected;
        var histogram = new int[Binarizer.HistogramBins];
        histogram[LocalBinarizer.Dark] = darkCount;
        histogram[LocalBinarizer.Light] = binarized.Length - darkCount;
        return QRImageDecoder.DecodeLuminanceCore(binarized, luminance, negative: false, histogram, width, height, new char[QRCodeDecoder.GetMaxDecodedLength(40)], out _, out _);
    }

    private static async Task AssertCorners(SymbolCorners actual, Scene scene, float pixelsPerModule)
    {
        var tolerance = 0.5f * pixelsPerModule;
        await Assert.That(actual.IsEmpty).IsFalse();
        (ImagePoint Actual, (float X, float Y) Expected, string Name)[] corners =
        [
            (actual.TopLeft, scene.Corners[0], "TopLeft"),
            (actual.TopRight, scene.Corners[1], "TopRight"),
            (actual.BottomRight, scene.Corners[2], "BottomRight"),
            (actual.BottomLeft, scene.Corners[3], "BottomLeft"),
        ];
        foreach (var (point, expected, name) in corners)
        {
            var distance = MathF.Sqrt((point.X - expected.X) * (point.X - expected.X) + (point.Y - expected.Y) * (point.Y - expected.Y));
            await Assert.That(distance).IsLessThanOrEqualTo(tolerance).Because($"{name} at ({point.X}, {point.Y}), drawn at ({expected.X}, {expected.Y})");
        }
    }

    internal sealed record Scene(byte[] Luminance, int Width, int Height, (float X, float Y)[] Corners);

    /// <summary>
    /// The left half lit, the right half dim with a label in it: the symbol and its quiet zone, turned about the half's centre and anti-aliased (4 × 4 samples a pixel).
    /// The dim surround keeps the label 8 modules clear of the lit half.
    /// </summary>
    /// <param name="side">Modules a side, quiet zone of 4 included.</param>
    internal static Scene Render(Func<int, int, bool> isDark, int side, float pixelsPerModule, float turnDegrees)
    {
        var radians = turnDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(radians);
        var sin = MathF.Sin(radians);
        var extent = side * pixelsPerModule;
        var region = (int)MathF.Ceiling(extent * (MathF.Abs(cos) + MathF.Abs(sin)) + 16 * pixelsPerModule);
        var width = 2 * region;
        var height = region;
        var centreX = region + region / 2f;
        var centreY = region / 2f;
        const int samples = 4;

        var luminance = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (x < region)
                {
                    luminance[y * width + x] = Lit;
                    continue;
                }
                var sum = 0;
                for (var sy = 0; sy < samples; sy++)
                {
                    for (var sx = 0; sx < samples; sx++)
                    {
                        var px = x + (sx + 0.5f) / samples - centreX;
                        var py = y + (sy + 0.5f) / samples - centreY;
                        // Back into the symbol's own axes
                        var column = (px * cos + py * sin + extent / 2f) / pixelsPerModule;
                        var row = (-px * sin + py * cos + extent / 2f) / pixelsPerModule;
                        var onLabel = column >= 0 && row >= 0 && column < side && row < side;
                        sum += !onLabel ? DimSurround : isDark((int)row, (int)column) ? DimInk : DimPaper;
                    }
                }
                luminance[y * width + x] = (byte)MathF.Round(sum / (float)(samples * samples));
            }
        }

        // The module area's corners, quiet zone excluded, from the symbol's own axes into the image
        (float X, float Y) ToImage(float column, float row)
        {
            var a = column * pixelsPerModule - extent / 2f;
            var b = row * pixelsPerModule - extent / 2f;
            return (a * cos - b * sin + centreX, a * sin + b * cos + centreY);
        }
        var near = 4f;
        var far = side - 4f;
        return new Scene(luminance, width, height, [ToImage(near, near), ToImage(far, near), ToImage(far, far), ToImage(near, far)]);
    }
}
