using TUnit.Assertions.Enums;

namespace FeatherQR.Tests;

/// <summary>
/// The public reads for the bytes of every symbol of a grayscale image, on all four decoders and in both forms.
/// </summary>
/// <remarks>
/// The search is the text reads', held by their own tests. These hold what differs: the bytes come back as written,
/// a symbol the text reads leave out is read, and a text read after a bytes read is a text read again.
/// </remarks>
public class DecodeImageSymbolsBytesTest
{
    private const int PixelsPerModule = 4;

    /// <summary>An assignment with no charset here, so the text reads refuse the symbol.</summary>
    private const int BinaryAssignment = 899;

    private static readonly byte[] everyByte = [.. Enumerable.Range(0, 256).Select(static i => (byte)i)];
    private static readonly byte[] ascii = "FQR BYTES"u8.ToArray();
    private static readonly byte[] highBytes = [0xFF, 0xFE, 0x80, 0x00, 0xC3, 0x28];

    /// <summary>Symbols on a white page side by side, each with its quiet zone, as luminance.</summary>
    private static (byte[] Luminance, int Width, int Height) Sheet(params (int Columns, int Rows, Func<int, int, bool> IsDark)[] symbols)
    {
        const int Gap = 8;
        var columns = symbols.Sum(static s => s.Columns + Gap) + Gap;
        var rows = symbols.Max(static s => s.Rows) + 2 * Gap;
        int width = columns * PixelsPerModule, height = rows * PixelsPerModule;
        var luminance = new byte[width * height];
        luminance.AsSpan().Fill(255);
        var left = Gap;
        foreach (var (symbolColumns, symbolRows, isDark) in symbols)
        {
            for (var y = 0; y < symbolRows * PixelsPerModule; y++)
            {
                for (var x = 0; x < symbolColumns * PixelsPerModule; x++)
                {
                    if (isDark(y / PixelsPerModule, x / PixelsPerModule))
                        luminance[(Gap * PixelsPerModule + y) * width + left * PixelsPerModule + x] = 0;
                }
            }
            left += symbolColumns + Gap;
        }
        return (luminance, width, height);
    }

    private static (int, int, Func<int, int, bool>) Drawn(QRCodeData qr) => (qr.Size, qr.Size, (row, col) => qr[row, col]);

    private static (int, int, Func<int, int, bool>) Drawn(MicroQRCodeData micro) => (micro.Size, micro.Size, (row, col) => micro[row, col]);

    private static (int, int, Func<int, int, bool>) Drawn(RmQRCodeData rmqr) => (rmqr.Width, rmqr.Height, (row, col) => rmqr[row, col]);

    private static (byte[] Luminance, int Width, int Height) StandardSheet() => Sheet(
        Drawn(QRCodeGenerator.Create(everyByte, QREccLevel.M, eciAssignment: BinaryAssignment)),
        Drawn(QRCodeGenerator.Create(ascii, QREccLevel.M)),
        Drawn(QRCodeGenerator.Create(highBytes, QREccLevel.M, eciAssignment: BinaryAssignment)));

    private static (byte[] Luminance, int Width, int Height) RmqrSheet() => Sheet(
        Drawn(RmQRCodeGenerator.Create(highBytes, RmQREccLevel.M, eciAssignment: BinaryAssignment)),
        Drawn(RmQRCodeGenerator.Create(ascii, RmQREccLevel.M)));

    private static (byte[] Luminance, int Width, int Height) MicroSheet() => Sheet(
        Drawn(MicroQRCodeGenerator.Create(highBytes, MicroQREccLevel.L)),
        Drawn(MicroQRCodeGenerator.Create(ascii, MicroQREccLevel.L)));

    private static (byte[] Luminance, int Width, int Height) MixedSheet() => Sheet(
        Drawn(QRCodeGenerator.Create(everyByte, QREccLevel.M, eciAssignment: BinaryAssignment)),
        Drawn(MicroQRCodeGenerator.Create(ascii, MicroQREccLevel.L)),
        Drawn(RmQRCodeGenerator.Create(highBytes, RmQREccLevel.M, eciAssignment: BinaryAssignment)));

    private static string Hex(byte[] bytes) => Convert.ToHexString(bytes);

    [Test]
    public async Task StandardQr_ReadsTheBytesOfEverySymbol_IncludingThoseTheTextReadLeavesOut()
    {
        var (luminance, width, height) = StandardSheet();
        // The premise: the text read leaves out the two symbols under an assignment with no charset
        var texts = QRCodeDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(texts.Select(static r => r.Text)).IsEquivalentTo(["FQR BYTES"], CollectionOrdering.Matching);

        var read = QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height);

        // The order found is not promised across passes, so the three are compared as a set
        await Assert.That(read.Select(static r => Hex(r.Bytes))).IsEquivalentTo([Hex(everyByte), Hex(ascii), Hex(highBytes)], CollectionOrdering.Any);
        await Assert.That(read.All(static r => r.Success && r.Info.Status == DecodeStatus.Success)).IsTrue();
        await Assert.That(read.Single(static r => r.Bytes.Length == 256).Info.EciAssignment).IsEqualTo(BinaryAssignment);
        // The symbol both reads return sits where the text read found it
        await Assert.That(read.Single(static r => Hex(r.Bytes) == Hex(ascii)).Info).IsEqualTo(texts[0].Info);
    }

    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(8)]
    public async Task StandardQr_Span_HoldsTheFirstResultsTheArrayHolds(int room)
    {
        var (luminance, width, height) = StandardSheet();
        var all = QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height);
        var symbols = new QRCodeDecodeBytesResult[room];

        var count = QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, symbols);

        await Assert.That(count).IsEqualTo(Math.Min(room, all.Length));
        await Assert.That(symbols.Take(count).Select(static r => Hex(r.Bytes))).IsEquivalentTo(all.Take(count).Select(static r => Hex(r.Bytes)), CollectionOrdering.Matching);
        await Assert.That(symbols.Take(count).Select(static r => r.Info)).IsEquivalentTo(all.Take(count).Select(static r => r.Info), CollectionOrdering.Matching);
        // The room past the symbols read is left as it was
        await Assert.That(symbols.Skip(count).All(static r => r.Bytes is null && !r.Success)).IsTrue();
    }

    [Test]
    public async Task Rmqr_ReadsTheBytesOfEverySymbol_InBothForms()
    {
        var (luminance, width, height) = RmqrSheet();
        await Assert.That(RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length).IsEqualTo(1);

        var read = RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height);
        var room = new RmQRCodeDecodeBytesResult[4];
        var count = RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, room);

        await Assert.That(read.Select(static r => Hex(r.Bytes))).IsEquivalentTo([Hex(highBytes), Hex(ascii)], CollectionOrdering.Any);
        await Assert.That(read.All(static r => r.Success)).IsTrue();
        await Assert.That(room.Take(count).Select(static r => Hex(r.Bytes))).IsEquivalentTo(read.Select(static r => Hex(r.Bytes)), CollectionOrdering.Matching);
    }

    [Test]
    public async Task MicroQr_ReadsTheBytesOfEverySymbol_InBothForms()
    {
        var (luminance, width, height) = MicroSheet();

        var read = MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height);
        var room = new MicroQRCodeDecodeBytesResult[4];
        var count = MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, room);

        await Assert.That(read.Select(static r => Hex(r.Bytes))).IsEquivalentTo([Hex(highBytes), Hex(ascii)], CollectionOrdering.Any);
        await Assert.That(read.All(static r => r.Success)).IsTrue();
        await Assert.That(room.Take(count).Select(static r => Hex(r.Bytes))).IsEquivalentTo(read.Select(static r => Hex(r.Bytes)), CollectionOrdering.Matching);
    }

    /// <summary>A result holds its symbology's own result, whose bytes and corners are its own, and the other two are default.</summary>
    [Test]
    public async Task EverySymbology_ReadsTheBytesOfEverySymbol_AsItsOwnSymbology()
    {
        var (luminance, width, height) = MixedSheet();

        var read = SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height);
        var room = new SymbolDecodeBytesResult[4];
        var count = SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, room);

        await Assert.That(read.Select(static r => (r.Symbology, Hex(r.Bytes)))).IsEquivalentTo(
            [(Symbology.StandardQR, Hex(everyByte)), (Symbology.MicroQR, Hex(ascii)), (Symbology.RmQR, Hex(highBytes))], CollectionOrdering.Any);
        foreach (var symbol in read)
        {
            await Assert.That(symbol.Success).IsTrue();
            await Assert.That(symbol.StandardQR.Success).IsEqualTo(symbol.Symbology == Symbology.StandardQR);
            await Assert.That(symbol.MicroQR.Success).IsEqualTo(symbol.Symbology == Symbology.MicroQR);
            await Assert.That(symbol.RmQR.Success).IsEqualTo(symbol.Symbology == Symbology.RmQR);
            var (bytes, corners) = symbol.Symbology switch
            {
                Symbology.StandardQR => (symbol.StandardQR.Bytes, symbol.StandardQR.Info.Corners),
                Symbology.MicroQR => (symbol.MicroQR.Bytes, symbol.MicroQR.Info.Corners),
                _ => (symbol.RmQR.Bytes, symbol.RmQR.Info.Corners),
            };
            await Assert.That(ReferenceEquals(symbol.Bytes, bytes)).IsTrue();
            await Assert.That(symbol.Corners).IsEqualTo(corners);
        }
        await Assert.That(room.Take(count).Select(static r => (r.Symbology, Hex(r.Bytes)))).IsEquivalentTo(read.Select(static r => (r.Symbology, Hex(r.Bytes))), CollectionOrdering.Matching);
    }

    [Test]
    public async Task DefaultResults_AreNoRead()
    {
        await Assert.That(default(QRCodeDecodeBytesResult).Success).IsFalse();
        await Assert.That(default(MicroQRCodeDecodeBytesResult).Success).IsFalse();
        await Assert.That(default(RmQRCodeDecodeBytesResult).Success).IsFalse();
        await Assert.That(default(SymbolDecodeBytesResult).Success).IsFalse();
        await Assert.That(default(SymbolDecodeBytesResult).Bytes).IsNull();
    }

    [Test]
    public async Task ImageWithNoSymbol_ReadsNothing()
    {
        var blank = new byte[64 * 64];
        blank.AsSpan().Fill(255);

        await Assert.That(QRCodeDecoder.DecodeImageSymbolsBytes(blank, 64, 64)).IsEmpty();
        await Assert.That(MicroQRCodeDecoder.DecodeImageSymbolsBytes(blank, 64, 64)).IsEmpty();
        await Assert.That(RmQRCodeDecoder.DecodeImageSymbolsBytes(blank, 64, 64)).IsEmpty();
        await Assert.That(SymbolDecoder.DecodeImageSymbolsBytes(blank, 64, 64)).IsEmpty();
        await Assert.That(SymbolDecoder.DecodeImageSymbolsBytes(blank, 64, 64, new SymbolDecodeBytesResult[2])).IsEqualTo(0);
    }

    /// <summary>
    /// The bytes output is a state of the calling thread. Each bytes read ends it, when it returns and when it is canceled,
    /// so the text read that follows on the thread gives text and still leaves out what it left out before.
    /// </summary>
    [Test]
    public async Task TextReadAfterABytesRead_IsATextReadAgain()
    {
        var (luminance, width, height) = MixedSheet();
        var before = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        using var canceled = new CancellationTokenSource();
        canceled.Cancel();

        Action[] bytesReads =
        [
            () => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height),
            () => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new QRCodeDecodeBytesResult[4]),
            () => MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height),
            () => MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new MicroQRCodeDecodeBytesResult[4]),
            () => RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height),
            () => RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new RmQRCodeDecodeBytesResult[4]),
            () => SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height),
            () => SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, new SymbolDecodeBytesResult[4]),
            () => Assert.Throws<OperationCanceledException>(() => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new QRCodeDecodeBytesResult[4], cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new MicroQRCodeDecodeBytesResult[4], cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new RmQRCodeDecodeBytesResult[4], cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, cancellationToken: canceled.Token)),
            () => Assert.Throws<OperationCanceledException>(() => SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, new SymbolDecodeBytesResult[4], cancellationToken: canceled.Token)),
        ];

        // The premise: the text read gives the Micro QR code alone
        await Assert.That(before.Select(static r => r.Text)).IsEquivalentTo(["FQR BYTES"], CollectionOrdering.Matching);
        for (var i = 0; i < bytesReads.Length; i++)
        {
            bytesReads[i]();
            var after = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
            await Assert.That(after).IsEquivalentTo(before, CollectionOrdering.Matching).Because($"bytes read {i}");
        }
    }

    [Test]
    public async Task LuminanceShorterThanTheDimensions_Throws()
    {
        var luminance = new byte[10];

        await Assert.That(() => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, 8, 8)).Throws<ArgumentException>();
        await Assert.That(() => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, 8, 8, new QRCodeDecodeBytesResult[1])).Throws<ArgumentException>();
        await Assert.That(() => MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, 8, 8)).Throws<ArgumentException>();
        await Assert.That(() => MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, 8, 8, new MicroQRCodeDecodeBytesResult[1])).Throws<ArgumentException>();
        await Assert.That(() => RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, 8, 8)).Throws<ArgumentException>();
        await Assert.That(() => RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, 8, 8, new RmQRCodeDecodeBytesResult[1])).Throws<ArgumentException>();
        await Assert.That(() => SymbolDecoder.DecodeImageSymbolsBytes(luminance, 8, 8)).Throws<ArgumentException>();
        await Assert.That(() => SymbolDecoder.DecodeImageSymbolsBytes(luminance, 8, 8, new SymbolDecodeBytesResult[1])).Throws<ArgumentException>();
        await Assert.That(() => QRCodeDecoder.DecodeImageSymbolsBytes(luminance, 0, 8)).Throws<ArgumentOutOfRangeException>();
    }
}
