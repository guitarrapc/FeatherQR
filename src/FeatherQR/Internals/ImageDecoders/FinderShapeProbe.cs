namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Measures how far the modules of a finder candidate follow the finder pattern on given axes.
/// </summary>
/// <remarks>
/// The row scan accepts a candidate on the run ratios of a few lines through it.
/// Speckle around the threshold can pass that test. Its grey levels do not follow the pattern over the whole square.
/// </remarks>
internal static class FinderShapeProbe
{
    /// <summary>
    /// The mean grey level where the pattern is light less the mean where it is dark, over the finder and the light ring round it on <paramref name="axes"/>.
    /// A module off the image is left out.
    /// </summary>
    public static int Contrast(in ImageView image, FinderPattern finder, in OrientationCandidate axes)
    {
        // The search samples its grids from this centre, so the levels are taken from it too.
        ConcentricCentroid.TryRefine(image.Luminance, image.Width, image.Height, image.Grey, axes.UX, axes.UY, axes.VX, axes.VY, 2f, 9f, 0.75f, ref finder.X, ref finder.Y, out _);
        var luminance = image.Luminance;
        int width = image.Width, height = image.Height;
        int dark = 0, darkCount = 0, light = 0, lightCount = 0;
        for (var row = -4; row <= 4; row++)
        {
            for (var column = -4; column <= 4; column++)
            {
                var x = (int)Math.Floor(finder.X + column * axes.UX + row * axes.VX);
                var y = (int)Math.Floor(finder.Y + column * axes.UY + row * axes.VY);
                if ((uint)x >= (uint)width || (uint)y >= (uint)height)
                    continue;

                // Dark centre square, light ring, dark ring, light separator or quiet zone
                var ring = Math.Max(Math.Abs(row), Math.Abs(column));
                if (ring <= 1 || ring == 3)
                {
                    dark += luminance[y * width + x];
                    darkCount++;
                }
                else
                {
                    light += luminance[y * width + x];
                    lightCount++;
                }
            }
        }
        return darkCount == 0 || lightCount == 0 ? 0 : light / lightCount - dark / darkCount;
    }
}
