using SkiaSharp;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Turns text into a Standard QR image, as PNG, JPEG, WebP or SVG.
/// </summary>
/// <remarks>
/// The static methods cover the common cases in one line, such as <see cref="GetPngBytes(string, QREccLevel, int)"/>.
/// For anything else, construct the builder and chain the options, from sizing and colors down to <see cref="WithIcon(IconData?)"/> and <c>WithFinderPatternShape</c>.
/// For a plain image with no SkiaSharp, <see cref="SymbolImageWriter"/> in the core writes SVG, PNG, raw pixels and terminal text at a whole number of pixels a module.
/// </remarks>
/// <seealso cref="QRCodeGenerator"/>
/// <seealso cref="SymbolRenderer"/>
/// <seealso cref="SymbolImageWriter"/>
public sealed class QRCodeImageBuilder : SymbolImageBuilderBase<QRCodeImageBuilder>
{
    private readonly QRCodeData _qrCodeData;

    private IconData? _iconData;

    /// <summary>
    /// Encodes <paramref name="content"/> and starts a builder that draws it.
    /// </summary>
    /// <remarks>
    /// The arguments are the ones <see cref="QRCodeGenerator.Create(ReadOnlySpan{char}, QREccLevel, in QRCodeGeneratorOptions)"/> takes, and the builder is the one made from the QR code that call returns.
    /// The version, quiet zone, mask and every other encoding choice are in <paramref name="options"/>. The builder's own methods set only how the QR code is drawn.
    /// </remarks>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">How much damage the QR code should survive: L recovers 7% of it, M 15%, Q 25% and H 30%. Reach for H when an icon or a custom module shape covers part of the QR code.</param>
    /// <param name="options">The generator's options. The defaults when omitted.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="content"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="content"/> does not fit the level and options.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the level or an option is not a value the generator takes.</exception>
    public QRCodeImageBuilder(string content, QREccLevel eccLevel = QREccLevel.M, in QRCodeGeneratorOptions options = default)
    {
        if (content is null)
            throw new ArgumentNullException(nameof(content));

        _qrCodeData = QRCodeGenerator.Create(content.AsSpan(), eccLevel, options);
    }

    /// <summary>
    /// Starts a builder that draws a QR code you have already generated.
    /// The QR code is drawn exactly as given.
    /// The level and mask it was written with are <see cref="QRCodeData.EccLevel"/> and <see cref="QRCodeData.MaskPattern"/>.
    /// </summary>
    /// <param name="qrCodeData">The QR code to draw.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="qrCodeData"/> is null.</exception>
    public QRCodeImageBuilder(QRCodeData qrCodeData)
    {
        if (qrCodeData is null)
            throw new ArgumentNullException(nameof(qrCodeData));

        _qrCodeData = qrCodeData;
    }

    // static methods for quick generation

    /// <summary>
    /// Encodes the content and returns a PNG image.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">How much damage the QR code should survive.</param>
    /// <param name="size">Image side length in pixels.</param>
    public static byte[] GetPngBytes(string content, QREccLevel eccLevel = QREccLevel.M, int size = 512)
    {
        return new QRCodeImageBuilder(content, eccLevel)
            .WithSize(size, size)
            .ToByteArray();
    }

    /// <summary>
    /// Encodes the content and returns an SVG document as a string.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">How much damage the QR code should survive.</param>
    /// <param name="size">Viewport side length in SVG units.</param>
    public static string GetSvgString(string content, QREccLevel eccLevel = QREccLevel.M, int size = 512)
    {
        return new QRCodeImageBuilder(content, eccLevel)
            .WithSize(size, size)
            .ToSvgString();
    }

    /// <summary>
    /// Draws an icon over the center of the QR code.
    /// </summary>
    /// <remarks>
    /// The icon covers modules, so pair it with a high error correction level or <see cref="QRCodeGeneratorOptions.BoostEccLevel"/>, and scan what you ship.
    /// An icon that would cover more of the symbol than it can spare is refused when the image is rendered, not here, because how many modules it covers depends on the version the content selects.
    /// </remarks>
    /// <param name="iconData">The icon to draw. No icon when omitted.</param>
    /// <exception cref="InvalidOperationException">Thrown by the rendering methods, not by this one, when the icon occupies more modules than the symbol allows.</exception>
    public QRCodeImageBuilder WithIcon(IconData? iconData)
    {
        _iconData = iconData;
        return this;
    }

    // symbology hooks

    private protected override object ResolveSymbol(out int matrixWidth, out int matrixHeight)
    {
        var qrCodeData = _qrCodeData;
        matrixWidth = matrixHeight = qrCodeData.Size;
        return qrCodeData;
    }

    private protected override void RenderSymbol(SKCanvas canvas, object symbol, SKRect contentRect)
    {
        // The canvas padding is part of the output, so a caption can extend into it.
        SymbolRenderer.RenderStandardQr(canvas, contentRect, (QRCodeData)symbol, _codeColor, _backgroundColor, _iconData, _moduleShape, _moduleSizePercent, _gradientOptions, _finderPatternShape, clipIconToArea: false);
    }

    private protected override void ValidateRender(object symbol)
    {
        base.ValidateRender(symbol);
        if (_iconData is not null)
            SymbolRenderer.ValidateIcon((QRCodeData)symbol, _iconData);
    }

    private protected override SymbolImageBuilderBase<QRCodeImageBuilder> CopyForLaterRender(List<IDisposable> owned)
    {
        var copy = (QRCodeImageBuilder)base.CopyForLaterRender(owned);
        if (_iconData?.Icon?.CopyForLaterRender(owned) is { } icon)
            copy._iconData = _iconData with { Icon = icon };
        return copy;
    }

    /// <summary>
    /// Curved finder shapes require antialiasing. A square one does not, and neither do the built-in icon shapes, which only draw rectangles, bitmaps, and text.
    /// </summary>
    private protected override bool UseCrispEdgesCore()
    {
        return _finderPatternShape?.RequiresAntialiasing != true
            && (_iconData?.Icon is null or ImageIconShape or ImageTextIconShape);
    }
}
