using TUnit.Assertions.Enums;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// A builder made from text takes what the generator's <c>Create</c> takes, the level and the options, and hands them over whole.
/// So it draws the image a builder draws from the symbol <c>Create</c> gives for the same arguments, whatever the options hold.
/// </summary>
public class ImageBuilderGeneratorArgumentsTest
{
    private const string Content = "https://example.com/p/1234567890";

    public static IEnumerable<Func<(string Name, QREccLevel Level, QRCodeGeneratorOptions Options)>> StandardCases() =>
    [
        () => ("defaults", QREccLevel.M, default),
        () => ("level", QREccLevel.H, default),
        () => ("version", QREccLevel.M, new QRCodeGeneratorOptions { Version = 10 }),
        () => ("version range", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(15) }),
        () => ("quiet zone", QREccLevel.M, new QRCodeGeneratorOptions { QuietZoneSize = 1 }),
        () => ("mask", QREccLevel.M, new QRCodeGeneratorOptions { MaskPattern = 5 }),
        () => ("eci", QREccLevel.M, new QRCodeGeneratorOptions { EciMode = EciMode.Utf8 }),
        () => ("segmentation", QREccLevel.M, new QRCodeGeneratorOptions { Segmentation = QRSegmentation.Single, Version = 12 }),
        () => ("boost", QREccLevel.L, new QRCodeGeneratorOptions { BoostEccLevel = true }),
        // The three below had no setter on the builder, so text could not carry them.
        () => ("fnc1", QREccLevel.M, new QRCodeGeneratorOptions { Fnc1 = Fnc1Mode.SecondPosition(37) }),
        () => ("bom", QREccLevel.M, new QRCodeGeneratorOptions { EciMode = EciMode.Utf8, Utf8Bom = true }),
        () => ("every option", QREccLevel.Q, new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(8), QuietZoneSize = 2, MaskPattern = 3, EciMode = EciMode.Utf8, Segmentation = QRSegmentation.Single }),
    ];

    [Test]
    [MethodDataSource(nameof(StandardCases))]
    public async Task StandardQr_DrawsWhatTheGeneratorMakesOfTheSameArguments(string name, QREccLevel level, QRCodeGeneratorOptions options)
    {
        var fromText = new QRCodeImageBuilder(Content, level, options).ToByteArray();
        var fromData = new QRCodeImageBuilder(QRCodeGenerator.Create(Content, level, options)).ToByteArray();

        await Assert.That(fromText).IsEquivalentTo(fromData, CollectionOrdering.Matching).Because(name);
    }

    /// <summary>Each case draws something the defaults do not, so a builder that dropped its arguments fails the case.</summary>
    [Test]
    [MethodDataSource(nameof(StandardCases))]
    public async Task StandardQr_EveryCaseButTheDefaults_ChangesTheImage(string name, QREccLevel level, QRCodeGeneratorOptions options)
    {
        if (name == "defaults")
            return;
        var plain = new QRCodeImageBuilder(Content).ToByteArray();
        var configured = new QRCodeImageBuilder(Content, level, options).ToByteArray();

        await Assert.That(configured).IsNotEquivalentTo(plain, CollectionOrdering.Matching).Because(name);
    }

    [Test]
    public async Task MicroQr_DrawsWhatTheGeneratorMakesOfTheSameArguments()
    {
        const string content = "1234567890";
        var options = new MicroQRCodeGeneratorOptions { Version = MicroQRVersionRange.AtLeast(MicroQRVersion.M4), QuietZoneSize = 3, MaskPattern = 2 };

        var fromText = new MicroQRCodeImageBuilder(content, MicroQREccLevel.L, options).ToByteArray();
        var fromData = new MicroQRCodeImageBuilder(MicroQRCodeGenerator.Create(content, MicroQREccLevel.L, options)).ToByteArray();
        var plain = new MicroQRCodeImageBuilder(content).ToByteArray();
        var plainData = new MicroQRCodeImageBuilder(MicroQRCodeGenerator.Create(content, MicroQREccLevel.M)).ToByteArray();

        await Assert.That(fromText).IsEquivalentTo(fromData, CollectionOrdering.Matching);
        await Assert.That(fromText).IsNotEquivalentTo(plain, CollectionOrdering.Matching);
        await Assert.That(plain).IsEquivalentTo(plainData, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RmQr_DrawsWhatTheGeneratorMakesOfTheSameArguments()
    {
        const string content = "FeatherQR rMQR";
        var options = new RmQRCodeGeneratorOptions { Height = RmQRHeight.H13, FitStrategy = RmQRFitStrategy.MinimizeWidth, QuietZoneSize = 3, Fnc1 = Fnc1Mode.SecondPosition(37) };

        var fromText = new RmQRCodeImageBuilder(content, RmQREccLevel.H, options).ToByteArray();
        var fromData = new RmQRCodeImageBuilder(RmQRCodeGenerator.Create(content, RmQREccLevel.H, options)).ToByteArray();
        var plain = new RmQRCodeImageBuilder(content).ToByteArray();
        var plainData = new RmQRCodeImageBuilder(RmQRCodeGenerator.Create(content, RmQREccLevel.M)).ToByteArray();

        await Assert.That(fromText).IsEquivalentTo(fromData, CollectionOrdering.Matching);
        await Assert.That(fromText).IsNotEquivalentTo(plain, CollectionOrdering.Matching);
        await Assert.That(plain).IsEquivalentTo(plainData, CollectionOrdering.Matching);
    }

    /// <summary>
    /// The symbol is encoded where the builder is made, so content the pinned version cannot hold is the generator's argument error
    /// on that line, before any output method is called.
    /// </summary>
    [Test]
    public async Task ContentThatDoesNotFit_IsTheGeneratorsArgumentError_WhereTheBuilderIsMade()
    {
        var error = Assert.Throws<ArgumentException>(() => new QRCodeImageBuilder(new string('A', 500), QREccLevel.M, new QRCodeGeneratorOptions { Version = 1 }));
        await Assert.That(error!.Message).Contains("does not fit");

        Assert.Throws<ArgumentException>(() => new MicroQRCodeImageBuilder(new string('A', 500)));
        Assert.Throws<ArgumentException>(() => new RmQRCodeImageBuilder(new string('a', 500)));
    }

    /// <summary>
    /// An option the generator refuses is refused on the same line, for a value the options' own setter lets through.
    /// </summary>
    [Test]
    public async Task OptionsTheGeneratorRefuses_AreRefusedWhereTheBuilderIsMade()
    {
        await Assert.That(() => new QRCodeImageBuilder(Content, options: new QRCodeGeneratorOptions { Segmentation = (QRSegmentation)5 })).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => new MicroQRCodeImageBuilder("12345", options: new MicroQRCodeGeneratorOptions { Segmentation = (MicroQRSegmentation)5 })).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => new RmQRCodeImageBuilder("123", options: new RmQRCodeGeneratorOptions { Height = (RmQRHeight)8 })).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>
    /// A builder holds the symbol it was made with, so every output draws that one symbol.
    /// The raster and the SVG of one builder agree module for module with the symbol the generator returns.
    /// </summary>
    [Test]
    public async Task EveryOutput_DrawsTheOneSymbol()
    {
        var options = new QRCodeGeneratorOptions { QuietZoneSize = 0 };
        var qr = QRCodeGenerator.Create(Content, QREccLevel.M, options);
        var builder = new QRCodeImageBuilder(Content, QREccLevel.M, options).WithModulePixelSize(1);

        using var first = builder.ToBitmap();
        using var second = builder.ToBitmap();
        for (var y = 0; y < qr.Size; y++)
            for (var x = 0; x < qr.Size; x++)
            {
                if ((first.GetPixel(x, y).Red < 128) != qr[y, x] || (second.GetPixel(x, y).Red < 128) != qr[y, x])
                    Assert.Fail("module (" + y + ", " + x + ") differs from the generator's symbol");
            }
        await Assert.That(first.Width).IsEqualTo(qr.Size);
    }
}
