using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The three rounded shapes refuse a corner radius outside 0 to 100 percent, the range the core options take.
/// </summary>
public class RoundedShapeCornerRadiusGuardTest
{
    [Test]
    [Arguments(int.MinValue)]
    [Arguments(-1)]
    [Arguments(101)]
    public async Task RoundedRectangleModuleShape_RadiusOutsideItsRange_Throws(int cornerRadiusPercent)
    {
        var thrown = await Assert.That(() => new RoundedRectangleModuleShape(cornerRadiusPercent))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("cornerRadiusPercent");
    }

    [Test]
    [Arguments(int.MinValue)]
    [Arguments(-1)]
    [Arguments(101)]
    public async Task RoundedRectangleFinderPatternShape_RadiusOutsideItsRange_Throws(int cornerRadiusPercent)
    {
        var thrown = await Assert.That(() => new RoundedRectangleFinderPatternShape(cornerRadiusPercent))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("cornerRadiusPercent");
    }

    [Test]
    [Arguments(int.MinValue)]
    [Arguments(-1)]
    [Arguments(101)]
    public async Task RoundedRectangleCircleFinderPatternShape_RadiusOutsideItsRange_Throws(int cornerRadiusPercent)
    {
        var thrown = await Assert.That(() => new RoundedRectangleCircleFinderPatternShape(cornerRadiusPercent))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("cornerRadiusPercent");
    }

    [Test]
    [Arguments(0)]
    [Arguments(30)]
    [Arguments(100)]
    public async Task RoundedShapes_RadiusAtOrInsideItsRange_Constructs(int cornerRadiusPercent)
    {
        await Assert.That(() => new RoundedRectangleModuleShape(cornerRadiusPercent)).ThrowsNothing();
        await Assert.That(() => new RoundedRectangleFinderPatternShape(cornerRadiusPercent)).ThrowsNothing();
        await Assert.That(() => new RoundedRectangleCircleFinderPatternShape(cornerRadiusPercent)).ThrowsNothing();
    }

    /// <summary>
    /// The radius reaches the drawing: a rounded module is visibly not a square one.
    /// </summary>
    [Test]
    public async Task ARealRadius_DrawsSomethingOtherThanASquare()
    {
        var square = DarkSamples(RectangleModuleShape.Default);
        var rounded = DarkSamples(new RoundedRectangleModuleShape(30));

        await Assert.That(rounded).IsNotEqualTo(square);
    }

    private const int Side = 56;

    private static int DarkSamples(ModuleShape shape)
    {
        using var bitmap = new SKBitmap(Side, Side);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);
        using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = shape.RequiresAntialiasing };
        shape.Draw(canvas, SKRect.Create(0, 0, Side, Side), paint);

        var dark = 0;
        for (var y = 0; y < Side; y++)
        {
            for (var x = 0; x < Side; x++)
            {
                if (bitmap.GetPixel(x, y).Red < 128) dark++;
            }
        }
        return dark;
    }
}
