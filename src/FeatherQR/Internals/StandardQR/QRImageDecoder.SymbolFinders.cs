using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.StandardQR;

internal static partial class QRImageDecoder
{
    /// <summary>The most bits copy 1 of the format information, and each of the two parts of copy 2, may differ from a format word by for a triple to be a symbol's (<see cref="AreSymbolFinders"/>).</summary>
    internal const int MaxSymbolFormatBitErrors = 1;

    /// <summary>The most bits the two copies may differ from that word by in all.</summary>
    internal const int MaxSymbolFormatBitErrorsInAll = 2;

    /// <summary>The share of an estimated dimension a dimension the version information names may lie from it: a lens puts the estimate versions high.</summary>
    private const float MaxNamedDimensionShare = 0.25f;

    /// <summary>
    /// Whether three finder candidates are the three finders of one Standard QR symbol, by what such a symbol alone draws at each of them.
    /// </summary>
    /// <remarks>
    /// The decoders that read a symbol around a single finder ask this of a candidate and two others of its finder scan, before the search that costs them most (<see cref="StandardFinderJudge"/>): each finder of a Standard QR symbol looks to them like a finder of their own whose symbol does not read, the most expensive candidate there is.
    /// A yes takes the three away from them, so every finder has to give evidence of its own, from one of the three as the corner:
    /// <list type="bullet">
    /// <item>each timing pattern from the corner reads through the frame of the three centres, or the two copies of the version information beside the other two finders name one version,</item>
    /// <item>and copy 1 of the format information round the corner is within a bit of a format word, with the part of copy 2 beside each of the other two finders within a bit of that word, two bits in all.</item>
    /// </list>
    /// The format information and the version information are read through each finder's own outline, a few modules from its centre, so a symbol a lens bends still states them where its timing patterns leave the frame.
    /// A symbol mirrored in the image states them transposed.
    /// Finders of Micro QR or rMQR symbols that stand where three finders would, on a sheet of them, state none of this: a Micro QR symbol's format information is no format word of this symbology read from these modules, whichever way each symbol is turned.
    /// Three that cannot be a corner by their centres and sizes alone are not read at all (<see cref="IsCornerShape"/>), which is most threes on such a sheet.
    /// </remarks>
    internal static bool AreSymbolFinders(in ImageView image, ReadOnlySpan<FinderPattern> triple)
    {
        var shapeCorner = ShapeCorner(triple);
        for (var i = 0; i < 3; i++)
        {
            OrderAroundCorner(triple, (shapeCorner + i) % 3, out var topLeft, out var topRight, out var bottomLeft);
            if (IsSymbolCorner(image, topLeft, topRight, bottomLeft))
                return true;
        }
        return false;
    }

    /// <summary>The evidence of <see cref="AreSymbolFinders"/> with <paramref name="topLeft"/> as the corner.</summary>
    private static bool IsSymbolCorner(in ImageView image, in FinderPattern topLeft, in FinderPattern topRight, in FinderPattern bottomLeft)
    {
        var uLength = Distance(topLeft, topRight);
        var vLength = Distance(topLeft, bottomLeft);
        // Version 1's finders are 14 modules apart, and a keystone leaves about two thirds of that
        var closest = MinPairModules * Math.Min(topLeft.ModuleSize, Math.Min(topRight.ModuleSize, bottomLeft.ModuleSize));
        if (!(uLength >= closest) || !(vLength >= closest))
            return false;
        // Before anything is read from the image: most threes on a sheet of other symbols are no corner of this shape
        if (!IsCornerShape(topLeft, topRight, bottomLeft, uLength, vLength))
            return false;

        var moduleSizes = MeasureModuleSizes(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, topLeft, topRight, bottomLeft);
        if (!(moduleSizes.Mean >= 1f))
            return false;
        var frame = FinderFrame.Create(topLeft, topRight, bottomLeft, moduleSizes);
        var dimension = EachTimingPatternReads(image, topLeft, topRight, bottomLeft, moduleSizes, frame);
        // Through the frame first: it holds across a symbol whose timing patterns read, and a finder of a few pixels, or one a tilt shears, gives no outline
        if (dimension != 0 && FormatCopiesAgree(image, frame.Transform(dimension), dimension))
            return true;

        // Without timing patterns the version information has to speak, and a symbol under version 7 has none
        var estimate = dimension != 0 ? 0f : EstimateModules(topLeft, topRight, bottomLeft, moduleSizes, frame);
        if (dimension == 0 && !(estimate >= (17 + 4 * 7) / (1f + MaxNamedDimensionShare)))
            return false;

        var uX = (topRight.X - topLeft.X) / uLength;
        var uY = (topRight.Y - topLeft.Y) / uLength;
        var vX = (bottomLeft.X - topLeft.X) / vLength;
        var vY = (bottomLeft.Y - topLeft.Y) / vLength;
        if (!TryMeasureOutline(image, topRight, moduleSizes.TopRight, uX, uY, vX, vY, out var beside)
            || !TryMeasureOutline(image, bottomLeft, moduleSizes.BottomLeft, uX, uY, vX, vY, out var below))
            return false;
        if (dimension == 0 && !VersionCopiesAgree(image, beside, below, estimate))
            return false;
        return TryMeasureOutline(image, topLeft, moduleSizes.TopLeft, uX, uY, vX, vY, out var corner)
            && FormatCopiesAgree(image, corner, beside, below);
    }

    /// <summary>
    /// Whether the three centres and sizes can be a symbol's corner at all: neither leg over twice the other, the legs no nearer each other than 60° and no further than 120°, and no finder over twice another's size.
    /// </summary>
    /// <remarks>Wide of what a tilt of 45° does to a symbol. A symbol outside it is still decoded as any candidate is.</remarks>
    internal static bool IsCornerShape(in FinderPattern topLeft, in FinderPattern topRight, in FinderPattern bottomLeft, float uLength, float vLength)
    {
        if (uLength > 2f * vLength || vLength > 2f * uLength)
            return false;
        var dot = (topRight.X - topLeft.X) * (bottomLeft.X - topLeft.X) + (topRight.Y - topLeft.Y) * (bottomLeft.Y - topLeft.Y);
        if (Math.Abs(dot) > 0.5f * uLength * vLength)
            return false;
        var smallest = Math.Min(topLeft.ModuleSize, Math.Min(topRight.ModuleSize, bottomLeft.ModuleSize));
        var largest = Math.Max(topLeft.ModuleSize, Math.Max(topRight.ModuleSize, bottomLeft.ModuleSize));
        return largest <= 2f * smallest;
    }

    /// <summary>
    /// The dimension both timing patterns read best at through the frame (<see cref="MatchTimingDimension"/>) when each of them also reads there on its own, under an eighth of its modules wrong, else 0.
    /// </summary>
    /// <remarks>
    /// The match counts the two lines together, so one that reads fully carries another a quarter wrong. A symbol's finder and the finder of another symbol beside it share one line that reads and one that does not.
    /// </remarks>
    private static int EachTimingPatternReads(in ImageView image, in FinderPattern topLeft, in FinderPattern topRight, in FinderPattern bottomLeft, in FinderModuleSizes moduleSizes, in FinderFrame frame)
    {
        var dimension = MatchTimingDimension(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, topLeft, topRight, bottomLeft, moduleSizes, frame);
        if (dimension == 0)
            return 0;
        var transform = frame.Transform(dimension);
        var alongRow = 0;
        var alongColumn = 0;
        for (var i = 8; i < dimension - 8; i++)
        {
            var dark = (i & 1) == 0;
            if (IsDarkAt(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, transform, i + 0.5f, 6.5f) != dark)
                alongRow++;
            if (IsDarkAt(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, transform, 6.5f, i + 0.5f) != dark)
                alongColumn++;
        }
        var modules = dimension - 16;
        return alongRow * 8 < modules && alongColumn * 8 < modules ? dimension : 0;
    }

    /// <summary>
    /// Whether the copy of the version information beside each of the two finders is within 3 bits of one version's codeword, a version whose dimension lies within <see cref="MaxNamedDimensionShare"/> of <paramref name="estimate"/>.
    /// Each is read through the outline of the finder it stands beside (<see cref="ReadVersionAtFinders"/>).
    /// </summary>
    private static bool VersionCopiesAgree(in ImageView image, in FinderOutline beside, in FinderOutline below, float estimate)
    {
        // Bit x·3 + y of a copy: six modules along the finder's side, three across, seven to five modules before its centre
        uint besideBits = 0;
        uint belowBits = 0;
        for (var x = 0; x < 6; x++)
        {
            for (var y = 0; y < 3; y++)
            {
                if (IsDarkAt(image, beside, y - 7f, x - 3f))
                    besideBits |= 1u << (x * 3 + y);
                if (IsDarkAt(image, below, x - 3f, y - 7f))
                    belowBits |= 1u << (x * 3 + y);
            }
        }
        for (var i = 0; i < VersionCodewords.Length; i++)
        {
            if (PopCount(besideBits ^ VersionCodewords[i]) > 3 || PopCount(belowBits ^ VersionCodewords[i]) > 3)
                continue;
            // A codeword is 8 bits from every other, so no other version is within 3 of both
            var dimension = 17 + 4 * (i + 7);
            return Math.Abs(dimension - estimate) <= MaxNamedDimensionShare * estimate;
        }
        return false;
    }

    /// <summary>
    /// Whether the format information round the three finders is one symbol's (<see cref="IsSymbolFormat"/>), each module read through the outline of the finder it stands beside: as the symbol lies, then transposed, as a mirrored symbol states it.
    /// </summary>
    private static bool FormatCopiesAgree(in ImageView image, in FinderOutline corner, in FinderOutline beside, in FinderOutline below)
    {
        for (var mirrored = 0; mirrored < 2; mirrored++)
        {
            // Bit i, as QRMatrixDecoder reads the copies of a sampled grid. A finder's centre is module 3 of its seven, and the format modules lie five modules from it.
            var copy1 = 0;
            var copy2 = 0;
            for (var bit = 0; bit < 8; bit++)
            {
                if (IsDarkAt(image, corner, 5f, (bit < 6 ? bit : bit + 1) - 3f, mirrored))
                    copy1 |= 1 << bit;
                if (IsDarkAt(image, mirrored == 0 ? beside : below, 3f - bit, 5f, mirrored))
                    copy2 |= 1 << bit;
            }
            for (var bit = 8; bit < 15; bit++)
            {
                if (IsDarkAt(image, corner, (bit == 8 ? 7 : 14 - bit) - 3f, 5f, mirrored))
                    copy1 |= 1 << bit;
                if (IsDarkAt(image, mirrored == 0 ? below : beside, 5f, bit - 11f, mirrored))
                    copy2 |= 1 << bit;
            }
            if (IsSymbolFormat(copy1, copy2))
                return true;
        }
        return false;

        static bool IsDarkAt(in ImageView image, in FinderOutline outline, float u, float v, int mirrored)
            => mirrored == 0 ? QRImageDecoder.IsDarkAt(image, outline, u, v) : QRImageDecoder.IsDarkAt(image, outline, v, u);
    }

    /// <summary>
    /// Whether the format information of a grid of <paramref name="dimension"/> through <paramref name="transform"/> is one symbol's (<see cref="IsSymbolFormat"/>): as the symbol lies, then transposed.
    /// </summary>
    private static bool FormatCopiesAgree(in ImageView image, in PerspectiveTransform transform, int dimension)
    {
        for (var mirrored = 0; mirrored < 2; mirrored++)
        {
            var copy1 = 0;
            var copy2 = 0;
            for (var bit = 0; bit < 8; bit++)
            {
                if (IsDarkAt(image, transform, 8, bit < 6 ? bit : bit + 1, mirrored))
                    copy1 |= 1 << bit;
                if (IsDarkAt(image, transform, dimension - 1 - bit, 8, mirrored))
                    copy2 |= 1 << bit;
            }
            for (var bit = 8; bit < 15; bit++)
            {
                if (IsDarkAt(image, transform, bit == 8 ? 7 : 14 - bit, 8, mirrored))
                    copy1 |= 1 << bit;
                if (IsDarkAt(image, transform, 8, dimension - 15 + bit, mirrored))
                    copy2 |= 1 << bit;
            }
            if (IsSymbolFormat(copy1, copy2))
                return true;
        }
        return false;

        static bool IsDarkAt(in ImageView image, in PerspectiveTransform transform, int column, int row, int mirrored)
            => QRImageDecoder.IsDarkAt(image.Luminance, image.Width, image.Height, image.Threshold, image.Grey, transform, (mirrored == 0 ? column : row) + 0.5f, (mirrored == 0 ? row : column) + 0.5f);
    }

    /// <summary>
    /// Whether two copies of the format information are one symbol's: copy 1, round the corner finder, within <see cref="MaxSymbolFormatBitErrors"/> of a format word, and the eight bits of copy 2 beside one of the other finders and its seven beside the other each within as many of that word's.
    /// </summary>
    /// <remarks>
    /// Each finder answers for the bits beside it. Counted together only, the bits beside two finders of a symbol would carry a third finder that is not that symbol's.
    /// The three parts may differ from the word by <see cref="MaxSymbolFormatBitErrorsInAll"/> bits in all: read from these modules, no three of 400 Micro QR symbols in any of their turns are that near one word, where a bit in each part lets one three in seven thousand through.
    /// </remarks>
    internal static bool IsSymbolFormat(int copy1, int copy2)
    {
        if (!FormatInformationDecoder.TryMatchWithin((ushort)copy1, MaxSymbolFormatBitErrors, out var word))
            return false;
        var differing = (uint)(copy2 ^ word);
        return PopCount(differing & 0xFF) <= MaxSymbolFormatBitErrors && PopCount(differing >> 8) <= MaxSymbolFormatBitErrors
            && PopCount((uint)(copy1 ^ word)) + PopCount(differing) <= MaxSymbolFormatBitErrorsInAll;
    }

    /// <summary>Whether the pixel <paramref name="u"/> modules along a finder's rows and <paramref name="v"/> along its columns from its centre, through its outline, is dark.</summary>
    private static bool IsDarkAt(in ImageView image, in FinderOutline outline, float u, float v)
    {
        var x = outline.CenterX + u * outline.UX + v * outline.VX;
        var y = outline.CenterY + u * outline.UY + v * outline.VY;
        return image.Luminance[PixelIndex.Clamp(y, image.Height) * image.Width + PixelIndex.Clamp(x, image.Width)] < image.Threshold;
    }
}
