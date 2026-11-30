using System.Reflection;
using TUnit.Assertions.Enums;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// Guards the intended 1:1 correspondence between the symbology-specific image
/// builders: every public member of <see cref="QRCodeImageBuilder"/> must exist on
/// <see cref="MicroQRCodeImageBuilder"/> and <see cref="RmQRCodeImageBuilder"/> with
/// the symbology types swapped (QRCodeData ⇔ MicroQRCodeData ⇔ RmQRCodeData,
/// QREccLevel ⇔ MicroQREccLevel ⇔ RmQREccLevel, and the three generator option types),
/// and vice versa, except for the documented per-symbology options.
/// Adding an output method or static helper to one builder without the others
/// fails here.
/// </summary>
public class QrImageBuilderApiParityTest
{
    /// <summary>
    /// Icon overlays are a Standard QR-only option.
    /// Finder styling is shared and must remain covered by the parity check.
    /// </summary>
    private static readonly string[] standardOnlyMembers =
    [
        "WithIcon",
    ];

    /// <summary>
    /// The rMQR symbol is rectangular, so the width-only sizing rule (height from the
    /// aspect ratio) is a builder option of its own.
    /// </summary>
    private static readonly string[] rmqrOnlyMembers =
    [
        "WithWidth",
    ];

    private static readonly (Type Builder, Type Generator)[] builders =
    [
        (typeof(QRCodeImageBuilder), typeof(QRCodeGenerator)),
        (typeof(MicroQRCodeImageBuilder), typeof(MicroQRCodeGenerator)),
        (typeof(RmQRCodeImageBuilder), typeof(RmQRCodeGenerator)),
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
        Compare("MicroQRCodeImageBuilder", micro);
        Compare("RmQRCodeImageBuilder", rmqr);
        if (failures.Count > 0)
            Assert.Fail("Image builder surfaces drifted apart.\n" + string.Join("\n", failures));

        // Sanity: the normalization must leave a substantial shared surface
        await Assert.That(standard.Count).IsGreaterThan(20);

        void Compare(string name, HashSet<string> other)
        {
            var missingOnOther = standard.Except(other).OrderBy(s => s).ToArray();
            var missingOnStandard = other.Except(standard).OrderBy(s => s).ToArray();
            if (missingOnOther.Length > 0 || missingOnStandard.Length > 0)
            {
                failures.Add(
                    $"Missing on {name}:\n  {string.Join("\n  ", missingOnOther)}\n" +
                    $"Missing on QRCodeImageBuilder (present on {name}):\n  {string.Join("\n  ", missingOnStandard)}");
            }
        }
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
    /// A builder made from text takes the level and the options its generator's <c>Create</c> takes after the text, in that order
    /// and with the same defaults. An option added to the generator then reaches the builder with no change here.
    /// </summary>
    [Test]
    public async Task TextConstructor_TakesWhatTheGeneratorsCreateTakes()
    {
        foreach (var (builder, generator) in builders)
        {
            var constructor = builder.GetConstructors().Single(c => c.GetParameters()[0].ParameterType == typeof(string));
            var create = generator.GetMethods().Single(m => m.Name == "Create" && m.GetParameters() is { Length: 3 } p
                && p[0].ParameterType == typeof(ReadOnlySpan<char>) && p[2].ParameterType.IsByRef);

            var taken = constructor.GetParameters().Skip(1).Select(p => (p.Name, p.ParameterType, p.IsIn)).ToArray();
            var given = create.GetParameters().Skip(1).Select(p => (p.Name, p.ParameterType, p.IsIn)).ToArray();

            await Assert.That(taken).IsEquivalentTo(given, CollectionOrdering.Matching).Because(builder.Name);
            await Assert.That(constructor.GetParameters().Skip(1).All(p => p.HasDefaultValue)).IsTrue().Because(builder.Name);
        }
    }

    /// <summary>
    /// The builders' methods set how a symbol is drawn. Nothing on them sets how it is encoded, which is the text constructor's
    /// arguments alone, so no method exists that a builder made from a ready-made symbol would have to refuse.
    /// </summary>
    [Test]
    public async Task NoMethod_TakesAnEncodingSetting()
    {
        var encodingTypes = new HashSet<Type>
        {
            typeof(QREccLevel), typeof(MicroQREccLevel), typeof(RmQREccLevel),
            typeof(QRVersionRange), typeof(MicroQRVersionRange), typeof(RmQRVersion), typeof(RmQRHeight), typeof(RmQRFitStrategy),
            typeof(QRSegmentation), typeof(MicroQRSegmentation), typeof(RmQRSegmentation), typeof(EciMode), typeof(Fnc1Mode),
            typeof(QRCodeGeneratorOptions), typeof(MicroQRCodeGeneratorOptions), typeof(RmQRCodeGeneratorOptions),
        };
        string[] encodingNames = ["WithQuietZone", "WithMaskPattern", "WithErrorCorrectionBoost"];

        foreach (var (builder, _) in builders)
        {
            var offenders = builder.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => encodingNames.Contains(m.Name) || m.GetParameters().Any(p => encodingTypes.Contains(Nullable.GetUnderlyingType(p.ParameterType) ?? p.ParameterType)))
                .Select(m => m.Name).ToArray();

            await Assert.That(offenders).IsEmpty().Because(builder.Name);
        }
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

    /// <summary>
    /// Public constructors and methods (declared + inherited, static + instance) as
    /// normalized signature strings with symbology-specific types canonicalized.
    /// </summary>
    private static IEnumerable<string> NormalizedSignatures(Type builder)
    {
        foreach (var ctor in builder.GetConstructors())
        {
            yield return $"ctor({ParameterList(ctor.GetParameters())})";
        }

        var methods = builder.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(m => m.DeclaringType != typeof(object));
        foreach (var method in methods)
        {
            yield return $"{Normalize(method.ReturnType)} {method.Name}({ParameterList(method.GetParameters())})";
        }
    }

    private static string ParameterList(ParameterInfo[] parameters)
        => string.Join(",", parameters.Select(p => Normalize(p.ParameterType)));

    private static string Normalize(Type type)
    {
        if (type.IsByRef)
            return "ref " + Normalize(type.GetElementType()!);
        if (type == typeof(QRCodeData) || type == typeof(MicroQRCodeData) || type == typeof(RmQRCodeData))
            return "SYMBOL_DATA";
        if (type == typeof(QREccLevel) || type == typeof(MicroQREccLevel) || type == typeof(RmQREccLevel))
            return "ECC";
        if (type == typeof(QRCodeGeneratorOptions) || type == typeof(MicroQRCodeGeneratorOptions) || type == typeof(RmQRCodeGeneratorOptions))
            return "OPTIONS";
        if (type == typeof(QRCodeImageBuilder) || type == typeof(MicroQRCodeImageBuilder) || type == typeof(RmQRCodeImageBuilder))
            return "SELF";
        return type.FullName ?? type.Name;
    }
}
