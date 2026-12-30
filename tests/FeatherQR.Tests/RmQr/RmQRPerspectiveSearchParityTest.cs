using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.RmQR;
using TUnit.Assertions.Enums;

namespace FeatherQR.Tests;

/// <summary>
/// The perspective search's two cheap gates against the search written grid by grid: the same grids pass, bit for bit, on every tier, and a search that is a repeat of a failed one is not made again.
/// </summary>
/// <remarks>
/// The reference is the search's loop as it was before the grids of a shear step were screened together, transcribed, with the copy read in full instead of up to its second wrong bit.
/// A grid that passes on one side only would be decoded or skipped where the other did not, so the read of a damaged symbol could change.
/// </remarks>
public class RmQRPerspectiveSearchParityTest
{
    private const float FinderCenter = 3.5f;

    private static readonly RmQRVersion[] Versions = Enum.GetValues<RmQRVersion>();

    private static readonly float[] XStrengths =
    [
        0f, -0.01f, 0.01f, -0.02f, 0.02f, -0.03f, 0.03f, -0.04f, 0.04f, -0.05f, 0.05f, -0.06f, 0.06f,
        -0.07f, 0.07f, -0.08f, 0.08f, -0.09f, 0.09f, -0.10f, 0.10f, -0.11f, 0.11f, -0.12f, 0.12f,
    ];

    private static readonly float[] YStrengths = [0f, -0.02f, 0.02f, -0.04f, 0.04f, -0.06f, 0.06f, -0.08f, 0.08f, -0.10f, 0.10f, -0.12f, 0.12f];

    /// <summary>Tiers: 0 scalar, 128 and 256 the vector ones.</summary>
    [Test]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Screen_PassesTheGridsTheLoopPassed(int bits)
    {
        if (!IsAccelerated(bits))
        {
            Skip.Test($"Vector{bits} not accelerated on this machine");
            return;
        }

        var random = new Random(11);
        var passed = 0;
        var mismatches = 0;
        var first = "";
        for (var i = 0; i < Versions.Length * Scene.Kinds; i++)
        {
            var scene = Scene.Build(random, Versions[i % Versions.Length], i / Versions.Length % Scene.Kinds);
            foreach (var shear in new[] { 0, random.Next(1, 21), -random.Next(1, 21) })
            {
                var got = Screen(bits, scene, shear);
                for (var grid = 0; grid < XStrengths.Length * YStrengths.Length; grid++)
                {
                    var want = TryReference(scene, shear, grid, out var transform)
                        && IsWithinABit(scene, transform);
                    var kept = (got[grid >> 6] >> (grid & 63) & 1) != 0;
                    passed += want ? 1 : 0;
                    if (kept != want && mismatches++ == 0)
                        first = $"case {i} ({scene.Kind}, {scene.Version}), shear {shear}, grid {grid}: passed {kept}, by the loop {want}";
                }
                // The bits past the last grid stand for none, and the kernels leave them clear
                if (got[got.Length - 1] >> (XStrengths.Length * YStrengths.Length & 63) != 0 && mismatches++ == 0)
                    first = $"case {i}, shear {shear}: a bit past the last grid";
            }
        }

        await Assert.That(mismatches).IsEqualTo(0).Because(first);
        // Grids have to pass, or only refusals were compared
        await Assert.That(passed).IsGreaterThan(2000);
    }

    /// <summary>The transform a passing grid is sampled through is the loop's, to the bit.</summary>
    [Test]
    public async Task Transform_IsTheLoops()
    {
        var random = new Random(12);
        var compared = 0;
        var first = "";
        var storage = new float[RmQRImageDecoder.PerspectiveSearch.StorageLength];
        for (var i = 0; i < Versions.Length * Scene.Kinds; i++)
        {
            var scene = Scene.Build(random, Versions[i % Versions.Length], i / Versions.Length % Scene.Kinds);
            var shear = random.Next(-20, 21);
            var different = FirstDifferentTransform(scene, shear, storage, ref compared);
            if (different >= 0 && first.Length == 0)
                first = $"case {i} ({scene.Kind}), shear {shear}, grid {different}";
        }
        await Assert.That(first).IsEqualTo("");
        await Assert.That(compared).IsGreaterThan(10_000);
    }

    /// <summary>
    /// The edge timing rows against every sample counted: grids on the symbol, a fraction of a module off and several modules off, so that both answers and counts at the bound occur.
    /// </summary>
    [Test]
    [Arguments(0)]
    [Arguments(128)]
    public async Task TimingRows_AgreeWhereTheCountDoes(int bits)
    {
        if (!IsAccelerated(bits))
        {
            Skip.Test($"Vector{bits} not accelerated on this machine");
            return;
        }

        var random = new Random(13);
        int agreed = 0, refused = 0, atBound = 0, pastBound = 0, mismatches = 0;
        var first = "";
        for (var i = 0; i < 6000; i++)
        {
            var version = Versions[i % Versions.Length];
            var width = RmQRConstants.GetWidth(version);
            var height = RmQRConstants.GetHeight(version);
            // The two rows alone, each module flipped at a rate about the bound's, one pixel a module on some and more on others
            var rate = random.NextDouble() * 0.25;
            var ppm = random.Next(1, 4);
            var luminance = new byte[(width + 4) * ppm * (height + 4) * ppm];
            Array.Fill(luminance, (byte)200);
            var stride = (width + 4) * ppm;
            for (var side = 0; side < 2; side++)
            {
                for (var column = 0; column < width; column++)
                {
                    var dark = (column & 1) == 0 ^ random.NextDouble() < rate;
                    for (var y = 0; y < ppm; y++)
                    {
                        for (var x = 0; x < ppm; x++)
                            luminance[((side == 0 ? 2 : height + 1) * ppm + y) * stride + (column + 2) * ppm + x] = dark ? (byte)20 : (byte)200;
                    }
                }
            }
            var off = i % 3 == 0 ? (float)(random.NextDouble() - 0.5) * 2f : 0f;
            var lean = i / Versions.Length % 4 == 0 ? (float)(random.NextDouble() - 0.5) * 0.002f : 0f;
            var transform = PerspectiveTransform.FromLocalFrame(0f, 0f, (2f + off) * ppm, 2f * ppm, ppm, 0f, 0f, ppm, lean, 0f);

            var mismatching = CountTiming(luminance, stride, luminance.Length / stride, 128, transform, version, out var samples);
            var want = mismatching * 8 <= samples;
            var got = TimingAgrees(bits, luminance, stride, luminance.Length / stride, 128, transform, version);
            if (want)
                agreed++;
            else
                refused++;
            atBound += mismatching == samples / 8 ? 1 : 0;
            pastBound += mismatching == samples / 8 + 1 ? 1 : 0;
            if (got != want && mismatches++ == 0)
                first = $"case {i} ({version}): {mismatching} of {samples} mismatch, agreed {got}";
        }

        await Assert.That(mismatches).IsEqualTo(0).Because(first);
        await Assert.That(agreed).IsGreaterThan(1000);
        await Assert.That(refused).IsGreaterThan(1000);
        await Assert.That(atBound).IsGreaterThan(100);
        await Assert.That(pastBound).IsGreaterThan(100);
    }

    /// <summary>A frame that is no number, or so large that its points are none, reads inside the image and passes what the loop passed.</summary>
    [Test]
    [Arguments(0)]
    [Arguments(128)]
    [Arguments(256)]
    public async Task Screen_OfFramesWithNoNumbers_IsTheLoops(int bits)
    {
        if (!IsAccelerated(bits))
        {
            Skip.Test($"Vector{bits} not accelerated on this machine");
            return;
        }

        var random = new Random(14);
        var scene = Scene.Build(random, RmQRVersion.R11x59, 0);
        var dark = new byte[scene.Luminance.Length];
        foreach (var value in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity, 0f, 1e30f, 1e-30f })
        {
            for (var field = 0; field < 6; field++)
            {
                var broken = (scene with { Luminance = dark }).With(field, value);
                var got = Screen(bits, broken, 3);
                var want = new ulong[got.Length];
                for (var grid = 0; grid < XStrengths.Length * YStrengths.Length; grid++)
                {
                    if (TryReference(broken, 3, grid, out var transform) && IsWithinABit(broken, transform))
                        want[grid >> 6] |= 1UL << (grid & 63);
                }
                await Assert.That(got.AsSpan().SequenceEqual(want)).IsTrue().Because($"field {field} = {value}");
            }
        }
    }

    /// <summary>
    /// A point with one coordinate that is no number reads light, whatever the pixel the clamp takes it to.
    /// The image is stripes that give every point of the grid its bit by the other coordinate alone, so reading that pixel instead passes the grid.
    /// </summary>
    [Test]
    [Arguments(0, true)]
    [Arguments(0, false)]
    [Arguments(128, true)]
    [Arguments(128, false)]
    [Arguments(256, true)]
    [Arguments(256, false)]
    public async Task Screen_OfPointsHalfNoNumber_ReadsThemLight(int bits, bool upright)
    {
        if (!IsAccelerated(bits))
        {
            Skip.Test($"Vector{bits} not accelerated on this machine");
            return;
        }

        const int Side = 800;
        const float Module = 10f;
        const RmQRVersion Version = RmQRVersion.R11x59;
        // Turned so that no two of the copy's modules share a stripe
        var angle = (upright ? 20f : 110f) * MathF.PI / 180f;
        float uX = Module * MathF.Cos(angle), uY = Module * MathF.Sin(angle);
        float dX = RmQRConstants.GetWidth(Version) - 2.5f - FinderCenter, dY = RmQRConstants.GetHeight(Version) - 2.5f - FinderCenter;
        var scene = new Scene("stripes", new byte[Side * Side], Side, Side, Version, upright ? 150f : 500f, 60f, uX, uY, -uY, uX, dX * uX - dY * uY, dX * uY + dY * uX);
        await Assert.That(TryReference(scene, 0, 0, out var transform)).IsTrue();

        void Paint(int stripe, byte value)
        {
            for (var i = 0; i < Side; i++)
                scene.Luminance[upright ? i * Side + stripe : stripe * Side + i] = value;
        }

        Array.Fill(scene.Luminance, (byte)255);
        var word = RmQRConstants.GetFormatBits(Version, RmQREccLevel.M, subFinderSide: true);
        for (var stripe = 0; stripe < Side; stripe++)
        {
            Paint(stripe, 0);
            var read = RmQRImageDecoder.ReadFormatCopy(scene.Luminance, Side, Side, 128, transform, subFinderSide: true, RmQRConstants.GetWidth(Version), RmQRConstants.GetHeight(Version));
            if ((read & ~word) != 0)
                Paint(stripe, 255);
        }
        await Assert.That((Screen(bits, scene, 0)[0] & 1) != 0).IsTrue().Because("the premise: the stripes read as the version's word");

        var broken = upright ? scene with { Y = float.NaN } : scene with { X = float.NaN };
        await Assert.That(Screen(bits, broken, 0).All(static passing => passing == 0)).IsTrue();
    }

    /// <summary>The same of the edge timing rows: stripes that alternate as the pattern does, along the coordinate that is a number.</summary>
    [Test]
    [Arguments(0, true)]
    [Arguments(0, false)]
    [Arguments(128, true)]
    [Arguments(128, false)]
    public async Task TimingRows_OfPointsHalfNoNumber_ReadThemLight(int bits, bool upright)
    {
        if (!IsAccelerated(bits))
        {
            Skip.Test($"Vector{bits} not accelerated on this machine");
            return;
        }

        const int Module = 4;
        const RmQRVersion Version = RmQRVersion.R11x59;
        var side = RmQRConstants.GetWidth(Version) * Module;
        var luminance = new byte[side * side];
        for (var i = 0; i < luminance.Length; i++)
            luminance[i] = ((upright ? i % side : i / side) / Module & 1) == 0 ? (byte)0 : (byte)255;

        PerspectiveTransform Along(float across) => upright
            ? PerspectiveTransform.FromCoefficients(Module, 0f, 0f, 0f, Module, across, 0f, 0f, 1f)
            : PerspectiveTransform.FromCoefficients(0f, Module, across, Module, 0f, 0f, 0f, 0f, 1f);

        await Assert.That(TimingAgrees(bits, luminance, side, side, 128, Along(0f), Version)).IsTrue().Because("the premise: the stripes read as the pattern");
        await Assert.That(TimingAgrees(bits, luminance, side, side, 128, Along(float.NaN), Version)).IsFalse();
    }

    /// <summary>
    /// A finder the sweep places where the strided scan did, with another module size, is a candidate of its own whose frames come out the same. The search it opens is a repeat, and the room for failed searches shows no second one.
    /// </summary>
    [Test]
    public async Task Candidate_RepeatingAFailedSearch_DoesNotSearchAgain()
    {
        var (luminance, width, height, finder) = DamagedSymbol();
        var first = SearchesOf(luminance, width, height, false, default, finder);
        await Assert.That(first.Result.Status).IsEqualTo(DecodeStatus.DataUncorrectable);
        await Assert.That(first.Kept.Length).IsGreaterThan(0).Because("the premise: the candidate opens the perspective search");

        var again = finder;
        again.ModuleSize += 0.01f;
        again.Count++;
        var alone = SearchesOf(luminance, width, height, false, default, again);
        await Assert.That(alone.Kept).IsEquivalentTo(first.Kept, CollectionOrdering.Matching).Because("the premise: the second candidate opens the same searches by itself");

        var both = SearchesOf(luminance, width, height, false, default, finder, again);
        await Assert.That(both.Kept).IsEquivalentTo(first.Kept, CollectionOrdering.Matching).Because("a search run again is kept again");
        await Assert.That(both.Result).IsEqualTo(alone.Result).Because("a candidate that skips a search reports what it would have");
    }

    /// <summary>
    /// At the fast effort the symbol's own grid leaves its candidate one decode, and the next grid of the frame takes it. No search opens then: it could decode nothing, and it would drop a search the room holds.
    /// </summary>
    [Test]
    public async Task Candidate_WithItsDecodesSpent_OpensNoSearch()
    {
        var (luminance, width, height, finder) = DamagedSymbol();
        var other = new FailedSearch(1f, 1f, 2f, 3f, 4f, 5f, 6f, 7f, 5, 200);
        var (kept, result) = SearchesOf(luminance, width, height, true, other, finder);
        await Assert.That(result.Status).IsEqualTo(DecodeStatus.DataUncorrectable);
        await Assert.That(kept).IsEquivalentTo(Enumerable.Repeat(other, FailedSearch.Kept).ToArray(), CollectionOrdering.Matching);
    }

    /// <summary>Another place, frame, version or number of decodes left is another search.</summary>
    [Test]
    public async Task FailedSearch_IsFoundByAllOfItsArguments()
    {
        const int Fields = 10;
        FailedSearch Search(int changed)
        {
            var v = new float[8];
            for (var i = 0; i < 8; i++)
                v[i] = 10f + i + (i == changed ? 1e-5f : 0f);
            return new FailedSearch(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7], changed == 8 ? 6 : 5, changed == 9 ? 199 : 200);
        }

        var room = new FailedSearch[FailedSearch.Kept];
        await Assert.That(Search(-1).IsIn(room, out _, out _)).IsFalse();
        Search(-1).KeepIn(room, 17, true);
        await Assert.That(Search(-1).IsIn(room, out var left, out var met)).IsTrue();
        await Assert.That(met).IsTrue();
        await Assert.That(left).IsEqualTo(17);
        for (var field = 0; field < Fields; field++)
            await Assert.That(Search(field).IsIn(room, out _, out _)).IsFalse().Because($"argument {field}");

        // No room, nothing kept
        await Assert.That(Search(-1).IsIn(default, out _, out _)).IsFalse();
        Search(-1).KeepIn(default, 1, false);
    }

    /// <summary>A full room drops the oldest search.</summary>
    [Test]
    public async Task FailedSearch_TheOldestIsDropped()
    {
        FailedSearch Search(int n) => new(n, 1f, 2f, 3f, 4f, 5f, 6f, 7f, 5, 200);
        var room = new FailedSearch[FailedSearch.Kept];
        for (var n = 0; n <= FailedSearch.Kept; n++)
            Search(n).KeepIn(room, n, n % 2 == 1);
        await Assert.That(Search(0).IsIn(room, out _, out _)).IsFalse();
        for (var n = 1; n <= FailedSearch.Kept; n++)
        {
            await Assert.That(Search(n).IsIn(room, out var left, out var met)).IsTrue().Because($"search {n}");
            await Assert.That(met).IsEqualTo(n % 2 == 1).Because($"search {n}");
            await Assert.That(left).IsEqualTo(n);
        }
    }

    /// <summary>
    /// At the fast effort a search can be where the symbol's own grid is first met, and the candidate ends there for a caller that tries it as another symbology too (<see cref="SearchResult{TInfo}.SymbolsGridFailed"/>).
    /// A candidate that repeats that search skips it, and says of the grid what the search it skipped said.
    /// </summary>
    [Test]
    public async Task Candidate_RepeatingAFailedSearch_SaysWhatItSaidOfTheSymbolsGrid()
    {
        var (luminance, width, height, finder) = DamagedSymbol(3.2619073f, 3.9838216f, 0.12782556f);
        var first = GridsOf(luminance, width, height, finder);
        await Assert.That(first.Kept).IsGreaterThan(0).Because("the premise: the candidate opens the perspective search");
        await Assert.That(first.Said.Last()).IsTrue().Because("the premise: the symbol's own grid is met");
        await Assert.That(GridsOf(luminance, width, height, finder, searches: false).Said.Last()).IsTrue().Because("the same with no room for failed searches");

        var again = finder;
        again.ModuleSize += 0.0000002f;
        again.Count++;
        var alone = GridsOf(luminance, width, height, again);
        await Assert.That(alone.Said.Last()).IsTrue().Because("the premise: the second candidate meets the grid by itself");

        var both = GridsOf(luminance, width, height, finder, again);
        await Assert.That(both.Kept).IsEqualTo(first.Kept).Because("the premise: the second candidate's search is a repeat");
        await Assert.That(both.Said).IsEquivalentTo(new[] { true, true }, CollectionOrdering.Matching);
    }

    /// <summary>
    /// A candidate can come to the search with its symbol's grid already met, and one decode left. Another comes to the same search with one left because it spent the rest.
    /// The search is kept as what it found itself, so the second is not said to have met a grid it never did.
    /// </summary>
    [Test]
    public async Task Candidate_RepeatingASearchOfOneThatMetTheSymbolsGridBeforeIt_IsNotSaidToHaveMetIt()
    {
        var room = new FailedSearch[FailedSearch.Kept];
        await Assert.That(SearchWithOneDecodeLeft(room, metBefore: true)).IsTrue().Because("the candidate keeps what it knew before the search");
        await Assert.That(room.Count(search => search.IsKept)).IsEqualTo(1).Because("the premise: the search failed and is kept");
        await Assert.That(SearchWithOneDecodeLeft(room, metBefore: false)).IsFalse();
        await Assert.That(room.Count(search => search.IsKept)).IsEqualTo(1).Because("the premise: the second search is a repeat");
        await Assert.That(SearchWithOneDecodeLeft(room, metBefore: true)).IsTrue().Because("a repeat takes nothing from what the candidate knew");
    }

    // Whether a candidate says its symbol's grid was met after a perspective search that finds nothing, entered at the fast effort with one decode left
    private static bool SearchWithOneDecodeLeft(FailedSearch[] room, bool metBefore)
    {
        const int Width = 200, Height = 60;
        var luminance = Enumerable.Repeat((byte)255, Width * Height).ToArray();
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var image = new ImageView(luminance, Width, Height, threshold, grey, fast: true).WithFailedSearches(room);
        var best = new SearchResult<RmQRCodeDecodeInfo>(ReportRule.Furthest, new RmQRImageDecoder.CandidateDecoder(true).NotDetected);
        if (metBefore)
            best.GridIsTheSymbols();
        var left = RmQRImageDecoder.DecodesLeftAfterConfirmedGrid;
        RmQRImageDecoder.TryPerspectiveVariants(image, new FinderPattern { X = 20, Y = 30, ModuleSize = 4 }, 4, 0, 0, 4, RmQRVersion.R7x43, 43, 7, 0.5f, 170, 30,
            new byte[RmQRImageDecoder.MaxModules], new char[64], out _, out _, ref best, ref left);
        return best.SymbolsGridFailed;
    }

    // Whether each finder's decode at the fast effort says a grid was the symbol's own and did not read, and the searches the reading holds after them
    private static (bool[] Said, int Kept) GridsOf(byte[] luminance, int width, int height, FinderPattern finder, FinderPattern? second = null, bool searches = true)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var room = new FailedSearch[searches ? FailedSearch.Kept : 0];
        var image = new ImageView(luminance, width, height, threshold, grey, fast: true).WithFailedSearches(room);
        var decoder = new RmQRImageDecoder.CandidateDecoder(true);
        FinderPattern[] finders = second is { } other ? [finder, other] : [finder];
        var said = new bool[finders.Length];
        for (var i = 0; i < finders.Length; i++)
        {
            var result = new SearchResult<RmQRCodeDecodeInfo>(ReportRule.Furthest, decoder.NotDetected);
            var judge = new StandardFinderJudge(finders, finders[i], null, false);
            decoder.DecodeCandidate(image, finders[i], new byte[RmQRImageDecoder.MaxModules], new char[600], out _, out _, ref result, ref judge);
            said[i] = result.SymbolsGridFailed;
        }
        return (said, room.Count(search => search.IsKept));
    }

    // An R7x43 whose data is damaged past correction, drawn with grey edges, and the finder candidate at its finder
    private static (byte[] Luminance, int Width, int Height, FinderPattern Finder) DamagedSymbol(float pixelsPerModule = 5.2f, float degrees = 0f, float keystone = 0f)
    {
        var data = RmQRCodeGenerator.Create("12345", RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R7x43, QuietZoneSize = 0 });
        var (luminance, width, height) = SupersampledRenderer.Render((r, c) => data[r, c] ^ (r is > 0 and < 6 && c is > 11 and < 35 && (r * 7 + c * 5) % 4 == 0), data.Width, data.Height, pixelsPerModule, degrees, keystone);
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var found = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, candidates, grey);
        FinderPatternFinder.RankByConfirmation(candidates.AsSpan(0, found));
        return (luminance, width, height, candidates[0]);
    }

    // The searches a reading holds after the finders are decoded in turn, its room full of one to begin with, and what the last reports
    private static (FailedSearch[] Kept, RmQRCodeDecodeInfo Result) SearchesOf(byte[] luminance, int width, int height, bool fast, FailedSearch before, params FinderPattern[] finders)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var room = Enumerable.Repeat(before, FailedSearch.Kept).ToArray();
        var image = new ImageView(luminance, width, height, threshold, grey, fast).WithFailedSearches(room);
        var decoder = new RmQRImageDecoder.CandidateDecoder(fast);
        RmQRCodeDecodeInfo last = default;
        foreach (var finder in finders)
        {
            var result = new SearchResult<RmQRCodeDecodeInfo>(ReportRule.Furthest, decoder.NotDetected);
            var judge = new StandardFinderJudge(finders, finder, null, false);
            decoder.DecodeCandidate(image, finder, new byte[RmQRImageDecoder.MaxModules], new char[600], out _, out _, ref result, ref judge);
            last = result.Info;
        }
        return (room.Where(search => search.IsKept).ToArray(), last);
    }

    private static bool IsAccelerated(int bits)
#if NET8_0_OR_GREATER
        => bits switch { 128 => System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated, 256 => System.Runtime.Intrinsics.Vector256.IsHardwareAccelerated, _ => true };
#else
        => bits == 0;
#endif

    private static RmQRImageDecoder.PerspectiveSearch Search(Scene s, Span<float> storage)
        => new(new FinderPattern { X = s.X, Y = s.Y }, s.UX, s.UY, s.Version, s.ObservedX, s.ObservedY, storage);

    private static ulong[] Screen(int bits, Scene s, int shearDegrees)
    {
        // The room as an earlier search could leave it: every lane is the first grid's, which passes wherever that one does, so a lane past the last grid shows
        var storage = new float[RmQRImageDecoder.PerspectiveSearch.StorageLength];
        var lanes = storage.Length / 4;
        storage.AsSpan(2 * lanes, lanes).Fill(1f);
        storage.AsSpan(3 * lanes).Fill(s.ObservedX * s.ObservedX + s.ObservedY * s.ObservedY);
        var search = Search(s, storage);
        Shear(s, shearDegrees, out var svX, out var svY);
        var passing = new ulong[RmQRImageDecoder.PerspectiveSearch.PassingWords];
        Array.Fill(passing, ulong.MaxValue); // a bit the kernel does not write shows
        var image = new ImageView(s.Luminance, s.Width, s.Height, 128, default);
        switch (bits)
        {
#if NET8_0_OR_GREATER
            case 128:
                RmQRImageDecoder.ScreenGridsVector128(image, search, svX, svY, passing);
                break;
            case 256:
                RmQRImageDecoder.ScreenGridsVector256(image, search, svX, svY, passing);
                break;
#endif
            default:
                RmQRImageDecoder.ScreenGridsScalar(image, search, svX, svY, passing);
                break;
        }
        return passing;
    }

    /// <summary>The first grid of a shear step whose transform is not the loop's, or -1. <paramref name="compared"/> counts the grids that have one.</summary>
    private static int FirstDifferentTransform(Scene s, int shearDegrees, float[] storage, ref int compared)
    {
        var search = Search(s, storage);
        Shear(s, shearDegrees, out var svX, out var svY);
        for (var grid = 0; grid < XStrengths.Length * YStrengths.Length; grid++)
        {
            var got = search.TryTransform(grid, svX, svY, out var transform);
            var want = TryReference(s, shearDegrees, grid, out var reference);
            if (got != want || (got && !SameBits(transform, reference)))
                return grid;
            compared += got ? 1 : 0;
        }
        return -1;
    }

    private static bool TimingAgrees(int bits, byte[] luminance, int width, int height, byte threshold, in PerspectiveTransform transform, RmQRVersion version)
    {
        var rows = new RmQRImageDecoder.EdgeTimingRows(version, new float[RmQRImageDecoder.EdgeTimingRows.MaxColumns]);
        var image = new ImageView(luminance, width, height, threshold, default);
#if NET8_0_OR_GREATER
        if (bits == 128)
            return RmQRImageDecoder.TimingRowsAgreeVector128(image, rows, transform);
#endif
        return RmQRImageDecoder.TimingRowsAgreeScalar(image, rows, transform);
    }

    private static void Shear(Scene s, int degrees, out float svX, out float svY)
    {
        var radians = degrees * (Math.PI / 180d);
        var cos = (float)Math.Cos(radians);
        var sin = (float)Math.Sin(radians);
        Rotate(s.VX / cos, s.VY / cos, cos, sin, out svX, out svY);
    }

    /// <summary>The body of the search's innermost loop as it was, up to the transform. False where it went on to the next grid.</summary>
    private static bool TryReference(Scene s, int shearDegrees, int grid, out PerspectiveTransform transform)
    {
        transform = default;
        var symbolWidth = RmQRConstants.GetWidth(s.Version);
        var symbolHeight = RmQRConstants.GetHeight(s.Version);
        var dX = symbolWidth - 2.5f - FinderCenter;
        var dY = symbolHeight - 2.5f - FinderCenter;
        var uLength = (float)Math.Sqrt(s.UX * s.UX + s.UY * s.UY);
        var observedLength = (float)Math.Sqrt(s.ObservedX * s.ObservedX + s.ObservedY * s.ObservedY);
        var farX = symbolWidth - 2.5f;
        var farY = symbolHeight - 2.5f;
        Shear(s, shearDegrees, out var svX, out var svY);
        var uDotV = s.UX * svX + s.UY * svY;
        var perspectiveY = YStrengths[grid / XStrengths.Length] / symbolHeight;
        var perspectiveX = XStrengths[grid % XStrengths.Length] / symbolWidth;
        var d0 = perspectiveX * FinderCenter + perspectiveY * FinderCenter + 1f;
        var d = perspectiveX * farX + perspectiveY * farY + 1f;
        if (d <= 0.5f || d0 <= 0.5f)
            return false;
        var required = observedLength * d / d0;
        var qa = dX * dX * uLength * uLength;
        var qb = 2f * dX * dY * uDotV;
        var qc = dY * dY * (svX * svX + svY * svY) - required * required;
        var discriminant = qb * qb - 4f * qa * qc;
        if (discriminant <= 0f)
            return false;
        var a = (-qb + (float)Math.Sqrt(discriminant)) / (2f * qa);
        if (a < 0.7f || a > 1.4f)
            return false;
        var jX = a * dX * s.UX + dY * svX;
        var jY = a * dX * s.UY + dY * svY;
        var jLength = (float)Math.Sqrt(jX * jX + jY * jY);
        if (jLength <= 0f)
            return false;
        var cos = (jX * s.ObservedX + jY * s.ObservedY) / (jLength * observedLength);
        var sin = (jX * s.ObservedY - jY * s.ObservedX) / (jLength * observedLength);
        Rotate(s.UX, s.UY, cos, sin, out var ruX, out var ruY);
        Rotate(svX, svY, cos, sin, out var rvX, out var rvY);
        transform = PerspectiveTransform.FromLocalFrame(FinderCenter, FinderCenter, s.X, s.Y, a * ruX, a * ruY, rvX, rvY, perspectiveX, perspectiveY);
        return true;
    }

    /// <summary>The copy read in full, its distance to the version's two words counted.</summary>
    private static bool IsWithinABit(Scene s, in PerspectiveTransform transform)
    {
        var raw = RmQRImageDecoder.ReadFormatCopy(s.Luminance, s.Width, s.Height, 128, transform, subFinderSide: true, RmQRConstants.GetWidth(s.Version), RmQRConstants.GetHeight(s.Version));
        return Bits(raw ^ RmQRConstants.GetFormatBits(s.Version, RmQREccLevel.M, subFinderSide: true)) <= 1
            || Bits(raw ^ RmQRConstants.GetFormatBits(s.Version, RmQREccLevel.H, subFinderSide: true)) <= 1;

        static int Bits(int value)
        {
            var count = 0;
            for (; value != 0; value &= value - 1)
                count++;
            return count;
        }
    }

    /// <summary>Every sample of the two rows, past the finder and short of the sub-finder's side, off the alignment patterns by more than a column.</summary>
    private static int CountTiming(byte[] luminance, int width, int height, byte threshold, in PerspectiveTransform transform, RmQRVersion version, out int samples)
    {
        var symbolWidth = RmQRConstants.GetWidth(version);
        var symbolHeight = RmQRConstants.GetHeight(version);
        var alignment = RmQRConstants.GetAlignmentColumns(version).ToArray();
        samples = 0;
        var mismatches = 0;
        for (var column = 8; column <= symbolWidth - 6; column++)
        {
            if (alignment.Any(a => Math.Abs(a - column) <= 1))
                continue;
            foreach (var row in new[] { 0.5f, symbolHeight - 0.5f })
            {
                samples++;
                if (RmQRImageDecoder.SampleDark(luminance, width, height, threshold, transform, column + 0.5f, row) != ((column & 1) == 0))
                    mismatches++;
            }
        }
        return mismatches;
    }

    private static bool SameBits(in PerspectiveTransform a, in PerspectiveTransform b)
        => Same(a.a11, b.a11) && Same(a.a12, b.a12) && Same(a.a13, b.a13) && Same(a.a21, b.a21) && Same(a.a22, b.a22) && Same(a.a23, b.a23) && Same(a.a31, b.a31) && Same(a.a32, b.a32) && Same(a.a33, b.a33);

    private static bool Same(float a, float b) => BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private static void Rotate(float x, float y, float cos, float sin, out float rx, out float ry)
    {
        rx = cos * x - sin * y;
        ry = sin * x + cos * y;
    }

    /// <summary>An image, a version and the frame a search starts from: the finder centre, its axes, and the offset to the sub-finder.</summary>
    private sealed record Scene(string Kind, byte[] Luminance, int Width, int Height, RmQRVersion Version, float X, float Y, float UX, float UY, float VX, float VY, float ObservedX, float ObservedY)
    {
        /// <summary>The kinds <see cref="Build"/> has.</summary>
        public const int Kinds = 6;

        public Scene With(int field, float value) => field switch
        {
            0 => this with { X = value },
            1 => this with { UX = value },
            2 => this with { UY = value },
            3 => this with { VX = value },
            4 => this with { VY = value },
            _ => this with { ObservedX = value },
        };

        /// <summary>
        /// Kinds: 0 a symbol under a keystone, framed at its finder. 1 the same framed a few percent off. 2 the same flush with the image's edges, so that samples clamp.
        /// 3 noise. 4 an image of one level, where the copy reads all light or all dark.
        /// 5 the first with its column axis as far off as the search takes, so that the scale that puts the sub-finder right lies on either side of a bound.
        /// </summary>
        public static Scene Build(Random random, RmQRVersion version, int kind)
        {
            float Range(float low, float high) => low + (float)random.NextDouble() * (high - low);
            var symbolWidth = RmQRConstants.GetWidth(version);
            var symbolHeight = RmQRConstants.GetHeight(version);
            var ppm = Range(1.5f, 6f);
            var turn = Range(0f, 360f) * MathF.PI / 180f;
            var data = RmQRCodeGenerator.Create("12345", (RmQREccLevel)random.Next(2), new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
            var truth = PerspectiveTransform.FromLocalFrame(symbolWidth / 2f, symbolHeight / 2f, 0f, 0f, ppm * MathF.Cos(turn), ppm * MathF.Sin(turn), -ppm * MathF.Sin(turn), ppm * MathF.Cos(turn), Range(-0.06f, 0.06f) / symbolWidth, Range(-0.06f, 0.06f) / symbolHeight);
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (var corner = 0; corner < 4; corner++)
            {
                truth.Transform((corner & 1) * symbolWidth, (corner >> 1) * symbolHeight, out var cx, out var cy);
                (minX, minY, maxX, maxY) = (Math.Min(minX, cx), Math.Min(minY, cy), Math.Max(maxX, cx), Math.Max(maxY, cy));
            }
            var margin = kind == 2 ? -1.5f * ppm : 3f * ppm;
            var width = (int)(maxX - minX + 2 * margin) + 1;
            var height = (int)(maxY - minY + 2 * margin) + 1;
            var luminance = new byte[width * height];
            if (kind == 3)
                random.NextBytes(luminance);
            else
                Array.Fill(luminance, kind == 4 && random.Next(2) == 0 ? (byte)0 : (byte)255);
            if (kind is < 3 or 5)
            {
                // Every module as a block of points finer than the pixels: no inverse is needed, and the few pixels missed are damage
                const int Steps = 12;
                for (var row = 0; row < symbolHeight; row++)
                {
                    for (var column = 0; column < symbolWidth; column++)
                    {
                        if (!data[row, column])
                            continue;
                        for (var step = 0; step < Steps * Steps; step++)
                        {
                            truth.Transform(column + (step % Steps + 0.5f) / Steps, row + (step / Steps + 0.5f) / Steps, out var px, out var py);
                            var x = (int)Math.Floor(px - minX + margin);
                            var y = (int)Math.Floor(py - minY + margin);
                            if (x >= 0 && y >= 0 && x < width && y < height)
                                luminance[y * width + x] = 0;
                        }
                    }
                }
            }

            truth.Transform(FinderCenter, FinderCenter, out var finderX, out var finderY);
            truth.Transform(symbolWidth - 2.5f, symbolHeight - 2.5f, out var farX, out var farY);
            truth.Transform(FinderCenter + 0.5f, FinderCenter, out var rightX, out var rightY);
            truth.Transform(FinderCenter - 0.5f, FinderCenter, out var leftX, out var leftY);
            truth.Transform(FinderCenter, FinderCenter + 0.5f, out var downX, out var downY);
            truth.Transform(FinderCenter, FinderCenter - 0.5f, out var upX, out var upY);
            var scale = kind == 1 ? Range(0.95f, 1.05f) : 1f;
            var columnScale = kind != 5 ? scale : random.Next(2) == 0 ? Range(0.68f, 0.76f) : Range(1.28f, 1.47f);
            return new Scene(
                kind switch { 0 => "keystone", 1 => "framed off", 2 => "past the edges", 3 => "noise", 4 => "one level", _ => "column axis off" },
                luminance, width, height, version,
                finderX - minX + margin, finderY - minY + margin,
                columnScale * (rightX - leftX), columnScale * (rightY - leftY), scale * (downX - upX), scale * (downY - upY),
                farX - finderX, farY - finderY);
        }
    }
}
