namespace FeatherQR.Tests;

// Images and dimensions nobody drew on purpose: each image read called refuses exactly a side below one and a buffer shorter than the image, and a damaged symbol reads as itself or not at all, but for the Micro QR reader on a damaged or foreign image.
public partial class FuzzTest
{
    private static void DamagedImageCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var text = "FUZZ-" + random.Next(100_000);
        byte[] modules;
        int moduleWidth, moduleHeight;
        var symbology = random.Next(3);
        switch (symbology)
        {
            case 0:
                {
                    var data = QRCodeGenerator.Create(text.AsSpan(), (QREccLevel)random.Next(4), new QRCodeGeneratorOptions { QuietZoneSize = 0, Version = random.Next(3) == 0 ? QRVersionRange.AtLeast(random.Next(1, 12)) : QRVersionRange.Any });
                    moduleWidth = moduleHeight = data.Size;
                    modules = Modules(moduleWidth, moduleHeight, (row, column) => data[row, column]);
                    break;
                }
            case 1:
                {
                    // Digits, so every text fits a Micro QR symbol.
                    text = text[5..];
                    var data = MicroQRCodeGenerator.Create(text.AsSpan(), MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
                    moduleWidth = moduleHeight = data.Size;
                    modules = Modules(moduleWidth, moduleHeight, (row, column) => data[row, column]);
                    break;
                }
            default:
                {
                    var data = RmQRCodeGenerator.Create(text.AsSpan(), (RmQREccLevel)random.Next(2), new RmQRCodeGeneratorOptions { QuietZoneSize = 0 });
                    moduleWidth = data.Width;
                    moduleHeight = data.Height;
                    modules = Modules(moduleWidth, moduleHeight, (row, column) => data[row, column]);
                    break;
                }
        }

        var luminance = Render(modules, moduleWidth, moduleHeight, random.Next(1, 6), random.Next(0, 5), out var width, out var height);
        var damage = random.Next(10);
        switch (damage)
        {
            case 0:
                break;
            case 1:
                // Rectangles of one level.
                for (var k = random.Next(1, 6); k > 0; k--)
                {
                    int x0 = random.Next(width), y0 = random.Next(height);
                    int x1 = Math.Min(width, x0 + random.Next(1, width / 2 + 2)), y1 = Math.Min(height, y0 + random.Next(1, height / 2 + 2));
                    var level = (byte)random.Next(256);
                    for (var y = y0; y < y1; y++)
                        luminance.AsSpan(y * width + x0, x1 - x0).Fill(level);
                }
                break;
            case 2:
                {
                    // Noise on a share of the pixels.
                    var percent = random.Next(1, 30);
                    for (var i = 0; i < luminance.Length; i++)
                    {
                        if (random.Next(100) < percent)
                            luminance[i] = (byte)random.Next(256);
                    }
                    break;
                }
            case 3:
                // The same pixels under another width.
                width = random.Next(1, Math.Max(2, width * 2));
                height = luminance.Length / width;
                if (height == 0)
                {
                    height = 1;
                    width = luminance.Length;
                }
                break;
            case 4:
                {
                    // Any two levels, dark above light or not, with a slope across the light one.
                    var dark = random.Next(256);
                    var light = random.Next(256);
                    var slope = random.Next(-1, 2);
                    for (var i = 0; i < luminance.Length; i++)
                        luminance[i] = (byte)(luminance[i] == 0 ? dark : Math.Clamp(light + i % width * slope / 4, 0, 255));
                    break;
                }
            case 5:
                {
                    // Rows dropped or repeated.
                    var rows = new List<byte>(luminance.Length);
                    for (var y = 0; y < height; y++)
                    {
                        for (var times = random.Next(10) == 0 ? random.Next(0, 4) : 1; times > 0; times--)
                            rows.AddRange(luminance.AsSpan(y * width, width));
                    }
                    luminance = [.. rows];
                    height = luminance.Length / width;
                    break;
                }
            case 6:
                {
                    // A crop.
                    int x0 = random.Next(width / 2 + 1), y0 = random.Next(height / 2 + 1);
                    int cropWidth = random.Next(1, width - x0 + 1), cropHeight = random.Next(1, height - y0 + 1);
                    var crop = new byte[cropWidth * cropHeight];
                    for (var y = 0; y < cropHeight; y++)
                        luminance.AsSpan((y0 + y) * width + x0, cropWidth).CopyTo(crop.AsSpan(y * cropWidth));
                    (luminance, width, height) = (crop, cropWidth, cropHeight);
                    break;
                }
            case 7:
                {
                    // The symbol several times side by side, with pixels inverted here and there.
                    var copies = random.Next(2, 5);
                    var sheet = new byte[width * copies * height];
                    for (var k = 0; k < copies; k++)
                    {
                        for (var y = 0; y < height; y++)
                            luminance.AsSpan(y * width, width).CopyTo(sheet.AsSpan(y * width * copies + k * width));
                    }
                    for (var i = random.Next(0, 200); i > 0; i--)
                        sheet[random.Next(sheet.Length)] ^= 0xFF;
                    (luminance, width) = (sheet, width * copies);
                    break;
                }
            case 8:
                // Sizes that are empty, a single row, or narrow, over a buffer the size's length, longer, or a few bytes short.
                width = random.Next(6) switch { 0 => 0, 1 => 1, 2 => luminance.Length, _ => random.Next(1, 30) };
                height = width == 0 ? random.Next(0, 3) : random.Next(3) == 0 ? 1 : luminance.Length / width;
                if (random.Next(2) == 0)
                    luminance = luminance[..Math.Clamp(width * height - random.Next(0, 4), 0, luminance.Length)];
                break;
            default:
                {
                    // No symbol: two-level noise in blocks of one to four pixels.
                    width = random.Next(1, 160);
                    height = random.Next(1, 160);
                    luminance = new byte[width * height];
                    var block = random.Next(1, 5);
                    var cells = new byte[(width / block + 1) * (height / block + 1)];
                    random.NextBytes(cells);
                    for (var y = 0; y < height; y++)
                    {
                        for (var x = 0; x < width; x++)
                            luminance[y * width + x] = (cells[y / block * (width / block + 1) + x / block] & 1) == 0 ? (byte)0 : (byte)255;
                    }
                    break;
                }
        }
        var intact = damage == 0;
        // A dimension that is not the buffer's. One case in six, so a run of 80 cases almost never misses a refusal.
        if (random.Next(6) == 0)
        {
            intact = false;
            if (random.Next(2) == 0)
                width = Odd(random, 1, 200);
            else
                height = Odd(random, 1, 200);
        }
        fuzz.Detail = $"symbology {symbology} text {text} damage {damage}, {width} x {height} over {luminance.Length} bytes";

        // Noise may hold anything. Every other image holds this one symbol or its remains.
        var onlyThisText = damage != 9;
        void Read(string reader, Symbology readAs, bool ok, string? read)
        {
            if (!ok)
                return;
            fuzz.Reached("read");
            // The Micro QR reader admits a rare false read of a damaged or foreign image by design, so only an intact Micro QR image holds it to the text.
            if (onlyThisText && read != text && (readAs != Symbology.MicroQR || intact && symbology == (int)Symbology.MicroQR))
                fuzz.Fail($"{reader} reads another text than the image holds", $"\"{Escape(read ?? "")}\" from an image of \"{text}\"");
        }

        // An image entry point refuses a side below one and a buffer shorter than the image, and nothing else.
        var (image, w, h) = (luminance, width, height);
        var refused = w < 1 || h < 1 || image.Length < (long)w * h;
        if (refused)
            fuzz.Reached("bad dimensions");
        {
            var ok = false;
            string? read = null;
            if (fuzz.Expect("QRCodeDecoder.TryDecodeImage", refused, () => ok = QRCodeDecoder.TryDecodeImage(image, w, h, out read, out _)))
                Read("QRCodeDecoder", Symbology.StandardQR, ok, read);
            if (fuzz.Expect("MicroQRCodeDecoder.TryDecodeImage", refused, () => ok = MicroQRCodeDecoder.TryDecodeImage(image, w, h, out read, out _)))
                Read("MicroQRCodeDecoder", Symbology.MicroQR, ok, read);
            if (fuzz.Expect("RmQRCodeDecoder.TryDecodeImage", refused, () => ok = RmQRCodeDecoder.TryDecodeImage(image, w, h, out read, out _)))
                Read("RmQRCodeDecoder", Symbology.RmQR, ok, read);
        }
        SymbolDecodeResult[]? all = null;
        if (fuzz.Expect("SymbolDecoder.DecodeImageSymbols", refused, () => all = SymbolDecoder.DecodeImageSymbols(image, w, h)))
        {
            foreach (var symbol in all!)
                Read("SymbolDecoder", symbol.Symbology, symbol.Success, symbol.Text);
        }
        var room = new SymbolDecodeResult[random.Next(0, 3)];
        var count = 0;
        if (fuzz.Expect("SymbolDecoder.DecodeImageSymbols(destination)", refused, () => count = SymbolDecoder.DecodeImageSymbols(image, w, h, room)))
        {
            if ((uint)count > (uint)room.Length)
                fuzz.Fail("the destination form returns more than its room", $"{count} for room for {room.Length}");
            foreach (var symbol in room.AsSpan(0, Math.Clamp(count, 0, room.Length)))
                Read("SymbolDecoder(destination)", symbol.Symbology, symbol.Success, symbol.Text);
        }

        if (random.Next(4) == 0)
        {
            fuzz.Expect("QRCodeDecoder.DecodeImageSymbols", refused, () => QRCodeDecoder.DecodeImageSymbols(image, w, h));
            fuzz.Expect("QRCodeDecoder.TryDecodeImageBytes", refused, () => QRCodeDecoder.TryDecodeImageBytes(image, w, h, out byte[] _, out _));
            fuzz.Expect("MicroQRCodeDecoder.DecodeImageSymbolsBytes", refused, () => MicroQRCodeDecoder.DecodeImageSymbolsBytes(image, w, h));
            fuzz.Expect("RmQRCodeDecoder.DecodeImageSymbols", refused, () => RmQRCodeDecoder.DecodeImageSymbols(image, w, h));
        }
    }

    private static byte[] Modules(int width, int height, Func<int, int, bool> dark)
    {
        var modules = new byte[width * height];
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < width; column++)
                modules[row * width + column] = dark(row, column) ? (byte)1 : (byte)0;
        }
        return modules;
    }

    private static void LuminanceCase(FuzzCase fuzz)
    {
        var random = fuzz.Random;
        var layout = (PixelLayout)random.Next(random.Next(10) == 0 ? 10 : 7);
        var pixelBytes = layout switch { PixelLayout.Gray8 => 1, PixelLayout.Rgb24 or PixelLayout.Bgr24 => 3, _ => 4 };
        var width = random.Next(10) == 0 ? Odd(random, 0, 80) : random.Next(0, 80);
        var height = random.Next(10) == 0 ? Odd(random, 0, 40) : random.Next(0, 40);
        // Buffers are sized for the image a caller meant, cut to a size worth allocating, then made a little short or long.
        var meantWidth = Math.Clamp(width, 0, 4000);
        var meantHeight = Math.Clamp(height, 0, 4000);
        var rowBytes = random.Next(4) == 0 ? meantWidth * pixelBytes + random.Next(-4, 12) : meantWidth * pixelBytes;
        var pixelsNeeded = meantHeight == 0 ? 0 : Math.Max(0, rowBytes) * (meantHeight - 1) + meantWidth * pixelBytes;
        var pixels = new byte[Math.Clamp(pixelsNeeded + (random.Next(4) == 0 ? random.Next(-8, 9) : 0), 0, 4_000_000)];
        random.NextBytes(pixels);
        var length = Math.Clamp(meantWidth * meantHeight + (random.Next(4) == 0 ? random.Next(-8, 9) : 0), 0, 4_000_000);
        var luminance = Guarded(length, ByteGuard);
        var premultiplied = random.Next(2) == 0;
        fuzz.Detail = $"{layout} {width} x {height}, rows of {rowBytes} bytes, {pixels.Length} pixel bytes into {length}, premultiplied {premultiplied}";

        // With a pixel to read, the refusals are an undefined layout, rows shorter than a row of pixels, and a buffer too short on either side.
        // Without one, the refusals are an undefined layout and a negative dimension or stride.
        var convert = () => LuminanceConverter.Convert(pixels, width, height, rowBytes, layout, premultiplied, luminance.AsSpan(Guard, length));
        var hasPixels = width > 0 && height > 0;
        var refused = (uint)layout > (uint)PixelLayout.Bgr888x || (hasPixels ? rowBytes < (long)width * pixelBytes || length < (long)width * height || pixels.Length < (long)(height - 1) * rowBytes + (long)width * pixelBytes : width < 0 || height < 0 || rowBytes < 0);
        if (fuzz.Expect("LuminanceConverter.Convert", refused, convert))
        {
            fuzz.Reached("converted");
            if (layout == PixelLayout.Gray8 && hasPixels)
            {
                for (var y = 0; y < height; y++)
                {
                    if (luminance.AsSpan(Guard + y * width, width).SequenceEqual(pixels.AsSpan(y * rowBytes, width)))
                        continue;
                    fuzz.Fail("a Gray8 row is not copied as it is");
                    break;
                }
            }
        }
        else
        {
            fuzz.Reached("refused");
        }
        if (!Intact(luminance, length, ByteGuard))
            fuzz.Fail("luminance written outside the destination");
    }
}
