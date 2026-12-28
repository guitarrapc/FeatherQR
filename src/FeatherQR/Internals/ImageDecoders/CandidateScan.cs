using System.Buffers;

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// A decoder that reads a symbol around a single finder: its decode of one finder candidate, and what <see cref="CandidateScan"/>
/// reads of its results. A decoder implements this on a struct, so the scan calls it directly.
/// </summary>
/// <typeparam name="TInfo">The decoder's diagnostic record.</typeparam>
internal interface ICandidateDecoder<TInfo>
{
    /// <summary>The diagnostics of an image with nothing decoded.</summary>
    TInfo NotDetected { get; }

    /// <summary>Whether the candidates are decoded at <see cref="ImageDecodeEffort.Fast"/> (<see cref="ImageView.Fast"/>).</summary>
    bool Fast { get; }

    /// <summary>The bytes of module buffer a candidate's decode samples its grids into: the largest symbol's modules.</summary>
    int ModuleBufferLength { get; }

    /// <summary>What tells that three finder candidates are a Standard QR symbol's, as the decoder's caller gave it, or null where none did: no candidate is then taken for one (<see cref="StandardFinderJudge"/>).</summary>
    ThreeFinderSymbolTest? StandardFinders { get; }

    /// <summary>Where the symbol a result read lies in the image. Empty when the result carries no corners.</summary>
    SymbolCorners Corners(in TInfo info);

    /// <summary>The result with its corners stripped, as the scan reports every result but a read.</summary>
    TInfo WithoutCorners(in TInfo info);

    /// <summary>
    /// One finder candidate's grids and searches, each failure kept in <paramref name="result"/>, which is this candidate's own.
    /// Ends at a settled result. A read that does not fit the destination carries its corners, for the scan to skip the
    /// candidates inside it. Before the search that costs it most it asks <paramref name="standard"/> whether the candidate is a Standard QR symbol's finder. A yes ends that search and nothing else: what the decoder tries past its search it still tries.
    /// </summary>
    DecodeStatus DecodeCandidate(in ImageView image, FinderPattern candidate, Span<byte> modules, Span<char> destination, out int charsWritten, out TInfo info, ref SearchResult<TInfo> result, ref StandardFinderJudge standard);
}

/// <summary>
/// The scan of the decoders that read around a single finder: a strided finder scan, then a full sweep unless it read a symbol
/// or read one too long for the destination. In each, the first eight candidates its rows confirm, most confirmed first, with the
/// sweep's only unconfirmed candidate and the strided scan's only candidate, less any inside a symbol that read but did not fit the destination. A successful decode ends the scan, a read that did not fit ends its candidate,
/// and each candidate's grids see only its own results. Otherwise each finder scan reports the result that went furthest, and
/// the scan the sweep's if it settled, the strided scan's if not.
/// </summary>
/// <remarks>
/// The rules and why they are so are in the architecture record (qrcode-symbologies.md, single-finder candidate scan). What each decoder does with one
/// candidate is its own. The scan that returns every symbol of an image (<c>CandidateScan.Symbols.cs</c>) is written beside this one, with none of the rules that end this scan on a read.
/// </remarks>
internal static partial class CandidateScan
{
    /// <summary>Candidates actually tried, most confirmed first (false hits rank behind).</summary>
    public const int MaxCandidatesToTry = 8;

    /// <summary>
    /// The words the one-symbol scan marks its strided rows in, 64 rows a word: those of an image 8,192 pixels tall. A taller one's last strided rows are scanned twice.
    /// </summary>
    internal const int HitRowWords = 32;

    /// <summary>The largest module buffer taken from the stack. A larger one is rented, since the scan sits under the public image entry point.</summary>
    private const int MaxStackModuleBuffer = 512;

    /// <summary>
    /// The strided scan, then the sweep unless it read a symbol or read one too long for the destination, at the global threshold of <paramref name="histogram"/>.
    /// <paramref name="noFinder"/> when neither found a finder candidate, with the threshold and grey levels they used.
    /// </summary>
    /// <remarks>
    /// The widening trigger has to be a question about the symbol, and "did anything decode" is the only one available.
    /// The scan itself cannot ask it: every signal inside a flat candidate list is a statement about the image, so a second symbol or a noise artefact would answer it in the real symbol's place and suppress the sweep the symbol needed.
    /// Paid only on images the strided scan does not read, and on an image of one symbol it makes the detection envelope a superset of a full sweep's: the symbol is read if either scan reads it.
    /// The sweep scans the rows the strided scan skipped, and again only those where it had a hit.
    /// After a read too long for the destination no sweep runs, so a second symbol that fits and that only the sweep finds is not read (a residual: qrcode-symbologies.md, single-finder candidate scan).
    /// </remarks>
    public static DecodeStatus Decode<TDecoder, TInfo>(ref TDecoder decoder, ReadOnlySpan<byte> luminance, ReadOnlySpan<int> histogram, int width, int height, Span<char> destination, out int charsWritten, out TInfo info, out bool noFinder, out byte threshold, out GreyLevels grey, ref StandardFinders standard)
        where TDecoder : struct, ICandidateDecoder<TInfo>
    {
        // Hoisted: the two scans binarize the same buffer
        threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out grey);
        Span<FailedSearch> failedSearches = stackalloc FailedSearch[FailedSearch.Kept];
        var image = new ImageView(luminance, width, height, threshold, grey, decoder.Fast).WithFailedSearches(failedSearches);
        Span<FinderPattern> candidates = stackalloc FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        Span<ulong> hitRows = stackalloc ulong[HitRowWords];
        var stridedFound = FinderPatternFinder.FindCandidatesMarkingRows(luminance, width, height, threshold, candidates, grey, hitRows);
        FinderPatternFinder.RankByConfirmation(candidates.Slice(0, stridedFound));
        Span<FinderPattern> tried = stackalloc FinderPattern[MaxCandidatesToTry];
        var status = DecodeRanked<TDecoder, TInfo>(ref decoder, image, candidates.Slice(0, stridedFound), destination, out charsWritten, out info, skip: default, tried, out var triedCount, ref standard, strided: true);
        noFinder = false;
        // Terminal, not just successful: DestinationTooSmall means the symbol was read, so no sweep runs and a probe for the
        // buffer's size costs what a sized call does. That relies on the segment decoders checking the bitstream before the
        // destination, so a malformed count never reports a short buffer. A verdict on the content does not end the scan:
        // the sweep can find another symbol that reads.
        if (AttemptStatus.IsTerminal(status))
            return status;

        // A candidate equal to one the strided scan tried (same position and module size, to the bit) decodes the same way in the
        // sweep, so it is not tried again, unless that scan settled, when every candidate stays
        var skip = AttemptStatus.IsSettled(status) ? default : tried.Slice(0, triedCount);
        var sweptFound = FinderPatternFinder.FindCandidatesFullSweepSkipping(luminance, width, height, threshold, candidates, grey, hitRows);
        FinderPatternFinder.RankByConfirmation(candidates.Slice(0, sweptFound));
        var sweptStatus = DecodeRanked<TDecoder, TInfo>(ref decoder, image, candidates.Slice(0, sweptFound), destination, out var sweptChars, out var sweptInfo, skip, tried: default, out _, ref standard);
        noFinder = stridedFound == 0 && sweptFound == 0;
        // Settled, not just successful: when the sweep is the scan that reads the symbol, its DestinationTooSmall or its verdict
        // on the content is the answer
        if (AttemptStatus.IsSettled(sweptStatus))
        {
            charsWritten = sweptChars;
            info = sweptInfo;
            return sweptStatus;
        }

        // Both failed: the strided scan's diagnostic
        return status;
    }

    /// <summary>
    /// One finder scan, strided or a full sweep, and the candidates it ranks first (<see cref="DecodeRanked"/>).
    /// <paramref name="found"/> is how many candidates it found.
    /// </summary>
    public static DecodeStatus Scan<TDecoder, TInfo>(ref TDecoder decoder, in ImageView image, Span<char> destination, out int charsWritten, out TInfo info, bool fullSweep, ReadOnlySpan<FinderPattern> skip, Span<FinderPattern> tried, out int triedCount, out int found, ref StandardFinders standard)
        where TDecoder : struct, ICandidateDecoder<TInfo>
    {
        Span<FinderPattern> candidates = stackalloc FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        found = fullSweep
            ? FinderPatternFinder.FindCandidatesFullSweep(image.Luminance, image.Width, image.Height, image.Threshold, candidates, image.Grey)
            : FinderPatternFinder.FindCandidates(image.Luminance, image.Width, image.Height, image.Threshold, candidates, image.Grey);
        FinderPatternFinder.RankByConfirmation(candidates.Slice(0, found));
        return DecodeRanked<TDecoder, TInfo>(ref decoder, image, candidates.Slice(0, found), destination, out charsWritten, out info, skip, tried, out triedCount, ref standard, strided: !fullSweep);
    }

    /// <summary>
    /// The first eight of the <paramref name="ranked"/> candidates that <see cref="IsDecoded"/> lets through, less those equal to one in <paramref name="skip"/> and those
    /// inside a symbol that read but did not fit the destination. Each one decoded is written to <paramref name="tried"/>.
    /// </summary>
    /// <remarks>
    /// A finder of a Standard QR symbol in <paramref name="standard"/>, which each candidate's decode adds to (<see cref="StandardFinders"/>), is decoded as any candidate is, up to its search: its judge answers without the test. It is not left out, because a symbol of the decoder's own can stand where three finders pass for a Standard QR symbol's, and such a symbol reads before its search.
    /// A candidate that got a yes reports no failure to read, and a symbol read after the answer reports as any other.
    /// A candidate's decode depends only on its position and module size, the image and the threshold, so a candidate tried by a
    /// scan that settled on nothing settles on nothing again, and skipping it changes only a failure the caller does not report.
    /// A candidate inside a symbol that read is a finder-like pattern in that symbol's own data: symbols do not overlap.
    /// </remarks>
    internal static unsafe DecodeStatus DecodeRanked<TDecoder, TInfo>(ref TDecoder decoder, in ImageView image, ReadOnlySpan<FinderPattern> ranked, Span<char> destination, out int charsWritten, out TInfo info, ReadOnlySpan<FinderPattern> skip, Span<FinderPattern> tried, out int triedCount, ref StandardFinders standard, bool strided = false)
        where TDecoder : struct, ICandidateDecoder<TInfo>
    {
        triedCount = 0;

        // The furthest-progressing failure is the most useful diagnostic: an attempt that passed format decoding but failed RS
        // says more than "not detected"
        var best = new SearchResult<TInfo>(ReportRule.Furthest, decoder.NotDetected);

        // No candidate to decode, no module buffer: rMQR's is rented, and an image with no finder scans twice
        var first = 0;
        while (first < ranked.Length && !IsDecoded(image, ranked, first, strided))
            first++;
        if (first == ranked.Length)
            return best.Report(out charsWritten, out info);

        var moduleLength = decoder.ModuleBufferLength;
        byte[]? rented = null;
        Span<byte> modules = moduleLength <= MaxStackModuleBuffer
            ? stackalloc byte[moduleLength]
            : (rented = ArrayPool<byte>.Shared.Rent(moduleLength)).AsSpan(0, moduleLength);
        try
        {
            // Where each read that did not fit lies: a later candidate inside one is a finder-like pattern in that symbol's own data, not another symbol
            Span<SymbolCorners> readSymbols = stackalloc SymbolCorners[MaxCandidatesToTry];
            var readCount = 0;
            var placed = 0;
            for (var c = first; c < ranked.Length && placed < MaxCandidatesToTry; c++)
            {
                // Texture is no candidate, so it takes none of the eight places
                if (c != first && !IsDecoded(image, ranked, c, strided))
                    continue;
                placed++;
                // Not replaced by the next in rank: the candidates tried stay the first eight
                if (FinderPatternFinder.ContainsCandidate(skip, ranked[c]))
                    continue;
                if (SymbolGeometry.AnyContains(readSymbols.Slice(0, readCount), ranked[c].X, ranked[c].Y))
                    continue;
                if (!tried.IsEmpty)
                    tried[triedCount++] = ranked[c];

                // The candidate's attempts see only its own results: a read that did not fit on another candidate ends none of them
                var result = new SearchResult<TInfo>(ReportRule.Furthest, decoder.NotDetected);
                StandardFinderJudge judge;
                DecodeStatus status;
                // The judge reads the candidates where they are, when it is asked
                fixed (FinderPattern* pinned = ranked)
                {
                    // A Standard QR symbol's finder an earlier candidate, scan or pass met gets its answer without the test
                    judge = new StandardFinderJudge(ranked, ranked[c], decoder.StandardFinders, standard.Holds(ranked[c]));
                    status = decoder.DecodeCandidate(image, ranked[c], modules, destination, out charsWritten, out info, ref result, ref judge);
                }
                if (status == DecodeStatus.Success)
                    return status;
                judge.KeepIn(ref standard);
                // A finder of a Standard QR symbol is no symbol of this decoder's that failed: what its decode got to is not reported.
                // A symbol read after the answer is one, in the grids a decoder tries past its search: too long for the destination, or refused for its content
                if (judge.SaidYes && !AttemptStatus.IsSettled(status) && !AttemptStatus.IsSettled(result.Status))
                    continue;
                var corners = decoder.Corners(result.Info);
                if (result.Status == DecodeStatus.DestinationTooSmall && !corners.IsEmpty)
                    readSymbols[readCount++] = corners;
                // Corners are reported with a read only
                best.Other(result.Status, 0, decoder.WithoutCorners(result.Info));
            }
        }
        finally
        {
            if (rented is not null)
                ArrayPool<byte>.Shared.Return(rented, clearArray: false);
        }

        return best.Report(out charsWritten, out info);
    }

    /// <summary>
    /// Whether candidate <paramref name="index"/> of the <paramref name="ranked"/> ones is decoded: confirmed on the rows a finder's centre square gives (<see cref="FinderPatternFinder.IsConfirmed"/>), or the only one of a sweep's that is not, or the only one of a strided scan's.
    /// A <paramref name="strided"/> scan's candidate is counted as a sweep would count it: by the candidate of <paramref name="swept"/>, a sweep of the same image, that holds it, or on the rows around it.
    /// </summary>
    /// <remarks>
    /// Most of the time an image of texture takes goes to decoding its candidates, and texture reads 1:1:3:1:1 on the rows of one grain, so it leaves many candidates unconfirmed.
    /// Noise, blur or a bent lens can leave a real finder fewer rows, alone or among the confirmed finders of other symbols.
    /// A swept candidate's count is its rows, so a second unconfirmed one costs nothing to find. A strided one's may need its rows rescanned, and the sweep that follows counts them all.
    /// </remarks>
    private static bool IsDecoded(in ImageView image, ReadOnlySpan<FinderPattern> ranked, int index, bool strided, ReadOnlySpan<FinderPattern> swept = default)
    {
        // A strided scan's only candidate is decoded either way, so its rows are not counted
        if (strided && ranked.Length == 1)
            return true;
        if (IsConfirmed(image, ranked[index], strided, swept))
            return true;
        if (strided)
            return false;
        // From the end, where the unconfirmed rank: texture gives a second one at once
        for (var i = ranked.Length - 1; i >= 0; i--)
        {
            if (i != index && !FinderPatternFinder.IsConfirmed(ranked[i].Count, ranked[i].ModuleSize))
                return false;
        }
        return true;
    }

    private static bool IsConfirmed(in ImageView image, in FinderPattern candidate, bool strided, ReadOnlySpan<FinderPattern> swept)
        => strided
            ? FinderPatternFinder.IsConfirmedByRows(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, candidate, swept)
            : FinderPatternFinder.IsConfirmed(candidate.Count, candidate.ModuleSize);
}
