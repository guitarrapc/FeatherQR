using FeatherQR.SkiaSharp;
using SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// Every bitmap and stream entry that reads Standard QR takes the effort through to the decode (<see cref="ImageDecodeOptionsTest"/>).
/// Each Standard QR entry reads a dim label at the standard effort and leaves it at the fast one, and each entry of every symbology reads it at both. Every entry reads a clear label at both.
/// </summary>
public class ImageDecodeOptionsExtensionsTest
{
    [Test]
    public async Task StandardQR_DimLabel_OnlyTheQRCodeEntriesLeaveItAtFast()
    {
        var scene = ImageDecodeOptionsTest.StandardQRDimLabel();
        using var bitmap = ToBitmap(scene);
        var png = ToPng(bitmap);

        await Assert.That(await ReadsOfEveryEntry(bitmap, png, ImageDecodeOptions.Default)).IsEquivalentTo(Enumerable.Repeat(1, 17), TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(await ReadsOfEveryEntry(bitmap, png, ImageDecodeOptionsTest.Fast)).IsEquivalentTo([.. Enumerable.Repeat(0, 12), .. Enumerable.Repeat(1, 5)], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>A clear label reads before any stage the fast effort leaves out, so every entry reads it at both efforts.</summary>
    [Test]
    public async Task StandardQR_ClearLabel_EveryEntryReadsItAtBothEfforts()
    {
        var scene = ImageDecodeOptionsTest.StandardQRClearLabel();
        using var bitmap = ToBitmap(scene);
        var png = ToPng(bitmap);

        await Assert.That(await ReadsOfEveryEntry(bitmap, png, ImageDecodeOptions.Default)).IsEquivalentTo(Enumerable.Repeat(1, 17), TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(await ReadsOfEveryEntry(bitmap, png, ImageDecodeOptionsTest.Fast)).IsEquivalentTo(Enumerable.Repeat(1, 17), TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    private static SKBitmap ToBitmap(DimRegionDecodeTest.Scene scene)
    {
        var bitmap = new SKBitmap(new SKImageInfo(scene.Width, scene.Height, SKColorType.Gray8, SKAlphaType.Opaque));
        for (var row = 0; row < scene.Height; row++)
            scene.Luminance.AsSpan(row * scene.Width, scene.Width).CopyTo(bitmap.GetPixelSpan().Slice(row * bitmap.RowBytes, scene.Width));
        return bitmap;
    }

    private static byte[] ToPng(SKBitmap bitmap)
    {
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static async Task<int[]> ReadsOfEveryEntry(SKBitmap bitmap, byte[] png, ImageDecodeOptions options)
    {
        var limits = ImageStreamReadLimits.Default;
        return
        [
            QRCodeDecoder.TryDecode(bitmap, out _, options) ? 1 : 0,
            QRCodeDecoder.TryDecode(bitmap, out _, out _, options) ? 1 : 0,
            QRCodeDecoder.TryDecodeBytes(bitmap, out _, out _, options) ? 1 : 0,
            QRCodeDecoder.Decode(new MemoryStream(png), options: options).Success ? 1 : 0,
            QRCodeDecoder.Decode(new MemoryStream(png), limits, options).Success ? 1 : 0,
            (await QRCodeDecoder.DecodeAsync(new MemoryStream(png), options: options)).Success ? 1 : 0,
            (await QRCodeDecoder.DecodeAsync(new MemoryStream(png), limits, options: options)).Success ? 1 : 0,
            QRCodeDecoder.DecodeSymbols(bitmap, options).Length,
            QRCodeDecoder.DecodeSymbols(new MemoryStream(png), options: options).Length,
            QRCodeDecoder.DecodeSymbols(new MemoryStream(png), limits, options).Length,
            (await QRCodeDecoder.DecodeSymbolsAsync(new MemoryStream(png), options: options)).Length,
            (await QRCodeDecoder.DecodeSymbolsAsync(new MemoryStream(png), limits, options: options)).Length,
            SymbolDecoder.DecodeSymbols(bitmap, options).Length,
            SymbolDecoder.DecodeSymbols(new MemoryStream(png), options: options).Length,
            SymbolDecoder.DecodeSymbols(new MemoryStream(png), limits, options).Length,
            (await SymbolDecoder.DecodeSymbolsAsync(new MemoryStream(png), options: options)).Length,
            (await SymbolDecoder.DecodeSymbolsAsync(new MemoryStream(png), limits, options: options)).Length,
        ];
    }
}
