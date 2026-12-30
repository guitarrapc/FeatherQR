using TUnit.Assertions.Enums;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// rMQR's rule for a grid that is the symbol's and whose data does not correct (<see cref="RmQRImageDecoder.Attempt"/>): a grid past its format information that fails at its data, with its fixed modules where the symbol puts them, leaves its candidate <see cref="RmQRImageDecoder.DecodesLeftAfterConfirmedGrid"/> decodes.
/// </summary>
public class RmQRConfirmedGridTest
{
    private const int QuietZone = 2;
    private const int Budget = 40;
    private const RmQRVersion Version = RmQRVersion.R13x99;

    private enum Data
    {
        Intact,
        Damaged,
    }

    /// <summary>
    /// The symbol sampled through its own geometry, <paramref name="fixedFlipped"/> of its fixed modules inverted along the timing rows, at <paramref name="pixelsPerModule"/>.
    /// The grid lies <paramref name="shiftAlong"/> modules along the rows and <paramref name="shiftAcross"/> across them off the drawn symbol, and the read is at <see cref="ImageDecodeEffort.Fast"/> unless <paramref name="fast"/> is false.
    /// </summary>
    private static DecodeStatus Attempt(Data data, int fixedFlipped, float pixelsPerModule, bool formatDamaged, ref int left, bool fast = true, float shiftAlong = 0f, float shiftAcross = 0f)
        => Attempt(data, fixedFlipped, pixelsPerModule, formatDamaged, ref left, out _, fast, shiftAlong, shiftAcross);

    /// <summary>The same, with whether the search's result says the grid was the symbol's own and did not read (<see cref="SearchResult{TInfo}.SymbolsGridFailed"/>).</summary>
    private static DecodeStatus Attempt(Data data, int fixedFlipped, float pixelsPerModule, bool formatDamaged, ref int left, out bool symbolsGridFailed, bool fast = true, float shiftAlong = 0f, float shiftAcross = 0f)
    {
        var symbol = RmQRCodeDecoderImageTest.Create("RMQR IMAGE 123", RmQREccLevel.M, Version);
        var (columns, rows) = (symbol.Width - 2 * QuietZone, symbol.Height - 2 * QuietZone);
        var mask = RmQRModulePlacer.GetFixedModuleMask(Version, out _).ToArray();
        var flip = new bool[columns * rows];
        // Fixed modules of the two timing rows, from the far end of the top one: away from both finders and both format words
        var flipped = 0;
        for (var c = columns - 12; c >= 12 && flipped < fixedFlipped; c--)
        {
            foreach (var r in (ReadOnlySpan<int>)[0, rows - 1])
            {
                if (flipped < fixedFlipped && mask[r * columns + c] != 0)
                {
                    flip[r * columns + c] = true;
                    flipped++;
                }
            }
        }
        if (flipped != fixedFlipped)
            throw new InvalidOperationException("premise: the timing rows hold the modules to flip");
        bool IsDark(int row, int column)
        {
            var (r, c) = (row - QuietZone, column - QuietZone);
            if (r < 0 || c < 0 || r >= rows || c >= columns)
                return false;
            var dark = symbol[row, column];
            if (flip[r * columns + c])
                return !dark;
            // The data band, inverted past what Reed-Solomon corrects
            if (data == Data.Damaged && c >= 20 && c <= 80 && !RmQRModulePlacer.IsFunctionModule(Version, r, c))
                return !dark;
            // Both format words, past what either corrects
            if (formatDamaged && mask[r * columns + c] == 0 && RmQRModulePlacer.IsFunctionModule(Version, r, c))
                return (r + c) % 2 == 0;
            return dark;
        }
        // Drawn here so that every module centre the transform maps lies in its own module, at any module length from a pixel up
        var (width, height) = ((int)Math.Ceiling(symbol.Width * pixelsPerModule), (int)Math.Ceiling(symbol.Height * pixelsPerModule));
        var luminance = new byte[width * height];
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                luminance[y * width + x] = IsDark((int)((y + 0.5f) / pixelsPerModule), (int)((x + 0.5f) / pixelsPerModule)) ? (byte)0 : (byte)255;
        var histogram = new int[Binarizer.HistogramBins];
        Binarizer.FillHistogram(luminance, histogram);
        var threshold = Binarizer.ComputeOtsuThresholdFromHistogram(histogram, out var grey);
        var transform = PerspectiveTransform.FromCoefficients(pixelsPerModule, 0, (QuietZone + shiftAlong) * pixelsPerModule, 0, pixelsPerModule, (QuietZone + shiftAcross) * pixelsPerModule, 0, 0, 1);
        var image = new ImageView(luminance, width, height, threshold, grey, fast);
        var best = new SearchResult<RmQRCodeDecodeInfo>(ReportRule.Furthest, default);
        var status = RmQRImageDecoder.Attempt(image, transform, columns, rows, pixelsPerModule, new byte[columns * rows], new char[64], out _, out _, ref best, ref left);
        symbolsGridFailed = best.SymbolsGridFailed;
        return status;
    }

    /// <summary>The most fixed modules a grid may differ in and still be the symbol's: one in twenty.</summary>
    private static int MostDiffering()
    {
        RmQRModulePlacer.GetFixedModuleMask(Version, out var count);
        return count / 20;
    }

    [Test]
    public async Task DamagedData_UnderItsFixedModules_LeavesTheCandidateItsLastDecodes()
    {
        var left = Budget;

        var status = Attempt(Data.Damaged, 0, 4f, formatDamaged: false, ref left);

        await Assert.That(status).IsEqualTo(DecodeStatus.DataUncorrectable).Because("premise: the grid got past its format information and failed at its data");
        await Assert.That(left).IsEqualTo(1).Because("the bent grid's decode is the one left");
    }

    /// <summary>The share of fixed modules that may differ is a bound: at it the grid is the symbol's, one module past it the grid is not known to be.</summary>
    [Test]
    public async Task DamagedData_IsTheSymbols_UpToOneFixedModuleInTwentyDiffering()
    {
        var most = MostDiffering();
        await Assert.That(most).IsGreaterThan(0);
        var (at, past) = (Budget, Budget);

        var atStatus = Attempt(Data.Damaged, most, 4f, formatDamaged: false, ref at);
        var pastStatus = Attempt(Data.Damaged, most + 1, 4f, formatDamaged: false, ref past);

        await Assert.That((atStatus, pastStatus)).IsEqualTo((DecodeStatus.DataUncorrectable, DecodeStatus.DataUncorrectable));
        await Assert.That(at).IsEqualTo(RmQRImageDecoder.DecodesLeftAfterConfirmedGrid);
        await Assert.That(past).IsEqualTo(Budget - 1).Because("a grid whose fixed modules differ past the bound is charged its decode and nothing more");
    }

    /// <summary>
    /// The search's result says when a grid ended the candidate as the symbol's own (<see cref="SearchResult{TInfo}.SymbolsGridFailed"/>), which the read of every symbology ends Micro QR's search of the finder on.
    /// It says so exactly where the candidate ends: not at the standard effort, at intact data, at damaged format information, under the module length, or off the fixed edges.
    /// </summary>
    [Test]
    public async Task SymbolsGridFailed_IsSaid_ExactlyWhereTheCandidateEnds()
    {
        var left = Budget;
        Attempt(Data.Damaged, 0, 4f, formatDamaged: false, ref left, out var ends);
        await Assert.That(left).IsEqualTo(RmQRImageDecoder.DecodesLeftAfterConfirmedGrid).Because("premise: the candidate ends");
        await Assert.That(ends).IsTrue();

        left = Budget;
        Attempt(Data.Damaged, 0, 4f, formatDamaged: false, ref left, out var atStandard, fast: false);
        await Assert.That(atStandard).IsFalse();

        left = Budget;
        Attempt(Data.Intact, 0, 4f, formatDamaged: false, ref left, out var intact);
        await Assert.That(intact).IsFalse();

        left = Budget;
        Attempt(Data.Damaged, 0, 4f, formatDamaged: true, ref left, out var formatDamaged);
        await Assert.That(formatDamaged).IsFalse();

        left = Budget;
        Attempt(Data.Damaged, 0, 1.5f, formatDamaged: false, ref left, out var small);
        await Assert.That(small).IsFalse();

        left = Budget;
        Attempt(Data.Damaged, 0, 4f, formatDamaged: false, ref left, out var offTheEdges, shiftAlong: 0.3f);
        await Assert.That(offTheEdges).IsFalse();

        left = Budget;
        Attempt(Data.Damaged, MostDiffering() + 1, 4f, formatDamaged: false, ref left, out var differing);
        await Assert.That(differing).IsFalse();
    }

    /// <summary>Under <see cref="RmQRImageDecoder.MinConfirmedModuleLength"/> a pixel a module the same grid sampled again can read, so the candidate keeps its budget.</summary>
    [Test]
    [Arguments(1f, false)]
    [Arguments(1.5f, false)]
    [Arguments(1.99f, false)]
    [Arguments(2f, true)]
    [Arguments(3f, true)]
    public async Task DamagedData_EndsTheCandidate_OnlyFromTheModuleLengthUp(float pixelsPerModule, bool ends)
    {
        var left = Budget;

        var status = Attempt(Data.Damaged, 0, pixelsPerModule, formatDamaged: false, ref left);

        await Assert.That(status).IsEqualTo(DecodeStatus.DataUncorrectable);
        await Assert.That(left).IsEqualTo(ends ? RmQRImageDecoder.DecodesLeftAfterConfirmedGrid : Budget - 1);
    }

    /// <summary>The rule is <see cref="ImageDecodeEffort.Fast"/>'s: at <see cref="ImageDecodeEffort.Standard"/> the same grid is charged its decode and the candidate keeps the rest.</summary>
    [Test]
    public async Task DamagedData_AtStandardEffort_KeepsTheBudget()
    {
        var left = Budget;

        var status = Attempt(Data.Damaged, 0, 4f, formatDamaged: false, ref left, fast: false);

        await Assert.That(status).IsEqualTo(DecodeStatus.DataUncorrectable);
        await Assert.That(left).IsEqualTo(Budget - 1);
    }

    /// <summary>
    /// The grid is the symbol's only where the edges of its fixed modules lie on it, to <see cref="RmQRImageDecoder.MaxFixedEdgeOffset"/> of a module: a grid a third of a module off samples the same modules,
    /// and the search's next grid, nearer the symbol, can read what this one did not.
    /// </summary>
    [Test]
    [Arguments(0.2f, 0f, true)]
    [Arguments(0.3f, 0f, false)]
    [Arguments(-0.2f, 0f, true)]
    [Arguments(-0.3f, 0f, false)]
    [Arguments(0f, 0.2f, true)]
    [Arguments(0f, 0.3f, false)]
    [Arguments(0f, -0.2f, true)]
    [Arguments(0f, -0.3f, false)]
    public async Task DamagedData_EndsTheCandidate_OnlyWithItsFixedEdgesOnTheGrid(float shiftAlong, float shiftAcross, bool ends)
    {
        var left = Budget;

        var status = Attempt(Data.Damaged, 0, 8f, formatDamaged: false, ref left, shiftAlong: shiftAlong, shiftAcross: shiftAcross);

        await Assert.That(status).IsEqualTo(DecodeStatus.DataUncorrectable).Because("premise: the shifted grid samples every module inside its own square");
        await Assert.That(left).IsEqualTo(ends ? RmQRImageDecoder.DecodesLeftAfterConfirmedGrid : Budget - 1);
    }

    /// <summary>A grid that reads keeps its candidate's budget: the rule is for a failure at the data.</summary>
    [Test]
    public async Task IntactData_KeepsTheBudget()
    {
        var left = Budget;

        var status = Attempt(Data.Intact, 0, 4f, formatDamaged: false, ref left);

        await Assert.That(status).IsEqualTo(DecodeStatus.Success);
        await Assert.That(left).IsEqualTo(Budget - 1);
    }

    /// <summary>A grid that fails at its format information says nothing about its data, whatever its fixed modules read.</summary>
    [Test]
    public async Task DamagedFormat_KeepsTheBudget()
    {
        var left = Budget;

        var status = Attempt(Data.Damaged, 0, 4f, formatDamaged: true, ref left);

        await Assert.That(status).IsEqualTo(DecodeStatus.FormatInformationInvalid);
        await Assert.That(left).IsEqualTo(Budget - 1);
    }

    /// <summary>The rule lowers a budget and never raises one: a candidate with fewer decodes left than the rule leaves keeps what it has.</summary>
    [Test]
    public async Task DamagedData_NeverRaisesTheBudget()
    {
        var left = RmQRImageDecoder.DecodesLeftAfterConfirmedGrid;

        var status = Attempt(Data.Damaged, 0, 4f, formatDamaged: false, ref left);

        await Assert.That(status).IsEqualTo(DecodeStatus.DataUncorrectable);
        await Assert.That(left).IsEqualTo(RmQRImageDecoder.DecodesLeftAfterConfirmedGrid - 1);
    }

    public static IEnumerable<RmQRVersion> Versions() => Enum.GetValues<RmQRVersion>();

    /// <summary>
    /// The fixed modules are the function modules but the two format words, counted the plain way here: a generated symbol of either level differs from the function template in none of them, and every other module is left out.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Versions))]
    public async Task FixedModuleMask_IsTheFunctionModulesButTheFormatWords(RmQRVersion version)
    {
        var (width, height) = (RmQRConstants.GetWidth(version), RmQRConstants.GetHeight(version));
        var mask = RmQRModulePlacer.GetFixedModuleMask(version, out var count).ToArray();

        // A module is a format module when the two levels' templates can differ there, or the placer writes it for either
        var format = new bool[width * height];
        foreach (var subFinderSide in (ReadOnlySpan<bool>)[false, true])
        {
            RmQRConstants.GetFormatBlock(subFinderSide, height, width, out var blockRow, out var blockColumn);
            for (var c = 0; c < 3; c++)
                for (var r = 0; r < 5; r++)
                    format[(blockRow + r) * width + blockColumn + c] = true;
            for (var k = 0; k < 3; k++)
            {
                RmQRConstants.GetFormatTail(k, subFinderSide, height, width, out var row, out var column);
                format[row * width + column] = true;
            }
        }
        var expected = new byte[width * height];
        var expectedCount = 0;
        for (var r = 0; r < height; r++)
        {
            for (var c = 0; c < width; c++)
            {
                if (RmQRModulePlacer.IsFunctionModule(version, r, c) && !format[r * width + c])
                {
                    expected[r * width + c] = 1;
                    expectedCount++;
                }
            }
        }

        await Assert.That(mask).IsEquivalentTo(expected, CollectionOrdering.Matching);
        await Assert.That(count).IsEqualTo(expectedCount);
        await Assert.That(format.Count(f => f)).IsEqualTo(36).Because("premise: two 18-module format words");
    }

    /// <summary>A symbol as generated has every fixed module where the template puts it, at either level, and one inverted is counted.</summary>
    [Test]
    [MethodDataSource(nameof(Versions))]
    public async Task DifferingFixedModules_CountsOnlyFixedModules(RmQRVersion version)
    {
        var (width, height) = (RmQRConstants.GetWidth(version), RmQRConstants.GetHeight(version));
        foreach (var level in new[] { RmQREccLevel.M, RmQREccLevel.H })
        {
            var symbol = RmQRCodeDecoderImageTest.Create("1", level, version);
            var modules = new byte[width * height];
            for (var r = 0; r < height; r++)
                for (var c = 0; c < width; c++)
                    modules[r * width + c] = symbol[r + QuietZone, c + QuietZone] ? (byte)1 : (byte)0;

            await Assert.That(RmQRImageDecoder.DifferingFixedModules(modules, version)).IsEqualTo(0);

            // The finder's corner is fixed. A module of the finder-side format word is not
            modules[0] ^= 1;
            RmQRConstants.GetFormatBlock(false, height, width, out var formatRow, out var formatColumn);
            modules[formatRow * width + formatColumn] ^= 1;
            await Assert.That(RmQRImageDecoder.DifferingFixedModules(modules, version)).IsEqualTo(1);
        }
    }
}
