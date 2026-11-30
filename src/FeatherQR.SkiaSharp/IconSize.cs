namespace FeatherQR.SkiaSharp;

/// <summary>
/// How large an icon and its border are, in modules or as a percentage of the symbol.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Modules"/> keeps the icon on the module grid.
/// <see cref="Percent"/> keeps the same share of the image whatever version the content needs.
/// Both are checked against the QR code when the icon is drawn, and drawing throws when the icon spans more of it than the size allows.
/// The limit keeps a mistake from drawing a symbol no reader can read. It does not promise that the symbol reads, which also follows the error correction level and the icon.
/// </para>
/// <para>
/// The default value is <c>Percent(10, 2, 30)</c>.
/// </para>
/// </remarks>
public readonly record struct IconSize
{
    private const int DefaultSizePercent = 10;
    private const int DefaultBorderPixels = 2;
    private const int DefaultMaxCoreOccupancyPercent = 30;

    // Zero in every field is Percent(10, 2, 30), so default(IconSize) is the size an icon has when none is named.
    // _modules is 0 for a percentage. Then _border and _percent hold offsets from their defaults. _maxCoreOccupancy always does.
    private readonly int _modules;
    private readonly int _border;
    private readonly int _percent;
    private readonly int _maxCoreOccupancy;

    private IconSize(int modules, int border, int percent, int maxCoreOccupancyPercent)
    {
        _modules = modules;
        _border = border;
        _percent = percent;
        _maxCoreOccupancy = maxCoreOccupancyPercent - DefaultMaxCoreOccupancyPercent;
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
    public static IconSize Modules(int size, int border = 1, int maxCoreOccupancyPercent = DefaultMaxCoreOccupancyPercent)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), size, "Icon size must be at least 1 module.");
        if (border < 0)
            throw new ArgumentOutOfRangeException(nameof(border), border, "Icon border must be 0 modules or more.");
        if (maxCoreOccupancyPercent is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxCoreOccupancyPercent), maxCoreOccupancyPercent, "Max core occupancy must be 1 to 100 percent.");

        return new IconSize(size, border, 0, maxCoreOccupancyPercent);
    }

    /// <summary>
    /// An icon sized as a percentage of the symbol's side, quiet zone included.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The border is in pixels, so it does not shrink with the symbol, and on a symbol only a few pixels across it reaches past the drawing area.
    /// </para>
    /// <para>
    /// The percentage counts the quiet zone and the limit does not, so the largest percentage that passes follows the version: with the default limit and a quiet zone of 4, 21 on version 1 and 28 on version 40. A percentage up to 21 passes on every version.
    /// Whether the icon fits the QR code is checked when it is drawn, since the version is not known here. The border is not counted.
    /// </para>
    /// </remarks>
    /// <param name="sizePercent">The icon's side as a percentage of the symbol's side, 1 to 100.</param>
    /// <param name="borderPixels">Width of the background-colored padding around the icon, in pixels. 0 for none.</param>
    /// <param name="maxCoreOccupancyPercent">How much of the QR code's side, quiet zone excluded, the icon may span, 1 to 100. Drawing throws when it spans more. 100 lets the icon cover the whole QR code inside its quiet zone.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a value is out of range.</exception>
    public static IconSize Percent(int sizePercent = DefaultSizePercent, int borderPixels = DefaultBorderPixels, int maxCoreOccupancyPercent = DefaultMaxCoreOccupancyPercent)
    {
        if (sizePercent is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(sizePercent), sizePercent, "Icon size must be 1 to 100 percent.");
        if (borderPixels < 0)
            throw new ArgumentOutOfRangeException(nameof(borderPixels), borderPixels, "Icon border must be 0 pixels or more.");
        if (maxCoreOccupancyPercent is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(maxCoreOccupancyPercent), maxCoreOccupancyPercent, "Max core occupancy must be 1 to 100 percent.");

        return new IconSize(0, borderPixels - DefaultBorderPixels, sizePercent - DefaultSizePercent, maxCoreOccupancyPercent);
    }

    internal bool IsModules => _modules != 0;

    internal int SizeModules => _modules;

    internal int BorderModules => _border;

    internal int MaxCoreOccupancyPercent => _maxCoreOccupancy + DefaultMaxCoreOccupancyPercent;

    internal int SizePercent => _percent + DefaultSizePercent;

    internal int BorderPixels => _border + DefaultBorderPixels;

    /// <summary>
    /// The size in words, such as <c>7 modules, border 2 modules, at most 40 % of the core</c> or <c>15 %, border 4 px, at most 30 % of the core</c>.
    /// </summary>
    public override string ToString() => IsModules
        ? $"{SizeModules} modules, border {BorderModules} modules, at most {MaxCoreOccupancyPercent} % of the core"
        : $"{SizePercent} %, border {BorderPixels} px, at most {MaxCoreOccupancyPercent} % of the core";
}
