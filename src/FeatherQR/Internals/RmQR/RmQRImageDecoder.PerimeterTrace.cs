using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.RmQR;

internal static partial class RmQRImageDecoder
{
    /// <summary>
    /// Consecutive runs a line may miss before the local step gives up.
    /// A column, too short for a trend, is given up.
    /// </summary>
    private const int MaxMissedRuns = 2;

    /// <summary>How far past the last run it met, in modules, a row is looked for again: a scuffed stretch, not a row that is not there.</summary>
    private const int MaxLostModules = 16;

    /// <summary>Floats a trace's edge points take: an image point for each column boundary of the widest symbol, on the top row and then on the bottom row, and for each row boundary of the tallest, on the left column and then on the right column.</summary>
    internal const int TracedEdgesLength = RightEdgeOffset + 2 * MaxBoundaryRows;

    /// <summary>Where the bottom row's points start in a trace's edge points.</summary>
    internal const int BottomEdgeOffset = 2 * MaxBoundaryColumns;

    /// <summary>Where the left column's points start in a trace's edge points.</summary>
    internal const int LeftEdgeOffset = 4 * MaxBoundaryColumns;

    /// <summary>Where the right column's points start in a trace's edge points.</summary>
    internal const int RightEdgeOffset = LeftEdgeOffset + 2 * MaxBoundaryRows;

    /// <summary>
    /// The symbol's grid from its edges: the top row traced from the finder rightward, the left column downward and the bottom row rightward, module by module, and one homography fitted to every edge met.
    /// The trace starts from the finder centre (<paramref name="centerX"/>, <paramref name="centerY"/>), grid (3.5, 3.5), and one module toward increasing column (<paramref name="uX"/>, <paramref name="uY"/>) and row (<paramref name="vX"/>, <paramref name="vY"/>) there. Pixels at or above <paramref name="level"/> are light.
    /// Where the trace meets column boundary b of the top row, on the row's centre line, goes to <paramref name="edges"/>[2b] and [2b + 1], and the bottom row's from <see cref="BottomEdgeOffset"/>.
    /// Where it meets row boundary r of the left column, on the column's centre line, goes to [<see cref="LeftEdgeOffset"/> + 2r] and the next. A boundary it did not meet is NaN, and so is every point of the right column, which only the bent grid traces (<see cref="TryBendToEdges"/>).
    /// </summary>
    /// <remarks>
    /// Every edge of an rMQR symbol is a timing pattern, so each dark run along it has two ends at known columns and faces the quiet zone.
    /// A trace predicts the next run from the step the last ones measured, so it follows perspective however strong: over a wide symbol the step changes from one end to the other and the columns lean, which no frame measured at the finder extrapolates.
    /// The runs expected are the ones the encoder paints (<see cref="RmQRModulePlacer.GetFunctionTemplate"/>).
    /// False when a line reads no run, a trend would look past <see cref="MaxLostModules"/>, a line ends with more than <see cref="MaxMissedRuns"/> consecutive misses, or the points do not determine a plane.
    /// </remarks>
    internal static bool TryTracePerimeter(ReadOnlySpan<byte> luminance, int width, int height, float level, float centerX, float centerY, float uX, float uY, float vX, float vY, RmQRVersion version, Span<float> edges, out PerspectiveTransform transform)
    {
        var usedTrend = false;
        return TryTracePerimeterCore(luminance, width, height, level, centerX, centerY, uX, uY, vX, vY, version, edges, useTrend: true, ref usedTrend, out transform);
    }

    private static bool TryTracePerimeterCore(ReadOnlySpan<byte> luminance, int width, int height, float level, float centerX, float centerY, float uX, float uY, float vX, float vY, RmQRVersion version, Span<float> edges, bool useTrend, ref bool usedTrend, out PerspectiveTransform transform)
    {
        transform = default;
        var symbolWidth = RmQRConstants.GetWidth(version);
        var symbolHeight = RmQRConstants.GetHeight(version);
        var template = RmQRModulePlacer.GetFunctionTemplate(version);
        var topEdge = useTrend ? edges.Slice(0, 2 * (symbolWidth + 1)) : default;
        var bottomEdge = useTrend ? edges.Slice(BottomEdgeOffset, 2 * (symbolWidth + 1)) : default;
        var leftEdge = useTrend ? edges.Slice(LeftEdgeOffset, 2 * (symbolHeight + 1)) : default;
        var rightEdge = useTrend ? edges.Slice(RightEdgeOffset, 2 * (symbolHeight + 1)) : default;
        topEdge.Fill(float.NaN);
        bottomEdge.Fill(float.NaN);
        leftEdge.Fill(float.NaN);
        rightEdge.Fill(float.NaN);

        // The image side about where the finder frame puts the grid's centre, at the symbol's half width
        var halfWidth = symbolWidth * 0.5f;
        var halfHeight = symbolHeight * 0.5f;
        var moduleLength = (float)Math.Sqrt(uX * uX + uY * uY);
        var fit = new ProjectiveFit(
            centerX + (halfWidth - FinderCenter) * uX + (halfHeight - FinderCenter) * vX,
            centerY + (halfWidth - FinderCenter) * uY + (halfHeight - FinderCenter) * vY,
            moduleLength * halfWidth);

        // Top row, from the first column past the separator, with the quiet zone up
        var top = EdgeWalk.At(centerX, centerY, uX, uY, vX, vY, 8f, 0.5f, 8f, uX, uY, -vX, -vY);
        if (!TryTraceEdge(luminance, width, height, level, template, symbolWidth, alongRow: true, line: 0, outward: -1, first: 8, last: symbolWidth - 1, ref top, ref fit, topEdge, useTrend, ref usedTrend))
            return false;

        // The bottom row starts under the finder on a height-7 symbol, whose finder spans it, and otherwise at the corner the left column leads down to
        EdgeWalk bottom;
        int bottomFirst;
        if (symbolHeight > 7)
        {
            var left = EdgeWalk.At(centerX, centerY, uX, uY, vX, vY, 0.5f, 8f, 8f, vX, vY, -uX, -uY);
            if (!TryTraceEdge(luminance, width, height, level, template, symbolWidth, alongRow: false, line: 0, outward: -1, first: 8, last: symbolHeight - 1, ref left, ref fit, leftEdge, useTrend: false, ref usedTrend))
                return false;
            // Grid (0.5, symbolHeight), then half a module left and up to the bottom row's centre line at column 0
            var reach = symbolHeight - left.Index;
            var cornerX = left.X + reach * left.StepX;
            var cornerY = left.Y + reach * left.StepY;
            bottom = new EdgeWalk(cornerX - 0.5f * (uX + left.StepX), cornerY - 0.5f * (uY + left.StepY), 0f, uX, uY, vX, vY);
            bottomFirst = 0;
        }
        else
        {
            bottom = EdgeWalk.At(centerX, centerY, uX, uY, vX, vY, 8f, symbolHeight - 0.5f, 8f, uX, uY, vX, vY);
            bottomFirst = 8;
        }
        if (!TryTraceEdge(luminance, width, height, level, template, symbolWidth, alongRow: true, line: symbolHeight - 1, outward: 1, first: bottomFirst, last: symbolWidth - 1, ref bottom, ref fit, bottomEdge, useTrend, ref usedTrend))
            return false;

        return fit.TrySolve(out transform);
    }

    /// <summary>
    /// Traces the right column of <paramref name="version"/> down from row boundary 0. Its top module's centre is about (<paramref name="x"/>, <paramref name="y"/>), a step (<paramref name="stepX"/>, <paramref name="stepY"/>) from the next one down, with a module outward (<paramref name="outX"/>, <paramref name="outY"/>).
    /// Each row boundary it meets goes to <paramref name="points"/>[2r] and [2r + 1], on the column's centre line, and every other is NaN.
    /// </summary>
    /// <remarks>
    /// The column's runs are the top-right corner pattern, the timing pattern and the sub-finder, so it measures nearly every row boundary down the symbol's right side.
    /// A card bent about the symbol's long axis turns the column off the step given, and perspective turns the right column its own way, so the walk takes its direction from the symbol's outer edge beside the corner pattern's three dark modules.
    /// None of the points goes into a fit: they place the grid only where the bent grid (<see cref="TryBendToEdges"/>) is tried.
    /// A column lost partway keeps the boundaries met before.
    /// The walk stops above the sub-finder, whose five dark modules end at the corner the bottom row measures: the pitch turns along them, and their far end was met a module off. On a symbol 7 modules tall the column is one run, the corner pattern's and the sub-finder's, and is not traced.
    /// </remarks>
    private static void TraceRightColumn(ReadOnlySpan<byte> luminance, int width, int height, float level, RmQRVersion version, float x, float y, float stepX, float stepY, float outX, float outY, Span<float> points)
    {
        var symbolWidth = RmQRConstants.GetWidth(version);
        var symbolHeight = RmQRConstants.GetHeight(version);
        points.Fill(float.NaN);
        if (symbolHeight == 7)
            return;
        // The outer edge beside the top module and two modules down, found from the quiet zone inward
        if (TryNearestCrossing(luminance, width, height, level, x + 0.5f * outX, y + 0.5f * outY, -outX, -outY, 0.75f, toDark: true, out var topEdgeX, out var topEdgeY)
            && TryNearestCrossing(luminance, width, height, level, x + 2f * stepX + 0.5f * outX, y + 2f * stepY + 0.5f * outY, -outX, -outY, 0.75f, toDark: true, out var lowEdgeX, out var lowEdgeY))
        {
            var length = (float)Math.Sqrt(stepX * stepX + stepY * stepY);
            var edgeX = lowEdgeX - topEdgeX;
            var edgeY = lowEdgeY - topEdgeY;
            var edgeLength = (float)Math.Sqrt(edgeX * edgeX + edgeY * edgeY);
            if (edgeLength > length)
            {
                stepX = edgeX / edgeLength * length;
                stepY = edgeY / edgeLength * length;
            }
        }
        var walk = new EdgeWalk(x - 0.5f * stepX, y - 0.5f * stepY, 0f, stepX, stepY, outX, outY);
        var unused = new ProjectiveFit(0d, 0d, 1d);
        var usedTrend = false;
        TryTraceEdge(luminance, width, height, level, RmQRModulePlacer.GetFunctionTemplate(version), symbolWidth, alongRow: false, line: symbolWidth - 1, outward: 1, first: 0, last: symbolHeight - 6, ref walk, ref unused, points, useTrend: false, ref usedTrend);
    }

    /// <summary>A trace along one edge line: where the line's centre is at boundary <see cref="Index"/>, a module along it, and a module outward, in pixels.</summary>
    private struct EdgeWalk
    {
        public float X;
        public float Y;
        public float Index;
        public float StepX;
        public float StepY;
        public float OutX;
        public float OutY;

        public EdgeWalk(float x, float y, float index, float stepX, float stepY, float outX, float outY)
        {
            X = x;
            Y = y;
            Index = index;
            StepX = stepX;
            StepY = stepY;
            OutX = outX;
            OutY = outY;
        }

        /// <summary>Starting at grid (<paramref name="gridX"/>, <paramref name="gridY"/>) as the finder's frame predicts it.</summary>
        public static EdgeWalk At(float centerX, float centerY, float uX, float uY, float vX, float vY, float gridX, float gridY, float index, float stepX, float stepY, float outX, float outY)
            => new(
                centerX + (gridX - FinderCenter) * uX + (gridY - FinderCenter) * vX,
                centerY + (gridX - FinderCenter) * uY + (gridY - FinderCenter) * vY,
                index, stepX, stepY, outX, outY);
    }

    /// <summary>
    /// Traces the dark runs of row or column <paramref name="line"/> from module <paramref name="first"/> to <paramref name="last"/>: each run's two ends, found near where the step puts them, and the symbol's outer edge beside it, found from the quiet zone inward.
    /// Both ends of every run go into <paramref name="fit"/>, and a row's outer edges too, since the corners are read off that boundary. The step is measured again from each run, and the line's centre put back half a module inside the outer edge.
    /// Each end also goes to <paramref name="points"/> at its boundary, moved across the line as the run's outer edge puts the centre line.
    /// When enabled, a row looks for missed runs on the trend fitted to its measured near ends (<see cref="EdgeTrend"/>).
    /// </summary>
    private static bool TryTraceEdge(ReadOnlySpan<byte> luminance, int width, int height, float level, ReadOnlySpan<byte> template, int symbolWidth, bool alongRow, int line, int outward, int first, int last, ref EdgeWalk walk, ref ProjectiveFit fit, Span<float> points, bool useTrend, ref bool usedTrend)
    {
        // The outward scan runs square to the line, at the module height across it the frame gives: along a sheared finder's column it would cross a run's side, not the symbol's edge
        var stepLength = (float)Math.Sqrt(walk.StepX * walk.StepX + walk.StepY * walk.StepY);
        var cross = walk.StepX * walk.OutY - walk.StepY * walk.OutX;
        var outHeight = Math.Abs(cross) / stepLength;
        var side = cross < 0f ? -1f : 1f;
        walk.OutX = -walk.StepY / stepLength * outHeight * side;
        walk.OutY = walk.StepX / stepLength * outHeight * side;
        var centre = line + 0.5f;
        var edge = line + 0.5f + 0.5f * outward;

        var measured = 0;
        var misses = 0;
        // The last run measured: its start, its near end and how far across its ends lie from the centre line
        var lastStart = -1;
        float lastNearX = 0f, lastNearY = 0f, lastAcrossX = 0f, lastAcrossY = 0f;
        // Where a column's last run put the walk once its outer edge was met
        var lastPlaced = -1f;
        float lastPlacedX = 0f, lastPlacedY = 0f;
        // The last measured boundary limits how far the trend can look for a run.
        var trend = default(EdgeTrend);
        var fromTrend = false;
        var lostFrom = 0;
        var k = first;
        while (k <= last)
        {
            if (!ExpectedDark(template, symbolWidth, alongRow, line, k))
            {
                k++;
                continue;
            }
            var start = k;
            while (k < last && ExpectedDark(template, symbolWidth, alongRow, line, k + 1))
                k++;
            var end = k + 1;
            k++;

            var modules = end - start;
            float predictedX, predictedY, stepX, stepY;
            if (fromTrend)
            {
                if (start - lostFrom > MaxLostModules)
                    return false;
                usedTrend = true;
                trend.At(start, out predictedX, out predictedY, out stepX, out stepY);
            }
            else
            {
                predictedX = walk.X + (start - walk.Index) * walk.StepX;
                predictedY = walk.Y + (start - walk.Index) * walk.StepY;
                stepX = walk.StepX;
                stepY = walk.StepY;
            }
            // Each end within a module of where it is expected: the runs either side start and end two modules off or more.
            // The far end is expected from the near one, a little further out along a longer run: the step's error grows with the run, not with the distance walked
            var near = TryNearestCrossing(luminance, width, height, level, predictedX, predictedY, stepX, stepY, 1f, toDark: true, out var nearX, out var nearY);
            if (!near || !TryNearestCrossing(luminance, width, height, level, nearX + modules * stepX, nearY + modules * stepY, stepX, stepY, 1f + 0.05f * modules, toDark: false, out var farX, out var farY))
            {
                // A run missed stays out of the fit and the walk, and only its edge points are kept where the pitch finds its far end
                if (near && !points.IsEmpty && lastStart >= 0 && TryFarEndByPitch(luminance, width, height, level, nearX, nearY, modules, start, lastStart, lastNearX, lastNearY, out farX, out farY))
                {
                    points[2 * start] = nearX + lastAcrossX;
                    points[2 * start + 1] = nearY + lastAcrossY;
                    points[2 * end] = farX + lastAcrossX;
                    points[2 * end + 1] = farY + lastAcrossY;
                }
                if (++misses == 1 && useTrend)
                {
                    fromTrend = EdgeTrend.TryFit(points, template, symbolWidth, line, first, (int)walk.Index, walk.StepX, walk.StepY, out trend);
                    lostFrom = (int)walk.Index;
                }
                if (misses > MaxMissedRuns && !fromTrend)
                    return false;
                continue;
            }
            fromTrend = false;
            misses = 0;
            measured++;

            var middleX = (nearX + farX) * 0.5f;
            var middleY = (nearY + farY) * 0.5f;
            var outer = TryNearestCrossing(luminance, width, height, level, middleX + 0.5f * walk.OutX, middleY + 0.5f * walk.OutY, -walk.OutX, -walk.OutY, 0.45f, toDark: true, out var outerX, out var outerY);
            if (alongRow)
            {
                fit.Add(start, centre, nearX, nearY);
                fit.Add(end, centre, farX, farY);
                if (outer)
                    fit.Add((start + end) * 0.5f, edge, outerX, outerY);
            }
            else
            {
                fit.Add(centre, start, nearX, nearY);
                fit.Add(centre, end, farX, farY);
            }

            // The step moves halfway to this run's own, which spreads one edge's error over the runs after it
            var previousStepX = walk.StepX;
            var previousStepY = walk.StepY;
            walk.StepX = 0.5f * (walk.StepX + (farX - nearX) / modules);
            walk.StepY = 0.5f * (walk.StepY + (farY - nearY) / modules);
            var length = (float)Math.Sqrt(walk.StepX * walk.StepX + walk.StepY * walk.StepY);
            walk.OutX = -walk.StepY / length * outHeight * side;
            walk.OutY = walk.StepX / length * outHeight * side;

            // On from the far end, moved across the line to half a module inside the outer edge
            walk.X = farX;
            walk.Y = farY;
            walk.Index = end;
            if (outer)
            {
                var offX = outerX - 0.5f * walk.OutX - middleX;
                var offY = outerY - 0.5f * walk.OutY - middleY;
                var along = (offX * walk.StepX + offY * walk.StepY) / (length * length);
                walk.X += offX - along * walk.StepX;
                walk.Y += offY - along * walk.StepY;
                // A run's ends are looked for along the step, so they never turn it. A column bowed by a bend turns, and its outer edges place the walk on it run by run, so the step moves halfway to the line through the last two places instead
                if (!alongRow)
                {
                    if (lastPlaced >= 0f)
                    {
                        walk.StepX = 0.5f * (previousStepX + (walk.X - lastPlacedX) / (end - lastPlaced));
                        walk.StepY = 0.5f * (previousStepY + (walk.Y - lastPlacedY) / (end - lastPlaced));
                        length = (float)Math.Sqrt(walk.StepX * walk.StepX + walk.StepY * walk.StepY);
                        walk.OutX = -walk.StepY / length * outHeight * side;
                        walk.OutY = walk.StepX / length * outHeight * side;
                    }
                    lastPlaced = end;
                    lastPlacedX = walk.X;
                    lastPlacedY = walk.Y;
                }
            }
            if (!points.IsEmpty)
            {
                lastStart = start;
                lastNearX = nearX;
                lastNearY = nearY;
                lastAcrossX = walk.X - farX;
                lastAcrossY = walk.Y - farY;
                points[2 * start] = nearX + lastAcrossX;
                points[2 * start + 1] = nearY + lastAcrossY;
                points[2 * end] = walk.X;
                points[2 * end + 1] = walk.Y;
            }
        }
        // A longer gap at the end would leave the far corner to extrapolation.
        return measured > 0 && misses <= MaxMissedRuns;
    }

    /// <summary>
    /// Where a row's runs lie past the near ends a trace met on it: their distance along the row's direction where it was lost, and across it, each a polynomial in the column boundary fitted to those near ends by least squares.
    /// </summary>
    /// <remarks>
    /// A lens moves each point outward by the cube of its distance from the centre, so along a straight row its image moves by a cubic in the boundary, and across the row by a quadratic, the row's bow. Perspective bends either little further.
    /// The pitch peaks where the row passes nearest the centre. A cubic follows it through that turn, where a quadratic, like the step a trace carries, keeps on, and over eight modules that is a module off: the run beside the one expected is met.
    /// Below <see cref="CubicSpan"/> modules from the first measured near end to the last run's far end, a cubic swings. The fit uses at most a quadratic there.
    /// Across the row a point is placed by its run's outer edge, which scatters it by a few tenths of a pixel. A cubic through those drifts nearly half a module across within eight modules, onto the next row, so the fit across stays a degree below the fit along.
    /// Near ends only: a dark run measures long under blur, which moves its far end and leaves the pitch from one near end to the next.
    /// </remarks>
    private struct EdgeTrend
    {
        /// <summary>Minimum span from the first measured near end to the last run's far end for a cubic fit.</summary>
        private const int CubicSpan = 20;

        /// <summary>Boundaries go into the sums in units of this many modules, which keeps the sixth powers near the first.</summary>
        private const double Unit = 16d;

        private float _origin;
        private float _alongX, _alongY;
        private float _a0, _a1, _a2, _a3;
        private float _c0, _c1, _c2;

        /// <summary>
        /// The trend of the near ends in <paramref name="points"/>, laid out as <see cref="TryTracePerimeter"/> lays out a row's, at boundaries <paramref name="first"/> to <paramref name="from"/>: each the start of a dark run of row <paramref name="line"/> of <paramref name="template"/>.
        /// Along and across the direction (<paramref name="directionX"/>, <paramref name="directionY"/>). False on fewer than three.
        /// </summary>
        public static bool TryFit(ReadOnlySpan<float> points, ReadOnlySpan<byte> template, int symbolWidth, int line, int first, int from, float directionX, float directionY, out EdgeTrend trend)
        {
            trend = default;
            var length = (float)Math.Sqrt(directionX * directionX + directionY * directionY);
            var alongX = directionX / length;
            var alongY = directionY / length;
            // Σ tⁿ for n = 0 to 6, then Σ along·tⁿ and Σ across·tⁿ for n = 0 to 3, t a boundary's distance from from
            Span<double> sums = stackalloc double[15];
            var lowest = from;
            var count = 0;
            for (var b = Math.Min(from, symbolWidth - 1); b >= first; b--)
            {
                if (float.IsNaN(points[2 * b]) || !ExpectedDark(template, symbolWidth, true, line, b) || b > first && ExpectedDark(template, symbolWidth, true, line, b - 1))
                    continue;
                lowest = b;
                count++;
                var along = (double)points[2 * b] * alongX + (double)points[2 * b + 1] * alongY;
                var across = (double)points[2 * b + 1] * alongX - (double)points[2 * b] * alongY;
                var t = (b - from) / Unit;
                var power = 1d;
                for (var n = 0; n <= 6; n++)
                {
                    sums[n] += power;
                    if (n <= 3)
                    {
                        sums[7 + n] += along * power;
                        sums[11 + n] += across * power;
                    }
                    power *= t;
                }
            }
            // One near end more than the coefficients, so that the fit is not a curve through every point
            var degree = Math.Min(from - lowest >= CubicSpan ? 3 : 2, count - 2);
            if (degree < 1)
                return false;

            Span<double> a = stackalloc double[4];
            Span<double> c = stackalloc double[4];
            if (!TrySolve(sums, degree + 1, 7, a) || !TrySolve(sums, degree, 11, c))
                return false;
            trend._origin = from;
            trend._alongX = alongX;
            trend._alongY = alongY;
            trend._a0 = (float)a[0];
            trend._a1 = (float)a[1];
            trend._a2 = (float)a[2];
            trend._a3 = (float)a[3];
            trend._c0 = (float)c[0];
            trend._c1 = (float)c[1];
            trend._c2 = (float)c[2];
            return true;
        }

        /// <summary>
        /// The polynomial of degree <paramref name="size"/> - 1 whose normal equations are the power sums in <paramref name="sums"/> and the right-hand sides from <paramref name="right"/>, its coefficients per module.
        /// Gauss-Jordan without pivoting: the matrix is positive definite, so its pivots stay positive.
        /// </summary>
        private static bool TrySolve(ReadOnlySpan<double> sums, int size, int right, Span<double> coefficients)
        {
            Span<double> m = stackalloc double[4 * 5];
            for (var i = 0; i < size; i++)
            {
                for (var j = 0; j < size; j++)
                    m[i * 5 + j] = sums[i + j];
                m[i * 5 + 4] = sums[right + i];
            }
            for (var i = 0; i < size; i++)
            {
                var pivot = m[i * 5 + i];
                if (!(pivot > 1e-12 * sums[0]))
                    return false;
                for (var row = 0; row < size; row++)
                {
                    if (row == i)
                        continue;
                    var factor = m[row * 5 + i] / pivot;
                    for (var j = i; j < 5; j++)
                        m[row * 5 + j] -= factor * m[i * 5 + j];
                }
            }
            var scale = 1d;
            for (var i = 0; i < size; i++)
            {
                coefficients[i] = m[i * 5 + 4] / m[i * 5 + i] / scale;
                scale *= Unit;
            }
            return true;
        }

        /// <summary>The trend's point at boundary <paramref name="boundary"/>, and its pitch there, a module along the row.</summary>
        public readonly void At(float boundary, out float x, out float y, out float stepX, out float stepY)
        {
            var t = boundary - _origin;
            var along = _a0 + t * (_a1 + t * (_a2 + t * _a3));
            var across = _c0 + t * (_c1 + t * _c2);
            var alongStep = _a1 + t * (2f * _a2 + 3f * t * _a3);
            var acrossStep = _c1 + 2f * t * _c2;
            x = along * _alongX - across * _alongY;
            y = along * _alongY + across * _alongX;
            stepX = alongStep * _alongX - acrossStep * _alongY;
            stepY = alongStep * _alongY + acrossStep * _alongX;
        }
    }

    /// <summary>
    /// The far end of a run whose near end is at (<paramref name="nearX"/>, <paramref name="nearY"/>), where the pitch from the near end of the last run measured puts it.
    /// </summary>
    /// <remarks>
    /// A dark run measures long under blur, and the step it moves carries that, so a long run's far end can fall outside the window the step puts round it.
    /// Near ends are like edges, which blur moves alike. Through a lens the pitch shrinks toward a wide symbol's ends, and the corner run is the one most off.
    /// </remarks>
    private static bool TryFarEndByPitch(ReadOnlySpan<byte> luminance, int width, int height, float level, float nearX, float nearY, int modules, int start, int lastStart, float lastNearX, float lastNearY, out float farX, out float farY)
    {
        var pitchX = (nearX - lastNearX) / (start - lastStart);
        var pitchY = (nearY - lastNearY) / (start - lastStart);
        return TryNearestCrossing(luminance, width, height, level, nearX + modules * pitchX, nearY + modules * pitchY, pitchX, pitchY, 1f + 0.05f * modules, toDark: false, out farX, out farY);
    }

    private static bool ExpectedDark(ReadOnlySpan<byte> template, int symbolWidth, bool alongRow, int line, int k)
        => (alongRow ? template[line * symbolWidth + k] : template[k * symbolWidth + line]) != 0;

    /// <summary>
    /// The crossing of <paramref name="level"/> nearest (<paramref name="x"/>, <paramref name="y"/>) between it ∓ <paramref name="half"/> of (<paramref name="dx"/>, <paramref name="dy"/>), light to dark or dark to light in that direction, interpolated between the samples either side.
    /// Of two crossings as near, the one toward −(<paramref name="dx"/>, <paramref name="dy"/>).
    /// </summary>
    /// <remarks>
    /// The samples are taken outward from the middle, and stop once no pair further out can hold a nearer crossing: a trace predicts most edges within a sample or two.
    /// </remarks>
    internal static bool TryNearestCrossing(ReadOnlySpan<byte> luminance, int width, int height, float level, float x, float y, float dx, float dy, float half, bool toDark, out float crossingX, out float crossingY)
    {
        crossingX = 0f;
        crossingY = 0f;
        var length = (float)Math.Sqrt(dx * dx + dy * dy);
        if (!(length >= 0.5f))
            return false;
        // A pixel at most, and a third of a module where modules are under three pixels
        var spacing = Math.Min(1f, 0.34f * length);
        var steps = Math.Max(2, (int)Math.Ceiling(2f * half * length / spacing));
        var startX = x - half * dx;
        var startY = y - half * dy;
        var stepX = 2f * half * dx / steps;
        var stepY = 2f * half * dy / steps;
        if (startX < 0f || startY < 0f || startX >= width || startY >= height
            || startX + steps * stepX < 0f || startY + steps * stepY < 0f || startX + steps * stepX >= width || startY + steps * stepY >= height)
        {
            return false;
        }

        // Samples lo..hi are taken, and pair i is samples i − 1 and i, its crossing at i − 1 plus a fraction
        var middle = steps * 0.5f;
        var lo = steps / 2;
        var hi = lo;
        var valueLo = LuminanceSampler.Bilinear(luminance, width, height, startX + lo * stepX, startY + lo * stepY);
        var valueHi = valueLo;
        var nearest = float.MaxValue;
        var nearestPair = 0;
        var nearestPosition = 0f;
        if ((steps & 1) != 0)
        {
            hi++;
            valueHi = LuminanceSampler.Bilinear(luminance, width, height, startX + hi * stepX, startY + hi * stepY);
            Consider(valueLo, valueHi, hi, level, toDark, middle, ref nearest, ref nearestPair, ref nearestPosition);
        }
        while (lo > 0 || hi < steps)
        {
            if (hi < steps)
            {
                var value = LuminanceSampler.Bilinear(luminance, width, height, startX + (hi + 1) * stepX, startY + (hi + 1) * stepY);
                Consider(valueHi, value, hi + 1, level, toDark, middle, ref nearest, ref nearestPair, ref nearestPosition);
                hi++;
                valueHi = value;
            }
            if (lo > 0)
            {
                var value = LuminanceSampler.Bilinear(luminance, width, height, startX + (lo - 1) * stepX, startY + (lo - 1) * stepY);
                Consider(value, valueLo, lo, level, toDark, middle, ref nearest, ref nearestPair, ref nearestPosition);
                lo--;
                valueLo = value;
            }
            // No pair further out comes nearer than this, and one exactly this near toward the start would win the tie
            if (nearestPair != 0 && nearest < hi - middle)
                break;
        }
        if (nearestPair == 0)
            return false;

        crossingX = startX + nearestPosition * stepX;
        crossingY = startY + nearestPosition * stepY;
        return true;

        static void Consider(float previous, float value, int pair, float level, bool toDark, float middle, ref float nearest, ref int nearestPair, ref float nearestPosition)
        {
            if (!(toDark ? previous >= level && value < level : previous < level && value >= level))
                return;
            var position = pair - 1 + (previous - level) / (previous - value);
            var offset = Math.Abs(position - middle);
            if (offset < nearest || offset == nearest && pair < nearestPair)
            {
                nearest = offset;
                nearestPair = pair;
                nearestPosition = position;
            }
        }
    }
}
