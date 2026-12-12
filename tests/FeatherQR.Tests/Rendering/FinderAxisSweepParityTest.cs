using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The vector angular sweep held to the scalar walk it stands for, bit for bit: the sizes it measures, and the frames the finder search gets from them.
/// A frame is the start of every read of a lone finder, and a last-digit difference in one moves sampling points, so nearly the same is not enough.
/// </summary>
/// <remarks>
/// The reference is <see cref="FinderAxisReference"/>. Rays that could leave the image take the scalar walk, so finders at the edges are in every scene.
/// </remarks>
public class FinderAxisSweepParityTest
{
    private const int Scenes = 60;

    [Test]
    public async Task Sweep_MeasuresEachDirectionAsTheScalarWalk()
    {
        string? first = null;
        int inside = 0, clipped = 0, measured = 0;
        var u = new float[FinderAxisEstimator.SweepDirections];
        var v = new float[FinderAxisEstimator.SweepDirections];
        foreach (var (image, width, height, threshold, finder, label) in FinderAxisReference.Finders(Scenes))
        {
            var maxRunLength = 8f * finder.ModuleSize;
            FinderAxisEstimator.Sweep(image, width, height, threshold, finder.X, finder.Y, maxRunLength, u, v);
            var (expectedU, expectedV) = FinderAxisReference.Sweep(image, width, height, threshold, finder, maxRunLength);
            for (var degrees = 0; degrees < u.Length; degrees++)
            {
                if (!FinderAxisReference.Same(u[degrees], expectedU[degrees]) || !FinderAxisReference.Same(v[degrees], expectedV[degrees]))
                    first ??= $"{label}, {degrees} degrees: ({u[degrees]}, {v[degrees]}), expected ({expectedU[degrees]}, {expectedV[degrees]})";
                if (!float.IsNaN(expectedU[degrees]))
                    measured++;
            }
            if (FinderAxisEstimator.RaysStayInside(image.Length, width, height, finder.X, finder.Y, maxRunLength))
                inside++;
            else
                clipped++;
        }

        await Assert.That(first).IsNull();
        await Assert.That(inside).IsGreaterThan(1_000);
        await Assert.That(clipped).IsGreaterThan(1_000);
        await Assert.That(measured).IsGreaterThan(100_000);
    }

    [Test]
    public async Task FindOrientationCandidates_ReturnsTheReferencesFrames()
    {
        string? first = null;
        int finders = 0, frames = 0;
        var actual = new OrientationCandidate[FinderAxisEstimator.MaxOrientationCandidates];
        foreach (var (image, width, height, threshold, finder, label) in FinderAxisReference.Finders(Scenes))
        {
            var count = FinderAxisEstimator.FindOrientationCandidates(image, width, height, threshold, finder, actual);
            if (FinderAxisReference.FrameMismatch(actual.AsSpan(0, count), FinderAxisReference.Frames(image, width, height, threshold, finder)) is { } mismatch)
                first ??= $"{label}, {mismatch}";
            finders++;
            frames += count;
        }

        await Assert.That(first).IsNull();
        await Assert.That(finders).IsGreaterThan(3_000);
        await Assert.That(frames).IsGreaterThan(10_000);
    }

    /// <summary>The bounds that let a sweep go without a check a step: a ray may end in the image's first or last pixel column or row, and no nearer to leaving it.</summary>
    [Test]
    [Arguments(20f, 20f, 18f, true)]
    [Arguments(20f, 20f, 19f, true)]
    [Arguments(20f, 20f, 19.5f, false)]
    [Arguments(18.5f, 20f, 18f, false)]
    [Arguments(20f, 18.5f, 18f, false)]
    [Arguments(22f, 20f, 18f, false)]
    [Arguments(20f, 22f, 18f, false)]
    [Arguments(float.NaN, 20f, 18f, false)]
    [Arguments(20f, float.NaN, 18f, false)]
    [Arguments(20f, 20f, float.NaN, false)]
    [Arguments(20f, 20f, float.PositiveInfinity, false)]
    public async Task RaysStayInside_LeavesAPixelToEveryEdge(float x, float y, float reach, bool expected)
    {
        // 41 pixels a side: centre 20, and the last pixel at 40
        await Assert.That(FinderAxisEstimator.RaysStayInside(41 * 41, 41, 41, x, y, reach)).IsEqualTo(expected);
        // A buffer shorter than the image has rows to fall off
        await Assert.That(FinderAxisEstimator.RaysStayInside(41 * 41 - 1, 41, 41, x, y, reach)).IsFalse();
    }
}
