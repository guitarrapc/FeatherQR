#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0
#:project ../../src/FeatherQR/FeatherQR.csproj
#:package SkiaSharp
// The card uses a system font. On Linux that takes this package and fontconfig, not SkiaSharp.NativeAssets.Linux.NoDependencies.
#:package SkiaSharp.NativeAssets.Linux
using System.Buffers;
using FeatherQR;
using SkiaSharp;

// The images at the top of the README, made with the FeatherQR package and SkiaSharp, without FeatherQR.SkiaSharp.
// Run from any directory, for example from the repository root: dotnet run samples/Dotfiles/FeatherQRWithSkiaSharpGallery.cs
// FeatherQRWithSkiaSharp.cs is the shorter sample to start from.

const string url = "https://github.com/guitarrapc/FeatherQR/blob/main/README.md";
// dotnet run sets this to the directory of this file.
var sampleDirectory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var logoDirectory = Path.Combine(sampleDirectory, "..", "ConsoleApp", "samples");
var outputDirectory = Path.Combine(sampleDirectory, "gallery");
Directory.CreateDirectory(outputDirectory);
var failures = 0;

// The README shows these at their pixel size, three to a row, so they are 248 px. The rMQR code has a row to itself.
var square = new SymbolImageOptions { Width = 248, Height = 248 };

// A card with a gradient, round modules, a logo and text
{
    var qr = QRCodeGenerator.Create(url, QREccLevel.H, new QRCodeGeneratorOptions { QuietZoneSize = 2 });
    using var surface = SKSurface.Create(new SKImageInfo(248, 248));
    var canvas = surface.Canvas;
    canvas.Clear(SKColors.White);
    canvas.Scale(248 / 1200f); // the card is laid out on a 1200 px grid

    using var border = new SKPaint { Color = SKColor.Parse("E0E0E0"), Style = SKPaintStyle.Stroke, StrokeWidth = 3, IsAntialias = true };
    canvas.DrawRoundRect(SKRect.Create(30, 30, 1140, 1140), 100, 100, border);

    canvas.Save();
    canvas.Translate(150, 80);
    canvas.Scale(900f / qr.Size); // one unit is one module from here
    SKColor[] colors = [SKColor.Parse("FCAF45"), SKColor.Parse("F77737"), SKColor.Parse("E1306C"), SKColor.Parse("C13584"), SKColor.Parse("833AB4")];
    using (var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(qr.Size, qr.Size), colors, SKShaderTileMode.Clamp))
        DrawModules(canvas, qr.Size, qr.Size, (row, col) => qr[row, col], Finders(qr), shader, moduleScale: 0.95f, cornerRadius: 0.5f, roundFinders: true);

    // At 1 pixel per module, GetIconRectangle answers in modules.
    var icon = SymbolImageWriter.GetIconRectangle(qr, new SymbolImageOptions { ModulePixelSize = 1, IconSizeModules = 7, IconBorderModules = 2, MaxCoreOccupancyPercent = 40 });
    var iconArea = SKRect.Create(icon.X, icon.Y, icon.Width, icon.Height);
    using (var white = new SKPaint { Color = SKColors.White })
        canvas.DrawRect(SKRect.Inflate(iconArea, 2, 2), white);
    DrawLogo(canvas, "instarich-logo.png", iconArea);
    canvas.Restore();

    using var text = new SKPaint { Color = SKColors.OrangeRed, IsAntialias = true };
    using var typeface = SKTypeface.FromFamilyName("sans-serif");
    using var title = new SKFont(typeface, 48);
    using var account = new SKFont(typeface, 36);
    canvas.DrawText("POST SHARED ON NOV 24", 600, 1030, SKTextAlign.Center, title, text);
    canvas.DrawText("@SKIASHARP.QRCODE", 600, 1090, SKTextAlign.Center, account, text);

    using var image = surface.Snapshot();
    Save("card.png", image, url);
}

// A gradient over rounded modules
{
    var qr = QRCodeGenerator.Create(url, QREccLevel.H);
    var symbol = SymbolImageWriter.GetSymbolRectangle(qr, square);
    SavePainted("gradient.png", square.Width, square.Height, symbol, qr.Size, qr.Size, (row, col) => qr[row, col], Finders(qr), [SKColors.Blue, SKColors.Purple, SKColors.Pink], diagonal: true, moduleScale: 0.9f, url);
}

// Colors and a logo. FeatherQR writes the pixels and leaves room for the logo.
{
    var qr = QRCodeGenerator.Create(url, QREccLevel.H);
    var options = square with { DarkColor = new SymbolColor(0x00, 0x64, 0x00), LightColor = new SymbolColor(0xFF, 0xFF, 0xE0), IconSizeModules = 7, IconBorderModules = 2 };
    using var bitmap = new SKBitmap(new SKImageInfo(options.Width, options.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
    SymbolImageWriter.TryWritePixels(qr, bitmap.GetPixelSpan(), bitmap.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, out _, out _, options);
    using (var canvas = new SKCanvas(bitmap))
    {
        var (x, y, width, height) = SymbolImageWriter.GetIconRectangle(qr, options);
        DrawLogo(canvas, "test.png", SKRect.Create(x, y, width, height));
    }
    using var image = SKImage.FromBitmap(bitmap);
    Save("logo.png", image, url);
}

// A plain Micro QR code needs no SkiaSharp.
{
    var qr = MicroQRCodeGenerator.Create("01234567", MicroQREccLevel.L);
    var png = SymbolImageWriter.GetPngBytes(qr, square);
    File.WriteAllBytes(Path.Combine(outputDirectory, "microqr.png"), png);
    Check("microqr.png", "01234567");
}

// A Micro QR code with a gradient
{
    var qr = MicroQRCodeGenerator.Create("SKU-42", MicroQREccLevel.M);
    var symbol = SymbolImageWriter.GetSymbolRectangle(qr, square);
    SavePainted("microqr-gradient.png", square.Width, square.Height, symbol, qr.Size, qr.Size, (row, col) => qr[row, col], [qr.GetFinderPatternRectangle()], [SKColor.Parse("00B894"), SKColor.Parse("0984E3")], diagonal: true, moduleScale: 0.92f, "SKU-42");
}

// An rMQR code 9 modules high with a gradient
{
    const string content = "https://example.com/r/12345";
    var qr = RmQRCodeGenerator.Create(content, RmQREccLevel.H, new RmQRCodeGeneratorOptions { Height = RmQRHeight.H9 });
    var options = new SymbolImageOptions { Width = 798 }; // the height follows the symbol
    var (width, height) = SymbolImageWriter.GetImageSize(qr, options);
    var symbol = SymbolImageWriter.GetSymbolRectangle(qr, options);
    SavePainted("rmqr-gradient.png", width, height, symbol, qr.Width, qr.Height, (row, col) => qr[row, col], [qr.GetFinderPatternRectangle()], [SKColor.Parse("00B894"), SKColor.Parse("0984E3")], diagonal: false, moduleScale: 0.9f, content);
}

Console.WriteLine($"Images written to {outputDirectory}");
return failures == 0 ? 0 : 1;

static ModuleRect[] Finders(QRCodeData qr) => [qr.GetFinderPatternRectangle(0), qr.GetFinderPatternRectangle(1), qr.GetFinderPatternRectangle(2)];

// An image of rounded modules and square finder patterns under a gradient, where FeatherQR would place the symbol.
void SavePainted(string name, int width, int height, ImageRect symbol, int columns, int rows, Func<int, int, bool> isDark, ModuleRect[] finders, SKColor[] colors, bool diagonal, float moduleScale, string content)
{
    using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Opaque));
    var canvas = surface.Canvas;
    canvas.Clear(SKColors.White);

    // The symbol's rectangle leaves out the quiet zone, and the module coordinates count it. One unit is one module from here.
    var quietZone = finders[0].X;
    var scale = symbol.Width / (float)(columns - quietZone * 2);
    canvas.Translate(symbol.X - quietZone * scale, symbol.Y - quietZone * scale);
    canvas.Scale(scale);

    using var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(columns, diagonal ? rows : 0), colors, SKShaderTileMode.Clamp);
    DrawModules(canvas, columns, rows, isDark, finders, shader, moduleScale, cornerRadius: 0.3f, roundFinders: false);

    using var image = surface.Snapshot();
    Save(name, image, content);
}

// Draws on a canvas where one unit is one module. The corner radius is a share of the module's side, so 0.5 makes circles.
static void DrawModules(SKCanvas canvas, int columns, int rows, Func<int, int, bool> isDark, ModuleRect[] finders, SKShader shader, float moduleScale, float cornerRadius, bool roundFinders)
{
    using var paint = new SKPaint { Shader = shader, IsAntialias = true };
    var radius = moduleScale * cornerRadius;
    for (var row = 0; row < rows; row++)
    {
        for (var col = 0; col < columns; col++)
        {
            if (isDark(row, col) && !IsInside(finders, row, col))
                canvas.DrawRoundRect(SKRect.Create(col + (1 - moduleScale) / 2, row + (1 - moduleScale) / 2, moduleScale, moduleScale), radius, radius, paint);
        }
    }

    // A finder pattern is a ring one module wide, and a 3 x 3 center.
    using var ring = new SKPaint { Shader = shader, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
    foreach (var f in finders)
    {
        var ringRadius = roundFinders ? 1.6f : 0;
        canvas.DrawRoundRect(SKRect.Create(f.X + 0.5f, f.Y + 0.5f, 6, 6), ringRadius, ringRadius, ring);
        if (roundFinders)
            canvas.DrawCircle(f.X + 3.5f, f.Y + 3.5f, 1.5f, paint);
        else
            canvas.DrawRect(f.X + 2, f.Y + 2, 3, 3, paint);
    }
}

static bool IsInside(ModuleRect[] rectangles, int row, int col)
{
    foreach (var r in rectangles)
    {
        if (col >= r.X && col < r.X + r.Width && row >= r.Y && row < r.Y + r.Height)
            return true;
    }
    return false;
}

void DrawLogo(SKCanvas canvas, string name, SKRect area)
{
    var path = Path.Combine(logoDirectory, name);
    using var logo = SKImage.FromEncodedData(path) ?? throw new InvalidOperationException($"Cannot open the logo: {path}");
    canvas.DrawImage(logo, area, SKSamplingOptions.Default);
}

void Save(string name, SKImage image, string content)
{
    using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
    using (var file = File.Create(Path.Combine(outputDirectory, name)))
        data.SaveTo(file);
    Check(name, content);
}

// Reads the file back with the FeatherQR decoder.
void Check(string name, string content)
{
    var path = Path.Combine(outputDirectory, name);
    var bounds = SKBitmap.DecodeBounds(path);
    using var bitmap = SKBitmap.Decode(path, new SKImageInfo(bounds.Width, bounds.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
    using var luminance = MemoryPool<byte>.Shared.Rent(bitmap.Width * bitmap.Height);
    LuminanceConverter.Convert(bitmap.GetPixelSpan(), bitmap.Width, bitmap.Height, bitmap.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, luminance.Memory.Span);
    var symbols = SymbolDecoder.DecodeImageSymbols(luminance.Memory.Span, bitmap.Width, bitmap.Height);
    var reads = symbols.Length == 1 && symbols[0].Text == content;
    Console.WriteLine($"{name,-22} {(reads ? "decodes" : "DOES NOT DECODE")}");
    if (!reads)
        failures++;
}
