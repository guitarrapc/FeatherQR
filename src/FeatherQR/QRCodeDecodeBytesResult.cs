using FeatherQR.Internals.BinaryDecoders;

namespace FeatherQR;

/// <summary>
/// One QR code read from an image: its bytes, and what the decode found.
/// </summary>
/// <remarks>
/// The reads for the bytes of several symbols return these, and only for the symbols they read.
/// Equality compares <see cref="Bytes"/> by reference, so two reads of one symbol are not equal.
/// </remarks>
public readonly record struct QRCodeDecodeBytesResult
{
    /// <summary>Narrows a bytes decode's result, whose text holds one byte a char.</summary>
    internal QRCodeDecodeBytesResult(in QRCodeDecodeResult read)
    {
        Bytes = PayloadOutput.ToArray(read.Text.AsSpan());
        Info = read.Info;
    }

    /// <summary>The decoded bytes, as <c>TryDecodeBytes</c> reads them. <c>null</c> in a default value, which no read returns.</summary>
    public byte[] Bytes { get; }

    /// <summary>What the read found: version, level, mask and corrections, and where the symbol sits in the image.</summary>
    public QRCodeDecodeInfo Info { get; }

    /// <summary>
    /// Whether a QR code was read. <c>false</c> for a default value.
    /// </summary>
    // A default value's status is 0, which is Success, so its missing bytes are what tell it apart
    public bool Success => Bytes is not null && Info.Status == DecodeStatus.Success;

    /// <summary>Writes into <paramref name="destination"/> the symbols at the start of <paramref name="read"/>, up to the first default one, and returns how many.</summary>
    internal static int Narrow(ReadOnlySpan<QRCodeDecodeResult> read, Span<QRCodeDecodeBytesResult> destination)
    {
        var count = 0;
        while (count < read.Length && read[count].Text is not null)
        {
            destination[count] = new QRCodeDecodeBytesResult(read[count]);
            count++;
        }
        return count;
    }
}
