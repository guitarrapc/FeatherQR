using FeatherQR.SkiaSharp;
using TUnit.Assertions.Enums;

namespace FeatherQR.Tests;

/// <summary>
/// A builder made from content draws the symbol the generator makes from that content, for every content the generator takes.
/// </summary>
public class SymbolImageBuilderContentTest
{
    [Test]
    [Arguments("")]
    [Arguments(" ")]
    [Arguments("\t\n")]
    [Arguments("a")]
    public async Task Constructor_Content_DrawsWhatTheGeneratorMakes(string content)
    {
        await Assert.That(new QRCodeImageBuilder(content).ToByteArray())
            .IsEquivalentTo(new QRCodeImageBuilder(QRCodeGenerator.Create(content, QREccLevel.M)).ToByteArray(), CollectionOrdering.Matching)
            .Because("Standard QR");
        await Assert.That(new MicroQRCodeImageBuilder(content).ToByteArray())
            .IsEquivalentTo(new MicroQRCodeImageBuilder(MicroQRCodeGenerator.Create(content, MicroQREccLevel.M)).ToByteArray(), CollectionOrdering.Matching)
            .Because("Micro QR");
        await Assert.That(new RmQRCodeImageBuilder(content).ToByteArray())
            .IsEquivalentTo(new RmQRCodeImageBuilder(RmQRCodeGenerator.Create(content, RmQREccLevel.M)).ToByteArray(), CollectionOrdering.Matching)
            .Because("rMQR");
    }

    [Test]
    public async Task Constructor_WhitespaceContent_ReadsBack()
    {
        using var bitmap = new QRCodeImageBuilder(" ").WithModulePixelSize(8).ToBitmap();

        await Assert.That(QRCodeDecoderExtensions.TryDecode(bitmap, out var text)).IsTrue();
        await Assert.That(text).IsEqualTo(" ");
    }

    [Test]
    public async Task Constructor_NullContent_ThrowsNamingTheArgument()
    {
        var standard = Assert.Throws<ArgumentNullException>(() => new QRCodeImageBuilder((string)null!));
        var micro = Assert.Throws<ArgumentNullException>(() => new MicroQRCodeImageBuilder((string)null!));
        var rmqr = Assert.Throws<ArgumentNullException>(() => new RmQRCodeImageBuilder((string)null!));

        await Assert.That(standard.ParamName).IsEqualTo("content");
        await Assert.That(micro.ParamName).IsEqualTo("content");
        await Assert.That(rmqr.ParamName).IsEqualTo("content");
    }
}
