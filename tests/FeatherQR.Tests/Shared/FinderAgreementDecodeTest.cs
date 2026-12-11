using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// What sparing the frames of candidates that read as texture changes in a read (<see cref="FinderShapeProbe.SquareFramesFollow"/>): dim noise is no longer decoded as far as its content, and a symbol whose finder is no square under strong perspective still reads.
/// </summary>
public class FinderAgreementDecodeTest
{
    /// <summary>
    /// Dim noise of two grey levels in grains of two and three pixels. Its candidates read as texture on every frame, so no grid of theirs is sampled, and the decoders report that they found no symbol.
    /// </summary>
    [Test]
    [Arguments(2, 11)]
    [Arguments(3, 12)]
    public async Task DimNoise_NoDecoderReachesContent(int grain, int seed)
    {
        var luminance = FinderAgreementTest.DimNoise(640, 480, grain, seed);

        QRCodeDecoder.TryDecodeImage(luminance, 640, 480, out _, out var qr);
        MicroQRCodeDecoder.TryDecodeImage(luminance, 640, 480, out _, out var micro);
        RmQRCodeDecoder.TryDecodeImage(luminance, 640, 480, out _, out var rmqr);

        await Assert.That(qr.Status).IsEqualTo(DecodeStatus.NotDetected);
        await Assert.That(micro.Status).IsEqualTo(DecodeStatus.NotDetected);
        await Assert.That(rmqr.Status).IsEqualTo(DecodeStatus.NotDetected);
    }

    /// <summary>
    /// An rMQR symbol tilted 55° from the camera: its finder reads as texture on every square frame, and the symbol reads through the frame of the finder's outline, which is tried either way.
    /// </summary>
    [Test]
    public async Task StronglyTiltedRmQR_ReadsThroughItsOutline()
    {
        const string Text = "8yxXkpr22Wu/";
        var symbol = RmQRCodeGenerator.Create(Text, RmQREccLevel.H, new RmQRCodeGeneratorOptions { Version = RmQRVersion.R11x59, QuietZoneSize = 0 });
        var shot = new CameraRenderer.Shot(4.8410373f, 54.80503f, 134.1796f, 10.400499f, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: 11275834);
        var photograph = CameraRenderer.Render((row, column) => symbol[row, column], symbol.Width, symbol.Height, 2, shot);
        await AssertSquareFramesDoNotFollow(photograph);

        var success = RmQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(decoded).IsEqualTo(Text);
    }

    /// <summary>
    /// Micro QR symbols tilted 53° and 55° from the camera, whose finders read as texture on every square frame at the global threshold. In an image with grey levels every candidate is decoded, and their grids reach the content, though it does not read.
    /// </summary>
    [Test]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, "dEvb1ck", 7.686812f, 53.42638f, 127.0217f, 172.2186f, 260371868)]
    [Arguments(MicroQRVersion.M1, MicroQREccLevel.ErrorDetectionOnly, "4109", 4.8410373f, 54.80503f, 134.1796f, 10.400499f, 11275834)]
    public async Task StronglyTiltedMicroQR_WithGreyLevels_ReachesItsContent(MicroQRVersion version, MicroQREccLevel level, string text, float pitch, float tilt, float axis, float roll, int seed)
    {
        var symbol = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        var shot = new CameraRenderer.Shot(pitch, tilt, axis, roll, BlurSigma: 0.5f, NoiseSigma: 3f, Seed: seed);
        var photograph = CameraRenderer.Render((row, column) => symbol[row, column], symbol.Size, symbol.Size, 2, shot);
        Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        await Assert.That(grey.IsEnabled).IsTrue();
        await AssertSquareFramesDoNotFollow(photograph);

        MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out var info);

        await Assert.That(info.Status).IsNotEqualTo(DecodeStatus.NotDetected);
    }

    /// <summary>The premise: the scan's candidate at the drawn finder reads as texture on the image axes and on every frame of the sweep.</summary>
    private static async Task AssertSquareFramesDoNotFollow(CameraRenderer.Photograph photograph)
    {
        var luminance = photograph.Luminance;
        int width = photograph.Width, height = photograph.Height;
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var candidates = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var count = FinderPatternFinder.FindCandidatesFullSweep(luminance, width, height, threshold, candidates, grey);
        var (x, y) = photograph.ToPixel(3.5, 3.5);
        var nearest = -1;
        var nearestDistance = float.MaxValue;
        for (var i = 0; i < count; i++)
        {
            var distance = MathF.Sqrt((candidates[i].X - x) * (candidates[i].X - x) + (candidates[i].Y - y) * (candidates[i].Y - y));
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = i;
            }
        }
        await Assert.That(nearest >= 0 && nearestDistance < candidates[nearest].ModuleSize).IsTrue().Because("the scan finds the drawn finder");
        var finder = candidates[nearest];
        FinderAxisEstimator.RefineModuleSize(luminance, width, height, threshold, finder, out var horizontal, out var vertical);
        ConcentricCentroid.TryRefine(luminance, width, height, grey, horizontal, 0f, 0f, vertical, 2f, 9f, 0.75f, ref finder.X, ref finder.Y, out _);
        await Assert.That(FinderAgreementTest.SquareFramesFollow(luminance, width, height, threshold, grey, finder, horizontal, vertical, out _)).IsFalse();
    }
}
