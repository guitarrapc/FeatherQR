# rMQR Spec-to-Code Map (ISO/IEC 23941)

This document maps each part of the rMQR Code specification (ISO/IEC 23941, versions R7x43-R17x139) to its implementation. [rMQR Encoder](rmqr-encoder.md) is the design record for the public API, the symbol parameter tables and the encoder's decisions, and [rMQR Decoder](rmqr-decoder.md) is the decoder's. [QR Symbology Architecture](qrcode-symbologies.md) describes the document set and the shared and per-symbology components.

It is a map, not a copy of the spec. Normative details (bit layouts, formulas, edge-case constraints) and the reasons for implementation choices are in code comments next to the implementation, where they stay in sync with the code. A row whose parameters were verified against external oracles says so, and the design record holds that verification.

## Encoding Pipeline Overview

```
Text ──> Mode analysis ──> Version fit ──> Data encoding ──> ECC per block ──> Interleave ──> Module placement ──> Fixed mask ──> Format info (×2)
```

rMQR has one data mask pattern, so no stage evaluates or selects a mask. Codewords are interleaved by block as in Standard QR.

## Decoding Pipeline Overview (matrix level)

```
Module matrix ──> core located ──> version from width × height ──> format information (both copies, filtered by that version)
              ──> codeword extraction and unmasking ──> deinterleave and Reed-Solomon per block ──> bitstream decode ──> text
```

The public entry, [RmQRCodeDecoder](../../../src/FeatherQR/RmQRCodeDecoder.cs), takes `RmQRCodeData`, a module matrix with its width and height, or a span. Diagnostics are in [RmQRCodeDecodeInfo](../../../src/FeatherQR/RmQRCodeDecodeInfo.cs).

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Core located: the bounding box of the dark modules, which must be an rMQR size | [RmQRCodeDecoder.TryLocateCore](../../../src/FeatherQR/RmQRCodeDecoder.cs) |
| - | Version from width × height | [RmQRMatrixDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRMatrixDecoder.cs) |
| Section 7.9 | Format information: two 18-bit copies, each matched against its 64 valid words, counted only when they encode the version of the width × height | [RmQRFormatInformationDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRFormatInformationDecoder.cs) (`TryDecodeCopy` / `TryDecode(…, expectedVersion, …)`) |
| Section 7.7 | Codeword extraction and unmasking, through the encoder's function-module predicate and mask | [RmQRMatrixDecoder.ExtractCodewords](../../../src/FeatherQR/Internals/RmQR/RmQRMatrixDecoder.cs), with the [RmQRMatrixDecoder.Simd](../../../src/FeatherQR/Internals/RmQR/RmQRMatrixDecoder.X86.cs), [RmQRMatrixDecoder.Simd.Arm](../../../src/FeatherQR/Internals/RmQR/RmQRMatrixDecoder.Arm64.cs) and [RmQRMatrixDecoder.Vector128](../../../src/FeatherQR/Internals/RmQR/RmQRMatrixDecoder.Vector128.cs) tiers. All four tiers against the naive reference: [RmQRExtractCodewordsParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRExtractCodewordsParityTest.cs) |
| Section 7.5 / 8 | Deinterleave and Reed-Solomon per block | [EccBlockDecoder](../../../src/FeatherQR/Internals/BinaryDecoders/EccBlockDecoder.cs) over [EccBinaryDecoder](../../../src/FeatherQR/Internals/BinaryDecoders/EccBinaryDecoder.cs), both shared with Standard QR. Inverse of the interleaver: [EccBlockDecoderTest](../../../tests/FeatherQR.Tests/Shared/EccBlockDecoderTest.cs) |
| Table 8 (correction capacity) | Per-block correction cap, `t = ⌊ecc/2⌋` in all 64 entries. The values are inferred from the block structure and zxing-cpp's behaviour, not read from the standard (an open item in [rMQR Decoder](rmqr-decoder.md) Decisions) | [RmQRConstants.GetErrorCorrectionCapacity](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs), enforced by [EccBlockDecoder](../../../src/FeatherQR/Internals/BinaryDecoders/EccBlockDecoder.cs) with the capacity passed in by [RmQRMatrixDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRMatrixDecoder.cs). Rows: [RmQRConstantsUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConstantsUnitTest.cs). Full-strength correction: [RmQRCodeDecoderRobustnessTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeDecoderRobustnessTest.cs) |
| Table 3 / Section 7.4 | Bitstream decode: 3-bit mode indicators, count indicators per version, terminator `000`, ECI, Kanji through the shared JIS X 0208 table | [RmQRBinaryDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryDecoder.cs), with the ECI designator read by the shared `SegmentDecoders.ReadEciDesignator` |
| Section 7.4.8 | FNC1 in first (`101`) and second (`110`) position, as in Standard QR | Decode: [RmQRBinaryDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryDecoder.cs), [SegmentDecoders.DecodeAlphanumericPayloadFnc1](../../../src/FeatherQR/Internals/BinaryDecoders/SegmentDecoders.cs) (shared across symbologies), reported through [Fnc1Mode](../../../src/FeatherQR/Fnc1Mode.cs) on [RmQRCodeDecodeInfo](../../../src/FeatherQR/RmQRCodeDecodeInfo.cs). Decision: [rMQR Decoder](rmqr-decoder.md#decisions). Encode: [RmQRBinaryEncoder.Fnc1.cs](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryEncoder.Fnc1.cs), [TextAnalyzer.Fnc1.cs](../../../src/FeatherQR/Internals/TextAnalyzer.Fnc1.cs), [RmQRVersionSelector.TrySelectFnc1](../../../src/FeatherQR/Internals/RmQR/RmQRVersionSelector.cs), [RmQRSegmentPlanner.Fnc1.cs](../../../src/FeatherQR/Internals/RmQR/RmQRSegmentPlanner.Fnc1.cs), [RmQRCodeGenerator.Fnc1.cs](../../../src/FeatherQR/RmQRCodeGenerator.Fnc1.cs). Rules: [rMQR Encoder](rmqr-encoder.md#fnc1) |
| Section 7.4.3-7.4.5 | Segment payload decoding (numeric, alphanumeric, byte) | [SegmentDecoders](../../../src/FeatherQR/Internals/BinaryDecoders/SegmentDecoders.cs), shared across symbologies |

Reference tests: [RmQRFormatInformationDecoderUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRFormatInformationDecoderUnitTest.cs) (all 2^18 inputs on both sides, the choice between two copies), [RmQRFormatCopyEarlyExitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRFormatCopyEarlyExitTest.cs) (the image decoder's early-exit reads against the full read), [RmQRBinaryDecoderUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRBinaryDecoderUnitTest.cs) (oracle vectors, round trips, ECI, Kanji, truncation), [RmQRCodeDecoderRoundTripTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeDecoderRoundTripTest.cs) (every version, level, mode and overload), [RmQRCodeDecoderRobustnessTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeDecoderRobustnessTest.cs) (damage per class), [RmQrFixtureTest](../../../tests/FeatherQR.Tests/RmQr/RmQrFixtureTest.cs) (external-encoder corpus), [Fnc1RmQRDecodeTest](../../../tests/FeatherQR.Tests/RmQr/Fnc1RmQRDecodeTest.cs), [Fnc1FixtureTest](../../../tests/FeatherQR.Tests/Shared/Fnc1FixtureTest.cs) (the committed rMQR FNC1 corpus).

## Text Analysis and Encoding Modes

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 7.4.1 | Mode detection (Numeric / Alphanumeric / Byte) | [TextAnalyzer.Analyze](../../../src/FeatherQR/Internals/TextAnalyzer.cs), shared across symbologies |
| Table 2 | Mode indicators, 3 bits for every mode (FNC1's `101` and `110` included), terminator `000` | [RmQRConstants](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs) (`ModeIndicatorLength`, `GetModeIndicatorValue`, `TerminatorLength`) |
| Table 3 | Character count indicator widths per version and mode (verified against oracle bit streams and a published transcription) | [RmQRConstants.GetCountIndicatorLength](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs), `GetKanjiCountIndicatorLength` for Kanji. All 128 widths: `CountIndicatorWidths_AreTheNarrowestThatHoldTheirMaximumCount` in [RmQRConstantsUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConstantsUnitTest.cs). The transcription: [RmQRBinaryEncoderKanjiTest](../../../tests/FeatherQR.Tests/RmQr/RmQRBinaryEncoderKanjiTest.cs) |
| Section 7.4.3-7.4.5 | Numeric / Alphanumeric / Byte segment bit streams | [RmQRBinaryEncoder](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryEncoder.cs). Parity: `RmQRBinaryEncoderParityTest`, `RmQRBinaryEncoderKernelParityTest`, `RmQRBinaryEncoderWriterReferenceTest` |
| Section 7.4.9 | Terminator (shortened at capacity), byte alignment, pad codewords 0xEC/0x11 | [RmQRBinaryEncoder.EncodeDataCodewords](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryEncoder.cs) |
| Section 7.4.2 / 7.4.6 | ECI: text writes assignments 3 (ISO-8859-1) and 26 (UTF-8), bytes any assignment from 0 to 999999, decode parses every assignment | [RmQRBinaryEncoder](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryEncoder.cs), [RmQRBinaryDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryDecoder.cs). Decision: [rMQR Encoder](rmqr-encoder.md) |
| Section 7.4.7 | Kanji mode (JIS X 0208), written only with `AllowKanji` ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written), [Mixed-mode segmentation](rmqr-encoder.md#mixed-mode-segmentation)) | [RmQRBinaryDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryDecoder.cs), [ShiftJisKanjiTable](../../../src/FeatherQR/Internals/ShiftJisKanjiTable.cs), `RmQRBinaryEncoder.WriteKanji` through the shared `ShiftJisKanjiReverseTable`, [RmQRVersionSelector](../../../src/FeatherQR/Internals/RmQR/RmQRVersionSelector.cs). Scope: [QR Symbology Architecture](qrcode-symbologies.md). Writers, capacity and round trips: [RmQRBinaryEncoderKanjiTest](../../../tests/FeatherQR.Tests/RmQr/RmQRBinaryEncoderKanjiTest.cs) |
| Section 7.4 (segment sequence) | Several segments in one symbol, each with its own mode and count indicator (`RmQRSegmentation.Optimal` by default) | [RmQRSegmentPlanner](../../../src/FeatherQR/Internals/RmQR/RmQRSegmentPlanner.cs) and [RmQRBinaryEncoder.EncodeDataCodewordsSegmented](../../../src/FeatherQR/Internals/RmQR/RmQRBinaryEncoder.Segmented.cs), option [RmQRSegmentation](../../../src/FeatherQR/RmQRSegmentation.cs), cost model [ModeSegmenter](../../../src/FeatherQR/Internals/ModeSegmenter.cs), shared with Standard QR and Micro QR. Rationale and bounds: [rMQR Encoder](rmqr-encoder.md#mixed-mode-segmentation) |

Reference tests: [RmQRBinaryEncoderUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRBinaryEncoderUnitTest.cs) (golden vectors, and data codewords equal to those of every committed libzint and qrtool symbol), [RmQRBinaryEncoderParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRBinaryEncoderParityTest.cs) (against `RmQRNaiveReference.NaiveDataCodewords`), [RmQRSegmentPlannerUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRSegmentPlannerUnitTest.cs) (the optimum against an independent dynamic program), [RmQRBinaryEncoderSegmentedTest](../../../tests/FeatherQR.Tests/RmQr/RmQRBinaryEncoderSegmentedTest.cs) (against `RmQRNaiveReference.NaiveSegmentedDataCodewords`), [RmQRSegmentationTest](../../../tests/FeatherQR.Tests/RmQr/RmQRSegmentationTest.cs) (end to end), [RmQRCodeGeneratorBytesTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeGeneratorBytesTest.cs) (bytes input). The Kanji plan's program, bounds and output are tested in [ModeSegmenterKanjiParityTest](../../../tests/FeatherQR.Tests/Shared/ModeSegmenterKanjiParityTest.cs), [KanjiPlanBoundsTest](../../../tests/FeatherQR.Tests/Shared/KanjiPlanBoundsTest.cs) and [KanjiOptimalTest](../../../tests/FeatherQR.Tests/Shared/KanjiOptimalTest.cs).

## Capacity and Symbol Tables

| Spec reference | Topic | Implementation |
|---|---|---|
| Table 1 / 6 | The 32 versions: heights 7/9/11/13/15/17 × widths 27/43/59/77/99/139 (width 27 only with heights 11 and 13), indexed 0-31 in height-major order (verified against all 32 oracle symbols) | [RmQRConstants](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs) (`GetHeight` / `GetWidth` / `TryGetVersion`), public [RmQRVersion](../../../src/FeatherQR/RmQRVersion.cs) (value = index + 1) and [RmQREccLevel](../../../src/FeatherQR/RmQREccLevel.cs) (value = format ECC bit) |
| Table 8 | Total codewords, data codewords and Reed-Solomon blocks per version × ECC (M/H) (verified against the free-module count and an oracle encoder's capacities) | [RmQRConstants.GetEccInfo](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs) (shared `ECCInfo`), `GetTotalCodewordCount`, `GetRemainderBitCount` |
| Table 7 | Data capacity per version × ECC × mode (verified against qrtool) | [RmQRVersionSelector.GetMaxDataLength / GetRequiredBits / Fits](../../../src/FeatherQR/Internals/RmQR/RmQRVersionSelector.cs) |
| - | Vertical timing and alignment column positions per width (verified through the free-module count) | [RmQRConstants.GetAlignmentColumns](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs) |
| - | Version fit: exact version, `RmQRFitStrategy` (MinimizeArea / MinimizeWidth / MinimizeHeight), `RmQRHeight` constraint | [RmQRVersionSelector.Select / TrySelect / IsBetter](../../../src/FeatherQR/Internals/RmQR/RmQRVersionSelector.cs), public [RmQRFitStrategy](../../../src/FeatherQR/RmQRFitStrategy.cs) and [RmQRHeight](../../../src/FeatherQR/RmQRHeight.cs), used by [RmQRCodeGenerator](../../../src/FeatherQR/RmQRCodeGenerator.cs). `TrySelect` and `RmQRSegmentPlanner.TrySelectVersion` back `TryGetRequiredBufferSize`. Semantics: [rMQR Encoder](rmqr-encoder.md) |

Reference tests: [RmQRConstantsUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConstantsUnitTest.cs) (structural invariants of the tables and format words), [RmQRConstantsOracleTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConstantsOracleTest.cs) (every committed libzint and qrtool symbol against the tables), both on the naive helpers in [RmQRNaiveReference](../../../tests/FeatherQR.Tests/RmQr/RmQRNaiveReference.cs). [RmQRVersionSelectorUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRVersionSelectorUnitTest.cs) (capacities, fit tables per strategy, tie-breaks, errors), [RmQRCodeGeneratorUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeGeneratorUnitTest.cs) (the public API), [TryGetRequiredBufferSizeTest](../../../tests/FeatherQR.Tests/Shared/TryGetRequiredBufferSizeTest.cs) (the reported size is the size the encode fills). In the external gate, `tools/QRInteropFixtures -- spot-check-rmqr`, zxing-cpp reads every symbol with matching text, bytes, version and ECC.

## Error Correction (Reed-Solomon)

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 7.5 | Reed-Solomon over GF(256), 0x11D, per block. ECC codewords per block ∈ {7,8,9,10,12,14,16,18,20,22,24,26,28,30} | [EccBinaryEncoder.CalculateECC](../../../src/FeatherQR/Internals/BinaryEncoders/EccBinaryEncoder.cs), shared across symbologies. [RmQRCodewordEncoder.AssembleFinalMessage](../../../src/FeatherQR/Internals/RmQR/RmQRCodewordEncoder.cs) through `EccBinaryEncoder.CalculateECCBlocks` ([standardqr-encoder.md](standardqr-encoder.md)). Every block layout against a per-block division: [EccBinaryEncoderBlocksParityTest](../../../tests/FeatherQR.Tests/Shared/EccBinaryEncoderBlocksParityTest.cs) |
| Section 7.6 | Block interleaving: data, then ECC, blocks differing by at most one data codeword, zero remainder bits (verified against oracle bit streams) | [BinaryInterleaver](../../../src/FeatherQR/Internals/BinaryEncoders/BinaryInterleaver.cs), shared across symbologies, with `RmQRConstants.GetRemainderBitCount` passed in by `RmQRCodewordEncoder` |

Reference tests: [RmQRCodewordEncoderUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodewordEncoderUnitTest.cs) (the final message against the naive reference and the committed libzint and qrtool symbols), [BinaryInterleaverParityTest](../../../tests/FeatherQR.Tests/Shared/BinaryInterleaverParityTest.cs) (shared), [RmQRMatrixExtractionTest](../../../tests/FeatherQR.Tests/RmQr/RmQRMatrixExtractionTest.cs) (placement, inverse walk, deinterleave and ECC recomputed, every version and level).

## Module Placement

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 6.3 | Function patterns: finder with separators, sub-finder, timing patterns on all four edges, corner patterns, vertical timing columns with alignment patterns at their ends | [RmQRModulePlacer.PlaceFunctionModules](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs) |
| - | Function region predicate (shared by placer, extraction test and decoder) | [RmQRModulePlacer.IsFunctionModule](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs) |
| Section 7.7 | Two-column zigzag data placement (verified against oracle bit streams) | [RmQRModulePlacer.PlaceData](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs) |
| - | Fast placement from per-version tables, a strided overload and an ARM64 transpose tier ([RmQRModulePlacer.Arm64.cs](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.Arm64.cs)) | [RmQRModulePlacer.PlaceSymbol](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs) (`PlaceSymbolReference` keeps the per-module painters) |

Reference tests: [RmQRModulePlacerUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRModulePlacerUnitTest.cs) (function patterns, and every committed libzint and qrtool symbol reproduced module for module), [RmQRMatrixExtractionTest](../../../tests/FeatherQR.Tests/RmQr/RmQRMatrixExtractionTest.cs) (placement read back through a naive walk), [RmQRModulePlacerParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRModulePlacerParityTest.cs) (the fast path, the strided overload and the ARM64 tier against the reference painters, and the undersized-buffer contracts).

## Data Masking

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 7.8 | Single mask pattern `((row ⁄ 2) + (col ⁄ 3)) mod 2 = 0` on data modules only, with no evaluation or selection (verified against oracle symbols) | [RmQRModulePlacer.GetMaskBit](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs) |

## Format Information

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 7.9 | 6 data bits (ECC level bit + 5-bit version index), BCH(18,6), two copies, each XOR-masked with its own constant (verified against the copies of all 64 version × ECC oracle symbols) | [RmQRConstants.GetFormatBits](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs) |
| Section 7.9.1 | Placement: one copy beside the finder separator, one beside the sub-finder (verified), each bit's module defined in one place | [RmQRConstants.GetFormatBlock, GetFormatTail, GetFormatModule, IsFormatModule](../../../src/FeatherQR/Internals/RmQR/RmQRConstants.cs), written by [RmQRModulePlacer.PlaceFormat](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs) |

Reference tests: [RmQRConstantsUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConstantsUnitTest.cs) (64 words against a naive BCH reference, pairwise distance), [RmQRConstantsOracleTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConstantsOracleTest.cs) (both copies of every external symbol), [RmQRModulePlacerUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRModulePlacerUnitTest.cs) (both copies read back), [RmQRFormatPositionTest](../../../tests/FeatherQR.Tests/RmQr/RmQRFormatPositionTest.cs) (each bit's module, and the matrix and image decoders' readers).

## Image Rendering

| Spec reference | Topic | Implementation |
|---|---|---|
| Section 6.3.9 | Quiet zone: 2 modules, the options default | [RmQRCodeGeneratorOptions.QuietZoneSize](../../../src/FeatherQR/RmQRCodeGeneratorOptions.cs) |
| - | High-level image builder (PNG/JPEG/WEBP/SVG), with `WithWidth` and no icon overlay. In the static helpers, `size` is the image width | [RmQRCodeImageBuilder](../../../src/FeatherQR.SkiaSharp/RmQRCodeImageBuilder.cs), base in [SymbolImageBuilderBase](../../../src/FeatherQR.SkiaSharp/SymbolImageBuilderBase.cs) |
| - | Rectangular canvas layout: an explicit canvas size letterboxes the symbol at a uniform module scale, and a width alone (default 512) sets the height from the aspect ratio | [QRImageLayout](../../../src/FeatherQR.SkiaSharp/Internals/QRImageLayout.cs), shared by all three symbologies |
| - | Low-level canvas rendering through the shared `IModuleMatrixView` views, letterboxed into the area | [SymbolRenderer.Render (RmQRCodeData overload)](../../../src/FeatherQR.SkiaSharp/SymbolRenderer.cs), views in [ModuleMatrixView](../../../src/FeatherQR/Internals/ModuleMatrixView.cs) |

Reference tests: [RmQRCodeImageBuilderUnitTest](../../../tests/FeatherQR.Tests/Rendering/RmQRCodeImageBuilderUnitTest.cs) (every module centre for all 32 versions and both levels, canvas and option cases), [QrImageBuilderApiParityTest](../../../tests/FeatherQR.Tests/Rendering/QrImageBuilderApiParityTest.cs) (the three builders' public surfaces).

## Image Detection and Sampling

Each scan of the [shared image decode passes](qrcode-symbologies.md#image-decode-passes) runs this path on its ranked finder candidates. The passes and the scans are drawn in that section.

```
Ranked finder candidates: the scan's most confirmed first
└─ Each candidate, within a budget of decodes
   ├─ Axis-aligned frames (module sizes of one pixel or more), the finder centre refined
   ├─ The finder's outline, off the inner edges of its light ring, seeded from the angular sweep's frames: its
   │  eight frames, each whose finder-side format copy decodes having its perimeter traced ──> grid decode
   └─ Arbitrary orientation, unless the candidate is a Standard QR symbol's finder: the frames of each axis pair
      from the angular sweep, each with its centre refined
Each axis-aligned or sweep frame: four right angles, each also with its axes swapped (mirror)
├─ Low density: module boundaries read off the timing lines; the size they count names the version ──> matrix decode
└─ Finder-side format copy, at the measured scale, then, at small module sizes, at scales a few percent off
   (an exact codeword there); a scale whose copy reads names the version, and with it the width and height
   ├─ Sub-finder located near the corner the version predicts, its centre refined
   │  ├─ Isotropic grid: rotation and one scale from the finder to the sub-finder ──> grid decode
   │  └─ Anisotropic grid: a scale per axis ──> grid decode
   ├─ Perimeter trace from the frame, when its copy read an exact codeword: the top row, left column and bottom
   │  row followed run by run from the finder, one homography fitted to every edge met ──> grid decode
   │  ├─ Bent grid, once per candidate per left-walk policy, if an edge point lies far enough off the fitted
   │  │  plane or a column bows: each column moved onto the top and bottom rows' edge points, each row
   │  │  across the width by the left and right columns' bow ──> grid decode
   │  ├─ Local-step trace and planar grid when a trend was used and the frame has not read ──> grid decode
   │  └─ If the left walk turned and the frame failed, one retry per candidate without turning the left walk
   ├─ Perspective search, once an anchored grid gets past its format information: two projective coefficients
   │  and the row axis's shear, each gated by the sub-finder-side format copy and the edge timing rows
   │  ──> grid decode
   └─ Unrefined frame, when no anchored grid got past its format information ──> grid decode
   The scales stop once a grid anchored on the sub-finder gets past its format information

Perimeter trace: each dark run of the edge's timing pattern found where the last runs' step puts it, its
two ends and the symbol's outer edge beside it. A missed run can switch a row to a trend based on earlier
near ends. Both outline and other traced frames can retry with the local step when a trend was used and the
frame has not read. If the left walk turned and the frame still fails, one frame per candidate can retry with the left direction unchanged. A run whose far end was missed can still supply edge points using the pitch between near ends.

Grid decode: the grid through the matrix level, followed by a coverage re-read when eligible
A read ends the scan; one too long for the destination ends its candidate, and the scan once the other candidates
of its finder scan have run (the shared candidate scan: qrcode-symbologies.md, single-finder candidate scan)
```

| Spec reference | Topic | Implementation |
|---|---|---|
| - | SKBitmap to 8-bit luminance (BT.601, alpha composited against white) | [LuminanceConverter](../../../src/FeatherQR/LuminanceConverter.cs), [LuminanceConverter.X86](../../../src/FeatherQR/LuminanceConverter.X86.cs), [LuminanceConverter.Arm64](../../../src/FeatherQR/LuminanceConverter.Arm64.cs), [LuminanceConverter.Simd](../../../src/FeatherQR/LuminanceConverter.Simd.cs), shared across symbologies and public. Parity: [LuminanceConverterParityTest](../../../tests/FeatherQR.Tests/Rendering/LuminanceConverterParityTest.cs), [LuminanceConverterVector128ParityTest](../../../tests/FeatherQR.Tests/Rendering/LuminanceConverterVector128ParityTest.cs) |
| - | Passes ([Image decode passes](qrcode-symbologies.md#image-decode-passes)), the inverted pass through the shared [LuminanceInverter](../../../src/FeatherQR/Internals/ImageDecoders/LuminanceInverter.cs) | [ImageDecodePasses](../../../src/FeatherQR/Internals/ImageDecoders/ImageDecodePasses.cs), shared across symbologies, over [RmQRImageDecoder.SymbolPass](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs). Passes: [ImageDecodePassesTest](../../../tests/FeatherQR.Tests/Shared/ImageDecodePassesTest.cs) |
| - | Global threshold (Otsu) | [Binarizer](../../../src/FeatherQR/Internals/ImageDecoders/Binarizer.cs), shared across symbologies |
| - | Regional binarization, when neither polarity of the global threshold reads or gives a verdict | [LocalBinarizer](../../../src/FeatherQR/Internals/ImageDecoders/LocalBinarizer.cs), [RegionalRetry](../../../src/FeatherQR/Internals/ImageDecoders/RegionalRetry.cs), shared across symbologies. Parity: [LocalBinarizerParityTest](../../../tests/FeatherQR.Tests/Shared/LocalBinarizerParityTest.cs), retry: [RegionalRetryTest](../../../tests/FeatherQR.Tests/Shared/RegionalRetryTest.cs), decode: [UnevenLightingDecodeTest](../../../tests/FeatherQR.Tests/Shared/UnevenLightingDecodeTest.cs) |
| - | Ranked finder candidates from the [shared candidate scan](qrcode-symbologies.md#single-finder-candidate-scan) and the [shared finder check](qrcode-symbologies.md#internal-organization), each within a budget of decodes | [FinderPatternFinder.FindCandidates, RankByConfirmation](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs), shared across symbologies. The candidate and its budget: [RmQRImageDecoder.DecodeCandidate](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs). The candidate order, the skip and the result: [CandidateScan](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.cs) over [SearchResult](../../../src/FeatherQR/Internals/ImageDecoders/SearchResult.cs) (`ReportRule.Furthest`), shared across symbologies. Rules: [SearchResultTest](../../../tests/FeatherQR.Tests/Shared/SearchResultTest.cs), [CandidateScanTest](../../../tests/FeatherQR.Tests/Shared/CandidateScanTest.cs). A candidate inside a symbol read: [SymbolGeometry.AnyContains](../../../src/FeatherQR/Internals/ImageDecoders/SymbolGeometry.cs), shared across symbologies. A read that does not fit: [DestinationContractTest](../../../tests/FeatherQR.Tests/Shared/DestinationContractTest.cs), [SymbolGeometryContainsTest](../../../tests/FeatherQR.Tests/Shared/SymbolGeometryContainsTest.cs) |
| - | Axis-aligned frames, the finder centre refined, each axis pair giving eight frames (four right angles, each with its axes swapped) | [RmQRImageDecoder.TryFrames](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), [FinderAxisEstimator.RefineModuleSize](../../../src/FeatherQR/Internals/ImageDecoders/FinderAxisEstimator.cs), [ConcentricCentroid](../../../src/FeatherQR/Internals/ImageDecoders/ConcentricCentroid.cs), shared across symbologies |
| - | Finder outline, off the inner edges of its light ring | [FinderOutline](../../../src/FeatherQR/Internals/ImageDecoders/FinderOutline.cs), shared across symbologies, [RmQRImageDecoder.TryMeasureOutline, TryOutlineFrames](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs). [FinderOutlineTest](../../../tests/FeatherQR.Tests/Shared/FinderOutlineTest.cs) |
| - | Arbitrary orientation: the frames of each axis pair from the angular sweep | [RmQRImageDecoder.DecodeCandidate](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), [FinderAxisEstimator.FindOrientationCandidates](../../../src/FeatherQR/Internals/ImageDecoders/FinderAxisEstimator.cs), shared with Micro QR |
| - | A Standard QR symbol's finder is not searched: asked before the search that costs most, by a test the public decoders hand over, and the three finders kept for the rest of the call | The question and what is kept: [StandardFinderJudge, StandardFinders](../../../src/FeatherQR/Internals/ImageDecoders/StandardFinders.cs), asked in [RmQRImageDecoder.DecodeCandidate](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), answered without the test for a kept finder in [CandidateScan](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.cs) and [CandidateScan.Symbols](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.Symbols.cs). The test: [QRImageDecoder.AreSymbolFinders](../../../src/FeatherQR/Internals/StandardQR/QRImageDecoder.SymbolFinders.cs), handed over by [StandardQRFinders](../../../src/FeatherQR/StandardQRFinders.cs). [StandardFinderJudgeTest](../../../tests/FeatherQR.Tests/Shared/StandardFinderJudgeTest.cs), `tools/mutants/standard-finder-judge.tsv` |
| - | Low density: module boundaries read off the timing lines, the size they count naming the version | [RmQRImageDecoder.TryBoundaryFrame, TryReadModuleBoundaries](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), [ModuleBoundaryReader](../../../src/FeatherQR/Internals/ImageDecoders/ModuleBoundaryReader.cs), shared across symbologies. Decode: [ModuleBoundaryReaderTest](../../../tests/FeatherQR.Tests/Shared/ModuleBoundaryReaderTest.cs) (`RmQR_CrispTurnedOrMirrored_Decodes`). Crisp builder renders at 1 to 1.5 px/module: [FractionalLowDensityDecodeTest](../../../tests/FeatherQR.Tests/Shared/FractionalLowDensityDecodeTest.cs) |
| Section 7.9 | Finder-side format copy, at the measured scale and at scales a few percent off, naming the version | [RmQRImageDecoder.TryFrame, ReadFormatCopy](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), [RmQRFormatInformationDecoder.TryDecodeCopy](../../../src/FeatherQR/Internals/RmQR/RmQRFormatInformationDecoder.cs) |
| Section 6.3.2 | Sub-finder located near the corner the version predicts | [RmQRImageDecoder.TryLocateSubFinder](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs) |
| - | Isotropic and anisotropic grids | [RmQRImageDecoder.TryScaledFrame](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs) |
| Section 6.3.3 | Perimeter trace and bent grid ([Lost timing stretch](rmqr-decoder.md#decisions), [Long-axis bend](rmqr-decoder.md#decisions)) | [RmQRImageDecoder.TryTracePerimeter, TryNearestCrossing, EdgeTrend](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.PerimeterTrace.cs), [ProjectiveFit](../../../src/FeatherQR/Internals/ImageDecoders/ProjectiveFit.cs) (shared), [RmQRImageDecoder.TryBendToEdges, TryBentGrid](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.BentGrid.cs). Tests: [RmQRPerimeterTraceTest](../../../tests/FeatherQR.Tests/RmQr/RmQRPerimeterTraceTest.cs), [ProjectiveFitTest](../../../tests/FeatherQR.Tests/Shared/ProjectiveFitTest.cs), the crossing search: [RmQRNearestCrossingParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRNearestCrossingParityTest.cs). Decode: [RmQRStrongKeystoneDecodeTest](../../../tests/FeatherQR.Tests/RmQr/RmQRStrongKeystoneDecodeTest.cs), through a lens: [RmQRLensDistortionDecodeTest](../../../tests/FeatherQR.Tests/RmQr/RmQRLensDistortionDecodeTest.cs), bent about the long axis: [RmQRLongAxisBendDecodeTest](../../../tests/FeatherQR.Tests/RmQr/RmQRLongAxisBendDecodeTest.cs) |
| - | Perspective search over two projective coefficients and the row axis's shear | [RmQRImageDecoder.TryPerspectiveVariants](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), its grids and the gate on the sub-finder-side format copy: [PerspectiveSearch, ScreenGrids](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.PerspectiveSearch.cs), in vectors in [RmQRImageDecoder.Vector128](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.Vector128.cs) and [Vector256](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.Vector256.cs). An exact repeat of one of the last eight that failed is not run: [FailedSearch](../../../src/FeatherQR/Internals/ImageDecoders/FailedSearch.cs), shared, its room given by the scan ([CandidateScanTest](../../../tests/FeatherQR.Tests/Shared/CandidateScanTest.cs)). [RmQRPerspectiveSearchParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRPerspectiveSearchParityTest.cs), `tools/mutants/rmqr-perspective-search.tsv` |
| Section 6.3.3 | Edge timing rows, the perspective search's check far from the anchors | [RmQRImageDecoder.EdgeTimingRows, TimingRowsAgree](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.PerspectiveSearch.cs), in vectors in [RmQRImageDecoder.Vector128](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.Vector128.cs). [RmQRPerspectiveSearchParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRPerspectiveSearchParityTest.cs) |
| - | Unrefined frame, when no anchored grid got past its format information | [RmQRImageDecoder.TryScaledFrame](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs) |
| - | Grid decode: sampling through the projective transform, then the matrix level, each decode spending one of the candidate's budget | [RmQRImageDecoder.Attempt](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), [PerspectiveTransform](../../../src/FeatherQR/Internals/ImageDecoders/PerspectiveTransform.cs), shared. The sampler: [RmQRImageDecoder.SampleGrid](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs). Parity: [RmQRSampleGridParityTest](../../../tests/FeatherQR.Tests/RmQr/RmQRSampleGridParityTest.cs) |
| - | Fast effort: a grid that is the symbol's and fails at its data leaves its candidate one decode | [RmQRImageDecoder.Attempt, IsSymbolsGrid, FixedEdgesLieOnGrid](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs), [RmQRModulePlacer.GetFixedModuleMask](../../../src/FeatherQR/Internals/RmQR/RmQRModulePlacer.cs). [RmQRConfirmedGridTest](../../../tests/FeatherQR.Tests/RmQr/RmQRConfirmedGridTest.cs), `tools/mutants/rmqr-confirmed-grid.tsv` |
| - | Coverage re-read (grey levels) | [GridRead](../../../src/FeatherQR/Internals/ImageDecoders/GridRead.cs), [LuminanceSampler](../../../src/FeatherQR/Internals/ImageDecoders/LuminanceSampler.cs), shared across symbologies. The budget: [RmQRImageDecoder.Attempt, TransformGrid](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs). The gate and the decode returned: [GridReadTest](../../../tests/FeatherQR.Tests/Shared/GridReadTest.cs). A read that does not fit is not read again: [DestinationContractTest](../../../tests/FeatherQR.Tests/Shared/DestinationContractTest.cs) |
| - | Public image entry points (SKBitmap / luminance span / caller-supplied text destination) | [RmQRCodeDecoderExtensions](../../../src/FeatherQR.SkiaSharp/RmQRCodeDecoderExtensions.cs) `TryDecode(SKBitmap, …)` (rendering package) / [RmQRCodeDecoder](../../../src/FeatherQR/RmQRCodeDecoder.cs) `TryDecodeImage(…)` (core) |

The supported envelope and the reasons for its limits are in the [design record](rmqr-decoder.md#supported). The image detection lessons are in [standardqr-decoder.md](standardqr-decoder.md).

Reference tests: [RmQRCodeDecoderImageTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeDecoderImageTest.cs) (renders, rotation, mirror, inversion, degradation, other symbologies rejected both ways), [RmQRCodeDecoderPerspectiveTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeDecoderPerspectiveTest.cs) (keystone envelope), [RmQRStrongKeystoneDecodeTest](../../../tests/FeatherQR.Tests/RmQr/RmQRStrongKeystoneDecodeTest.cs), [RmQrFixtureTest](../../../tests/FeatherQR.Tests/RmQr/RmQrFixtureTest.cs) (`Decode_PngFixture_*`, the PNG corpus through the image path), [RmQRDamagedFinderNeighborhoodTest](../../../tests/FeatherQR.Tests/RmQr/RmQRDamagedFinderNeighborhoodTest.cs) (damage beside the finder), and a Release-only test of the luminance-span destination overload with a warm pool.

### Image level, every symbol

`RmQRCodeDecoder.DecodeImageSymbols` and `DecodeSymbols` on an `SKBitmap` or a stream run the passes and the path above. The span form stops when the result span fills.

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Every symbol of an image: the strided scan, then the full sweep less its candidates, each candidate outside the symbols read so far decoded through the path above | [CandidateScan.DecodeSymbols](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.Symbols.cs), shared by Micro QR and rMQR, reached through [RmQRImageDecoder.DecodeSymbols](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs). Both lists: [FinderPatternFinder.FindCandidatesStridedAndFullSweep](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs), or for a caller's room [FindCandidatesKeepingRowHits](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs) and [FindCandidatesFullSweepReplaying](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.cs), with [FinderPatternFinder.KeptRows](../../../src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.KeptRows.cs) |
| - | Every symbol of any symbology: Standard QR, then one single-finder scan for Micro QR and rMQR, then Standard QR beside what they read | [MixedImageDecoder](../../../src/FeatherQR/MixedImageDecoder.cs) behind [SymbolDecoder](../../../src/FeatherQR/SymbolDecoder.cs), over [CandidateScan.DecodeSymbols](../../../src/FeatherQR/Internals/ImageDecoders/CandidateScan.Symbols.cs) with [RmQRImageDecoder.CandidateDecoder](../../../src/FeatherQR/Internals/RmQR/RmQRImageDecoder.cs) |
| - | Public entry points (luminance array or span, SKBitmap, stream and its async form) | [RmQRCodeDecoder.DecodeImageSymbols](../../../src/FeatherQR/RmQRCodeDecoder.cs) / [RmQRCodeDecoderExtensions.DecodeSymbols](../../../src/FeatherQR.SkiaSharp/RmQRCodeDecoderExtensions.cs) (rendering package) |

Reference tests: [SingleFinderSymbolsDecodeTest](../../../tests/FeatherQR.Tests/Shared/SingleFinderSymbolsDecodeTest.cs) (sheets of symbols through every pass, room, cancellation), [FinderCandidatesOneRowPassParityTest](../../../tests/FeatherQR.Tests/Shared/FinderCandidatesOneRowPassParityTest.cs) (the one-pass lists against the two scans), [SingleFinderDecodeImageSymbolsTest](../../../tests/FeatherQR.Tests/Shared/SingleFinderDecodeImageSymbolsTest.cs) (the public forms), [LuminanceSizeArgumentTest](../../../tests/FeatherQR.Tests/Shared/LuminanceSizeArgumentTest.cs) (the size and buffer checks), [ImageStreamDecodeTest](../../../tests/FeatherQR.Tests/Rendering/ImageStreamDecodeTest.cs) (the stream reads), [DecodeAllocationTest](../../../tests/FeatherQR.Tests/Shared/DecodeAllocationTest.cs) (steady-state allocation of both result forms).

## Data Model and Serialization

| Spec reference | Topic | Implementation |
|---|---|---|
| - | Bit-packed rectangular core matrix with a virtual quiet zone (the spec quiet zone is 2 modules). `Width` / `Height` include the quiet zone | [RmQRCodeData](../../../src/FeatherQR/RmQRCodeData.cs), packed through the shared [ModuleBitPacker](../../../src/FeatherQR/Internals/ModuleBitPacker.cs). Parity: `ModuleBitPackerParityTest` |
| - | "QRX" serialization container (magic + symbol type 2 + width + height + packed bits), refusing Micro QR and QRR streams and format words a generator does not write for the version | [RmQRCodeData.GetRawData](../../../src/FeatherQR/RmQRCodeData.cs) (array and `IBufferWriter<byte>` overloads) |

Reference tests: [RmQRCodeDataUnitTest](../../../tests/FeatherQR.Tests/RmQr/RmQRCodeDataUnitTest.cs) (dimensions, core accessors, QRX round trips and refusals, zero allocation).

## Maintenance Notes

- When adding or moving a spec-referenced implementation, update this map. Keep details (bit layouts, coordinates, formulas) in the code comment next to the implementation, not here.
- [rMQR Encoder](rmqr-encoder.md) records the oracle verification of the tables: what was checked and how. Those checks are permanent tests. External-encoder fixtures and the oracle matrix are tracked in the [fixture record](qrcode-test-fixtures.md).
- Components marked "shared across symbologies" live outside `Internals/RmQR`. The split is defined in [QR Symbology Architecture](qrcode-symbologies.md).
- A change that adds, removes or reorders a decode stage or retry also updates this map's decode diagrams, the image decoder's pipeline remarks and the decode figures in the [design record](rmqr-decoder.md#image-decode-figures). For the figures, rerun `dotnet run tools/decode_figures.cs -- .github/docs/images`, then recheck each figure's box states and notes against the code. A change inside a stage, such as a tolerance or a gate, can also flip a box's state, and the tool checks the decodes, not the box states.
- ISO/IEC 23941:2022 was read only in its public preview (the table of contents and clauses 1 to 3), which confirms 7.4.8, the clause the code cites, and 7.3.8, which the decoder record cites. Table 2's rows `101` and `110` rest on the implementations, as the FNC1 indicators row of [rmqr-decoder.md](rmqr-decoder.md) records.
