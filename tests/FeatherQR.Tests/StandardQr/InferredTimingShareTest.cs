using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The share of timing modules wrong that the inferred finder's search compares its positions by, given up early, against a count of every module: a share at or below the best is the full count's, and one given up is above the best, so the search takes the same position on either count.
/// At 57 and 177 modules a side, some shares times the module count round to just under the count of a tie, which none does at 21.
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

            var samples = 2 * (dimension - 16);
            var wrong = Reference(luminance, side, dimension);
            var full = wrong / (float)samples;
            await Assert.That(Share(luminance, side, grey, transform, dimension, float.PositiveInfinity)).IsEqualTo(full);

            // The best so far, a share as the search holds one: this count, one module either side of it, and any other
            foreach (var bestWrong in new[] { wrong, wrong + 1, Math.Max(0, wrong - 1), random.Next(samples / 2) })
            {
                var best = bestWrong / (float)samples;
                var share = Share(luminance, side, grey, transform, dimension, best);
                if (full <= best)
                    await Assert.That(share).IsEqualTo(full).Because($"{wrong} wrong against a best of {bestWrong}");
                else
                    await Assert.That(share).IsGreaterThan(best).Because($"{wrong} wrong against a best of {bestWrong}");
                if (share < full)
                    early++;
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

    private static float Share(byte[] luminance, int side, in GreyLevels grey, in PerspectiveTransform transform, int dimension, float best)
        => QRImageDecoder.TimingWrongShare(new ImageView(luminance, side, side, 128, grey), transform, dimension, best);

    private static void Paint(byte[] luminance, int side, int row, int column, bool dark)
    {
        for (var y = 0; y < 2; y++)
            luminance.AsSpan((row * 2 + y) * side + column * 2, 2).Fill(dark ? (byte)30 : (byte)220);
    }

    private static int Reference(byte[] luminance, int side, int dimension)
    {
        var wrong = 0;
        for (var i = 8; i < dimension - 8; i++)
        {
            wrong += luminance[(6 * 2 + 1) * side + i * 2 + 1] < 128 == ((i & 1) == 0) ? 0 : 1;
            wrong += luminance[(i * 2 + 1) * side + 6 * 2 + 1] < 128 == ((i & 1) == 0) ? 0 : 1;
        }
        return wrong;
    }
}
