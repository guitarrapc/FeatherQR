using SkiaSharp;
using FeatherQR.Internals;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Draws a QR, Micro QR or rMQR code onto a SkiaSharp canvas, with full control over colors, shapes, gradients and icon overlays.
/// Use it when the image builders do not give you the control you need.
/// </summary>
/// <remarks>
/// The symbol is fitted into the area at one uniform module scale and centered, whatever the area's aspect ratio, using the same fit as the image builders when they fill the canvas (they also round the offset to whole pixels): modules stay square, because a symbol whose modules are not square stops being findable well before it stops being drawn. The background covers the whole area. Built-in shapes draw within the area, including icon borders and captions. Caller-defined shapes should keep their drawing inside the rectangles they receive.
/// To pre-distort a symbol for an output device whose dots are not square, scale the canvas and draw into a square area.
/// An inverted area is refused rather than read as a mirror. For a mirrored symbol (a transfer print, a sticker read through glass), scale the canvas by -1 about the area.
/// </remarks>
public static class SymbolRenderer
{
    /// <summary>
    /// Draws a QR code into an area of the canvas.
    /// </summary>
    /// <remarks>
    /// A non-square area gets the symbol at a uniform module scale, centered, with the background over the whole area.
    /// The two colors are values with no spelling for "the default": <c>default</c> is transparent here, not black. <see cref="GetFinderPatternRect"/> and <see cref="GetIconRects"/> fit the same way, so pass them the same area.
    /// With the default rectangle shape at <paramref name="moduleSizePercent"/> 1.0, horizontal runs of dark modules are drawn as single merged rectangles (fewer native draw calls).
    /// Merged and per-module rendering are pixel-identical under axis-preserving canvas transforms (translation/scale). Under rotation, shared-edge rounding may differ at sub-pixel level.
    /// Any custom module shape or a module size below 1.0 falls back to per-module drawing.
    /// </remarks>
    /// <param name="canvas">The canvas to render the QR code on.</param>
    /// <param name="area">Where to draw it.</param>
    /// <param name="data">The QR code to draw.</param>
    /// <param name="codeColor">The dark modules, <see cref="SKColors.Black"/> conventionally. A <paramref name="gradientOptions"/> paints them instead, unless its direction is <see cref="GradientDirection.None"/>.</param>
    /// <param name="backgroundColor">Behind the QR code.</param>
    /// <param name="iconData">An icon to draw over the center. None when omitted.</param>
    /// <param name="moduleShape">The shape to draw modules as. Squares when omitted. It styles the data modules only.</param>
    /// <param name="moduleSizePercent">Scale of each data module relative to its cell, 0.5 to 1.0. The default is 1.0.</param>
    /// <param name="gradientOptions">A gradient to paint the modules with. It takes precedence over <paramref name="codeColor"/>, the way a shader takes precedence over the color of an <see cref="SKPaint"/>. Omitted, or with a direction of <see cref="GradientDirection.None"/>, the modules are painted in <paramref name="codeColor"/>.</param>
    /// <param name="finderPatternShape">The shape to draw the finder patterns as. Plain squares when omitted. A shape draws the dark modules only and leaves the light rings undrawn, so the background shows through them at any alpha, in raster and SVG output alike.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="canvas"/> or <paramref name="data"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="area"/> is inverted (a negative width or height) or has a coordinate or size that is not finite. An area no symbol fits in, a zero width or height or an aspect ratio so extreme the centered square rounds away, keeps its background and draws nothing else.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="moduleSizePercent"/> is outside 0.5 to 1.0, or <paramref name="gradientOptions"/> has a direction that is not defined.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the icon does not fit the QR code. Checked whatever the area's size.</exception>
    public static void Render(
        SKCanvas canvas,
        SKRect area,
        QRCodeData data,
        SKColor codeColor,
        SKColor backgroundColor,
        IconData? iconData = null,
        ModuleShape? moduleShape = null,
        float moduleSizePercent = 1.0f,
        GradientOptions? gradientOptions = null,
        FinderPatternShape? finderPatternShape = null)
        => RenderStandardQr(canvas, area, data, codeColor, backgroundColor, iconData, moduleShape, moduleSizePercent, gradientOptions, finderPatternShape, clipIconToArea: true);

    internal static void RenderStandardQr(
        SKCanvas canvas,
        SKRect area,
        QRCodeData data,
        SKColor codeColor,
        SKColor backgroundColor,
        IconData? iconData,
        ModuleShape? moduleShape,
        float moduleSizePercent,
        GradientOptions? gradientOptions,
        FinderPatternShape? finderPatternShape,
        bool clipIconToArea)
    {
        ValidateRenderArguments(canvas, data, area, moduleSizePercent, gradientOptions, nameof(data));
        if (iconData is not null)
            ValidateIcon(data, iconData);

        // Fit: uniform module scale, symbol centered in the area.
        var symbolArea = GetSquareArea(area);
        if (!DrawSymbol(canvas, area, symbolArea, new StandardQrMatrixView(data), new StandardQrFinders(data), codeColor, backgroundColor, moduleShape, moduleSizePercent, gradientOptions, finderPatternShape))
            return;

        if (iconData is { Icon: { } icon })
        {
            var (iconRect, borderRect) = GetIconRects(data, symbolArea, iconData);
            if (clipIconToArea && (icon is ImageTextIconShape || !area.Contains(borderRect)))
            {
                // Captions have their own bounds, and a pixel border can exceed the area at small scales.
                var saveCount = canvas.Save();
                try
                {
                    canvas.ClipRect(area);
                    icon.Draw(canvas, iconRect, borderRect, backgroundColor);
                }
                finally
                {
                    canvas.RestoreToCount(saveCount);
                }
            }
            else
            {
                icon.Draw(canvas, iconRect, borderRect, backgroundColor);
            }
        }
    }

    /// <summary>
    /// Draws a Micro QR code into an area of the canvas.
    /// </summary>
    /// <remarks>
    /// A non-square area gets the symbol at a uniform module scale, centered, with the background over the whole area.
    /// The two colors are values with no spelling for "the default": <c>default</c> is transparent here, not black.
    /// Micro QR has one finder pattern at the top left. Icon overlays are not supported.
    /// See <see cref="Render(SKCanvas, SKRect, QRCodeData, SKColor, SKColor, IconData?, ModuleShape?, float, GradientOptions?, FinderPatternShape?)"/> for the module-run merge behavior shared with Standard QR.
    /// </remarks>
    /// <param name="canvas">The canvas to render the Micro QR code on.</param>
    /// <param name="area">Where to draw it.</param>
    /// <param name="data">The Micro QR code to draw.</param>
    /// <param name="codeColor">The dark modules, <see cref="SKColors.Black"/> conventionally. A <paramref name="gradientOptions"/> paints them instead, unless its direction is <see cref="GradientDirection.None"/>.</param>
    /// <param name="backgroundColor">Behind the Micro QR code.</param>
    /// <param name="moduleShape">The shape to draw modules as. Squares when omitted. It styles the data modules only.</param>
    /// <param name="moduleSizePercent">Scale of each data module relative to its cell, 0.5 to 1.0. The default is 1.0.</param>
    /// <param name="gradientOptions">A gradient to paint the modules with. It takes precedence over <paramref name="codeColor"/>, the way a shader takes precedence over the color of an <see cref="SKPaint"/>. Omitted, or with a direction of <see cref="GradientDirection.None"/>, the modules are painted in <paramref name="codeColor"/>.</param>
    /// <param name="finderPatternShape">The shape to draw the finder pattern as. A plain square when omitted. A shape draws the dark modules only and leaves the light ring undrawn, so the background shows through it at any alpha, in raster and SVG output alike.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="canvas"/> or <paramref name="data"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="area"/> is inverted (a negative width or height) or has a coordinate or size that is not finite. An area no symbol fits in, a zero width or height or an aspect ratio so extreme the centered square rounds away, keeps its background and draws nothing else.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="moduleSizePercent"/> is outside 0.5 to 1.0, or <paramref name="gradientOptions"/> has a direction that is not defined.</exception>
    public static void Render(
        SKCanvas canvas,
        SKRect area,
        MicroQRCodeData data,
        SKColor codeColor,
        SKColor backgroundColor,
        ModuleShape? moduleShape = null,
        float moduleSizePercent = 1.0f,
        GradientOptions? gradientOptions = null,
        FinderPatternShape? finderPatternShape = null)
    {
        ValidateRenderArguments(canvas, data, area, moduleSizePercent, gradientOptions, nameof(data));

        // Fit: uniform module scale, symbol centered in the area.
        var view = new MicroQRMatrixView(data);
        DrawSymbol(canvas, area, GetSquareArea(area), view, new TopLeftFinder<MicroQRMatrixView>(view), codeColor, backgroundColor, moduleShape, moduleSizePercent, gradientOptions, finderPatternShape);
    }

    /// <summary>
    /// Draws a rectangular rMQR code into an area of the canvas, at a uniform module scale and centered, never stretched.
    /// </summary>
    /// <remarks>
    /// The whole area gets the background color, not just the code itself.
    /// The two colors are values with no spelling for "the default": <c>default</c> is transparent here, not black.
    /// Icon overlays are not supported for rMQR.
    /// Modules are merged as for Standard QR.
    /// </remarks>
    /// <param name="canvas">The canvas to draw on.</param>
    /// <param name="area">Where to draw it.</param>
    /// <param name="data">The rMQR code to draw.</param>
    /// <param name="codeColor">The dark modules, <see cref="SKColors.Black"/> conventionally. A <paramref name="gradientOptions"/> paints them instead, unless its direction is <see cref="GradientDirection.None"/>.</param>
    /// <param name="backgroundColor">Behind the rMQR code.</param>
    /// <param name="moduleShape">The shape to draw modules as. Squares when omitted. It styles the data modules only.</param>
    /// <param name="moduleSizePercent">Scale of each data module relative to its cell, 0.5 to 1.0. The default is 1.0.</param>
    /// <param name="gradientOptions">A gradient to paint the modules with. It takes precedence over <paramref name="codeColor"/>, the way a shader takes precedence over the color of an <see cref="SKPaint"/>. Omitted, or with a direction of <see cref="GradientDirection.None"/>, the modules are painted in <paramref name="codeColor"/>.</param>
    /// <param name="finderPatternShape">The shape to draw the finder pattern as. A plain square when omitted. A shape draws the dark modules only and leaves the light ring undrawn, so the background shows through it at any alpha, in raster and SVG output alike.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="canvas"/> or <paramref name="data"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="area"/> is inverted (a negative width or height) or has a coordinate or size that is not finite. An area no symbol fits in, a zero width or height or an aspect ratio so extreme the centered rectangle rounds away, keeps its background and draws nothing else.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="moduleSizePercent"/> is outside 0.5 to 1.0, or <paramref name="gradientOptions"/> has a direction that is not defined.</exception>
    public static void Render(
        SKCanvas canvas,
        SKRect area,
        RmQRCodeData data,
        SKColor codeColor,
        SKColor backgroundColor,
        ModuleShape? moduleShape = null,
        float moduleSizePercent = 1.0f,
        GradientOptions? gradientOptions = null,
        FinderPatternShape? finderPatternShape = null)
    {
        ValidateRenderArguments(canvas, data, area, moduleSizePercent, gradientOptions, nameof(data));

        // Letterbox: uniform module scale, symbol centered in the area.
        var view = new RmQRMatrixView(data);
        DrawSymbol(canvas, area, GetLetterboxedArea(area, data.Width, data.Height), view, new TopLeftFinder<RmQRMatrixView>(view), codeColor, backgroundColor, moduleShape, moduleSizePercent, gradientOptions, finderPatternShape);
    }

    /// <summary>
    /// The largest rectangle with the matrix aspect ratio that fits inside <paramref name="area"/>, centered (uniform module scale, no stretch).
    /// </summary>
    internal static SKRect GetLetterboxedArea(SKRect area, int matrixWidth, int matrixHeight)
    {
        var scale = Math.Min(area.Width / matrixWidth, area.Height / matrixHeight);
        var width = matrixWidth * scale;
        var height = matrixHeight * scale;
        var left = area.Left + (area.Width - width) / 2;
        var top = area.Top + (area.Height - height) / 2;
        return SKRect.Create(left, top, width, height);
    }

    /// <summary>
    /// The largest square that fits inside <paramref name="area"/>, centered: the letterbox for a square symbology.
    /// </summary>
    /// <remarks>
    /// An area already square to within float rounding comes back exactly as given, so a square area draws what it did before the fit existed, and fitting twice is the same as fitting once. The public geometry helpers depend on the second: they fit whatever area they are handed, and the renderer hands them one it already fitted.
    /// Expects an area that passed <see cref="ValidateArea"/>.
    /// </remarks>
    internal static SKRect GetSquareArea(SKRect area)
    {
        var width = area.Width;
        var height = area.Height;

        // SKRect.Create(x, y, s, s) stores right and bottom as rounded sums, so a square at fractional
        // coordinates can come out a rounding step from square. Shrinking it by that step moves module edges.
        // Scaled per axis before the sum, which would overflow near the top of the float range.
        var slack = MaxAbs(area.Left, area.Right) * SquareTolerance + MaxAbs(area.Top, area.Bottom) * SquareTolerance;
        if (Math.Abs(width - height) <= slack)
            return area;

        var side = Math.Min(width, height);
        return SKRect.Create(area.Left + (width - side) / 2, area.Top + (height - side) / 2, side, side);
    }

    /// <summary>
    /// Refuses an area with a negative or non-finite size. A zero size is accepted, and the renderer keeps its background and draws nothing else.
    /// </summary>
    /// <remarks>
    /// An inverted area reads two ways, a mirror or the same bounds written backwards, and for an asymmetric symbol the two are different pictures, so neither is guessed. A mirror is asked for with the canvas.
    /// </remarks>
    internal static void ValidateArea(SKRect area, string paramName)
    {
        // Finite edges can still be further apart than a float holds, and a finite width or height implies finite edges.
        if (!IsFinite(area.Width) || !IsFinite(area.Height))
            throw new ArgumentException("The area must have finite coordinates and size.", paramName);
        if (area.Width < 0 || area.Height < 0)
            throw new ArgumentException("The area must not be inverted: its width and height must be zero or more. To mirror the symbol, scale the canvas by -1 about the area instead.", paramName);
    }

    /// <summary>
    /// Refuses what every <c>Render</c> overload takes, before anything is drawn.
    /// </summary>
    private static void ValidateRenderArguments(SKCanvas canvas, object? data, SKRect area, float moduleSizePercent, GradientOptions? gradientOptions, string dataParamName)
    {
        if (canvas is null)
            throw new ArgumentNullException(nameof(canvas));
        if (data is null)
            throw new ArgumentNullException(dataParamName);
        ValidateArea(area, "area");
        // Written as a negated range so that NaN, which is neither below 0.5 nor above 1, is refused as well.
        if (moduleSizePercent is not (>= 0.5f and <= 1.0f))
            throw new ArgumentOutOfRangeException(nameof(moduleSizePercent), "Module size percent must be between 0.5 and 1.0.");
        ValidateGradient(gradientOptions);
    }

    /// <summary>Refuses a gradient direction outside the enum, which a <c>with</c> expression can set.</summary>
    internal static void ValidateGradient(GradientOptions? gradientOptions)
    {
        // Nothing upstream checks Direction: the constructor validates only the colours and their stops.
        if (gradientOptions is not null && !IsDefinedDirection(gradientOptions.Direction))
            throw new ArgumentOutOfRangeException(nameof(gradientOptions), $"Direction {gradientOptions.Direction} is not a valid gradient direction.");
    }

    private static bool IsDefinedDirection(GradientDirection direction) => direction
        is GradientDirection.None
        or GradientDirection.LeftToRight
        or GradientDirection.RightToLeft
        or GradientDirection.TopToBottom
        or GradientDirection.BottomToTop
        or GradientDirection.TopLeftToBottomRight
        or GradientDirection.TopRightToBottomLeft
        or GradientDirection.BottomLeftToTopRight
        or GradientDirection.BottomRightToTopLeft;

    /// <summary>
    /// Refuses icon settings that do not fit the QR code, whatever size the area has.
    /// </summary>
    /// <remarks>
    /// Separate from the rectangles it guards, because a render that draws nothing still refuses an icon it could never draw: a collapsed panel would otherwise hide the mistake until it opens.
    /// </remarks>
    internal static void ValidateIcon(QRCodeData data, IconData iconData)
    {
        // The ranges of the size's own values are checked where the size is built.
        var iconSize = iconData.Size;
        if (iconSize.IsModules)
        {
            // Widened: a module count near int.MaxValue overflowed the sum, and the negative total passed both limits below.
            var totalModules = (long)iconSize.SizeModules + ((long)iconSize.BorderModules * 2);
            var coreSize = data.GetCoreSize();
            var maxByCore = coreSize * iconSize.MaxCoreOccupancyPercent / 100;

            if (totalModules > data.Size)
            {
                throw new InvalidOperationException(
                    $"Icon occupies {totalModules} modules, which exceeds QR matrix size {data.Size}.");
            }

            if (totalModules > maxByCore)
            {
                throw new InvalidOperationException(
                    $"Icon occupies {totalModules} modules, but max allowed is {maxByCore} " +
                    $"(coreSize={coreSize}, maxCoreOccupancyPercent={iconSize.MaxCoreOccupancyPercent}).");
            }
        }
        else
        {
            // The icon's side is SizePercent of the symbol's side, quiet zone included, and the limit is a share of the core.
            // Both sides of the comparison are in hundredths of a module. The border is in pixels, so it has no size in modules without an area.
            var coreSize = data.GetCoreSize();
            if (iconSize.SizePercent * data.Size > iconSize.MaxCoreOccupancyPercent * coreSize)
            {
                throw new InvalidOperationException(
                    $"Icon occupies {iconSize.SizePercent * data.Size / 100.0:0.##} modules, but max allowed is {iconSize.MaxCoreOccupancyPercent * coreSize / 100.0:0.##} " +
                    $"(coreSize={coreSize}, maxCoreOccupancyPercent={iconSize.MaxCoreOccupancyPercent}).");
            }
        }
    }

    private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

    /// <summary>A fitted symbol with no size. A zero area gives one, and so does an area long enough that centering the symbol swallows its shorter side.</summary>
    private static bool IsEmpty(SKRect symbolArea) => symbolArea.Width <= 0 || symbolArea.Height <= 0;

    private static float MaxAbs(float a, float b) => Math.Max(Math.Abs(a), Math.Abs(b));

    /// <summary>
    /// Slack for "already square", per axis, as a share of that axis's largest coordinate: two float steps there, since a float step at m is at most m / 2^23.
    /// Two steps is what a square costs to store, not a margin: a square whose edges are each scaled, which is what a canvas scale gives, comes back two steps from square.
    /// It follows that far from the origin, where a step is a large share of the area, a rectangle that is not square can pass as one. No symbol renders there either, since the same step quantises every module edge.
    /// </summary>
    private const float SquareTolerance = 1f / (1 << 22);

    /// <summary>
    /// Works out where an icon and its border land inside a QR code.
    /// </summary>
    /// <remarks>
    /// A non-square area is fitted exactly as <c>Render</c> fits it, so pass the area you drew into. An area no symbol fits in, where <c>Render</c> draws nothing, gives empty rectangles at the fitted symbol's centre.
    /// The icon is checked against the QR code's size and its <see cref="IconSize"/> limit here as it is at render time.
    /// Module-sized icons snap to the module grid because an even number of modules cannot be centered on an odd QR matrix. Percentage-sized icons are centered geometrically. A pixel border can extend outside the area. <c>Render</c> clips it when drawing.
    /// </remarks>
    /// <returns>The icon rectangle and the rectangle of the icon with its border.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> or <paramref name="iconData"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="area"/> is inverted (a negative width or height) or has a coordinate or size that is not finite.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the icon does not fit the QR code. Checked whatever the area's size, like the icon's other settings.</exception>
    public static IconRects GetIconRects(QRCodeData data, SKRect area, IconData iconData)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));
        if (iconData is null)
            throw new ArgumentNullException(nameof(iconData));
        ValidateArea(area, nameof(area));
        ValidateIcon(data, iconData);

        area = GetSquareArea(area);
        var centerX = area.Left + area.Width / 2;
        var centerY = area.Top + area.Height / 2;

        // The render draws nothing here, so neither the icon nor a border sized in pixels has anywhere to go.
        if (IsEmpty(area))
            return new IconRects(new SKRect(centerX, centerY, centerX, centerY), new SKRect(centerX, centerY, centerX, centerY));

        if (iconData.Size.IsModules)
        {
            var iconSizeModules = iconData.Size.SizeModules;
            var iconBorderModules = iconData.Size.BorderModules;
            var size = data.Size;

            var cellWidth = area.Width / size;
            var cellHeight = area.Height / size;
            var iconWidth = iconSizeModules * cellWidth;
            var iconHeight = iconSizeModules * cellHeight;
            var borderWidth = iconBorderModules * cellWidth;
            var borderHeight = iconBorderModules * cellHeight;

            // Snap to module grid. QR matrix size is always odd, so an even icon size
            // cannot be geometrically centered without cutting modules. Prefer module edges.
            var iconOriginModule = (size - iconSizeModules) / 2;
            var iconLeft = area.Left + iconOriginModule * cellWidth;
            var iconTop = area.Top + iconOriginModule * cellHeight;
            var iconRect = SKRect.Create(iconLeft, iconTop, iconWidth, iconHeight);

            var borderRect = iconBorderModules > 0
                ? SKRect.Create(
                    iconLeft - borderWidth,
                    iconTop - borderHeight,
                    iconWidth + borderWidth * 2,
                    iconHeight + borderHeight * 2)
                : iconRect;

            return new IconRects(iconRect, borderRect);
        }
        else
        {
            var iconSize = iconData.Size.SizePercent / 100f;
            var iconWidth = area.Width * iconSize;
            var iconHeight = area.Height * iconSize;

            var iconRect = SKRect.Create(
                centerX - iconWidth / 2,
                centerY - iconHeight / 2,
                iconWidth,
                iconHeight);

            var borderWidth = iconData.Size.BorderPixels;
            var borderRect = borderWidth > 0
                ? SKRect.Create(
                    centerX - iconWidth / 2 - borderWidth,
                    centerY - iconHeight / 2 - borderWidth,
                    iconWidth + (borderWidth * 2f),
                    iconHeight + (borderWidth * 2f))
                : iconRect;

            return new IconRects(iconRect, borderRect);
        }
    }

    /// <summary>
    /// Where one of the three finder patterns lands inside a rendered QR code, so you can draw over or around it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The finder patterns are the large squares typically located at three corners of a QR code.
    /// This method calculates their positions based on the QR code's size and quiet zone, ensuring accurate placement within the specified rendering area.
    /// </para>
    /// <para>
    /// Pass the area you gave <c>Render</c>: a non-square one is fitted the same way, so the answer is where the pattern was drawn.
    /// For a <see cref="QRCodeImageBuilder"/> output, the whole image works when only the canvas size was set, to within half a pixel, because the builder rounds its centering offset down to whole pixels where this fit does not.
    /// With a module pixel size pinned inside a larger canvas the symbol is smaller than the fit, so pass its content rectangle instead: <c>matrix size × module pixel size</c> on each side, offset by half the leftover, rounded down.
    /// </para>
    /// </remarks>
    /// <param name="data">The QR code the finder patterns belong to.</param>
    /// <param name="patternIndex">Which pattern: 0 top-left, 1 top-right, 2 bottom-left.</param>
    /// <param name="renderArea">The area the QR code was drawn into.</param>
    /// <returns>An SKRect representing the position and size of the specified finder pattern within the rendering area. An area no symbol fits in, where <c>Render</c> draws nothing, gives an empty rectangle at the fitted symbol's top left corner.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="data"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="patternIndex"/> is not 0, 1 or 2.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="renderArea"/> is inverted (a negative width or height) or has a coordinate or size that is not finite.</exception>
    public static SKRect GetFinderPatternRect(QRCodeData data, int patternIndex, SKRect renderArea)
    {
        if (data is null)
            throw new ArgumentNullException(nameof(data));
        if (patternIndex is < 0 or > 2)
            throw new ArgumentOutOfRangeException(nameof(patternIndex), "Pattern index must be 0 (top-left), 1 (top-right), or 2 (bottom-left).");
        ValidateArea(renderArea, nameof(renderArea));

        renderArea = GetSquareArea(renderArea);

        // No symbol was drawn, so no pattern was either. A cell of one side's size would give a rect with the other side's.
        if (IsEmpty(renderArea))
            return new SKRect(renderArea.Left, renderArea.Top, renderArea.Left, renderArea.Top);

        var size = data.Size;
        var coreSize = data.GetCoreSize();
        var cellWidth = renderArea.Width / size;
        var cellHeight = renderArea.Height / size;
        var finderWidth = cellWidth * 7;
        var finderHeight = cellHeight * 7;

        var quietZoneOffset = size - coreSize;

        return patternIndex switch
        {
            0 => SKRect.Create(
                renderArea.Left + ((float)quietZoneOffset / 2) * cellWidth,
                renderArea.Top + ((float)quietZoneOffset / 2) * cellHeight,
                finderWidth,
                finderHeight),
            1 => SKRect.Create(
                renderArea.Left + (coreSize - 7 + (float)quietZoneOffset / 2) * cellWidth,
                renderArea.Top + ((float)quietZoneOffset / 2) * cellHeight,
                finderWidth,
                finderHeight),
            2 => SKRect.Create(
                renderArea.Left + ((float)quietZoneOffset / 2) * cellWidth,
                renderArea.Top + (coreSize - 7 + (float)quietZoneOffset / 2) * cellHeight,
                finderWidth,
                finderHeight),
            _ => throw new ArgumentOutOfRangeException(nameof(patternIndex), "Pattern index must be 0 (top-left), 1 (top-right), or 2 (bottom-left)."),
        };
    }

    /// <summary>
    /// Which shape draws the finder patterns, or <c>null</c> to leave them to the module loop.
    /// </summary>
    /// <remarks>
    /// The module shape and size style the data. A finder is located by its 1:1:3:1:1 run, which
    /// gaps between modules erase, so it never takes them. Full-size rectangles already draw the
    /// pattern solid and stay in the run-merge path. Anything else gets an explicit shape.
    /// </remarks>
    private static FinderPatternShape? ResolveFinderShape(ModuleShape shape, float moduleSizePercent, FinderPatternShape? requested)
    {
        if (requested is not null)
            return requested;

        return shape is RectangleModuleShape && moduleSizePercent == 1.0f
            ? null
            : RectangleFinderPatternShape.Default;
    }

    /// <summary>
    /// What every symbology draws alike: the background over <paramref name="area"/>, then the modules of <paramref name="view"/> in <paramref name="symbolArea"/>, then the finder patterns where <paramref name="finders"/> puts them when a shape draws them.
    /// </summary>
    /// <returns>False when no symbol fits, and only the background was drawn.</returns>
    private static bool DrawSymbol<TView, TFinders>(SKCanvas canvas, SKRect area, SKRect symbolArea, TView view, TFinders finders, SKColor codeColor, SKColor backgroundColor, ModuleShape? moduleShape, float moduleSizePercent, GradientOptions? gradientOptions, FinderPatternShape? finderPatternShape)
        where TView : struct, IModuleMatrixView
        where TFinders : struct, IFinderLayout
    {
        using var lightPaint = new SKPaint() { Color = backgroundColor, Style = SKPaintStyle.Fill };
        canvas.DrawRect(area, lightPaint);

        // No symbol fits, so the area keeps its background and nothing else is drawn, overlays sized in pixels included.
        if (IsEmpty(symbolArea))
            return false;

        var shape = moduleShape ?? RectangleModuleShape.Default;
        using var darkPaint = new SKPaint() { Style = SKPaintStyle.Fill, IsAntialias = shape.RequiresAntialiasing };

        // Apply gradient if specified. The shader wrapper must be disposed here.
        // Disposing the paint alone leaves the SKShader to the finalizer.
        using var gradientShader = CreateGradientShader(symbolArea, gradientOptions);
        if (gradientShader is not null)
        {
            darkPaint.Shader = gradientShader;
        }
        else
        {
            darkPaint.Color = codeColor;
        }

        // Draw regular modules (exclude finder patterns when a shape draws them).
        // Full-cell rectangles with antialiasing off touch exactly, so horizontal runs
        // of dark modules collapse into single rects, far fewer native draw calls.
        var finderShape = ResolveFinderShape(shape, moduleSizePercent, finderPatternShape);
        var skipFinderPatterns = finderShape is not null;
        if (shape is RectangleModuleShape && moduleSizePercent == 1.0f)
        {
            DrawModuleRuns(canvas, view, symbolArea, darkPaint, skipFinderPatterns);
        }
        else
        {
            DrawModules(canvas, view, symbolArea, darkPaint, shape, moduleSizePercent, skipFinderPatterns);
        }

        // Draw finder patterns. A shape draws the dark modules only and leaves the light ring
        // undrawn, so the background beneath shows through at any alpha with no layer and no
        // blend mode, which is what lets SKSvgCanvas write the same drawing a raster surface gets.
        if (finderShape is not null)
        {
            // The finder's antialiasing follows the finder shape, not the module shape: a square
            // finder beside round modules stays crisp, a round one beside square modules does not.
            darkPaint.IsAntialias = finderShape.RequiresAntialiasing;
            for (var i = 0; i < finders.Count; i++)
            {
                finderShape.Draw(canvas, finders.GetRect(i, symbolArea), darkPaint);
            }
        }
        return true;
    }

    /// <summary>Where a symbology's finder patterns sit in its fitted area.</summary>
    private interface IFinderLayout
    {
        int Count { get; }

        SKRect GetRect(int index, SKRect symbolArea);
    }

    /// <summary>Standard QR's three finder patterns, where <see cref="GetFinderPatternRect"/> reports them.</summary>
    private readonly struct StandardQrFinders(QRCodeData data) : IFinderLayout
    {
        public int Count => 3;

        public SKRect GetRect(int index, SKRect symbolArea) => GetFinderPatternRect(data, index, symbolArea);
    }

    /// <summary>The single top-left finder pattern that Micro QR and rMQR share.</summary>
    private readonly struct TopLeftFinder<TView>(TView view) : IFinderLayout
        where TView : struct, IModuleMatrixView
    {
        public int Count => 1;

        public SKRect GetRect(int index, SKRect symbolArea)
        {
            var cellWidth = symbolArea.Width / view.Width;
            var cellHeight = symbolArea.Height / view.Height;
            var quietZoneX = (view.Width - view.CoreWidth) / 2f;
            var quietZoneY = (view.Height - view.CoreHeight) / 2f;
            return SKRect.Create(
                symbolArea.Left + quietZoneX * cellWidth,
                symbolArea.Top + quietZoneY * cellHeight,
                cellWidth * 7,
                cellHeight * 7);
        }
    }

    /// <summary>
    /// Draws dark modules as merged horizontal runs of full-cell rectangles.
    /// Only valid for <see cref="RectangleModuleShape"/> at 100% module size, where adjacent modules share edges, antialiasing is always off (<see cref="RectangleModuleShape.RequiresAntialiasing"/> is false), and merging is pixel-identical to per-module drawing.
    /// The parity holds under axis-preserving canvas transforms (translation/scale). Rotated canvases may rasterize shared edges hairline-differently at sub-pixel level, inherent to non-axis-aligned rasterization, which affects per-module drawing between adjacent modules just the same.
    /// </summary>
    private static void DrawModuleRuns<TView>(SKCanvas canvas, TView data, SKRect area, SKPaint paint, bool skipFinderPatterns)
        where TView : struct, IModuleMatrixView
    {
        var cellWidth = area.Width / data.Width;
        var cellHeight = area.Height / data.Height;
        var quietZone = (data.Width - data.CoreWidth) / 2;

        // The quiet zone is always light, so only the core area is scanned. Run
        // detection is shared with the public GetModuleRectangles surface, so what
        // this path draws is exactly the geometry that API reports.
        var runs = new ModuleRunEnumerator<TView>(data, skipFinderPatterns);
        while (runs.MoveNext())
        {
            var top = area.Top + (runs.RunRow + quietZone) * cellHeight;
            var left = area.Left + (runs.RunStart + quietZone) * cellWidth;
            var right = area.Left + (runs.RunStart + runs.RunLength + quietZone) * cellWidth;
            canvas.DrawRect(new SKRect(left, top, right, top + cellHeight), paint);
        }
    }

    /// <summary>
    /// Draws dark modules one by one through the module shape.
    /// Used for custom shapes and for module sizes below 100% (gaps between modules).
    /// </summary>
    private static void DrawModules<TView>(SKCanvas canvas, TView data, SKRect area, SKPaint paint, ModuleShape shape, float moduleSizePercent, bool skipFinderPatterns)
        where TView : struct, IModuleMatrixView
    {
        var coreWidth = data.CoreWidth;
        var coreHeight = data.CoreHeight;
        var cellWidth = area.Width / data.Width;
        var cellHeight = area.Height / data.Height;
        var quietZone = (data.Width - coreWidth) / 2;

        var moduleWidth = cellWidth * moduleSizePercent;
        var moduleHeight = cellHeight * moduleSizePercent;
        var xOffset = (cellWidth - moduleWidth) / 2;
        var yOffset = (cellHeight - moduleHeight) / 2;

        // The quiet zone is always light, so only the core area is scanned.
        for (var coreRow = 0; coreRow < coreHeight; coreRow++)
        {
            var y = area.Top + (coreRow + quietZone) * cellHeight + yOffset;
            for (var coreCol = 0; coreCol < coreWidth; coreCol++)
            {
                if (skipFinderPatterns && data.IsFinderPattern(coreRow, coreCol))
                    continue;

                if (data.GetCoreModule(coreRow, coreCol))
                {
                    var x = area.Left + (coreCol + quietZone) * cellWidth + xOffset;
                    var rect = SKRect.Create(x, y, moduleWidth, moduleHeight);
                    shape.Draw(canvas, rect, paint);
                }
            }
        }
    }

    private static SKShader? CreateGradientShader(SKRect area, GradientOptions? gradientOptions)
    {
        if (gradientOptions is null || gradientOptions.Direction == GradientDirection.None)
            return null;

        var (start, end) = GetLinearGradientPoints(area, gradientOptions.Direction);
        return SKShader.CreateLinearGradient(start, end, gradientOptions.ColorArray, gradientOptions.ColorPositionArray, SKShaderTileMode.Clamp);
    }

    private static (SKPoint start, SKPoint end) GetLinearGradientPoints(SKRect area, GradientDirection direction)
    {
        return direction switch
        {
            GradientDirection.LeftToRight => (new SKPoint(area.Left, area.MidY), new SKPoint(area.Right, area.MidY)),
            GradientDirection.RightToLeft => (new SKPoint(area.Right, area.MidY), new SKPoint(area.Left, area.MidY)),
            GradientDirection.TopToBottom => (new SKPoint(area.MidX, area.Top), new SKPoint(area.MidX, area.Bottom)),
            GradientDirection.BottomToTop => (new SKPoint(area.MidX, area.Bottom), new SKPoint(area.MidX, area.Top)),
            GradientDirection.TopLeftToBottomRight => (new SKPoint(area.Left, area.Top), new SKPoint(area.Right, area.Bottom)),
            GradientDirection.TopRightToBottomLeft => (new SKPoint(area.Right, area.Top), new SKPoint(area.Left, area.Bottom)),
            GradientDirection.BottomLeftToTopRight => (new SKPoint(area.Left, area.Bottom), new SKPoint(area.Right, area.Top)),
            GradientDirection.BottomRightToTopLeft => (new SKPoint(area.Right, area.Bottom), new SKPoint(area.Left, area.Top)),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), $"Direction {direction} is not a valid linear gradient direction."),
        };
    }
}
