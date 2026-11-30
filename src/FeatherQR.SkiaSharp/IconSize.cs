namespace FeatherQR.SkiaSharp;

/// <summary>
/// How large an icon and its border are, in modules or as a percentage of the symbol.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Modules"/> keeps the icon on the module grid and is checked against the QR code when it is drawn.
/// <see cref="Percent"/> keeps the same share of the image whatever version the content needs, and is not checked against the QR code.
/// </para>
/// <para>
/// The default value is <c>Percent(10, 2)</c>.
/// </para>
/// </remarks>
public readonly record struct IconSize
{
    private const int DefaultSizePercent = 10;
    private const int DefaultBorderPixels = 2;

    // Zero in every field is Percent(10, 2), so default(IconSize) is the size an icon has when none is named.
    // _modules is 0 for a percentage. Then _border and _percent hold offsets from the two defaults.
    private readonly int _modules;
    private readonly int _border;
    private readonly int _percent;

    private IconSize(int modules, int border, int percent)
    {
        _modules = modules;
        _border = border;
        _percent = percent;
    }

    /// <summary>
    /// An icon sized in modules, so its edges fall on module edges.
    /// </summary>
    /// <remarks>
    /// Every module is a whole number of pixels unless the builder is told <c>WithFillCanvas</c>, so the icon's edges land on pixel edges.
    /// Whether the icon fits the QR code is checked when it is drawn, since the version is not known here.
    /// </remarks>
    /// <param name="size">The icon's side in modules, at least 1.</param>
    /// <param name="border">Width of the background-colored padding around the icon, in modules. 0 for none.</param>
    /// <param name="maxCoreOccupancyPercent">How much of the QR code's side, quiet zone excluded, the icon and its border may span, 1 to 100. Drawing throws when they span more.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a value is out of range.</exception>
    public static IconSize Modules(int size, int border = 1, int maxCoreOccupancyPercent = 30)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), size, "Icon size must be at least 1 module.");
        if (border < 0)
            throw new ArgumentOutOfRangeException(nameof(border), border, "Icon border must be 0 modules or more.");
        if (maxCoreOccupancyPercent is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxCoreOccupancyPercent), maxCoreOccupancyPercent, "Max core occupancy must be 1 to 100 percent.");

        return new IconSize(size, border, maxCoreOccupancyPercent);
    }

    /// <summary>
    /// An icon sized as a percentage of the symbol's side, quiet zone included.
    /// </summary>
    /// <remarks>
    /// The border is in pixels, so it does not shrink with the symbol, and on a symbol only a few pixels across it reaches past the drawing area.
    /// Nothing checks the size against the QR code. Keep it small and use <see cref="QREccLevel.H"/>.
    /// </remarks>
    /// <param name="sizePercent">The icon's side as a percentage of the symbol's side, 1 to 100.</param>
    /// <param name="borderPixels">Width of the background-colored padding around the icon, in pixels. 0 for none.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a value is out of range.</exception>
    public static IconSize Percent(int sizePercent = DefaultSizePercent, int borderPixels = DefaultBorderPixels)
    {
        if (sizePercent is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(sizePercent), sizePercent, "Icon size must be 1 to 100 percent.");
        if (borderPixels < 0)
            throw new ArgumentOutOfRangeException(nameof(borderPixels), borderPixels, "Icon border must be 0 pixels or more.");

        return new IconSize(0, borderPixels - DefaultBorderPixels, sizePercent - DefaultSizePercent);
    }

    internal bool IsModules => _modules != 0;

    internal int SizeModules => _modules;

    internal int BorderModules => _border;

    internal int MaxCoreOccupancyPercent => _percent;

    internal int SizePercent => _percent + DefaultSizePercent;

    internal int BorderPixels => _border + DefaultBorderPixels;

    /// <summary>
    /// The size in words, such as <c>7 modules, border 2 modules, at most 40 % of the core</c> or <c>15 %, border 4 px</c>.
    /// </summary>
    public override string ToString() => IsModules
        ? $"{SizeModules} modules, border {BorderModules} modules, at most {MaxCoreOccupancyPercent} % of the core"
        : $"{SizePercent} %, border {BorderPixels} px";
}
