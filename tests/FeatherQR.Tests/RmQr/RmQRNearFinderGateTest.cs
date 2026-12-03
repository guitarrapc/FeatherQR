using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// The evidence a frame whose finder-side format copy reads 3 bits off must show before its sub-finder search and unrefined grid run (<see cref="RmQRImageDecoder.NearFinderAgrees"/>):
/// the separator column right of the finder and the top timing row's first five modules past it.
/// </summary>
/// <remarks>
/// A copy 3 bits off a codeword is what a quarter of random reads give, so on a textured image most frames that reach the sub-finder search are noise.
/// The classes: a symbol's own frame agrees, damage up to the tolerance still agrees, one module past it does not, and noise passes about as often as the tolerance allows.
/// </remarks>
public class RmQRNearFinderGateTest
{
    private const int PixelsPerModule = 4;
    private const int QuietZone = 4;
    private const byte Threshold = 128;

    public static IEnumerable<RmQRVersion> AllVersions() => Enum.GetValues<RmQRVersion>();

    /// <summary>The twelve modules the gate reads, in symbol (row, column): separator column 7 rows 0-6, then row 0 columns 8-12.</summary>
    private static readonly (int Row, int Column)[] GateModules =
        [(0, 7), (1, 7), (2, 7), (3, 7), (4, 7), (5, 7), (6, 7), (0, 8), (0, 9), (0, 10), (0, 11), (0, 12)];

    private static (byte[] Luminance, int Width, int Height, bool[,] Modules) Render(RmQRVersion version)
    {
        var data = RmQRCodeGenerator.Create("12345", RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var modules = new bool[data.Height, data.Width];
        for (var row = 0; row < data.Height; row++)
        {
            for (var column = 0; column < data.Width; column++)
                modules[row, column] = data[row, column];
        }
        var (luminance, width, height) = Draw(modules);
        return (luminance, width, height, modules);
    }

    private static (byte[] Luminance, int Width, int Height) Draw(bool[,] modules)
    {
        var rows = modules.GetLength(0);
        var columns = modules.GetLength(1);
        var width = (columns + 2 * QuietZone) * PixelsPerModule;
        var height = (rows + 2 * QuietZone) * PixelsPerModule;
        var luminance = new byte[width * height];
        luminance.AsSpan().Fill(255);
        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                if (!modules[row, column])
                    continue;
                for (var dy = 0; dy < PixelsPerModule; dy++)
                    luminance.AsSpan(((row + QuietZone) * PixelsPerModule + dy) * width + (column + QuietZone) * PixelsPerModule, PixelsPerModule).Fill(0);
            }
        }
        return (luminance, width, height);
    }

    /// <summary>The symbol's own frame: finder centre at grid (3.5, 3.5), one module a grid unit along each image axis.</summary>
    private static PerspectiveTransform SymbolFrame()
    {
        const float Centre = (QuietZone + 3.5f) * PixelsPerModule;
        return PerspectiveTransform.FromLocalFrame(3.5f, 3.5f, Centre, Centre, PixelsPerModule, 0f, 0f, PixelsPerModule, 0f, 0f);
    }

    [Test]
    [MethodDataSource(nameof(AllVersions))]
    public async Task SymbolFrame_Agrees(RmQRVersion version)
    {
        var (luminance, width, height, _) = Render(version);
        await Assert.That(RmQRImageDecoder.NearFinderAgrees(luminance, width, height, Threshold, SymbolFrame())).IsTrue();
    }

    /// <summary>The tolerance's edge: as many damaged modules as it allows still agree, one more does not. Each damaged module is one the gate reads, flipped.</summary>
    [Test]
    [Arguments(RmQRVersion.R7x43, 0, true)]
    [Arguments(RmQRVersion.R7x43, RmQRImageDecoder.NearFinderMaxMismatches, true)]
    [Arguments(RmQRVersion.R7x43, RmQRImageDecoder.NearFinderMaxMismatches + 1, false)]
    [Arguments(RmQRVersion.R17x139, RmQRImageDecoder.NearFinderMaxMismatches, true)]
    [Arguments(RmQRVersion.R17x139, RmQRImageDecoder.NearFinderMaxMismatches + 1, false)]
    public async Task DamagedModules_AgreeUpToTheTolerance(RmQRVersion version, int damaged, bool expected)
    {
        var (_, _, _, modules) = Render(version);
        // Spread over both lines, alternately
        for (var i = 0; i < damaged; i++)
        {
            var (row, column) = GateModules[i % 2 == 0 ? i / 2 : GateModules.Length - 1 - i / 2];
            modules[row, column] = !modules[row, column];
        }
        var (luminance, width, height) = Draw(modules);

        await Assert.That(RmQRImageDecoder.NearFinderAgrees(luminance, width, height, Threshold, SymbolFrame())).IsEqualTo(expected);
    }

    /// <summary>
    /// The premise of the gate: the modules it reads are what the symbol puts there. A frame a column off reads the finder's ring or the format copy where the separator should be, and disagrees. A row off still agrees, the separator column being light either way: the gate weeds out noise, not near misses.
    /// </summary>
    [Test]
    [Arguments(1f, 0f)]
    [Arguments(-1f, 0f)]
    public async Task FrameAModuleOff_Disagrees(float offsetColumns, float offsetRows)
    {
        var (luminance, width, height, _) = Render(RmQRVersion.R11x43);
        var centreX = (QuietZone + 3.5f + offsetColumns) * PixelsPerModule;
        var centreY = (QuietZone + 3.5f + offsetRows) * PixelsPerModule;
        var frame = PerspectiveTransform.FromLocalFrame(3.5f, 3.5f, centreX, centreY, PixelsPerModule, 0f, 0f, PixelsPerModule, 0f, 0f);

        await Assert.That(RmQRImageDecoder.NearFinderAgrees(luminance, width, height, Threshold, frame)).IsFalse();
    }

    /// <summary>
    /// On noise each module is a coin toss, so a frame passes as often as 3 or fewer of 12 tosses go wrong, 299 times in 4096.
    /// A gate that always passed, or read fewer modules, would pass far more often.
    /// </summary>
    [Test]
    public async Task Noise_PassesAsRarelyAsTheTolerance()
    {
        const int Size = 256;
        const int Frames = 4000;
        var random = new Random(20261204);
        var luminance = new byte[Size * Size];
        random.NextBytes(luminance);
        var passed = 0;
        for (var i = 0; i < Frames; i++)
        {
            var module = 2f + (float)random.NextDouble() * 4f;
            var angle = (float)(random.NextDouble() * 2 * Math.PI);
            var uX = module * MathF.Cos(angle);
            var uY = module * MathF.Sin(angle);
            var x = 60f + (float)random.NextDouble() * (Size - 120);
            var y = 60f + (float)random.NextDouble() * (Size - 120);
            var frame = PerspectiveTransform.FromLocalFrame(3.5f, 3.5f, x, y, uX, uY, -uY, uX, 0f, 0f);
            if (RmQRImageDecoder.NearFinderAgrees(luminance, Size, Size, Threshold, frame))
                passed++;
        }

        // Expected 4000 * 299 / 4096, about 292
        await Assert.That(passed).IsBetween(200, 400);
    }

    /// <summary>
    /// A symbol whose finder-side copy is 3 bits off still reads: its frame shows the separator and the timing row, so the sub-finder search and the grid behind it run.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(AllVersions))]
    public async Task CopyThreeBitsOff_StillReads(RmQRVersion version)
    {
        var (_, _, _, modules) = Render(version);
        var rows = modules.GetLength(0);
        var columns = modules.GetLength(1);
        foreach (var bit in new[] { 0, 7, 16 })
        {
            RmQRConstants.GetFormatModule(bit, subFinderSide: false, rows, columns, out var row, out var column);
            modules[row, column] = !modules[row, column];
        }
        var (luminance, width, height) = Draw(modules);

        await Assert.That(RmQRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out _)).IsTrue();
        await Assert.That(text).IsEqualTo("12345");
    }
}
