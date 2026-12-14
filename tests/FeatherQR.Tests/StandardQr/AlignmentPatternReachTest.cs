using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// How far from its prediction the alignment search finds a pattern. The window spans as many modules along image rows as along
/// columns, so a pattern found off the prediction one way is found when the image is turned a quarter, and both kernels agree.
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
