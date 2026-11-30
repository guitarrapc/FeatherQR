using System.Reflection;
using TUnit.Assertions.Enums;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// Guards the intended 1:1 correspondence between the symbology-specific image
/// builders: every public member of <see cref="QRCodeImageBuilder"/> must exist on
/// <see cref="MicroQRCodeImageBuilder"/> and <see cref="RmQRCodeImageBuilder"/> with
/// the symbology types swapped (QRCodeData ⇔ MicroQRCodeData ⇔ RmQRCodeData,
/// QREccLevel ⇔ MicroQREccLevel ⇔ RmQREccLevel, QRVersionRange ⇔ MicroQRVersionRange ⇔
/// RmQRVersion), and vice versa, except for the documented per-symbology options.
/// Adding an output method or static helper to one builder without the others
/// fails here.
/// </summary>
public class QrImageBuilderApiParityTest
{
    /// <summary>
    /// Icon overlays and ECC boosting are Standard QR-only API options.
    /// Finder styling is shared and must remain covered by the parity check.
    /// </summary>
    private static readonly string[] standardOnlyMembers =
    [
        "WithIcon",
        "WithErrorCorrectionBoost",
    ];

    /// <summary>
    /// rMQR-only fluent options: version fit is two-dimensional (design record
    /// specs/rmqr-encoder.md), so the rMQR builder alone exposes the fit strategy and
    /// the fixed-height constraint. The symbol is rectangular, so the width-only
    /// sizing rule (height from the aspect ratio) is a builder option of its own.
    /// </summary>
    private static readonly string[] rmqrOnlyMembers =
    [
        "WithFitStrategy",
        "WithHeight",
        "WithWidth",
    ];

    // WithSegmentation is shared by all three builders (each with its own
    // segmentation enum, canonicalized to SEGMENTATION below), so it needs no
    // per-symbology exclusion list.

    /// <summary>
    /// Options Standard QR and Micro QR share and rMQR does not. Mask pinning: both
    /// symbologies select among several data mask patterns (eight for Standard QR,
    /// four for Micro QR, an <c>int?</c> in both builders), while rMQR has a single
    /// fixed mask (ISO/IEC 23941), so there is nothing to pin.
    /// </summary>
    private static readonly string[] standardAndMicroOnlySignatures =
    [
        " WithMaskPattern(",
    ];

    [Test]
    public async Task PublicSurface_CorrespondsOneToOne_ModuloDocumentedDifferences()
    {
        var standard = NormalizedSignatures(typeof(QRCodeImageBuilder))
            .Where(s => !standardOnlyMembers.Any(m => s.Contains($" {m}(")))
            .ToHashSet();
        var micro = NormalizedSignatures(typeof(MicroQRCodeImageBuilder)).ToHashSet();
        var rmqr = NormalizedSignatures(typeof(RmQRCodeImageBuilder))
            .Where(s => !rmqrOnlyMembers.Any(m => s.Contains($" {m}(")))
            .ToHashSet();

        var failures = new List<string>();
        Compare("MicroQRCodeImageBuilder", micro, standard.Where(s => !s.Contains(" WithEciMode(")));
        Compare("RmQRCodeImageBuilder", rmqr, standard.Where(s => !standardAndMicroOnlySignatures.Any(s.Contains)));
        if (failures.Count > 0)
            Assert.Fail("Image builder surfaces drifted apart.\n" + string.Join("\n", failures));

        // Sanity: the normalization must leave a substantial shared surface
        await Assert.That(standard.Count).IsGreaterThan(20);

        void Compare(string name, HashSet<string> other, IEnumerable<string>? expected = null)
        {
            var expectedSet = (expected ?? standard).ToHashSet();
            var missingOnOther = expectedSet.Except(other).OrderBy(s => s).ToArray();
            var missingOnStandard = other.Except(expectedSet).OrderBy(s => s).ToArray();
            if (missingOnOther.Length > 0 || missingOnStandard.Length > 0)
            {
                failures.Add(
                    $"Missing on {name}:\n  {string.Join("\n  ", missingOnOther)}\n" +
                    $"Missing on QRCodeImageBuilder (present on {name}):\n  {string.Join("\n  ", missingOnStandard)}");
            }
        }
    }

    [Test]
    public async Task EciMode_ExistsOnSymbologiesThatDefineEci()
    {
        await Assert.That(typeof(QRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithEciMode")).IsTrue();
        await Assert.That(typeof(RmQRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithEciMode")).IsTrue();
        await Assert.That(typeof(MicroQRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithEciMode")).IsFalse();
    }

    [Test]
    public async Task StandardOnlyMembers_ExistOnStandard_AndNotOnOthers()
    {
        foreach (var name in standardOnlyMembers)
        {
            await Assert.That(typeof(QRCodeImageBuilder).GetMethods().Any(m => m.Name == name)).IsTrue();
            await Assert.That(typeof(MicroQRCodeImageBuilder).GetMethods().Any(m => m.Name == name)).IsFalse();
            await Assert.That(typeof(RmQRCodeImageBuilder).GetMethods().Any(m => m.Name == name)).IsFalse();
        }
    }

    [Test]
    public async Task MaskPattern_ExistsOnSymbologiesThatSelectAMask()
    {
        await Assert.That(typeof(QRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithMaskPattern")).IsTrue();
        await Assert.That(typeof(MicroQRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithMaskPattern")).IsTrue();
        await Assert.That(typeof(RmQRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithMaskPattern")).IsFalse();
    }

    [Test]
    public async Task WithVersion_IsOneMethodOnEveryBuilder()
    {
        // The version constraint is one concept, so it is one method. Standard QR and Micro QR take
        // a range, which a single version converts to. rMQR's 32 versions have no min/max relation
        // (R7x43, R9x43 and R7x59 cannot be ordered), so it takes the version itself.
        await Assert.That(VersionParameters(typeof(QRCodeImageBuilder))).IsEquivalentTo(new[] { typeof(QRVersionRange) }, CollectionOrdering.Matching);
        await Assert.That(VersionParameters(typeof(MicroQRCodeImageBuilder))).IsEquivalentTo(new[] { typeof(MicroQRVersionRange) }, CollectionOrdering.Matching);
        await Assert.That(VersionParameters(typeof(RmQRCodeImageBuilder))).IsEquivalentTo(new[] { typeof(RmQRVersion) }, CollectionOrdering.Matching);

        static Type[] VersionParameters(Type builder)
            => builder.GetMethods().Where(m => m.Name == "WithVersion")
                .SelectMany(m => m.GetParameters().Select(p => p.ParameterType)).ToArray();
    }

    [Test]
    [Arguments(typeof(QRCodeImageBuilder))]
    [Arguments(typeof(MicroQRCodeImageBuilder))]
    [Arguments(typeof(RmQRCodeImageBuilder))]
    public async Task ModuleAndFinderPatternLook_IsOneMethodEach(Type builder)
    {
        // A shape object is the one spelling, since it also carries a caller's own shape.
        // A second setter taking the core's style enums would set the same field.
        var setters = builder.GetMethods()
            .Where(m => m.Name.StartsWith("WithModuleS", StringComparison.Ordinal) || m.Name.StartsWith("WithFinderPattern", StringComparison.Ordinal))
            .Select(m => m.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();

        await Assert.That(setters).IsEquivalentTo(new[] { "WithFinderPatternShape", "WithModuleShape" }, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Segmentation_ExistsOnEveryBuilder()
    {
        await Assert.That(typeof(QRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithSegmentation")).IsTrue();
        await Assert.That(typeof(MicroQRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithSegmentation")).IsTrue();
        await Assert.That(typeof(RmQRCodeImageBuilder).GetMethods().Any(m => m.Name == "WithSegmentation")).IsTrue();
    }

    [Test]
    public async Task RmqrOnlyMembers_ExistOnRmqr_AndNotOnOthers()
    {
        foreach (var name in rmqrOnlyMembers)
        {
            await Assert.That(typeof(RmQRCodeImageBuilder).GetMethods().Any(m => m.Name == name)).IsTrue();
            await Assert.That(typeof(QRCodeImageBuilder).GetMethods().Any(m => m.Name == name)).IsFalse();
            await Assert.That(typeof(MicroQRCodeImageBuilder).GetMethods().Any(m => m.Name == name)).IsFalse();
        }
    }

    /// <summary>
    /// Public constructors and methods (declared + inherited, static + instance) as
    /// normalized signature strings with symbology-specific types canonicalized.
    /// </summary>
    private static IEnumerable<string> NormalizedSignatures(Type builder)
    {
        foreach (var ctor in builder.GetConstructors())
        {
            yield return $"ctor({ParameterList(ctor.GetParameters(), ctor.Name)})";
        }

        var methods = builder.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(m => m.DeclaringType != typeof(object));
        foreach (var method in methods)
        {
            yield return $"{Normalize(method.ReturnType)} {method.Name}({ParameterList(method.GetParameters(), method.Name)})";
        }
    }

    private static string ParameterList(ParameterInfo[] parameters, string memberName)
        => string.Join(",", parameters.Select(p => NormalizeParameter(p.ParameterType, memberName)));

    /// <summary>
    /// WithVersion legitimately differs in parameter type (the two version ranges vs
    /// rMQR's version enum), so all canonicalize to VERSION for that member only.
    /// </summary>
    private static string NormalizeParameter(Type type, string memberName)
    {
        if (memberName == "WithVersion")
        {
            if (type == typeof(QRVersionRange) || type == typeof(MicroQRVersionRange) || type == typeof(RmQRVersion))
                return "VERSION";
        }
        return Normalize(type);
    }

    private static string Normalize(Type type)
    {
        if (type == typeof(QRCodeData) || type == typeof(MicroQRCodeData) || type == typeof(RmQRCodeData))
            return "SYMBOL_DATA";
        if (type == typeof(QREccLevel) || type == typeof(MicroQREccLevel) || type == typeof(RmQREccLevel))
            return "ECC";
        if (type == typeof(QRSegmentation) || type == typeof(MicroQRSegmentation) || type == typeof(RmQRSegmentation))
            return "SEGMENTATION";
        if (type == typeof(QRCodeImageBuilder) || type == typeof(MicroQRCodeImageBuilder) || type == typeof(RmQRCodeImageBuilder))
            return "SELF";
        return type.FullName ?? type.Name;
    }
}
