using System.Runtime.InteropServices;
using FeatherQR.SkiaSharp;
using SkiaSharp;
using TUnit.Assertions.Enums;

namespace FeatherQR.Tests;

/// <summary>
/// A bitmap whose rows are longer than its width, as a subset of a wider bitmap is: the reads take each row from its own start.
/// </summary>
/// <remarks>
/// The sheet of symbols is the left part of a wider bitmap, and the columns right of it are black. The subset shares that memory, so a read that walked the pixels as width × height would take the black columns into every row after the first.
/// </remarks>
public class PaddedRowBitmapDecodeTest
{
    private const int Padding = 37;

    [Test]
    [Arguments(SKColorType.Gray8)]
    [Arguments(SKColorType.Bgra8888)]
    [Arguments(SKColorType.Rgba8888)]
    [Arguments(SKColorType.Rgb888x)]
    // The other four are read in place. Rgb565 is first redrawn into a bitmap of its own, so it covers that path
    [Arguments(SKColorType.Rgb565)]
    public async Task DecodeSymbols_SubsetOfAWiderBitmap_ReadsWhatTheLuminanceReads(SKColorType colorType)
    {
        var (luminance, width, height) = MixedSymbolsDecodeTest.RenderGrid(MixedSymbolsDecodeTest.Mix.AllThree, 3, 1);
        var expected = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        // Premise: one symbol of each symbology
        await Assert.That(expected.Length).IsEqualTo(3);

        using var wide = new SKBitmap(new SKImageInfo(width + Padding, height, colorType, SKAlphaType.Opaque));
        wide.Erase(SKColors.Black);
        var handle = GCHandle.Alloc(luminance, GCHandleType.Pinned);
        bool copied;
        try
        {
            var grayInfo = new SKImageInfo(width, height, SKColorType.Gray8, SKAlphaType.Opaque);
            using var gray = new SKPixmap(grayInfo, handle.AddrOfPinnedObject(), width);
            // Only the first width pixels of each row are written, so the columns right of the sheet stay black
            copied = gray.ReadPixels(grayInfo.WithColorType(colorType), wide.GetPixels(), wide.RowBytes, 0, 0);
        }
        finally
        {
            handle.Free();
        }
        await Assert.That(copied).IsTrue();
        using var subset = new SKBitmap();
        await Assert.That(wide.ExtractSubset(subset, new SKRectI(0, 0, width, height))).IsTrue();
        // Premise: the subset's rows run past its width
        await Assert.That(subset.Width).IsEqualTo(width);
        await Assert.That(subset.RowBytes).IsGreaterThan(width * subset.BytesPerPixel);

        var read = SymbolDecoder.DecodeSymbols(subset);

        await Assert.That(read.Select(static r => (r.Symbology, r.Text))).IsEquivalentTo(expected.Select(static r => (r.Symbology, r.Text)), CollectionOrdering.Matching);
        await Assert.That(QRCodeDecoder.TryDecode(subset, out string qr)).IsTrue();
        await Assert.That(qr).IsEqualTo(expected.Single(static r => r.Symbology == Symbology.StandardQR).Text);
        await Assert.That(MicroQRCodeDecoder.TryDecode(subset, out string micro)).IsTrue();
        await Assert.That(micro).IsEqualTo(expected.Single(static r => r.Symbology == Symbology.MicroQR).Text);
        await Assert.That(RmQRCodeDecoder.TryDecode(subset, out string rm)).IsTrue();
        await Assert.That(rm).IsEqualTo(expected.Single(static r => r.Symbology == Symbology.RmQR).Text);
    }
}
