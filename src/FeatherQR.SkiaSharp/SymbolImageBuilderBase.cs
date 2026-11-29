using SkiaSharp;
using FeatherQR.SkiaSharp.Internals;
using System.Buffers;
using System.Text;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Shared implementation for the symbology-specific QR image builders (<see cref="QRCodeImageBuilder"/>, <see cref="MicroQRCodeImageBuilder"/>, <see cref="RmQRCodeImageBuilder"/>): the fluent options every symbology supports, canvas layout, and the complete raster/SVG output surface.
/// Symbology-specific concerns, such as error correction and version types and icon overlays, live on the derived builders.
/// </summary>
/// <remarks>
/// <para>
/// The self-referential type parameter keeps fluent chains typed to the concrete builder, so shared and symbology-specific options mix freely without casts: <c>new MicroQRCodeImageBuilder("...").WithSize(256, 256).WithVersion(MicroQRVersion.M4)</c>.
/// </para>
/// <para>
/// Deriving from this class outside the library is not supported: the abstract hooks that connect a symbology's data model to the shared output pipeline are <c>private protected</c>.
/// </para>
/// </remarks>
/// <typeparam name="TSelf">The concrete builder type (self-referential).</typeparam>
public abstract class SymbolImageBuilderBase<TSelf> where TSelf : SymbolImageBuilderBase<TSelf>
{
    private Vector2Slim? _explicitSize;
    private SKEncodedImageFormat _format = SKEncodedImageFormat.Png;
    private int _quality = 100;
    private int? _modulePixelSize;
    private bool _fillCanvas;

    private protected int _quietZoneSize;
    private protected SKColor _codeColor = SKColors.Black;
    private protected SKColor _backgroundColor = SKColors.White;
    // Nullable because "no clear color" is a state of its own, not a color: the padding follows the background.
    private protected SKColor? _clearColor;
    private protected ModuleShape _moduleShape = RectangleModuleShape.Default;
    private protected float _moduleSizePercent = 1.0f;
    private protected FinderPatternShape? _finderPatternShape;
    private protected GradientOptions? _gradientOptions;

    private protected SymbolImageBuilderBase(int defaultQuietZoneSize)
    {
        _quietZoneSize = defaultQuietZoneSize;
    }

    // ─── Symbology hooks ───

    /// <summary>
    /// Resolves the symbol to render (encoding the configured content when the builder was not given pre-built data) and reports its matrix side length including the quiet zone (width and height, which are equal for square symbologies).
    /// Called exactly once per output operation.
    /// </summary>
    private protected abstract object ResolveSymbol(out int matrixWidth, out int matrixHeight);

    /// <summary>
    /// Canvas size used when neither <see cref="WithSize"/> nor <see cref="WithModulePixelSize"/> was called (512 × 512 for square symbologies).
    /// </summary>
    private protected virtual Vector2Slim GetDefaultCanvasSize(int matrixWidth, int matrixHeight) => new(512, 512);

    /// <summary>
    /// Whether the builder was given a ready-made symbol, so that nothing is left to encode.
    /// </summary>
    private protected abstract bool HasReadyMadeSymbol { get; }

    /// <summary>Draws the resolved symbol into the content rectangle.</summary>
    private protected abstract void RenderSymbol(SKCanvas canvas, object symbol, SKRect contentRect);

    /// <summary>
    /// Refuses what <see cref="RenderSymbol"/> would refuse, before an output is created.
    /// An SVG canvas writes the document's start as it is created, so a refusal while drawing would leave part of it in the caller's stream or buffer writer.
    /// </summary>
    private protected virtual void ValidateRender(object symbol) => SymbolRenderer.ValidateGradient(_gradientOptions);

    /// <summary>
    /// Symbology-specific part of the crispEdges decision (e.g.
    /// Standard QR must keep antialiasing for custom finder shapes and drawn icon overlays).
    /// </summary>
    private protected abstract bool UseCrispEdgesCore();

    // ─── Fluent options shared by every symbology ───

    /// <summary>
    /// Sets the output image size in pixels.
    /// </summary>
    /// <remarks>
    /// The image is exactly this size. On its own, every module takes the largest whole number of pixels both sides allow, whatever the canvas aspect ratio: modules stay square, because a symbol whose modules are not square stops being findable well before it stops being drawn.
    /// The module size follows from the canvas and the version, so the symbol can come out smaller than the canvas, to just over half its side where the fit is just under two pixels a module.
    /// This is the image <see cref="SymbolImageWriter"/> writes with the same width and height.
    /// <see cref="WithFillCanvas(bool)"/> fills the canvas at a fractional module scale instead.
    /// Combined with <see cref="WithModulePixelSize(int)"/> this is the canvas alone and the modules decide the content size.
    /// Either way the content is centered and the leftover canvas is padded, in the clear color when one is set and the background color otherwise.
    /// A canvas that cannot give every module a pixel, or that is smaller than a pinned module size needs, is an error when the image is rendered.
    /// </remarks>
    /// <param name="width">Width in pixels.</param>
    /// <param name="height">Height in pixels.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when either side is not positive.</exception>
    public TSelf WithSize(int width, int height)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive");
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive");

        _explicitSize = new Vector2Slim(width, height);
        return (TSelf)this;
    }

    /// <summary>
    /// Gives every module an exact pixel size, so the symbol comes out crisp at any version.
    /// </summary>
    /// <remarks>
    /// On its own the image is exactly as large as the symbol needs.
    /// Combined with <see cref="WithSize(int, int)"/> the content is centered on that canvas and the rest padded, in the clear color when one is set and the background color otherwise.
    /// </remarks>
    /// <param name="modulePixelSize">Pixels per module.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the size is not positive.</exception>
    public TSelf WithModulePixelSize(int modulePixelSize)
    {
        if (modulePixelSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(modulePixelSize), "Module pixel size must be positive");

        _modulePixelSize = modulePixelSize;
        return (TSelf)this;
    }

    /// <summary>
    /// Fills the canvas at a fractional module scale instead of giving every module one whole number of pixels.
    /// </summary>
    /// <remarks>
    /// It applies to the canvas <see cref="WithSize(int, int)"/> gives, or the default one, and changes nothing beside <see cref="WithModulePixelSize(int)"/>.
    /// Filling, the symbol takes one scale, the smaller the two sides allow, and is centered on whole pixels, so it is as large as the canvas allows whatever its version.
    /// Plain square modules still land on whole pixels, and adjacent ones differ by at most one. This is the image <see cref="SymbolImageWriter"/> writes with <c>FillCanvas</c> set.
    /// </remarks>
    /// <param name="fillCanvas"><see langword="true"/> to fill the canvas, <see langword="false"/> for the default, equal whole-pixel modules.</param>
    public TSelf WithFillCanvas(bool fillCanvas = true)
    {
        _fillCanvas = fillCanvas;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the encoded image format and quality.
    /// PNG at 100 by default.
    /// </summary>
    /// <param name="format">The format to encode as. Skia encodes PNG, JPEG and WebP, and saving the image in another format throws <see cref="NotSupportedException"/>.</param>
    /// <param name="quality">Quality from 0 to 100, for formats that are lossy.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the quality is outside 0 to 100.</exception>
    public TSelf WithFormat(SKEncodedImageFormat format, int quality = 100)
    {
        if (quality is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(quality), "Quality must be between 0 and 100");

        _format = format;
        _quality = quality;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the width of the light border around the symbol.
    /// </summary>
    /// <remarks>
    /// Defaults to what the specification asks for: 4 modules for Standard QR, 2 for Micro QR and rMQR.
    /// A ready-made symbol carries its own quiet zone, chosen when it was generated.
    /// </remarks>
    /// <param name="size">Width in modules, 0 to 10.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the width is outside 0 to 10.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the builder was given a ready-made symbol.</exception>
    public TSelf WithQuietZone(int size)
    {
        if (size is < 0 or > 10)
            throw new ArgumentOutOfRangeException(nameof(size), "Quiet zone size must be between 0 and 10");
        if (HasReadyMadeSymbol)
            throw new InvalidOperationException("WithQuietZone cannot be used when the symbol is provided directly. Set the quiet zone when generating it.");
        _quietZoneSize = size;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the two colors a symbol always has, the modules and what is behind them.
    /// </summary>
    /// <remarks>
    /// Both are required, so this call sets exactly the two colors it names and leaves the clear color alone.
    /// To change one color on its own use <see cref="WithCodeColor(SKColor)"/> or <see cref="WithBackgroundColor(SKColor)"/>.
    /// The code color's interaction with <see cref="WithGradient(GradientOptions?)"/> is described there.
    /// </remarks>
    /// <param name="codeColor">The dark modules.</param>
    /// <param name="backgroundColor">Behind the symbol, quiet zone included.</param>
    public TSelf WithColors(SKColor codeColor, SKColor backgroundColor)
    {
        _codeColor = codeColor;
        _backgroundColor = backgroundColor;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the color of the dark modules, black by default.
    /// </summary>
    /// <remarks>
    /// A gradient set with <see cref="WithGradient(GradientOptions?)"/> takes precedence over this color whatever
    /// the order of the two calls, so this is not the way to replace a gradient with a solid color. Pass
    /// <see langword="null"/> to <see cref="WithGradient(GradientOptions?)"/> for that, or a gradient whose
    /// direction is <see cref="GradientDirection.None"/>, which paints this color.
    /// </remarks>
    /// <param name="codeColor">The color to draw the dark modules in.</param>
    public TSelf WithCodeColor(SKColor codeColor)
    {
        _codeColor = codeColor;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the color behind the symbol, quiet zone included. White by default.
    /// </summary>
    /// <param name="backgroundColor">The color to fill behind the symbol.</param>
    public TSelf WithBackgroundColor(SKColor backgroundColor)
    {
        _backgroundColor = backgroundColor;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the padding around the symbol when the canvas is larger than the content, which is also the color the canvas is cleared with before the symbol is drawn.
    /// </summary>
    /// <remarks>
    /// Without a clear color the padding follows the background, so the image does not come out part symbol and part transparent.
    /// Pass <see cref="SKColors.Transparent"/> for transparent surroundings.
    /// </remarks>
    /// <param name="clearColor">The color to clear the canvas with, or <see langword="null"/> for no clear color of its own, which leaves the padding following the background.</param>
    public TSelf WithClearColor(SKColor? clearColor)
    {
        _clearColor = clearColor;
        return (TSelf)this;
    }

    /// <summary>
    /// Draws the modules as a shape other than plain squares.
    /// </summary>
    /// <remarks>
    /// Styles the data modules only; finder patterns keep their shape so module gaps do not disrupt detection. Use <c>WithFinderPatternShape</c> to style the finder patterns.
    /// Shapes and gaps can affect readability; test the rendered symbol with the intended readers.
    /// </remarks>
    /// <param name="moduleShape">The shape to draw. <see cref="RectangleModuleShape.Default"/> for the plain squares a builder starts with.</param>
    /// <param name="sizePercent">Scale of each data module relative to its cell, 0.5 to 1.0. The default is 1.0.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="moduleShape"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the size is outside 0.5 to 1.0.</exception>
    public TSelf WithModuleShape(ModuleShape moduleShape, float sizePercent = 1.0f)
    {
        if (moduleShape is null)
            throw new ArgumentNullException(nameof(moduleShape));
        // Negated range, so NaN, which is neither below 0.5 nor above 1.0, is refused here rather than
        // accepted and thrown back by the renderer under a parameter name the caller never wrote.
        if (sizePercent is not (>= 0.5f and <= 1.0f))
            throw new ArgumentOutOfRangeException(nameof(sizePercent), "Module size percent must be between 0.5 and 1.0.");

        _moduleShape = moduleShape;
        _moduleSizePercent = sizePercent;
        return (TSelf)this;
    }

    /// <summary>
    /// Draws the modules in one of the core's styles, with the values <see cref="SymbolImageOptions"/> takes for them.
    /// </summary>
    /// <remarks>
    /// The same as <see cref="WithModuleShape"/> with the matching shape, <see cref="RectangleModuleShape"/>, <see cref="CircleModuleShape"/> or
    /// <see cref="RoundedRectangleModuleShape"/>, at the scale and radius given here in whole percents. Both calls set one choice, and the later one is drawn.
    /// </remarks>
    /// <param name="style">The shape of each data module.</param>
    /// <param name="scalePercent">The side of each module's shape as a percentage of its cell, 50 to 100. The default is 100.</param>
    /// <param name="cornerRadiusPercent">The corner radius of a rounded square as a percentage of its side, 0 to 100. The default is 30. The other styles have no corners to round.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="style"/> is not a defined value, <paramref name="scalePercent"/> is outside 50 to 100, or <paramref name="cornerRadiusPercent"/> is outside 0 to 100.</exception>
    public TSelf WithModuleStyle(ModuleStyle style, int scalePercent = 100, int cornerRadiusPercent = 30)
    {
        if (scalePercent is < 50 or > 100)
            throw new ArgumentOutOfRangeException(nameof(scalePercent), scalePercent, "Module scale must be 50 to 100 percent.");
        if (cornerRadiusPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(cornerRadiusPercent), cornerRadiusPercent, "Corner radius must be 0 to 100 percent.");

        _moduleShape = style switch
        {
            ModuleStyle.Square => RectangleModuleShape.Default,
            ModuleStyle.Circle => CircleModuleShape.Default,
            ModuleStyle.RoundedSquare => new RoundedRectangleModuleShape(cornerRadiusPercent / 100f),
            _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown module style."),
        };
        _moduleSizePercent = scalePercent / 100f;
        return (TSelf)this;
    }

    /// <summary>
    /// Draws the finder patterns as a shape of their own.
    /// </summary>
    /// <remarks>
    /// The default is a square finder pattern, independent of the data module shape. Custom finder shapes can affect readability; test them with the intended readers.
    /// A shape draws the dark modules only and leaves the light ring undrawn, so the background shows through it at any alpha, in raster and SVG output alike.
    /// </remarks>
    /// <param name="finderPatternShape">The shape to draw. <see cref="RectangleFinderPatternShape.Default"/> for the plain squares a builder starts with. It renders pixel for pixel as not calling this at all, on any background, though the two take different paths, so an SVG names the finder patterns as five rectangles each instead of merging them into the module runs.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="finderPatternShape"/> is <see langword="null"/>.</exception>
    public TSelf WithFinderPatternShape(FinderPatternShape finderPatternShape)
    {
        if (finderPatternShape is null)
            throw new ArgumentNullException(nameof(finderPatternShape));

        _finderPatternShape = finderPatternShape;
        return (TSelf)this;
    }

    /// <summary>
    /// Draws the finder patterns in one of the core's styles, with the values <see cref="SymbolImageOptions"/> takes for them.
    /// </summary>
    /// <remarks>
    /// The same as <see cref="WithFinderPatternShape"/> with the matching shape, <see cref="RectangleFinderPatternShape"/>, <see cref="CircleFinderPatternShape"/>,
    /// <see cref="RoundedRectangleFinderPatternShape"/> or <see cref="RoundedRectangleCircleFinderPatternShape"/>, at the radius given here in whole percents.
    /// The radius defaults to the core's 30 percent, where the <see cref="RoundedRectangleFinderPatternShape"/> class defaults to 20.
    /// Both calls set one choice, and the later one is drawn.
    /// </remarks>
    /// <param name="style">The shape of the finder patterns.</param>
    /// <param name="cornerRadiusPercent">The corner radius of the rounded styles as a percentage of the pattern's side, 0 to 100. The default is 30. The other styles have no corners to round.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="style"/> is not a defined value, or <paramref name="cornerRadiusPercent"/> is outside 0 to 100.</exception>
    public TSelf WithFinderPatternStyle(FinderPatternStyle style, int cornerRadiusPercent = 30)
    {
        if (cornerRadiusPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(cornerRadiusPercent), cornerRadiusPercent, "Corner radius must be 0 to 100 percent.");

        _finderPatternShape = style switch
        {
            FinderPatternStyle.Square => RectangleFinderPatternShape.Default,
            FinderPatternStyle.Circle => CircleFinderPatternShape.Default,
            FinderPatternStyle.RoundedSquare => new RoundedRectangleFinderPatternShape(cornerRadiusPercent / 100f),
            FinderPatternStyle.RoundedSquareCircle => new RoundedRectangleCircleFinderPatternShape(cornerRadiusPercent / 100f),
            _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Unknown finder pattern style."),
        };
        return (TSelf)this;
    }

    /// <summary>
    /// Paints the modules with a gradient instead of one solid color.
    /// </summary>
    /// <remarks>
    /// A gradient takes precedence over the code color whatever the order of the calls, so a later
    /// <see cref="WithCodeColor(SKColor)"/> does not turn it back into a solid color. This setter's own
    /// <see langword="null"/> does, as does a gradient whose direction is <see cref="GradientDirection.None"/>.
    /// </remarks>
    /// <param name="gradientOptions">The gradient to paint, or <see langword="null"/> for no gradient, which paints the modules in the code color.</param>
    public TSelf WithGradient(GradientOptions? gradientOptions)
    {
        _gradientOptions = gradientOptions;
        return (TSelf)this;
    }

    // ─── Output surface ───

    /// <summary>
    /// Renders the symbol and writes the encoded image to a stream.
    /// </summary>
    /// <param name="output">Where to write. Left open afterwards.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="output"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="output"/> is not writable.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare, or the image is too large for Skia to allocate.</exception>
    /// <exception cref="NotSupportedException">Thrown when Skia has no encoder for the format given to <see cref="WithFormat(SKEncodedImageFormat, int)"/>, or cannot encode an image this large in it.</exception>
    public void SaveTo(Stream output)
    {
        if (output is null)
            throw new ArgumentNullException(nameof(output));
        if (!output.CanWrite)
            throw new ArgumentException("Output stream must be writable", nameof(output));

        using var image = GenerateImage();
        using var data = Encode(image);

        // write to stream
        data.SaveTo(output);
    }

    /// <summary>
    /// Renders the symbol and writes the encoded image to a buffer writer, skipping the intermediate buffering the stream overload does.
    /// </summary>
    /// <param name="writer">Where to write.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="writer"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare, or the image is too large for Skia to allocate.</exception>
    /// <exception cref="NotSupportedException">Thrown when Skia has no encoder for the format given to <see cref="WithFormat(SKEncodedImageFormat, int)"/>, or cannot encode an image this large in it.</exception>
    public void SaveTo(IBufferWriter<byte> writer)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        using var image = GenerateImage();
        using var data = Encode(image);

        // Write in writer-provided segments. A single GetSpan for the whole payload
        // would force segmented writers (e.g. PipeWriter) into one contiguous buffer.
        writer.Write(data.AsSpan());
    }

    /// <summary>
    /// Renders the symbol and writes the encoded image to a stream asynchronously.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The image is rendered and encoded whole, then written through the stream's asynchronous writes alone, so a stream that refuses synchronous writes, such as a server's response body, takes it.
    /// Nothing reaches the stream when the render fails. The stream is not flushed, as <see cref="SaveTo(Stream)"/> does not flush it.
    /// </para>
    /// <para>
    /// Called on a thread with a synchronization context, such as a UI thread, or under a task scheduler of the caller's own, the call renders on the thread pool, so the caller can await it where it is.
    /// There it renders a copy of the builder that draws copies of the icon's images and fonts, so the builder and its icon may be changed or disposed once the call returns.
    /// A shape class of your own, derived from <see cref="ModuleShape"/>, <see cref="FinderPatternShape"/> or <see cref="IconShape"/>, is drawn as it is there, so keep it usable until the task completes.
    /// </para>
    /// </remarks>
    /// <param name="output">Where to write. Left open afterwards.</param>
    /// <param name="cancellationToken">Stops the call before the render and during the write. A write stopped part way leaves part of the image in the stream.</param>
    /// <returns>A task that completes once the image is written.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="output"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="output"/> is not writable.</exception>
    /// <exception cref="InvalidOperationException">Faults the task when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare, or the image is too large for Skia to allocate.</exception>
    /// <exception cref="NotSupportedException">Faults the task when Skia has no encoder for the format given to <see cref="WithFormat(SKEncodedImageFormat, int)"/>, or cannot encode an image this large in it.</exception>
    /// <exception cref="OperationCanceledException">Cancels the task when <paramref name="cancellationToken"/> is canceled.</exception>
    public Task SaveToAsync(Stream output, CancellationToken cancellationToken = default)
    {
        if (output is null)
            throw new ArgumentNullException(nameof(output));
        if (!output.CanWrite)
            throw new ArgumentException("Output stream must be writable", nameof(output));

        return SaveToCoreAsync(output, cancellationToken);
    }

    /// <summary>
    /// Renders the symbol as an SVG document and writes it to a stream.
    /// </summary>
    /// <remarks>
    /// The symbol is drawn as vector shapes, so it scales without losing quality, and the colors, shapes, gradients and icons all apply, on a background of any alpha.
    /// The root element carries a <c>viewBox</c>, so the document resizes when embedded at another size.
    /// Plain square modules get <c>shape-rendering="crispEdges"</c> to avoid antialiasing seams. Custom shapes keep antialiasing for smooth curves.
    /// <see cref="WithFormat(SKEncodedImageFormat, int)"/> does not apply, since SVG is not a raster format. The size options set the viewport instead.
    /// </remarks>
    /// <param name="output">Where to write. Left open afterwards.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="output"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="output"/> is not writable.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare.</exception>
    public void SaveToSvg(Stream output)
    {
        if (output is null)
            throw new ArgumentNullException(nameof(output));
        if (!output.CanWrite)
            throw new ArgumentException("Output stream must be writable", nameof(output));

        RenderSvg(output);
    }

    /// <summary>
    /// Renders the symbol as an SVG document and writes it to a buffer writer.
    /// </summary>
    /// <remarks>
    /// Renders exactly as <see cref="SaveToSvg(Stream)"/>.
    /// The document is written in the writer's own segments, so a segmented writer such as a pipe never has to hold it contiguously.
    /// </remarks>
    /// <param name="writer">Where to write.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="writer"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare.</exception>
    public void SaveToSvg(IBufferWriter<byte> writer)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        using var stream = new BufferWriterStream(writer);
        RenderSvg(stream);
    }

    /// <summary>
    /// Renders the symbol as an SVG document and writes it to a stream asynchronously.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Renders exactly as <see cref="SaveToSvg(Stream)"/>.
    /// The document is rendered whole into a pooled buffer, then written through the stream's asynchronous writes alone, so a stream that refuses synchronous writes, such as a server's response body, takes it.
    /// Nothing reaches the stream when the render fails. The synchronous form refuses the settings before it writes, but a shape of your own that throws while drawing leaves part of the document there. The stream is not flushed.
    /// </para>
    /// <para>
    /// Called on a thread with a synchronization context, such as a UI thread, or under a task scheduler of the caller's own, the call renders on the thread pool, so the caller can await it where it is.
    /// There it renders a copy of the builder that draws copies of the icon's images and fonts, so the builder and its icon may be changed or disposed once the call returns.
    /// A shape class of your own, derived from <see cref="ModuleShape"/>, <see cref="FinderPatternShape"/> or <see cref="IconShape"/>, is drawn as it is there, so keep it usable until the task completes.
    /// </para>
    /// </remarks>
    /// <param name="output">Where to write. Left open afterwards.</param>
    /// <param name="cancellationToken">Stops the call before the render and during the write. A write stopped part way leaves part of the document in the stream.</param>
    /// <returns>A task that completes once the document is written.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="output"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="output"/> is not writable.</exception>
    /// <exception cref="InvalidOperationException">Faults the task when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare.</exception>
    /// <exception cref="OperationCanceledException">Cancels the task when <paramref name="cancellationToken"/> is canceled.</exception>
    public Task SaveToSvgAsync(Stream output, CancellationToken cancellationToken = default)
    {
        if (output is null)
            throw new ArgumentNullException(nameof(output));
        if (!output.CanWrite)
            throw new ArgumentException("Output stream must be writable", nameof(output));

        return SaveToSvgCoreAsync(output, cancellationToken);
    }

    /// <summary>
    /// Renders the symbol as an SVG document and returns it as a string.
    /// </summary>
    /// <remarks>
    /// Renders exactly as <see cref="SaveToSvg(Stream)"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare.</exception>
    public string ToSvgString()
    {
        using var stream = new MemoryStream();
        SaveToSvg(stream);
        return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
    }

    /// <summary>
    /// Renders the symbol and returns the encoded image bytes.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare, or the image is too large for Skia to allocate.</exception>
    /// <exception cref="NotSupportedException">Thrown when Skia has no encoder for the format given to <see cref="WithFormat(SKEncodedImageFormat, int)"/>, or cannot encode an image this large in it.</exception>
    public byte[] ToByteArray()
    {
        using var image = GenerateImage();
        using var data = Encode(image);
        return data.ToArray();
    }

    /// <summary>
    /// Renders the symbol as an <see cref="SKImage"/>, which the caller disposes.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare, or the image is too large for Skia to allocate.</exception>
    public SKImage ToImage()
    {
        return GenerateImage();
    }

    /// <summary>
    /// Renders the symbol as an <see cref="SKBitmap"/>, which the caller disposes.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the render cannot be laid out: <see cref="WithModulePixelSize(int)"/> pins a module size the canvas given to <see cref="WithSize(int, int)"/> cannot hold, or overflows the image dimensions, or an icon is asked to occupy more modules than the symbol can spare, or the image is too large for Skia to allocate.</exception>
    public SKBitmap ToBitmap()
    {
        using var image = GenerateImage();
        return SKBitmap.FromImage(image) ?? throw TooLargeToAllocate(image.Info);
    }

    // ─── Shared pipeline ───

    /// <summary>
    /// Renders the SVG document to the output stream, injecting root element attributes (<c>viewBox</c>, optional <c>shape-rendering</c>) while streaming.
    /// </summary>
    /// <remarks>
    /// <see cref="SKSvgCanvas"/> writes <c>width</c>/<c>height</c> on the root element but no <c>viewBox</c>.
    /// Without a viewBox, an SVG embedded at a different size (img element, CSS) keeps its content at the original coordinates instead of scaling, the main reason to use SVG in the first place.
    /// <see cref="SvgRootAttributeInjectorStream"/> inserts the attributes right after the <c>&lt;svg </c> marker while the canvas streams to the output, so the document is never buffered as a whole. If the marker is not found (unexpected upstream format change), the document passes through unpatched.
    /// </remarks>
    private void RenderSvg(Stream output)
    {
        var symbol = ResolveSymbol(out var matrixWidth, out var matrixHeight);
        ValidateRender(symbol);
        var (info, contentRect) = QRImageLayout.CreateLayout(matrixWidth, matrixHeight, _explicitSize, _modulePixelSize, GetDefaultCanvasSize(matrixWidth, matrixHeight), _fillCanvas);

        var viewBox = $"viewBox=\"0 0 {info.Width} {info.Height}\" ";
        var rootAttributes = UseCrispEdges() ? viewBox + "shape-rendering=\"crispEdges\" " : viewBox;

        using var injector = new SvgRootAttributeInjectorStream(output, rootAttributes);
        // SKSvgCanvas flushes the SVG document when the canvas is disposed, so dispose
        // it before the injector (which then flushes any pending header bytes).
        // The output stream itself stays open.
        using (var canvas = SKSvgCanvas.Create(SKRect.Create(0, 0, info.Width, info.Height), injector))
        {
            RenderContent(canvas, symbol, info, contentRect);
        }
    }

    private async Task SaveToCoreAsync(Stream output, CancellationToken cancellationToken)
    {
        var leave = CallerContext.Leave();
        PooledBufferWriter encoded;
        // A call that leaves the caller's context renders after it has returned, so it renders a copy the caller may change or dispose meanwhile
        using (var later = leave.IsCompleted ? null : new LaterRender(this))
        {
            await leave;
            cancellationToken.ThrowIfCancellationRequested();
            encoded = (later?.Builder ?? this).EncodeToBuffer();
        }

        using (encoded)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await encoded.WriteToAsync(output, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SaveToSvgCoreAsync(Stream output, CancellationToken cancellationToken)
    {
        var leave = CallerContext.Leave();
        PooledBufferWriter document;
        // A call that leaves the caller's context renders after it has returned, so it renders a copy the caller may change or dispose meanwhile
        using (var later = leave.IsCompleted ? null : new LaterRender(this))
        {
            await leave;
            cancellationToken.ThrowIfCancellationRequested();
            document = (later?.Builder ?? this).RenderSvgToBuffer();
        }

        using (document)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await document.WriteToAsync(output, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// A copy of the builder that shares what the caller cannot change and draws copies of the icon's images and fonts.
    /// The shapes a caller writes are shared, since they cannot be copied.
    /// </summary>
    /// <param name="owned">Collects the copies, for the render to dispose.</param>
    private protected virtual SymbolImageBuilderBase<TSelf> CopyForLaterRender(List<IDisposable> owned) => (SymbolImageBuilderBase<TSelf>)MemberwiseClone();

    /// <summary>The copy a render reads after its call has returned, and the images and fonts it owns.</summary>
    private sealed class LaterRender : IDisposable
    {
        private readonly List<IDisposable> _owned = [];

        public LaterRender(SymbolImageBuilderBase<TSelf> source)
        {
            try
            {
                Builder = source.CopyForLaterRender(_owned);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public SymbolImageBuilderBase<TSelf> Builder { get; }

        public void Dispose()
        {
            foreach (var item in _owned)
                item.Dispose();
            _owned.Clear();
        }
    }

    // Skia returns nothing both for a format it has no encoder for and for an image past the encoder's limits.
    private SKData Encode(SKImage image)
        => image.Encode(_format, _quality)
           ?? throw new NotSupportedException($"Skia could not encode the {image.Width}x{image.Height} image as {_format}: it has no encoder for the format, or the image is too large for it (WebP takes at most 16,383 pixels a side).");

    // Skia returns nothing when it cannot allocate the pixels, and allocates no raster image over int.MaxValue bytes.
    private static InvalidOperationException TooLargeToAllocate(SKImageInfo info)
        => new($"An image of {info.Width}x{info.Height} pixels is too large for Skia to allocate: a raster image takes at most 2,147,483,647 bytes. Use a smaller size, or write SVG.");

    /// <summary>
    /// Encodes the image into a buffer of its size.
    /// The native image and its encoding are released here, before the caller awaits the write.
    /// </summary>
    private PooledBufferWriter EncodeToBuffer()
    {
        using var image = GenerateImage();
        using var data = Encode(image);

        var encoded = data.AsSpan();
        var buffer = new PooledBufferWriter(encoded.Length);
        encoded.CopyTo(buffer.GetSpan(encoded.Length));
        buffer.Advance(encoded.Length);
        return buffer;
    }

    /// <summary>
    /// Renders the SVG document into a buffer, so that a render that fails part way writes nothing.
    /// </summary>
    private PooledBufferWriter RenderSvgToBuffer()
    {
        var document = new PooledBufferWriter();
        try
        {
            using var stream = new BufferWriterStream(document);
            RenderSvg(stream);
            return document;
        }
        catch
        {
            document.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Antialiasing between adjacent vector shapes produces visible hairline seams when the SVG is scaled to non-integer sizes.
    /// For plain rectangular modules crispEdges removes the seams. Custom shapes keep antialiasing for smooth curves.
    /// The symbology hook adds conditions the shared options cannot see (custom finder shapes, drawn icon overlays).
    /// </summary>
    private bool UseCrispEdges()
    {
        return _moduleShape is RectangleModuleShape
            && _moduleSizePercent == 1.0f
            && UseCrispEdgesCore();
    }

    /// <summary>
    /// Generate the SKImage from the resolved symbol.
    /// </summary>
    private SKImage GenerateImage()
    {
        var symbol = ResolveSymbol(out var matrixWidth, out var matrixHeight);
        ValidateRender(symbol);

        var (info, contentRect) = QRImageLayout.CreateLayout(matrixWidth, matrixHeight, _explicitSize, _modulePixelSize, GetDefaultCanvasSize(matrixWidth, matrixHeight), _fillCanvas);

        var contentCoversCanvas = QRImageLayout.ContentCoversCanvas(contentRect, info);
        var backgroundIsOpaque = _backgroundColor.Alpha == byte.MaxValue;
        var padIsOpaque = PadColor().Alpha == byte.MaxValue;

        // When the base layer (background fill, or the padded canvas) is opaque everywhere, anything drawn over it stays opaque, so the whole image is opaque no matter what modules/icons/gradients are painted on top.
        // An opaque surface lets encoders skip the alpha channel and the unpremul pass, so PNG output becomes RGB and encodes measurably faster.
        var isOpaque = contentCoversCanvas
            ? backgroundIsOpaque || padIsOpaque
            : padIsOpaque;
        if (isOpaque)
        {
            info = info.WithAlphaType(SKAlphaType.Opaque);
        }

        using var surface = SKSurface.Create(info) ?? throw TooLargeToAllocate(info);
        RenderContent(surface.Canvas, symbol, info, contentRect);

        return surface.Snapshot();
    }

    /// <summary>
    /// Draws the configured symbol onto the canvas.
    /// Shared by the raster (<see cref="GenerateImage"/>) and SVG (<see cref="SaveToSvg(Stream)"/>) paths.
    /// </summary>
    private void RenderContent(SKCanvas canvas, object symbol, SKImageInfo info, SKRect contentRect)
    {
        var contentCoversCanvas = QRImageLayout.ContentCoversCanvas(contentRect, info);
        var backgroundIsOpaque = _backgroundColor.Alpha == byte.MaxValue;

        if (_clearColor is SKColor clearColor)
        {
            // A clear color is a canvas color, so it goes under the symbol too and a translucent background blends over it.
            // Skipped when it cannot remain visible: a fresh canvas is already transparent, and an opaque background covering it overwrites the clear.
            if (clearColor.Alpha != 0 && !(contentCoversCanvas && backgroundIsOpaque))
            {
                canvas.Clear(clearColor);
            }
        }
        else if (!contentCoversCanvas)
        {
            // The pad inherits the background. Painting it under the symbol too would coat a translucent background twice.
            FillAround(canvas, contentRect, info, _backgroundColor);
        }

        RenderSymbol(canvas, symbol, contentRect);
    }

    /// <summary>
    /// The pad the canvas carries where the symbol does not reach.</summary>
    private SKColor PadColor() => _clearColor ?? _backgroundColor;

    /// <summary>
    /// Fills the canvas outside <paramref name="contentRect"/>, in up to four bands. They meet the content on the coordinates the renderer fills from, with antialiasing off, so the shared edges tile without a seam.
    /// </summary>
    private static void FillAround(SKCanvas canvas, SKRect contentRect, SKImageInfo info, SKColor color)
    {
        if (color.Alpha == 0)
            return;

        using var paint = new SKPaint { Color = color, Style = SKPaintStyle.Fill, IsAntialias = false };
        if (contentRect.Top > 0)
            canvas.DrawRect(SKRect.Create(0, 0, info.Width, contentRect.Top), paint);
        if (contentRect.Bottom < info.Height)
            canvas.DrawRect(SKRect.Create(0, contentRect.Bottom, info.Width, info.Height - contentRect.Bottom), paint);
        if (contentRect.Left > 0)
            canvas.DrawRect(SKRect.Create(0, contentRect.Top, contentRect.Left, contentRect.Height), paint);
        if (contentRect.Right < info.Width)
            canvas.DrawRect(SKRect.Create(contentRect.Right, contentRect.Top, info.Width - contentRect.Right, contentRect.Height), paint);
    }
}
