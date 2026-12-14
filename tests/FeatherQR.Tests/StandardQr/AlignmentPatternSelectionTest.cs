using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// Which alignment pattern the search returns when more than one candidate passes the run
/// checks inside the window. Both kernels are asserted, since the SIMD row walk and the
/// scalar one feed the same selection.
/// </summary>
public class AlignmentPatternSelectionTest
{
    private const int PixelsPerModule = 6;
    private const int Modules = 30;

    /// <summary>
    /// Two real patterns in the window, the one on the prediction to the right: the row scan
    /// meets the left one first, so a search that takes its first hit returns the wrong one.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_TwoPatternsInTheWindow_ReturnsTheOneOnThePrediction(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 9, 15);
        DrawAlignmentPattern(image, 15, 15);

        var (found, x, y) = Find(image, 15, 15, scalar);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(15)).Within(1f);
        await Assert.That(y).IsEqualTo(Center(15)).Within(1f);
    }

    /// <summary>
    /// Two real patterns off the prediction, the farther one on the middle row the scan starts from and the nearer one two rows below.
    /// The nearer one lies 3 modules across from the prediction, under the farther one's 4, so a search that stops checking candidates that far across returns the wrong one.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_NearerPatternMetAfterAFartherOne_ReturnsTheNearer(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 11, 15);
        DrawAlignmentPattern(image, 18, 17);

        var (found, x, y) = Find(image, 15, 15, scalar);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(18)).Within(1f);
        await Assert.That(y).IsEqualTo(Center(17)).Within(1f);
    }

    /// <summary>
    /// A nearer pattern 28 px left of the prediction and a module down, met in a row after a farther one 30 px right on the middle row.
    /// Its centre run straddles the farther hit's distance across, so a row read only from that distance onward would begin inside the run and lose the pattern.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_NearerPatternLeftOfThePrediction_ReturnsIt(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 20, 15);
        var left = (int)Center(15) - 28;
        DrawAlignmentPatternAt(image, left, (int)Center(16), PixelsPerModule);

        var (found, x, y) = Find(image, 15, 15, scalar);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(left).Within(1f);
        await Assert.That(y).IsEqualTo(Center(16)).Within(1f);
    }

    /// <summary>
    /// At 2 px a module, a nearer pattern 10 px right of the prediction and a module down, met in a row after a farther one 11 px left on the middle row.
    /// Its centre run starts two pixels short of the farther hit's distance across, so a row that stopped reading there would lose the pattern.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_NearerPatternRightOfThePrediction_ReturnsIt(bool scalar)
    {
        const int Ppm = 2;
        var image = Blank(Ppm);
        var expected = (int)Center(15, Ppm);
        DrawAlignmentPatternAt(image, expected - 11, expected, Ppm);
        DrawAlignmentPatternAt(image, expected + 10, expected + Ppm, Ppm);

        var (found, x, y) = Find(image, 15, 15, scalar, Ppm);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(expected + 10).Within(0.5f);
        await Assert.That(y).IsEqualTo(expected + Ppm).Within(0.5f);
    }

    /// <summary>
    /// A pattern on the prediction with one dark module in its light ring passes the
    /// light-dark-light runs through its center and the dark ring, like data can. Only the
    /// light ring tells it apart, and the real pattern five modules away must win.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_BrokenLightRingOnThePrediction_ReturnsTheRealPattern(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 12, 15);
        SetModule(image, 13, 16, dark: true);
        DrawAlignmentPattern(image, 18, 15);

        var (found, x, y) = Find(image, 12, 15, scalar);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(18)).Within(1f);
        await Assert.That(y).IsEqualTo(Center(15)).Within(1f);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_OnlyABrokenLightRing_FindsNothing(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 15, 15);
        SetModule(image, 14, 14, dark: true);

        var (found, _, _) = Find(image, 15, 15, scalar);

        await Assert.That(found).IsFalse();
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_SinglePatternOffThePrediction_ReturnsIt(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 17, 13);

        var (found, x, y) = Find(image, 15, 15, scalar);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(17)).Within(1f);
        await Assert.That(y).IsEqualTo(Center(13)).Within(1f);
    }

    /// <summary>
    /// The centre is in the same coordinates as the finder centres, where integers are pixel
    /// edges. A vertical refinement that leaves that convention lands half a pixel off the
    /// pattern's centre.
    /// </summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Find_AxisAlignedPattern_CentreIsExact(bool scalar)
    {
        var image = Blank();
        DrawAlignmentPattern(image, 15, 15);

        var (found, x, y) = Find(image, 15, 15, scalar);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(15)).Within(0.01f);
        await Assert.That(y).IsEqualTo(Center(15)).Within(0.01f);
    }

    /// <summary>
    /// At one and two pixels per module a probe half a pixel off the convention lands in the
    /// neighbouring module: the ring checks read the wrong ring and the pattern is missed.
    /// </summary>
    [Test]
    [Arguments(false, 1)]
    [Arguments(true, 1)]
    [Arguments(false, 2)]
    [Arguments(true, 2)]
    public async Task Find_LowDensity_CentreIsExact(bool scalar, int pixelsPerModule)
    {
        var image = Blank(pixelsPerModule);
        DrawAlignmentPattern(image, 15, 15, pixelsPerModule);

        var (found, x, y) = Find(image, 15, 15, scalar, pixelsPerModule);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(15, pixelsPerModule)).Within(0.01f);
        await Assert.That(y).IsEqualTo(Center(15, pixelsPerModule)).Within(0.01f);
    }

    private static (bool Found, float X, float Y) Find(byte[] image, int expectedColumn, int expectedRow, bool scalar, int pixelsPerModule = PixelsPerModule)
    {
        var side = Modules * pixelsPerModule;
        (float, float) axisX = (pixelsPerModule, 0f);
        (float, float) axisY = (0f, pixelsPerModule);
        float x, y;
        var found = scalar
            ? AlignmentPatternFinder.TryFindScalar(image, side, side, 128, Center(expectedColumn, pixelsPerModule), Center(expectedRow, pixelsPerModule), pixelsPerModule, axisX, axisY, 8f, out x, out y)
            : AlignmentPatternFinder.TryFind(image, side, side, 128, Center(expectedColumn, pixelsPerModule), Center(expectedRow, pixelsPerModule), pixelsPerModule, axisX, axisY, 8f, out x, out y);
        return (found, x, y);
    }

    private static float Center(int module, int pixelsPerModule = PixelsPerModule) => (module + 0.5f) * pixelsPerModule;

    private static byte[] Blank(int pixelsPerModule = PixelsPerModule)
    {
        var image = new byte[Modules * pixelsPerModule * Modules * pixelsPerModule];
        Array.Fill(image, (byte)255);
        return image;
    }

    private static void DrawAlignmentPattern(byte[] image, int centerColumn, int centerRow, int pixelsPerModule = PixelsPerModule)
    {
        for (var dy = -2; dy <= 2; dy++)
        {
            for (var dx = -2; dx <= 2; dx++)
            {
                var ring = Math.Max(Math.Abs(dx), Math.Abs(dy));
                SetModule(image, centerColumn + dx, centerRow + dy, dark: ring != 1, pixelsPerModule);
            }
        }
    }

    /// <summary>A pattern centred on pixel (<paramref name="centerX"/>, <paramref name="centerY"/>), off the module grid.</summary>
    private static void DrawAlignmentPatternAt(byte[] image, int centerX, int centerY, int pixelsPerModule)
    {
        var side = Modules * pixelsPerModule;
        var left = centerX - 5 * pixelsPerModule / 2;
        var top = centerY - 5 * pixelsPerModule / 2;
        for (var y = top; y < top + 5 * pixelsPerModule; y++)
        {
            for (var x = left; x < left + 5 * pixelsPerModule; x++)
            {
                var ring = Math.Max(Math.Abs((x - left) / pixelsPerModule - 2), Math.Abs((y - top) / pixelsPerModule - 2));
                image[y * side + x] = ring == 1 ? (byte)255 : (byte)0;
            }
        }
    }

    private static void SetModule(byte[] image, int column, int row, bool dark, int pixelsPerModule = PixelsPerModule)
    {
        var side = Modules * pixelsPerModule;
        for (var y = row * pixelsPerModule; y < (row + 1) * pixelsPerModule; y++)
        {
            for (var x = column * pixelsPerModule; x < (column + 1) * pixelsPerModule; x++)
                image[y * side + x] = dark ? (byte)0 : (byte)255;
        }
    }
}
