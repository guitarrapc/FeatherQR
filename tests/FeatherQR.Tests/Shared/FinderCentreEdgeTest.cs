using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// A finder-like run that ends at the far edge of an image longer than 2^25 pixels on that side. A float there holds only every fourth pixel, so the centre of the run can round up to the side itself, which is outside the image. The centre has to stay inside, and the read has to answer "not read".
/// </summary>
public class FinderCentreEdgeTest
{
    // 2^25 + 8: the centre of a 1:1:3:1:1 run that ends here is 2^25 + 4.5, a tie that rounds to the side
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
}
