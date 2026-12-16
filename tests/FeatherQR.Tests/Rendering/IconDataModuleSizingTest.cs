using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

public class IconDataModuleSizingTest
{
    private const string TestContent = "HELLO-ICON";

    /// <summary>
    /// The two rectangles come back as an <see cref="IconRects"/>: by name, and split in the order icon, border.
    /// With a border the two differ, so a split that exchanged them shows.
    /// </summary>
    [Test]
    public async Task GetIconRectangles_NamesItsMembers_AndSplitsAsIconThenBorder()
    {
        var qrData = QRCodeGenerator.Create(TestContent, QREccLevel.H, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 4 });
        var area = SKRect.Create(0, 0, qrData.Size * 10, qrData.Size * 10);
        using var logo = CreateLogo(32);
        var icon = IconData.FromImage(logo, IconSize.Modules(5, 1, maxCoreOccupancyPercent: 40));

        IconRects rects = SymbolRenderer.GetIconRectangles(qrData, area, icon);
        var (iconRect, borderRect) = rects;

        await Assert.That(rects.Icon.Width).IsEqualTo(50f);
        await Assert.That(rects.Border.Width).IsEqualTo(70f);
        await Assert.That(iconRect).IsEqualTo(rects.Icon);
        await Assert.That(borderRect).IsEqualTo(rects.Border);
        await Assert.That(rects == SymbolRenderer.GetIconRectangles(qrData, area, icon)).IsTrue();
        await Assert.That(rects != SymbolRenderer.GetIconRectangles(qrData, area, icon with { Size = IconSize.Modules(5, 0, maxCoreOccupancyPercent: 40) })).IsTrue();
        await Assert.That(rects.ToString()).Contains("Icon = ");
        await Assert.That(rects.ToString()).Contains("Border = ");
    }

    [Test]
    public async Task GetIconRectangles_ModuleSizing_WithIntegerModulePixels_AlignsToModules()
    {
        const int modulePixelSize = 10;
        const int iconSizeModules = 5;
        const int iconBorderModules = 1;

        var qrData = QRCodeGenerator.Create(TestContent, QREccLevel.H, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 4 });
        var imageSide = qrData.Size * modulePixelSize;
        var area = SKRect.Create(0, 0, imageSide, imageSide);

        using var logo = CreateLogo(32);
        var icon = IconData.FromImage(logo, IconSize.Modules(iconSizeModules, iconBorderModules, maxCoreOccupancyPercent: 40));

        var (iconRect, borderRect) = SymbolRenderer.GetIconRectangles(qrData, area, icon);

        await Assert.That(iconRect.Width).IsEqualTo(iconSizeModules * modulePixelSize);
        await Assert.That(iconRect.Height).IsEqualTo(iconSizeModules * modulePixelSize);
        await Assert.That(borderRect.Width).IsEqualTo((iconSizeModules + iconBorderModules * 2) * modulePixelSize);
        await Assert.That(borderRect.Height).IsEqualTo((iconSizeModules + iconBorderModules * 2) * modulePixelSize);
        await Assert.That(iconRect.MidX).IsEqualTo(area.MidX).Within(0.001f);
        await Assert.That(iconRect.MidY).IsEqualTo(area.MidY).Within(0.001f);
        await Assert.That(iconRect.Left % modulePixelSize).IsEqualTo(0).Within(0.001f);
        await Assert.That(iconRect.Top % modulePixelSize).IsEqualTo(0).Within(0.001f);
        await Assert.That(borderRect.Left % modulePixelSize).IsEqualTo(0).Within(0.001f);
        await Assert.That(borderRect.Top % modulePixelSize).IsEqualTo(0).Within(0.001f);
    }

    [Test]
    public async Task GetIconRectangles_ModuleSizing_EvenIconSize_SnapsToModuleGrid()
    {
        const int modulePixelSize = 10;
        const int iconSizeModules = 6; // even: cannot be geometrically centered on odd matrix
        const int iconBorderModules = 1;

        var qrData = QRCodeGenerator.Create(TestContent, QREccLevel.H, new QRCodeGeneratorOptions { Version = 5, QuietZoneSize = 4 });
        var imageSide = qrData.Size * modulePixelSize;
        var area = SKRect.Create(0, 0, imageSide, imageSide);

        using var logo = CreateLogo(32);
        var icon = IconData.FromImage(logo, IconSize.Modules(iconSizeModules, iconBorderModules, maxCoreOccupancyPercent: 40));

        var (iconRect, borderRect) = SymbolRenderer.GetIconRectangles(qrData, area, icon);

        var expectedOrigin = ((qrData.Size - iconSizeModules) / 2) * modulePixelSize;
        await Assert.That(iconRect.Left).IsEqualTo(expectedOrigin);
        await Assert.That(iconRect.Top).IsEqualTo(expectedOrigin);
        await Assert.That(iconRect.Width).IsEqualTo(iconSizeModules * modulePixelSize);
        await Assert.That(borderRect.Width).IsEqualTo((iconSizeModules + iconBorderModules * 2) * modulePixelSize);
        await Assert.That(iconRect.Left % modulePixelSize).IsEqualTo(0).Within(0.001f);
        await Assert.That(borderRect.Left % modulePixelSize).IsEqualTo(0).Within(0.001f);
    }

    [Test]
    public async Task GetIconRectangles_ModuleSizing_ExceedsMatrixSize_ThrowsInvalidOperationException()
    {
        var qrData = QRCodeGenerator.Create(TestContent, QREccLevel.H, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 0 });
        // Version 1 core/matrix size = 21
        var area = SKRect.Create(0, 0, 210, 210);

        using var logo = CreateLogo(16);
        var icon = IconData.FromImage(logo, IconSize.Modules(21, 1, maxCoreOccupancyPercent: 100));

        var ex = Assert.Throws<InvalidOperationException>(() => SymbolRenderer.GetIconRectangles(qrData, area, icon));
        await Assert.That(ex.Message).Contains("exceeds QR matrix size");
    }

    [Test]
    public async Task GetIconRectangles_ModuleSizing_ExceedsCoreOccupancy_ThrowsInvalidOperationException()
    {
        var qrData = QRCodeGenerator.Create(TestContent, QREccLevel.H, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 4 });
        // coreSize=21, 30% => max 6 modules
        var area = SKRect.Create(0, 0, qrData.Size * 10, qrData.Size * 10);

        using var logo = CreateLogo(16);
        var icon = IconData.FromImage(logo, IconSize.Modules(5, 1)); // total 7 > 6

        var ex = Assert.Throws<InvalidOperationException>(() => SymbolRenderer.GetIconRectangles(qrData, area, icon));
        await Assert.That(ex.Message).Contains("max allowed is");
        await Assert.That(ex.Message).Contains("maxCoreOccupancyPercent=30");
    }

    [Test]
    public async Task Builder_WithModulePixelSize_AndModuleIcon_RendersSuccessfully()
    {
        using var logo = CreateLogo(64);
        var icon = IconData.FromImage(logo, IconSize.Modules(5, 0));

        using var bitmap = new QRCodeImageBuilder(TestContent, QREccLevel.H, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 4 })
            .WithModulePixelSize(10)
            .WithIcon(icon)
            .ToBitmap();

        await Assert.That(bitmap.Width).IsEqualTo(290); // 29 modules * 10px
        await Assert.That(bitmap.Height).IsEqualTo(290);
    }

    [Test]
    public async Task GetIconRectangles_PercentSizing_StillWorks()
    {
        var qrData = QRCodeGenerator.Create(TestContent, QREccLevel.M, new QRCodeGeneratorOptions { Version = 1, QuietZoneSize = 4 });
        var area = SKRect.Create(0, 0, 500, 500);

        using var logo = CreateLogo(16);
        var icon = IconData.FromImage(logo, IconSize.Percent(20, 10));

        var (iconRect, borderRect) = SymbolRenderer.GetIconRectangles(qrData, area, icon);

        await Assert.That(iconRect.Width).IsEqualTo(100);
        await Assert.That(iconRect.Height).IsEqualTo(100);
        await Assert.That(borderRect.Width).IsEqualTo(120);
        await Assert.That(borderRect.Height).IsEqualTo(120);
    }

    private static SKBitmap CreateLogo(int size)
    {
        var bitmap = new SKBitmap(size, size);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Red);
        return bitmap;
    }
}
