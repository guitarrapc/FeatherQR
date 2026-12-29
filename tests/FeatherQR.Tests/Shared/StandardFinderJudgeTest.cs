using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;
using FeatherQR.Internals.RmQR;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The rule that keeps the decoders reading round a single finder from searching the finders of a Standard QR symbol (<see cref="StandardFinderJudge"/>, <see cref="StandardFinders"/>, <see cref="QRImageDecoder.AreSymbolFinders"/>):
/// three finders are a Standard QR symbol's only by what such a symbol draws at each of them, a decoder asks only before its expensive search, and a finder judged once is not searched again: it is decoded as far as the question, and a decoder reads what it reads past its search.
/// The judge also carries the turn a caller gives another decoder before that search (<see cref="StandardFinderJudge.IsSettledByAnother"/>): taken once, only where the search would start, and ending the candidate when it read a symbol.
/// </summary>
public class StandardFinderJudgeTest
{
    /// <summary>A grid of modules that symbols are stamped on, each turned by quarter turns about the centre of its finder.</summary>
    private sealed class Canvas(int columns, int rows)
    {
        private readonly bool[] _dark = new bool[columns * rows];

        public int Columns => columns;

        public int Rows => rows;

        /// <summary>Draws the symbol turned <paramref name="quarterTurns"/> clockwise about its finder's centre module, which lands on (<paramref name="centreColumn"/>, <paramref name="centreRow"/>).</summary>
        public Canvas Stamp((bool[] Modules, int Columns, int Rows) symbol, int centreColumn, int centreRow, int quarterTurns = 0)
        {
            for (var y = 0; y < symbol.Rows; y++)
            {
                for (var x = 0; x < symbol.Columns; x++)
                {
                    var (dx, dy) = (x - 3, y - 3);
                    for (var i = 0; i < quarterTurns; i++)
                        (dx, dy) = (-dy, dx);
                    _dark[(centreRow + dy) * columns + centreColumn + dx] = symbol.Modules[y * symbol.Columns + x];
                }
            }
            return this;
        }

        /// <summary>Makes the modules of a rectangle light.</summary>
        public Canvas Clear(int left, int top, int width, int height)
        {
            for (var y = top; y < top + height; y++)
            {
                for (var x = left; x < left + width; x++)
                    _dark[y * columns + x] = false;
            }
            return this;
        }

        public bool IsDark(int row, int column) => _dark[row * columns + column];
    }

    private static (bool[] Modules, int Columns, int Rows) Modules(int columns, int rows, Func<int, int, bool> isDark)
    {
        var modules = new bool[columns * rows];
        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < columns; c++)
                modules[r * columns + c] = isDark(r, c);
        }
        return (modules, columns, rows);
    }

    /// <summary>A Standard QR symbol of <paramref name="version"/>, without its quiet zone.</summary>
    private static (bool[] Modules, int Columns, int Rows) StandardQR(int version)
    {
        for (var length = 1; ; length++)
        {
            var qr = QRCodeGenerator.Create(new string('7', length) + "FQR", QREccLevel.M, new QRCodeGeneratorOptions { QuietZoneSize = 0 });
            if (qr.Size == 17 + 4 * version)
                return Modules(qr.Size, qr.Size, (r, c) => qr[r, c]);
            if (qr.Size > 17 + 4 * version)
                throw new InvalidOperationException($"no text makes version {version}");
        }
    }

    private static (bool[] Modules, int Columns, int Rows) MicroQR(string text)
    {
        var micro = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        return Modules(micro.Size, micro.Size, (r, c) => micro[r, c]);
    }

    private static (bool[] Modules, int Columns, int Rows) RmQR(string text)
    {
        var rmqr = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { QuietZoneSize = 0 });
        return Modules(rmqr.Width, rmqr.Height, (r, c) => rmqr[r, c]);
    }

    /// <summary>The finder pattern alone.</summary>
    private static (bool[] Modules, int Columns, int Rows) BareFinder()
        => Modules(7, 7, static (r, c) => r is 0 or 6 || c is 0 or 6 || (r is >= 2 and <= 4 && c is >= 2 and <= 4));

    /// <summary>How the modules become pixels.</summary>
    public enum Draw
    {
        /// <summary>Crisp, 4 pixels a module.</summary>
        Crisp,

        /// <summary>Crisp at 2.6 pixels a module, so modules are two or three pixels wide.</summary>
        CrispFractional,

        /// <summary>Area sampled at 3.5 pixels a module.</summary>
        Smooth,

        /// <summary>Area sampled, turned 33°.</summary>
        Turned,

        /// <summary>Area sampled, turned 200° with a keystone.</summary>
        Keystone,

        /// <summary>Crisp, mirrored left to right.</summary>
        Mirrored,

        /// <summary>Crisp, a quarter turn and mirrored.</summary>
        TurnedMirrored,
    }

    private static (byte[] Luminance, int Width, int Height) Render(Canvas canvas, Draw draw)
    {
        switch (draw)
        {
            case Draw.Crisp:
                return NearestNeighbourRenderer.Render(canvas.IsDark, canvas.Columns, canvas.Rows, 4f, 0f, 0f);
            case Draw.CrispFractional:
                return NearestNeighbourRenderer.Render(canvas.IsDark, canvas.Columns, canvas.Rows, 2.6f, 0.3f, 0.7f);
            case Draw.Smooth:
                return SupersampledRenderer.Render(canvas.IsDark, canvas.Columns, canvas.Rows, 3.5f, 0f);
            case Draw.Turned:
                return SupersampledRenderer.Render(canvas.IsDark, canvas.Columns, canvas.Rows, 4f, 33f);
            case Draw.Keystone:
                return SupersampledRenderer.Render(canvas.IsDark, canvas.Columns, canvas.Rows, 5f, 200f, 0.05f);
            default:
                var crisp = NearestNeighbourRenderer.Render(canvas.IsDark, canvas.Columns, canvas.Rows, 4f, 0f, 0f);
                return NearestNeighbourRenderer.Turn(crisp.Luminance, crisp.Width, crisp.Height, draw == Draw.TurnedMirrored ? 1 : 0, mirror: true);
        }
    }

    /// <summary>An image at its global threshold with its finder candidates in rank order, as a decoder's first reading has them.</summary>
    private sealed record Scene(byte[] Luminance, int Width, int Height, byte Threshold, GreyLevels Grey, FinderPattern[] Ranked)
    {
        public ImageView View => new(Luminance, Width, Height, Threshold, Grey);

        /// <summary>The candidate nearest a point given in modules of a canvas drawn <see cref="Draw.Crisp"/>.</summary>
        public FinderPattern Near(int column, int row)
        {
            var (x, y) = ((column + 0.5f) * 4f, (row + 0.5f) * 4f);
            var nearest = Ranked.OrderBy(c => (c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y)).First();
            if (MathF.Abs(nearest.X - x) > 4f || MathF.Abs(nearest.Y - y) > 4f)
                throw new InvalidOperationException($"no finder candidate at module ({column}, {row})");
            return nearest;
        }
    }

    private static Scene Find((byte[] Luminance, int Width, int Height) image)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(image.Luminance, out var grey);
        Span<FinderPattern> candidates = stackalloc FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var found = FinderPatternFinder.FindCandidates(image.Luminance, image.Width, image.Height, threshold, candidates, grey);
        FinderPatternFinder.RankByConfirmation(candidates.Slice(0, found));
        return new Scene(image.Luminance, image.Width, image.Height, threshold, grey, Pinned(candidates.Slice(0, found)));
    }

    /// <summary>Every array <see cref="Pinned"/> gave out: a judge holds its candidates by address alone, which keeps no array alive.</summary>
    private static readonly System.Collections.Concurrent.ConcurrentBag<FinderPattern[]> pinnedCandidates = [];

    /// <summary>The candidates in an array that stays where it is and lives as long as the tests run, as a judge reads its scan's candidates when it is asked.</summary>
    private static FinderPattern[] Pinned(ReadOnlySpan<FinderPattern> candidates)
    {
        var pinned = GC.AllocateArray<FinderPattern>(candidates.Length, pinned: true);
        candidates.CopyTo(pinned);
        pinnedCandidates.Add(pinned);
        return pinned;
    }

    private const int Margin = 6;

    /// <summary>A Standard QR symbol alone, its top-left finder's centre at module (<see cref="Margin"/> + 3, <see cref="Margin"/> + 3).</summary>
    private static Canvas StandardQRAlone(int version)
    {
        var qr = StandardQR(version);
        return new Canvas(qr.Columns + 2 * Margin, qr.Rows + 2 * Margin).Stamp(qr, Margin + 3, Margin + 3);
    }

    public static IEnumerable<(int Version, Draw Draw)> StandardQRSymbols()
    {
        foreach (var version in new[] { 1, 2, 4, 7, 10 })
        {
            foreach (var draw in Enum.GetValues<Draw>())
                yield return (version, draw);
        }
    }

    [Test]
    [MethodDataSource(nameof(StandardQRSymbols))]
    public async Task AreSymbolFinders_TheThreeFindersOfAStandardQRSymbol_Yes(int version, Draw draw)
    {
        var scene = Find(Render(StandardQRAlone(version), draw));
        await Assert.That(scene.Ranked.Length).IsGreaterThanOrEqualTo(3);

        // In every order: the corner is found, not given
        for (var first = 0; first < 3; first++)
        {
            FinderPattern[] triple = [scene.Ranked[first], scene.Ranked[(first + 1) % 3], scene.Ranked[(first + 2) % 3]];
            await Assert.That(QRImageDecoder.AreSymbolFinders(scene.View, triple)).IsTrue().Because($"version {version}, {draw}, starting at {first}");
        }
    }

    /// <summary>Three finders that are no Standard QR symbol's, each class named for what it has of one.</summary>
    public enum NotASymbol
    {
        /// <summary>Three Micro QR symbols, their finders where a version 1 symbol's are, each turned away from the other two.</summary>
        MicroQRWhereAVersion1SymbolsFindersAre,

        /// <summary>The same, where a version 3 symbol's are, none turned.</summary>
        MicroQRWhereAVersion3SymbolsFindersAre,

        /// <summary>Three rMQR symbols, their finders where a version 7 symbol's are.</summary>
        RmQRWhereAVersion7SymbolsFindersAre,

        /// <summary>Three finder patterns alone, where a version 2 symbol's are.</summary>
        BareFinders,

        /// <summary>A symbol's top-left and top-right finders, and a Micro QR symbol's finder as far above the top-left one as the bottom-left one is below it: one timing pattern and half of the format information are the symbol's.</summary>
        TwoOfASymbolsAndAMicroQRFinderMirroredAbove,

        /// <summary>A symbol's top-left and bottom-left finders, and a Micro QR symbol's finder mirrored to the left.</summary>
        TwoOfASymbolsAndAMicroQRFinderMirroredLeft,

        /// <summary>A symbol's three finders with both copies of its format information blank: the timing patterns alone.</summary>
        TimingPatternsWithoutFormatInformation,

        /// <summary>A symbol's three finders with both timing patterns blank, under version 7: the format information alone.</summary>
        FormatInformationWithoutTimingPatterns,

        /// <summary>A symbol's three finders with the format information beside the top-right finder blank: one finder states nothing.</summary>
        NoFormatInformationBesideOneFinder,

        /// <summary>The top-left finders of three symbols side by side and one below.</summary>
        FindersOfThreeSymbols,
    }

    private static (Canvas Canvas, (int Column, int Row)[] Finders) Compose(NotASymbol what)
    {
        const int Origin = 30;
        var canvas = new Canvas(120, 120);
        (int Column, int Row) corner = (Origin + 3, Origin + 3);
        switch (what)
        {
            case NotASymbol.MicroQRWhereAVersion1SymbolsFindersAre:
                canvas.Stamp(MicroQR("12345"), corner.Column, corner.Row, 2).Stamp(MicroQR("FQR 1"), corner.Column + 14, corner.Row, 3).Stamp(MicroQR("987"), corner.Column, corner.Row + 14, 1);
                return (canvas, [corner, (corner.Column + 14, corner.Row), (corner.Column, corner.Row + 14)]);
            case NotASymbol.MicroQRWhereAVersion3SymbolsFindersAre:
                canvas.Stamp(MicroQR("12345"), corner.Column, corner.Row).Stamp(MicroQR("FQR MICRO 3"), corner.Column + 22, corner.Row).Stamp(MicroQR("0123456789"), corner.Column, corner.Row + 22);
                return (canvas, [corner, (corner.Column + 22, corner.Row), (corner.Column, corner.Row + 22)]);
            case NotASymbol.RmQRWhereAVersion7SymbolsFindersAre:
                canvas.Stamp(RmQR("FQR 1"), corner.Column, corner.Row).Stamp(RmQR("FQR RMQR 22"), corner.Column + 38, corner.Row, 1).Stamp(RmQR("3"), corner.Column, corner.Row + 38);
                return (canvas, [corner, (corner.Column + 38, corner.Row), (corner.Column, corner.Row + 38)]);
            case NotASymbol.BareFinders:
                canvas.Stamp(BareFinder(), corner.Column, corner.Row).Stamp(BareFinder(), corner.Column + 18, corner.Row).Stamp(BareFinder(), corner.Column, corner.Row + 18);
                return (canvas, [corner, (corner.Column + 18, corner.Row), (corner.Column, corner.Row + 18)]);
            case NotASymbol.TwoOfASymbolsAndAMicroQRFinderMirroredAbove:
                canvas.Stamp(StandardQR(2), corner.Column, corner.Row).Stamp(MicroQR("12345"), corner.Column, corner.Row - 18, 3);
                return (canvas, [corner, (corner.Column + 18, corner.Row), (corner.Column, corner.Row - 18)]);
            case NotASymbol.TwoOfASymbolsAndAMicroQRFinderMirroredLeft:
                canvas.Stamp(StandardQR(2), corner.Column, corner.Row).Stamp(MicroQR("12345"), corner.Column - 18, corner.Row, 1);
                return (canvas, [corner, (corner.Column - 18, corner.Row), (corner.Column, corner.Row + 18)]);
            case NotASymbol.TimingPatternsWithoutFormatInformation:
                canvas.Stamp(StandardQR(3), corner.Column, corner.Row)
                    .Clear(Origin, Origin + 8, 9, 1).Clear(Origin + 8, Origin, 1, 8).Clear(Origin + 29 - 8, Origin + 8, 8, 1).Clear(Origin + 8, Origin + 29 - 8, 1, 8);
                // The timing patterns cross the cleared row and column at module 6
                canvas.Stamp(Modules(1, 1, static (_, _) => true), Origin + 6 + 3, Origin + 8 + 3).Stamp(Modules(1, 1, static (_, _) => true), Origin + 8 + 3, Origin + 6 + 3);
                return (canvas, [corner, (corner.Column + 22, corner.Row), (corner.Column, corner.Row + 22)]);
            case NotASymbol.FormatInformationWithoutTimingPatterns:
                canvas.Stamp(StandardQR(3), corner.Column, corner.Row).Clear(Origin + 8, Origin + 6, 29 - 16, 1).Clear(Origin + 6, Origin + 8, 1, 29 - 16);
                return (canvas, [corner, (corner.Column + 22, corner.Row), (corner.Column, corner.Row + 22)]);
            case NotASymbol.NoFormatInformationBesideOneFinder:
                canvas.Stamp(StandardQR(3), corner.Column, corner.Row).Clear(Origin + 29 - 8, Origin + 8, 8, 1);
                return (canvas, [corner, (corner.Column + 22, corner.Row), (corner.Column, corner.Row + 22)]);
            default:
                canvas.Stamp(StandardQR(1), corner.Column, corner.Row).Stamp(StandardQR(1), corner.Column + 29, corner.Row).Stamp(StandardQR(1), corner.Column, corner.Row + 29);
                return (canvas, [corner, (corner.Column + 29, corner.Row), (corner.Column, corner.Row + 29)]);
        }
    }

    [Test]
    [MethodDataSource(nameof(NotSymbols))]
    public async Task AreSymbolFinders_ThreeFindersThatAreNoStandardQRSymbols_No(NotASymbol what)
    {
        var (canvas, finders) = Compose(what);
        var scene = Find(Render(canvas, Draw.Crisp));
        FinderPattern[] triple = [.. finders.Select(f => scene.Near(f.Column, f.Row))];

        for (var first = 0; first < 3; first++)
        {
            FinderPattern[] ordered = [triple[first], triple[(first + 1) % 3], triple[(first + 2) % 3]];
            await Assert.That(QRImageDecoder.AreSymbolFinders(scene.View, ordered)).IsFalse().Because($"{what}, starting at {first}");
        }
    }

    public static IEnumerable<NotASymbol> NotSymbols() => Enum.GetValues<NotASymbol>();

    /// <summary>The format word of error correction level M and mask 0, and one of another level and mask.</summary>
    private const int Word = 0x5412;

    private const int OtherWord = 0x77C4;

    [Test]
    // Both copies exact
    [Arguments(Word, Word, true)]
    // Copy 1 a bit off, the most it may be
    [Arguments(Word ^ 0x0010, Word, true)]
    [Arguments(Word ^ 0x0011, Word, false)]
    // Copy 2 a bit off beside each finder, the most each may be
    [Arguments(Word, Word ^ 0x0101, true)]
    // A bit off in copy 1 and beside one finder: two in all, the most
    [Arguments(Word ^ 0x0010, Word ^ 0x0001, true)]
    [Arguments(Word ^ 0x0010, Word ^ 0x0100, true)]
    // A bit off in each of the three parts: each within its bound, three in all
    [Arguments(Word ^ 0x0010, Word ^ 0x0101, false)]
    // Two bits off beside one finder, none beside the other: under the three a decode corrects, and still no
    [Arguments(Word, Word ^ 0x0003, false)]
    [Arguments(Word, Word ^ 0x0300, false)]
    // The eight bits beside one finder are the word's, the seven beside the other are not
    [Arguments(Word, (Word & 0x00FF) | (OtherWord & 0x7F00), false)]
    [Arguments(Word, (OtherWord & 0x00FF) | (Word & 0x7F00), false)]
    // Each copy a word, not the same one
    [Arguments(Word, OtherWord, false)]
    // No word in copy 1
    [Arguments(0, Word, false)]
    [Arguments(0x7FFF, 0x7FFF, false)]
    public async Task IsSymbolFormat_EachFinderAnswersForTheBitsBesideIt(int copy1, int copy2, bool expected)
        => await Assert.That(QRImageDecoder.IsSymbolFormat(copy1, copy2)).IsEqualTo(expected);

    [Test]
    // A square corner of equal legs and sizes
    [Arguments(100f, 0f, 0f, 100f, 4f, 4f, 4f, true)]
    // One leg twice the other, the most it may be, and past it
    [Arguments(200f, 0f, 0f, 100f, 4f, 4f, 4f, true)]
    [Arguments(201f, 0f, 0f, 100f, 4f, 4f, 4f, false)]
    [Arguments(100f, 0f, 0f, 201f, 4f, 4f, 4f, false)]
    // The legs 61° and 119° apart, and 59° and 121°
    [Arguments(100f, 0f, 48.5f, 87.5f, 4f, 4f, 4f, true)]
    [Arguments(100f, 0f, -48.5f, 87.5f, 4f, 4f, 4f, true)]
    [Arguments(100f, 0f, 51.5f, 85.7f, 4f, 4f, 4f, false)]
    [Arguments(100f, 0f, -51.5f, 85.7f, 4f, 4f, 4f, false)]
    // In a line
    [Arguments(100f, 0f, 200f, 0f, 4f, 4f, 4f, false)]
    // One finder twice another's size, the most it may be, and past it, whichever finder it is
    [Arguments(100f, 0f, 0f, 100f, 4f, 8f, 4f, true)]
    [Arguments(100f, 0f, 0f, 100f, 4f, 8.1f, 4f, false)]
    [Arguments(100f, 0f, 0f, 100f, 8.1f, 4f, 4f, false)]
    [Arguments(100f, 0f, 0f, 100f, 4f, 4f, 8.1f, false)]
    public async Task IsCornerShape_ByTheCentresAndSizesAlone(float uX, float uY, float vX, float vY, float cornerSize, float besideSize, float belowSize, bool expected)
    {
        var corner = new FinderPattern { X = 300f, Y = 300f, ModuleSize = cornerSize, Count = 9 };
        var beside = new FinderPattern { X = 300f + uX, Y = 300f + uY, ModuleSize = besideSize, Count = 9 };
        var below = new FinderPattern { X = 300f + vX, Y = 300f + vY, ModuleSize = belowSize, Count = 9 };

        await Assert.That(QRImageDecoder.IsCornerShape(corner, beside, below, MathF.Sqrt(uX * uX + uY * uY), MathF.Sqrt(vX * vX + vY * vY))).IsEqualTo(expected);
    }

    /// <summary>
    /// The public decoders hand the test over: a Standard QR symbol read as another symbology costs under half of what it costs the decoder given no test, which searches each of its finders.
    /// Version 1, whose finders Micro QR's own rule for a longer symbol does not spare. The fastest of the calls of each, taken in turn, is compared: a stall of the machine lands in some calls and not in the fastest.
    /// </summary>
    [Test]
    [NotInParallel]
    [Arguments(Symbology.MicroQR, false)]
    [Arguments(Symbology.MicroQR, true)]
    [Arguments(Symbology.RmQR, false)]
    [Arguments(Symbology.RmQR, true)]
    public async Task PublicDecoders_AtAStandardQRSymbol_CostUnderHalfOfTheSearchOfItsFinders(Symbology symbology, bool everySymbol)
    {
        var (luminance, width, height) = Render(StandardQRAlone(1), Draw.Turned);
        var destination = new char[256];

        bool Told() => (symbology, everySymbol) switch
        {
            (Symbology.MicroQR, false) => MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, destination, out _, out _),
            (Symbology.MicroQR, true) => MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length != 0,
            (_, false) => RmQRCodeDecoder.TryDecodeImage(luminance, width, height, destination, out _, out _),
            _ => RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length != 0,
        };
        bool Untold() => (symbology, everySymbol) switch
        {
            (Symbology.MicroQR, false) => MicroQRImageDecoder.DecodeLuminance(luminance, width, height, destination, out _, out _) == DecodeStatus.Success,
            (Symbology.MicroQR, true) => MicroQRImageDecoder.DecodeSymbols(luminance, width, height).Length != 0,
            (_, false) => RmQRImageDecoder.DecodeLuminance(luminance, width, height, destination, out _, out _) == DecodeStatus.Success,
            _ => RmQRImageDecoder.DecodeSymbols(luminance, width, height).Length != 0,
        };

        await Assert.That(Told()).IsFalse();
        await Assert.That(Untold()).IsFalse();
        var (told, untold) = (long.MaxValue, long.MaxValue);
        for (var i = 0; i < 15; i++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            Told();
            var between = System.Diagnostics.Stopwatch.GetTimestamp();
            Untold();
            untold = Math.Min(untold, System.Diagnostics.Stopwatch.GetTimestamp() - between);
            told = Math.Min(told, between - start);
        }

        await Assert.That(told * 2).IsLessThan(untold)
            .Because($"the fastest call: {told * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms told, {untold * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms untold");
    }

    private static DecodeStatus DecodeCandidate(Symbology symbology, in ImageView image, FinderPattern candidate, ref StandardFinderJudge judge)
    {
        return symbology == Symbology.MicroQR
            ? Decode<MicroQRImageDecoder.CandidateDecoder, MicroQRCodeDecodeInfo>(default, image, candidate, ref judge)
            : Decode<RmQRImageDecoder.CandidateDecoder, RmQRCodeDecodeInfo>(default, image, candidate, ref judge);

        static DecodeStatus Decode<TDecoder, TInfo>(TDecoder decoder, in ImageView image, FinderPattern candidate, ref StandardFinderJudge judge)
            where TDecoder : struct, ICandidateDecoder<TInfo>
        {
            var result = new SearchResult<TInfo>(ReportRule.Furthest, decoder.NotDetected);
            return decoder.DecodeCandidate(image, candidate, new byte[decoder.ModuleBufferLength], new char[1024], out _, out _, ref result, ref judge);
        }
    }

    public static IEnumerable<(Symbology Symbology, int Version, Draw Draw)> DecodersAtStandardQRFinders()
    {
        foreach (var symbology in new[] { Symbology.MicroQR, Symbology.RmQR })
        {
            foreach (var version in new[] { 1, 4, 10 })
            {
                foreach (var draw in new[] { Draw.Crisp, Draw.Turned, Draw.Mirrored })
                    yield return (symbology, version, draw);
            }
        }
    }

    [Test]
    [MethodDataSource(nameof(DecodersAtStandardQRFinders))]
    public async Task DecodeCandidate_AtAStandardQRSymbolsFinder_AsksAndEndsOnTheAnswer(Symbology symbology, int version, Draw draw)
    {
        var scene = Find(Render(StandardQRAlone(version), draw));
        var asked = 0;
        for (var c = 0; c < 3; c++)
        {
            var judge = new StandardFinderJudge(scene.Ranked, scene.Ranked[c], QRImageDecoder.AreSymbolFinders);
            var status = DecodeCandidate(symbology, scene.View, scene.Ranked[c], ref judge);
            await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
            if (!judge.WasAsked)
                continue;
            asked++;
            await Assert.That(judge.IsStandardFinder(scene.View)).IsTrue().Because($"asked at {symbology}, version {version}, {draw}, candidate {c}, the answer is yes");
        }

        // Micro QR's decode ends before its search at a finder whose symbol is longer than any of its own (FinderExtentProbe), which a version 1 symbol is not
        if (symbology == Symbology.RmQR || version == 1)
            await Assert.That(asked).IsEqualTo(3).Because($"{symbology} at version {version}, {draw}");
    }

    public static IEnumerable<(Symbology Symbology, Draw Draw)> OwnSymbols()
    {
        foreach (var symbology in new[] { Symbology.MicroQR, Symbology.RmQR })
        {
            foreach (var draw in new[] { Draw.Crisp, Draw.CrispFractional, Draw.Smooth, Draw.Mirrored, Draw.TurnedMirrored })
                yield return (symbology, draw);
        }
    }

    /// <summary>
    /// A symbol that reads before its decoder's search is not judged, on a sheet where its finder stands with two others as a Standard QR symbol's would: what already reads runs nothing new.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(OwnSymbols))]
    public async Task DecodeCandidate_AtASymbolThatReadsBeforeItsSearch_DoesNotAsk(Symbology symbology, Draw draw)
    {
        var (canvas, _) = Compose(symbology == Symbology.MicroQR ? NotASymbol.MicroQRWhereAVersion3SymbolsFindersAre : NotASymbol.RmQRWhereAVersion7SymbolsFindersAre);
        var scene = Find(Render(canvas, draw));
        await Assert.That(scene.Ranked.Length).IsGreaterThanOrEqualTo(3);

        for (var c = 0; c < 3; c++)
        {
            var judge = new StandardFinderJudge(scene.Ranked, scene.Ranked[c], QRImageDecoder.AreSymbolFinders);
            var status = DecodeCandidate(symbology, scene.View, scene.Ranked[c], ref judge);
            await Assert.That(status).IsEqualTo(DecodeStatus.Success).Because($"{symbology}, {draw}, candidate {c}");
            await Assert.That(judge.WasAsked).IsFalse().Because($"{symbology}, {draw}, candidate {c}");
        }
    }

    [Test]
    public async Task IsStandardFinder_OnASheetOfMicroQRSymbols_NoForEachCandidate()
    {
        var canvas = new Canvas(90, 90);
        string[] texts = ["12345", "FQR 1", "987", "0123456789", "FQR MICRO 3", "55", "ABC12", "31415", "FQR"];
        for (var i = 0; i < texts.Length; i++)
            canvas.Stamp(MicroQR(texts[i]), 10 + i % 3 * 22, 10 + i / 3 * 22, i % 4);
        var scene = Find(Render(canvas, Draw.Crisp));
        await Assert.That(scene.Ranked.Length).IsGreaterThanOrEqualTo(texts.Length);

        foreach (var candidate in scene.Ranked)
        {
            var judge = new StandardFinderJudge(scene.Ranked, candidate, QRImageDecoder.AreSymbolFinders);
            await Assert.That(judge.IsStandardFinder(scene.View)).IsFalse();
        }
    }

    /// <summary>What stands in the scan's candidates beside a Standard QR symbol's three finders.</summary>
    public enum Crowd
    {
        /// <summary>Nine candidates ahead of the three in rank, far from them: the three are the nearest.</summary>
        FarAndAheadInRank,
        /// <summary>Eight candidates nearer the corner than its symbol's other finders, of a module size no finder of the symbol can have.</summary>
        NearOfAnotherModuleSize,
        /// <summary>Six candidates of the symbol's module size nearer the corner than its other finders: with the two, the eight nearest.</summary>
        SixNearer,
        /// <summary>Seven such candidates: one of the symbol's finders is the ninth nearest.</summary>
        SevenNearer,
    }

    public static IEnumerable<(Crowd Crowd, bool Expected)> Crowds() =>
    [
        (Crowd.FarAndAheadInRank, true),
        (Crowd.NearOfAnotherModuleSize, true),
        (Crowd.SixNearer, true),
        (Crowd.SevenNearer, false),
    ];

    [Test]
    [MethodDataSource(nameof(Crowds))]
    public async Task IsStandardFinder_JudgesWithTheEightNearestCandidatesOfItsModuleSize(Crowd crowd, bool expected)
    {
        // The symbol's finders are 18 modules of 4 pixels apart, 72 pixels
        var scene = Find(Render(StandardQRAlone(2), Draw.Crisp));
        var corner = scene.Near(Margin + 3, Margin + 3);
        FinderPattern Decoy(float dx, float dy, float moduleSize) => new() { X = corner.X + dx, Y = corner.Y + dy, ModuleSize = moduleSize, Count = 1000 };
        var decoys = crowd switch
        {
            Crowd.FarAndAheadInRank => Enumerable.Range(0, 9).Select(i => Decoy(5000f + 100f * i, 5000f, corner.ModuleSize)),
            Crowd.NearOfAnotherModuleSize => Enumerable.Range(0, 8).Select(i => Decoy(-10f - i, -10f, i % 2 == 0 ? corner.ModuleSize * 2.1f : corner.ModuleSize / 2.1f)),
            Crowd.SixNearer => Enumerable.Range(0, 6).Select(i => Decoy(-10f - i, -10f, corner.ModuleSize)),
            Crowd.SevenNearer => Enumerable.Range(0, 7).Select(i => Decoy(-10f - i, -10f, corner.ModuleSize)),
            _ => throw new InvalidOperationException(crowd.ToString()),
        };
        var ranked = Pinned([.. decoys, .. scene.Ranked]);

        var judge = new StandardFinderJudge(ranked, corner, QRImageDecoder.AreSymbolFinders);

        await Assert.That(judge.IsStandardFinder(scene.View)).IsEqualTo(expected);
    }

    [Test]
    public async Task IsStandardFinder_YesKeepsTheThreeFinders_AndNoOther()
    {
        // A Standard QR symbol with a Micro QR symbol beside it
        var canvas = new Canvas(80, 60).Stamp(StandardQR(2), 13, 13).Stamp(MicroQR("12345"), 55, 20);
        var scene = Find(Render(canvas, Draw.Crisp));
        var micro = scene.Near(55, 20);
        var corner = scene.Near(13, 13);

        var kept = new StandardFinders();
        var judge = new StandardFinderJudge(scene.Ranked, corner, QRImageDecoder.AreSymbolFinders);
        await Assert.That(judge.WasAsked).IsFalse();
        await Assert.That(judge.IsStandardFinder(scene.View)).IsTrue();
        await Assert.That(judge.WasAsked).IsTrue();
        judge.KeepIn(ref kept);

        await Assert.That(kept.Holds(corner)).IsTrue();
        await Assert.That(kept.Holds(scene.Near(13 + 18, 13))).IsTrue();
        await Assert.That(kept.Holds(scene.Near(13, 13 + 18))).IsTrue();
        await Assert.That(kept.Holds(micro)).IsFalse();

        // A no keeps nothing
        var none = new StandardFinders();
        var microJudge = new StandardFinderJudge(scene.Ranked, micro, QRImageDecoder.AreSymbolFinders);
        await Assert.That(microJudge.IsStandardFinder(scene.View)).IsFalse();
        microJudge.KeepIn(ref none);
        await Assert.That(none.Holds(micro)).IsFalse();
        await Assert.That(none.Holds(corner)).IsFalse();
    }

    [Test]
    // The same centre, and one a module off, as another pass finds it
    [Arguments(0f, 0f, 4f, true)]
    [Arguments(4f, 0f, 4f, true)]
    [Arguments(0f, -5.5f, 4f, true)]
    // A module and a half and past: another finder
    [Arguments(6f, 0f, 4f, false)]
    [Arguments(4.5f, 4.5f, 4f, false)]
    // The larger of the two sizes measures
    [Arguments(8f, 0f, 6f, true)]
    [Arguments(9f, 0f, 6f, false)]
    public async Task Holds_ACandidateWithinAModuleAndAHalfOfAKeptFinder(float dx, float dy, float moduleSize, bool expected)
    {
        var kept = new StandardFinders();
        kept.Keep(new FinderPattern { X = 100f, Y = 100f, ModuleSize = 4f, Count = 9 });

        await Assert.That(kept.Holds(new FinderPattern { X = 100f + dx, Y = 100f + dy, ModuleSize = moduleSize, Count = 9 })).IsEqualTo(expected);
    }

    [Test]
    public async Task Keep_PastItsRoom_KeepsTheFirstItHasRoomFor()
    {
        var kept = new StandardFinders();
        for (var i = 0; i < StandardFinders.Capacity + 2; i++)
            kept.Keep(new FinderPattern { X = 100f * i, Y = 0f, ModuleSize = 4f, Count = 9 });

        for (var i = 0; i < StandardFinders.Capacity + 2; i++)
            await Assert.That(kept.Holds(new FinderPattern { X = 100f * i, Y = 0f, ModuleSize = 4f, Count = 9 })).IsEqualTo(i < StandardFinders.Capacity);
    }

    /// <summary>A decoder that asks at every candidate and reads nothing, recording each candidate it is given.</summary>
    private readonly struct AskingDecoder(List<(FinderPattern Candidate, bool Standard)> calls, List<FinderPattern>? tested = null) : ISymbolsDecoder<int, int>
    {
        public bool Fast => false;

        /// <summary>The test, recording the first of each three it says yes to: an answer a kept finder gets runs no test.</summary>
        public ThreeFinderSymbolTest? StandardFinders
        {
            get
            {
                var yes = tested;
                return (in ImageView image, ReadOnlySpan<FinderPattern> triple) =>
                {
                    if (!QRImageDecoder.AreSymbolFinders(image, triple))
                        return false;
                    yes?.Add(triple[0]);
                    return true;
                };
            }
        }

        public int NotDetected => 0;

        public int ModuleBufferLength => 1;

        public int MaxChars => 16;

        public SymbolCorners Corners(in int info) => default;

        public int WithoutCorners(in int info) => info;

        public int Result(string text, in int info) => info;

        public SymbolCorners ResultCorners(in int result) => default;

        public void FillHistogram(ReadOnlySpan<byte> luminance, Span<int> histogram) => Binarizer.FillHistogram(luminance, histogram);

        public DecodeStatus DecodeCandidate(in ImageView image, FinderPattern candidate, Span<byte> modules, Span<char> destination, out int charsWritten, out int info, ref SearchResult<int> result, ref StandardFinderJudge standard)
        {
            calls.Add((candidate, standard.IsStandardFinder(image)));
            charsWritten = 0;
            info = 0;
            result.Other(DecodeStatus.FormatInformationInvalid, 0, 0);
            return DecodeStatus.FormatInformationInvalid;
        }
    }

    /// <summary>
    /// The test runs for one finder of the symbol. The other two, and all three in the next scan and the next pass, are decoded up to the question and get the answer there with no test.
    /// </summary>
    [Test]
    [Arguments(Draw.Crisp)]
    [Arguments(Draw.Turned)]
    public async Task Scan_TestsOneFinderOfAStandardQRSymbol_AndAnswersItsFindersFromThenOn(Draw draw)
    {
        // Beside a Micro QR symbol, whose finder gets a no in each scan
        var canvas = new Canvas(80, 60).Stamp(StandardQR(2), 13, 13).Stamp(MicroQR("12345"), 55, 20);
        var image = Render(canvas, draw);
        var threshold = Binarizer.ComputeOtsuThreshold(image.Luminance, out var grey);
        var view = new ImageView(image.Luminance, image.Width, image.Height, threshold, grey);
        var calls = new List<(FinderPattern Candidate, bool Standard)>();
        var tested = new List<FinderPattern>();
        var decoder = new AskingDecoder(calls, tested);
        var standard = new StandardFinders();
        Span<FinderPattern> tried = stackalloc FinderPattern[CandidateScan.MaxCandidatesToTry];

        CandidateScan.Scan<AskingDecoder, int>(ref decoder, view, new char[16], out _, out _, fullSweep: false, skip: default, tried, out var triedCount, out _, ref standard);
        var strided = calls.Count;
        CandidateScan.Scan<AskingDecoder, int>(ref decoder, view, new char[16], out _, out _, fullSweep: true, tried.Slice(0, triedCount), tried: default, out _, out _, ref standard);
        // Another pass finds the same finders
        var before = calls.Count;
        CandidateScan.Scan<AskingDecoder, int>(ref decoder, view, new char[16], out _, out _, fullSweep: true, skip: default, tried: default, out _, out _, ref standard);

        await Assert.That(tested.Count).IsEqualTo(1).Because("one finder of the symbol is tested, and its answer covers the three");
        await Assert.That(calls.Take(strided).Count(static c => c.Standard)).IsEqualTo(3).Because("each finder of the symbol is decoded up to the question");
        await Assert.That(calls.Skip(before).Count(static c => c.Standard)).IsEqualTo(3).Because("the later pass decodes them up to the question again");
        await Assert.That(calls.Skip(before).Count(static c => !c.Standard)).IsEqualTo(1).Because("the Micro QR symbol's finder is no Standard QR symbol's");
    }

    /// <summary>The read of every symbol runs every pass, each with both finder scans: the test runs for one finder of the symbol in all of them.</summary>
    [Test]
    [Arguments(Draw.Crisp)]
    [Arguments(Draw.Smooth)]
    [Arguments(Draw.Turned)]
    public async Task DecodeSymbols_TestsOneFinderOfAStandardQRSymbol_InAllItsPasses(Draw draw)
    {
        var canvas = new Canvas(80, 60).Stamp(StandardQR(2), 13, 13).Stamp(MicroQR("12345"), 55, 20);
        var image = Render(canvas, draw);
        var calls = new List<(FinderPattern Candidate, bool Standard)>();
        var tested = new List<FinderPattern>();
        var decoder = new AskingDecoder(calls, tested);

        CandidateScan.DecodeSymbols<AskingDecoder, int, int>(ref decoder, image.Luminance, image.Width, image.Height);

        await Assert.That(tested.Count).IsEqualTo(1);
        await Assert.That(calls.Count(static c => c.Standard)).IsGreaterThanOrEqualTo(3);
        // The Micro QR symbol's finder is still decoded, and gets a no
        await Assert.That(calls.Count(static c => !c.Standard)).IsGreaterThanOrEqualTo(1);
    }

    /// <summary>
    /// The strided scan's list of what it decoded is the list of its candidates itself. A judge reads those candidates when it is asked, so none is written over while one is still to be decoded:
    /// with twelve Standard QR symbols on a page, each finder's own symbol is among its eight nearest, and the test runs once a symbol.
    /// </summary>
    [Test]
    public async Task DecodeSymbols_OnAPageOfStandardQRSymbols_TestsOneFinderOfEach()
    {
        var qr = StandardQR(2);
        var canvas = new Canvas(4 * 37 + 2 * Margin, 3 * 37 + 2 * Margin);
        for (var i = 0; i < 12; i++)
            canvas.Stamp(qr, Margin + 3 + 37 * (i % 4), Margin + 3 + 37 * (i / 4));
        var image = Render(canvas, Draw.Crisp);
        var calls = new List<(FinderPattern Candidate, bool Standard)>();
        var tested = new List<FinderPattern>();
        var decoder = new AskingDecoder(calls, tested);

        CandidateScan.DecodeSymbols<AskingDecoder, int, int>(ref decoder, image.Luminance, image.Width, image.Height);

        await Assert.That(tested.Count).IsEqualTo(12);
        await Assert.That(calls.All(static c => c.Standard)).IsTrue();
    }

    /// <summary>A decoder that reads one symbol, at the first candidate it is given inside a rectangle, and asks at every other candidate, with a test that says no and records the threes it is given.</summary>
    private readonly struct ReadingDecoder(List<(FinderPattern Candidate, FinderPattern Beside, FinderPattern Below)> offered, float right, float bottom) : ISymbolsDecoder<int, int>
    {
        public bool Fast => false;

        public ThreeFinderSymbolTest? StandardFinders
        {
            get
            {
                var threes = offered;
                return (in ImageView image, ReadOnlySpan<FinderPattern> triple) =>
                {
                    threes.Add((triple[0], triple[1], triple[2]));
                    return false;
                };
            }
        }

        public int NotDetected => 0;

        public int ModuleBufferLength => 1;

        public int MaxChars => 16;

        public SymbolCorners Corners(in int info) => default;

        public int WithoutCorners(in int info) => info;

        public int Result(string text, in int info) => info;

        public SymbolCorners ResultCorners(in int result) => new(new ImagePoint(0f, 0f), new ImagePoint(right, 0f), new ImagePoint(right, bottom), new ImagePoint(0f, bottom));

        public void FillHistogram(ReadOnlySpan<byte> luminance, Span<int> histogram) => Binarizer.FillHistogram(luminance, histogram);

        public DecodeStatus DecodeCandidate(in ImageView image, FinderPattern candidate, Span<byte> modules, Span<char> destination, out int charsWritten, out int info, ref SearchResult<int> result, ref StandardFinderJudge standard)
        {
            charsWritten = 0;
            info = 1;
            if (candidate.X < right && candidate.Y < bottom)
                return DecodeStatus.Success;
            standard.IsStandardFinder(image);
            result.Other(DecodeStatus.FormatInformationInvalid, 0, 0);
            return DecodeStatus.FormatInformationInvalid;
        }
    }

    /// <summary>
    /// Candidates inside a symbol that read are not decoded, so the strided scan's list of what it decoded is shorter than its candidates, which it shares its memory with.
    /// A judge still reads the scan's candidates as the finder scan left them: each candidate is judged with eight others, none of them twice, which a list written over while candidates are still to be decoded does not give.
    /// </summary>
    [Test]
    public async Task DecodeSymbols_WithCandidatesItDoesNotDecode_JudgesEachOtherWithTheScansCandidates()
    {
        var qr = StandardQR(2);
        var canvas = new Canvas(4 * 37 + 2 * Margin, 3 * 37 + 2 * Margin);
        for (var i = 0; i < 12; i++)
            canvas.Stamp(qr, Margin + 3 + 37 * (i % 4), Margin + 3 + 37 * (i / 4));
        var image = Render(canvas, Draw.Crisp);
        var offered = new List<(FinderPattern Candidate, FinderPattern Beside, FinderPattern Below)>();
        // The left column of symbols lies in the rectangle that reads
        var decoder = new ReadingDecoder(offered, right: (Margin + 31) * 4f, bottom: image.Height);

        CandidateScan.DecodeSymbols<ReadingDecoder, int, int>(ref decoder, image.Luminance, image.Width, image.Height);

        var others = offered.GroupBy(static o => (o.Candidate.X, o.Candidate.Y, o.Candidate.ModuleSize, o.Candidate.Count), static o => new[] { (o.Beside.X, o.Beside.Y), (o.Below.X, o.Below.Y) }).ToArray();
        await Assert.That(others.Length).IsGreaterThanOrEqualTo(27);
        foreach (var asked in others)
        {
            // Every pair of eight others, and each of the eight a candidate of its own
            await Assert.That(asked.Count() % 28).IsEqualTo(0);
            await Assert.That(asked.SelectMany(static pair => pair).Distinct().Count()).IsEqualTo(8);
        }
    }

    /// <summary>A decoder with no test that asks at every candidate and reads nothing, recording each candidate it is given and its answer.</summary>
    private readonly struct UntestedDecoder(List<(float X, bool Standard)> calls) : ICandidateDecoder<int>
    {
        public bool Fast => false;

        public ThreeFinderSymbolTest? StandardFinders => null;

        public int NotDetected => 0;

        public int ModuleBufferLength => 1;

        public SymbolCorners Corners(in int info) => default;

        public int WithoutCorners(in int info) => info;

        public DecodeStatus DecodeCandidate(in ImageView image, FinderPattern candidate, Span<byte> modules, Span<char> destination, out int charsWritten, out int info, ref SearchResult<int> result, ref StandardFinderJudge standard)
        {
            calls.Add((candidate.X, standard.IsStandardFinder(image)));
            charsWritten = 0;
            info = 0;
            result.Other(DecodeStatus.FormatInformationInvalid, 0, 0);
            return DecodeStatus.FormatInformationInvalid;
        }
    }

    [Test]
    public async Task DecodeRanked_AKeptFinder_IsDecoded_AndGetsItsAnswerWithoutATest()
    {
        // Ten candidates in rank order, 100 pixels apart
        var ranked = Pinned(Enumerable.Range(0, 10).Select(static i => new FinderPattern { X = 100f * i, Y = 0f, ModuleSize = 4f, Count = 10 }).ToArray());
        var calls = new List<(float X, bool Standard)>();
        var decoder = new UntestedDecoder(calls);
        var standard = new StandardFinders();
        standard.Keep(ranked[1]);
        standard.Keep(ranked[9]);
        var tried = new FinderPattern[CandidateScan.MaxCandidatesToTry];

        var status = CandidateScan.DecodeRanked<UntestedDecoder, int>(ref decoder, default, ranked, new char[16], out _, out _, skip: default, tried, out var triedCount, ref standard);

        // The first eight in rank, the kept one among them
        await Assert.That(calls).IsEquivalentTo([(0f, false), (100f, true), (200f, false), (300f, false), (400f, false), (500f, false), (600f, false), (700f, false)], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(tried.Take(triedCount).Select(static c => c.X)).IsEquivalentTo(calls.Select(static c => c.X), TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(status).IsEqualTo(DecodeStatus.FormatInformationInvalid);
    }

    public static IEnumerable<(int Version, Draw Draw)> MixedImages()
    {
        foreach (var version in new[] { 1, 3, 7 })
        {
            foreach (var draw in new[] { Draw.Crisp, Draw.Smooth, Draw.Turned, Draw.Mirrored })
                yield return (version, draw);
        }
    }

    /// <summary>
    /// A Micro QR symbol and an rMQR symbol beside a Standard QR symbol read through every entry as they do alone, with the Micro QR symbol's finder where the Standard QR symbol's fourth corner would have one.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(MixedImages))]
    public async Task EveryEntry_ReadsTheSymbolsBesideAStandardQRSymbol(int version, Draw draw)
    {
        var qr = StandardQR(version);
        var pitch = qr.Columns - 7;
        var canvas = new Canvas(qr.Columns + 70, qr.Rows + 50)
            .Stamp(qr, Margin + 3, Margin + 3)
            // Past the corner with no finder, turned so its body lies away from the symbol
            .Stamp(MicroQR("FQR MICRO 3"), Margin + 3 + pitch + 10, Margin + 3 + pitch + 10)
            .Stamp(RmQR("FQR RMQR 22"), Margin + 3 + pitch + 12, Margin + 3);
        var (luminance, width, height) = Render(canvas, draw);

        await Assert.That(MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out var microText, out _)).IsTrue();
        await Assert.That(microText).IsEqualTo("FQR MICRO 3");
        await Assert.That(RmQRCodeDecoder.TryDecodeImage(luminance, width, height, out var rmqrText, out _)).IsTrue();
        await Assert.That(rmqrText).IsEqualTo("FQR RMQR 22");
        await Assert.That(MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Select(static s => s.Text)).IsEquivalentTo(["FQR MICRO 3"]);
        await Assert.That(RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Select(static s => s.Text)).IsEquivalentTo(["FQR RMQR 22"]);
        var all = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(all.Count(static s => s.Symbology == Symbology.StandardQR)).IsEqualTo(1);
        await Assert.That(all.Where(static s => s.Symbology != Symbology.StandardQR).Select(static s => s.Text)).IsEquivalentTo(["FQR MICRO 3", "FQR RMQR 22"]);
    }

    /// <summary>
    /// Symbols whose finders stand where a Standard QR symbol's three do are each read: no three of them pass for that symbol's.
    /// </summary>
    [Test]
    [Arguments(NotASymbol.MicroQRWhereAVersion1SymbolsFindersAre, Draw.Crisp)]
    [Arguments(NotASymbol.MicroQRWhereAVersion1SymbolsFindersAre, Draw.Turned)]
    [Arguments(NotASymbol.MicroQRWhereAVersion3SymbolsFindersAre, Draw.Smooth)]
    [Arguments(NotASymbol.MicroQRWhereAVersion3SymbolsFindersAre, Draw.Keystone)]
    [Arguments(NotASymbol.RmQRWhereAVersion7SymbolsFindersAre, Draw.Crisp)]
    [Arguments(NotASymbol.RmQRWhereAVersion7SymbolsFindersAre, Draw.Turned)]
    [Arguments(NotASymbol.RmQRWhereAVersion7SymbolsFindersAre, Draw.Keystone)]
    public async Task EveryEntry_ReadsThreeSymbolsWhoseFindersStandAsAStandardQRSymbolsDo(NotASymbol what, Draw draw)
    {
        var (canvas, _) = Compose(what);
        var (luminance, width, height) = Render(canvas, draw);

        var own = what == NotASymbol.RmQRWhereAVersion7SymbolsFindersAre
            ? RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Select(static s => s.Text).ToArray()
            : MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Select(static s => s.Text).ToArray();
        await Assert.That(own.Length).IsEqualTo(3);
        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, width, height).Select(static s => s.Text)).IsEquivalentTo(own);
    }

    /// <summary>The symbol with the modules of a rectangle inverted.</summary>
    private static (bool[] Modules, int Columns, int Rows) Inverted((bool[] Modules, int Columns, int Rows) symbol, int left, int top, int width, int height)
    {
        var modules = (bool[])symbol.Modules.Clone();
        for (var y = top; y < top + height; y++)
        {
            for (var x = left; x < left + width; x++)
                modules[y * symbol.Columns + x] = !modules[y * symbol.Columns + x];
        }
        return (modules, symbol.Columns, symbol.Rows);
    }

    public static IEnumerable<(Symbology Symbology, Draw Draw)> DamagedSymbols()
    {
        foreach (var symbology in new[] { Symbology.MicroQR, Symbology.RmQR })
        {
            foreach (var draw in new[] { Draw.Crisp, Draw.CrispFractional, Draw.Smooth, Draw.Turned, Draw.Keystone, Draw.Mirrored })
                yield return (symbology, draw);
        }
    }

    /// <summary>
    /// A symbol whose data is past correction reports the same failure with a Standard QR symbol beside it as with a bare page there: the Standard QR symbol's finders end with no report that goes ahead of the symbol's own.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(DamagedSymbols))]
    public async Task ADamagedSymbolBesideAStandardQRSymbol_ReportsItsOwnFailure(Symbology symbology, Draw draw)
    {
        // Data modules inverted clear of the finder and the format information beside it
        var damaged = symbology == Symbology.MicroQR
            ? Inverted(MicroQR("FQR MICRO 3"), 9, 9, 6, 6)
            : Inverted(RmQR("FQR RMQR 22"), 12, 1, 14, 5);
        var qr = StandardQR(2);
        var pitch = qr.Columns - 7;
        Canvas Page(bool withStandardQR)
        {
            var canvas = new Canvas(qr.Columns + 70, qr.Rows + 50);
            if (withStandardQR)
                canvas.Stamp(qr, Margin + 3, Margin + 3);
            return canvas.Stamp(damaged, Margin + 3 + pitch + 12, Margin + 3 + (symbology == Symbology.MicroQR ? pitch + 10 : 0));
        }
        DecodeStatus Status((byte[] Luminance, int Width, int Height) image)
        {
            if (symbology == Symbology.MicroQR)
            {
                MicroQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, out _, out var micro);
                return micro.Status;
            }
            RmQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, out _, out var rmqr);
            return rmqr.Status;
        }

        var alone = Status(Render(Page(withStandardQR: false), draw));
        var beside = Status(Render(Page(withStandardQR: true), draw));

        // The damage is past correction, and the symbol was found
        await Assert.That(alone).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(alone).IsNotEqualTo(DecodeStatus.NotDetected);
        await Assert.That(beside).IsEqualTo(alone);
    }

    /// <summary>The symbols set where a cut Standard QR symbol's finder was: Micro QR symbols of three versions and two levels, and rMQR symbols.</summary>
    private static List<(Symbology Symbology, string Name, string Text, (bool[] Modules, int Columns, int Rows) Symbol)> SymbolsForTheCutFinder()
    {
        var symbols = new List<(Symbology, string, string, (bool[], int, int))>();
        foreach (var text in new[] { "123", "1", "42", "98765", "A1", "FQR", "0000", "31415926" })
        {
            foreach (var version in new[] { MicroQRVersion.M2, MicroQRVersion.M3, MicroQRVersion.M4 })
            {
                foreach (var eccLevel in new[] { MicroQREccLevel.L, MicroQREccLevel.M })
                {
                    try
                    {
                        var micro = MicroQRCodeGenerator.Create(text, eccLevel, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0, Version = version });
                        symbols.Add((Symbology.MicroQR, $"{version}-{eccLevel}", text, Modules(micro.Size, micro.Size, (r, c) => micro[r, c])));
                    }
                    catch (ArgumentException)
                    {
                        // The text does not fit the version
                    }
                }
            }
            foreach (var eccLevel in new[] { RmQREccLevel.M, RmQREccLevel.H })
            {
                var rmqr = RmQRCodeGenerator.Create(text, eccLevel, new RmQRCodeGeneratorOptions { QuietZoneSize = 0 });
                symbols.Add((Symbology.RmQR, $"rMQR {eccLevel}", text, Modules(rmqr.Width, rmqr.Height, (r, c) => rmqr[r, c])));
                var longer = RmQRCodeGenerator.Create(text + " FEATHERQR " + text, eccLevel, new RmQRCodeGeneratorOptions { QuietZoneSize = 0 });
                symbols.Add((Symbology.RmQR, $"rMQR {eccLevel}", text + " FEATHERQR " + text, Modules(longer.Width, longer.Height, (r, c) => longer[r, c])));
            }
        }
        return symbols;
    }

    /// <summary>
    /// A Micro QR or rMQR symbol whose finder stands where the finder of a cut Standard QR symbol was reads through every entry.
    /// The cut symbol keeps two finders, one timing pattern whole and the other but for a module, copy 1 of its format information and half of copy 2, and the other symbol's own modules pass for the other half about once in thirty: of the symbols here, some do beside each of these four.
    /// So what three finders state ends a candidate's search and no more: each of them is still decoded as far as a symbol that reads without the search goes.
    /// </summary>
    [Test]
    [Arguments(2, QREccLevel.M, "HELLO")]
    [Arguments(2, QREccLevel.M, "abc")]
    [Arguments(3, QREccLevel.L, "HELLO")]
    [Arguments(3, QREccLevel.L, "abc")]
    public async Task EveryEntry_ReadsASymbolWhereACutStandardQRSymbolsFinderWas(int version, QREccLevel eccLevel, string qrText)
    {
        var qrData = QRCodeGenerator.Create(qrText, eccLevel, new QRCodeGeneratorOptions { QuietZoneSize = 0, Version = version });
        var qr = Modules(qrData.Size, qrData.Size, (r, c) => qrData[r, c]);
        // The symbol's columns up to two short of its right finder
        var kept = qr.Columns - 9;
        var unread = new List<string>();
        var passedForTheThird = new Dictionary<Symbology, int> { [Symbology.MicroQR] = 0, [Symbology.RmQR] = 0 };
        foreach (var (symbology, name, text, symbol) in SymbolsForTheCutFinder())
        {
            // The other symbol's finder in the cut finder's place
            var canvas = new Canvas(qr.Columns + symbol.Columns + 2 * Margin, qr.Rows + 2 * Margin)
                .Stamp(qr, Margin + 3, Margin + 3)
                .Clear(Margin + kept, 0, qr.Columns + symbol.Columns + Margin - kept, qr.Rows + 2 * Margin)
                .Stamp(symbol, Margin + qr.Columns - 4, Margin + 3);
            var image = Render(canvas, Draw.Crisp);
            var scene = Find(image);
            var judge = new StandardFinderJudge(scene.Ranked, scene.Near(Margin + qr.Columns - 4, Margin + 3), QRImageDecoder.AreSymbolFinders);
            if (judge.IsStandardFinder(scene.View))
                passedForTheThird[symbology]++;

            bool one;
            bool every;
            if (symbology == Symbology.MicroQR)
            {
                one = MicroQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, out var read, out _) && read == text;
                every = MicroQRCodeDecoder.DecodeImageSymbols(image.Luminance, image.Width, image.Height).Select(static s => s.Text).SequenceEqual([text]);
            }
            else
            {
                one = RmQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, out var read, out _) && read == text;
                every = RmQRCodeDecoder.DecodeImageSymbols(image.Luminance, image.Width, image.Height).Select(static s => s.Text).SequenceEqual([text]);
            }
            var any = SymbolDecoder.DecodeImageSymbols(image.Luminance, image.Width, image.Height).Select(static s => s.Text).SequenceEqual([text]);
            if (!one || !every || !any)
                unread.Add($"{name} \"{text}\": one symbol {one}, every symbol {every}, every symbology {any}");
        }

        await Assert.That(unread).IsEmpty();
        // The case is the one meant: beside this symbol some symbol's finder does pass for its third
        await Assert.That(passedForTheThird[Symbology.MicroQR] + passedForTheThird[Symbology.RmQR]).IsGreaterThan(0);
    }

    /// <summary>
    /// The judge reads its scan's candidates when it is asked and not before: a decode that ends unasked has run nothing over them.
    /// </summary>
    [Test]
    public async Task IsStandardFinder_ReadsTheCandidatesWhenItIsAsked()
    {
        var scene = Find(Render(StandardQRAlone(2), Draw.Crisp));
        var corner = scene.Near(Margin + 3, Margin + 3);
        // The scan's list with the symbol's other finders out of it, until the judge is made
        var ranked = Pinned(scene.Ranked);
        var held = ranked.ToArray();
        for (var i = 0; i < ranked.Length; i++)
        {
            if (ranked[i].X != corner.X || ranked[i].Y != corner.Y)
                ranked[i] = new FinderPattern { X = 5000f + i, Y = 5000f, ModuleSize = corner.ModuleSize, Count = 1 };
        }

        var judge = new StandardFinderJudge(ranked, corner, QRImageDecoder.AreSymbolFinders);
        held.CopyTo(ranked, 0);

        await Assert.That(judge.IsStandardFinder(scene.View)).IsTrue();
    }

    public static IEnumerable<(Symbology Symbology, int Version, Draw Draw)> StandardQRSymbolsReadAsAnother()
    {
        foreach (var draw in new[] { Draw.Crisp, Draw.Smooth, Draw.Turned, Draw.Mirrored })
        {
            foreach (var version in new[] { 1, 2, 4, 7 })
                yield return (Symbology.RmQR, version, draw);
            // Micro QR asks in its search, which a finder with a symbol longer than any Micro QR symbol beside it does not reach (FinderExtentProbe): from version 2 its decode ends unasked, with its own report
            yield return (Symbology.MicroQR, 1, draw);
        }
    }

    /// <summary>
    /// An image of a Standard QR symbol holds no Micro QR or rMQR symbol, and the read says so: what the decode of each of its finders got to before the answer is not reported as a symbol that failed.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(StandardQRSymbolsReadAsAnother))]
    public async Task AStandardQRSymbolReadAsAnotherSymbology_ReportsNotDetected(Symbology symbology, int version, Draw draw)
    {
        var image = Render(StandardQRAlone(version), draw);

        DecodeStatus status;
        if (symbology == Symbology.MicroQR)
        {
            MicroQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, out _, out var micro);
            status = micro.Status;
        }
        else
        {
            RmQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, out _, out var rmqr);
            status = rmqr.Status;
        }

        await Assert.That(status).IsEqualTo(DecodeStatus.NotDetected);
    }

    /// <summary>A decoder with no test that asks at every candidate, and ends a candidate that got a yes with a status of its own.</summary>
    private readonly struct EndingDecoder(DecodeStatus afterYes) : ICandidateDecoder<int>
    {
        public bool Fast => false;

        public ThreeFinderSymbolTest? StandardFinders => null;

        public int NotDetected => 0;

        public int ModuleBufferLength => 1;

        public SymbolCorners Corners(in int info) => default;

        public int WithoutCorners(in int info) => info;

        public DecodeStatus DecodeCandidate(in ImageView image, FinderPattern candidate, Span<byte> modules, Span<char> destination, out int charsWritten, out int info, ref SearchResult<int> result, ref StandardFinderJudge standard)
        {
            charsWritten = 0;
            info = 0;
            var status = standard.IsStandardFinder(image) ? afterYes : DecodeStatus.NotDetected;
            result.Other(status, 0, 0);
            return status;
        }
    }

    /// <summary>
    /// A symbol read after the answer keeps its result. Micro QR decodes round a confirmed grid after its search, so a symbol whose finder got a yes can still read there, and a destination too short for its text is then reported as that: a caller that sees it makes room and reads. So is a verdict on its content.
    /// What is not reported after a yes is a failure to read.
    /// </summary>
    [Test]
    [Arguments(DecodeStatus.DestinationTooSmall, DecodeStatus.DestinationTooSmall)]
    [Arguments(DecodeStatus.UnmappedCharacter, DecodeStatus.UnmappedCharacter)]
    [Arguments(DecodeStatus.UnsupportedContent, DecodeStatus.UnsupportedContent)]
    [Arguments(DecodeStatus.DataUncorrectable, DecodeStatus.NotDetected)]
    [Arguments(DecodeStatus.InvalidBitstream, DecodeStatus.NotDetected)]
    [Arguments(DecodeStatus.FormatInformationInvalid, DecodeStatus.NotDetected)]
    public async Task DecodeRanked_AfterAYes_ReportsASymbolThatReadAndNoFailureToRead(DecodeStatus afterYes, DecodeStatus expected)
    {
        var ranked = Pinned([new FinderPattern { X = 100f, Y = 100f, ModuleSize = 4f, Count = 10 }]);
        var decoder = new EndingDecoder(afterYes);
        var standard = new StandardFinders();
        standard.Keep(ranked[0]);

        var status = CandidateScan.DecodeRanked<EndingDecoder, int>(ref decoder, default, ranked, new char[16], out _, out _, skip: default, tried: default, out _, ref standard);

        await Assert.That(status).IsEqualTo(expected);
    }

    /// <summary>
    /// A Micro QR symbol beside a Standard QR symbol cut to its left sixteen columns, with the masks that make the cut symbol's finders and the Micro QR symbol's own pass for three of a Standard QR symbol:
    /// the Micro QR decoder gets its yes in the search and reads the symbol after it, in the grids round its confirmed grid. With the masks the generators choose the yes does not come, and with a render that greys its edges the symbol reads before the search.
    /// </summary>
    private static (byte[] Luminance, int Width, int Height) ASymbolReadAfterTheYes()
    {
        var qr = QRCodeGenerator.Create("FQR", QREccLevel.M, new QRCodeGeneratorOptions { Version = 2, QuietZoneSize = 0, MaskPattern = 2 });
        var micro = MicroQRCodeGenerator.Create("123", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { Version = MicroQRVersion.M3, QuietZoneSize = 0, MaskPattern = 3 });
        const int Kept = 16;
        const int Gap = 2;
        const int Side = 187;
        const double PixelsPerModule = 2.5;
        var (columns, rows) = (Kept + Gap + micro.Size, qr.Size);
        var (cos, sin) = (Math.Cos(26.0 * Math.PI / 180.0), Math.Sin(26.0 * Math.PI / 180.0));

        // Each pixel takes the module under its centre, with no grey at an edge: the turned symbol's computed grid then does not read, and the grids round it do
        var luminance = new byte[Side * Side];
        for (var y = 0; y < Side; y++)
        {
            for (var x = 0; x < Side; x++)
            {
                var (dx, dy) = (x + 0.5 - Side / 2.0, y + 0.5 - Side / 2.0);
                var column = (int)Math.Floor((dx * cos + dy * sin) / PixelsPerModule + columns / 2.0);
                var row = (int)Math.Floor((dy * cos - dx * sin) / PixelsPerModule + rows / 2.0);
                var dark = row >= 0 && row < rows && column >= 0
                    && (column < Kept ? qr[row, column] : column >= Kept + Gap && column < columns && row < micro.Size && micro[row, column - Kept - Gap]);
                luminance[y * Side + x] = dark ? (byte)0 : (byte)255;
            }
        }
        return (luminance, Side, Side);
    }

    [Test]
    [Arguments(0, DecodeStatus.DestinationTooSmall)]
    [Arguments(1, DecodeStatus.DestinationTooSmall)]
    [Arguments(2, DecodeStatus.DestinationTooSmall)]
    [Arguments(3, DecodeStatus.Success)]
    [Arguments(4, DecodeStatus.Success)]
    public async Task ASymbolReadAfterTheYes_ReportsItsRead(int length, DecodeStatus expected)
    {
        var image = ASymbolReadAfterTheYes();
        var destination = new char[length];

        var read = MicroQRCodeDecoder.TryDecodeImage(image.Luminance, image.Width, image.Height, destination, out var written, out var info);

        await Assert.That(info.Status).IsEqualTo(expected);
        await Assert.That(read).IsEqualTo(expected == DecodeStatus.Success);
        await Assert.That(new string(destination, 0, written)).IsEqualTo(expected == DecodeStatus.Success ? "123" : "");
    }

    /// <summary>A symbol alone on a canvas, its finder's centre at module (<see cref="Margin"/> + 3, <see cref="Margin"/> + 3).</summary>
    private static Canvas Alone((bool[] Modules, int Columns, int Rows) symbol)
        => new Canvas(symbol.Columns + 2 * Margin, symbol.Rows + 2 * Margin).Stamp(symbol, Margin + 3, Margin + 3);

    /// <summary>An rMQR symbol drawn so that Micro QR's decode of its finder reaches its search: the modules are two or three pixels wide, and no grid computed from the finder fits them.</summary>
    private static Scene RmQRWhoseFinderMicroQRSearches(string text = "FQR RMQR SYMBOL 42") => Find(Render(Alone(RmQR(text)), Draw.CrispFractional));

    [Test]
    public async Task IsSettledByAnother_WithNoTurnGiven_No()
    {
        var scene = RmQRWhoseFinderMicroQRSearches();
        var judge = new StandardFinderJudge(scene.Ranked, scene.Ranked[0], QRImageDecoder.AreSymbolFinders);

        await Assert.That(judge.IsSettledByAnother(scene.View)).IsFalse();
        await Assert.That(judge.SettledByAnother).IsFalse();
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task IsSettledByAnother_TakesTheTurnOnce_AndKeepsItsAnswer(bool settles)
    {
        var scene = RmQRWhoseFinderMicroQRSearches();
        var judge = new StandardFinderJudge(scene.Ranked, scene.Ranked[0], QRImageDecoder.AreSymbolFinders);
        var taken = 0;
        nint given = 0;
        judge.GiveTurn((in ImageView _, nint state, ref StandardFinderJudge _) => { taken++; given = state; return settles; }, 42);

        await Assert.That(judge.SettledByAnother).IsFalse().Because("a turn given is not a turn taken");
        await Assert.That(judge.IsSettledByAnother(scene.View)).IsEqualTo(settles);
        await Assert.That(judge.IsSettledByAnother(scene.View)).IsEqualTo(settles);
        await Assert.That(judge.SettledByAnother).IsEqualTo(settles);
        await Assert.That(taken).IsEqualTo(1);
        await Assert.That(given).IsEqualTo((nint)42);
    }

    [Test]
    public async Task IsSettledByAnother_AfterTheTurnIsTakenBack_No()
    {
        var scene = RmQRWhoseFinderMicroQRSearches();
        var judge = new StandardFinderJudge(scene.Ranked, scene.Ranked[0], QRImageDecoder.AreSymbolFinders);
        var taken = 0;
        judge.GiveTurn((in ImageView _, nint _, ref StandardFinderJudge _) => { taken++; return true; }, 0);
        judge.TakeTurnBack();

        await Assert.That(judge.IsSettledByAnother(scene.View)).IsFalse();
        await Assert.That(taken).IsEqualTo(0);
    }

    /// <summary>Micro QR's decode of a candidate with another decoder's turn given to its judge: the status, and the turns taken.</summary>
    private static (DecodeStatus Status, int Taken, bool Asked) DecodeMicroQRGivingATurn(Scene scene, FinderPattern candidate, bool settles)
    {
        var judge = new StandardFinderJudge(scene.Ranked, candidate, QRImageDecoder.AreSymbolFinders);
        var taken = 0;
        judge.GiveTurn((in ImageView _, nint _, ref StandardFinderJudge _) => { taken++; return settles; }, 0);
        var status = DecodeCandidate(Symbology.MicroQR, scene.View, candidate, ref judge);
        return (status, taken, judge.WasAsked);
    }

    [Test]
    [MethodDataSource(nameof(Draws))]
    public async Task MicroQRDecodeCandidate_AtASymbolThatReadsBeforeItsSearch_TakesNoTurn(Draw draw)
    {
        var scene = Find(Render(Alone(MicroQR("FQR MICRO 3")), draw));
        await Assert.That(scene.Ranked.Length).IsGreaterThanOrEqualTo(1);

        var (status, taken, _) = DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: true);

        await Assert.That(status).IsEqualTo(DecodeStatus.Success).Because($"{draw}");
        await Assert.That(taken).IsEqualTo(0).Because($"{draw}: a Micro QR symbol does not wait for another decoder's decode");
    }

    public static IEnumerable<Draw> Draws() => Enum.GetValues<Draw>();

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task MicroQRDecodeCandidate_AtAFinderItSearches_TakesTheTurnOnce(bool settles)
    {
        var scene = RmQRWhoseFinderMicroQRSearches();

        var (status, taken, asked) = DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles);

        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(asked).IsTrue().Because("the turn comes after the question");
        await Assert.That(taken).IsEqualTo(1);
    }

    [Test]
    public async Task MicroQRDecodeCandidate_AtAStandardQRSymbolsFinder_TakesNoTurn()
    {
        var scene = Find(Render(StandardQRAlone(1), Draw.Crisp));
        for (var c = 0; c < 3; c++)
        {
            var (status, taken, asked) = DecodeMicroQRGivingATurn(scene, scene.Ranked[c], settles: true);

            await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
            await Assert.That(asked).IsTrue().Because($"candidate {c}");
            await Assert.That(taken).IsEqualTo(0).Because($"candidate {c}: the answer yes ends the candidate for every decoder");
        }
    }

    public static IEnumerable<(bool RmQR, string Text, Draw Draw)> SymbolsMicroQRDecodes()
    {
        foreach (var rmqr in new[] { false, true })
        {
            foreach (var text in new[] { "12345", "FQR 1", "FQR MICRO 3" })
            {
                foreach (var draw in Enum.GetValues<Draw>())
                    yield return (rmqr, text, draw);
            }
        }
    }

    [Test]
    [MethodDataSource(nameof(SymbolsMicroQRDecodes))]
    public async Task MicroQRDecodeCandidate_ATurnThatDoesNotSettle_LeavesTheResultAsItWas(bool rmqr, string text, Draw draw)
    {
        var scene = Find(Render(Alone(rmqr ? RmQR(text) : MicroQR(text)), draw));
        for (var c = 0; c < scene.Ranked.Length; c++)
        {
            var judge = new StandardFinderJudge(scene.Ranked, scene.Ranked[c], QRImageDecoder.AreSymbolFinders);
            var alone = DecodeCandidate(Symbology.MicroQR, scene.View, scene.Ranked[c], ref judge);

            var (status, _, _) = DecodeMicroQRGivingATurn(scene, scene.Ranked[c], settles: false);

            await Assert.That(status).IsEqualTo(alone).Because($"{text}, {draw}, candidate {c}");
        }
    }

    /// <summary>
    /// A turn that settles the candidate ends Micro QR's decode there: its search, the most a candidate costs, does not run.
    /// The fastest of several calls each, since the difference is the search.
    /// </summary>
    [Test]
    [NotInParallel]
    public async Task MicroQRDecodeCandidate_ATurnThatSettles_CostsUnderHalfOfTheSearch()
    {
        var scene = RmQRWhoseFinderMicroQRSearches();
        var (settled, searched) = (long.MaxValue, long.MaxValue);
        for (var i = 0; i < 15; i++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: true);
            var between = System.Diagnostics.Stopwatch.GetTimestamp();
            DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: false);
            searched = Math.Min(searched, System.Diagnostics.Stopwatch.GetTimestamp() - between);
            settled = Math.Min(settled, between - start);
        }

        await Assert.That(settled * 2).IsLessThan(searched)
            .Because($"the fastest call: {settled * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms settled, {searched * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms searched");
    }

    /// <summary>
    /// The read of every symbology gives rMQR's decode its turn before Micro QR's search, so an rMQR symbol whose finder Micro QR would search costs less than that search alone.
    /// </summary>
    [Test]
    [NotInParallel]
    public async Task MixedRead_OfAnRmQRSymbolWhoseFinderMicroQRSearches_CostsUnderHalfOfThatSearch()
    {
        const string Text = "FQR RMQR SYMBOL 42";
        var (luminance, width, height) = Render(Alone(RmQR(Text)), Draw.CrispFractional);
        var symbols = new SymbolDecodeResult[2];

        await Assert.That(MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols)).IsEqualTo(1);
        await Assert.That(symbols[0].Symbology).IsEqualTo(Symbology.RmQR);
        await Assert.That(symbols[0].Text).IsEqualTo(Text);
        await Assert.That(MicroQRImageDecoder.DecodeSymbols(luminance, width, height).Length).IsEqualTo(0);

        var (mixed, search) = (long.MaxValue, long.MaxValue);
        for (var i = 0; i < 15; i++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols);
            var between = System.Diagnostics.Stopwatch.GetTimestamp();
            MicroQRImageDecoder.DecodeSymbols(luminance, width, height);
            search = Math.Min(search, System.Diagnostics.Stopwatch.GetTimestamp() - between);
            mixed = Math.Min(mixed, between - start);
        }

        await Assert.That(mixed * 2).IsLessThan(search)
            .Because($"the fastest call: {mixed * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms for every symbology, {search * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms for Micro QR alone");
    }

    /// <summary>
    /// A Micro QR symbol with every third module past its format information flipped, turned: its computed grid is confirmed by its format information and reads nothing, so the decode goes on to its search, and to the grids round the confirmed one after it.
    /// A turn that settles the candidate ends both, where the grids round the confirmed one alone cost a quarter of the whole.
    /// </summary>
    [Test]
    [NotInParallel]
    public async Task MicroQRDecodeCandidate_ATurnThatSettles_AtAConfirmedGrid_CostsUnderATenthOfTheSearches()
    {
        var micro = MicroQR("12345");
        var n = 0;
        var damaged = Modules(micro.Columns, micro.Rows, (r, c) => micro.Modules[r * micro.Columns + c] ^ (r >= 9 && c >= 1 && n++ % 3 == 0));
        var scene = Find(Render(Alone(damaged), Draw.Turned));
        await Assert.That(scene.Ranked.Length).IsEqualTo(1);
        var (status, taken, _) = DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: true);
        await Assert.That(status).IsEqualTo(DecodeStatus.DataUncorrectable);
        await Assert.That(taken).IsEqualTo(1);

        var (settled, searched) = (long.MaxValue, long.MaxValue);
        for (var i = 0; i < 9; i++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: true);
            var between = System.Diagnostics.Stopwatch.GetTimestamp();
            DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: false);
            searched = Math.Min(searched, System.Diagnostics.Stopwatch.GetTimestamp() - between);
            settled = Math.Min(settled, between - start);
        }

        await Assert.That(settled * 10).IsLessThan(searched)
            .Because($"the fastest call: {settled * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms settled, {searched * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms searched");
    }

    /// <summary>An rMQR symbol with every second module of its data inverted, turned: no grid reads it, and at the fast effort rMQR's decode ends its search at the grid that is the symbol's.</summary>
    private static (byte[] Luminance, int Width, int Height) RmQRDamagedPastReading()
    {
        var rmqr = RmQR("FQR");
        var n = 0;
        var damaged = Modules(rmqr.Columns, rmqr.Rows, (r, c) => rmqr.Modules[r * rmqr.Columns + c] ^ (r >= 2 && r < rmqr.Rows - 2 && c >= 12 && c < rmqr.Columns - 8 && n++ % 2 == 0));
        return Render(Alone(damaged), Draw.Turned);
    }

    /// <summary>
    /// The read of every symbology gives the fast effort to Micro QR's and rMQR's decodes, and a candidate rMQR's decode ends at its own symbol's grid ends for Micro QR too.
    /// Micro QR's search of that finder is most of the time of the image, so without either the fast read costs nearly what the standard one does.
    /// </summary>
    [Test]
    [NotInParallel]
    public async Task MixedRead_OfAnRmQRSymbolDamagedPastReading_AtTheFastEffort_CostsUnderAQuarterOfTheStandardEffort()
    {
        var (luminance, width, height) = RmQRDamagedPastReading();
        var symbols = new SymbolDecodeResult[2];
        await Assert.That(MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols)).IsEqualTo(0);
        await Assert.That(MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols, fast: true)).IsEqualTo(0);

        var (fast, standard) = (long.MaxValue, long.MaxValue);
        for (var i = 0; i < 7; i++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols, fast: true);
            var between = System.Diagnostics.Stopwatch.GetTimestamp();
            MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols);
            standard = Math.Min(standard, System.Diagnostics.Stopwatch.GetTimestamp() - between);
            fast = Math.Min(fast, between - start);
        }

        await Assert.That(fast * 4).IsLessThan(standard)
            .Because($"the fastest call: {fast * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms fast, {standard * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms standard");
    }

    /// <summary>
    /// At the standard effort rMQR's decode says nothing of whose grid it met, so its turn does not settle the candidate and Micro QR's search of the finder runs:
    /// the read of every symbology costs at least what Micro QR's own read of the image does, which is that search.
    /// </summary>
    [Test]
    [NotInParallel]
    public async Task MixedRead_OfAnRmQRSymbolDamagedPastReading_AtTheStandardEffort_StillPaysMicroQRsSearch()
    {
        var (luminance, width, height) = RmQRDamagedPastReading();
        var symbols = new SymbolDecodeResult[2];
        await Assert.That(MicroQRImageDecoder.DecodeSymbols(luminance, width, height).Length).IsEqualTo(0);

        var (mixed, micro, mixedFast) = (long.MaxValue, long.MaxValue, long.MaxValue);
        for (var i = 0; i < 7; i++)
        {
            var start = System.Diagnostics.Stopwatch.GetTimestamp();
            MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols);
            var afterMixed = System.Diagnostics.Stopwatch.GetTimestamp();
            MicroQRImageDecoder.DecodeSymbols(luminance, width, height);
            var afterMicro = System.Diagnostics.Stopwatch.GetTimestamp();
            MixedImageDecoder.DecodeSymbols(luminance, width, height, symbols, fast: true);
            mixedFast = Math.Min(mixedFast, System.Diagnostics.Stopwatch.GetTimestamp() - afterMicro);
            micro = Math.Min(micro, afterMicro - afterMixed);
            mixed = Math.Min(mixed, afterMixed - start);
        }

        string Ms(long ticks) => $"{ticks * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F3} ms";
        await Assert.That(mixed * 2).IsGreaterThan(micro).Because($"the fastest call: {Ms(mixed)} for every symbology, {Ms(micro)} for Micro QR alone");
        await Assert.That(mixedFast * 2).IsLessThan(micro).Because($"a premise, that the search is what the fast effort leaves out: {Ms(mixedFast)} at the fast effort, {Ms(micro)} for Micro QR alone");
    }

    /// <summary>A premise of the two tests above: Micro QR's decode of that symbol's finder reaches its search, where it gives the turn.</summary>
    [Test]
    public async Task MicroQRDecodeCandidate_AtAnRmQRSymbolDamagedPastReading_ReachesItsSearch()
    {
        var (luminance, width, height) = RmQRDamagedPastReading();
        var scene = Find((luminance, width, height));
        await Assert.That(scene.Ranked.Length).IsGreaterThanOrEqualTo(1);

        var (status, taken, asked) = DecodeMicroQRGivingATurn(scene, scene.Ranked[0], settles: false);

        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(asked).IsTrue();
        await Assert.That(taken).IsEqualTo(1);
    }
}
