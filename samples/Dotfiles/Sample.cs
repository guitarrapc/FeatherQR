#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0
#:project ../../src/FeatherQR.SkiaSharp/FeatherQR.SkiaSharp.csproj
using SkiaSharp;
using FeatherQR;
using FeatherQR.SkiaSharp;

// The header the samples in this folder start with. Copy this file to start a new one.

var data = QRCodeGenerator.Create("https://github.com/guitarrapc/FeatherQR", QREccLevel.M);
using var bitmap = new QRCodeImageBuilder(data).WithColors(SKColors.Black, SKColors.White).ToBitmap();
Console.WriteLine($"{data.Size}x{data.Size} modules, {bitmap.Width}x{bitmap.Height} pixels");
