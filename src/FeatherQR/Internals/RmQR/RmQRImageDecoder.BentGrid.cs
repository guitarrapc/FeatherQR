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
    /// Turns the edge points a trace met (<see cref="TryTracePerimeter"/>) into each column boundary's offset from the traced plane <paramref name="transform"/>, in place, on the top row and on the bottom row.
    /// True when an edge point the trace met lies <see cref="BendThreshold"/> or more off the plane.
    /// </summary>
    /// <remarks>
    /// A lens draws a wide symbol's module pitch shorter toward both ends, which no plane follows. The top and bottom rows are timing patterns across the whole width, so the trace has met nearly every column there, and between them the columns stay close to straight.
    /// The trace starts past the finder, so the finder's own boundaries on the top row, and on the bottom row of a symbol the finder spans, are placed by the frame measured at the finder (<paramref name="centerX"/> to <paramref name="vY"/>, as for the trace).
    /// A boundary the trace missed takes the offset interpolated between its measured neighbours, and one past the last measured holds that offset.
    /// </remarks>
    internal static bool TryBendToEdges(in PerspectiveTransform transform, Span<float> edges, int symbolWidth, int symbolHeight, float centerX, float centerY, float uX, float uY, float vX, float vY)
    {
        var limit = BendThreshold * (float)Math.Sqrt(Math.Min(uX * uX + uY * uY, vX * vX + vY * vY));
        var bent = false;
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

            var previous = -1;
            for (var boundary = 0; boundary <= symbolWidth; boundary++)
            {
                if (float.IsNaN(points[2 * boundary]))
                    continue;
                transform.Transform(boundary, v, out var x, out var y);
                var offsetX = points[2 * boundary] - x;
                var offsetY = points[2 * boundary + 1] - y;
                points[2 * boundary] = offsetX;
                points[2 * boundary + 1] = offsetY;
                if (boundary >= firstTraced && offsetX * offsetX + offsetY * offsetY >= limit * limit)
                    bent = true;

                // The boundaries missed since the last one met, or before the first, take their offsets from the two
                var from = previous < 0 ? boundary : previous;
                for (var missed = previous + 1; missed < boundary; missed++)
                {
                    var t = previous < 0 ? 0f : (float)(missed - previous) / (boundary - previous);
                    points[2 * missed] = points[2 * from] + (offsetX - points[2 * from]) * t;
                    points[2 * missed + 1] = points[2 * from + 1] + (offsetY - points[2 * from + 1]) * t;
                }
                previous = boundary;
            }
            if (previous < 0)
                return false;
            for (var boundary = previous + 1; boundary <= symbolWidth; boundary++)
            {
                points[2 * boundary] = points[2 * previous];
                points[2 * boundary + 1] = points[2 * previous + 1];
            }
        }
        return bent;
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
        var changed = false;
        // Column by column: a module centre lies halfway between two boundaries, and its offset moves from the top row's to the bottom row's in equal steps down the column
        for (var column = 0; column < columns; column++)
        {
            var topX = 0.5f * (offsets[2 * column] + offsets[2 * column + 2]);
            var topY = 0.5f * (offsets[2 * column + 1] + offsets[2 * column + 3]);
            var stepX = (0.5f * (bottom[2 * column] + bottom[2 * column + 2]) - topX) / (rows - 1);
            var stepY = (0.5f * (bottom[2 * column + 1] + bottom[2 * column + 3]) - topY) / (rows - 1);
            for (var row = 0; row < rows; row++)
            {
                transform.Transform(column + 0.5f, row + 0.5f, out var x, out var y);
                x += topX + row * stepX;
                y += topY + row * stepY;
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
    /// Grid point (<paramref name="u"/>, <paramref name="v"/>) on the bent grid: the plane's point moved by the offsets at column position <paramref name="u"/>, the top row's and the bottom row's weighted by how near row <paramref name="v"/> lies to each.
    /// </summary>
    private static void BentPoint(in PerspectiveTransform transform, ReadOnlySpan<float> offsets, int columns, int rows, float u, float v, out float x, out float y)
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
