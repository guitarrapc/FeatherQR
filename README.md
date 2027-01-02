[![Build](https://github.com/guitarrapc/FeatherQR/actions/workflows/build.yaml/badge.svg)](https://github.com/guitarrapc/FeatherQR/actions/workflows/build.yaml)
[![release](https://github.com/guitarrapc/FeatherQR/actions/workflows/release.yaml/badge.svg)](https://github.com/guitarrapc/FeatherQR/actions/workflows/release.yaml)

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/guitarrapc/FeatherQR/blob/main/LICENSE)
[![NuGet FeatherQR](https://img.shields.io/nuget/v/FeatherQR.svg?label=FeatherQR%20nuget)](https://www.nuget.org/packages/FeatherQR)
[![NuGet FeatherQR.Gs1](https://img.shields.io/nuget/v/FeatherQR.Gs1.svg?label=FeatherQR.Gs1%20nuget)](https://www.nuget.org/packages/FeatherQR.Gs1)
[![NuGet FeatherQR.SkiaSharp](https://img.shields.io/nuget/v/FeatherQR.SkiaSharp.svg?label=FeatherQR%2ESkiaSharp%20nuget)](https://www.nuget.org/packages/FeatherQR.SkiaSharp)
[![NuGet SkiaSharp.QrCode](https://img.shields.io/nuget/v/SkiaSharp.QrCode.svg?label=SkiaSharp%2EQrCode%20nuget)](https://www.nuget.org/packages/SkiaSharp.QrCode)

# FeatherQR

[Playground](https://guitarrapc.github.io/FeatherQR/) | [Migration](https://github.com/guitarrapc/FeatherQR/blob/main/docs/migration.md) | [Data Capacity](https://github.com/guitarrapc/FeatherQR/blob/main/docs/data-capacity.md) | [Design Docs](https://github.com/guitarrapc/FeatherQR/tree/main/.github/docs)

FeatherQR generates and decodes QR Code, Micro QR, and rMQR symbols in .NET. The span overloads generate and decode without allocation, and all packages support trimming and NativeAOT. The core package has no dependencies on .NET 10 and later, and only BCL compatibility packages on .NET Standard. It does not use System.Drawing.

| ![Instagram-style](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/card.png) | ![Gradient QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/gradient.png) | ![Icon QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/logo.png) |
| --- | --- | --- |

| ![MicroQR static](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/microqr.png) | ![MicroQR styled](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/microqr-gradient.png) |
| --- | --- |

| ![rMQR R9x139 with a fixed 9-module height](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/rmqr-gradient.png) |
| --- |

These images use `FeatherQR` and SkiaSharp, without `FeatherQR.SkiaSharp`. See [the code](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/FeatherQRWithSkiaSharpGallery.cs). The [benchmarks](#benchmarks) compare FeatherQR with other libraries:

![Time and memory to encode one Standard QR code by library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_overview_encode.svg)

![Time and memory to decode one Standard QR code by library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_overview_decode.svg)

## Features

| Symbology | Standard | Generate | Decode |
|---|---|---|---|
| Standard QR (versions 1–40) | ISO/IEC 18004 | ✅ | ✅ |
| Micro QR (M1–M4) | ISO/IEC 18004 | ✅ | ✅ |
| rMQR (R7x43–R17x139) | ISO/IEC 23941 | ✅ | ✅ |

- Get the dark modules as rectangles for your own renderer, or write SVG, small 1-bit PNG, raw pixels, and terminal text without additional dependencies.
- Render styled PNG, JPEG, WebP, and SVG images with gradients, shapes, and icons, with your own SkiaSharp or the ready-made builders of `FeatherQR.SkiaSharp`.
- Decode module matrices, pixels, image files, and streams, including every symbol in one image.
- Encode GS1 QR Codes, GS1 Digital Link URIs, binary data with any ECI, and Japanese text in Kanji mode.
- Run on Windows, Linux, macOS, iOS, Android, and WebAssembly.

## Installation

| Package | What |
|---|---|
| [FeatherQR](https://www.nuget.org/packages/FeatherQR) | Generates and decodes all three symbologies. Writes SVG, PNG, raw pixels, and terminal text. |
| [FeatherQR.SkiaSharp](https://www.nuget.org/packages/FeatherQR.SkiaSharp) | Optional. Ready-made SkiaSharp builders for gradients, custom shapes, icons, JPEG, and WebP, and decoding of image files. |
| [FeatherQR.Gs1](https://www.nuget.org/packages/FeatherQR.Gs1) | Generates and reads GS1 QR Codes and GS1 Digital Link URIs. |
| [SkiaSharp.QrCode](https://www.nuget.org/packages/SkiaSharp.QrCode) | Empty package that depends on `FeatherQR.SkiaSharp`, for upgrading existing projects. |

Start with `FeatherQR`. It writes a plain PNG much faster than `FeatherQR.SkiaSharp` and uses less memory ([benchmarks](#benchmarks)). If your app already uses SkiaSharp 3.x or 4.x, [keep your existing version](#featherqr-with-your-own-skiasharp). The optional [`FeatherQR.SkiaSharp`](#when-to-add-featherqrskiasharp) package requires SkiaSharp 4.148.0 or later.

```bash
dotnet add package FeatherQR

# Optional: SkiaSharp builders and image file decoding
dotnet add package FeatherQR.SkiaSharp

# GS1 data
dotnet add package FeatherQR.Gs1
```

`FeatherQR.SkiaSharp` needs SkiaSharp native assets on Linux, with NativeAOT, and in WebAssembly. See [SkiaSharp native assets](#skiasharp-native-assets).

> [!IMPORTANT]
> 2.0.0 renames `SkiaSharp.QrCode` to `FeatherQR` and `SkiaSharp.QrCode.Image` to `FeatherQR.SkiaSharp`, with new namespaces. See the [Migration Guide](https://github.com/guitarrapc/FeatherQR/blob/main/docs/migration.md).

## Quick Start

The [Playground](https://guitarrapc.github.io/FeatherQR/) runs FeatherQR in your browser. It styles, downloads, shares, and decodes symbols.

With `FeatherQR`:

```csharp
using FeatherQR;

var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);
File.WriteAllBytes("qrcode.png", SymbolImageWriter.GetPngBytes(qr));
File.WriteAllText("qrcode.svg", SymbolImageWriter.GetSvgString(qr));

if (QRCodeDecoder.TryDecode(qr, out var text))
    Console.WriteLine(text);
```

To read an image file, open it with the image library you already use, and pass the pixels to `FeatherQR`. With SkiaSharp:

```csharp
using System.Buffers;
using FeatherQR;
using SkiaSharp;

using var gray = ReadGray("qrcode.png", out var width, out var height);
if (QRCodeDecoder.TryDecodeImage(gray.Memory.Span, width, height, out string text, out _))
    Console.WriteLine(text);

// The caller disposes the buffer, which returns it to the pool. It can be longer than width * height.
// If this method throws after renting, the buffer is not returned. For a guaranteed return, rent in the caller inside try/finally and pass the span in.
static IMemoryOwner<byte> ReadGray(string path, out int width, out int height)
{
    var bounds = SKBitmap.DecodeBounds(path);
    (width, height) = (bounds.Width, bounds.Height);
    using var bitmap = SKBitmap.Decode(path, new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
    var gray = MemoryPool<byte>.Shared.Rent(width * height);
    LuminanceConverter.Convert(bitmap.GetPixelSpan(), width, height, bitmap.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, gray.Memory.Span);
    return gray;
}
```

See [FeatherQR with Your Own SkiaSharp](#featherqr-with-your-own-skiasharp) for logos, gradients, and JPEG output.

The examples use .NET 10, C# 14, implicit usings, and `using FeatherQR;`. Add `using SkiaSharp;` for `SK` types, and `using FeatherQR.SkiaSharp;` for the optional package. Image decoding examples reuse `ReadGray` above. Replace file names such as `logo.png` with your own.

## API Overview

`FeatherQR` generates and decodes symbols and writes plain images.

| What | Standard QR | Micro QR | rMQR |
| --- | --- | --- | --- |
| Generate a symbol | `QRCodeGenerator` | `MicroQRCodeGenerator` | `RmQRCodeGenerator` |
| Generated symbol | `QRCodeData` | `MicroQRCodeData` | `RmQRCodeData` |
| [Get dark modules as rectangles](#module-rectangles-for-your-renderer) | `GetModuleRectangles` | `GetModuleRectangles` | `GetModuleRectangles` |
| Write SVG, PNG, raw pixels, or terminal text | `SymbolImageWriter` | `SymbolImageWriter` | `SymbolImageWriter` |
| Decode a symbol, matrix, or grayscale pixels | `QRCodeDecoder` | `MicroQRCodeDecoder` | `RmQRCodeDecoder` |
| Decode all symbol types from grayscale pixels | `SymbolDecoder` | `SymbolDecoder` | `SymbolDecoder` |
| Convert pixels to grayscale for decoding | `LuminanceConverter` | `LuminanceConverter` | `LuminanceConverter` |

`FeatherQR.SkiaSharp` is optional. It has ready-made calls for gradients, custom shapes, icons drawn into raster images, JPEG and WebP output, drawing to an `SKCanvas`, and decoding from `SKBitmap` objects and image files.

| What | Standard QR | Micro QR | rMQR |
| --- | --- | --- | --- |
| Create styled PNG, JPEG, WebP, or SVG | `QRCodeImageBuilder` | `MicroQRCodeImageBuilder` | `RmQRCodeImageBuilder` |
| Render a symbol to `SKCanvas` | `SymbolRenderer` | `SymbolRenderer` | `SymbolRenderer` |
| Decode an `SKBitmap` or an image file | `QRCodeDecoder` | `MicroQRCodeDecoder` | `RmQRCodeDecoder` |
| Decode all symbol types from an `SKBitmap` or an image file | `SymbolDecoder` | `SymbolDecoder` | `SymbolDecoder` |

Its decoding calls are `QRCodeDecoder.TryDecode(bitmap, out var text)` and `QRCodeDecoder.DecodeSymbols(bitmap)`. In C# 13 or earlier, call them on `QRCodeDecoderExtensions`, `MicroQRCodeDecoderExtensions`, `RmQRCodeDecoderExtensions`, and `SymbolDecoderExtensions`.

[The Same Task in Each Package](#the-same-task-in-each-package) shows the image APIs of both packages side by side.

## Generate

### Error Correction

The error correction level sets how much of a damaged or covered symbol a reader can recover.

| Level | Recovers | Use for |
|---|---|---|
| `L` | About 7% | Clean environments, maximum capacity |
| `M` | About 15% | General purpose |
| `Q` | About 25% | Outdoor use, some damage expected |
| `H` | About 30% | Icons, custom module shapes, harsh environments |

```csharp
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);

// M as the minimum: the highest level that fits without a larger symbol
var boosted = QRCodeGenerator.Create("https://example.com", QREccLevel.M, new QRCodeGeneratorOptions { BoostEccLevel = true });
Console.WriteLine(boosted.EccLevel); // Q, at the same version

var png = SymbolImageWriter.GetPngBytes(boosted);
```

Default square modules scan best. Circles, rounded squares, and smaller modules cause more scan errors, and icons cover symbol data. Use `H`, or boosting, with any of them.

### Generator Options

```csharp
var options = new QRCodeGeneratorOptions { EciMode = EciMode.Utf8, QuietZoneSize = 0 };
var qr = QRCodeGenerator.Create("content", QREccLevel.M, options);
var pinned = QRCodeGenerator.Create("content", QREccLevel.M, options with { Version = 20 });

var rmqr = RmQRCodeGenerator.Create("content", RmQREccLevel.M, new RmQRCodeGeneratorOptions
{
    Height = RmQRHeight.H9,
    Segmentation = RmQRSegmentation.Single, // Prefer speed over symbol size
});
```

The defaults of each option. The default quiet zones, in modules, follow the standards.

| Option | `QRCodeGeneratorOptions` | `MicroQRCodeGeneratorOptions` | `RmQRCodeGeneratorOptions` |
|---|---|---|---|
| `EciMode` | `Default` (auto-detect) | — | `Default` (auto-detect) |
| `Utf8Bom` | `false` | — | — |
| `Version` | `Any` (1-40) | `Any` (M1-M4) | `null` (fit automatically) |
| `QuietZoneSize` | `4` | `2` | `2` |
| `BoostEccLevel` | `false` | — | — |
| `MaskPattern` | `null` (automatic, 0-7) | `null` (automatic, 0-3) | — |
| `FitStrategy` | — | — | `MinimizeArea` |
| `Height` | — | — | `null` (any height) |
| `Segmentation` | `Optimal` | `Optimal` | `Optimal` |
| `Fnc1` | `None` | — | `None` |
| `AllowKanji` | `false` | `false` | `false` |

### Version and Mask

Version 1 is 21 × 21 modules, and each version adds 4 modules per side, up to 177 × 177 at version 40. The generator selects the smallest version that fits. [Data Capacity](https://github.com/guitarrapc/FeatherQR/blob/main/docs/data-capacity.md) lists what each version holds.

```csharp
var exact = new QRCodeGeneratorOptions { Version = 15 };                           // exactly version 15
var range = new QRCodeGeneratorOptions { Version = new(10, 20) };                  // 10 to 20, inclusive
var minimum = new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(10) }; // 10 or larger
var micro = new MicroQRCodeGeneratorOptions { Version = MicroQRVersion.M4 };       // Micro QR takes a version or a range too
var rmqr = new RmQRCodeGeneratorOptions { Version = RmQRVersion.R11x43 };          // rMQR takes a version, or Height and FitStrategy

// false when no version in the range fits. Create throws in that case.
if (QRCodeGenerator.TryGetRequiredBufferSize("content", QREccLevel.M, out var size, range))
    Console.WriteLine(size.Version); // 10
```

The generator applies the mask pattern that scores best. Set `MaskPattern` to fix it, or to test a scanner with each pattern. rMQR has one fixed mask.

```csharp
using var gray = ReadGray("qr.png", out var width, out var height);
if (QRCodeDecoder.TryDecodeImage(gray.Memory.Span, width, height, out string text, out var info))
{
    // The same content with the version, level, and mask that the decoder read
    var again = QRCodeGenerator.Create(text, info.EccLevel, new QRCodeGeneratorOptions { Version = info.Version, MaskPattern = info.MaskPattern });
    Console.WriteLine($"version {again.Version}, ECC {again.EccLevel}, mask {again.MaskPattern}");
}
```

### Mixed-Mode Segmentation

The default `Optimal` splits the content into Numeric, Alphanumeric, and Byte segments to use the fewest bits. `Single` encodes all content in one mode. Micro QR and rMQR have the same option as `MicroQRSegmentation` and `RmQRSegmentation`.

```csharp
const string content = "https://example.com/item?id=123456789012345678901234567890";

var optimal = QRCodeGenerator.Create(content, QREccLevel.M);
Console.WriteLine(optimal.Version); // 3: Byte + Numeric

var single = QRCodeGenerator.Create(content, QREccLevel.M, new QRCodeGeneratorOptions { Segmentation = QRSegmentation.Single });
Console.WriteLine(single.Version);  // 4: one Byte segment
```

### Encoding Modes

The generator selects the mode of each segment.

| Mode | Characters | Bits per character |
|---|---|---|
| Numeric | 0–9 | About 3.3 |
| Alphanumeric | 0–9, A–Z, space, `$ % * + - . / :` | About 5.5 |
| Byte | ISO-8859-1 or UTF-8 | 8 per byte |
| Kanji | JIS X 0208, with `AllowKanji` | 13 |

For another encoding, encode the text yourself and name the encoding with its ECI assignment.

```csharp
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var latin2 = Encoding.GetEncoding("iso-8859-2");
var qr = QRCodeGenerator.Create(latin2.GetBytes("Łódź"), QREccLevel.M, eciAssignment: 4); // 4 is ISO-8859-2, 20 is Shift JIS

// The decoders read ISO-8859-1, UTF-8, and Shift JIS as text. Read other encodings as bytes.
if (!QRCodeDecoder.TryDecode(qr, out var text, out var info)
    && info is { Status: DecodeStatus.UnsupportedContent, EciAssignment: 4 }
    && QRCodeDecoder.TryDecodeBytes(qr, out var bytes, out _))
{
    text = latin2.GetString(bytes);
}
```

### Kanji Mode for Japanese Text

By default, the generators write Japanese text as UTF-8 in Byte mode. With `AllowKanji`, text in JIS X 0208 uses Kanji mode, which holds about 1.85 times as many characters.

```csharp
var kanji = new QRCodeGeneratorOptions { AllowKanji = true };

QRCodeGenerator.Create("日本語のテキスト", QREccLevel.M);        // UTF-8, version 2
QRCodeGenerator.Create("日本語のテキスト", QREccLevel.M, kanji); // Kanji, version 1
QRCodeGenerator.Create("東京タワー333m", QREccLevel.M, kanji);   // Kanji and ASCII segments, version 1
MicroQRCodeGenerator.Create("こんにちは", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { AllowKanji = true }); // M3, where UTF-8 needs M4
```

Kanji mode is off by default because some readers cannot read it. In tests, the QR scanner of an Android 17 phone and Google Lens could not read it. The iPhone camera and the dedicated readers tested could.

Even with `AllowKanji`, the text stays UTF-8 in these cases:

- A character is outside JIS X 0208, such as an emoji, ①, or halfwidth katakana.
- A character is one of the seven that Windows (CP932) reads differently, such as the wave dash 〜.
- You set `EciMode` to a charset, or set `Utf8Bom`.
- `Single` segmentation is set and the text mixes Japanese with ASCII.

### Binary Data

```csharp
byte[] payload = [0x00, 0x01, 0x7F, 0x80, 0xFF];
var qr = QRCodeGenerator.Create(payload, QREccLevel.M);                           // no ECI header, usual for binary data
var declared = QRCodeGenerator.Create(payload, QREccLevel.M, eciAssignment: 899); // 0 to 999999. 899 declares binary data
var rmqr = RmQRCodeGenerator.Create(payload, RmQREccLevel.M, eciAssignment: 899);
var micro = MicroQRCodeGenerator.Create(payload, MicroQREccLevel.L);              // Micro QR has no ECI

if (QRCodeDecoder.TryDecodeBytes(declared, out var bytes, out var info))
    Console.WriteLine($"{bytes.Length} bytes, ECI {info.EciAssignment?.ToString() ?? "none"}"); // 5 bytes, ECI 899

// From an image
using var gray = ReadGray("qr.png", out var width, out var height);
if (QRCodeDecoder.TryDecodeImageBytes(gray.Memory.Span, width, height, out byte[] imageBytes, out _))
    File.WriteAllBytes("payload.bin", imageBytes);
```

- Byte segments decode unchanged, digits and letters as ASCII, and Kanji as Shift JIS byte pairs.
- The text-only options `EciMode`, `Utf8Bom`, `AllowKanji`, and `Fnc1` throw with byte input.

> [!NOTE]
> Phone cameras may not show binary data. In tests, an iPhone camera found a binary symbol but showed no content, and a QR reader app could not read it. Both happened with and without ECI 899. Use binary data with readers your app controls. For other readers, encode the data as text. Base45 in Alphanumeric mode adds about 3% to the raw bytes, and Base64 in Byte mode adds 33%.

### Structured Append: One Message Across Several Symbols

`CreateStructuredAppend` splits one message across up to 16 Standard QR symbols. It uses the fewest symbols in the version range, all at one version.

```csharp
var longText = string.Concat(Enumerable.Repeat("One message across several symbols. ", 25));
var symbols = QRCodeGenerator.CreateStructuredAppend(longText, QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.AtMost(10) });
for (var i = 0; i < symbols.Length; i++)
    File.WriteAllBytes($"part{i}.png", SymbolImageWriter.GetPngBytes(symbols[i]));

// Join the parts. Count and Parity identify the message, and Index gives the order.
var parts = new List<(QRStructuredAppend Header, string Text)>();
foreach (var symbol in symbols)
{
    if (QRCodeDecoder.TryDecode(symbol, out var part, out var info) && !info.StructuredAppend.IsEmpty)
        parts.Add((info.StructuredAppend, part));
}
foreach (var message in parts.GroupBy(p => (p.Header.Count, p.Header.Parity)))
{
    var ordered = message.OrderBy(p => p.Header.Index).ToArray();
    if (ordered.Select(p => p.Header.Index).SequenceEqual(Enumerable.Range(0, message.Key.Count))) // every part, once
        Console.WriteLine(string.Concat(ordered.Select(p => p.Text)));
}
```

Text that fits in one symbol gives one plain symbol, and its `StructuredAppend.IsEmpty` is `true`. For bytes, decode with `TryDecodeBytes` and join the bytes in the same order.

### GS1 Data

| Carrier | Used for | Method |
|---|---|---|
| QR Code with a GS1 Digital Link URI | Retail point of sale | `CreateGs1DigitalLink` |
| GS1 QR Code (FNC1 in first position) | Healthcare, logistics, assets, and other uses away from the point of sale | `CreateGs1` |

```csharp
using FeatherQR.Gs1;

// GS1 QR Code. The generator places the separators and sets FNC1.
var gs1 = QRCodeGenerator.CreateGs1("(01)09520123456788(17)251231(10)ABC123", QREccLevel.M);

// https://id.gs1.org/01/09520123456788/10/ABC123?17=251231
var link = QRCodeGenerator.CreateGs1DigitalLink("(01)09520123456788(17)251231(10)ABC123", QREccLevel.M);

// Your own domain: https://brand.example/01/09520123456788
var branded = QRCodeGenerator.CreateGs1DigitalLink("(01)09520123456788", QREccLevel.M, stem: "https://brand.example");

// rMQR
var rmqr = RmQRCodeGenerator.CreateGs1("(01)09520123456788", RmQREccLevel.M);

// (AI) text from a decoded symbol of either carrier. TryRead checks only the structure, not the check digit.
if (QRCodeDecoder.TryDecode(gs1, out var text, out var info) && Gs1ElementString.TryRead(text, info.Fnc1, out var read, out _))
    Console.WriteLine(read); // (01)09520123456788(17)251231(10)ABC123

try
{
    QRCodeGenerator.CreateGs1("(01)09520123456789", QREccLevel.M);
}
catch (Gs1FormatException ex)
{
    Console.WriteLine($"{ex.Error.Kind} at {ex.Error.Offset}"); // InvalidCheckDigit at 17
}
```

Input that starts with `(` is `(AI)` text. Other input is an element string, with U+001D after each variable-length value. `Gs1ElementString` checks and converts GS1 data without a symbol.

```csharp
using FeatherQR.Gs1;

// TryValidate checks lengths, characters, check digits, dates, and AI combinations
if (!Gs1ElementString.TryFromHri("(01)09520123456788(17)251231(10)ABC123", out var element, out var error)
    || !Gs1ElementString.TryValidate(element, out error))
{
    Console.WriteLine($"{error.Kind} at {error.Offset}");
    return;
}

Gs1ElementString.TryToHri(element, out var hri, out _);
Gs1ElementString.TryToDigitalLink(element, out var uri, out _);
Gs1ElementString.TryFromDigitalLink(uri, out var fromUri, out _);

foreach (var item in Gs1ElementString.EnumerateElements(element))
    Console.WriteLine($"{item.Ai} = {item.Value}"); // the first line is 01 = 09520123456788

// The conversions have span overloads that do not allocate
Span<char> buffer = stackalloc char[128];
if (Gs1ElementString.TryToHri(element, buffer, out var charsWritten, out _))
    Console.Out.WriteLine(buffer[..charsWritten]);
```

> [!NOTE]
> - `CreateGs1` refuses an `EciMode` other than the default, because GS1 QR Code does not support ECI.
> - The default Standard QR quiet zone of 4 modules meets the GS1 requirement.
> - GS1 General Specifications Release 26.0 does not list rMQR as a carrier, so a GS1 scanner may not accept it. GS1 excludes Micro QR, which has no FNC1 mode.
> - The AI table comes from the GS1 Barcode Syntax Dictionary release in `Gs1ElementString.DictionaryRelease`. Newer AIs fail with `UnknownAi` until a package update includes them.

### Zero-Allocation APIs

The generators and decoders of all three symbologies have span overloads.

```csharp
using System.Buffers;

// false when the content does not fit. Invalid arguments throw. Pass the same options to both calls.
if (!QRCodeGenerator.TryGetRequiredBufferSize("content", QREccLevel.M, out var size))
    return;

var modules = ArrayPool<byte>.Shared.Rent(size.BufferSize);
var chars = ArrayPool<char>.Shared.Rent(QRCodeDecoder.GetMaxDecodedLength(size.Version));
try
{
    // One byte per module, row by row, with the quiet zone. 0 is light, and any other value is dark.
    var written = QRCodeGenerator.Create("content", QREccLevel.M, modules);
    var matrix = modules.AsSpan(0, written);
    var firstFinderModuleIsDark = matrix[4 * size.Size + 4] != 0; // row 4, column 4

    if (QRCodeDecoder.TryDecode(matrix, size.Size, chars, out var charsWritten, out _))
        Console.Out.WriteLine(chars.AsSpan(0, charsWritten));
}
finally
{
    ArrayPool<byte>.Shared.Return(modules);
    ArrayPool<char>.Shared.Return(chars);
}
```

For rMQR, pass the resolved version back to skip version selection.

```csharp
if (RmQRCodeGenerator.TryGetRequiredBufferSize("content", RmQREccLevel.M, out var size))
{
    Span<byte> modules = stackalloc byte[size.BufferSize]; // at most 143 x 21 with the default quiet zone
    RmQRCodeGenerator.Create("content", RmQREccLevel.M, modules, new RmQRCodeGeneratorOptions { Version = size.Version });
}
```

## Draw and Write Images

`FeatherQR` alone writes PNG, SVG, and raw pixels to a file, a stream, or an HTTP response. For a logo in a raster image, a gradient, or JPEG, draw and encode with the image library you already use, as in [FeatherQR with Your Own SkiaSharp](#featherqr-with-your-own-skiasharp).

[samples/ConsoleAppCore](https://github.com/guitarrapc/FeatherQR/tree/main/samples/ConsoleAppCore) and [samples/ConsoleApp](https://github.com/guitarrapc/FeatherQR/tree/main/samples/ConsoleApp) make the images in this section.

### The Same Task in Each Package

In this table, `options` is a `SymbolImageOptions` and `builder` is a `QRCodeImageBuilder`.

| What | `FeatherQR` | `FeatherQR.SkiaSharp` |
| --- | --- | --- |
| Size, equal modules | `Width = 512, Height = 512` | `.WithSize(512, 512)` |
| Size, filled | `Width = 512, Height = 512, FillCanvas = true` | `.WithSize(512, 512).WithFillCanvas()` |
| Modules | `ModuleStyle = ModuleStyle.Circle, ModuleScalePercent = 92` | `.WithModuleShape(CircleModuleShape.Default, moduleScalePercent: 92)` |
| Finder patterns | `FinderPatternStyle = FinderPatternStyle.Circle` | `.WithFinderPatternShape(CircleFinderPatternShape.Default)` |
| Rounded finder patterns | `FinderPatternStyle = FinderPatternStyle.RoundedSquare, FinderPatternCornerRadiusPercent = 30` | `.WithFinderPatternShape(new RoundedRectangleFinderPatternShape(30))` |
| Colors | `DarkColor = new SymbolColor(30, 58, 138), LightColor = new SymbolColor(255, 255, 255, 0)` | `.WithColors(new SKColor(30, 58, 138), SKColors.Transparent)` |
| Icon | `IconSizeModules = 7, IconImage = File.ReadAllBytes("logo.png")` (SVG embeds it. In pixels, draw it at `GetIconRectangle`) | `.WithIcon(IconData.FromImage(logo, IconSize.Modules(7)))` |
| Gradient | Fill [`GetModuleRectangles`](#module-rectangles-for-your-renderer) with your renderer | `.WithGradient(new GradientOptions([SKColors.Blue, SKColors.Purple]))` |
| PNG | `SymbolImageWriter.GetPngBytes(qr, options)` | `builder.ToByteArray()` |
| SVG | `SymbolImageWriter.GetSvgString(qr, options)` | `builder.ToSvgString()` |
| JPEG, WebP | Encode the raw pixels with your image library | `.WithFormat(SKEncodedImageFormat.Jpeg, quality: 90)` |
| Stream | `stream.Write(SymbolImageWriter.GetPngBytes(qr, options))` | `builder.SaveTo(stream)` |
| Stream, async | `await stream.WriteAsync(SymbolImageWriter.GetPngBytes(qr, options))` | `await builder.SaveToAsync(stream)` |
| Buffer writer | `SymbolImageWriter.WritePng(qr, bufferWriter, options)` | `builder.SaveTo(bufferWriter)` |
| Raw pixels | `SymbolImageWriter.TryWritePixels(qr, buffer, PixelLayout.Rgba8888, premultipliedAlpha: false, out var width, out var height, options)` | `builder.ToBitmap()` |
| Read an image | `QRCodeDecoder.TryDecodeImage(gray.Memory.Span, width, height, out string text, out _)` | `QRCodeDecoder.TryDecode(bitmap, out string text)` |

With default colors and square modules, both give the same pixels for the same size. Without a size, the core writes 8 pixels per module and the builders write 512 × 512, or 512 pixels wide for rMQR. The core writes a plain PNG in 1 bit per pixel and a styled one in 4. `FeatherQR.SkiaSharp` writes 8-bit RGB.

### Module Rectangles for Your Renderer

`GetModuleRectangles` returns the dark modules as merged rectangles. Draw them directly with a GPU or a graphics API, with no image to encode or upload. The coordinates are in modules, include the quiet zone, and match the `qr[row, col]` indexer. The rectangles do not overlap, so a translucent color stays even.

```csharp
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);

const float scale = 8; // pixels per module
foreach (var r in qr.GetModuleRectangles())
    batch.AddQuad(r.X * scale, r.Y * scale, r.Width * scale, r.Height * scale); // your sprite batch or vertex buffer
```

If you anti-alias each rectangle separately, a faint seam shows where two rectangles meet inside a pixel. Fill them as one path, or align the edges to whole pixels. See `ToDrawingImage` in [samples/Dotfiles/Wpf.cs](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/Wpf.cs).

To style the modules, draw the finder patterns separately and keep them solid, because readers find the symbol by them.

```csharp
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);
ModuleRect[] finders = [qr.GetFinderPatternRectangle(0), qr.GetFinderPatternRectangle(1), qr.GetFinderPatternRectangle(2)]; // top-left, top-right, bottom-left

const float scale = 8;
foreach (var r in qr.GetModuleRectangles())
{
    // In a generated symbol, no rectangle crosses a finder pattern's edge
    if (Array.Exists(finders, f => r.X >= f.X && r.X < f.X + f.Width && r.Y >= f.Y && r.Y < f.Y + f.Height))
        continue;
    batch.AddRoundQuad(r.X * scale, r.Y * scale, r.Width * scale, r.Height * scale); // your styled module
}
foreach (var f in finders)
    batch.AddFinder(f.X * scale, f.Y * scale, f.Width * scale); // your finder pattern, 7 x 7 modules
```

Micro QR and rMQR symbols have one finder pattern, and rMQR symbols have `Width` and `Height` instead of `Size`.

```csharp
var rmqr = RmQRCodeGenerator.Create("https://example.com", RmQREccLevel.M);
var finder = rmqr.GetFinderPatternRectangle();
var (widthInModules, heightInModules) = (rmqr.Width, rmqr.Height);
```

To avoid allocation, rent the buffer.

```csharp
using System.Buffers;

var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);
var rects = ArrayPool<ModuleRect>.Shared.Rent(qr.GetModuleRectanglesMaxCount());
if (qr.TryGetModuleRectangles(rects, out var count))
{
    foreach (var r in rects.AsSpan(0, count))
        batch.AddQuad(r.X, r.Y, r.Width, r.Height);
}
ArrayPool<ModuleRect>.Shared.Return(rects);
```

### Plain Images with FeatherQR

`SymbolImageWriter` writes SVG, PNG, raw pixels, and terminal text from any symbol, as in the [Quick Start](#quick-start). A symbol gives the same bytes on every target framework.

```csharp
// Without the quiet zone
var bare = QRCodeGenerator.Create("https://example.com", QREccLevel.M, new QRCodeGeneratorOptions { QuietZoneSize = 0 });
File.WriteAllBytes("bare.png", SymbolImageWriter.GetPngBytes(bare));
```

#### Image Size

```csharp
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);

// 10 pixels per module. The default is 8.
var png10 = SymbolImageWriter.GetPngBytes(qr, new SymbolImageOptions { ModulePixelSize = 10 });

// Exactly 512 x 512: equal whole-pixel modules, the symbol centered, the rest light
var png512 = SymbolImageWriter.GetPngBytes(qr, new SymbolImageOptions { Width = 512, Height = 512 });

// The symbol fills the image. Neighboring modules can differ by one pixel.
var filled = SymbolImageWriter.GetPngBytes(qr, new SymbolImageOptions { Width = 512, Height = 512, FillCanvas = true });

// The height follows the aspect ratio
var svg300 = SymbolImageWriter.GetSvgString(qr, new SymbolImageOptions { Width = 300 });

// Where the symbol is in the image, without the quiet zone, in pixels
var options = new SymbolImageOptions { Width = 400, Height = 300 };
var (x, y, width, height) = SymbolImageWriter.GetSymbolRectangle(qr, options);
```

Use `FillCanvas` when the symbol must fill a fixed area. Without it, dense symbols can be smaller. In 512 × 512, version 10 fills 89% of each side and version 40 fills 72%.

#### Colors, Styles, and Icons

| `SymbolImageOptions` | Default | Effect |
|---|---|---|
| `DarkColor`, `LightColor` | Black, white | Colors with alpha. A fully transparent `LightColor` leaves out the background. |
| `ModuleStyle` | `Square` | `Square`, `Circle`, or `RoundedSquare` modules |
| `ModuleScalePercent` | `100` | Size of each module in its cell, 50 to 100 |
| `ModuleCornerRadiusPercent` | `30` | Corner radius of `RoundedSquare` modules |
| `FinderPatternStyle` | `Square` | `Square`, `Circle`, `RoundedSquare`, or `RoundedSquareCircle` finder patterns |
| `FinderPatternCornerRadiusPercent` | `30` | Corner radius of the rounded finder patterns |
| `IconSizeModules` | `0` | Side of the light square kept free for an icon. Standard QR only. |
| `IconBorderModules` | `1` | Light border around the icon |
| `IconImage`, `IconMediaType` | Empty, `image/png` | Encoded image that SVG output embeds |
| `MaxCoreOccupancyPercent` | `30` | Largest side of the icon with its border, as a share of the symbol without the quiet zone. A larger icon throws, and so does one that reaches a finder pattern. |

```csharp
var transparent = new SymbolImageOptions
{
    DarkColor = new SymbolColor(0x1E, 0x3A, 0x8A),
    LightColor = new SymbolColor(0, 0, 0, 0),
};

var styled = new SymbolImageOptions
{
    ModuleStyle = ModuleStyle.Circle,
    ModuleScalePercent = 90,
    FinderPatternStyle = FinderPatternStyle.RoundedSquareCircle,
    DarkColor = new SymbolColor(0x1E, 0x3A, 0x8A),
};

// Version 5 or larger leaves room for a 7-module icon and its border
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.H, new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(5) });
var icon = new SymbolImageOptions { IconSizeModules = 7, IconImage = File.ReadAllBytes("logo.png") };
var svg = SymbolImageWriter.GetSvgString(qr, icon);                       // embeds the logo
var png = SymbolImageWriter.GetPngBytes(qr, icon);                        // leaves the area light
var (x, y, width, height) = SymbolImageWriter.GetIconRectangle(qr, icon); // where to draw the logo in the PNG, in pixels
```

| ![Navy modules on a transparent background](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleAppCore/samples/qr-navy-transparent.png) | ![Circle modules and rounded finder patterns](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleAppCore/samples/qr-styled.png) | ![An icon drawn into the pixels where GetIconRectangle points](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleAppCore/samples/qr-icon.png) |
| --- | --- | --- |

#### Raw Pixels, Buffer Writers, and Terminal Text

```csharp
using System.Buffers;

var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);

// Gray8, Rgba8888, Bgra8888, Rgb888x, Bgr888x, Rgb24, or Bgr24
var pixels = new byte[SymbolImageWriter.GetPixelBufferSize(qr, PixelLayout.Bgra8888)];
SymbolImageWriter.TryWritePixels(qr, pixels, PixelLayout.Bgra8888, premultipliedAlpha: false, out var width, out var height);

// A region of a larger RGBA image: start at the region's first pixel and pass the image's row stride
const int canvasWidth = 1000, canvasHeight = 800, left = 40, top = 60;
var canvas = new byte[canvasWidth * canvasHeight * 4];
var (symbolWidth, symbolHeight) = SymbolImageWriter.GetImageSize(qr); // 264 x 264
SymbolImageWriter.TryWritePixels(qr, canvas.AsSpan((top * canvasWidth + left) * 4), rowBytes: canvasWidth * 4, PixelLayout.Rgba8888, premultipliedAlpha: false, out _, out _);

// Buffer writers, without allocation after warmup
var writer = new ArrayBufferWriter<byte>();
SymbolImageWriter.WritePng(qr, writer);
writer.ResetWrittenCount();
SymbolImageWriter.WriteSvg(qr, writer);

// Terminal text, two module rows per line
Console.OutputEncoding = System.Text.Encoding.UTF8;                 // a CJK code page prints some half blocks as ?
Console.Write(SymbolImageWriter.GetTerminalText(qr));               // for a light terminal
Console.Write(SymbolImageWriter.GetTerminalText(qr, invert: true)); // for a dark terminal
```

### Styled Images with FeatherQR.SkiaSharp

`QRCodeImageBuilder`, `MicroQRCodeImageBuilder`, and `RmQRCodeImageBuilder` have the same methods, but only Standard QR supports icons.

| Goal | API | Notes |
|---|---|---|
| An exact module size | `WithModulePixelSize(n)` | Output side = symbol size in modules × `n` |
| An exact module size in a larger canvas | `WithModulePixelSize(n)` + `WithSize(w, h)` | A canvas smaller than the symbol throws. |
| A fixed image size | `WithSize(w, h)` | Equal whole-pixel modules, the symbol centered |
| A fixed image size that the symbol fills | `WithSize(w, h)` + `WithFillCanvas()` | Neighboring modules can differ by one pixel. |

Give each module enough pixels. On clean images, FeatherQR's decoder starts to fail below about 1.5 pixels per module, and phone cameras need more.

```csharp
var colors = new QRCodeImageBuilder("https://example.com")
    .WithModulePixelSize(16)
    .WithSize(800, 800)
    .WithColors(codeColor: SKColor.Parse("#000080"), backgroundColor: SKColor.Parse("#FFE4B5"))
    .WithClearColor(SKColors.Transparent) // outside the symbol. The default is the background color.
    .ToByteArray();

var circles = new QRCodeImageBuilder("https://example.com")
    .WithModuleShape(CircleModuleShape.Default, moduleScalePercent: 95)
    .WithCodeColor(SKColors.DarkBlue)
    .ToByteArray();

var roundedFinders = new QRCodeImageBuilder("https://example.com")
    .WithFinderPatternShape(RoundedRectangleFinderPatternShape.Default)
    .ToByteArray();
```

| ![Navy modules on a moccasin background](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleApp/samples/pattern4_builder_colors.png) | ![Circle modules](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleApp/samples/pattern5_builder_shape.png) | ![Rounded finder patterns](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleApp/samples/pattern13_finderpattern_rounded_rectangle.png) |
| --- | --- | --- |

#### Gradients and Icons with FeatherQR.SkiaSharp

```csharp
var gradient = new QRCodeImageBuilder("https://example.com", QREccLevel.H)
    .WithGradient(new GradientOptions([SKColors.Blue, SKColors.Purple, SKColors.Pink], GradientDirection.TopLeftToBottomRight, [0f, 0.5f, 1f]))
    .WithModuleShape(RoundedRectangleModuleShape.Default, moduleScalePercent: 90)
    .ToByteArray();

// An icon sized in modules sits on the grid. Version 5 fits 7 modules and a 2-module border inside the default 30% limit.
using var logo = SKBitmap.Decode(File.ReadAllBytes("logo.png"));
var withLogo = new QRCodeImageBuilder("https://example.com", QREccLevel.H, new QRCodeGeneratorOptions { Version = 5 })
    .WithModulePixelSize(12)
    .WithColors(codeColor: SKColors.DarkGreen, backgroundColor: SKColors.LightYellow)
    .WithIcon(IconData.FromImage(logo, IconSize.Modules(7, border: 2)))
    .ToByteArray();

// Size the icon by percent and pixels instead
var byPercent = IconData.FromImage(logo, IconSize.Percent(15, borderPixels: 10));

// Text below the icon
using var font = new SKFont { Size = 18, Typeface = SKTypeface.FromFamilyName("sans-serif", SKFontStyle.Bold) };
var withText = new IconData
{
    Icon = new ImageTextIconShape(logo, "FooBar", SKColors.Black, font, textPadding: 2),
    Size = IconSize.Percent(13, borderPixels: 18),
};
```

| ![Gradient from blue to pink](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleApp/samples/pattern6_builder_gradient.png) | ![A logo in the center](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleApp/samples/pattern7_builder_icon.png) |
| --- | --- |

#### Image Formats with FeatherQR.SkiaSharp

```csharp
var builder = new QRCodeImageBuilder("https://example.com");
byte[] png = builder.ToByteArray();
string svg = builder.ToSvgString(); // every styling option applies, and the size is the viewport
byte[] jpeg = builder.WithFormat(SKEncodedImageFormat.Jpeg, quality: 90).ToByteArray();
byte[] webp = builder.WithFormat(SKEncodedImageFormat.Webp, quality: 80).ToByteArray();
```

### Drawing into an SKCanvas with FeatherQR.SkiaSharp

`SymbolRenderer` draws a symbol of any type on an existing `SKCanvas`.

```csharp
var qr = QRCodeGenerator.Create("content", QREccLevel.M);
using var surface = SKSurface.Create(new SKImageInfo(400, 400));

// Centers the symbol in the area and fills the rest of the area with the background
SymbolRenderer.Render(surface.Canvas, SKRect.Create(50, 50, 300, 300), qr, SKColors.Black, SKColors.White);
```

Pattern 15 in [samples/ConsoleApp](https://github.com/guitarrapc/FeatherQR/tree/main/samples/ConsoleApp) draws a symbol in a card with text.

![A symbol in a card with text below it](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/ConsoleApp/samples/pattern15_instagram_frame.png)

### FeatherQR with Your Own SkiaSharp

An app that already uses SkiaSharp does not need `FeatherQR.SkiaSharp`. Write the pixels into an `SKBitmap`, and use your SkiaSharp for the rest. This code runs on SkiaSharp 3.116.0, 3.119.4, and 4.159.0.

```csharp
using System.Buffers;
using FeatherQR;
using SkiaSharp;

var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.H, new QRCodeGeneratorOptions { Version = QRVersionRange.AtLeast(5) });
var options = new SymbolImageOptions { ModulePixelSize = 10, IconSizeModules = 7 };

// Write the symbol into a bitmap. For a transparent background, use SKAlphaType.Premul.
var (width, height) = SymbolImageWriter.GetImageSize(qr, options);
using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Opaque));
SymbolImageWriter.TryWritePixels(qr, bitmap.GetPixelSpan(), bitmap.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, out _, out _, options);

// Draw a logo in the area left for it
using (var canvas = new SKCanvas(bitmap))
using (var logo = SKImage.FromEncodedData("logo.png"))
{
    var (x, y, w, h) = SymbolImageWriter.GetIconRectangle(qr, options);
    canvas.DrawImage(logo, SKRect.Create(x, y, w, h), new SKSamplingOptions(SKCubicResampler.Mitchell));
}

// Write a JPEG
using (var jpeg = bitmap.Encode(SKEncodedImageFormat.Jpeg, 90))
using (var file = File.Create("qr.jpg"))
    jpeg.SaveTo(file);

// Read an image file
var bounds = SKBitmap.DecodeBounds("qr.jpg");
using var rgba = SKBitmap.Decode("qr.jpg", new SKImageInfo(bounds.Width, bounds.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
using var luminance = MemoryPool<byte>.Shared.Rent(rgba.Width * rgba.Height);
LuminanceConverter.Convert(rgba.GetPixelSpan(), rgba.Width, rgba.Height, rgba.RowBytes, PixelLayout.Rgba8888, premultipliedAlpha: true, luminance.Memory.Span);
if (QRCodeDecoder.TryDecodeImage(luminance.Memory.Span, rgba.Width, rgba.Height, out string text, out _))
    Console.WriteLine(text);
```

To draw on an `SKCanvas`, fill the [module rectangles](#module-rectangles-for-your-renderer) with your `SKPaint`. This example draws a gradient:

```csharp
const int scale = 10; // pixels per module
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.H);
using var bitmap = new SKBitmap(qr.Size * scale, qr.Size * scale, isOpaque: true);
using var canvas = new SKCanvas(bitmap);
canvas.Clear(SKColors.White);

using var shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(bitmap.Width, bitmap.Height), [SKColors.Blue, SKColors.Purple], SKShaderTileMode.Clamp);
using var paint = new SKPaint { Shader = shader };
foreach (var r in qr.GetModuleRectangles())
    canvas.DrawRect(r.X * scale, r.Y * scale, r.Width * scale, r.Height * scale, paint);
```

For round modules and more, see [samples/Dotfiles/FeatherQRWithSkiaSharp.cs](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/FeatherQRWithSkiaSharp.cs).

#### When to Add FeatherQR.SkiaSharp

It is built on `FeatherQR` and SkiaSharp, so your own code can draw the same things. It saves you that code for:

- Gradients over the modules
- Your own module, finder pattern, or icon shapes, and an icon with text below it
- PNG, JPEG, and WebP with an icon drawn in
- SVG with gradients or custom shapes
- Drawing a symbol on an `SKCanvas` in one call
- Decoding image files, streams, and an `SKBitmap` in one call, with limits on the size of a stream
- Code written for the `SkiaSharp.QrCode` 1.x builders, with fewer changes

### System.Drawing, WPF, and ImageSharp

Choose the `PixelLayout` by the byte order in memory. A format's name does not always show it.

| Library | Pixel format | `PixelLayout` |
|---|---|---|
| System.Drawing | `Format32bppArgb` | `Bgra8888` |
| System.Drawing | `Format32bppPArgb` | `Bgra8888`, premultiplied |
| System.Drawing | `Format32bppRgb` | `Bgr888x` |
| System.Drawing | `Format24bppRgb` | `Bgr24` |
| WPF | `PixelFormats.Bgra32` | `Bgra8888` |
| WPF | `PixelFormats.Pbgra32` | `Bgra8888`, premultiplied |
| WPF | `PixelFormats.Bgr32` | `Bgr888x` |
| WPF | `PixelFormats.Bgr24`, `PixelFormats.Rgb24` | `Bgr24`, `Rgb24` |
| ImageSharp | `Rgba32`, `Bgra32` | `Rgba8888`, `Bgra8888` |
| ImageSharp | `Rgb24`, `Bgr24` | `Rgb24`, `Bgr24` |

- For a premultiplied format, pass `premultipliedAlpha: true` to both `TryWritePixels` and `LuminanceConverter.Convert`.
- A 24-bit row is often padded to a multiple of four bytes. Pass the row stride that the library reports, not width × 3.
- The fourth byte of `Format32bppRgb` and `Bgr32` is not alpha, and files from other tools may hold 0 there. Read as `Bgra8888`, a 0 is a transparent pixel and the image turns white. Use `Bgr888x`.

For example, with WPF:

```csharp
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Write a symbol into a BitmapSource
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);
var pixels = new byte[SymbolImageWriter.GetPixelBufferSize(qr, PixelLayout.Bgra8888)];
SymbolImageWriter.TryWritePixels(qr, pixels, PixelLayout.Bgra8888, premultipliedAlpha: false, out var width, out var height);
BitmapSource bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, pixels, width * 4);

// Read any BitmapSource
var bgra = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);
var (w, h) = (bgra.PixelWidth, bgra.PixelHeight);
var source = new byte[w * h * 4];
bgra.CopyPixels(source, w * 4, 0);
var luminance = new byte[w * h];
LuminanceConverter.Convert(source, w, h, w * 4, PixelLayout.Bgra8888, premultipliedAlpha: false, luminance);
if (QRCodeDecoder.TryDecodeImage(luminance, w, h, out string text, out _))
    Console.WriteLine(text);
```

Full samples: [SkiaSharp without FeatherQR.SkiaSharp](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/FeatherQRWithSkiaSharp.cs), [System.Drawing](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/SystemDrawing.cs), [WPF](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/Wpf.cs), and [ImageSharp](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/ImageSharp.cs). ImageSharp 3.2.0 and later need a Six Labors license key for Release builds.

## Decoders

The decoders read module matrices, screenshots, generated images, scans, and camera photos. They handle rotated, mirrored, and tilted symbols, gradual shading, and soft-edged shadows. Glare, damage, blur, curved surfaces, steep angles, and strong lens distortion make reads less reliable.

The [cross-language results](https://github.com/guitarrapc/FeatherQR/tree/benchmark-results) count the real photographs and scans each library reads when every library gets the same pixels:

![Images read by each library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/benchmark-results/latest/linux-x64/accuracy.svg)

```csharp
// A generated symbol
var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);
if (QRCodeDecoder.TryDecode(qr, out var text))
    Console.WriteLine(text);

// An image file
using var gray = ReadGray("qr.png", out var width, out var height);
if (QRCodeDecoder.TryDecodeImage(gray.Memory.Span, width, height, out text, out var info))
{
    Console.WriteLine($"{text} (version {info.Version}, ECC {info.EccLevel}, {info.ErrorsCorrected} errors corrected)");

    // The corners without the quiet zone, in pixels. TopLeft is at the symbol's own top-left, wherever that is in the image.
    var corners = info.Corners; // TopLeft, TopRight, BottomRight, BottomLeft
    Console.WriteLine($"({corners.TopLeft.X}, {corners.TopLeft.Y})");
}
else
{
    Console.WriteLine(info.Status switch
    {
        DecodeStatus.NotDetected => "no symbol found",
        DecodeStatus.DataUncorrectable => "found, but too damaged",
        DecodeStatus.UnsupportedContent => $"read, but in an unsupported encoding (ECI {info.EciAssignment}). Use TryDecodeBytes.",
        var other => other.ToString(),
    });
}
```

A symbol or a matrix has no corners, and `Corners.IsEmpty` is `true`. [samples/Dotfiles/DecodeCorners.cs](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/DecodeCorners.cs) draws the outlines over sample images.

With `FeatherQR` alone, pixels from your image library or a camera go through `LuminanceConverter`, which puts transparent pixels on white.

```csharp
using System.Buffers;

// RGBA. rowBytes is the row stride.
static bool ReadRgba(byte[] rgba, int width, int height, int rowBytes, out string text)
{
    using var luminance = MemoryPool<byte>.Shared.Rent(width * height);
    LuminanceConverter.Convert(rgba, width, height, rowBytes, PixelLayout.Rgba8888, premultipliedAlpha: false, luminance.Memory.Span);
    return QRCodeDecoder.TryDecodeImage(luminance.Memory.Span, width, height, out text, out _);
}

// A camera frame in NV12, NV21, or I420. The Y plane is the luminance.
static bool ReadYPlane(byte[] y, int width, int height, int rowBytes, out string text)
{
    using var luminance = MemoryPool<byte>.Shared.Rent(width * height);
    LuminanceConverter.Convert(y, width, height, rowBytes, PixelLayout.Gray8, premultipliedAlpha: false, luminance.Memory.Span);
    return QRCodeDecoder.TryDecodeImage(luminance.Memory.Span, width, height, out text, out _);
}
```

### Several Symbols in One Image

Each method returns every decodable symbol once. A QR code drawn inside another QR code is returned too when its modules measure from 0.15 to under 0.6 times the outer one's. Any other symbol inside a decoded symbol is skipped.

```csharp
using var gray = ReadGray("sheet.jpg", out var width, out var height);
foreach (var result in QRCodeDecoder.DecodeImageSymbols(gray.Memory.Span, width, height))
    Console.WriteLine($"{result.Text} at ({result.Info.Corners.TopLeft.X}, {result.Info.Corners.TopLeft.Y})");

// All three symbologies
foreach (var symbol in SymbolDecoder.DecodeImageSymbols(gray.Memory.Span, width, height))
{
    var version = symbol.Symbology switch
    {
        Symbology.StandardQR => symbol.StandardQR.Info.Version.ToString(),
        Symbology.MicroQR => symbol.MicroQR.Info.Version.ToString(),
        _ => symbol.RmQR.Info.Version.ToString(),
    };
    Console.WriteLine($"{symbol.Symbology} {version}: {symbol.Text} at ({symbol.Corners.TopLeft.X}, {symbol.Corners.TopLeft.Y})");
}
```

With the core package, pass luminance:

```csharp
static void ReadAll(byte[] luminance, int width, int height)
{
    foreach (var symbol in SymbolDecoder.DecodeImageSymbols(luminance, width, height))
        Console.WriteLine(symbol.Text);

    foreach (var symbol in QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height))
        Console.WriteLine(Convert.ToHexString(symbol.Bytes));

    // Stops when the buffer is full
    var results = new QRCodeDecodeResult[4];
    var count = QRCodeDecoder.DecodeImageSymbols(luminance, width, height, results);
}
```

A search for every symbol takes longer than a decode of one, even with one symbol in the image. Images with many finder patterns of other codes can take several times longer. When you know the type, use its own decoder, because `SymbolDecoder` takes longer. When you do not know it, use `SymbolDecoder`: the Micro QR and rMQR decoders can take longer than it on an image of another type.

### Faster Reads for Camera Frames

`ImageDecodeEffort.Fast` usually returns sooner from a frame that does not read. Use it when another frame follows, as with a camera. It misses a few symbols that `Standard` reads, such as:

- a Standard QR label in a dim part of an image whose other part is lit
- a Micro QR or rMQR symbol damaged past what its error correction restores

`SymbolDecoder` applies `Fast` to Micro QR and rMQR, and reads QR Codes as at `Standard`.

```csharp
var fast = new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast };

// Each camera frame
if (QRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _, fast))
    Console.WriteLine(text);

// The options come before the token
var results = new QRCodeDecodeResult[1];
var count = QRCodeDecoder.DecodeImageSymbols(luminance, width, height, results, fast, cancellationToken);
```

`Standard`, the default, is for an image read once and for a batch of images.

## Async and Stream I/O

`FeatherQR` alone is enough to write to a stream or an HTTP response. It makes the image in memory with no I/O, so only your own write is async.

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/qr.png", (string text) =>
    Results.Bytes(SymbolImageWriter.GetPngBytes(QRCodeGenerator.Create(text, QREccLevel.M)), "image/png"));

app.MapGet("/qr.svg", (string text) =>
    Results.Text(SymbolImageWriter.GetSvgString(QRCodeGenerator.Create(text, QREccLevel.M)), "image/svg+xml"));

// Into the response's PipeWriter, with no copy. Cancellation applies only to the flush.
app.MapGet("/qr-pipe.png", async (string text, HttpResponse response, CancellationToken cancellationToken) =>
{
    response.ContentType = "image/png";
    SymbolImageWriter.WritePng(QRCodeGenerator.Create(text, QREccLevel.M), response.BodyWriter);
    await response.BodyWriter.FlushAsync(cancellationToken);
});

app.Run();
```

For any other stream, use `await stream.WriteAsync(SymbolImageWriter.GetPngBytes(qr))`.

To read an image from a stream, open it with your image library and pass the pixels to `TryDecodeImage`, as in the [Quick Start](#quick-start). For uploads from users, check the image's size before you decode its pixels, because a small file can hold a very large image.

### Stream Methods in FeatherQR.SkiaSharp

These methods open and encode the images for you, and the read methods limit the size of the input.

| Task | Sync | Async |
|---|---|---|
| Write an image | `builder.SaveTo(stream)` | `builder.SaveToAsync(stream)` |
| Write an SVG | `builder.SaveToSvg(stream)` | `builder.SaveToSvgAsync(stream)` |
| Read one symbol | `QRCodeDecoder.Decode(stream)` | `QRCodeDecoder.DecodeAsync(stream)` |
| Read every symbol | `QRCodeDecoder.DecodeSymbols(stream)` | `QRCodeDecoder.DecodeSymbolsAsync(stream)` |
| Read every symbol of all symbologies | `SymbolDecoder.DecodeSymbols(stream)` | `SymbolDecoder.DecodeSymbolsAsync(stream)` |

ASP.NET Core disables synchronous I/O on request and response bodies by default, so use the async methods there.

```csharp
app.MapPost("/scan", async (HttpRequest request, CancellationToken cancellationToken) =>
{
    try
    {
        var result = await QRCodeDecoder.DecodeAsync(request.Body, cancellationToken: cancellationToken);
        return result.Success
            ? Results.Text(result.Text)
            : Results.Text(result.Info.Status.ToString(), statusCode: StatusCodes.Status422UnprocessableEntity);
    }
    catch (InvalidDataException)
    {
        return Results.BadRequest(); // not an image, or over a limit
    }
});
```

- A write renders the whole image first, so a rendering failure leaves the stream unchanged. It does not flush the stream. A canceled write may leave partial output.
- A read starts at the current position, reads to the end, and leaves the stream open. It does not apply EXIF orientation, so `Corners` are in the stored orientation.
- You can change the builder or dispose the icon right after an async call. Keep custom shape objects usable until the task completes.
- In UI apps, the async methods render and decode on the thread pool. Without a synchronization context, as in ASP.NET Core, the work stays on the calling thread.

A stream read rejects input over 64 MiB, or an image over 16,777,216 pixels (4,096 × 4,096), with `InvalidDataException` before it allocates pixels. The defaults allow a 12-megapixel photo, but not a 24- or 48-megapixel photo from a recent phone. For larger images, raise the limits. Memory use grows with the pixel count.

```csharp
// A 200-megapixel photo
var limits = new ImageStreamReadLimits { MaxPixels = 16_384L * 16_384, MaxBytes = 256 * 1024 * 1024 };
await using var photo = File.OpenRead("photo.jpg");
var result = await QRCodeDecoder.DecodeAsync(photo, limits);
```

The limits come before the [decode options](#faster-reads-for-camera-frames). To pass only the options, name them: `QRCodeDecoder.DecodeAsync(photo, options: fast)`.

## Micro QR and rMQR

Micro QR and rMQR have their own generators and decoders, with the same shape as the Standard QR ones. See [Data Capacity](https://github.com/guitarrapc/FeatherQR/blob/main/docs/data-capacity.md) for the versions and their limits.

### Micro QR

Micro QR is a smaller square symbol for short data. The generator selects the smallest version from M1 to M4 that fits.

```csharp
var micro = MicroQRCodeGenerator.Create("01234567", MicroQREccLevel.L);
var png = SymbolImageWriter.GetPngBytes(micro, new SymbolImageOptions { Width = 256, Height = 256 });

var styled = SymbolImageWriter.GetPngBytes(micro, new SymbolImageOptions
{
    ModulePixelSize = 14,
    ModuleStyle = ModuleStyle.RoundedSquare,
    ModuleScalePercent = 92,
    DarkColor = new SymbolColor(0x09, 0x84, 0xE3),
});

if (MicroQRCodeDecoder.TryDecode(micro, out var text, out var info))
    Console.WriteLine($"{text} ({info.Version}, ECC {info.EccLevel})"); // 01234567 (M2, ECC L)
```

| ![Micro QR M2](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/microqr.png) | ![Styled Micro QR with a gradient](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/microqr-gradient.png) |
| --- | --- |

[FeatherQRWithSkiaSharpGallery.cs](https://github.com/guitarrapc/FeatherQR/blob/main/samples/Dotfiles/FeatherQRWithSkiaSharpGallery.cs) draws the gradients in this section.

### rMQR

rMQR is a rectangular symbol for space where a square does not fit well. By default, the generator selects the version with the smallest area.

```csharp
// The height follows the symbol's aspect ratio
var png = SymbolImageWriter.GetPngBytes(RmQRCodeGenerator.Create("https://example.com/r/12345", RmQREccLevel.M), new SymbolImageOptions { Width = 512 });

// A fixed height. The generator selects the width.
var fixedHeight = RmQRCodeGenerator.Create("https://example.com/r/12345", RmQREccLevel.H, new RmQRCodeGeneratorOptions { Height = RmQRHeight.H9 });

// MinimizeArea, MinimizeWidth, or MinimizeHeight. They compare modules without the quiet zone.
var flat = RmQRCodeGenerator.Create("012345678901", RmQREccLevel.M, new RmQRCodeGeneratorOptions { FitStrategy = RmQRFitStrategy.MinimizeHeight });
Console.WriteLine(flat.Version); // R7x43

var rmqr = RmQRCodeGenerator.Create("012345678901", RmQREccLevel.M);
if (RmQRCodeDecoder.TryDecode(rmqr, out var text, out var info))
    Console.WriteLine($"{text} ({info.Version}, ECC {info.EccLevel})"); // 012345678901 (R11x27, ECC M)
```

![rMQR R9x139 with a fixed 9-module height](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/samples/Dotfiles/gallery/rmqr-gradient.png)

#### Fit a Frame with the Largest Modules

The version whose aspect ratio is closest to the frame's often gives smaller modules. Find the narrowest version at each height, and take the one with the largest modules.

```csharp
const string text = "HELLO2026";
int frameWidth = 400, frameHeight = 60;
RmQRVersion? best = null;
var bestModule = 0;
foreach (var height in Enum.GetValues<RmQRHeight>())
{
    var fit = new RmQRCodeGeneratorOptions { Height = height, FitStrategy = RmQRFitStrategy.MinimizeWidth };
    if (!RmQRCodeGenerator.TryGetRequiredBufferSize(text, RmQREccLevel.M, out var size, fit))
        continue; // The text does not fit at this height.
    // size.Width and size.Height include the quiet zone, as the image does.
    // Whole pixels per module, as the image is written. With FillCanvas, divide as double.
    var module = Math.Min(frameWidth / size.Width, frameHeight / size.Height);
    if (module > bestModule)
        (best, bestModule) = (size.Version, module);
}
Console.WriteLine($"{best}, {bestModule} pixels per module"); // R7x59, 5 pixels per module. R17x139, the closest aspect ratio, gets 2.

var rmqr = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = best });
var png = SymbolImageWriter.GetPngBytes(rmqr, new SymbolImageOptions { Width = frameWidth, Height = frameHeight });
```

## Platforms

### SkiaSharp Native Assets

SkiaSharp brings its native assets for Windows, macOS, iOS, and Android by itself. Add a native asset package for Linux, NativeAOT, and WebAssembly.

> [!IMPORTANT]
> Use the same version for `SkiaSharp` and all `SkiaSharp.NativeAssets.*` packages. Otherwise the project builds, but the first use of SkiaSharp throws `The version of the native libSkiaSharp library (...) is incompatible with this version of SkiaSharp.`

This section is for apps that add `FeatherQR.SkiaSharp`, which needs SkiaSharp 4.148.0 or later. `FeatherQR` alone needs no native assets. The examples set both versions. To use a newer SkiaSharp, change every line.

Linux with font support:

```xml
<PackageReference Include="FeatherQR.SkiaSharp" Version="2.0.0" />
<PackageReference Include="SkiaSharp" Version="4.148.0" />
<PackageReference Include="SkiaSharp.NativeAssets.Linux" Version="4.148.0" />
```

```bash
sudo apt update && sudo apt install -y libfontconfig1
```

Linux without font dependencies. It can draw text, but [cannot use system fonts](https://github.com/mono/SkiaSharp/issues/964#issuecomment-549385484) or find fonts by character.

```xml
<PackageReference Include="FeatherQR.SkiaSharp" Version="2.0.0" />
<PackageReference Include="SkiaSharp" Version="4.148.0" />
<PackageReference Include="SkiaSharp.NativeAssets.Linux.NoDependencies" Version="4.148.0" />
```

NativeAOT on Windows or macOS, for each runtime you publish:

```xml
<PackageReference Include="FeatherQR.SkiaSharp" Version="2.0.0" />
<PackageReference Include="SkiaSharp" Version="4.148.0" />
<PackageReference Include="SkiaSharp.NativeAssets.Win32" Version="4.148.0" />
<PackageReference Include="SkiaSharp.NativeAssets.macOS" Version="4.148.0" />
```

WebAssembly:

```xml
<PackageReference Include="FeatherQR.SkiaSharp" Version="2.0.0" />
<PackageReference Include="SkiaSharp" Version="4.148.0" />
<PackageReference Include="SkiaSharp.NativeAssets.WebAssembly" Version="4.148.0" />
```

### Avalonia

Use `FeatherQR` alone. It has no SkiaSharp dependency, so Avalonia 12 keeps its own SkiaSharp 3.119. For a logo or JPEG, use that SkiaSharp as in [FeatherQR with Your Own SkiaSharp](#featherqr-with-your-own-skiasharp).

```csharp
using Avalonia.Media.Imaging;
using FeatherQR;

var qr = QRCodeGenerator.Create("https://example.com", QREccLevel.M);
var bitmap = new Bitmap(new MemoryStream(SymbolImageWriter.GetPngBytes(qr))); // Source of an Image control
```

If you need `FeatherQR.SkiaSharp`, the whole app moves to SkiaSharp 4.148.0 or later. Avalonia still brings `SkiaSharp.NativeAssets.Linux` 3.119, so reference that package with the SkiaSharp version. Adding `SkiaSharp.NativeAssets.Linux.NoDependencies` instead does not replace it, and the app throws on Linux.

```xml
<PackageReference Include="FeatherQR.SkiaSharp" Version="2.0.0" />
<PackageReference Include="SkiaSharp" Version="4.148.0" />
<PackageReference Include="SkiaSharp.NativeAssets.Linux" Version="4.148.0" />
```

Both ways are tested on Linux x64 with Avalonia 12.2.2, by rendering a QR code off screen. Windows, macOS, and the browser are not tested. Avalonia 12 is built against SkiaSharp 3, so test the rest of your app's drawing too. In the browser, Avalonia also brings `SkiaSharp.NativeAssets.WebAssembly` 3.119, which needs the same version change.

### NativeAOT and Trimming

FeatherQR publishes without trimming or AOT warnings.

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
  <InvariantGlobalization>true</InvariantGlobalization>
</PropertyGroup>
```

On x64, a default NativeAOT build targets CPUs without AVX, so FeatherQR uses its 128-bit SIMD paths. It takes 1.0–2.0 times as long as with the JIT: about 2 times for Standard QR encoding and 1.3–1.5 times for image decoding. If every target machine supports `x86-64-v3` (Intel Core since Haswell, AMD since Excavator), enable it. ARM64 needs no setting.

```xml
<PropertyGroup>
  <!-- Without AVX2, as on some Pentium, Celeron, and Atom models, the app exits at startup with
       "The required instruction sets are not supported by the current CPU." -->
  <IlcInstructionSet>x86-64-v3</IlcInstructionSet>
</PropertyGroup>
```

### WebAssembly

See [samples/BlazorWasm](https://github.com/guitarrapc/FeatherQR/tree/main/samples/BlazorWasm) for Blazor, and the [Playground source](https://github.com/guitarrapc/FeatherQR/tree/main/src/FeatherQR.Playground) for standalone WebAssembly.

### Unity

See [samples/Unity](https://github.com/guitarrapc/FeatherQR/tree/main/samples/Unity) for Unity 6.7 and 7 on Mono, IL2CPP, and CoreCLR. It has helpers for textures, meshes, and cameras, with read and generate times and allocations measured in Unity players.

## Benchmarks

The [benchmarks](https://github.com/guitarrapc/FeatherQR/tree/main/src/FeatherQR.Benchmark) run on .NET 10 with an AMD Ryzen 9 7950X3D CPU.

The [cross-language results](https://github.com/guitarrapc/FeatherQR/tree/benchmark-results) time FeatherQR against libraries in C, C++, Rust, Go, Java, and .NET on Linux x64 and arm64, and count the real images each library reads.

<details>
<summary>Benchmark rules and how to reproduce</summary>

All libraries follow the same benchmark rules.

- Workload: Readers get identical 8-bit greyscale pixels or module matrices in memory. Writers encode the same payload at the same version and error correction level. Timing excludes file decoding, colour conversion, and rendering.
- Timing: Each CLI uses the same warmup and batch loop across languages. One collector computes all statistics. Independent whole-process timings, with no timing code in the CLI, validate each loop.
- Defaults: Each library uses its documented defaults, without retries or slower, more aggressive modes. FeatherQR's Standard QR image decode is also timed and counted at `ImageDecodeEffort.Fast`. Read counts make one call per image.
- Correctness: Decoding must return the original payload. Encoded matrices must decode back to it.
- Environment: All libraries run interleaved on two CPUs in one Docker image with pinned toolchains and library versions. Compare ratios only within a run, as they vary by CPU model.
- Real images: Read counts use zxing-cpp samples and BoofCV photographs. Charts identify libraries developed against each dataset, including FeatherQR. Local builds add held-out photographs unseen during development by any library.

To reproduce, build the image from the repository root and run it. The [Cross-language benchmark workflow](https://github.com/guitarrapc/FeatherQR/blob/main/.github/workflows/cross-language-benchmark.yaml) runs the same steps on hosted runners.

```shell
docker build -f tools/CrossLanguageBenchmark/Dockerfile --build-arg XLANG_COMMIT=$(git rev-parse HEAD) -t featherqr-xlang .
docker run --rm --cpuset-cpus 2,3 --memory 4g -v xlang-out:/out featherqr-xlang run --out /out/run
docker run --rm --cpuset-cpus 2,3 --memory 4g -v xlang-out:/out featherqr-xlang accuracy --out /out/accuracy
```

`run.md` and `accuracy.md` in the `xlang-out` volume hold the results. The [specification](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) gives the details.

</details>

The corpus of everyday text by version, against other .NET libraries:

![Time and memory to encode by library and version](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simplecorpus_encode.svg)

![Time and memory to decode by library and version](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simplecorpus_decode.svg)

<details>
<summary>Result tables</summary>

![Table: time and memory to encode by library and version](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simplecorpus_encode_net10.png)

![Table: time and memory to decode by library and version](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simplecorpus_decode_net10.png)

</details>

Each payload, against other .NET libraries:

![Time and memory to encode each payload by library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simpleencode.svg)

![Time and memory to decode each payload by library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simpledecode.svg)

<details>
<summary>Result tables</summary>

![Table: time and memory to encode each payload by library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simpleencode_net10.png)

![Table: time and memory to decode each payload by library](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_simpledecode_net10.png)

</details>

Each symbology with FeatherQR:

![Time and memory to encode Standard QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_standardqr_encode.svg)

![Time and memory to decode Standard QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_standardqr_decode.svg)

![Time and memory to encode Micro QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_microqr_encode.svg)

![Time and memory to decode Micro QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_microqr_decode.svg)

![Time and memory to encode rMQR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_rmqr_encode.svg)

![Time and memory to decode rMQR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_rmqr_decode.svg)

<details>
<summary>Result tables</summary>

![Table: time and memory to encode Standard QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_standardqr_encode.png)

![Table: time and memory to decode Standard QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_standardqr_decode.png)

![Table: time and memory to encode Micro QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_microqr_encode.png)

![Table: time and memory to decode Micro QR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_microqr_decode.png)

![Table: time and memory to encode rMQR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_rmqr_encode.png)

![Table: time and memory to decode rMQR](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_rmqr_decode.png)

</details>

The same image from each package. The core `SymbolImageWriter` is faster and allocates less than `FeatherQR.SkiaSharp`.

![Time and memory to write the same image from each package](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_image_output_by_package.svg)

<details>
<summary>Result tables</summary>

![Table: time and memory to write the same image from each package](https://raw.githubusercontent.com/guitarrapc/FeatherQR/main/assets/benchmark_image_output_by_package.png)

</details>

## License

MIT

`FeatherQR.Gs1` includes [THIRD-PARTY-NOTICES.md](https://github.com/guitarrapc/FeatherQR/blob/main/THIRD-PARTY-NOTICES.md). Its AI table is generated from the Apache-2.0-licensed GS1 Barcode Syntax Dictionary.
