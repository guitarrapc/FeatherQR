using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// Rendering settings refuse a value they cannot draw where the value is given, not when an image is asked for.
/// </summary>
public class RenderingArgumentValidationTest
{
    [Test]
    [Arguments(-1)]
    [Arguments(9)]
    [Arguments(99)]
    public async Task GradientOptions_UndefinedDirection_ThrowsAtTheConstructor(int direction)
    {
        var thrown = await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Blue], (GradientDirection)direction))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("direction");
    }

    /// <summary>
    /// A <c>with</c> expression sets the direction on a copy through the init accessor, so the accessor is the one place left to refuse it.
    /// </summary>
    [Test]
    [Arguments(-1)]
    [Arguments(9)]
    [Arguments(99)]
    public async Task GradientOptions_UndefinedDirection_ThrowsFromAWithExpression(int direction)
    {
        var thrown = await Assert.That(() => GradientOptions.Default with { Direction = (GradientDirection)direction })
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("Direction");
    }

    [Test]
    public async Task GradientOptions_EveryDefinedDirection_Constructs()
    {
        foreach (var direction in Enum.GetValues<GradientDirection>())
        {
            await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Blue], direction)).ThrowsNothing();
            await Assert.That(() => GradientOptions.Default with { Direction = direction }).ThrowsNothing();
        }
    }

    [Test]
    [Arguments(float.NaN, 1f)]
    [Arguments(0f, float.NaN)]
    [Arguments(float.NegativeInfinity, 1f)]
    [Arguments(0f, float.PositiveInfinity)]
    [Arguments(-0.01f, 1f)]
    [Arguments(0f, 1.01f)]
    [Arguments(0f, 5f)]
    public async Task GradientOptions_PositionOutsideZeroToOne_Throws(float first, float second)
    {
        var thrown = await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Blue], GradientDirection.LeftToRight, [first, second]))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("colorPositions");
    }

    [Test]
    public async Task GradientOptions_DescendingPositions_Throws()
    {
        var thrown = await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Lime, SKColors.Blue], GradientDirection.LeftToRight, [0f, 0.6f, 0.4f]))
            .Throws<ArgumentException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("colorPositions");
        await Assert.That(thrown).IsNotTypeOf<ArgumentOutOfRangeException>();
    }

    /// <summary>
    /// Equal neighbours are allowed: the documentation asks only that no stop falls below the one before it.
    /// Stops need not start at 0 or end at 1: the colour at either end runs on to the edge.
    /// </summary>
    [Test]
    public async Task GradientOptions_AscendingPositions_Construct()
    {
        await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Lime, SKColors.Blue], GradientDirection.LeftToRight, [0f, 0.3f, 1f])).ThrowsNothing();
        await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Lime, SKColors.Blue], GradientDirection.LeftToRight, [0f, 0.5f, 0.5f])).ThrowsNothing();
        await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Blue], GradientDirection.LeftToRight, [0.2f, 0.8f])).ThrowsNothing();
        await Assert.That(() => new GradientOptions([SKColors.Red, SKColors.Blue], GradientDirection.LeftToRight, [-0f, 1f])).ThrowsNothing();
    }

    [Test]
    public async Task ImageTextIconShape_NullArguments_Throw()
    {
        using var image = new SKBitmap(4, 4);
        using var font = new SKFont();

        var noImage = await Assert.That(() => new ImageTextIconShape(null!, "x", SKColors.Black, font)).Throws<ArgumentNullException>();
        var noText = await Assert.That(() => new ImageTextIconShape(image, null!, SKColors.Black, font)).Throws<ArgumentNullException>();
        var noFont = await Assert.That(() => new ImageTextIconShape(image, "x", SKColors.Black, null!)).Throws<ArgumentNullException>();

        await Assert.That(noImage!.ParamName).IsEqualTo("image");
        await Assert.That(noText!.ParamName).IsEqualTo("text");
        await Assert.That(noFont!.ParamName).IsEqualTo("font");
    }

    [Test]
    [Arguments(-1)]
    [Arguments(3)]
    public async Task ImageTextIconShape_UndefinedHorizontalAlign_Throws(int align)
    {
        using var image = new SKBitmap(4, 4);
        using var font = new SKFont();

        var thrown = await Assert.That(() => new ImageTextIconShape(image, "x", SKColors.Black, font, horizontalAlign: (SKTextAlign)align))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("horizontalAlign");
    }

    [Test]
    [Arguments(-1)]
    [Arguments(3)]
    public async Task ImageTextIconShape_UndefinedVerticalAlign_Throws(int align)
    {
        using var image = new SKBitmap(4, 4);
        using var font = new SKFont();

        var thrown = await Assert.That(() => new ImageTextIconShape(image, "x", SKColors.Black, font, verticalAlign: (TextVerticalAlignment)align))
            .Throws<ArgumentOutOfRangeException>();
        await Assert.That(thrown!.ParamName).IsEqualTo("verticalAlign");
    }

    [Test]
    public async Task ImageTextIconShape_EveryDefinedAlignment_Constructs()
    {
        using var image = new SKBitmap(4, 4);
        using var font = new SKFont();

        foreach (var horizontal in Enum.GetValues<SKTextAlign>())
        {
            foreach (var vertical in Enum.GetValues<TextVerticalAlignment>())
                await Assert.That(() => new ImageTextIconShape(image, "x", SKColors.Black, font, horizontal, vertical)).ThrowsNothing();
        }
    }
}
