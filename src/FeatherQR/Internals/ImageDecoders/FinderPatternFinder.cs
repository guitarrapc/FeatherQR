using System.Runtime.CompilerServices;
#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
#endif

namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// A detected finder pattern candidate (center in pixel coordinates).
/// </summary>
internal struct FinderPattern
{
    public float X;
    public float Y;
    public float ModuleSize;
    public int Count;
}

/// <summary>
/// Which row kernel the finder search runs. Everything but <see cref="Auto"/> exists for the parity tests: the row kernels leave the same candidates behind.
/// </summary>
internal enum FinderRowKernel
{
    /// <summary>The fastest kernel the machine and the row width allow.</summary>
    Auto,

    /// <summary>The pixel-by-pixel row walk, and the reference walks in the cross-checks: the reference for the whole search.</summary>
    Scalar,

    /// <summary>The run-by-run walk over a dark bitmask. Rows too narrow for it, and builds without accelerated 128-bit vectors, take the scalar walk.</summary>
    MaskWalk,

    /// <summary>All edges of the row at once, sixteen windows a step (eight with 128-bit vectors). When the vector edge list is unavailable for the row, use the mask walk if available, or the pixel walk otherwise.</summary>
    EdgeList,

    /// <summary>All edges of the row at once without vectors, each window judged in turn. <see cref="Auto"/> runs it at eligible widths when accelerated vectors are unavailable. Other widths use the available walk.</summary>
    ScalarEdgeList,
}

/// <summary>
/// Locates the three 7×7 finder patterns in a binarized luminance image.
/// </summary>
/// <remarks>
/// Scans rows for the characteristic 1:1:3:1:1 dark/light run ratio, then cross-checks each hit vertically, horizontally and diagonally before accepting it as a candidate.
/// Each line is held to its own 1:1:3:1:1. The column may be as much longer or shorter than the row as a finder in perspective is drawn (<see cref="IsTotalInWindow"/>), and one outside the row's own 40 % is taken only when the rising diagonal reads 1:1:3:1:1 as well.
/// <para>
/// The ratio is checked on whole-pixel runs first. An anti-aliased edge leaves a grey pixel that a threshold rounds to a whole one, which at about 2 px/module is half a module, so runs that miss by less than 1.5 px, the same budget on every run, are measured again from <see cref="GreyLevels"/> and held to the strict tolerance, in the row scan and in all three cross-checks.
/// The tolerance is what keeps data runs out of the candidate list, so it is the measurement that is repaired and never the check. With no grey in the image the second look could only repeat the whole-pixel runs, so it is switched off.
/// </para>
/// <para>
/// Two entry points: TryFind (three patterns, Standard QR) and FindCandidates (one pattern, Micro QR and rMQR).
/// Both stride over rows, and both are widened to a full sweep when the symbol was not read. Only TryFind can decide that for itself, because "no consistent triple" is a question about the symbol.
/// A single candidate list cannot answer the same question, so FindCandidates has no fallback of its own and its callers re-run it strideless instead.
/// See each method.
/// </para>
/// <para>
/// The scan strides over rows. The band of rows showing the 1:1:3:1:1 signature is 3 modules tall for an axis-aligned symbol, and narrower under rotation, where the ratios drift off-centre (see CandidateRowStride). The module size is unknown before detection, but the worst case, a version-40 symbol filling the frame, bounds it from below. So a stride of 3·height/(4·177) hits the band of every supported axis-aligned symbol.
/// When TryFind's stride pass cannot select a consistent triple, or selects a poor one with once-seen candidates left out, the rows it skipped are scanned as a complementary pass, together exactly one full-image sweep, so its striding cannot lose a symbol a full scan would find. That fallback, not the stride arithmetic, is what makes TryFind safe under rotation too. A caller that passes scansSkippedRows false gives up the fallback and takes the strided list as the whole one.
/// The automatic scan uses an edge list for widths 32 to 4,095. It classifies several windows at once with accelerated vectors, or one at a time with the scalar edge list.
/// Outside that range, accelerated 128-bit vectors let rows of at least 16 pixels use the mask walk. The remaining rows use the pixel walk.
/// </para>
/// </remarks>
internal static partial class FinderPatternFinder
{
    private const int MaxCandidates = 32;

    /// <summary>Version 40, the largest supported symbol, is 177 modules wide.</summary>
    private const int MaxSymbolModules = 177;

    /// <summary>
    /// Searches the image for finder patterns and returns the best three.
    /// </summary>
    /// <param name="luminance">Grayscale pixels, row-major, width × height bytes.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="threshold">Binarization threshold: a pixel is dark when luminance &lt; threshold.</param>
    /// <param name="patterns">Receives the three finder patterns (top-left first is NOT guaranteed).</param>
    /// <param name="grey">Grey levels for re-measuring a near miss. <c>default</c> measures whole pixels only.</param>
    /// <returns>True when at least three mutually consistent finder patterns were found.</returns>
    public static bool TryFind(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> patterns, in GreyLevels grey)
    {
        Span<FinderPattern> candidates = stackalloc FinderPattern[MaxCandidates];
        return TryFindCore(luminance, width, height, threshold, grey, FinderRowKernel.Auto, candidates, out _, out _, patterns);
    }

    /// <summary>
    /// Searches the image for finder patterns and returns the best three, handing back the candidate list they were chosen from, for the triples to try after them (<see cref="AlternativeTriples"/>).
    /// </summary>
    /// <param name="luminance">Grayscale pixels, row-major, width × height bytes.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="threshold">Binarization threshold: a pixel is dark when luminance &lt; threshold.</param>
    /// <param name="patterns">Receives the three finder patterns (top-left first is NOT guaranteed).</param>
    /// <param name="grey">Grey levels for re-measuring a near miss. <c>default</c> measures whole pixels only.</param>
    /// <param name="candidates">Receives the candidates, in the order the scan found them. <see cref="MaxFinderCandidates"/> entries suffice.</param>
    /// <param name="candidateCount">The number of candidates written, whether or not a triple was selected.</param>
    /// <returns>True when at least three mutually consistent finder patterns were found.</returns>
    public static bool TryFind(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> patterns, in GreyLevels grey, Span<FinderPattern> candidates, out int candidateCount)
        => TryFindCore(luminance, width, height, threshold, grey, FinderRowKernel.Auto, candidates, out candidateCount, out _, patterns);

    /// <summary>
    /// <see cref="TryFind(ReadOnlySpan{byte}, int, int, byte, Span{FinderPattern}, in GreyLevels, Span{FinderPattern}, out int)"/>, saying whether the list is every row's: false when the stride pass selected the triple and the rows between were never scanned, so each candidate's count is a third of its rows or less.
    /// With <paramref name="scansSkippedRows"/> false the rows between are never scanned, and <paramref name="everyRowScanned"/> is true when the stride pass selects no confirmed triple, so the caller takes the strided list as the whole one.
    /// </summary>
    public static bool TryFind(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> patterns, in GreyLevels grey, Span<FinderPattern> candidates, out int candidateCount, out bool everyRowScanned, bool scansSkippedRows = true)
        => TryFindCore(luminance, width, height, threshold, grey, FinderRowKernel.Auto, candidates, out candidateCount, out everyRowScanned, patterns, scansSkippedRows);

    /// <summary>Reference entry for parity tests: the scalar row walk and the reference cross-check walks. It behaves as <see cref="TryFind(ReadOnlySpan{byte}, int, int, byte, Span{FinderPattern}, in GreyLevels)"/> does.</summary>
    internal static bool TryFindScalar(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> patterns, in GreyLevels grey)
    {
        Span<FinderPattern> candidates = stackalloc FinderPattern[MaxCandidates];
        return TryFindCore(luminance, width, height, threshold, grey, FinderRowKernel.Scalar, candidates, out _, out _, patterns);
    }

    /// <summary>Kernel-selecting entry for parity tests. It behaves as <see cref="TryFind(ReadOnlySpan{byte}, int, int, byte, Span{FinderPattern}, in GreyLevels)"/> does under every kernel.</summary>
    internal static bool TryFindWith(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> patterns, in GreyLevels grey, FinderRowKernel kernel)
    {
        Span<FinderPattern> candidates = stackalloc FinderPattern[MaxCandidates];
        return TryFindCore(luminance, width, height, threshold, grey, kernel, candidates, out _, out _, patterns);
    }

    /// <summary>
    /// Row stride for <see cref="FindCandidates"/>.
    /// The band of rows carrying the 1:1:3:1:1 signature is 3 modules tall only while the symbol is axis-aligned: under rotation the run ratios drift off-centre and the band that survives the cross-checks narrows.
    /// Over module sizes 3-8 px at every rotation its floor is 5 rows, at the 3 px/module bottom of the decode envelope, so a stride of 4 lands in every in-envelope band with a row to spare and 6 does not.
    /// The caller's strideless retry makes detection correct either way. This value decides how often that retry is paid.
    /// </summary>
    internal const int CandidateRowStride = 4;

    /// <summary>
    /// Collects every cross-checked finder pattern candidate, without the three-pattern selection.
    /// Used by the Micro QR and rMQR image decoders, where a symbol carries a single finder pattern.
    /// </summary>
    /// <remarks>
    /// Strided like <see cref="TryFind(ReadOnlySpan{byte}, int, int, byte, Span{FinderPattern}, in GreyLevels)"/>, but with no fallback of its own: this scan has only a flat candidate list, and every signal available inside it is a statement about the image rather than about the symbol being looked for.
    /// A confirmation test (any candidate seen on two or more rows) reads like a per-symbol signal but is not one. A second QR code, a printed logo, or salt-and-pepper noise confirms by itself and would suppress the pass the real symbol needed.
    /// The only question that distinguishes them is "did anything actually decode", which only the caller can answer, so the widening lives there: the image decoders run this scan first and re-run <see cref="FindCandidatesFullSweep"/> when nothing decoded, a read too long for the destination counting as decoded.
    /// </remarks>
    /// <param name="luminance">Grayscale pixels, row-major, width × height bytes.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="threshold">Binarization threshold: a pixel is dark when luminance &lt; threshold.</param>
    /// <param name="candidates">Receives merged candidates. <see cref="MaxFinderCandidates"/> entries suffice.</param>
    /// <param name="grey">Grey levels for re-measuring a near miss. <c>default</c> measures whole pixels only.</param>
    /// <returns>The number of candidates written.</returns>
    internal static int FindCandidates(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> candidates, in GreyLevels grey)
        => FindCandidatesCore(luminance, width, height, threshold, grey, candidates, CandidateRowStride, FinderRowKernel.Auto);

    /// <summary>
    /// Every row, no stride.
    /// The widening step of <see cref="FindCandidates"/>. The image decoders re-run the scan through this entry when the strided pass produced nothing that decoded, so on an image of one symbol the detection envelope is never narrower than a full sweep's. It does not run after a read too long for the destination.
    /// </summary>
    /// <param name="luminance">Grayscale pixels, row-major, width × height bytes.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="threshold">Binarization threshold: a pixel is dark when luminance &lt; threshold.</param>
    /// <param name="candidates">Receives merged candidates. <see cref="MaxFinderCandidates"/> entries suffice.</param>
    /// <param name="grey">Grey levels for re-measuring a near miss. <c>default</c> measures whole pixels only.</param>
    /// <returns>The number of candidates written.</returns>
    internal static int FindCandidatesFullSweep(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> candidates, in GreyLevels grey)
        => FindCandidatesCore(luminance, width, height, threshold, grey, candidates, stride: 1, FinderRowKernel.Auto);

    /// <summary>The hits of one strided row that <see cref="FindCandidatesStridedAndFullSweep(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, out int, FinderPatternFinder.KeptRows)"/> and <see cref="FindCandidatesKeepingRowHits(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, Span{int}, int, FinderPatternFinder.KeptRows)"/> gather before merging them.</summary>
    internal const int RowHitCapacity = 64;

    /// <summary>
    /// <see cref="FindCandidates"/> and <see cref="FindCandidatesFullSweep"/> in one pass over the rows, each list bit for bit as its scan alone leaves it.
    /// </summary>
    /// <remarks>
    /// The strided rows are rows of the sweep, and a row's hits do not depend on the list they go to. So a strided row is scanned once, its hits gathered in a list of their own, and each hit is merged into both lists in the order found.
    /// The gathering list merges and fills as any list does, so its entries are the row's hits only while each counts one hit and the list has room. A row where they are not is scanned again into each list.
    /// </remarks>
    internal static void FindCandidatesStridedAndFullSweep(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> strided, out int stridedCount, Span<FinderPattern> swept, out int sweptCount)
        => FindCandidatesStridedAndFullSweep(luminance, width, height, threshold, grey, strided, out stridedCount, swept, out sweptCount, given: default);

    /// <summary>
    /// <see cref="FindCandidatesStridedAndFullSweep(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, out int)"/> with the rows another scan of this image kept (<paramref name="given"/>) merged from its hits instead of scanned, whatever stride reached them.
    /// </summary>
    internal static void FindCandidatesStridedAndFullSweep(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> strided, out int stridedCount, Span<FinderPattern> swept, out int sweptCount, KeptRows given)
    {
        stridedCount = 0;
        sweptCount = 0;
        Span<FinderPattern> rowHits = stackalloc FinderPattern[RowHitCapacity];
        var givenRows = given.Read();
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            for (var y = 0; y < height; y++)
            {
                if (givenRows.TryRow(y, out var givenHits))
                {
                    var stridedRow = y % CandidateRowStride == 0;
                    foreach (var hit in givenHits)
                    {
                        if (stridedRow)
                            MergeHit(strided, ref stridedCount, hit.X, hit.Y, hit.ModuleSize);
                        MergeHit(swept, ref sweptCount, hit.X, hit.Y, hit.ModuleSize);
                    }
                    continue;
                }

                if (y % CandidateRowStride != 0)
                {
                    ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, swept, ref sweptCount);
                    continue;
                }

                var hits = 0;
                ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, rowHits, ref hits);
                var oneHitEach = hits < rowHits.Length;
                for (var i = 0; i < hits && oneHitEach; i++)
                    oneHitEach = rowHits[i].Count == 1;
                if (!oneHitEach)
                {
                    ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, strided, ref stridedCount);
                    ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, swept, ref sweptCount);
                    continue;
                }

                foreach (var hit in rowHits.Slice(0, hits))
                {
                    MergeHit(strided, ref stridedCount, hit.X, hit.Y, hit.ModuleSize);
                    MergeHit(swept, ref sweptCount, hit.X, hit.Y, hit.ModuleSize);
                }
            }
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>The rows <see cref="FindCandidates"/> scans in an image <paramref name="height"/> rows tall: the room <see cref="FindCandidatesKeepingRowHits(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, Span{int})"/> needs for its row ends.</summary>
    internal static int StridedRowCount(int height) => StridedRowCount(height, CandidateRowStride);

    /// <summary>The rows a scan at <paramref name="stride"/> visits in an image <paramref name="height"/> rows tall.</summary>
    internal static int StridedRowCount(int height, int stride) => (height + stride - 1) / stride;

    /// <summary>
    /// <see cref="FindCandidates"/>, with each strided row's hits kept for <see cref="FindCandidatesFullSweepReplaying(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, ReadOnlySpan{FinderPattern}, ReadOnlySpan{int})"/>, so the sweep that may follow need not scan those rows again.
    /// </summary>
    /// <remarks>
    /// The strided rows are rows of the sweep, and a row's hits do not depend on the list they go to. So a strided row is scanned once, its hits gathered in the next slice of <paramref name="kept"/>, and each hit is merged into <paramref name="strided"/> in the order found. <paramref name="rowEnds"/>, room for <see cref="StridedRowCount(int)"/>, takes the end of each row's hits.
    /// The gathering slice merges and fills as any list does, so its entries are the row's hits only while each counts one hit and the slice has room. A row where they are not is scanned into <paramref name="strided"/> and its end set to -1, for the sweep to scan it again.
    /// So is every row once fewer than <see cref="RowHitCapacity"/> entries of <paramref name="kept"/> are left: a slice that small can fill on a row that a full one keeps, and that row would be scanned three times.
    /// </remarks>
    internal static void FindCandidatesKeepingRowHits(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> strided, out int stridedCount, Span<FinderPattern> kept, Span<int> rowEnds)
        => FindCandidatesKeepingRowHits(luminance, width, height, threshold, grey, strided, out stridedCount, kept, rowEnds, CandidateRowStride, given: default);

    /// <summary>
    /// <see cref="FindCandidatesKeepingRowHits(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, Span{int})"/> at <paramref name="stride"/>, a list bit for bit that of <see cref="FindCandidatesCore"/> at that stride, with the rows another scan of this image kept (<paramref name="given"/>) merged from its hits instead of scanned.
    /// </summary>
    /// <remarks>
    /// A row taken from <paramref name="given"/> is not kept here again, its end set to -1: the sweep that replays both asks it for the row.
    /// <paramref name="rowEnds"/> needs room for <see cref="StridedRowCount(int, int)"/>.
    /// </remarks>
    internal static void FindCandidatesKeepingRowHits(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> strided, out int stridedCount, Span<FinderPattern> kept, Span<int> rowEnds, int stride, KeptRows given)
    {
        stridedCount = 0;
        var keptCount = 0;
        var givenRows = given.Read();
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            for (var y = 0; y < height; y += stride)
            {
                if (givenRows.TryRow(y, out var givenHits))
                {
                    foreach (var hit in givenHits)
                        MergeHit(strided, ref stridedCount, hit.X, hit.Y, hit.ModuleSize);
                    rowEnds[y / stride] = -1;
                    continue;
                }

                var hits = 0;
                var oneHitEach = false;
                var rowHits = default(Span<FinderPattern>);
                if (kept.Length - keptCount >= RowHitCapacity)
                {
                    rowHits = kept.Slice(keptCount, RowHitCapacity);
                    ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, rowHits, ref hits);
                    oneHitEach = hits < rowHits.Length;
                    for (var i = 0; i < hits && oneHitEach; i++)
                        oneHitEach = rowHits[i].Count == 1;
                }
                if (!oneHitEach)
                {
                    ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, strided, ref stridedCount);
                    rowEnds[y / stride] = -1;
                    continue;
                }

                foreach (var hit in rowHits.Slice(0, hits))
                    MergeHit(strided, ref stridedCount, hit.X, hit.Y, hit.ModuleSize);
                keptCount += hits;
                rowEnds[y / stride] = keptCount;
            }
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>
    /// <see cref="FindCandidatesFullSweep"/> after <see cref="FindCandidatesKeepingRowHits(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, Span{int})"/>: a strided row's kept hits are merged where its scan would merge them, and only a marked strided row is scanned again.
    /// </summary>
    /// <returns>The number of candidates written, bit for bit those of <see cref="FindCandidatesFullSweep"/>.</returns>
    internal static int FindCandidatesFullSweepReplaying(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> swept, ReadOnlySpan<FinderPattern> kept, ReadOnlySpan<int> rowEnds)
        => FindCandidatesFullSweepReplaying(luminance, width, height, threshold, grey, swept, new KeptRows(kept, rowEnds, CandidateRowStride), given: default);

    /// <summary>
    /// <see cref="FindCandidatesFullSweep"/> replaying the rows two scans kept, the caller's <paramref name="own"/> and another scan's <paramref name="given"/>, each merged where the sweep would merge its scan of the row. Only a row neither kept is scanned.
    /// </summary>
    /// <returns>The number of candidates written, bit for bit those of <see cref="FindCandidatesFullSweep"/>.</returns>
    internal static int FindCandidatesFullSweepReplaying(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> swept, KeptRows own, KeptRows given)
    {
        var sweptCount = 0;
        var ownRows = own.Read();
        var givenRows = given.Read();
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            for (var y = 0; y < height; y++)
            {
                if (ownRows.TryRow(y, out var hits) || givenRows.TryRow(y, out hits))
                {
                    foreach (var hit in hits)
                        MergeHit(swept, ref sweptCount, hit.X, hit.Y, hit.ModuleSize);
                    continue;
                }
                ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, swept, ref sweptCount);
            }
            return sweptCount;
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>
    /// <see cref="FindCandidates"/>, setting in <paramref name="hitRows"/> the bit of each strided row that gave a hit and keeping those hits in <paramref name="kept"/>, for <see cref="FindCandidatesFullSweepSkipping"/> to scan none of those rows again.
    /// </summary>
    /// <remarks>
    /// Strided row i is bit i % 64 of word i / 64, and the caller clears them. A row past the words is not marked, and the sweep scans it again.
    /// Each marked row takes the next entry of <paramref name="keptPerRow"/>, the number of its hits kept, 0 when they are not: they merged or filled their gathering slice, or fewer than <see cref="RowHitCapacity"/> entries of <paramref name="kept"/> were left (<see cref="FindCandidatesKeepingRowHits(ReadOnlySpan{byte}, int, int, byte, in GreyLevels, Span{FinderPattern}, out int, Span{FinderPattern}, Span{int})"/>).
    /// <paramref name="keptRows"/> is the number of entries written. The sweep scans a marked row again when its entry is 0 or past them.
    /// Only the rows with hits take room here, so the room needed follows the finders in the image and not its height.
    /// </remarks>
    internal static int FindCandidatesMarkingRows(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> candidates, in GreyLevels grey, Span<ulong> hitRows, Span<FinderPattern> kept, Span<byte> keptPerRow, out int keptRows)
    {
        keptRows = 0;
        var keptCount = 0;
        var candidateCount = 0;
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            for (int y = 0, row = 0; y < height; y += CandidateRowStride, row++)
            {
                var marked = row >> 6 < hitRows.Length;
                var hits = 0;
                if (marked && keptRows < keptPerRow.Length && kept.Length - keptCount >= RowHitCapacity)
                {
                    var rowHits = kept.Slice(keptCount, RowHitCapacity);
                    if (!ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, rowHits, ref hits))
                        continue;
                    var oneHitEach = hits < rowHits.Length;
                    for (var i = 0; i < hits && oneHitEach; i++)
                        oneHitEach = rowHits[i].Count == 1;
                    if (oneHitEach)
                    {
                        foreach (var hit in rowHits.Slice(0, hits))
                            MergeHit(candidates, ref candidateCount, hit.X, hit.Y, hit.ModuleSize);
                        hitRows[row >> 6] |= 1ul << (row & 63);
                        keptPerRow[keptRows++] = (byte)hits;
                        keptCount += hits;
                        continue;
                    }
                }

                if (ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, candidates, ref candidateCount) && marked)
                {
                    hitRows[row >> 6] |= 1ul << (row & 63);
                    if (keptRows < keptPerRow.Length)
                        keptPerRow[keptRows++] = 0;
                }
            }
            return candidateCount;
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>
    /// <see cref="FindCandidatesFullSweep"/> without the strided rows <see cref="FindCandidatesMarkingRows"/> has already scanned: a row's hits do not depend on the list they go to, so a row that gave none gives the sweep none either, and the hits kept of another are merged where its scan would merge them.
    /// </summary>
    /// <returns>The number of candidates written, bit for bit those of <see cref="FindCandidatesFullSweep"/>.</returns>
    internal static int FindCandidatesFullSweepSkipping(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> candidates, in GreyLevels grey, ReadOnlySpan<ulong> hitRows, ReadOnlySpan<FinderPattern> kept, ReadOnlySpan<byte> keptPerRow)
    {
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            var candidateCount = 0;
            var keptRow = 0;
            var keptStart = 0;
            for (var y = 0; y < height; y++)
            {
                if (y % CandidateRowStride == 0)
                {
                    var row = y / CandidateRowStride;
                    if (row >> 6 < hitRows.Length)
                    {
                        if ((hitRows[row >> 6] >> (row & 63) & 1) == 0)
                            continue;
                        var hits = keptRow < keptPerRow.Length ? keptPerRow[keptRow++] : 0;
                        if (hits != 0)
                        {
                            foreach (var hit in kept.Slice(keptStart, hits))
                                MergeHit(candidates, ref candidateCount, hit.X, hit.Y, hit.ModuleSize);
                            keptStart += hits;
                            continue;
                        }
                    }
                }
                ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, candidates, ref candidateCount);
            }
            return candidateCount;
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>Stride- and kernel-selecting entry for parity tests.</summary>
    internal static int FindCandidatesWith(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, Span<FinderPattern> candidates, in GreyLevels grey, int stride, FinderRowKernel kernel, Span<ulong> hitRows = default)
        => FindCandidatesCore(luminance, width, height, threshold, grey, candidates, stride, kernel, hitRows);

    private static int FindCandidatesCore(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> candidates, int stride, FinderRowKernel kernel, Span<ulong> hitRows = default)
    {
        var rentedEdges = RentEdgeBuffer(kernel, width);
        try
        {
            var candidateCount = 0;
            for (int y = 0, row = 0; y < height; y += stride, row++)
            {
                if (ScanRow(luminance, width, height, threshold, grey, y, kernel, rentedEdges, candidates, ref candidateCount) && row >> 6 < hitRows.Length)
                    hitRows[row >> 6] |= 1ul << (row & 63);
            }
            return candidateCount;
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>Capacity to provide for <see cref="FindCandidates"/>'s candidate buffer.</summary>
    internal const int MaxFinderCandidates = MaxCandidates;

    /// <summary>
    /// The order the Micro QR and rMQR scans decode their candidates in: most confirmed first, since repeated row hits separate
    /// real finder patterns from data-area false positives, and a tie in the order the scan found them.
    /// </summary>
    internal static void RankByConfirmation(Span<FinderPattern> candidates)
    {
        // Insertion sort: it keeps ties in the order found, which Span.Sort does not promise, and netstandard2.0 has no Span.Sort
        for (var i = 1; i < candidates.Length; i++)
        {
            var current = candidates[i];
            var j = i - 1;
            while (j >= 0 && candidates[j].Count < current.Count)
            {
                candidates[j + 1] = candidates[j];
                j--;
            }
            candidates[j + 1] = current;
        }
    }

    /// <summary>
    /// Whether a candidate at the same position with the same module size is in the list: a decoder reads those three and nothing else of a candidate (the count only ranks it).
    /// </summary>
    internal static bool ContainsCandidate(ReadOnlySpan<FinderPattern> candidates, in FinderPattern candidate)
    {
        foreach (var other in candidates)
        {
            if (other.X == candidate.X && other.Y == candidate.Y && other.ModuleSize == candidate.ModuleSize)
                return true;
        }
        return false;
    }

    private static bool TryFindCore(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, FinderRowKernel kernel, Span<FinderPattern> candidates, out int candidateCount, out bool everyRowScanned, Span<FinderPattern> patterns, bool scansSkippedRows = true)
    {
        // One rental a search, not a row: the edge-list kernel's buffer
        var rentedEdges = RentEdgeBuffer(kernel, width);
        try
        {
            return TryFindRows(luminance, width, height, threshold, grey, kernel, rentedEdges, candidates.Slice(0, MaxCandidates), out candidateCount, out everyRowScanned, patterns, scansSkippedRows);
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>
    /// The row stride of the strided scan: a v40 symbol filling the frame has module size height/177, its 3-module centre band is 3·height/177 px tall, and a stride of a quarter of that hits it 4 times or more (2 when the symbol occupies half the frame), enough for the count-based confirmation in <see cref="TrySelectBestThree(Span{FinderPattern}, Span{FinderPattern})"/>.
    /// Smaller strides than 3 do not pay for themselves.
    /// </summary>
    internal static int RowStride(int height) => Math.Max(3, 3 * height / (4 * MaxSymbolModules));

    /// <summary>
    /// Whether the strided scan could not have confirmed the triple's finders: a finder's 3-module centre band shorter than two strides is crossed once or not at all, so a triple of such candidates was selected on counts that say nothing, and the rows between deserve a scan before it is believed.
    /// A candidate under <see cref="FinderFloorPixels"/> is taken at the floor: smaller than any finder the scan reads, it is noise, and noise at the smallest stride would otherwise be undersampled on every pass.
    /// </summary>
    internal static bool IsUndersampled(ReadOnlySpan<FinderPattern> triple, int height)
    {
        var smallest = Math.Max(FinderFloorPixels, Math.Min(triple[0].ModuleSize, Math.Min(triple[1].ModuleSize, triple[2].ModuleSize)));
        return 3f * smallest < 2f * RowStride(height);
    }

    /// <summary>The module size under which no finder reads, in pixels: at the smallest stride of 3 a band at the floor is exactly two strides, so an image under 944 px tall is never undersampled.</summary>
    private const float FinderFloorPixels = 2f;

    /// <summary>
    /// Scans the rows the strided scan skipped, merging into its candidates, and selects the best three from the completed list: what <see cref="TryFind(ReadOnlySpan{byte}, int, int, byte, Span{FinderPattern}, in GreyLevels, Span{FinderPattern}, out int, out bool, bool)"/> does when it finds no triple, for a caller whose strided triple failed.
    /// </summary>
    public static bool TryFindSkippedRows(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, Span<FinderPattern> candidates, ref int candidateCount, Span<FinderPattern> patterns)
    {
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            ScanSkippedRows(luminance, width, height, threshold, grey, FinderRowKernel.Auto, rentedEdges, candidates.Slice(0, MaxCandidates), ref candidateCount);
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
        Span<FinderPattern> scratch = stackalloc FinderPattern[MaxCandidates];
        candidates.Slice(0, candidateCount).CopyTo(scratch);
        return TrySelectBestThree(scratch.Slice(0, candidateCount), patterns);
    }

    /// <summary>The rows the stride skipped, in order: with the strided rows they are exactly the rows of a full scan.</summary>
    private static void ScanSkippedRows(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, FinderRowKernel kernel, Span<short> edges, Span<FinderPattern> candidates, ref int candidateCount)
    {
        var stride = RowStride(height);
        for (var baseY = 0; baseY < height; baseY += stride)
        {
            var limit = Math.Min(baseY + stride, height);
            for (var y = baseY + 1; y < limit; y++)
            {
                ScanRow(luminance, width, height, threshold, grey, y, kernel, edges, candidates, ref candidateCount);
            }
        }
    }

    private static bool TryFindRows(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, FinderRowKernel kernel, Span<short> edges, Span<FinderPattern> candidates, out int candidateCount, out bool everyRowScanned, Span<FinderPattern> patterns, bool scansSkippedRows)
    {
        everyRowScanned = true;
        var stride = RowStride(height);

        candidateCount = 0;

        for (var y = 0; y < height; y += stride)
        {
            ScanRow(luminance, width, height, threshold, grey, y, kernel, edges, candidates, ref candidateCount);
        }

        // Every selection runs on a copy: TrySelectBestThree compacts and sorts in place, and the list has to stay intact for the rescan and for the caller's triples after this one
        Span<FinderPattern> scratch = stackalloc FinderPattern[MaxCandidates];
        candidates.Slice(0, candidateCount).CopyTo(scratch);
        // A stride can hit a real finder's band once while a false candidate is confirmed, so a poor triple with candidates left out is not an answer yet.
        var strideSelected = TrySelectBestThree(scratch.Slice(0, candidateCount), patterns, out var unconfirmedLeftOut);
        if (strideSelected && !unconfirmedLeftOut)
        {
            everyRowScanned = false;
            return true;
        }
        if (!scansSkippedRows)
            return strideSelected;

        // Only the rows the stride pass skipped, keeping its candidates: one full sweep in total, so the stride loses no symbol a full scan finds.
        ScanSkippedRows(luminance, width, height, threshold, grey, kernel, edges, candidates, ref candidateCount);

        if (strideSelected)
        {
            // A keystoned real triple scores poorly too, and the rows that confirm its finders confirm false candidates inside the symbol with them, over less of their height. The sweep's triple has to be confirmed over as much.
            var strideHeight = ConfirmedHeight(candidates.Slice(0, candidateCount), patterns);
            Span<FinderPattern> swept = stackalloc FinderPattern[3];
            candidates.Slice(0, candidateCount).CopyTo(scratch);
            if (TrySelectBestThree(scratch.Slice(0, candidateCount), swept)
                && ConfirmedHeight(swept, swept) >= strideHeight)
            {
                swept.CopyTo(patterns);
            }
            return true;
        }

        candidates.Slice(0, candidateCount).CopyTo(scratch);
        return TrySelectBestThree(scratch.Slice(0, candidateCount), patterns);
    }

    /// <summary>
    /// Height the full sweep confirmed a triple over, in modules: each pattern's rows are read from the swept candidate it merged into.
    /// In modules because a false candidate of twice the module size is confirmed on as many rows as a real finder.
    /// </summary>
    private static float ConfirmedHeight(ReadOnlySpan<FinderPattern> candidates, ReadOnlySpan<FinderPattern> triple)
    {
        var modules = 0f;
        for (var t = 0; t < 3; t++)
        {
            for (var i = 0; i < candidates.Length; i++)
            {
                if (Math.Abs(candidates[i].X - triple[t].X) <= candidates[i].ModuleSize && Math.Abs(candidates[i].Y - triple[t].Y) <= candidates[i].ModuleSize)
                {
                    modules += candidates[i].Count / candidates[i].ModuleSize;
                    break;
                }
            }
        }
        return modules;
    }

    /// <summary>Merges the hits of row <paramref name="y"/> into the candidates. True when it gave one.</summary>
    private static bool ScanRow(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, int y, FinderRowKernel kernel, Span<short> edges, Span<FinderPattern> candidates, ref int candidateCount)
    {
        // A buffer means the search chose an edge-list kernel for this width
        if (!edges.IsEmpty)
        {
#if NET8_0_OR_GREATER
            if (TakesVectorEdges(kernel))
            {
                return ScanRowEdges(luminance, width, height, threshold, grey, y, edges, candidates, ref candidateCount);
            }
#endif
            return ScanRowEdgesScalar(luminance, width, height, threshold, grey, y, edges, candidates, ref candidateCount);
        }

#if NET8_0_OR_GREATER
        // Vector256 acceleration implies Vector128, so one gate covers x64, ARM64 and WASM SIMD.
        if (kernel != FinderRowKernel.Scalar && Vector128.IsHardwareAccelerated && width >= 16)
        {
            return ScanRowMask(luminance, width, height, threshold, grey, y, candidates, ref candidateCount);
        }
#endif
        return ScanRowScalar(luminance, width, height, threshold, grey, y, referenceWalk: kernel == FinderRowKernel.Scalar, candidates, ref candidateCount);
    }

    private static bool ScanRowScalar(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, int y, bool referenceWalk, Span<FinderPattern> candidates, ref int candidateCount)
    {
        Span<int> runs = stackalloc int[5];
        var row = luminance.Slice(y * width, width);
        var runIndex = 0;
        var currentDark = false;
        var hit = false;

        for (var x = 0; x < width; x++)
        {
            var dark = row[x] < threshold;
            if (x == 0)
            {
                currentDark = dark;
                runs[0] = 1;
                runIndex = 0;
                // A pattern window must start with a dark run
                if (!dark)
                    runIndex = -1;
                continue;
            }

            if (dark == currentDark)
            {
                if (runIndex >= 0)
                    runs[runIndex]++;
                continue;
            }

            // Color flipped: advance the run window
            currentDark = dark;
            if (runIndex < 0)
            {
                // Waiting for the first dark run
                if (dark)
                {
                    runIndex = 0;
                    runs[0] = 1;
                }
                continue;
            }

            if (runIndex < 4)
            {
                runIndex++;
                runs[runIndex] = 1;
                continue;
            }

            // The window is full and its fifth run, a dark one, has just ended
            if (IsFinderRatio(runs) || IsFinderRatioByCoverage(luminance, width, height, grey, runs, x, y, 1, 0) || IsRepeatedNearFinderRatio(luminance, width, height, threshold, runs[0], runs[1], runs[2], runs[3], runs[4], x, y))
            {
                hit |= TryAddCandidate(luminance, width, height, threshold, grey, runs, x, y, referenceWalk, candidates, ref candidateCount);
            }

            // Shift out the oldest dark/light pair. The window still starts with a dark run, and the incoming light run continues at index 3.
            runs[0] = runs[2];
            runs[1] = runs[3];
            runs[2] = runs[4];
            runs[3] = 1;
            runs[4] = 0;
            runIndex = 3;
        }

        // End of row: evaluate a complete trailing window
        if (runIndex == 4 && (IsFinderRatio(runs) || IsFinderRatioByCoverage(luminance, width, height, grey, runs, width, y, 1, 0) || IsRepeatedNearFinderRatio(luminance, width, height, threshold, runs[0], runs[1], runs[2], runs[3], runs[4], width, y)))
        {
            hit |= TryAddCandidate(luminance, width, height, threshold, grey, runs, width, y, referenceWalk, candidates, ref candidateCount);
        }
        return hit;
    }

    /// <summary>Int-argument twin of the span <see cref="IsFinderRatio(ReadOnlySpan{int})"/> with identical float math.</summary>
    private static bool IsFinderRatio(int r0, int r1, int r2, int r3, int r4)
    {
        // Runs from the mask walk are never zero, since a gap between two dark runs is at least one light pixel. The total check mirrors the span version.
        var total = r0 + r1 + r2 + r3 + r4;
        if (total < 7)
            return false;

        var moduleSize = total / 7f;
        var maxVariance = moduleSize / 2f;
        return Math.Abs(moduleSize - r0) < maxVariance
            && Math.Abs(moduleSize - r1) < maxVariance
            && Math.Abs(3f * moduleSize - r2) < 3f * maxVariance
            && Math.Abs(moduleSize - r3) < maxVariance
            && Math.Abs(moduleSize - r4) < maxVariance;
    }

    /// <summary>
    /// Checks the 1:1:3:1:1 ratio with 50% per-module tolerance.
    /// </summary>
    internal static bool IsFinderRatio(ReadOnlySpan<int> runs)
    {
        var total = 0;
        for (var i = 0; i < 5; i++)
        {
            if (runs[i] == 0)
                return false;
            total += runs[i];
        }
        if (total < 7)
            return false;

        var moduleSize = total / 7f;
        var maxVariance = moduleSize / 2f;
        return Math.Abs(moduleSize - runs[0]) < maxVariance
            && Math.Abs(moduleSize - runs[1]) < maxVariance
            && Math.Abs(3f * moduleSize - runs[2]) < 3f * maxVariance
            && Math.Abs(moduleSize - runs[3]) < maxVariance
            && Math.Abs(moduleSize - runs[4]) < maxVariance;
    }

    /// <summary>
    /// The tolerance a near miss is held to, the largest whole seventh below 1.5 px: an edge pixel on the wrong side of the threshold moves a run by one.
    /// </summary>
    private const int NearMissSevenths = 10;

    /// <summary>
    /// The centre run gets the same budget, not three times it. The tolerance is an absolute number of pixels, because it stands for edge pixels landing on the wrong side of the threshold, and a run has two edges however many modules wide it is.
    /// Scaling it by the run's width, as the strict check scales its own per-module tolerance, would admit a window whose centre is nothing like three modules: a 1:1:1:1:1 run is then a near miss, and the diagonal cross-check exists to refuse exactly that.
    /// </summary>
    private const int NearMissCentreSevenths = NearMissSevenths;

    /// <summary>
    /// Runs within 1.5 px of the 1:1:3:1:1 ratio on every one of the five, asked only of runs that failed the half-module check.
    /// From about 2.9 px/module half a module is the wider of the two tolerances, so nothing that failed is near: this reaches low densities only.
    /// </summary>
    internal static bool IsNearFinderRatio(int r0, int r1, int r2, int r3, int r4)
    {
        var total = r0 + r1 + r2 + r3 + r4;
        if (total < 7)
            return false;

        // In sevenths of a pixel, against a module size of total/7: |total − 7r| <= 10, the same budget on every run.
        // Written as an unsigned range test because Math.Abs(int) has to branch for int.MinValue, and this runs on every window.
        return (uint)(total - 7 * r0 + NearMissSevenths) <= 2 * NearMissSevenths
            && (uint)(total - 7 * r1 + NearMissSevenths) <= 2 * NearMissSevenths
            && (uint)(3 * total - 7 * r2 + NearMissCentreSevenths) <= 2 * NearMissCentreSevenths
            && (uint)(total - 7 * r3 + NearMissSevenths) <= 2 * NearMissSevenths
            && (uint)(total - 7 * r4 + NearMissSevenths) <= 2 * NearMissSevenths;
    }

    /// <summary>
    /// The 1:1:3:1:1 check on the distances between edges of the same polarity, for a line whose dark runs are all longer, or all shorter, than their modules by one amount: ink spread, a thin print, a blurred ring cut off-centre by the threshold.
    /// The shift's sign comes out +1 when the dark runs are the shorter, -1 when they are the longer, 0 when neither.
    /// </summary>
    /// <remarks>
    /// Moving every dark edge outward by d lengthens each dark run by 2d and shortens each light run by as much, and leaves unchanged the distance from each edge to the next of its own polarity: 2, 4, 4 and 2 modules across a finder.
    /// Each distance is held to half a module, the ratio's margin between the right number of modules and a wrong one. The fitted shift is held to under half a module a run, past which a ring is less than half its width.
    /// Under 2 px a module half a module is under a pixel, which whole-pixel runs cannot tell from their own rounding.
    /// </remarks>
    internal static bool IsFinderRatioByLikeEdges(int r0, int r1, int r2, int r3, int r4, out int shiftSign)
    {
        shiftSign = 0;
        if (r0 <= 0 || r1 <= 0 || r2 <= 0 || r3 <= 0 || r4 <= 0)
            return false;

        // Twelve modules: the four distances between like edges
        var twelve = r0 + 2 * (r1 + r2 + r3) + r4;
        if (twelve < LikeEdgeMinTwelveModules)
            return false;

        // |24·distance − n·twelve| < twelve is |distance − n modules| < half a module, n = 2, 4, 4, 2
        if (Math.Abs(24 * (r0 + r1) - 4 * twelve) >= twelve
            || Math.Abs(24 * (r1 + r2) - 8 * twelve) >= twelve
            || Math.Abs(24 * (r2 + r3) - 8 * twelve) >= twelve
            || Math.Abs(24 * (r3 + r4) - 4 * twelve) >= twelve)
        {
            return false;
        }

        // The least-squares shift given the module, (light − dark + 3 modules) / 5 a run, against half a module, both times 120
        var shift = LikeEdgeShift(r0, r1, r2, r3, r4, twelve);
        if (Math.Abs(shift) >= 5 * twelve)
            return false;
        shiftSign = Math.Sign(shift);
        return true;
    }

    /// <summary>Twelve modules of 2 px.</summary>
    internal const int LikeEdgeMinTwelveModules = 24;

    /// <summary>A cross-check line taken by <see cref="IsFinderRatioByLikeEdges"/> when its shift has the sign of the row's, or either has none: a spread or a thin print moves every edge of one finder the same way.</summary>
    internal static bool IsLikeEdgeLine(int r0, int r1, int r2, int r3, int r4, int rowShiftSign)
        => IsFinderRatioByLikeEdges(r0, r1, r2, r3, r4, out var shiftSign) && shiftSign * rowShiftSign >= 0;

    /// <summary>The sign of the shift <see cref="IsFinderRatioByLikeEdges"/> fits, for runs whatever check took them.</summary>
    internal static int LikeEdgeShiftSign(ReadOnlySpan<int> runs)
        => Math.Sign(LikeEdgeShift(runs[0], runs[1], runs[2], runs[3], runs[4], runs[0] + 2 * (runs[1] + runs[2] + runs[3]) + runs[4]));

    private static int LikeEdgeShift(int r0, int r1, int r2, int r3, int r4, int twelve)
        => 24 * (r1 + r3 - r0 - r2 - r4) + 6 * twelve;

    /// <summary>
    /// The 1:1:3:1:1 check on runs measured from grey levels, for a window whose whole-pixel runs are a near miss.
    /// The window ends just before pixel (<paramref name="endX"/>, <paramref name="endY"/>) and runs back along (<paramref name="stepX"/>, <paramref name="stepY"/>).
    /// </summary>
    /// <remarks>
    /// Each edge moves from its pixel boundary by the coverage of the two pixels beside it, which is exact for an edge a box filter drew.
    /// The tolerance stays the strict one, so a window of whole pixels measures the same here and is refused again.
    /// </remarks>
    private static bool IsFinderRatioByCoverage(ReadOnlySpan<byte> luminance, int width, int height, in GreyLevels grey, ReadOnlySpan<int> runs, int endX, int endY, int stepX, int stepY)
        => grey.IsEnabled
            && runs[0] != 0 && runs[1] != 0 && runs[3] != 0 && runs[4] != 0
            && IsNearFinderRatio(runs[0], runs[1], runs[2], runs[3], runs[4])
            && IsFinderRatioByCoverage(luminance, width, height, grey, runs[0], runs[1], runs[2], runs[3], runs[4], endX, endY, stepX, stepY);

    /// <summary>The measurement itself, for runs already known to be a near miss.</summary>
    private static bool IsFinderRatioByCoverage(ReadOnlySpan<byte> luminance, int width, int height, in GreyLevels grey, int r0, int r1, int r2, int r3, int r4, int endX, int endY, int stepX, int stepY)
    {
        var total = r0 + r1 + r2 + r3 + r4;

        // Outer edges first: they give the module size every run is held to
        var b1 = r0;
        var b2 = b1 + r1;
        var b3 = b2 + r2;
        var b4 = b3 + r3;
        var e0 = Edge(luminance, width, height, grey, endX, endY, stepX, stepY, total, 0, rising: true);
        var e5 = Edge(luminance, width, height, grey, endX, endY, stepX, stepY, total, total, rising: false);
        var moduleSize = (e5 - e0) / 7f;
        var maxVariance = moduleSize / 2f;

        var e1 = Edge(luminance, width, height, grey, endX, endY, stepX, stepY, total, b1, rising: false);
        if (!(Math.Abs(moduleSize - (e1 - e0)) < maxVariance))
            return false;
        var e4 = Edge(luminance, width, height, grey, endX, endY, stepX, stepY, total, b4, rising: true);
        if (!(Math.Abs(moduleSize - (e5 - e4)) < maxVariance))
            return false;
        var e2 = Edge(luminance, width, height, grey, endX, endY, stepX, stepY, total, b2, rising: true);
        if (!(Math.Abs(moduleSize - (e2 - e1)) < maxVariance))
            return false;
        var e3 = Edge(luminance, width, height, grey, endX, endY, stepX, stepY, total, b3, rising: false);
        return Math.Abs(3f * moduleSize - (e3 - e2)) < 3f * maxVariance
            && Math.Abs(moduleSize - (e4 - e3)) < maxVariance;

        // The edge at whole-pixel boundary `boundary` (pixels from the window's start), moved by the coverage of the pixel on each side. Rising is light to dark.
        static float Edge(ReadOnlySpan<byte> luminance, int width, int height, in GreyLevels grey, int endX, int endY, int stepX, int stepY, int total, int boundary, bool rising)
        {
            var back = total - boundary;
            var after = Darkness(luminance, width, height, grey, endX - back * stepX, endY - back * stepY);
            var before = Darkness(luminance, width, height, grey, endX - (back + 1) * stepX, endY - (back + 1) * stepY);
            return rising ? boundary + (1f - after) - before : boundary - (1f - before) + after;
        }

        static float Darkness(ReadOnlySpan<byte> luminance, int width, int height, in GreyLevels grey, int x, int y)
            => x < 0 || y < 0 || x >= width || y >= height ? 0f : grey.Darkness(luminance[y * width + x]);
    }

    /// <summary>
    /// Cross-checks a horizontal hit vertically, then horizontally again, then diagonally, and merges the refined center into the candidate list.
    /// </summary>
    /// <returns>Whether the hit passed the checks.</returns>
    private static bool TryAddCandidate(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, ReadOnlySpan<int> runs, int endX, int y, bool referenceWalk, Span<FinderPattern> candidates, ref int candidateCount)
    {
        var total = runs[0] + runs[1] + runs[2] + runs[3] + runs[4];
        var rowCenterX = RunCentre(endX, runs[2], runs[3], runs[4], width);

        if (!TryCrossCheck(luminance, width, height, threshold, grey, rowCenterX, y, total, LikeEdgeShiftSign(runs), referenceWalk, out var centerX, out var centerY, out var refinedTotal)
            && !TryCrossCheckWholePattern(luminance, width, height, threshold, runs, endX, y, referenceWalk, out centerX, out centerY, out refinedTotal))
        {
            return false;
        }

        MergeHit(candidates, ref candidateCount, centerX, centerY, refinedTotal / 7f);
        return true;
    }

    /// <summary>
    /// A hit into the list: averaged into the first candidate whose centre and module size agree with it, or added while there is room.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void MergeHit(Span<FinderPattern> candidates, ref int candidateCount, float centerX, float centerY, float moduleSize)
    {
        for (var i = 0; i < candidateCount; i++)
        {
            ref var existing = ref candidates[i];
            if (Math.Abs(existing.X - centerX) <= existing.ModuleSize
                && Math.Abs(existing.Y - centerY) <= existing.ModuleSize
                && Math.Abs(existing.ModuleSize - moduleSize) <= existing.ModuleSize / 2f)
            {
                var weight = existing.Count;
                existing.X = (existing.X * weight + centerX) / (weight + 1);
                existing.Y = (existing.Y * weight + centerY) / (weight + 1);
                existing.ModuleSize = (existing.ModuleSize * weight + moduleSize) / (weight + 1);
                existing.Count++;
                return;
            }
        }

        if (candidateCount < candidates.Length)
        {
            candidates[candidateCount++] = new FinderPattern { X = centerX, Y = centerY, ModuleSize = moduleSize, Count = 1 };
        }
    }

    /// <summary>
    /// The ratio along the column, the row again and the falling diagonal, and the rising diagonal too when the column is past the row's own 40 %, any line was read by like edges (<see cref="IsFinderRatioByLikeEdges"/>), or the falling diagonal's centre is short (<see cref="IsDiagonalCentreShort"/>).
    /// </summary>
    /// <remarks>
    /// A line read by like edges takes a shape the ratio refuses, so the finder it belongs to is held to its rings reading in all four directions: texture that passes three lines that way seldom passes the fourth, and a ring is closed all round.
    /// So is a finder whose centre row does not read and a row beside it does. One whose falling diagonal does not read is taken only as a ring drawn without its corners (<see cref="IsRingWithoutCorners"/>).
    /// </remarks>
    private static bool TryCrossCheck(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, float rowCenterX, int y, int total, int rowShiftSign, bool referenceWalk, out float centerX, out float centerY, out int refinedTotal)
    {
        centerX = rowCenterX;
        refinedTotal = 0;
        centerY = CrossCheck(luminance, width, height, threshold, grey, (int)rowCenterX, y, vertical: true, total, rowShiftSign, referenceWalk, out var columnTotal, out var columnByLikeEdges, out var columnCentre, default);
        if (float.IsNaN(centerY))
            return false;

        centerX = CrossCheck(luminance, width, height, threshold, grey, (int)rowCenterX, (int)centerY, vertical: false, total, rowShiftSign, referenceWalk, out refinedTotal, out var rowByLikeEdges, out var rowCentre, default);
        var rowOffCentre = false;
        if (float.IsNaN(centerX))
        {
            // A hole on the centre row is not the ring, so a row a quarter of the centre square above or below is read instead. Not under 4 px a module: there that row is the scanned row's neighbour and reads on texture whenever the scanned row did.
            if (columnCentre < 12)
                return false;
            // A hole leaves the centre row five runs of the row's length. A row that lost them is what data beside a hit looks like, and walking on for it costs every clean symbol.
            if (!IsTotalInWindow(refinedTotal, total, acrossAxes: false))
                return false;
            var offset = columnCentre / 4;
            centerX = CrossCheck(luminance, width, height, threshold, grey, (int)rowCenterX, (int)centerY - offset, vertical: false, total, rowShiftSign, referenceWalk, out refinedTotal, out rowByLikeEdges, out rowCentre, default);
            if (float.IsNaN(centerX))
                centerX = CrossCheck(luminance, width, height, threshold, grey, (int)rowCenterX, (int)centerY + offset, vertical: false, total, rowShiftSign, referenceWalk, out refinedTotal, out rowByLikeEdges, out rowCentre, default);
            if (float.IsNaN(centerX))
                return false;
            rowOffCentre = true;
        }

        if (!CrossCheckDiagonal(luminance, width, height, threshold, grey, (int)centerX, (int)centerY, rowShiftSign, referenceWalk, rising: false, out var diagonalByLikeEdges, out var diagonalCentre, out var diagonalTotal))
            return !rowOffCentre && IsRingWithoutCorners(luminance, width, height, threshold, (int)centerX, (int)centerY, refinedTotal, rowCentre, columnTotal, columnCentre, referenceWalk);

        // A column the row's own 40 % refuses is taken only as the finder a perspective stretches: an affine image of the rings, which every line through the centre crosses 1:1:3:1:1, the other diagonal too
        return (IsTotalInWindow(columnTotal, total, acrossAxes: false)
                && !(columnByLikeEdges || rowByLikeEdges || diagonalByLikeEdges || rowOffCentre)
                && !IsDiagonalCentreShort(diagonalCentre, diagonalTotal, rowCentre, refinedTotal, columnCentre, columnTotal))
            || CrossCheckDiagonal(luminance, width, height, threshold, grey, (int)centerX, (int)centerY, rowShiftSign, referenceWalk, rising: true, out _, out _, out _);
    }

    /// <summary>
    /// A finder whose dark ring is four bars, its corners left out, so that no diagonal crosses it: the rows a module above and below the centre and the columns a module left and right of it, all inside the centre square, each read 1:1:3:1:1 within 40 % of the centre's own row or column.
    /// </summary>
    private static bool IsRingWithoutCorners(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int centerX, int centerY, int rowTotal, int rowCentre, int columnTotal, int columnCentre, bool referenceWalk)
    {
        // On modules of 2 px or more, where a third of the centre is two pixels off its line
        int dx = rowCentre / 3, dy = columnCentre / 3;
        if (dx < 2 || dy < 2)
            return false;
        return ReadsBesideCentre(luminance, width, height, threshold, centerX, centerY - dy, vertical: false, rowTotal, referenceWalk)
            && ReadsBesideCentre(luminance, width, height, threshold, centerX, centerY + dy, vertical: false, rowTotal, referenceWalk)
            && ReadsBesideCentre(luminance, width, height, threshold, centerX - dx, centerY, vertical: true, columnTotal, referenceWalk)
            && ReadsBesideCentre(luminance, width, height, threshold, centerX + dx, centerY, vertical: true, columnTotal, referenceWalk);

        static bool ReadsBesideCentre(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int x, int y, bool vertical, int expectedTotal, bool referenceWalk)
        {
            Span<int> runs = stackalloc int[5];
            var measured = referenceWalk
                ? MeasureAxisRunsReference(luminance, width, height, threshold, x, y, vertical, expectedTotal, runs, out _)
                : MeasureRunsBounded(luminance, width, height, threshold, x, y, vertical ? 0 : 1, vertical ? 1 : 0, expectedTotal, runs, out _);
            // Bounded as the row again is, by its own line's total: the same cross section a module to the side
            return measured
                && IsTotalInWindow(runs[0] + runs[1] + runs[2] + runs[3] + runs[4], expectedTotal, acrossAxes: false)
                && IsFinderRatio(runs);
        }
    }

    /// <summary>Seven modules of 2 px: the shortest row whose centre share <see cref="IsDiagonalCentreShort"/> compares.</summary>
    internal const int DiagonalCentreShareMinRowTotal = 14;

    /// <summary>
    /// The falling diagonal's centre run is a smaller share of its line than four fifths of the share the row's and column's centres are of theirs, on a row of 2 px modules or more.
    /// </summary>
    /// <remarks>
    /// Every line through the centre of concentric squares, or of any affine image of them, crosses the rings in the same proportions, so a finder's centre is the same share of its diagonal as of its row and column.
    /// A pattern whose row and column carry the finder's runs and whose diagonal has a one-module centre (1:1:1:1:1) passes the ratio on that diagonal: equal runs miss its tolerance by a tenth of a module on the centre, and the 45° walk adds the corner pixels beside the centre to it. Its centre share falls under four fifths of the axes' at nearly every scale and offset, so the other diagonal decides.
    /// A thin or thick print shortens or lengthens every line's centre alike, so it leaves the comparison as it is. Under 2 px a module, the like-edge reading's floor too, one pixel is most of the margin between the two shares.
    /// </remarks>
    internal static bool IsDiagonalCentreShort(int diagonalCentre, int diagonalTotal, int rowCentre, int rowTotal, int columnCentre, int columnTotal)
    {
        if (rowTotal < DiagonalCentreShareMinRowTotal)
            return false;

        // diagonalCentre / diagonalTotal < 4/5 · (rowCentre / rowTotal + columnCentre / columnTotal) / 2, multiplied through
        return 5L * diagonalCentre * rowTotal * columnTotal < 2L * diagonalTotal * ((long)rowCentre * columnTotal + (long)columnCentre * rowTotal);
    }

    /// <summary>
    /// The runs a crisp finder leaves under about 1.6 px/module, where each module is 1 or 2 px wide: four single modules and a centre of 3 to 5.
    /// The centre first: on fine noise, where this is asked of every window, few runs are that long.
    /// </summary>
    internal static bool IsSmallCrispFinderRuns(int r0, int r1, int r2, int r3, int r4)
        => (uint)(r2 - 3) <= 2u && (uint)(r0 - 1) <= 1u && (uint)(r1 - 1) <= 1u && (uint)(r3 - 1) <= 1u && (uint)(r4 - 1) <= 1u;

    /// <summary>
    /// A small crisp finder's runs that the row above or below repeats pixel for pixel.
    /// A crisp finder's centre band is three rows or more of the same runs. Noise does not repeat, and the comparison keeps it from reaching the cross-checks.
    /// </summary>
    private static bool IsRepeatedNearFinderRatio(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int r0, int r1, int r2, int r3, int r4, int endX, int y)
    {
        if (!IsSmallCrispFinderRuns(r0, r1, r2, r3, r4))
            return false;

        var start = endX - (r0 + r1 + r2 + r3 + r4);
        return RowRepeats(luminance, width, threshold, start, endX, y, y - 1) || (y + 1 < height && RowRepeats(luminance, width, threshold, start, endX, y, y + 1));

        static bool RowRepeats(ReadOnlySpan<byte> luminance, int width, byte threshold, int start, int end, int y, int otherY)
        {
            if (otherY < 0)
                return false;
            var row = luminance.Slice(y * width, width);
            var other = luminance.Slice(otherY * width, width);
            for (var x = start; x < end; x++)
            {
                if (row[x] < threshold != other[x] < threshold)
                    return false;
            }
            return true;
        }
    }

    /// <summary>
    /// The cross-check for a pattern too small for ratios: near misses on the row and the column, then all 49 modules read through the edges those two lines measured.
    /// </summary>
    /// <remarks>
    /// At 1 to 1.5 px/module a crisp render draws each module 1 or 2 px wide, so a run is up to a whole module off and the half-module tolerance means nothing. The edges themselves are exact, and the pattern they frame either is a finder, module for module, or is not: a stronger test than three ratios, and independent of how wide each module came out.
    /// The column is held to the same window as in the ratio path, so a finder drawn taller than wide is read here too, but the rising diagonal is not asked: the 49 modules include every light-ring module that diagonal crosses, so they already refuse what it would refuse. Asking it anyway refuses no broken ring more, and loses real stretched finders at 1.25 × 1.6-1.75 px, where a whole-pixel walk at 45° crosses module corners.
    /// </remarks>
    private static bool TryCrossCheckWholePattern(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, ReadOnlySpan<int> rowRuns, int endX, int y, bool referenceWalk, out float centerX, out float centerY, out int refinedTotal)
    {
        centerX = centerY = 0f;
        refinedTotal = rowRuns[0] + rowRuns[1] + rowRuns[2] + rowRuns[3] + rowRuns[4];
        if (!IsSmallCrispFinderRuns(rowRuns[0], rowRuns[1], rowRuns[2], rowRuns[3], rowRuns[4]))
            return false;

        var rowCenterX = RunCentre(endX, rowRuns[2], rowRuns[3], rowRuns[4], width);
        Span<int> columnRuns = stackalloc int[5];
        centerY = CrossCheck(luminance, width, height, threshold, default, (int)rowCenterX, y, vertical: true, refinedTotal, rowShiftSign: 0, referenceWalk, out _, out _, out _, columnRuns);
        if (float.IsNaN(centerY))
            return false;

        // The row through the column's centre, so both lines cross the centre square
        Span<int> centerRowRuns = stackalloc int[5];
        centerX = CrossCheck(luminance, width, height, threshold, default, (int)rowCenterX, (int)centerY, vertical: false, refinedTotal, rowShiftSign: 0, referenceWalk, out refinedTotal, out _, out _, centerRowRuns);
        if (float.IsNaN(centerX))
            return false;

        var left = (int)(centerX + centerRowRuns[2] / 2f) - centerRowRuns[2] - centerRowRuns[1] - centerRowRuns[0];
        var top = (int)(centerY + columnRuns[2] / 2f) - columnRuns[2] - columnRuns[1] - columnRuns[0];
        Span<int> xs = stackalloc int[7];
        Span<int> ys = stackalloc int[7];
        ModuleSamples(centerRowRuns, left, xs);
        ModuleSamples(columnRuns, top, ys);
        // Past 2^23 a float holds no half pixel, so an edge found from the rounded centre can be a pixel off and put the outer samples past the image
        if (xs[0] < 0 || ys[0] < 0 || xs[6] >= width || ys[6] >= height)
            return false;
        for (var row = 0; row < 7; row++)
        {
            for (var column = 0; column < 7; column++)
            {
                var ring = Math.Min(Math.Min(row, column), Math.Min(6 - row, 6 - column));
                if (IsDark(luminance, width, xs[column], ys[row], threshold) != (ring != 1))
                    return false;
            }
        }
        return true;

        // One pixel inside each of the seven modules a line crosses: the four single-module runs, and the centre run in thirds
        static void ModuleSamples(ReadOnlySpan<int> runs, int start, Span<int> samples)
        {
            var edge1 = start + runs[0];
            var edge2 = edge1 + runs[1];
            var edge5 = edge2 + runs[2];
            var edge6 = edge5 + runs[3];
            samples[0] = start + runs[0] / 2;
            samples[1] = edge1 + runs[1] / 2;
            samples[2] = edge2 + runs[2] / 6;
            samples[3] = edge2 + runs[2] / 2;
            samples[4] = edge2 + runs[2] * 5 / 6;
            samples[5] = edge5 + runs[3] / 2;
            samples[6] = edge6 + runs[4] / 2;
        }
    }

    /// <summary>
    /// Walks outwards from a supposed center along one axis and re-validates the 1:1:3:1:1 ratio, or reads the line by like edges (<see cref="IsLikeEdgeLine"/>) when its total is within the row's own 40 %.
    /// Returns the refined center coordinate on that axis, or NaN, with the line's <paramref name="total"/> and <paramref name="centre"/> run.
    /// A refused line still reports its total when the walk measured its five runs, and 0 when it did not, the same through either walk.
    /// With <paramref name="nearMissRuns"/> the line only has to read as a small crisp finder's, and its runs are handed back for the whole-pattern check.
    /// </summary>
    internal static float CrossCheck(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, int centerX, int centerY, bool vertical, int expectedTotal, int rowShiftSign, bool referenceWalk, out int total, out bool byLikeEdges, out int centre, Span<int> nearMissRuns)
    {
        total = 0;
        byLikeEdges = false;
        centre = 0;

        // The walk gives up where the verdict below is already certain to refuse, in either mode.
        // The reference walk measures past that point, so its runs are held to the same bounds and both refuse with the same total.
        Span<int> runs = stackalloc int[5];
        int end;
        var measured = referenceWalk
            ? MeasureAxisRunsReferenceWithinBounds(luminance, width, height, threshold, centerX, centerY, vertical, expectedTotal, runs, out end)
            : MeasureRunsBounded(luminance, width, height, threshold, centerX, centerY, vertical ? 0 : 1, vertical ? 1 : 0, expectedTotal, runs, out end);
        if (!measured)
            return float.NaN;

        var i = (vertical ? centerY : centerX) + end;
        total = runs[0] + runs[1] + runs[2] + runs[3] + runs[4];

        // Reject a cross section wildly different from the row hit. A column may differ as far as perspective draws a finder.
        if (!IsTotalInWindow(total, expectedTotal, acrossAxes: vertical))
            return float.NaN;

        if (!nearMissRuns.IsEmpty)
        {
            if (!IsSmallCrispFinderRuns(runs[0], runs[1], runs[2], runs[3], runs[4]))
                return float.NaN;
            runs.CopyTo(nearMissRuns);
        }
        else if (!IsFinderRatio(runs) && !IsFinderRatioByCoverage(luminance, width, height, grey, runs, vertical ? centerX : i, vertical ? i : centerY, vertical ? 0 : 1, vertical ? 1 : 0))
        {
            // Inside the row's own 40 % only: the walk's bounds hold every cross section like edges take there, and not across the column's wider window
            if (!IsTotalInWindow(total, expectedTotal, acrossAxes: false) || !IsLikeEdgeLine(runs[0], runs[1], runs[2], runs[3], runs[4], rowShiftSign))
                return float.NaN;
            byLikeEdges = true;
        }

        centre = runs[2];
        return RunCentre(i, runs[2], runs[3], runs[4], vertical ? height : width);
    }

    /// <summary>
    /// The centre of the middle run of five that end at <paramref name="end"/>, on an axis <paramref name="side"/> pixels long.
    /// </summary>
    /// <remarks>
    /// The centre is always inside the image. Past 2^24 a float does not hold every pixel, so the rounded centre can compare at or past the rounded side. A float below the side is returned then, so a cast of the result stays a pixel of the image.
    /// </remarks>
    internal static float RunCentre(int end, int centreRun, int run3, int run4, int side)
    {
        var centre = end - run4 - run3 - centreRun / 2f;
        if (centre < side)
            return centre;

        var last = (float)(side - 1);
        if (last >= side)
            Unsafe.As<float, int>(ref last)--;
        return last;
    }

    /// <summary>
    /// Validates the 1:1:3:1:1 ratio along the top-left → bottom-right diagonal, or with <paramref name="rising"/> the bottom-left → top-right one, killing false positives that pass both axis checks (e.g. dense data areas).
    /// The line's <paramref name="centre"/> run and <paramref name="total"/> come back for <see cref="IsDiagonalCentreShort"/>.
    /// </summary>
    /// <remarks>
    /// This one takes the second look too, because it is also what reads a real finder's diagonal once the edges are grey. A 45° walk crosses module corners, where a pixel's darkness is not the position of a single edge, and it takes the corner pixels beside a one-module centre into that run, so the ratio here admits a diagonal whose centre is one module. <see cref="IsDiagonalCentreShort"/> sends that line to the other diagonal.
    /// </remarks>
    private static bool CrossCheckDiagonal(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, int centerX, int centerY, int rowShiftSign, bool referenceWalk, bool rising, out bool byLikeEdges, out int centre, out int total)
    {
        byLikeEdges = false;
        centre = total = 0;
        Span<int> runs = stackalloc int[5];
        int i;
        var stepY = rising ? -1 : 1;
        var measured = referenceWalk
            ? rising
                ? MeasureRisingDiagonalRunsReference(luminance, width, height, threshold, centerX, centerY, runs, out i)
                : MeasureDiagonalRunsReference(luminance, width, height, threshold, centerX, centerY, runs, out i)
            : MeasureRuns(luminance, width, height, threshold, centerX, centerY, 1, stepY, NoRunCap, runs, out i);
        if (!measured)
            return false;

        centre = runs[2];
        total = runs[0] + runs[1] + runs[2] + runs[3] + runs[4];
        if (IsFinderRatio(runs) || IsFinderRatioByCoverage(luminance, width, height, grey, runs, centerX + i, centerY + stepY * i, 1, stepY))
            return true;
        byLikeEdges = IsLikeEdgeLine(runs[0], runs[1], runs[2], runs[3], runs[4], rowShiftSign);
        return byLikeEdges;
    }

    private static bool IsDark(ReadOnlySpan<byte> luminance, int width, int x, int y, byte threshold)
        => luminance[y * width + x] < threshold;

    /// <summary>
    /// Scores within this of the best are a tie, broken toward the triple confirmed on more rows.
    /// Wide enough for keystone and pixel noise, where a false candidate at the fourth corner of the square scores within 0.01 of the real triple (the four corners of a square make four right isosceles triangles), and far below the 0.33 a false candidate off the corners scores.
    /// </summary>
    private const float SelectionTieTolerance = 0.05f;

    /// <summary>
    /// Picks the three candidates that best form a finder triple: closest to a right isosceles triangle with the most consistent module size, preferring repeatedly confirmed ones on a tie.
    /// </summary>
    /// <remarks>
    /// Module size alone cannot decide: a render at a whole number of pixels per module measures every candidate, false ones included, at exactly the same size.
    /// </remarks>
    internal static bool TrySelectBestThree(Span<FinderPattern> candidates, Span<FinderPattern> patterns)
        => TrySelectBestThree(candidates, patterns, out _);

    /// <summary>
    /// <paramref name="unconfirmedLeftOut"/> is set when candidates seen on one row were dropped and the triple selected without them scores past <see cref="DoubtfulTripleScore"/>.
    /// Under a row stride the counts are undercounts, so that is when the dropped ones deserve their rows.
    /// </summary>
    internal static bool TrySelectBestThree(Span<FinderPattern> candidates, Span<FinderPattern> patterns, out bool unconfirmedLeftOut)
    {
        unconfirmedLeftOut = false;

        // Confirmed candidates (seen in multiple rows) are far more trustworthy
        var confirmed = 0;
        for (var i = 0; i < candidates.Length; i++)
        {
            if (candidates[i].Count >= 2)
                confirmed++;
        }

        // Compact to the confirmed subset when it is large enough to choose from
        var compacted = confirmed >= 3 && confirmed < candidates.Length;
        if (compacted)
        {
            var w = 0;
            for (var i = 0; i < candidates.Length; i++)
            {
                if (candidates[i].Count >= 2)
                    candidates[w++] = candidates[i];
            }
            candidates = candidates.Slice(0, w);
        }

        if (!TrySelectScored(candidates, patterns))
            return false;

        unconfirmedLeftOut = compacted && TripleScore(patterns) > DoubtfulTripleScore;
        return true;
    }

    /// <summary>
    /// Past this score a triple chosen with unconfirmed candidates left out is worth a full sweep.
    /// A flat symbol's triple scores up to 0.11, and one holding a false candidate 0.33 and up. A keystoned real triple scores higher still, and then pays only the sweep.
    /// </summary>
    private const float DoubtfulTripleScore = 0.25f;

    /// <summary>The selection score of one triple: distance from a right isosceles triangle plus relative module-size spread.</summary>
    private static float TripleScore(ReadOnlySpan<FinderPattern> triple)
        => TripleScore(triple[0], triple[1], triple[2]);

    internal static float TripleScore(in FinderPattern a, in FinderPattern b, in FinderPattern c)
    {
        var smallest = Math.Min(a.ModuleSize, Math.Min(b.ModuleSize, c.ModuleSize));
        var largest = Math.Max(a.ModuleSize, Math.Max(b.ModuleSize, c.ModuleSize));
        var skew = RightIsoscelesSkew(DistanceSquared(a, b), DistanceSquared(a, c), DistanceSquared(b, c));
        return float.IsNaN(skew) || !(smallest > 0f) ? float.MaxValue : skew + (largest - smallest) / smallest;
    }

    private static bool TrySelectScored(Span<FinderPattern> candidates, Span<FinderPattern> patterns)
    {
        if (candidates.Length < 3)
            return false;

        if (candidates.Length == 3)
        {
            candidates.CopyTo(patterns);
            return true;
        }

        // More than 3: score every triple. Sorted by module size, the size term only grows along j and k, so it bounds the loops without rejecting anything.
        // Insertion sort: netstandard2.0 has no Span.Sort, and the list is tiny (≤ 32).
        for (var i = 1; i < candidates.Length; i++)
        {
            var current = candidates[i];
            var j = i - 1;
            while (j >= 0 && candidates[j].ModuleSize > current.ModuleSize)
            {
                candidates[j + 1] = candidates[j];
                j--;
            }
            candidates[j + 1] = current;
        }

        // Pass 1 finds the best score. Pass 2 takes the most confirmed triple within the tolerance of it.
        // One pass with a running tie rule could chain small differences and drift past the tolerance.
        int bestI = 0, bestJ = 1, bestK = 2;
        var bestScore = float.MaxValue;
        for (var pass = 0; pass < 2; pass++)
        {
            var bound = pass == 0 ? float.MaxValue : bestScore + SelectionTieTolerance;
            var bestCount = 0;
            var bestTieScore = float.MaxValue;
            for (var i = 0; i < candidates.Length - 2; i++)
            {
                ref readonly var a = ref candidates[i];
                for (var j = i + 1; j < candidates.Length - 1; j++)
                {
                    if ((candidates[j].ModuleSize - a.ModuleSize) / a.ModuleSize > bestScore + SelectionTieTolerance)
                        break;

                    ref readonly var b = ref candidates[j];
                    var ab = DistanceSquared(a, b);
                    for (var k = j + 1; k < candidates.Length; k++)
                    {
                        ref readonly var c = ref candidates[k];
                        var sizeSpread = (c.ModuleSize - a.ModuleSize) / a.ModuleSize;
                        if (sizeSpread > bestScore + SelectionTieTolerance)
                            break;

                        var skew = RightIsoscelesSkew(ab, DistanceSquared(a, c), DistanceSquared(b, c));
                        if (float.IsNaN(skew))
                            continue;

                        var score = skew + sizeSpread;
                        if (pass == 0)
                        {
                            if (score < bestScore)
                            {
                                bestScore = score;
                                bestI = i;
                                bestJ = j;
                                bestK = k;
                            }
                            continue;
                        }

                        var count = a.Count + b.Count + c.Count;
                        if (score <= bound && (count > bestCount || (count == bestCount && score < bestTieScore)))
                        {
                            bestCount = count;
                            bestTieScore = score;
                            bestI = i;
                            bestJ = j;
                            bestK = k;
                        }
                    }
                }
            }
        }

        patterns[0] = candidates[bestI];
        patterns[1] = candidates[bestJ];
        patterns[2] = candidates[bestK];
        return true;
    }

    /// <summary>
    /// How far three points are from a right isosceles triangle, from their squared side lengths: 0 when the two short sides are equal and meet at a right angle, unchanged by rotation, mirroring and scale.
    /// NaN for coincident points.
    /// </summary>
    private static float RightIsoscelesSkew(float d0, float d1, float d2)
    {
        // Order so that shortest <= middle <= longest
        var longest = Math.Max(d0, Math.Max(d1, d2));
        var shortest = Math.Min(d0, Math.Min(d1, d2));
        var middle = d0 + d1 + d2 - longest - shortest;
        if (!(longest > 0f))
            return float.NaN;

        return (Math.Abs(longest - 2f * shortest) + Math.Abs(longest - 2f * middle)) / longest;
    }

    private static float DistanceSquared(in FinderPattern a, in FinderPattern b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return dx * dx + dy * dy;
    }
}
