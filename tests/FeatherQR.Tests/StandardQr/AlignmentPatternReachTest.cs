using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// How far from its prediction the alignment search finds a pattern. A pattern counts when its centre lies inside the window, along
/// image rows as along columns, so a pattern found off the prediction one way is found when the image is turned a quarter, and both kernels agree.
/// </summary>
public class AlignmentPatternReachTest
{
    private const int Modules = 40;
    private const int Prediction = 20;
    private const float AllowanceModules = 4f;

    /// <summary>A pattern whose centre lies inside the window, on either side of the prediction along either image axis, is found at its centre.</summary>
    [Test]
    [MatrixDataSource]
    public async Task PatternInsideTheWindow_IsFound([Matrix(false, true)] bool scalar, [Matrix(2, 6)] int pixelsPerModule, [Matrix(false, true)] bool horizontal, [Matrix(-4, -3, -2, -1, 1, 2, 3, 4)] int offset)
    {
        var (column, row) = horizontal ? (Prediction + offset, Prediction) : (Prediction, Prediction + offset);
        var image = Blank(pixelsPerModule);
        DrawAlignmentPattern(image, column, row, pixelsPerModule);

        var (found, x, y) = Find(image, scalar, pixelsPerModule);

        await Assert.That(found).IsTrue();
        await Assert.That(x).IsEqualTo(Center(column, pixelsPerModule)).Within(0.01f);
        await Assert.That(y).IsEqualTo(Center(row, pixelsPerModule)).Within(0.01f);
    }

    /// <summary>A pattern whose centre lies a module past the window is not found, on any side.</summary>
    [Test]
    [MatrixDataSource]
    public async Task PatternPastTheWindow_IsNotFound([Matrix(false, true)] bool scalar, [Matrix(2, 6)] int pixelsPerModule, [Matrix(false, true)] bool horizontal, [Matrix(-5, 5)] int offset)
    {
        var (column, row) = horizontal ? (Prediction + offset, Prediction) : (Prediction, Prediction + offset);
        var image = Blank(pixelsPerModule);
        DrawAlignmentPattern(image, column, row, pixelsPerModule);

        var (found, _, _) = Find(image, scalar, pixelsPerModule);

        await Assert.That(found).IsFalse();
    }

    /// <summary>
    /// A pattern moved any whole number of pixels off the prediction, up to a module past the window, along either image axis and from six positions of the prediction within a pixel: it is found exactly when its centre lies within the allowance of the prediction.
    /// The rows a scan reads step by half a module and the window's pixels round the allowance out, so this holds only if a hit counts by its centre and not by the row or pixel that met it.
    /// </summary>
    [Test]
    [MatrixDataSource]
    public async Task PatternAnyPixelsOff_IsFoundExactlyWhenItsCentreIsWithinTheAllowance([Matrix(false, true)] bool scalar, [Matrix(2, 3, 5, 7)] int pixelsPerModule)
    {
        var side = Modules * pixelsPerModule;
        var allowance = AllowanceModules * pixelsPerModule;
        var mismatches = new List<string>();
        foreach (var shift in new[] { 0f, 0.25f, 0.5f, 1f, 1.75f, 2f })
        {
            var expected = Center(Prediction, pixelsPerModule) + shift;
            for (var offset = -(int)allowance - pixelsPerModule; offset <= (int)allowance + pixelsPerModule; offset++)
            {
                // A pattern's sides fall on pixel edges, so its centre is the prediction's whole or half pixel.
                var centre = (float)Math.Floor(expected - Center(Prediction, pixelsPerModule)) + Center(Prediction, pixelsPerModule) + offset;
                var inside = Math.Abs(centre - expected) <= allowance;
                foreach (var horizontal in new[] { false, true })
                {
                    var image = Blank(pixelsPerModule);
                    var (centreX, centreY) = horizontal ? (centre, expected) : (expected, centre);
                    DrawAlignmentPatternAt(image, side, centreX, centreY, pixelsPerModule);
                    (float, float) axisX = (pixelsPerModule, 0f);
                    (float, float) axisY = (0f, pixelsPerModule);
                    var found = scalar
                        ? AlignmentPatternFinder.TryFindScalar(image, side, side, 128, expected, expected, pixelsPerModule, axisX, axisY, AllowanceModules, out _, out _)
                        : AlignmentPatternFinder.TryFind(image, side, side, 128, expected, expected, pixelsPerModule, axisX, axisY, AllowanceModules, out _, out _);
                    if (found != inside)
                        mismatches.Add($"prediction {expected}, {(horizontal ? "right" : "down")} {offset} px: found {found}");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty();
    }

    private static (bool Found, float X, float Y) Find(byte[] image, bool scalar, int pixelsPerModule)
    {
        var side = Modules * pixelsPerModule;
        (float, float) axisX = (pixelsPerModule, 0f);
        (float, float) axisY = (0f, pixelsPerModule);
        var expected = Center(Prediction, pixelsPerModule);
        float x, y;
        var found = scalar
            ? AlignmentPatternFinder.TryFindScalar(image, side, side, 128, expected, expected, pixelsPerModule, axisX, axisY, AllowanceModules, out x, out y)
            : AlignmentPatternFinder.TryFind(image, side, side, 128, expected, expected, pixelsPerModule, axisX, axisY, AllowanceModules, out x, out y);
        return (found, x, y);
    }

    private static float Center(int module, int pixelsPerModule) => (module + 0.5f) * pixelsPerModule;

    private static byte[] Blank(int pixelsPerModule)
    {
        var image = new byte[Modules * pixelsPerModule * Modules * pixelsPerModule];
        Array.Fill(image, (byte)255);
        return image;
    }

    /// <summary>Draws a pattern centred on a pixel point: its sides fall on pixel edges.</summary>
    private static void DrawAlignmentPatternAt(byte[] image, int side, float centerX, float centerY, int pixelsPerModule)
    {
        var left = (int)(centerX - 2.5f * pixelsPerModule);
        var top = (int)(centerY - 2.5f * pixelsPerModule);
        for (var y = 0; y < 5 * pixelsPerModule; y++)
        {
            for (var x = 0; x < 5 * pixelsPerModule; x++)
            {
                var ring = Math.Max(Math.Abs(x / pixelsPerModule - 2), Math.Abs(y / pixelsPerModule - 2));
                image[(top + y) * side + left + x] = ring == 1 ? (byte)255 : (byte)0;
            }
        }
    }

    private static void DrawAlignmentPattern(byte[] image, int centerColumn, int centerRow, int pixelsPerModule)
    {
        var side = Modules * pixelsPerModule;
        for (var dy = -2; dy <= 2; dy++)
        {
            for (var dx = -2; dx <= 2; dx++)
            {
                var dark = Math.Max(Math.Abs(dx), Math.Abs(dy)) != 1;
                for (var y = (centerRow + dy) * pixelsPerModule; y < (centerRow + dy + 1) * pixelsPerModule; y++)
                    image.AsSpan(y * side + (centerColumn + dx) * pixelsPerModule, pixelsPerModule).Fill(dark ? (byte)0 : (byte)255);
            }
        }
    }
}
