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
    private readonly MicroQREccLevel _eccLevel;
    private readonly MicroQRCodeGeneratorOptions _options;

    /// <summary>
    /// Starts a builder that will encode <paramref name="content"/> when you ask for an image.
    /// </summary>
    /// <remarks>
    /// The arguments are the ones <see cref="MicroQRCodeGenerator.Create(ReadOnlySpan{char}, MicroQREccLevel, in MicroQRCodeGeneratorOptions)"/> takes, and the image is the one a builder draws from the Micro QR code that call returns.
    /// The version, quiet zone, mask and every other encoding choice are in <paramref name="options"/>. The builder's own methods set only how the Micro QR code is drawn.
    /// </remarks>
    /// <param name="content">The text to encode. Micro QR holds very little, so keep it short.</param>
    /// <param name="eccLevel">How much damage the Micro QR code should survive. What is available depends on the version: M1 takes <see cref="MicroQREccLevel.ErrorDetectionOnly"/> alone, M2 and M3 take L and M, and M4 adds Q.</param>
    /// <param name="options">The generator's options. The defaults when omitted.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="content"/> is empty or only whitespace. Content that does not fit the options throws when the image is asked for.</exception>
    public MicroQRCodeImageBuilder(string content, MicroQREccLevel eccLevel = MicroQREccLevel.M, in MicroQRCodeGeneratorOptions options = default)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        _content = content;
        _eccLevel = eccLevel;
        _options = options;
    }

    /// <summary>
    /// Starts a builder that draws a Micro QR code you have already generated.
    /// The Micro QR code is drawn exactly as given.
    /// The level and mask it was written with are <see cref="MicroQRCodeData.EccLevel"/> and <see cref="MicroQRCodeData.MaskPattern"/>.
    /// </summary>
    /// <param name="microQrCodeData">The Micro QR code to draw.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="microQrCodeData"/> is null.</exception>
    public MicroQRCodeImageBuilder(MicroQRCodeData microQrCodeData)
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
        return new MicroQRCodeImageBuilder(content, eccLevel)
            .WithSize(size, size)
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
        return new MicroQRCodeImageBuilder(content, eccLevel)
            .WithSize(size, size)
            .ToSvgString();
    }

    // Micro QR-specific builder methods

    // symbology hooks

    private protected override object ResolveSymbol(out int matrixWidth, out int matrixHeight)
    {
        var data = _data ?? MicroQRCodeGenerator.Create(_content.AsSpan(), _eccLevel, _options);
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
