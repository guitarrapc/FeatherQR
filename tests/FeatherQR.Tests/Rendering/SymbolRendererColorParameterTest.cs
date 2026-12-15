using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// <see cref="SymbolRenderer"/>'s <c>Render</c> takes its two colours as values, with no default.
/// </summary>
/// <remarks>
/// <para>
/// The rule is "<see langword="null"/> means the option is absent, never the default value", so the renderer's two required
/// colours are not <c>SKColor?</c> parameters where <see langword="null"/> would mean black and white.
/// </para>
/// <para>
/// These tests pin the two things a caller who writes a code colour needs to know about it.
/// A gradient takes precedence over it, the way a shader takes precedence over <c>SKPaint.Color</c>, except a gradient of
/// <see cref="GradientDirection.None"/>, which paints it. And a colour is drawn as given, transparent included, because
/// nothing is substituted for it.
/// </para>
/// </remarks>
public class SymbolRendererColorParameterTest
{
    private const string Content = "renderer-colour-parameters";
    private static readonly SKRect Area = SKRect.Create(10, 10, 180, 180);

    /// <summary>
    /// A colour is drawn as given, transparent included: the renderer substitutes nothing.
    /// </summary>
    /// <remarks>
    /// This is the contract that makes <c>default(SKColor)</c> a transparent symbol rather than a black one.
    /// Were the parameters <c>SKColor?</c>, the literal <c>default</c> in those positions would mean
    /// <see langword="null"/>, and the same source text would draw black on white.
    /// </remarks>
    [Test]
    [Arguments("qr")]
    [Arguments("microqr")]
    [Arguments("rmqr")]
    public async Task Render_TransparentColors_AreDrawnAsGiven(string symbology)
    {
        // On a solid ground rather than a transparent one, or "painted with these colours" and
        // "erased with a blend mode" would look the same and the first assertion would pass for either.
        using var transparent = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.Transparent, SKColors.Transparent), SKColors.Red);
        using var blackOnWhite = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.Black, SKColors.White), SKColors.Red);
        using var untouched = Canvas(_ => { }, SKColors.Red);

        await Assert.That(DifferingBytes(transparent.Bytes, untouched.Bytes)).IsEqualTo(0)
            .Because($"{symbology}: two transparent colours leave the canvas as it was; nothing is substituted for them");
        await Assert.That(DifferingBytes(blackOnWhite.Bytes, untouched.Bytes)).IsNotEqualTo(0)
            .Because($"{symbology}: the control proves the render reaches this bitmap at all");
    }

    /// <summary>
    /// With a gradient the code colour is not used: two renders that differ only in it are byte-identical.
    /// The control against the solid render proves the gradient was drawn at all.
    /// </summary>
    [Test]
    [Arguments("qr")]
    [Arguments("microqr")]
    [Arguments("rmqr")]
    public async Task Render_Gradient_TakesPrecedenceOverTheCodeColor(string symbology)
    {
        var gradient = new GradientOptions([SKColors.Blue, SKColors.Red], GradientDirection.LeftToRight);

        using var black = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.Black, SKColors.White, gradient));
        using var red = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.Red, SKColors.White, gradient));
        using var solid = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.Black, SKColors.White));

        await Assert.That(DifferingBytes(black.Bytes, red.Bytes)).IsEqualTo(0)
            .Because($"{symbology}: under a gradient the code colour changes nothing");
        await Assert.That(DifferingBytes(black.Bytes, solid.Bytes)).IsNotEqualTo(0)
            .Because($"{symbology}: the gradient was drawn, or the identity above is vacuous");
    }

    /// <summary>
    /// A gradient whose direction is <see cref="GradientDirection.None"/> paints the modules in the code colour,
    /// the same pixels as no gradient at all. The control shows the colour is the one named, not a default.
    /// </summary>
    [Test]
    [Arguments("qr")]
    [Arguments("microqr")]
    [Arguments("rmqr")]
    public async Task Render_GradientDirectionNone_PaintsTheCodeColor(string symbology)
    {
        var none = new GradientOptions([SKColors.Blue, SKColors.Red], GradientDirection.None);

        using var withNone = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.DarkGreen, SKColors.White, none));
        using var solid = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.DarkGreen, SKColors.White));
        using var otherColor = Canvas(c => RenderThroughRenderer(c, symbology, SKColors.Black, SKColors.White, none));

        await Assert.That(DifferingBytes(withNone.Bytes, solid.Bytes)).IsEqualTo(0)
            .Because($"{symbology}: a None gradient draws what no gradient draws");
        await Assert.That(DifferingBytes(withNone.Bytes, otherColor.Bytes)).IsNotEqualTo(0)
            .Because($"{symbology}: the solid path paints the named code colour");
    }

    /// <summary>
    /// The border of an icon is painted in the background color, with the icon inside the area and with a border or a caption that has the icon clipped to it.
    /// </summary>
    /// <remarks>
    /// The background is not white, because a border in a fixed white looks right on white.
    /// </remarks>
    [Test]
    [Arguments("image", 4)]
    [Arguments("image", 500)]
    [Arguments("caption", 4)]
    public async Task Render_Icon_PaintsItsBorderInTheBackgroundColor(string shape, int borderPixels)
    {
        using var image = new SKBitmap(1, 1);
        image.Erase(SKColors.Magenta);
        using var font = new SKFont(SKTypeface.Default, 8);
        IconShape iconShape = shape == "caption"
            ? new ImageTextIconShape(image, "Caption", SKColors.Blue, font)
            : new ImageIconShape(image);
        var icon = new IconData(iconShape, IconSize.Percent(20, borderPixels));
        var (iconRect, borderRect) = SymbolRenderer.GetIconRectangles(StandardQr(), Area, icon);

        using var withIcon = Canvas(c => SymbolRenderer.Render(c, Area, StandardQr(), SKColors.Black, SKColors.Gold, icon));
        using var withoutIcon = Canvas(c => SymbolRenderer.Render(c, Area, StandardQr(), SKColors.Black, SKColors.Gold));

        await Assert.That(Area.Contains(borderRect)).IsEqualTo(borderPixels == 4);
        await Assert.That(BesideTheIcon(withIcon).All(static pixel => pixel == SKColors.Gold)).IsTrue();
        await Assert.That(BesideTheIcon(withoutIcon).Contains(SKColors.Black)).IsTrue()
            .Because("the border covers dark modules, so the background alone does not give the same pixels");

        // The second pixel column to the left of the icon, inside the border.
        SKColor[] BesideTheIcon(SKBitmap bitmap)
            => [.. Enumerable.Range((int)iconRect.Top, (int)iconRect.Height).Select(y => bitmap.GetPixel((int)iconRect.Left - 2, y))];
    }

    private static QRCodeData StandardQr() => QRCodeGenerator.Create(Content, QREccLevel.M, new QRCodeGeneratorOptions { QuietZoneSize = 4 });
    private static MicroQRCodeData MicroQr() => MicroQRCodeGenerator.Create("micro", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 2 });
    private static RmQRCodeData RmQr() => RmQRCodeGenerator.Create(Content, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R11x59, QuietZoneSize = 2 });

    private static void RenderThroughRenderer(SKCanvas canvas, string symbology, SKColor codeColor, SKColor backgroundColor, GradientOptions? gradient = null)
    {
        switch (symbology)
        {
            case "qr": SymbolRenderer.Render(canvas, Area, StandardQr(), codeColor, backgroundColor, gradientOptions: gradient); break;
            case "microqr": SymbolRenderer.Render(canvas, Area, MicroQr(), codeColor, backgroundColor, gradientOptions: gradient); break;
            case "rmqr": SymbolRenderer.Render(canvas, Area, RmQr(), codeColor, backgroundColor, gradientOptions: gradient); break;
            default: throw new ArgumentOutOfRangeException(nameof(symbology));
        }
    }

    /// <summary>A canvas around <see cref="Area"/>, cleared to <paramref name="ground"/>, which is transparent unless a test needs to see what the renderer leaves alone.</summary>
    private static SKBitmap Canvas(Action<SKCanvas> draw, SKColor? ground = null)
    {
        var bitmap = new SKBitmap(new SKImageInfo((int)Area.Right + 20, (int)Area.Bottom + 20, SKColorType.Rgba8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(ground ?? SKColors.Transparent);
        draw(canvas);
        return bitmap;
    }

    private static int DifferingBytes(byte[] actual, byte[] expected)
    {
        if (actual.Length != expected.Length)
            return Math.Max(actual.Length, expected.Length);

        var differing = 0;
        for (var i = 0; i < actual.Length; i++)
        {
            if (actual[i] != expected[i]) differing++;
        }
        return differing;
    }
}
