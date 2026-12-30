using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;

namespace FeatherQR.Tests;

/// <summary>
/// The grid computed from a Micro QR symbol's fixed patterns (<see cref="MicroQRImageDecoder.TryComputedGrid"/>): the finder's four outer sides give the plane, and the two timing patterns give the size and the far end.
/// A symbol photographed at a tilt is in perspective, and no frame of the search that follows has that shape.
/// </summary>
public class MicroQRComputedGridTest
{
    private const int QuietZone = 4;

    /// <summary>A photographed symbol reads through the computed grid alone, from a seed frame that is the finder's as drawn.</summary>
    [Test]
    [Arguments("12345", MicroQREccLevel.ErrorDetectionOnly, 6f, 0f, 0f, 0f)]
    [Arguments("HELLO", MicroQREccLevel.L, 6f, 30f, 0f, 20f)]
    [Arguments("HELLO", MicroQREccLevel.L, 6f, 45f, 90f, 200f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, 5f, 45f, 45f, 100f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.M, 6f, 50f, 135f, 310f)]
    [Arguments("MICRO QR M4 TEST", MicroQREccLevel.L, 6f, 50f, 0f, 75f)]
    [Arguments("MICRO QR M4", MicroQREccLevel.Q, 7f, 55f, 60f, 250f)]
    public async Task PhotographedSymbol_ReadsThroughItsComputedGrid(string text, MicroQREccLevel level, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
    {
        var (photograph, data) = Photograph(text, level, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees);

        var status = ComputedGrid(photograph, data.Size, turn: 0, out var decoded, out var outlineFound);

        await Assert.That(outlineFound).IsTrue();
        await Assert.That(status).IsEqualTo(DecodeStatus.Success);
        await Assert.That(decoded).IsEqualTo(text);
    }

    /// <summary>The seed frame may be any of the finder's four turns: the timing patterns say which one is the symbol's.</summary>
    [Test]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    public async Task SeedFrameAtAnyTurn_ReadsTheSameSymbol(int turn)
    {
        var (photograph, data) = Photograph("HELLO WORLD", MicroQREccLevel.L, 6f, 40f, 30f, 15f);

        var status = ComputedGrid(photograph, data.Size, turn, out var decoded, out _);

        await Assert.That(status).IsEqualTo(DecodeStatus.Success);
        await Assert.That(decoded).IsEqualTo("HELLO WORLD");
    }

    /// <summary>
    /// The tilted symbols the image decoder reads: each fails with the computed grid's stage planted out, so the read is that stage's.
    /// </summary>
    [Test]
    [Arguments("HELLO", MicroQREccLevel.L, 6f, 45f, 90f, 200f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.L, 5f, 45f, 45f, 100f)]
    [Arguments("HELLO WORLD", MicroQREccLevel.M, 6f, 50f, 135f, 310f)]
    [Arguments("MICRO QR M4 TEST", MicroQREccLevel.L, 6f, 50f, 0f, 75f)]
    [Arguments("MICRO QR M4", MicroQREccLevel.Q, 7f, 55f, 60f, 250f)]
    // Read only with a side's outliers dropped and its line through four rays or more
    [Arguments("HELLO", MicroQREccLevel.L, 5f, 55f, 90f, 0f)]
    // Read only with a ray a third of a module off its side's line kept
    [Arguments("HELLO WORLD", MicroQREccLevel.M, 7f, 55f, 0f, 75f)]
    // Read only with the timing patterns walked again on the fitted plane
    [Arguments("HELLO WORLD", MicroQREccLevel.M, 4f, 50f, 45f, 200f)]
    public async Task TiltedSymbol_IsRead(string text, MicroQREccLevel level, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
    {
        var (photograph, _) = Photograph(text, level, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees);

        var read = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
        // The corners reported are the drawn ones, to half a module
        ImagePoint[] reported = [info.Corners.TopLeft, info.Corners.TopRight, info.Corners.BottomRight, info.Corners.BottomLeft];
        for (var corner = 0; corner < 4; corner++)
        {
            var (x, y) = photograph.Corners[corner];
            var off = MathF.Sqrt((reported[corner].X - x) * (reported[corner].X - x) + (reported[corner].Y - y) * (reported[corner].Y - y)) / pixelsPerModule;
            await Assert.That(off).IsLessThan(0.5f).Because($"corner {corner}");
        }
        var symbols = SymbolDecoder.DecodeImageSymbols(photograph.Luminance, photograph.Width, photograph.Height);
        await Assert.That(symbols.Length).IsEqualTo(1);
        await Assert.That(symbols[0].Text).IsEqualTo(text);
        // The fast effort reads it too: a grid that reads is not one the effort ends a search at
        await Assert.That(MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var fast, out _, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast })).IsTrue();
        await Assert.That(fast).IsEqualTo(text);
    }

    /// <summary>The finder's corners come out where the photograph drew them, to a third of a module.</summary>
    [Test]
    [Arguments(6f, 0f, 0f, 0f)]
    [Arguments(6f, 30f, 0f, 20f)]
    [Arguments(5f, 45f, 45f, 100f)]
    [Arguments(6f, 50f, 135f, 310f)]
    [Arguments(7f, 55f, 60f, 250f)]
    [Arguments(3f, 20f, 90f, 45f)]
    public async Task FinderCorners_LieOnTheDrawnFinder(float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
    {
        var (photograph, _) = Photograph("HELLO WORLD", MicroQREccLevel.L, pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees);
        var (centreX, centreY, uX, uY, vX, vY) = DrawnFinderFrame(photograph, turn: 0);
        var cornerX = new double[4];
        var cornerY = new double[4];

        var found = FinderCorners(photograph, centreX, centreY, uX, uY, vX, vY, cornerX, cornerY);

        await Assert.That(found).IsTrue();
        var module = Math.Sqrt(uX * uX + uY * uY);
        var drawn = new[] { (0f, 0f), (7f, 0f), (7f, 7f), (0f, 7f) };
        for (var corner = 0; corner < 4; corner++)
        {
            var (x, y) = photograph.ToPixel(drawn[corner].Item1, drawn[corner].Item2);
            var off = Math.Sqrt((cornerX[corner] - x) * (cornerX[corner] - x) + (cornerY[corner] - y) * (cornerY[corner] - y)) / module;
            await Assert.That(off).IsLessThan(0.34).Because($"corner {corner}");
        }
    }

    /// <summary>What the finder's sides cannot be measured on gives no corners, so the decoder's search runs as it did.</summary>
    [Test]
    [Arguments(FinderFault.RingSideMissing)]
    [Arguments(FinderFault.DarkAgainstTheRing)]
    [Arguments(FinderFault.SeedTwiceTheModule)]
    [Arguments(FinderFault.SeedOffTheFinder)]
    public async Task FinderCorners_AreNotFound(FinderFault fault)
    {
        var data = MicroQRCodeGenerator.Create("HELLO WORLD", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        bool IsDark(int row, int column) => fault switch
        {
            // The finder's right side, light: no ray across it starts in a ring
            FinderFault.RingSideMissing when column == 6 && row < 7 => false,
            _ => data[row, column],
        };
        const float pixelsPerModule = 6f;
        var photograph = CameraRenderer.Render(IsDark, data.Size, data.Size, QuietZone, new CameraRenderer.Shot(pixelsPerModule));
        if (fault == FinderFault.DarkAgainstTheRing)
        {
            // Ink over the quiet zone above the finder: the top side has no edge within reach
            for (var y = 0; y < photograph.Height; y++)
            {
                for (var x = 0; x < photograph.Width; x++)
                {
                    if (photograph.ToPixel(0f, 0f).Y > y)
                        photograph.Luminance[y * photograph.Width + x] = (byte)CameraRenderer.Ink;
                }
            }
        }
        var (centreX, centreY, uX, uY, vX, vY) = DrawnFinderFrame(photograph, turn: 0);
        switch (fault)
        {
            case FinderFault.SeedTwiceTheModule:
                (uX, uY, vX, vY) = (uX * 2, uY * 2, vX * 2, vY * 2);
                break;
            case FinderFault.SeedOffTheFinder:
                (centreX, centreY) = (centreX + 9 * uX, centreY + 9 * uY);
                break;
        }

        var found = FinderCorners(photograph, centreX, centreY, uX, uY, vX, vY, new double[4], new double[4]);

        await Assert.That(found).IsFalse();
    }

    public enum FinderFault
    {
        RingSideMissing,
        DarkAgainstTheRing,
        SeedTwiceTheModule,
        SeedOffTheFinder,
    }

    /// <summary>
    /// A timing pattern the walk cannot follow gives no grid: the stage reads nothing and reports the finder's outline found, and the image decoder still reads what its search reads.
    /// </summary>
    [Test]
    [Arguments(TimingFault.RowModuleInverted, true)]
    [Arguments(TimingFault.ColumnModuleInverted, true)]
    [Arguments(TimingFault.RowRunsOnPastTheSymbol, true)]
    [Arguments(TimingFault.RowAndColumnDisagree, true)]
    public async Task TimingPatternNotWalked_GivesNoGrid(TimingFault fault, bool readBySearch)
    {
        const string Text = "HELLO WORLD";
        var data = MicroQRCodeGenerator.Create(Text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        bool IsDark(int row, int column)
        {
            if (row < 0 || column < 0)
                return false;
            if (row >= size || column >= size)
            {
                // The timing row carried on two modules past the symbol's edge: the count ends on a size the column does not give
                return fault == TimingFault.RowRunsOnPastTheSymbol && row == 0 && column == size + 1;
            }
            return fault switch
            {
                TimingFault.RowModuleInverted when row == 0 && column == 9 => !data[row, column],
                TimingFault.ColumnModuleInverted when column == 0 && row == 9 => !data[row, column],
                // The row's last two modules light: the row ends two modules before the column
                TimingFault.RowAndColumnDisagree when row == 0 && column >= size - 2 => false,
                _ => data[row, column],
            };
        }
        var photograph = CameraRenderer.Render((row, column) => IsDark(row - 2, column - 2), size + 4, size + 4, QuietZone - 2, new CameraRenderer.Shot(6f, 20f, 30f, 10f));

        var status = ComputedGrid(photograph, size, turn: 0, out _, out var outlineFound, offset: 2);

        await Assert.That(outlineFound).IsTrue();
        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
        var read = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out _);
        await Assert.That(read).IsEqualTo(readBySearch);
        if (read)
            await Assert.That(decoded).IsEqualTo(Text);
    }

    public enum TimingFault
    {
        RowModuleInverted,
        ColumnModuleInverted,
        RowRunsOnPastTheSymbol,
        RowAndColumnDisagree,
    }

    /// <summary>A grid that samples a symbol whose data does not correct reads nothing, and never another text.</summary>
    [Test]
    [Arguments(0f, 0f)]
    [Arguments(45f, 100f)]
    public async Task DamagedSymbol_IsNotRead(float tiltDegrees, float rollDegrees)
    {
        var data = MicroQRCodeGenerator.Create("HELLO WORLD", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        // Every data module from the ninth row and column on, inverted: far past what the level corrects
        bool IsDark(int row, int column) => data[row, column] != (row >= 9 && column >= 9);
        var photograph = CameraRenderer.Render(IsDark, size, size, QuietZone, new CameraRenderer.Shot(6f, tiltDegrees, 45f, rollDegrees));

        var status = ComputedGrid(photograph, size, turn: 0, out _, out var outlineFound);

        await Assert.That(outlineFound).IsTrue();
        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out _)).IsFalse();
    }

    /// <summary>
    /// "HELLO WORLD" at level L with every data module from the ninth row and column on inverted, far past what the level corrects, and <paramref name="ringDark"/> modules of the finder's light ring drawn dark.
    /// </summary>
    private static CameraRenderer.Photograph Damaged(float pixelsPerModule, float tiltDegrees, float rollDegrees, out int size, int ringDark = 0)
    {
        var data = MicroQRCodeGenerator.Create("HELLO WORLD", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        size = data.Size;
        // The light ring's top row, from its left end
        bool IsDark(int row, int column) => (row == 1 && column >= 1 && column < 1 + ringDark) || data[row, column] != (row >= 9 && column >= 9);
        return CameraRenderer.Render(IsDark, size, size, QuietZone, new CameraRenderer.Shot(pixelsPerModule, tiltDegrees, 45f, rollDegrees));
    }

    private static MicroQRImageDecoder.ConfirmedGrid Confirmed(CameraRenderer.Photograph photograph, int size, bool fast, out DecodeStatus status)
    {
        var (centreX, centreY, uX, uY, vX, vY) = DrawnFinderFrame(photograph, turn: 0);
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        var image = new ImageView(photograph.Luminance, photograph.Width, photograph.Height, threshold, grey, fast);
        var centre = new FinderPattern { X = (float)centreX, Y = (float)centreY, ModuleSize = (float)Math.Sqrt(uX * uX + uY * uY), Count = 1 };
        var best = new SearchResult<MicroQRCodeDecodeInfo>(ReportRule.Furthest, default);
        status = MicroQRImageDecoder.TryComputedGrid(image, centre, (float)uX, (float)uY, (float)vX, (float)vY, new byte[size * size + 64 * 64], new char[64], out _, out _, ref best, out _, out var confirmed);
        return confirmed;
    }

    /// <summary>A computed grid that lies on a symbol whose data does not correct is confirmed at either effort, with the symbol's size, its finder's centre and its format word.</summary>
    [Test]
    [Arguments(0f, 0f)]
    [Arguments(30f, 20f)]
    [Arguments(45f, 100f)]
    public async Task DamagedSymbol_ConfirmsItsGrid(float tiltDegrees, float rollDegrees)
    {
        var photograph = Damaged(6f, tiltDegrees, rollDegrees, out var size);

        var fast = Confirmed(photograph, size, fast: true, out var fastStatus);
        var standard = Confirmed(photograph, size, fast: false, out var standardStatus);

        await Assert.That(fastStatus).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(standardStatus).IsEqualTo(fastStatus);
        await Assert.That(fast.Size).IsEqualTo(size);
        await Assert.That(standard).IsEqualTo(fast);
        await Assert.That(fast.Format).IsEqualTo(new MicroQRKnownFormat(FormatWord("HELLO WORLD"), Transposed: false));
        var (x, y) = photograph.ToPixel(3.5f, 3.5f);
        await Assert.That(Math.Sqrt((fast.X - x) * (fast.X - x) + (fast.Y - y) * (fast.Y - y)) / 6).IsLessThan(0.25).Because("the confirmed centre is the finder's");
    }

    /// <summary>
    /// A confirmed grid knows the format when one reading direction gives a word exactly: transposed for a mirrored symbol, and neither with a bit of the word inverted.
    /// </summary>
    [Test]
    [Arguments(false, false, true)]
    [Arguments(true, false, true)]
    [Arguments(false, true, false)]
    [Arguments(true, true, false)]
    public async Task ConfirmedGrid_KnowsTheFormat_OnlyFromAnExactWord(bool mirrored, bool wordDamaged, bool known)
    {
        var data = MicroQRCodeGenerator.Create("HELLO WORLD", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        bool Drawn(int row, int column) => data[row, column] != ((row >= 9 && column >= 9) || (wordDamaged && row == 8 && column == 3));
        var photograph = CameraRenderer.Render((row, column) => mirrored ? Drawn(column, row) : Drawn(row, column), size, size, QuietZone, new CameraRenderer.Shot(6f, 30f, 45f, 20f));

        var confirmed = Confirmed(photograph, size, fast: false, out _);

        await Assert.That(confirmed.Size).IsEqualTo(size);
        await Assert.That(confirmed.Format).IsEqualTo(known ? new MicroQRKnownFormat(FormatWord("HELLO WORLD"), mirrored) : default);
    }

    /// <summary>
    /// Some format words read in the other direction are three bits from another word of the same size (M3-L masks 1 and 3, M3-M masks 0 and 2, M4-M mask 2 with M4-Q mask 3).
    /// With those three modules inverted, which the format information corrects, the symbol reads another word exactly in the direction it does not lie in. The format is not known then, and the bowed symbol is still read at both efforts.
    /// </summary>
    [Test]
    [Arguments("NQWIBXSZPBW", MicroQREccLevel.L, 0b011000100000000, false)]
    [Arguments("BRQLXXMAO", MicroQREccLevel.M, 0b000000001000110, false)]
    [Arguments("OWCBFFQPDNSMAD", MicroQREccLevel.M, 0b000000110001000, false)]
    [Arguments("XXLEFQUZVS", MicroQREccLevel.Q, 0b000100011000000, false)]
    [Arguments("BRQLXXMAO", MicroQREccLevel.M, 0b000000001000110, true)]
    [Arguments("XXLEFQUZVS", MicroQREccLevel.Q, 0b000100011000000, true)]
    public async Task SymbolReadingAnotherWordTheOtherWay_IsRead(string text, MicroQREccLevel level, int invertedWordBits, bool mirrored)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        // Bits 14 to 7 along row 8 from column 1, bits 6 to 0 up column 8 from row 7
        bool Inverted(int row, int column)
            => (row == 8 && column is >= 1 and <= 8 && (invertedWordBits >> (15 - column) & 1) != 0)
                || (column == 8 && row is >= 1 and <= 7 && (invertedWordBits >> (row - 1) & 1) != 0);
        var modules = new byte[size * size];
        for (var i = 0; i < modules.Length; i++)
            modules[i] = (byte)(data[i / size, i % size] != Inverted(i / size, i % size) ? 1 : 0);
        await Assert.That(MicroQRCodeDecoder.TryDecode(modules, size, out _, out _)).IsTrue().Because("premise: the format information corrects");
        await Assert.That(MicroQRMatrixDecoder.HasExactFormat(modules, new TransposedModules<MatrixModules>(new MatrixModules(size)), size)).IsTrue().Because("premise: the other direction reads a word exactly");
        var photograph = CameraRenderer.Render((row, column) => modules[mirrored ? column * size + row : row * size + column] != 0, size, size, QuietZone, new CameraRenderer.Shot(5f, 30f, 45f, 0f, BowModules: 2f, BlurSigma: 0.5f));

        var confirmed = Confirmed(photograph, size, fast: true, out _);
        var fast = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var fastText, out _, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });
        var standard = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var standardText, out _);

        await Assert.That(confirmed.Size).IsEqualTo(size).Because("premise: the computed grid is confirmed and does not read");
        await Assert.That((fast, fastText)).IsEqualTo((true, text));
        await Assert.That((standard, standardText)).IsEqualTo((true, text));
        await Assert.That(confirmed.Format.IsKnown).IsFalse();
    }

    /// <summary>
    /// A symbol whose timing patterns both lost their last dark module gives a grid two modules short, whose format word names the symbol's size and not the grid's. That grid is not confirmed, and the search reads the symbol at its own size at both efforts.
    /// </summary>
    /// <param name="text">The text, at level L.</param>
    /// <param name="invertedWordBits">Bits of the format word drawn inverted, within its error correction.</param>
    [Test]
    [Arguments("MICRO QR M4 TEST", 0)]
    [Arguments("HELLO WORLD", 0)]
    [Arguments("HELLO", 0)]
    [Arguments("MICRO QR M4 TEST", 0b000000000100000)]
    [Arguments("HELLO WORLD", 0b100000000000100)]
    public async Task SymbolWithShortTimingPatterns_ConfirmsNoGrid_AndIsReadBySearch(string text, int invertedWordBits)
    {
        var data = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        var photograph = CameraRenderer.Render((row, column) => data[row, column] != Inverted(row, column) && !(row == 0 && column == size - 1) && !(column == 0 && row == size - 1), size, size, QuietZone, new CameraRenderer.Shot(6f, RollDegrees: 20f));

        foreach (var effort in (ImageDecodeEffort[])[ImageDecodeEffort.Standard, ImageDecodeEffort.Fast])
        {
            var read = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info, new ImageDecodeOptions { Effort = effort });

            await Assert.That(read).IsTrue().Because($"{effort}: {info.Status}");
            await Assert.That(decoded).IsEqualTo(text);
            await Assert.That(Confirmed(photograph, size, fast: effort == ImageDecodeEffort.Fast, out _).Size).IsEqualTo(0);
        }

        // Bits 14 to 7 along row 8 from column 1, bits 6 to 0 up column 8 from row 7
        bool Inverted(int row, int column)
            => (row == 8 && column is >= 1 and <= 8 && (invertedWordBits >> (15 - column) & 1) != 0)
                || (column == 8 && row is >= 1 and <= 7 && (invertedWordBits >> (row - 1) & 1) != 0);
    }

    /// <summary>
    /// A grid's format names another size when the direction that lies nearer a format word does, and on a tie when either does. Every 15-bit word at every size, against the distance to each of the 32 words both ways.
    /// </summary>
    [Test]
    public async Task FormatNamesAnotherSize_FollowsTheNearerDirection()
    {
        var wrong = new List<string>();
        foreach (var size in (int[])[11, 13, 15, 17])
        {
            var modules = new byte[size * size];
            for (var word = 0; word < 1 << 15; word++)
            {
                var reversed = 0;
                for (var bit = 0; bit < 15; bit++)
                {
                    var dark = word >> bit & 1;
                    reversed |= dark << (14 - bit);
                    // Bits 14 to 7 along row 8 from column 1, bits 6 to 0 up column 8 from row 7
                    modules[bit >= 7 ? 8 * size + 15 - bit : (bit + 1) * size + 8] = (byte)dark;
                }
                var (straightDistance, straightSize) = Nearest(word);
                var (reversedDistance, reversedSize) = Nearest(reversed);
                var nearest = Math.Min(straightDistance, reversedDistance);
                var expected = nearest <= 3 && ((straightDistance == nearest && straightSize != size) || (reversedDistance == nearest && reversedSize != size));
                if (MicroQRMatrixDecoder.FormatNamesAnotherSize(modules, size) != expected)
                    wrong.Add($"{size}:{word:X4}");
            }
        }
        await Assert.That(wrong.Count).IsEqualTo(0).Because(string.Join(' ', wrong.Take(5)));

        static (int Distance, int Size) Nearest(int word)
        {
            var (distance, size) = (16, 0);
            for (var i = 0; i < MicroQRConstants.FormatWordCount; i++)
            {
                var d = System.Numerics.BitOperations.PopCount((uint)(word ^ MicroQRConstants.GetFormatWord(i)));
                // Symbol numbers 0; 1, 2; 3, 4; 5 to 7 are M1 to M4
                if (d < distance)
                    (distance, size) = (d, (i >> 2) switch { 0 => 11, 1 or 2 => 13, 3 or 4 => 15, _ => 17 });
            }
            return (distance, size);
        }
    }

    /// <summary>
    /// With a known format a grid decodes only when it reads that word in that direction, a readable grid included. Any other grid fails its format information and leaves the result as it was.
    /// </summary>
    [Test]
    [Arguments(false, false, true, true)]
    [Arguments(true, true, true, true)]
    [Arguments(false, true, true, false)]
    [Arguments(true, false, true, false)]
    [Arguments(false, false, false, false)]
    [Arguments(true, true, false, false)]
    public async Task GridWithAKnownFormat_ReadsOnlyThatWordInThatDirection(bool mirrored, bool knownTransposed, bool knownWord, bool reads)
    {
        const string Text = "HELLO WORLD";
        var data = MicroQRCodeGenerator.Create(Text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        var modules = new byte[size * size];
        for (var i = 0; i < modules.Length; i++)
            modules[i] = (byte)((mirrored ? data[i % size, i / size] : data[i / size, i % size]) ? 1 : 0);
        // One pixel a module, the symbol filling the image
        var luminance = Array.ConvertAll(modules, module => module != 0 ? (byte)0 : (byte)255);
        // Another mask's word: the lowest bits of a word's index are its mask
        var word = FormatWord(Text);
        var index = Enumerable.Range(0, MicroQRConstants.FormatWordCount).Single(i => MicroQRConstants.GetFormatWord(i) == word);
        var known = new MicroQRKnownFormat(knownWord ? word : MicroQRConstants.GetFormatWord(index ^ 1), knownTransposed);

        var (status, text, corner, kept) = Decode();

        await Assert.That(status).IsEqualTo(reads ? DecodeStatus.Success : DecodeStatus.FormatInformationInvalid);
        await Assert.That(text).IsEqualTo(reads ? Text : string.Empty);
        await Assert.That(kept).IsEqualTo(DecodeStatus.DataUncorrectable);
        // The symbol's top right corner: the grid's bottom left when it reads transposed
        if (reads)
            await Assert.That((corner.X, corner.Y)).IsEqualTo(mirrored ? (0f, size) : (size, 0f));

        (DecodeStatus Status, string Text, ImagePoint TopRight, DecodeStatus Kept) Decode()
        {
            var image = new ImageView(luminance, size, size, 128, default);
            var grid = new MicroQRImageDecoder.BothWays<MicroQRImageDecoder.AffineGrid>(new MicroQRImageDecoder.AffineGrid(0f, 0f, 1f, 0f, 0f, 1f), size, known);
            var best = new SearchResult<MicroQRCodeDecodeInfo>(ReportRule.Furthest, default);
            best.Other(DecodeStatus.DataUncorrectable, 0, default);
            var destination = new char[64];
            var result = grid.Decode(modules, image, destination, out var written, out var info, ref best);
            return (result, new string(destination, 0, written), info.Corners.TopRight, best.Status);
        }
    }

    /// <summary>The symbol's format word at level L, as the generator placed it: along row 8, then up column 8.</summary>
    private static ushort FormatWord(string text)
    {
        var data = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var word = 0;
        for (var column = 1; column <= 8; column++)
            word = word << 1 | (data[8, column] ? 1 : 0);
        for (var row = 7; row >= 1; row--)
            word = word << 1 | (data[row, 8] ? 1 : 0);
        return (ushort)word;
    }

    /// <summary>A grid that reads is not confirmed: the rule is for a grid that does not read.</summary>
    [Test]
    public async Task IntactSymbol_AtTheFastEffort_ConfirmsNoGrid()
    {
        var (photograph, data) = Photograph("HELLO WORLD", MicroQREccLevel.L, 6f, 30f, 0f, 20f);

        var confirmed = Confirmed(photograph, data.Size, fast: true, out var status);

        await Assert.That(status).IsEqualTo(DecodeStatus.Success);
        await Assert.That(confirmed.Size).IsEqualTo(0);
    }

    /// <summary>
    /// A grid is confirmed from <see cref="MicroQRImageDecoder.MinConfirmedModuleLength"/> pixels a module, and at the fast effort from <see cref="MicroQRImageDecoder.MinFastConfirmedModuleLength"/>.
    /// The standard effort keeps the longer length because a confirmed grid's format word narrows its search, and under it that search has read symbols the narrowed one does not.
    /// </summary>
    [Test]
    [Arguments(1.9f, true, false)]
    [Arguments(1.97f, true, false)]
    [Arguments(2f, true, true)]
    [Arguments(2.1f, true, true)]
    [Arguments(2.4f, true, true)]
    [Arguments(4f, true, true)]
    [Arguments(2f, false, false)]
    [Arguments(2.4f, false, false)]
    [Arguments(2.47f, false, false)]
    [Arguments(2.5f, false, true)]
    [Arguments(2.6f, false, true)]
    [Arguments(4f, false, true)]
    public async Task DamagedSymbol_IsConfirmed_OnlyFromTheEffortsModuleLengthUp(float pixelsPerModule, bool fast, bool confirms)
    {
        var photograph = Damaged(pixelsPerModule, 0f, 0f, out var size);

        var confirmed = Confirmed(photograph, size, fast, out var status);

        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(confirmed.Size).IsEqualTo(confirms ? size : 0);
    }

    /// <summary>
    /// A grid whose seed modules are exactly an effort's length is confirmed, and one a float under it is not. The seed is given outright:
    /// the frame measured off a photograph drawn at 2.5 px a module is a few millionths of a pixel longer, so that render does not ask the length itself.
    /// </summary>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task DamagedSymbol_WithSeedModulesOfExactlyTheEffortsLength_IsConfirmed_AndNotAFloatUnderIt(bool fast)
    {
        var length = (float)(fast ? MicroQRImageDecoder.MinFastConfirmedModuleLength : MicroQRImageDecoder.MinConfirmedModuleLength);
        var photograph = Damaged(length, 0f, 0f, out var size);

        var at = ConfirmedFromSeed(photograph, size, fast, length);
        var under = ConfirmedFromSeed(photograph, size, fast, MathF.BitDecrement(length));

        await Assert.That(at.Size).IsEqualTo(size);
        await Assert.That(under.Size).IsEqualTo(0);
    }

    // The grid confirmed from a seed frame along the image axes with modules of exactly this length, at the finder's drawn centre
    private static MicroQRImageDecoder.ConfirmedGrid ConfirmedFromSeed(CameraRenderer.Photograph photograph, int size, bool fast, float length)
    {
        var (centreX, centreY, _, _, _, _) = DrawnFinderFrame(photograph, turn: 0);
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        var image = new ImageView(photograph.Luminance, photograph.Width, photograph.Height, threshold, grey, fast);
        var centre = new FinderPattern { X = (float)centreX, Y = (float)centreY, ModuleSize = length, Count = 1 };
        var best = new SearchResult<MicroQRCodeDecodeInfo>(ReportRule.Furthest, default);
        MicroQRImageDecoder.TryComputedGrid(image, centre, length, 0f, 0f, length, new byte[size * size + 64 * 64], new char[64], out _, out _, ref best, out _, out var confirmed);
        return confirmed;
    }

    /// <summary>
    /// The symbol a review found when the standard effort confirmed grids from 2 px too: an intact M2 symbol turned 75° in light perspective, drawn at 1.98 px a module with hard edges.
    /// Its finder gives seed modules over 2 px, its computed grid passes the tests and does not read, and the search narrowed to that grid's format word does not read it either. The search as it is reads it.
    /// </summary>
    [Test]
    public async Task IntactTurnedSymbol_UnderTheStandardModuleLength_IsReadAtTheStandardEffort()
    {
        const string Text = "123456";
        const int Side = 64;
        var data = MicroQRCodeGenerator.Create(Text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { Version = MicroQRVersion.M2, QuietZoneSize = 0 });
        var pixels = new byte[Side * Side];
        var angle = Math.PI * 75 / 180;
        var cos = Math.Cos(angle) / 1.98;
        var sin = Math.Sin(angle) / 1.98;
        for (var y = 0; y < Side; y++)
        {
            for (var x = 0; x < Side; x++)
            {
                double u = x - 31.5, v = y - 31.5;
                var w = 1 - (u * cos + v * sin) * 0.012;
                u /= w;
                v /= w;
                var column = (int)Math.Floor(u * cos + v * sin + 6.5);
                var row = (int)Math.Floor(-u * sin + v * cos + 6.5);
                var dark = (uint)column < (uint)data.Size && (uint)row < (uint)data.Size && data[row, column];
                pixels[y * Side + x] = dark ? (byte)0 : (byte)255;
            }
        }
        var destination = new char[64];

        var read = MicroQRCodeDecoder.TryDecodeImage(pixels, Side, Side, destination, out var written, out _);

        await Assert.That(read).IsTrue();
        await Assert.That(new string(destination, 0, written)).IsEqualTo(Text);
    }

    /// <summary>
    /// What the fast effort's shorter length gives up: on bowed paper photographed at a tilt, under 2.5 px a module, the computed plane can pass the tests and neither it nor a grid round it read,
    /// while the search reads the symbol. The standard effort does not confirm a grid that short, so its search runs as it did.
    /// </summary>
    [Test]
    public async Task BowedTiltedSymbol_UnderTheStandardModuleLength_IsReadAtTheStandardEffort_AndNotAtTheFastEffort()
    {
        const string Text = "31970675021377";
        var data = MicroQRCodeGenerator.Create(Text, MicroQREccLevel.Q, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0, Version = MicroQRVersion.M4 });
        var photograph = CameraRenderer.Render((row, column) => data[row, column], data.Size, data.Size, 3, new CameraRenderer.Shot(2.496f, 33.7f, 269.1f, 31.6f, BowModules: 1.08f, BlurSigma: 0.14f));
        var destination = new char[64];

        var standard = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, destination, out var written, out _);
        var text = new string(destination, 0, written);
        var fast = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, destination, out _, out var fastInfo, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });

        await Assert.That(standard).IsTrue();
        await Assert.That(text).IsEqualTo(Text);
        await Assert.That(fast).IsFalse();
        await Assert.That(fastInfo.Status).IsEqualTo(DecodeStatus.DataUncorrectable);
    }

    /// <summary>
    /// Why the module length is no lower: an intact symbol scaled up bilinearly to under two pixels a module can give a computed grid that passes the other tests and does not read,
    /// and the search that goes on reads it. These read at the fast effort, and did not with a grid confirmed from 1.5 px.
    /// </summary>
    [Test]
    [Arguments("Z6hmMguv", MicroQRVersion.M3, MicroQREccLevel.L, 1.53f)]
    [Arguments("3067", MicroQRVersion.M1, MicroQREccLevel.ErrorDetectionOnly, 1.66f)]
    public async Task IntactSymbol_UnderTheConfirmedModuleLength_ReadsAtTheFastEffort(string text, MicroQRVersion version, MicroQREccLevel level, float pixelsPerModule)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 2, Version = version });
        var (luminance, width, height) = BilinearUpscaleRenderer.Render((row, column) => data[row, column], data.Size, data.Size, pixelsPerModule);
        var destination = new char[64];

        var read = MicroQRCodeDecoder.TryDecodeImage(luminance, width, height, destination, out var written, out _, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });

        await Assert.That(read).IsTrue();
        await Assert.That(new string(destination, 0, written)).IsEqualTo(text);
    }

    /// <summary>A grid is confirmed with <see cref="MicroQRImageDecoder.MinConfirmedCornerAgreement"/> of its finder corner's 64 modules reading as a finder's, and not with one fewer.</summary>
    [Test]
    [Arguments(4, true)]
    [Arguments(5, false)]
    public async Task DamagedSymbol_IsConfirmed_OnlyWithItsFinderCornerRead(int ringDark, bool confirms)
    {
        var photograph = Damaged(6f, 0f, 0f, out var size, ringDark);

        var confirmed = Confirmed(photograph, size, fast: true, out var status);

        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(confirmed.Size).IsEqualTo(confirms ? size : 0);
    }

    /// <summary>
    /// A grid is confirmed only with every boundary and edge of its timing patterns within <see cref="MicroQRImageDecoder.MaxConfirmedTimingOffset"/> of a module of it.
    /// On paper bowed by three modules the computed plane leaves the timing patterns by more, and the search that goes on can read what the plane cannot.
    /// </summary>
    [Test]
    [Arguments(2f, true)]
    [Arguments(3f, false)]
    public async Task BowedSymbol_IsConfirmed_OnlyWithItsTimingPatternsOnTheGrid(float bowModules, bool confirms)
    {
        var data = MicroQRCodeGenerator.Create("HELLO WORLD", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var photograph = CameraRenderer.Render((row, column) => data[row, column], data.Size, data.Size, QuietZone, new CameraRenderer.Shot(4f, 30f, 45f, 0f, BowModules: bowModules, BlurSigma: 0.5f));

        var confirmed = Confirmed(photograph, data.Size, fast: true, out var status);

        await Assert.That(status).IsNotEqualTo(DecodeStatus.Success).Because("premise: the bowed symbol does not read through a plane");
        await Assert.That(confirmed.Size).IsEqualTo(confirms ? data.Size : 0);
    }

    /// <summary>
    /// The fast effort's search ends with the scale and perspective variants of the confirmed grid, not at the grid: paper bowed by two modules leaves the computed plane a grid that does not read,
    /// and a variant of it reads.
    /// </summary>
    [Test]
    [Arguments("HELLO WORLD", 5f, 0f)]
    [Arguments("MICRO QR M4 TEST", 5f, 75f)]
    public async Task BowedSymbol_AtTheFastEffort_ReadsThroughAGridAroundItsConfirmedGrid(string text, float pixelsPerModule, float rollDegrees)
    {
        var data = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var photograph = CameraRenderer.Render((row, column) => data[row, column], data.Size, data.Size, QuietZone, new CameraRenderer.Shot(pixelsPerModule, 30f, 45f, rollDegrees, BowModules: 2f, BlurSigma: 0.5f));
        await Assert.That(Confirmed(photograph, data.Size, fast: true, out _).Size).IsEqualTo(data.Size).Because("premise: the computed grid is confirmed and does not read");

        var read = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
    }

    /// <summary>
    /// The standard effort's search ends with the variants of the confirmed grid: a bowed symbol that no grid of the search reads is read through one of them.
    /// </summary>
    [Test]
    [Arguments("HELLO", 5f, 20f, 2f)]
    [Arguments("HELLO WORLD", 5f, 0f, 2f)]
    [Arguments("HELLO WORLD", 4f, 0f, 1.5f)]
    public async Task BowedSymbol_AtTheStandardEffort_ReadsThroughAGridAroundItsConfirmedGrid(string text, float pixelsPerModule, float rollDegrees, float bowModules)
    {
        var data = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var photograph = CameraRenderer.Render((row, column) => data[row, column], data.Size, data.Size, QuietZone, new CameraRenderer.Shot(pixelsPerModule, 30f, 45f, rollDegrees, BowModules: bowModules, BlurSigma: 0.5f));

        var read = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
    }

    /// <summary>
    /// The standard effort's search takes the symbol's format word and reading direction from a confirmed grid, and spends its attempts on grids that read that word.
    /// These symbols, damaged past their level, read only through a frame that the search does not reach when it spends attempts on every grid that reads a format word, and the fast effort does not read them.
    /// </summary>
    [Test]
    [Arguments("HELLO", 4f, 0f, 2, 4)]
    [Arguments("HELLO", 4f, 20f, 2, 3)]
    [Arguments("HELLO WORLD", 5f, 0f, 3, 4)]
    [Arguments("HELLO WORLD", 5f, 20f, 3, 5)]
    public async Task DamagedSymbol_AtTheStandardEffort_IsSearchedOnlyThroughItsFormatWord(string text, float pixelsPerModule, float rollDegrees, int inverted, int seed)
    {
        var (drawn, size) = Inverted(text, inverted, seed);
        var photograph = CameraRenderer.Render((row, column) => drawn[row * size + column] != 0, size, size, QuietZone, new CameraRenderer.Shot(pixelsPerModule, 0f, 45f, rollDegrees, BlurSigma: 0.5f));

        var read = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var decoded, out var info);
        var fast = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out _, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });

        await Assert.That(read).IsTrue().Because($"{info.Status}");
        await Assert.That(decoded).IsEqualTo(text);
        await Assert.That(fast).IsFalse().Because("premise: no grid around the confirmed one reads the symbol");
    }

    /// <summary>A symbol at level L with <paramref name="count"/> modules inverted, none in the finder's corner or the timing patterns.</summary>
    private static (byte[] Modules, int Size) Inverted(string text, int count, int seed)
    {
        var data = MicroQRCodeGenerator.Create(text, MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var size = data.Size;
        var random = new Random(seed);
        var flip = new bool[size * size];
        for (var n = 0; n < count;)
        {
            int r = random.Next(size), c = random.Next(size);
            if ((r < 9 && c < 9) || r == 0 || c == 0 || flip[r * size + c])
                continue;
            flip[r * size + c] = true;
            n++;
        }
        var drawn = new byte[size * size];
        for (var i = 0; i < drawn.Length; i++)
            drawn[i] = (byte)(data[i / size, i % size] != flip[i] ? 1 : 0);
        return (drawn, size);
    }

    /// <summary>
    /// What the fast effort gives up: a symbol with more modules inverted than its level corrects, which the standard effort's search reads through a grid a fraction of a module off the symbol.
    /// At the fast effort the confirmed grid ends the search, and the symbol is not read.
    /// </summary>
    [Test]
    public async Task SymbolDamagedPastItsLevel_ReadByTheSearch_IsNotReadAtTheFastEffort()
    {
        var (drawn, size) = Inverted("HELLO WORLD", 3, seed: 3);
        await Assert.That(MicroQRCodeDecoder.TryDecode(drawn, size, out _, out _)).IsFalse().Because("premise: the symbol as drawn does not correct");
        var photograph = CameraRenderer.Render((row, column) => drawn[row * size + column] != 0, size, size, QuietZone, new CameraRenderer.Shot(4f, 0f, 45f, 0f, BlurSigma: 0.5f));

        var standard = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out var text, out _);
        var fast = MicroQRCodeDecoder.TryDecodeImage(photograph.Luminance, photograph.Width, photograph.Height, out _, out var fastInfo, new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast });

        await Assert.That(standard).IsTrue();
        await Assert.That(text).IsEqualTo("HELLO WORLD");
        await Assert.That(fast).IsFalse();
        await Assert.That(fastInfo.Status).IsEqualTo(DecodeStatus.DataUncorrectable);
    }

    /// <summary>
    /// The read of every symbology gives the effort to Micro QR's decode: the symbol <see cref="SymbolDamagedPastItsLevel_ReadByTheSearch_IsNotReadAtTheFastEffort"/> draws is read at the standard effort and not at the fast one, by each of its entries.
    /// </summary>
    [Test]
    public async Task SymbolDamagedPastItsLevel_ReadByTheSearch_IsNotReadByTheReadOfEverySymbologyAtTheFastEffort()
    {
        var (drawn, size) = Inverted("HELLO WORLD", 3, seed: 3);
        var photograph = CameraRenderer.Render((row, column) => drawn[row * size + column] != 0, size, size, QuietZone, new CameraRenderer.Shot(4f, 0f, 45f, 0f, BlurSigma: 0.5f));
        var (luminance, width, height) = (photograph.Luminance, photograph.Width, photograph.Height);
        var fast = new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast };

        var standard = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
        await Assert.That(standard.Length).IsEqualTo(1);
        await Assert.That(standard[0].Symbology).IsEqualTo(Symbology.MicroQR);
        await Assert.That(standard[0].Text).IsEqualTo("HELLO WORLD");
        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, width, height, new SymbolDecodeResult[2])).IsEqualTo(1);
        await Assert.That(SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height).Length).IsEqualTo(1);
        await Assert.That(SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, new SymbolDecodeBytesResult[2])).IsEqualTo(1);

        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, width, height, fast).Length).IsEqualTo(0);
        await Assert.That(SymbolDecoder.DecodeImageSymbols(luminance, width, height, new SymbolDecodeResult[2], fast)).IsEqualTo(0);
        await Assert.That(SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, fast).Length).IsEqualTo(0);
        await Assert.That(SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, new SymbolDecodeBytesResult[2], fast)).IsEqualTo(0);
    }

    /// <summary>A plane through four points is exact, and fitted to more it stays within their scatter.</summary>
    [Test]
    public async Task FitPlane_ThroughFourPoints_MapsThemExactly()
    {
        double[] sourceX = [0, 7, 7, 0];
        double[] sourceY = [0, 0, 7, 7];
        double[] targetX = [1000, 1042, 1050, 995];
        double[] targetY = [2000, 2004, 2040, 2046];
        var plane = new double[8];

        var fitted = MicroQRImageDecoder.TryFitPlane(sourceX, sourceY, targetX, targetY, 4, 1020, 2020, 6, plane);

        await Assert.That(fitted).IsTrue();
        for (var i = 0; i < 4; i++)
        {
            MicroQRImageDecoder.MapPlane(plane, sourceX[i], sourceY[i], out var x, out var y);
            await Assert.That(Math.Abs(x - targetX[i])).IsLessThan(1e-6);
            await Assert.That(Math.Abs(y - targetY[i])).IsLessThan(1e-6);
        }
    }

    /// <summary>Points that fix no plane are refused: all on one line, or not a number.</summary>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task FitPlane_WithoutAPlane_Fails(bool notANumber)
    {
        double[] sourceX = [0, 1, 2, 3];
        double[] sourceY = notANumber ? [0, 0, 7, 7] : [0, 1, 2, 3];
        double[] targetX = [10, 20, 30, notANumber ? double.NaN : 40];
        double[] targetY = [10, 20, 30, 40];

        var fitted = MicroQRImageDecoder.TryFitPlane(sourceX, sourceY, targetX, targetY, 4, 20, 20, 6, new double[8]);

        await Assert.That(fitted).IsFalse();
    }

    private static (CameraRenderer.Photograph Photograph, MicroQRCodeData Data) Photograph(string text, MicroQREccLevel level, float pixelsPerModule, float tiltDegrees, float tiltAxisDegrees, float rollDegrees)
    {
        var data = MicroQRCodeGenerator.Create(text, level, new MicroQRCodeGeneratorOptions { QuietZoneSize = 0 });
        var photograph = CameraRenderer.Render((row, column) => data[row, column], data.Size, data.Size, QuietZone, new CameraRenderer.Shot(pixelsPerModule, tiltDegrees, tiltAxisDegrees, rollDegrees, BlurSigma: 0.5f));
        return (photograph, data);
    }

    /// <summary>
    /// A seed frame taken from the drawing: the finder's centre and one module along each of its axes there, turned by quarter turns.
    /// It is the finder's frame at its centre only. The photograph's perspective is left for the finder's sides to measure.
    /// </summary>
    private static (double CentreX, double CentreY, double UX, double UY, double VX, double VY) DrawnFinderFrame(CameraRenderer.Photograph photograph, int turn, int offset = 0)
    {
        var (cx, cy) = photograph.ToPixel(offset + 3.5f, offset + 3.5f);
        var (ax, ay) = photograph.ToPixel(offset + 4.5f, offset + 3.5f);
        var (bx, by) = photograph.ToPixel(offset + 3.5f, offset + 4.5f);
        double uX = ax - cx, uY = ay - cy, vX = bx - cx, vY = by - cy;
        for (var i = 0; i < turn; i++)
            (uX, uY, vX, vY) = (vX, vY, -uX, -uY);
        return (cx, cy, uX, uY, vX, vY);
    }

    private static bool FinderCorners(CameraRenderer.Photograph photograph, double centreX, double centreY, double uX, double uY, double vX, double vY, double[] cornerX, double[] cornerY)
    {
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        var image = new ImageView(photograph.Luminance, photograph.Width, photograph.Height, threshold, grey);
        return MicroQRImageDecoder.TryFinderCorners(image, centreX, centreY, uX, uY, vX, vY, Math.Sqrt(uX * uX + uY * uY), Math.Sqrt(vX * vX + vY * vY), cornerX, cornerY);
    }

    private static DecodeStatus ComputedGrid(CameraRenderer.Photograph photograph, int size, int turn, out string decoded, out bool outlineFound, int offset = 0)
    {
        var (centreX, centreY, uX, uY, vX, vY) = DrawnFinderFrame(photograph, turn, offset);
        var threshold = Binarizer.ComputeOtsuThreshold(photograph.Luminance, out var grey);
        var image = new ImageView(photograph.Luminance, photograph.Width, photograph.Height, threshold, grey);
        var centre = new FinderPattern { X = (float)centreX, Y = (float)centreY, ModuleSize = (float)Math.Sqrt(uX * uX + uY * uY), Count = 1 };
        var best = new SearchResult<MicroQRCodeDecodeInfo>(ReportRule.Furthest, default);
        var destination = new char[64];
        var status = MicroQRImageDecoder.TryComputedGrid(image, centre, (float)uX, (float)uY, (float)vX, (float)vY, new byte[size * size + 64 * 64], destination, out var written, out _, ref best, out outlineFound, out _);
        decoded = status == DecodeStatus.Success ? new string(destination, 0, written) : string.Empty;
        return status;
    }
}
