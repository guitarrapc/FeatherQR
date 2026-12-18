using FeatherQR.Gs1;
using FeatherQR.Gs1.Internals;

namespace FeatherQR.Tests;

/// <summary>
/// The GS1 entry points member by member. Each of the fourteen members passes its own arguments on, so what one
/// member is held to here every member is held to: the level it writes at, the order in which it reports a wrong
/// argument and wrong data, the century it reads a two-digit year in, and whether it reads text that is longer
/// than any symbol holds. What one signature cannot show follows:
/// which form a bare third argument selects and what it writes, the destination forms' errors for a buffer that
/// is too small and for content that does not fit, the stem's share of the URI buffer, and text too long for any
/// symbol.
/// </summary>
public class Gs1SymbolMemberTest
{
    private const string Gtin = "09506000134352";

    /// <summary>
    /// One member behind a signature all fourteen share: the text, the level (0 for M, 1 for H, anything else an
    /// undefined value), the FNC1 option and the ECI option. The result is the size in bytes of the symbol written or
    /// sized, or -1 where a size form answers <c>false</c>.
    /// </summary>
    public sealed record Member(string Name, bool IsLink, bool IsRmQr, bool IsSizeForm, Func<string, int, Fnc1Mode, EciMode, int> Run)
    {
        public int Bytes(string text, int level, Fnc1Mode fnc1, EciMode eci = EciMode.Default) => Run(text, level, fnc1, eci);

        public override string ToString() => Name;
    }

    private static QREccLevel Qr(int level) => level switch { 0 => QREccLevel.M, 1 => QREccLevel.H, _ => (QREccLevel)9 };

    private static RmQREccLevel Rm(int level) => level switch { 0 => RmQREccLevel.M, 1 => RmQREccLevel.H, _ => (RmQREccLevel)9 };

    public static IEnumerable<Func<Member>> Members()
    {
        yield return () => new("QRCodeGenerator.CreateGs1", false, false, false, (text, level, fnc1, eci) =>
        {
            var data = QRCodeGenerator.CreateGs1(text, Qr(level), new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci });
            return data.Size * data.Size;
        });
        yield return () => new("QRCodeGenerator.CreateGs1 (destination)", false, false, false, (text, level, fnc1, eci)
            => QRCodeGenerator.CreateGs1(text, Qr(level), new byte[40_000], new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }));
        yield return () => new("QRCodeGenerator.TryGetRequiredBufferSizeGs1", false, false, true, (text, level, fnc1, eci)
            => QRCodeGenerator.TryGetRequiredBufferSizeGs1(text, Qr(level), out var size, new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }) ? size.BufferSize : -1);
        yield return () => new("QRCodeGenerator.CreateGs1DigitalLink", true, false, false, (text, level, fnc1, eci) =>
        {
            var data = QRCodeGenerator.CreateGs1DigitalLink(text, Qr(level), new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }, null);
            return data.Size * data.Size;
        });
        yield return () => new("QRCodeGenerator.CreateGs1DigitalLink (options only)", true, false, false, (text, level, fnc1, eci) =>
        {
            var options = new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci };
            var data = QRCodeGenerator.CreateGs1DigitalLink(text, Qr(level), in options);
            return data.Size * data.Size;
        });
        yield return () => new("QRCodeGenerator.CreateGs1DigitalLink (destination)", true, false, false, (text, level, fnc1, eci)
            => QRCodeGenerator.CreateGs1DigitalLink(text, Qr(level), new byte[40_000], new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }));
        yield return () => new("QRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink", true, false, true, (text, level, fnc1, eci)
            => QRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(text, Qr(level), out var size, new QRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }) ? size.BufferSize : -1);

        yield return () => new("RmQRCodeGenerator.CreateGs1", false, true, false, (text, level, fnc1, eci) =>
        {
            var data = RmQRCodeGenerator.CreateGs1(text, Rm(level), new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci });
            return data.Width * data.Height;
        });
        yield return () => new("RmQRCodeGenerator.CreateGs1 (destination)", false, true, false, (text, level, fnc1, eci)
            => RmQRCodeGenerator.CreateGs1(text, Rm(level), new byte[40_000], new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }));
        yield return () => new("RmQRCodeGenerator.TryGetRequiredBufferSizeGs1", false, true, true, (text, level, fnc1, eci)
            => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(text, Rm(level), out var size, new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }) ? size.BufferSize : -1);
        yield return () => new("RmQRCodeGenerator.CreateGs1DigitalLink", true, true, false, (text, level, fnc1, eci) =>
        {
            var data = RmQRCodeGenerator.CreateGs1DigitalLink(text, Rm(level), new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }, null);
            return data.Width * data.Height;
        });
        yield return () => new("RmQRCodeGenerator.CreateGs1DigitalLink (options only)", true, true, false, (text, level, fnc1, eci) =>
        {
            var options = new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci };
            var data = RmQRCodeGenerator.CreateGs1DigitalLink(text, Rm(level), in options);
            return data.Width * data.Height;
        });
        yield return () => new("RmQRCodeGenerator.CreateGs1DigitalLink (destination)", true, true, false, (text, level, fnc1, eci)
            => RmQRCodeGenerator.CreateGs1DigitalLink(text, Rm(level), new byte[40_000], new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }));
        yield return () => new("RmQRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink", true, true, true, (text, level, fnc1, eci)
            => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(text, Rm(level), out var size, new RmQRCodeGeneratorOptions { Fnc1 = fnc1, EciMode = eci }) ? size.BufferSize : -1);
    }

    /// <summary>The size the core gives the string the member ends in: the element string under FNC1 in first position, or the URI as plain text.</summary>
    private static int SizedByTheCore(Member member, string hri, int level)
    {
        if (!Gs1ElementString.TryFromHri(hri, out var elementString, out var error))
            throw new InvalidOperationException($"the text is not valid (AI) text: {error}");
        var content = elementString;
        if (member.IsLink && !Gs1ElementString.TryToDigitalLink(elementString, out content, out error))
            throw new InvalidOperationException($"the data has no URI: {error}");
        var fnc1 = member.IsLink ? Fnc1Mode.None : Fnc1Mode.FirstPosition;
        if (member.IsRmQr)
            return RmQRCodeGenerator.TryGetRequiredBufferSize(content, Rm(level), out var rmqr, new RmQRCodeGeneratorOptions { Fnc1 = fnc1 }) ? rmqr.BufferSize : -1;
        return QRCodeGenerator.TryGetRequiredBufferSize(content, Qr(level), out var qr, new QRCodeGeneratorOptions { Fnc1 = fnc1 }) ? qr.BufferSize : -1;
    }

    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_WritesAtTheLevelAsked(Member member)
    {
        const string hri = "(01)09506000134352(10)ABC123";
        var atM = SizedByTheCore(member, hri, 0);
        var atH = SizedByTheCore(member, hri, 1);
        await Assert.That(atM).IsGreaterThan(0);
        await Assert.That(atH).IsGreaterThan(atM).Because("the premise: this data needs a larger symbol at H than at M, so a member that ignored the level would show");

        await Assert.That(member.Bytes(hri, 0, default)).IsEqualTo(atM);
        await Assert.That(member.Bytes(hri, 1, default)).IsEqualTo(atH);
    }

    /// <summary>
    /// Create reports a wrong argument before wrong content. The entry points read the data before they reach
    /// Create, so each has to keep that order itself: for the FNC1 mode it refuses, and for a level Create refuses.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_ReportsARefusedFnc1ModeOrLevel_BeforeRefusedData(Member member)
    {
        const string refused = "(01)09506000134353";
        await Assert.That(() => member.Bytes(refused, 0, default)).Throws<Gs1FormatException>().Because("the premise: alone, the data is refused as data");

        // CreateGs1 refuses second position, and CreateGs1DigitalLink any mode.
        var mode = member.IsLink ? Fnc1Mode.FirstPosition : Fnc1Mode.SecondPosition(1);
        var byMode = await Assert.That(() => member.Bytes(refused, 0, mode)).ThrowsExactly<ArgumentException>();
        await Assert.That(byMode!.ParamName).IsEqualTo("options");

        var byLevel = await Assert.That(() => member.Bytes(refused, 9, default)).ThrowsExactly<ArgumentOutOfRangeException>();
        await Assert.That(byLevel!.ParamName).IsEqualTo("eccLevel");
    }

    /// <summary>
    /// A GS1 QR Code carries no ECI header (General Specifications 5.7.2, 5.7.3), so the members that write FNC1 in first
    /// position refuse any ECI mode but the default, valid or not, as they refuse second position: before the data.
    /// A Digital Link URI is plain QR, where no such rule holds, so those members write the ECI asked for.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_AnEciMode_IsRefusedUnderFnc1Only(Member member)
    {
        const string valid = "(01)09506000134352(10)ABC123";
        const string refused = "(01)09506000134353";
        foreach (var eci in new[] { EciMode.Iso8859_1, EciMode.Utf8, (EciMode)99 })
        {
            if (member.IsLink)
            {
                if (Enum.IsDefined(eci))
                    await Assert.That(member.Bytes(valid, 0, default, eci)).IsGreaterThan(0).Because(eci.ToString());
                continue;
            }

            var byEci = await Assert.That(() => member.Bytes(valid, 0, default, eci)).ThrowsExactly<ArgumentException>().Because(eci.ToString());
            await Assert.That(byEci!.ParamName).IsEqualTo("options");
            var beforeData = await Assert.That(() => member.Bytes(refused, 0, default, eci)).ThrowsExactly<ArgumentException>().Because(eci.ToString());
            await Assert.That(beforeData!.ParamName).IsEqualTo("options");
        }
    }

    /// <summary>
    /// Refused data is the data layer's error, the kind and the place in the caller's text, from the size forms as from the Create forms.
    /// A size form that answered <c>false</c> would tell the caller the data does not fit.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_RefusedData_ThrowsTheDataLayersError(Member member)
    {
        foreach (var text in new[] { "(01)09506000134353", "0109506000134353", "(01)" + Gtin + "(17)201399", "" })
        {
            var expected = default(Gs1Error);
            var taken = text.StartsWith('(')
                ? Gs1ElementString.TryFromHri(text, out _, out expected)
                : Gs1ElementString.TryValidate(text, out expected);
            await Assert.That(taken).IsFalse().Because($"the premise: \"{text}\" is not GS1 data");

            var thrown = await Assert.That(() => member.Bytes(text, 0, default)).Throws<Gs1FormatException>().Because(text);
            await Assert.That(thrown!.Error).IsEqualTo(expected).Because(text);
        }
    }

    /// <summary>
    /// Valid data whose symbol content no symbol holds at the level is content that does not fit: a size form answers
    /// <c>false</c>, and a Create form throws the fit's error, not the data's. The Digital Link members take long values
    /// a URI percent-encodes, since a URI writes an AI repeated with one value once.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_ValidDataThatDoesNotFit_IsTheFitsAnswer(Member member)
    {
        var text = member.IsLink
            ? "(01)" + Gtin + string.Concat(Enumerable.Range(91, 9).Select(ai => $"({ai})" + new string('/', 90)))
            : "(01)" + Gtin + string.Concat(Enumerable.Repeat("(20)12", 900));
        await Assert.That(SizedByTheCore(member, text, 1)).IsEqualTo(-1).Because("the premise: the data is valid and the core fits its content in no symbol at H");

        if (member.IsSizeForm)
        {
            await Assert.That(member.Bytes(text, 1, default)).IsEqualTo(-1);
        }
        else
        {
            var thrown = await Assert.That(() => member.Bytes(text, 1, default)).Throws<ArgumentException>();
            await Assert.That(thrown!.ParamName).IsNotEqualTo("destination");
        }
    }

    /// <summary>
    /// 29 February of year 00 is a date only where 00 means 2000, so whether a member takes it shows the century it
    /// resolved the year in. The public members take no year, so the expectation is the data layer's verdict under
    /// the same clock.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_ResolvesATwoDigitYearAsTheDataLayerDoes(Member member)
    {
        const string leapDay = "(01)09520123456788(17)000229";
        var taken = Gs1ElementString.TryFromHri(leapDay, out _, out var error);
        if (taken)
            await Assert.That(member.Bytes(leapDay, 0, default)).IsGreaterThan(0);
        else
            await Assert.That((await Assert.That(() => member.Bytes(leapDay, 0, default)).Throws<Gs1FormatException>())!.Error.Kind).IsEqualTo(error.Kind);
    }

    // The Digital Link form that takes options and no stem

    /// <summary>
    /// A bare <c>default</c> or a target-typed <c>new()</c> as the third argument is the options, as it is for
    /// Create and CreateGs1. With only the forms that end in an optional stem the destination form would be the
    /// better match for it. The declared types below are what make this a test: the destination form returns an int.
    /// </summary>
    [Test]
    public async Task CreateGs1DigitalLink_ABareDefaultOrTargetTypedThirdArgument_IsTheOptions()
    {
        const string hri = "(01)09506000134352(10)ABC123";

        QRCodeData expected = QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M);
        QRCodeData byDefault = QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M, default);
        QRCodeData byName = Gs1QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M, default);
        QRCodeData byNew = QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M, new() { QuietZoneSize = 0 });
        await Assert.That(byDefault.Size).IsEqualTo(expected.Size);
        await Assert.That(byName.Size).IsEqualTo(expected.Size);
        await Assert.That(byNew.Size).IsEqualTo(expected.Size - 8).Because("the options reached Create: no quiet zone of four modules a side");
        await Assert.That(QRCodeDecoder.TryDecode(byDefault, out var canonical)).IsTrue();
        await Assert.That(canonical).IsEqualTo("https://id.gs1.org/01/09506000134352/10/ABC123").Because("the options-only form writes under the canonical stem, which a size cannot show");

        RmQRCodeData rmqrExpected = RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M);
        RmQRCodeData rmqrByDefault = RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, default);
        RmQRCodeData rmqrByName = Gs1RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, default);
        RmQRCodeData rmqrByNew = RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, new() { QuietZoneSize = 0 });
        await Assert.That((rmqrByDefault.Width, rmqrByDefault.Height)).IsEqualTo((rmqrExpected.Width, rmqrExpected.Height));
        await Assert.That((rmqrByName.Width, rmqrByName.Height)).IsEqualTo((rmqrExpected.Width, rmqrExpected.Height));
        await Assert.That(rmqrByNew.Width).IsLessThan(rmqrExpected.Width).Because("the options reached Create: no quiet zone");
        await Assert.That(RmQRCodeDecoder.TryDecode(rmqrByDefault, out var rmqrCanonical)).IsTrue();
        await Assert.That(rmqrCanonical).IsEqualTo("https://id.gs1.org/01/09506000134352/10/ABC123");

        // The forms beside it keep their callers: the stem by name, and the destination by its type.
        QRCodeData withStem = QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M, stem: "https://brand.example.com");
        await Assert.That(QRCodeDecoder.TryDecode(withStem, out var uri)).IsTrue();
        await Assert.That(uri).StartsWith("https://brand.example.com/01/");
        int written = QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M, new byte[40_000]);
        await Assert.That(written).IsEqualTo(expected.Size * expected.Size);
    }

    /// <summary>The options-only form refuses what the form with a stem refuses.</summary>
    [Test]
    public async Task CreateGs1DigitalLink_TheOptionsOnlyForm_RefusesAnFnc1ModeAndBadData()
    {
        const string hri = "(01)09506000134352";
        var first = new QRCodeGeneratorOptions { Fnc1 = Fnc1Mode.FirstPosition };
        var refusedMode = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.M, in first)).ThrowsExactly<ArgumentException>();
        await Assert.That(refusedMode!.ParamName).IsEqualTo("options");
        var rmqrFirst = new RmQRCodeGeneratorOptions { Fnc1 = Fnc1Mode.FirstPosition };
        var rmqrRefusedMode = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, in rmqrFirst)).ThrowsExactly<ArgumentException>();
        await Assert.That(rmqrRefusedMode!.ParamName).IsEqualTo("options");

        var noKey = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink("(410)1234567890128", QREccLevel.M, default)).Throws<Gs1FormatException>();
        await Assert.That(noKey!.Error.Kind).IsEqualTo(Gs1ErrorKind.MissingPrimaryKey);
        var rmqrNoKey = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink("(410)1234567890128", RmQREccLevel.M, default)).Throws<Gs1FormatException>();
        await Assert.That(rmqrNoKey!.Error.Kind).IsEqualTo(Gs1ErrorKind.MissingPrimaryKey);
    }

    // A destination that is too small

    /// <summary>
    /// Create's own error for a short destination names Create's sizing member, which sizes the caller's text as
    /// plain text and so answers for another symbol. The destination forms name the member that sizes theirs, with
    /// the size that member gives for the same level and options. The cases differ in the level, the quiet zone
    /// and the version, each of which changes the size of this data, as FNC1 does. The destinations are empty and
    /// one byte short, so the size in the message cannot be read off the destination.
    /// </summary>
    [Test]
    public async Task DestinationForms_ADestinationTooSmall_NamesTheMemberThatSizesIt()
    {
        const string hri = "(01)09506000134352(10)ABC123(17)201225";
        await Assert.That(Gs1ElementString.TryFromHri(hri, out var elementString, out _)).IsTrue();

        var sizes = new List<int>();
        var linkSizes = new List<int>();
        var cases = new[]
        {
            (QREccLevel.M, default(QRCodeGeneratorOptions)),
            (QREccLevel.H, default),
            (QREccLevel.M, new QRCodeGeneratorOptions { QuietZoneSize = 0 }),
            (QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(10) }),
        };
        foreach (var (level, options) in cases)
        {
            await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1(hri, level, out var size, options)).IsTrue();
            sizes.Add(size.BufferSize);
            await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(hri, level, out var linkSize, options)).IsTrue();
            linkSizes.Add(linkSize.BufferSize);
            foreach (var missing in new[] { 1, size.BufferSize })
            {
                var length = size.BufferSize - missing;
                var thrown = await Assert.That(() => QRCodeGenerator.CreateGs1(hri, level, new byte[length], options)).ThrowsExactly<ArgumentException>();
                await Assert.That(thrown!.ParamName).IsEqualTo("destination");
                await Assert.That(thrown.Message).StartsWith($"Destination buffer too small: {size.BufferSize} bytes required, got {length} bytes. Use TryGetRequiredBufferSizeGs1 to calculate the required size.");

                length = linkSize.BufferSize - (missing == 1 ? 1 : linkSize.BufferSize);
                thrown = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, level, new byte[length], options)).ThrowsExactly<ArgumentException>();
                await Assert.That(thrown!.ParamName).IsEqualTo("destination");
                await Assert.That(thrown.Message).StartsWith($"Destination buffer too small: {linkSize.BufferSize} bytes required, got {length} bytes. Use TryGetRequiredBufferSizeGs1DigitalLink to calculate the required size.");
            }

            await Assert.That(QRCodeGenerator.CreateGs1(hri, level, new byte[size.BufferSize], options)).IsEqualTo(size.BufferSize);
            await Assert.That(QRCodeGenerator.CreateGs1DigitalLink(hri, level, new byte[linkSize.BufferSize], options)).IsEqualTo(linkSize.BufferSize);
        }

        await Assert.That(sizes.Distinct().Count()).IsEqualTo(cases.Length).Because("the premise: the level, the quiet zone and the version each change the GS1 symbol's size");
        await Assert.That(linkSizes.Distinct().Count()).IsEqualTo(cases.Length).Because("the premise: and the Digital Link symbol's");
        var withoutFnc1Single = new QRCodeGeneratorOptions { Segmentation = QRSegmentation.Single };

        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1(hri, QREccLevel.M, out var withoutFnc1Fnc1, withoutFnc1Single)).IsTrue();

        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(elementString, QREccLevel.M, out var withoutFnc1, withoutFnc1Single)).IsTrue();

        await Assert.That(withoutFnc1.BufferSize).IsNotEqualTo(withoutFnc1Fnc1.BufferSize).Because("the premise: so does FNC1, read in one mode, where no plan absorbs the indicator's bits");

        var rmqrSizes = new List<int>();
        var rmqrLinkSizes = new List<int>();
        var rmqrCases = new[]
        {
            (RmQREccLevel.M, default(RmQRCodeGeneratorOptions)),
            (RmQREccLevel.H, default),
            (RmQREccLevel.M, new RmQRCodeGeneratorOptions { QuietZoneSize = 0 }),
            (RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R17x139 }),
        };
        foreach (var (level, options) in rmqrCases)
        {
            await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(hri, level, out var size, options)).IsTrue();
            rmqrSizes.Add(size.BufferSize);
            await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(hri, level, out var linkSize, options)).IsTrue();
            rmqrLinkSizes.Add(linkSize.BufferSize);
            foreach (var missing in new[] { 1, size.BufferSize })
            {
                var length = size.BufferSize - missing;
                var thrown = await Assert.That(() => RmQRCodeGenerator.CreateGs1(hri, level, new byte[length], options)).ThrowsExactly<ArgumentException>();
                await Assert.That(thrown!.ParamName).IsEqualTo("destination");
                await Assert.That(thrown.Message).StartsWith($"Destination buffer too small: {size.BufferSize} bytes required, got {length} bytes. Use TryGetRequiredBufferSizeGs1 to calculate the required size.");

                length = linkSize.BufferSize - (missing == 1 ? 1 : linkSize.BufferSize);
                thrown = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, level, new byte[length], options)).ThrowsExactly<ArgumentException>();
                await Assert.That(thrown!.ParamName).IsEqualTo("destination");
                await Assert.That(thrown.Message).StartsWith($"Destination buffer too small: {linkSize.BufferSize} bytes required, got {length} bytes. Use TryGetRequiredBufferSizeGs1DigitalLink to calculate the required size.");
            }

            await Assert.That(RmQRCodeGenerator.CreateGs1(hri, level, new byte[size.BufferSize], options)).IsEqualTo(size.BufferSize);
            await Assert.That(RmQRCodeGenerator.CreateGs1DigitalLink(hri, level, new byte[linkSize.BufferSize], options)).IsEqualTo(linkSize.BufferSize);
        }

        await Assert.That(rmqrSizes.Distinct().Count()).IsEqualTo(rmqrCases.Length).Because("the premise: the level, the quiet zone and the version each change the rMQR symbol's size");
        await Assert.That(rmqrLinkSizes.Distinct().Count()).IsEqualTo(rmqrCases.Length).Because("the premise: and the rMQR Digital Link symbol's");
        var rmqrWithoutFnc1Single = new RmQRCodeGeneratorOptions { Segmentation = RmQRSegmentation.Single };

        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(hri, RmQREccLevel.M, out var rmqrWithoutFnc1Fnc1, rmqrWithoutFnc1Single)).IsTrue();

        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSize(elementString, RmQREccLevel.M, out var rmqrWithoutFnc1, rmqrWithoutFnc1Single)).IsTrue();

        await Assert.That(rmqrWithoutFnc1.BufferSize).IsNotEqualTo(rmqrWithoutFnc1Fnc1.BufferSize).Because("the premise: so does FNC1, read in one mode, where no plan absorbs the indicator's bits");

        // Data that is refused is still reported before the destination, which no member can size without it.
        await Assert.That(() => QRCodeGenerator.CreateGs1("(01)09506000134353", QREccLevel.M, new byte[1])).Throws<Gs1FormatException>();
        await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink("(01)09506000134353", RmQREccLevel.M, new byte[1])).Throws<Gs1FormatException>();
    }

    /// <summary>
    /// Content that fits no symbol under the options is the fit's error from a destination form too, and not the
    /// short destination's. Both are an ArgumentException, so the message and the parameter name are what tell
    /// them apart, and the data form's exception for the same call is the expectation.
    /// </summary>
    [Test]
    public async Task DestinationForms_ContentThatDoesNotFit_IsReportedAsTheDataFormReportsIt()
    {
        const string hri = "(01)09506000134352(10)ABC123(17)201225";
        var destination = new byte[40_000];

        var versionOne = new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(1) };
        var fit = await Assert.That(() => QRCodeGenerator.CreateGs1(hri, QREccLevel.H, versionOne)).ThrowsExactly<ArgumentException>();
        var fromDestinationForm = await Assert.That(() => QRCodeGenerator.CreateGs1(hri, QREccLevel.H, destination, versionOne)).ThrowsExactly<ArgumentException>();
        await Assert.That((fromDestinationForm!.ParamName, fromDestinationForm.Message)).IsEqualTo((fit!.ParamName, fit.Message));
        await Assert.That(fromDestinationForm.ParamName).IsNotEqualTo("destination");
        fit = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.H, versionOne, null)).ThrowsExactly<ArgumentException>();
        fromDestinationForm = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.H, destination, versionOne)).ThrowsExactly<ArgumentException>();
        await Assert.That((fromDestinationForm!.ParamName, fromDestinationForm.Message)).IsEqualTo((fit!.ParamName, fit.Message));
        await Assert.That(fromDestinationForm.ParamName).IsNotEqualTo("destination");

        var smallest = new RmQRCodeGeneratorOptions { Version = RmQRVersion.R7x43 };
        fit = await Assert.That(() => RmQRCodeGenerator.CreateGs1(hri, RmQREccLevel.H, smallest)).ThrowsExactly<ArgumentException>();
        fromDestinationForm = await Assert.That(() => RmQRCodeGenerator.CreateGs1(hri, RmQREccLevel.H, destination, smallest)).ThrowsExactly<ArgumentException>();
        await Assert.That((fromDestinationForm!.ParamName, fromDestinationForm.Message)).IsEqualTo((fit!.ParamName, fit.Message));
        await Assert.That(fromDestinationForm.ParamName).IsNotEqualTo("destination");
        fit = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.H, smallest, null)).ThrowsExactly<ArgumentException>();
        fromDestinationForm = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.H, destination, smallest)).ThrowsExactly<ArgumentException>();
        await Assert.That((fromDestinationForm!.ParamName, fromDestinationForm.Message)).IsEqualTo((fit!.ParamName, fit.Message));
        await Assert.That(fromDestinationForm.ParamName).IsNotEqualTo("destination");
    }

    // The stem's share of the URI buffer

    /// <summary>
    /// The URI buffer is sized from the text and the stem. Here the stem alone takes the URI past the stack buffer
    /// while three times the text stays far inside it, so a size that left the stem out would hold too little.
    /// </summary>
    [Test]
    public async Task CreateGs1DigitalLink_AStemThatTakesTheUriPastTheStackBuffer_WritesTheSameSymbol()
    {
        const string hri = "(01)09506000134352";
        var stem = "https://brand.example.com/" + new string('a', 469);
        await Assert.That(Gs1ElementString.TryToDigitalLink("0109506000134352", out var uri, out var error, stem)).IsTrue().Because(error.ToString());
        await Assert.That(uri.Length).IsGreaterThan(Gs1SymbolData.StackLimit).Because("the premise: the URI does not fit the stack buffer");
        await Assert.That(3 * hri.Length + 2).IsLessThan(Gs1SymbolData.StackLimit).Because("the premise: without the stem the size would stay in the stack buffer");

        var composed = QRCodeGenerator.Create(uri, QREccLevel.L);
        var data = QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.L, stem: stem);
        await Assert.That(QRCodeDecoder.TryDecode(data, out var decoded)).IsTrue();
        await Assert.That(decoded).IsEqualTo(uri);
        await Assert.That(data.Version).IsEqualTo(composed.Version);
        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(hri, QREccLevel.L, out var size, stem: stem)).IsTrue();
        await Assert.That(size.Version).IsEqualTo(composed.Version);
        await Assert.That(QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.L, new byte[size.BufferSize], stem: stem)).IsEqualTo(size.BufferSize);

        // No rMQR symbol holds a URI of this length, which is content that does not fit and not a fault of the data.
        await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, stem: stem)).ThrowsExactly<ArgumentException>();
        await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, new byte[40_000], stem: stem)).ThrowsExactly<ArgumentException>();
        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(hri, RmQREccLevel.M, out _, stem: stem)).IsFalse();
    }

    // A URI longer than any symbol holds

    /// <summary>
    /// The URI buffer holds one character more than the symbol's capacity, so its length depends on the text only below that.
    /// Three times a long text passes the int range, and the length still caps. rMQR's cap fits the stack buffer.
    /// </summary>
    [Test]
    [Arguments(0, 18, Gs1SymbolData.StandardQrCapacity, 20)]
    [Arguments(100, 18, Gs1SymbolData.StandardQrCapacity, 320)]
    [Arguments(2_356, 18, Gs1SymbolData.StandardQrCapacity, 7_088)]
    [Arguments(2_357, 18, Gs1SymbolData.StandardQrCapacity, 7_090)]
    [Arguments(400_000_000, 18, Gs1SymbolData.StandardQrCapacity, 7_090)]
    [Arguments(716_000_000, 18, Gs1SymbolData.StandardQrCapacity, 7_090)]
    [Arguments(int.MaxValue, int.MaxValue, Gs1SymbolData.StandardQrCapacity, 7_090)]
    [Arguments(716_000_000, 18, Gs1SymbolData.RmQrCapacity, 362)]
    public async Task UriBufferLength_IsTheBound_CappedOnePastTheCapacity(int textLength, int stemLength, int capacity, int expected)
    {
        await Assert.That(Gs1SymbolData.UriBufferLength(textLength, stemLength, capacity)).IsEqualTo(expected);
        await Assert.That(Gs1SymbolData.UriBufferLength(textLength, stemLength, Gs1SymbolData.RmQrCapacity)).IsLessThanOrEqualTo(Gs1SymbolData.StackLimit);
    }

    /// <summary>
    /// A URI longer than the most a symbol holds fits no version, whatever the options narrow. Every Create form says so as
    /// the core says content does not fit: an <see cref="ArgumentException"/> that names no parameter, after the options are checked.
    /// The size forms answer <c>false</c>.
    /// </summary>
    [Test]
    public async Task CreateGs1DigitalLink_AUriPastEveryVersion_DoesNotFit()
    {
        const string hri = "(01)09506000134352";
        var qrStem = "https://brand.example.com/" + new string('a', Gs1SymbolData.StandardQrCapacity);
        await Assert.That(Gs1ElementString.TryToDigitalLink("0109506000134352", out var qrUri, out var error, qrStem)).IsTrue().Because(error.ToString());
        await Assert.That(qrUri.Length).IsGreaterThan(Gs1SymbolData.StandardQrCapacity).Because("the premise: no QR Code holds the URI");

        var narrowed = new QRCodeGeneratorOptions { Version = QRVersionRange.AtMost(10) };
        foreach (var options in new[] { default, narrowed })
        {
            var fromData = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.L, options, qrStem)).ThrowsExactly<ArgumentException>();
            await Assert.That(fromData!.ParamName).IsNull();
            await Assert.That(fromData.Message).Contains("7,089");
            var fromDestination = await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, QREccLevel.L, new byte[40_000], options, qrStem)).ThrowsExactly<ArgumentException>();
            await Assert.That((fromDestination!.ParamName, fromDestination.Message)).IsEqualTo((fromData.ParamName, fromData.Message));
            await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(hri, QREccLevel.L, out _, options, qrStem)).IsFalse();
        }
        await Assert.That(() => QRCodeGenerator.CreateGs1DigitalLink(hri, (QREccLevel)9, default, qrStem)).ThrowsExactly<ArgumentOutOfRangeException>()
            .Because("the options are checked before the data is found not to fit");

        var rmqrStem = "https://brand.example.com/" + new string('a', Gs1SymbolData.RmQrCapacity);
        var fromRmqr = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, default, rmqrStem)).ThrowsExactly<ArgumentException>();
        await Assert.That(fromRmqr!.ParamName).IsNull();
        await Assert.That(fromRmqr.Message).Contains("361");
        var fromRmqrDestination = await Assert.That(() => RmQRCodeGenerator.CreateGs1DigitalLink(hri, RmQREccLevel.M, new byte[40_000], default, rmqrStem)).ThrowsExactly<ArgumentException>();
        await Assert.That((fromRmqrDestination!.ParamName, fromRmqrDestination.Message)).IsEqualTo((fromRmqr.ParamName, fromRmqr.Message));
        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1DigitalLink(hri, RmQREccLevel.M, out _, default, rmqrStem)).IsFalse();
    }

    // Text too long for any symbol

    /// <summary>The two capacities the size forms compare a text's length with are the core's: one digit more fits no symbol.</summary>
    [Test]
    public async Task Capacities_AreTheMostDigitsTheCoreSizes()
    {
        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(new string('1', Gs1SymbolData.StandardQrCapacity), QREccLevel.L, out _)).IsTrue();
        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSize(new string('1', Gs1SymbolData.StandardQrCapacity + 1), QREccLevel.L, out _)).IsFalse();
        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSize(new string('1', Gs1SymbolData.RmQrCapacity), RmQREccLevel.M, out _)).IsTrue();
        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSize(new string('1', Gs1SymbolData.RmQrCapacity + 1), RmQREccLevel.M, out _)).IsFalse();
    }

    /// <summary>The length that answers for a size form: more than the capacity for an element string, and more than twice the capacity for (AI) text.</summary>
    [Test]
    public async Task IsPastCapacity_IsOneCharacterPastTheCapacity_AndPastTwiceItForAiText()
    {
        await Assert.That(Gs1SymbolData.IsPastCapacity(new string('1', 100), 100)).IsFalse();
        await Assert.That(Gs1SymbolData.IsPastCapacity(new string('1', 101), 100)).IsTrue();
        await Assert.That(Gs1SymbolData.IsPastCapacity("(" + new string('1', 199), 100)).IsFalse();
        await Assert.That(Gs1SymbolData.IsPastCapacity("(" + new string('1', 200), 100)).IsTrue();
        await Assert.That(Gs1SymbolData.IsPastCapacity("", 0)).IsFalse();
    }

    /// <summary>
    /// A size form answers <c>false</c> for text longer than any symbol holds, a wrong option is still reported
    /// first, and the longest data that fits is still sized. That the answer comes from the length, before the
    /// checks, is the test after this one.
    /// </summary>
    [Test]
    public async Task TryGetRequiredBufferSizeGs1_TextTooLongForAnySymbol_IsRefused()
    {
        // (01) and then (91)A 19,996 times: valid data, since an AI may repeat with one value.
        var tooLong = "01" + Gtin + string.Concat(Enumerable.Repeat("91A\u001D", 19_996));
        var tooLongAsAiText = "(01)" + Gtin + string.Concat(Enumerable.Repeat("(91)A", 19_996));
        await Assert.That(tooLong.Length).IsGreaterThan(Gs1SymbolData.StandardQrCapacity);
        await Assert.That(tooLongAsAiText.Length).IsGreaterThan(2 * Gs1SymbolData.StandardQrCapacity);

        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, QREccLevel.L, out _)).IsFalse();
        await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLongAsAiText, QREccLevel.L, out _)).IsFalse();
        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, RmQREccLevel.M, out _)).IsFalse();
        await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLongAsAiText, RmQREccLevel.M, out _)).IsFalse();

        var second = new QRCodeGeneratorOptions { Fnc1 = Fnc1Mode.SecondPosition(1) };
        await Assert.That(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, QREccLevel.L, out _, second)).ThrowsExactly<ArgumentException>();
        await Assert.That(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, (QREccLevel)9, out _)).ThrowsExactly<ArgumentOutOfRangeException>();
        var rmqrSecond = new RmQRCodeGeneratorOptions { Fnc1 = Fnc1Mode.SecondPosition(1) };
        await Assert.That(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, RmQREccLevel.M, out _, rmqrSecond)).ThrowsExactly<ArgumentException>();
        await Assert.That(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, (RmQREccLevel)9, out _)).ThrowsExactly<ArgumentOutOfRangeException>();
        var utf8 = new QRCodeGeneratorOptions { EciMode = EciMode.Utf8 };
        await Assert.That(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, QREccLevel.L, out _, utf8)).ThrowsExactly<ArgumentException>();
        var rmqrUtf8 = new RmQRCodeGeneratorOptions { EciMode = EciMode.Utf8 };
        await Assert.That(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, RmQREccLevel.M, out _, rmqrUtf8)).ThrowsExactly<ArgumentException>();

        // Second position and an ECI mode are refused before the length is looked at. An option Create refuses is one only the
        // check beside the length's answer can report.
        var badQuietZone = new QRCodeGeneratorOptions { QuietZoneSize = -1 };
        await Assert.That(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, QREccLevel.L, out _, badQuietZone)).ThrowsExactly<ArgumentOutOfRangeException>();
        var rmqrBadQuietZone = new RmQRCodeGeneratorOptions { QuietZoneSize = -1 };
        await Assert.That(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(tooLong, RmQREccLevel.M, out _, rmqrBadQuietZone)).ThrowsExactly<ArgumentOutOfRangeException>();

        // The longest of this shape that fits: 7,084 digits in version 40 at L, and 360 in R17x139 at M. Their
        // (AI) text is half as long again, which a bound on the text's length alone would cut off, and as an
        // element string each is within a few digits of the capacity, which a bound below it would cut off.
        var longestQr = "(01)" + Gtin + string.Concat(Enumerable.Repeat("(20)12", 1767));
        var longestQrElementString = "01" + Gtin + string.Concat(Enumerable.Repeat("2012", 1767));
        await Assert.That(longestQr.Length).IsGreaterThan(Gs1SymbolData.StandardQrCapacity);
        await Assert.That(longestQrElementString.Length).IsEqualTo(7084);
        foreach (var text in new[] { longestQr, longestQrElementString })
        {
            await Assert.That(QRCodeGenerator.TryGetRequiredBufferSizeGs1(text, QREccLevel.L, out var qrSize)).IsTrue();
            await Assert.That(qrSize.Version).IsEqualTo(40);
        }

        var longestRmQr = "(01)" + Gtin + string.Concat(Enumerable.Repeat("(20)12", 86));
        var longestRmQrElementString = "01" + Gtin + string.Concat(Enumerable.Repeat("2012", 86));
        await Assert.That(longestRmQr.Length).IsGreaterThan(Gs1SymbolData.RmQrCapacity);
        await Assert.That(longestRmQrElementString.Length).IsEqualTo(360);
        foreach (var text in new[] { longestRmQr, longestRmQrElementString })
        {
            await Assert.That(RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(text, RmQREccLevel.M, out var rmqrSize)).IsTrue();
            await Assert.That(rmqrSize.Version).IsEqualTo(RmQRVersion.R17x139);
        }
    }

    /// <summary>
    /// The length answers before any check, each member at its own capacity. (AI) text one character past twice the
    /// capacity gets its answer without the pooled buffer the checks build its element string in, and (AI) text one
    /// character shorter takes that buffer, as the checks then run and refuse it. Both are longer than the stack
    /// buffer, so a rent is what tells the two paths apart. An element string is checked where it is and rents
    /// nothing, so no test sees whether the length answers for it.
    /// </summary>
    [Test]
    [NotInParallel]
    public async Task TryGetRequiredBufferSizeGs1_AiTextPastTwiceTheCapacity_IsAnsweredWithoutTheChecks()
    {
        var qrLongest = "(" + new string('1', 2 * Gs1SymbolData.StandardQrCapacity - 1);
        var rmqrLongest = "(" + new string('1', 2 * Gs1SymbolData.RmQrCapacity - 1);
        await Assert.That(rmqrLongest.Length).IsGreaterThan(Gs1SymbolData.StackLimit);

        using var rents = new CharPoolRents();
        var qrChecked = rents.During(() => Refused(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(qrLongest, QREccLevel.L, out _)), out var qrCheckedRefused).Rented;
        var qrPast = rents.During(() => QRCodeGenerator.TryGetRequiredBufferSizeGs1(qrLongest + "1", QREccLevel.L, out _), out var qrPastAnswer).Rented;
        var rmqrChecked = rents.During(() => Refused(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(rmqrLongest, RmQREccLevel.M, out _)), out var rmqrCheckedRefused).Rented;
        var rmqrPast = rents.During(() => RmQRCodeGenerator.TryGetRequiredBufferSizeGs1(rmqrLongest + "1", RmQREccLevel.M, out _), out var rmqrPastAnswer).Rented;

        await Assert.That(qrCheckedRefused && rmqrCheckedRefused).IsTrue().Because("the checks ran and refused the data");
        await Assert.That(qrPastAnswer || rmqrPastAnswer).IsFalse();
        await Assert.That(qrChecked).IsGreaterThan(0).Because("the checks build the element string of (AI) text in a pooled buffer");
        await Assert.That(qrPast).IsEqualTo(0);
        await Assert.That(rmqrChecked).IsGreaterThan(0).Because("the checks build the element string of (AI) text in a pooled buffer");
        await Assert.That(rmqrPast).IsEqualTo(0);
    }

    /// <summary>
    /// Only the two size forms of CreateGs1 answer from the length. A Create form owes the caller the data's error
    /// before the fit's, and a Digital Link URI can be far shorter than its text, since an AI repeated with one
    /// value is written once. So for text longer than any symbol holds, every other member still reads the data:
    /// the Digital Link members write or size the short URI, and every other member reports refused data as data.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Members))]
    public async Task EveryMember_ReadsTextLongerThanAnySymbolHolds_UnlessItsAnswerCannotDependOnTheData(Member member)
    {
        var repeats = string.Concat(Enumerable.Repeat("(20)12", 2400));
        var valid = "(01)" + Gtin + repeats;
        var refused = "(01)09506000134353" + repeats;
        await Assert.That(valid.Length).IsGreaterThan(2 * Gs1SymbolData.StandardQrCapacity).Because("the premise: the size forms of CreateGs1 answer for this text from its length, in both symbologies");

        if (member.IsLink)
        {
            // The URI is https://id.gs1.org/01/09506000134352?20=12, which every symbol here holds.
            var expected = SizedByTheCore(member, valid, 0);
            await Assert.That(expected).IsGreaterThan(0);
            await Assert.That(member.Bytes(valid, 0, default)).IsEqualTo(expected);
        }
        else if (member.IsSizeForm)
        {
            await Assert.That(member.Bytes(valid, 0, default)).IsEqualTo(-1);
        }
        else
        {
            var doesNotFit = await Assert.That(() => member.Bytes(valid, 0, default)).Throws<Exception>();
            await Assert.That(doesNotFit is Gs1FormatException).IsFalse().Because("valid data that fits no symbol is the fit's error");
        }

        if (member.IsSizeForm && !member.IsLink)
        {
            await Assert.That(member.Bytes(refused, 0, default)).IsEqualTo(-1).Because("text no symbol holds does not fit, whatever it holds");
        }
        else
        {
            var thrown = await Assert.That(() => member.Bytes(refused, 0, default)).Throws<Gs1FormatException>();
            await Assert.That(thrown!.Error.Kind).IsEqualTo(Gs1ErrorKind.InvalidCheckDigit);
        }
    }

    /// <summary>Whether a size form refused its data, which it reports by throwing.</summary>
    private static bool Refused(Func<bool> sizeForm)
    {
        try
        {
            sizeForm();
            return false;
        }
        catch (Gs1FormatException)
        {
            return true;
        }
    }
}
