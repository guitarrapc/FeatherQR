#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
#endif

namespace FeatherQR.Internals.StandardQR;

/// <summary>
/// Locates the bottom-right alignment pattern (5×5: dark ring, light ring, dark center) near its predicted position, providing the fourth correspondence point for perspective sampling.
/// </summary>
/// <remarks>
/// The scan matches the light-dark-light run triple through the pattern center (inner ring, center module, inner ring, one module each).
/// Unlike the outer dark ring, those three runs are fully owned by the pattern: adjacent dark data modules can merge with the border ring and stretch its runs, but never touch the inner ones.
/// Candidates are cross-checked vertically with the same signature.
/// The search stays inside a small window around the prediction, 1-module runs are everywhere in QR data, so an unconstrained search would drown in false positives.
/// Version 1 symbols have no alignment pattern and callers sample the parallelogram of the finder centres, then the finders' frame.
/// </remarks>
internal static partial class AlignmentPatternFinder
{
    /// <summary>
    /// Searches a window around the expected position for the alignment pattern.
    /// </summary>
    /// <param name="luminance">Grayscale pixels, row-major.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="threshold">Binarization threshold (dark = below).</param>
    /// <param name="expectedX">Predicted center x in pixels.</param>
    /// <param name="expectedY">Predicted center y in pixels.</param>
    /// <param name="moduleSize">Estimated module size in pixels.</param>
    /// <param name="axisX">Per-module pixel vector along the grid x axis (from the finder geometry).</param>
    /// <param name="axisY">Per-module pixel vector along the grid y axis.</param>
    /// <param name="allowanceModules">Search half-window in modules around the prediction.</param>
    /// <param name="centerX">Found center x.</param>
    /// <param name="centerY">Found center y.</param>
    /// <returns>True when a cross-checked alignment pattern was found in the window. The one nearest the prediction is returned.</returns>
    public static bool TryFind(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float expectedX, float expectedY, float moduleSize, (float X, float Y) axisX, (float X, float Y) axisY, float allowanceModules, out float centerX, out float centerY)
        => TryFindCore<DispatchedRowScan>(luminance, width, height, threshold, expectedX, expectedY, moduleSize, axisX, axisY, allowanceModules, out centerX, out centerY);

    /// <summary>Scalar-scan entry for kernel parity tests. It behaves as <see cref="TryFind"/> does.</summary>
    /// <remarks>The row scan is a type argument, so <see cref="TryFind"/> carries no branch for this entry.</remarks>
    internal static bool TryFindScalar(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float expectedX, float expectedY, float moduleSize, (float X, float Y) axisX, (float X, float Y) axisY, float allowanceModules, out float centerX, out float centerY)
        => TryFindCore<ScalarRowScan>(luminance, width, height, threshold, expectedX, expectedY, moduleSize, axisX, axisY, allowanceModules, out centerX, out centerY);

    private static bool TryFindCore<TScan>(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float expectedX, float expectedY, float moduleSize, (float X, float Y) axisX, (float X, float Y) axisY, float allowanceModules, out float centerX, out float centerY)
        where TScan : struct, IRowScan
    {
        var scan = default(TScan);
        centerX = 0;
        centerY = 0;

        var allowance = allowanceModules * moduleSize;
        var minX = Math.Max(0, (int)(expectedX - allowance));
        var maxX = Math.Min(width - 1, (int)(expectedX + allowance));
        var minY = Math.Max(0, (int)(expectedY - allowance));
        var maxY = Math.Min(height - 1, (int)(expectedY + allowance));
        if (maxX - minX < 3 * moduleSize || maxY - minY < 3 * moduleSize)
            return false;

        // Scan rows outward from the middle of the window and keep the cross-checked hit nearest the prediction: data can pass every check too, and the first hit in scan order can be a false one while the real pattern sits on the prediction.
        // A row farther than the best hit plus the cross check's recentering (under a module and a pixel) cannot beat it.
        // Row stride: the pattern's center dark run is ~1 module tall, so scanning every half-run-th row cannot miss it, and the vertical cross-check recenters exactly regardless of which row inside the run was hit.
        var expected = ExpectedRuns.FromAxes(axisX, axisY, moduleSize);
        // A hit counts when its centre lies within the allowance of the prediction on both image axes, whichever row met it.
        // The row is read past the window's sides by what the runs around such a centre span: half the centre run and a light run are under three modules.
        var reach = (int)(3f * expected.Row) + 1;
        var window = new RowWindow(Math.Max(0, minX - reach), Math.Min(width - 1, maxX + reach), expectedX, expectedY, allowance);
        var best = new NearestHit(expectedX, expectedY);
        var step = Math.Max(1, (int)(expected.Column / 2f));
        var midY = (minY + maxY) / 2;
        for (var offset = 0; midY + offset <= maxY || midY - offset >= minY; offset += step)
        {
            if (best.Found && offset - Math.Abs(midY - expectedY) - expected.Column - 1f > best.Distance)
                break;

            if (midY + offset <= maxY)
                scan.ScanRow(luminance, width, height, threshold, midY + offset, window, expected, axisX, axisY, ref best);
            if (offset != 0 && midY - offset >= minY)
                scan.ScanRow(luminance, width, height, threshold, midY - offset, window, expected, axisX, axisY, ref best);
        }

        if (!best.Found)
            return false;

        // Each row hit centers x on its own row, and a row off the pattern's middle cuts the center module short, so the nearest of them leans toward the prediction. Re-center x on the dark run of the refined center row.
        centerX = RecenterX(luminance, width, height, threshold, best.X, best.Y, expected.Row);
        centerY = best.Y;
        return true;
    }

    internal static float RecenterX(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float x, float y, float rowModule)
    {
        var row = (int)y;
        var column = (int)x;
        if (row < 0 || row >= height || column < 0 || column >= width || luminance[row * width + column] >= threshold)
            return x;

        var left = column;
        while (left > 0 && luminance[row * width + left - 1] < threshold)
            left--;
        var right = column;
        while (right < width - 1 && luminance[row * width + right + 1] < threshold)
            right++;

        // A run longer than two modules has merged with something: keep the row hit
        return right - left + 1 < 2f * rowModule ? (left + right + 1) / 2f : x;
    }

    /// <summary>
    /// Pixel length of one module crossed along an image row and along an image column through the pattern's center.
    /// A rotated square is crossed obliquely, up to √2 modules long at 45°, so the length comes from the grid axes rather than the module size.
    /// </summary>
    private readonly struct ExpectedRuns(float row, float column)
    {
        public float Row { get; } = row;
        public float Column { get; } = column;

        public static ExpectedRuns FromAxes((float X, float Y) axisX, (float X, float Y) axisY, float moduleSize)
        {
            // Grid step per pixel along the image x and y axes: columns of the inverse of [axisX axisY].
            // A line through a unit cell's center stays inside it for 1 / max(|gx|, |gy|) pixels.
            var determinant = axisX.X * axisY.Y - axisY.X * axisX.Y;
            if (Math.Abs(determinant) < 1e-6f)
                return new ExpectedRuns(moduleSize, moduleSize);

            var rowGx = axisY.Y / determinant;
            var rowGy = -axisX.Y / determinant;
            var columnGx = -axisY.X / determinant;
            var columnGy = axisX.X / determinant;
            return new ExpectedRuns(
                1f / Math.Max(Math.Abs(rowGx), Math.Abs(rowGy)),
                1f / Math.Max(Math.Abs(columnGx), Math.Abs(columnGy)));
        }
    }

    /// <summary>The pixels a row scan reads, and the window a hit's centre must lie in.</summary>
    private readonly struct RowWindow(int start, int end, float expectedX, float expectedY, float allowance)
    {
        private readonly float _expectedX = expectedX;
        private readonly float _expectedY = expectedY;
        private readonly float _allowance = allowance;

        /// <summary>First pixel read.</summary>
        public int Start { get; } = start;

        /// <summary>Last pixel read.</summary>
        public int End { get; } = end;

        /// <summary>Whether a centre at <paramref name="x"/> lies within the allowance of the prediction across image columns.</summary>
        public bool HoldsColumn(float x) => Math.Abs(x - _expectedX) <= _allowance;

        /// <summary>Whether a centre at <paramref name="y"/> lies within the allowance of the prediction across image rows.</summary>
        public bool HoldsRow(float y) => Math.Abs(y - _expectedY) <= _allowance;
    }

    /// <summary>The cross-checked hit nearest the predicted center so far.</summary>
    private struct NearestHit(float expectedX, float expectedY)
    {
        public bool Found;
        public float X;
        public float Y;
        private float _distanceSquared = float.MaxValue;

        public readonly float Distance => (float)Math.Sqrt(_distanceSquared);

        /// <summary>Whether a hit at <paramref name="x"/> could be nearer than the best so far. The cross check keeps a candidate's x, so its distance is at least the one across.</summary>
        public readonly bool CouldTake(float x)
        {
            var dx = x - expectedX;
            return dx * dx < _distanceSquared;
        }

        /// <summary>Where a row needs reading from: a candidate centred under <paramref name="span"/> right of where its light run starts, so one starting farther left lies farther across than the best hit.</summary>
        public readonly int FirstColumn(int start, float span)
            => Found ? Math.Max(start, (int)(expectedX - Distance - span) - 1) : start;

        /// <summary>Whether a candidate centred right of <paramref name="x"/> lies farther across than the best hit.</summary>
        public readonly bool IsPast(float x)
        {
            var dx = x - expectedX;
            return dx >= 0 && dx * dx >= _distanceSquared;
        }

        public void Offer(float x, float y)
        {
            var dx = x - expectedX;
            var dy = y - expectedY;
            var distanceSquared = dx * dx + dy * dy;
            if (distanceSquared < _distanceSquared)
            {
                _distanceSquared = distanceSquared;
                X = x;
                Y = y;
                Found = true;
            }
        }
    }

    private interface IRowScan
    {
        void ScanRow(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int y, in RowWindow window, ExpectedRuns expected, (float X, float Y) axisX, (float X, float Y) axisY, ref NearestHit best);
    }

    /// <summary>The shipped row scan: the vector mask walk where a row holds a block, the scalar walk elsewhere.</summary>
    private readonly struct DispatchedRowScan : IRowScan
    {
        public void ScanRow(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int y, in RowWindow window, ExpectedRuns expected, (float X, float Y) axisX, (float X, float Y) axisY, ref NearestHit best)
        {
#if NET8_0_OR_GREATER
            // SIMD path: classify pixels into a dark bitmask with vector compares (32 per AVX2 compare, 64 per NEON fold, 16 per 128-bit compare), then walk RUNS via tzcnt instead of pixels. Vector256 acceleration implies Vector128, so one gate covers x64, ARM64 and WASM SIMD.
            if (Vector128.IsHardwareAccelerated && window.End - window.Start + 1 >= 16)
            {
                ScanRowMask(luminance, width, height, threshold, y, window, expected, axisX, axisY, ref best);
                return;
            }
#endif
            ScanRowScalar(luminance, width, height, threshold, y, window, expected, axisX, axisY, ref best);
        }
    }

    private readonly struct ScalarRowScan : IRowScan
    {
        public void ScanRow(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int y, in RowWindow window, ExpectedRuns expected, (float X, float Y) axisX, (float X, float Y) axisY, ref NearestHit best)
            => ScanRowScalar(luminance, width, height, threshold, y, window, expected, axisX, axisY, ref best);
    }

    private static void ScanRowScalar(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, int y, in RowWindow window, ExpectedRuns expected, (float X, float Y) axisX, (float X, float Y) axisY, ref NearestHit best)
    {
        // The row up to the window's last pixel, so each run's loop bound is the span's length.
        var row = luminance.Slice(y * width, window.End + 1);
        // A light run and the centre run after it span under three modules, so a run cut at the first column read yields no candidate nearer than the best hit.
        var x = best.FirstColumn(window.Start, 3f * expected.Row);

        // A window starts with a light run, so dark pixels before the first light one open none.
        while (x < row.Length && row[x] < threshold)
            x++;
        var start = x;
        while (x < row.Length && row[x] >= threshold)
            x++;
        var lightBefore = x - start;
        start = x;
        while (x < row.Length && row[x] < threshold)
            x++;
        var dark = x - start;

        while (x < row.Length)
        {
            start = x;
            while (x < row.Length && row[x] >= threshold)
                x++;
            var lightAfter = x - start;

            // The window [light, dark, light] is complete only when a dark pixel follows it.
            if (x == row.Length)
                return;

            var candidateX = x - lightAfter - dark / 2f;
            if (window.HoldsColumn(candidateX)
                && IsAlignmentRatio(lightBefore, dark, lightAfter, expected.Row)
                && best.CouldTake(candidateX)
                && TryCrossCheck(luminance, width, height, threshold, candidateX, y, expected.Column, axisX, axisY, out var centerX, out var centerY)
                && window.HoldsRow(centerY))
                best.Offer(centerX, centerY);

            // Every later candidate is centred right of x.
            if (best.IsPast(x))
                return;

            lightBefore = lightAfter;
            start = x;
            while (x < row.Length && row[x] < threshold)
                x++;
            dark = x - start;
        }
    }

    /// <summary>
    /// Each light run plus the dark run must be within 50% of two modules, and no run longer than two.
    /// </summary>
    /// <remarks>
    /// A light and a dark run together span two edges of the same polarity, which grey edge pixels on one side of the threshold shift together, so the pair keeps its length where each run on its own gains or loses a pixel.
    /// </remarks>
    private static bool IsAlignmentRatio(int lightBefore, int dark, int lightAfter, float run)
    {
        var pair = 2f * run;
        return Math.Abs(lightBefore + dark - pair) < run
            && Math.Abs(dark + lightAfter - pair) < run
            && lightBefore < pair && dark < pair && lightAfter < pair;
    }

    /// <summary>
    /// Confirms the light-dark-light signature vertically through the candidate center and refines the center's y coordinate.
    /// </summary>
    internal static bool TryCrossCheck(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float candidateX, int candidateY, float columnModule, (float X, float Y) axisX, (float X, float Y) axisY, out float centerX, out float centerY)
    {
        centerX = 0;
        centerY = 0;

        var x = (int)candidateX;
        if (x < 0 || x >= width)
            return false;

        var limit = (int)(columnModule * 2f) + 1;

        // Middle dark run, walking up then down from the candidate row
        var up = 0;
        var y = candidateY;
        while (y >= 0 && up <= limit && luminance[y * width + x] < threshold)
        {
            up++;
            y--;
        }
        if (y < 0 || up == 0 || up > limit)
            return false;
        var lightUp = 0;
        while (y >= 0 && lightUp <= limit && luminance[y * width + x] >= threshold)
        {
            lightUp++;
            y--;
        }
        if (lightUp == 0)
            return false;

        var down = 0;
        y = candidateY + 1;
        while (y < height && down <= limit && luminance[y * width + x] < threshold)
        {
            down++;
            y++;
        }
        if (y >= height || down > limit)
            return false;
        var lightDown = 0;
        while (y < height && lightDown <= limit && luminance[y * width + x] >= threshold)
        {
            lightDown++;
            y++;
        }
        if (lightDown == 0)
            return false;

        // Vertically too, each light ring plus the dark center must span ~2 modules.
        // One module of tolerance covers pixel quantization and mild perspective.
        var vertical = up + down;
        var pair = 2f * columnModule;
        if (Math.Abs(lightUp + vertical - pair) >= columnModule || Math.Abs(vertical + lightDown - pair) >= columnModule)
            return false;

        var refinedY = candidateY + (down - up) / 2f + 1f;

        // Ring check: the light-dark-light core signature also matches any isolated dark data module (light on all four sides), extremely common in data areas, and a false positive here shears the whole sampling transform.
        // Only the real pattern has both rings around its center: the eight samples at ±1 module light and the eight at ±2 modules dark.
        if (!IsRingPattern(luminance, width, height, threshold, candidateX, refinedY, axisX, axisY))
            return false;

        centerX = candidateX;
        centerY = refinedY;
        return true;
    }

    private static bool IsRingPattern(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float centerX, float centerY, (float X, float Y) axisX, (float X, float Y) axisY)
        => IsRing(luminance, width, height, threshold, centerX, centerY, axisX, axisY, 1f, dark: false)
            && IsRing(luminance, width, height, threshold, centerX, centerY, axisX, axisY, 2f, dark: true);

    private static bool IsRing(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float centerX, float centerY, (float X, float Y) axisX, (float X, float Y) axisY, float distance, bool dark)
    {
        // Ring samples follow the GRID axes (from the finder geometry), not the image axes: under rotation, image-axis offsets land outside the rotated rings and reject the true pattern.
        for (var stepY = -1; stepY <= 1; stepY++)
        {
            for (var stepX = -1; stepX <= 1; stepX++)
            {
                if (stepX == 0 && stepY == 0)
                    continue; // center already validated

                var x = (int)(centerX + distance * (stepX * axisX.X + stepY * axisY.X));
                var y = (int)(centerY + distance * (stepX * axisX.Y + stepY * axisY.Y));
                if (x < 0 || x >= width || y < 0 || y >= height)
                    return false;
                // A sample on a pixel edge can miss by rounding alone, so a miss is checked again in a second pass. A call inside this loop slowed it where nothing inlines.
                if (luminance[y * width + x] < threshold != dark)
                    return IsRingOnEdges(luminance, width, height, threshold, centerX, centerY, axisX, axisY, distance, dark);
            }
        }

        return true;
    }

    /// <summary>
    /// The ring check again, each sample matching when a pixel within float error of it matches. A sample on a pixel edge belongs to neither pixel, and which one truncation picks depends on rounding error in the axes.
    /// Off an edge the only such pixel is the one that holds the sample.
    /// </summary>
    private static bool IsRingOnEdges(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float centerX, float centerY, (float X, float Y) axisX, (float X, float Y) axisY, float distance, bool dark)
    {
        const float FloatError = 1f / 1024f;
        for (var stepY = -1; stepY <= 1; stepY++)
        {
            for (var stepX = -1; stepX <= 1; stepX++)
            {
                if (stepX == 0 && stepY == 0)
                    continue;

                var sampleX = centerX + distance * (stepX * axisX.X + stepY * axisY.X);
                var sampleY = centerY + distance * (stepX * axisX.Y + stepY * axisY.Y);
                if ((int)sampleX < 0 || (int)sampleX >= width || (int)sampleY < 0 || (int)sampleY >= height)
                    return false;
                // Truncation takes a sample up to a pixel left of or above the image, so the low bounds are clamped as well as the high ones.
                if (!AnyPixelMatches(luminance, width, threshold, Math.Max((int)(sampleX - FloatError), 0), Math.Min((int)(sampleX + FloatError), width - 1), Math.Max((int)(sampleY - FloatError), 0), Math.Min((int)(sampleY + FloatError), height - 1), dark))
                    return false;
            }
        }

        return true;
    }

    private static bool AnyPixelMatches(ReadOnlySpan<byte> luminance, int width, byte threshold, int firstX, int lastX, int firstY, int lastY, bool dark)
    {
        for (var y = firstY; y <= lastY; y++)
        {
            for (var x = firstX; x <= lastX; x++)
            {
                if (luminance[y * width + x] < threshold == dark)
                    return true;
            }
        }
        return false;
    }
}
