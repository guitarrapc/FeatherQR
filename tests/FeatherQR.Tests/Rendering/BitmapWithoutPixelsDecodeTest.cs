using FeatherQR.SkiaSharp;
using SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// A bitmap that has a size but no pixel memory is a bad argument, not an image with no symbol: every bitmap read throws naming <c>bitmap</c>.
/// </summary>
/// <remarks>
/// The bitmaps are 64 × 64, past the smallest size each read searches, so the size check does not answer first.
/// </remarks>
public class BitmapWithoutPixelsDecodeTest
{
    public static IEnumerable<Func<SKBitmap>> Bitmaps() =>
    [
        () =>
        {
            var bitmap = new SKBitmap();
            bitmap.InstallPixels(new SKImageInfo(64, 64), IntPtr.Zero);
            return bitmap;
        },
        () =>
        {
            var bitmap = new SKBitmap();
            bitmap.TryAllocPixels(new SKImageInfo(64, 64, SKColorType.Unknown));
            return bitmap;
        },
    ];

    public static IEnumerable<(string Name, Action<SKBitmap> Read)> Reads() =>
    [
        ("QR TryDecode", b => QRCodeDecoder.TryDecode(b, out string _)),
        ("QR TryDecode info", b => QRCodeDecoder.TryDecode(b, out string _, out _)),
        ("QR TryDecodeBytes", b => QRCodeDecoder.TryDecodeBytes(b, out _, out _)),
        ("QR DecodeSymbols", b => QRCodeDecoder.DecodeSymbols(b)),
        ("Micro QR TryDecode", b => MicroQRCodeDecoder.TryDecode(b, out string _)),
        ("Micro QR TryDecode info", b => MicroQRCodeDecoder.TryDecode(b, out string _, out _)),
        ("Micro QR TryDecodeBytes", b => MicroQRCodeDecoder.TryDecodeBytes(b, out _, out _)),
        ("Micro QR DecodeSymbols", b => MicroQRCodeDecoder.DecodeSymbols(b)),
        ("rMQR TryDecode", b => RmQRCodeDecoder.TryDecode(b, out string _)),
        ("rMQR TryDecode info", b => RmQRCodeDecoder.TryDecode(b, out string _, out _)),
        ("rMQR TryDecodeBytes", b => RmQRCodeDecoder.TryDecodeBytes(b, out _, out _)),
        ("rMQR DecodeSymbols", b => RmQRCodeDecoder.DecodeSymbols(b)),
        ("Every kind DecodeSymbols", b => SymbolDecoder.DecodeSymbols(b)),
    ];

    [Test]
    public async Task Read_BitmapWithoutPixels_ThrowsNamingTheBitmap()
    {
        foreach (var make in Bitmaps())
        {
            using var bitmap = make();
            // Premise: the bitmap has its size and no pixels
            await Assert.That(bitmap.Width).IsEqualTo(64);
            await Assert.That(bitmap.PeekPixels()).IsNull();

            foreach (var (name, read) in Reads())
            {
                var thrown = Assert.Throws<ArgumentException>(() => read(bitmap));
                await Assert.That(thrown.GetType()).IsEqualTo(typeof(ArgumentException)).Because(name);
                await Assert.That(thrown.ParamName).IsEqualTo("bitmap").Because(name);
            }
        }
    }

    /// <summary>A bitmap too small to hold a symbol is answered by its size, pixels or not, as before.</summary>
    [Test]
    public async Task TryDecode_BitmapTooSmallForASymbol_IsNotRead()
    {
        using var bitmap = new SKBitmap();
        bitmap.InstallPixels(new SKImageInfo(8, 8), IntPtr.Zero);

        await Assert.That(QRCodeDecoder.TryDecode(bitmap, out string _, out var info)).IsFalse();
        await Assert.That(info.Status).IsEqualTo(DecodeStatus.NotDetected);
    }
}
