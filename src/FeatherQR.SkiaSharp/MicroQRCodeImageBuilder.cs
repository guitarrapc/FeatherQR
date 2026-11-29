using SkiaSharp;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Turns text into a Micro QR image, as PNG, JPEG, WebP or SVG.
/// </summary>
/// <remarks>
/// The same shape as <see cref="QRCodeImageBuilder"/>, with Micro QR versions and levels and the 2-module quiet zone the specification asks for.
/// Icon overlays are not supported. Its one finder pattern can be styled with <see cref="SymbolImageBuilderBase{TSelf}.WithFinderPatternShape"/>.
/// For a plain image with no SkiaSharp, <see cref="SymbolImageWriter"/> in the core writes SVG, PNG, raw pixels and terminal text at a whole number of pixels a module.
/// </remarks>
/// <seealso cref="MicroQRCodeGenerator"/>
/// <seealso cref="SymbolRenderer"/>
/// <seealso cref="SymbolImageWriter"/>
/// <seealso cref="QRCodeImageBuilder"/>
public sealed class MicroQRCodeImageBuilder : SymbolImageBuilderBase<MicroQRCodeImageBuilder>
{
    private readonly string? _content;
    private readonly MicroQRCodeData? _data;
    private MicroQREccLevel _eccLevel = MicroQREccLevel.M;
    private MicroQRVersionRange _versionRange;
    private int? _maskPattern;
    private MicroQRSegmentation _segmentation = MicroQRSegmentation.Optimal;

    /// <summary>
    /// Starts a builder that will encode <paramref name="content"/> when you ask for an image.
    /// Error correction, version and every other option keep their defaults until you set them.
    /// </summary>
    /// <param name="content">The text to encode. Micro QR holds very little, so keep it short.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="content"/> is empty or only whitespace.</exception>
    public MicroQRCodeImageBuilder(string content) : base(defaultQuietZoneSize: 2)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        _content = content;
    }

    /// <summary>
    /// Starts a builder that draws a Micro QR code you have already generated.
    /// The Micro QR code is drawn exactly as given, so only the appearance options apply and the encoding options throw <see cref="InvalidOperationException"/>.
    /// The level and mask it was written with are <see cref="MicroQRCodeData.EccLevel"/> and <see cref="MicroQRCodeData.MaskPattern"/>.
    /// </summary>
    /// <param name="microQrCodeData">The Micro QR code to draw.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="microQrCodeData"/> is null.</exception>
    public MicroQRCodeImageBuilder(MicroQRCodeData microQrCodeData) : base(defaultQuietZoneSize: 2)
    {
        if (microQrCodeData is null)
            throw new ArgumentNullException(nameof(microQrCodeData));

        _data = microQrCodeData;
    }

    // static methods for quick generation

    /// <summary>
    /// Encodes the content and returns a PNG image.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">Error correction level. Default is M.</param>
    /// <param name="size">Image side length in pixels.</param>
    public static byte[] GetPngBytes(string content, MicroQREccLevel eccLevel = MicroQREccLevel.M, int size = 512)
    {
        return new MicroQRCodeImageBuilder(content)
            .WithSize(size, size)
            .WithErrorCorrection(eccLevel)
            .ToByteArray();
    }

    /// <summary>
    /// Encodes the content and returns an SVG document as a string.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">Error correction level. Default is M.</param>
    /// <param name="size">Viewport side length in SVG units.</param>
    public static string GetSvgString(string content, MicroQREccLevel eccLevel = MicroQREccLevel.M, int size = 512)
    {
        return new MicroQRCodeImageBuilder(content)
            .WithSize(size, size)
            .WithErrorCorrection(eccLevel)
            .ToSvgString();
    }

    // Micro QR-specific builder methods

    /// <summary>
    /// Sets how much damage the Micro QR code should survive.
    /// </summary>
    /// <remarks>
    /// What is available depends on the version: M1 takes <see cref="MicroQREccLevel.ErrorDetectionOnly"/> alone, M2 and M3 take L and M, and M4 adds Q.
    /// A combination that does not exist throws when the Micro QR code is generated.
    /// </remarks>
    /// <param name="eccLevel">The level to encode at.</param>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made Micro QR code.</exception>
    public MicroQRCodeImageBuilder WithErrorCorrection(MicroQREccLevel eccLevel)
    {
        if (_data is not null)
            throw new InvalidOperationException("WithErrorCorrection cannot be used when MicroQRCodeData is provided directly.");

        _eccLevel = eccLevel;
        return this;
    }

    /// <summary>
    /// Pins the version instead of letting the content choose it.
    /// </summary>
    /// <remarks>
    /// The pinned case of <see cref="WithVersion(MicroQRVersionRange)"/>.
    /// </remarks>
    /// <param name="version">The version, M1 to M4. Left alone, the smallest that holds the content wins.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the version is not M1-M4.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made Micro QR code.</exception>
    public MicroQRCodeImageBuilder WithVersion(MicroQRVersion version)
    {
        if (_data is not null)
            throw new InvalidOperationException("WithVersion cannot be used when MicroQRCodeData is provided directly.");
        if ((uint)((int)version - 1) > 3)
            throw new ArgumentOutOfRangeException(nameof(version), $"Invalid Micro QR version: {version}");

        _versionRange = MicroQRVersionRange.Exactly(version);
        return this;
    }

    /// <summary>
    /// Narrows the versions the generator may choose from, for a Micro QR code that has to reach or stay under a physical size.
    /// </summary>
    /// <param name="versionRange">The versions to choose from. The smallest that holds the content wins.</param>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made Micro QR code.</exception>
    public MicroQRCodeImageBuilder WithVersion(MicroQRVersionRange versionRange)
    {
        if (_data is not null)
            throw new InvalidOperationException("WithVersion cannot be used when MicroQRCodeData is provided directly.");

        _versionRange = versionRange;
        return this;
    }

    /// <summary>
    /// Pin one of the four Micro QR data mask patterns (0-3) instead of the automatic edge-score selection. See <see cref="MicroQRCodeGeneratorOptions.MaskPattern"/>.
    /// </summary>
    /// <param name="maskPattern">Mask pattern (0-3), or null for automatic selection.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maskPattern"/> is not 0-3 or null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made Micro QR code.</exception>
    public MicroQRCodeImageBuilder WithMaskPattern(int? maskPattern)
    {
        if (_data is not null)
            throw new InvalidOperationException("WithMaskPattern cannot be used when MicroQRCodeData is provided directly.");
        if (maskPattern is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(maskPattern), $"Mask pattern must be 0-3, or null for automatic selection, but was {maskPattern}");

        _maskPattern = maskPattern;
        return this;
    }

    /// <summary>
    /// Split the content into mixed-mode segments when that lowers the version (see <see cref="MicroQRSegmentation"/>).
    /// Defaults to <see cref="MicroQRSegmentation.Optimal"/>.
    /// Never selects a larger version, and produces the identical Micro QR code when a split would not shrink it.
    /// </summary>
    /// <param name="segmentation">Segmentation strategy.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="segmentation"/> is not a defined value.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made Micro QR code.</exception>
    public MicroQRCodeImageBuilder WithSegmentation(MicroQRSegmentation segmentation)
    {
        if (_data is not null)
            throw new InvalidOperationException("WithSegmentation cannot be used when MicroQRCodeData is provided directly.");
        if (segmentation is not (MicroQRSegmentation.Single or MicroQRSegmentation.Optimal))
            throw new ArgumentOutOfRangeException(nameof(segmentation), $"Invalid segmentation: {segmentation}");

        _segmentation = segmentation;
        return this;
    }

    // symbology hooks

    private protected override bool HasReadyMadeSymbol => _data is not null;

    private protected override object ResolveSymbol(out int matrixWidth, out int matrixHeight)
    {
        var data = _data ?? MicroQRCodeGenerator.Create(_content.AsSpan(), _eccLevel, new MicroQRCodeGeneratorOptions { Version = _versionRange, QuietZoneSize = _quietZoneSize, MaskPattern = _maskPattern, Segmentation = _segmentation });
        matrixWidth = matrixHeight = data.Size;
        return data;
    }

    private protected override void RenderSymbol(SKCanvas canvas, object symbol, SKRect contentRect)
    {
        SymbolRenderer.Render(canvas, contentRect, (MicroQRCodeData)symbol, _codeColor, _backgroundColor, _moduleShape, _moduleSizePercent, _gradientOptions, _finderPatternShape);
    }

    /// <summary>Only a custom finder shape needs antialiasing here, since Micro QR has no icon overlays.</summary>
    private protected override bool UseCrispEdgesCore() => _finderPatternShape?.RequiresAntialiasing != true;
}
