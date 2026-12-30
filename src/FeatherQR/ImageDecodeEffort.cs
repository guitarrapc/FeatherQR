namespace FeatherQR;

/// <summary>
/// How much work an image decode spends on a symbol it does not find at once (<see cref="ImageDecodeOptions.Effort"/>).
/// </summary>
public enum ImageDecodeEffort
{
    /// <summary>
    /// The default, for an image read once and for many images.
    /// </summary>
    Standard = 0,

    /// <summary>
    /// For a caller that retries on the next frame, such as a camera. An image with no symbol in it, or one neither effort reads, usually returns sooner. A few symbols that only the stages left out read are missed. On their image, a read that stops at the first symbol usually takes longer than at <see cref="Standard"/>, where it reads.
    /// <see cref="QRCodeDecoder"/> leaves out the scan of the rows its strided finder search skipped, and the rule that reads a label in the dim part of an image whose other part is lit.
    /// <see cref="MicroQRCodeDecoder"/> and <see cref="RmQRCodeDecoder"/> end the search of a finder at a grid that lies on the symbol and does not read. A symbol damaged past what its error correction restores, which <see cref="Standard"/> sometimes reads through a grid a fraction of a module off, is missed.
    /// <see cref="SymbolDecoder"/> reads Micro QR and rMQR codes as their decoders do at this effort, and QR codes as at <see cref="Standard"/>: it would try each finder of a QR code it missed as a Micro QR and an rMQR code, which takes longer than the stages left out.
    /// </summary>
    Fast = 1,
}
