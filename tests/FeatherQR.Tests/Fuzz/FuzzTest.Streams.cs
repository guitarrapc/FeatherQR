using FeatherQR.Internals.MicroQR;
using FeatherQR.Internals.RmQR;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

// Symbols whose error correction is right and whose data stream is anything: the one way to put an arbitrary data stream past the error correction into the segment decoders.
// A random matrix or image stops at the format information or the error correction.
public partial class FuzzTest
{
    /// <summary>One symbology's decoder entry points over one module matrix.</summary>
    private sealed class StreamSymbol
    {
        public required string Name { get; init; }
        public required byte[] Modules { get; init; }
        public required int Width { get; init; }
        public required int Height { get; init; }
        public required int MaxLength { get; init; }

        /// <summary>The version, level, mask and corrected errors a read of the symbol must report.</summary>
        public required string Built { get; init; }

        public required Func<StreamSymbol, (bool Ok, string? Text, DecodeStatus Status, string Info)> Text { get; init; }
        public required Func<StreamSymbol, char[], int, (bool Ok, int Written, DecodeStatus Status)> TextInto { get; init; }
        public required Func<StreamSymbol, (bool Ok, byte[]? Bytes, DecodeStatus Status)> Bytes { get; init; }
        public required Func<StreamSymbol, byte[], int, (bool Ok, int Written, DecodeStatus Status)> BytesInto { get; init; }
        public required Func<byte[], int, int, (bool Ok, string? Text)> ImageText { get; init; }
    }

    private static void StandardQrStreamCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var version = random.Next(4) == 0 ? random.Next(1, 41) : random.Next(1, 8);
        var ecc = (QREccLevel)random.Next(4);
        var mask = random.Next(8);
        var info = QRCodeConstants.GetEccInfo(version, ecc);
        var data = new byte[info.BlocksInGroup1 * info.CodewordsInGroup1 + info.BlocksInGroup2 * info.CodewordsInGroup2];
        if (random.Next(3) == 0)
            FillAnyBytes(random, data);
        else
            FillStandardQrSegments(random, data, version);
        fuzz.Detail = $"version {version} {ecc} mask {mask} data {Hex(data)}";

        var size = 17 + 4 * version;
        var symbol = new StreamSymbol
        {
            Name = "QRCodeDecoder",
            Modules = KanjiSymbolBuilder.StandardQr(data, version, ecc, mask),
            Width = size,
            Height = size,
            MaxLength = QRCodeDecoder.GetMaxDecodedLength(version),
            Built = $"{version} {ecc} {mask} 0",
            Text = s => { var ok = QRCodeDecoder.TryDecode(s.Modules, s.Width, out string text, out var i); return (ok, text, i.Status, $"{i.Version} {i.EccLevel} {i.MaskPattern} {i.ErrorsCorrected}"); },
            TextInto = (s, destination, length) => { var ok = QRCodeDecoder.TryDecode(s.Modules, s.Width, destination.AsSpan(Guard, length), out var written, out var i); return (ok, written, i.Status); },
            Bytes = s => { var ok = QRCodeDecoder.TryDecodeBytes(s.Modules, s.Width, out byte[] bytes, out var i); return (ok, bytes, i.Status); },
            BytesInto = (s, destination, length) => { var ok = QRCodeDecoder.TryDecodeBytes(s.Modules, s.Width, destination.AsSpan(Guard, length), out var written, out var i); return (ok, written, i.Status); },
            ImageText = (luminance, width, height) => { var ok = QRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _); return (ok, text); },
        };
        var read = CheckStreamSymbol(fuzz, symbol);

        // The same matrix restored from its serialized form reads the same, when the matrix read returned.
        if (random.Next(4) == 0 && read is { } matrix)
        {
            var raw = new byte[4 + (size * size + 7) / 8];
            "QRR"u8.CopyTo(raw);
            raw[3] = (byte)size;
            for (var m = 0; m < size * size; m++)
            {
                if (symbol.Modules[m] != 0)
                    raw[4 + (m >> 3)] |= (byte)(0x80 >> (m & 7));
            }
            QRCodeData? restored = null;
            if (!fuzz.Call("QRCodeData(rawData)", FuzzThrows.Restore, () => restored = new QRCodeData(raw, random.Next(0, 6))))
            {
                fuzz.Fail("a built matrix does not restore");
                return;
            }
            string? text = null;
            var ok = false;
            fuzz.Call("QRCodeDecoder.TryDecode(data)", FuzzThrows.Nothing, () => ok = QRCodeDecoder.TryDecode(restored!, out text, out _));
            if (ok != matrix.Ok || (ok && text != matrix.Text))
                fuzz.Fail("the restored data reads differently from its matrix");
        }
    }

    private static void MicroQrStreamCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        MicroQRVersion version;
        MicroQREccLevel ecc;
        do
        {
            version = (MicroQRVersion)random.Next(1, 5);
            ecc = (MicroQREccLevel)random.Next(4);
        } while (!MicroQRConstants.IsValidCombination(version, ecc));
        var mask = random.Next(4);
        var data = new byte[MicroQRConstants.GetDataCodewordCount(version, ecc)];
        FillAnyBytes(random, data);
        // The last data codeword of M1 and M3 is four bits.
        var bits = MicroQRConstants.GetDataBitCapacity(version, ecc);
        if ((bits & 7) != 0)
            data[^1] &= (byte)(0xFF << (8 - (bits & 7)));
        fuzz.Detail = $"{version} {ecc} mask {mask} data {Hex(data)}";

        var size = MicroQRConstants.SizeFromVersion(version);
        CheckStreamSymbol(fuzz, new StreamSymbol
        {
            Name = "MicroQRCodeDecoder",
            Modules = KanjiSymbolBuilder.MicroQr(data, version, ecc, mask),
            Width = size,
            Height = size,
            MaxLength = MicroQRCodeDecoder.GetMaxDecodedLength(version),
            Built = $"{version} {ecc} {mask} 0",
            Text = s => { var ok = MicroQRCodeDecoder.TryDecode(s.Modules, s.Width, out string text, out var i); return (ok, text, i.Status, $"{i.Version} {i.EccLevel} {i.MaskPattern} {i.ErrorsCorrected}"); },
            TextInto = (s, destination, length) => { var ok = MicroQRCodeDecoder.TryDecode(s.Modules, s.Width, destination.AsSpan(Guard, length), out var written, out var i); return (ok, written, i.Status); },
            Bytes = s => { var ok = MicroQRCodeDecoder.TryDecodeBytes(s.Modules, s.Width, out byte[] bytes, out var i); return (ok, bytes, i.Status); },
            BytesInto = (s, destination, length) => { var ok = MicroQRCodeDecoder.TryDecodeBytes(s.Modules, s.Width, destination.AsSpan(Guard, length), out var written, out var i); return (ok, written, i.Status); },
            ImageText = (luminance, width, height) => { var ok = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _); return (ok, text); },
        });
    }

    private static void RmQrStreamCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var version = (RmQRVersion)random.Next(1, 33);
        var ecc = (RmQREccLevel)random.Next(2);
        var data = new byte[RmQRConstants.GetDataCodewordCount(version, ecc)];
        FillAnyBytes(random, data);
        fuzz.Detail = $"{version} {ecc} data {Hex(data)}";

        CheckStreamSymbol(fuzz, new StreamSymbol
        {
            Name = "RmQRCodeDecoder",
            Modules = KanjiSymbolBuilder.RmQr(data, version, ecc),
            Width = RmQRConstants.GetWidth(version),
            Height = RmQRConstants.GetHeight(version),
            MaxLength = RmQRCodeDecoder.GetMaxDecodedLength(version),
            Built = $"{version} {ecc} 0",
            Text = s => { var ok = RmQRCodeDecoder.TryDecode(s.Modules, s.Width, s.Height, out string text, out var i); return (ok, text, i.Status, $"{i.Version} {i.EccLevel} {i.ErrorsCorrected}"); },
            TextInto = (s, destination, length) => { var ok = RmQRCodeDecoder.TryDecode(s.Modules, s.Width, s.Height, destination.AsSpan(Guard, length), out var written, out var i); return (ok, written, i.Status); },
            Bytes = s => { var ok = RmQRCodeDecoder.TryDecodeBytes(s.Modules, s.Width, s.Height, out byte[] bytes, out var i); return (ok, bytes, i.Status); },
            BytesInto = (s, destination, length) => { var ok = RmQRCodeDecoder.TryDecodeBytes(s.Modules, s.Width, s.Height, destination.AsSpan(Guard, length), out var written, out var i); return (ok, written, i.Status); },
            ImageText = (luminance, width, height) => { var ok = RmQRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _); return (ok, text); },
        });
    }

    /// <summary>
    /// What any data stream in a well-formed symbol must keep: no exception, a status that is about the stream, the forms agreeing with each other, and nothing written outside a destination.
    /// </summary>
    private static (bool Ok, string? Text)? CheckStreamSymbol(FuzzCase fuzz, StreamSymbol symbol)
    {
        var random = fuzz.Random;
        (bool Ok, string? Text, DecodeStatus Status, string Info) text = default;
        if (!fuzz.Call($"{symbol.Name}.TryDecode", FuzzThrows.Nothing, () => text = symbol.Text(symbol)))
            return null;
        fuzz.Reached(text.Ok ? "decoded" : "refused");

        if (text.Ok != (text.Status == DecodeStatus.Success))
            fuzz.Fail($"TryDecode returns {text.Ok} with status {text.Status}");
        if (IsAboutTheSymbol(text.Status))
            fuzz.Fail($"a well-formed symbol reports {text.Status}");
        if (text.Ok && text.Info != symbol.Built)
            fuzz.Fail("the read reports another version, level or mask", $"\"{text.Info}\" for a symbol built as \"{symbol.Built}\"");
        if (text.Ok && text.Text!.Length > symbol.MaxLength)
            fuzz.Fail("a text longer than its version holds", $"{text.Text.Length} chars, at most {symbol.MaxLength}");

        // The maximum length takes any text, so the status is the string form's.
        var chars = Guarded(symbol.MaxLength, CharGuard);
        (bool Ok, int Written, DecodeStatus Status) into = default;
        if (fuzz.Call($"{symbol.Name}.TryDecode(destination)", FuzzThrows.Nothing, () => into = symbol.TextInto(symbol, chars, symbol.MaxLength)))
        {
            if (into.Status != text.Status)
                fuzz.Fail($"the destination form reports {into.Status}, the string form {text.Status}");
            else if (into.Ok && (uint)into.Written > (uint)symbol.MaxLength)
                fuzz.Fail("the destination form reports a count outside the destination", $"{into.Written} of {symbol.MaxLength}");
            else if (into.Ok && !chars.AsSpan(Guard, into.Written).SequenceEqual(text.Text))
                fuzz.Fail("the destination form writes another text");
            if (!Intact(chars, symbol.MaxLength, CharGuard))
                fuzz.Fail("chars written outside the destination");
        }
        if (text.Ok)
        {
            var length = text.Text!.Length;
            chars.AsSpan().Fill(CharGuard);
            if (fuzz.Call($"{symbol.Name}.TryDecode(destination)", FuzzThrows.Nothing, () => into = symbol.TextInto(symbol, chars, length)))
            {
                if (!into.Ok || into.Written != length)
                    fuzz.Fail($"a destination of the text's length reports {into.Status}");
                if (!Intact(chars, length, CharGuard))
                    fuzz.Fail("chars written outside a destination of the text's length");
            }
            if (length > 0)
            {
                var shorter = random.Next(length);
                chars.AsSpan().Fill(CharGuard);
                if (fuzz.Call($"{symbol.Name}.TryDecode(destination)", FuzzThrows.Nothing, () => into = symbol.TextInto(symbol, chars, shorter)))
                {
                    if (into.Status != DecodeStatus.DestinationTooSmall)
                        fuzz.Fail($"a short destination for chars reports {into.Status}", $"{shorter} for {length} chars");
                    if (!Intact(chars, shorter, CharGuard))
                        fuzz.Fail("chars written outside a short destination");
                }
            }
        }

        (bool Ok, byte[]? Bytes, DecodeStatus Status) bytes = default;
        if (fuzz.Call($"{symbol.Name}.TryDecodeBytes", FuzzThrows.Nothing, () => bytes = symbol.Bytes(symbol)))
        {
            if (bytes.Ok != (bytes.Status == DecodeStatus.Success))
                fuzz.Fail($"TryDecodeBytes returns {bytes.Ok} with status {bytes.Status}");
            if (IsAboutTheSymbol(bytes.Status))
                fuzz.Fail($"a well-formed symbol reports {bytes.Status} for its bytes");
            if (bytes.Ok)
            {
                var length = bytes.Bytes!.Length;
                var destination = Guarded(length, ByteGuard);
                if (fuzz.Call($"{symbol.Name}.TryDecodeBytes(destination)", FuzzThrows.Nothing, () => into = symbol.BytesInto(symbol, destination, length)))
                {
                    if (!into.Ok || into.Written != length || !destination.AsSpan(Guard, length).SequenceEqual(bytes.Bytes))
                        fuzz.Fail($"a destination of the bytes' length reports {into.Status}, or other bytes");
                    if (!Intact(destination, length, ByteGuard))
                        fuzz.Fail("bytes written outside a destination of their length");
                }
                if (length > 0)
                {
                    var shorter = random.Next(length);
                    destination.AsSpan().Fill(ByteGuard);
                    if (fuzz.Call($"{symbol.Name}.TryDecodeBytes(destination)", FuzzThrows.Nothing, () => into = symbol.BytesInto(symbol, destination, shorter)))
                    {
                        if (into.Status != DecodeStatus.DestinationTooSmall)
                            fuzz.Fail($"a short destination for bytes reports {into.Status}", $"{shorter} for {length} bytes");
                        if (!Intact(destination, shorter, ByteGuard))
                            fuzz.Fail("bytes written outside a short destination");
                    }
                }
            }
        }

        // A clean render of a symbol the matrix read takes reads as that text, or not at all.
        // A symbol the matrix read refuses is left out: another reading of its image can pass the error correction.
        if (random.Next(12) == 0)
        {
            fuzz.Reached("image");
            var luminance = Render(symbol.Modules, symbol.Width, symbol.Height, random.Next(3, 6), 4, out var width, out var height);
            (bool Ok, string? Text) image = default;
            if (fuzz.Call($"{symbol.Name}.TryDecodeImage", FuzzThrows.Nothing, () => image = symbol.ImageText(luminance, width, height)) && image.Ok && text.Ok && image.Text != text.Text)
                fuzz.Fail("the image reads another text than the matrix", $"\"{Escape(image.Text!)}\", the matrix \"{Escape(text.Text!)}\"");
        }
        return (text.Ok, text.Text);
    }

    /// <summary>A status that blames the matrix, its format information, its error correction or the caller's buffer, none of which a built symbol read into enough room can earn.</summary>
    private static bool IsAboutTheSymbol(DecodeStatus status)
        => status is DecodeStatus.InvalidMatrix or DecodeStatus.FormatInformationInvalid or DecodeStatus.DataUncorrectable or DecodeStatus.NotDetected or DecodeStatus.DestinationTooSmall;

    /// <summary>Bytes of several densities: noise, a few bytes among zeros, a random head before a constant tail, mostly ones.</summary>
    private static void FillAnyBytes(FuzzRandom random, byte[] data)
    {
        switch (random.Next(5))
        {
            case 0:
                random.NextBytes(data);
                break;
            case 1:
                for (var i = random.Next(1, 6); i > 0; i--)
                    data[random.Next(data.Length)] = (byte)random.Next(256);
                break;
            case 2:
                random.NextBytes(data.AsSpan(0, random.Next(1, Math.Min(data.Length, 8) + 1)));
                data.AsSpan(Math.Min(data.Length, 8)).Fill(random.Next(2) == 0 ? (byte)0 : (byte)0xFF);
                break;
            case 3:
                random.NextBytes(data);
                data[0] = (byte)random.Next(256);
                break;
            default:
                data.AsSpan().Fill(0xFF);
                for (var i = random.Next(0, 4); i > 0; i--)
                    data[random.Next(data.Length)] ^= (byte)(1 << random.Next(8));
                break;
        }
    }

    /// <summary>
    /// A Standard QR data stream made of segments: every mode indicator, defined or not, with a count that fits, overruns the symbol or is the field's maximum, and values inside and outside each mode's range.
    /// </summary>
    private static void FillStandardQrSegments(FuzzRandom random, byte[] data, int version)
    {
        var total = data.Length * 8;
        var position = 0;
        void Put(int value, int bits)
        {
            for (var b = bits - 1; b >= 0 && position < total; b--, position++)
            {
                if (((value >> b) & 1) != 0)
                    data[position >> 3] |= (byte)(0x80 >> (position & 7));
            }
        }

        // Character count widths for versions 1-9, 10-26 and 27-40.
        var widths = version <= 9 ? 0 : version <= 26 ? 1 : 2;
        ReadOnlySpan<int> numeric = [10, 12, 14], alphanumeric = [9, 11, 13], bytes = [8, 16, 16], kanji = [8, 10, 12];

        var segments = random.Next(1, 7);
        for (var s = 0; s < segments && position < total; s++)
        {
            var left = total - position;
            int Count(int countBits, int bitsPerCharacter)
            {
                var fits = Math.Max(0, (left - 4 - countBits) / bitsPerCharacter);
                var count = random.Next(10) switch
                {
                    0 => (1 << countBits) - 1,
                    1 => random.Next(1 << countBits),
                    2 => 0,
                    3 => fits + random.Next(1, 3),
                    4 => fits,
                    _ => random.Next(0, Math.Min(fits, 40) + 1),
                };
                return count & ((1 << countBits) - 1);
            }

            switch (random.Next(14))
            {
                case 0 or 1:
                    {
                        Put(0b0001, 4);
                        var count = Count(numeric[widths], 4);
                        Put(count, numeric[widths]);
                        for (; count >= 3 && position < total; count -= 3)
                            Put(random.Next(8) == 0 ? random.Next(1024) : random.Next(1000), 10);
                        if (count == 2)
                            Put(random.Next(8) == 0 ? random.Next(128) : random.Next(100), 7);
                        else if (count == 1)
                            Put(random.Next(8) == 0 ? random.Next(16) : random.Next(10), 4);
                        break;
                    }
                case 2 or 3:
                    {
                        Put(0b0010, 4);
                        var count = Count(alphanumeric[widths], 6);
                        Put(count, alphanumeric[widths]);
                        for (; count >= 2 && position < total; count -= 2)
                            Put(random.Next(8) == 0 ? random.Next(2048) : random.Next(2025), 11);
                        if (count == 1)
                            Put(random.Next(8) == 0 ? random.Next(64) : random.Next(45), 6);
                        break;
                    }
                case 4 or 5 or 6:
                    {
                        Put(0b0100, 4);
                        var count = Count(bytes[widths], 8);
                        Put(count, bytes[widths]);
                        var kind = random.Next(4);
                        for (; count > 0 && position < total; count--)
                            Put(kind switch { 0 => random.Next(0x20, 0x7F), 1 => random.Next(256), 2 => random.Next(2) == 0 ? 0xE3 : random.Next(0x80, 0xC0), _ => random.Next(0x80, 0x100) }, 8);
                        break;
                    }
                case 7:
                    {
                        Put(0b1000, 4);
                        var count = Count(kanji[widths], 13);
                        Put(count, kanji[widths]);
                        for (; count > 0 && position < total; count--)
                            Put(random.Next(8192), 13);
                        break;
                    }
                case 8 or 9:
                    // ECI: each designator length, the assignments the decoder knows, and the prefix no length has.
                    Put(0b0111, 4);
                    switch (random.Next(5))
                    {
                        case 0: Put(random.Next(3) switch { 0 => 3, 1 => 26, _ => random.Next(128) }, 8); break;
                        case 1: Put(0x8000 | random.Next(16384), 16); break;
                        case 2: Put(0xC00000 | random.Next(1 << 21), 24); break;
                        case 3: Put(0xE0 | random.Next(32), 8); break;
                        default: Put(random.Next(2) == 0 ? 20 : 26, 8); break;
                    }
                    break;
                case 10:
                    // Structured Append: index, count, parity.
                    Put(0b0011, 4);
                    Put(random.Next(16), 4);
                    Put(random.Next(16), 4);
                    Put(random.Next(256), 8);
                    break;
                case 11:
                    // FNC1 in the first position, or in the second with its application indicator.
                    if (random.Next(2) == 0)
                    {
                        Put(0b0101, 4);
                    }
                    else
                    {
                        Put(0b1001, 4);
                        Put(random.Next(256), 8);
                    }
                    break;
                case 12:
                    // A terminator, whole or cut short, with or without more after it.
                    Put(0, random.Next(1, 5));
                    if (random.Next(2) == 0)
                        s = segments;
                    break;
                default:
                    Put(random.Next(2) == 0 ? 0b0110 : random.Next(10, 16), 4);
                    break;
            }
        }

        // After the segments: zeros, the pad codewords, or noise.
        switch (random.Next(3))
        {
            case 0:
                break;
            case 1:
                position = (position + 7) & ~7;
                for (var k = 0; position < total; k++)
                    Put((k & 1) == 0 ? 0xEC : 0x11, 8);
                break;
            default:
                while (position < total)
                    Put(random.Next(256), 8);
                break;
        }
    }
}
