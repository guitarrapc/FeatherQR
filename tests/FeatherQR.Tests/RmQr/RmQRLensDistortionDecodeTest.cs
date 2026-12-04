using System.Collections.Concurrent;
using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.RmQR;

namespace FeatherQR.Tests;

/// <summary>
/// An rMQR symbol photographed through a lens that draws its corners nearer the centre than a pinhole would: along a wide symbol the module pitch shrinks toward both ends, which no plane through the traced edges follows.
/// The trace meets every column boundary of the top and bottom rows, and the grid moved column by column onto those points does.
/// </summary>
public class RmQRLensDistortionDecodeTest
{
    private static readonly ConcurrentDictionary<(RmQRVersion, float, float, float, float, float, float, bool), Lazy<(CameraRenderer.Photograph, RmQRCodeData, string)>> Shots = new();

    [Test]
    [Arguments(RmQRVersion.R15x59, "180086", 6.2174225f, 8.740287f, 291.3089f, 134.38779f, -1.1983929f, -0.1776306f, 0.7082383f, 3.148251f, 1975152691, true)]
    [Arguments(RmQRVersion.R13x27, "201447", 4.516959f, 20.68059f, 269.7447f, 57.15591f, -2.2166142f, -0.1808007f, 0.3211044f, 2.900578f, 1834191044, false)]
    [Arguments(RmQRVersion.R17x99, "902358", 4.097308f, 18.141136f, 152.971f, 95.96455f, -5.9233747f, -0.068541616f, 0.73414534f, 2.1007187f, 10448692, false)]
    [Arguments(RmQRVersion.R15x59, "101070", 4.5654583f, 22.332857f, 125.51407f, 306.9865f, -2.453885f, -0.11935252f, 0.30818066f, 2.7514825f, 831267888, true)]
    public async Task BowedSymbolWithLensDistortion_ReadsInBothDirections(
        RmQRVersion version, string text, float pitch, float tilt, float axis, float roll,
        float bow, float distortion, float blur, float distance, int seed, bool longAxis)
    {
        var symbol = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var shot = new CameraRenderer.Shot(pitch, tilt, axis, roll, BowModules: bow, Distortion: distortion, BlurSigma: blur, NoiseSigma: 3f, Distance: distance, Seed: seed);
        var photograph = longAxis
            ? CameraRenderer.Render((row, column) => symbol[symbol.Height - 1 - column, row], symbol.Height, symbol.Width, 2, shot)
            : CameraRenderer.Render((row, column) => symbol[row, column], symbol.Width, symbol.Height, 2, shot);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(info.Version).IsEqualTo(version);
    }

    [Test]
    [Arguments(0f)]
    [Arguments(0.001f)]
    public async Task BlurredPlanarSymbol_ReadsWithItsTimingRowsIntact(float rollOffset)
    {
        const string text = "-V1_E8/rMRRaW&Af1E";
        var symbol = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions
        {
            Version = RmQRVersion.R7x77,
            QuietZoneSize = 0,
        });
        // Blur can hide individual transitions even though the planar shot preserves both timing rows.
        var shot = new CameraRenderer.Shot(6.1811643f, 13.414887f, 287.2599f, 316.26288f + rollOffset, BlurSigma: 2.7068403f, NoiseSigma: 3f, Seed: 1414066466);
        var photograph = CameraRenderer.Render((row, column) => symbol[row, column], symbol.Width, symbol.Height, 2, shot);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue();
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(info.Version).IsEqualTo(RmQRVersion.R7x77);
        await Assert.That(LargestCornerError(info.Corners, photograph, shot.PixelsPerModule)).IsLessThan(2f);
    }

    [Test]
    [Arguments(0f)]
    [Arguments(0.001f)]
    public async Task BarrelDistortedSymbol_ReadsWhenTheLocalStepBridgesATimingGap(float rollOffset)
    {
        const string text = "75735830553";
        var symbol = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions
        {
            Version = RmQRVersion.R7x43,
            QuietZoneSize = 0,
        });
        bool IsDark(int row, int column)
            => ((row != 0 && row != symbol.Height - 1) || column is < 15 or >= 21) && symbol[row, column];
        var shot = new CameraRenderer.Shot(3.563812f, 11.251791f, 199.79979f, 97.08774f + rollOffset, Distortion: -0.12971754f, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: 60484952);
        var photograph = CameraRenderer.Render(IsDark, symbol.Width, symbol.Height, 2, shot);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue();
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(info.Version).IsEqualTo(RmQRVersion.R7x43);
        // The retry fits a plane to a curved symbol, so its corners retain some lens error.
        await Assert.That(LargestCornerError(info.Corners, photograph, shot.PixelsPerModule)).IsLessThan(4f);
    }

    [Test]
    [Arguments(RmQRVersion.R17x139, 4.5f, 5f, 30f, 20f, -0.1f, 0f)]
    [Arguments(RmQRVersion.R7x139, 4f, 10f, 200f, 110f, -0.15f, 0f)]
    [Arguments(RmQRVersion.R13x99, 5f, 8f, 60f, 300f, -0.12f, 0f)]
    [Arguments(RmQRVersion.R11x77, 4f, 3f, 0f, 45f, -0.18f, 0f)]
    [Arguments(RmQRVersion.R9x59, 3.5f, 12f, 120f, 250f, -0.15f, 0f)]
    [Arguments(RmQRVersion.R17x99, 4f, 20f, 300f, 80f, -0.1f, -1.2f)]
    public async Task SymbolThroughALens_ReadsThroughTheEdgesItTraced(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, float bowModules)
    {
        var (photograph, symbol, text) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, distortion, bowModules, destroyData: false);
        await Assert.That(PlaneThroughTheEdgesReads(photograph, symbol)).IsFalse().Because("the premise: no plane through the drawn edges reads the shot");

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(LargestCornerError(info.Corners, photograph, pixelsPerModule)).IsLessThan(1f);
    }

    /// <summary>The negative the correction must not admit: the same shots with their data destroyed read nothing.</summary>
    [Test]
    [Arguments(RmQRVersion.R17x139, 4.5f, 5f, 30f, 20f, -0.1f, 0f)]
    [Arguments(RmQRVersion.R11x77, 4f, 3f, 0f, 45f, -0.18f, 0f)]
    [Arguments(RmQRVersion.R17x99, 4f, 20f, 300f, 80f, -0.1f, -1.2f)]
    public async Task SymbolThroughALens_DestroyedData_ReadsNothing(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, float bowModules)
    {
        var (photograph, _, _) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, distortion, bowModules, destroyData: true);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out var info);

        await Assert.That(success).IsFalse().Because(info.Status.ToString());
    }

    /// <summary>
    /// Through a lens, eight modules of a timing row scuffed off, more runs than a trace may miss: the row is looked for again where the near ends it met lead, and the shot reads.
    /// The top row near its far end, the bottom row in its middle, and both rows at once, on a symbol whose bottom row the finder spans and on one it does not.
    /// The last shot's bottom row meets its right-hand corner a little off where the right column does: the grid follows the row there, and the column moves it only by its bow.
    /// </summary>
    [Test]
    [Arguments(RmQRVersion.R7x59, 5f, 5f, 0f, 110f, -0.15f, true, false, true)]
    [Arguments(RmQRVersion.R7x59, 5f, 5f, 0f, 110f, -0.15f, false, true, false)]
    [Arguments(RmQRVersion.R7x59, 5f, 5f, 0f, 110f, -0.15f, true, true, false)]
    [Arguments(RmQRVersion.R13x59, 5f, 5f, 0f, 110f, -0.15f, false, true, false)]
    [Arguments(RmQRVersion.R13x59, 5f, 5f, 0f, 110f, -0.15f, true, true, true)]
    [Arguments(RmQRVersion.R11x43, 3.136971f, 13.654325f, 225.62325f, 168.4483f, -0.09981223f, false, true, true)]
    public async Task SymbolThroughALens_TimingStretchLost_Reads(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, bool top, bool bottom, bool farEnd)
    {
        var (photograph, text) = RenderStretchLost(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, distortion, top, bottom, farEnd, destroyData: false);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(LargestCornerError(info.Corners, photograph, pixelsPerModule)).IsLessThan(1f);
    }

    /// <summary>The negative the trend must not admit: the same shots with their data destroyed read nothing.</summary>
    [Test]
    [Arguments(RmQRVersion.R7x59, 5f, 5f, 0f, 110f, true, false, true)]
    [Arguments(RmQRVersion.R7x59, 5f, 5f, 0f, 110f, true, true, false)]
    [Arguments(RmQRVersion.R13x59, 5f, 5f, 0f, 110f, true, true, true)]
    public async Task SymbolThroughALens_TimingStretchLostDestroyedData_ReadsNothing(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, bool top, bool bottom, bool farEnd)
    {
        var (photograph, _) = RenderStretchLost(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, -0.15f, top, bottom, farEnd, destroyData: true);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out var info);

        await Assert.That(success).IsFalse().Because(info.Status.ToString());
    }

    /// <summary>The edges the trace meets on a shot through a lens lie off the plane it fits, by a quarter of a module or more somewhere.</summary>
    [Test]
    [Arguments(RmQRVersion.R17x139, 4.5f, 5f, 30f, 20f, -0.1f, 0f)]
    [Arguments(RmQRVersion.R7x139, 4f, 10f, 200f, 110f, -0.15f, 0f)]
    [Arguments(RmQRVersion.R13x99, 5f, 8f, 60f, 300f, -0.12f, 0f)]
    [Arguments(RmQRVersion.R9x59, 3.5f, 12f, 120f, 250f, -0.15f, 0f)]
    [Arguments(RmQRVersion.R17x99, 4f, 20f, 300f, 80f, -0.1f, -1.2f)]
    public async Task TryBendToEdges_SymbolThroughALens_Bends(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, float bowModules)
    {
        var (photograph, symbol, _) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, distortion, bowModules, destroyData: false);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];
        await Assert.That(TraceFromTheDrawnFrame(photograph, version, edges, out var transform, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY)).IsTrue();

        await Assert.That(RmQRImageDecoder.TryBendToEdges(photograph.Luminance, photograph.Width, photograph.Height, EdgeLevel(photograph), transform, edges, version, centerX, centerY, uX, uY, vX, vY)).IsTrue();
    }

    /// <summary>The negative the gate must not admit: the same shots through a pinhole, blurred and noisy alike, keep every edge within a quarter of a module of the plane, and a grid that failed is not sampled again almost unchanged.</summary>
    [Test]
    [Arguments(RmQRVersion.R17x139, 4.5f, 5f, 30f, 20f)]
    [Arguments(RmQRVersion.R7x139, 4f, 10f, 200f, 110f)]
    [Arguments(RmQRVersion.R13x99, 5f, 8f, 60f, 300f)]
    [Arguments(RmQRVersion.R11x77, 4f, 3f, 0f, 45f)]
    [Arguments(RmQRVersion.R9x59, 3.5f, 12f, 120f, 250f)]
    [Arguments(RmQRVersion.R17x99, 4f, 20f, 300f, 80f)]
    public async Task TryBendToEdges_SymbolWithoutALens_DoesNotBend(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
    {
        var (photograph, symbol, _) = Render(version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, 0f, 0f, destroyData: false);
        var edges = new float[RmQRImageDecoder.TracedEdgesLength];
        await Assert.That(TraceFromTheDrawnFrame(photograph, version, edges, out var transform, out var centerX, out var centerY, out var uX, out var uY, out var vX, out var vY)).IsTrue();

        await Assert.That(RmQRImageDecoder.TryBendToEdges(photograph.Luminance, photograph.Width, photograph.Height, EdgeLevel(photograph), transform, edges, version, centerX, centerY, uX, uY, vX, vY)).IsFalse();
    }

    /// <summary>The trace from the frame drawn at the finder centre, as a measured outline gives it, at the level the decoder reads edges at.</summary>
    internal static bool TraceFromTheDrawnFrame(CameraRenderer.Photograph photograph, RmQRVersion version, float[] edges, out PerspectiveTransform transform, out float centerX, out float centerY, out float uX, out float uY, out float vX, out float vY)
    {
        (centerX, centerY) = photograph.ToPixel(3.5, 3.5);
        var (rightX, rightY) = photograph.ToPixel(4, 3.5);
        var (leftX, leftY) = photograph.ToPixel(3, 3.5);
        var (downX, downY) = photograph.ToPixel(3.5, 4);
        var (upX, upY) = photograph.ToPixel(3.5, 3);
        uX = rightX - leftX;
        uY = rightY - leftY;
        vX = downX - upX;
        vY = downY - upY;
        return RmQRImageDecoder.TryTracePerimeter(photograph.Luminance, photograph.Width, photograph.Height, EdgeLevel(photograph), centerX, centerY, uX, uY, vX, vY, version, edges, out transform);
    }

    /// <summary>The level the decoder reads edges at.</summary>
    private static float EdgeLevel(CameraRenderer.Photograph photograph)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        return grey.EdgeLevel(threshold);
    }

    /// <summary>The modules of a row painted light in <see cref="RenderStretchLost"/>.</summary>
    internal const int StretchLength = 8;

    /// <summary>Where the stretch starts: 14 modules from the far end, or centred.</summary>
    internal static int StretchStart(int width, bool farEnd) => farEnd ? width - 14 : width / 2 - StretchLength / 2;

    /// <summary>A shot through a lens, as <see cref="Render"/> draws one, with <see cref="StretchLength"/> modules of the top row, the bottom row or both painted light.</summary>
    internal static (CameraRenderer.Photograph Photograph, string Text) RenderStretchLost(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, bool top, bool bottom, bool farEnd, bool destroyData)
    {
        // Short enough for the narrowest symbol
        const string text = "31415";
        var symbol = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var from = StretchStart(symbol.Width, farEnd);
        var random = new Random(8642);
        bool IsDark(int row, int column)
        {
            if ((top && row == 0 || bottom && row == symbol.Height - 1) && column >= from && column < from + StretchLength)
                return false;
            return destroyData && !RmQRModulePlacer.IsFunctionModule(version, row, column) ? random.Next(2) == 0 : symbol[row, column];
        }
        var shot = new CameraRenderer.Shot(pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, Distortion: distortion, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: 11);
        return (CameraRenderer.Render(IsDark, symbol.Width, symbol.Height, 2, shot), text);
    }

    internal static (CameraRenderer.Photograph Photograph, RmQRCodeData Symbol, string Text) Render(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, float bowModules, bool destroyData)
        => Shots.GetOrAdd((version, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, distortion, bowModules, destroyData), key => new(() => Draw(key.Item1, key.Item2, key.Item3, key.Item4, key.Item5, key.Item6, key.Item7, key.Item8))).Value;

    private static (CameraRenderer.Photograph, RmQRCodeData, string) Draw(RmQRVersion version, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees, float distortion, float bowModules, bool destroyData)
    {
        var text = $"RMQR LENS {version}";
        var symbol = RmQRCodeGenerator.Create(text, RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var random = new Random(8642);
        bool IsDark(int row, int column)
            => destroyData && !RmQRModulePlacer.IsFunctionModule(version, row, column) ? random.Next(2) == 0 : symbol[row, column];
        var shot = new CameraRenderer.Shot(pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, BowModules: bowModules, Distortion: distortion, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: 11);
        return (CameraRenderer.Render(IsDark, symbol.Width, symbol.Height, 2, shot), symbol, text);
    }

    /// <summary>Whether the grid through the one homography that best fits the drawn centres of the top row, the bottom row and the left column reads the shot.</summary>
    private static bool PlaneThroughTheEdgesReads(CameraRenderer.Photograph photograph, RmQRCodeData symbol)
    {
        int width = symbol.Width, height = symbol.Height;
        var (centreX, centreY) = photograph.ToPixel(width * 0.5, height * 0.5);
        var (rightX, rightY) = photograph.ToPixel(width, height * 0.5);
        var fit = new ProjectiveFit(centreX, centreY, MathF.Sqrt((rightX - centreX) * (rightX - centreX) + (rightY - centreY) * (rightY - centreY)));
        for (var column = 0; column < width; column++)
        {
            foreach (var v in new[] { 0.5f, height - 0.5f })
            {
                var (x, y) = photograph.ToPixel(column + 0.5, v);
                fit.Add(column + 0.5f, v, x, y);
            }
        }
        for (var row = 0; row < height; row++)
        {
            var (x, y) = photograph.ToPixel(0.5, row + 0.5);
            fit.Add(0.5f, row + 0.5f, x, y);
        }
        if (!fit.TrySolve(out var transform))
            return false;
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out _);
        var modules = new byte[width * height];
        RmQRImageDecoder.SampleGrid(photograph.Luminance, photograph.Width, photograph.Height, threshold, transform, width, height, modules);
        Span<char> text = stackalloc char[RmQRCodeDecoder.GetMaxDecodedLength(RmQRVersion.R17x139)];
        return RmQRMatrixDecoder.DecodeMatrix(modules, width, height, text, out _, out _) == DecodeStatus.Success;
    }

    /// <summary>The largest distance between a reported corner and the drawn one, in modules at the density the shot is drawn at.</summary>
    private static float LargestCornerError(in SymbolCorners corners, CameraRenderer.Photograph photograph, float pixelsPerModule)
    {
        ImagePoint[] reported = [corners.TopLeft, corners.TopRight, corners.BottomRight, corners.BottomLeft];
        var worst = 0f;
        for (var i = 0; i < 4; i++)
        {
            var (x, y) = photograph.Corners[i];
            worst = Math.Max(worst, MathF.Sqrt((reported[i].X - x) * (reported[i].X - x) + (reported[i].Y - y) * (reported[i].Y - y)));
        }
        return worst / pixelsPerModule;
    }
}
