using System.Globalization;
using FeatherQR.Internals.ImageDecoders;
using TUnit.Assertions.Enums;

namespace FeatherQR.Tests;

/// <summary>
/// The rows a finder candidate needs before it is decoded (<see cref="FinderPatternFinder.IsConfirmed"/>), the count the strided scan's candidates get from the rows around their centres (<see cref="FinderPatternFinder.CountConfirmingRows"/>), held to a full sweep's, and the scans that decode no candidate the full sweep leaves unconfirmed unless it is the only unconfirmed one of a sweep, the only one of a strided scan, or a symbol of the image has read.
/// </summary>
public class FinderConfirmationTest
{
    /// <summary>Two rows at least, and no fewer than the module is tall, its size as a row measures it over √2: 2.83 px on two rows, 4.24 px on three, 8.49 px on six.</summary>
    [Test]
    [Arguments(1, 0.9f, false)]
    [Arguments(2, 0.9f, true)]
    [Arguments(2, 2.8f, true)]
    [Arguments(2, 2.9f, false)]
    [Arguments(3, 4.2f, true)]
    [Arguments(3, 4.3f, false)]
    [Arguments(6, 8.4f, true)]
    [Arguments(5, 8.4f, false)]
    public async Task IsConfirmed_TakesTwoRows_AndAsManyAsTheModuleIsTall(int rows, float moduleSize, bool confirmed)
        => await Assert.That(FinderPatternFinder.IsConfirmed(rows, moduleSize)).IsEqualTo(confirmed);

    /// <summary>
    /// The rows the band rescan stops at are the fewest the rule takes, at every module size, its boundaries included.
    /// The named sizes have a quotient by the widening that rounds down to a whole number of rows whose product with the widening falls short of the size.
    /// </summary>
    [Test]
    public async Task ConfirmingRowsNeeded_IsTheFewestTheRuleTakes()
    {
        for (var tenths = 5; tenths <= 400; tenths++)
        {
            foreach (var moduleSize in new[] { tenths / 10f, BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(tenths / 10f) + 1), (tenths / 10f) * FinderPatternFinder.TurnedRowWidening / FinderPatternFinder.TurnedRowWidening, (tenths / 10) * FinderPatternFinder.TurnedRowWidening })
                await AssertFewest(moduleSize);
        }
        foreach (var moduleSize in new[] { 12.727922f, 25.455845f, 50.91169f, 57.982758f })
            await AssertFewest(moduleSize);

        static async Task AssertFewest(float moduleSize)
        {
            var needed = FinderPatternFinder.ConfirmingRowsNeeded(moduleSize);
            await Assert.That(FinderPatternFinder.IsConfirmed(needed, moduleSize)).IsTrue().Because($"{moduleSize} on {needed} rows");
            await Assert.That(FinderPatternFinder.IsConfirmed(needed - 1, moduleSize)).IsFalse().Because($"{moduleSize} on {needed - 1} rows");
        }
    }

    /// <summary>Symbols of each kind at module sizes from 2 to 8 px, turned up to 45°, and noise in grains of 1 to 3 px with a seed, over the whole image or dim beside a lit region, read as the regional pass reads it.</summary>
    public static IEnumerable<string> Scenes()
    {
        foreach (var symbology in new[] { "qr", "micro", "rmqr" })
        {
            foreach (var pixelsPerModule in new[] { 2f, 3f, 4.5f, 8f })
            {
                foreach (var degrees in new[] { 0f, 22.5f, 45f })
                    yield return string.Create(CultureInfo.InvariantCulture, $"{symbology} {pixelsPerModule} {degrees}");
            }
        }
        // Each grain's seed gives the strided scan candidates, some of them confirmed
        foreach (var (grain, seed) in new[] { (1, 5), (2, 6), (3, 12) })
            yield return $"noise {grain} {seed}";
        foreach (var (grain, seed) in new[] { (1, 5), (2, 6), (3, 2) })
            yield return $"dim {grain} {seed}";
    }

    /// <summary>
    /// Each strided candidate counts the rows around its centre that a full sweep merges into the candidate it found there: the gate asks of the strided scan what it asks of the sweep.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Scenes))]
    public async Task CountConfirmingRows_IsTheFullSweepsCount(string name)
    {
        var scene = Render(name);
        var swept = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var sweptCount = FinderPatternFinder.FindCandidatesFullSweep(scene.Luminance, scene.Width, scene.Height, scene.Threshold, swept, scene.Grey);
        var strided = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var stridedCount = FinderPatternFinder.FindCandidates(scene.Luminance, scene.Width, scene.Height, scene.Threshold, strided, scene.Grey);
        await Assert.That(stridedCount).IsGreaterThan(0).Because("the scene has candidates to count");

        foreach (var candidate in strided.AsSpan(0, stridedCount).ToArray())
        {
            var match = SweptMatch(swept.AsSpan(0, sweptCount), candidate);
            await Assert.That(match).IsNotNull().Because($"{candidate.X},{candidate.Y} is in the sweep");
            await Assert.That(FullCount(scene, candidate)).IsEqualTo(match!.Value.Count).Because($"rows of {candidate.X},{candidate.Y}");
            var confirmed = FinderPatternFinder.IsConfirmedByRows(scene.Luminance, scene.Width, scene.Height, scene.Threshold, scene.Grey, candidate);
            await Assert.That(confirmed).IsEqualTo(FinderPatternFinder.IsConfirmed(match.Value.Count, match.Value.ModuleSize));
            // The swept list stands in for the rescan, so it must give the rescan's verdict
            var bySweep = FinderPatternFinder.IsConfirmedByRows(scene.Luminance, scene.Width, scene.Height, scene.Threshold, scene.Grey, candidate, swept.AsSpan(0, sweptCount));
            await Assert.That(bySweep).IsEqualTo(confirmed).Because($"swept list at {candidate.X},{candidate.Y}");
        }
    }

    /// <summary>
    /// A row counts for a candidate on the sweep's own merge rule: its hit's module size lies within half the candidate's.
    /// A finder of 8 px gives all its rows to a candidate of 6 or 14 px at its centre, and none to one of 4.8 or 18 px.
    /// </summary>
    [Test]
    [Arguments(6f, true)]
    [Arguments(14f, true)]
    [Arguments(4.8f, false)]
    [Arguments(18f, false)]
    public async Task CountConfirmingRows_CountsHitsWithinHalfTheCandidatesModule(float moduleSize, bool counted)
    {
        var scene = Render("micro 8 0");
        var swept = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var sweptCount = FinderPatternFinder.FindCandidatesFullSweep(scene.Luminance, scene.Width, scene.Height, scene.Threshold, swept, scene.Grey);
        var finder = swept.AsSpan(0, sweptCount).ToArray().MaxBy(static c => c.Count);
        await Assert.That(finder.ModuleSize).IsBetween(7.75f, 8.25f);
        await Assert.That(FullCount(scene, finder)).IsEqualTo(finder.Count).Because("the finder's own rows");

        var probe = finder;
        probe.ModuleSize = moduleSize;
        await Assert.That(FullCount(scene, probe)).IsEqualTo(counted ? finder.Count : 0);
    }

    /// <summary>Noise confirms most of its candidates on fewer rows than a finder: so the gate has noise to refuse, and refuses it.</summary>
    [Test]
    [Arguments("noise 1 5")]
    [Arguments("dim 1 5")]
    public async Task OneGrainNoise_LeavesMostCandidatesUnconfirmed(string name)
    {
        var scene = Render(name);
        var swept = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var sweptCount = FinderPatternFinder.FindCandidatesFullSweep(scene.Luminance, scene.Width, scene.Height, scene.Threshold, swept, scene.Grey);
        var confirmed = swept.AsSpan(0, sweptCount).ToArray().Count(static c => FinderPatternFinder.IsConfirmed(c.Count, c.ModuleSize));
        await Assert.That(sweptCount).IsGreaterThan(2);
        await Assert.That(confirmed).IsLessThanOrEqualTo(sweptCount / 4);
    }

    /// <summary>The single-symbol scan decodes, of each list, only candidates the full sweep of their image confirms or that the rule for a lone finder lets through, and still decodes the symbol's finders. Its strided scan decodes the first eight the sweep confirms, in rank.</summary>
    [Test]
    [MethodDataSource(nameof(Scenes))]
    public async Task Scan_DecodesOnlyConfirmedCandidates(string name)
    {
        var scene = Render(name);
        var decoder = new RecordingDecoder(new List<Decoded>(), FinderPatternFinder.MaxFinderCandidates);
        var destination = new char[64];
        var image = new ImageView(scene.Luminance, scene.Width, scene.Height, scene.Threshold, scene.Grey);
        Span<FinderPattern> tried = stackalloc FinderPattern[CandidateScan.MaxCandidatesToTry];
        var standard = new StandardFinders();
        CandidateScan.Scan<RecordingDecoder, RecordedInfo>(ref decoder, image, destination, out _, out _, fullSweep: false, skip: default, tried, out var triedCount, out _, ref standard);
        var stridedCalls = decoder.Calls.Select(static c => c.Candidate).ToArray();
        CandidateScan.Scan<RecordingDecoder, RecordedInfo>(ref decoder, image, destination, out _, out _, fullSweep: true, tried.Slice(0, triedCount), tried: default, out _, out _, ref standard);

        await AssertConfirmed(decoder.Calls);
        await Assert.That(stridedCalls).IsEquivalentTo(StridedDecoded(scene, FinderPatternFinder.MaxFinderCandidates).Take(CandidateScan.MaxCandidatesToTry), CollectionOrdering.Matching);
        if (IsSymbol(name))
            await Assert.That(decoder.Calls.Count).IsGreaterThan(0).Because("a symbol's finders are confirmed");
    }

    /// <summary>
    /// The scan that returns every symbol decodes, in every pass, only candidates the full sweep of that pass's image confirms or that the rule for a lone finder lets through, since nothing reads.
    /// Its first pass, over the image as it is, decodes every strided candidate the sweep confirms.
    /// A caller's room is filled from the strided candidates before the sweep runs, and a room that grows takes both lists from one pass, so each is read.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Scenes))]
    public async Task DecodeSymbols_DecodesOnlyConfirmedCandidates(string name)
    {
        var scene = Render(name);
        var source = scene.Source ?? scene.Luminance;
        var intoRoom = new RecordingDecoder(new List<Decoded>(), CandidateScan.MaxSymbolCandidates);
        CandidateScan.DecodeSymbols<RecordingDecoder, RecordedInfo, RecordedInfo>(ref intoRoom, source, scene.Width, scene.Height, new RecordedInfo[4]);
        var intoArray = new RecordingDecoder(new List<Decoded>(), CandidateScan.MaxSymbolCandidates);
        CandidateScan.DecodeSymbols<RecordingDecoder, RecordedInfo, RecordedInfo>(ref intoArray, source, scene.Width, scene.Height);

        await AssertConfirmed(intoRoom.Calls);
        await AssertConfirmed(intoArray.Calls);
        if (scene.Source is null)
        {
            // The array form counts its strided candidates by the sweep of the same pass, the room form on their rows
            foreach (var calls in new[] { intoRoom.Calls, intoArray.Calls })
            {
                var candidates = calls.Select(static c => c.Candidate).ToHashSet();
                await Assert.That(StridedDecoded(scene, CandidateScan.MaxSymbolCandidates).Where(c => !candidates.Contains(c))).IsEmpty();
            }
        }
        if (IsSymbol(name))
        {
            await Assert.That(intoRoom.Calls.Count).IsGreaterThan(0).Because("a symbol's finders are confirmed");
            await Assert.That(intoArray.Calls.Count).IsGreaterThan(0).Because("a symbol's finders are confirmed");
        }
    }

    /// <summary>
    /// A symbol whose finder reads 1:1:3:1:1 on one row only, a pixel of its left light ring dark on every other row of its centre square, and that is its scan's only candidate, is still decoded and read.
    /// </summary>
    [Test]
    [Arguments("micro")]
    [Arguments("rmqr")]
    public async Task LoneFinder_ConfirmedOnOneRow_IsRead(string symbology)
    {
        const int PixelsPerModule = 4;
        const string Expected = "ROWS 42";
        var (luminance, width, height) = Symbol(symbology, Expected, PixelsPerModule, oneRow: true);
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var swept = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var sweptCount = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, swept, grey);
        await Assert.That((sweptCount, swept[0].Count)).IsEqualTo((1, 1));
        await Assert.That(FinderPatternFinder.IsConfirmed(swept[0].Count, swept[0].ModuleSize)).IsFalse();

        string? text;
        var read = symbology == "micro"
            ? MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out text, out _)
            : RmQRCodeDecoder.TryDecodeImage(luminance, width, height, out text, out _);

        await Assert.That(read).IsTrue();
        await Assert.That(text).IsEqualTo(Expected);
    }

    /// <summary>
    /// A symbol whose finder reads 1:1:3:1:1 on one row only is read beside three of another symbology whose finders their rows confirm, none of which reads first: it is the only unconfirmed candidate of the sweep.
    /// </summary>
    [Test]
    [Arguments("micro", "rmqr")]
    [Arguments("rmqr", "micro")]
    public async Task OneRowFinder_TheOnlyUnconfirmedCandidate_IsRead(string symbology, string other)
    {
        const int PixelsPerModule = 4;
        const string Expected = "ROWS 42";
        var (luminance, width, height) = Sheet([
            Symbol(other, "ROWS 41", PixelsPerModule, oneRow: false),
            Symbol(other, "ROWS 43", PixelsPerModule, oneRow: false),
            Symbol(other, "ROWS 44", PixelsPerModule, oneRow: false),
            Symbol(symbology, Expected, PixelsPerModule, oneRow: true)]);
        await Assert.That(Unconfirmed(luminance, width, height)).IsEqualTo(1);

        string? text;
        var read = symbology == "micro"
            ? MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, out text, out _)
            : RmQRCodeDecoder.TryDecodeImage(luminance, width, height, out text, out _);

        await Assert.That((read, text)).IsEqualTo((true, Expected));
        await Assert.That(ReadSymbols(symbology, luminance, width, height)).IsEquivalentTo(new[] { Expected }, CollectionOrdering.Matching);
    }

    /// <summary>
    /// Two symbols whose finders read 1:1:3:1:1 on one row only are read on a sheet once the two beside them, whose finders their rows confirm, have read: texture reads nothing.
    /// </summary>
    [Test]
    [Arguments("micro")]
    [Arguments("rmqr")]
    public async Task OneRowFinders_AfterARead_AreRead(string symbology)
    {
        const int PixelsPerModule = 4;
        string[] texts = ["ROWS 41", "ROWS 42", "ROWS 43", "ROWS 44"];
        var (luminance, width, height) = Sheet(texts.Select((text, i) => Symbol(symbology, text, PixelsPerModule, oneRow: i >= 2)).ToArray());
        await Assert.That(Unconfirmed(luminance, width, height)).IsGreaterThanOrEqualTo(2);

        await Assert.That(ReadSymbols(symbology, luminance, width, height)).IsEquivalentTo(texts, CollectionOrdering.Matching);
    }

    /// <summary>The tiles two by two on white, each at the top left of a cell as large as the largest tile.</summary>
    private static (byte[] Luminance, int Width, int Height) Sheet((byte[] Luminance, int Width, int Height)[] tiles)
    {
        var (cellWidth, cellHeight) = (tiles.Max(static t => t.Width), tiles.Max(static t => t.Height));
        var (width, height) = (cellWidth * 2, cellHeight * ((tiles.Length + 1) / 2));
        var luminance = Enumerable.Repeat((byte)255, width * height).ToArray();
        for (var i = 0; i < tiles.Length; i++)
        {
            for (var y = 0; y < tiles[i].Height; y++)
                tiles[i].Luminance.AsSpan(y * tiles[i].Width, tiles[i].Width).CopyTo(luminance.AsSpan(((i / 2 * cellHeight) + y) * width + (i % 2 * cellWidth)));
        }
        return (luminance, width, height);
    }

    /// <summary>The candidates a full sweep of the image finds on fewer rows than a finder.</summary>
    private static int Unconfirmed(byte[] luminance, int width, int height)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var swept = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, swept, grey);
        return swept.AsSpan(0, count).ToArray().Count(static c => !FinderPatternFinder.IsConfirmed(c.Count, c.ModuleSize));
    }

    private static string[] ReadSymbols(string symbology, byte[] luminance, int width, int height)
        => (symbology == "micro"
            ? MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Select(static r => r.Text)
            : RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height).Select(static r => r.Text)).Order(StringComparer.Ordinal).ToArray();

    /// <summary>The symbol of <paramref name="text"/> drawn crisp, and where <paramref name="oneRow"/>, its finder's left light ring holding a dark pixel on every row of the centre square but the middle one.</summary>
    private static (byte[] Luminance, int Width, int Height) Symbol(string symbology, string text, int pixelsPerModule, bool oneRow)
    {
        Func<int, int, bool> isDark;
        int columns, rows;
        if (symbology == "micro")
        {
            var micro = MicroQRCodeGenerator.Create(text, MicroQREccLevel.M);
            (isDark, columns, rows) = ((row, column) => micro[row, column], micro.Size, micro.Size);
        }
        else
        {
            var rmqr = RmQRCodeGenerator.Create(text, RmQREccLevel.M);
            (isDark, columns, rows) = ((row, column) => rmqr[row, column], rmqr.Width, rmqr.Height);
        }
        var quiet = 0;
        while (!isDark(quiet, quiet))
            quiet++;
        var (luminance, width, height) = NearestNeighbourRenderer.Render(isDark, columns, rows, pixelsPerModule, 0f, 0f);
        if (!oneRow)
            return (luminance, width, height);
        var ringPixel = (quiet + 1) * pixelsPerModule + pixelsPerModule / 2;
        var middleRow = (quiet + 3) * pixelsPerModule + pixelsPerModule / 2;
        for (var y = (quiet + 2) * pixelsPerModule; y < (quiet + 5) * pixelsPerModule; y++)
        {
            if (y != middleRow)
                luminance[y * width + ringPixel] = 0;
        }
        return (luminance, width, height);
    }

    private static bool IsSymbol(string name) => !name.StartsWith("noise", StringComparison.Ordinal) && !name.StartsWith("dim", StringComparison.Ordinal);

    private static async Task AssertConfirmed(List<Decoded> calls)
    {
        foreach (var call in calls)
            await Assert.That(call.Confirmed || call.Only).IsTrue().Because($"{call.Candidate.X},{call.Candidate.Y} m {call.Candidate.ModuleSize} on {call.Rows} rows");
    }

    /// <summary>The strided scan's candidates in rank that a full sweep of the image confirms, or its only one, its lists holding <paramref name="capacity"/>.</summary>
    private static FinderPattern[] StridedDecoded(Scene scene, int capacity)
    {
        var strided = new FinderPattern[capacity];
        var stridedCount = FinderPatternFinder.FindCandidates(scene.Luminance, scene.Width, scene.Height, scene.Threshold, strided, scene.Grey);
        FinderPatternFinder.RankByConfirmation(strided.AsSpan(0, stridedCount));
        var swept = new FinderPattern[capacity];
        var sweptCount = FinderPatternFinder.FindCandidatesFullSweep(scene.Luminance, scene.Width, scene.Height, scene.Threshold, swept, scene.Grey);
        var sweptList = swept.AsSpan(0, sweptCount).ToArray();
        var ranked = strided.AsSpan(0, stridedCount).ToArray();
        return stridedCount == 1 ? ranked : ranked.Where(c => SweptMatch(sweptList, c) is { } s && FinderPatternFinder.IsConfirmed(s.Count, s.ModuleSize)).ToArray();
    }

    /// <summary>The swept candidate a strided one's rows went into, as the sweep merges a hit: within a module of it, and of a size within half of its.</summary>
    private static FinderPattern? SweptMatch(ReadOnlySpan<FinderPattern> swept, in FinderPattern candidate)
    {
        foreach (var other in swept)
        {
            if (Math.Abs(other.X - candidate.X) <= other.ModuleSize && Math.Abs(other.Y - candidate.Y) <= other.ModuleSize && Math.Abs(other.ModuleSize - candidate.ModuleSize) <= other.ModuleSize / 2f)
                return other;
        }
        return null;
    }

    /// <summary>Every row the band holds: the most <c>k</c> for which asking for <c>k</c> rows finds <c>k</c>.</summary>
    private static int FullCount(Scene scene, in FinderPattern candidate)
    {
        var rows = 0;
        while (FinderPatternFinder.CountConfirmingRows(scene.Luminance, scene.Width, scene.Height, scene.Threshold, scene.Grey, candidate, rows + 1) >= rows + 1)
            rows++;
        return rows;
    }

    /// <summary>A candidate given to the decoder, the rows a full sweep of its image confirmed it on, whether those confirm it, and whether it is the only candidate of a strided scan of that image, or no other candidate of a sweep of it is unconfirmed.</summary>
    private sealed record Decoded(FinderPattern Candidate, int Rows, bool Confirmed, bool Only);

    private readonly record struct RecordedInfo(DecodeStatus Status);

    /// <summary>Fails every candidate, recording each with what a full sweep of the image it came from says of it, the scans' lists holding <paramref name="capacity"/> candidates.</summary>
    private readonly struct RecordingDecoder(List<Decoded> calls, int capacity) : ISymbolsDecoder<RecordedInfo, RecordedInfo>
    {
        public bool Fast => false;

        public ThreeFinderSymbolTest? StandardFinders => null;

        public List<Decoded> Calls => calls;

        public RecordedInfo NotDetected => new(DecodeStatus.NotDetected);

        public int ModuleBufferLength => 16;

        public int MaxChars => 64;

        public SymbolCorners Corners(in RecordedInfo info) => default;

        public RecordedInfo WithoutCorners(in RecordedInfo info) => info;

        public RecordedInfo Result(string text, in RecordedInfo info) => info;

        public SymbolCorners ResultCorners(in RecordedInfo result) => default;

        public void FillHistogram(ReadOnlySpan<byte> luminance, Span<int> histogram) => Binarizer.FillHistogram(luminance, histogram);

        public DecodeStatus DecodeCandidate(in ImageView image, FinderPattern candidate, Span<byte> modules, Span<char> destination, out int charsWritten, out RecordedInfo info, ref SearchResult<RecordedInfo> result, ref StandardFinderJudge standard)
        {
            var swept = new FinderPattern[capacity];
            var sweptCount = FinderPatternFinder.FindCandidatesFullSweep(image.Luminance, image.Width, image.Height, image.Threshold, swept, image.Grey);
            var sweptList = swept.AsSpan(0, sweptCount).ToArray();
            var match = SweptMatch(sweptList, candidate);
            var rows = match?.Count ?? 0;
            var strided = new FinderPattern[capacity];
            var stridedCount = FinderPatternFinder.FindCandidates(image.Luminance, image.Width, image.Height, image.Threshold, strided, image.Grey);
            var only = (stridedCount == 1 && strided[0].Equals(candidate))
                || (sweptList.Contains(candidate) && sweptList.Count(static c => !FinderPatternFinder.IsConfirmed(c.Count, c.ModuleSize)) <= 1);
            calls.Add(new Decoded(candidate, rows, match is { } m && FinderPatternFinder.IsConfirmed(m.Count, m.ModuleSize), only));
            charsWritten = 0;
            info = new RecordedInfo(DecodeStatus.FormatInformationInvalid);
            result.Other(info.Status, 0, info);
            return info.Status;
        }
    }

    /// <summary>A reading of a scene: the image the finder scans, its threshold and grey levels, and the grey image a regional reading was binarized from.</summary>
    private sealed record Scene(byte[] Luminance, int Width, int Height, byte Threshold, GreyLevels Grey, byte[]? Source);

    private static Scene Render(string name)
    {
        var parts = name.Split(' ');
        return parts[0] switch
        {
            "noise" => Global(Noise(int.Parse(parts[1], CultureInfo.InvariantCulture), int.Parse(parts[2], CultureInfo.InvariantCulture), whole: true)),
            "dim" => Regional(Noise(int.Parse(parts[1], CultureInfo.InvariantCulture), int.Parse(parts[2], CultureInfo.InvariantCulture), whole: false)),
            _ => Global(Symbol(parts[0], float.Parse(parts[1], CultureInfo.InvariantCulture), float.Parse(parts[2], CultureInfo.InvariantCulture))),
        };
    }

    private static (byte[] Luminance, int Width, int Height) Symbol(string symbology, float pixelsPerModule, float degrees)
    {
        switch (symbology)
        {
            case "qr":
                var qr = QRCodeGenerator.Create("CONFIRMED ROWS", QREccLevel.M, new QRCodeGeneratorOptions { Version = 2 });
                return SupersampledRenderer.Render((row, column) => qr[row, column], qr.Size, qr.Size, pixelsPerModule, degrees);
            case "micro":
                var micro = MicroQRCodeGenerator.Create("ROWS 42", MicroQREccLevel.M);
                return SupersampledRenderer.Render((row, column) => micro[row, column], micro.Size, micro.Size, pixelsPerModule, degrees);
            default:
                var rmqr = RmQRCodeGenerator.Create("CONFIRMED ROWS", RmQREccLevel.M);
                return SupersampledRenderer.Render((row, column) => rmqr[row, column], rmqr.Width, rmqr.Height, pixelsPerModule, degrees);
        }
    }

    /// <summary>
    /// Noise of two levels in square grains, 640 × 480: black and white over the whole image, or levels 20 and 40 over the left three quarters beside a region at 200, which the global threshold leaves flat.
    /// </summary>
    private static (byte[] Luminance, int Width, int Height) Noise(int grain, int seed, bool whole)
    {
        const int Width = 640, Height = 480;
        var random = new Random(seed);
        var grains = new bool[Width * Height];
        for (var i = 0; i < grains.Length; i++)
            grains[i] = random.Next(2) == 0;
        var luminance = new byte[Width * Height];
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var dark = grains[y / grain * grain * Width + x / grain * grain];
                luminance[y * Width + x] = whole ? (dark ? (byte)0 : (byte)255) : x >= 480 ? (byte)200 : dark ? (byte)20 : (byte)40;
            }
        }
        return (luminance, Width, Height);
    }

    private static Scene Global((byte[] Luminance, int Width, int Height) image)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(image.Luminance, out var grey);
        return new Scene(image.Luminance, image.Width, image.Height, threshold, grey, null);
    }

    /// <summary>The positive regional binarization, as the regional pass reads it.</summary>
    private static Scene Regional((byte[] Luminance, int Width, int Height) image)
    {
        var binarized = new byte[image.Luminance.Length];
        var global = Binarizer.ComputeOtsuThreshold(image.Luminance, out _);
        if (!LocalBinarizer.TryBinarize(image.Luminance, image.Width, image.Height, negative: false, global, binarized, new int[LocalBinarizer.ScratchLength(image.Width, image.Height)], out var darkCount))
            throw new InvalidOperationException("the noise binarizes");
        var histogram = new int[Binarizer.HistogramBins];
        histogram[LocalBinarizer.Dark] = darkCount;
        histogram[LocalBinarizer.Light] = binarized.Length - darkCount;
        var threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out var grey);
        return new Scene(binarized, image.Width, image.Height, threshold, grey, image.Luminance);
    }
}
