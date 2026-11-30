#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0
#:project ../../src/FeatherQR.SkiaSharp/FeatherQR.SkiaSharp.csproj
using SkiaSharp;
using FeatherQR;
using FeatherQR.SkiaSharp;

// Verification sample for WithModulePixelSize (+ optional WithSize canvas pad):
// - A fixed image size the symbol fills (WithFillCanvas) can produce fractional module pixels.
// - Fixed module pixel size keeps each module aligned to exact pixels across versions.
// - Module + larger WithSize centers content and pads with clearColor.
// - Module-based icon sizing keeps logo body/border aligned to the same grid.

const string content = "HELLO-294";
const int fixedImageSize = 512;
const int modulePixelSize = 12;
const int paddedCanvasSize = 512;
var outputDirectory = Path.Combine(Environment.CurrentDirectory, "samples", "Dotfiles", "output", "module-pixel-size");
Directory.CreateDirectory(outputDirectory);
using var logo = SKBitmap.Decode(File.ReadAllBytes("samples/ConsoleApp/samples/instarich-logo.png"));
const int iconSizeModules = 5;
const int iconBorderModules = 1;
var icon = IconData.FromImage(logo, IconSize.Modules(iconSizeModules, border: iconBorderModules, maxCoreOccupancyPercent: 40));

var scenarios = new (int Version, int QuietZone)[]
{
    (1, 4),
    (10, 4),
    (20, 4),
};

foreach (var (version, quietZone) in scenarios)
{
    var qrData = QRCodeGenerator.Create(content, QREccLevel.H, new QRCodeGeneratorOptions { Version = version, QuietZoneSize = quietZone });
    var contentSide = qrData.Size * modulePixelSize;

    using var fixedSizeBitmap = new QRCodeImageBuilder(qrData)
        .WithSize(fixedImageSize, fixedImageSize)
        .WithFillCanvas()
        .WithColors(SKColors.Black, SKColors.White)
        .WithModuleShape(CircleModuleShape.Default, 0.92f)
        .WithFinderPatternShape(RoundedRectangleCircleFinderPatternShape.Default)
        .WithIcon(icon)
        .ToBitmap();

    using var modulePixelBitmap = new QRCodeImageBuilder(qrData)
        .WithModulePixelSize(modulePixelSize)
        .WithColors(SKColors.Black, SKColors.White)
        .WithModuleShape(CircleModuleShape.Default, 0.92f)
        .WithFinderPatternShape(RoundedRectangleCircleFinderPatternShape.Default)
        .WithIcon(icon)
        .ToBitmap();

    SaveBitmap(fixedSizeBitmap, Path.Combine(outputDirectory, $"v{version}_fixed-size_{fixedImageSize}.png"));
    SaveBitmap(modulePixelBitmap, Path.Combine(outputDirectory, $"v{version}_module-pixel-{modulePixelSize}.png"));

    Console.WriteLine($"Version v{version} (matrix size: {qrData.Size} modules)");
    Console.WriteLine($"  fixed-size filled  : {fixedImageSize}x{fixedImageSize}, effective module px = {(float)fixedImageSize / qrData.Size:F4}");
    Console.WriteLine($"  with-module-pixel  : {contentSide}x{contentSide}, module px = {modulePixelSize}");

    if (paddedCanvasSize >= contentSide)
    {
        using var paddedBitmap = new QRCodeImageBuilder(qrData)
            .WithModulePixelSize(modulePixelSize)
            .WithSize(paddedCanvasSize, paddedCanvasSize)
            .WithColors(SKColors.Black, SKColors.White).WithClearColor(SKColors.Transparent)
            .WithModuleShape(CircleModuleShape.Default, 0.92f)
            .WithFinderPatternShape(RoundedRectangleCircleFinderPatternShape.Default)
            .WithIcon(icon)
            .ToBitmap();

        SaveBitmap(paddedBitmap, Path.Combine(outputDirectory, $"v{version}_module-pixel-{modulePixelSize}_pad-{paddedCanvasSize}.png"));
        Console.WriteLine($"  module+canvas-pad  : {paddedCanvasSize}x{paddedCanvasSize}, content = {contentSide}x{contentSide}");
    }
    else
    {
        Console.WriteLine($"  module+canvas-pad  : skipped ({paddedCanvasSize} < content {contentSide})");
    }

    var iconTotalModules = iconSizeModules + (iconBorderModules * 2);
    Console.WriteLine($"  icon               : body={iconSizeModules} modules, border={iconBorderModules} modules, total={iconTotalModules} modules");
    Console.WriteLine();
}

Console.WriteLine($"Saved comparison images to: {outputDirectory}");

static void SaveBitmap(SKBitmap bitmap, string outputPath)
{
    using var image = SKImage.FromBitmap(bitmap);
    using var data = image.Encode(SKEncodedImageFormat.Png, 100);
    using var stream = File.Open(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);
    data.SaveTo(stream);
}
