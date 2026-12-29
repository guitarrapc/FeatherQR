#if NET8_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Internals.RmQR;

internal static partial class RmQRImageDecoder
{
    /// <summary>The scalar classification four points at a time: the same expressions and comparisons per lane, the pixel taken only where the lane is certain.</summary>
    internal static void ClassifySubFinderLatticeVector128(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, float predictedX, float predictedY, float uX, float uY, float svX, float svY, int side, float marginX, float marginY, Span<ulong> mismatchIfDark, Span<ulong> mismatchIfLight)
    {
        var first = -(side - 1) / 2;
        var laneHalves = Vector128.Create(0f, 0.5f, 1f, 1.5f);
        var columnU = Vector128.Create(uX);
        var columnV = Vector128.Create(uY);
        var marginXs = Vector128.Create(marginX);
        var marginYs = Vector128.Create(marginY);
        var minusOne = Vector128.Create(-1f);
        var widths = Vector128.Create((float)width);
        var heights = Vector128.Create((float)height);
        var stride = Vector128.Create(width);
        var level = (int)threshold;
        var sideMask = side == 64 ? ulong.MaxValue : (1UL << side) - 1;
        for (var row = 0; row < side; row++)
        {
            var halfV = (first + row) * 0.5f;
            var rowX = Vector128.Create(predictedX + halfV * svX);
            var rowY = Vector128.Create(predictedY + halfV * svY);
            var ifDark = 0UL;
            var ifLight = 0UL;
            // Lanes past the side are classified and masked off below. A certain lane is inside the image whatever its column.
            for (var column = 0; column < side; column += 4)
            {
                // (first + column) / 2 plus a lane's half is exact, as the scalar half is
                var halfU = Vector128.Create((first + column) * 0.5f) + laneHalves;
                var x = rowX + halfU * columnU;
                var y = rowY + halfU * columnV;
                var xLow = x - marginXs;
                var xHigh = x + marginXs;
                var yLow = y - marginYs;
                var yHigh = y + marginYs;

                var outside = Vector128.LessThanOrEqual(xHigh, minusOne) | Vector128.GreaterThanOrEqual(xLow, widths)
                    | Vector128.LessThanOrEqual(yHigh, minusOne) | Vector128.GreaterThanOrEqual(yLow, heights);
                // "Not inside", as the scalar tier writes it, so a NaN lane is near the border too
                var inside = Vector128.GreaterThan(xLow, minusOne) & Vector128.LessThan(xHigh, widths)
                    & Vector128.GreaterThan(yLow, minusOne) & Vector128.LessThan(yHigh, heights);
                // Truncating, as the scalar cast does. A lane out of range or NaN is not inside and not read.
                var pxLow = VectorCast.ToInt32Native(xLow);
                var pyLow = VectorCast.ToInt32Native(yLow);
                var onePixel = Vector128.Equals(pxLow, VectorCast.ToInt32Native(xHigh)) & Vector128.Equals(pyLow, VectorCast.ToInt32Native(yHigh));
                var certain = onePixel & inside.AsInt32();

                var outsideBits = (ulong)outside.ExtractMostSignificantBits() << column;
                ifDark |= outsideBits;
                ifLight |= outsideBits;
                var certainBits = certain.ExtractMostSignificantBits();
                if (certainBits == 0)
                    continue;
                // Every lane is read, since a loop over the certain lanes spills the indices and branches on a count that varies.
                // A lane that is not certain may hold no pixel, so it reads pixel 0 and its bit is masked off.
                var index = Vector128.ConditionalSelect(certain, pyLow * stride + pxLow, Vector128<int>.Zero);
                var dark = (uint)(luminance[index.GetElement(0)] - level) >> 31
                    | (uint)(luminance[index.GetElement(1)] - level) >> 31 << 1
                    | (uint)(luminance[index.GetElement(2)] - level) >> 31 << 2
                    | (uint)(luminance[index.GetElement(3)] - level) >> 31 << 3;
                ifLight |= (ulong)(dark & certainBits) << column;
                ifDark |= (ulong)(~dark & certainBits) << column;
            }
            mismatchIfDark[row] = ifDark & sideMask;
            mismatchIfLight[row] = ifLight & sideMask;
        }
    }

    /// <summary>
    /// Vector128 grid sampler: 8 module centres per step, with a projective and an affine variant.
    /// Byte-identical to <see cref="SampleGridScalar"/>.
    /// </summary>
    /// <remarks>
    /// Exactness is by construction, and each step is chosen to preserve it: lanes keep the scalar's own association <c>((a1x*gridX) + a2x*gridY) + a3x</c> (folding the last two into a row constant would re-associate), there is no FMA contraction and no reciprocal multiply, and the affine variant only skips a division by exactly <c>1f</c>.
    /// That is also why this is a separate implementation from the Standard QR row kernel, which computes <c>1/d</c> once and multiplies twice: it rounds differently.
    /// The overlapping tail block re-samples up to three already-written modules. It reads the same inputs and writes the same values.
    /// <para>
    /// The clamp is what makes the unchecked gather safe: px and py are pinned to [0, width-1] and [0, height-1].
    /// That relies on the caller having sliced <paramref name="luminance"/> to exactly width * height, as DecodeLuminance does. This method skips the bounds checks the scalar loop keeps, so a short span reads out of bounds here where it would throw there.
    /// It also relies on width-1 and height-1 being exact as floats, so a side past <see cref="VectorCast.MaxExactFloatSide"/> goes to the scalar loop.
    /// </para>
    /// </remarks>
    internal static void SampleGridSimd128(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in PerspectiveTransform transform, int columns, int rows, Span<byte> modules)
    {
        if (!Vector128.IsHardwareAccelerated || columns < Simd128MinColumns || width > VectorCast.MaxExactFloatSide || height > VectorCast.MaxExactFloatSide)
        {
            SampleGridScalar(luminance, width, height, threshold, transform, columns, rows, modules);
            return;
        }

        // Affine frames have an exactly unit denominator, so both divisions drop out.
        // This is not a heuristic about typical input: TryFrame and TryScaledFrame build the unrefined, isotropic and anisotropic frames with perspectiveX = perspectiveY = 0, so those attempts land here.
        if (transform.a13 == 0f && transform.a23 == 0f && transform.a33 == 1f)
        {
            SampleGridSimd128Affine(luminance, width, height, threshold, transform, columns, rows, modules);
            return;
        }

        var laneOffsetsLo = Vector128.Create(0.5f, 1.5f, 2.5f, 3.5f);
        var laneOffsetsHi = Vector128.Create(4.5f, 5.5f, 6.5f, 7.5f);
        var a11 = Vector128.Create(transform.a11);
        var a12 = Vector128.Create(transform.a12);
        var a13 = Vector128.Create(transform.a13);
        var a31 = Vector128.Create(transform.a31);
        var a32 = Vector128.Create(transform.a32);
        var a33 = Vector128.Create(transform.a33);
        var lastX = Vector128.Create((float)(width - 1));
        var lastY = Vector128.Create((float)(height - 1));
        var widthVector = Vector128.Create(width);

        ref var luminanceRef = ref MemoryMarshal.GetReference(luminance);
        ref var moduleRef = ref MemoryMarshal.GetReference(modules);

        for (var row = 0; row < rows; row++)
        {
            var gridY = row + 0.5f;
            var rowBase = row * columns;
            var rowX = Vector128.Create(transform.a21 * gridY);
            var rowY = Vector128.Create(transform.a22 * gridY);
            var rowDenominator = Vector128.Create(transform.a23 * gridY);

            var column = 0;
            for (; column + 8 <= columns; column += 8)
            {
                var columnVector = Vector128.Create((float)column);
                var gridXLo = laneOffsetsLo + columnVector;
                var gridXHi = laneOffsetsHi + columnVector;
                var denominatorLo = a13 * gridXLo + rowDenominator + a33;
                var denominatorHi = a13 * gridXHi + rowDenominator + a33;
                var xLo = (a11 * gridXLo + rowX + a31) / denominatorLo;
                var yLo = (a12 * gridXLo + rowY + a32) / denominatorLo;
                var xHi = (a11 * gridXHi + rowX + a31) / denominatorHi;
                var yHi = (a12 * gridXHi + rowY + a32) / denominatorHi;

                // The pixel the scalar tier's PixelIndex.Clamp takes
                var indexLo = VectorCast.ToPixel(yLo, lastY) * widthVector
                    + VectorCast.ToPixel(xLo, lastX);
                var indexHi = VectorCast.ToPixel(yHi, lastY) * widthVector
                    + VectorCast.ToPixel(xHi, lastX);

                // Lane extraction, not a spill of the index vector to the stack: the reload sits on the critical path of every gather.
                ref var destination = ref Unsafe.Add(ref moduleRef, rowBase + column);
                Unsafe.Add(ref destination, 0) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(0)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 1) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(1)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 2) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(2)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 3) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(3)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 4) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(0)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 5) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(1)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 6) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(2)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 7) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(3)) < threshold ? (byte)1 : (byte)0;
            }

            while (column < columns)
            {
                var start = Math.Min(column, columns - 4);
                var gridX = laneOffsetsLo + Vector128.Create((float)start);
                var denominator = a13 * gridX + rowDenominator + a33;
                var x = (a11 * gridX + rowX + a31) / denominator;
                var y = (a12 * gridX + rowY + a32) / denominator;

                var index = VectorCast.ToPixel(y, lastY) * widthVector
                    + VectorCast.ToPixel(x, lastX);

                ref var destination = ref Unsafe.Add(ref moduleRef, rowBase + start);
                Unsafe.Add(ref destination, 0) = Unsafe.Add(ref luminanceRef, index.GetElement(0)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 1) = Unsafe.Add(ref luminanceRef, index.GetElement(1)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 2) = Unsafe.Add(ref luminanceRef, index.GetElement(2)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 3) = Unsafe.Add(ref luminanceRef, index.GetElement(3)) < threshold ? (byte)1 : (byte)0;
                column = start + 4;
            }
        }
    }

    /// <summary>
    /// Affine tier of <see cref="SampleGridSimd128"/>: the denominator is exactly 1f, so x / 1f == x and both divisions are dropped.
    /// Everything else (the hoisted products, the clamp, the overlapping tail) matches the projective kernel, and the sampled bytes match <see cref="SampleGridScalar"/>.
    /// </summary>
    /// <remarks>
    /// A separate method rather than a branch inside the shared loop: it keeps the projective kernel's constants out of the affine loop's register budget.
    /// </remarks>
    private static void SampleGridSimd128Affine(ReadOnlySpan<byte> luminance, int width, int height, byte threshold, in PerspectiveTransform transform, int columns, int rows, Span<byte> modules)
    {
        var laneOffsetsLo = Vector128.Create(0.5f, 1.5f, 2.5f, 3.5f);
        var laneOffsetsHi = Vector128.Create(4.5f, 5.5f, 6.5f, 7.5f);
        var a11 = Vector128.Create(transform.a11);
        var a12 = Vector128.Create(transform.a12);
        var a31 = Vector128.Create(transform.a31);
        var a32 = Vector128.Create(transform.a32);
        var lastX = Vector128.Create((float)(width - 1));
        var lastY = Vector128.Create((float)(height - 1));
        var widthVector = Vector128.Create(width);

        ref var luminanceRef = ref MemoryMarshal.GetReference(luminance);
        ref var moduleRef = ref MemoryMarshal.GetReference(modules);

        for (var row = 0; row < rows; row++)
        {
            var gridY = row + 0.5f;
            var rowBase = row * columns;
            var rowX = Vector128.Create(transform.a21 * gridY);
            var rowY = Vector128.Create(transform.a22 * gridY);

            var column = 0;
            for (; column + 8 <= columns; column += 8)
            {
                var columnVector = Vector128.Create((float)column);
                var gridXLo = laneOffsetsLo + columnVector;
                var gridXHi = laneOffsetsHi + columnVector;
                var xLo = a11 * gridXLo + rowX + a31;
                var yLo = a12 * gridXLo + rowY + a32;
                var xHi = a11 * gridXHi + rowX + a31;
                var yHi = a12 * gridXHi + rowY + a32;

                // The pixel the scalar tier's PixelIndex.Clamp takes
                var indexLo = VectorCast.ToPixel(yLo, lastY) * widthVector
                    + VectorCast.ToPixel(xLo, lastX);
                var indexHi = VectorCast.ToPixel(yHi, lastY) * widthVector
                    + VectorCast.ToPixel(xHi, lastX);

                ref var destination = ref Unsafe.Add(ref moduleRef, rowBase + column);
                Unsafe.Add(ref destination, 0) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(0)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 1) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(1)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 2) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(2)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 3) = Unsafe.Add(ref luminanceRef, indexLo.GetElement(3)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 4) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(0)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 5) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(1)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 6) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(2)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 7) = Unsafe.Add(ref luminanceRef, indexHi.GetElement(3)) < threshold ? (byte)1 : (byte)0;
            }

            while (column < columns)
            {
                var start = Math.Min(column, columns - 4);
                var gridX = laneOffsetsLo + Vector128.Create((float)start);
                var x = a11 * gridX + rowX + a31;
                var y = a12 * gridX + rowY + a32;

                var index = VectorCast.ToPixel(y, lastY) * widthVector
                    + VectorCast.ToPixel(x, lastX);

                ref var destination = ref Unsafe.Add(ref moduleRef, rowBase + start);
                Unsafe.Add(ref destination, 0) = Unsafe.Add(ref luminanceRef, index.GetElement(0)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 1) = Unsafe.Add(ref luminanceRef, index.GetElement(1)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 2) = Unsafe.Add(ref luminanceRef, index.GetElement(2)) < threshold ? (byte)1 : (byte)0;
                Unsafe.Add(ref destination, 3) = Unsafe.Add(ref luminanceRef, index.GetElement(3)) < threshold ? (byte)1 : (byte)0;
                column = start + 4;
            }
        }
    }

    /// <summary>
    /// <see cref="ScreenGridsScalar"/> four grids at a time, a grid a lane, the block given up once every lane is two bits off both words.
    /// </summary>
    /// <remarks>
    /// Exact as the grid sampler is (<see cref="SampleGridSimd128"/>): each lane forms the scalar's expressions in the scalar's order, with no FMA contraction and no reciprocal.
    /// The comparisons that drop a grid are the scalar's own, so a lane that is no number stays in as it does there, and reads light.
    /// The clamp keeps every index inside the image, so the reads need no bounds check. It relies on the luminance being width · height long, as every reading's is.
    /// </remarks>
    internal static void ScreenGridsVector128(in ImageView image, in PerspectiveSearch search, float svX, float svY, Span<ulong> passing)
    {
        passing.Clear();
        var symbolWidth = RmQRConstants.GetWidth(search.Version);
        var symbolHeight = RmQRConstants.GetHeight(search.Version);
        var wordM = RmQRFormatInformationDecoder.Word(search.Version, RmQREccLevel.M, subFinderSide: true);
        var wordH = RmQRFormatInformationDecoder.Word(search.Version, RmQREccLevel.H, subFinderSide: true);
        RmQRConstants.GetFormatBlock(subFinderSide: true, symbolHeight, symbolWidth, out var rowBase, out var colBase);
        var uDotV = search.UX * svX + search.UY * svY;
        var qb = 2f * search.DX * search.DY * uDotV;
        var rowTerm = Vector128.Create(search.DY * search.DY * (svX * svX + svY * svY));
        var qbSquared = Vector128.Create(qb * qb);
        var fourQA = Vector128.Create(4f * search.QA);
        var minusQB = Vector128.Create(-qb);
        var twoQA = Vector128.Create(2f * search.QA);
        var downX = Vector128.Create(search.DY * svX);
        var downY = Vector128.Create(search.DY * svY);
        var least = Vector128.Create(0.7f);
        var most = Vector128.Create(1.4f);
        var one = Vector128.Create(1f);
        var lastX = Vector128.Create((float)(image.Width - 1));
        var lastY = Vector128.Create((float)(image.Height - 1));
        var stride = Vector128.Create(image.Width);
        var level = (int)image.Threshold;
        ref var luminance = ref MemoryMarshal.GetReference(image.Luminance);
        for (var grid = 0; grid < PerspectiveSearch.Grids; grid += 4)
        {
            var qc = rowTerm - Vector128.Create(search.RequiredSquared.Slice(grid, 4));
            var discriminant = qbSquared - fourQA * qc;
            var a = (minusQB + Vector128.Sqrt(discriminant)) / twoQA;
            var dropped = Vector128.LessThanOrEqual(discriminant, Vector128<float>.Zero) | Vector128.LessThan(a, least) | Vector128.GreaterThan(a, most);
            var alive = ~dropped.ExtractMostSignificantBits() & 0xFu;
            if (PerspectiveSearch.Grids - grid < 4)
                alive &= (1u << (PerspectiveSearch.Grids - grid)) - 1;
            if (alive == 0)
                continue;

            var along = a * search.DX;
            var jX = along * search.UX + downX;
            var jY = along * search.UY + downY;
            var jLength = Vector128.Sqrt(jX * jX + jY * jY);
            alive &= ~Vector128.LessThanOrEqual(jLength, Vector128<float>.Zero).ExtractMostSignificantBits();
            var lengths = jLength * search.ObservedLength;
            var cos = (jX * search.ObservedX + jY * search.ObservedY) / lengths;
            var sin = (jX * search.ObservedY - jY * search.ObservedX) / lengths;
            var uX = a * (cos * search.UX - sin * search.UY);
            var uY = a * (sin * search.UX + cos * search.UY);
            var vX = cos * svX - sin * svY;
            var vY = sin * svX + cos * svY;

            // PerspectiveTransform.FromLocalFrame
            var a13 = Vector128.Create(search.PerspectiveX.Slice(grid, 4));
            var a23 = Vector128.Create(search.PerspectiveY.Slice(grid, 4));
            var d0 = Vector128.Create(search.FinderDenominator.Slice(grid, 4));
            var a11 = uX * d0 + search.CenterX * a13;
            var a12 = uY * d0 + search.CenterY * a13;
            var a21 = vX * d0 + search.CenterX * a23;
            var a22 = vY * d0 + search.CenterY * a23;
            var a31 = search.CenterX * d0 - a11 * FinderCenter - a21 * FinderCenter;
            var a32 = search.CenterY * d0 - a12 * FinderCenter - a22 * FinderCenter;

            // Per lane: a bit off each word, and a second one
            uint offM = 0, twoOffM = 0, offH = 0, twoOffH = 0;
            for (var bit = 0; bit < 18 && alive != 0; bit++)
            {
                FormatBitModule(bit, subFinderSide: true, symbolWidth, symbolHeight, rowBase, colBase, out var row, out var col);
                var gridX = col + 0.5f;
                var gridY = row + 0.5f;
                var denominator = a13 * gridX + a23 * gridY + one;
                var x = (a11 * gridX + a21 * gridY + a31) / denominator;
                var y = (a12 * gridX + a22 * gridY + a32) / denominator;
                var index = VectorCast.ToPixel(y, lastY) * stride + VectorCast.ToPixel(x, lastX);
                var dark = IsDark(ref luminance, index.GetElement(0), level)
                    | IsDark(ref luminance, index.GetElement(1), level) << 1
                    | IsDark(ref luminance, index.GetElement(2), level) << 2
                    | IsDark(ref luminance, index.GetElement(3), level) << 3;
                // SampleDark reads a point that is no number as light
                dark &= (Vector128.Equals(x, x) & Vector128.Equals(y, y)).ExtractMostSignificantBits();
                var missM = dark ^ (uint)-(wordM >> bit & 1);
                var missH = dark ^ (uint)-(wordH >> bit & 1);
                twoOffM |= offM & missM;
                offM |= missM;
                twoOffH |= offH & missH;
                offH |= missH;
                alive &= ~(twoOffM & twoOffH);
            }
            passing[grid >> 6] |= (ulong)alive << (grid & 63);
        }
    }

    /// <summary>
    /// <see cref="TimingRowsAgreeScalar"/> four columns at a time, the bound asked after both rows of each four. Exact as <see cref="ScreenGridsVector128"/> is.
    /// </summary>
    internal static bool TimingRowsAgreeVector128(in ImageView image, in EdgeTimingRows rows, in PerspectiveTransform transform)
    {
        var a11 = Vector128.Create(transform.a11);
        var a12 = Vector128.Create(transform.a12);
        var a13 = Vector128.Create(transform.a13);
        var a31 = Vector128.Create(transform.a31);
        var a32 = Vector128.Create(transform.a32);
        var a33 = Vector128.Create(transform.a33);
        var lastX = Vector128.Create((float)(image.Width - 1));
        var lastY = Vector128.Create((float)(image.Height - 1));
        var stride = Vector128.Create(image.Width);
        var level = (int)image.Threshold;
        ref var luminance = ref MemoryMarshal.GetReference(image.Luminance);
        var mismatches = 0;
        var i = 0;
        for (; i + 4 <= rows.Columns.Length; i += 4)
        {
            var columns = Vector128.Create(rows.Columns.Slice(i, 4));
            // Light is expected at odd columns
            var light = Vector128.ShiftLeft(VectorCast.ToInt32Native(columns), 31).ExtractMostSignificantBits();
            var alongX = a11 * columns;
            var alongY = a12 * columns;
            var alongDenominator = a13 * columns;
            for (var side = 0; side < 2; side++)
            {
                var gridY = side == 0 ? 0.5f : rows.BottomRow;
                var denominator = alongDenominator + Vector128.Create(transform.a23 * gridY) + a33;
                var x = (alongX + Vector128.Create(transform.a21 * gridY) + a31) / denominator;
                var y = (alongY + Vector128.Create(transform.a22 * gridY) + a32) / denominator;
                var index = VectorCast.ToPixel(y, lastY) * stride + VectorCast.ToPixel(x, lastX);
                var dark = IsDark(ref luminance, index.GetElement(0), level)
                    | IsDark(ref luminance, index.GetElement(1), level) << 1
                    | IsDark(ref luminance, index.GetElement(2), level) << 2
                    | IsDark(ref luminance, index.GetElement(3), level) << 3;
                dark &= (Vector128.Equals(x, x) & Vector128.Equals(y, y)).ExtractMostSignificantBits();
                // Off the pattern where a sample is as dark as its column is light
                mismatches += BitOperations.PopCount(~(dark ^ light) & 0xF);
            }
            if (mismatches > rows.MaxMismatches)
                return false;
        }
        return TimingRowsAgreeScalar(image, rows, transform, i, mismatches);
    }

    /// <summary>1 where the pixel is dark, without a branch: next to a wrong grid a sample is a coin toss.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static uint IsDark(ref byte luminance, int index, int level) => (uint)(Unsafe.Add(ref luminance, index) - level) >> 31;

    internal partial struct TransformGrid
    {
        public readonly void Map(Vector128<float> u, Vector128<float> v, out Vector128<float> x, out Vector128<float> y) => _transform.Transform(u, v, out x, out y);
    }
}
#endif
