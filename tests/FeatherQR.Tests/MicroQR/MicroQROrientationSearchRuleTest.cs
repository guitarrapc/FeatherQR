using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The rule that ends a Micro QR finder candidate before its orientation search: a finder whose symbol runs on past the longest Micro QR symbol along the finder's axes belongs to another symbology (<see cref="FinderExtentProbe"/>).
/// On such a finder the rule saves time and changes no read. A read shows the rule only at its price: a turned symbol with a pattern inside its quiet zone, which the walk takes for the symbol's own modules.
/// A pattern past the two modules of the quiet zone costs no read, on any of the symbol's four sides.
/// The frames along the image axes come before the rule, so a symbol at a right angle reads whatever lies beside it.
/// </summary>
public class MicroQROrientationSearchRuleTest
{
    private const float PixelsPerModule = 4f;

    public static IEnumerable<(string Text, MicroQREccLevel Level, float Degrees)> TurnedSymbols()
    {
        yield return ("123", MicroQREccLevel.ErrorDetectionOnly, 30f);
        yield return ("12345", MicroQREccLevel.L, 15f);
        yield return ("12345", MicroQREccLevel.L, 45f);
        yield return ("HELLO WORLD", MicroQREccLevel.L, 60f);
        yield return ("HELLO WORLD", MicroQREccLevel.L, 200f);
    }

    public static IEnumerable<(string Text, MicroQREccLevel Level, float Degrees, FieldSide Side)> TurnedSymbolsOnEverySide()
    {
        foreach (var side in Enum.GetValues<FieldSide>())
        {
            foreach (var (text, level, degrees) in TurnedSymbols())
                yield return (text, level, degrees, side);
        }
    }

    public static IEnumerable<(string Text, MicroQREccLevel Level, float Degrees, FieldSide Side)> TurnedSymbolsTheFieldLengthens()
    {
        foreach (var side in (FieldSide[])[FieldSide.Right, FieldSide.Left, FieldSide.Top])
        {
            foreach (var (text, level, degrees) in TurnedSymbols())
                yield return (text, level, degrees, side);
        }

        // "12345" is left out below the symbol. Its rows 9 and 10 have one dark module in the finder's seven columns, so the walk ends inside the symbol
        yield return ("123", MicroQREccLevel.ErrorDetectionOnly, 30f, FieldSide.Bottom);
        yield return ("HELLO WORLD", MicroQREccLevel.L, 60f, FieldSide.Bottom);
        yield return ("HELLO WORLD", MicroQREccLevel.L, 200f, FieldSide.Bottom);
    }

    /// <summary>
    /// A field of modules one module from the symbol's edge, where the quiet zone asks for two. The walk from the finder crosses the one light module and runs on through the field,
    /// so the finder is taken for a longer symbol's and the turned symbol is not read, by the one-symbol call, the call for every symbol or the read of every symbology.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(TurnedSymbolsTheFieldLengthens))]
    public async Task TurnedSymbol_WithAPatternInsideItsQuietZone_IsNotSearched(string text, MicroQREccLevel level, float degrees, FieldSide side)
    {
        var (luminance, width, height) = BesideAField(text, level, side, gap: 1, degrees);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out _, out _);

        await Assert.That(read).IsFalse();
        await Assert.That(MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length).IsEqualTo(0);
        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, width, height).Length).IsEqualTo(0);
    }

    /// <summary>
    /// The same field past the two modules of the quiet zone, on each side of the symbol: the walk ends at the quiet zone, and the turned symbol is read.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(TurnedSymbolsOnEverySide))]
    public async Task TurnedSymbol_WithThePatternPastItsQuietZone_IsRead(string text, MicroQREccLevel level, float degrees, FieldSide side)
    {
        var (luminance, width, height) = BesideAField(text, level, side, gap: 2, degrees);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
        var symbols = MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(symbols.Length).IsEqualTo(1);
        await Assert.That(symbols[0].Text).IsEqualTo(text);
        var mixed = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(mixed.Length).IsEqualTo(1);
        await Assert.That(mixed[0].Text).IsEqualTo(text);
    }

    /// <summary>
    /// Two renders with the field two modules from the finder's side, at low density and under keystone. Neither is read when the walk starts at the separator's far edge.
    /// </summary>
    [Test]
    [Arguments(MicroQRVersion.M4, 2f, 18f, 0f, 0f)]
    [Arguments(MicroQRVersion.M3, 3f, 15f, 0.16f, 90f)]
    public async Task TurnedSymbol_WithAFieldTwoModulesFromTheFinderSide_IsRead(MicroQRVersion version, float pixelsPerModule, float degrees, float keystone, float tiltDegrees)
    {
        const string Text = "HELLO WORLD";
        var data = MicroQRCodeGenerator.Create(Text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var (isDark, columns, rows, _, _) = FieldBesideSymbol.Compose((row, col) => data[row, col], data.Size, FieldSide.Left, gap: 2);
        var (luminance, width, height) = SupersampledRenderer.Render(isDark, columns, rows, pixelsPerModule, degrees, keystone, tiltDegrees);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(Text);
        var symbols = MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(symbols.Length).IsEqualTo(1);
        await Assert.That(symbols[0].Text).IsEqualTo(Text);
        var mixed = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(mixed.Length).IsEqualTo(1);
        await Assert.That(mixed[0].Text).IsEqualTo(Text);
    }

    /// <summary>At a right angle the frames along the image axes read the symbol before the rule is asked, with the field inside its quiet zone.</summary>
    [Test]
    [Arguments("12345", MicroQREccLevel.L, 0f, FieldSide.Right)]
    [Arguments("12345", MicroQREccLevel.L, 90f, FieldSide.Left)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, 180f, FieldSide.Top)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, 270f, FieldSide.Bottom)]
    public async Task SymbolAtARightAngle_WithAPatternInsideItsQuietZone_IsRead(string text, MicroQREccLevel level, float degrees, FieldSide side)
    {
        var (luminance, width, height) = BesideAField(text, level, side, gap: 1, degrees);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
    }

    /// <summary>
    /// Paper the global threshold calls dark from the symbol's edge on, its quiet zone included. The walk cannot tell a shadow from a symbol and gives no answer,
    /// so the finder is searched and the turned symbol is read.
    /// </summary>
    [Test]
    [Arguments("12345", MicroQREccLevel.L, 15f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, 45f)]
    [Arguments("MICRO QR M4 TEST", MicroQREccLevel.L, 200f)]
    public async Task TurnedSymbol_WithShadedPaperPastItsEdge_IsRead(string text, MicroQREccLevel level, float degrees)
    {
        const int Paper = 20;
        const byte Shade = 40;
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        var (luminance, width, height) = SupersampledRenderer.Render((row, col) => col < size && data[row, col], size + Paper, size, PixelsPerModule, degrees, 0f);
        // The same grid with the paper past the symbol's edge dark, as a mask for the shade
        var (mask, _, _) = SupersampledRenderer.Render((row, col) => col >= size, size + Paper, size, PixelsPerModule, degrees, 0f);
        for (var i = 0; i < luminance.Length; i++)
            luminance[i] = Math.Min(luminance[i], (byte)(255 - (255 - mask[i]) * (255 - Shade) / 255));

        // The premise: the shaded paper is dark under the global threshold
        var histogram = new int[Binarizer.HistogramBins];
        Binarizer.FillHistogram(luminance, histogram);
        var threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out _);
        SupersampledGeometry.GridToPixel(size + Paper, size, PixelsPerModule, degrees, 0f).Transform(size + 10f, size / 2f, out var shadeX, out var shadeY);
        await Assert.That(luminance[(int)shadeY * width + (int)shadeX] < threshold).IsTrue();

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
    }

    /// <summary>The symbol with a field of alternating modules on one <paramref name="side"/>, <paramref name="gap"/> light modules from its edge, turned by <paramref name="degrees"/> (<see cref="FieldBesideSymbol"/>).</summary>
    private static (byte[] Luminance, int Width, int Height) BesideAField(string text, MicroQREccLevel level, FieldSide side, int gap, float degrees)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var (isDark, columns, rows, _, _) = FieldBesideSymbol.Compose((row, col) => data[row, col], data.Size, side, gap);
        return SupersampledRenderer.Render(isDark, columns, rows, PixelsPerModule, degrees, 0f);
    }
}
