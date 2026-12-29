using FeatherQR.Internals.ImageDecoders;
using FeatherQR.Internals.MicroQR;
using FeatherQR.Internals.StandardQR;

namespace FeatherQR.Tests;

/// <summary>
/// <see cref="ImageDecodeOptions"/>: the default is the standard effort, and the fast effort leaves out Standard QR's scan of the rows the strided scan skipped and its dim-region rule, keeping every pass.
/// Micro QR and rMQR run the same passes at either effort, and at the fast one end a candidate at a grid that is the symbol's and does not read, which their own tests hold (<see cref="MicroQRComputedGridTest"/>, <see cref="RmQRConfirmedGridTest"/>).
/// The read of every symbology reads Standard QR at the standard effort at either effort, and gives Micro QR and rMQR the caller's.
/// </summary>
public class ImageDecodeOptionsTest
{
    internal static readonly ImageDecodeOptions Fast = new() { Effort = ImageDecodeEffort.Fast };

    [Test]
    public async Task Default_IsTheStandardEffort()
    {
        await Assert.That(ImageDecodeOptions.Default).IsEqualTo(default(ImageDecodeOptions));
        await Assert.That(ImageDecodeOptions.Default.Effort).IsEqualTo(ImageDecodeEffort.Standard);
        await Assert.That(Fast).IsNotEqualTo(ImageDecodeOptions.Default);
        await Assert.That(Fast with { Effort = ImageDecodeEffort.Standard }).IsEqualTo(ImageDecodeOptions.Default);
    }

    [Test]
    [Arguments(-1)]
    [Arguments(2)]
    public async Task Effort_Undefined_Throws(int effort)
    {
        await Assert.That(() => new ImageDecodeOptions { Effort = (ImageDecodeEffort)effort }).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>
    /// A bare <c>default</c> or <c>new()</c> as the fourth argument of an image decode is the options, also with an argument after it.
    /// The suite compiles at C# 14. C# 12 and older ignore overload priority, so there one with nothing after it takes the form with a destination.
    /// The results are taken as <c>object</c>, so a call bound to the form with a destination shows as an int.
    /// Only <c>destination:</c> by name passes an empty room.
    /// </summary>
    [Test]
    public async Task EveryImageDecode_ADefaultOrTargetTypedFourthArgument_IsTheOptions()
    {
        var scene = StandardQRClearLabel();
        var (luminance, width, height) = (scene.Luminance, scene.Width, scene.Height);
        var token = CancellationToken.None;

        (string Call, object Result)[] options =
        [
            ("QR default", QRCodeDecoder.DecodeImageSymbols(luminance, width, height, default)),
            ("QR new()", QRCodeDecoder.DecodeImageSymbols(luminance, width, height, new())),
            ("QR default, token", QRCodeDecoder.DecodeImageSymbols(luminance, width, height, default, cancellationToken: token)),
            ("QR default, default", QRCodeDecoder.DecodeImageSymbols(luminance, width, height, default, default)),
            ("QR bytes default", QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default)),
            ("QR bytes new()", QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new())),
            ("QR bytes default, token", QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, cancellationToken: token)),
            ("QR bytes default, default", QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, default)),
            ("Micro QR default", MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height, default)),
            ("Micro QR new()", MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height, new())),
            ("Micro QR default, token", MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height, default, cancellationToken: token)),
            ("Micro QR default, default", MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height, default, default)),
            ("Micro QR bytes default", MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default)),
            ("Micro QR bytes new()", MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new())),
            ("Micro QR bytes default, token", MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, cancellationToken: token)),
            ("Micro QR bytes default, default", MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, default)),
            ("rMQR default", RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height, default)),
            ("rMQR new()", RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height, new())),
            ("rMQR default, token", RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height, default, cancellationToken: token)),
            ("rMQR default, default", RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height, default, default)),
            ("rMQR bytes default", RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default)),
            ("rMQR bytes new()", RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new())),
            ("rMQR bytes default, token", RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, cancellationToken: token)),
            ("rMQR bytes default, default", RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, default)),
            ("every default", SymbolDecoder.DecodeImageSymbols(luminance, width, height, default)),
            ("every new()", SymbolDecoder.DecodeImageSymbols(luminance, width, height, new())),
            ("every default, token", SymbolDecoder.DecodeImageSymbols(luminance, width, height, default, cancellationToken: token)),
            ("every default, default", SymbolDecoder.DecodeImageSymbols(luminance, width, height, default, default)),
            ("every bytes default", SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, default)),
            ("every bytes new()", SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, new())),
            ("every bytes default, token", SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, cancellationToken: token)),
            ("every bytes default, default", SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, default, default)),
        ];
        foreach (var (call, result) in options)
            await Assert.That(result is Array).IsTrue().Because($"{call} must read into an array");
        await Assert.That(((QRCodeDecodeResult[])options[0].Result).Length).IsEqualTo(1).Because("the options form read the label");

        (string Call, object Result)[] emptyRooms =
        [
            ("QR", QRCodeDecoder.DecodeImageSymbols(luminance, width, height, destination: default, cancellationToken: token)),
            ("QR bytes", QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, destination: default, cancellationToken: token)),
            ("Micro QR", MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height, destination: default, cancellationToken: token)),
            ("Micro QR bytes", MicroQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, destination: default, cancellationToken: token)),
            ("rMQR", RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height, destination: default, cancellationToken: token)),
            ("rMQR bytes", RmQRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, destination: default, cancellationToken: token)),
            ("every", SymbolDecoder.DecodeImageSymbols(luminance, width, height, destination: default, cancellationToken: token)),
            ("every bytes", SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, destination: default, cancellationToken: token)),
        ];
        foreach (var (call, result) in emptyRooms)
            await Assert.That(result).IsEqualTo((object)0).Because($"{call} with destination: named writes nothing into the empty room");
    }

    /// <summary>A Standard QR label in the dim part of a photograph (<see cref="DimRegionDecodeTest"/>), which only the dim-region rule reads.</summary>
    internal static DimRegionDecodeTest.Scene StandardQRDimLabel()
    {
        var qr = QRCodeGenerator.Create(DimRegionDecodeTest.Content, QREccLevel.M, new QRCodeGeneratorOptions { Version = 3 });
        return DimRegionDecodeTest.Render((row, column) => qr[row, column], qr.Size, 4f, 0f);
    }

    /// <summary>
    /// Every core Standard QR entry that reads an image takes the effort: each reads the dim label at the standard effort and leaves it at the fast one.
    /// The read of every symbology reads Standard QR at the standard effort at either effort, so its entries read the label at both.
    /// </summary>
    [Test]
    public async Task StandardQR_DimLabel_OnlyTheQRCodeEntriesLeaveItAtFast()
    {
        var scene = StandardQRDimLabel();

        await Assert.That(ReadsOfEveryEntry(scene, ImageDecodeOptions.Default)).IsEquivalentTo(Enumerable.Repeat(1, 12), TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(ReadsOfEveryEntry(scene, Fast)).IsEquivalentTo([.. Enumerable.Repeat(0, 8), .. Enumerable.Repeat(1, 4)], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>A Standard QR label, black on white at whole-pixel modules.</summary>
    internal static DimRegionDecodeTest.Scene StandardQRClearLabel()
    {
        var qr = QRCodeGenerator.Create(DimRegionDecodeTest.Content, QREccLevel.M, new QRCodeGeneratorOptions { Version = 3 });
        const int pixelsPerModule = 4;
        var side = qr.Size * pixelsPerModule;
        var luminance = new byte[side * side];
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
                luminance[y * side + x] = qr[y / pixelsPerModule, x / pixelsPerModule] ? (byte)0 : (byte)255;
        }
        return new DimRegionDecodeTest.Scene(luminance, side, side, []);
    }

    /// <summary>A clear label reads before any stage the fast effort leaves out, so every entry reads it at both efforts.</summary>
    [Test]
    public async Task StandardQR_ClearLabel_EveryEntryReadsItAtBothEfforts()
    {
        var scene = StandardQRClearLabel();

        await Assert.That(ReadsOfEveryEntry(scene, ImageDecodeOptions.Default)).IsEquivalentTo(Enumerable.Repeat(1, 12), TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(ReadsOfEveryEntry(scene, Fast)).IsEquivalentTo(Enumerable.Repeat(1, 12), TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    private static int[] ReadsOfEveryEntry(DimRegionDecodeTest.Scene scene, ImageDecodeOptions options)
    {
        var (luminance, width, height) = (scene.Luminance, scene.Width, scene.Height);
        var chars = new char[QRCodeDecoder.GetMaxDecodedLength(40)];
        var bytes = new byte[4096];
        return
        [
            QRCodeDecoder.TryDecodeImage(luminance, width, height, out string _, out _, options) ? 1 : 0,
            QRCodeDecoder.TryDecodeImage(luminance, width, height, chars, out _, out _, options) ? 1 : 0,
            QRCodeDecoder.TryDecodeImageBytes(luminance, width, height, out byte[] _, out _, options) ? 1 : 0,
            QRCodeDecoder.TryDecodeImageBytes(luminance, width, height, bytes, out _, out _, options) ? 1 : 0,
            QRCodeDecoder.DecodeImageSymbols(luminance, width, height, options: options).Length,
            QRCodeDecoder.DecodeImageSymbols(luminance, width, height, new QRCodeDecodeResult[4], options: options),
            QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, options: options).Length,
            QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, new QRCodeDecodeBytesResult[4], options: options),
            SymbolDecoder.DecodeImageSymbols(luminance, width, height, options: options).Length,
            SymbolDecoder.DecodeImageSymbols(luminance, width, height, new SymbolDecodeResult[4], options: options),
            SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, options: options).Length,
            SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, new SymbolDecodeBytesResult[4], options: options),
        ];
    }

    /// <summary>
    /// A symbol lit by a ramp, which neither global polarity reads (<see cref="UnevenLightingDecodeTest"/>): the fast effort keeps the regional pass, whose binarization without the dim-region rule reads it, in the one-symbol and the several-symbol calls.
    /// </summary>
    [Test]
    public async Task StandardQR_UnevenLight_FastKeepsTheRegionalPass()
    {
        var qr = QRCodeGenerator.Create("FQR 2.0", QREccLevel.M, new QRCodeGeneratorOptions { Version = 3 });
        var (luminance, width, height) = UnevenLightingRenderer.Render((row, column) => qr[row, column], qr.Size, qr.Size, 4, UnevenLight.Ramp, 180f, 0.8f);
        await Assert.That(UnevenLightingDecodeTest.GlobalAttemptsRead(UnevenLightingDecodeTest.Symbology.StandardQR, luminance, width, height, fast: true)).IsFalse().Because("a premise: at the fast effort the case needs the regional pass");
        await Assert.That(ReducedScaleDecodeTest.ThroughThePasses(luminance, width, height, reducedScale: false, fast: true).Status).IsEqualTo(DecodeStatus.Success).Because("a premise: at the fast effort a pass at full size reads it, so the reduced-scale search is not what reads it");

        var success = QRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out var info, Fast);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(text).IsEqualTo("FQR 2.0");
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height, options: Fast).Length).IsEqualTo(1);
        await Assert.That(QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, options: Fast).Length).IsEqualTo(1);
    }

    /// <summary>A black and white symbol under a checkerboard finer than its modules reads in no full-size pass, and first reads at half scale (<see cref="ReducedScaleDecodeTest"/>): the fast effort keeps the reduced-scale search, in the one-symbol and the several-symbol calls.</summary>
    [Test]
    public async Task StandardQR_FineTexture_FastKeepsTheReducedSearch()
    {
        var qr = QRCodeGenerator.Create("FQR 2.0 REDUCED SCALE", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(3), QuietZoneSize = 4 });
        var (luminance, width, height) = FineTextureRenderer.Render((row, column) => qr[row, column], qr.Size, qr.Size, 8, cell: 1, dimmed: 0);
        var fullSize = ReducedScaleDecodeTest.ThroughThePasses(luminance, width, height, reducedScale: false, fast: true);
        await Assert.That(fullSize.Status).IsNotEqualTo(DecodeStatus.Success).Because("a premise: at the fast effort no pass reads it at full size");

        var searched = ReducedScaleDecodeTest.ThroughThePasses(luminance, width, height, reducedScale: true, fast: true);
        await Assert.That(searched.Status).IsEqualTo(DecodeStatus.Success);
        await Assert.That(searched.Log.Calls[^1]).IsEqualTo((width / 2, height / 2, DecodeStatus.Success));

        var success = QRCodeDecoder.TryDecodeImage(luminance, width, height, out var text, out var info, Fast);

        await Assert.That(success).IsTrue().Because(info.Status.ToString());
        await Assert.That(text).IsEqualTo("FQR 2.0 REDUCED SCALE");
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height, options: Fast).Length).IsEqualTo(1);
        await Assert.That(QRCodeDecoder.DecodeImageSymbolsBytes(luminance, width, height, options: Fast).Length).IsEqualTo(1);
    }

    /// <summary>
    /// A symbol missing a finder: the strided scan selects no triple from the two left. At the standard effort the finder search scans the rows the stride skipped, and with them left out its list is the strided scan's, row hits and all.
    /// </summary>
    [Test]
    public async Task FinderSearch_NoStridedTriple_ScansTheSkippedRowsOnlyWhenAsked()
    {
        var qr = QRCodeGenerator.Create("FQR 2.0", QREccLevel.M, new QRCodeGeneratorOptions { Version = QRVersionRange.Exactly(1), QuietZoneSize = 4 });
        // The top-right finder and its separator left light
        bool IsDark(int row, int column) => !(row < 12 && column >= qr.Size - 12) && qr[row, column];
        var (luminance, width, height) = NearestNeighbourRenderer.Render(IsDark, qr.Size, qr.Size, 4f, 0f, 0f);
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var patterns = new FinderPattern[3];
        var strided = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var stridedCount = FinderPatternFinder.FindCandidatesStrided(luminance, width, height, threshold, strided, grey);
        await Assert.That(stridedCount).IsEqualTo(2).Because("a premise: the two finders drawn, and nothing else");

        var standard = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var standardFound = FinderPatternFinder.TryFind(luminance, width, height, threshold, patterns, grey, standard, out var standardCount, out var standardEveryRow);
        var fast = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var fastFound = FinderPatternFinder.TryFind(luminance, width, height, threshold, patterns, grey, fast, out var fastCount, out var fastEveryRow, scansSkippedRows: false);

        await Assert.That(standardFound).IsFalse();
        await Assert.That(fastFound).IsFalse();
        await Assert.That(standardEveryRow).IsTrue();
        await Assert.That(fastEveryRow).IsTrue().Because("no row is scanned after the list returned");
        await Assert.That(fast.AsSpan(0, fastCount).ToArray()).IsEquivalentTo(strided.AsSpan(0, stridedCount).ToArray(), TUnit.Assertions.Enums.CollectionOrdering.Matching);
        await Assert.That(standard.AsSpan(0, standardCount).ToArray().Sum(static f => f.Count)).IsGreaterThan(fast.AsSpan(0, fastCount).ToArray().Sum(static f => f.Count));
    }

    /// <summary>
    /// The tall image whose strided triple fails and whose symbol reads once the skipped rows are scanned (<see cref="TripleSelectionDecodeTest"/>): at the fast effort the stages leave those rows unscanned, in the one-symbol call and in the several-symbol one, and the image halved is undersampled too.
    /// The read of every symbology scans them at either effort.
    /// </summary>
    [Test]
    public async Task StandardQR_UndersampledStrideList_FastLeavesTheSkippedRows()
    {
        var (luminance, width, height, _) = TripleSelectionDecodeTest.RenderTall(destroyData: false);
        var histogram = new int[Binarizer.HistogramBins];
        Binarizer.FillHistogram(luminance, histogram);
        var destination = new char[QRCodeDecoder.GetMaxDecodedLength(40)];

        var standard = QRImageDecoder.DecodeLuminanceCore(luminance, histogram, width, height, destination, out _, out _);
        var fast = QRImageDecoder.DecodeLuminanceCore(luminance, histogram, width, height, destination, out _, out _, fast: true);
        var standardSymbols = QRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length;
        var fastSymbols = QRCodeDecoder.DecodeImageSymbols(luminance, width, height, options: Fast).Length;
        var fastRead = QRCodeDecoder.TryDecodeImage(luminance, width, height, out string _, out _, Fast);
        var standardEvery = SymbolDecoder.DecodeImageSymbols(luminance, width, height).Select(static s => (s.Symbology, s.Text, s.Corners)).ToArray();
        var fastEvery = SymbolDecoder.DecodeImageSymbols(luminance, width, height, Fast).Select(static s => (s.Symbology, s.Text, s.Corners)).ToArray();

        await Assert.That(standard).IsEqualTo(DecodeStatus.Success);
        await Assert.That(fast).IsNotEqualTo(DecodeStatus.Success);
        await Assert.That(standardSymbols).IsEqualTo(1);
        await Assert.That(fastSymbols).IsEqualTo(0);
        await Assert.That(fastRead).IsFalse();
        await Assert.That(standardEvery.Length).IsEqualTo(1);
        await Assert.That(fastEvery).IsEquivalentTo(standardEvery, TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>
    /// The tall image without its lone finder, which holds only 0 and 255, so no regional pass runs. The stride rows cross each of the two top finders once, so the strided scan selects no triple and confirms neither finder, which the inferred stage needs. The symbol reads once the skipped rows are scanned.
    /// At the fast effort they stay unscanned, in the one-symbol call and in the several-symbol one.
    /// </summary>
    [Test]
    public async Task StandardQR_NoStridedTriple_FastLeavesTheSkippedRows()
    {
        var (luminance, width, height, _) = TripleSelectionDecodeTest.RenderTall(destroyData: false, loneFinder: false);
        await Assert.That(luminance.All(static l => l is 0 or 255)).IsTrue().Because("a premise: the dim-region rule plays no part");
        var threshold = Binarizer.ComputeOtsuThreshold(luminance, out var grey);
        var strided = new FinderPattern[FinderPatternFinder.MaxFinderCandidates];
        var stridedCount = FinderPatternFinder.FindCandidatesStrided(luminance, width, height, threshold, strided, grey);
        await Assert.That(stridedCount).IsEqualTo(2).Because("a premise: the strided scan finds the two top finders and no triple");
        await Assert.That(strided.AsSpan(0, stridedCount).ToArray().All(static f => f.Count == 1)).IsTrue().Because("a premise: each on one row, so the inferred stage finds no confirmed pair in the strided list");

        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out string _, out _)).IsTrue();
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length).IsEqualTo(1);
        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out string _, out _, Fast)).IsFalse();
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height, options: Fast).Length).IsEqualTo(0);
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height, new QRCodeDecodeResult[1], Fast)).IsEqualTo(0);
    }

    /// <summary>
    /// The tall image under light that falls across the symbol: at the fast effort neither global polarity reads it, and the regional binarization without the dim-region rule reads it once the skipped rows are scanned.
    /// At the fast effort the regional pass leaves them unscanned too, in the one-symbol call and in the several-symbol one.
    /// </summary>
    [Test]
    public async Task StandardQR_StrideListUnderFallingLight_FastLeavesTheSkippedRowsInTheRegionalPass()
    {
        var (luminance, width, height, _) = TripleSelectionDecodeTest.RenderTall(destroyData: false);
        // The paper falls from 255 at the symbol's left edge to a quarter of it at its right edge
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                luminance[y * width + x] = (byte)(luminance[y * width + x] * (1f - 0.75f * Math.Clamp((x - 100) / 116f, 0f, 1f)));
        }
        var scene = new DimRegionDecodeTest.Scene(luminance, width, height, []);
        await Assert.That(UnevenLightingDecodeTest.GlobalAttemptsRead(UnevenLightingDecodeTest.Symbology.StandardQR, luminance, width, height, fast: true)).IsFalse().Because("a premise: at the fast effort the case reaches the regional pass");
        await Assert.That(RegionalReadsWithoutTheDimRule(scene, static (binarized, histogram, width, height) => QRImageDecoder.DecodeLuminanceCore(binarized, histogram, width, height, new char[64], out _, out _))).IsTrue().Because("a premise: the regional binarization reads it with the skipped rows");
        await Assert.That(RegionalReadsWithoutTheDimRule(scene, static (binarized, histogram, width, height) => QRImageDecoder.DecodeLuminanceCore(binarized, histogram, width, height, new char[64], out _, out _, fast: true))).IsFalse().Because("a premise: and only with them");

        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out string _, out _)).IsTrue();
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height).Length).IsEqualTo(1);
        await Assert.That(QRCodeDecoder.TryDecodeImage(luminance, width, height, out string _, out _, Fast)).IsFalse();
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height, options: Fast).Length).IsEqualTo(0);
        await Assert.That(QRCodeDecoder.DecodeImageSymbols(luminance, width, height, new QRCodeDecodeResult[1], Fast)).IsEqualTo(0);
    }

    /// <summary>The dim labels of Micro QR and rMQR need the dim-region rule too, and read the same at either effort.</summary>
    [Test]
    public async Task MicroQR_DimLabel_ReadsTheSameAtFast()
    {
        var qr = MicroQRCodeGenerator.Create("MICRO DIM", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 4 });
        var scene = DimRegionDecodeTest.Render((row, column) => qr[row, column], qr.Size, 4f, 0f);
        await Assert.That(RegionalReadsWithoutTheDimRule(scene, static (binarized, histogram, width, height) => MicroQRImageDecoder.DecodeLuminanceCore(binarized, histogram, width, height, new char[64], out _, out _))).IsFalse().Because("a premise: the case needs the dim-region rule");

        var standard = MicroQRCodeDecoder.TryDecodeImage(scene.Luminance, scene.Width, scene.Height, out var standardText, out var standardInfo);
        var fast = MicroQRCodeDecoder.TryDecodeImage(scene.Luminance, scene.Width, scene.Height, out var fastText, out var fastInfo, Fast);
        var fastSymbols = MicroQRCodeDecoder.DecodeImageSymbols(scene.Luminance, scene.Width, scene.Height, options: Fast);

        await Assert.That(standard).IsTrue().Because(standardInfo.Status.ToString());
        await Assert.That(fast).IsTrue();
        await Assert.That(fastText).IsEqualTo(standardText);
        await Assert.That(fastInfo).IsEqualTo(standardInfo);
        await Assert.That(fastSymbols.Length).IsEqualTo(1);
    }

    [Test]
    public async Task RmQR_DimLabel_ReadsTheSameAtFast()
    {
        var qr = RmQRCodeGenerator.Create("RMQR DIM", RmQREccLevel.M, new RmQRCodeGeneratorOptions { QuietZoneSize = 4 });
        // A square label, the symbol across its top
        var scene = DimRegionDecodeTest.Render((row, column) => row < qr.Height && qr[row, column], qr.Width, 4f, 0f);
        await Assert.That(RegionalReadsWithoutTheDimRule(scene, static (binarized, histogram, width, height) => Internals.RmQR.RmQRImageDecoder.DecodeLuminanceCore(binarized, histogram, width, height, new char[64], out _, out _))).IsFalse().Because("a premise: the case needs the dim-region rule");

        var standard = RmQRCodeDecoder.TryDecodeImage(scene.Luminance, scene.Width, scene.Height, out var standardText, out var standardInfo);
        var fast = RmQRCodeDecoder.TryDecodeImage(scene.Luminance, scene.Width, scene.Height, out var fastText, out var fastInfo, Fast);
        var fastSymbols = RmQRCodeDecoder.DecodeImageSymbols(scene.Luminance, scene.Width, scene.Height, options: Fast);

        await Assert.That(standard).IsTrue().Because(standardInfo.Status.ToString());
        await Assert.That(fast).IsTrue();
        await Assert.That(fastText).IsEqualTo(standardText);
        await Assert.That(fastInfo).IsEqualTo(standardInfo);
        await Assert.That(fastSymbols.Length).IsEqualTo(1);
    }

    /// <summary>
    /// Symbols that read at once read the same at either effort in the read of every symbology: the fast effort leaves out only what comes after a grid that does not read.
    /// </summary>
    [Test]
    [Arguments(MixedSymbolsDecodeTest.Mix.AllThree, 3, 2, 0f)]
    [Arguments(MixedSymbolsDecodeTest.Mix.MicroAndRmQR, 2, 2, 0f)]
    [Arguments(MixedSymbolsDecodeTest.Mix.AllThree, 3, 1, 20f)]
    [Arguments(MixedSymbolsDecodeTest.Mix.StandardAndRmQR, 2, 1, 0f)]
    public async Task Symbols_ASheetOfSymbologies_ReadsTheSameAtFast(MixedSymbolsDecodeTest.Mix mix, int across, int down, float degrees)
    {
        var (luminance, width, height) = MixedSymbolsDecodeTest.RenderGrid(mix, across, down, degrees);

        var standard = SymbolDecoder.DecodeImageSymbols(luminance, width, height).Select(s => (s.Symbology, s.Text, s.Corners)).ToArray();
        var fast = SymbolDecoder.DecodeImageSymbols(luminance, width, height, Fast).Select(s => (s.Symbology, s.Text, s.Corners)).ToArray();

        await Assert.That(standard.Length).IsEqualTo(across * down);
        await Assert.That(fast).IsEquivalentTo(standard, TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>
    /// A read of every symbology hands the Standard QR readings' row hits to the Micro QR and rMQR scans of the same readings, the regional ones with the dim-region rule.
    /// Each of these labels reads with the same corners at either effort.
    /// </summary>
    [Test]
    public async Task Symbols_MicroQRAndRmQRDimLabels_ReadTheSameAtFast()
    {
        var micro = MicroQRCodeGenerator.Create("MICRO DIM", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 4 });
        var rmqr = RmQRCodeGenerator.Create("RMQR DIM", RmQREccLevel.M, new RmQRCodeGeneratorOptions { QuietZoneSize = 4 });
        DimRegionDecodeTest.Scene[] scenes =
        [
            DimRegionDecodeTest.Render((row, column) => micro[row, column], micro.Size, 4f, 15f),
            DimRegionDecodeTest.Render((row, column) => micro[row, column], micro.Size, 8f, 30f),
            DimRegionDecodeTest.Render((row, column) => row < rmqr.Height && rmqr[row, column], rmqr.Width, 3f, 15f),
            DimRegionDecodeTest.Render((row, column) => row < rmqr.Height && rmqr[row, column], rmqr.Width, 4f, 30f),
        ];
        for (var i = 0; i < scenes.Length; i++)
        {
            var scene = scenes[i];
            var standard = SymbolDecoder.DecodeImageSymbols(scene.Luminance, scene.Width, scene.Height).Select(s => (s.Symbology, s.Text, s.Corners)).ToArray();
            var fast = SymbolDecoder.DecodeImageSymbols(scene.Luminance, scene.Width, scene.Height, Fast).Select(s => (s.Symbology, s.Text, s.Corners)).ToArray();

            await Assert.That(standard.Length).IsEqualTo(1).Because($"scene {i}");
            await Assert.That(fast).IsEquivalentTo(standard, TUnit.Assertions.Enums.CollectionOrdering.Matching).Because($"scene {i}");
        }
    }

    /// <summary>
    /// A clear Micro QR symbol in the lit half beside the dim Standard QR label. Once Micro QR has read, the read of every symbology reads Standard QR again.
    /// Both Standard QR reads are at the standard effort at either effort, so both symbols read at both.
    /// </summary>
    [Test]
    public async Task Symbols_DimQRBesideAMicroQR_ReadsBothAtEitherEffort()
    {
        var scene = StandardQRDimLabel();
        var micro = MicroQRCodeGenerator.Create("12345", MicroQREccLevel.L, new MicroQRCodeGeneratorOptions { QuietZoneSize = 2 });
        // Whole-pixel modules in ink at 20, in the middle of the lit half, which is as wide as the image is tall
        const int pixelsPerModule = 4;
        var origin = (scene.Height - micro.Size * pixelsPerModule) / 2;
        for (var y = 0; y < micro.Size * pixelsPerModule; y++)
        {
            for (var x = 0; x < micro.Size * pixelsPerModule; x++)
            {
                if (micro[y / pixelsPerModule, x / pixelsPerModule])
                    scene.Luminance[(origin + y) * scene.Width + origin + x] = 20;
            }
        }

        string[] both = [$"StandardQR {DimRegionDecodeTest.Content}", "MicroQR 12345"];
        foreach (var options in new[] { ImageDecodeOptions.Default, Fast })
        {
            foreach (var read in ReadsOfEverySymbolEntry(scene, options))
                await Assert.That(read.Symbols).IsEquivalentTo(both, TUnit.Assertions.Enums.CollectionOrdering.Matching).Because($"{read.Entry} at {options.Effort}");
        }
    }

    private static (string Entry, string[] Symbols)[] ReadsOfEverySymbolEntry(DimRegionDecodeTest.Scene scene, ImageDecodeOptions options)
    {
        var (luminance, width, height) = (scene.Luminance, scene.Width, scene.Height);
        var room = new SymbolDecodeResult[4];
        var bytesRoom = new SymbolDecodeBytesResult[4];
        var intoRoom = SymbolDecoder.DecodeImageSymbols(luminance, width, height, room, options: options);
        var bytesIntoRoom = SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, bytesRoom, options: options);
        return
        [
            ("array", SymbolDecoder.DecodeImageSymbols(luminance, width, height, options: options).Select(static s => $"{s.Symbology} {s.Text}").ToArray()),
            ("room", room.Take(intoRoom).Select(static s => $"{s.Symbology} {s.Text}").ToArray()),
            ("bytes array", SymbolDecoder.DecodeImageSymbolsBytes(luminance, width, height, options: options).Select(static s => $"{s.Symbology} {System.Text.Encoding.ASCII.GetString(s.Bytes)}").ToArray()),
            ("bytes room", bytesRoom.Take(bytesIntoRoom).Select(static s => $"{s.Symbology} {System.Text.Encoding.ASCII.GetString(s.Bytes)}").ToArray()),
        ];
    }

    private delegate DecodeStatus BinarizedDecode(byte[] binarized, int[] histogram, int width, int height);

    /// <summary>Whether a polarity's regional binarization without the dim-region rule reads the scene.</summary>
    private static bool RegionalReadsWithoutTheDimRule(DimRegionDecodeTest.Scene scene, BinarizedDecode decode)
    {
        var (luminance, width, height) = (scene.Luminance, scene.Width, scene.Height);
        // Each polarity's global threshold is the one the regional pass is given: Otsu's of that polarity's histogram
        var levels = new int[Binarizer.HistogramBins];
        Binarizer.FillHistogram(luminance, levels);
        var positiveThreshold = Binarizer.ComputeOtsuThresholdFromHistogram(levels, out _);
        Binarizer.InvertHistogram(levels);
        var negativeThreshold = Binarizer.ComputeOtsuThresholdFromHistogram(levels, out _);
        foreach (var negative in new[] { false, true })
        {
            var binarized = new byte[luminance.Length];
            var measured = false;
            if (!LocalBinarizer.TryBinarize(luminance, width, height, negative, negative ? negativeThreshold : positiveThreshold, binarized, new int[LocalBinarizer.ScratchLength(width, height)], ref measured, out var darkCount, widensDimBlocks: false))
                continue;
            var histogram = new int[Binarizer.HistogramBins];
            histogram[LocalBinarizer.Dark] = darkCount;
            histogram[LocalBinarizer.Light] = binarized.Length - darkCount;
            if (decode(binarized, histogram, width, height) == DecodeStatus.Success)
                return true;
        }
        return false;
    }
}
