using QRCoder;
using QRCoder.Exceptions;

/// <summary>
/// QRCoder's calls for each operation: Standard QR and Micro QR encode. QRCoder reads no symbol, so both decodes report unsupported.
/// </summary>
/// <remarks>
/// The static generators the benchmark project's <c>Simple*</c> classes call, pinned to the level and version, with QRCoder's default text
/// handling. Each call disposes its data object, as QRCoder's README does with <c>using</c>. The matrix includes QRCoder's quiet zone.
/// </remarks>
internal static class QRCoderOperations
{
    public static Operation Load(string op, string symbology, string input, string? ecc, string? version) => (op, symbology) switch
    {
        ("encode", "qr") => EncodeQR(Protocol.ReadText(input), Level(ecc), int.Parse(Required(version))),
        // QRCoder numbers M1 to M4 as -1 to -4.
        ("encode", "microqr") when Required(version) is ['M', var digit] => EncodeMicroQR(Protocol.ReadText(input), Level(ecc), -(digit - '0')),
        _ => throw new NotSupportedException($"{op} {symbology}"),
    };

    private static Operation EncodeQR(string text, QRCodeGenerator.ECCLevel level, int version) => new(
        () =>
        {
            using var data = QRCodeGenerator.GenerateQrCode(text, level, requestedVersion: version);
            return Fold(data);
        },
        () =>
        {
            try
            {
                using var data = QRCodeGenerator.GenerateQrCode(text, level, requestedVersion: version);
                return Matrix(data);
            }
            catch (DataTooLongException)
            {
                return Protocol.Failed;
            }
        });

    private static Operation EncodeMicroQR(string text, QRCodeGenerator.ECCLevel level, int version) => new(
        () =>
        {
            using var data = QRCodeGenerator.GenerateMicroQrCode(text, level, version);
            return Fold(data);
        },
        () =>
        {
            try
            {
                using var data = QRCodeGenerator.GenerateMicroQrCode(text, level, version);
                return Matrix(data);
            }
            catch (DataTooLongException)
            {
                return Protocol.Failed;
            }
        });

    private static ulong Fold(QRCodeData data)
    {
        var rows = data.ModuleMatrix;
        return (ulong)rows.Count * 2 + (rows[rows.Count / 2][rows.Count / 2] ? 1UL : 0);
    }

    private static string Matrix(QRCodeData data)
    {
        var rows = data.ModuleMatrix;
        return Protocol.Matrix(rows[0].Length, rows.Count, (row, col) => rows[row][col]);
    }

    private static QRCodeGenerator.ECCLevel Level(string? ecc) => Enum.Parse<QRCodeGenerator.ECCLevel>(ecc ?? throw new ArgumentException("encode needs --ecc."));

    private static string Required(string? version) => version ?? throw new ArgumentException("encode needs --version.");
}
