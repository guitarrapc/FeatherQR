using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The pixel counts an image decode takes. The scans step an <see cref="int"/> offset by 8, 16, 32 or 64 pixels until it passes the last
/// block, so the count leaves 64 for the last step.
/// </summary>
public class ImageDimensionsTest
{
    [Test]
    [Arguments(1, 1, 1)]
    [Arguments(4_032, 3_024, 12_192_768)]
    [Arguments(46_340, 46_340, 2_147_395_600)]
    [Arguments(1, 2_147_483_583, 2_147_483_583)]
    [Arguments(2_147_483_583, 1, 2_147_483_583)]
    public async Task PixelCount_LeavingRoomForTheLastStep_IsTaken(int width, int height, int expected)
    {
        await Assert.That(ImageDimensions.TryGetPixelCount(width, height, out var pixelCount)).IsTrue();
        await Assert.That(pixelCount).IsEqualTo(expected);
    }

    [Test]
    [Arguments(1, 2_147_483_584)] // the fewest pixels whose last 64-pixel step wraps
    [Arguments(2_147_483_584, 1)]
    [Arguments(65_528, 32_772)] // 2,147,483,616 pixels, the fewest whose last 32-pixel step wraps
    [Arguments(43_688, 49_155)] // 2,147,483,640 pixels, the fewest whose last 8-pixel step wraps
    [Arguments(1, int.MaxValue)]
    [Arguments(65_536, 65_536)]
    [Arguments(int.MaxValue, int.MaxValue)]
    [Arguments(0, 1)]
    [Arguments(1, 0)]
    [Arguments(-1, -1)]
    public async Task PixelCount_WithoutThatRoomOrNotPositive_IsRefused(int width, int height)
    {
        await Assert.That(ImageDimensions.TryGetPixelCount(width, height, out var pixelCount)).IsFalse();
        await Assert.That(pixelCount).IsEqualTo(0);
    }
}
