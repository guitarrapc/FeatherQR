using FeatherQR.Internals;
using FeatherQR.Internals.BinaryEncoders;
using FeatherQR.Internals.MicroQR;

namespace FeatherQR.Tests;

/// <summary>
/// The last data codeword of M1 and M3 is four bits long. Reed-Solomon runs over it as a byte whose low nibble is zero, and a symbol has no modules for that nibble. A correction that sets a bit there names a codeword no symbol can carry, so the read is refused.
/// </summary>
/// <remarks>
/// Each symbol is placed from its own data codewords with the error correction codewords of another data block. The decoder reads the placed nibble as zero, so the forged cases differ from a real codeword of the code in that one byte, well inside the correction capacity.
/// </remarks>
public class MicroQRHalfCodewordTest
{
    private const string Text = "123";

    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M)]
    public async Task TryDecode_GenuineSymbol_Reads(MicroQRVersion version, MicroQREccLevel ecc)
    {
        var modules = Place(version, ecc, placedXor: 0x00, correctedXor: 0x00, out var size);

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
        var modules = Place(version, ecc, (byte)placedXor, correctedXor: 0x00, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsTrue();
        await Assert.That(text).IsEqualTo(Text);
        await Assert.That(info.ErrorsCorrected).IsEqualTo(1);
    }

    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x01)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x08)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, 0x0F)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0x01)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0x08)]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.M, 0x0F)]
    [Arguments(MicroQRVersion.M1, MicroQREccLevel.ErrorDetectionOnly, 0x01)]
    [Arguments(MicroQRVersion.M1, MicroQREccLevel.ErrorDetectionOnly, 0x0F)]
    public async Task TryDecode_CorrectionIntoTheMissingNibble_IsRefused(MicroQRVersion version, MicroQREccLevel ecc, int correctedXor)
    {
        var modules = Place(version, ecc, placedXor: 0x00, (byte)correctedXor, out var size);

        var decoded = MicroQRCodeDecoder.TryDecode(modules, size, out string text, out var info);

        await Assert.That(decoded).IsFalse();
        await Assert.That(text).IsEqualTo(string.Empty);
        await Assert.That(info.Status).IsEqualTo(DecodeStatus.DataUncorrectable);
    }

    /// <summary>
    /// A symbol whose placed last data codeword differs from the encoded one by <paramref name="placedXor"/>, and whose error correction codewords belong to the data with <paramref name="correctedXor"/> in that codeword.
    /// </summary>
    private static byte[] Place(MicroQRVersion version, MicroQREccLevel ecc, byte placedXor, byte correctedXor, out int size)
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
        var modules = new byte[size * size];
        MicroQRModulePlacer.PlaceSymbol(modules, size, placed, eccBytes, dataBitCount, version, ecc);
        return modules;
    }
}
