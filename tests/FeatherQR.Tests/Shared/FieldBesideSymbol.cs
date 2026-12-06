namespace FeatherQR.Tests;

/// <summary>The side of a symbol a field lies on. The finder the tests ask about is at the symbol's top left, so left and top are that finder's own sides.</summary>
public enum FieldSide
{
    Right,
    Bottom,
    Left,
    Top,
}

/// <summary>
/// A square symbol with a field of alternating modules on one side, as wide as the symbol and <see cref="Length"/> modules long, a number of light modules from its edge.
/// Every half-module step of a walk through the field is about half dark, as a symbol's modules are, and the field outruns the length Micro QR's decoder asks about.
/// </summary>
internal static class FieldBesideSymbol
{
    public const int Length = 20;

    /// <summary>The grid's modules, its size, and where the symbol's top left module lies in it.</summary>
    public static (Func<int, int, bool> IsDark, int Columns, int Rows, int SymbolColumn, int SymbolRow) Compose(Func<int, int, bool> symbol, int size, FieldSide side, int gap)
    {
        var pad = gap + Length;
        static bool Alternating(int row, int col) => ((row + col) & 1) == 0;
        return side switch
        {
            FieldSide.Right => ((row, col) => col < size ? symbol(row, col) : col >= size + gap && Alternating(row, col), size + pad, size, 0, 0),
            FieldSide.Bottom => ((row, col) => row < size ? symbol(row, col) : row >= size + gap && Alternating(row, col), size, size + pad, 0, 0),
            FieldSide.Left => ((row, col) => col >= pad ? symbol(row, col - pad) : col < Length && Alternating(row, col), size + pad, size, pad, 0),
            FieldSide.Top => ((row, col) => row >= pad ? symbol(row - pad, col) : row < Length && Alternating(row, col), size, size + pad, 0, pad),
            _ => throw new ArgumentOutOfRangeException(nameof(side)),
        };
    }
}
