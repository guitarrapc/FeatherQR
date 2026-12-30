# Micro QR Spec-to-Code Map (ISO/IEC 18004)

This document maps each part of the Micro QR specification (ISO/IEC 18004, versions M1-M4) to its implementation. The decoder's scope, decisions and lessons are in the [design record](microqr-decoder.md). [QR Symbology Architecture](qrcode-symbologies.md) describes the document set and the shared and per-symbology components.

It is a map, not a copy of the spec. Normative details (bit layouts, formulas, edge-case constraints) and the reasons for implementation choices are in code comments next to the implementation, where they stay in sync with the code.

## Encoding Pipeline Overview

```
Text ──> Mode analysis ──> Data encoding ──> ECC ──> Module placement ──> Masking ──> Format info
```

Micro QR has a single Reed-Solomon block and no codeword interleaving, so it has no interleaving stage.

## Decoding Pipeline Overview (matrix level)

```
Module matrix ──> core located ──> version from size ──> format information ──> codeword extraction and unmasking
              ──> Reed-Solomon correction ──> bitstream decode ──> text
```

The public entry, [MicroQRCodeDecoder](../../../src/FeatherQR/MicroQRCodeDecoder.cs), takes `MicroQRCodeData`, a module matrix or a span. Diagnostics are in [MicroQRCodeDecodeInfo](../../../src/FeatherQR/MicroQRCodeDecodeInfo.cs).

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Core located: the bounding box of the dark modules, which must be a Micro QR size | [MicroQRCodeDecoder.TryLocateCore](../../../src/FeatherQR/MicroQRCodeDecoder.cs) |
| - | Version from size (11/13/15/17), with no deinterleaving for the single block | [MicroQRMatrixDecoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRMatrixDecoder.cs) |
| - | Format information: the single 15-bit copy, BCH(15,5) with up to 3 bit errors corrected, its version checked against the size | [MicroQRFormatInformationDecoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRFormatInformationDecoder.cs), cross-check in [MicroQRMatrixDecoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRMatrixDecoder.cs) |
| Section 7.7.3 | Codeword extraction and unmasking, through the encoder's `IsFunctionModule` / `GetMaskBit` | [MicroQRMatrixDecoder.ExtractCodewords](../../../src/FeatherQR/Internals/MicroQR/MicroQRMatrixDecoder.cs) |
| Section 8.5 | Reed-Solomon correction | [EccBinaryDecoder](../../../src/FeatherQR/Internals/BinaryDecoders/EccBinaryDecoder.cs), shared across symbologies |
| Table 9 | Error correction capacity t, where 2t + p = ECC codewords (p=2 on detection-only M1, p=3 on M2-L and p=2 on M2-M/M3-L/M4-L). Corrections beyond t are rejected | [MicroQRConstants.GetErrorCorrectionCapacity](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs), enforced in [MicroQRMatrixDecoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRMatrixDecoder.cs) |
| Table 2/3 | Bitstream decode: mode indicators, count indicators, terminator, Kanji (M3/M4) through the shared JIS X 0208 table | [MicroQRBinaryDecoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRBinaryDecoder.cs) |
| Section 7.4.3-7.4.5 | Segment payload decoding (numeric, alphanumeric, byte), shared with Standard QR | [SegmentDecoders](../../../src/FeatherQR/Internals/BinaryDecoders/SegmentDecoders.cs) |

Reference tests: [MicroQRFormatInformationDecoderUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRFormatInformationDecoderUnitTest.cs) (every 15-bit word, the Table 9 capacities), [MicroQRMatrixDecoderExtractParityTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRMatrixDecoderExtractParityTest.cs) (against a per-module zigzag walk), [MicroQRBinaryDecoderUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRBinaryDecoderUnitTest.cs) (M1 vectors, the ISO "01234567" M2-L example, malformed streams), [MicroQRCodeDecoderRoundTripTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeDecoderRoundTripTest.cs) (every version, ECC level and mode), [MicroQRCodeDecoderRobustnessTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeDecoderRobustnessTest.cs) (damage per equivalence class), [MicroQRFixtureTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRFixtureTest.cs) (external-encoder corpus).

## Text Analysis and Encoding Modes

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 7.4.1 | Mode detection (Numeric / Alphanumeric / Byte) | [TextAnalyzer.Analyze](../../../src/FeatherQR/Internals/TextAnalyzer.cs), shared across symbologies |
| - | Bytes input: each byte analyzed as one char from U+0000 to U+00FF and written as given | [MicroQRCodeGenerator.Bytes](../../../src/FeatherQR/MicroQRCodeGenerator.Bytes.cs) |
| Table 2 | Mode indicator widths (M1: none, M2-M4: version − 1 bits) and values | [MicroQRConstants.GetModeIndicatorLength / GetModeIndicatorValue](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs) |
| Table 3 | Character count indicator widths (Numeric = version + 2, Alphanumeric/Byte = version + 1, Kanji = version on M3/M4) | [MicroQRConstants.GetCountIndicatorLength](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs) |
| Section 7.4.3-7.4.5 | Numeric / Alphanumeric / Byte segment bit streams | [MicroQRBinaryEncoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRBinaryEncoder.cs) |
| Table 2 | Terminator of 3/5/7/9 zero bits, shortened at capacity, pad codewords 0xEC/0x11 and a final 4-bit pad of 0000 | [MicroQRBinaryEncoder.EncodeDataCodewords](../../../src/FeatherQR/Internals/MicroQR/MicroQRBinaryEncoder.cs) |
| - | Mode availability per version (M1: Numeric, M2: +Alphanumeric, M3/M4: +Byte and Kanji). Kanji is written only with `AllowKanji` ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)) | [MicroQRConstants.IsModeSupported](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs). Kanji writers, capacity and round trips: [MicroQRBinaryEncoderKanjiTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRBinaryEncoderKanjiTest.cs) |
| Section 7.4 (segment sequence) | Several segments in one symbol, each with its own mode and count indicator (`MicroQRSegmentation.Optimal` by default). A plan the charset heuristics would misread is refused for the single-mode stream | [MicroQRSegmentPlanner](../../../src/FeatherQR/Internals/MicroQR/MicroQRSegmentPlanner.cs) and [MicroQRBinaryEncoder.EncodeDataCodewordsSegmented](../../../src/FeatherQR/Internals/MicroQR/MicroQRBinaryEncoder.Segmented.cs), option [MicroQRSegmentation](../../../src/FeatherQR/MicroQRSegmentation.cs), cost model [ModeSegmenter](../../../src/FeatherQR/Internals/ModeSegmenter.cs), shared with Standard QR and rMQR. Rationale: [Standard QR Encoder](standardqr-encoder.md#mixed-mode-segmentation) |

Reference tests: [MicroQRSegmentPlannerUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRSegmentPlannerUnitTest.cs) (the optimum against an exhaustive search), [MicroQRSegmentationTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRSegmentationTest.cs) (end to end), [MicroQRBinaryEncoderUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRBinaryEncoderUnitTest.cs) (M1 vectors, the ISO "01234567" M2-L example, bit-string references), [MicroQRBinaryEncoderParityTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRBinaryEncoderParityTest.cs) (against a naive reference, every SIMD tier's Latin-1 check included), [MicroQRBitAccumulatorUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRBitAccumulatorUnitTest.cs) (append boundaries), [MicroQRCodeGeneratorBytesTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeGeneratorBytesTest.cs) (bytes input).

## Capacity and Symbol Tables

| Spec reference | Topic | Implementation |
|---|---|---|
| Table 7 | Data capacity in bits per version and ECC level (M1/M3 end on a 4-bit half codeword) | [MicroQRConstants.dataBitCapacities](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs) |
| Table 9 | Data / ECC codeword counts (single block, no interleaving) | [MicroQRConstants.dataCodewordCounts / eccCodewordCounts](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs) |
| - | Version/ECC legality (M1 detection only, M2/M3 L and M, M4 L, M and Q) and smallest-version fit | [MicroQRConstants.IsValidCombination](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs), [MicroQRCodeGenerator.TrySelectVersion](../../../src/FeatherQR/MicroQRCodeGenerator.cs), public through `TryGetRequiredBufferSize` (contract in [rmqr-encoder.md](rmqr-encoder.md)) |
| - | Version range (`MicroQRVersionRange`): the smallest version in `[Min, Max]` that holds the content, `false` when none holds it or carries its mode, and an exception when none offers the ECC level | [MicroQRCodeGenerator.TrySelectVersionInRange](../../../src/FeatherQR/MicroQRCodeGenerator.cs) |

Reference tests: [MicroQRConstantsUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRConstantsUnitTest.cs) (table values), [MicroQRCodeGeneratorUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeGeneratorUnitTest.cs) (capacity boundaries, illegal combinations), [TryGetRequiredBufferSizeTest](../../../tests/FeatherQR.Tests/Shared/TryGetRequiredBufferSizeTest.cs) (the reported size is the size the encode fills), [VersionRangeTest](../../../tests/FeatherQR.Tests/Shared/VersionRangeTest.cs) (`Any`, `Exactly` and narrowed ranges), [CapacityOverflowGuardTest](../../../tests/FeatherQR.Tests/Shared/CapacityOverflowGuardTest.cs) (lengths that overflow the bit count), [ResolvedEncodeOutputTest](../../../tests/FeatherQR.Tests/Shared/ResolvedEncodeOutputTest.cs) (pinned, ranged and mixed-mode encodes frozen as hashes).

## Error Correction (Reed-Solomon)

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 8.5 | Reed-Solomon over GF(256), single block | [EccBinaryEncoder.CalculateECC](../../../src/FeatherQR/Internals/BinaryEncoders/EccBinaryEncoder.cs), shared across symbologies |
| Section 7.5 | The M1/M3 final 4-bit data codeword in the Reed-Solomon input, in the high nibble | [MicroQRBinaryEncoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRBinaryEncoder.cs) (packing), [MicroQRCodeGenerator.WriteCoreModules](../../../src/FeatherQR/MicroQRCodeGenerator.cs) |

Reference tests: [MicroQRMatrixExtractionTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRMatrixExtractionTest.cs) (ECC recomputed from the matrix, every version and ECC level).

## Module Placement

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 6.3 | Single finder pattern, separators, edge timing patterns (row 0 / column 0) | [MicroQRModulePlacer.PlaceFunctionModules](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.cs) |
| - | Function region predicate: `row == 0 ‖ col == 0 ‖ (row ≤ 8 ∧ col ≤ 8)` | [MicroQRModulePlacer.IsFunctionModule](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.cs) |
| Section 7.7.3 | Two-column zigzag data placement, with only the high nibble of the M1/M3 half codeword | [MicroQRModulePlacer.PlaceDataCodewords](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.cs) |
| - | Fused placement, masking and format (four runtime tiers), with the per-module methods above as the reference | [MicroQRModulePlacer.PlaceSymbol](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.PlaceSymbol.cs) |
| - | Span output with a quiet zone: the placer writes the centred window and only the margins are cleared (`QuietZoneWindow` in [QR Symbology Architecture](qrcode-symbologies.md)) | [MicroQRCodeGenerator.Create](../../../src/FeatherQR/MicroQRCodeGenerator.cs), [MicroQRModulePlacer.PlaceSymbol](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.PlaceSymbol.cs) (strided), [QuietZoneWindow.ClearMargins](../../../src/FeatherQR/Internals/QuietZoneWindow.cs) |

Reference tests: [MicroQRCodeGeneratorUnitTest.Create_M2_MatrixStructure](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeGeneratorUnitTest.cs) (finder, separator and timing invariants), [MicroQRMatrixExtractionTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRMatrixExtractionTest.cs) (independent inverse-zigzag extraction), [MicroQRModulePlacerParityTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRModulePlacerParityTest.cs) (each tier against a naive reference, strided too), [MicroQRCodeGeneratorUnitTest.Create_SpanApi_DirtyBuffer_MatchesClassApi_AndLeavesTheTail](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeGeneratorUnitTest.cs) (span output on dirty buffers against the class API).

## Data Masking

| Spec reference | Topic | Implementation |
|---|---|---|
| Table 10 | The 4 Micro QR mask conditions (Standard QR patterns 1/4/6/7) | [MicroQRModulePlacer.GetMaskBit](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.cs) |
| Section 7.8.3 | Edge-based mask evaluation (dark modules on the right and lower edges, score min·16 + max, highest wins) | [MicroQRModulePlacer.SelectAndApplyMask](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.cs) (reference), [MicroQRModulePlacer.PlaceSymbol](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.PlaceSymbol.cs) (production) |
| - | Pinned mask (`MicroQRCodeGeneratorOptions.MaskPattern`, 0-3, `null` = automatic). Any pattern gives a legal symbol, since the spec only recommends the best-scoring one | [MicroQRModulePlacer.PlaceSymbol](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.PlaceSymbol.cs) (`forcedMask`) |

## Format Information

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Symbol number (3 bits, from version and ECC) and mask (2 bits), BCH(15,5), XOR mask 0x4445 | [MicroQRConstants.GetFormatBits](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs) |
| - | Placement: bits 14…8 along row 8 in columns 1-7, bit 7 at (8,8), and bits 6…0 down column 8 in rows 7-1 | [MicroQRModulePlacer.PlaceFormat](../../../src/FeatherQR/Internals/MicroQR/MicroQRModulePlacer.cs) |

Reference tests: [MicroQRConstantsUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRConstantsUnitTest.cs) (all 32 format patterns against the ISO-derived table and a naive BCH reference), [MicroQRCodeGeneratorUnitTest.Create_FormatInfo_RoundTripsFromMatrix](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeGeneratorUnitTest.cs).

## Image Rendering

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 9.1 | Quiet zone: 2 modules (Standard QR: 4), the options default | [MicroQRCodeGeneratorOptions.QuietZoneSize](../../../src/FeatherQR/MicroQRCodeGeneratorOptions.cs) |
| - | High-level image builder (PNG/JPEG/WEBP/SVG), with no icon overlay or ECC headroom and a shaped finder | [MicroQRCodeImageBuilder](../../../src/FeatherQR.SkiaSharp/MicroQRCodeImageBuilder.cs), base in [SymbolImageBuilderBase](../../../src/FeatherQR.SkiaSharp/SymbolImageBuilderBase.cs) |
| - | Low-level canvas rendering, centred at a uniform module scale in a non-square area | [SymbolRenderer.Render (MicroQRCodeData overload)](../../../src/FeatherQR.SkiaSharp/SymbolRenderer.cs), views shared with Standard QR in [ModuleMatrixView](../../../src/FeatherQR/Internals/ModuleMatrixView.cs) |
| - | Canvas fit: an explicit canvas size letterboxes the symbol at a uniform module scale, the rest filled with `clearColor` when set, else the background | [QRImageLayout](../../../src/FeatherQR.SkiaSharp/Internals/QRImageLayout.cs), pad in [SymbolImageBuilderBase](../../../src/FeatherQR.SkiaSharp/SymbolImageBuilderBase.cs) |
| - | Canvas layout math (explicit size, module pixel size, centering), shared with the Standard QR builder | [QRImageLayout](../../../src/FeatherQR.SkiaSharp/Internals/QRImageLayout.cs) |

Reference tests: [MicroQRCodeImageBuilderUnitTest](../../../tests/FeatherQR.Tests/Rendering/MicroQRCodeImageBuilderUnitTest.cs) (every module centre against `MicroQRCodeData`, every version and ECC level), [QrImageBuilderApiParityTest](../../../tests/FeatherQR.Tests/Rendering/QrImageBuilderApiParityTest.cs) (the three builders' public surfaces), [SymbolRendererAreaFitTest](../../../tests/FeatherQR.Tests/Rendering/SymbolRendererAreaFitTest.cs) (non-square areas, shared with Standard QR).

## Image Detection and Sampling

Each scan of the [shared image decode passes](qrcode-symbologies.md#image-decode-passes) runs this path on its ranked finder candidates. The passes and the scans are drawn in that section.

```
Ranked finder candidates: the scan's most confirmed first
└─ Each candidate
   ├─ Module sizes and centre
   ├─ Axis-aligned path, each right-angle orientation
   │  ├─ Each size the format word names, M4 down to M1: affine grid ──> matrix decode; coverage re-read if eligible
   │  ├─ Timing frame: the grid fitted to the timing patterns ──> matrix decode
   │  └─ Low density: module boundaries read off the timing patterns ──> matrix decode
   └─ Arbitrary orientation, unless another frame confirms the leading frame's extent probe:
      computed grid first: the plane of the finder's four outer sides, fitted again to the timing patterns ──> matrix decode
      each axis frame from an angular sweep, each right-angle orientation, within an attempt budget
      └─ Each size the format word names, M4 down to M1: affine grid ──> matrix decode; coverage re-read if eligible
         └─ Once a grid gets past its format information: a Standard QR symbol's finder ends the candidate;
            otherwise scale search, then perspective search,
            each grid ──> matrix decode; coverage re-read if eligible
      After a computed grid that lies on the symbol and does not read: the grids searched have to read its format word,
      and its own scale and perspective searches come last. At the fast effort they are the only ones

Matrix decode: the grid through the matrix level from version from size on, keeping only the corrections its
structure earns (grid evidence); then, unless it read (a read that did not fit included) or gave a verdict on the
content, the grid transposed (mirror)
A read ends the scan; a verdict ends its candidate; a read too long for the destination ends its candidate, and the
scan once the other candidates of its finder scan have run (the shared candidate scan: qrcode-symbologies.md, single-finder candidate scan)
```

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Passes ([Image decode passes](qrcode-symbologies.md#image-decode-passes)), the inverted pass through the shared [LuminanceInverter](../../../src/FeatherQR/Internals/ImageDecoders/LuminanceInverter.cs) | [ImageDecodePasses](../../../src/FeatherQR/Internals/ImageDecoders/ImageDecodePasses.cs), shared across symbologies, over [MicroQRImageDecoder.SymbolPass](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs). Passes: [ImageDecodePassesTest](../../../tests/FeatherQR.Tests/Shared/ImageDecodePassesTest.cs) |
| - | Global threshold (Otsu), shared with Standard QR | [Binarizer.FillHistogram, ComputeOtsuThresholdFromHistogram](../../../src/FeatherQR/Internals/ImageDecoders/Binarizer.cs) |
| - | Regional binarization, when neither polarity of the global threshold reads or gives a verdict | [LocalBinarizer](../../../src/FeatherQR/Internals/ImageDecoders/LocalBinarizer.cs), [RegionalRetry](../../../src/FeatherQR/Internals/ImageDecoders/RegionalRetry.cs), shared across symbologies. Parity: [LocalBinarizerParityTest](../../../tests/FeatherQR.Tests/Shared/LocalBinarizerParityTest.cs), retry: [RegionalRetryTest](../../../tests/FeatherQR.Tests/Shared/RegionalRetryTest.cs), decode: [UnevenLightingDecodeTest](../../../tests/FeatherQR.Tests/Shared/UnevenLightingDecodeTest.cs) |
| Section 6.3.1 | Ranked finder candidates from the [shared candidate scan](qrcode-symbologies.md#single-finder-candidate-scan) and the [shared finder check](qrcode-symbologies.md#internal-organization) | [FinderPatternFinder.FindCandidates, RankByConfirmation](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs), shared across symbologies. The candidate: [MicroQRImageDecoder.DecodeCandidate, DecodeBothWays](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs). The candidate order, the skip and the result: [CandidateScan](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.cs) over [SearchResult](../../../src/FeatherQR/Internals/ImageDecoders/SearchResult.cs) (`ReportRule.Furthest`), shared across symbologies. Rules: [SearchResultTest](../../../tests/FeatherQR.Tests/Shared/SearchResultTest.cs), [CandidateScanTest](../../../tests/FeatherQR.Tests/Shared/CandidateScanTest.cs). A candidate inside a symbol read: [SymbolGeometry.AnyContains](../../../src/FeatherQR/Internals/ImageDecoders/SymbolGeometry.cs), shared across symbologies. A read that does not fit: [DestinationContractTest](../../../tests/FeatherQR.Tests/Shared/DestinationContractTest.cs), [SymbolGeometryContainsTest](../../../tests/FeatherQR.Tests/Shared/SymbolGeometryContainsTest.cs) |
| - | Module sizes and centre | [FinderAxisEstimator.RefineModuleSize](../../../src/FeatherQR/Internals/ImageDecoders/FinderAxisEstimator.cs), [ConcentricCentroid](../../../src/FeatherQR/Internals/ImageDecoders/ConcentricCentroid.cs), shared across symbologies |
| - | Axis-aligned path: each right-angle orientation and each size the format word names, M4 down to M1, as an affine grid | [MicroQRImageDecoder.DecodeCandidate, FormatMayName, SampleGrid](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs) |
| - | Coverage re-read (grey levels) | [GridRead](../../../src/FeatherQR/Internals/ImageDecoders/GridRead.cs), shared by Micro QR and rMQR. [CoverageSampler](../../../src/FeatherQR/Internals/ImageDecoders/CoverageSampler.cs) and [LuminanceSampler](../../../src/FeatherQR/Internals/ImageDecoders/LuminanceSampler.cs), shared across symbologies. Parity of the sampler's tiers: [CoverageSamplerParityTest](../../../tests/FeatherQR.Tests/Shared/CoverageSamplerParityTest.cs). The exact-word gate: [MicroQRImageDecoder.BothWays](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs). The gate and the decode returned: [GridReadTest](../../../tests/FeatherQR.Tests/Shared/GridReadTest.cs). A read that does not fit is not read again: [DestinationContractTest](../../../tests/FeatherQR.Tests/Shared/DestinationContractTest.cs) |
| - | Timing frame: the grid fitted to the timing patterns | [MicroQRImageDecoder.TryTimingFrame](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs) |
| - | Low density: module boundaries read off the timing patterns | [MicroQRImageDecoder.TryReadModuleBoundaries](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs), [ModuleBoundaryReader](../../../src/FeatherQR/Internals/ImageDecoders/ModuleBoundaryReader.cs), shared across symbologies. Decode: [ModuleBoundaryReaderTest](../../../tests/FeatherQR.Tests/Shared/ModuleBoundaryReaderTest.cs) (`MicroQR_CrispTurnedOrMirrored_Decodes`). Crisp M2-M4 renders at 1 to 1.5 px/module: [FractionalLowDensityDecodeTest](../../../tests/FeatherQR.Tests/Shared/FractionalLowDensityDecodeTest.cs) |
| - | Arbitrary orientation: axis frames from an angular sweep within an attempt budget, skipped when another frame confirms the leading frame's extent probe | [MicroQRImageDecoder.TryDecodeArbitraryOrientation, LongestExtent](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs), [FinderAxisEstimator.FindOrientationCandidates](../../../src/FeatherQR/Internals/ImageDecoders/FinderAxisEstimator.cs), shared with rMQR, [FinderExtentProbe](../../../src/FeatherQR/Internals/ImageDecoders/FinderExtentProbe.cs), [FinderShapeProbe](../../../src/FeatherQR/Internals/ImageDecoders/FinderShapeProbe.cs). The contrast: [FinderShapeProbeTest](../../../tests/FeatherQR.Tests/Shared/FinderShapeProbeTest.cs). The probe: [FinderExtentProbeTest](../../../tests/FeatherQR.Tests/Shared/FinderExtentProbeTest.cs), [FinderExtentProbeParityTest](../../../tests/FeatherQR.Tests/Shared/FinderExtentProbeParityTest.cs). The rule in a read: [MicroQROrientationSearchRuleTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQROrientationSearchRuleTest.cs) |
| - | A Standard QR symbol's finder is not searched: asked before the search that costs most, by a test the public decoders hand over, and the three finders kept for the rest of the call | The question and what is kept: [StandardFinderJudge, StandardFinders](../../../src/FeatherQR/Internals/ImageDecoders/StandardFinders.cs), asked in [MicroQRImageDecoder.SearchOrientations](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs), answered without the test for a kept finder in [CandidateScan](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.cs) and [CandidateScan.Symbols](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.Symbols.cs). The test: [QRImageDecoder.AreSymbolFinders](../../../src/FeatherQR/Internals/StandardQR/QRImageDecoder.SymbolFinders.cs), handed over by [StandardQRFinders](../../../src/FeatherQR/StandardQRFinders.cs). [StandardFinderJudgeTest](../../../tests/FeatherQR.Tests/Shared/StandardFinderJudgeTest.cs), `tools/mutants/standard-finder-judge.tsv` |
| - | Another symbology's decode is given its turn before the search, in the read of every symbology | The turn: [StandardFinderJudge.IsSettledByAnother](../../../src/FeatherQR/Internals/ImageDecoders/StandardFinders.cs), asked in [MicroQRImageDecoder.SearchOrientations](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs), given by [MixedImageDecoder](../../../src/FeatherQR/MixedImageDecoder.cs). [StandardFinderJudgeTest](../../../tests/FeatherQR.Tests/Shared/StandardFinderJudgeTest.cs), `tools/mutants/mixed-symbology-read.tsv` |
| - | Computed grid: the finder's four outer sides give a plane, the timing patterns walked on it give the size and the points it is fitted to again, and that grid is decoded once for each turn with both timing patterns, ahead of the search and outside its attempt budget | [MicroQRImageDecoder.TryComputedGrid, TryFinderCorners, TryFitPlane, TimingWalk](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.ComputedGrid.cs). [MicroQRComputedGridTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRComputedGridTest.cs) |
| - | Search after a confirmed grid: a computed grid that lies on the symbol and does not read gives the format word and reading direction the grids searched have to read, and its scale and perspective variants come last | [MicroQRMatrixDecoder.KnownFormat, ReadsFormat](../../../src/FeatherQR/Internals/MicroQR/MicroQRMatrixDecoder.cs), [MicroQRKnownFormat](../../../src/FeatherQR/Internals/MicroQR/MicroQRKnownFormat.cs), [MicroQRImageDecoder.SearchOrientations, DecodeKnownWay, DecodeAroundConfirmedGrid](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs). [MicroQRComputedGridTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRComputedGridTest.cs), `tools/mutants/microqr-known-format.tsv` |
| - | Fast effort: a computed grid that lies on the symbol and does not read ends the search with its scale and perspective variants | [MicroQRImageDecoder.ConfirmedGrid, TryComputedGrid](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.ComputedGrid.cs), [DecodeAroundConfirmedGrid](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs). [MicroQRComputedGridTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRComputedGridTest.cs), `tools/mutants/microqr-confirmed-grid.tsv` |
| - | Scale search, skipping a grid whose modules match one that failed by its modules alone | [MicroQRImageDecoder.TryDecodeScaleVariants](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs), [MicroQRFailedGrids](../../../src/FeatherQR/Internals/MicroQR/MicroQRFailedGrids.cs). The record: [MicroQRFailedGridsTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRFailedGridsTest.cs) |
| - | Perspective search over the two projective coefficients a single finder leaves unknown | [MicroQRImageDecoder.TryDecodePerspectiveVariants](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs), [PerspectiveTransform.FromLocalFrame](../../../src/FeatherQR/Internals/ImageDecoders/PerspectiveTransform.cs), [PerspectiveGridSampler](../../../src/FeatherQR/Internals/ImageDecoders/PerspectiveGridSampler.cs), shared with Standard QR. Sampler parity at Micro QR's sizes too: [PerspectiveGridSamplerParityTest](../../../tests/FeatherQR.Tests/Shared/PerspectiveGridSamplerParityTest.cs) |
| - | Matrix decode and grid evidence: a grid keeps only the corrections its structure earns, then is read transposed unless it read or gave a verdict on the content | [MicroQRGridEvidence](../../../src/FeatherQR/Internals/MicroQR/MicroQRGridEvidence.cs), [MicroQRMatrixDecoder.DecodeSampledGrid](../../../src/FeatherQR/Internals/MicroQR/MicroQRMatrixDecoder.cs), [MicroQRQuietZone](../../../src/FeatherQR/Internals/MicroQR/MicroQRQuietZone.cs). Rule: [MicroQRGridEvidenceTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRGridEvidenceTest.cs). Decode: [UnevenLightingDecodeTest](../../../tests/FeatherQR.Tests/Shared/UnevenLightingDecodeTest.cs) |
| - | Public image entry points (SKBitmap / luminance span / caller-supplied text destination) | [MicroQRCodeDecoderExtensions.TryDecode(SKBitmap, …)](../../../src/FeatherQR.SkiaSharp/MicroQRCodeDecoderExtensions.cs) (rendering package) / [MicroQRCodeDecoder.TryDecodeImage](../../../src/FeatherQR/MicroQRCodeDecoder.cs) (core) |

The supported envelope and the reasons for its limits are in the [design record](microqr-decoder.md#supported).

Reference tests: [MicroQRCodeDecoderImageTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeDecoderImageTest.cs) (renders, rotation, scale, mirror, inversion, degradation, other symbologies rejected), [MicroQRCodeDecoderPerspectiveTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeDecoderPerspectiveTest.cs) (keystone envelope), [MicroQRFixtureTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRFixtureTest.cs) (the PNG corpus through the image path).

### Image level, every symbol

`MicroQRCodeDecoder.DecodeImageSymbols` and `DecodeSymbols` on an `SKBitmap` or a stream run the passes and the path above. The span form stops when the result span fills.

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Every symbol of an image: the strided scan, then the full sweep less its candidates, each candidate outside the symbols read so far decoded through the path above | [CandidateScan.DecodeSymbols](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.Symbols.cs), shared by Micro QR and rMQR, reached through [MicroQRImageDecoder.DecodeSymbols](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs). Both lists: [FinderPatternFinder.FindCandidatesStridedAndFullSweep](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs), or for a caller's room [FindCandidatesKeepingRowHits](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs) and [FindCandidatesFullSweepReplaying](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs), with [FinderPatternFinder.KeptRows](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.KeptRows.cs) |
| - | Every symbol of any symbology: Standard QR, then one single-finder scan for Micro QR and rMQR, then Standard QR beside what they read | [MixedImageDecoder](../../../src/FeatherQR/MixedImageDecoder.cs) behind [SymbolDecoder](../../../src/FeatherQR/SymbolDecoder.cs), over [CandidateScan.DecodeSymbols](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.Symbols.cs) with [MicroQRImageDecoder.CandidateDecoder](../../../src/FeatherQR/Internals/MicroQR/MicroQRImageDecoder.cs) |
| - | Public entry points (luminance array or span, SKBitmap, stream and its async form) | [MicroQRCodeDecoder.DecodeImageSymbols](../../../src/FeatherQR/MicroQRCodeDecoder.cs) / [MicroQRCodeDecoderExtensions.DecodeSymbols](../../../src/FeatherQR.SkiaSharp/MicroQRCodeDecoderExtensions.cs) (rendering package) |

Reference tests: [SingleFinderSymbolsDecodeTest](../../../tests/FeatherQR.Tests/Shared/SingleFinderSymbolsDecodeTest.cs) (sheets of symbols through every pass, room, cancellation), [FinderCandidatesOneRowPassParityTest](../../../tests/FeatherQR.Tests/Shared/FinderCandidatesOneRowPassParityTest.cs) (the one-pass lists against the two scans), [SingleFinderDecodeImageSymbolsTest](../../../tests/FeatherQR.Tests/Shared/SingleFinderDecodeImageSymbolsTest.cs) (the public forms), [LuminanceSizeArgumentTest](../../../tests/FeatherQR.Tests/Shared/LuminanceSizeArgumentTest.cs) (the size and buffer checks), [ImageStreamDecodeTest](../../../tests/FeatherQR.Tests/Rendering/ImageStreamDecodeTest.cs) (the stream reads), [DecodeAllocationTest](../../../tests/FeatherQR.Tests/Shared/DecodeAllocationTest.cs) (steady-state allocation of both result forms).

## Data Model and Serialization

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Bit-packed core matrix with a virtual quiet zone (the spec's quiet zone is 2 modules) | [MicroQRCodeData](../../../src/FeatherQR/MicroQRCodeData.cs) |
| - | "QRX" serialization container (magic + symbol type + width + height + packed bits), refusing a format word a generator does not write for the version | [MicroQRCodeData.GetRawData](../../../src/FeatherQR/MicroQRCodeData.cs) |
| - | `EccLevel` and `MaskPattern` read from the format information, without the decoder's table | [MicroQRCodeData](../../../src/FeatherQR/MicroQRCodeData.cs), [MicroQRConstants.TryMatchFormatWord](../../../src/FeatherQR/Internals/MicroQR/MicroQRConstants.cs) |

Reference tests: [MicroQRCodeDataUnitTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRCodeDataUnitTest.cs).

## Maintenance Notes

- When adding or moving a spec-referenced implementation, update this map. Keep details (bit layouts, formulas, constraints) in the code comment next to the implementation, not here.
- [MicroQRMatrixExtractionTest](../../../tests/FeatherQR.Tests/MicroQR/MicroQRMatrixExtractionTest.cs) stays as an encoder-side consistency check with its own extraction code, independent of the decoder. External-encoder fixtures and the oracle matrix are tracked in the [fixture record](qrcode-test-fixtures.md).
- Components marked "shared across symbologies" live outside `Internals/MicroQR`. The split is defined in [QR Symbology Architecture](qrcode-symbologies.md).
- A change that adds, removes or reorders a decode stage or retry also updates this map's decode diagrams, the image decoder's pipeline remarks and the decode figures in the [design record](microqr-decoder.md#image-decode-figures). For the figures, rerun `dotnet run tools/decode_figures.cs -- .github/docs/images`, then recheck each figure's box states and notes against the code. A change inside a stage, such as a tolerance or a gate, can also flip a box's state, and the tool checks the decodes, not the box states.
