using FeatherQR.Internals;

namespace FeatherQR.Tests;

/// <summary>
/// The finder pattern rectangles are in the coordinates of the indexer and of the module rectangles,
/// so a renderer built on the module rectangles can draw the finder patterns apart without converting anything.
/// </summary>
public class FinderPatternRectangleTest
{
    [Test]
    [Arguments(1, 0)]
    [Arguments(1, 4)]
    [Arguments(7, 0)]
    [Arguments(7, 4)]
    [Arguments(40, 10)]
    public async Task StandardQr_ThreeCorners_CountedFromTheQuietZoneEdge(int version, int quietZone)
    {
        var qr = new QRCodeData(version, quietZone);
        var far = quietZone + QRCodeData.SizeFromVersion(version) - 7;

        await Assert.That(qr.GetFinderPatternRectangle(0)).IsEqualTo(new ModuleRect(quietZone, quietZone, 7, 7));
        await Assert.That(qr.GetFinderPatternRectangle(1)).IsEqualTo(new ModuleRect(far, quietZone, 7, 7));
        await Assert.That(qr.GetFinderPatternRectangle(2)).IsEqualTo(new ModuleRect(quietZone, far, 7, 7));
    }

    [Test]
    [Arguments(-1)]
    [Arguments(3)]
    public async Task StandardQr_IndexOutsideTheThree_Throws(int index)
    {
        var qr = new QRCodeData(version: 1, quietZoneSize: 4);

        await Assert.That(() => qr.GetFinderPatternRectangle(index)).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    [Arguments(0)]
    [Arguments(2)]
    [Arguments(5)]
    public async Task MicroQrAndRmQr_OneCorner_CountedFromTheQuietZoneEdge(int quietZone)
    {
        var micro = MicroQRCodeGenerator.Create("12345", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = quietZone });
        var rmqr = RmQRCodeGenerator.Create("12345", RmQREccLevel.M, new RmQRCodeGeneratorOptions { QuietZoneSize = quietZone });

        await Assert.That(micro.GetFinderPatternRectangle()).IsEqualTo(new ModuleRect(quietZone, quietZone, 7, 7));
        await Assert.That(rmqr.GetFinderPatternRectangle()).IsEqualTo(new ModuleRect(quietZone, quietZone, 7, 7));
    }

    /// <summary>
    /// What the rectangle holds is a finder pattern: a dark frame, a light ring and a dark 3 × 3 centre, read through the indexer.
    /// </summary>
    [Test]
    public async Task EveryRectangle_HoldsAFinderPattern_ThroughTheIndexer()
    {
        var qr = QRCodeGenerator.Create("https://example.com/finder", QREccLevel.M);
        var micro = MicroQRCodeGenerator.Create("12345", MicroQREccLevel.L);
        var rmqr = RmQRCodeGenerator.Create("12345", RmQREccLevel.M);

        for (var index = 0; index < 3; index++)
            await Assert.That(HoldsFinderPattern(qr.GetFinderPatternRectangle(index), (row, col) => qr[row, col])).IsTrue();
        await Assert.That(HoldsFinderPattern(micro.GetFinderPatternRectangle(), (row, col) => micro[row, col])).IsTrue();
        await Assert.That(HoldsFinderPattern(rmqr.GetFinderPatternRectangle(), (row, col) => rmqr[row, col])).IsTrue();
    }

    /// <summary>
    /// The recipe a renderer uses: a module rectangle is a finder's when its top-left corner is inside one.
    /// That holds only while no module rectangle crosses a finder's edge, and while the rectangles set aside
    /// are the modules the built-in renderer treats as finder modules.
    /// </summary>
    [Test]
    [Arguments(0)]
    [Arguments(3)]
    public async Task ModuleRectangles_SplitByTopLeftCorner_MatchTheBuiltInFinderModules(int quietZone)
    {
        var qr = QRCodeGenerator.Create("https://example.com/finder", QREccLevel.M, new QRCodeGeneratorOptions { QuietZoneSize = quietZone });
        var micro = MicroQRCodeGenerator.Create("12345", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = quietZone });
        var rmqr = RmQRCodeGenerator.Create("12345", RmQREccLevel.M, new RmQRCodeGeneratorOptions { QuietZoneSize = quietZone });

        var qrFinders = new[] { qr.GetFinderPatternRectangle(0), qr.GetFinderPatternRectangle(1), qr.GetFinderPatternRectangle(2) };
        await Assert.That(SplitMatches(new StandardQrMatrixView(qr), qr.GetModuleRectangles(), qrFinders, quietZone)).IsNull();
        await Assert.That(SplitMatches(new MicroQRMatrixView(micro), micro.GetModuleRectangles(), [micro.GetFinderPatternRectangle()], quietZone)).IsNull();
        await Assert.That(SplitMatches(new RmQRMatrixView(rmqr), rmqr.GetModuleRectangles(), [rmqr.GetFinderPatternRectangle()], quietZone)).IsNull();
    }

    private static bool HoldsFinderPattern(ModuleRect rect, Func<int, int, bool> module)
    {
        if (rect.Width != 7 || rect.Height != 7) return false;
        for (var row = 0; row < 7; row++)
        {
            for (var col = 0; col < 7; col++)
            {
                var ring = Math.Max(Math.Abs(row - 3), Math.Abs(col - 3));
                if (module(rect.Y + row, rect.X + col) != (ring != 2)) return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Returns the first disagreement, or null when the split by top-left corner gives exactly the finder modules.
    /// </summary>
    private static string? SplitMatches<TView>(TView view, ModuleRect[] modules, ModuleRect[] finders, int quietZone)
        where TView : struct, IModuleMatrixView
    {
        foreach (var rect in modules)
        {
            var inFinder = Array.Exists(finders, f => rect.X >= f.X && rect.X < f.X + f.Width && rect.Y >= f.Y && rect.Y < f.Y + f.Height);
            for (var row = rect.Y; row < rect.Y + rect.Height; row++)
            {
                for (var col = rect.X; col < rect.X + rect.Width; col++)
                {
                    if (view.IsFinderPattern(row - quietZone, col - quietZone) != inFinder)
                        return $"module ({row},{col}) of rectangle ({rect.X},{rect.Y},{rect.Width},{rect.Height})";
                }
            }
        }
        return null;
    }
}
