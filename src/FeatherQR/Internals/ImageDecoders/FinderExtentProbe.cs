namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Estimates whether the symbol at a finder extends past a length along one of the finder's axes.
/// </summary>
/// <remarks>
/// <para>
/// After the seven-module finder and its one-module separator, Micro QR has at most 9 modules along either axis.
/// Standard QR has at least 13 along either axis. The width of rMQR gives it at least 19.
/// </para>
/// <para>
/// The walk goes along each axis direction in steps, in a band as wide as the finder. A run of light steps is the gap the symbol ends at.
/// The walk gives no answer off the image, on axes too short to sample, or when consecutive nearly dark steps suggest shadowed paper.
/// </para>
/// </remarks>
internal static class FinderExtentProbe
{
    /// <summary>Half the band's width across the walk, in modules: the finder's own half-width.</summary>
    private const float HalfBand = 3.5f;

    /// <summary>
    /// Start inside the separator so the walk can catch a narrow gap beside a tilted finder.
    /// </summary>
    private const float Start = 4.25f;

    /// <summary>Dark pixels a step needs, as a share, to count as dark.</summary>
    private const float DarkShare = 0.25f;

    /// <summary>Count of consecutive light steps required to distinguish a gap from a single light module.</summary>
    private const int GapSteps = 3;

    /// <summary>Dark share from which two steps in a row are taken for shadowed paper.</summary>
    private const float ShadeShare = 0.9f;

    /// <summary>
    /// Estimates whether the symbol at the finder centred on (<paramref name="centerX"/>, <paramref name="centerY"/>) extends at least <paramref name="modules"/> modules past the separator along one of the directions of <paramref name="axes"/>.
    /// <see langword="false"/> where no direction does, and where the walk cannot tell.
    /// </summary>
    public static bool ExtendsBeyond(in ImageView image, float centerX, float centerY, in OrientationCandidate axes, int modules)
    {
        return Extends(image, centerX, centerY, axes.UX, axes.UY, axes.VX, axes.VY, modules)
            || Extends(image, centerX, centerY, -axes.UX, -axes.UY, axes.VX, axes.VY, modules)
            || Extends(image, centerX, centerY, axes.VX, axes.VY, axes.UX, axes.UY, modules)
            || Extends(image, centerX, centerY, -axes.VX, -axes.VY, axes.UX, axes.UY, modules);
    }

    /// <summary>
    /// One direction: (<paramref name="ux"/>, <paramref name="uy"/>) is a module along the walk in pixels, (<paramref name="vx"/>, <paramref name="vy"/>) a module across it.
    /// </summary>
    private static bool Extends(in ImageView image, float centerX, float centerY, float ux, float uy, float vx, float vy, int modules)
    {
        var luminance = image.Luminance;
        int width = image.Width, height = image.Height;
        var threshold = image.Threshold;
        var alongLength = (float)Math.Sqrt(ux * ux + uy * uy);
        var acrossLength = (float)Math.Sqrt(vx * vx + vy * vy);
        if (alongLength < 0.5f || acrossLength < 0.5f)
            return false;

        // A pixel apart along and across, two and fourteen samples a step at least
        var alongStep = Math.Min(1f / alongLength, 0.25f);
        var acrossStep = Math.Min(1f / acrossLength, 0.5f);
        var lastStep = 2 * modules + 1;
        var shadeSteps = 2 * modules;
        // Credit the light before the walk so a short gap on the finder's side can end it.
        var lightRun = 1;
        var previousShare = 0f;
        for (var step = 0; step <= lastStep; step++)
        {
            var from = Start + step * 0.5f;
            var to = from + 0.5f;
            int dark = 0, total = 0;
            for (var along = from + alongStep * 0.5f; along < to; along += alongStep)
            {
                for (var across = -HalfBand + acrossStep * 0.5f; across < HalfBand; across += acrossStep)
                {
                    var x = (int)Math.Floor(centerX + along * ux + across * vx);
                    var y = (int)Math.Floor(centerY + along * uy + across * vy);
                    // Off the image inside the modules the walk cannot tell, inside a light run the symbol has ended
                    if (x < 0 || y < 0 || x >= width || y >= height)
                        return false;
                    total++;
                    if (luminance[y * width + x] < threshold)
                        dark++;
                }
            }

            var share = dark / (float)total;
            if (share < DarkShare)
            {
                if (++lightRun == GapSteps)
                    return false;
            }
            else
            {
                lightRun = 0;
                if (step > 0 && step < shadeSteps && share >= ShadeShare && previousShare >= ShadeShare)
                    return false;
            }
            previousShare = share;
        }
        return true;
    }
}
