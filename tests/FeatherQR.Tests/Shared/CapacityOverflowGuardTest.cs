using FeatherQR.Internals;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// Byte-mode capacity pricing multiplies the data length by 8, which wraps <see cref="int"/>
/// past ~268M units and makes an absurd payload look like it fits. Reachable only with a
/// quarter-gigabyte span, so these drive the selectors directly rather than allocating one.
/// </summary>
public class CapacityOverflowGuardTest
{
    // 8 x this exceeds int.MaxValue. The largest symbol of any symbology holds 7,089 units.
    private const int OverflowingByteLength = 300_000_000;

    [Test]
    [Arguments(RmQRVersion.R7x43)]
    [Arguments(RmQRVersion.R17x139)]
    public async Task RmQR_Fits_RejectsLengthThatWrapsTheBitCount(RmQRVersion version)
    {
        await Assert.That(RmQRVersionSelector.Fits(version, RmQREccLevel.M, EncodingMode.Byte, OverflowingByteLength)).IsFalse();
        await Assert.That(RmQRVersionSelector.Fits(version, RmQREccLevel.M, EncodingMode.Byte, OverflowingByteLength, EciMode.Utf8)).IsFalse();
    }

    [Test]
    public async Task RmQR_TrySelect_RequestedVersion_RejectsWrappingLength()
    {
        // The auto-fit scan compares against a capacity table and was never at risk.
        // The requested-version branch is the one that prices the content itself.
        await Assert.That(RmQRVersionSelector.TrySelect(EncodingMode.Byte, OverflowingByteLength, EciMode.Default, RmQREccLevel.M, RmQRVersion.R7x43, RmQRFitStrategy.MinimizeArea, null, out _)).IsFalse();
        await Assert.That(RmQRVersionSelector.TrySelect(EncodingMode.Byte, OverflowingByteLength, EciMode.Default, RmQREccLevel.M, null, RmQRFitStrategy.MinimizeArea, null, out _)).IsFalse();
    }

    [Test]
    [Arguments(MicroQRVersion.M3)]
    [Arguments(MicroQRVersion.M4)]
    public async Task MicroQR_TrySelectVersion_RejectsWrappingLength(MicroQRVersion version)
    {
        var analysis = new TextAnalysisResult(EncodingMode.Byte, EciMode.Default, OverflowingByteLength);

        // A pinned version is fitted as a one-version range, and the automatic choice by the scan over all four.
        await Assert.That(MicroQRCodeGenerator.TrySelectVersionInRange(in analysis, MicroQREccLevel.L, MicroQRVersionRange.Exactly(version), out _)).IsFalse();
        await Assert.That(MicroQRCodeGenerator.TrySelectVersion(in analysis, MicroQREccLevel.L, out _)).IsFalse();
    }

    [Test]
    public async Task StandardQR_TryGetVersion_RejectsWrappingLength()
    {
        await Assert.That(QRCodeGenerator.TryGetVersion(OverflowingByteLength, EncodingMode.Byte, QREccLevel.L, EciMode.Default, utf8BOM: false, out _)).IsFalse();
        await Assert.That(QRCodeGenerator.TryGetVersion(OverflowingByteLength, EncodingMode.Byte, QREccLevel.L, EciMode.Utf8, utf8BOM: true, out _)).IsFalse();
    }

    [Test]
    public async Task OversizedContent_DoesNotSwallowArgumentErrors()
    {
        // An overflow fast-path placed before the argument checks would answer "does not
        // fit" for a bad enum, and, where a fit takes a version (rMQR's does), would then
        // hand an unvalidated version to the error builder, which indexes the capacity
        // tables by version.
        var analysis = new TextAnalysisResult(EncodingMode.Byte, EciMode.Default, OverflowingByteLength);

        // A Micro QR version is validated where its range is built, before any fit sees it
        // (VersionRangeTest.MicroRange_InvalidBounds_ThrowFromTheFactory), so the fits take no version to check.
        await Assert.That(() => MicroQRCodeGenerator.TrySelectVersion(in analysis, (MicroQREccLevel)9, out _)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => MicroQRCodeGenerator.TrySelectVersionInRange(in analysis, (MicroQREccLevel)9, MicroQRVersionRange.Exactly(MicroQRVersion.M3), out _)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => MicroQRCodeGenerator.TrySelectVersionInRange(in analysis, MicroQREccLevel.L, MicroQRVersionRange.Exactly(MicroQRVersion.M1), out _)).Throws<ArgumentException>();

        // Standard QR validates the ECC level inside the version scan, so an oversized
        // payload must still reach it rather than short-cutting to false.
        await Assert.That(() => QRCodeGenerator.TryGetVersion(OverflowingByteLength, EncodingMode.Byte, (QREccLevel)9, EciMode.Default, utf8BOM: false, out _)).Throws<ArgumentException>();

        await Assert.That(() => RmQRVersionSelector.TrySelect(EncodingMode.Byte, OverflowingByteLength, EciMode.Default, (RmQREccLevel)2, null, RmQRFitStrategy.MinimizeArea, null, out _)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => RmQRVersionSelector.TrySelect(EncodingMode.Byte, OverflowingByteLength, EciMode.Default, RmQREccLevel.M, (RmQRVersion)33, RmQRFitStrategy.MinimizeArea, null, out _)).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task RmQR_Fits_ReportsTheModeError_AtEveryLength()
    {
        // Whether a mode is priceable must not depend on how long the content is. A
        // length fast-path ahead of the mode switch makes the same call throw at 10 and
        // answer false at 300M.
        await Assert.That(() => RmQRVersionSelector.Fits(RmQRVersion.R7x43, RmQREccLevel.M, EncodingMode.ECI, 10)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => RmQRVersionSelector.Fits(RmQRVersion.R7x43, RmQREccLevel.M, EncodingMode.ECI, OverflowingByteLength)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => RmQRVersionSelector.Fits(RmQRVersion.R7x43, RmQREccLevel.M, EncodingMode.ECI, OverflowingByteLength, EciMode.Utf8)).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task StandardQR_TryGetVersion_BomDoesNotWrapTheEffectiveLength()
    {
        // effectiveLength += 3 must not wrap before the widened multiply, or a maximal
        // Byte payload reads as Version 1.
        await Assert.That(QRCodeGenerator.TryGetVersion(int.MaxValue, EncodingMode.Byte, QREccLevel.L, EciMode.Utf8, utf8BOM: true, out _)).IsFalse();
        await Assert.That(QRCodeGenerator.TryGetVersion(int.MaxValue - 2, EncodingMode.Byte, QREccLevel.L, EciMode.Utf8, utf8BOM: true, out _)).IsFalse();
        await Assert.That(QRCodeGenerator.TryGetVersion(int.MaxValue, EncodingMode.Numeric, QREccLevel.L, EciMode.Default, utf8BOM: false, out _)).IsFalse();
    }

    /// <summary>
    /// A percent sign is two units under FNC1, so 2^30 of them are 2^31 units. A count that wrapped would be negative and fit every version.
    /// The longest string has 1,073,741,791 characters, so only a char array or a native span wraps.
    /// </summary>
    [Test]
    [Arguments(10, 3, 13)]
    [Arguments(1_073_741_791, 1_073_741_791, 2_147_483_582)]
    [Arguments(1_073_741_824, 1_073_741_823, int.MaxValue)]
    [Arguments(1_073_741_824, 1_073_741_824, int.MaxValue)]
    [Arguments(0x7FFFFFC7, 57, int.MaxValue)]
    [Arguments(0x7FFFFFC7, 0x7FFFFFC7, int.MaxValue)]
    [Arguments(int.MaxValue, int.MaxValue, int.MaxValue)]
    public async Task Fnc1AlphanumericUnits_DoNotWrap(int length, int percents, int expected)
    {
        await Assert.That(TextAnalyzer.Fnc1AlphanumericUnits(length, percents)).IsEqualTo(expected);
    }

    /// <summary>The length a saturated count hands the FNC1 fits: no version takes it, pinned or automatic.</summary>
    [Test]
    [Arguments("Numeric")]
    [Arguments("Alphanumeric")]
    [Arguments("Byte")]
    [Arguments("Kanji")]
    public async Task Fnc1Fits_RejectASaturatedLength(string modeName)
    {
        var mode = Enum.Parse<EncodingMode>(modeName);

        await Assert.That(RmQRVersionSelector.TrySelectFnc1(mode, int.MaxValue, EciMode.Default, RmQREccLevel.M, RmQRVersion.R17x139, RmQRFitStrategy.MinimizeArea, null, fnc1HeaderBits: 3, out _)).IsFalse();
        await Assert.That(RmQRVersionSelector.TrySelectFnc1(mode, int.MaxValue, EciMode.Default, RmQREccLevel.M, null, RmQRFitStrategy.MinimizeArea, null, fnc1HeaderBits: 3, out _)).IsFalse();
        await Assert.That(QRCodeGenerator.TryGetVersionInRangeFnc1(int.MaxValue, mode, QREccLevel.L, EciMode.Default, utf8BOM: false, fnc1HeaderBits: 4, 1, 40, out _)).IsFalse();
    }

    /// <summary>The refusal searches for the longest content that fits. It runs on another thread so that a search that does not end fails the test.</summary>
    [Test]
    [Arguments("Numeric", 7089)]
    [Arguments("Alphanumeric", 4296)]
    [Arguments("Byte", 2953)]
    public async Task ContentTooLong_SaturatedLength_NamesTheLongestThatFits(string modeName, int longest)
    {
        var mode = Enum.Parse<EncodingMode>(modeName);

        var refusal = await Task.Run(() => QRCodeGenerator.ContentTooLong(int.MaxValue, mode, QREccLevel.L, EciMode.Default, utf8BOM: false)).WaitAsync(TimeSpan.FromSeconds(30));

        await Assert.That(refusal.Message).Contains($"fits at most {longest} (version 40)");
    }

    [Test]
    public async Task LargestFittingLengths_StillFit()
    {
        // The guard must not clip legitimate content: these are the published maxima.
        await Assert.That(RmQRVersionSelector.Fits(RmQRVersion.R17x139, RmQREccLevel.M, EncodingMode.Byte, 150)).IsTrue();
        await Assert.That(RmQRVersionSelector.Fits(RmQRVersion.R17x139, RmQREccLevel.M, EncodingMode.Numeric, 361)).IsTrue();

        var micro = new TextAnalysisResult(EncodingMode.Numeric, EciMode.Default, 35);
        await Assert.That(MicroQRCodeGenerator.TrySelectVersionInRange(in micro, MicroQREccLevel.L, MicroQRVersionRange.Exactly(MicroQRVersion.M4), out _)).IsTrue();

        await Assert.That(QRCodeGenerator.TryGetVersion(2953, EncodingMode.Byte, QREccLevel.L, EciMode.Default, utf8BOM: false, out var v40Byte)).IsTrue();
        await Assert.That(v40Byte).IsEqualTo(40);
        await Assert.That(QRCodeGenerator.TryGetVersion(7089, EncodingMode.Numeric, QREccLevel.L, EciMode.Default, utf8BOM: false, out var v40Numeric)).IsTrue();
        await Assert.That(v40Numeric).IsEqualTo(40);
    }
}
