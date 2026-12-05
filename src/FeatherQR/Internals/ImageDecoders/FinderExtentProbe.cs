namespace FeatherQR.Internals.ImageDecoders;

/// <summary>
/// Estimates whether the symbol at a finder extends past a length along one of the finder's axes.
/// </summary>
/// <remarks>
/// <para>
/// Every symbology puts its finder at a corner of the symbol with a light separator a module wide beside it, so from the finder's outer edge the symbol runs along two of the four axis directions and nothing along the other two.
/// How far it runs past the separator tells the symbologies apart: a Micro QR symbol ends within 9 modules (17 modules a side at most, 8 of them the finder and the separator), a Standard QR code runs 13 or more along both axes (21 a side at least), and an rMQR symbol 19 or more along its width (27 at least).
/// Micro QR's decoder does not search the orientations of a finder whose symbol extends past the longest Micro QR symbol ([qrcode-symbologies.md](../../../../.github/docs/specs/qrcode-symbologies.md), every symbol of any symbology).
/// </para>
/// <para>
/// The walk goes along each axis direction in steps, in a band as wide as the finder. A run of light steps is the gap the symbol ends at.
/// The walk gives no answer where it cannot tell: off the image, on axes too short to sample, and on a run of steps that are almost all dark.
/// Shadowed paper under the global threshold makes such a run. Without that check the walk ran on past the quiet zone and reads were lost on shadowed sheets.
/// </para>
/// </remarks>
internal static class FinderExtentProbe
{
    /// <summary>Half the band's width across the walk, in modules: the finder's own half-width.</summary>
    private const float HalfBand = 3.5f;

    /// <summary>
    /// Where the walk starts, in modules from the finder's centre: a quarter module before the separator's far edge.
    /// From the finder's edge the separator reads as the gap. From the separator's far edge a turned Micro QR symbol with a pattern two modules from its finder's side is not read at 2 and 3 px a module.
    /// </summary>
    private const float Start = 4.25f;

    /// <summary>Dark pixels a step needs, as a share, to count as dark.</summary>
    private const float DarkShare = 0.25f;

    /// <summary>Light steps in a row that end the symbol: a module and a half, less than the quiet zone and more than a module of light inside a symbol.</summary>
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
        // With no gap by this step the symbol extends past the length
        var lastStep = 2 * modules + 1;
        var shadeSteps = 2 * modules;
        // The separator or the quiet zone lies before the first step and counts as one light step.
        // Without it a quiet zone of two modules on the finder's side does not end the walk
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
