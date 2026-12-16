namespace FeatherQR.Internals.ImageDecoders;

internal static partial class FinderPatternFinder
{
    /// <summary>The fewest rows that confirm a candidate worth decoding, whatever its module size.</summary>
    internal const int MinConfirmingRows = 2;

    /// <summary>
    /// How far from a candidate's centre, in modules, a row that confirms it can lie: past the corner of the centre square turned 45°, 1.5 √2 modules away.
    /// </summary>
    internal const float ConfirmingReach = 2.5f;

    /// <summary>How much wider than it is a row reads a finder turned 45°: its module size measures up to √2 times the module's height in rows.</summary>
    internal const float TurnedRowWidening = 1.41421356f;

    /// <summary>
    /// Whether a candidate that <paramref name="rows"/> rows of a sweep confirmed is decoded: on <see cref="MinConfirmingRows"/> rows or more, and on no fewer rows than its module is tall, its module size over <see cref="TurnedRowWidening"/>.
    /// </summary>
    /// <remarks>
    /// A finder's centre square is three modules tall, so a sweep confirms it on the rows of about three modules, and on fewer for a finder turned, damaged or blurred.
    /// Texture reads 1:1:3:1:1 on the rows of one grain, about one module of the size it reads as, and noise of single pixels on one row.
    /// </remarks>
    internal static bool IsConfirmed(int rows, float moduleSize) => rows >= MinConfirmingRows && rows * TurnedRowWidening >= moduleSize;

    /// <summary>The fewest rows <see cref="IsConfirmed"/> takes for a candidate of <paramref name="moduleSize"/>.</summary>
    internal static int ConfirmingRowsNeeded(float moduleSize)
    {
        var rows = Math.Max(MinConfirmingRows, (int)Math.Ceiling(moduleSize / TurnedRowWidening));
        // The quotient rounds either side of the product the rule compares, so the estimate can be a row off each way
        if (rows > MinConfirmingRows && IsConfirmed(rows - 1, moduleSize))
            return rows - 1;
        return IsConfirmed(rows, moduleSize) ? rows : rows + 1;
    }

    /// <summary>
    /// Whether a sweep would confirm a candidate the strided scan found: its strided rows if they are enough, otherwise the candidate a sweep of the same image (<paramref name="swept"/>) merged its rows into, otherwise the rows around its centre scanned as the sweep scans them (<see cref="CountConfirmingRows"/>).
    /// </summary>
    /// <remarks>
    /// The rows are scanned the whole width of the image, hits beside the candidate cross-checked too, so a sweep already run saves that time on a large image of many finders.
    /// </remarks>
    internal static bool IsConfirmedByRows(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, in FinderPattern candidate, ReadOnlySpan<FinderPattern> swept = default)
    {
        if (IsConfirmed(candidate.Count, candidate.ModuleSize))
            return true;
        foreach (var sweptCandidate in swept)
        {
            if (WouldMerge(sweptCandidate, candidate))
                return IsConfirmed(sweptCandidate.Count, sweptCandidate.ModuleSize);
        }
        var needed = ConfirmingRowsNeeded(candidate.ModuleSize);
        return CountConfirmingRows(luminance, width, height, threshold, grey, candidate, needed) >= needed;
    }

    /// <summary>
    /// The rows within <see cref="ConfirmingReach"/> modules of <paramref name="candidate"/>'s centre whose scan finds a hit that would merge into it, as the sweep counts them.
    /// The rows are scanned from the centre outward, and the count stops at <paramref name="enough"/> or once the rows left cannot reach it.
    /// </summary>
    internal static int CountConfirmingRows(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in GreyLevels grey, in FinderPattern candidate, int enough)
    {
        var reach = (int)(ConfirmingReach * candidate.ModuleSize);
        var centre = Math.Min(height - 1, Math.Max(0, (int)Math.Round(candidate.Y)));
        var top = Math.Max(0, centre - reach);
        var bottom = Math.Min(height - 1, centre + reach);
        var left = bottom - top + 1;
        var rows = 0;
        Span<FinderPattern> hits = stackalloc FinderPattern[RowHitCapacity];
        var rentedEdges = RentEdgeBuffer(FinderRowKernel.Auto, width);
        try
        {
            // The centre, then a row above and a row below, and so on: a finder's rows lie about its centre, so they come first
            for (var step = 0; step <= 2 * reach && rows < enough && rows + left >= enough; step++)
            {
                var y = centre + ((step & 1) == 0 ? step / 2 : -(step + 1) / 2);
                if (y < top || y > bottom)
                    continue;
                left--;
                var count = 0;
                ScanRow(luminance, width, height, threshold, grey, y, FinderRowKernel.Auto, rentedEdges, hits, ref count);
                foreach (var hit in hits.Slice(0, count))
                {
                    if (WouldMerge(candidate, hit))
                    {
                        rows++;
                        break;
                    }
                }
            }
            return rows;
        }
        finally
        {
            ReturnEdgeBuffer(rentedEdges);
        }
    }

    /// <summary>Whether <see cref="MergeHit"/> would average <paramref name="hit"/> into <paramref name="existing"/>.</summary>
    private static bool WouldMerge(in FinderPattern existing, in FinderPattern hit)
        => Math.Abs(existing.X - hit.X) <= existing.ModuleSize
            && Math.Abs(existing.Y - hit.Y) <= existing.ModuleSize
            && Math.Abs(existing.ModuleSize - hit.ModuleSize) <= existing.ModuleSize / 2f;
}
