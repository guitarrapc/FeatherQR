using SkiaSharp;
using FeatherQR.SkiaSharp.Internals;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Turns text into a rectangular rMQR image, as PNG, JPEG, WebP or SVG.
/// </summary>
/// <remarks>
/// The same shape as <see cref="QRCodeImageBuilder"/>, with rMQR versions, levels and fit strategies and the 2-module quiet zone the specification asks for.
/// Sizing has three modes: <see cref="SymbolImageBuilderBase{TSelf}.WithModulePixelSize"/> gives the matrix at an exact scale, <see cref="SymbolImageBuilderBase{TSelf}.WithSize"/> fits it into an exact canvas without stretching, and <see cref="WithWidth"/> takes a width and lets the height follow the code aspect ratio.
/// Icon overlays are not supported. Its one finder pattern can be styled with <see cref="SymbolImageBuilderBase{TSelf}.WithFinderPatternShape"/>.
/// For a plain image with no SkiaSharp, <see cref="SymbolImageWriter"/> in the core writes SVG, PNG, raw pixels and terminal text at a whole number of pixels a module.
/// </remarks>
/// <seealso cref="RmQRCodeGenerator"/>
/// <seealso cref="SymbolRenderer"/>
/// <seealso cref="SymbolImageWriter"/>
public sealed class RmQRCodeImageBuilder : SymbolImageBuilderBase<RmQRCodeImageBuilder>
{
    private const int DefaultWidth = 512;

    private readonly string? _content;
    private readonly RmQRCodeData? _data;
    private readonly RmQREccLevel _eccLevel;
    private readonly RmQRCodeGeneratorOptions _options;
    private int? _widthOnly;

    /// <summary>
    /// Starts a builder that will encode <paramref name="content"/> when you ask for an image.
    /// </summary>
    /// <remarks>
    /// The arguments are the ones <see cref="RmQRCodeGenerator.Create(ReadOnlySpan{char}, RmQREccLevel, in RmQRCodeGeneratorOptions)"/> takes, and the image is the one a builder draws from the rMQR code that call returns.
    /// The version, height, fit strategy, quiet zone and every other encoding choice are in <paramref name="options"/>. The builder's own methods set only how the rMQR code is drawn.
    /// </remarks>
    /// <param name="content">The text to encode.</param>
    /// <param name="eccLevel">How much damage the rMQR code should survive, M or H.</param>
    /// <param name="options">The generator's options. The defaults when omitted.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="content"/> is empty or only whitespace. Content that does not fit the options throws when the image is asked for.</exception>
    public RmQRCodeImageBuilder(string content, RmQREccLevel eccLevel = RmQREccLevel.M, in RmQRCodeGeneratorOptions options = default)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        _content = content;
        _eccLevel = eccLevel;
        _options = options;
    }

    /// <summary>
    /// Starts a builder that draws an rMQR code you have already generated.
    /// The rMQR code is drawn exactly as given.
    /// The level it was written at is <see cref="RmQRCodeData.EccLevel"/>.
    /// </summary>
    /// <param name="rmQrCodeData">The rMQR code to draw.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rmQrCodeData"/> is null.</exception>
    public RmQRCodeImageBuilder(RmQRCodeData rmQrCodeData)
    {
        if (rmQrCodeData is null)
            throw new ArgumentNullException(nameof(rmQrCodeData));

        _data = rmQrCodeData;
    }

    // static methods for quick generation

    /// <summary>
    /// Encodes the content and returns a PNG image.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">Error correction level. Default is M.</param>
    /// <param name="size">Image width in pixels (height follows the rMQR code aspect ratio). Default is 512.</param>
    public static byte[] GetPngBytes(string content, RmQREccLevel eccLevel = RmQREccLevel.M, int size = DefaultWidth)
    {
        return new RmQRCodeImageBuilder(content, eccLevel)
            .WithWidth(size)
            .ToByteArray();
    }

    /// <summary>
    /// Encodes the content and returns an SVG document as a string.
    /// </summary>
    /// <param name="content">The text or URL to encode.</param>
    /// <param name="eccLevel">Error correction level. Default is M.</param>
    /// <param name="size">Image width in pixels (height follows the rMQR code aspect ratio). Default is 512.</param>
    public static string GetSvgString(string content, RmQREccLevel eccLevel = RmQREccLevel.M, int size = DefaultWidth)
    {
        return new RmQRCodeImageBuilder(content, eccLevel)
            .WithWidth(size)
            .ToSvgString();
    }

    // rMQR-specific builder methods

    /// <summary>
    /// Configure the image width in pixels. The height follows the rMQR code aspect ratio, rounded up to whole pixels, and the symbol is laid out in that canvas as <see cref="SymbolImageBuilderBase{TSelf}.WithSize"/> lays it out, the same image <see cref="SymbolImageWriter"/> writes for that width alone.
    /// This is the static helpers' sizing rule and the default (512) when no size is configured.
    /// <see cref="SymbolImageBuilderBase{TSelf}.WithSize"/> (letterbox into an exact canvas) or <see cref="SymbolImageBuilderBase{TSelf}.WithModulePixelSize"/> (exact matrix) take precedence when also called.
    /// </summary>
    /// <param name="width">Image width in pixels (must be positive).</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is out of range.</exception>
    public RmQRCodeImageBuilder WithWidth(int width)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive.");

        _widthOnly = width;
        return this;
    }

    // symbology hooks

    private protected override object ResolveSymbol(out int matrixWidth, out int matrixHeight)
    {
        var data = _data ?? RmQRCodeGenerator.Create(_content.AsSpan(), _eccLevel, _options);
        matrixWidth = data.Width;
        matrixHeight = data.Height;
        return data;
    }

    private protected override void RenderSymbol(SKCanvas canvas, object symbol, SKRect contentRect)
    {
        SymbolRenderer.Render(canvas, contentRect, (RmQRCodeData)symbol, _codeColor, _backgroundColor, _moduleShape, _moduleSizePercent, _gradientOptions, _finderPatternShape);
    }

    /// <summary>Only a custom finder shape needs antialiasing here, since rMQR has no icon overlays.</summary>
    private protected override bool UseCrispEdgesCore() => _finderPatternShape?.RequiresAntialiasing != true;

    /// <summary>Default canvas: the configured (or 512) width, height from the rMQR code aspect ratio.</summary>
    /// <remarks>The height rounds up as the core's does, so the width binds the fit and the canvas is the one the core writes for that width alone.</remarks>
    private protected override Vector2Slim GetDefaultCanvasSize(int matrixWidth, int matrixHeight)
    {
        var width = _widthOnly ?? DefaultWidth;
        var height = (int)(((long)width * matrixHeight + matrixWidth - 1) / matrixWidth);
        return new Vector2Slim(width, height);
    }
}
