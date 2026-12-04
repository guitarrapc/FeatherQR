using FeatherQR.Internals.ImageDecoders;
using static FeatherQR.Internals.ImageDecoders.AttemptStatus;

namespace FeatherQR.Internals.RmQR;

internal static partial class RmQRImageDecoder
{
    /// <summary>
    /// How far an edge point must lie off the traced plane, in modules at the finder, for the plane's grid to be bent onto the edges.
    /// A grid bent less samples nearly the pixels of the plane's, which has just failed.
    /// </summary>
    private const float BendThreshold = 0.25f;

    /// <summary>
    /// Turns the edge points a trace met (<see cref="TryTracePerimeter"/>) into offsets, in place: each column boundary's from the traced plane <paramref name="transform"/> on the top row and on the bottom row, then each row boundary's on the left and right columns from that plane moved onto the two rows.
    /// The right column is traced here (<see cref="TraceRightColumn"/>), on <paramref name="luminance"/> at <paramref name="level"/>, from the top row's last module.
    /// True when an edge point the trace met lies <see cref="BendThreshold"/> or more off the plane, or a column's off the plane moved onto the rows.
    /// </summary>
    /// <remarks>
    /// A lens draws a wide symbol's module pitch shorter toward both ends, which no plane follows. The top and bottom rows are timing patterns across the whole width, so the trace has met nearly every column there.
    /// A card bent about the symbol's long axis bows its columns instead, and down a tall symbol a column strays from the straight line between its two ends. The left and right columns are timing patterns down the whole height, so their row boundaries measure how far, at each side.
    /// The trace starts past the finder, so the finder's own boundaries on the top row, on the bottom row of a symbol the finder spans and on the left column are placed by the frame measured at the finder (<paramref name="centerX"/> to <paramref name="vY"/>, as for the trace).
    /// A boundary the trace missed takes the offset interpolated between its measured neighbours. Past the last measured, a row holds that offset, and a column moves to none at an end it missed, where a row met the corner.
    /// A column moves the grid only between two corners the rows met, and only by its bow: what is left of its offsets once the straight line through them at the two rows' centre lines is taken away.
    /// A row that missed its corner holds its offset there from boundaries away, and a column that measures the corner right then disagrees with it, by up to 3.5 modules on barrel shots. Blended across the width, that disagreement moved the grid over half the symbol and lost renders the rows alone read.
    /// </remarks>
    internal static bool TryBendToEdges(ReadOnlySpan<byte> luminance, int width, int height, float level, in PerspectiveTransform transform, Span<float> edges, RmQRVersion version, float centerX, float centerY, float uX, float uY, float vX, float vY)
    {
        var symbolWidth = RmQRConstants.GetWidth(version);
        var symbolHeight = RmQRConstants.GetHeight(version);
        var limit = BendThreshold * (float)Math.Sqrt(Math.Min(uX * uX + uY * uY, vX * vX + vY * vY));
        var bent = false;
        // Whether the rows met each column's two corners: the finder places the top-left one, and spans the bottom-left one on a symbol 7 modules tall
        var leftCornersMet = symbolHeight == 7 || !float.IsNaN(edges[BottomEdgeOffset]);
        var rightCornersMet = !float.IsNaN(edges[2 * symbolWidth]) && !float.IsNaN(edges[BottomEdgeOffset + 2 * symbolWidth]);
        for (var line = 0; line < 2; line++)
        {
            var points = edges.Slice(line == 0 ? 0 : BottomEdgeOffset, 2 * (symbolWidth + 1));
            var v = line == 0 ? 0.5f : symbolHeight - 0.5f;
            var firstTraced = line == 0 || symbolHeight == 7 ? 8 : 0;
            for (var boundary = 0; boundary < firstTraced; boundary++)
            {
                points[2 * boundary] = centerX + (boundary - FinderCenter) * uX + (v - FinderCenter) * vX;
                points[2 * boundary + 1] = centerY + (boundary - FinderCenter) * uY + (v - FinderCenter) * vY;
            }
            for (var boundary = 0; boundary <= symbolWidth; boundary++)
            {
                if (float.IsNaN(points[2 * boundary]))
                    continue;
                transform.Transform(boundary, v, out var x, out var y);
                points[2 * boundary] -= x;
                points[2 * boundary + 1] -= y;
                bent |= boundary >= firstTraced && IsPast(points, boundary, limit);
            }
            if (!TryFillMissed(points, symbolWidth))
                return false;
        }

        // The left column past the finder is traced on a symbol taller than it, and the frame places the rest
        var leftTraced = symbolHeight > 7 ? 8 : symbolHeight + 1;
        var left = edges.Slice(LeftEdgeOffset, 2 * (symbolHeight + 1));
        for (var boundary = 0; boundary < leftTraced; boundary++)
        {
            left[2 * boundary] = centerX + (0.5f - FinderCenter) * uX + (boundary - FinderCenter) * vX;
            left[2 * boundary + 1] = centerY + (0.5f - FinderCenter) * uY + (boundary - FinderCenter) * vY;
        }
        var right = edges.Slice(RightEdgeOffset, 2 * (symbolHeight + 1));
        for (var side = 0; side < 2; side++)
        {
            var points = side == 0 ? left : right;
            var u = side == 0 ? 0.5f : symbolWidth - 0.5f;
            if (!(side == 0 ? leftCornersMet : rightCornersMet))
            {
                points.Clear();
                continue;
            }
            if (side == 1)
            {
                // From the top row's last module, down the column as straight to the bottom row's
                RowBentPoint(transform, edges, symbolWidth, symbolHeight, u, 0.5f, out var x0, out var y0);
                RowBentPoint(transform, edges, symbolWidth, symbolHeight, u, 1.5f, out var x1, out var y1);
                RowBentPoint(transform, edges, symbolWidth, symbolHeight, u + 1f, 0.5f, out var outX, out var outY);
                TraceRightColumn(luminance, width, height, level, version, x0, y0, x1 - x0, y1 - y0, outX - x0, outY - y0, right);
            }
            var firstTraced = side == 0 ? leftTraced : 0;
            var met = 0;
            for (var boundary = 0; boundary <= symbolHeight; boundary++)
            {
                if (float.IsNaN(points[2 * boundary]))
                    continue;
                RowBentPoint(transform, edges, symbolWidth, symbolHeight, u, boundary, out var x, out var y);
                points[2 * boundary] -= x;
                points[2 * boundary + 1] -= y;
                if (boundary >= firstTraced)
                    met |= 1 << boundary;
            }
            if (float.IsNaN(points[0]))
                points.Slice(0, 2).Clear();
            if (float.IsNaN(points[2 * symbolHeight]))
                points.Slice(2 * symbolHeight, 2).Clear();
            TryFillMissed(points, symbolHeight);

            // The column's bow alone: an offset left on a row's centre line is the row and the column disagreeing at a corner
            var topX = 0.5f * (points[0] + points[2]);
            var topY = 0.5f * (points[1] + points[3]);
            var bottomX = 0.5f * (points[2 * symbolHeight - 2] + points[2 * symbolHeight]);
            var bottomY = 0.5f * (points[2 * symbolHeight - 1] + points[2 * symbolHeight + 1]);
            for (var boundary = 0; boundary <= symbolHeight; boundary++)
            {
                var down = (boundary - 0.5f) / (symbolHeight - 1);
                points[2 * boundary] -= topX + (bottomX - topX) * down;
                points[2 * boundary + 1] -= topY + (bottomY - topY) * down;
                bent |= (met >> boundary & 1) != 0 && IsPast(points, boundary, limit);
            }
        }
        return bent;

        static bool IsPast(ReadOnlySpan<float> points, int boundary, float limit)
            => points[2 * boundary] * points[2 * boundary] + points[2 * boundary + 1] * points[2 * boundary + 1] >= limit * limit;
    }

    /// <summary>
    /// Fills each boundary from 0 to <paramref name="last"/> that is NaN in <paramref name="offsets"/> with the offset interpolated between its measured neighbours, or held from the nearest one past the first or last measured.
    /// False when none is measured.
    /// </summary>
    private static bool TryFillMissed(Span<float> offsets, int last)
    {
        var previous = -1;
        for (var boundary = 0; boundary <= last; boundary++)
        {
            if (float.IsNaN(offsets[2 * boundary]))
                continue;
            var from = previous < 0 ? boundary : previous;
            for (var missed = previous + 1; missed < boundary; missed++)
            {
                var t = previous < 0 ? 0f : (float)(missed - previous) / (boundary - previous);
                offsets[2 * missed] = offsets[2 * from] + (offsets[2 * boundary] - offsets[2 * from]) * t;
                offsets[2 * missed + 1] = offsets[2 * from + 1] + (offsets[2 * boundary + 1] - offsets[2 * from + 1]) * t;
            }
            previous = boundary;
        }
        if (previous < 0)
            return false;
        for (var boundary = previous + 1; boundary <= last; boundary++)
        {
            offsets[2 * boundary] = offsets[2 * previous];
            offsets[2 * boundary + 1] = offsets[2 * previous + 1];
        }
        return true;
    }

    /// <summary>
    /// The grid bent onto the traced edges (<see cref="TryBendToEdges"/>), sampled and decoded, and on an image with grey levels read again by coverage as <see cref="GridRead"/> reads a grid.
    /// Each decode spends one of the budget, the re-read whether or not it changes a module. <see cref="DecodeStatus.NotDetected"/> when the budget is spent or the grid does not fit the image.
    /// </summary>
    private static DecodeStatus TryBentGrid(
        in ImageView image,
        in PerspectiveTransform transform,
        ReadOnlySpan<float> offsets,
        int symbolWidth,
        int symbolHeight,
        float samplingSlack,
        Span<byte> modules,
        Span<char> destination,
        out int charsWritten,
        out RmQRCodeDecodeInfo info,
        ref SearchResult<RmQRCodeDecodeInfo> best,
        ref int attemptsRemaining)
    {
        charsWritten = 0;
        info = best.Info;
        BentPoint(transform, offsets, symbolWidth, symbolHeight, 0f, 0f, out var tlX, out var tlY);
        BentPoint(transform, offsets, symbolWidth, symbolHeight, symbolWidth, 0f, out var trX, out var trY);
        BentPoint(transform, offsets, symbolWidth, symbolHeight, symbolWidth, symbolHeight, out var brX, out var brY);
        BentPoint(transform, offsets, symbolWidth, symbolHeight, 0f, symbolHeight, out var blX, out var blY);
        if (attemptsRemaining <= 0
            || !PointFitsImage(tlX, tlY, image.Width, image.Height, samplingSlack) || !PointFitsImage(trX, trY, image.Width, image.Height, samplingSlack)
            || !PointFitsImage(brX, brY, image.Width, image.Height, samplingSlack) || !PointFitsImage(blX, blY, image.Width, image.Height, samplingSlack))
        {
            return DecodeStatus.NotDetected;
        }

        attemptsRemaining--;
        var grid = modules.Slice(0, symbolWidth * symbolHeight);
        SampleBentGrid(image, transform, offsets, symbolWidth, symbolHeight, byCoverage: false, grid);
        var status = RmQRMatrixDecoder.DecodeMatrix(grid, symbolWidth, symbolHeight, destination, out charsWritten, out info);
        if (!IsTerminal(status) && image.Grey.IsEnabled && IsPastFormat(status) && attemptsRemaining > 0)
        {
            attemptsRemaining--;
            // The grid that already failed decodes the same way again
            if (SampleBentGrid(image, transform, offsets, symbolWidth, symbolHeight, byCoverage: true, grid))
            {
                var again = RmQRMatrixDecoder.DecodeMatrix(grid, symbolWidth, symbolHeight, destination, out var againChars, out var againInfo);
                if (Progress(again) > Progress(status))
                {
                    status = again;
                    charsWritten = againChars;
                    info = againInfo;
                }
            }
        }

        if (IsTerminal(status))
        {
            // A read that does not fit keeps its corners too, for the scan to skip the candidates inside it
            info = info.WithCorners(SymbolGeometry.FromMapped(tlX, tlY, trX, trY, brX, brY, blX, blY, transposed: false));
            if (status == DecodeStatus.Success)
                return status;
        }
        best.Other(status, 0, info);
        return status;
    }

    /// <summary>
    /// Samples every module centre of the bent grid: the pixel holding it against the threshold, or by coverage the luminance interpolated there against the midpoint of the two levels.
    /// True when a module changed.
    /// </summary>
    internal static bool SampleBentGrid(in ImageView image, in PerspectiveTransform transform, ReadOnlySpan<float> offsets, int columns, int rows, bool byCoverage, Span<byte> modules)
    {
        var luminance = image.Luminance;
        var bottom = offsets.Slice(BottomEdgeOffset);
        var left = offsets.Slice(LeftEdgeOffset);
        var right = offsets.Slice(RightEdgeOffset);
        var changed = false;
        // Column by column: a module centre lies halfway between two boundaries, and its offset moves from the top row's to the bottom row's in equal steps down the column.
        // Across the row it then moves from the left column's offset to the right column's in equal steps.
        for (var column = 0; column < columns; column++)
        {
            var topX = 0.5f * (offsets[2 * column] + offsets[2 * column + 2]);
            var topY = 0.5f * (offsets[2 * column + 1] + offsets[2 * column + 3]);
            var stepX = (0.5f * (bottom[2 * column] + bottom[2 * column + 2]) - topX) / (rows - 1);
            var stepY = (0.5f * (bottom[2 * column + 1] + bottom[2 * column + 3]) - topY) / (rows - 1);
            var across = column / (float)(columns - 1);
            for (var row = 0; row < rows; row++)
            {
                transform.Transform(column + 0.5f, row + 0.5f, out var x, out var y);
                var leftX = left[2 * row] + left[2 * row + 2];
                var leftY = left[2 * row + 1] + left[2 * row + 3];
                x += topX + row * stepX + 0.5f * (leftX + (right[2 * row] + right[2 * row + 2] - leftX) * across);
                y += topY + row * stepY + 0.5f * (leftY + (right[2 * row + 1] + right[2 * row + 3] - leftY) * across);
                byte dark;
                if (byCoverage)
                {
                    dark = LuminanceSampler.Bilinear(luminance, image.Width, image.Height, x, y) < image.Grey.Midpoint ? (byte)1 : (byte)0;
                }
                else
                {
                    // Pixel edges sit on integers, so the pixel containing a point is its floor
                    var px = PixelIndex.Clamp(x, image.Width);
                    var py = PixelIndex.Clamp(y, image.Height);
                    dark = luminance[py * image.Width + px] < image.Threshold ? (byte)1 : (byte)0;
                }
                changed |= modules[row * columns + column] != dark;
                modules[row * columns + column] = dark;
            }
        }
        return changed;
    }

    /// <summary>
    /// Grid point (<paramref name="u"/>, <paramref name="v"/>) on the bent grid: the point <see cref="RowBentPoint"/> puts there, moved by the offsets at row position <paramref name="v"/>, the left column's and the right column's weighted by how near column position <paramref name="u"/> lies to each.
    /// </summary>
    internal static void BentPoint(in PerspectiveTransform transform, ReadOnlySpan<float> offsets, int columns, int rows, float u, float v, out float x, out float y)
    {
        RowBentPoint(transform, offsets, columns, rows, u, v, out x, out y);
        var along = Math.Min(Math.Max(v, 0f), rows);
        var boundary = Math.Min((int)along, rows - 1);
        var t = along - boundary;
        var across = (u - 0.5f) / (columns - 1);
        var left = LeftEdgeOffset + 2 * boundary;
        var right = RightEdgeOffset + 2 * boundary;
        var leftX = offsets[left] + (offsets[left + 2] - offsets[left]) * t;
        var leftY = offsets[left + 1] + (offsets[left + 3] - offsets[left + 1]) * t;
        var rightX = offsets[right] + (offsets[right + 2] - offsets[right]) * t;
        var rightY = offsets[right + 1] + (offsets[right + 3] - offsets[right + 1]) * t;
        x += leftX + (rightX - leftX) * across;
        y += leftY + (rightY - leftY) * across;
    }

    /// <summary>
    /// Grid point (<paramref name="u"/>, <paramref name="v"/>) on the plane moved onto the rows: the plane's point moved by the offsets at column position <paramref name="u"/>, the top row's and the bottom row's weighted by how near row <paramref name="v"/> lies to each.
    /// </summary>
    private static void RowBentPoint(in PerspectiveTransform transform, ReadOnlySpan<float> offsets, int columns, int rows, float u, float v, out float x, out float y)
    {
        transform.Transform(u, v, out x, out y);
        var along = Math.Min(Math.Max(u, 0f), columns);
        var boundary = Math.Min((int)along, columns - 1);
        var t = along - boundary;
        var down = (v - 0.5f) / (rows - 1);
        var top = 2 * boundary;
        var bottom = BottomEdgeOffset + 2 * boundary;
        var topX = offsets[top] + (offsets[top + 2] - offsets[top]) * t;
        var topY = offsets[top + 1] + (offsets[top + 3] - offsets[top + 1]) * t;
        var bottomX = offsets[bottom] + (offsets[bottom + 2] - offsets[bottom]) * t;
        var bottomY = offsets[bottom + 1] + (offsets[bottom + 3] - offsets[bottom + 1]) * t;
        x += topX + (bottomX - topX) * down;
        y += topY + (bottomY - topY) * down;
    }

    private static bool PointFitsImage(float x, float y, int width, int height, float samplingSlack)
        => !float.IsNaN(x) && !float.IsInfinity(x) && !float.IsNaN(y) && !float.IsInfinity(y)
            && x >= -samplingSlack && x <= width + samplingSlack && y >= -samplingSlack && y <= height + samplingSlack;
}
