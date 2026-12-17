using System.Text;
using System.Xml.Linq;

namespace FeatherQR.Tests;

// Any image options on any symbol: a value is refused with an argument exception or drawn, the sizes the forms report agree, the SVG is well-formed, and pixels stay inside the destination and off the bytes between rows.
public partial class FuzzTest
{
    // Above this the forms are only sized, not drawn.
    private const long DrawnPixelLimit = 1_500_000;

    private static void ImageWriterCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var (data, symbology, _) = AnySymbol(random);
        var options = new SymbolImageOptions();
        var set = new StringBuilder();
        void Set(string name, object? value, Action assign)
        {
            set.Append(name).Append('=').Append(value ?? "null").Append(' ');
            fuzz.Detail = $"symbology {symbology} {set}";
            fuzz.Call($"SymbolImageOptions.{name}", FuzzThrows.Argument, assign);
        }

        if (random.Next(2) == 0) { var v = Odd(random, 1, 12); Set("ModulePixelSize", v, () => options.ModulePixelSize = v); }
        if (random.Next(3) == 0) { var v = Odd(random, 1, 700); Set("Width", v, () => options.Width = v); }
        if (random.Next(3) == 0) { var v = Odd(random, 1, 700); Set("Height", v, () => options.Height = v); }
        if (random.Next(3) == 0) { var v = (ModuleStyle)random.Next(random.Next(10) == 0 ? 6 : 3); Set("ModuleStyle", v, () => options.ModuleStyle = v); }
        if (random.Next(3) == 0) { var v = (FinderPatternStyle)random.Next(random.Next(10) == 0 ? 7 : 4); Set("FinderPatternStyle", v, () => options.FinderPatternStyle = v); }
        if (random.Next(3) == 0) { var v = Odd(random, 0, 101); Set("ModuleScalePercent", v, () => options.ModuleScalePercent = v); }
        if (random.Next(3) == 0) { var v = Odd(random, 0, 101); Set("ModuleCornerRadiusPercent", v, () => options.ModuleCornerRadiusPercent = v); }
        if (random.Next(3) == 0) { var v = Odd(random, 0, 101); Set("FinderPatternCornerRadiusPercent", v, () => options.FinderPatternCornerRadiusPercent = v); }
        if (random.Next(4) == 0) { var v = random.Next(2) == 0; Set("FillCanvas", v, () => options.FillCanvas = v); }
        if (random.Next(3) == 0) { var v = RandomColor(random); Set("DarkColor", v, () => options.DarkColor = v); }
        if (random.Next(3) == 0) { var v = RandomColor(random); Set("LightColor", v, () => options.LightColor = v); }
        if (random.Next(3) == 0)
        {
            var icon = Odd(random, 0, 12);
            Set("IconSizeModules", icon, () => options.IconSizeModules = icon);
            var border = Odd(random, 0, 4);
            Set("IconBorderModules", border, () => options.IconBorderModules = border);
            if (random.Next(2) == 0) { var v = Odd(random, 0, 101); Set("MaxCoreOccupancyPercent", v, () => options.MaxCoreOccupancyPercent = v); }
            if (random.Next(2) == 0)
            {
                // The icon's bytes and media type go into the SVG as the caller gave them, so they are given as an attacker would.
                var image = new byte[random.Next(0, 300)];
                random.NextBytes(image);
                string?[] mediaTypes = ["image/png", "image/svg+xml", null, "", "image/png\" onload=\"x", "a<b>&'\"", "\0\uD800", "image/jpeg"];
                var mediaType = mediaTypes[random.Next(mediaTypes.Length)];
                Set("IconImage", $"{image.Length} bytes", () => options.IconImage = image);
                Set("IconMediaType", mediaType is null ? null : Escape(mediaType), () => options.IconMediaType = mediaType);
            }
        }
        fuzz.Detail = $"symbology {symbology} {set}";

        Func<ImageSize> getSize = data switch { QRCodeData d => () => SymbolImageWriter.GetImageSize(d, options), MicroQRCodeData d => () => SymbolImageWriter.GetImageSize(d, options), _ => () => SymbolImageWriter.GetImageSize((RmQRCodeData)data, options) };
        Func<ImageRect> getRectangle = data switch { QRCodeData d => () => SymbolImageWriter.GetSymbolRectangle(d, options), MicroQRCodeData d => () => SymbolImageWriter.GetSymbolRectangle(d, options), _ => () => SymbolImageWriter.GetSymbolRectangle((RmQRCodeData)data, options) };
        // GetImageSize refuses an icon that does not fit, a set size that gives a module under one pixel, and a side past an int.
        // A set side of at least one pixel a module, up to 100,000, keeps every side inside an int.
        var (columns, rows) = data switch { QRCodeData d => (d.Size, d.Size), MicroQRCodeData d => (d.Size, d.Size), _ => (((RmQRCodeData)data).Width, ((RmQRCodeData)data).Height) };
        static bool SideTaken(int set, int modules) => set == 0 || set >= modules && set <= 100_000;
        var mayRefuse = options.IconSizeModules != 0 || !options.IconImage.IsEmpty
            || (options.Width != 0 || options.Height != 0 ? !SideTaken(options.Width, columns) || !SideTaken(options.Height, rows) : (long)Math.Max(columns, rows) * options.ModulePixelSize > int.MaxValue);
        ImageSize size = default;
        if (!fuzz.Call("SymbolImageWriter.GetImageSize", mayRefuse ? FuzzThrows.Argument : FuzzThrows.Nothing, () => size = getSize()))
        {
            fuzz.Reached("refused");
            return;
        }
        if (size.Width <= 0 || size.Height <= 0)
            fuzz.Fail("an image without pixels", $"{size.Width} x {size.Height}");
        ImageRect rectangle = default;
        // Options one form takes, every form takes.
        if (fuzz.Call("SymbolImageWriter.GetSymbolRectangle", FuzzThrows.Nothing, () => rectangle = getRectangle()) && (rectangle.X < 0 || rectangle.Y < 0 || rectangle.Width <= 0 || rectangle.Height <= 0 || (long)rectangle.X + rectangle.Width > size.Width || (long)rectangle.Y + rectangle.Height > size.Height))
            fuzz.Fail("the symbol rectangle leaves the image", $"{rectangle.X},{rectangle.Y} {rectangle.Width} x {rectangle.Height} in {size.Width} x {size.Height}");
        if ((long)size.Width * size.Height > DrawnPixelLimit)
            return;

        CheckPixels(fuzz, data, options, size);

        Func<byte[]> getPng = data switch { QRCodeData d => () => SymbolImageWriter.GetPngBytes(d, options), MicroQRCodeData d => () => SymbolImageWriter.GetPngBytes(d, options), _ => () => SymbolImageWriter.GetPngBytes((RmQRCodeData)data, options) };
        Func<string> getSvg = data switch { QRCodeData d => () => SymbolImageWriter.GetSvgString(d, options), MicroQRCodeData d => () => SymbolImageWriter.GetSvgString(d, options), _ => () => SymbolImageWriter.GetSvgString((RmQRCodeData)data, options) };
        byte[]? png = null;
        if (fuzz.Call("SymbolImageWriter.GetPngBytes", FuzzThrows.Nothing, () => png = getPng()))
        {
            fuzz.Reached("written");
            // Signature, then the header chunk's width and height, big-endian.
            if (png!.Length < 24 || !png.AsSpan(0, 8).SequenceEqual((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
                fuzz.Fail("a PNG without its signature");
            else if (System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16)) != size.Width || System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20)) != size.Height)
                fuzz.Fail("the PNG header's size is not GetImageSize's", $"{size.Width} x {size.Height}");
        }
        string? svg = null;
        if (fuzz.Call("SymbolImageWriter.GetSvgString", FuzzThrows.Nothing, () => svg = getSvg()))
            fuzz.Call("reading the SVG as XML", FuzzThrows.Nothing, () => XDocument.Parse(svg!));
        if (data is QRCodeData standard)
        {
            // Options the writers took hold an icon area that fits, or none.
            ImageRect icon = default;
            if (fuzz.Expect("SymbolImageWriter.GetIconRectangle", options.IconSizeModules == 0, () => icon = SymbolImageWriter.GetIconRectangle(standard, options))
                && (icon.X < rectangle.X || icon.Y < rectangle.Y || icon.Width <= 0 || icon.Height <= 0 || icon.X + icon.Width > rectangle.X + rectangle.Width || icon.Y + icon.Height > rectangle.Y + rectangle.Height))
                fuzz.Fail("the icon rectangle leaves the symbol", $"{icon.X},{icon.Y} {icon.Width} x {icon.Height}");
        }
    }

    private static SymbolColor RandomColor(FuzzRandom random)
        => new((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256), (byte)(random.Next(3) == 0 ? random.Next(256) : 255));

    private static void CheckPixels(FuzzCase fuzz, object data, SymbolImageOptions options, ImageSize size)
    {
        var random = fuzz.Random;
        var layout = (PixelLayout)random.Next(random.Next(15) == 0 ? 9 : 7);
        var premultiplied = random.Next(2) == 0;
        fuzz.Detail += $", {layout} premultiplied {premultiplied}";
        var pixelBytes = layout switch { PixelLayout.Gray8 => 1, PixelLayout.Rgb24 or PixelLayout.Bgr24 => 3, _ => 4 };
        var needed = 0;
        Func<int> getNeeded = data switch { QRCodeData d => () => SymbolImageWriter.GetPixelBufferSize(d, layout, options), MicroQRCodeData d => () => SymbolImageWriter.GetPixelBufferSize(d, layout, options), _ => () => SymbolImageWriter.GetPixelBufferSize((RmQRCodeData)data, layout, options) };
        var undefined = (uint)layout > (uint)PixelLayout.Bgr888x;
        if (!fuzz.Expect("SymbolImageWriter.GetPixelBufferSize", undefined, () => needed = getNeeded()))
        {
            if (undefined)
            {
                // Room for the widest pixel, so the layout is the only thing to refuse.
                var room = new byte[size.Width * size.Height * 4];
                Action writeUndefined = data switch
                {
                    QRCodeData d => () => SymbolImageWriter.TryWritePixels(d, room, layout, premultiplied, out _, out _, options),
                    MicroQRCodeData d => () => SymbolImageWriter.TryWritePixels(d, room, layout, premultiplied, out _, out _, options),
                    _ => () => SymbolImageWriter.TryWritePixels((RmQRCodeData)data, room, layout, premultiplied, out _, out _, options),
                };
                fuzz.Expect("SymbolImageWriter.TryWritePixels", true, writeUndefined);
            }
            return;
        }
        if (needed != size.Width * size.Height * pixelBytes)
            fuzz.Fail($"GetPixelBufferSize is not the image's size for {layout}", $"{needed} bytes for {size.Width} x {size.Height}");

        // The tight form with a destination too short, exact or too long, or the row form with rows of any length.
        var rowBytes = random.Next(4) == 0 ? size.Width * pixelBytes + random.Next(-3, 9) : -1;
        var length = rowBytes >= 0
            ? Math.Max(0, Math.Max(0, rowBytes) * size.Height + random.Next(-2, 3))
            : random.Next(4) switch { 0 => Math.Max(0, needed - random.Next(1, 9)), 1 => needed + random.Next(1, 9), _ => needed };
        fuzz.Detail += $", rows of {rowBytes} bytes into {length}";
        var destination = Guarded(length, ByteGuard);
        var wrote = false;
        int width = 0, height = 0;
        Action write = (data, rowBytes >= 0) switch
        {
            (QRCodeData d, false) => () => wrote = SymbolImageWriter.TryWritePixels(d, destination.AsSpan(Guard, length), layout, premultiplied, out width, out height, options),
            (MicroQRCodeData d, false) => () => wrote = SymbolImageWriter.TryWritePixels(d, destination.AsSpan(Guard, length), layout, premultiplied, out width, out height, options),
            (RmQRCodeData d, false) => () => wrote = SymbolImageWriter.TryWritePixels(d, destination.AsSpan(Guard, length), layout, premultiplied, out width, out height, options),
            (QRCodeData d, true) => () => wrote = SymbolImageWriter.TryWritePixels(d, destination.AsSpan(Guard, length), rowBytes, layout, premultiplied, out width, out height, options),
            (MicroQRCodeData d, true) => () => wrote = SymbolImageWriter.TryWritePixels(d, destination.AsSpan(Guard, length), rowBytes, layout, premultiplied, out width, out height, options),
            _ => () => wrote = SymbolImageWriter.TryWritePixels((RmQRCodeData)data, destination.AsSpan(Guard, length), rowBytes, layout, premultiplied, out width, out height, options),
        };
        var form = $"{layout}, {(rowBytes >= 0 ? $"rows of {rowBytes} bytes" : "tight rows")}, {length} of {needed} bytes";
        // Rows shorter than a row of pixels are the one refusal left. Every other destination is written or reported short.
        var rowLength = size.Width * pixelBytes;
        var fits = rowBytes >= 0 ? length >= (long)(size.Height - 1) * rowBytes + rowLength : length >= needed;
        if (fuzz.Expect("SymbolImageWriter.TryWritePixels", rowBytes >= 0 && rowBytes < rowLength, write))
        {
            if (!wrote)
                fuzz.Reached("short destination");
            if (wrote && (width != size.Width || height != size.Height))
                fuzz.Fail("TryWritePixels reports another size than GetImageSize", $"{width} x {height}, GetImageSize {size.Width} x {size.Height} ({form})");
            if (wrote != fits)
                fuzz.Fail($"TryWritePixels returns {wrote} for a destination that {(fits ? "fits" : "does not fit")}", form);
            // The bytes between rows and past the last row are documented as left as they were.
            if (wrote && fits && size.Height > 0 && !RowGapsIntact(destination.AsSpan(Guard, length), rowBytes >= 0 ? rowBytes : rowLength, rowLength, size.Height))
                fuzz.Fail("pixels written between rows or past the image", form);
        }
        if (!Intact(destination, length, ByteGuard))
            fuzz.Fail("pixels written outside the destination", form);
    }

    private static bool RowGapsIntact(ReadOnlySpan<byte> destination, int rowBytes, int rowLength, int height)
    {
        for (var y = 0; y < height - 1; y++)
        {
            if (destination.Slice(y * rowBytes + rowLength, rowBytes - rowLength).IndexOfAnyExcept(ByteGuard) >= 0)
                return false;
        }
        return destination[((height - 1) * rowBytes + rowLength)..].IndexOfAnyExcept(ByteGuard) < 0;
    }
}
