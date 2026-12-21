using System.Diagnostics;
using FeatherQR.Internals.StandardQR;
using FeatherQR.SkiaSharp;
using FeatherQR.SkiaSharp.Internals;
using SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The token of a read for every symbol: checked before each symbol is tried, so a cancel stops the search between symbols, and handed to the search from the stream read.
/// </summary>
public class SeveralSymbolsCancellationTest
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Span_CanceledOnceTheFirstSymbolIsRead_StopsBeforeTheRest(bool mixed)
    {
        var (sheet, texts) = DecodeImageSymbolsTest.Sheet(8, 6);
        using var _ = sheet;
        var luminance = DecodeImageSymbolsTest.Luminance(sheet);
        var resultCount = mixed
            ? SymbolDecoder.DecodeImageSymbols(luminance, sheet.Width, sheet.Height).Length
            : QRCodeDecoder.DecodeImageSymbols(luminance, sheet.Width, sheet.Height).Length;
        await Assert.That(resultCount).IsEqualTo(texts.Length);

        // The cancel comes from another thread, which a busy machine can leave waiting until the last symbol is read.
        // Such a try proves nothing, so tries go on until one cancels in time, and a search that never stops between symbols runs out of time
        var clock = Stopwatch.StartNew();
        var tries = 0;
        while (true)
        {
            tries++;
            var (caught, written) = CancelOnceTheFirstSymbolIsRead(luminance, sheet.Width, sheet.Height, mixed);
            await Assert.That(caught is null or OperationCanceledException).IsTrue();
            if (caught is OperationCanceledException && written > 0 && written < texts.Length)
                break;
            if (clock.Elapsed > TimeSpan.FromSeconds(20))
                Assert.Fail($"None of {tries} tries stopped between the symbols of the sheet.");
        }
    }

    private static (Exception? Caught, int Written) CancelOnceTheFirstSymbolIsRead(byte[] luminance, int width, int height, bool mixed)
    {
        var room = new QRCodeDecodeResult[64];
        var mixedRoom = new SymbolDecodeResult[64];
        using var cancellation = new CancellationTokenSource();
        using var started = new ManualResetEventSlim();
        var done = false;
        // The span form writes each symbol into the caller's room as it reads it, so a first entry is the moment to cancel
        var watcher = new Thread(() =>
        {
            started.Set();
            while ((mixed ? mixedRoom[0].Text : room[0].Text) is null && !Volatile.Read(ref done))
                Thread.SpinWait(20);
            cancellation.Cancel();
        });
        watcher.Start();
        started.Wait();

        Exception? caught = null;
        try
        {
            if (mixed)
                SymbolDecoder.DecodeImageSymbols(luminance, width, height, mixedRoom, cancellationToken: cancellation.Token);
            else
                QRCodeDecoder.DecodeImageSymbols(luminance, width, height, room, cancellationToken: cancellation.Token);
        }
        catch (Exception e)
        {
            caught = e;
        }
        Volatile.Write(ref done, true);
        watcher.Join();

        var written = mixed ? mixedRoom.Count(static r => r.Text is not null) : room.Count(static r => r.Text is not null);
        return (caught, written);
    }

    [Test]
    public async Task CanceledBeforeTheCall_ThrowsAndWritesNothing()
    {
        var (sheet, _) = DecodeImageSymbolsTest.Sheet(3, 2);
        using var __ = sheet;
        var luminance = DecodeImageSymbolsTest.Luminance(sheet);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var room = new QRCodeDecodeResult[8];

        Assert.Throws<OperationCanceledException>(() => QRImageDecoder.DecodeSymbols(luminance, sheet.Width, sheet.Height, room, cancellation.Token));
        Assert.Throws<OperationCanceledException>(() => QRImageDecoder.DecodeSymbols(luminance, sheet.Width, sheet.Height, cancellation.Token));

        await Assert.That(room.All(static r => r.Text is null)).IsTrue();
    }

    [Test]
    public async Task ImageWithNoCandidate_CanceledBeforeTheCall_Throws()
    {
        // Nothing reads on a blank image, so this holds the check to readings whose tries find no symbol
        var blank = new byte[600 * 400];
        blank.AsSpan().Fill(255);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.Throws<OperationCanceledException>(() => QRImageDecoder.DecodeSymbols(blank, 600, 400, new QRCodeDecodeResult[4], cancellation.Token));
        Assert.Throws<OperationCanceledException>(() => QRImageDecoder.DecodeSymbols(blank, 600, 400, cancellation.Token));
    }

    [Test]
    public async Task Bitmap_TokenReachesTheSearch()
    {
        // The bitmap's conversion to luminance checks no token, so a canceled one is seen by the search alone
        var (sheet, _) = DecodeImageSymbolsTest.Sheet(3, 2);
        using var __ = sheet;
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.Throws<OperationCanceledException>(() => QRCodeDecoderExtensions.DecodeEverySymbol(sheet, cancellation.Token));
    }

    [Test]
    public async Task StreamRead_HandsItsTokenToTheRead()
    {
        var png = QRCodeImageBuilder.GetPngBytes("https://github.com/guitarrapc/FeatherQR");
        using var cancellation = new CancellationTokenSource();
        CancellationToken viaAsync = default;
        var viaSync = new CancellationTokenSource().Token;

        await EncodedImage.ReadAsync(new MemoryStream(png), ImageStreamReadLimits.Default, default, (_, token, _) => viaAsync = token, cancellation.Token);
        EncodedImage.Read(new MemoryStream(png), ImageStreamReadLimits.Default, default, (_, token, _) => viaSync = token);

        await Assert.That(viaAsync).IsEqualTo(cancellation.Token);
        await Assert.That(viaSync).IsEqualTo(CancellationToken.None);
    }
}
