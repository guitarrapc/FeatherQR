using System.Text;

namespace FeatherQR.Tests;

// Text under options valid or not, and bytes under any ECI assignment: the size form and the Create form agree, and a symbol of plain text or of bytes reads back as what went in.
public partial class FuzzTest
{
    private static void RoundTripCase(FuzzCase fuzz)
    {
        switch (fuzz.Random.Next(5))
        {
            case 0 or 1: StandardQrTextRoundTrip(fuzz); break;
            case 2: MicroQrTextRoundTrip(fuzz); break;
            case 3: RmQrTextRoundTrip(fuzz); break;
            default: BytesRoundTrip(fuzz); break;
        }
    }

    private static void StandardQrTextRoundTrip(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var text = RandomText(random, 3000);
        var ecc = random.Next(20) == 0 ? (QREccLevel)random.Next(-1, 6) : (QREccLevel)random.Next(4);
        var options = new QRCodeGeneratorOptions();
        // FNC1 text is data under a syntax, so it reads back in another form.
        var plain = true;
        fuzz.Detail = $"Standard QR {ecc} text \"{Escape(text)}\" ({text.Length} chars)";
        fuzz.Call("QRCodeGeneratorOptions", FuzzThrows.Argument, () =>
        {
            if (random.Next(3) == 0) options.QuietZoneSize = random.Next(20) == 0 ? random.Next(-2, 10_003) : random.Next(0, 8);
            if (random.Next(3) == 0) options.MaskPattern = random.Next(20) == 0 ? random.Next(-2, 10) : random.Next(8);
            if (random.Next(3) == 0) options.Segmentation = (QRSegmentation)random.Next(2);
            if (random.Next(3) == 0) options.AllowKanji = true;
            if (random.Next(4) == 0) options.BoostEccLevel = true;
            if (random.Next(4) == 0) options.EciMode = random.Next(10) == 0 ? (EciMode)random.Next(40) : random.Next(2) == 0 ? EciMode.Utf8 : EciMode.Iso8859_1;
            if (random.Next(6) == 0) options.Utf8Bom = true;
            if (random.Next(4) == 0)
            {
                var a = random.Next(20) == 0 ? random.Next(-1, 43) : random.Next(1, 41);
                var b = random.Next(20) == 0 ? random.Next(-1, 43) : random.Next(1, 41);
                options.Version = random.Next(3) switch { 0 => QRVersionRange.Between(Math.Min(a, b), Math.Max(a, b)), 1 => QRVersionRange.Exactly(a), _ => new QRVersionRange(a, b) };
            }
            if (random.Next(8) == 0)
            {
                // A refused indicator leaves the case plain.
                options.Fnc1 = random.Next(3) switch { 0 => Fnc1Mode.FirstPosition, 1 => Fnc1Mode.SecondPosition(random.Next(-1, 101)), _ => Fnc1Mode.SecondPosition((char)random.Next(0x40, 0x7C)) };
                plain = false;
            }
        });
        fuzz.Detail = $"Standard QR {ecc} {options} text \"{Escape(text)}\" ({text.Length} chars)";
        // Only a value the size form's documentation names, or an FNC1 mode, may make it throw. Content that does not fit returns false.
        var mayRefuse = (uint)ecc > (uint)QREccLevel.H || options.QuietZoneSize is < 0 or > 10_000 || options.EciMode is not (EciMode.Default or EciMode.Utf8 or EciMode.Iso8859_1) || options.EciMode == EciMode.Iso8859_1 && !IsLatin1(text) || !plain;

        var sized = false;
        QRCodeCalculatedSize size = default;
        var sizeRan = fuzz.Call("QRCodeGenerator.TryGetRequiredBufferSize", mayRefuse ? FuzzThrows.Argument : FuzzThrows.Nothing, () => sized = QRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), ecc, out size, options));
        QRCodeData? data = null;
        var created = fuzz.Call("QRCodeGenerator.Create", FuzzThrows.Argument, () => data = QRCodeGenerator.Create(text.AsSpan(), ecc, options));
        if (sizeRan && sized != created)
            fuzz.Fail($"the size form says {sized} and Create {(created ? "creates" : "throws")}");
        if (!created)
        {
            fuzz.Reached("refused");
            return;
        }
        if (sized && data!.Version != size.Version)
            fuzz.Fail("the size form names another version than Create makes", $"{size.Version}, Create {data.Version}");

        var comesBack = plain && ReadsBack(text);
        string? back = null;
        QRCodeDecodeInfo info = default;
        var ok = false;
        if (!fuzz.Call("QRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = QRCodeDecoder.TryDecode(data!, out back, out info)))
            return;
        if (comesBack)
        {
            fuzz.Reached("standard qr text");
            if (!ok)
                fuzz.Fail($"the generator's own symbol reads as {info.Status}");
            else if (back != text)
                fuzz.Fail("the generator's own symbol reads another text", $"\"{Escape(back!)}\"");
        }

        if (random.Next(6) != 0)
            return;
        QRCodeData[]? parts = null;
        if (!fuzz.Call("QRCodeGenerator.CreateStructuredAppend", FuzzThrows.Argument, () => parts = QRCodeGenerator.CreateStructuredAppend(text.AsSpan(), ecc, options)) || !comesBack)
            return;
        fuzz.Reached("structured append");
        var joined = new StringBuilder();
        foreach (var part in parts!)
        {
            string? partText = null;
            QRCodeDecodeInfo partInfo = default;
            var partOk = false;
            fuzz.Call("QRCodeDecoder.TryDecode(part)", FuzzThrows.Nothing, () => partOk = QRCodeDecoder.TryDecode(part, out partText, out partInfo));
            if (!partOk)
            {
                fuzz.Fail($"a Structured Append part reads as {partInfo.Status}");
                return;
            }
            if (parts.Length > 1 && partInfo.StructuredAppend.Count != parts.Length)
                fuzz.Fail("a Structured Append part names another count", $"{partInfo.StructuredAppend.Count} of {parts.Length}");
            joined.Append(partText);
        }
        if (joined.ToString() != text)
            fuzz.Fail("the Structured Append parts join to another text", $"\"{Escape(joined.ToString())}\"");
    }

    private static void MicroQrTextRoundTrip(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var text = RandomText(random, 40);
        var ecc = (MicroQREccLevel)random.Next(random.Next(20) == 0 ? 6 : 4);
        var options = new MicroQRCodeGeneratorOptions();
        fuzz.Detail = $"Micro QR {ecc} text \"{Escape(text)}\"";
        fuzz.Call("MicroQRCodeGeneratorOptions", FuzzThrows.Argument, () =>
        {
            if (random.Next(3) == 0) options.QuietZoneSize = random.Next(0, 5);
            if (random.Next(3) == 0) options.MaskPattern = random.Next(20) == 0 ? random.Next(-1, 6) : random.Next(4);
            if (random.Next(3) == 0) options.Segmentation = (MicroQRSegmentation)random.Next(2);
            if (random.Next(3) == 0) options.AllowKanji = true;
            if (random.Next(4) == 0) options.Version = (MicroQRVersion)random.Next(random.Next(20) == 0 ? 0 : 1, random.Next(20) == 0 ? 7 : 5);
        });
        fuzz.Detail = $"Micro QR {ecc} {options} text \"{Escape(text)}\"";
        // Without a version range every level is offered by some version, so only an undefined level is refused.
        var mayRefuse = (uint)ecc > (uint)MicroQREccLevel.Q || options.Version != default;

        var sized = false;
        var sizeRan = fuzz.Call("MicroQRCodeGenerator.TryGetRequiredBufferSize", mayRefuse ? FuzzThrows.Argument : FuzzThrows.Nothing,() => sized = MicroQRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), ecc, out _, options));
        MicroQRCodeData? data = null;
        var created = fuzz.Call("MicroQRCodeGenerator.Create", FuzzThrows.Argument, () => data = MicroQRCodeGenerator.Create(text.AsSpan(), ecc, options));
        if (sizeRan && sized != created)
            fuzz.Fail($"the size form says {sized} and Create {(created ? "creates" : "throws")}");
        if (!created)
        {
            fuzz.Reached("refused");
            return;
        }

        string? back = null;
        MicroQRCodeDecodeInfo info = default;
        var ok = false;
        if (!fuzz.Call("MicroQRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = MicroQRCodeDecoder.TryDecode(data!, out back, out info)) || !ReadsBack(text))
            return;
        fuzz.Reached("micro qr text");
        if (!ok)
            fuzz.Fail($"the generator's own symbol reads as {info.Status}");
        else if (back != text)
            fuzz.Fail("the generator's own symbol reads another text", $"\"{Escape(back!)}\"");
    }

    private static void RmQrTextRoundTrip(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var text = RandomText(random, 400);
        var ecc = (RmQREccLevel)random.Next(random.Next(20) == 0 ? 4 : 2);
        var options = new RmQRCodeGeneratorOptions();
        var plain = true;
        fuzz.Detail = $"rMQR {ecc} text \"{Escape(text)}\" ({text.Length} chars)";
        fuzz.Call("RmQRCodeGeneratorOptions", FuzzThrows.Argument, () =>
        {
            if (random.Next(3) == 0) options.QuietZoneSize = random.Next(0, 5);
            if (random.Next(3) == 0) options.Segmentation = (RmQRSegmentation)random.Next(2);
            if (random.Next(3) == 0) options.AllowKanji = true;
            if (random.Next(4) == 0) options.FitStrategy = (RmQRFitStrategy)random.Next(random.Next(20) == 0 ? 5 : 3);
            if (random.Next(4) == 0) options.Height = (RmQRHeight)(random.Next(20) == 0 ? random.Next(20) : 7 + 2 * random.Next(6));
            if (random.Next(4) == 0) options.Version = (RmQRVersion)random.Next(random.Next(20) == 0 ? 0 : 1, random.Next(20) == 0 ? 35 : 33);
            if (random.Next(4) == 0) options.EciMode = random.Next(2) == 0 ? EciMode.Utf8 : EciMode.Iso8859_1;
            if (random.Next(8) == 0)
            {
                options.Fnc1 = random.Next(2) == 0 ? Fnc1Mode.FirstPosition : Fnc1Mode.SecondPosition(random.Next(0, 100));
                plain = false;
            }
        });
        fuzz.Detail = $"rMQR {ecc} {options} text \"{Escape(text)}\" ({text.Length} chars)";
        // As for Standard QR, and a version and height set together may disagree.
        var mayRefuse = (uint)ecc > (uint)RmQREccLevel.H || !Enum.IsDefined(options.FitStrategy) || options.Height is { } h && !Enum.IsDefined(h) || options.Version is { } v && !Enum.IsDefined(v) || options.Height is not null && options.Version is not null || options.EciMode == EciMode.Iso8859_1 && !IsLatin1(text) || !plain;

        var sized = false;
        var sizeRan = fuzz.Call("RmQRCodeGenerator.TryGetRequiredBufferSize", mayRefuse ? FuzzThrows.Argument : FuzzThrows.Nothing,() => sized = RmQRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), ecc, out _, options));
        RmQRCodeData? data = null;
        var created = fuzz.Call("RmQRCodeGenerator.Create", FuzzThrows.Argument, () => data = RmQRCodeGenerator.Create(text.AsSpan(), ecc, options));
        if (sizeRan && sized != created)
            fuzz.Fail($"the size form says {sized} and Create {(created ? "creates" : "throws")}");
        if (!created)
        {
            fuzz.Reached("refused");
            return;
        }

        string? back = null;
        RmQRCodeDecodeInfo info = default;
        var ok = false;
        if (!fuzz.Call("RmQRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = RmQRCodeDecoder.TryDecode(data!, out back, out info)) || !plain || !ReadsBack(text))
            return;
        fuzz.Reached("rmqr text");
        if (!ok)
            fuzz.Fail($"the generator's own symbol reads as {info.Status}");
        else if (back != text)
            fuzz.Fail("the generator's own symbol reads another text", $"\"{Escape(back!)}\"");
    }

    private static void BytesRoundTrip(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var payload = new byte[random.Next(8) == 0 ? random.Next(3000) : random.Next(60)];
        random.NextBytes(payload);
        if (random.Next(3) == 0)
        {
            for (var i = 0; i < payload.Length; i++)
                payload[i] = (byte)('0' + payload[i] % 10);
        }
        int? eci = random.Next(3) == 0 ? (random.Next(10) == 0 ? random.Next(-2, 1_000_002) : random.Next(0, 900)) : null;
        // Under the default options the size form refuses only an assignment outside 0 to 999999. Bytes that do not fit return false.
        var eciRefused = eci is < 0 or > 999_999;

        byte[]? back = null;
        var ok = false;
        var status = DecodeStatus.Success;
        int? eciBack = null;
        bool sized = false, sizeRan, created;
        string reached;
        var decoded = false;
        switch (random.Next(3))
        {
            case 0:
                {
                    var ecc = (QREccLevel)random.Next(4);
                    reached = "standard qr bytes";
                    fuzz.Detail = $"Standard QR {ecc} ECI {eci} bytes {Hex(payload)}";
                    QRCodeData? data = null;
                    sizeRan = fuzz.Expect("QRCodeGenerator.TryGetRequiredBufferSize(bytes)", eciRefused, () => sized = QRCodeGenerator.TryGetRequiredBufferSize(payload, ecc, out _, default, eci));
                    created = fuzz.Call("QRCodeGenerator.Create(bytes)", FuzzThrows.Argument, () => data = QRCodeGenerator.Create(payload, ecc, default, eci));
                    if (created)
                    {
                        decoded = fuzz.Call("QRCodeDecoder.TryDecodeBytes(data)", FuzzThrows.Nothing, () => { ok = QRCodeDecoder.TryDecodeBytes(data!, out back, out var info); status = info.Status; eciBack = info.EciAssignment; });
                        // The bytes need not be text in any character set: the text read only has to return.
                        fuzz.Call("QRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => QRCodeDecoder.TryDecode(data!, out _, out _));
                    }
                    break;
                }
            case 1:
                {
                    var ecc = (RmQREccLevel)random.Next(2);
                    reached = "rmqr bytes";
                    fuzz.Detail = $"rMQR {ecc} ECI {eci} bytes {Hex(payload)}";
                    RmQRCodeData? data = null;
                    sizeRan = fuzz.Expect("RmQRCodeGenerator.TryGetRequiredBufferSize(bytes)", eciRefused, () => sized = RmQRCodeGenerator.TryGetRequiredBufferSize(payload, ecc, out _, default, eci));
                    created = fuzz.Call("RmQRCodeGenerator.Create(bytes)", FuzzThrows.Argument, () => data = RmQRCodeGenerator.Create(payload, ecc, default, eci));
                    if (created)
                    {
                        decoded = fuzz.Call("RmQRCodeDecoder.TryDecodeBytes(data)", FuzzThrows.Nothing, () => { ok = RmQRCodeDecoder.TryDecodeBytes(data!, out back, out var info); status = info.Status; eciBack = info.EciAssignment; });
                        fuzz.Call("RmQRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => RmQRCodeDecoder.TryDecode(data!, out _, out _));
                    }
                    break;
                }
            default:
                {
                    if (payload.Length > 20)
                        payload = payload[..random.Next(20)];
                    eci = null;
                    var ecc = (MicroQREccLevel)random.Next(4);
                    reached = "micro qr bytes";
                    fuzz.Detail = $"Micro QR {ecc} bytes {Hex(payload)}";
                    MicroQRCodeData? data = null;
                    sizeRan = fuzz.Expect("MicroQRCodeGenerator.TryGetRequiredBufferSize(bytes)", false, () => sized = MicroQRCodeGenerator.TryGetRequiredBufferSize(payload, ecc, out _));
                    created = fuzz.Call("MicroQRCodeGenerator.Create(bytes)", FuzzThrows.Argument, () => data = MicroQRCodeGenerator.Create(payload, ecc));
                    if (created)
                        decoded = fuzz.Call("MicroQRCodeDecoder.TryDecodeBytes(data)", FuzzThrows.Nothing, () => { ok = MicroQRCodeDecoder.TryDecodeBytes(data!, out back, out var info); status = info.Status; });
                    break;
                }
        }

        if (sizeRan && sized != created)
            fuzz.Fail($"the size form says {sized} and Create {(created ? "creates" : "throws")}");
        if (!created)
        {
            fuzz.Reached("refused");
            return;
        }
        fuzz.Reached(reached);
        if (!decoded)
            return;
        if (!ok)
            fuzz.Fail($"the generator's own symbol reads as {status}");
        else if (!back.AsSpan().SequenceEqual(payload))
            fuzz.Fail("the generator's own symbol reads other bytes", Hex(back));
        else if (eciBack != eci)
            fuzz.Fail("the ECI assignment reads back as another", $"{eciBack}");
    }
}
