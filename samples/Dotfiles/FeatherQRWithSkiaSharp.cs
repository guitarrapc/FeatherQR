#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0
#:project ../../src/FeatherQR/FeatherQR.csproj
#:package SkiaSharp
// SkiaSharp and its native assets need the same version. This repository sets both in Directory.Packages.props.
#:package SkiaSharp.NativeAssets.Linux.NoDependencies
using System.Buffers;
using FeatherQR;
using SkiaSharp;

// SkiaSharp with the FeatherQR package, without FeatherQR.SkiaSharp: a plain QR code, one with a logo, one with a gradient, and image files read back to text.
// Run from any directory, for example from the repository root: dotnet run samples/Dotfiles/FeatherQRWithSkiaSharp.cs
// Each function below stands on its own, so you can copy the ones you need.

const string url = "https://github.com/guitarrapc/FeatherQR";
// dotnet run sets this to the directory of this file.
var sampleDirectory = (string)AppContext.GetData("EntryPointFileDirectoryPath")!;
var logoPath = Path.Combine(sampleDirectory, "..", "ConsoleApp", "samples", "instarich-logo.png");
var outputDirectory = Path.Combine(sampleDirectory, "output", "skiasharp");
Directory.CreateDirectory(outputDirectory);
var failures = 0;

// The core writes PNG itself. JPEG and WebP come from SkiaSharp.
File.WriteAllBytes(Path.Combine(outputDirectory, "core.png"), SymbolImageWriter.GetPngBytes(QRCodeGenerator.Create(url, QREccLevel.M)));

using (var plain = CreatePlain(url))
{
    Save(plain, "plain.png", SKEncodedImageFormat.Png);
    Save(plain, "plain.jpg", SKEncodedImageFormat.Jpeg);
    Save(plain, "plain.webp", SKEncodedImageFormat.Webp);
}
using (var logo = CreateWithLogo(url, logoPath))
    Save(logo, "logo.png", SKEncodedImageFormat.Png);
using (var gradient = CreateWithGradient(url))
    Save(gradient, "gradient.png", SKEncodedImageFormat.Png);

// Read every file back with the FeatherQR decoder.
foreach (var name in new[] { "core.png", "plain.png", "plain.jpg", "plain.webp", "logo.png", "gradient.png" })
{
    var decoded = TryReadFile(Path.Combine(outputDirectory, name), out var text) && text == url;
    Console.WriteLine($"{name,-14} {(decoded ? "decodes" : "DOES NOT DECODE")}");
    if (!decoded)
        failures++;
}

Console.WriteLine($"Images written to {outputDirectory}");
return failures == 0 ? 0 : 1;

void Save(SKBitmap bitmap, string name, SKEncodedImageFormat format)
{
    using var data = bitmap.Encode(format, quality: 90);
    using var file = File.Create(Path.Combine(outputDirectory, name));
    data.SaveTo(file);
}

// A plain QR code: FeatherQR writes the pixels straight into the SKBitmap.
static SKBitmap CreatePlain(string content)
{
    var qr = QRCodeGenerator.Create(content, QREccLevel.M);
    return ToBitmap(qr, new SymbolImageOptions { ModulePixelSize = 10 });
}

// A logo: FeatherQR leaves a light area in the middle and says where it is, and SkiaSharp draws the logo there.
static SKBitmap CreateWithLogo(string content, string logoPath)
{
    // The logo covers data, so use level H. A short text makes a symbol too small for the logo, so ask for version 5 or later.
    var qr = QRCodeGenerator.Create(content, QREccLevel.H, new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(5) });
    var options = new SymbolImageOptions { ModulePixelSize = 10, IconSizeModules = 7 };
    var bitmap = ToBitmap(qr, options);

    using var canvas = new SKCanvas(bitmap);
    using var logo = SKImage.FromEncodedData(logoPath) ?? throw new InvalidOperationException($"Cannot open the logo: {logoPath}");
    var (x, y, width, height) = SymbolImageWriter.GetIconRectangle(qr, options);
    canvas.DrawImage(logo, SKRect.Create(x, y, width, height), new SKSamplingOptions(SKCubicResampler.Mitchell));
    return bitmap;
}

// A gradient over round modules: FeatherQR says which modules are dark, and SkiaSharp draws them.
static SKBitmap CreateWithGradient(string content)
{
    const int scale = 10; // pixels per module
    var qr = QRCodeGenerator.Create(content, QREccLevel.H);
    var size = qr.Size * scale; // Size includes the quiet zone
    var bitmap = new SKBitmap(size, size, isOpaque: true);

    using var canvas = new SKCanvas(bitmap);
    canvas.Clear(SKColors.White);

    // Keep both colors dark, so that the modules stand out from the background.
    using var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(size, size), [new SKColor(0x6D, 0x28, 0xD9), new SKColor(0xBE, 0x12, 0x3C)], SKShaderTileMode.Clamp);
    using var dark = new SKPaint { Shader = shader, IsAntialias = true };
    using var light = new SKPaint { Color = SKColors.White, IsAntialias = true };

    // Readers find the symbol by its three finder patterns, so draw those solid.
    ModuleRect[] finders = [qr.GetFinderPatternRectangle(0), qr.GetFinderPatternRectangle(1), qr.GetFinderPatternRectangle(2)];
    foreach (var finder in finders)
    {
        var outer = SKRect.Create(finder.X * scale, finder.Y * scale, finder.Width * scale, finder.Height * scale);
        canvas.DrawRoundRect(outer, 2 * scale, 2 * scale, dark);
        canvas.DrawRoundRect(SKRect.Inflate(outer, -1 * scale, -1 * scale), 1.3f * scale, 1.3f * scale, light);
        canvas.DrawRoundRect(SKRect.Inflate(outer, -2 * scale, -2 * scale), 0.8f * scale, 0.8f * scale, dark);
    }

    for (var row = 0; row < qr.Size; row++)
    {
        for (var col = 0; col < qr.Size; col++)
        {
            if (qr[row, col] && !IsInside(finders, row, col))
                canvas.DrawCircle((col + 0.5f) * scale, (row + 0.5f) * scale, 0.45f * scale, dark);
        }
    }
    return bitmap;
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

// Opaque, so SkiaSharp writes a PNG without an alpha channel. For a transparent background, use SKAlphaType.Premul.
static SKBitmap ToBitmap(QRCodeData qr, SymbolImageOptions options)
{
    var (width, height) = SymbolImageWriter.GetImageSize(qr, options);
    var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Opaque));
    SymbolImageWriter.TryWritePixels(qr, bitmap.GetPixelSpan(), bitmap.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, out _, out _, options);
    return bitmap;
}

// An image file: SkiaSharp opens it, and FeatherQR reads the QR code.
static bool TryReadFile(string path, out string text)
{
    text = "";
    // The pixel format of a decoded file depends on the file and the platform, so ask for one that PixelLayout names.
    var bounds = SKBitmap.DecodeBounds(path);
    using var bitmap = SKBitmap.Decode(path, new SKImageInfo(bounds.Width, bounds.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
    if (bitmap is null)
        return false; // not an image SkiaSharp can open

    // A rented array can be longer than the length asked for, so slice it.
    var pixelCount = bitmap.Width * bitmap.Height;
    var rented = ArrayPool<byte>.Shared.Rent(pixelCount);
    try
    {
        var luminance = rented.AsSpan(0, pixelCount);
        LuminanceConverter.Convert(bitmap.GetPixelSpan(), bitmap.Width, bitmap.Height, bitmap.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, luminance);

        // To read every QR code, Micro QR code and rMQR code in the image, use SymbolDecoder.DecodeImageSymbols.
        return QRCodeDecoder.TryDecodeImage(luminance, bitmap.Width, bitmap.Height, out text, out _);
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(rented);
    }
}
