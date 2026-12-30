using System.Runtime.Intrinsics;
using FeatherQR.Internals.ImageDecoders;

namespace FeatherQR.Tests;

/// <summary>
/// The sums the centre of a concentric pattern is computed from (<see cref="ConcentricCentroid.SumRow"/>) against their definition, a pixel at a time, on every tier.
/// </summary>
/// <remarks>A sum off by one moves the centre in its last digits, and with it every sampling point of the grids that start from it.</remarks>
public class ConcentricCentroidParityTest
{
    /// <summary>The tier the library takes, beside the ones called directly: 0 scalar and 128.</summary>
    private const int Dispatch = -1;

    /// <summary>Every remainder of a vector step after none to three of them, and rows of a window on large modules.</summary>
    private static readonly int[] Lengths = [.. Enumerable.Range(0, 68), 255, 256, 257, 1000, 3000];

    /// <summary>
    /// Light and dark levels. The first line holds levels a read can reach, from the most apart to the least, 32 (<see cref="GreyLevels"/> is off under it).
    /// The second holds closer ones no read reaches, for the sums alone.
    /// </summary>
    private static readonly (int Light, int Dark)[] Levels =
    [
        (255, 0), (240, 20), (200, 100), (129, 1), (128, 96),
        (90, 60), (128, 127), (255, 254), (1, 0),
    ];

    [Test]
    [Arguments(Dispatch)]
    [Arguments(0)]
    [Arguments(128)]
    public async Task SumRow_MatchesTheDefinition(int tier)
    {
        if (tier == 128 && !Vector128.IsHardwareAccelerated)
        {
            Skip.Test("Vector128 not accelerated on this machine");
            return;
        }

        var random = new Random(20261230);
        var mismatches = new List<string>();
        foreach (var length in Lengths)
        {
            foreach (var (light, dark) in Levels)
            {
                foreach (var fill in new[] { "random", "near the levels", "all dark", "all light" })
                {
                    // The row sits inside a longer one of dark pixels, so a pixel read past either end adds to the sums
                    var padded = new byte[length + 64];
                    var row = padded.AsSpan(32, length);
                    for (var i = 0; i < length; i++)
                    {
                        row[i] = fill switch
                        {
                            "random" => (byte)random.Next(256),
                            "near the levels" => (byte)Math.Clamp((random.Next(2) == 0 ? light : dark) + random.Next(-2, 3), 0, 255),
                            "all dark" => 0,
                            _ => 255,
                        };
                    }

                    var (weight, moment) = Definition(row, light, light - dark);
                    int gotWeight, gotMoment;
                    switch (tier)
                    {
                        case 0:
                            ConcentricCentroid.SumRowScalar(row, light, light - dark, out gotWeight, out gotMoment);
                            break;
                        case 128:
                            ConcentricCentroid.SumRowVector128(row, light, light - dark, out gotWeight, out gotMoment);
                            break;
                        default:
                            ConcentricCentroid.SumRow(row, light, light - dark, out gotWeight, out gotMoment);
                            break;
                    }
                    if (gotWeight != weight || gotMoment != moment)
                        mismatches.Add($"{length} pixels, {light}/{dark}, {fill}: ({gotWeight}, {gotMoment}) for ({weight}, {moment})");
                }
            }
        }

        await Assert.That(mismatches).IsEmpty().Because(string.Join("; ", mismatches.Take(5)));
    }

    private static (int Weight, int Moment) Definition(ReadOnlySpan<byte> row, int light, int range)
    {
        int weight = 0, moment = 0;
        for (var i = 0; i < row.Length; i++)
        {
            var darkness = Math.Clamp(light - row[i], 0, range);
            weight += darkness;
            moment += darkness * i;
        }
        return (weight, moment);
    }
}
