using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.QrCode.Internal;

/// <summary>
/// ZXing.Net's calls for each operation, the Java ZXing CLI's (ZxingCli.java) in C#: against it, the runtime is the difference.
/// ZXing.Net reads and writes neither Micro QR nor rMQR.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>encode: <c>Encoder.encode</c> to the module matrix, the encoder behind <c>QRCodeWriter</c> without its scaling to pixels, pinned to
/// the level and version. Text ISO-8859-1 cannot hold goes as UTF-8 with an ECI, as a caller sets it.</item>
/// <item>decode-matrix: <c>Decoder.decode</c> over a <c>BitMatrix</c> of the bare symbol. Each call decodes its own copy, as the Java CLI's
/// does, since ZXing unmasks the matrix it is given in place.</item>
/// <item>decode-image: <c>QRCodeReader</c> over the grey pixels as a luminance plane through <c>HybridBinarizer</c>, with no hints.</item>
/// </list>
/// </remarks>
internal static class ZXingNetOperations
{
    public static Operation Load(string op, string symbology, string input, string? ecc, string? version)
    {
        if (symbology != "qr")
            throw new NotSupportedException(symbology);
        return op switch
        {
            "encode" => Encode(Protocol.ReadText(input), Level(ecc), int.Parse(version ?? throw new ArgumentException("encode needs --version."))),
            "decode-matrix" => DecodeMatrix(Pgm.Read(input)),
            "decode-image" => DecodeImage(Pgm.Read(input)),
            _ => throw new NotSupportedException(op),
        };
    }

    private static ErrorCorrectionLevel Level(string? ecc) => ecc switch
    {
        "L" => ErrorCorrectionLevel.L,
        "M" => ErrorCorrectionLevel.M,
        "Q" => ErrorCorrectionLevel.Q,
        "H" => ErrorCorrectionLevel.H,
        _ => throw new ArgumentException($"encode needs --ecc L, M, Q or H, not {ecc}."),
    };

    private static Operation Encode(string text, ErrorCorrectionLevel level, int version)
    {
        var hints = new Dictionary<EncodeHintType, object> { [EncodeHintType.QR_VERSION] = version };
        if (text.AsSpan().ContainsAnyExceptInRange('\0', 'ÿ'))
            hints[EncodeHintType.CHARACTER_SET] = "UTF-8";
        return new(
            () =>
            {
                var matrix = Encoder.encode(text, level, hints).Matrix;
                return (ulong)matrix.Width * 2 + (ulong)matrix[matrix.Width / 2, matrix.Height / 2];
            },
            () =>
            {
                try
                {
                    var matrix = Encoder.encode(text, level, hints).Matrix;
                    return Protocol.Matrix(matrix.Width, matrix.Height, (row, col) => matrix[col, row] == 1);
                }
                catch (WriterException)
                {
                    return Protocol.Failed;
                }
            });
    }

    private static Operation DecodeMatrix((byte[] Pixels, int Width, int Height) pgm)
    {
        var bits = new BitMatrix(pgm.Width, pgm.Height);
        for (var y = 0; y < pgm.Height; y++)
        {
            for (var x = 0; x < pgm.Width; x++)
                bits[x, y] = pgm.Pixels[y * pgm.Width + x] < 128;
        }
        var decoder = new Decoder();
        return new(
            () => Protocol.Fold(decoder.decode((BitMatrix)bits.Clone(), null)?.Text),
            () => decoder.decode((BitMatrix)bits.Clone(), null) is { } result ? Protocol.Decoded(result.Text) : Protocol.Failed);
    }

    private static Operation DecodeImage((byte[] Pixels, int Width, int Height) pgm)
    {
        var (pixels, width, height) = pgm;
        var reader = new QRCodeReader();
        return new(
            () => Protocol.Fold(Read()?.Text),
            () => Read() is { } result ? Protocol.Decoded(result.Text) : Protocol.Failed);

        Result? Read() => reader.decode(new BinaryBitmap(new HybridBinarizer(new PlanarYUVLuminanceSource(pixels, width, height, 0, 0, width, height, false))));
    }
}
