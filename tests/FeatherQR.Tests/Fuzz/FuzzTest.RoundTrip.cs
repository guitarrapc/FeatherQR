using System.Text;

namespace FeatherQR.Tests;

// Any text or bytes under any options: the size form and the Create form agree, and what was created reads back as what went in.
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
                plain = false;
                options.Fnc1 = random.Next(3) switch { 0 => Fnc1Mode.FirstPosition, 1 => Fnc1Mode.SecondPosition(random.Next(-1, 101)), _ => Fnc1Mode.SecondPosition((char)random.Next(0x40, 0x7C)) };
            }
        });
        fuzz.Detail = $"Standard QR {ecc} {options} text \"{Escape(text)}\" ({text.Length} chars)";

        var sized = false;
        QRCodeCalculatedSize size = default;
        var sizeRan = fuzz.Call("QRCodeGenerator.TryGetRequiredBufferSize", FuzzThrows.Argument, () => sized = QRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), ecc, out size, options));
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
            fuzz.Fail($"the size form names version {size.Version}, Create made {data.Version}");

        // A lone surrogate has no encoding, and a byte order mark is not the text.
        var comesBack = plain && IsWellFormed(text) && !options.Utf8Bom;
        string? back = null;
        QRCodeDecodeInfo info = default;
        var ok = false;
        if (!fuzz.Call("QRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = QRCodeDecoder.TryDecode(data!, out back, out info)))
            return;
        if (comesBack)
        {
            fuzz.Reached("text");
            if (!ok)
                fuzz.Fail($"the generator's own symbol reads as {info.Status}");
            else if (back != text)
                fuzz.Fail($"the generator's own symbol reads \"{Escape(back!)}\"");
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
                fuzz.Fail($"a part of {parts.Length} names {partInfo.StructuredAppend.Count} symbols");
            joined.Append(partText);
        }
        if (joined.ToString() != text)
            fuzz.Fail($"the Structured Append parts join to \"{Escape(joined.ToString())}\"");
    }

    private static void MicroQrTextRoundTrip(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var text = RandomText(random, 40);
        var ecc = (MicroQREccLevel)random.Next(random.Next(20) == 0 ? 6 : 4);
        var options = new MicroQRCodeGeneratorOptions();
        fuzz.Call("MicroQRCodeGeneratorOptions", FuzzThrows.Argument, () =>
        {
            if (random.Next(3) == 0) options.QuietZoneSize = random.Next(0, 5);
            if (random.Next(3) == 0) options.MaskPattern = random.Next(20) == 0 ? random.Next(-1, 6) : random.Next(4);
            if (random.Next(3) == 0) options.Segmentation = (MicroQRSegmentation)random.Next(2);
            if (random.Next(3) == 0) options.AllowKanji = true;
            if (random.Next(4) == 0) options.Version = (MicroQRVersion)random.Next(random.Next(20) == 0 ? 0 : 1, random.Next(20) == 0 ? 7 : 5);
        });
        fuzz.Detail = $"Micro QR {ecc} {options} text \"{Escape(text)}\"";

        var sized = false;
        var sizeRan = fuzz.Call("MicroQRCodeGenerator.TryGetRequiredBufferSize", FuzzThrows.Argument, () => sized = MicroQRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), ecc, out _, options));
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
        if (!fuzz.Call("MicroQRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = MicroQRCodeDecoder.TryDecode(data!, out back, out info)) || !IsWellFormed(text))
            return;
        fuzz.Reached("text");
        if (!ok)
            fuzz.Fail($"the generator's own symbol reads as {info.Status}");
        else if (back != text)
            fuzz.Fail($"the generator's own symbol reads \"{Escape(back!)}\"");
    }

    private static void RmQrTextRoundTrip(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var text = RandomText(random, 400);
        var ecc = (RmQREccLevel)random.Next(random.Next(20) == 0 ? 4 : 2);
        var options = new RmQRCodeGeneratorOptions();
        var plain = true;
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
                plain = false;
                options.Fnc1 = random.Next(2) == 0 ? Fnc1Mode.FirstPosition : Fnc1Mode.SecondPosition(random.Next(0, 100));
            }
        });
        fuzz.Detail = $"rMQR {ecc} {options} text \"{Escape(text)}\" ({text.Length} chars)";

        var sized = false;
        var sizeRan = fuzz.Call("RmQRCodeGenerator.TryGetRequiredBufferSize", FuzzThrows.Argument, () => sized = RmQRCodeGenerator.TryGetRequiredBufferSize(text.AsSpan(), ecc, out _, options));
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
        if (!fuzz.Call("RmQRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = RmQRCodeDecoder.TryDecode(data!, out back, out info)) || !plain || !IsWellFormed(text))
            return;
        fuzz.Reached("text");
        if (!ok)
            fuzz.Fail($"the generator's own symbol reads as {info.Status}");
        else if (back != text)
            fuzz.Fail($"the generator's own symbol reads \"{Escape(back!)}\"");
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

        byte[]? back = null;
        var ok = false;
        var status = DecodeStatus.Success;
        int? eciBack = null;
        bool sized = false, sizeRan, created;
        switch (random.Next(3))
        {
            case 0:
                {
                    var ecc = (QREccLevel)random.Next(4);
                    fuzz.Detail = $"Standard QR {ecc} ECI {eci} bytes {Hex(payload)}";
                    QRCodeData? data = null;
                    sizeRan = fuzz.Call("QRCodeGenerator.TryGetRequiredBufferSize(bytes)", FuzzThrows.Argument, () => sized = QRCodeGenerator.TryGetRequiredBufferSize(payload, ecc, out _, default, eci));
                    created = fuzz.Call("QRCodeGenerator.Create(bytes)", FuzzThrows.Argument, () => data = QRCodeGenerator.Create(payload, ecc, default, eci));
                    if (created)
                    {
                        fuzz.Call("QRCodeDecoder.TryDecodeBytes(data)", FuzzThrows.Nothing, () => { ok = QRCodeDecoder.TryDecodeBytes(data!, out back, out var info); status = info.Status; eciBack = info.EciAssignment; });
                        // The bytes need not be text in any character set: the text read only has to return.
                        fuzz.Call("QRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => QRCodeDecoder.TryDecode(data!, out _, out _));
                    }
                    break;
                }
            case 1:
                {
                    var ecc = (RmQREccLevel)random.Next(2);
                    fuzz.Detail = $"rMQR {ecc} ECI {eci} bytes {Hex(payload)}";
                    RmQRCodeData? data = null;
                    sizeRan = fuzz.Call("RmQRCodeGenerator.TryGetRequiredBufferSize(bytes)", FuzzThrows.Argument, () => sized = RmQRCodeGenerator.TryGetRequiredBufferSize(payload, ecc, out _, default, eci));
                    created = fuzz.Call("RmQRCodeGenerator.Create(bytes)", FuzzThrows.Argument, () => data = RmQRCodeGenerator.Create(payload, ecc, default, eci));
                    if (created)
                    {
                        fuzz.Call("RmQRCodeDecoder.TryDecodeBytes(data)", FuzzThrows.Nothing, () => { ok = RmQRCodeDecoder.TryDecodeBytes(data!, out back, out var info); status = info.Status; eciBack = info.EciAssignment; });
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
                    fuzz.Detail = $"Micro QR {ecc} bytes {Hex(payload)}";
                    MicroQRCodeData? data = null;
                    sizeRan = fuzz.Call("MicroQRCodeGenerator.TryGetRequiredBufferSize(bytes)", FuzzThrows.Argument, () => sized = MicroQRCodeGenerator.TryGetRequiredBufferSize(payload, ecc, out _));
                    created = fuzz.Call("MicroQRCodeGenerator.Create(bytes)", FuzzThrows.Argument, () => data = MicroQRCodeGenerator.Create(payload, ecc));
                    if (created)
                        fuzz.Call("MicroQRCodeDecoder.TryDecodeBytes(data)", FuzzThrows.Nothing, () => { ok = MicroQRCodeDecoder.TryDecodeBytes(data!, out back, out var info); status = info.Status; });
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
        fuzz.Reached("bytes");
        if (!ok)
            fuzz.Fail($"the generator's own symbol reads as {status}");
        else if (!back.AsSpan().SequenceEqual(payload))
            fuzz.Fail($"the generator's own symbol reads {Hex(back)}");
        else if (eciBack != eci)
            fuzz.Fail($"the ECI assignment reads back as {eciBack}");
    }
}
