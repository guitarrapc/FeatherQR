namespace FeatherQR;

/// <summary>
/// How much work an image decode spends on a symbol it does not find at once (<see cref="ImageDecodeOptions.Effort"/>).
/// </summary>
public enum ImageDecodeEffort
{
    /// <summary>
    /// Every stage the decoder has. For an image read once, and for many images.
    /// </summary>
    Standard = 0,

    /// <summary>
    /// For a caller that retries on the next frame, such as a camera: an image with no symbol in it, or one the decoder fails on, returns sooner, and a few symbols that only the stages left out read are missed.
    /// Standard QR leaves out the scan of the rows its strided finder search skipped, and the rule that reads a label in the dim part of an image whose other part is lit. Micro QR and rMQR read as at <see cref="Standard"/>.
    /// </summary>
    Fast = 1,
}
