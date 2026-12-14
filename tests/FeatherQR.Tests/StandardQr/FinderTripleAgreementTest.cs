using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// Which finder triples the image decoder samples grids from, and which inferred hypotheses it searches: those whose finders read as the pattern along the triple's sides (<see cref="QRImageDecoder.TripleAgreement"/>), those too fine to judge, and, for a triple, those whose timing patterns read.
/// The symbol is drawn upright at 3 px/module with chosen modules of its finders flipped, away from the rows and columns its sizes and timing patterns are measured along.
/// </summary>
public class FinderTripleAgreementTest
{
    private const int PixelsPerModule = 3;
    private const int QuietZone = 4;
    private const byte Dark = 30;
    private const byte Light = 220;
    private const byte Threshold = 128;

    [Flags]
    public enum Finders
    {
        None = 0,
        TopLeft = 1,
        TopRight = 2,
        BottomLeft = 4,
        All = TopLeft | TopRight | BottomLeft,
    }

    /// <summary>Modules flipped in a damaged finder, as (row, column) from its centre, in the order they are taken: off its centre lines, and off the row and column its timing patterns leave from.</summary>
    private static readonly (int Row, int Column)[] Damage =
        [(-3, -3), (-3, -2), (-3, -1), (-3, 1), (-3, 2), (-2, -3), (-1, -3), (1, -3), (2, -3), (-2, -2), (-2, 2), (2, -2), (2, 2)];

    /// <summary>
    /// The rule for a triple: its grids are decoded when one finder reads 37 centres or more, or when its timing patterns read.
    /// </summary>
    [Test]
    [Arguments(0, false, true)]
    [Arguments(0, true, true)]
    [Arguments(12, true, true)]
    [Arguments(13, true, false)]
    [Arguments(13, false, true)]
    public async Task FindersWorthDecoding_ByAgreementOrTiming(int flipped, bool timingBroken, bool expected)
    {
        var symbol = Render(Finders.All, flipped, timingBroken);
        // The premise: every finder reads all but the flipped centres
        await Assert.That(Agreement(symbol, symbol.TopLeft, symbol.TopRight, symbol.BottomLeft, symbol.Sizes, -1)).IsEqualTo(49 - flipped);

        var worth = Worth(symbol, symbol.TopLeft, symbol.TopRight, symbol.BottomLeft, symbol.Sizes);

        await Assert.That(worth).IsEqualTo(expected);
    }

    /// <summary>A triple is judged at every size: one whose mean module or a finder's run is under 1.5 px, the size a single finder's frame is judged from, is spared as any other.</summary>
    [Test]
    [Arguments(1.49f, -1, false)]
    [Arguments(1.5f, -1, false)]
    [Arguments(1.5f, 0, false)]
    [Arguments(1.5f, 1, false)]
    [Arguments(1.5f, 2, false)]
    [Arguments(1f, 0, false)]
    public async Task FindersWorthDecoding_UnderTheSizeAFrameIsJudgedFrom_IsJudged(float mean, int fineFinder, bool expected)
    {
        var symbol = Render(Finders.All, 13, timingBroken: true);
        var (topLeft, topRight, bottomLeft) = (symbol.TopLeft, symbol.TopRight, symbol.BottomLeft);
        topLeft.ModuleSize = fineFinder == 0 ? 1.49f : 1.5f;
        topRight.ModuleSize = fineFinder == 1 ? 1.49f : 1.5f;
        bottomLeft.ModuleSize = fineFinder == 2 ? 1.49f : 1.5f;

        var worth = Worth(symbol, topLeft, topRight, bottomLeft, symbol.Sizes with { Mean = mean });

        await Assert.That(worth).IsEqualTo(expected);
    }

    /// <summary>A finder left out does not count: with one finder whole, the triple reads all 49 centres unless that is the one left out.</summary>
    [Test]
    [Arguments(Finders.TopLeft, -1, 49)]
    [Arguments(Finders.TopLeft, 0, 36)]
    [Arguments(Finders.TopLeft, 1, 49)]
    [Arguments(Finders.TopRight, 1, 36)]
    [Arguments(Finders.TopRight, 2, 49)]
    [Arguments(Finders.BottomLeft, 2, 36)]
    [Arguments(Finders.BottomLeft, 0, 49)]
    public async Task TripleAgreement_LeavesTheSkippedFinderOut(Finders whole, int skipped, int expected)
    {
        var symbol = Render(Finders.All & ~whole, 13, timingBroken: false);

        var agreement = Agreement(symbol, symbol.TopLeft, symbol.TopRight, symbol.BottomLeft, symbol.Sizes, skipped);

        await Assert.That(agreement).IsEqualTo(expected);
    }

    /// <summary>The corner finder is also read at the mean of its two sizes, which fits it when each size along a side is off, and at the other side's size when one was not measured.</summary>
    [Test]
    [Arguments(0.8f, 1.2f)]
    [Arguments(1.2f, 0.8f)]
    [Arguments(float.NaN, 1f)]
    [Arguments(1f, float.NaN)]
    public async Task TripleAgreement_ReadsTheCornerFinderAtItsMeanSize(float alongUScale, float alongVScale)
    {
        var symbol = Render(Finders.TopRight | Finders.BottomLeft, 13, timingBroken: false);
        var sizes = symbol.Sizes with { TopLeftAlongU = alongUScale * PixelsPerModule, TopLeftAlongV = alongVScale * PixelsPerModule };

        var agreement = Agreement(symbol, symbol.TopLeft, symbol.TopRight, symbol.BottomLeft, sizes, -1);

        await Assert.That(agreement).IsEqualTo(49);
    }

    /// <summary>Sides under a pixel give no axes to read along, so the triple counts as reading every centre.</summary>
    [Test]
    public async Task TripleAgreement_WithoutSides_ReadsEveryCentre()
    {
        var symbol = Render(Finders.All, 13, timingBroken: true);

        var agreement = Agreement(symbol, symbol.TopLeft, symbol.TopLeft, symbol.BottomLeft, symbol.Sizes, -1);

        await Assert.That(agreement).IsEqualTo(49);
    }

    /// <summary>
    /// The rule for an inferred hypothesis: without grey levels, it is searched when one of its two found finders reads 37 centres or more, or its finders are too fine to judge. The inferred finder's own drawing does not count.
    /// </summary>
    [Test]
    [Arguments(Finders.All, 12, 2, 1.5f, true)]
    [Arguments(Finders.All, 13, 2, 1.5f, false)]
    [Arguments(Finders.TopLeft | Finders.TopRight, 13, 2, 1.5f, false)]
    [Arguments(Finders.TopLeft | Finders.BottomLeft, 13, 2, 1.5f, true)]
    [Arguments(Finders.TopRight | Finders.BottomLeft, 13, 0, 1.5f, false)]
    [Arguments(Finders.All, 13, 1, 1.49f, true)]
    public async Task InferredWorthSearching_WithoutGreyLevels(Finders damaged, int flipped, int inferred, float mean, bool expected)
    {
        var symbol = Render(damaged, flipped, timingBroken: false);

        var worth = InferredWorth(symbol, default, inferred, symbol.Sizes with { Mean = mean });

        await Assert.That(worth).IsEqualTo(expected);
    }

    /// <summary>A hypothesis with any finder's run under 1.5 px is too fine to judge and is searched, the inferred finder's included.</summary>
    [Test]
    [Arguments(-1, false)]
    [Arguments(0, true)]
    [Arguments(1, true)]
    [Arguments(2, true)]
    public async Task InferredWorthSearching_WithAFineFinder_Always(int fineFinder, bool expected)
    {
        var symbol = Render(Finders.All, 13, timingBroken: false);
        var (topLeft, topRight, bottomLeft) = (symbol.TopLeft, symbol.TopRight, symbol.BottomLeft);
        topLeft.ModuleSize = fineFinder == 0 ? 1.49f : 1.5f;
        topRight.ModuleSize = fineFinder == 1 ? 1.49f : 1.5f;
        bottomLeft.ModuleSize = fineFinder == 2 ? 1.49f : 1.5f;

        var worth = QRImageDecoder.InferredWorthSearching(View(symbol, default), topLeft, topRight, bottomLeft, 2, symbol.Sizes with { Mean = 1.5f });

        await Assert.That(worth).IsEqualTo(expected);
    }

    /// <summary>With grey levels every hypothesis is searched: a pair of real finders can read fewer centres there.</summary>
    [Test]
    public async Task InferredWorthSearching_WithGreyLevels_Always()
    {
        var symbol = Render(Finders.All, 13, timingBroken: true);
        var ramp = new byte[256];
        for (var i = 0; i < ramp.Length; i++)
            ramp[i] = (byte)i;
        Binarizer.ComputeOtsuThreshold(ramp, out var grey);
        // The premise: the ramp has grey levels
        await Assert.That(grey.IsEnabled).IsTrue();

        var worth = InferredWorth(symbol, grey, 2, symbol.Sizes);

        await Assert.That(worth).IsTrue();
    }

    private static int Agreement(Symbol symbol, FinderPattern topLeft, FinderPattern topRight, FinderPattern bottomLeft, QRImageDecoder.FinderModuleSizes sizes, int skipped)
        => QRImageDecoder.TripleAgreement(View(symbol, default), topLeft, topRight, bottomLeft, sizes, skipped);

    private static bool Worth(Symbol symbol, FinderPattern topLeft, FinderPattern topRight, FinderPattern bottomLeft, QRImageDecoder.FinderModuleSizes sizes)
        => QRImageDecoder.FindersWorthDecoding(View(symbol, default), topLeft, topRight, bottomLeft, sizes);

    private static bool InferredWorth(Symbol symbol, GreyLevels grey, int inferred, QRImageDecoder.FinderModuleSizes sizes)
        => QRImageDecoder.InferredWorthSearching(View(symbol, grey), symbol.TopLeft, symbol.TopRight, symbol.BottomLeft, inferred, sizes);

    private static ImageView View(Symbol symbol, GreyLevels grey) => new(symbol.Luminance, symbol.Side, symbol.Side, Threshold, grey);

    private readonly record struct Symbol(byte[] Luminance, int Side, FinderPattern TopLeft, FinderPattern TopRight, FinderPattern BottomLeft, QRImageDecoder.FinderModuleSizes Sizes);

    /// <summary>A version 2 symbol drawn upright, its <paramref name="damaged"/> finders with their first <paramref name="flipped"/> modules of <see cref="Damage"/> flipped, and its timing patterns dark throughout when <paramref name="timingBroken"/>.</summary>
    private static Symbol Render(Finders damaged, int flipped, bool timingBroken)
    {
        var qr = QRCodeGenerator.Create("FQR TRIPLE AGREEMENT", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(2), QuietZoneSize = QuietZone });
        var size = qr.Size;
        var dimension = size - 2 * QuietZone;
        (int Row, int Column, Finders Finder)[] centres = [(3, 3, Finders.TopLeft), (3, dimension - 4, Finders.TopRight), (dimension - 4, 3, Finders.BottomLeft)];
        bool IsDark(int row, int column)
        {
            var dark = qr[row, column];
            int r = row - QuietZone, c = column - QuietZone;
            if (timingBroken && ((r == 6 && c >= 8 && c < dimension - 8) || (c == 6 && r >= 8 && r < dimension - 8)))
                return true;
            foreach (var (centreRow, centreColumn, finder) in centres)
            {
                if ((damaged & finder) == 0)
                    continue;
                for (var i = 0; i < flipped; i++)
                {
                    if (r == centreRow + Damage[i].Row && c == centreColumn + Damage[i].Column)
                        return !dark;
                }
            }
            return dark;
        }

        var side = size * PixelsPerModule;
        var luminance = new byte[side * side];
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
                luminance[y * side + x] = IsDark(y / PixelsPerModule, x / PixelsPerModule) ? Dark : Light;
        }

        FinderPattern Centre(int row, int column) => new()
        {
            X = (QuietZone + column + 0.5f) * PixelsPerModule,
            Y = (QuietZone + row + 0.5f) * PixelsPerModule,
            ModuleSize = PixelsPerModule,
            Count = 3,
        };
        var topLeft = Centre(3, 3);
        var topRight = Centre(3, dimension - 4);
        var bottomLeft = Centre(dimension - 4, 3);
        var sizes = QRImageDecoder.MeasureModuleSizes(luminance, side, side, Threshold, default, topLeft, topRight, bottomLeft);
        return new Symbol(luminance, side, topLeft, topRight, bottomLeft, sizes);
    }
}
