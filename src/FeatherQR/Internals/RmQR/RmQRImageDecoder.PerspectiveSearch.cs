#if NET8_0_OR_GREATER
using System.Runtime.Intrinsics;
#endif
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.RmQR;

internal static partial class RmQRImageDecoder
{
    /// <summary>Relative foreshortening tried at the far edge along the columns, nearest none first. Fine steps along the long axis: a 1% error over 139 modules is already 0.7 module at the far end.</summary>
    private static readonly float[] PerspectiveXStrengths =
    [
        0f, -0.01f, 0.01f, -0.02f, 0.02f, -0.03f, 0.03f, -0.04f, 0.04f, -0.05f, 0.05f, -0.06f, 0.06f,
        -0.07f, 0.07f, -0.08f, 0.08f, -0.09f, 0.09f, -0.10f, 0.10f, -0.11f, 0.11f, -0.12f, 0.12f,
    ];

    /// <summary>The same down the rows.</summary>
    private static readonly float[] PerspectiveYStrengths = [0f, -0.02f, 0.02f, -0.04f, 0.04f, -0.06f, 0.06f, -0.08f, 0.08f, -0.10f, 0.10f, -0.12f, 0.12f];

    /// <summary>
    /// The grids of one perspective search (<see cref="TryPerspectiveVariants"/>): the two anchors and the frame they share, and by grid what its two projective coefficients alone decide.
    /// Each step of the row axis's shear tries the same <see cref="Grids"/> pairs of coefficients, the rows' the outer loop.
    /// </summary>
    internal readonly ref struct PerspectiveSearch
    {
        /// <summary>The grids of one shear step, 25 foreshortenings along the columns by 13 down the rows.</summary>
        public const int Grids = 25 * 13;

        /// <summary>The words of a shear step's bit set, a bit a grid.</summary>
        public const int PassingWords = (Grids + 63) / 64;

        /// <summary><see cref="Grids"/> up to a whole number of the widest vectors. The lanes past the last grid hold what the room held, and the screen drops them.</summary>
        private const int Lanes = (Grids + 7) / 8 * 8;

        /// <summary>The floats of room a search asks its caller for.</summary>
        public const int StorageLength = 4 * Lanes;

        public readonly RmQRVersion Version;
        public readonly float CenterX;
        public readonly float CenterY;
        public readonly float UX;
        public readonly float UY;

        /// <summary>From the finder centre to the sub-finder centre in the image.</summary>
        public readonly float ObservedX;
        public readonly float ObservedY;
        public readonly float ObservedLength;

        /// <summary>From the finder centre to the sub-finder centre in modules.</summary>
        public readonly float DX;
        public readonly float DY;

        /// <summary>The quadratic's first coefficient, |dX · u|².</summary>
        public readonly float QA;

        /// <summary>By grid, the coefficient along the columns.</summary>
        public readonly ReadOnlySpan<float> PerspectiveX;

        /// <summary>By grid, the coefficient down the rows.</summary>
        public readonly ReadOnlySpan<float> PerspectiveY;

        /// <summary>By grid, the denominator at the finder centre.</summary>
        public readonly ReadOnlySpan<float> FinderDenominator;

        /// <summary>By grid, the squared length the frame has to give the line between the anchors.</summary>
        public readonly ReadOnlySpan<float> RequiredSquared;

        public PerspectiveSearch(scoped in FinderPattern candidate, float uX, float uY, RmQRVersion version, float observedX, float observedY, Span<float> storage)
        {
            Version = version;
            CenterX = candidate.X;
            CenterY = candidate.Y;
            UX = uX;
            UY = uY;
            ObservedX = observedX;
            ObservedY = observedY;
            ObservedLength = (float)Math.Sqrt(observedX * observedX + observedY * observedY);
            var symbolWidth = RmQRConstants.GetWidth(version);
            var symbolHeight = RmQRConstants.GetHeight(version);
            var farX = symbolWidth - 2.5f;
            var farY = symbolHeight - 2.5f;
            DX = farX - FinderCenter;
            DY = farY - FinderCenter;
            var uLength = (float)Math.Sqrt(uX * uX + uY * uY);
            QA = DX * DX * uLength * uLength;

            var perspectiveXs = storage.Slice(0, Lanes);
            var perspectiveYs = storage.Slice(Lanes, Lanes);
            var finderDenominators = storage.Slice(2 * Lanes, Lanes);
            var requiredSquares = storage.Slice(3 * Lanes, Lanes);
            var grid = 0;
            foreach (var yStrength in PerspectiveYStrengths)
            {
                var perspectiveY = yStrength / symbolHeight;
                foreach (var xStrength in PerspectiveXStrengths)
                {
                    // Q − P = (d0 / D) · J · (dX, dY): the denominators at the two anchors, neither below 0.7 at these strengths
                    var perspectiveX = xStrength / symbolWidth;
                    var d0 = perspectiveX * FinderCenter + perspectiveY * FinderCenter + 1f;
                    var d = perspectiveX * farX + perspectiveY * farY + 1f;
                    var required = ObservedLength * d / d0;
                    perspectiveXs[grid] = perspectiveX;
                    perspectiveYs[grid] = perspectiveY;
                    finderDenominators[grid] = d0;
                    requiredSquares[grid] = required * required;
                    grid++;
                }
            }
            PerspectiveX = perspectiveXs;
            PerspectiveY = perspectiveYs;
            FinderDenominator = finderDenominators;
            RequiredSquared = requiredSquares;
        }

        /// <summary>
        /// The grid <paramref name="grid"/> of the shear step whose row axis is (<paramref name="svX"/>, <paramref name="svY"/>): the Jacobian scale along the column axis (a quadratic, since the axes need not be perpendicular) and the frame rotation from the observed offset.
        /// False when no scale from 0.7 to 1.4 puts the sub-finder where it was found.
        /// </summary>
        public bool TryTransform(int grid, float svX, float svY, out PerspectiveTransform transform)
        {
            transform = default;
            // |a·dX·u + dY·sv|² = required²: every term uses the SHEARED row axis sv (its length is |v| / cos φ), the same vector the Jacobian below applies.
            var uDotV = UX * svX + UY * svY;
            var qb = 2f * DX * DY * uDotV;
            var qc = DY * DY * (svX * svX + svY * svY) - RequiredSquared[grid];
            var discriminant = qb * qb - 4f * QA * qc;
            if (discriminant <= 0f)
                return false;
            var a = (-qb + (float)Math.Sqrt(discriminant)) / (2f * QA);
            if (a < 0.7f || a > 1.4f)
                return false;

            var jX = a * DX * UX + DY * svX;
            var jY = a * DX * UY + DY * svY;
            var jLength = (float)Math.Sqrt(jX * jX + jY * jY);
            if (jLength <= 0f)
                return false;
            var cos = (jX * ObservedX + jY * ObservedY) / (jLength * ObservedLength);
            var sin = (jX * ObservedY - jY * ObservedX) / (jLength * ObservedLength);
            Rotate(UX, UY, cos, sin, out var ruX, out var ruY);
            Rotate(svX, svY, cos, sin, out var rvX, out var rvY);
            transform = PerspectiveTransform.FromLocalFrame(FinderCenter, FinderCenter, CenterX, CenterY, a * ruX, a * ruY, rvX, rvY, PerspectiveX[grid], PerspectiveY[grid]);
            return true;
        }
    }

    /// <summary>
    /// Sets the bit of each grid of a shear step that has a transform (<see cref="PerspectiveSearch.TryTransform"/>) and through it reads the sub-finder-side format copy within a bit of the version (<see cref="IsFormatCopyWithinABit"/>), and clears every other.
    /// </summary>
    /// <remarks>
    /// Nearly every grid of a search fails here, some 13,000 a search, and they were most of the time an rMQR image that does not read took. They are screened together, since each asks the same bits at its own points.
    /// The tiers pass the same grids: a grid passed or dropped by one alone would change what a damaged symbol reads as.
    /// </remarks>
    internal static void ScreenGrids(in ImageView image, in PerspectiveSearch search, float svX, float svY, Span<ulong> passing)
    {
#if NET8_0_OR_GREATER
        if (Vector256.IsHardwareAccelerated && IsExactSize(image))
        {
            ScreenGridsVector256(image, search, svX, svY, passing);
            return;
        }
        if (Vector128.IsHardwareAccelerated && IsExactSize(image))
        {
            ScreenGridsVector128(image, search, svX, svY, passing);
            return;
        }
#endif
        ScreenGridsScalar(image, search, svX, svY, passing);
    }

    /// <summary>Scalar fallback and parity reference of <see cref="ScreenGrids"/>.</summary>
    internal static void ScreenGridsScalar(in ImageView image, in PerspectiveSearch search, float svX, float svY, Span<ulong> passing)
    {
        passing.Clear();
        var symbolWidth = RmQRConstants.GetWidth(search.Version);
        var symbolHeight = RmQRConstants.GetHeight(search.Version);
        for (var grid = 0; grid < PerspectiveSearch.Grids; grid++)
        {
            if (search.TryTransform(grid, svX, svY, out var transform)
                && IsFormatCopyWithinABit(image.Luminance, image.Width, image.Height, image.Threshold, transform, subFinderSide: true, symbolWidth, symbolHeight, search.Version))
            {
                passing[grid >> 6] |= 1UL << (grid & 63);
            }
        }
    }

    /// <summary>
    /// The columns the edge timing patterns are read at, rows 0 and h−1, dark at even columns: between the finder and the sub-finder, off the alignment patterns, from the middle outward.
    /// </summary>
    /// <remarks>
    /// The middle is farthest from both anchors, so a grid that is right at them and bent in between fails after a few samples.
    /// </remarks>
    internal readonly ref struct EdgeTimingRows
    {
        /// <summary>More columns than any version is wide, the floats of room a caller gives.</summary>
        public const int MaxColumns = 140;

        /// <summary>The column centres, in modules.</summary>
        public readonly ReadOnlySpan<float> Columns;

        /// <summary>The centre of the bottom row, in modules.</summary>
        public readonly float BottomRow;

        /// <summary>The most samples off the pattern on a grid that agrees, an eighth of them. A half-module drift flips about half the alternating samples, while noise flips a few.</summary>
        public readonly int MaxMismatches;

        public EdgeTimingRows(RmQRVersion version, Span<float> storage)
        {
            var symbolWidth = RmQRConstants.GetWidth(version);
            var alignment = RmQRConstants.GetAlignmentColumns(version);
            var first = 8;
            var last = symbolWidth - 6;
            var middle = (first + last) / 2;
            var count = 0;
            for (var off = 0; middle - off >= first || middle + off <= last; off++)
            {
                if (middle - off >= first && !IsNearAlignment(middle - off, alignment))
                    storage[count++] = middle - off + 0.5f;
                if (off > 0 && middle + off <= last && !IsNearAlignment(middle + off, alignment))
                    storage[count++] = middle + off + 0.5f;
            }
            Columns = storage.Slice(0, count);
            BottomRow = RmQRConstants.GetHeight(version) - 0.5f;
            MaxMismatches = 2 * count / 8;

            static bool IsNearAlignment(int column, ReadOnlySpan<byte> alignment)
            {
                foreach (var center in alignment)
                {
                    if (Math.Abs(column - center) <= 1)
                        return true;
                }
                return false;
            }
        }
    }

    /// <summary>
    /// Cheap far-from-anchor consistency check: whether at most an eighth of the samples of the edge timing patterns are off them, given up once more are.
    /// A grid that is right at both anchors but bent in between (wrong projective coefficient or shear) fails here long before a full sample and RS decode would reject it.
    /// </summary>
    internal static bool TimingRowsAgree(in ImageView image, in EdgeTimingRows rows, in PerspectiveTransform transform)
    {
#if NET8_0_OR_GREATER
        if (Vector128.IsHardwareAccelerated && IsExactSize(image))
            return TimingRowsAgreeVector128(image, rows, transform);
#endif
        return TimingRowsAgreeScalar(image, rows, transform);
    }

    /// <summary>Scalar fallback and parity reference of <see cref="TimingRowsAgree"/>, from column <paramref name="start"/> of the rows on with <paramref name="mismatches"/> met before it.</summary>
    internal static bool TimingRowsAgreeScalar(in ImageView image, in EdgeTimingRows rows, in PerspectiveTransform transform, int start = 0, int mismatches = 0)
    {
        for (var i = start; i < rows.Columns.Length; i++)
        {
            var column = rows.Columns[i];
            var expectedDark = ((int)column & 1) == 0;
            if (SampleDark(image.Luminance, image.Width, image.Height, image.Threshold, transform, column, 0.5f) != expectedDark)
                mismatches++;
            if (SampleDark(image.Luminance, image.Width, image.Height, image.Threshold, transform, column, rows.BottomRow) != expectedDark)
                mismatches++;
            if (mismatches > rows.MaxMismatches)
                return false;
        }
        return true;
    }

#if NET8_0_OR_GREATER
    /// <summary>Whether the last column and row are exact as floats, which the vector tiers' clamp relies on (<see cref="VectorCast.MaxExactFloatSide"/>).</summary>
    private static bool IsExactSize(in ImageView image) => image.Width <= VectorCast.MaxExactFloatSide && image.Height <= VectorCast.MaxExactFloatSide;
#endif
}
