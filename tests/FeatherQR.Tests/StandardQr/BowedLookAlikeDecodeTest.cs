namespace FeatherQR.Tests;

/// <summary>
/// Bowed symbols at 2.5 px a module. A window centred four modules along a grid axis from an alignment pattern holds the pattern's outer ring as its own, and the data around it can pass every other check.
/// Each pattern's ring samples fall on pixel corners, where float error in the mesh's axes decides which pixel truncation reads, and one choice reads an edge pixel that fails the ring.
/// The pattern must still pass, or the mesh anchors a node on the look-alike, and each symbol reads.
/// </summary>
public class BowedLookAlikeDecodeTest
{
    [Test]
    [Arguments(25, QREccLevel.M, "FQR BOW v25 M 0 WOEVUWUBAKHC", 4f, 0f)]
    [Arguments(14, QREccLevel.L, "FQR BOW v14 L 3 JMOEOIDBSWQX", 5f, 0f)]
    [Arguments(10, QREccLevel.H, "FQR BOW v10 H 4 LQSEMCTWMQHE", 3f, 0f)]
    [Arguments(9, QREccLevel.L, "FQR BOW v9 L 1 UNQRCJXQRSGS", 4f, 90f)]
    [Arguments(7, QREccLevel.M, "FQR BOW v7 M 0 FBJWBSTTDXDG", 5f, 90f)]
    public async Task PatternBesideALookAlike_AnchorsTheMesh(int version, QREccLevel level, string payload, float bowModules, float degrees)
    {
        var qr = QRCodeGenerator.Create(payload, level, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version), QuietZoneSize = 0 });
        var (luminance, side) = BowedRenderer.Render(qr, 2.5f, degrees, bowModules);

        var success = QRCodeDecoder.TryDecodeImage(luminance, side, side, out var text, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(text).IsEqualTo(payload);
    }
}
