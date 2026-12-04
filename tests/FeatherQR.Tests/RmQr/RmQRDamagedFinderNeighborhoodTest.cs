using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

public class RmQRDamagedFinderNeighborhoodTest
{
    private const int PixelsPerModule = 4;
    private const int QuietZone = 4;
    private const string Payload = "12345";

    public static IEnumerable<RmQRVersion> AllVersions() => Enum.GetValues<RmQRVersion>();

    [Test]
    [MethodDataSource(nameof(AllVersions))]
    public async Task FinderSideFormatThreeBitsOff_StillDecodes(RmQRVersion version)
    {
        var (image, width, height) = Render(version, 3, 0, hideSubFinder: false);

        await Assert.That(RmQRCodeDecoder.TryDecodeImage(image, width, height, out var text, out _)).IsTrue();
        await Assert.That(text).IsEqualTo(Payload);
    }

    [Test]
    [Arguments(0, 4, false)]
    [Arguments(2, 4, false)]
    [Arguments(3, 3, false)]
    [Arguments(3, 4, false)]
    [Arguments(3, 4, true)]
    public async Task CorrectableFormatAndDamagedFunctionModules_StillDecode(int formatErrors, int functionErrors, bool hideSubFinder)
    {
        // The separator and timing damage leaves the data and both format copies alone.
        var (image, width, height) = Render(RmQRVersion.R7x43, formatErrors, functionErrors, hideSubFinder);

        await Assert.That(RmQRCodeDecoder.TryDecodeImage(image, width, height, out var text, out var info)).IsTrue();
        await Assert.That(text).IsEqualTo(Payload);
        await Assert.That(info.Version).IsEqualTo(RmQRVersion.R7x43);
        await AssertDrawnCorners(info.Corners, width, height);

        var symbols = RmQRCodeDecoder.DecodeImageSymbols(image, width, height);
        await Assert.That(symbols.Length).IsEqualTo(1);
        await Assert.That(symbols[0].Text).IsEqualTo(Payload);
        await AssertDrawnCorners(symbols[0].Info.Corners, width, height);
    }

    private static async Task AssertDrawnCorners(SymbolCorners corners, int width, int height)
    {
        const int Margin = QuietZone * PixelsPerModule;
        var right = width - Margin;
        var bottom = height - Margin;
        (ImagePoint Actual, int X, int Y)[] expected =
            [(corners.TopLeft, Margin, Margin), (corners.TopRight, right, Margin),
             (corners.BottomRight, right, bottom), (corners.BottomLeft, Margin, bottom)];
        foreach (var (actual, x, y) in expected)
        {
            var dx = actual.X - x;
            var dy = actual.Y - y;
            await Assert.That(MathF.Sqrt(dx * dx + dy * dy)).IsLessThanOrEqualTo(PixelsPerModule);
        }
    }

    private static (byte[] Image, int Width, int Height) Render(RmQRVersion version, int formatErrors, int functionErrors, bool hideSubFinder)
    {
        var symbol = RmQRCodeGenerator.Create(Payload, RmQREccLevel.M,
            new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var width = (symbol.Width + 2 * QuietZone) * PixelsPerModule;
        var height = (symbol.Height + 2 * QuietZone) * PixelsPerModule;
        var image = new byte[width * height];
        image.AsSpan().Fill(255);
        int[] formatBits = [0, 7, 16];
        (int Row, int Column)[] functionModules = [(0, 7), (0, 12), (1, 7), (0, 11)];
        var flipped = new HashSet<(int Row, int Column)>();
        for (var i = 0; i < formatErrors; i++)
        {
            RmQRConstants.GetFormatModule(formatBits[i], subFinderSide: false, symbol.Height, symbol.Width, out var row, out var column);
            flipped.Add((row, column));
        }
        for (var i = 0; i < functionErrors; i++)
            flipped.Add(functionModules[i]);

        for (var row = 0; row < symbol.Height; row++)
        {
            for (var column = 0; column < symbol.Width; column++)
            {
                if (hideSubFinder && row >= symbol.Height - 5 && column >= symbol.Width - 5)
                    continue;
                if (symbol[row, column] == flipped.Contains((row, column)))
                    continue;
                var start = (row + QuietZone) * PixelsPerModule * width + (column + QuietZone) * PixelsPerModule;
                for (var dy = 0; dy < PixelsPerModule; dy++)
                    image.AsSpan(start + dy * width, PixelsPerModule).Clear();
            }
        }
        return (image, width, height);
    }
}
