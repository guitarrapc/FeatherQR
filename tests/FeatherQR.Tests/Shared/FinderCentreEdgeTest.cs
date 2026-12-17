using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// A finder-like run that ends at the far edge of an image longer than 2^25 pixels on that side. A float there holds only every fourth pixel, so the centre of the run can round up to the side itself, which is outside the image. The centre has to stay inside, and the read has to answer "not read".
/// </summary>
public class FinderCentreEdgeTest
{
    // The side, 2^25 + 8. For a 1:1:3:1:1 run that ends at the side, the middle run stops at 2^25 + 6, a tie that a float rounds up to the side.
    private const int Side = (1 << 25) + 8;

    private static byte[] RunAtTheFarEnd()
    {
        var luminance = new byte[Side];
        luminance.AsSpan().Fill(255);
        luminance[Side - 7] = 0;
        luminance.AsSpan(Side - 5, 3).Clear();
        luminance[Side - 1] = 0;
        return luminance;
    }

    [Test]
    public async Task TryDecodeImage_RunAtTheEndOfAVeryWideRow_IsNotRead()
    {
        var luminance = RunAtTheFarEnd();

        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, Side, 1, out string _, out var info)).IsFalse();
        await Assert.That(info.Status).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(MicroQRCodeDecoder.TryDecodeImage(luminance, Side, 1, out string _, out _)).IsFalse();
        await Assert.That(RmQRCodeDecoder.TryDecodeImage(luminance, Side, 1, out string _, out _)).IsFalse();
    }

    [Test]
    [Arguments(false, false)]
    [Arguments(false, true)]
    [Arguments(true, false)]
    [Arguments(true, true)]
    public async Task CrossCheck_RunAtTheFarEnd_CentreStaysInsideTheImage(bool vertical, bool referenceWalk)
    {
        var luminance = RunAtTheFarEnd();
        var width = vertical ? 1 : Side;
        var height = vertical ? Side : 1;
        var centerX = vertical ? 0 : Side - 4;
        var centerY = vertical ? Side - 4 : 0;
        GreyLevels grey = default;

        var centre = FinderPatternFinder.CrossCheck(luminance, width, height, 128, grey, centerX, centerY, vertical, expectedTotal: 7, rowShiftSign: 0, referenceWalk, out var total, out _, out _, default);

        await Assert.That(total).IsEqualTo(7);
        await Assert.That((double)centre).IsLessThan(Side);
        await Assert.That((double)centre).IsGreaterThanOrEqualTo(Side - 8);
    }

    /// <summary>A small crisp finder whose bottom row is the last row of an image taller than 2^23 pixels. A float there holds no half pixel, so the centre rounds and the top edge found from it can be a row low, and the 7 × 7 module read would then reach one row past the image. The read has to answer "not read".</summary>
    [Test]
    public async Task TryDecodeImage_SmallFinderOnTheLastRowOfAVeryTallImage_IsNotRead()
    {
        const int Width = 16;
        const int Height = (1 << 23) + 5;
        const int X = 3;
        const int Top = Height - 7;
        var luminance = new byte[Width * Height];
        luminance.AsSpan().Fill(255);
        // The dark columns of each pattern row, from X. Column X + 5 reads 1:1:3:1:1 down to the bottom edge, and the centre row leaves it unsampled, so the module read passes every row above the last
        int[][] rows =
        [
            [5],
            [0, 1, 2, 3, 4, 6, 7, 8],
            [0, 5, 8],
            [0, 2, 4, 5, 6, 8],
            [0, 2, 3, 4, 5, 6, 8],
            [0, 2, 3, 4, 6, 8],
            [0, 5, 8],
        ];
        for (var row = 0; row < rows.Length; row++)
        {
            foreach (var x in rows[row])
                luminance[(Top + row) * Width + X + x] = 0;
        }

        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, Width, Height, out string _, out _)).IsFalse();
        await Assert.That(MicroQRCodeDecoder.TryDecodeImage(luminance, Width, Height, out string _, out _)).IsFalse();
        await Assert.That(RmQRCodeDecoder.TryDecodeImage(luminance, Width, Height, out string _, out _)).IsFalse();
        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, Width, Height).Length).IsEqualTo(0);
    }
}
