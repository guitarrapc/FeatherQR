namespace FeatherQR.Tests;

/// <summary>
/// Empty text and an empty payload are Byte mode with no bytes, so they need a version and level that offer Byte mode: M3 at L or M, and M4 at L, M or Q.
/// Where none is in reach the content does not fit, as any Byte content would not.
/// </summary>
public class MicroQREmptyContentTest
{
    public static IEnumerable<(MicroQREccLevel Level, MicroQRVersionRange Version, MicroQRSegmentation Segmentation)> NoByteMode()
    {
        foreach (var segmentation in new[] { MicroQRSegmentation.Single, MicroQRSegmentation.Optimal })
        {
            yield return (MicroQREccLevel.ErrorDetectionOnly, default, segmentation);
            yield return (MicroQREccLevel.ErrorDetectionOnly, MicroQRVersionRange.Exactly(MicroQRVersion.M1), segmentation);
            yield return (MicroQREccLevel.L, MicroQRVersionRange.Exactly(MicroQRVersion.M2), segmentation);
            yield return (MicroQREccLevel.M, MicroQRVersionRange.Exactly(MicroQRVersion.M2), segmentation);
        }
    }

    [Test]
    [MethodDataSource(nameof(NoByteMode))]
    public async Task Empty_WhereNoVersionOffersByteMode_DoesNotFit(MicroQREccLevel level, MicroQRVersionRange version, MicroQRSegmentation segmentation)
    {
        var options = new MicroQRCodeGeneratorOptions { Version = version, Segmentation = segmentation };

        await Assert.That(() => MicroQRCodeGenerator.Create("", level, options)).ThrowsExactly<ArgumentException>();
        await Assert.That(() => MicroQRCodeGenerator.Create(ReadOnlySpan<byte>.Empty, level, options)).ThrowsExactly<ArgumentException>();
        await Assert.That(MicroQRCodeGenerator.TryGetRequiredBufferSize("", level, out var textSize, options)).IsFalse();
        await Assert.That(textSize).IsEqualTo(default(MicroQRCodeCalculatedSize));
        await Assert.That(MicroQRCodeGenerator.TryGetRequiredBufferSize(ReadOnlySpan<byte>.Empty, level, out var bytesSize, options)).IsFalse();
        await Assert.That(bytesSize).IsEqualTo(default(MicroQRCodeCalculatedSize));
    }

    [Test]
    [Arguments(MicroQREccLevel.L, MicroQRSegmentation.Single)]
    [Arguments(MicroQREccLevel.L, MicroQRSegmentation.Optimal)]
    [Arguments(MicroQREccLevel.M, MicroQRSegmentation.Single)]
    [Arguments(MicroQREccLevel.M, MicroQRSegmentation.Optimal)]
    public async Task Empty_AtALevelWithByteMode_TakesM3AndReadsBackEmpty(MicroQREccLevel level, MicroQRSegmentation segmentation)
    {
        var options = new MicroQRCodeGeneratorOptions { Segmentation = segmentation };

        var data = MicroQRCodeGenerator.Create("", level, options);

        await Assert.That(data.Version).IsEqualTo(MicroQRVersion.M3);
        await Assert.That(MicroQRCodeGenerator.TryGetRequiredBufferSize("", level, out var size, options)).IsTrue();
        await Assert.That(size.Version).IsEqualTo(MicroQRVersion.M3);
        await Assert.That(MicroQRCodeDecoder.TryDecode(data, out var text)).IsTrue();
        await Assert.That(text).IsEqualTo(string.Empty);
    }

    /// <summary>Q is on M4 alone, so empty content at Q takes M4.</summary>
    [Test]
    public async Task Empty_AtQ_TakesM4()
    {
        var data = MicroQRCodeGenerator.Create("", MicroQREccLevel.Q);

        await Assert.That(data.Version).IsEqualTo(MicroQRVersion.M4);
        await Assert.That(MicroQRCodeDecoder.TryDecode(data, out var text)).IsTrue();
        await Assert.That(text).IsEqualTo(string.Empty);
    }
}
