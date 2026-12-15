using SkiaSharp;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Where an icon and its border land inside a QR code, in the coordinates of the area the QR code was drawn into.
/// </summary>
/// <remarks>
/// Returned by <see cref="SymbolRenderer.GetIconRectangles"/>. An <see cref="IconShape"/> receives the same two rectangles when it draws.
/// </remarks>
public readonly record struct IconRects
{
    internal IconRects(SKRect icon, SKRect border)
    {
        Icon = icon;
        Border = border;
    }

    /// <summary>The icon itself.</summary>
    public SKRect Icon { get; }

    /// <summary>The icon with its border around it. Equal to <see cref="Icon"/> when the border is zero.</summary>
    public SKRect Border { get; }

    /// <summary>
    /// Splits the value into its two rectangles, for <c>var (iconRect, borderRect) = rects</c>.
    /// </summary>
    /// <param name="icon">The icon itself.</param>
    /// <param name="border">The icon with its border around it.</param>
    public void Deconstruct(out SKRect icon, out SKRect border)
    {
        icon = Icon;
        border = Border;
    }
}
