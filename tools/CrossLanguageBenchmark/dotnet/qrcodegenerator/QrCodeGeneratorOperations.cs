using Net.Codecrete.QrCodeGenerator;

/// <summary>
/// QR Code generator for .NET's calls for each operation: Standard QR encode only, since it writes no other symbology and reads none.
/// </summary>
/// <remarks>
/// <c>QrCode.EncodeText</c>, the call the benchmark project's <c>Simple*</c> classes make, only calls <c>EncodeTextAdvanced</c>, picking the
/// version and raising the level where the version has room. So the CLI calls <c>EncodeTextAdvanced</c> itself, with the level kept and the
/// version as both bounds, every other option at its default.
/// </remarks>
internal static class QrCodeGeneratorOperations
{
    public static Operation Load(string op, string symbology, string input, string? ecc, string? version) => (op, symbology) switch
    {
        ("encode", "qr") => Encode(Protocol.ReadText(input), Level(ecc), int.Parse(version ?? throw new ArgumentException("encode needs --version."))),
        _ => throw new NotSupportedException($"{op} {symbology}"),
    };

    private static QrCode.Ecc Level(string? ecc) => ecc switch
    {
        "L" => QrCode.Ecc.Low,
        "M" => QrCode.Ecc.Medium,
        "Q" => QrCode.Ecc.Quartile,
        "H" => QrCode.Ecc.High,
        _ => throw new ArgumentException($"encode needs --ecc L, M, Q or H, not {ecc}."),
    };

    private static Operation Encode(string text, QrCode.Ecc level, int version) => new(
        () =>
        {
            var qr = QrCode.EncodeTextAdvanced(text, level, boostEcl: false, minVersion: version, maxVersion: version);
            return (ulong)qr.Size * 2 + (qr.GetModule(qr.Size / 2, qr.Size / 2) ? 1UL : 0);
        },
        () =>
        {
            try
            {
                var qr = QrCode.EncodeTextAdvanced(text, level, boostEcl: false, minVersion: version, maxVersion: version);
                return Protocol.Matrix(qr.Size, qr.Size, (row, col) => qr.GetModule(col, row));
            }
            catch (DataTooLongException)
            {
                return Protocol.Failed;
            }
        });
}
