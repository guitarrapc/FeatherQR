using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// A symbol bowed so that the alignment patterns on its top timing line lie three to four modules off the finders' frame.
/// A quarter turn moves that offset from image columns to image rows, and the read must not change with it: the same text, at the same corners turned.
/// </summary>
public class BowedTurnDecodeTest
{
    private static QRCodeData Symbol(int version)
        => QRCodeGenerator.Create($"FQR BOW TURN v{version} 0123456789", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version), QuietZoneSize = 0 });

    [Test]
    [MatrixDataSource]
    public async Task BowedSymbol_ReadsAtEveryTurn([Matrix(0, 1, 2)] int shot, [Matrix(1, 2, 3)] int quarterTurns)
    {
        var (version, pixelsPerModule, bowModules) = Shots[shot];
        var qr = Symbol(version);
        var (luminance, side) = BowedRenderer.Render(qr, pixelsPerModule, 0f, bowModules);
        var offset = TimingLineOffsetModules(qr.Size, pixelsPerModule, bowModules, side);
        await Assert.That(offset).IsGreaterThanOrEqualTo(3f).And.IsLessThanOrEqualTo(4f);
        var upright = QRCodeDecoder.TryDecodeImage(luminance, side, side, out var uprightText, out var uprightInfo);
        await Assert.That(upright).IsTrue().Because(uprightInfo.Status.ToString());
        await Assert.That(uprightText).IsEqualTo($"FQR BOW TURN v{version} 0123456789");
        var (turned, width, height) = NearestNeighbourRenderer.Turn(luminance, side, side, quarterTurns, mirror: false);

        var success = QRCodeDecoder.TryDecodeImage(turned, width, height, out var text, out var info);

        await Assert.That(success).IsTrue().Because($"turned {quarterTurns * 90}°: {info.Status}");
        await Assert.That(text).IsEqualTo(uprightText);
        ImagePoint[] expected = [uprightInfo.Corners.TopLeft, uprightInfo.Corners.TopRight, uprightInfo.Corners.BottomRight, uprightInfo.Corners.BottomLeft];
        ImagePoint[] actual = [info.Corners.TopLeft, info.Corners.TopRight, info.Corners.BottomRight, info.Corners.BottomLeft];
        for (var i = 0; i < 4; i++)
        {
            var (x, y) = Turned(expected[i].X, expected[i].Y, side, quarterTurns);
            var off = MathF.Sqrt((actual[i].X - x) * (actual[i].X - x) + (actual[i].Y - y) * (actual[i].Y - y)) / pixelsPerModule;
            await Assert.That(off).IsLessThan(0.25f).Because($"corner {i} reported ({actual[i].X}, {actual[i].Y}), upright one turned ({x}, {y})");
        }
    }

    /// <summary>The negative the turned reads must not admit: the same symbols with their data inverted, alignment lattice kept, read nothing at any turn.</summary>
    [Test]
    [MatrixDataSource]
    public async Task BowedSymbolWithItsDataInverted_ReadsNothing([Matrix(0, 1, 2)] int shot, [Matrix(0, 1, 2, 3)] int quarterTurns)
    {
        var (version, pixelsPerModule, bowModules) = Shots[shot];
        var qr = Symbol(version);
        var lattice = new List<int>();
        foreach (var value in QRCodeConstants.AlignmentPatternBaseValues.Slice((version - 1) * 7, 7))
        {
            if (value != 0)
                lattice.Add(value);
        }
        bool NearLattice(int row, int column) => lattice.Exists(r => Math.Abs(row - r) <= 2) && lattice.Exists(c => Math.Abs(column - c) <= 2);
        // Every module between the finders' rows and columns but the alignment patterns, clear of both format and both version copies
        bool IsDark(int row, int column) => row >= 9 && column >= 9 && row < qr.Size - 11 && column < qr.Size - 11 && !NearLattice(row, column) ? !qr[row, column] : qr[row, column];
        var (luminance, side) = BowedRenderer.Render(IsDark, qr.Size, pixelsPerModule, 0f, bowModules);
        var (turned, width, height) = NearestNeighbourRenderer.Turn(luminance, side, side, quarterTurns, mirror: false);

        var success = QRCodeDecoder.TryDecodeImage(turned, width, height, out var text, out var info);

        await Assert.That(success).IsFalse().Because(info.Status.ToString());
        await Assert.That(text).IsEqualTo(string.Empty);
    }

    private static readonly (int Version, float PixelsPerModule, float BowModules)[] Shots =
    [
        (10, 2.9f, 5.6f),
        (14, 3.3f, 5.6f),
        (20, 2.9f, 4.7f),
    ];

    /// <summary>How far the farthest alignment pattern of the top timing line lies from the line through the two top finder centres, in modules.</summary>
    private static float TimingLineOffsetModules(int size, float pixelsPerModule, float bowModules, int side)
    {
        var (leftX, leftY) = BowedRenderer.ToPixel(size, pixelsPerModule, 0f, bowModules, side, 3.5f, 3.5f);
        var (rightX, rightY) = BowedRenderer.ToPixel(size, pixelsPerModule, 0f, bowModules, side, size - 3.5f, 3.5f);
        var version = (size - 17) / 4;
        var farthest = 0f;
        foreach (var column in QRCodeConstants.AlignmentPatternBaseValues.Slice((version - 1) * 7, 7))
        {
            if (column <= 6 || column >= size - 7)
                continue;
            var along = (column + 0.5f - 3.5f) / (size - 7f);
            var (x, y) = BowedRenderer.ToPixel(size, pixelsPerModule, 0f, bowModules, side, column + 0.5f, 6.5f);
            var frameX = leftX + along * (rightX - leftX);
            var frameY = leftY + along * (rightY - leftY) + 3f * pixelsPerModule;
            farthest = MathF.Max(farthest, MathF.Sqrt((x - frameX) * (x - frameX) + (y - frameY) * (y - frameY)) / pixelsPerModule);
        }
        return farthest;
    }

    /// <summary>Where <see cref="NearestNeighbourRenderer.Turn"/> moves a point of a square image, in coordinates whose integers are pixel edges.</summary>
    private static (float X, float Y) Turned(float x, float y, int side, int quarterTurns)
    {
        for (var turn = 0; turn < quarterTurns; turn++)
            (x, y) = (side - y, x);
        return (x, y);
    }
}
