using TUnit.Assertions.Enums;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// ECC boost (<see cref="QRCodeGeneratorOptions.BoostEccLevel"/>): the version is chosen
/// for the requested level, then the level is raised as far as that version's capacity
/// allows. The version never changes, which is also why sizing is unaffected.
/// </summary>
/// <remarks>
/// Off by default: raising the level rewrites the format information and can change the
/// chosen mask, so a default of on would silently change every existing symbol.
/// </remarks>
public class EccBoostTest
{
    // ---- options surface -------------------------------------------------------------

    [Test]
    public async Task BoostEccLevel_DefaultsToFalse_AndFalseIsIndistinguishableFromUnset()
    {
        await Assert.That(default(QRCodeGeneratorOptions).BoostEccLevel).IsFalse();
        await Assert.That(new QRCodeGeneratorOptions { BoostEccLevel = false }).IsEqualTo(default(QRCodeGeneratorOptions));
        await Assert.That(new QRCodeGeneratorOptions { BoostEccLevel = true }).IsNotEqualTo(default(QRCodeGeneratorOptions));
    }

    // ---- boost outcome per headroom class --------------------------------------------

    // Alphanumeric capacities (ISO/IEC 18004 Table 7):
    //   v1: L 25, M 20, Q 16, H 10
    //   v2: L 47, M 38, Q 29, H 20
    public static IEnumerable<(string text, QREccLevel requested, QREccLevel expectedBoosted, int expectedVersion)> BoostCases()
    {
        yield return ("HELLO", QREccLevel.L, QREccLevel.H, 1);              // headroom all the way to H (5 <= 10)
        yield return ("HELLO", QREccLevel.M, QREccLevel.H, 1);
        yield return ("HELLO", QREccLevel.Q, QREccLevel.H, 1);
        yield return ("HELLO", QREccLevel.H, QREccLevel.H, 1);              // already at the top: no-op
        yield return (new string('A', 33), QREccLevel.L, QREccLevel.M, 2);  // M fits v2 (38 >= 33), Q (29) does not
        yield return (new string('A', 40), QREccLevel.L, QREccLevel.L, 2);  // no headroom at all (M 38 < 40)
    }

    [Test]
    [MethodDataSource(nameof(BoostCases))]
    public async Task Boost_RaisesTheLevelToTheVersionCapacity_WithoutChangingTheVersion(string text, QREccLevel requested, QREccLevel expectedBoosted, int expectedVersion)
    {
        var unboosted = QRCodeGenerator.Create(text, requested, new QRCodeGeneratorOptions());
        var boosted = QRCodeGenerator.Create(text, requested, new QRCodeGeneratorOptions { BoostEccLevel = true });

        await Assert.That(boosted.Version).IsEqualTo(expectedVersion);
        await Assert.That(boosted.Version).IsEqualTo(unboosted.Version);

        await Assert.That(QRCodeDecoder.TryDecode(boosted, out var decoded, out var info)).IsTrue();
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(info.EccLevel).IsEqualTo(expectedBoosted);
    }

    [Test]
    [MethodDataSource(nameof(BoostCases))]
    public async Task Boost_DestinationOverload_ProducesTheSameSymbolAsTheAllocatingOverload(string text, QREccLevel requested, QREccLevel expectedBoosted, int expectedVersion)
    {
        var options = new QRCodeGeneratorOptions { BoostEccLevel = true };
        var boosted = QRCodeGenerator.Create(text, requested, options);

        // The released overload at the resolved (version, level) pair is the reference:
        // boost is only a resolution step, not a different encoding.
        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), requested, out var size, options)).IsTrue();
        var fromOptions = new byte[size.BufferSize];
        var fromReleased = new byte[size.BufferSize];

        var optionsWritten = QRCodeGenerator.Create(text.AsSpan(), requested, fromOptions, options);
        var releasedWritten = QRCodeGenerator.Create(text.AsSpan(), expectedBoosted, fromReleased, new QRCodeGeneratorOptions { Version = expectedVersion });

        await Assert.That(optionsWritten).IsEqualTo(releasedWritten);
        await Assert.That(fromOptions).IsEquivalentTo(fromReleased, CollectionOrdering.Matching);

        await Assert.That(boosted.GetRawData().AsSpan().SequenceEqual(
            QRCodeGenerator.Create(text, expectedBoosted, new QRCodeGeneratorOptions { Version = expectedVersion }).GetRawData())).IsTrue();
    }

    // ---- boost under Optimal segmentation ---------------------------------------------

    private const string MixedPlanOnlyAtH = ":HJ/ PHLEQXààüàà.AQQRASEL875325343éüü";

    [Test]
    public async Task Boost_Optimal_ReachesALevelOnlyAMixedPlanFits()
    {
        // The single-mode stream fits version 4 at Q but not at H, and a mixed plan fits it at H.
        var pinnedAtH = QRCodeGenerator.Create(MixedPlanOnlyAtH, QREccLevel.H, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(4) });

        var boosted = QRCodeGenerator.Create(MixedPlanOnlyAtH, QREccLevel.Q, new QRCodeGeneratorOptions { BoostEccLevel = true });

        await Assert.That(boosted.Version).IsEqualTo(4);
        await Assert.That(boosted.EccLevel).IsEqualTo(QREccLevel.H);
        await Assert.That(boosted.GetRawData().AsSpan().SequenceEqual(pinnedAtH.GetRawData())).IsTrue();
        await Assert.That(QRCodeDecoder.TryDecode(boosted, out var decoded, out _)).IsTrue();
        await Assert.That(decoded).IsEqualTo(MixedPlanOnlyAtH);
    }

    [Test]
    public async Task Boost_Optimal_DestinationOverload_ReachesALevelOnlyAMixedPlanFits()
    {
        var options = new QRCodeGeneratorOptions { BoostEccLevel = true };

        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(MixedPlanOnlyAtH.AsSpan(), QREccLevel.Q, out var size, options)).IsTrue();
        var destination = new byte[size.BufferSize];
        var pinnedAtH = new byte[size.BufferSize];
        var written = QRCodeGenerator.Create(MixedPlanOnlyAtH.AsSpan(), QREccLevel.Q, destination, options);
        var pinnedWritten = QRCodeGenerator.Create(MixedPlanOnlyAtH.AsSpan(), QREccLevel.H, pinnedAtH, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(4) });

        await Assert.That(size.Version).IsEqualTo(4);
        await Assert.That(written).IsEqualTo(pinnedWritten);
        await Assert.That(destination).IsEquivalentTo(pinnedAtH, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Boost_SingleSegmentation_KeepsTheSingleModeLevel()
    {
        // Under Single only the single-mode stream is written, and it fits version 4 at Q but not at H.
        var boosted = QRCodeGenerator.Create(MixedPlanOnlyAtH, QREccLevel.Q, new QRCodeGeneratorOptions { BoostEccLevel = true, Segmentation = QRSegmentation.Single });

        await Assert.That(boosted.Version).IsEqualTo(4);
        await Assert.That(boosted.EccLevel).IsEqualTo(QREccLevel.Q);
    }

    /// <summary>Mixed strings of digit runs, alphanumeric runs, Latin-1 and kanji, so either the single-mode stream or a plan can hold the next level.</summary>
    private static IEnumerable<(string Text, bool AllowKanji)> OptimalBoostInputs()
    {
        const string pool = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:abcdefghxyzàüé日本語漢字";
        var random = new Random(20261215);
        for (var i = 0; i < 1500; i++)
        {
            var chars = new char[random.Next(4, 90)];
            for (var j = 0; j < chars.Length;)
            {
                // Runs of one class, so a split can repay its headers.
                var run = random.Next(1, 12);
                var kind = random.Next(4);
                for (var k = 0; k < run && j < chars.Length; k++, j++)
                {
                    chars[j] = kind switch
                    {
                        0 => pool[random.Next(0, 10)],
                        1 => pool[random.Next(10, 45)],
                        2 => pool[random.Next(45, 56)],
                        _ => pool[random.Next(56, pool.Length)],
                    };
                }
            }
            yield return (new string(chars), i % 3 == 0);
        }

        for (var digits = 50; digits <= 70; digits += 5)
        {
            for (var pairs = 6; pairs <= 14; pairs++)
            {
                for (var triples = 0; triples <= 5; triples++)
                    yield return (KanjiInterleaved(digits, pairs, triples), true);
            }
        }
    }

    /// <summary>
    /// Digits, then kanji each behind an ASCII letter. As Kanji every kanji run and every letter pays a header, so the UTF-8 plan is the smaller one.
    /// The digit run puts the single-mode stream a version above both plans, where the version scan takes the Kanji plan wherever it fits.
    /// </summary>
    private static string KanjiInterleaved(int digits, int pairs, int triples)
        => new string('1', digits) + string.Concat(Enumerable.Repeat("a\u6f22", pairs)) + string.Concat(Enumerable.Repeat("a\u6f22\u6f22", triples));

    [Test]
    public async Task Boost_Optimal_MovesFromTheKanjiPlanToTheSmallerUtf8Plan()
    {
        // At version 5 the Kanji plan fits L but not M, and the UTF-8 plan of the same text fits M.
        var text = KanjiInterleaved(60, 6, 4);
        var plain = QRCodeGenerator.Create(text, QREccLevel.L, new QRCodeGeneratorOptions { AllowKanji = true });
        var boosted = QRCodeGenerator.Create(text, QREccLevel.L, new QRCodeGeneratorOptions { AllowKanji = true, BoostEccLevel = true });
        var pinned = QRCodeGenerator.Create(text, boosted.EccLevel, new QRCodeGeneratorOptions { AllowKanji = true, Version = QRVersionRange.Exactly(5) });

        await Assert.That(plain.Version).IsEqualTo(5);
        await Assert.That(boosted.Version).IsEqualTo(5);
        await Assert.That(boosted.EccLevel).IsEqualTo(QREccLevel.M);
        await Assert.That(boosted.GetRawData().AsSpan().SequenceEqual(pinned.GetRawData())).IsTrue();
        await Assert.That(QRCodeDecoder.TryDecode(boosted, out var decoded, out _)).IsTrue();
        await Assert.That(decoded).IsEqualTo(text);
    }

    [Test]
    public async Task Boost_Optimal_StopsOnlyWhereNoStreamFitsTheNextLevelAtTheVersion()
    {
        // The encode pinned to the version takes every stream Optimal would write there, so its failure at the next level proves the boost stopped at the top.
        var failures = new List<string>();
        foreach (var (text, allowKanji) in OptimalBoostInputs())
        {
            foreach (var requested in new[] { QREccLevel.L, QREccLevel.M, QREccLevel.Q })
                CheckOptimalBoost(text, requested, new QRCodeGeneratorOptions { AllowKanji = allowKanji }, failures);
        }

        await Assert.That(failures).IsEmpty();
    }

    [Test]
    public async Task Boost_Optimal_UnderFnc1EciOrARange_StopsOnlyWhereNoStreamFitsTheNextLevelAtTheVersion()
    {
        // Each option changes the header bits or the versions the scan may take, which the boost must price as the pinned encode does.
        QRCodeGeneratorOptions[] variants =
        [
            new() { Fnc1 = Fnc1Mode.FirstPosition },
            new() { Fnc1 = Fnc1Mode.SecondPosition('a'), AllowKanji = true },
            new() { EciMode = EciMode.Utf8 },
            new() { EciMode = EciMode.Iso8859_1 },
            new() { Version = QRVersionRange.AtLeast(3), AllowKanji = true },
        ];
        var failures = new List<string>();
        var index = 0;
        foreach (var (text, _) in OptimalBoostInputs())
        {
            // A sample of the inputs keeps the run short. Every variant still sees mixed and Kanji-interleaved text.
            if (index++ % 4 != 0)
                continue;
            foreach (var options in variants)
            {
                // ISO-8859-1 refuses kanji, so those inputs are left out for that variant only.
                if (options.EciMode == EciMode.Iso8859_1 && text.Any(c => c > 'ÿ'))
                    continue;
                foreach (var requested in new[] { QREccLevel.L, QREccLevel.M, QREccLevel.Q })
                    CheckOptimalBoost(text, requested, options, failures);
            }
        }

        await Assert.That(failures).IsEmpty();
    }

    [Test]
    public async Task Boost_Optimal_Bytes_StopsOnlyWhereNoStreamFitsTheNextLevelAtTheVersion()
    {
        // The bytes forms plan the bytes as their own text, under no ECI header or the assignment given.
        var failures = new List<string>();
        var index = 0;
        foreach (var (text, _) in OptimalBoostInputs())
        {
            if (index++ % 4 != 0)
                continue;
            var data = System.Text.Encoding.UTF8.GetBytes(text);
            foreach (var eci in new int?[] { null, 26 })
            {
                foreach (var requested in new[] { QREccLevel.L, QREccLevel.M, QREccLevel.Q })
                    CheckOptimalBoost(data, eci, requested, failures);
            }
        }

        await Assert.That(failures).IsEmpty();
    }

    /// <summary>
    /// The boosted symbol keeps the unboosted version, equals the encode pinned to that version at the boosted level, and that pinned encode refuses the next level.
    /// The sizing and destination forms must agree with it.
    /// </summary>
    private static void CheckOptimalBoost(string text, QREccLevel requested, QRCodeGeneratorOptions options, List<string> failures)
    {
        var boostOptions = options with { BoostEccLevel = true };
        var boosted = QRCodeGenerator.Create(text, requested, boostOptions);
        var version = boosted.Version;
        var level = boosted.EccLevel;
        var pinned = options with { Version = QRVersionRange.Exactly(version) };
        var label = $"{requested} {options.Fnc1} {options.EciMode} {options.Version} {text}";

        if (version != QRCodeGenerator.Create(text, requested, options).Version)
            failures.Add($"version moved: {label}");
        if (level < QREccLevel.H && Fits(() => QRCodeGenerator.Create(text, level + 1, pinned)))
            failures.Add($"stopped at {level}: {label}");
        if (!boosted.GetRawData().AsSpan().SequenceEqual(QRCodeGenerator.Create(text, level, pinned).GetRawData()))
            failures.Add($"differs from the pinned encode: {label}");

        if (!QRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), requested, out var size, boostOptions) || size.Version != version)
        {
            failures.Add($"sizing disagrees: {label}");
            return;
        }
        var destination = new byte[size.BufferSize];
        var pinnedDestination = new byte[size.BufferSize];
        var written = QRCodeGenerator.Create(text.AsSpan(), requested, destination, boostOptions);
        var pinnedWritten = QRCodeGenerator.Create(text.AsSpan(), level, pinnedDestination, pinned);
        if (written != pinnedWritten || !destination.AsSpan().SequenceEqual(pinnedDestination))
            failures.Add($"destination differs: {label}");
    }

    private static void CheckOptimalBoost(byte[] data, int? eci, QREccLevel requested, List<string> failures)
    {
        var boostOptions = new QRCodeGeneratorOptions { BoostEccLevel = true };
        var boosted = QRCodeGenerator.Create(data, requested, boostOptions, eci);
        var version = boosted.Version;
        var level = boosted.EccLevel;
        var pinned = new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version) };
        var label = $"{requested} ECI {eci?.ToString() ?? "none"} {Convert.ToHexString(data)}";

        if (version != QRCodeGenerator.Create(data, requested, new QRCodeGeneratorOptions(), eci).Version)
            failures.Add($"version moved: {label}");
        if (level < QREccLevel.H && Fits(() => QRCodeGenerator.Create(data, level + 1, pinned, eci)))
            failures.Add($"stopped at {level}: {label}");
        if (!boosted.GetRawData().AsSpan().SequenceEqual(QRCodeGenerator.Create(data, level, pinned, eci).GetRawData()))
            failures.Add($"differs from the pinned encode: {label}");

        if (!QRCodeGenerator.TryGetRequiredBufferSize(data, requested, out var size, boostOptions, eci) || size.Version != version)
        {
            failures.Add($"sizing disagrees: {label}");
            return;
        }
        var destination = new byte[size.BufferSize];
        var pinnedDestination = new byte[size.BufferSize];
        var written = QRCodeGenerator.Create(data, requested, destination, boostOptions, eci);
        var pinnedWritten = QRCodeGenerator.Create(data, level, pinnedDestination, pinned, eci);
        if (written != pinnedWritten || !destination.AsSpan().SequenceEqual(pinnedDestination))
            failures.Add($"destination differs: {label}");
    }

    private static bool Fits(Func<QRCodeData> create)
    {
        try
        {
            _ = create();
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    // ---- interaction with the version range ------------------------------------------

    [Test]
    public async Task Boost_PinnedVersion_UsesThePaddingOfThatVersion()
    {
        // Version 10 is far larger than "HELLO" needs, so every level fits: boost lands on H.
        var options = new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(10), BoostEccLevel = true };
        var data = QRCodeGenerator.Create("HELLO", QREccLevel.L, options);

        await Assert.That(data.Version).IsEqualTo(10);
        await Assert.That(QRCodeDecoder.TryDecode(data, out _, out var info)).IsTrue();
        await Assert.That(info.EccLevel).IsEqualTo(QREccLevel.H);
    }

    [Test]
    public async Task Boost_ConstrainedRange_BoostsWithinTheChosenVersion()
    {
        var options = new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(5), BoostEccLevel = true };
        var data = QRCodeGenerator.Create("HELLO", QREccLevel.L, options);

        await Assert.That(data.Version).IsEqualTo(5);
        await Assert.That(QRCodeDecoder.TryDecode(data, out _, out var info)).IsTrue();
        await Assert.That(info.EccLevel).IsEqualTo(QREccLevel.H);
    }

    // ---- error contract is unchanged by boost ----------------------------------------

    [Test]
    public async Task Boost_ContentThatDoesNotFitTheRange_ReportsTheSameErrorAsWithoutBoost()
    {
        var tooLong = new string('A', 50);   // does not fit version 1 at any level

        var withoutBoost = Assert.Throws<ArgumentException>(() => QRCodeGenerator.Create(
            tooLong, QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(1) }));
        var withBoost = Assert.Throws<ArgumentException>(() => QRCodeGenerator.Create(
            tooLong, QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(1), BoostEccLevel = true }));

        await Assert.That(withBoost!.Message).IsEqualTo(withoutBoost!.Message);
        await Assert.That(withBoost.ParamName).IsEqualTo(withoutBoost.ParamName);
    }

    [Test]
    public async Task Boost_ContentThatDoesNotFitAnyVersion_ReportsTheSameErrorAsWithoutBoost()
    {
        // 5000 alphanumeric characters exceed the version 40 L capacity (4296). The
        // unconstrained overflow names no parameter on every path, and turning boost on
        // must not reclassify it as an error of the options.
        var tooLong = new string('A', 5000);

        var withoutBoost = Assert.Throws<ArgumentException>(() => QRCodeGenerator.Create(
            tooLong, QREccLevel.L, new QRCodeGeneratorOptions()));
        var withBoost = Assert.Throws<ArgumentException>(() => QRCodeGenerator.Create(
            tooLong, QREccLevel.L, new QRCodeGeneratorOptions { BoostEccLevel = true }));

        await Assert.That(withBoost!.Message).IsEqualTo(withoutBoost!.Message);
        await Assert.That(withBoost.ParamName).IsNull();
        await Assert.That(withoutBoost.ParamName).IsNull();
    }

    [Test]
    public async Task Boost_NegativeQuietZone_IsStillTheFirstErrorReported()
    {
        // Same precedence contract as ArgumentErrorPrecedenceTest: the argument error
        // wins over the fit, boost or not.
        var options = new QRCodeGeneratorOptions { QuietZoneSize = -1, BoostEccLevel = true };

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => QRCodeGenerator.Create("HELLO", QREccLevel.L, options));
        await Assert.That(error!.ParamName).IsEqualTo("quietZoneSize");
    }

    // ---- sizing is indifferent to boost ----------------------------------------------

    [Test]
    [MethodDataSource(nameof(BoostCases))]
    public async Task Boost_DoesNotChangeTheRequiredBufferSize(string text, QREccLevel requested, QREccLevel expectedBoosted, int expectedVersion)
    {
        _ = expectedBoosted;
        _ = expectedVersion;

        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), requested, out var without, new QRCodeGeneratorOptions())).IsTrue();
        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), requested, out var with, new QRCodeGeneratorOptions { BoostEccLevel = true })).IsTrue();

        await Assert.That(with).IsEqualTo(without);
    }

    // ---- boost off keeps the released symbol -----------------------------------------

    [Test]
    [Arguments("HELLO", QREccLevel.L)]
    [Arguments("HELLO WORLD 123", QREccLevel.M)]
    [Arguments("日本語のテキスト", QREccLevel.Q)]
    public async Task Boost_Off_ProducesTheReleasedOverloadSymbol(string text, QREccLevel ecc)
    {
        var released = QRCodeGenerator.Create(text, ecc);
        var viaOptions = QRCodeGenerator.Create(text, ecc, new QRCodeGeneratorOptions { BoostEccLevel = false });

        await Assert.That(viaOptions.GetRawData().AsSpan().SequenceEqual(released.GetRawData())).IsTrue();
    }

    // ---- round trip ------------------------------------------------------------------

    [Test]
    [Arguments("https://example.com/path?q=1")]
    [Arguments("Café déjà vu")]
    [Arguments("日本語のテキスト")]
    public async Task Boost_RoundTrips(string text)
    {
        var data = QRCodeGenerator.Create(text, QREccLevel.L, new QRCodeGeneratorOptions { BoostEccLevel = true });

        await Assert.That(QRCodeDecoder.TryDecode(data, out var decoded, out var info)).IsTrue();
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(info.EccLevel >= QREccLevel.L).IsTrue();
        await Assert.That(data.Version).IsEqualTo(QRCodeGenerator.Create(text, QREccLevel.L).Version);
    }

    // ---- image builder ---------------------------------------------------------------

    [Test]
    public async Task Builder_WithErrorCorrectionBoost_MatchesThePreBoostedData()
    {
        var boostedData = QRCodeGenerator.Create("HELLO", QREccLevel.L, new QRCodeGeneratorOptions { BoostEccLevel = true });

        var viaBuilder = new QRCodeImageBuilder("HELLO", QREccLevel.L, new QRCodeGeneratorOptions { BoostEccLevel = true })
            .ToByteArray();
        var viaData = new QRCodeImageBuilder(boostedData).ToByteArray();

        await Assert.That(viaBuilder).IsEquivalentTo(viaData, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Builder_WithoutBoost_KeepsTheRequestedLevel()
    {
        var unboostedData = QRCodeGenerator.Create("HELLO", QREccLevel.L);

        var viaBuilder = new QRCodeImageBuilder("HELLO", QREccLevel.L)
            .ToByteArray();
        var viaData = new QRCodeImageBuilder(unboostedData).ToByteArray();

        await Assert.That(viaBuilder).IsEquivalentTo(viaData, CollectionOrdering.Matching);
    }
}
