using FeatherQR.Internals;
using FeatherQR.Internals.BinaryEncoders;
using FeatherQR.Internals.MicroQR;
using SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The last data codeword of M1 and M3 is four bits long. Reed-Solomon runs over it as a byte whose low nibble is zero, and a symbol has no modules for that nibble.
/// Some photographed symbols carry error correction computed over a nonzero low nibble. The decoder reads that nibble as zero, so the byte is one codeword error, corrected within the capacity like any other.
/// </summary>
/// <remarks>
/// Each forged symbol is placed from its own data codewords with the error correction codewords of another data block, which differs in the last data codeword.
/// The cases are M3, except the capacity cases. M1 may correct no error, so the capacity refuses its forged case.
/// </remarks>
public class MicroQRHalfCodewordTest
{
    private const string Text = "123";

    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M)]
    public async Task TryDecode_GenuineSymbol_Reads(MicroQRVersion version, MicroQREccLevel ecc)
    {
        var modules = Place(version, ecc, placedXor: 0x00, correctedXor: 0x00, otherErrors: 0, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsTrue();
        await Assert.That(text).IsEqualTo(Text);
        await Assert.That(info.ErrorsCorrected).IsEqualTo(0);
    }

    /// <summary>An error in the four bits the symbol does carry is an ordinary codeword error.</summary>
    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x10)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0xF0)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0x80)]
    public async Task TryDecode_ErrorInThePlacedNibble_IsCorrected(MicroQRVersion version, MicroQREccLevel ecc, int placedXor)
    {
        var modules = Place(version, ecc, (byte)placedXor, correctedXor: 0x00, otherErrors: 0, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsTrue();
        await Assert.That(text).IsEqualTo(Text);
        await Assert.That(info.ErrorsCorrected).IsEqualTo(1);
    }

    /// <summary>Error correction computed over a nonzero low nibble, or over 0xFF where the symbol carries 0000, costs one correction.</summary>
    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x01)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x08)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x0F)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0x01)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0x0F)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0xFF)]
    public async Task TryDecode_CorrectionIntoTheMissingNibble_Reads(MicroQRVersion version, MicroQREccLevel ecc, int correctedXor)
    {
        var modules = Place(version, ecc, placedXor: 0x00, (byte)correctedXor, otherErrors: 0, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsTrue();
        await Assert.That(text).IsEqualTo(Text);
        await Assert.That(info.ErrorsCorrected).IsEqualTo(1);
    }

    /// <summary>The half codeword's error counts against the capacity, so with the capacity's other errors the read is refused.</summary>
    [Test]
    [Arguments(MicroQRVersion.M1, MicroQREccLevel.ErrorDetectionOnly, 0)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 2)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 4)]
    public async Task TryDecode_CorrectionIntoTheMissingNibblePastTheCapacity_IsRefused(MicroQRVersion version, MicroQREccLevel ecc, int otherErrors)
    {
        var modules = Place(version, ecc, placedXor: 0x00, correctedXor: 0x0F, otherErrors, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsFalse();
        await Assert.That(text).IsEqualTo(string.Empty);
        await Assert.That(info.Status).IsEqualTo(DecodeStatus.DataUncorrectable);
    }

    /// <summary>At the capacity's last error the half codeword's correction still reads.</summary>
    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 1)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 3)]
    public async Task TryDecode_CorrectionIntoTheMissingNibbleAtTheCapacity_Reads(MicroQRVersion version, MicroQREccLevel ecc, int otherErrors)
    {
        var modules = Place(version, ecc, placedXor: 0x00, correctedXor: 0x0F, otherErrors, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsTrue();
        await Assert.That(text).IsEqualTo(Text);
        await Assert.That(info.ErrorsCorrected).IsEqualTo(otherErrors + 1);
    }

    /// <summary>Photographs from the real-image fixtures (Apache-2.0) whose error correction was computed over 0xFF in the half codeword, where the symbol carries 0000.</summary>
    [Test]
    [MatrixDataSource]
    public async Task RealImageCorrectedIntoTheMissingNibble_Reads([Matrix("7.webp", "9.webp")] string file, [Matrix(0, 1, 2, 3)] int quarterTurns)
    {
        var path = Path.Combine(FixtureLoader.FixtureRoot, "RealImages", "zxing-cpp-samples", "microqrcode-1", file);
        var expected = File.ReadAllText(Path.ChangeExtension(path, ".txt"));
        using var bitmap = SKBitmap.Decode(path);
        var (luminance, width, height) = NearestNeighbourRenderer.Turn(DecodeImageSymbolsTest.Luminance(bitmap), bitmap.Width, bitmap.Height, quarterTurns, mirror: false);

        var decoded = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out var info);

        await Assert.That(decoded).IsTrue().Because(info.Status.ToString());
        await Assert.That(text).IsEqualTo(expected);
    }

    /// <summary>
    /// A symbol whose placed last data codeword differs from the encoded one by <paramref name="placedXor"/>, whose first <paramref name="otherErrors"/> data codewords are flipped,
    /// and whose error correction codewords belong to the data with <paramref name="correctedXor"/> in the last codeword.
    /// </summary>
    private static byte[] Place(MicroQRVersion version, MicroQREccLevel ecc, byte placedXor, byte correctedXor, int otherErrors, out int size)
    {
        size = MicroQRConstants.SizeFromVersion(version);
        var dataCount = MicroQRConstants.GetDataCodewordCount(version, ecc);
        var eccCount = MicroQRConstants.GetEccCodewordCount(version, ecc);
        var dataBitCount = MicroQRConstants.GetDataBitCapacity(version, ecc);

        var data = new byte[dataCount];
        MicroQRBinaryEncoder.EncodeDataCodewords(Text.AsSpan(), version, ecc, EncodingMode.Numeric, data);

        var corrected = (byte[])data.Clone();
        corrected[dataCount - 1] ^= correctedXor;
        var eccBytes = new byte[eccCount];
        EccBinaryEncoder.CalculateECC(corrected, eccBytes, eccCount);

        var placed = (byte[])data.Clone();
        placed[dataCount - 1] ^= placedXor;
        for (var i = 0; i < otherErrors; i++)
            placed[i] ^= 0xA5;
        var modules = new byte[size * size];
        MicroQRModulePlacer.PlaceSymbol(modules, size, placed, eccBytes, dataBitCount, version, ecc);
        return modules;
    }
}
