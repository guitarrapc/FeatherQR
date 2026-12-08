using CodeGlyphX;

/// <summary>
/// CodeGlyphX's calls for each operation. It encodes and decodes matrices of all three symbologies, and decodes images of Standard QR and
/// Micro QR. It reads rMQR only as a matrix, so rMQR image decode reports unsupported.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>encode: the encoders the benchmark project's <c>Simple*</c> classes call, pinned to the level and version. Micro QR has no text
/// entry that picks the mode, so the CLI picks the one a caller would for the payload: numeric, alphanumeric, or text in Latin-1 (UTF-8
/// for text Latin-1 cannot hold). rMQR's version numbers follow ISO/IEC 23941's order.</item>
/// <item>decode-matrix: the matrix decoders over a <c>BitMatrix</c> of the bare symbol. They leave the matrix as it is, so it is built once.</item>
/// <item>decode-image: the pixel decoders. They reject every pixel format narrower than 4 bytes, Gray8 included, so the grey plane is
/// expanded to RGBA once, before timing, as the benchmark project feeds them.</item>
/// </list>
/// </remarks>
internal static class CodeGlyphXOperations
{
    public static Operation Load(string op, string symbology, string input, string? ecc, string? version) => (op, symbology) switch
    {
        ("encode", "qr") => EncodeQR(Protocol.ReadText(input), Level(ecc), int.Parse(Required(version))),
        ("encode", "microqr") when Required(version) is ['M', var digit] => EncodeMicroQR(Protocol.ReadText(input), Level(ecc), digit - '0'),
        ("encode", "rmqr") => EncodeRmQR(Protocol.ReadText(input), Level(ecc), RmQRVersion(Required(version))),
        ("decode-matrix", "qr") => DecodeMatrixQR(ReadMatrix(input)),
        ("decode-matrix", "microqr") => DecodeMatrixMicroQR(ReadMatrix(input)),
        ("decode-matrix", "rmqr") => DecodeMatrixRmQR(ReadMatrix(input)),
        ("decode-image", "qr") => DecodeImageQR(ReadRgba(input)),
        ("decode-image", "microqr") => DecodeImageMicroQR(ReadRgba(input)),
        _ => throw new NotSupportedException($"{op} {symbology}"),
    };

    private static Operation EncodeQR(string text, QrErrorCorrectionLevel level, int version) => new(
        () => Fold(QrCodeEncoder.EncodeText(text, level, version, version).Modules),
        () => Encoded(() => QrCodeEncoder.EncodeText(text, level, version, version).Modules));

    private static Operation EncodeMicroQR(string text, QrErrorCorrectionLevel level, int version)
    {
        Func<MicroQrCode> encode = IsNumeric(text) ? () => MicroQrCodeEncoder.EncodeNumeric(text, level, version, version)
            : IsAlphanumeric(text) ? () => MicroQrCodeEncoder.EncodeAlphanumeric(text, level, version, version)
            : text.AsSpan().ContainsAnyExceptInRange('\0', 'ÿ') ? () => MicroQrCodeEncoder.EncodeText(text, QrTextEncoding.Utf8, level, version, version)
            : () => MicroQrCodeEncoder.EncodeText(text, QrTextEncoding.Latin1, level, version, version);
        return new(() => Fold(encode().Modules), () => Encoded(() => encode().Modules));
    }

    private static Operation EncodeRmQR(string text, QrErrorCorrectionLevel level, int version)
    {
        var options = new RmQrEncodingOptions { ErrorCorrectionLevel = level, MinimumVersion = version, MaximumVersion = version };
        return new(
            () => Fold(RmQrCodeEncoder.EncodeText(text, options).Modules),
            () => Encoded(() => RmQrCodeEncoder.EncodeText(text, options).Modules));
    }

    private static Operation DecodeMatrixQR(BitMatrix matrix) => new(
        () => QrDecoder.TryDecode(matrix, out var decoded) ? Protocol.Fold(decoded.Text) : 0,
        () => QrDecoder.TryDecode(matrix, out var decoded) ? Protocol.Decoded(decoded.Text) : Protocol.Failed);

    private static Operation DecodeMatrixMicroQR(BitMatrix matrix) => new(
        () => MicroQrDecoder.TryDecode(matrix, out var decoded) ? Protocol.Fold(decoded.Text) : 0,
        () => MicroQrDecoder.TryDecode(matrix, out var decoded) ? Protocol.Decoded(decoded.Text) : Protocol.Failed);

    private static Operation DecodeMatrixRmQR(BitMatrix matrix) => new(
        () => RmQrDecoder.TryDecode(matrix, out var decoded) ? Protocol.Fold(decoded.Text) : 0,
        () => RmQrDecoder.TryDecode(matrix, out var decoded) ? Protocol.Decoded(decoded.Text) : Protocol.Failed);

    private static Operation DecodeImageQR((byte[] Rgba, int Width, int Height) image) => new(
        () => QrDecoder.TryDecode(image.Rgba, image.Width, image.Height, image.Width * 4, PixelFormat.Rgba32, out var decoded) ? Protocol.Fold(decoded.Text) : 0,
        () => QrDecoder.TryDecode(image.Rgba, image.Width, image.Height, image.Width * 4, PixelFormat.Rgba32, out var decoded) ? Protocol.Decoded(decoded.Text) : Protocol.Failed);

    private static Operation DecodeImageMicroQR((byte[] Rgba, int Width, int Height) image) => new(
        () => MicroQrDecoder.TryDecode(image.Rgba, image.Width, image.Height, image.Width * 4, PixelFormat.Rgba32, out var decoded) ? Protocol.Fold(decoded.Text) : 0,
        () => MicroQrDecoder.TryDecode(image.Rgba, image.Width, image.Height, image.Width * 4, PixelFormat.Rgba32, out var decoded) ? Protocol.Decoded(decoded.Text) : Protocol.Failed);

    // The matrix size and its centre module, so the fold depends on the content.
    private static ulong Fold(BitMatrix modules) => (ulong)modules.Width * 2 + (modules[modules.Width / 2, modules.Height / 2] ? 1UL : 0);

    private static string Encoded(Func<BitMatrix> encode)
    {
        try
        {
            var modules = encode();
            return Protocol.Matrix(modules.Width, modules.Height, (row, col) => modules[col, row]);
        }
        catch (ArgumentException)
        {
            // The encoders refuse content they cannot hold with an argument exception.
            return Protocol.Failed;
        }
    }

    /// <summary>A bare symbol, one pixel per module: 0 (dark) becomes a set module.</summary>
    private static BitMatrix ReadMatrix(string path)
    {
        var (pixels, width, height) = Pgm.Read(path);
        var matrix = new BitMatrix(width, height);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                matrix.Set(x, y, pixels[y * width + x] < 128);
        }
        return matrix;
    }

    private static (byte[] Rgba, int Width, int Height) ReadRgba(string path)
    {
        var (grey, width, height) = Pgm.Read(path);
        var rgba = new byte[grey.Length * 4];
        for (var i = 0; i < grey.Length; i++)
        {
            rgba[i * 4] = rgba[i * 4 + 1] = rgba[i * 4 + 2] = grey[i];
            rgba[i * 4 + 3] = 255;
        }
        return (rgba, width, height);
    }

    private static bool IsNumeric(string text) => !text.AsSpan().ContainsAnyExceptInRange('0', '9');

    private static bool IsAlphanumeric(string text) => text.AsSpan().IndexOfAnyExcept("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:") < 0;

    // ISO/IEC 23941's order of rMQR sizes, which CodeGlyphX numbers from 1.
    private static readonly string[] RmQRSizes =
    [
        "R7x43", "R7x59", "R7x77", "R7x99", "R7x139", "R9x43", "R9x59", "R9x77", "R9x99", "R9x139", "R11x27",
        "R11x43", "R11x59", "R11x77", "R11x99", "R11x139", "R13x27", "R13x43", "R13x59", "R13x77", "R13x99", "R13x139",
        "R15x43", "R15x59", "R15x77", "R15x99", "R15x139", "R17x43", "R17x59", "R17x77", "R17x99", "R17x139",
    ];

    private static int RmQRVersion(string version) => Array.IndexOf(RmQRSizes, version) is var index and >= 0
        ? index + 1
        : throw new ArgumentException($"unknown rMQR version {version}");

    private static QrErrorCorrectionLevel Level(string? ecc) => Enum.Parse<QrErrorCorrectionLevel>(ecc ?? throw new ArgumentException("encode needs --ecc."));

    private static string Required(string? version) => version ?? throw new ArgumentException("encode needs --version.");
}
