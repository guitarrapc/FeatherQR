namespace FeatherQR.Tests;

/// <summary>
/// A finder printed at another scale than the symbol puts the dimension estimate a version off and close to that wrong dimension, so the estimate's distance from it does not tell whether it is right.
/// With the timing patterns worn away nothing else names the dimension below version 7, and the second-nearest dimension is what reads the symbol.
/// </summary>
public class RunnerUpDimensionDecodeTest
{
    private const int PixelsPerModule = 10;
    private const int QuietZone = 4;

    /// <summary>Finders a tenth smaller put the estimate above the dimension, and finders a tenth larger put it below.</summary>
    [Test]
    [Arguments(4, 9)]
    [Arguments(5, 9)]
    [Arguments(6, 9)]
    [Arguments(6, 11)]
    public async Task WrongEstimateCloseToAnotherDimension_StillReads(int version, int finderPixelsPerModule)
    {
        const string text = "FQR558";
        var qr = QRCodeGenerator.Create(text, QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version), QuietZoneSize = 0 });
        var (luminance, side) = Render(qr, finderPixelsPerModule);

        QRCodeDecoder.TryDecodeImage(luminance, side, side, out var decoded, out var info);

        await Assert.That((info.Status, decoded)).IsEqualTo((DecodeStatus.Success, text));
    }

    /// <summary>The symbol with its finders redrawn about their own centres at another scale and modules 8 to 19 of both timing patterns light.</summary>
    private static (byte[] Luminance, int Side) Render(QRCodeData qr, int finderPixelsPerModule)
    {
        var size = qr.Size;
        var side = (size + 2 * QuietZone) * PixelsPerModule;
        var luminance = new byte[side * side];
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
                luminance[y * side + x] = IsDark(x, y) ? (byte)0 : (byte)255;
        }
        return (luminance, side);

        bool IsDark(int x, int y)
        {
            var column = x / PixelsPerModule - QuietZone;
            var row = y / PixelsPerModule - QuietZone;
            foreach (var (left, top) in new[] { (0, 0), (size - 7, 0), (0, size - 7) })
            {
                // The ring of the seven finder modules and its separator, wide enough for the larger finder
                var fromCentreX = Math.Abs(x + 0.5f - (left + 3.5f + QuietZone) * PixelsPerModule) / finderPixelsPerModule;
                var fromCentreY = Math.Abs(y + 0.5f - (top + 3.5f + QuietZone) * PixelsPerModule) / finderPixelsPerModule;
                var ring = Math.Max(fromCentreX, fromCentreY);
                if (ring < 3.5f)
                    return ring < 1.5f || ring >= 2.5f;
                if (column >= left && column < left + 7 && row >= top && row < top + 7)
                    return false;
            }
            if (column < 0 || row < 0 || column >= size || row >= size)
                return false;
            if ((row == 6 && column is >= 8 and <= 19) || (column == 6 && row is >= 8 and <= 19))
                return false;
            return qr[row, column];
        }
    }
}
