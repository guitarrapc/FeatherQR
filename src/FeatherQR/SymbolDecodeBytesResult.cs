namespace FeatherQR;

/// <summary>
/// One symbol of any symbology read from an image: which symbology, its bytes and where it sits, and that symbology's own result.
/// </summary>
/// <remarks>
/// Only the property of the symbology read holds a result. The other two are default, and their <c>Success</c> is <c>false</c>.
/// </remarks>
public readonly record struct SymbolDecodeBytesResult
{
    /// <summary>Narrows a bytes decode's result, whose text holds one byte a char.</summary>
    internal SymbolDecodeBytesResult(in SymbolDecodeResult read)
    {
        Symbology = read.Symbology;
        switch (read.Symbology)
        {
            case Symbology.StandardQR:
                StandardQR = new QRCodeDecodeBytesResult(read.StandardQR);
                break;
            case Symbology.MicroQR:
                MicroQR = new MicroQRCodeDecodeBytesResult(read.MicroQR);
                break;
            default:
                RmQR = new RmQRCodeDecodeBytesResult(read.RmQR);
                break;
        }
    }

    /// <summary>The symbology of the symbol read.</summary>
    public Symbology Symbology { get; }

    /// <summary>The decoded bytes. <c>null</c> in a default value, which no read returns.</summary>
    public byte[] Bytes => Symbology switch
    {
        Symbology.StandardQR => StandardQR.Bytes,
        Symbology.MicroQR => MicroQR.Bytes,
        _ => RmQR.Bytes,
    };

    /// <summary>Where the symbol sits in the image, as its symbology's result gives it.</summary>
    public SymbolCorners Corners => Symbology switch
    {
        Symbology.StandardQR => StandardQR.Info.Corners,
        Symbology.MicroQR => MicroQR.Info.Corners,
        _ => RmQR.Info.Corners,
    };

    /// <summary>Whether a symbol was read. <c>false</c> for a default value.</summary>
    public bool Success => Symbology switch
    {
        Symbology.StandardQR => StandardQR.Success,
        Symbology.MicroQR => MicroQR.Success,
        _ => RmQR.Success,
    };

    /// <summary>The Standard QR code read when <see cref="Symbology"/> is <see cref="Symbology.StandardQR"/>, and a default result otherwise.</summary>
    public QRCodeDecodeBytesResult StandardQR { get; }

    /// <summary>The Micro QR code read when <see cref="Symbology"/> is <see cref="Symbology.MicroQR"/>, and a default result otherwise.</summary>
    public MicroQRCodeDecodeBytesResult MicroQR { get; }

    /// <summary>The rMQR code read when <see cref="Symbology"/> is <see cref="Symbology.RmQR"/>, and a default result otherwise.</summary>
    public RmQRCodeDecodeBytesResult RmQR { get; }

    /// <summary>Writes into <paramref name="destination"/> the symbols at the start of <paramref name="read"/>, up to the first default one, and returns how many.</summary>
    internal static int Narrow(ReadOnlySpan<SymbolDecodeResult> read, Span<SymbolDecodeBytesResult> destination)
    {
        var count = 0;
        while (count < read.Length && read[count].Text is not null)
        {
            destination[count] = new SymbolDecodeBytesResult(read[count]);
            count++;
        }
        return count;
    }
}
