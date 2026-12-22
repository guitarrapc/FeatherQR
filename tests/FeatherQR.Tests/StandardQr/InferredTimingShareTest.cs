using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The share of timing modules wrong that the inferred finder's search compares its positions by, given up early, against a count of every module: the position the comparison takes is the same.
/// </summary>
public class InferredTimingShareTest
{
    [Test]
    [Arguments(21, false)]
    [Arguments(21, true)]
    [Arguments(57, false)]
    [Arguments(57, true)]
    [Arguments(177, false)]
    [Arguments(177, true)]
    public async Task GivenUpEarly_ComparesAsTheFullCount(int dimension, bool withGrey)
    {
        const int Module = 2;
        var side = dimension * Module;
        var random = new Random(dimension);
        int better = 0, tied = 0, worse = 0, early = 0;
        for (var trial = 0; trial < 300; trial++)
        {
            // The timing patterns with a share of their modules flipped, up to half
            var flipped = random.NextDouble() / 2;
            var luminance = new byte[side * side];
            Array.Fill(luminance, (byte)220);
            for (var i = 8; i < dimension - 8; i++)
            {
                Paint(luminance, side, 6, i, ((i & 1) == 0) ^ (random.NextDouble() < flipped));
                Paint(luminance, side, i, 6, ((i & 1) == 0) ^ (random.NextDouble() < flipped));
            }
            var grey = default(GreyLevels);
            if (withGrey)
            {
                // A pixel between the two levels, away from the lines, enables them
                luminance[^1] = 128;
                Binarizer.ComputeOtsuThreshold(luminance, out grey);
                await Assert.That(grey.IsEnabled).IsTrue();
            }
            var transform = PerspectiveTransform.QuadrilateralToQuadrilateral(0f, 0f, dimension, 0f, dimension, dimension, 0f, dimension, 0f, 0f, side, 0f, side, side, 0f, side);

            var full = Reference(luminance, side, dimension);
            await Assert.That(Share(luminance, side, grey, transform, dimension, float.PositiveInfinity, tieLoses: false)).IsEqualTo(full);

            // The best so far: the share itself, one module either side of it, and any other
            var module = 1f / (2f * (dimension - 16));
            foreach (var best in new[] { full, full + module, full - module, random.NextSingle() / 2 })
            {
                foreach (var tieLoses in new[] { false, true })
                {
                    var share = Share(luminance, side, grey, transform, dimension, best, tieLoses);
                    await Assert.That(share < best || (share == best && !tieLoses)).IsEqualTo(full < best || (full == best && !tieLoses)).Because($"{full} against {best}");
                    if (full < best || (full == best && !tieLoses))
                        await Assert.That(share).IsEqualTo(full);
                    if (share < full)
                        early++;
                }
                better += full < best ? 1 : 0;
                tied += full == best ? 1 : 0;
                worse += full > best ? 1 : 0;
            }
        }

        await Assert.That(better).IsGreaterThan(100);
        await Assert.That(tied).IsGreaterThan(100);
        await Assert.That(worse).IsGreaterThan(100);
        await Assert.That(early).IsGreaterThan(50).Because("a position is given up before its last module");
    }

    private static float Share(byte[] luminance, int side, in GreyLevels grey, in PerspectiveTransform transform, int dimension, float best, bool tieLoses)
        => QRImageDecoder.TimingWrongShare(new ImageView(luminance, side, side, 128, grey), transform, dimension, best, tieLoses);

    private static void Paint(byte[] luminance, int side, int row, int column, bool dark)
    {
        for (var y = 0; y < 2; y++)
            luminance.AsSpan((row * 2 + y) * side + column * 2, 2).Fill(dark ? (byte)30 : (byte)220);
    }

    private static float Reference(byte[] luminance, int side, int dimension)
    {
        var wrong = 0;
        for (var i = 8; i < dimension - 8; i++)
        {
            wrong += luminance[(6 * 2 + 1) * side + i * 2 + 1] < 128 == ((i & 1) == 0) ? 0 : 1;
            wrong += luminance[(i * 2 + 1) * side + 6 * 2 + 1] < 128 == ((i & 1) == 0) ? 0 : 1;
        }
        return wrong / (2f * (dimension - 16));
    }
}
