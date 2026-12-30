using FeatherQR.Internals.ImageDecoders;
using static FeatherQR.Internals.ImageDecoders.AttemptStatus;

namespace FeatherQR.Internals.MicroQR;

// The grid computed from what the symbol fixes: the finder's four outer sides and the two timing patterns.
internal static partial class MicroQRImageDecoder
{
    /// <summary>Rays across one side of the finder, half a module apart, over the side's middle five modules.</summary>
    private const int SideRays = 11;

    /// <summary>
    /// The fewest rays that have to lie on a side's line. A side fitted to fewer is taken from a frame that does not follow the finder,
    /// and refusing it lets the next frame give the outline.
    /// </summary>
    private const int MinSideRaysOnLine = 4;

    /// <summary>How far, in modules of the seed frame, a ray's edge may lie off its side's line and still be fitted.</summary>
    private const double MaxSideResidual = 0.34;

    /// <summary>How far out, in modules of the seed frame, a ray looks for a side's edge: 3.5 on a finder the frame measures exactly.</summary>
    private const double MaxSideDistance = 5.0;

    /// <summary>Where a ray starts, in modules from the seed's centre: inside the dark ring.</summary>
    private const double RingStart = 2.75;

    /// <summary>A timing pattern is walked in steps of this part of a module, and holds at most the 11 boundaries of an M4 symbol's (7 to 17).</summary>
    private const double TimingStep = 1.0 / 8;
    private const int MaxTimingBoundaries = 12;
    private const int MaxTimingDarkModules = 8;

    /// <summary>A light run this long, in modules of the grid being walked, is the quiet zone: the timing pattern has ended.</summary>
    private const double QuietZoneRun = 1.9;

    /// <summary>How many times the timing patterns are walked: on the plane the finder gives, and on each plane fitted to the walk before.</summary>
    private const int TimingWalks = 3;

    /// <summary>The finder's corners and both timing patterns' boundaries and dark modules.</summary>
    private const int MaxFitPoints = 4 + 2 * MaxTimingBoundaries + 2 * MaxTimingDarkModules;

    /// <summary>
    /// A computed grid that lies on the symbol and did not read: its size in modules, 0 for none, the finder's centre on its plane, its two module vectors there, and its format word where that is known.
    /// </summary>
    /// <remarks>
    /// It lies on the symbol when at least <see cref="MinConfirmedCornerAgreement"/> of its finder corner's 64 modules read as a finder's, its seed modules are <see cref="MinConfirmedModuleLength"/> pixels or longer (<see cref="MinFastConfirmedModuleLength"/> at the fast effort),
    /// and every boundary and edge its last timing walk measured lies within <see cref="MaxConfirmedTimingOffset"/> of a module of the grid.
    /// A symbol whose two timing patterns lost their last dark modules gives a grid of a smaller size that passes all of these. Its format word is the symbol's and names another size, so a grid whose word does (<see cref="MicroQRMatrixDecoder.FormatNamesAnotherSize"/>) is not confirmed.
    /// </remarks>
    internal readonly record struct ConfirmedGrid(int Size, float X, float Y, float UX, float UY, float VX, float VY, MicroQRKnownFormat Format);

    /// <summary>The fewest of the finder corner's 64 modules that read as a finder's in a confirmed grid (<see cref="ConfirmedGrid"/>).</summary>
    internal const int MinConfirmedCornerAgreement = 60;

    /// <summary>The shortest seed module, in pixels, of a confirmed grid (<see cref="ConfirmedGrid"/>) at the standard effort, where the grid's format word, when it is known, narrows the search that follows.</summary>
    internal const double MinConfirmedModuleLength = 2.5;

    /// <summary>The shortest seed module, in pixels, of a confirmed grid at the fast effort, where the grid ends the search. Shorter than the standard effort's, which is to lose no read to the narrowed search.</summary>
    internal const double MinFastConfirmedModuleLength = 2.0;

    /// <summary>How far, in modules, a timing boundary or edge may lie off a confirmed grid (<see cref="ConfirmedGrid"/>).</summary>
    internal const double MaxConfirmedTimingOffset = 0.25;

    /// <summary>
    /// Reads the symbol through the grid its fixed patterns give, with no search: the finder's four outer sides give the plane the finder lies in, and the two timing patterns walked on that plane give the symbol's size and the points the plane is fitted to again.
    /// Each of the four turns of the finder that has both timing patterns, of one size, is sampled and decoded once.
    /// </summary>
    /// <remarks>
    /// The search that follows tries frames of fixed shapes round the finder, and a symbol in perspective fits none of them where its far end lies a module off.
    /// The finder's sides carry that perspective, and the timing patterns carry it to the symbol's far end.
    /// <paramref name="outlineFound"/> is false when a side was not found from this seed frame, as with a pattern inside the quiet zone or a damaged ring, so another frame can be tried.
    /// A grid that does not read and is not confirmed leaves the search as it was. A confirmed one (<paramref name="confirmed"/>) ends the search at the fast effort, but for the grids round it, and at the standard effort, when its format is known (<see cref="MicroQRKnownFormat"/>), narrows it to the grids that read its format word. One whose format is not known leaves the standard effort's search as it was, and the grids round it are tried after.
    /// </remarks>
    internal static DecodeStatus TryComputedGrid(
        in ImageView image,
        in FinderPattern centre,
        float uX,
        float uY,
        float vX,
        float vY,
        Span<byte> modules,
        Span<char> destination,
        out int charsWritten,
        out MicroQRCodeDecodeInfo info,
        ref SearchResult<MicroQRCodeDecodeInfo> best,
        out bool outlineFound,
        out ConfirmedGrid confirmed)
    {
        confirmed = default;
        charsWritten = 0;
        info = best.Info;
        outlineFound = false;
        var uLength = Math.Sqrt(uX * uX + uY * uY);
        var vLength = Math.Sqrt(vX * vX + vY * vY);
        // Negated so a NaN length is no frame
        if (!(uLength > 0 && vLength > 0))
            return DecodeStatus.NotDetected;

        Span<double> cornerX = stackalloc double[4];
        Span<double> cornerY = stackalloc double[4];
        if (!TryFinderCorners(image, centre.X, centre.Y, uX, uY, vX, vY, uLength, vLength, cornerX, cornerY))
            return DecodeStatus.NotDetected;
        outlineFound = true;

        Span<double> sourceX = stackalloc double[MaxFitPoints];
        Span<double> sourceY = stackalloc double[MaxFitPoints];
        Span<double> targetX = stackalloc double[MaxFitPoints];
        Span<double> targetY = stackalloc double[MaxFitPoints];
        Span<double> plane = stackalloc double[8];
        var rowTiming = new TimingWalk(stackalloc double[MaxTimingBoundaries], stackalloc double[MaxTimingDarkModules], stackalloc double[MaxTimingDarkModules]);
        var columnTiming = new TimingWalk(stackalloc double[MaxTimingBoundaries], stackalloc double[MaxTimingDarkModules], stackalloc double[MaxTimingDarkModules]);
        var status = DecodeStatus.NotDetected;
        var slack = (float)Math.Max(uLength, vLength);

        for (var turn = 0; turn < 4; turn++)
        {
            // Modules (0,0), (7,0), (7,7), (0,7) on the finder's corners, starting at this turn's
            for (var corner = 0; corner < 4; corner++)
            {
                sourceX[corner] = corner is 1 or 2 ? 7 : 0;
                sourceY[corner] = corner is 2 or 3 ? 7 : 0;
                targetX[corner] = cornerX[(corner + turn) & 3];
                targetY[corner] = cornerY[(corner + turn) & 3];
            }
            if (!TryFitPlane(sourceX, sourceY, targetX, targetY, 4, centre.X, centre.Y, uLength, plane))
                continue;

            var size = 0;
            for (var round = 0; ; round++)
            {
                size = 0;
                if (!rowTiming.TryWalk(image, plane, alongRow: true) || !columnTiming.TryWalk(image, plane, alongRow: false) || rowTiming.Size != columnTiming.Size)
                    break;
                size = rowTiming.Size;
                if (round == TimingWalks - 1)
                    break;

                // The finder's corners again, and every point the walks measured
                var count = 4;
                rowTiming.AddPoints(plane, alongRow: true, sourceX, sourceY, targetX, targetY, ref count);
                columnTiming.AddPoints(plane, alongRow: false, sourceX, sourceY, targetX, targetY, ref count);
                if (!TryFitPlane(sourceX, sourceY, targetX, targetY, count, centre.X, centre.Y, uLength, plane))
                {
                    size = 0;
                    break;
                }
            }
            if (size == 0)
                continue;

            MapPlane(plane, 0, 0, out var x0, out var y0);
            MapPlane(plane, size, 0, out var x1, out var y1);
            MapPlane(plane, size, size, out var x2, out var y2);
            MapPlane(plane, 0, size, out var x3, out var y3);
            var transform = PerspectiveTransform.QuadrilateralToQuadrilateral(0, 0, size, 0, size, size, 0, size, (float)x0, (float)y0, (float)x1, (float)y1, (float)x2, (float)y2, (float)x3, (float)y3);
            if (!ProjectiveSymbolFitsImage(transform, size, image.Width, image.Height, slack))
                continue;
            PerspectiveGridSampler.Sample(image.Luminance, image.Width, image.Height, image.Threshold, transform, size, modules);
            var grid = new BothWays<ProjectiveGrid>(new ProjectiveGrid(transform), size);
            var cornerAgreement = CornerAgreement(modules, size);
            // Before the decode, whose coverage re-read writes over the modules
            var format = MicroQRMatrixDecoder.KnownFormat(modules, size);
            var namesAnotherSize = MicroQRMatrixDecoder.FormatNamesAnotherSize(modules, size);
            status = GridRead.Decode<BothWays<ProjectiveGrid>, MicroQRCodeDecodeInfo>(ref grid, image, modules, destination, out charsWritten, out info, ref best, out _, out _);
            if (IsSettled(status))
                return status;
            // This grid lies on the symbol, so its format word is the one the search's grids have to read
            if (confirmed.Size == 0 && !namesAnotherSize && cornerAgreement >= MinConfirmedCornerAgreement
                && Math.Min(uLength, vLength) >= (image.Fast ? MinFastConfirmedModuleLength : MinConfirmedModuleLength)
                && Math.Max(rowTiming.WorstOffset(), columnTiming.WorstOffset()) < MaxConfirmedTimingOffset)
            {
                MapPlane(plane, 3.5, 3.5, out var middleX, out var middleY);
                MapPlane(plane, 4.0, 3.5, out var uAheadX, out var uAheadY);
                MapPlane(plane, 3.0, 3.5, out var uBehindX, out var uBehindY);
                MapPlane(plane, 3.5, 4.0, out var vAheadX, out var vAheadY);
                MapPlane(plane, 3.5, 3.0, out var vBehindX, out var vBehindY);
                confirmed = new ConfirmedGrid(size, (float)middleX, (float)middleY, (float)(uAheadX - uBehindX), (float)(uAheadY - uBehindY), (float)(vAheadX - vBehindX), (float)(vAheadY - vBehindY), format);
            }
        }
        return status;
    }

    /// <summary>
    /// The finder's four outer corners, in order round it from the one against both axes: where the lines fitted to its four sides cross.
    /// False when fewer than <see cref="MinSideRaysOnLine"/> rays of a side lie on its line.
    /// </summary>
    internal static bool TryFinderCorners(in ImageView image, double centreX, double centreY, double uX, double uY, double vX, double vY, double uLength, double vLength, Span<double> cornerX, Span<double> cornerY)
    {
        // Each side as distance = offset + lean × position, the distance along the axis the side crosses and the position along the other
        if (!TryFitSide(image, centreX, centreY, uX, uY, vX, vY, uLength, out var plusUOffset, out var plusULean)
            || !TryFitSide(image, centreX, centreY, -uX, -uY, vX, vY, uLength, out var minusUOffset, out var minusULean)
            || !TryFitSide(image, centreX, centreY, vX, vY, uX, uY, vLength, out var plusVOffset, out var plusVLean)
            || !TryFitSide(image, centreX, centreY, -vX, -vY, uX, uY, vLength, out var minusVOffset, out var minusVLean))
        {
            return false;
        }
        for (var corner = 0; corner < 4; corner++)
        {
            var plusU = corner is 1 or 2;
            var plusV = corner is 2 or 3;
            // p = sp (ap + bp q) and q = sq (aq + bq p), solved for the point on both sides
            double sp = plusU ? 1 : -1, ap = plusU ? plusUOffset : minusUOffset, bp = plusU ? plusULean : minusULean;
            double sq = plusV ? 1 : -1, aq = plusV ? plusVOffset : minusVOffset, bq = plusV ? plusVLean : minusVLean;
            var denominator = 1 - sp * bp * sq * bq;
            if (Math.Abs(denominator) < 1e-6)
                return false;
            var p = (sp * ap + sp * bp * sq * aq) / denominator;
            var q = sq * aq + sq * bq * p;
            cornerX[corner] = centreX + p * uX + q * vX;
            cornerY[corner] = centreY + p * uY + q * vY;
        }
        return true;
    }

    /// <summary>
    /// One outer side of the finder: where rays that leave the dark ring along (<paramref name="outX"/>, <paramref name="outY"/>) reach light, fitted as a line.
    /// The edge is put where the luminance crosses the image's edge level, between samples.
    /// </summary>
    private static bool TryFitSide(in ImageView image, double centreX, double centreY, double outX, double outY, double sideX, double sideY, double pixelsPerModule, out double offset, out double lean)
    {
        offset = lean = 0;
        Span<double> positions = stackalloc double[SideRays];
        Span<double> edges = stackalloc double[SideRays];
        Span<bool> onLine = stackalloc bool[SideRays];
        var count = 0;
        var level = image.EdgeLevel;
        var step = Math.Max(0.5 / pixelsPerModule, 1.0 / 16);
        for (var ray = 0; ray < SideRays; ray++)
        {
            var position = -2.5 + ray * 0.5;
            // The ring lies 2.5 to 3.5 modules out on a finder the frame measures exactly: a ray that does not start in it has no edge
            var previous = LightOutside(image, centreX + RingStart * outX + position * sideX, centreY + RingStart * outY + position * sideY);
            if (previous >= level)
                continue;
            for (var distance = RingStart + step; distance <= MaxSideDistance; distance += step)
            {
                var value = LightOutside(image, centreX + distance * outX + position * sideX, centreY + distance * outY + position * sideY);
                if (value >= level)
                {
                    var fraction = value - previous > 1e-3f ? (level - previous) / (value - previous) : 0.5f;
                    positions[count] = position;
                    edges[count++] = distance - step + fraction * step;
                    break;
                }
                previous = value;
            }
        }
        // Fitted, the rays off the line dropped, and fitted again: a ray that ran into a neighbouring mark does not turn the side
        onLine.Fill(true);
        for (var round = 0; round < 2; round++)
        {
            double sumP = 0, sumE = 0, sumPP = 0, sumPE = 0;
            var used = 0;
            for (var i = 0; i < count; i++)
            {
                if (!onLine[i])
                    continue;
                used++;
                sumP += positions[i];
                sumE += edges[i];
                sumPP += positions[i] * positions[i];
                sumPE += positions[i] * edges[i];
            }
            var determinant = used * sumPP - sumP * sumP;
            if (used < MinSideRaysOnLine || Math.Abs(determinant) < 1e-9)
                return false;
            lean = (used * sumPE - sumP * sumE) / determinant;
            offset = (sumE - lean * sumP) / used;
            if (round == 0)
            {
                for (var i = 0; i < count; i++)
                    onLine[i] = Math.Abs(edges[i] - (offset + lean * positions[i])) <= MaxSideResidual;
            }
        }
        return true;
    }

    /// <summary>Interpolated luminance, light past the image's edge: a symbol at the edge has its quiet zone there.</summary>
    private static float LightOutside(in ImageView image, double x, double y)
    {
        // Negated so a NaN point is outside
        if (!(x >= 0 && y >= 0 && x <= image.Width && y <= image.Height))
            return byte.MaxValue;
        return LuminanceSampler.Bilinear(image.Luminance, image.Width, image.Height, (float)x, (float)y);
    }

    /// <summary>
    /// The plane through <paramref name="count"/> points, module coordinates onto image coordinates, by least squares: exact through four.
    /// The eight coefficients map (u, v) to ((p0 u + p1 v + p2) / d, (p3 u + p4 v + p5) / d) with d = p6 u + p7 v + 1.
    /// </summary>
    /// <remarks>
    /// The fit runs on image coordinates taken from (<paramref name="centreX"/>, <paramref name="centreY"/>) in units of <paramref name="unit"/>, so its sums stay near one whatever the image's size.
    /// </remarks>
    internal static bool TryFitPlane(ReadOnlySpan<double> sourceX, ReadOnlySpan<double> sourceY, ReadOnlySpan<double> targetX, ReadOnlySpan<double> targetY, int count, double centreX, double centreY, double unit, Span<double> plane)
    {
        // The normal equations of both coordinates' rows, eight unknowns and the right side
        Span<double> normal = stackalloc double[8 * 9];
        normal.Clear();
        Span<double> row = stackalloc double[9];
        for (var i = 0; i < count; i++)
        {
            var x = (targetX[i] - centreX) / unit;
            var y = (targetY[i] - centreY) / unit;
            for (var coordinate = 0; coordinate < 2; coordinate++)
            {
                row.Clear();
                var target = coordinate == 0 ? x : y;
                row[coordinate * 3] = sourceX[i];
                row[coordinate * 3 + 1] = sourceY[i];
                row[coordinate * 3 + 2] = 1;
                row[6] = -target * sourceX[i];
                row[7] = -target * sourceY[i];
                row[8] = target;
                for (var a = 0; a < 8; a++)
                {
                    if (row[a] == 0)
                        continue;
                    for (var b = 0; b < 9; b++)
                        normal[a * 9 + b] += row[a] * row[b];
                }
            }
        }
        for (var column = 0; column < 8; column++)
        {
            var pivot = column;
            for (var r = column + 1; r < 8; r++)
            {
                if (Math.Abs(normal[r * 9 + column]) > Math.Abs(normal[pivot * 9 + column]))
                    pivot = r;
            }
            if (!(Math.Abs(normal[pivot * 9 + column]) >= 1e-12))
                return false;
            if (pivot != column)
            {
                for (var b = 0; b < 9; b++)
                    (normal[column * 9 + b], normal[pivot * 9 + b]) = (normal[pivot * 9 + b], normal[column * 9 + b]);
            }
            for (var r = 0; r < 8; r++)
            {
                if (r == column)
                    continue;
                var factor = normal[r * 9 + column] / normal[column * 9 + column];
                if (factor == 0)
                    continue;
                for (var b = column; b < 9; b++)
                    normal[r * 9 + b] -= factor * normal[column * 9 + b];
            }
        }
        for (var column = 0; column < 8; column++)
        {
            plane[column] = normal[column * 9 + 8] / normal[column * 9 + column];
            if (double.IsNaN(plane[column]) || double.IsInfinity(plane[column]))
                return false;
        }
        // Back to pixels
        plane[0] = plane[0] * unit + centreX * plane[6];
        plane[1] = plane[1] * unit + centreX * plane[7];
        plane[2] = plane[2] * unit + centreX;
        plane[3] = plane[3] * unit + centreY * plane[6];
        plane[4] = plane[4] * unit + centreY * plane[7];
        plane[5] = plane[5] * unit + centreY;
        return true;
    }

    internal static void MapPlane(ReadOnlySpan<double> plane, double u, double v, out double x, out double y)
    {
        var denominator = plane[6] * u + plane[7] * v + 1;
        x = (plane[0] * u + plane[1] * v + plane[2]) / denominator;
        y = (plane[3] * u + plane[4] * v + plane[5]) / denominator;
    }

    /// <summary>
    /// One timing pattern as walked on a plane, in the plane's module coordinates: where each module boundary from 7 on was crossed, and the outer edge of each dark module.
    /// </summary>
    /// <remarks>
    /// The walk starts on the finder's last module and runs down the middle of row 0 or column 0. After each dark module it moves onto that module's middle, measured from its outer edge, so a plane that leans off the pattern is still walked to the pattern's end.
    /// The pattern ends at two light modules, the quiet zone, and the boundary before them is the symbol's size.
    /// </remarks>
    private ref struct TimingWalk
    {
        private readonly Span<double> _boundaries;
        private readonly Span<double> _darkAt;
        private readonly Span<double> _darkEdge;
        private int _boundaryCount;
        private int _darkCount;

        public TimingWalk(Span<double> boundaries, Span<double> darkAt, Span<double> darkEdge)
        {
            _boundaries = boundaries;
            _darkAt = darkAt;
            _darkEdge = darkEdge;
            _boundaryCount = 0;
            _darkCount = 0;
            Size = 0;
        }

        /// <summary>The symbol's size the walk counted: the last boundary's index.</summary>
        public int Size { get; private set; }

        /// <summary>False when the walk does not start on a dark module, counts more boundaries than a symbol has, or ends on a size no Micro QR symbol has.</summary>
        public bool TryWalk(in ImageView image, ReadOnlySpan<double> plane, bool alongRow)
        {
            _boundaryCount = _darkCount = 0;
            Size = 0;
            var level = image.EdgeLevel;
            // Across the pattern: the middle of the module row, until a dark module says otherwise
            var across = 0.5;
            var previousDark = true;
            var previousValue = 0f;
            var runStart = 0.0;
            var first = true;
            for (var along = 6.0; along < 19.5; along += TimingStep)
            {
                var value = Luminance(image, plane, alongRow, along, across);
                var dark = value < level;
                if (first)
                {
                    if (!dark)
                        return false;
                    first = false;
                    previousValue = value;
                    continue;
                }
                if (dark == previousDark)
                {
                    previousValue = value;
                    if (!dark && along - runStart > QuietZoneRun)
                        break;
                    continue;
                }
                var fraction = Math.Abs(value - previousValue) > 1e-3f ? (level - previousValue) / (value - previousValue) : 0.5f;
                var boundary = along - TimingStep + fraction * TimingStep;
                if (_boundaryCount == _boundaries.Length)
                    return false;
                _boundaries[_boundaryCount++] = boundary;
                // A dark module past the finder just ended: its outer edge says where the pattern's middle is
                if (previousDark && _boundaryCount > 1)
                {
                    var middle = (runStart + boundary) / 2;
                    var previousLuminance = 0f;
                    for (var outward = 0.0; outward <= 1.25; outward += TimingStep)
                    {
                        var luminance = Luminance(image, plane, alongRow, middle, across - outward);
                        if (luminance >= level)
                        {
                            if (outward > 0)
                            {
                                var part = luminance - previousLuminance > 1e-3f ? (level - previousLuminance) / (luminance - previousLuminance) : 0.5f;
                                var edge = across - outward + TimingStep - part * TimingStep;
                                _darkAt[_darkCount] = middle;
                                _darkEdge[_darkCount++] = edge;
                                across = edge + 0.5;
                            }
                            break;
                        }
                        previousLuminance = luminance;
                    }
                }
                previousDark = dark;
                previousValue = value;
                runStart = boundary;
            }
            // Boundaries 7 (dark to light), 8, and so on to the symbol's edge (dark to light)
            Size = 7 + _boundaryCount - 1;
            if (previousDark || Size < 11 || Size > 17 || (Size & 1) == 0)
            {
                Size = 0;
                return false;
            }
            return true;
        }

        /// <summary>Adds what the walk measured as points for a fit: each boundary on the middle of its row, and each dark module's outer edge on the symbol's edge.</summary>
        /// <summary>The farthest, in modules, a boundary or a dark module's outer edge of the last walk lies off the plane it was walked on.</summary>
        public readonly double WorstOffset()
        {
            var worst = 0.0;
            for (var i = 0; i < _boundaryCount; i++)
                worst = Math.Max(worst, Math.Abs(_boundaries[i] - (7 + i)));
            for (var i = 0; i < _darkCount; i++)
                worst = Math.Max(worst, Math.Abs(_darkEdge[i]));
            return worst;
        }

        public readonly void AddPoints(ReadOnlySpan<double> plane, bool alongRow, Span<double> sourceX, Span<double> sourceY, Span<double> targetX, Span<double> targetY, ref int count)
        {
            for (var i = 0; i < _boundaryCount; i++)
            {
                Map(plane, alongRow, _boundaries[i], 0.5, out targetX[count], out targetY[count]);
                Set(alongRow, 7 + i, 0.5, sourceX, sourceY, count++);
            }
            for (var i = 0; i < _darkCount; i++)
            {
                Map(plane, alongRow, _darkAt[i], _darkEdge[i], out targetX[count], out targetY[count]);
                Set(alongRow, ModuleMiddle(_darkAt[i]), 0, sourceX, sourceY, count++);
            }
        }

        /// <summary>The middle of the module a walked position lies in: it lies between two boundaries, whose indices are known.</summary>
        private readonly double ModuleMiddle(double at)
        {
            for (var i = _boundaryCount - 1; i >= 0; i--)
            {
                if (_boundaries[i] <= at)
                    return 7 + i + 0.5;
            }
            return Math.Floor(at) + 0.5;
        }

        private static void Set(bool alongRow, double along, double across, Span<double> sourceX, Span<double> sourceY, int index)
        {
            sourceX[index] = alongRow ? along : across;
            sourceY[index] = alongRow ? across : along;
        }

        private static void Map(ReadOnlySpan<double> plane, bool alongRow, double along, double across, out double x, out double y)
        {
            if (alongRow)
                MapPlane(plane, along, across, out x, out y);
            else
                MapPlane(plane, across, along, out x, out y);
        }

        private static float Luminance(in ImageView image, ReadOnlySpan<double> plane, bool alongRow, double along, double across)
        {
            Map(plane, alongRow, along, across, out var x, out var y);
            return LightOutside(image, x, y);
        }
    }
}
