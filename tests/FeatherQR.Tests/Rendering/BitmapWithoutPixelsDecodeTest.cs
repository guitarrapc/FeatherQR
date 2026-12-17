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

    /// <summary>A large bitmap without pixels is refused before the read takes a buffer for its luminance.</summary>
    [Test]
    public async Task Read_LargeBitmapWithoutPixels_ThrowsBeforeTakingABuffer()
    {
        using var bitmap = new SKBitmap();
        // 1.6 GB of luminance, past the largest array the shared pool keeps, so a buffer taken for it is a new allocation each read
        bitmap.InstallPixels(new SKImageInfo(40_000, 40_000), IntPtr.Zero);
        await Assert.That(bitmap.PeekPixels()).IsNull();

        foreach (var (name, read) in Reads())
        {
            var (threw, allocated) = Measure(bitmap, read);
            await Assert.That(threw).IsTrue().Because(name);
            await Assert.That(allocated).IsLessThan(1_000_000).Because(name);
        }

        static (bool Threw, long Allocated) Measure(SKBitmap bitmap, Action<SKBitmap> read)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();
            var threw = false;
            try
            {
                read(bitmap);
            }
            catch (ArgumentException)
            {
                threw = true;
            }
            return (threw, GC.GetAllocatedBytesForCurrentThread() - before);
        }
    }

    /// <summary>A bitmap at a size no read searches is answered by its size, pixels or not: 6 × 6 is below the smallest symbol of every symbology, and 50,000 × 50,000 has more pixels than an int counts.</summary>
    [Test]
    [Arguments(6)]
    [Arguments(50_000)]
    public async Task Read_BitmapAtASizeNotSearched_IsNotRead(int side)
    {
        using var bitmap = new SKBitmap();
        bitmap.InstallPixels(new SKImageInfo(side, side), IntPtr.Zero);
        // Premise: the bitmap has its size and no pixels
        await Assert.That(bitmap.Width).IsEqualTo(side);
        await Assert.That(bitmap.PeekPixels()).IsNull();

        foreach (var (name, read) in Reads())
            await Assert.That(() => read(bitmap)).ThrowsNothing().Because(name);
        await Assert.That(QRCodeDecoder.TryDecode(bitmap, out string _, out var info)).IsFalse();
        await Assert.That(info.Status).IsEqualTo(DecodeStatus.NotDetected);
    }
}
