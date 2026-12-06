namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Counts how many modules of a finder candidate read as the finder pattern on given axes.
/// </summary>
/// <remarks>
/// The row scan accepts a candidate on the run ratios of a few lines through it.
/// Speckle around the threshold can pass that test. It does not hold the pattern over the whole square.
/// </remarks>
internal static class FinderShapeProbe
{
    /// <summary>The modules of a finder pattern, seven a side.</summary>
    public const int Modules = 49;

    /// <summary>
    /// The count of the 49 modules round <paramref name="finder"/> that read as the finder pattern on <paramref name="axes"/>.
    /// A module off the image does not count.
    /// </summary>
    public static int CountMatchingModules(in ImageView image, FinderPattern finder, in OrientationCandidate axes)
    {
        // The search samples its grids from this centre, so the count is taken from it too.
        ConcentricCentroid.TryRefine(image.Luminance, image.Width, image.Height, image.Grey, axes.UX, axes.UY, axes.VX, axes.VY, 2f, 9f, 0.75f, ref finder.X, ref finder.Y, out _);
        var luminance = image.Luminance;
        int width = image.Width, height = image.Height;
        var threshold = image.Threshold;
        var matching = 0;
        for (var row = -3; row <= 3; row++)
        {
            for (var column = -3; column <= 3; column++)
            {
                var x = (int)Math.Floor(finder.X + column * axes.UX + row * axes.VX);
                var y = (int)Math.Floor(finder.Y + column * axes.UY + row * axes.VY);
                if ((uint)x >= (uint)width || (uint)y >= (uint)height)
                    continue;

                // Dark centre square, light ring, dark ring
                var ring = Math.Max(Math.Abs(row), Math.Abs(column));
                if (luminance[y * width + x] < threshold == (ring != 2))
                    matching++;
            }
        }
        return matching;
    }
}
