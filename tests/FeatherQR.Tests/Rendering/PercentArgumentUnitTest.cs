using System.Globalization;
using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The rendering package's percentages are whole percents, as the core options take them, and a whole percent draws exactly what the
/// fraction it stands for drew: <c>30</c> is pixel for pixel what <c>0.3f</c> was.
/// </summary>
/// <remarks>
/// The shapes and the renderer turn a percent into the fraction <c>n / 100f</c> once and draw with it as they drew with the fraction.
/// Division of two exact floats rounds once to the nearest float, the same float a literal such as <c>0.3f</c> names, so the drawing
/// cannot move. The tests below hold both halves: the division matches the literal for every percent, and the shapes draw what a
/// copy of the fraction-taking drawing draws.
/// </remarks>
public class PercentArgumentUnitTest
{
    [Test]
    public async Task EveryWholePercent_OverAHundred_IsTheFloatItsDecimalNames()
    {
        var differing = new List<int>();
        for (var n = 0; n <= 100; n++)
        {
            var literal = float.Parse((n / 100m).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
            if (n / 100f != literal) differing.Add(n);
        }

        await Assert.That(differing).IsEmpty();
    }

    [Test]
    [Arguments(0)]
    [Arguments(20)]
    [Arguments(30)]
    [Arguments(45)]
    [Arguments(100)]
    public async Task RoundedRectangleModuleShape_DrawsWhatTheFractionDrew(int percent)
    {
        var fraction = Fraction(percent);
        using var actual = Draw(new RoundedRectangleModuleShape(percent).Draw, 23.7f);
        using var expected = Draw((canvas, rect, paint) =>
        {
            var radius = Math.Min(rect.Width, rect.Height) * fraction;
            canvas.DrawRoundRect(rect, radius, radius, paint);
        }, 23.7f);

        await Assert.That(actual.Bytes).IsEquivalentTo(expected.Bytes, TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(0)]
    [Arguments(20)]
    [Arguments(30)]
    [Arguments(45)]
    [Arguments(100)]
    public async Task RoundedRectangleFinderPatternShape_DrawsWhatTheFractionDrew(int percent)
    {
        var fraction = Fraction(percent);
        using var actual = Draw(new RoundedRectangleFinderPatternShape(percent).Draw, 61.3f);
        using var expected = Draw((canvas, rect, paint) =>
        {
            var moduleWidth = rect.Width / 7f;
            var moduleHeight = rect.Height / 7f;
            var radius = Math.Min(rect.Width, rect.Height) * fraction;
            using var builder = new SKPathBuilder { FillType = SKPathFillType.EvenOdd };
            builder.AddRoundRect(rect, radius, radius);
            builder.AddRoundRect(SKRect.Create(rect.Left + moduleWidth, rect.Top + moduleHeight, moduleWidth * 5, moduleHeight * 5), radius * 0.8f, radius * 0.8f);
            builder.AddRoundRect(SKRect.Create(rect.Left + moduleWidth * 2, rect.Top + moduleHeight * 2, moduleWidth * 3, moduleHeight * 3), radius * 0.6f, radius * 0.6f);
            using var path = builder.Detach();
            canvas.DrawPath(path, paint);
        }, 61.3f);

        await Assert.That(actual.Bytes).IsEquivalentTo(expected.Bytes, TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(0)]
    [Arguments(20)]
    [Arguments(30)]
    [Arguments(45)]
    [Arguments(100)]
    public async Task RoundedRectangleCircleFinderPatternShape_DrawsWhatTheFractionDrew(int percent)
    {
        var fraction = Fraction(percent);
        using var actual = Draw(new RoundedRectangleCircleFinderPatternShape(percent).Draw, 61.3f);
        using var expected = Draw((canvas, rect, paint) =>
        {
            var moduleWidth = rect.Width / 7f;
            var moduleHeight = rect.Height / 7f;
            var cornerRadius = Math.Min(rect.Width, rect.Height) * fraction;
            using var builder = new SKPathBuilder { FillType = SKPathFillType.EvenOdd };
            builder.AddRoundRect(rect, cornerRadius, cornerRadius);
            builder.AddRoundRect(SKRect.Create(rect.Left + moduleWidth, rect.Top + moduleHeight, moduleWidth * 5, moduleHeight * 5), cornerRadius * 0.7f, cornerRadius * 0.7f);
            using var path = builder.Detach();
            canvas.DrawPath(path, paint);
            canvas.DrawOval(SKRect.Create(rect.Left + moduleWidth * 2, rect.Top + moduleHeight * 2, moduleWidth * 3, moduleHeight * 3), paint);
        }, 61.3f);

        await Assert.That(actual.Bytes).IsEquivalentTo(expected.Bytes, TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>
    /// A module at <c>n</c> percent is drawn <c>cell × n / 100f</c> wide, the size the fraction gave it.
    /// The area is not a whole number of pixels per module, so a size off by one float step moves an edge.
    /// </summary>
    [Test]
    [Arguments(50)]
    [Arguments(80)]
    [Arguments(85)]
    [Arguments(92)]
    public async Task Render_ModuleScale_SizesEachModuleAsTheFractionDid(int percent)
    {
        var data = QRCodeGenerator.Create("PERCENT", QREccLevel.M);
        var area = SKRect.Create(0, 0, 301.7f, 301.7f);
        var shape = new RecordingModuleShape();
        using var bitmap = new SKBitmap(310, 310);
        using var canvas = new SKCanvas(bitmap);

        SymbolRenderer.Render(canvas, area, data, SKColors.Black, SKColors.White, moduleShape: shape, moduleScalePercent: percent);

        // A rectangle keeps its edges, not its size, so the size is checked as the edge it put down.
        var cell = area.Width / data.Size;
        var side = cell * Fraction(percent);
        await Assert.That(shape.Rects.Count).IsGreaterThan(0);
        await Assert.That(shape.Rects.Where(r => r != SKRect.Create(r.Left, r.Top, side, side))).IsEmpty();
    }

    [Test]
    [Arguments(-1)]
    [Arguments(49)]
    [Arguments(101)]
    [Arguments(int.MinValue)]
    [Arguments(int.MaxValue)]
    public async Task ModuleScale_OutsideFiftyToAHundred_Throws(int percent)
    {
        var data = QRCodeGenerator.Create("PERCENT", QREccLevel.M);
        using var bitmap = new SKBitmap(10, 10);
        using var canvas = new SKCanvas(bitmap);

        var fromBuilder = await Assert.That(() => new QRCodeImageBuilder(data).WithModuleShape(CircleModuleShape.Default, percent))
            .Throws<ArgumentOutOfRangeException>();
        var fromRenderer = await Assert.That(() => SymbolRenderer.Render(canvas, SKRect.Create(0, 0, 10, 10), data, SKColors.Black, SKColors.White, moduleScalePercent: percent))
            .Throws<ArgumentOutOfRangeException>();

        await Assert.That(fromBuilder!.ParamName).IsEqualTo("moduleScalePercent");
        await Assert.That(fromRenderer!.ParamName).IsEqualTo("moduleScalePercent");
    }

    // The literal a caller of the fraction-taking shapes wrote for this percent.
    private static float Fraction(int percent) => float.Parse((percent / 100m).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private static Pixels Draw(Action<SKCanvas, SKRect, SKPaint> draw, float side)
    {
        var bitmap = new SKBitmap(new SKImageInfo(72, 72, SKColorType.Rgba8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);
        using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
        draw(canvas, SKRect.Create(3.4f, 2.9f, side, side), paint);
        return new Pixels(bitmap);
    }

    private sealed class Pixels(SKBitmap bitmap) : IDisposable
    {
        public byte[] Bytes => bitmap.Bytes;
        public void Dispose() => bitmap.Dispose();
    }

    private sealed class RecordingModuleShape : ModuleShape
    {
        public List<SKRect> Rects { get; } = [];
        public override bool RequiresAntialiasing => false;
        public override void Draw(SKCanvas canvas, SKRect rect, SKPaint paint) => Rects.Add(rect);
    }
}
