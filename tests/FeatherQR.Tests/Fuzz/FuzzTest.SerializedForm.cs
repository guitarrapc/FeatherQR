using System.Xml.Linq;
using FeatherQR.Internals.MicroQR;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

// Serialized symbols, damaged or not, given to any of the three data types: a restore throws only what it documents, and what it returns is a symbol of its version's size.
public partial class FuzzTest
{
    /// <summary>A generated symbol of a random symbology (0 Standard QR, 1 Micro QR, 2 rMQR).</summary>
    private static (object Data, int Symbology, int QuietZone) AnySymbol(FuzzRandom random)
    {
        var text = RandomText(random, 30);
        if (!IsWellFormed(text))
            text = "HELLO 123";
        var quietZone = random.Next(0, 5);
        var symbology = random.Next(3);
        while (true)
        {
            try
            {
                return symbology switch
                {
                    0 => (QRCodeGenerator.Create(text.AsSpan(), (QREccLevel)random.Next(4), new QRCodeGeneratorOptions { QuietZoneSize = quietZone, Version = random.Next(4) == 0 ? QRVersionRange.AtLeast(random.Next(1, 41)) : QRVersionRange.Any }), 0, quietZone),
                    1 => (MicroQRCodeGenerator.Create(text.AsSpan(0, Math.Min(text.Length, 5)), (MicroQREccLevel)random.Next(1, 3), new MicroQRCodeGeneratorOptions { QuietZoneSize = quietZone }), 1, quietZone),
                    _ => (RmQRCodeGenerator.Create(text.AsSpan(), (RmQREccLevel)random.Next(2), new RmQRCodeGeneratorOptions { QuietZoneSize = quietZone }), 2, quietZone),
                };
            }
            catch (ArgumentException)
            {
                // The text does not fit this symbology at this level.
                text = "12345";
            }
        }
    }

    private static void SerializedFormCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var (data, symbology, madeWith) = AnySymbol(random);
        fuzz.Detail = $"symbology {symbology}";
        var raw = data switch { QRCodeData d => d.GetRawData(), MicroQRCodeData d => d.GetRawData(), _ => ((RmQRCodeData)data).GetRawData() };
        var bytes = (byte[])raw.Clone();
        // Bytes that keep a header of their own type and every module it names.
        var whole = false;
        switch (random.Next(10))
        {
            case 0:
                break;
            case 8 or 9:
                {
                    // Random bytes do not pass the format information, so this keeps a real symbol's modules and changes only the size.
                    var (width, height) = data switch { QRCodeData d => (d.Size, d.Size), MicroQRCodeData d => (d.Size, d.Size), _ => (((RmQRCodeData)data).Width, ((RmQRCodeData)data).Height) };
                    (width, height) = (width - 2 * madeWith, height - 2 * madeWith);
                    var (newWidth, newHeight) = (AnotherSize(random, width), AnotherSize(random, height));
                    if (symbology == 0 || random.Next(2) == 0)
                        newHeight = symbology == 2 ? height : newWidth;
                    bytes = Resized(data, madeWith, newWidth, newHeight);
                    whole = true;
                    if (newWidth == width && newHeight == height && !bytes.AsSpan().SequenceEqual(raw))
                        fuzz.Fail("the serialized form is not the header and the modules row by row", $"{width} x {height}");
                    break;
                }
            case 1:
                bytes = raw[..random.Next(raw.Length + 1)];
                break;
            case 2:
                bytes = [.. raw, .. new byte[random.Next(1, 40)]];
                random.NextBytes(bytes.AsSpan(raw.Length));
                whole = true;
                break;
            case 3:
                // A byte past the magic: a type or size field, or a Standard QR's first modules.
                bytes[Math.Min(3 + random.Next(3), bytes.Length - 1)] = (byte)random.Next(256);
                break;
            case 4:
                for (var i = random.Next(1, 30); i > 0; i--)
                    bytes[random.Next(bytes.Length)] ^= (byte)(1 << random.Next(8));
                break;
            case 5:
                random.NextBytes(bytes.AsSpan(Math.Min(bytes.Length, 6)));
                break;
            case 6:
                bytes = new byte[random.Next(0, 4200)];
                random.NextBytes(bytes);
                raw.AsSpan(0, Math.Min(random.Next(3, 7), Math.Min(raw.Length, bytes.Length))).CopyTo(bytes);
                break;
            default:
                bytes[random.Next(Math.Min(bytes.Length, 8))] = (byte)random.Next(256);
                bytes = bytes[..random.Next(bytes.Length + 1)];
                break;
        }
        var quietZone = random.Next(20) == 0 ? random.Next(-2, 10_003) : random.Next(0, 6);
        // One type's bytes given to another type are damage too.
        var restoreAs = random.Next(4) == 0 ? random.Next(3) : symbology;
        fuzz.Detail = $"symbology {symbology} restored as {restoreAs}, quiet zone {quietZone}, bytes {Hex(bytes)}";
        var throws = quietZone is >= 0 and <= 10_000 ? FuzzThrows.Restore : FuzzThrows.RestoreOrArgument;
        // A type's own bytes, unchanged, restore. The serialized form holds no quiet zone, so any valid one is taken.
        if (throws == FuzzThrows.Restore && restoreAs == symbology && bytes.AsSpan().SequenceEqual(raw))
            throws = FuzzThrows.Nothing;
        // Whole bytes cannot end before the matrix is filled.
        else if (throws == FuzzThrows.Restore && restoreAs == symbology && whole)
            throws = FuzzThrows.RestoreWhole;

        switch (restoreAs)
        {
            case 0:
                {
                    QRCodeData? d = null;
                    if (!fuzz.Call("QRCodeData(rawData)", throws, () => d = new QRCodeData(bytes, quietZone)))
                        break;
                    CheckRestored(fuzz, d!.Size, d.Size, d.Size == 17 + 4 * d.Version + 2 * quietZone, (row, column) => d[row, column], d.GetModuleRectangles,
                        () => { _ = d.EccLevel; _ = d.MaskPattern; for (var i = 0; i < 3; i++) d.GetFinderPatternRectangle(i); },
                        () => QRCodeDecoder.TryDecode(d, out _, out _), () => SymbolImageWriter.GetSvgString(d), () => SymbolImageWriter.GetPngBytes(d), () => SymbolImageWriter.GetTerminalText(d),
                        d.GetRawData, () => new QRCodeData(d.GetRawData(), quietZone).GetRawData());
                    return;
                }
            case 1:
                {
                    MicroQRCodeData? d = null;
                    if (!fuzz.Call("MicroQRCodeData(rawData)", throws, () => d = new MicroQRCodeData(bytes, quietZone)))
                        break;
                    CheckRestored(fuzz, d!.Size, d.Size, d.Size == MicroQRConstants.SizeFromVersion(d.Version) + 2 * quietZone, (row, column) => d[row, column], d.GetModuleRectangles,
                        () => { _ = d.EccLevel; _ = d.MaskPattern; d.GetFinderPatternRectangle(); },
                        () => MicroQRCodeDecoder.TryDecode(d, out _, out _), () => SymbolImageWriter.GetSvgString(d), () => SymbolImageWriter.GetPngBytes(d), () => SymbolImageWriter.GetTerminalText(d),
                        d.GetRawData, () => new MicroQRCodeData(d.GetRawData(), quietZone).GetRawData());
                    return;
                }
            default:
                {
                    RmQRCodeData? d = null;
                    if (!fuzz.Call("RmQRCodeData(rawData)", throws, () => d = new RmQRCodeData(bytes, quietZone)))
                        break;
                    CheckRestored(fuzz, d!.Width, d.Height, d.Width == RmQRConstants.GetWidth(d.Version) + 2 * quietZone && d.Height == RmQRConstants.GetHeight(d.Version) + 2 * quietZone, (row, column) => d[row, column], d.GetModuleRectangles,
                        () => { _ = d.EccLevel; d.GetFinderPatternRectangle(); },
                        () => RmQRCodeDecoder.TryDecode(d, out _, out _), () => SymbolImageWriter.GetSvgString(d), () => SymbolImageWriter.GetPngBytes(d), () => SymbolImageWriter.GetTerminalText(d),
                        d.GetRawData, () => new RmQRCodeData(d.GetRawData(), quietZone).GetRawData());
                    return;
                }
        }
        fuzz.Reached("refused");
    }

    private static int AnotherSize(FuzzRandom random, int size)
        => random.Next(4) switch { 0 => size, 1 => Math.Clamp(size + random.Next(-4, 5), 0, 255), 2 => random.Next(0, 30), _ => random.Next(256) };

    /// <summary>
    /// The symbol's serialized form under another size, each module copied from one of the symbol's own.
    /// </summary>
    private static byte[] Resized(object data, int quietZone, int width, int height)
    {
        var (module, fromWidth, fromHeight, header) = data switch
        {
            QRCodeData d => ((Func<int, int, bool>)((row, column) => d[row, column]), d.Size - 2 * quietZone, d.Size - 2 * quietZone, (byte[])[0x51, 0x52, 0x52, (byte)width]),
            MicroQRCodeData d => ((row, column) => d[row, column], d.Size - 2 * quietZone, d.Size - 2 * quietZone, [0x51, 0x52, 0x58, MicroQRConstants.SymbolTypeMicroQR, (byte)width, (byte)height]),
            _ => ((row, column) => ((RmQRCodeData)data)[row, column], ((RmQRCodeData)data).Width - 2 * quietZone, ((RmQRCodeData)data).Height - 2 * quietZone, [0x51, 0x52, 0x58, RmQRConstants.SymbolTypeRmQR, (byte)width, (byte)height]),
        };
        var raw = new byte[header.Length + (width * height + 7) / 8];
        header.CopyTo(raw, 0);
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
            {
                if (!module(quietZone + Near(row, height, fromHeight), quietZone + Near(column, width, fromWidth)))
                    continue;
                var bit = row * width + column;
                raw[header.Length + bit / 8] |= (byte)(0x80 >> (bit % 8));
            }
        }
        return raw;

        // Twelve modules cover the format information beside every corner.
        static int Near(int i, int size, int from) => Math.Clamp(i < 12 || i < size - 12 ? i : from - (size - i), 0, from - 1);
    }

    private static void CheckRestored(FuzzCase fuzz, int width, int height, bool sizeIsTheVersions, Func<int, int, bool> module, Func<ModuleRect[]> rectangles, Action properties, Action decode,
        Func<string> svg, Func<byte[]> png, Func<string> terminal, Func<byte[]> serialize, Func<byte[]> serializeRestored)
    {
        fuzz.Reached("restored");
        if (!sizeIsTheVersions)
            fuzz.Fail("a restored symbol is not its version's size", $"{width} x {height} modules");
        fuzz.Call("the properties", FuzzThrows.Nothing, properties);
        // A quiet zone of thousands of modules is a legal restore and a huge image: the members above are enough for it.
        if (width > 400 || height > 400)
            return;

        var dark = new bool[width * height];
        fuzz.Call("the indexer", FuzzThrows.Nothing, () =>
        {
            for (var row = 0; row < height; row++)
            {
                for (var column = 0; column < width; column++)
                    dark[row * width + column] = module(row, column);
            }
        });
        fuzz.Call("GetModuleRectangles", FuzzThrows.Nothing, () =>
        {
            var covered = new bool[width * height];
            foreach (var r in rectangles())
            {
                if (r.X < 0 || r.Y < 0 || r.Width < 0 || r.Height < 0 || (long)r.X + r.Width > width || (long)r.Y + r.Height > height)
                {
                    fuzz.Fail("a module rectangle leaves the symbol", $"{r.X},{r.Y} {r.Width} x {r.Height} in {width} x {height}");
                    return;
                }
                for (var row = r.Y; row < r.Y + r.Height; row++)
                {
                    for (var column = r.X; column < r.X + r.Width; column++)
                    {
                        if (covered[row * width + column])
                        {
                            fuzz.Fail("module rectangles overlap");
                            return;
                        }
                        covered[row * width + column] = true;
                    }
                }
            }
            if (!covered.AsSpan().SequenceEqual(dark))
                fuzz.Fail("module rectangles do not cover exactly the dark modules");
        });
        fuzz.Call("TryDecode(restored)", FuzzThrows.Nothing, decode);
        string? markup = null;
        if (fuzz.Call("GetSvgString(restored)", FuzzThrows.Nothing, () => markup = svg()))
            fuzz.Call("reading the SVG as XML", FuzzThrows.Nothing, () => XDocument.Parse(markup!));
        fuzz.Call("GetPngBytes(restored)", FuzzThrows.Nothing, () => png());
        fuzz.Call("GetTerminalText(restored)", FuzzThrows.Nothing, () => terminal());
        fuzz.Call("restoring what was restored", FuzzThrows.Nothing, () =>
        {
            if (!serializeRestored().AsSpan().SequenceEqual(serialize()))
                fuzz.Fail("restored data serializes differently the second time");
        });
    }
}
