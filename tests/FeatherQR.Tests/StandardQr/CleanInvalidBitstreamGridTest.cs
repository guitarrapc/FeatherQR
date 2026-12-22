using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The grid of a symbol whose blocks are clean and whose bit stream is refused: its transpose is not decoded, and the grid is still left transposed as every other failed grid is, since the grids read after it are compared with it that way.
/// </summary>
public class CleanInvalidBitstreamGridTest
{
    [Test]
    [Arguments(1)]
    [Arguments(7)]
    public async Task DecodeWithMirrorRetry_LeavesTheGridTransposed(int version)
    {
        var size = 17 + 4 * version;
        // Mode indicator 0110 is no mode
        var symbol = PayloadSymbols.StandardQr(version, QREccLevel.M, (0b0110, 4));
        var modules = (byte[])symbol.Clone();

        var status = QRImageDecoder.DecodeWithMirrorRetry(modules, size, new char[100], out var charsWritten, out var info, out var transposed);

        await Assert.That((status, info.Status, info.ErrorsCorrected, charsWritten, transposed)).IsEqualTo((DecodeStatus.InvalidBitstream, DecodeStatus.InvalidBitstream, 0, 0, false));
        var expected = new byte[symbol.Length];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
                expected[column * size + row] = symbol[row * size + column];
        }
        await Assert.That(modules.AsSpan().SequenceEqual(expected)).IsTrue();
    }
}
