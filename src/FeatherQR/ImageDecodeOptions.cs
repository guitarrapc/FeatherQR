namespace FeatherQR;

/// <summary>
/// Optional settings for the image decoders.
/// <c>default</c> is the complete default configuration, the decode of a call that passes none, so set only what you need: <c>new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast }</c>.
/// </summary>
/// <remarks>
/// A plain value a caller may assign to and copy with <c>with</c>, as the generator options are. Each setting's zero is the decode of a call that passes no options.
/// </remarks>
public record struct ImageDecodeOptions
{
    private ImageDecodeEffort _effort;

    /// <summary>The default configuration, identical to <c>default</c>.</summary>
    public static ImageDecodeOptions Default => default;

    /// <summary>
    /// How much work the decode spends on a symbol it does not find at once. Defaults to <see cref="ImageDecodeEffort.Standard"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not a defined <see cref="ImageDecodeEffort"/>.</exception>
    public ImageDecodeEffort Effort
    {
        readonly get => _effort;
        set
        {
            if (value is not (ImageDecodeEffort.Standard or ImageDecodeEffort.Fast))
                throw new ArgumentOutOfRangeException(nameof(Effort), $"Effort must be Standard or Fast, but was {value}");
            _effort = value;
        }
    }
}
