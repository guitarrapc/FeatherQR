using FeatherQR.SkiaSharp;
using SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The public reads for every symbol take a token, on all four decoders and in both forms, so a caller who opens images
/// with a library of their own stops a search as the stream reads of the rendering package do.
/// </summary>
/// <remarks>
/// A token canceled before the call stops the read at its first check, before the image's one symbol is tried.
/// <see cref="SeveralSymbolsCancellationTest"/> holds the stop between two symbols.
/// </remarks>
public class DecodeImageSymbolsCancellationTest
{
    private delegate int Read(ReadOnlySpan<byte> luminance, int width, int height, CancellationToken token);

    private static readonly (string Name, Func<SKBitmap> Image, Read Array, Read Span)[] cases =
    [
        ("Standard QR", () => new QRCodeImageBuilder("https://example.com").WithModulePixelSize(6).ToBitmap(),
            (l, w, h, t) => QRCodeDecoder.DecodeImageSymbols(l, w, h, cancellationToken: t).Length,
            (l, w, h, t) => QRCodeDecoder.DecodeImageSymbols(l, w, h, new QRCodeDecodeResult[4], cancellationToken: t)),
        ("Micro QR", () => new MicroQRCodeImageBuilder("12345").WithModulePixelSize(6).ToBitmap(),
            (l, w, h, t) => MicroQRCodeDecoder.DecodeImageSymbols(l, w, h, cancellationToken: t).Length,
            (l, w, h, t) => MicroQRCodeDecoder.DecodeImageSymbols(l, w, h, new MicroQRCodeDecodeResult[4], cancellationToken: t)),
        ("rMQR", () => new RmQRCodeImageBuilder("FeatherQR").WithModulePixelSize(6).ToBitmap(),
            (l, w, h, t) => RmQRCodeDecoder.DecodeImageSymbols(l, w, h, cancellationToken: t).Length,
            (l, w, h, t) => RmQRCodeDecoder.DecodeImageSymbols(l, w, h, new RmQRCodeDecodeResult[4], cancellationToken: t)),
        ("every symbology, Standard QR image", () => new QRCodeImageBuilder("https://example.com").WithModulePixelSize(6).ToBitmap(),
            (l, w, h, t) => SymbolDecoder.DecodeImageSymbols(l, w, h, cancellationToken: t).Length,
            (l, w, h, t) => SymbolDecoder.DecodeImageSymbols(l, w, h, new SymbolDecodeResult[4], cancellationToken: t)),
        ("every symbology, rMQR image", () => new RmQRCodeImageBuilder("FeatherQR").WithModulePixelSize(6).ToBitmap(),
            (l, w, h, t) => SymbolDecoder.DecodeImageSymbols(l, w, h, cancellationToken: t).Length,
            (l, w, h, t) => SymbolDecoder.DecodeImageSymbols(l, w, h, new SymbolDecodeResult[4], cancellationToken: t)),
    ];

    public static IEnumerable<int> Cases() => Enumerable.Range(0, cases.Length);

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task ATokenLeftAlone_ReadsTheSymbol(int index)
    {
        var (name, image, array, span) = cases[index];
        using var bitmap = image();
        var luminance = DecodeImageSymbolsTest.Luminance(bitmap);

        await Assert.That(array(luminance, bitmap.Width, bitmap.Height, CancellationToken.None)).IsEqualTo(1).Because(name);
        await Assert.That(span(luminance, bitmap.Width, bitmap.Height, CancellationToken.None)).IsEqualTo(1).Because(name);

        using var live = new CancellationTokenSource();
        await Assert.That(array(luminance, bitmap.Width, bitmap.Height, live.Token)).IsEqualTo(1).Because(name);
        await Assert.That(span(luminance, bitmap.Width, bitmap.Height, live.Token)).IsEqualTo(1).Because(name);
    }

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task ACanceledToken_StopsTheRead(int index)
    {
        var (name, image, array, span) = cases[index];
        using var bitmap = image();
        var luminance = DecodeImageSymbolsTest.Luminance(bitmap);
        using var canceled = new CancellationTokenSource();
        canceled.Cancel();

        var fromArray = Assert.Throws<OperationCanceledException>(() => array(luminance, bitmap.Width, bitmap.Height, canceled.Token));
        var fromSpan = Assert.Throws<OperationCanceledException>(() => span(luminance, bitmap.Width, bitmap.Height, canceled.Token));

        await Assert.That(fromArray.CancellationToken).IsEqualTo(canceled.Token).Because(name);
        await Assert.That(fromSpan.CancellationToken).IsEqualTo(canceled.Token).Because(name);
    }
}
