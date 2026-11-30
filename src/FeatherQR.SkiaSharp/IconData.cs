using SkiaSharp;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// The logo or image drawn at the center of a QR code, and its size.
/// </summary>
/// <remarks>
/// The icon covers modules, so the QR code relies on error correction to stay readable.
/// Use the highest error correction level (<see cref="QREccLevel.H"/>) and keep the icon small.
/// A size in modules is checked against the QR code when it is drawn. A size given as a percentage of the symbol is not. See <see cref="IconSize"/>.
/// <para>
/// Equality compares <see cref="Size"/> by value and <see cref="Icon"/> by reference, so two instances built from the same <see cref="SKBitmap"/> through separate <see cref="FromImage(SKBitmap, IconSize)"/> calls are not equal.
/// <see cref="IconShape"/> is an open extension point wrapping an <see cref="SKBitmap"/>, neither of which defines value equality, so there is nothing to compare element-wise the way <see cref="GradientOptions"/> compares its colours.
/// </para>
/// </remarks>
public sealed record class IconData
{
    /// <summary>
    /// Creates an icon whose members are set through an object initializer.
    /// </summary>
    /// <remarks>
    /// Declared rather than left implicit, because declaring the constructor below would otherwise remove it and break every <c>new IconData { … }</c> call site.
    /// </remarks>
    public IconData()
    {
    }

    /// <summary>
    /// Creates an icon without an object initializer, for consumers whose language version predates C# 9.
    /// </summary>
    /// <remarks>
    /// The same as <c>new IconData { Icon = icon, Size = size }</c>.
    /// This exists because <c>init</c> accessors are unassignable before C# 9, and .NET Framework and netstandard2.0 projects default to C# 7.3 while netstandard2.1 defaults to C# 8.0. Without it <see cref="FromImage(SKBitmap, IconSize)"/> is the only route, and it hardcodes <see cref="ImageIconShape"/>, so <see cref="ImageTextIconShape"/> and any caller-written <see cref="IconShape"/> would be unreachable there.
    /// </remarks>
    /// <param name="icon">See <see cref="Icon"/>.</param>
    /// <param name="size">See <see cref="Size"/>. <c>IconSize.Percent(10, 2)</c> when omitted.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="icon"/> is <see langword="null"/>.</exception>
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public IconData(IconShape icon, IconSize size = default)
    {
        // Guarded here and not on the property, because this constructor is reached from
        // language versions with no nullable analysis, where passing null compiles silently
        // and then renders a symbol with no icon at all.
        Icon = icon ?? throw new ArgumentNullException(nameof(icon));
        Size = size;
    }

    /// <summary>
    /// What to draw at the center.
    /// </summary>
    public required IconShape Icon { get; init; }

    /// <summary>
    /// How large the icon and its border are. <c>IconSize.Percent(10, 2)</c> when not set.
    /// </summary>
    public IconSize Size { get; init; }

    /// <summary>
    /// Creates an icon that draws an image.
    /// </summary>
    /// <param name="image">The image to draw. The caller keeps ownership of it.</param>
    /// <param name="size">How large the icon and its border are, from <see cref="IconSize.Modules"/> or <see cref="IconSize.Percent"/>. <c>IconSize.Percent(10, 2)</c> when omitted.</param>
    public static IconData FromImage(SKBitmap image, IconSize size = default)
    {
        return new IconData
        {
            Icon = new ImageIconShape(image),
            Size = size,
        };
    }
}
