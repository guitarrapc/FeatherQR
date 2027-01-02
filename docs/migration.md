# Migration

Each section covers one release, newest first. Read every section between your current version and the version you upgrade to.

| Upgrading to | Impact |
|---|---|
| [2.0.0](#200) | Breaking. New package and namespace names, renamed types and members, removed overloads, and new default output for encoding and rendering |
| [1.2.0](#120) | Additive. Kanji segments now decode. Two `[Obsolete]` warnings |
| [1.1.0](#110) | Binary breaking. Recompile |
| [1.0.0](#100) | Breaking. The `QrCode` class is removed |
| [0.11.0](#0110) | `IconData.Icon` takes an `IconShape` |
| [0.9.0](#090) | Breaking. `QrCode` becomes `QRCodeImageBuilder` |

## 2.0.0

This guide compares 2.0.0 with 1.2.0. From a 2.0.0 preview or release candidate, start at [Upgrading from a 2.0.0 prerelease](#upgrading-from-a-200-prerelease).

With a coding agent, start at [Migrate with a coding agent](#migrate-with-a-coding-agent). By hand:

1. Change the package ([Packages](#packages)).
2. Rename the namespaces, types and members ([Renames](#renames)).
3. Build, and fix each error ([Compile errors](#compile-errors)). On C# 13 or earlier, also read [Older C# versions](#older-c-versions).
4. Check what changes without a compiler error ([Behavior changes](#behavior-changes)).

These changes give no compiler error. Check them first, also after an agent has migrated the code:

| Change | Effect |
|---|---|
| [Segmentation values are swapped](#encoding) | A stored `Single` or `Optimal` integer means the other one |
| [`Optimal` segmentation is the default](#encoding) | The same text can give a different symbol |
| [Whole-pixel modules](#image-size-and-padding) | An image can have padding, and the symbol in it can be smaller |
| [Shift_JIS detection without an ECI header](#decoding) | A decode can succeed with different text |
| [No net8.0 build](#target-frameworks) | Encoding and decoding are slower on .NET 8 and .NET 9 |

### Migrate with a coding agent

Give this prompt to a coding agent, such as Claude Code, Codex or GitHub Copilot:

```text
Migrate this project from SkiaSharp.QrCode 1.x to FeatherQR 2.0.0.

First read the migration guide, and follow every section between the current version and 2.0.0:
https://github.com/guitarrapc/FeatherQR/blob/2.0.0/docs/migration.md

- Update the package references, namespaces, types and method calls.
- Keep the target frameworks and the C# language version.
- Keep the current encoding and rendering results where the guide shows how.
- Check every item under "Behavior changes", even when the code compiles. Look for stored segmentation values, image sizes, whole-number percentages, and decoded text.
- Build the project and run its tests.
- Report each behavior change that needs my decision.
```

Review the diff before you commit.

### Packages

To keep using the 1.x image builders and `SKBitmap` overloads, reference `FeatherQR.SkiaSharp`:

```diff
-<PackageReference Include="SkiaSharp.QrCode" Version="1.2.0" />
+<PackageReference Include="FeatherQR.SkiaSharp" Version="2.0.0" />
```

| You use | Reference |
|---|---|
| Image builders, `SymbolRenderer`, icons and shapes, `SKBitmap` decoding | `FeatherQR.SkiaSharp` (includes `FeatherQR`, requires SkiaSharp 4.148.0 or later) |
| Generators, decoders, `GetModuleRectangles`, plain SVG and PNG | `FeatherQR` (no SkiaSharp dependency) |
| GS1 element strings and GS1 Digital Link URIs (new) | `FeatherQR.Gs1` |

- To keep your existing SkiaSharp version, use [`FeatherQR` with your own SkiaSharp](../README.md#featherqr-with-your-own-skiasharp). Replace the builders with `SymbolImageWriter`, or draw the module rectangles yourself. For a plain PNG, `SymbolImageWriter.GetPngBytes` is also [much faster and uses less memory](../README.md#benchmarks) than the builders.
- `SkiaSharp.QrCode` 2.0.0 is an empty package that depends on `FeatherQR.SkiaSharp`. An existing reference still restores, but your code needs the same changes.
- Use the same version for all FeatherQR packages. `FeatherQR.SkiaSharp` requires exactly its own version of `FeatherQR`, and restore warns with NU1608 when another version is referenced.
- A library compiled against `SkiaSharp.QrCode` 1.x needs the 1.x assembly. With `SkiaSharp.QrCode` 2.0.0 in the app, it throws `FileNotFoundException` when it runs. Until the library moves to 2.0.0, reference `FeatherQR.SkiaSharp` in the app and leave `SkiaSharp.QrCode` at 1.x. The two can run in one app, because the assembly names and namespaces differ.
- If you are migrating from 0.x to `FeatherQR.SkiaSharp`, also follow [SkiaSharp 4](#skiasharp-4).

### Target frameworks

The packages target net10.0, netstandard2.1 and netstandard2.0. The net8.0 target is removed. Apps on .NET 8 and .NET 9 now use the netstandard2.1 build, which encodes and decodes 1.5 to 7 times slower than the net8.0 build did. Move to .NET 10 for full speed.

### Renames

| 1.x | 2.0.0 |
|---|---|
| `using SkiaSharp.QrCode;` | `using FeatherQR;` |
| `using SkiaSharp.QrCode.Image;` | `using FeatherQR.SkiaSharp;` |
| `ECCLevel` | `QREccLevel` |
| `QRCodeSegmentation` | `QRSegmentation` |
| `QRCodeVersionRange` | `QRVersionRange` |
| `QRCodeDecodeStatus` | `DecodeStatus` |
| `QRCodeGenerator.CreateQrCode` | `QRCodeGenerator.Create` |
| `MicroQRCodeGenerator.CreateMicroQRCode` | `MicroQRCodeGenerator.Create` |
| `RmQRCodeGenerator.CreateRmQRCode` | `RmQRCodeGenerator.Create` |
| `QRCodeCalculatedSize.QrSize`, `MicroQRCodeCalculatedSize.QrSize` | `.Size` |
| `QRCodeGeneratorOptions.Utf8BOM` | `.Utf8Bom` |
| `QRCodeRenderer` | `SymbolRenderer` |
| `QRCodeRenderer.GetIconRects` | `SymbolRenderer.GetIconRectangles` |
| `QRCodeImageBuilderBase<TSelf>` | `SymbolImageBuilderBase<TSelf>` |

- `QRCodeRenderer` and the `SKBitmap` overloads of the decoders moved from `SkiaSharp.QrCode` to `FeatherQR.SkiaSharp`. A file that uses them needs `using FeatherQR.SkiaSharp;`, even if it had only `using SkiaSharp.QrCode;`. `using static SkiaSharp.QrCode.QRCodeRenderer;` becomes `using static FeatherQR.SkiaSharp.SymbolRenderer;`.
- Also change global usings in project files, such as `<Using Include="SkiaSharp.QrCode" />`.
- If your own code is in a `namespace FeatherQR.Something`, a bare `SkiaSharp` resolves to `FeatherQR.SkiaSharp`. Put `using SkiaSharp;` above the namespace declaration.

### Compile errors

Search this table for the method or parameter that the error names. The 1.x column and the `// 1.x` blocks show the code before the renames.

| 1.x | 2.0.0 |
|---|---|
| `CreateQrCode(plainText: text, ...)`, `CreateQrCode(textSpan: text, ...)` | `Create(text: text, ...)` |
| The arguments `requestedVersion`, `quietZoneSize`, `eciMode` and `utf8BOM` of `CreateQrCode` and `CreateMicroQRCode` | [Generator options](#generator-options) |
| `WithErrorCorrection`, `WithErrorCorrectionBoost`, `WithVersion`, `WithQuietZone`, `WithEciMode`, `WithMaskPattern`, `WithSegmentation`, `WithHeight`, `WithFitStrategy` | [Builder options](#builder-options) |
| `SavePng`, `SaveSvg`, `WritePng`, `WriteSvg`, `WriteImage`, `GetImageBytes`, `GetSvgBytes` | [Static helpers](#static-helpers) |
| `GetPngBytes(qrCodeData)`, `GetSvgString(qrCodeData)` | [Static helpers](#static-helpers) |
| `GetRequiredBufferSize(...)` | [Buffer sizing](#buffer-sizing) |
| `canvas.Render(data, ...)` | [Canvas rendering](#canvas-rendering) |
| `FromImage(bitmap, 15, 10)`, `FromImageByModules`, `IconSizePercent`, `IconBorderWidth`, `IconSizeModules`, `IconBorderModules`, `MaxCoreOccupancyPercent` | [Icons](#icons) |
| `QRCodeRenderer.GetIconRects(...).iconRect` and `.borderRect` | `SymbolRenderer.GetIconRectangles(...).Icon` and `.Border` |
| `WithColors(codeColor: a, clearColor: c)` | [Colors](#colors) |
| `gradient.Colors` as an `SKColor[]` | [GradientOptions](#gradientoptions) |
| `FinderPatternShape.Draw(..., backgroundPaint)` | [Custom finder shapes](#custom-finder-shapes) |
| `qr.IsFinderPattern(row, col)`, `qr.GetFinderPatternIndex(row, col)` | [Finder pattern positions](#finder-pattern-positions) |
| `GetFinderPatternRect(data, i, area)`, also with `patternIndex:` and `renderArea:` | `GetFinderPatternRectangle(data, area, i)`. The area now comes before the index |
| `WithModuleShape(shape, 0.9f)`, `Render(..., moduleSizePercent: 0.9f)`, `new RoundedRectangleModuleShape(0.3f)` | [Percentages](#percentages) |
| `QRCodeDecoder.TryDecode(bitmap, ...)` on C# 13 or earlier | [Decoding an SKBitmap](#decoding-an-skbitmap) |
| `QRCodeDecoder.TryDecode(bitmap, ...)` or `TryDecodeImage` passed as a method group, also Micro QR and rMQR | A lambda, such as `(SKBitmap b, out string text) => QRCodeDecoder.TryDecode(b, out text)` |
| `new QRCodeData(version, quietZoneSize)`, also Micro QR and rMQR | Removed. Create the data with a generator. The side of a Standard QR symbol is `17 + 4 * version + 2 * quietZoneSize` |
| `new QRCodeData(rawDataSpan: bytes, ...)` | `new QRCodeData(rawData: bytes, ...)` |
| `new QRCodeImageBuilder(content: text)`, `GetPngBytes(content: text)`, `GetSvgString(content: text)`, also Micro QR and rMQR | `text: text` |
| `new QRCodeImageBuilder(qrCodeData: qr)`, `new MicroQRCodeImageBuilder(microQrCodeData: qr)`, `new RmQRCodeImageBuilder(rmQrCodeData: qr)` | `data: qr` |
| A class that derives from a data type, an image builder, `IconData` or `GradientOptions` | These types are sealed. `ModuleShape`, `FinderPatternShape` and `IconShape` stay open |
| `Compression` | Removed. Compress the bytes from `GetRawData()` yourself |
| `Vector2Slim` | Removed. No public API used it |

#### Older C# versions

| Error | When | Fix |
|---|---|---|
| CS1503 on `Create("text", ...)` | .NET Framework or netstandard2.0, on C# 13 or earlier | `"text".AsSpan()` (with `using System;`) |
| CS0121 on `Create(default, ...)` or `Create(null, ...)` | On C# 12 or earlier, without options (Micro QR: with options too) | `""` for empty text, `ReadOnlySpan<byte>.Empty` for empty bytes |
| CS8370 or CS8400 on `new IconData { ... }` or `icon with { ... }` | Below C# 9 | `new IconData(shape, IconSize.Percent(15))` |
| CS0619 on `new IconData { ... }` | A compiler older than Roslyn 4.3 (.NET SDK 6.0.4xx, Visual Studio 2022 17.3) | Update the SDK, or use the constructor |
| An error on `options with { ... }` | Below C# 10 | `var o = options; o.QuietZoneSize = 0;` |
| CS0117 on `DecodeImageSymbols(luminance, width, height, new() { Effort = ... })`, also `DecodeImageSymbolsBytes`, Micro QR, rMQR and `SymbolDecoder` | On C# 12 or earlier | `new ImageDecodeOptions { Effort = ... }` |

Or raise the language version. C# 14 needs the .NET 10 SDK.

```xml
<LangVersion>14</LangVersion>
```

#### Generator options

```csharp
// 1.x
var qr = QRCodeGenerator.CreateQrCode(text, ECCLevel.M, utf8BOM: true, eciMode: EciMode.Utf8, requestedVersion: 5, quietZoneSize: 0);
var micro = MicroQRCodeGenerator.CreateMicroQRCode(text, MicroQREccLevel.L, requestedVersion: MicroQRVersion.M4, quietZoneSize: 0);

// 2.0.0
var qr = QRCodeGenerator.Create(text, QREccLevel.M, new QRCodeGeneratorOptions
{
    Utf8Bom = true,
    EciMode = EciMode.Utf8,
    Version = 5,
    QuietZoneSize = 0,
});
var micro = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions
{
    Version = MicroQRVersion.M4,   // null still means automatic
    QuietZoneSize = 0,
});
```

`requestedVersion: -1` meant automatic, but `Version = -1` throws:

```csharp
// 2.0.0, where version can be -1
var options = new QRCodeGeneratorOptions
{
    Version = version == -1 ? QRVersionRange.Any : QRVersionRange.Exactly(version),
};
```

#### Builder options

The builders take the arguments of `Create`. Their methods set only how the symbol is drawn.

```csharp
// 1.x
var png = new QRCodeImageBuilder(text)
    .WithErrorCorrection(ECCLevel.H)
    .WithErrorCorrectionBoost()
    .WithVersion(5)
    .WithQuietZone(2)
    .WithEciMode(EciMode.Utf8)
    .WithMaskPattern(3)
    .WithSegmentation(QRCodeSegmentation.Single)
    .ToByteArray();

// 2.0.0
var png = new QRCodeImageBuilder(text, QREccLevel.H, new QRCodeGeneratorOptions
{
    BoostEccLevel = true,
    Version = 5,   // for WithVersion(-1), leave unset
    QuietZoneSize = 2,
    EciMode = EciMode.Utf8,
    MaskPattern = 3,
    Segmentation = QRSegmentation.Single,
}).ToByteArray();
```

```csharp
// 1.x, Micro QR and rMQR
var micro = new MicroQRCodeImageBuilder(text).WithErrorCorrection(MicroQREccLevel.M).WithVersion(MicroQRVersion.M4);
var rmqr = new RmQRCodeImageBuilder(text).WithErrorCorrection(RmQREccLevel.H).WithVersion(RmQRVersion.R11x59);
var fitted = new RmQRCodeImageBuilder(text).WithHeight(RmQRHeight.H9).WithFitStrategy(RmQRFitStrategy.MinimizeWidth);

// 2.0.0
var micro = new MicroQRCodeImageBuilder(text, MicroQREccLevel.M, new MicroQRCodeGeneratorOptions { Version = MicroQRVersion.M4 });
var rmqr = new RmQRCodeImageBuilder(text, RmQREccLevel.H, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R11x59 });
var fitted = new RmQRCodeImageBuilder(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Height = RmQRHeight.H9, FitStrategy = RmQRFitStrategy.MinimizeWidth });
```

A builder created from a ready-made symbol, such as `new QRCodeImageBuilder(qr)`, has no encoding settings. 1.x ignored `WithErrorCorrection`, `WithEciMode` and `WithQuietZone` there. Delete those calls.

#### Static helpers

`GetPngBytes(text, ecc, size)` and `GetSvgString(text, ecc, size)` remain. Replace the others:

```csharp
// 1.x
byte[] jpeg = QRCodeImageBuilder.GetImageBytes(text, SKEncodedImageFormat.Jpeg, ECCLevel.M, size: 256, quality: 90);
QRCodeImageBuilder.SavePng(text, stream, ECCLevel.M, size: 256);
QRCodeImageBuilder.WritePng(text, bufferWriter, ECCLevel.M, size: 256);
QRCodeImageBuilder.WriteImage(text, bufferWriter, SKEncodedImageFormat.Webp, ECCLevel.M, size: 256, quality: 90);
QRCodeImageBuilder.SaveSvg(text, stream, ECCLevel.M, size: 256);
QRCodeImageBuilder.WriteSvg(text, bufferWriter, ECCLevel.M, size: 256);
byte[] svg = QRCodeImageBuilder.GetSvgBytes(text, ECCLevel.M, size: 256);
byte[] png = QRCodeImageBuilder.GetPngBytes(qrCodeData, size: 256);
string svgText = QRCodeImageBuilder.GetSvgString(qrCodeData, size: 256);
byte[] rmqr = RmQRCodeImageBuilder.GetPngBytes(rmQrCodeData, size: 256);

// 2.0.0. The default size is still 512
byte[] jpeg = new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).WithFormat(SKEncodedImageFormat.Jpeg, 90).ToByteArray();
new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).SaveTo(stream);
new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).SaveTo(bufferWriter);
new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).WithFormat(SKEncodedImageFormat.Webp, 90).SaveTo(bufferWriter);
new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).SaveToSvg(stream);
new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).SaveToSvg(bufferWriter);
byte[] svg = Encoding.UTF8.GetBytes(new QRCodeImageBuilder(text, QREccLevel.M).WithSize(256, 256).ToSvgString());
byte[] png = new QRCodeImageBuilder(qrCodeData).WithSize(256, 256).ToByteArray();
string svgText = new QRCodeImageBuilder(qrCodeData).WithSize(256, 256).ToSvgString();
byte[] rmqr = new RmQRCodeImageBuilder(rmQrCodeData).WithWidth(256).ToByteArray();
```

#### Buffer sizing

```csharp
// 1.x
var (bufferSize, qrSize, version) = QRCodeGenerator.GetRequiredBufferSize(text, ECCLevel.M, quietZoneSize: 2);

// 2.0.0. Pass the same options to both calls
var options = new QRCodeGeneratorOptions { QuietZoneSize = 2 };
if (!QRCodeGenerator.TryGetRequiredBufferSize(text, QREccLevel.M, out var size, options))
    return; // the content does not fit
var buffer = new byte[size.BufferSize];
var written = QRCodeGenerator.Create(text, QREccLevel.M, buffer, options);
var (bufferSize, qrSize, version) = (size.BufferSize, size.Size, size.Version);
```

`QRCodeCalculatedSize` has no public constructor, no `IsValid` and no deconstruction.

#### Canvas rendering

The `Render` extension methods on `SKCanvas` are removed. The colors of `SymbolRenderer.Render` are required.

```csharp
// 1.x
canvas.Render(data, width, height);

// 2.0.0. canvas.Render cleared the whole canvas. Leave out Clear to keep what is already drawn
canvas.Clear(SKColors.Transparent);
SymbolRenderer.Render(canvas, SKRect.Create(0, 0, width, height), data, SKColors.Black, SKColors.White);
```

```csharp
// 1.x: clearColor, codeColor, backgroundColor
canvas.Render(data, area, SKColors.Gray, SKColors.Navy, SKColors.White);

// 2.0.0
canvas.Clear(SKColors.Gray);
SymbolRenderer.Render(canvas, area, data, SKColors.Navy, SKColors.White);
```

```csharp
// 1.x
QRCodeRenderer.Render(canvas, area, data, null, null);

// 2.0.0
SymbolRenderer.Render(canvas, area, data, SKColors.Black, SKColors.White);
```

#### Icons

```csharp
// 1.x
var a = IconData.FromImage(bitmap, 15, 10);
var b = IconData.FromImageByModules(bitmap, 7, 2, 40);
var c = new IconData { Icon = shape, IconSizePercent = 15, IconBorderWidth = 10 };
var d = new IconData { Icon = shape, IconSizeModules = 7, IconBorderModules = 2, MaxCoreOccupancyPercent = 40 };
c.IconSizePercent = 20;

// 2.0.0
var a = IconData.FromImage(bitmap, IconSize.Percent(15, borderPixels: 10));
var b = IconData.FromImage(bitmap, IconSize.Modules(7, border: 2, maxCoreOccupancyPercent: 40));
var c = new IconData { Icon = shape, Size = IconSize.Percent(15, borderPixels: 10) };
var d = new IconData { Icon = shape, Size = IconSize.Modules(7, border: 2, maxCoreOccupancyPercent: 40) };
c = c with { Size = IconSize.Percent(20, borderPixels: 10) };
```

#### Colors

```csharp
// 1.x
builder.WithColors(codeColor: SKColors.Navy, backgroundColor: SKColors.White, clearColor: SKColors.Transparent);
builder.WithColors(codeColor: SKColors.Navy);

// 2.0.0
builder.WithColors(SKColors.Navy, SKColors.White).WithClearColor(SKColors.Transparent);
builder.WithCodeColor(SKColors.Navy);   // also WithBackgroundColor
```

#### GradientOptions

```csharp
// 1.x
SKColor[] colors = gradient.Colors;
var evenly = gradient.ColorPositions is null;
var recolored = gradient with { Colors = [SKColors.Red, SKColors.Blue] };

// 2.0.0
SKColor[] colors = gradient.Colors.ToArray();
var evenly = gradient.ColorPositions.IsEmpty;
var recolored = new GradientOptions([SKColors.Red, SKColors.Blue], gradient.Direction, gradient.ColorPositions);
```

`gradient with { Direction = ... }` still compiles.

#### Percentages

A percent is now a whole number, as an `int`. Multiply each 1.x fraction by 100.

```csharp
// 1.x
builder.WithModuleShape(CircleModuleShape.Default, sizePercent: 0.9f);
QRCodeRenderer.Render(canvas, area, data, SKColors.Black, SKColors.White, moduleShape: CircleModuleShape.Default, moduleSizePercent: 0.9f);
var module = new RoundedRectangleModuleShape(0.3f);
var finder = new RoundedRectangleFinderPatternShape(0.2f);
var circleFinder = new RoundedRectangleCircleFinderPatternShape(0.3f);

// 2.0.0
builder.WithModuleShape(CircleModuleShape.Default, moduleScalePercent: 90);
SymbolRenderer.Render(canvas, area, data, SKColors.Black, SKColors.White, moduleShape: CircleModuleShape.Default, moduleScalePercent: 90);
var module = new RoundedRectangleModuleShape(30);
var finder = new RoundedRectangleFinderPatternShape(20);
var circleFinder = new RoundedRectangleCircleFinderPatternShape(30);
```

A fraction such as `0.9f` no longer compiles, but a whole number still does. Search for these:

| 1.x | 2.0.0 without a change |
|---|---|
| `new RoundedRectangleModuleShape(1)`, also the two rounded finder pattern shapes | A radius of 1 %, not 100 %. Write `100` |
| `WithModuleShape(shape, 1)`, `Render(..., moduleShape, 1)` | `ArgumentOutOfRangeException`. Write `100` or leave the argument out |

#### Custom finder shapes

`Draw` draws the dark modules only. The overloads that took a background color or paint are removed, and `RequiresAntialiasing` is abstract.

```csharp
// 2.0.0
public sealed class SquareFinder : FinderPatternShape
{
    public override bool RequiresAntialiasing => false;

    public override void Draw(SKCanvas canvas, SKRect rect, SKPaint paint)
    {
        var w = rect.Width / 7f;
        var h = rect.Height / 7f;

        // EvenOdd leaves the light ring undrawn. No reader finds a symbol with a solid 7 x 7 square.
        using var builder = new SKPathBuilder { FillType = SKPathFillType.EvenOdd };
        builder.AddRect(rect);
        builder.AddRect(SKRect.Create(rect.Left + w, rect.Top + h, w * 5, h * 5));
        builder.AddRect(SKRect.Create(rect.Left + w * 2, rect.Top + h * 2, w * 3, h * 3));
        using var path = builder.Detach();
        canvas.DrawPath(path, paint);   // do not dispose paint. Restore any property you change
    }
}
```

#### Finder pattern positions

The coordinates now include the quiet zone, as in the indexer and `GetModuleRectangles`. In 1.x they did not.

```csharp
// 1.x: row and col exclude the quiet zone
int index = qr.GetFinderPatternIndex(row, col);   // 0 top left, 1 top right, 2 bottom left, -1 none
bool isFinder = qr.IsFinderPattern(row, col);

// 2.0.0: row and col include the quiet zone. Add the quiet zone size to each 1.x value
int index = FinderPatternIndex(qr, row, col);
bool isFinder = index >= 0;

static int FinderPatternIndex(QRCodeData qr, int row, int col)
{
    for (var i = 0; i < 3; i++)
    {
        var r = qr.GetFinderPatternRectangle(i);
        if (row >= r.Y && row < r.Y + r.Height && col >= r.X && col < r.X + r.Width)
            return i;
    }
    return -1;
}
```

#### Decoding an SKBitmap

```csharp
using FeatherQR;
using FeatherQR.SkiaSharp;

// C# 14 (the net10.0 default): the 1.x code compiles
QRCodeDecoder.TryDecode(bitmap, out var text, out var info);

// C# 13 or earlier (the net8.0 and net9.0 default). Also MicroQRCodeDecoderExtensions, RmQRCodeDecoderExtensions
QRCodeDecoderExtensions.TryDecode(bitmap, out text, out info);
```

### Behavior changes

These changes give no compiler error.

#### Image size and padding

Each module is now the same whole number of pixels. The image keeps its size, and the symbol is centered with padding around it. At 512 pixels, a Standard QR symbol keeps at least 67 % of the side.

```csharp
// Fill the image, as 1.x did
new QRCodeImageBuilder(text).WithSize(512, 512).WithFillCanvas();

// Choose the module size, and get an image with no padding
new QRCodeImageBuilder(text).WithModulePixelSize(8);

// Transparent padding, as 1.x had
new QRCodeImageBuilder(text).WithClearColor(SKColors.Transparent);
```

- The padding is the background color. The transparent padding of 1.x showed as black in JPEG.
- The clear color is also painted under the symbol, so it shows through a translucent background.
- When rMQR's height follows from a width, it rounds up, so some rMQR images are one pixel taller.

| 1.x | 2.0.0 |
|---|---|
| <img src="images/padding-transparent.jpg" width="240" alt="A QR code with black padding"/> | <img src="images/padding-background.jpg" width="240" alt="A QR code with white padding"/> |

A non-square canvas fits the symbol instead of stretching it. `SymbolRenderer.Render`, `GetFinderPatternRectangle` and `GetIconRectangles` fit the same way. `Render` paints the whole area with the background color, and does not round modules to whole pixels.

```csharp
// 1.x: stretched
QRCodeRenderer.Render(canvas, SKRect.Create(0, 0, 900, 450), data, SKColors.Black, SKColors.White);

// 2.0.0: stretched on purpose
canvas.Scale(2f, 1f);
SymbolRenderer.Render(canvas, SKRect.Create(0, 0, 450, 450), data, SKColors.Black, SKColors.White);
```

| 1.x | 2.0.0 |
|---|---|
| <img src="images/withsize-stretched.png" width="380" alt="A QR code stretched to 900x450"/> | <img src="images/withsize-fitted.png" width="380" alt="The same QR code fitted into 900x450"/> |
| `WithSize(900, 450)`: stretched | 429 × 429, centered |

#### Shapes, colors and icons

`WithModuleShape` no longer shapes the finder patterns. `WithFinderPatternShape` is now on all three builders.

```csharp
// 1.x: the finder patterns changed too
new QRCodeImageBuilder(text).WithModuleShape(CircleModuleShape.Default);

// 2.0.0
new QRCodeImageBuilder(text)
    .WithModuleShape(CircleModuleShape.Default)
    .WithFinderPatternShape(CircleFinderPatternShape.Default);
```

Finder shapes leave the light ring transparent. A styled SVG on a transparent or translucent background used to lose its finder patterns, and it now scans.

A `default` color is now transparent:

```csharp
// 1.x: black on white
QRCodeRenderer.Render(canvas, area, data, default, default);

// 2.0.0
SymbolRenderer.Render(canvas, area, data, SKColors.Black, SKColors.White);
```

A `null` shape throws:

```csharp
// 1.x
builder.WithModuleShape(shape);

// 2.0.0, where shape can be null
if (shape is not null)
    builder.WithModuleShape(shape);
```

An icon sized by percent throws if it spans more than 30 % of the symbol's side, quiet zone excluded. With a quiet zone of 4, a percentage up to 21 never throws.

```csharp
// 1.x: any size
var icon = IconData.FromImage(bitmap, 40);

// 2.0.0: raise the limit
var icon = IconData.FromImage(bitmap, IconSize.Percent(40, maxCoreOccupancyPercent: 100));
```

#### Encoding

The format of `GetRawData()` does not change, and symbols generated by 1.2.0 restore in 2.0.0. Data with invalid format information, such as from an empty `new QRCodeData(version, quietZoneSize)`, now throws `InvalidDataException`.

`Optimal` segmentation is the default. The symbol can be smaller, an rMQR symbol can get a different shape, and content that overflowed can now fit. To keep the output of the 1.x default, `Single`:

```csharp
QRCodeGenerator.Create(text, QREccLevel.M, new QRCodeGeneratorOptions { Segmentation = QRSegmentation.Single });
MicroQRCodeGenerator.Create(text, MicroQREccLevel.M, new MicroQRCodeGeneratorOptions { Segmentation = MicroQRSegmentation.Single });
RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Segmentation = RmQRSegmentation.Single });
new QRCodeImageBuilder(text, QREccLevel.M, new QRCodeGeneratorOptions { Segmentation = QRSegmentation.Single });
```

If your 1.x code set `QRCodeSegmentation.Optimal` with `BoostEccLevel = true`, the boost can now reach a higher ECC level, and no option brings back the 1.x level. The boost never changes the version.

A stored segmentation integer now reads as the other value:

| | 1.x | 2.0.0 |
|---|---|---|
| `Single` | 0 | 1 |
| `Optimal` | 1 | 0 |

Micro QR writes ISO-8859-1 text as UTF-8 when its ISO-8859-1 bytes would decode as UTF-8 or Shift_JIS. For example, 1.x wrote `Ã©` as bytes that decode as `é`. Such text needs more bytes and can stop fitting M4.

#### Decoding

Structured Append symbols, FNC1 symbols and Shift_JIS Byte segments under ECI 20 now decode:

```csharp
// 1.x: false with UnsupportedContent (FNC1 on rMQR: InvalidBitstream)
// 2.0.0: true. Code that sends those statuses to another reader no longer gets these symbols
QRCodeDecoder.TryDecode(data, out var text, out var info);
var isPart = !info.StructuredAppend.IsEmpty;
var isFnc1 = info.Fnc1 != Fnc1Mode.None;
```

A Byte segment with no ECI header can decode as Japanese, if its bytes are well-formed Shift_JIS and not valid UTF-8. 1.x read such bytes as ISO-8859-1. Windows-1252 text with a typographic apostrophe (`l’option`) can read as Japanese or fail with `UnmappedCharacter`. To choose the encoding yourself:

```csharp
// The bytes C4 D6 DC with no ECI header. 1.x: "ÄÖÜ"
QRCodeDecoder.TryDecode(data, out var text);   // 2.0.0: "ﾄﾖﾜ"

// 2.0.0
QRCodeDecoder.TryDecodeBytes(data, out var bytes, out var info);
if (info.EciAssignment is null)
    text = Encoding.GetEncoding("ISO-8859-1").GetString(bytes);   // "ÄÖÜ"
```

When a matrix `TryDecode` returns `false`, `charsWritten` is 0. 1.x reported the characters read before the failure. If the buffer is too small, resize it and decode again:

```csharp
if (!QRCodeDecoder.TryDecode(modules, size, buffer, out var written, out var info)
    && info.Status == DecodeStatus.DestinationTooSmall)
{
    buffer = new char[QRCodeDecoder.GetMaxDecodedLength(info.Version)];
    QRCodeDecoder.TryDecode(modules, size, buffer, out written, out info);
}
```

#### Exceptions

A builder encodes in its constructor. Move the constructor into the `try`:

```csharp
// 1.x
var builder = new QRCodeImageBuilder(text);
try { return builder.ToByteArray(); }
catch (InvalidOperationException) { return null; }   // does not fit

// 2.0.0
try { return new QRCodeImageBuilder(text).ToByteArray(); }
catch (ArgumentException) { return null; }           // does not fit
```

| Case | 1.x | 2.0.0 |
|---|---|---|
| Standard QR content that does not fit version 40 | `InvalidOperationException` | `ArgumentException` |
| Standard QR content that does not fit the `requestedVersion` argument | `ArgumentOutOfRangeException` | `ArgumentException` |
| Standard QR, `EciMode.Iso8859_1` with a character above U+00FF | Wrote a look-alike, `?` or the low byte | `ArgumentException`. Use `EciMode.Utf8` or `EciMode.Default` |
| Standard QR, an undefined ECC level | `ArgumentException` | `ArgumentOutOfRangeException` |
| Standard QR, a quiet zone above 10,000 modules | Accepted | `ArgumentOutOfRangeException` |
| `new QRCodeImageBuilder("")` or `(" ")`, also Micro QR and rMQR | `ArgumentException` | Encodes it. Check for empty input yourself |
| `new QRCodeImageBuilder((string)null)`, also Micro QR and rMQR | `ArgumentException` | `ArgumentNullException` |
| A canvas under one pixel per module, without `WithFillCanvas()` | Drew an image | `InvalidOperationException` |
| A percent icon over the limit | Drew an image | `InvalidOperationException` |
| `WithModuleShape(null)`, `WithFinderPatternShape(null)` | Default shape | `ArgumentNullException` |
| `Render` with `moduleScalePercent` below 50. In 1.x, `moduleSizePercent` from 0 up to but not including 0.5, or `NaN` | Accepted | `ArgumentOutOfRangeException` |
| An inverted area. To mirror: `canvas.Translate(area.Left + area.Right, 0); canvas.Scale(-1f, 1f);` | Drew a mirrored symbol | `ArgumentException` |
| A data type restored from bytes whose format information no generator writes | Accepted | `InvalidDataException` |
| `GetRawData` with a `null` writer, `Render` with a `null` canvas | `NullReferenceException` | `ArgumentNullException` |
| `new GradientOptions(null)` | `ArgumentNullException` | `ArgumentException` |
| `GradientOptions` with an undefined direction, also set through `with` | `ArgumentOutOfRangeException` when drawn | `ArgumentOutOfRangeException` when created |
| `GradientOptions` with a color position outside 0.0 to 1.0, or `NaN` | Accepted | `ArgumentOutOfRangeException` |
| `GradientOptions` with a color position below the one before it | Accepted | `ArgumentException` |
| `ImageTextIconShape` with an undefined `SKTextAlign` or `TextVerticalAlignment` | Accepted | `ArgumentOutOfRangeException` |
| `new QRCodeData((byte[])null, quietZoneSize)`, also Micro QR and rMQR | `InvalidDataException` | `ArgumentNullException` |

### New in 2.0.0

No migration needed: [plain images without SkiaSharp](../README.md#plain-images-with-featherqr), [binary data](../README.md#binary-data), [async and stream I/O](../README.md#async-and-stream-io), [several symbols in one image](../README.md#several-symbols-in-one-image), [faster reads for camera frames](../README.md#faster-reads-for-camera-frames), [Kanji mode](../README.md#kanji-mode-for-japanese-text), [Structured Append](../README.md#structured-append-one-message-across-several-symbols) and [GS1 data](../README.md#gs1-data).

### Upgrading from a 2.0.0 prerelease

1. Update all FeatherQR packages together and recompile. A binary compiled against a prerelease can throw `TypeLoadException` or `MissingMethodException` on 2.0.0. A binary from preview.5 or earlier can also pass `Single` and `Optimal` as each other's values, with no error.
2. Fix the [compile errors](#compile-errors) and the rows below from your prerelease on.
3. Read the [behavior changes](#behavior-changes). `Optimal` is the default from preview.6, and whole-pixel modules from preview.9.
4. With `BoostEccLevel = true` and `QRSegmentation.Optimal`, the boost can reach a higher ECC level than in the prereleases. The version and the symbol size do not change.
5. In FeatherQR.Gs1, `TryGetRequiredBufferSizeGs1` and `TryGetRequiredBufferSizeGs1DigitalLink` throw the same `Gs1FormatException` as `CreateGs1` and `CreateGs1DigitalLink` for data that is not valid GS1 data, or that a Digital Link URI cannot carry. `false` now means only that the data does not fit. To test the data without an exception, call `Gs1ElementString.TryFromHri`, `TryValidate` or `TryToDigitalLink` first.
6. In FeatherQR.Gs1, `CreateGs1` and `TryGetRequiredBufferSizeGs1` throw `ArgumentException` for an `EciMode` other than the default. The prereleases wrote an ECI header, which a GS1 QR Code does not carry. `CreateGs1DigitalLink` still accepts an `EciMode`.
7. Replace a bare `default` or `new()` argument with a named value, because it can now select another overload with no error:
   - Third argument of `Create` with bytes, on `QRCodeGenerator` and `RmQRCodeGenerator`: it now selects the options, not the destination. Pass `QRCodeGeneratorOptions.Default` or `RmQRCodeGeneratorOptions.Default`.
   - Fourth argument of `DecodeImageSymbols` and `DecodeImageSymbolsBytes`, on every decoder: followed by a token or another `default`, it now selects the options, not the destination. On C# 12 or earlier, such as in Unity, with nothing after it, it now selects the destination and returns 0. Pass `ImageDecodeOptions.Default`.

| Up to | Prerelease | 2.0.0 |
|---|---|---|
| rc.2 | `QRCodeDecoder.DecodeImageSymbols(luminance, width, height, token)`, also `DecodeImageSymbolsBytes`, Micro QR, rMQR and `SymbolDecoder` | `DecodeImageSymbols(luminance, width, height, cancellationToken: token)`. The [decode options](../README.md#faster-reads-for-camera-frames) come before the token |
| rc.2 | `QRCodeDecoder.DecodeImageSymbols(luminance, width, height, destination, token)`, also `DecodeImageSymbolsBytes`, Micro QR, rMQR and `SymbolDecoder` | `DecodeImageSymbols(luminance, width, height, destination, cancellationToken: token)` |
| rc.2 | `QRCodeDecoder.DecodeAsync(stream, token)`, also `DecodeSymbolsAsync`, Micro QR, rMQR and `SymbolDecoder` | `DecodeAsync(stream, cancellationToken: token)` |
| rc.2 | `QRCodeDecoder.DecodeAsync(stream, limits, token)`, also `DecodeSymbolsAsync`, Micro QR, rMQR and `SymbolDecoder` | `DecodeAsync(stream, limits, cancellationToken: token)`. Leaving out `limits` reads under the default limits |
| rc.2 | An image read passed as a method group, such as `QRCodeDecoder.DecodeImageSymbols` or `bitmaps.Select(QRCodeDecoder.DecodeSymbols)`. Also the other luminance, `SKBitmap` and stream reads, Micro QR, rMQR and `SymbolDecoder` | A lambda, such as `(l, w, h, d, t) => QRCodeDecoder.DecodeImageSymbols(l, w, h, d, cancellationToken: t)` or `b => QRCodeDecoder.DecodeSymbols(b)` |
| rc.2 | An image read in an expression tree, such as `s => QRCodeDecoderExtensions.Decode(s)` on C# 13 or earlier. Also the other luminance, `SKBitmap` and stream reads, Micro QR, rMQR and `SymbolDecoder` | Every argument in order, such as `s => QRCodeDecoderExtensions.Decode(s, null, ImageDecodeOptions.Default)` |
| rc.2 | `SymbolRenderer.GetFinderPatternRect(data, i, area)`. Up to preview.9: `patternIndex:` and `renderArea:` | `SymbolRenderer.GetFinderPatternRectangle(data, area, i)` |
| rc.2 | `SymbolRenderer.GetIconRects(data, area, icon)` | `SymbolRenderer.GetIconRectangles(data, area, icon)` |
| rc.2 | `WithModuleShape(shape, 0.8f)`, `SymbolRenderer.Render(..., moduleSizePercent: 0.8f)` | `WithModuleShape(shape, 80)`, `SymbolRenderer.Render(..., moduleScalePercent: 80)`. See [Percentages](#percentages) |
| rc.2 | `new RoundedRectangleModuleShape(0.3f)`, also `RoundedRectangleFinderPatternShape` and `RoundedRectangleCircleFinderPatternShape` | `new RoundedRectangleModuleShape(30)`. `new RoundedRectangleModuleShape(1)` still compiles and now means 1 %, not 100 % |
| preview.9 | `QRCodeGenerator.Create(textSpan: text, ...)` | `QRCodeGenerator.Create(text: text, ...)` |
| preview.9 | `new QRCodeData(rawDataSpan: bytes, ...)` | `new QRCodeData(rawData: bytes, ...)` |
| preview.9 | `new QRCodeImageBuilder(content: text)`, `GetPngBytes(content: text)`, `GetSvgString(content: text)`, also Micro QR and rMQR | `text: text` |
| preview.9 | `new QRCodeImageBuilder(qrCodeData: qr)`, `new MicroQRCodeImageBuilder(microQrCodeData: qr)`, `new RmQRCodeImageBuilder(rmQrCodeData: qr)` | `data: qr` |
| preview.9 | `QRCodeImageBuilder.SavePngAsync(text, stream, ecc, 256, token)` | `new QRCodeImageBuilder(text, ecc).WithSize(256, 256).SaveToAsync(stream, token)` |
| preview.9 | `QRCodeImageBuilder.SaveSvgAsync(text, stream, ecc, 256, token)` | `new QRCodeImageBuilder(text, ecc).WithSize(256, 256).SaveToSvgAsync(stream, token)` |
| preview.9 | `WithModuleStyle(ModuleStyle.Circle, scalePercent: 80)` | `WithModuleShape(CircleModuleShape.Default, 80)` |
| preview.9 | `WithModuleStyle(ModuleStyle.RoundedSquare, cornerRadiusPercent: 30)` | `WithModuleShape(new RoundedRectangleModuleShape(30))` |
| preview.9 | `WithFinderPatternStyle(FinderPatternStyle.Circle)` | `WithFinderPatternShape(CircleFinderPatternShape.Default)` |
| preview.9 | `WithFinderPatternStyle(FinderPatternStyle.RoundedSquare, 30)` | `WithFinderPatternShape(new RoundedRectangleFinderPatternShape(30))` |
| preview.9 | `WithFinderPatternStyle(FinderPatternStyle.RoundedSquareCircle, 30)` | `WithFinderPatternShape(new RoundedRectangleCircleFinderPatternShape(30))` |
| preview.8 | `QRCodeImageDecoder`, `MicroQRCodeImageDecoder`, `RmQRCodeImageDecoder`, `SymbolImageDecoder` | `QRCodeDecoderExtensions`, `MicroQRCodeDecoderExtensions`, `RmQRCodeDecoderExtensions`, `SymbolDecoderExtensions` |
| preview.5 | `new QRCodeGeneratorOptions(quietZoneSize: 2)` | `new QRCodeGeneratorOptions { QuietZoneSize = 2 }` |

## 1.2.0

Additive, except for one decoder behavior change.

### Kanji mode decoding

The decoders read Kanji mode segments. A symbol with a Kanji segment used to fail with `UnsupportedContent`. If your code sends that status to another reader, these symbols no longer reach it.

- The mapping is JIS X 0208, not CP932. Seven characters differ from a CP932 reader: the reverse solidus, wave dash, double vertical line, minus sign, cent, pound and not signs.
- A character that exists only in CP932, such as a circled digit, fails the symbol with the new `UnmappedCharacter` status.
- Shift_JIS Byte segments under ECI 20 still fail with `UnsupportedContent`. 2.0.0 decodes them.

### Try-only buffer sizing

`GetRequiredBufferSize` is `[Obsolete]` on `QRCodeGenerator` and `MicroQRCodeGenerator`. Use `TryGetRequiredBufferSize` on all three generators.

```csharp
// before
var size = MicroQRCodeGenerator.GetRequiredBufferSize(userInput, MicroQREccLevel.L, quietZoneSize: 2);

// after
if (!MicroQRCodeGenerator.TryGetRequiredBufferSize(userInput, MicroQREccLevel.L, out var size, new MicroQRCodeGeneratorOptions { QuietZoneSize = 2 }))
    return "Content does not fit a Micro QR symbol.";
```

- `false` means only that the content does not fit. Invalid arguments still throw.
- Pass the same `Segmentation` that you encode with. The two modes can select different versions.

### Options overloads

`QRCodeGenerator` and `MicroQRCodeGenerator` have overloads that take an options struct. The parameter list overloads do not change. New options are added only to the struct.

```csharp
var data = QRCodeGenerator.CreateQrCode("https://example.com", ECCLevel.M, new QRCodeGeneratorOptions
{
    EciMode = EciMode.Utf8,
    QuietZoneSize = 0,
});
```

- `CreateQrCode(text, ecc, default)` now binds to the options overload. The symbol is the same.
- The options parameter has no default value on these two generators. Pass `QRCodeGeneratorOptions.Default` explicitly.
- `Version` is a range: `Version = 15`, `Version = new(10, 20)` (both ends inclusive) or `QRCodeVersionRange.AtLeast(10)`. `-1` is not accepted. Leave `Version` unset for automatic selection.
- A pinned version that is too small throws `ArgumentException`. This applies to the options overloads and to the image builders' `WithVersion(n)`.
- `BoostEccLevel` raises the ECC level as far as the chosen version allows. `MaskPattern` pins the mask. Both are off by default and change nothing until you set them.

### rMQR

rMQR is new. Its generator takes only an options struct, and the options parameter is optional. rMQR has no version range: use `Height` and `FitStrategy`.

```csharp
var data = RmQRCodeGenerator.CreateRmQRCode("https://example.com", RmQREccLevel.M, new RmQRCodeGeneratorOptions
{
    Height = RmQRHeight.H9,
});
```

### Other changes

- `Segmentation = Optimal` on all three generators splits mixed content into the cheapest runs. It is opt-in in 1.2.0.
- `Compression` is `[Obsolete]`. No API used it.
- `EciModeExtensions` is internal. It had no public members.
- XML documentation ships in the package.

## 1.1.0

`QRCodeImageBuilder` and `MicroQRCodeImageBuilder` derive from `QRCodeImageBuilderBase<TSelf>`, which holds the shared options and the output methods.

- Source compatible. Fluent chains compile unchanged.
- Binary breaking. Recompile assemblies built against an older version.
- `WithQuietZone()` without an argument no longer compiles. Remove the call, because the default is the same.

## 1.0.0

The `QrCode` class is removed. Use `QRCodeImageBuilder`.

`QrCode.GenerateImage()` used `ECCLevel.L` by default. `QRCodeImageBuilder` uses `ECCLevel.M`. To keep L, call `WithErrorCorrection(ECCLevel.L)` or pass `ECCLevel.L` to the static methods.

### SkiaSharp 4

1.x and `FeatherQR.SkiaSharp` need SkiaSharp 4.148.0 or later. 0.12.0 needed 3.119.1. Skip this section when you move to `FeatherQR` alone. If your project references `SkiaSharp` or a `SkiaSharp.NativeAssets.*` package, set all of them to the same version, 4.148.0 or later:

```diff
-<PackageReference Include="SkiaSharp.NativeAssets.Linux" Version="3.119.1" />
+<PackageReference Include="SkiaSharp.NativeAssets.Linux" Version="4.148.0" />
```

With an older native asset package the project builds, but the first use of SkiaSharp throws `The version of the native libSkiaSharp library (...) is incompatible with this version of SkiaSharp.` Avalonia 12 brings an older one by itself. See [Avalonia](../README.md#avalonia) in the README.

### Write to a stream

```csharp
// before
var qrCode = new QrCode(content, new Vector2Slim(256, 256), SKEncodedImageFormat.Png);
using var stream = File.OpenWrite(path);
qrCode.GenerateImage(stream);

// after
using var stream = File.OpenWrite(path);
QRCodeImageBuilder.SavePng(content, stream, ECCLevel.L, size: 256);

// after, with the builder
new QRCodeImageBuilder(content)
    .WithErrorCorrection(ECCLevel.L)
    .WithSize(256, 256)
    .SaveTo(stream);
```

### Format and quality

```csharp
// before
var qrCode = new QrCode(content, new Vector2Slim(512, 512), SKEncodedImageFormat.Jpeg, quality: 90);
qrCode.GenerateImage(stream);

// after
new QRCodeImageBuilder(content)
    .WithSize(512, 512)
    .WithFormat(SKEncodedImageFormat.Jpeg, quality: 90)
    .SaveTo(stream);
```

### Get bytes

```csharp
var bytes = QRCodeImageBuilder.GetPngBytes(content, ECCLevel.L, size: 256);
var jpeg = QRCodeImageBuilder.GetImageBytes(content, SKEncodedImageFormat.Jpeg, ECCLevel.L, size: 256);
```

### Stream position

`QrCode.GenerateImage()` rewound a seekable stream before writing. `QRCodeImageBuilder` does not. Rewind it yourself:

```csharp
if (stream.CanSeek)
    stream.Seek(0, SeekOrigin.Begin);

QRCodeImageBuilder.SavePng(content, stream, size: 256);
```

### Draw on a base image

`QrCode` could draw onto an existing image. Use a SkiaSharp canvas:

```csharp
using var baseBitmap = SKBitmap.Decode(baseImageBytes);
using var surface = SKSurface.Create(new SKImageInfo(canvasWidth, canvasHeight));
var canvas = surface.Canvas;
canvas.DrawBitmap(baseBitmap, 0, 0);

using (var qrBitmap = new QRCodeImageBuilder(content).WithSize(qrWidth, qrHeight).ToBitmap())
{
    canvas.DrawBitmap(qrBitmap, x, y);
}

using var image = surface.Snapshot();
using var data = image.Encode(SKEncodedImageFormat.Png, 100);
using var output = File.OpenWrite(path);
data.SaveTo(output);
```

## 0.11.0

`IconData.Icon` takes an `IconShape` instead of an `SKBitmap`. Icons can show an image, or an image with text. See [Release 0.11.0](https://github.com/guitarrapc/FeatherQR/releases/tag/0.11.0).

```csharp
using var bitmap = SKBitmap.Decode(File.ReadAllBytes(iconPath));

// before
var icon = new IconData { Icon = bitmap, IconSizePercent = 15, IconBorderWidth = 10 };

// after
var fromImage = IconData.FromImage(bitmap, iconSizePercent: 15, iconBorderWidth: 10);
var image = new IconData { Icon = new ImageIconShape(bitmap), IconSizePercent = 15, IconBorderWidth = 10 };
var imageAndText = new IconData { Icon = new ImageTextIconShape(bitmap, "Text", SKColors.Black, font), IconSizePercent = 15, IconBorderWidth = 10 };
```

## 0.9.0

See [Release 0.9.0](https://github.com/guitarrapc/FeatherQR/releases/tag/0.9.0).

- `QrCode` is `[Obsolete]`. Use `QRCodeImageBuilder` ([1.0.0](#100) shows the replacements).
- `QRCodeData` and `QRCodeRenderer` are no longer `IDisposable`, and `QRCodeRenderer.Render` is static.
- `IconData` is in the `SkiaSharp.QrCode.Image` namespace.

```csharp
// before
using var qrCodeData = QRCodeGenerator.CreateQrCode("Hello", ECCLevel.L);
using var renderer = new QRCodeRenderer();
renderer.Render(...);

// after
var qrCodeData = QRCodeGenerator.CreateQrCode("Hello", ECCLevel.L);
QRCodeRenderer.Render(...);
```

These features are removed:

- `forceUtf8`. The library selects UTF-8 when the text needs it.
- ISO-8859-2 and Kanji encoding. Use UTF-8. Kanji segments from other encoders decode from 1.2.0.
- Compression. Compress the bytes yourself:

```csharp
var qrCodeData = QRCodeGenerator.CreateQrCode("Hello", ECCLevel.L);
var compressed = Compress(qrCodeData.GetRawData());   // any compressor

var restored = new QRCodeData(Decompress(compressed), 4);
```
