using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;

namespace FeatherQR.Tests;

/// <summary>
/// How many of the 64 modules at a sampled Micro QR grid's finder corner read as the finder and its separator (<see cref="MicroQRImageDecoder.CornerAgreement"/>), and the bound under which a grid's scale and perspective variants are not searched (<see cref="MicroQRImageDecoder.MinCornerAgreeingModules"/>).
/// </summary>
public class MicroQRCornerAgreementTest
{
    [Test]
    [Arguments(MicroQRVersion.M1, MicroQREccLevel.ErrorDetectionOnly, "4109")]
    [Arguments(MicroQRVersion.M2, MicroQREccLevel.L, "AB12")]
    [Arguments(MicroQRVersion.M3, MicroQREccLevel.L, "dEvb1ck")]
    [Arguments(MicroQRVersion.M4, MicroQREccLevel.M, "MICRO 00")]
    public async Task Symbol_ReadsEveryCornerModule(MicroQRVersion version, MicroQREccLevel level, string text)
    {
        var modules = Grid(version, level, text, out var size);

        await Assert.That(MicroQRImageDecoder.CornerAgreement(modules, size)).IsEqualTo(64);
    }

    /// <summary>Each corner module read the other way is one fewer, the finder's, its light ring's and the separator's alike.</summary>
    [Test]
    [Arguments(1)]
    [Arguments(9)]
    [Arguments(40)]
    [Arguments(64)]
    public async Task FlippedCornerModules_EachReadOneFewer(int flipped)
    {
        var modules = Grid(MicroQRVersion.M4, MicroQREccLevel.M, "MICRO 00", out var size);
        FlipCorner(modules, size, flipped);

        await Assert.That(MicroQRImageDecoder.CornerAgreement(modules, size)).IsEqualTo(64 - flipped);
    }

    /// <summary>The modules past the separator are the symbol's own, and count for nothing.</summary>
    [Test]
    public async Task ModulesPastTheSeparator_AreNotCounted()
    {
        var modules = Grid(MicroQRVersion.M4, MicroQREccLevel.M, "MICRO 00", out var size);
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                if (row >= 8 || column >= 8)
                    modules[row * size + column] ^= 1;
            }
        }

        await Assert.That(MicroQRImageDecoder.CornerAgreement(modules, size)).IsEqualTo(64);
    }

    /// <summary>The bound each way: a corner with a quarter of its modules wrong is still searched, and one more wrong is not.</summary>
    [Test]
    [Arguments(16, true)]
    [Arguments(17, false)]
    public async Task Bound_IsThreeQuartersOfTheCorner(int flipped, bool searched)
    {
        var modules = Grid(MicroQRVersion.M2, MicroQREccLevel.L, "AB12", out var size);
        FlipCorner(modules, size, flipped);

        await Assert.That(MicroQRImageDecoder.CornerAgreement(modules, size) >= MicroQRImageDecoder.MinCornerAgreeingModules).IsEqualTo(searched);
    }

    /// <summary>Grids of random modules, as texture samples, at each symbol size: none reaches the bound.</summary>
    [Test]
    [Arguments(11)]
    [Arguments(13)]
    [Arguments(15)]
    [Arguments(17)]
    public async Task RandomGrids_StayUnderTheBound(int size)
    {
        var random = new Random(20261213 + size);
        var modules = new byte[size * size];
        var highest = 0;
        for (var grid = 0; grid < 2000; grid++)
        {
            for (var i = 0; i < modules.Length; i++)
                modules[i] = (byte)random.Next(2);
            highest = Math.Max(highest, MicroQRImageDecoder.CornerAgreement(modules, size));
        }

        await Assert.That(highest).IsLessThan(MicroQRImageDecoder.MinCornerAgreeingModules);
    }

    /// <summary>
    /// The corner sampled alone, as the variants are judged before their grid is sampled, is the corner of the grid sampled whole: on frames turned and scaled at random, affine and projective, on the image and across its edge.
    /// </summary>
    [Test]
    [Arguments(11)]
    [Arguments(13)]
    [Arguments(15)]
    [Arguments(17)]
    public async Task CornerSampledAlone_IsTheGridsCorner(int size)
    {
        const int Width = 96;
        const int Height = 80;
        var random = new Random(20261213 + size);
        var luminance = new byte[Width * Height];
        random.NextBytes(luminance);
        var grid = new byte[size * size];
        var corner = new byte[MicroQRImageDecoder.CornerSide * MicroQRImageDecoder.CornerSide];
        var expected = new byte[corner.Length];
        var differing = 0;
        for (var frame = 0; frame < 500; frame++)
        {
            var angle = random.NextDouble() * 2 * Math.PI;
            var module = 1f + 3f * (float)random.NextDouble();
            float uX = module * (float)Math.Cos(angle), uY = module * (float)Math.Sin(angle), vX = -uY, vY = uX;
            float x = Width * (float)random.NextDouble(), y = Height * (float)random.NextDouble();
            if (frame % 2 == 0)
            {
                float originX = x - 3.5f * (uX + vX), originY = y - 3.5f * (uY + vY);
                MicroQRImageDecoder.SampleGrid(luminance, Width, Height, 128, originX, originY, uX, uY, vX, vY, size, grid);
                MicroQRImageDecoder.SampleGrid(luminance, Width, Height, 128, originX, originY, uX, uY, vX, vY, MicroQRImageDecoder.CornerSide, corner);
            }
            else
            {
                var transform = PerspectiveTransform.FromLocalFrame(3.5f, 3.5f, x, y, uX, uY, vX, vY, 0.24f * ((float)random.NextDouble() - 0.5f) / size, 0.24f * ((float)random.NextDouble() - 0.5f) / size);
                PerspectiveGridSampler.Sample(luminance, Width, Height, 128, transform, size, grid);
                PerspectiveGridSampler.Sample(luminance, Width, Height, 128, transform, MicroQRImageDecoder.CornerSide, corner);
            }
            for (var row = 0; row < MicroQRImageDecoder.CornerSide; row++)
                grid.AsSpan(row * size, MicroQRImageDecoder.CornerSide).CopyTo(expected.AsSpan(row * MicroQRImageDecoder.CornerSide));
            if (!corner.AsSpan().SequenceEqual(expected))
                differing++;
        }

        await Assert.That(differing).IsEqualTo(0);
    }

    private static byte[] Grid(MicroQRVersion version, MicroQREccLevel level, string text, out int size)
    {
        var symbol = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { Version = version, QuietZoneSize = 0 });
        size = symbol.Size;
        var modules = new byte[size * size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
                modules[row * size + column] = symbol[row, column] ? (byte)1 : (byte)0;
        }
        return modules;
    }

    /// <summary>Flips the first <paramref name="count"/> corner modules, taken along the diagonals so that every ring and the separator lose some.</summary>
    private static void FlipCorner(byte[] modules, int size, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var cell = i * 37 % 64;
            modules[cell / 8 * size + cell % 8] ^= 1;
        }
    }
}
