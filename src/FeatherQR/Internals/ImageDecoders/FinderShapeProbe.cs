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

    /// <summary>
    /// The fewest of a finder's 49 module centres one of a single-finder candidate's frames reads as the pattern (<see cref="Agreement"/>) for its frames to be tried.
    /// </summary>
    /// <remarks>
    /// A finder reads nearly all of them on its own frame. Texture the row scan accepts mostly reads half to three quarters, and on its frames every format read at every scale is a decode lost.
    /// </remarks>
    internal const int MinAgreeingModules = 39;

    /// <summary>
    /// Below this a frame is not judged: a module centre falls within a pixel of the next module, so a drawn finder samples as texture does.
    /// </summary>
    internal const float MinJudgedModuleSize = 1.5f;

    /// <summary>
    /// How many of the finder's 7 × 7 module centres on the axes from (<paramref name="x"/>, <paramref name="y"/>) lie on the side of the threshold the pattern puts them: dark but for the light ring. A centre off the image counts against.
    /// </summary>
    public static int Agreement(in ImageView image, float x, float y, float uX, float uY, float vX, float vY)
    {
        var luminance = image.Luminance;
        int width = image.Width, height = image.Height;
        if (uY == 0f && vX == 0f)
        {
            int left = (int)Math.Floor(x - 3 * uX), right = (int)Math.Floor(x + 3 * uX);
            if (left >= 0 && left <= right && right < width)
                return AgreementByRows(image, x, y, uX, vY, left, right);
        }

        var threshold = image.Threshold;
        var agreeing = 0;
        for (var row = -3; row <= 3; row++)
        {
            for (var column = -3; column <= 3; column++)
            {
                var px = (int)Math.Floor(x + column * uX + row * vX);
                var py = (int)Math.Floor(y + column * uY + row * vY);
                if ((uint)px >= (uint)width || (uint)py >= (uint)height)
                    continue;
                var lightRing = Math.Max(Math.Abs(row), Math.Abs(column)) == 2;
                if (luminance[py * width + px] < threshold != lightRing)
                    agreeing++;
            }
        }
        return agreeing;
    }

    /// <summary>
    /// <see cref="Agreement"/> of a frame on the image axes with all its columns on the image, from <paramref name="left"/> to <paramref name="right"/>: each row reads the same seven, so they are located once.
    /// </summary>
    private static int AgreementByRows(in ImageView image, float x, float y, float uX, float vY, int left, int right)
    {
        int width = image.Width, height = image.Height;
        var threshold = image.Threshold;
        int column1 = (int)Math.Floor(x - 2 * uX), column2 = (int)Math.Floor(x - uX), column3 = (int)Math.Floor(x), column4 = (int)Math.Floor(x + uX), column5 = (int)Math.Floor(x + 2 * uX);
        var agreeing = 0;
        for (var row = -3; row <= 3; row++)
        {
            var py = (int)Math.Floor(y + row * vY);
            if ((uint)py >= (uint)height)
                continue;
            var pixels = image.Luminance.Slice(py * width, width);
            var sides = Dark(pixels[left], threshold) + Dark(pixels[right], threshold);
            var ring = Dark(pixels[column1], threshold) + Dark(pixels[column5], threshold);
            var centre = Dark(pixels[column2], threshold) + Dark(pixels[column3], threshold) + Dark(pixels[column4], threshold);
            // A dark edge of the pattern, the light ring across, and a row through the centre square
            agreeing += Math.Abs(row) switch
            {
                3 => sides + ring + centre,
                2 => sides + (2 - ring) + (3 - centre),
                _ => sides + (2 - ring) + centre,
            };
        }
        return agreeing;

        static int Dark(byte pixel, byte threshold) => pixel < threshold ? 1 : 0;
    }

    /// <summary>
    /// Whether a frame, centred where its candidate was refined on it, reads at least <see cref="MinAgreeingModules"/> module centres as the pattern, or is too fine to judge (<see cref="MinJudgedModuleSize"/>).
    /// </summary>
    public static bool Follows(in ImageView image, float x, float y, float uX, float uY, float vX, float vY, float moduleSize)
        => moduleSize < MinJudgedModuleSize || Agreement(image, x, y, uX, uY, vX, vY) >= MinAgreeingModules;

    /// <summary>
    /// Whether a candidate's square frames are worth trying: its frame on the image axes follows the pattern (<see cref="Follows"/>), or one of the angular sweep's does from the candidate refined on it.
    /// <paramref name="finder"/> is refined on the image axes already. The sweep runs only when that frame does not follow, and <paramref name="orientationCount"/> is then its count, else −1.
    /// </summary>
    /// <remarks>
    /// A turned finder reads few of its centres on the image axes, so the sweep's frames are asked before the candidate is given up.
    /// </remarks>
    public static bool SquareFramesFollow(in ImageView image, in FinderPattern finder, float horizontalModuleSize, float verticalModuleSize, Span<OrientationCandidate> orientations, out int orientationCount)
    {
        orientationCount = -1;
        if (Follows(image, finder.X, finder.Y, horizontalModuleSize, 0f, 0f, verticalModuleSize, Math.Max(horizontalModuleSize, verticalModuleSize)))
            return true;
        orientationCount = FinderAxisEstimator.FindOrientationCandidates(image.Luminance, image.Width, image.Height, image.Threshold, finder, orientations);
        return AnyFrameFollows(image, finder, orientations.Slice(0, orientationCount));
    }

    /// <summary>Whether any of the sweep's frames follows the pattern (<see cref="Follows"/>) from the candidate refined on it.</summary>
    private static bool AnyFrameFollows(in ImageView image, FinderPattern finder, ReadOnlySpan<OrientationCandidate> orientations)
    {
        foreach (var frame in orientations)
        {
            var candidate = finder;
            ConcentricCentroid.TryRefine(image.Luminance, image.Width, image.Height, image.Grey, frame.UX, frame.UY, frame.VX, frame.VY, 2f, 9f, 0.75f, ref candidate.X, ref candidate.Y, out _);
            if (Follows(image, candidate.X, candidate.Y, frame.UX, frame.UY, frame.VX, frame.VY, Math.Max(frame.USize, frame.VSize)))
                return true;
        }
        return false;
    }
}
