using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// The search for the bottom-right alignment pattern that anchors the four-point transform.
/// From version 7 that pattern has neighbours one lattice step left and up, whole patterns that pass every check, and the transform must not be anchored on one.
/// </summary>
public class CornerAlignmentSearchTest
{
    private const float PixelsPerModule = 3f;

    private static QRCodeData Symbol(int version)
        => QRCodeGenerator.Create($"FQR CORNER v{version} 0123456789", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(version), QuietZoneSize = 0 });

    [Test]
    [MatrixDataSource]
    public async Task CornerPattern_Anchors([Matrix(0f, 90f, 180f, 270f)] float degrees)
    {
        var qr = Symbol(7);

        var (anchored, x, y, truth) = Anchor((row, column) => qr[row, column], qr.Size, degrees);

        await Assert.That(anchored).IsTrue();
        truth.Transform(qr.Size - 6.5f, qr.Size - 6.5f, out var drawnX, out var drawnY);
        await Assert.That(MathF.Sqrt((x - drawnX) * (x - drawnX) + (y - drawnY) * (y - drawnY))).IsLessThan(PixelsPerModule / 2f);
    }

    /// <summary>Version 7's lattice step is 16 modules, so its neighbours lie at the edge of the 16-module window that versions without neighbours keep.</summary>
    [Test]
    [MatrixDataSource]
    public async Task LostCornerPattern_DoesNotAnchorOnANeighbour([Matrix(0f, 90f, 180f, 270f)] float degrees)
    {
        var qr = Symbol(7);

        var (anchored, _, _, _) = Anchor(LargeVersionGridOrderTest.WithoutBottomRightAlignment(qr), qr.Size, degrees);

        await Assert.That(anchored).IsFalse();
    }

    /// <summary>
    /// The pattern drawn left of where the finders' frame puts it.
    /// Below version 7 it has no neighbour and the widest window reaches 16 modules. From version 7 the window reaches half a lattice step, 8 modules at version 7.
    /// </summary>
    private static readonly (int Version, int Modules)[] Moves = [(6, 15), (7, 7)];

    [Test]
    [MatrixDataSource]
    public async Task MovedCornerPattern_Anchors([Matrix(0, 1)] int move, [Matrix(0f, 90f, 180f, 270f)] float degrees)
    {
        var (version, modules) = Moves[move];
        var qr = Symbol(version);
        var corner = qr.Size - 7;
        var drawn = corner - modules;
        var withoutCorner = LargeVersionGridOrderTest.WithoutBottomRightAlignment(qr);
        bool IsDark(int row, int column)
        {
            if (Math.Abs(row - corner) <= 2 && Math.Abs(column - drawn) <= 2)
                return Math.Max(Math.Abs(row - corner), Math.Abs(column - drawn)) != 1;
            return withoutCorner(row, column);
        }

        var (anchored, x, y, truth) = Anchor(IsDark, qr.Size, degrees);

        await Assert.That(anchored).IsTrue();
        truth.Transform(drawn + 0.5f, corner + 0.5f, out var drawnX, out var drawnY);
        await Assert.That(MathF.Sqrt((x - drawnX) * (x - drawnX) + (y - drawnY) * (y - drawnY))).IsLessThan(PixelsPerModule / 2f);
    }

    /// <summary>The grid transform built from the true finder centres, whether the alignment search anchored it, and where it put the anchored corner.</summary>
    private static (bool Anchored, float X, float Y, PerspectiveTransform Truth) Anchor(Func<int, int, bool> isDark, int size, float degrees)
    {
        var (luminance, width, height) = SupersampledRenderer.Render(isDark, size, size, PixelsPerModule, degrees);
        var truth = SupersampledGeometry.GridToPixel(size, size, PixelsPerModule, degrees, 0f);
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var topLeft = At(truth, 3.5f, 3.5f);
        var topRight = At(truth, size - 3.5f, 3.5f);
        var bottomLeft = At(truth, 3.5f, size - 3.5f);
        var frame = QRImageDecoder.FinderFrame.Create(topLeft, topRight, bottomLeft, QRImageDecoder.MeasureModuleSizes(luminance, width, height, threshold, grey, topLeft, topRight, bottomLeft));

        var transform = QRImageDecoder.BuildGridTransform(luminance, width, height, threshold, grey, frame, size, PixelsPerModule, out var anchored);

        transform.Transform(size - 6.5f, size - 6.5f, out var x, out var y);
        return (anchored, x, y, truth);
    }

    private static FinderPattern At(in PerspectiveTransform truth, float u, float v)
    {
        truth.Transform(u, v, out var x, out var y);
        return new FinderPattern { X = x, Y = y, ModuleSize = PixelsPerModule, Count = 2 };
    }
}
