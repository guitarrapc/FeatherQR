using SkiaSharp;

namespace FeatherQR.SkiaSharp;

/// <summary>
/// Gradient configuration for symbol rendering.
/// </summary>
/// <remarks>
/// A linear gradient across the symbol. Constructor inputs are copied and exposed as read-only spans.
/// Only <see cref="Direction"/> supports <c>with</c>. Set colors and stops together through the constructor to validate their lengths.
/// </remarks>
public sealed record class GradientOptions
{
    private readonly SKColor[] _colors;
    private readonly float[] _colorPositions;

    /// <summary>
    /// A ready-made gradient: dark orange to firebrick, running from the top-left corner to the bottom-right.
    /// Use it when you want a gradient without choosing colors.
    /// </summary>
    public static readonly GradientOptions Default = new([SKColors.DarkOrange, SKColors.Firebrick], GradientDirection.TopLeftToBottomRight);

    /// <summary>
    /// Both spans are copied, so the caller keeps ownership of whatever it passed.
    /// </summary>
    /// <remarks>
    /// The parameters take the same shapes <see cref="Colors"/> and <see cref="ColorPositions"/> hand back, so an existing gradient can be rebuilt with one change and nothing else translated:
    /// <code>
    /// var recolored = new GradientOptions([SKColors.Red, SKColors.Blue], options.Direction, options.ColorPositions);
    /// </code>
    /// An array converts implicitly, so <c>new GradientOptions(myColors)</c> still works.
    /// </remarks>
    /// <param name="colors">Gradient colors. At least 2 are required.</param>
    /// <param name="direction">Gradient direction.</param>
    /// <param name="colorPositions">Color stop positions, each 0.0 to 1.0 and none below the one before it. Leave it empty to distribute the colors evenly.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="colors"/> has fewer than 2 elements, or when <paramref name="colorPositions"/> is non-empty and of a different length, or has a position below the one before it.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="direction"/> is not one of the defined directions, or <paramref name="colorPositions"/> has a position outside 0.0 to 1.0 or that is not a number.</exception>
    public GradientOptions(ReadOnlySpan<SKColor> colors, GradientDirection direction = GradientDirection.LeftToRight, ReadOnlySpan<float> colorPositions = default)
    {
        if (colors.Length < 2)
            throw new ArgumentException("At least 2 colors are required for gradient", nameof(colors));
        if (!colorPositions.IsEmpty && colorPositions.Length != colors.Length)
            throw new ArgumentException("Color positions length must match colors length", nameof(colorPositions));
        for (var i = 0; i < colorPositions.Length; i++)
        {
            // Negated range, so NaN is refused too. Skia would otherwise draw a gradient the stops do not describe.
            if (colorPositions[i] is not (>= 0f and <= 1f))
                throw new ArgumentOutOfRangeException(nameof(colorPositions), $"Color position {i} must be 0.0 to 1.0, but was {colorPositions[i]}");
            if (i > 0 && colorPositions[i] < colorPositions[i - 1])
                throw new ArgumentException($"Color positions must ascend, but position {i} ({colorPositions[i]}) is below position {i - 1} ({colorPositions[i - 1]})", nameof(colorPositions));
        }
        ThrowIfUndefined(direction, nameof(direction));

        _colors = colors.ToArray();
        _colorPositions = colorPositions.IsEmpty ? [] : colorPositions.ToArray();
        _direction = direction;
    }

    /// <summary>
    /// Gradient colors, in flow order.
    /// </summary>
    /// <remarks>
    /// At least 2 colors.
    /// The gradient flows from the first color to the last in the direction given by <see cref="Direction"/>.
    /// </remarks>
    // "Immutable through its API", not "immutable": MemoryMarshal and reflection both
    // reach the array.
    // System.Text.Json cannot serialize a span getter. A converter would add a
    // System.Text.Json dependency to the netstandard builds, and SKColor serializes as
    // {Alpha,Red,Green,Blue}, so a caller persisting a gradient wants its own DTO anyway.
    public ReadOnlySpan<SKColor> Colors => _colors;

    /// <summary>
    /// The gradient direction.
    /// </summary>
    /// <remarks>
    /// Determines the start and end points of the gradient across the symbol area.
    /// This is the member a <c>with</c> expression varies. The colours are chosen at construction.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not one of the defined directions.</exception>
    public GradientDirection Direction
    {
        get => _direction;
        init
        {
            ThrowIfUndefined(value, nameof(Direction));
            _direction = value;
        }
    }

    private readonly GradientDirection _direction;

    internal static bool IsDefined(GradientDirection direction) => direction is >= GradientDirection.None and <= GradientDirection.BottomRightToTopLeft;

    private static void ThrowIfUndefined(GradientDirection direction, string paramName)
    {
        if (!IsDefined(direction))
            throw new ArgumentOutOfRangeException(paramName, $"Gradient direction {(int)direction} is not one of the nine defined.");
    }

    /// <summary>
    /// Color stops (0.0 to 1.0), or empty when the colors are evenly distributed.
    /// </summary>
    /// <remarks>
    /// When non-empty the length matches <see cref="Colors"/>, and each value is 0.0 (start) to 1.0 (end), none below the one before it: <c>[0.0f, 0.3f, 1.0f]</c> for three colors.
    /// </remarks>
    public ReadOnlySpan<float> ColorPositions => _colorPositions;

    // No WithColors wither: `new GradientOptions(colors, o.Direction, o.ColorPositions)`
    // says the same thing, and a colour count the stops cannot match throws either way.
    // Add one when a caller asks.

    // The Skia shader factory takes arrays, and these are the copies nobody else holds.
    internal SKColor[] ColorArray => _colors;
    internal float[]? ColorPositionArray => _colorPositions.Length == 0 ? null : _colorPositions;

    /// <inheritdoc/>
    public bool Equals(GradientOptions? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Direction == other.Direction
            && _colors.AsSpan().SequenceEqual(other._colors)
            && _colorPositions.AsSpan().SequenceEqual(other._colorPositions);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        // Arrays hash by reference, so the elements are folded in by hand. Two gradients
        // that compare equal have to hash equal. FNV-1a, because System.HashCode is not
        // available on every target framework here.
        unchecked
        {
            var hash = (int)2166136261;
            hash = (hash ^ (int)Direction) * 16777619;
            foreach (var color in _colors)
                hash = (hash ^ (int)(uint)color) * 16777619;
            foreach (var position in _colorPositions)
                hash = (hash ^ position.GetHashCode()) * 16777619;
            return hash;
        }
    }

    /// <summary>
    /// The record printer, written by hand: the generated one would print a <see cref="ReadOnlySpan{T}"/> member as its type name, and would have to compile against a ref struct on every target framework.
    /// </summary>
#pragma warning disable IDE0051 // the generated ToString calls it, but the analyzer does not see that
    private bool PrintMembers(System.Text.StringBuilder builder)
    {
        // Append(Direction) binds to Append(object) and boxes the enum. No numeric overload
        // accepts one, and ToString() is what the generated printer would have called anyway.
        builder.Append(_colors.Length).Append(" colors, Direction = ").Append(Direction.ToString());
        if (_colorPositions.Length != 0)
            builder.Append(", ").Append(_colorPositions.Length).Append(" stops");
        return true;
    }
#pragma warning restore IDE0051
}

/// <summary>
/// Defines the direction of gradient flow for symbol rendering.
/// </summary>
/// <remarks>
/// <para>
/// Linear gradients flow in a straight line across the entire symbol area.
/// The direction determines the start and end points of the gradient.
/// </para>
/// <para>
/// <b>Common Use Cases:</b>
/// </para>
/// <list type="bullet">
/// <item><description><see cref="LeftToRight"/> or <see cref="TopToBottom"/>: Simple horizontal/vertical gradients</description></item>
/// <item><description><see cref="TopLeftToBottomRight"/>: Diagonal gradients for dynamic appearance</description></item>
/// <item><description><see cref="None"/>: Use when solid color is desired (disables gradient)</description></item>
/// </list>
/// </remarks>
public enum GradientDirection
{
    /// <summary>
    /// No gradient.
    /// Use solid color specified in symbol rendering options.
    /// However, if solid is required, it's better to omit gradient options entirely.
    /// </summary>
    None = 0,
    /// <summary>
    /// Gradient flows from left edge to right edge horizontally.
    /// </summary>
    LeftToRight,
    /// <summary>
    /// Gradient flows from right edge to left edge horizontally.
    /// </summary>
    RightToLeft,
    /// <summary>
    /// Gradient flows from top edge to bottom edge vertically.
    /// </summary>
    TopToBottom,
    /// <summary>
    /// Gradient flows from bottom edge to top edge vertically.
    /// </summary>
    BottomToTop,
    /// <summary>
    /// Gradient flows diagonally from top-left corner to bottom-right corner.
    /// </summary>
    TopLeftToBottomRight,
    /// <summary>
    /// Gradient flows diagonally from top-right corner to bottom-left corner.
    /// </summary>
    TopRightToBottomLeft,
    /// <summary>
    /// Gradient flows diagonally from bottom-left corner to top-right corner.
    /// </summary>
    BottomLeftToTopRight,
    /// <summary>
    /// Gradient flows diagonally from bottom-right corner to top-left corner.
    /// </summary>
    BottomRightToTopLeft,
}
