using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// <see cref="IconSize"/> is one value in one of two units, so an <see cref="IconData"/> has no setting that another setting switches off.
/// A value out of range is refused where it is written, not when the icon is drawn.
/// </summary>
public class IconSizeTest
{
    [Test]
    [Arguments(0, 1, 30, "size")]
    [Arguments(-1, 1, 30, "size")]
    [Arguments(5, -1, 30, "border")]
    [Arguments(5, 1, 0, "maxCoreOccupancyPercent")]
    [Arguments(5, 1, 101, "maxCoreOccupancyPercent")]
    public async Task Modules_OutOfRange_ThrowsNamingTheArgument(int size, int border, int maxCoreOccupancyPercent, string parameter)
    {
        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => IconSize.Modules(size, border, maxCoreOccupancyPercent));
        await Assert.That(thrown.ParamName).IsEqualTo(parameter);
    }

    [Test]
    [Arguments(0, 2, 30, "sizePercent")]
    [Arguments(101, 2, 30, "sizePercent")]
    [Arguments(10, -1, 30, "borderPixels")]
    [Arguments(10, 2, 0, "maxCoreOccupancyPercent")]
    [Arguments(10, 2, 101, "maxCoreOccupancyPercent")]
    public async Task Percent_OutOfRange_ThrowsNamingTheArgument(int sizePercent, int borderPixels, int maxCoreOccupancyPercent, string parameter)
    {
        var thrown = Assert.Throws<ArgumentOutOfRangeException>(() => IconSize.Percent(sizePercent, borderPixels, maxCoreOccupancyPercent));
        await Assert.That(thrown.ParamName).IsEqualTo(parameter);
    }

    /// <summary>The edges of each range are in.</summary>
    [Test]
    public async Task EdgesOfEachRange_AreTaken()
    {
        await Assert.That(() => IconSize.Modules(1, 0, 1)).ThrowsNothing();
        await Assert.That(() => IconSize.Modules(int.MaxValue, int.MaxValue, 100)).ThrowsNothing();
        await Assert.That(() => IconSize.Percent(1, 0, 1)).ThrowsNothing();
        await Assert.That(() => IconSize.Percent(100, int.MaxValue, 100)).ThrowsNothing();
    }

    /// <summary>
    /// An icon that names no size is 10 percent of the symbol with a 2 pixel border, held to 30 percent of the core, and so is the value no one built.
    /// </summary>
    [Test]
    public async Task Default_IsTenPercentWithATwoPixelBorder()
    {
        using var logo = new SKBitmap(8, 8);

        await Assert.That(default(IconSize)).IsEqualTo(IconSize.Percent(10, 2, 30));
        await Assert.That(IconSize.Percent()).IsEqualTo(IconSize.Percent(10, 2));
        await Assert.That(new IconData { Icon = new ImageIconShape(logo) }.Size).IsEqualTo(IconSize.Percent(10, 2));
    }

    [Test]
    public async Task Modules_Defaults_AreABorderOfOneAndThirtyPercent()
    {
        await Assert.That(IconSize.Modules(7)).IsEqualTo(IconSize.Modules(7, 1, 30));
    }

    /// <summary>Each argument takes part in equality, and the unit does too when the numbers agree.</summary>
    [Test]
    public async Task Equality_ComparesEveryValueAndTheUnit()
    {
        await Assert.That(IconSize.Modules(7, 2, 40) == IconSize.Modules(7, 2, 40)).IsTrue();
        await Assert.That(IconSize.Modules(7, 2, 40) != IconSize.Modules(8, 2, 40)).IsTrue();
        await Assert.That(IconSize.Modules(7, 2, 40) != IconSize.Modules(7, 3, 40)).IsTrue();
        await Assert.That(IconSize.Modules(7, 2, 40) != IconSize.Modules(7, 2, 41)).IsTrue();
        await Assert.That(IconSize.Percent(15, 4) == IconSize.Percent(15, 4)).IsTrue();
        await Assert.That(IconSize.Percent(15, 4) != IconSize.Percent(16, 4)).IsTrue();
        await Assert.That(IconSize.Percent(15, 4) != IconSize.Percent(15, 5)).IsTrue();
        await Assert.That(IconSize.Percent(15, 4) != IconSize.Percent(15, 4, 31)).IsTrue();
        await Assert.That(IconSize.Modules(10, 2, 30) != IconSize.Percent(10, 2)).IsTrue();
        await Assert.That(IconSize.Modules(7, 2, 40).GetHashCode()).IsEqualTo(IconSize.Modules(7, 2, 40).GetHashCode());
    }

    [Test]
    public async Task ToString_NamesTheUnit()
    {
        await Assert.That(IconSize.Modules(7, 2, 40).ToString()).IsEqualTo("7 modules, border 2 modules, at most 40 % of the core");
        await Assert.That(IconSize.Percent(15, 4).ToString()).IsEqualTo("15 %, border 4 px, at most 30 % of the core");
    }

    /// <summary>The two units give the rectangles each gave as separate settings.</summary>
    [Test]
    public async Task EachUnit_SizesTheIconRectangles()
    {
        var qr = QRCodeGenerator.Create("HELLO-ICON", QREccLevel.H, new QRCodeGeneratorOptions { Version = 5, QuietZoneSize = 4 });
        var area = SKRect.Create(0, 0, qr.Size * 10, qr.Size * 10);
        using var logo = new SKBitmap(8, 8);

        var modules = SymbolRenderer.GetIconRectangles(qr, area, IconData.FromImage(logo, IconSize.Modules(7, 2, 40)));
        await Assert.That(modules.Icon.Width).IsEqualTo(70f);
        await Assert.That(modules.Border.Width).IsEqualTo(110f);

        var percent = SymbolRenderer.GetIconRectangles(qr, area, IconData.FromImage(logo, IconSize.Percent(20, 10)));
        await Assert.That(percent.Icon.Width).IsEqualTo(area.Width * 0.2f);
        await Assert.That(percent.Border.Width).IsEqualTo(area.Width * 0.2f + 20f);
    }

    /// <summary>
    /// A percentage is held to the core as a size in modules is. The icon's side is its share of the symbol's side, quiet zone included,
    /// so the largest percentage that passes follows the version and the quiet zone. Each pair is the last value in and the first one out.
    /// </summary>
    [Test]
    [Arguments(1, 4, 30, 21)]
    [Arguments(40, 4, 30, 28)]
    [Arguments(5, 0, 30, 30)]
    [Arguments(1, 4, 100, 72)]
    [Arguments(40, 4, 100, 95)]
    [Arguments(5, 0, 100, 100)]
    public async Task Percent_PastTheCoreShare_IsRefusedWhenDrawn(int version, int quietZone, int maxCoreOccupancyPercent, int largest)
    {
        var qr = QRCodeGenerator.Create("A", QREccLevel.H, new QRCodeGeneratorOptions { Version = version, QuietZoneSize = quietZone });
        var area = SKRect.Create(0, 0, qr.Size * 4, qr.Size * 4);
        using var logo = new SKBitmap(8, 8);
        using var bitmap = new SKBitmap(qr.Size * 4, qr.Size * 4);
        using var canvas = new SKCanvas(bitmap);

        var fits = IconData.FromImage(logo, IconSize.Percent(largest, 0, maxCoreOccupancyPercent));
        await Assert.That(() => SymbolRenderer.GetIconRectangles(qr, area, fits)).ThrowsNothing();
        await Assert.That(() => SymbolRenderer.Render(canvas, area, qr, SKColors.Black, SKColors.White, fits)).ThrowsNothing();

        if (largest == 100)
            return;
        var over = IconData.FromImage(logo, IconSize.Percent(largest + 1, 0, maxCoreOccupancyPercent));
        var thrown = Assert.Throws<InvalidOperationException>(() => SymbolRenderer.GetIconRectangles(qr, area, over));
        await Assert.That(thrown.Message).Contains($"maxCoreOccupancyPercent={maxCoreOccupancyPercent}");
        await Assert.That(() => SymbolRenderer.Render(canvas, area, qr, SKColors.Black, SKColors.White, over)).Throws<InvalidOperationException>();
    }

    /// <summary>
    /// The border is in pixels, so its share of the core follows the image size. It is left out of the check,
    /// and one icon is then refused or drawn alike at every size.
    /// </summary>
    [Test]
    public async Task Percent_BorderPixels_AreNotCounted()
    {
        var qr = QRCodeGenerator.Create("A", QREccLevel.H, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 4 });
        using var logo = new SKBitmap(8, 8);
        var icon = IconData.FromImage(logo, IconSize.Percent(21, borderPixels: 500));

        await Assert.That(() => SymbolRenderer.GetIconRectangles(qr, SKRect.Create(0, 0, 58, 58), icon)).ThrowsNothing();
        await Assert.That(() => SymbolRenderer.GetIconRectangles(qr, SKRect.Create(0, 0, 2900, 2900), icon)).ThrowsNothing();
    }

    /// <summary>The size rides through the constructor that language versions below C# 9 use.</summary>
    [Test]
    public async Task Constructor_AgreesWithTheObjectInitializer()
    {
        using var logo = new SKBitmap(8, 8);
        var shape = new ImageIconShape(logo);

        await Assert.That(new IconData(shape, IconSize.Modules(5, 1, 40))).IsEqualTo(new IconData { Icon = shape, Size = IconSize.Modules(5, 1, 40) });
        await Assert.That(new IconData(shape, IconSize.Modules(5, 1, 40))).IsNotEqualTo(new IconData { Icon = shape });
    }
}
