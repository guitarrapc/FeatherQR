using TUnit.Assertions.Enums;
using SkiaSharp;
using FeatherQR.SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The builder skips the initial canvas clear when the clear color cannot remain
/// visible (a fresh surface is already transparent, and an opaque QR background
/// covering the whole canvas overwrites the cleared pixels). These tests pin that
/// the builder output stays pixel-identical to the always-clear renderer output.
/// </summary>
public class QRCodeImageBuilderClearBehaviorTest
{
    private const string TestContent = "clear-behavior-test";

    [Test]
    public async Task DefaultTransparentClear_FullCoverage_MatchesAlwaysClearRender()
    {
        var qr = QRCodeGenerator.Create(TestContent, QREccLevel.M);
        // A whole number of pixels a module, so the symbol covers the canvas.
        var side = qr.Size * 10;
        var actual = BuilderPixels(new QRCodeImageBuilder(qr).WithSize(side, side));
        var expected = AlwaysClearPixels(qr, side, side, SKRect.Create(0, 0, side, side), clearColor: null, backgroundColor: null);

        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task OpaqueClearColor_WithPadding_KeepsClearColorInPad()
    {
        const int modulePixelSize = 4;
        var qr = QRCodeGenerator.Create(TestContent, QREccLevel.M);
        var contentSide = qr.Size * modulePixelSize;
        var canvasSide = contentSide + 40;
        var origin = (canvasSide - contentSide) / 2;

        var builder = new QRCodeImageBuilder(qr)
            .WithModulePixelSize(modulePixelSize)
            .WithSize(canvasSide, canvasSide)
            .WithClearColor(SKColors.Red);

        using var bitmap = builder.ToBitmap();

        // Pad outside content keeps the clear color. The clear must not be skipped.
        await Assert.That(bitmap.GetPixel(0, 0)).IsEquivalentTo(SKColors.Red);
        await Assert.That(bitmap.GetPixel(canvasSide - 1, canvasSide - 1)).IsEquivalentTo(SKColors.Red);

        var expected = AlwaysClearPixels(qr, canvasSide, canvasSide,
            SKRect.Create(origin, origin, contentSide, contentSide),
            clearColor: SKColors.Red, backgroundColor: null);
        await Assert.That(bitmap.Bytes).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task TranslucentBackground_FullCoverage_StillBlendsOverClearColor()
    {
        // A translucent QR background lets the clear color show through, so the
        // clear must still happen even when the content covers the whole canvas.
        var qr = QRCodeGenerator.Create(TestContent, QREccLevel.M);
        var side = qr.Size * 10;
        var translucentWhite = new SKColor(0xFF, 0xFF, 0xFF, 0x80);

        var actual = BuilderPixels(new QRCodeImageBuilder(qr)
            .WithSize(side, side)
            .WithBackgroundColor(translucentWhite).WithClearColor(SKColors.Red));
        var expected = AlwaysClearPixels(qr, side, side, SKRect.Create(0, 0, side, side),
            clearColor: SKColors.Red, backgroundColor: translucentWhite);

        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task OpaqueClearColor_FullCoverage_MatchesAlwaysClearRender()
    {
        // Opaque background covering the whole canvas: the clear is skipped, and
        // the output must be identical to the always-clear render.
        var qr = QRCodeGenerator.Create(TestContent, QREccLevel.M);
        var side = qr.Size * 10;

        var actual = BuilderPixels(new QRCodeImageBuilder(qr)
            .WithSize(side, side)
            .WithClearColor(SKColors.Red));
        var expected = AlwaysClearPixels(qr, side, side, SKRect.Create(0, 0, side, side),
            clearColor: SKColors.Red, backgroundColor: null);

        await Assert.That(actual).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    private static byte[] BuilderPixels(QRCodeImageBuilder builder)
    {
        using var bitmap = builder.ToBitmap();
        return bitmap.Bytes;
    }

    private static byte[] AlwaysClearPixels(QRCodeData qr, int width, int height, SKRect contentRect, SKColor? clearColor, SKColor? backgroundColor)
    {
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(clearColor ?? SKColors.Transparent);
        SymbolRenderer.Render(canvas, contentRect, qr, SKColors.Black, backgroundColor ?? SKColors.White);
        return bitmap.Bytes;
    }
}
