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
    private readonly string? _content;
    private readonly QRCodeData? _qrCodeData;
    private QREccLevel _eccLevel = QREccLevel.M;
    private bool _boostEccLevel;
    private EciMode _eciMode = EciMode.Default;
    private QRVersionRange _versionRange;
    private int? _maskPattern;
    private QRSegmentation _segmentation = QRSegmentation.Optimal;

    private IconData? _iconData;

    /// <summary>
    /// Starts a builder that will encode <paramref name="content"/> when you ask for an image.
    /// Error correction, version and every other option keep their defaults until you set them.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="content"/> is empty or only whitespace.</exception>
    public QRCodeImageBuilder(string content) : base(defaultQuietZoneSize: 4)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        _content = content;
    }

    /// <summary>
    /// Starts a builder that draws a QR code you have already generated.
    /// The QR code is used exactly as given, so only the appearance options apply and the encoding options throw <see cref="InvalidOperationException"/>.
    /// The level and mask it was written with are <see cref="QRCodeData.EccLevel"/> and <see cref="QRCodeData.MaskPattern"/>.
    /// </summary>
    /// <param name="qrCodeData">The QR code to draw.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="qrCodeData"/> is null.</exception>
    public QRCodeImageBuilder(QRCodeData qrCodeData) : base(defaultQuietZoneSize: 4)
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
        return new QRCodeImageBuilder(content)
            .WithSize(size, size)
            .WithErrorCorrection(eccLevel)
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
        return new QRCodeImageBuilder(content)
            .WithSize(size, size)
            .WithErrorCorrection(eccLevel)
            .ToSvgString();
    }

    // Standard QR-specific builder methods

    /// <summary>
    /// Sets how much damage the QR code should survive: L recovers 7% of it, M 15%, Q 25% and H 30%.
    /// </summary>
    /// <param name="eccLevel">The level to encode at. Reach for H when an icon or a custom module shape covers part of the QR code.</param>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithErrorCorrection(QREccLevel eccLevel)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithErrorCorrection cannot be used when QRCodeData is provided directly.");

        _eccLevel = eccLevel;
        return this;
    }

    /// <summary>
    /// Raise the error correction level above the one configured with <see cref="WithErrorCorrection(QREccLevel)"/> when the chosen version's capacity allows it, without changing the version or the QR code size.
    /// Recommended together with <see cref="WithIcon(IconData?)"/>: the spare capacity absorbs the modules the icon covers.
    /// </summary>
    /// <param name="boostEccLevel">Whether to boost. See <see cref="QRCodeGeneratorOptions.BoostEccLevel"/>.</param>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithErrorCorrectionBoost(bool boostEccLevel = true)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithErrorCorrectionBoost cannot be used when QRCodeData is provided directly.");

        _boostEccLevel = boostEccLevel;
        return this;
    }

    /// <summary>
    /// Sets the character encoding to declare in the QR code.
    /// </summary>
    /// <param name="eciMode">The encoding to declare. The default picks it from the content.</param>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithEciMode(EciMode eciMode)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithEciMode cannot be used when QRCodeData is provided directly.");

        _eciMode = eciMode;
        return this;
    }

    /// <summary>
    /// Pins the version instead of letting the content choose it.
    /// </summary>
    /// <remarks>
    /// The pinned case of <see cref="WithVersion(QRVersionRange)"/>.
    /// </remarks>
    /// <param name="version">The version, 1 to 40, or -1 to keep it automatic.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the version is not 1-40 or -1.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithVersion(int version)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithVersion cannot be used when QRCodeData is provided directly.");
        if (version is not -1 and (< 1 or > 40))
            throw new ArgumentOutOfRangeException(nameof(version), "Version must be between 1 and 40, or -1 for automatic selection.");

        _versionRange = version == -1 ? QRVersionRange.Any : QRVersionRange.Exactly(version);
        return this;
    }

    /// <summary>
    /// Narrows the versions the generator may choose from, for a QR code that has to reach or stay under a physical size.
    /// </summary>
    /// <param name="versionRange">The versions to choose from. The smallest that holds the content wins.</param>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithVersion(QRVersionRange versionRange)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithVersion cannot be used when QRCodeData is provided directly.");

        _versionRange = versionRange;
        return this;
    }

    /// <summary>
    /// Pin one of the eight data mask patterns (0-7) instead of the automatic penalty-scored selection. See <see cref="QRCodeGeneratorOptions.MaskPattern"/>.
    /// </summary>
    /// <param name="maskPattern">Mask pattern (0-7), or null for automatic selection.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maskPattern"/> is not 0-7 or null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithMaskPattern(int? maskPattern)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithMaskPattern cannot be used when QRCodeData is provided directly.");
        if (maskPattern is < 0 or > 7)
            throw new ArgumentOutOfRangeException(nameof(maskPattern), $"Mask pattern must be 0-7, or null for automatic selection, but was {maskPattern}");

        _maskPattern = maskPattern;
        return this;
    }

    /// <summary>
    /// Split the content into mixed-mode segments when that lowers the version (see <see cref="QRSegmentation"/>).
    /// Defaults to <see cref="QRSegmentation.Optimal"/>.
    /// Never selects a larger version, and produces the identical QR code when a split would not shrink it.
    /// </summary>
    /// <param name="segmentation">Segmentation strategy.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="segmentation"/> is not a defined value.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made QR code.</exception>
    public QRCodeImageBuilder WithSegmentation(QRSegmentation segmentation)
    {
        if (_qrCodeData is not null)
            throw new InvalidOperationException("WithSegmentation cannot be used when QRCodeData is provided directly.");
        if (segmentation is not (QRSegmentation.Single or QRSegmentation.Optimal))
            throw new ArgumentOutOfRangeException(nameof(segmentation), $"Invalid segmentation: {segmentation}");

        _segmentation = segmentation;
        return this;
    }

    /// <summary>
    /// Draws an icon over the center of the QR code.
    /// </summary>
    /// <remarks>
    /// The icon covers modules, so pair it with a high error correction level or <see cref="WithErrorCorrectionBoost(bool)"/>, and scan what you ship.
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

    private protected override bool HasReadyMadeSymbol => _qrCodeData is not null;

    private protected override object ResolveSymbol(out int matrixWidth, out int matrixHeight)
    {
        var qrCodeData = _qrCodeData ?? QRCodeGenerator.Create(_content.AsSpan(), _eccLevel, new QRCodeGeneratorOptions
        {
            EciMode = _eciMode,
            Version = _versionRange,
            QuietZoneSize = _quietZoneSize,
            BoostEccLevel = _boostEccLevel,
            MaskPattern = _maskPattern,
            Segmentation = _segmentation,
        });
        matrixWidth = matrixHeight = qrCodeData.Size;
        return qrCodeData;
    }

    private protected override void RenderSymbol(SKCanvas canvas, object symbol, SKRect contentRect)
    {
        SymbolRenderer.Render(canvas, contentRect, (QRCodeData)symbol, _codeColor, _backgroundColor, _iconData, _moduleShape, _moduleSizePercent, _gradientOptions, _finderPatternShape);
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
