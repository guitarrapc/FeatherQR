using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The ring check reads one pixel for each module around a candidate centre. A sample that lies on a pixel edge, within float error, belongs to neither pixel,
/// so it matches when a pixel it touches matches. Off an edge, the pixel that holds the sample decides.
/// </summary>
public class AlignmentPatternRingSampleTest
{
    private const int Side = 64;
    private const float Center = 32f;

    /// <summary>
    /// A pattern at 2 px a module whose rows slope against the search's axes, as a bow makes them, its centre at every twentieth of a pixel down a column.
    /// Turned a quarter, its columns slope and its centre moves along a row. The axes carry float error, so a ring sample that falls on a pixel corner lands a hair to one side or the other.
    /// The pattern is found whatever the error.
    /// </summary>
    [Test]
    [MatrixDataSource]
    public async Task SamplesOnPixelCorners_FindThePatternWhateverTheFloatError([Matrix(false, true)] bool scalar, [Matrix(false, true)] bool turned, [Matrix(-1, 1)] int slope)
    {
        var misses = new List<string>();
        for (var i = 0; i < 20; i++)
        {
            var (centerX, centerY) = turned ? (Center + i / 20f, Center) : (Center, Center + i / 20f);
            var image = Draw(centerX, centerY, slope * 0.06f, turned);
            foreach (var error in new[] { -4e-5f, 4e-5f })
            {
                foreach (var tilt in new[] { -3e-4f, 3e-4f })
                {
                    (float, float) axisX = turned ? (2f * (1f + error), 0f) : (2f * (1f + error), tilt);
                    (float, float) axisY = turned ? (tilt, 2f * (1f + error)) : (0f, 2f * (1f + error));
                    var (found, x, y) = Find(image, scalar, centerX, centerY, axisX, axisY);
                    if (!found || Math.Abs(x - centerX) > 1f || Math.Abs(y - centerY) > 1f)
                        misses.Add(FormattableString.Invariant($"centre ({centerX}, {centerY}) error {error} tilt {tilt}: {found} ({x}, {y})"));
                }
            }
        }

        await Assert.That(misses).IsEmpty();
    }

    /// <summary>A sample on a pixel corner where no pixel it touches matches is a miss: the inner ring's corner module painted dark.</summary>
    [Test]
    [MatrixDataSource]
    public async Task SampleOnACornerWithNoPixelMatching_IsAMiss([Matrix(false, true)] bool scalar)
    {
        var image = Draw(Center, Center, 0f, turned: false);
        (float, float) axisX = (2f, 0f), axisY = (0f, 2f);
        await Assert.That(Find(image, scalar, Center, Center, axisX, axisY).Found).IsTrue();

        // The sample one module right and down lies on the corner of these four pixels
        for (var y = 33; y <= 34; y++)
            for (var x = 33; x <= 34; x++)
                image[y * Side + x] = 0;

        await Assert.That(Find(image, scalar, Center, Center, axisX, axisY).Found).IsFalse();
    }

    /// <summary>A sample an eighth of a pixel inside a pixel that does not match is a miss, though the pixel across the nearest edge matches.</summary>
    [Test]
    [MatrixDataSource]
    public async Task SampleOffAnEdgeInAPixelNotMatching_IsAMiss([Matrix(false, true)] bool scalar)
    {
        var image = Draw(Center, Center, 0f, turned: false);
        (float, float) axisX = (2.125f, 0f), axisY = (0f, 2.125f);
        await Assert.That(Find(image, scalar, Center, Center, axisX, axisY).Found).IsTrue();

        // The sample one module right and down lies at (34.125, 34.125)
        image[34 * Side + 34] = 0;

        await Assert.That(Find(image, scalar, Center, Center, axisX, axisY).Found).IsFalse();
    }

    /// <summary>
    /// A pattern at 3 px a module whose outer ring's left column falls off the image, column 0 light.
    /// The outer ring's left samples lie a hair inside pixel -1, and the light pixel 0 misses them, so the edge pass runs on samples that touch no pixel inside the image.
    /// The check reads only pixels inside the image and rejects the pattern.
    /// </summary>
    [Test]
    public async Task OuterRingSampleJustLeftOfTheImage_OnTheTopRow_IsAMissWithoutReadingOutside()
    {
        var image = DrawClipped(top: 0, rightColumnDark: false);
        var found = AlignmentPatternFinder.TryCrossCheck(image, ClippedWidth, ClippedHeight, 128, 5f, 6, 3f, (2.9999f, 0f), (0f, 3f), out _, out _);
        await Assert.That(found).IsFalse();
    }

    /// <summary>The same clipped pattern met through the search: a window around it walks its candidate into the ring check.</summary>
    [Test]
    [MatrixDataSource]
    public async Task SearchNearAClippedPattern_DoesNotReadOutside([Matrix(false, true)] bool scalar)
    {
        var image = DrawClipped(top: 0, rightColumnDark: false);
        var found = scalar
            ? AlignmentPatternFinder.TryFindScalar(image, ClippedWidth, ClippedHeight, 128, 5.5f, 6.5f, 3f, (3.2499f, 0f), (0f, 3f), 2f, out _, out _)
            : AlignmentPatternFinder.TryFind(image, ClippedWidth, ClippedHeight, 128, 5.5f, 6.5f, 3f, (3.2499f, 0f), (0f, 3f), 2f, out _, out _);
        await Assert.That(found).IsFalse();
    }

    /// <summary>
    /// The clipped pattern lower down, with the image's last column dark. Pixel -1 of a row lies in memory at the last pixel of the row above,
    /// so a sample read there would match the dark ring. Column 0 is light, so a check that reads only the image rejects the pattern.
    /// </summary>
    [Test]
    public async Task OuterRingSampleJustLeftOfTheImage_OnALaterRow_ReadsNoPixelOfTheRowAbove()
    {
        var image = DrawClipped(top: 3, rightColumnDark: true);
        var found = AlignmentPatternFinder.TryCrossCheck(image, ClippedWidth, ClippedHeight, 128, 5f, 9, 3f, (2.9999f, 0f), (0f, 3f), out _, out _);
        await Assert.That(found).IsFalse();
    }

    private const int ClippedWidth = 16;
    private const int ClippedHeight = 24;

    /// <summary>
    /// A pattern at 3 px a module, its centre module at columns 4-6 and rows <paramref name="top"/> + 5-7. Its outer ring's left column would be columns -2 to 0, and column 0 is light.
    /// </summary>
    private static byte[] DrawClipped(int top, bool rightColumnDark)
    {
        var image = new byte[ClippedWidth * ClippedHeight];
        image.AsSpan().Fill(255);
        for (var y = 0; y < ClippedHeight; y++)
        {
            for (var x = 1; x < ClippedWidth; x++)
            {
                var moduleX = (int)Math.Floor((x - 4) / 3f);
                var moduleY = (int)Math.Floor((y - top - 5) / 3f);
                var ring = Math.Max(Math.Abs(moduleX), Math.Abs(moduleY));
                if (ring <= 2 && ring != 1)
                    image[y * ClippedWidth + x] = 0;
            }
            if (rightColumnDark)
                image[y * ClippedWidth + ClippedWidth - 1] = 0;
        }
        return image;
    }

    private static (bool Found, float X, float Y) Find(byte[] image, bool scalar, float expectedX, float expectedY, (float X, float Y) axisX, (float X, float Y) axisY)
    {
        float x, y;
        var found = scalar
            ? AlignmentPatternFinder.TryFindScalar(image, Side, Side, 128, expectedX, expectedY, 2f, axisX, axisY, 4f, out x, out y)
            : AlignmentPatternFinder.TryFind(image, Side, Side, 128, expectedX, expectedY, 2f, axisX, axisY, 4f, out x, out y);
        return (found, x, y);
    }

    /// <summary>
    /// A pattern at 2 px a module on light, each pixel's grey its light share. Its rows slope by <paramref name="slope"/> modules down for each module right,
    /// or, <paramref name="turned"/>, its columns by as many modules right for each module down.
    /// </summary>
    private static byte[] Draw(float centerX, float centerY, float slope, bool turned)
    {
        const int Sub = 16;
        var image = new byte[Side * Side];
        for (var y = 0; y < Side; y++)
        {
            for (var x = 0; x < Side; x++)
            {
                var dark = 0;
                for (var sy = 0; sy < Sub; sy++)
                {
                    for (var sx = 0; sx < Sub; sx++)
                    {
                        var u = (x + (sx + 0.5f) / Sub - centerX) / 2f;
                        var v = (y + (sy + 0.5f) / Sub - centerY) / 2f;
                        if (turned)
                            u += slope * v;
                        else
                            v += slope * u;
                        var ring = Math.Max(Math.Abs(MathF.Round(u)), Math.Abs(MathF.Round(v)));
                        if (Math.Abs(u) < 2.5f && Math.Abs(v) < 2.5f && ring != 1)
                            dark++;
                    }
                }
                image[y * Side + x] = (byte)(255 * (Sub * Sub - dark) / (Sub * Sub));
            }
        }
        return image;
    }
}
