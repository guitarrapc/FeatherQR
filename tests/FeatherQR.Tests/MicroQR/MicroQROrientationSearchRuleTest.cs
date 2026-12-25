using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// Dense patterns beside a turned symbol can make an extent probe mistake that pattern for part of the symbol.
/// These cases exercise agreeing and disagreeing probes, as well as the axis-aligned reads that precede them.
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
            {
                // The second frame does not confirm the first for this left-side field.
                if (side == FieldSide.Left && text == "12345" && degrees == 15f)
                    continue;

                yield return (text, level, degrees, side);
            }
        }

        // Rows 9 and 10 of "12345" end the walk before it reaches a field below the symbol.
        yield return ("123", MicroQREccLevel.ErrorDetectionOnly, 30f, FieldSide.Bottom);
        yield return ("HELLO WORLD", MicroQREccLevel.L, 60f, FieldSide.Bottom);
        yield return ("HELLO WORLD", MicroQREccLevel.L, 200f, FieldSide.Bottom);
    }

    /// <summary>
    /// Both estimated frames can mistake the field inside the quiet zone for an extension of the symbol.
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

    [Test]
    [Arguments(FieldSide.Left, 15f)]
    [Arguments(FieldSide.Bottom, 15f)]
    [Arguments(FieldSide.Bottom, 45f)]
    public async Task TurnedSymbol_WithAPatternInsideItsQuietZone_CanStillBeRead(FieldSide side, float degrees)
    {
        var (luminance, width, height) = BesideAField("12345", MicroQREccLevel.L, side, gap: 1, degrees);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo("12345");
    }

    /// <summary>
    /// A full quiet zone separates the field from the symbol on whichever side the field is placed.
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

    /// <summary>The field is two modules from the finder even after the perspective transform.</summary>
    [Test]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, MicroQRVersion.M4, FieldSide.Left, 2f, 18f, 0f, 0f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, MicroQRVersion.M3, FieldSide.Left, 3f, 15f, 0.16f, 90f)]
    [Arguments("123", MicroQREccLevel.ErrorDetectionOnly, MicroQRVersion.M1, FieldSide.Left, 3.25f, 7.5f, 0.10f, 45f)]
    [Arguments("12345", MicroQREccLevel.L, MicroQRVersion.M2, FieldSide.Top, 3f, 87.5f, 0.16f, 45f)]
    [Arguments("123", MicroQREccLevel.ErrorDetectionOnly, MicroQRVersion.M1, FieldSide.Left, 2.25f, 7.5f, 0.10f, 45f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, MicroQRVersion.M3, FieldSide.Left, 2.5f, 82.5f, 0.10f, 45f)]
    [Arguments("12345", MicroQREccLevel.L, MicroQRVersion.M2, FieldSide.Left, 2f, 137.5f, 0.16f, 90f)]
    [Arguments("12345", MicroQREccLevel.L, MicroQRVersion.M2, FieldSide.Left, 2f, 137.5f, 0.10f, 90f)]
    [Arguments("12345", MicroQREccLevel.L, MicroQRVersion.M2, FieldSide.Left, 2.25f, 57.5f, 0.10f, 0f)]
    public async Task TurnedSymbol_WithAFieldTwoModulesFromTheFinderSide_IsRead(string text, MicroQREccLevel level, MicroQRVersion version, FieldSide side, float pixelsPerModule, float degrees, float keystone, float tiltDegrees)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var (isDark, columns, rows, _, _) = FieldBesideSymbol.Compose((row, col) => data[row, col], data.Size, side, gap: 2);
        var (luminance, width, height) = SupersampledRenderer.Render(isDark, columns, rows, pixelsPerModule, degrees, keystone, tiltDegrees);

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
    /// One or two finder modules read the wrong way, and both frames take the field past the quiet zone for the symbol's extent.
    /// The finder still follows the pattern, so it is searched and the symbol is read.
    /// </summary>
    [Test]
    [Arguments("12345", MicroQREccLevel.ErrorDetectionOnly, FieldSide.Top, 3, 2.5f, 10f, 4, 2, 1, 4)]
    [Arguments("HELLO", MicroQREccLevel.L, FieldSide.Top, 2, 2f, 10f, 5, 2, -1, -1)]
    [Arguments("HELLO", MicroQREccLevel.L, FieldSide.Top, 2, 2.5f, 10f, 5, 2, -1, -1)]
    [Arguments("HELLO", MicroQREccLevel.L, FieldSide.Top, 2, 2.5f, 22.5f, 1, 2, -1, -1)]
    [Arguments("HELLO", MicroQREccLevel.L, FieldSide.Top, 2, 2.5f, 22.5f, 1, 2, 0, 5)]
    [Arguments("HELLO", MicroQREccLevel.L, FieldSide.Top, 2, 2.5f, 45f, 1, 2, 0, 5)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, FieldSide.Top, 2, 2f, 45f, 1, 2, -1, -1)]
    // Read only near the end of the attempt budget: neither reads when a size left out costs four attempts
    [Arguments("12345", MicroQREccLevel.ErrorDetectionOnly, FieldSide.Right, 2, 2.5f, 60f, 4, 6, -1, -1)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, FieldSide.Top, 2, 2.5f, 75f, 4, 1, 6, 5)]
    public async Task TurnedSymbol_WithADamagedFinderAndAFieldPastItsQuietZone_IsRead(string text, MicroQREccLevel level, FieldSide side, int gap, float pixelsPerModule, float degrees, int row1, int column1, int row2, int column2)
    {
        var (luminance, width, height) = DamagedBesideAField(text, level, side, gap, pixelsPerModule, degrees, row1, column1, row2, column2);

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
        var mixed = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(mixed.Length).IsEqualTo(1);
        await Assert.That(mixed[0].Text).IsEqualTo(text);
    }

    /// <summary>
    /// The search spends its attempts before it reaches a grid that reads. A size left out has to cost what its decode would, or the attempts it saves reach that grid and the symbol is read.
    /// A timing module is inverted too, so the grid computed from the timing patterns (<see cref="MicroQRComputedGridTest"/>) is not there to read the symbol before the search.
    /// </summary>
    [Test]
    [Arguments("HELLO", MicroQREccLevel.L, FieldSide.Top, 2, 2.5f, 10f, 5, 4, 0, 10)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, FieldSide.Right, 2, 2.5f, 350f, 6, 4, 0, 9)]
    public async Task TurnedSymbol_ReadOnlyPastTheAttemptBudget_IsNotRead(string text, MicroQREccLevel level, FieldSide side, int gap, float pixelsPerModule, float degrees, int row1, int column1, int row2, int column2)
    {
        var (luminance, width, height) = DamagedBesideAField(text, level, side, gap, pixelsPerModule, degrees, row1, column1, row2, column2);

        await Assert.That(MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out _, out _)).IsFalse();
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

    /// <summary>The symbol with one or two finder modules read the wrong way and a field on one <paramref name="side"/>, <paramref name="gap"/> light modules from its edge. A row of -1 damages nothing.</summary>
    private static (byte[] Luminance, int Width, int Height) DamagedBesideAField(string text, MicroQREccLevel level, FieldSide side, int gap, float pixelsPerModule, float degrees, int row1, int column1, int row2, int column2)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        bool Damaged(int row, int col) => data[row, col] != ((row == row1 && col == column1) || (row == row2 && col == column2));
        var (isDark, columns, rows, _, _) = FieldBesideSymbol.Compose(Damaged, data.Size, side, gap);
        // Half-module cells leave the renderer's four cells of margin two modules wide
        return SupersampledRenderer.Render((row, col) => isDark(row / 2, col / 2), 2 * columns, 2 * rows, pixelsPerModule / 2f, degrees, 0f);
    }

    /// <summary>The symbol with a field of alternating modules on one <paramref name="side"/>, <paramref name="gap"/> light modules from its edge, turned by <paramref name="degrees"/> (<see cref="FieldBesideSymbol"/>).</summary>
    private static (byte[] Luminance, int Width, int Height) BesideAField(string text, MicroQREccLevel level, FieldSide side, int gap, float degrees)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var (isDark, columns, rows, _, _) = FieldBesideSymbol.Compose((row, col) => data[row, col], data.Size, side, gap);
        return SupersampledRenderer.Render(isDark, columns, rows, PixelsPerModule, degrees, 0f);
    }
}
