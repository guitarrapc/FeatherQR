using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The alignment pattern search without any shortcut, for parity with both row scans.
/// Each row of the search is cut into its runs, and every light, dark, light triple that a dark run closes is a candidate.
/// Every candidate that passes the ratio is confirmed, and the confirmed hit nearest the prediction wins, the first one on a tie.
/// The rows, the window and the confirmation are the search's own.
/// </summary>
internal static class AlignmentPatternReferenceSearch
{
    public static (bool Found, float X, float Y) Find(byte[] luminance, int width, int height, byte threshold, float expectedX, float expectedY, float moduleSize, (float X, float Y) axisX, (float X, float Y) axisY, float allowanceModules)
    {
        var allowance = allowanceModules * moduleSize;
        var minX = Math.Max(0, (int)(expectedX - allowance));
        var maxX = Math.Min(width - 1, (int)(expectedX + allowance));
        var minY = Math.Max(0, (int)(expectedY - allowance));
        var maxY = Math.Min(height - 1, (int)(expectedY + allowance));
        if (maxX - minX < 3 * moduleSize || maxY - minY < 3 * moduleSize)
            return (false, 0, 0);

        var (rowRun, columnRun) = Runs(axisX, axisY, moduleSize);
        var reach = (int)(3f * rowRun) + 1;
        var first = Math.Max(0, minX - reach);
        var last = Math.Min(width - 1, maxX + reach);

        var found = false;
        float bestX = 0, bestY = 0, bestSquared = float.MaxValue;
        var step = Math.Max(1, (int)(columnRun / 2f));
        var midY = (minY + maxY) / 2;
        for (var offset = 0; midY + offset <= maxY || midY - offset >= minY; offset += step)
        {
            if (found && offset - Math.Abs(midY - expectedY) - columnRun - 1f > (float)Math.Sqrt(bestSquared))
                break;

            if (midY + offset <= maxY)
                Row(midY + offset);
            if (offset != 0 && midY - offset >= minY)
                Row(midY - offset);
        }

        if (!found)
            return (false, 0, 0);

        return (true, AlignmentPatternFinder.RecenterX(luminance, width, height, threshold, bestX, bestY, rowRun), bestY);

        void Row(int y)
        {
            var row = luminance.AsSpan(y * width + first, last - first + 1);
            var runs = new List<(int Start, int Length, bool Dark)>();
            for (var i = 0; i < row.Length; i++)
            {
                var dark = row[i] < threshold;
                if (runs.Count > 0 && runs[^1].Dark == dark)
                    runs[^1] = (runs[^1].Start, runs[^1].Length + 1, dark);
                else
                    runs.Add((first + i, 1, dark));
            }

            // Runs before the row's first light pixel open no triple.
            var opening = runs.FindIndex(run => !run.Dark);
            if (opening < 0)
                return;

            // A triple is closed by the dark run after it, so the row's last light run closes none.
            for (var i = opening; i + 3 < runs.Count; i += 2)
            {
                var (lightBefore, center, lightAfter) = (runs[i], runs[i + 1], runs[i + 2]);
                var candidateX = center.Start + center.Length / 2f;
                if (Math.Abs(candidateX - expectedX) > allowance)
                    continue;
                if (!IsRatio(lightBefore.Length, center.Length, lightAfter.Length, rowRun))
                    continue;

                if (!AlignmentPatternFinder.TryCrossCheck(luminance, width, height, threshold, candidateX, y, columnRun, axisX, axisY, out var x, out var hitY))
                    continue;
                if (Math.Abs(hitY - expectedY) > allowance)
                    continue;

                var dx = x - expectedX;
                var dy = hitY - expectedY;
                var squared = dx * dx + dy * dy;
                if (squared < bestSquared)
                {
                    (found, bestX, bestY, bestSquared) = (true, x, hitY, squared);
                }
            }
        }
    }

    private static bool IsRatio(int lightBefore, int dark, int lightAfter, float run)
    {
        var pair = 2f * run;
        return Math.Abs(lightBefore + dark - pair) < run
            && Math.Abs(dark + lightAfter - pair) < run
            && lightBefore < pair && dark < pair && lightAfter < pair;
    }

    /// <summary>Pixel length of one module crossed along an image row and along an image column, from the inverse of the grid axes.</summary>
    private static (float Row, float Column) Runs((float X, float Y) axisX, (float X, float Y) axisY, float moduleSize)
    {
        var determinant = axisX.X * axisY.Y - axisY.X * axisX.Y;
        if (Math.Abs(determinant) < 1e-6f)
            return (moduleSize, moduleSize);

        var rowGx = axisY.Y / determinant;
        var rowGy = -axisX.Y / determinant;
        var columnGx = -axisY.X / determinant;
        var columnGy = axisX.X / determinant;
        return (1f / Math.Max(Math.Abs(rowGx), Math.Abs(rowGy)), 1f / Math.Max(Math.Abs(columnGx), Math.Abs(columnGy)));
    }
}
