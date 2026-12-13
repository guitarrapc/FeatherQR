using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.StandardQR;

internal static partial class QRImageDecoder
{
    /// <summary>
    /// The fewest module centres the best finder of a triple reads as the pattern along the triple's sides (<see cref="TripleAgreement"/>) for the grids from its finders to be decoded when its timing patterns do not read.
    /// </summary>
    /// <remarks>
    /// Lower than a single finder's bound (<see cref="FinderShapeProbe.MinAgreeingModules"/>): the sides are the corner finder's own axes, and the other two finders lie square to them only on a flat symbol seen square on.
    /// </remarks>
    internal const int MinTripleAgreeingModules = 37;

    /// <summary>
    /// Whether a triple is worth the grids from its finders: one of them reads as a finder along the triple's sides, or its timing patterns read.
    /// </summary>
    /// <remarks>
    /// Texture the finder scan accepts makes triples too, and each costs every dimension candidate a sampling and a decode. Its finders read as texture does, and no timing pattern runs between them.
    /// The finders are read where the finder scan found them. A refine costs most on a close photograph's large modules, and under perspective it moves a centre off the module grid along the sides.
    /// A triple is judged at every size, unlike a single finder's frame: of three finders near 1 px per module one still reads nearly every centre, or the timing patterns between them read.
    /// </remarks>
    internal static bool FindersWorthDecoding(in ImageView image, in FinderPattern topLeft, in FinderPattern topRight, in FinderPattern bottomLeft, in FinderModuleSizes moduleSizes)
        => TripleAgreement(image, topLeft, topRight, bottomLeft, moduleSizes, -1) >= MinTripleAgreeingModules
            || TimingPatternsRead(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, topLeft, topRight, bottomLeft);

    /// <summary>
    /// Whether an inferred hypothesis's finders are coarse enough to judge: the measured mean and each finder's run size at least <see cref="FinderShapeProbe.MinJudgedModuleSize"/>.
    /// A render near 1 px/module can measure a wider mean while its runs keep the drawn size.
    /// </summary>
    private static bool IsJudged(in FinderPattern topLeft, in FinderPattern topRight, in FinderPattern bottomLeft, in FinderModuleSizes moduleSizes)
        => moduleSizes.Mean >= FinderShapeProbe.MinJudgedModuleSize
            && Math.Min(topLeft.ModuleSize, Math.Min(topRight.ModuleSize, bottomLeft.ModuleSize)) >= FinderShapeProbe.MinJudgedModuleSize;

    /// <summary>
    /// The most module centres any finder of a triple reads as the pattern (<see cref="FinderShapeProbe.Agreement"/>) on axes along the triple's sides: the corner finder at its size along each side and at their mean, the other two at their own.
    /// <paramref name="skipped"/> leaves one out, 0 top-left, 1 top-right and 2 bottom-left, or none at −1. A triple whose sides are under a pixel reads all 49.
    /// </summary>
    internal static int TripleAgreement(in ImageView image, in FinderPattern topLeft, in FinderPattern topRight, in FinderPattern bottomLeft, in FinderModuleSizes moduleSizes, int skipped)
    {
        var uLength = Distance(topLeft, topRight);
        var vLength = Distance(topLeft, bottomLeft);
        if (!(uLength >= 1f) || !(vLength >= 1f))
            return FinderModuleCentres;
        var uX = (topRight.X - topLeft.X) / uLength;
        var uY = (topRight.Y - topLeft.Y) / uLength;
        var vX = (bottomLeft.X - topLeft.X) / vLength;
        var vY = (bottomLeft.Y - topLeft.Y) / vLength;

        var best = 0;
        if (skipped != 0)
        {
            var alongU = float.IsNaN(moduleSizes.TopLeftAlongU) ? moduleSizes.TopLeft : moduleSizes.TopLeftAlongU;
            var alongV = float.IsNaN(moduleSizes.TopLeftAlongV) ? moduleSizes.TopLeft : moduleSizes.TopLeftAlongV;
            best = Math.Max(best, FinderAgreement(image, topLeft, uX * alongU, uY * alongU, vX * alongV, vY * alongV));
            // One size along a side can be off where the other is not, and their mean then fits the finder better
            if (alongU != alongV)
                best = Math.Max(best, FinderAgreement(image, topLeft, uX * moduleSizes.TopLeft, uY * moduleSizes.TopLeft, vX * moduleSizes.TopLeft, vY * moduleSizes.TopLeft));
        }
        if (skipped != 1)
            best = Math.Max(best, FinderAgreement(image, topRight, uX * moduleSizes.TopRight, uY * moduleSizes.TopRight, vX * moduleSizes.TopRight, vY * moduleSizes.TopRight));
        if (skipped != 2)
            best = Math.Max(best, FinderAgreement(image, bottomLeft, uX * moduleSizes.BottomLeft, uY * moduleSizes.BottomLeft, vX * moduleSizes.BottomLeft, vY * moduleSizes.BottomLeft));
        return best;
    }

    private const int FinderModuleCentres = 49;

    /// <summary>One finder's agreement on axes of pixels per module. None when a size was not measured.</summary>
    private static int FinderAgreement(in ImageView image, in FinderPattern finder, float uX, float uY, float vX, float vY)
    {
        // NaN when the measurement left the image
        if (!(uX * uX + uY * uY >= 1f) || !(vX * vX + vY * vY >= 1f))
            return 0;
        return FinderShapeProbe.Agreement(image, finder.X, finder.Y, uX, uY, vX, vY);
    }
}
