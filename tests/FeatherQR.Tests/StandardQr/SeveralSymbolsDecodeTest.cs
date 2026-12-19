using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;
using FeatherQR.SkiaSharp.Internals;
using SkiaSharp;

namespace FeatherQR.Tests;

/// <summary>
/// The entry that returns every symbol of an image in one call (<see cref="QRImageDecoder.DecodeSymbols(ReadOnlySpan{byte}, int, int, Span{QRCodeDecodeResult}, CancellationToken, in ImageDecodeOptions)"/>): each drawn symbol once, with its own corners, whichever pass reads it, and nothing that is not drawn.
/// Its first result is what the one-symbol call reads of the same image, unless a pass of that call ends on a verdict or on candidates it gives up on.
/// </summary>
public class SeveralSymbolsDecodeTest
{
    /// <summary>What a result's corner may be off by, in modules of its symbol.</summary>
    private const float CornerToleranceModules = 1f;

    private sealed record Drawn(string Text, (float X, float Y)[] Corners, float ModulePixels);

    private static QRCodeDecodeResult[] Read(byte[] luminance, int width, int height, int room = 128)
    {
        var symbols = new QRCodeDecodeResult[room];
        var count = QRImageDecoder.DecodeSymbols(luminance, width, height, symbols);
        return symbols.AsSpan(0, count).ToArray();
    }

    /// <summary>Every drawn symbol is a result once, with its text and its corners in the drawn order, and there is no other result.</summary>
    private static async Task AssertReadsEach(QRCodeDecodeResult[] read, IReadOnlyList<Drawn> drawn)
    {
        foreach (var symbol in drawn)
        {
            var matches = read.Where(r => r.Text == symbol.Text).ToArray();
            await Assert.That(matches.Length).IsEqualTo(1).Because($"{symbol.Text} is read once");
            var corners = matches[0].Info.Corners;
            ImagePoint[] actual = [corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft];
            for (var i = 0; i < 4; i++)
            {
                var distance = MathF.Sqrt((actual[i].X - symbol.Corners[i].X) * (actual[i].X - symbol.Corners[i].X) + (actual[i].Y - symbol.Corners[i].Y) * (actual[i].Y - symbol.Corners[i].Y));
                await Assert.That(distance).IsLessThanOrEqualTo(CornerToleranceModules * symbol.ModulePixels)
                    .Because($"{symbol.Text} corner {i}: got ({actual[i].X:F1}, {actual[i].Y:F1}), drawn at ({symbol.Corners[i].X:F1}, {symbol.Corners[i].Y:F1})");
            }
            await Assert.That(matches[0].Info.Status).IsEqualTo(DecodeStatus.Success);
        }
        await Assert.That(read.Length).IsEqualTo(drawn.Count).Because($"read {string.Join(", ", read.Select(static r => r.Text))}");
    }

    /// <summary>The first result is the one-symbol call's read of the same image, to the last field.</summary>
    private static async Task AssertFirstIsTheOneSymbolRead(QRCodeDecodeResult[] read, byte[] luminance, int width, int height)
    {
        var success = QRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out var info);
        await Assert.That(success).IsEqualTo(read.Length > 0);
        if (!success)
            return;
        await Assert.That(read[0].Text).IsEqualTo(text);
        await Assert.That(read[0].Info).IsEqualTo(info);
    }

    /// <summary>The symbols of <see cref="TripleSelectionDecodeTest.RenderGrid"/> with where each was drawn: version 1, a 2-module quiet zone, 4 px a module.</summary>
    private static (byte[] Luminance, int Width, int Height, List<Drawn> Drawn) Grid(int across, int down, float keystone, Func<int, int, bool>? showsFinder = null)
    {
        var (luminance, width, height, size) = TripleSelectionDecodeTest.RenderGrid(across, down, keystone, static i => $"FQR GRID {i}", showsFinder);
        var truth = SupersampledGeometry.GridToPixel(across * size, down * size, 4f, 0f, keystone);
        var drawn = new List<Drawn>();
        for (var s = 0; s < across * down; s++)
        {
            float left = s % across * size + 2, top = s / across * size + 2, side = size - 4;
            var corners = new (float X, float Y)[4];
            truth.Transform(left, top, out corners[0].X, out corners[0].Y);
            truth.Transform(left + side, top, out corners[1].X, out corners[1].Y);
            truth.Transform(left + side, top + side, out corners[2].X, out corners[2].Y);
            truth.Transform(left, top + side, out corners[3].X, out corners[3].Y);
            drawn.Add(new Drawn($"FQR GRID {s}", corners, 4f));
        }
        return (luminance, width, height, drawn);
    }

    /// <summary>
    /// Two, three and four symbols and a grid of them, flat and under keystone, where the three finders that meet at a corner of three symbols make a better triple than any symbol's own.
    /// </summary>
    [Test]
    [Arguments(2, 1, 0f)]
    [Arguments(3, 1, 0f)]
    [Arguments(2, 2, 0f)]
    [Arguments(2, 2, 0.1f)]
    [Arguments(3, 3, 0.12f)]
    [Arguments(4, 2, 0.15f)]
    public async Task GridOfSymbols_EachIsReadOnce_WithItsCorners(int across, int down, float keystone)
    {
        var (luminance, width, height, drawn) = Grid(across, down, keystone);

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>
    /// More symbols than one candidate list holds the finders of: 16, 60 and 100 symbols are 48, 180 and 300 finders against a list of <see cref="FinderPatternFinder.MaxFinderCandidates"/>.
    /// </summary>
    [Test]
    [Arguments(4, 4)]
    [Arguments(6, 10)]
    [Arguments(10, 10)]
    public async Task GridPastOneCandidateList_EachIsReadOnce_WithItsCorners(int across, int down)
    {
        var (luminance, width, height, drawn) = Grid(across, down, 0f);
        await Assert.That(3 * drawn.Count).IsGreaterThan(FinderPatternFinder.MaxFinderCandidates);

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>
    /// A grid whose top three rows of four do not read, their data drawn at random: 36 finders that pass every check a finder passes, more than the stages hold at once, scanned before every symbol that reads.
    /// The one-symbol call reads nothing of it. Here the twenty symbols below are read, since a head of the list the stages give up on leaves the list.
    /// </summary>
    [Test]
    public async Task SymbolsThatDoNotRead_DoNotHideTheOnesScannedAfterThem()
    {
        const int Across = 4, Down = 8, Unreadable = 12;
        var symbols = Enumerable.Range(0, Across * Down).Select(static i => Symbol($"FQR GRID {i}", 1, quietZone: 2)).ToArray();
        var size = symbols[0].Size;
        var random = new Random(20261014);
        var noise = new bool[Unreadable * size * size];
        for (var i = 0; i < noise.Length; i++)
            noise[i] = random.Next(2) == 0;
        bool IsDark(int row, int column)
        {
            var symbol = row / size * Across + column / size;
            int r = row % size, c = column % size;
            // Modules 9 to 20 of both axes, behind a 2-module quiet zone, hold 144 of version 1's 208 data modules: drawn at random they leave more errors than the symbol corrects
            if (symbol < Unreadable && r >= 11 && c >= 11 && r < size - 2 && c < size - 2)
                return noise[(symbol * size + r) * size + c];
            return symbols[symbol][r, c];
        }
        var (luminance, width, height) = SupersampledRenderer.Render(IsDark, Across * size, Down * size, 4f, 0f, 0f);
        var truth = SupersampledGeometry.GridToPixel(Across * size, Down * size, 4f, 0f, 0f);
        var drawn = new List<Drawn>();
        for (var s = Unreadable; s < Across * Down; s++)
        {
            float left = s % Across * size + 2, top = s / Across * size + 2, side = size - 4;
            var corners = new (float X, float Y)[4];
            truth.Transform(left, top, out corners[0].X, out corners[0].Y);
            truth.Transform(left + side, top, out corners[1].X, out corners[1].Y);
            truth.Transform(left + side, top + side, out corners[2].X, out corners[2].Y);
            truth.Transform(left, top + side, out corners[3].X, out corners[3].Y);
            drawn.Add(new Drawn($"FQR GRID {s}", corners, 4f));
        }
        var findersThatDoNotRead = 3 * Unreadable;
        await Assert.That(findersThatDoNotRead).IsGreaterThan(FinderPatternFinder.MaxFinderCandidates);
        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out _, out _)).IsFalse().Because("a premise: the one-symbol call does not get past the symbols that do not read");

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
    }

    /// <summary>
    /// A tall sheet of 110 version 1 symbols at 2 px a module, in rows far apart, so that the stride is 9 rows and misses many of their finders, which only the rows between find.
    /// Every symbol is read once, with its corners.
    /// </summary>
    [Test]
    public async Task TallSheetWhoseFindersTheRowsBetweenFind_EverySymbolIsRead()
    {
        const int Across = 10, Down = 11, QuietZone = 2, Gap = 81, Pixels = 2;
        var symbols = Enumerable.Range(0, Across * Down).Select(static i => Symbol($"FQR TALL {i}", 1, QuietZone)).ToArray();
        var size = symbols[0].Size;
        int columns = Across * size, rows = Down * (size + Gap);
        bool IsDark(int row, int column)
        {
            int band = row / (size + Gap), r = row % (size + Gap);
            return r < size && symbols[band * Across + column / size][r, column % size];
        }
        var (luminance, width, height) = NearestNeighbourRenderer.Render(IsDark, columns, rows, Pixels, 0f, 0f);
        var drawn = new List<Drawn>();
        for (var s = 0; s < Across * Down; s++)
        {
            float left = (s % Across * size + QuietZone) * Pixels, top = (s / Across * (size + Gap) + QuietZone) * Pixels, side = (size - 2 * QuietZone) * Pixels;
            drawn.Add(new Drawn($"FQR TALL {s}", [(left, top), (left + side, top), (left + side, top + side), (left, top + side)], Pixels));
        }

        // The premises: the strided scan finds fewer than 256 candidates and the rows between bring them past it, so a list sized by the strided scan alone has no room for the rest
        var (strided, full) = Counts(luminance, width, height);
        await Assert.That(strided).IsLessThan(256);
        await Assert.That(full).IsGreaterThan(256);

        var read = Read(luminance, width, height, room: 256);

        await AssertReadsEach(read, drawn);

        static (int Strided, int Full) Counts(byte[] luminance, int width, int height)
        {
            Span<int> histogram = stackalloc int[Binarizer.HistogramBins];
            Binarizer.FillHistogram(luminance, histogram);
            var threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out var grey);
            var candidates = new FinderPattern[4096];
            var strided = FinderPatternFinder.FindCandidatesStrided(luminance, width, height, threshold, candidates, grey);
            var full = strided;
            FinderPatternFinder.FindCandidatesInSkippedRows(luminance, width, height, threshold, candidates, ref full, grey);
            return (strided, full);
        }
    }

    /// <summary>
    /// Grids turned, the last also under keystone, whose first symbols do not read, their data drawn at random: every symbol that reads is read once, with its corners, and nothing else.
    /// Each grid reads whole only with one step of the search, and reads less without it.
    /// The first two need a second round. The third needs the candidates of symbols an earlier pass read to leave a reading's list before it selects.
    /// The fourth and fifth need those the rows between bring back to leave it, and the sixth needs the triple selected again once they have.
    /// </summary>
    [Test]
    [Arguments(7, 6, 2, 2.72f, 43.7f, 0f, 9, 4014)]
    [Arguments(7, 7, 3, 2.78f, 1.8f, 0f, 6, 2005)]
    [Arguments(5, 5, 1, 3.24f, 23.9f, 0f, 4, 12185)]
    [Arguments(5, 4, 3, 4.91f, 33f, 0f, 7, 13171)]
    [Arguments(5, 7, 3, 4.52f, 29.6f, 0f, 16, 14153)]
    [Arguments(4, 5, 3, 4.01f, 25.4f, 0.041f, 6, 18064)]
    public async Task GridsThatReadWholeOnlyWithEachStep_EverySymbolThatReadsIsRead(int across, int down, int quietZone, float pixelsPerModule, float degrees, float keystone, int unreadable, int seed)
    {
        var symbols = Enumerable.Range(0, across * down).Select(i => Symbol($"FQR GRID {i}", 1, quietZone)).ToArray();
        var size = symbols[0].Size;
        var random = new Random(seed);
        var noise = new bool[across * down * size * size];
        for (var i = 0; i < noise.Length; i++)
            noise[i] = random.Next(2) == 0;
        bool IsDark(int row, int column)
        {
            var symbol = row / size * across + column / size;
            int r = row % size, c = column % size;
            // Modules 9 to 20 of both axes, behind the quiet zone, hold 144 of version 1's 208 data modules: drawn at random they leave more errors than the symbol corrects
            if (symbol < unreadable && r >= quietZone + 9 && c >= quietZone + 9 && r < size - quietZone && c < size - quietZone)
                return noise[(symbol * size + r) * size + c];
            return symbols[symbol][r, c];
        }
        var (luminance, width, height) = SupersampledRenderer.Render(IsDark, across * size, down * size, pixelsPerModule, degrees, keystone);
        var truth = SupersampledGeometry.GridToPixel(across * size, down * size, pixelsPerModule, degrees, keystone);
        var drawn = new List<Drawn>();
        for (var s = unreadable; s < across * down; s++)
        {
            float left = s % across * size + quietZone, top = s / across * size + quietZone, side = size - 2 * quietZone;
            var corners = new (float X, float Y)[4];
            truth.Transform(left, top, out corners[0].X, out corners[0].Y);
            truth.Transform(left + side, top, out corners[1].X, out corners[1].Y);
            truth.Transform(left + side, top + side, out corners[2].X, out corners[2].Y);
            truth.Transform(left, top + side, out corners[3].X, out corners[3].Y);
            drawn.Add(new Drawn($"FQR GRID {s}", corners, pixelsPerModule));
        }

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
    }

    /// <summary>A white canvas with tiles pasted side by side, each tile's drawn corners moved with it.</summary>
    private static (byte[] Luminance, int Width, int Height, List<Drawn> Drawn) Compose(params (byte[] Luminance, int Width, int Height, Drawn Drawn)[] tiles)
    {
        const int Gap = 24;
        var width = tiles.Sum(static t => t.Width) + Gap * (tiles.Length + 1);
        var height = tiles.Max(static t => t.Height) + 2 * Gap;
        var luminance = new byte[width * height];
        Array.Fill(luminance, (byte)255);
        var drawn = new List<Drawn>();
        var x = Gap;
        foreach (var tile in tiles)
        {
            for (var row = 0; row < tile.Height; row++)
                tile.Luminance.AsSpan(row * tile.Width, tile.Width).CopyTo(luminance.AsSpan((Gap + row) * width + x, tile.Width));
            drawn.Add(tile.Drawn with { Corners = [.. tile.Drawn.Corners.Select(c => (c.X + x, c.Y + Gap))] });
            x += tile.Width + Gap;
        }
        return (luminance, width, height, drawn);
    }

    private static QRCodeData Symbol(string text, int version, int quietZone = 0)
        => QRCodeGenerator.Create(text, QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version), QuietZoneSize = quietZone });

    /// <summary>A symbol drawn alone by <see cref="SupersampledRenderer"/>, turned and under keystone.</summary>
    private static (byte[] Luminance, int Width, int Height, Drawn Drawn) Tile(string text, int version, float pixelsPerModule, float degrees, float keystone)
    {
        var qr = Symbol(text, version);
        var (luminance, side) = SupersampledRenderer.Render(qr, pixelsPerModule, degrees, keystone);
        var truth = SupersampledGeometry.GridToPixel(qr.Size, qr.Size, pixelsPerModule, degrees, keystone);
        var corners = new (float X, float Y)[4];
        truth.Transform(0, 0, out corners[0].X, out corners[0].Y);
        truth.Transform(qr.Size, 0, out corners[1].X, out corners[1].Y);
        truth.Transform(qr.Size, qr.Size, out corners[2].X, out corners[2].Y);
        truth.Transform(0, qr.Size, out corners[3].X, out corners[3].Y);
        return (luminance, side, side, new Drawn(text, corners, pixelsPerModule));
    }

    /// <summary>A tile light on dark: the symbol's negative, on a black ground.</summary>
    private static (byte[] Luminance, int Width, int Height, Drawn Drawn) Negative((byte[] Luminance, int Width, int Height, Drawn Drawn) tile)
        => ([.. tile.Luminance.Select(static l => (byte)(255 - l))], tile.Width, tile.Height, tile.Drawn);

    /// <summary>A symbol under a one-pixel texture (<see cref="FineTextureRenderer"/>), which reads only once the image is halved.</summary>
    private static (byte[] Luminance, int Width, int Height, Drawn Drawn) TexturedTile(string text, int version, int pixelsPerModule)
    {
        const int QuietZone = 4;
        var qr = Symbol(text, version, QuietZone);
        var (luminance, width, height) = FineTextureRenderer.Render((row, column) => qr[row, column], qr.Size, qr.Size, pixelsPerModule);
        float near = QuietZone * pixelsPerModule, far = (qr.Size - QuietZone) * pixelsPerModule;
        return (luminance, width, height, new Drawn(text, [(near, near), (far, near), (far, far), (near, far)], pixelsPerModule));
    }

    /// <summary>Symbols of four versions and sizes in one image, one turned and one under keystone.</summary>
    [Test]
    public async Task SymbolsOfDifferentVersionsSizesAndTurns_EachIsReadOnce_WithItsCorners()
    {
        var (luminance, width, height, drawn) = Compose(
            Tile("FQR SEVERAL A", 1, 6f, 0f, 0f),
            Tile("FQR SEVERAL B, a longer text for version five", 5, 4f, 17f, 0f),
            Tile("FQR SEVERAL C", 2, 5f, 0f, 0.1f),
            Tile("FQR SEVERAL D on a version ten symbol, which holds a great deal more than the others do", 10, 3f, 90f, 0f));

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>
    /// A symbol read at reduced scale whose finders, in the pixels of the image halved and of the image quartered, lie inside the outline of a symbol read at full size.
    /// A reduced reading's candidates are in its own pixels, and they are held to the outlines in the image's.
    /// </summary>
    [Test]
    public async Task SymbolReadAtReducedScale_WhoseReducedPositionLiesInsideAnother_IsRead()
    {
        // A version 10 symbol at 8 px a module from (0, 0), its 2-module quiet zone included, and the textured one right of it, 40 px down
        var large = Symbol("FQR REDUCED BESIDE A LARGE SYMBOL", 10, quietZone: 2);
        var (largeLuminance, largeWidth, largeHeight) = NearestNeighbourRenderer.Render((row, column) => large[row, column], large.Size, large.Size, 8f, 0f, 0f);
        var textured = TexturedTile("FQR REDUCED TEXTURED", 3, 8);
        const int Left = 500, Top = 40;
        int width = Left + textured.Width, height = Math.Max(largeHeight, Top + textured.Height);
        var luminance = new byte[width * height];
        Array.Fill(luminance, (byte)255);
        for (var row = 0; row < largeHeight; row++)
            largeLuminance.AsSpan(row * largeWidth, largeWidth).CopyTo(luminance.AsSpan(row * width, largeWidth));
        for (var row = 0; row < textured.Height; row++)
            textured.Luminance.AsSpan(row * textured.Width, textured.Width).CopyTo(luminance.AsSpan((Top + row) * width + Left, textured.Width));
        float near = 2 * 8f, far = (large.Size - 2) * 8f;
        var drawn = new List<Drawn>
        {
            new("FQR REDUCED BESIDE A LARGE SYMBOL", [(near, near), (far, near), (far, far), (near, far)], 8f),
            textured.Drawn with { Corners = [.. textured.Drawn.Corners.Select(static c => (c.X + Left, c.Y + Top))] },
        };

        // The premise: each finder centre of the textured symbol, three and a half modules inside its corners, lies inside the large symbol's outline at half and at a quarter of its position
        var (topLeft, topRight, bottomLeft) = (drawn[1].Corners[0], drawn[1].Corners[1], drawn[1].Corners[3]);
        foreach (var (x, y) in new[] { (topLeft.X + 28f, topLeft.Y + 28f), (topRight.X - 28f, topRight.Y + 28f), (bottomLeft.X + 28f, bottomLeft.Y - 28f) })
        {
            foreach (var scale in new[] { 2f, 4f })
                await Assert.That(x / scale > near && x / scale < far && y / scale > near && y / scale < far).IsTrue().Because($"({x}, {y}) at 1/{scale}");
        }

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
    }

    /// <summary>The global positive pass alone, the first the decoder runs.</summary>
    private static DecodeStatus PositivePass(byte[] luminance, int width, int height)
    {
        Span<int> histogram = stackalloc int[Binarizer.HistogramBins];
        Binarizer.FillHistogram(luminance, histogram);
        return QRImageDecoder.DecodeLuminanceCore(luminance, histogram, width, height, new char[QRCodeDecoder.GetMaxDecodedLength(40)], out _, out _);
    }

    /// <summary>
    /// Three symbols no one pass reads: one dark on light, one light on dark, which the negative reads, and one under a texture, which the image halved reads.
    /// A read does not end the passes, and the symbol the first pass read is not read again by the ones after it.
    /// </summary>
    [Test]
    public async Task SymbolsReadByDifferentPasses_EachIsReadOnce_WithItsCorners()
    {
        var plain = Tile("FQR PASS PLAIN", 2, 6f, 0f, 0f);
        var negative = Negative(Tile("FQR PASS NEGATIVE", 2, 6f, 0f, 0f));
        var textured = TexturedTile("FQR PASS TEXTURED", 3, 8);

        // The premises: alone on the canvas, the negative and the textured symbol read, and not in the first pass
        foreach (var later in new[] { negative, textured })
        {
            var alone = Compose(later);
            await Assert.That(PositivePass(alone.Luminance, alone.Width, alone.Height)).IsNotEqualTo(DecodeStatus.Success).Because($"{later.Drawn.Text} is not read by the first pass");
            await Assert.That(QRCodeDecoder.TryDecodeImage(alone.Luminance, alone.Width, alone.Height, out var aloneText, out _)).IsTrue();
            await Assert.That(aloneText).IsEqualTo(later.Drawn.Text);
        }
        var (luminance, width, height, drawn) = Compose(plain, negative, textured);
        await Assert.That(PositivePass(luminance, width, height)).IsEqualTo(DecodeStatus.Success);

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
        await Assert.That(read[0].Text).IsEqualTo(plain.Drawn.Text);
    }

    /// <summary>
    /// An image of one symbol gives one result, the one-symbol call's: read in the first pass, in the negative, under a texture at half scale, through grey edges, a turn and a keystone, and from version 1 to 40.
    /// The passes after the one that reads it find its finders again, and it is returned once.
    /// </summary>
    [Test]
    [Arguments(1, 4f, 0f, 0f)]
    [Arguments(2, 3f, 30f, 0f)]
    [Arguments(6, 4f, 0f, 0.2f)]
    [Arguments(7, 3f, 45f, 0.1f)]
    [Arguments(14, 3f, 17f, 0f)]
    [Arguments(25, 4f, 23f, 0.15f)]
    [Arguments(40, 3f, 0f, 0f)]
    public async Task OneSymbol_IsOneResult_TheOneSymbolRead(int version, float pixelsPerModule, float degrees, float keystone)
    {
        var tile = Tile($"FQR ONE v{version}", version, pixelsPerModule, degrees, keystone);
        foreach (var (luminance, width, height, drawn) in new[] { Compose(tile), Compose(Negative(tile)) })
        {
            var read = Read(luminance, width, height);

            await AssertReadsEach(read, drawn);
            await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
        }
    }

    /// <summary>
    /// One symbol that the one-symbol search reads through each stage after its first triple, drawn as the test that pins that stage draws it:
    /// the skipped rows (<see cref="TripleSelectionDecodeTest"/>), the triples of a crowded list, here one whole symbol among three that show a finder each, an alternative triple (<see cref="KeystoneFinderDecodeTest"/>), a finder inferred from two (<see cref="InferredFinderDecodeTest"/>) and the regional pass (<see cref="UnevenLightingDecodeTest"/>).
    /// </summary>
    public static IEnumerable<Func<(string Name, byte[] Luminance, int Width, int Height)>> LaterStageScenes()
    {
        yield return () =>
        {
            var (luminance, width, height, _) = TripleSelectionDecodeTest.RenderTall(destroyData: false);
            return ("skipped rows", luminance, width, height);
        };
        yield return () =>
        {
            (int Symbol, int Finder)[] shown = [(0, 0), (0, 1), (0, 2), (1, 2), (2, 1), (3, 0)];
            var (luminance, width, height, _) = TripleSelectionDecodeTest.RenderGrid(2, 2, 0.12f, static i => $"FQR PART {i}", (symbol, finder) => shown.Contains((symbol, finder)));
            return ("crowded list", luminance, width, height);
        };
        foreach (var (version, pixels, degrees, keystone) in new[] { (40, 4.11f, 268.9f, 0.444f), (35, 4f, 250.6f, 0.469f), (38, 3.45f, 93.3f, 0.466f) })
        {
            yield return () =>
            {
                var qr = QRCodeGenerator.Create("FQR KEYSTONE 0123", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version) });
                var (luminance, width, height) = SupersampledRenderer.Render((row, column) => qr[row, column], qr.Size, qr.Size, pixels, degrees, keystone, 0f);
                return ($"alternative triple v{version}", luminance, width, height);
            };
        }
        foreach (var (blanked, degrees, keystone) in new[] { (InferredFinderDecodeTest.Finder.TopLeft, 0f, 0f), (InferredFinderDecodeTest.Finder.TopRight, 335f, 0f), (InferredFinderDecodeTest.Finder.BottomLeft, 200f, 0.18f) })
        {
            yield return () =>
            {
                var (luminance, width, height, _, _) = InferredFinderDecodeTest.Render(blanked, degrees, keystone);
                return ($"inferred {blanked}", luminance, width, height);
            };
        }
        yield return () =>
        {
            var qr = Symbol("FQR ONE SHADOWED", 3, quietZone: 4);
            var (luminance, width, height) = UnevenLightingRenderer.Render((row, column) => qr[row, column], qr.Size, qr.Size, 4, UnevenLight.Shadow, 180f, 0.55f);
            return ("regional pass", luminance, width, height);
        };
    }

    [Test]
    [MethodDataSource(nameof(LaterStageScenes))]
    public async Task OneSymbolReadByALaterStage_IsOneResult_TheOneSymbolRead(string name, byte[] luminance, int width, int height)
    {
        var read = Read(luminance, width, height);

        await Assert.That(read.Length).IsEqualTo(1).Because(name);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>
    /// Two symbols on one sheet with a shadow across the middle of the left one, which only the regional pass reads, and the right one in full light: the regional pass gives its symbol after the first pass gave the other.
    /// </summary>
    [Test]
    public async Task SymbolOnlyTheRegionalPassReads_BesideAPlainOne_BothAreRead()
    {
        const int QuietZone = 4, Pixels = 4;
        var shadowed = Symbol("FQR PASS SHADOWED", 3, QuietZone);
        var plain = Symbol("FQR PASS PLAIN", 3, QuietZone);
        var size = shadowed.Size;
        // Three places in a row, the first empty, so that the shadow's edge, through the middle of the sheet, crosses the symbol in the second
        bool IsDark(int row, int column) => (column / size) switch { 1 => shadowed[row, column - size], 2 => plain[row, column - 2 * size], _ => false };
        var (luminance, width, height) = UnevenLightingRenderer.Render(IsDark, 3 * size, size, Pixels, UnevenLight.Shadow, 180f, 0.55f);
        Drawn At(string text, int place)
        {
            float left = (place * size + QuietZone) * Pixels, right = ((place + 1) * size - QuietZone) * Pixels, top = QuietZone * Pixels, bottom = (size - QuietZone) * Pixels;
            return new Drawn(text, [(left, top), (right, top), (right, bottom), (left, bottom)], Pixels);
        }

        // The premises: with the plain symbol painted out, neither global pass reads the sheet, and the one-symbol call does
        var alone = (byte[])luminance.Clone();
        for (var y = 0; y < height; y++)
            alone.AsSpan(y * width + 2 * size * Pixels, size * Pixels).Fill(alone[y * width + width - 1]);
        await Assert.That(PositivePass(alone, width, height)).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(PositivePass([.. alone.Select(static l => (byte)(255 - l))], width, height)).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(QRCodeDecoder.TryDecodeImage(alone, width, height, out var aloneText, out _)).IsTrue();
        await Assert.That(aloneText).IsEqualTo("FQR PASS SHADOWED");

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, [At("FQR PASS SHADOWED", 1), At("FQR PASS PLAIN", 2)]);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
        await Assert.That(read[0].Text).IsEqualTo("FQR PASS PLAIN");
    }

    [Test]
    public async Task OneSymbolUnderATexture_IsOneResult_TheOneSymbolRead()
    {
        var (luminance, width, height, drawn) = Compose(TexturedTile("FQR ONE TEXTURED", 3, 8));

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>The results stop at the room the caller gives: none with no room, the one-symbol read with room for one, and no more than the room for any.</summary>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(8)]
    [Arguments(9)]
    public async Task RoomForFewerThanTheImageHolds_GivesAsManyAsFit(int room)
    {
        var (luminance, width, height, drawn) = Grid(3, 3, 0f);

        var read = Read(luminance, width, height, room);

        await Assert.That(read.Length).IsEqualTo(room);
        await Assert.That(read.Select(static r => r.Text).Distinct().Count()).IsEqualTo(room);
        foreach (var result in read)
            await Assert.That(drawn.Any(d => d.Text == result.Text)).IsTrue();
        if (room > 0)
            await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>
    /// The three finders that meet where three symbols touch, each symbol showing only that one: a right isosceles triangle as well shaped as a symbol's own, and nothing to read.
    /// </summary>
    [Test]
    [Arguments(0f)]
    [Arguments(0.12f)]
    public async Task FindersOfThreeNeighbours_AreNoSymbol(float keystone)
    {
        (int Symbol, int Finder)[] shown = [(1, 2), (2, 1), (3, 0)];
        var (luminance, width, height, _) = Grid(2, 2, keystone, (symbol, finder) => shown.Contains((symbol, finder)));

        // The premise: the three are candidates, and the selection takes them
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var selected = new FinderPattern[3];
        var list = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        await Assert.That(FinderPatternFinder.TryFind(luminance, width, height, threshold, selected, grey, list, out var count, out _)).IsTrue();
        await Assert.That(count).IsEqualTo(3);

        var read = Read(luminance, width, height);

        await Assert.That(read.Length).IsEqualTo(0).Because($"read {string.Join(", ", read.Select(static r => r.Text))}");
    }

    /// <summary>
    /// Two symbols side by side, the left showing only the finder beside the right one and the right missing its top-right finder: the three finders shown are a triple across the two symbols, and no symbol is made of it.
    /// The right symbol holds two finders of its own, which a decoder may read it from. Then the result is that symbol's, with its corners, the one at the missing finder within two modules.
    /// </summary>
    [Test]
    public async Task FindersOfTwoNeighbours_AreNotOneSymbol()
    {
        (int Symbol, int Finder)[] shown = [(0, 1), (1, 0), (1, 2)];
        var (luminance, width, height, drawn) = Grid(2, 1, 0f, (symbol, finder) => shown.Contains((symbol, finder)));

        // The premise: the three are the candidates, and the selection takes them
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var selected = new FinderPattern[3];
        var list = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        await Assert.That(FinderPatternFinder.TryFind(luminance, width, height, threshold, selected, grey, list, out var count, out _)).IsTrue();
        await Assert.That(count).IsEqualTo(3);

        var read = Read(luminance, width, height);

        await Assert.That(read.Length).IsLessThanOrEqualTo(1).Because($"read {string.Join(", ", read.Select(static r => r.Text))}");
        foreach (var result in read)
        {
            await Assert.That(result.Text).IsEqualTo(drawn[1].Text);
            var corners = result.Info.Corners;
            ImagePoint[] actual = [corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft];
            for (var i = 0; i < 4; i++)
            {
                var distance = MathF.Sqrt((actual[i].X - drawn[1].Corners[i].X) * (actual[i].X - drawn[1].Corners[i].X) + (actual[i].Y - drawn[1].Corners[i].Y) * (actual[i].Y - drawn[1].Corners[i].Y));
                await Assert.That(distance).IsLessThanOrEqualTo(2f * drawn[1].ModulePixels).Because($"corner {i}: got ({actual[i].X:F1}, {actual[i].Y:F1}), drawn at ({drawn[1].Corners[i].X:F1}, {drawn[1].Corners[i].Y:F1})");
            }
        }
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>
    /// A symbol whose content does not decode, a Kanji cell outside the table, beside one that reads: the one-symbol call stops at the verdict, and here the symbol that reads is the result.
    /// </summary>
    [Test]
    public async Task SymbolWithAContentVerdict_IsLeftOut_AndTheOthersAreRead()
    {
        const int Unmapped = 0x8740;
        var modules = KanjiUnmappedCharacterEndToEndTest.BuildSymbol(Unmapped);
        const int Size = KanjiUnmappedCharacterEndToEndTest.Size;
        var (verdictLuminance, verdictSide, _) = SupersampledRenderer.Render((row, column) => modules[row * Size + column] != 0, Size, Size, 6f, 0f, 0f);
        var readable = Tile("FQR BESIDE A VERDICT", 1, 6f, 0f, 0f);
        var (luminance, width, height, drawn) = Compose((verdictLuminance, verdictSide, verdictSide, new Drawn("", [], 6f)), readable);

        // The premise: the one-symbol call reports the verdict
        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out _, out var info)).IsFalse();
        await Assert.That(info.Status).IsEqualTo(DecodeStatus.UnmappedCharacter);

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, [drawn[1]]);
    }

    /// <summary>
    /// A symbol whose content does not decode, one that reads beside it, and a light-on-dark one: the one-symbol call's first pass ends at the verdict, and its negative pass reads the third.
    /// This entry goes on in the first pass, so its first result is the symbol beside the verdict, a symbol that call does not read.
    /// </summary>
    [Test]
    public async Task VerdictInTheFirstPass_FirstResultIsTheSymbolBesideIt()
    {
        const int Unmapped = 0x8740;
        var modules = KanjiUnmappedCharacterEndToEndTest.BuildSymbol(Unmapped);
        const int Size = KanjiUnmappedCharacterEndToEndTest.Size;
        var (verdictLuminance, verdictSide, _) = SupersampledRenderer.Render((row, column) => modules[row * Size + column] != 0, Size, Size, 6f, 0f, 0f);
        var readable = Tile("FQR BESIDE A VERDICT", 1, 6f, 0f, 0f);
        var negative = Negative(Tile("FQR AFTER A VERDICT", 1, 6f, 0f, 0f));
        var (luminance, width, height, drawn) = Compose((verdictLuminance, verdictSide, verdictSide, new Drawn("", [], 6f)), readable, negative);

        // The premise: the one-symbol call reads the light-on-dark symbol
        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out _)).IsTrue();
        await Assert.That(text).IsEqualTo("FQR AFTER A VERDICT");

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, [drawn[1], drawn[2]]);
        await Assert.That(read[0].Text).IsEqualTo("FQR BESIDE A VERDICT");
    }

    /// <summary>
    /// A grid of symbols, one of them a symbol whose content does not decode, at each place in turn: whichever stage reaches its verdict, its finders leave the list, and every symbol that reads is read.
    /// </summary>
    [Test]
    [Arguments(2, 2, 0, 0f)]
    [Arguments(2, 2, 1, 0f)]
    [Arguments(2, 2, 2, 0f)]
    [Arguments(2, 2, 3, 0f)]
    [Arguments(2, 2, 0, 0.1f)]
    [Arguments(2, 2, 3, 0.1f)]
    [Arguments(3, 1, 0, 0f)]
    [Arguments(3, 1, 1, 0f)]
    [Arguments(3, 1, 2, 0f)]
    [Arguments(3, 3, 4, 0.12f)]
    public async Task ContentVerdictInAGrid_LeavesEverySymbolThatReads(int across, int down, int verdictAt, float keystone)
    {
        const int Unmapped = 0x8740;
        var verdict = KanjiUnmappedCharacterEndToEndTest.BuildSymbol(Unmapped);
        const int VerdictSize = KanjiUnmappedCharacterEndToEndTest.Size;
        const int QuietZone = 2;
        var symbols = Enumerable.Range(0, across * down).Select(static i => Symbol($"FQR GRID {i}", 1, QuietZone)).ToArray();
        var size = symbols[0].Size;
        bool IsDark(int row, int column)
        {
            var symbol = row / size * across + column / size;
            int r = row % size, c = column % size;
            if (symbol != verdictAt)
                return symbols[symbol][r, c];
            r -= QuietZone;
            c -= QuietZone;
            return r >= 0 && c >= 0 && r < VerdictSize && c < VerdictSize && verdict[r * VerdictSize + c] != 0;
        }
        var (luminance, width, height) = SupersampledRenderer.Render(IsDark, across * size, down * size, 4f, 0f, keystone);
        var truth = SupersampledGeometry.GridToPixel(across * size, down * size, 4f, 0f, keystone);
        var drawn = new List<Drawn>();
        for (var s = 0; s < across * down; s++)
        {
            if (s == verdictAt)
                continue;
            float left = s % across * size + QuietZone, top = s / across * size + QuietZone, side = size - 2 * QuietZone;
            var corners = new (float X, float Y)[4];
            truth.Transform(left, top, out corners[0].X, out corners[0].Y);
            truth.Transform(left + side, top, out corners[1].X, out corners[1].Y);
            truth.Transform(left + side, top + side, out corners[2].X, out corners[2].Y);
            truth.Transform(left, top + side, out corners[3].X, out corners[3].Y);
            drawn.Add(new Drawn($"FQR GRID {s}", corners, 4f));
        }

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
    }

    /// <summary>
    /// Two symbols that read only through a finder inferred from two: the one whose content does not decode has its bottom-left finder blanked, the other its top-left.
    /// Their four finders make a triple across the two that does not read, and the stage that infers a finder reaches the verdict first.
    /// On the short image, the two side by side, that is the stage after the strided triple. On the tall one, the two stacked, the strided scan undersamples the finders, so it is the last stage, after the rows between are scanned.
    /// The finders that verdict was reached from leave the list, and the other symbol is read.
    /// Each image is too small for the reduced-scale search, whose halved image reads the symbol by itself.
    /// </summary>
    [Test]
    [Arguments(0, false, false)]
    [Arguments(2000, true, true)]
    public async Task ContentVerdictOfAnInferredFinder_LeavesTheSymbolBesideIt(int minimumHeight, bool stacked, bool undersampled)
    {
        const int Unmapped = 0x8740;
        var verdict = KanjiUnmappedCharacterEndToEndTest.BuildSymbol(Unmapped);
        const int Size = KanjiUnmappedCharacterEndToEndTest.Size;
        const string Text = "FQR INFERRED B";
        var readable = Symbol(Text, 1);
        const int Gap = 5;
        const int pixels = 4;
        int columns = stacked ? Size + 2 * Gap : 2 * Size + 3 * Gap;
        int rows = Math.Max(stacked ? 2 * Size + 3 * Gap : Size + 2 * Gap, minimumHeight / pixels);
        bool IsDark(int row, int column) => IsDarkOf(row, column, withVerdict: true);
        bool IsDarkOf(int row, int column, bool withVerdict)
        {
            int r = row - Gap, c = column - Gap;
            if (r >= 0 && c >= 0 && r < Size && c < Size)
                return withVerdict && !(r >= Size - 8 && c < 8) && verdict[r * Size + c] != 0;
            if (stacked)
                r -= Size + Gap;
            else
                c -= Size + Gap;
            if (r >= 0 && c >= 0 && r < Size && c < Size)
                return !(r < 8 && c < 8) && readable[r, c];
            return false;
        }
        var (luminance, width, height) = NearestNeighbourRenderer.Render(IsDark, columns, rows, pixels, 0f, 0f);
        float left = (stacked ? Gap : 2 * Gap + Size) * pixels, top = (stacked ? 2 * Gap + Size : Gap) * pixels, side = Size * pixels;
        var drawn = new Drawn(Text, [(left, top), (left + side, top), (left + side, top + side), (left, top + side)], pixels);

        // The premises: whole pixels hold only two levels, so the regional pass does not run, and the image is too small to be read halved: the global passes at full size are the only ones.
        // The strided scan's triple is undersampled on the tall image only, and alone, the symbol that reads is read and the other gives its verdict.
        var (extremes, found, everyRowScanned, stridedUndersampled) = Premises(luminance, width, height);
        await Assert.That(extremes).IsTrue();
        await Assert.That(Math.Min(width, height) / 2).IsLessThan(ImageDecodePasses.MinimumReducedSide);
        await Assert.That(found && !everyRowScanned).IsTrue();
        await Assert.That(stridedUndersampled).IsEqualTo(undersampled);
        var (aloneLuminance, aloneWidth, aloneHeight) = NearestNeighbourRenderer.Render((row, column) => IsDarkOf(row, column, withVerdict: false), columns, rows, pixels, 0f, 0f);
        await AssertReadsEach(Read(aloneLuminance, aloneWidth, aloneHeight), [drawn]);
        var (verdictAlone, verdictWidth, verdictHeight) = NearestNeighbourRenderer.Render((row, column) => (stacked ? row : column) < 2 * Gap + Size && IsDark(row, column), columns, rows, pixels, 0f, 0f);
        await Assert.That(QRCodeDecoder.TryDecodeImage(verdictAlone, verdictWidth, verdictHeight, out _, out var verdictInfo)).IsFalse();
        await Assert.That(verdictInfo.Status).IsEqualTo(DecodeStatus.UnmappedCharacter);

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, [drawn]);

        static (bool Extremes, bool Found, bool EveryRowScanned, bool Undersampled) Premises(byte[] luminance, int width, int height)
        {
            Span<int> histogram = stackalloc int[Binarizer.HistogramBins];
            Binarizer.FillHistogram(luminance, histogram);
            var threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out var grey);
            var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
            var count = FinderPatternFinder.FindCandidatesStrided(luminance, width, height, threshold, candidates, grey);
            var everyRowScanned = false;
            Span<FinderPattern> patterns = stackalloc FinderPattern[3];
            var found = FinderPatternFinder.TrySelectFromList(luminance, width, height, threshold, grey, candidates, ref count, ref everyRowScanned, patterns);
            return (RegionalRetry.HoldsOnlyExtremes(histogram), found, everyRowScanned, found && FinderPatternFinder.IsUndersampled(patterns, height));
        }
    }

    /// <summary>
    /// A triple the strided scan selected that stands once the rows between are scanned, as the stages decode it (<see cref="FinderKeptListParityTest"/> draws these renders).
    /// The rows between were averaged into its candidates, so the list no longer holds them by value, and a verdict on the triple still takes its three finders out of the list.
    /// </summary>
    [Test]
    [Arguments("FQR40080", QREccLevel.L, 25, 5.8564177f, 343.29602f, 0.13052568f)]
    [Arguments("FQR96565", QREccLevel.Q, 21, 4.240097f, 308.87686f, 0.15028752f)]
    public async Task TripleSelectedBeforeTheRowsBetween_LeavesTheList(string content, QREccLevel level, int version, float pixelsPerModule, float degrees, float keystone)
    {
        var qr = QRCodeGenerator.Create(content, level, new QRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var (luminance, side) = SupersampledRenderer.Render(qr, pixelsPerModule, degrees, keystone);

        var (found, everyRowScanned, byValue, removed) = SelectAndRemove(luminance, side);

        // The premises: the rows between were scanned, and the list holds the triple's candidates no longer by value
        await Assert.That(found && everyRowScanned).IsTrue();
        await Assert.That(byValue).IsLessThan(3);
        await Assert.That(removed).IsEqualTo(3);

        static (bool Found, bool EveryRowScanned, int ByValue, int Removed) SelectAndRemove(byte[] luminance, int side)
        {
            Span<int> histogram = stackalloc int[Binarizer.HistogramBins];
            Binarizer.FillHistogram(luminance, histogram);
            var threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out var grey);
            var candidates = new FinderPattern[256];
            var count = FinderPatternFinder.FindCandidatesStrided(luminance, side, side, threshold, candidates, grey);
            var everyRowScanned = false;
            Span<FinderPattern> patterns = stackalloc FinderPattern[3];
            var found = FinderPatternFinder.TrySelectFromList(luminance, side, side, threshold, grey, candidates, ref count, ref everyRowScanned, patterns);
            var held = candidates.AsSpan(0, Math.Min(count, FinderPatternFinder.MaxFinderCandidates));
            var byValue = 0;
            foreach (var pattern in patterns)
                byValue += FinderPatternFinder.ContainsCandidate(held, pattern) ? 1 : 0;
            var before = count;
            QRImageDecoder.RemoveCandidates(candidates, ref count, new QRImageDecoder.SelectedTriple(patterns[0], patterns[1], patterns[2]));
            return (found, everyRowScanned, byValue, before - count);
        }
    }

    /// <summary>
    /// Two symbols side by side, each with a finder blanked, whose four finders make a triple across the two that does not read: each is read through a finder inferred from two, with its corners.
    /// </summary>
    [Test]
    [Arguments(InferredFinderDecodeTest.Finder.BottomLeft, InferredFinderDecodeTest.Finder.BottomLeft, 0)]
    [Arguments(InferredFinderDecodeTest.Finder.TopRight, InferredFinderDecodeTest.Finder.BottomLeft, 12)]
    [Arguments(InferredFinderDecodeTest.Finder.TopLeft, InferredFinderDecodeTest.Finder.TopRight, 6)]
    public async Task TwoSymbolsEachWithAFinderBlanked_BothAreRead(InferredFinderDecodeTest.Finder blankedLeft, InferredFinderDecodeTest.Finder blankedRight, int offsetModules)
    {
        const int QuietZone = 4;
        var (luminance, width, height, truth, size) = InferredFinderDecodeTest.RenderPair(blankedLeft, blankedRight, offsetModules);
        var drawn = new List<Drawn>();
        foreach (var right in new[] { false, true })
        {
            var (left, top) = InferredFinderDecodeTest.PairOrigin(right, size, offsetModules);
            float near = QuietZone, far = size - QuietZone;
            var corners = new (float X, float Y)[4];
            truth.Transform(left + near, top + near, out corners[0].X, out corners[0].Y);
            truth.Transform(left + far, top + near, out corners[1].X, out corners[1].Y);
            truth.Transform(left + far, top + far, out corners[2].X, out corners[2].Y);
            truth.Transform(left + near, top + far, out corners[3].X, out corners[3].Y);
            drawn.Add(new Drawn(right ? InferredFinderDecodeTest.PairRight : InferredFinderDecodeTest.PairLeft, corners, 6f));
        }

        var read = Read(luminance, width, height);

        await AssertReadsEach(read, drawn);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);
    }

    /// <summary>The negative: the same two symbols with their data destroyed give no result.</summary>
    [Test]
    public async Task TwoSymbolsEachWithAFinderBlankedAndDestroyedData_GiveNoResult()
    {
        var (luminance, width, height, _, _) = InferredFinderDecodeTest.RenderPair(InferredFinderDecodeTest.Finder.BottomLeft, InferredFinderDecodeTest.Finder.TopLeft, 0, destroyData: true);

        var read = Read(luminance, width, height);

        await Assert.That(read.Length).IsEqualTo(0).Because($"read {string.Join(", ", read.Select(static r => r.Text))}");
    }

    /// <summary>
    /// The committed real images, as given and turned a quarter: on each the first result is the one-symbol call's read, and an image that call reads nothing of gives no result.
    /// </summary>
    [Test]
    public async Task RealImages_FirstResultIsTheOneSymbolRead()
    {
        var root = Path.Combine(FixtureLoader.FixtureRoot, "RealImages", "zxing-cpp-samples");
        var images = 0;
        var differing = new List<string>();
        foreach (var path in Directory.EnumerateDirectories(root, "qrcode-*").SelectMany(Directory.EnumerateFiles).Where(static p => Path.GetExtension(p) is ".png" or ".jpg" or ".webp").Order(StringComparer.Ordinal))
        {
            using var bitmap = SKBitmap.Decode(path);
            var upright = new byte[bitmap.Width * bitmap.Height];
            BitmapLuminanceConverter.Convert(bitmap, upright);
            for (var turns = 0; turns < 2; turns++)
            {
                var (luminance, width, height) = NearestNeighbourRenderer.Turn(upright, bitmap.Width, bitmap.Height, turns, mirror: false);
                var success = QRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out var info);
                var read = Read(luminance, width, height);
                images++;
                // A verdict ends the one-symbol call where this entry goes on, so only a read is held to it
                var same = success ? read.Length > 0 && read[0].Text == text && read[0].Info == info : read.Length == 0 || AttemptStatus.IsContentVerdict(info.Status);
                if (!same)
                    differing.Add($"{Path.GetFileName(Path.GetDirectoryName(path))}/{Path.GetFileName(path)} turned {turns}: {info.Status}, {read.Length} results");
            }
        }

        await Assert.That(images).IsGreaterThan(200);
        await Assert.That(differing).IsEmpty().Because(string.Join("; ", differing));
    }

    /// <summary>
    /// A symbol drawn inside another, over the middle of its data, with its own quiet zone: both are read, each once and with its own corners, whichever is read first.
    /// The outer symbol is at level H, which corrects the codewords the inner one covers.
    /// </summary>
    [Test]
    [Arguments(8, 3, 0)]
    [Arguments(8, 3, 1)]
    [Arguments(10, 2, 0)]
    [Arguments(6, 3, 0)]
    [Arguments(6, 3, 3)]
    public async Task SymbolDrawnInsideAnother_BothAreRead(int outerPixels, int innerPixels, int quarterTurns)
    {
        const int QuietZone = 4;
        var outer = QRCodeGenerator.Create("FQR OUTER SYMBOL AROUND ANOTHER", QREccLevel.H, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(6), QuietZoneSize = QuietZone });
        var inner = Symbol("FQR INNER SYMBOL", 2, QuietZone);
        var (luminance, width, height) = NearestNeighbourRenderer.Render((row, column) => outer[row, column], outer.Size, outer.Size, outerPixels, 0f, 0f);
        var (innerLuminance, innerWidth, innerHeight) = NearestNeighbourRenderer.Render((row, column) => inner[row, column], inner.Size, inner.Size, innerPixels, 0f, 0f);
        int left = (width - innerWidth) / 2, top = (height - innerHeight) / 2;
        for (var row = 0; row < innerHeight; row++)
            innerLuminance.AsSpan(row * innerWidth, innerWidth).CopyTo(luminance.AsSpan((top + row) * width + left, innerWidth));
        (luminance, width, height) = NearestNeighbourRenderer.Turn(luminance, width, height, quarterTurns, mirror: false);

        var read = Read(luminance, width, height);

        await Assert.That(read.Select(static r => r.Text).Order()).IsEquivalentTo(["FQR INNER SYMBOL", "FQR OUTER SYMBOL AROUND ANOTHER"], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        var outerSide = Side(read.Single(static r => r.Text.StartsWith("FQR OUTER")).Info.Corners);
        var innerSide = Side(read.Single(static r => r.Text.StartsWith("FQR INNER")).Info.Corners);
        await Assert.That(MathF.Abs(outerSide - (outer.Size - 2 * QuietZone) * outerPixels)).IsLessThanOrEqualTo(CornerToleranceModules * outerPixels);
        await Assert.That(MathF.Abs(innerSide - (inner.Size - 2 * QuietZone) * innerPixels)).IsLessThanOrEqualTo(CornerToleranceModules * innerPixels);
        await AssertFirstIsTheOneSymbolRead(read, luminance, width, height);

        static float Side(SymbolCorners corners) => MathF.Sqrt((corners.TopRight.X - corners.TopLeft.X) * (corners.TopRight.X - corners.TopLeft.X) + (corners.TopRight.Y - corners.TopLeft.Y) * (corners.TopRight.Y - corners.TopLeft.Y));
    }

    /// <summary>The committed image of a version 4 symbol inside a version 6 one, at each right angle: both are read.</summary>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    public async Task RealImageOfASymbolInsideAnother_BothAreRead(int quarterTurns)
    {
        using var bitmap = SKBitmap.Decode(Path.Combine(FixtureLoader.FixtureRoot, "RealImages", "zxing-cpp-samples", "qrcode-2", "16.webp"));
        var upright = new byte[bitmap.Width * bitmap.Height];
        BitmapLuminanceConverter.Convert(bitmap, upright);
        var (luminance, width, height) = NearestNeighbourRenderer.Turn(upright, bitmap.Width, bitmap.Height, quarterTurns, mirror: false);

        var read = Read(luminance, width, height);

        await Assert.That(read.Length).IsEqualTo(2).Because($"read {string.Join(", ", read.Select(static r => r.Text))}");
        await Assert.That(read.Count(static r => r.Info.Version == 6 && r.Text.StartsWith("[外側QRコード]"))).IsEqualTo(1);
        await Assert.That(read.Count(static r => r.Info.Version == 4 && r.Text.StartsWith("[内側QRコード]"))).IsEqualTo(1);
    }

    private static QRCodeDecodeResult At(float left, float top, float side)
        => new("", new QRCodeDecodeInfo(DecodeStatus.Success, 1, QREccLevel.M, 0, 0).WithCorners(new SymbolCorners(new ImagePoint(left, top), new ImagePoint(left + side, top), new ImagePoint(left + side, top + side), new ImagePoint(left, top + side))));

    /// <summary>
    /// What makes a read a symbol already held: the same symbol read a little off is, and a symbol beside it, one half its size inside it and one twice its size around it are not.
    /// </summary>
    [Test]
    [Arguments(100f, 100f, 84f, true)]
    [Arguments(104f, 96f, 88f, true)]
    [Arguments(120f, 100f, 84f, true)]
    [Arguments(124f, 100f, 84f, false)]
    [Arguments(200f, 100f, 84f, false)]
    [Arguments(121f, 121f, 42f, false)]
    [Arguments(58f, 58f, 168f, false)]
    public async Task ReadAlready_IsTheSameSymbolAndNoOther(float left, float top, float side, bool expected)
    {
        QRCodeDecodeResult[] held = [At(300f, 300f, 84f), At(100f, 100f, 84f)];

        await Assert.That(QRImageDecoder.IsReadAlready(held, At(left, top, side).Info.Corners)).IsEqualTo(expected);
    }

    /// <summary>One corner far off is another symbol, whichever corner it is.</summary>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    public async Task ReadAlready_NeedsEveryCornerNear(int moved)
    {
        QRCodeDecodeResult[] held = [At(100f, 100f, 84f)];
        ImagePoint[] corners = [new(100f, 100f), new(184f, 100f), new(184f, 184f), new(100f, 184f)];
        corners[moved] = new ImagePoint(corners[moved].X + 30f, corners[moved].Y + 30f);

        await Assert.That(QRImageDecoder.IsReadAlready(held, new SymbolCorners(corners[0], corners[1], corners[2], corners[3]))).IsFalse();
    }

    private static FinderPattern Candidate(float x, float y) => new() { X = x, Y = y, ModuleSize = 4f, Count = 3 };

    /// <summary>
    /// Which candidates a read symbol takes out of a list. The symbol is version 1 at 4 px a module from (100, 100), its finders at (114, 114), (170, 114) and (114, 170).
    /// A candidate outside stays. One inside stays only as a finder of a symbol drawn inside: its module from 0.15 to under 0.6 of the symbol's, away from the symbol's own finders.
    /// A reduced reading's candidate is held to the symbol in the pixels of the image.
    /// </summary>
    [Test]
    [Arguments(300f, 300f, 4f, 1, true)]
    [Arguments(300f, 300f, 1.6f, 1, true)]
    [Arguments(142f, 142f, 4f, 1, false)]
    [Arguments(142f, 142f, 6f, 1, false)]
    [Arguments(142f, 142f, 2.4f, 1, false)]
    [Arguments(142f, 142f, 2.36f, 1, true)]
    [Arguments(142f, 142f, 1.6f, 1, true)]
    [Arguments(142f, 142f, 0.6f, 1, true)]
    [Arguments(142f, 142f, 0.56f, 1, false)]
    [Arguments(142f, 142f, 0.1f, 1, false)]
    [Arguments(114f, 114f, 4f, 1, false)]
    [Arguments(116f, 112f, 1.6f, 1, false)]
    [Arguments(168f, 116f, 1.6f, 1, false)]
    [Arguments(112f, 172f, 1.6f, 1, false)]
    [Arguments(170f, 170f, 1.6f, 1, true)]
    [Arguments(71f, 71f, 0.8f, 2, true)]
    [Arguments(71f, 71f, 2f, 2, false)]
    [Arguments(71f, 71f, 1.6f, 2, false)]
    [Arguments(150f, 150f, 0.8f, 2, true)]
    public async Task CandidateOfAReadSymbol_StaysOnlyOutsideItOrAsAFinderOfASymbolInside(float x, float y, float moduleSize, int scale, bool stays)
    {
        var symbol = At(100f, 100f, 84f).Info;
        // The same symbol as a mirrored capture gives it, the top-right and bottom-left corners swapped
        var mirrored = symbol.WithCorners(new SymbolCorners(symbol.Corners.TopLeft, symbol.Corners.BottomLeft, symbol.Corners.BottomRight, symbol.Corners.TopRight));
        foreach (var info in new[] { symbol, mirrored })
        {
            FinderPattern[] candidates = [new() { X = x, Y = y, ModuleSize = moduleSize, Count = 3 }];
            var count = 1;

            QRImageDecoder.RemoveCandidatesInside(candidates, ref count, info, scale);

            await Assert.That(count).IsEqualTo(stays ? 1 : 0);
        }
    }

    /// <summary>
    /// A symbol of another symbology is taken as read with version 0 and no module size: every candidate inside it leaves, whatever it measures, and those outside stay in their order.
    /// </summary>
    [Test]
    public async Task CandidatesOfASymbolTakenAsRead_AllLeave()
    {
        var taken = new QRCodeDecodeInfo(DecodeStatus.NotDetected, 0, default, 0, 0).WithCorners(At(100f, 100f, 84f).Info.Corners);
        FinderPattern[] candidates =
        [
            new() { X = 300f, Y = 300f, ModuleSize = 4f, Count = 3 },
            new() { X = 142f, Y = 142f, ModuleSize = 4f, Count = 3 },
            new() { X = 142f, Y = 142f, ModuleSize = 1.6f, Count = 3 },
            new() { X = 142f, Y = 142f, ModuleSize = 0.1f, Count = 3 },
            new() { X = 90f, Y = 142f, ModuleSize = 1.6f, Count = 3 },
        ];
        var count = candidates.Length;

        QRImageDecoder.RemoveCandidatesInside(candidates, ref count, taken, scale: 1);

        await Assert.That(count).IsEqualTo(2);
        await Assert.That(candidates[0].X).IsEqualTo(300f);
        await Assert.That(candidates[1].X).IsEqualTo(90f);
    }

    /// <summary>
    /// The passes are run again only when that can read more: a read took candidates a pass had given up on out of its list and a triple's worth is left, or the passes gave up on more than were kept.
    /// Not when nothing was given up on, when every candidate given up on was the read symbol's, when no read touched them, or when two are left.
    /// </summary>
    [Test]
    public async Task AnotherRound_OnlyWhenAReadChangedAListThatStillHoldsATriple()
    {
        QRCodeDecodeResult[] read = [At(100f, 100f, 84f)];
        FinderPattern[] inside = [Candidate(114f, 114f), Candidate(170f, 114f), Candidate(114f, 170f)];
        FinderPattern[] outside = [Candidate(314f, 114f), Candidate(370f, 114f), Candidate(314f, 170f)];

        await Assert.That(QRImageDecoder.IsWorthAnotherRound([], leftOut: false, read)).IsFalse();
        await Assert.That(QRImageDecoder.IsWorthAnotherRound([.. inside], leftOut: false, read)).IsFalse();
        await Assert.That(QRImageDecoder.IsWorthAnotherRound([.. outside], leftOut: false, read)).IsFalse();
        await Assert.That(QRImageDecoder.IsWorthAnotherRound([.. inside, .. outside], leftOut: false, read)).IsTrue();
        await Assert.That(QRImageDecoder.IsWorthAnotherRound([.. outside, .. inside], leftOut: false, read)).IsTrue();
        await Assert.That(QRImageDecoder.IsWorthAnotherRound([.. inside, outside[0], outside[1]], leftOut: false, read)).IsFalse();
        await Assert.That(QRImageDecoder.IsWorthAnotherRound([], leftOut: true, read)).IsTrue();
    }

    /// <summary>
    /// The finders the readings of a round give up on are kept once each: one given up again by another reading, or by a reading at half scale a pixel off, is the one kept, and one a finder's width away is another.
    /// A finder that finds no room says so, so that the round knows more were given up on than are kept.
    /// </summary>
    [Test]
    public async Task FindersGivenUpOn_AreKeptOnceEach()
    {
        FinderPattern[] symbol = [Candidate(114f, 114f), Candidate(170f, 114f), Candidate(114f, 170f)];
        FinderPattern[] halved = [.. symbol.Select(static c => new FinderPattern { X = c.X / 2 + 0.5f, Y = c.Y / 2 - 0.5f, ModuleSize = c.ModuleSize / 2, Count = 2 })];
        var left = new FinderPattern[4];
        var count = 0;

        await Assert.That(QRImageDecoder.KeepAsLeft(left, ref count, symbol, scale: 1)).IsTrue();
        await Assert.That(QRImageDecoder.KeepAsLeft(left, ref count, symbol, scale: 1)).IsTrue();
        await Assert.That(QRImageDecoder.KeepAsLeft(left, ref count, halved, scale: 2)).IsTrue();
        await Assert.That(count).IsEqualTo(3);
        await Assert.That(QRImageDecoder.KeepAsLeft(left, ref count, [Candidate(142f, 114f)], scale: 1)).IsTrue();
        await Assert.That(count).IsEqualTo(4);
        await Assert.That(QRImageDecoder.KeepAsLeft(left, ref count, [Candidate(400f, 400f)], scale: 1)).IsFalse();
        await Assert.That(count).IsEqualTo(4);
        // A full list still holds the finders it kept, so giving them up again needs no room
        await Assert.That(QRImageDecoder.KeepAsLeft(left, ref count, symbol, scale: 1)).IsTrue();
        await Assert.That(count).IsEqualTo(4);
    }

    /// <summary>Nothing to read gives no result: an image with no symbol, and one whose size does not hold together.</summary>
    [Test]
    public async Task NoSymbol_GivesNoResult()
    {
        var random = new Random(20261014);
        var noise = new byte[300 * 300];
        random.NextBytes(noise);
        var white = new byte[200 * 200];
        Array.Fill(white, (byte)255);

        await Assert.That(Read(noise, 300, 300).Length).IsEqualTo(0);
        await Assert.That(Read(white, 200, 200).Length).IsEqualTo(0);
        await Assert.That(Read(white, 300, 300).Length).IsEqualTo(0).Because("the buffer is shorter than the size given");
        await Assert.That(Read(white, 0, 200).Length).IsEqualTo(0);
    }
}
