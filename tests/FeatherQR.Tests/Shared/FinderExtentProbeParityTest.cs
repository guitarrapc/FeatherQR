using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The extent probe (<see cref="FinderExtentProbe"/>), which stops counting a step once its shares are certain, against the walk that samples every step whole.
/// </summary>
/// <remarks>
/// A yes in place of a no skips the search a turned Micro QR symbol is read by, so the answers have to be the same and not nearly so.
/// The images are strips of random density along the walk, most of them near the shares a step is judged by, because a symbol's modules seldom come that close.
/// </remarks>
public class FinderExtentProbeParityTest
{
    /// <summary>Module lengths in pixels, how many images of each, and the modules asked about: fewer at the large ones, whose images would be large. A line of samples over 73 and over 146 px is counted in two and in three pieces.</summary>
    [Test]
    [Arguments(0.45f, 1.2f, 1500, 15)]
    [Arguments(1.2f, 4.5f, 2000, 15)]
    [Arguments(4.5f, 12f, 200, 15)]
    [Arguments(20f, 30f, 40, 5)]
    [Arguments(72f, 75f, 24, 2)]
    [Arguments(146f, 150f, 10, 1)]
    public async Task ExtendsBeyond_MatchesTheWalkOverEverySample(float shortest, float longest, int images, int modules)
    {
        var random = new Random(images);
        var mismatches = new List<string>();
        int yes = 0, no = 0, offTheImage = 0;
        for (var i = 0; i < images; i++)
        {
            float Between(float low, float high) => low + (float)random.NextDouble() * (high - low);
            float uSize = Between(shortest, longest), vSize = Between(shortest, longest);
            // Two in three turned, and the axes not square to each other, as under perspective
            var turn = i % 3 == 0 ? random.Next(4) * MathF.PI / 2 : Between(0, 2 * MathF.PI);
            var lean = i % 3 == 0 ? 0f : Between(-0.3f, 0.3f);
            var axes = new OrientationCandidate(uSize * MathF.Cos(turn), uSize * MathF.Sin(turn), -vSize * MathF.Sin(turn + lean), vSize * MathF.Cos(turn + lean), uSize, vSize);

            // Most images hold the whole walk, some end within it
            var reach = (4.25f + modules + 1.5f) * longest + 3.5f * longest + 2f;
            var side = (int)(2 * reach * (i % 5 == 0 ? Between(0.5f, 1f) : 1f)) + 1;
            float centerX = side / 2f + Between(-1f, 1f), centerY = side / 2f + Between(-1f, 1f);
            var threshold = (byte)random.Next(1, 256);
            var luminance = Strips(random, side, centerX, centerY, axes, threshold);
            var image = new ImageView(luminance, side, side, threshold, default);

            var want = Reference(luminance, side, side, threshold, centerX, centerY, axes, modules, out var left);
            var got = FinderExtentProbe.ExtendsBeyond(image, centerX, centerY, axes, modules);
            if (got != want)
                mismatches.Add($"image {i}: {got} for {want}");
            if (want)
                yes++;
            else
                no++;
            if (left)
                offTheImage++;
        }

        await Assert.That(mismatches).IsEmpty().Because($"{mismatches.Count} of {images}: {string.Join("; ", mismatches.Take(5))}");
        // The premise: both answers are met often, and walks that leave the image too
        await Assert.That(yes).IsGreaterThanOrEqualTo(images / 10);
        await Assert.That(no).IsGreaterThanOrEqualTo(images / 10);
        await Assert.That(offTheImage).IsGreaterThan(0);
    }

    /// <summary>
    /// A step whose last line alone is dark holds exactly a quarter, so it counts as dark, and it is known only at the last sample. One pixel fewer in three steps running ends the walk.
    /// </summary>
    [Test]
    [Arguments(0, true)]
    [Arguments(1, false)]
    public async Task ExtendsBeyond_StepsOfExactlyAQuarter_AreKnownAtTheirLastSample(int missing, bool expected)
    {
        // Upright modules of 8 px from a whole pixel: a step is four columns of 56 pixels, the first of them 34 from the centre
        const int Module = 8, Modules = 15, Side = 400, Center = 200;
        var luminance = new byte[Side * Side];
        Array.Fill(luminance, (byte)255);
        for (var column = Center + 34 + 3; column < Side; column += 4)
        {
            for (var row = Center - 28; row < Center + 28 - missing; row++)
                luminance[row * Side + column] = 0;
        }
        var axes = new OrientationCandidate(Module, 0f, 0f, Module, Module, Module);

        await Assert.That(Reference(luminance, Side, Side, 128, Center, Center, axes, Modules, out _)).IsEqualTo(expected);
        await Assert.That(FinderExtentProbe.ExtendsBeyond(new ImageView(luminance, Side, Side, 128, default), Center, Center, axes, Modules)).IsEqualTo(expected);
    }

    /// <summary>A line longer than its offsets are held for is dark at its far end only, so the steps are dark only when its second piece goes on where the first ended.</summary>
    [Test]
    [Arguments(170, true)]
    [Arguments(140, false)]
    public async Task ExtendsBeyond_LineDarkAtItsFarEnd_ReadsEveryPiece(int darkPixels, bool expected)
    {
        // 630 samples a line, over the probe's MaxOffsets, and a quarter of them 158
        const int Module = 90, Modules = 2, Side = 1600, Center = 800;
        var luminance = new byte[Side * Side];
        Array.Fill(luminance, (byte)255);
        for (var row = Center + 7 * Module / 2 - darkPixels; row < Center + 7 * Module / 2; row++)
            luminance.AsSpan(row * Side + Center + 4 * Module, Side - Center - 4 * Module).Clear();
        var axes = new OrientationCandidate(Module, 0f, 0f, Module, Module, Module);

        await Assert.That(Reference(luminance, Side, Side, 128, Center, Center, axes, Modules, out _)).IsEqualTo(expected);
        await Assert.That(FinderExtentProbe.ExtendsBeyond(new ImageView(luminance, Side, Side, 128, default), Center, Center, axes, Modules)).IsEqualTo(expected);
    }

    /// <summary>An image whose dark share changes every half module of the distance along each axis, each share near one of the limits or anywhere.</summary>
    private static byte[] Strips(Random random, int side, float centerX, float centerY, in OrientationCandidate axes, byte threshold)
    {
        // How the shares near the lower limit lean is the image's own, so that some images run light in every direction and some in none
        var lean = (float)random.NextDouble() * 0.1f - 0.06f;
        var shares = new float[4, 64];
        for (var direction = 0; direction < 4; direction++)
        {
            for (var strip = 0; strip < 64; strip++)
            {
                shares[direction, strip] = random.Next(8) switch
                {
                    < 6 => 0.25f + lean + (float)(random.NextDouble() - 0.5) * 0.08f,
                    6 => 0.9f + (float)(random.NextDouble() - 0.5) * 0.06f,
                    _ => (float)random.NextDouble(),
                };
            }
        }

        var luminance = new byte[side * side];
        var determinant = axes.UX * axes.VY - axes.UY * axes.VX;
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                float dx = x + 0.5f - centerX, dy = y + 0.5f - centerY;
                var along = (dx * axes.VY - dy * axes.VX) / determinant;
                var across = (dy * axes.UX - dx * axes.UY) / determinant;
                var direction = Math.Abs(along) >= Math.Abs(across) ? along >= 0 ? 0 : 1 : across >= 0 ? 2 : 3;
                var strip = Math.Min(63, (int)((Math.Max(Math.Abs(along), Math.Abs(across)) + 0.25f) * 2));
                var dark = random.NextDouble() < shares[direction, strip];
                // At the threshold a pixel is light, a level under it dark
                luminance[y * side + x] = dark ? (byte)(threshold - 1 - random.Next(Math.Min(2, (int)threshold))) : (byte)Math.Min(255, threshold + random.Next(2));
            }
        }
        return luminance;
    }

    /// <summary>The walk as it was before it stopped early, transcribed: every sample of a step, and its share compared with the limits.</summary>
    private static bool Reference(byte[] luminance, int width, int height, byte threshold, float centerX, float centerY, in OrientationCandidate axes, int modules, out bool leftTheImage)
    {
        leftTheImage = false;
        return Walk(axes.UX, axes.UY, axes.VX, axes.VY, ref leftTheImage) || Walk(-axes.UX, -axes.UY, axes.VX, axes.VY, ref leftTheImage)
            || Walk(axes.VX, axes.VY, axes.UX, axes.UY, ref leftTheImage) || Walk(-axes.VX, -axes.VY, axes.UX, axes.UY, ref leftTheImage);

        bool Walk(float ux, float uy, float vx, float vy, ref bool leftTheImage)
        {
            var alongLength = (float)Math.Sqrt(ux * ux + uy * uy);
            var acrossLength = (float)Math.Sqrt(vx * vx + vy * vy);
            if (alongLength < 0.5f || acrossLength < 0.5f)
                return false;

            var alongStep = Math.Min(1f / alongLength, 0.25f);
            var acrossStep = Math.Min(1f / acrossLength, 0.5f);
            var lightRun = 1;
            var previousShare = 0f;
            for (var step = 0; step <= 2 * modules + 1; step++)
            {
                var from = 4.25f + step * 0.5f;
                int dark = 0, total = 0;
                for (var along = from + alongStep * 0.5f; along < from + 0.5f; along += alongStep)
                {
                    for (var across = -3.5f + acrossStep * 0.5f; across < 3.5f; across += acrossStep)
                    {
                        var x = (int)Math.Floor(centerX + along * ux + across * vx);
                        var y = (int)Math.Floor(centerY + along * uy + across * vy);
                        if (x < 0 || y < 0 || x >= width || y >= height)
                        {
                            leftTheImage = true;
                            return false;
                        }
                        total++;
                        if (luminance[y * width + x] < threshold)
                            dark++;
                    }
                }

                var share = dark / (float)total;
                if (share < 0.25f)
                {
                    if (++lightRun == 3)
                        return false;
                }
                else
                {
                    lightRun = 0;
                    if (step > 0 && step < 2 * modules && share >= 0.9f && previousShare >= 0.9f)
                        return false;
                }
                previousShare = share;
            }
            return true;
        }
    }
}
