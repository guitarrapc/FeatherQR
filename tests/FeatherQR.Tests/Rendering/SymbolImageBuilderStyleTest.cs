using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The core's styles against the builders' shape classes. A style in the core's whole percents draws what the matching shape class draws,
/// so a look chosen in <see cref="SymbolImageOptions"/> has one spelling in a builder.
/// </summary>
public class SymbolImageBuilderStyleTest
{
    private const string Content = "https://github.com/guitarrapc/FeatherQR";

    /// <summary>
    /// The core's rounded finder patterns are the builders' shape. At 40 pixels a module no pixel of the finder box is clearly dark in one
    /// package and clearly light in the other. The two anti-alias their edges apart, so only pixels past a quarter from either end count,
    /// and inner squares rounded by a share of their own sides instead give such pixels at the inner corners.
    /// </summary>
    [Test]
    [Arguments(FinderPatternStyle.RoundedSquare, 20)]
    [Arguments(FinderPatternStyle.RoundedSquare, 30)]
    [Arguments(FinderPatternStyle.RoundedSquareCircle, 30)]
    public async Task RoundedFinders_AreTheBuildersShape(FinderPatternStyle style, int cornerRadiusPercent)
    {
        const int pixels = 40;
        var qr = QRCodeGenerator.Create(Content, QREccLevel.M);
        var options = new SymbolImageOptions { ModulePixelSize = pixels, FinderPatternStyle = style, FinderPatternCornerRadiusPercent = cornerRadiusPercent };
        var core = new byte[SymbolImageWriter.GetPixelBufferSize(qr, PixelLayout.Gray8, options)];
        SymbolImageWriter.TryWritePixels(qr, core, PixelLayout.Gray8, premultipliedAlpha: false, out var width, out var height, options);
        using var skia = new QRCodeImageBuilder(qr).WithModulePixelSize(pixels).WithFinderPatternShape(FinderShape(style, cornerRadiusPercent)).ToBitmap();
        await Assert.That((skia.Width, skia.Height)).IsEqualTo((width, height));

        var origin = (qr.Size - (17 + 4 * qr.Version)) / 2 * pixels;
        var differing = 0;
        for (var y = origin; y < origin + 7 * pixels; y++)
            for (var x = origin; x < origin + 7 * pixels; x++)
            {
                int a = core[y * width + x], b = skia.GetPixel(x, y).Red;
                if ((a < 64 && b > 192) || (a > 192 && b < 64))
                    differing++;
            }
        await Assert.That(differing).IsEqualTo(0);
    }

    /// <summary>
    /// A style with one radius for the modules and another for the finder patterns moves between the packages: rounded modules at 30 percent
    /// with rounded finder patterns at 20 percent, the rendering package's shape class defaults, are one shape in both, held as above over the whole image.
    /// </summary>
    [Test]
    [Arguments(FinderPatternStyle.RoundedSquare, 30, 20)]
    [Arguments(FinderPatternStyle.RoundedSquareCircle, 15, 45)]
    public async Task TwoRadii_AreTheBuildersShape(FinderPatternStyle finderStyle, int moduleRadius, int finderRadius)
    {
        const int pixels = 40;
        var qr = QRCodeGenerator.Create(Content, QREccLevel.M);
        var options = new SymbolImageOptions
        {
            ModulePixelSize = pixels,
            ModuleStyle = ModuleStyle.RoundedSquare,
            ModuleCornerRadiusPercent = moduleRadius,
            FinderPatternStyle = finderStyle,
            FinderPatternCornerRadiusPercent = finderRadius,
        };
        var core = new byte[SymbolImageWriter.GetPixelBufferSize(qr, PixelLayout.Gray8, options)];
        SymbolImageWriter.TryWritePixels(qr, core, PixelLayout.Gray8, premultipliedAlpha: false, out var width, out var height, options);
        using var skia = new QRCodeImageBuilder(qr).WithModulePixelSize(pixels)
            .WithModuleShape(new RoundedRectangleModuleShape(moduleRadius / 100f))
            .WithFinderPatternShape(FinderShape(finderStyle, finderRadius))
            .ToBitmap();
        await Assert.That((skia.Width, skia.Height)).IsEqualTo((width, height));

        var differing = 0;
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                int a = core[y * width + x], b = skia.GetPixel(x, y).Red;
                if ((a < 64 && b > 192) || (a > 192 && b < 64))
                    differing++;
            }
        await Assert.That(differing).IsEqualTo(0);
    }

    private static FinderPatternShape FinderShape(FinderPatternStyle style, int cornerRadiusPercent) => style switch
    {
        FinderPatternStyle.RoundedSquare => new RoundedRectangleFinderPatternShape(cornerRadiusPercent / 100f),
        FinderPatternStyle.RoundedSquareCircle => new RoundedRectangleCircleFinderPatternShape(cornerRadiusPercent / 100f),
        _ => throw new ArgumentOutOfRangeException(nameof(style)),
    };
}
