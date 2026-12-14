# Probes behind the image read gap plan

Research for [image-read-gap-plan.md](../image-read-gap-plan.md), measured on 2026-12-10 at commit 66efe8d5, and for four images more on 2026-12-14 at commit 4cc3557d. It is deleted with the plan.

## How the images were read

- Input: each image as the accuracy pass converts it, drawn onto a white 8-bit grey canvas with nearest sampling. The committed sample images (`tests/FeatherQR.Tests/Fixtures/RealImages`) are read at the four right angles, the photographs as they are. The photograph set is not committed.
- Public read: `QRCodeDecoder.TryDecodeImage` on that buffer. It missed all 42 reads, as the accuracy pass did.
- Finder positions: a flat grid through the symbol's labelled corners, or through the corners another reader reported, read at some version and orientation, and that read placed the three finders. Where no flat grid read, the four corners of the symbol stood in, one of them with no finder. Another reader's corners only placed the finders, so that candidates near them could be counted. They measured no error. The sample images carry no corners, so where no other reader reported corners, as on qrcode-4/08, nothing placed the finders.
- Stage by stage: a console project outside the tree that signs as `FeatherQR.AotAnalysis`, so it sees the internals. For each reading (global and regional, each polarity, at full size and at each halved level), it ran `FinderPatternFinder.FindCandidatesFullSweep` and counted the finders with a candidate within 2.5 modules, ran `FinderPatternFinder.TryFind` and counted the triple's finders on the symbol, and ran `QRImageDecoder.DecodeLuminanceCore` for the status.
- Whole-image changes, each read through the public call:
  - Contrast times 2, 4 and 8, clamped at 255.
  - A two-level image at each threshold from 10 to 245 in steps of 5.
  - A minimum filter of radius 1, 2 and 3, which spreads dark by that many pixels.
- Regional floor: `LocalBinarizer.MinDynamicRange` set to 8 and to 16 in a scratch tree, and the public read run again. Its reads were not compared by text.
- Texts: each text a whole-image change read was compared by hash with other readers' reads of the gap images. No text was written down.
- The four images of 2026-12-14: the same reads, with corners from another reader's .NET package and the several-symbol call besides. A sample image's texts were compared with its text file, and a photograph's with what this library reads from the other photographs of its folder. Where the stages left the cause open, a scratch tree printed the dimension candidates tried and the mesh's pattern searches, and a second one widened the alignment search's row scan by two modules on each side.

## Each image

The stage is the furthest any reading reached. A finder count is the finders of the symbol that had a candidate near them. "Reads after" lists the whole-image changes the public call then read, and "none" means no change read it.

| Class | Image | Size | px a module | Stage reached | Reads after |
|---|---|---|---:|---|---|
| Binarization, contrast | bright_spots/image015 | 3024 × 4032 | 9.0 | 1 finder, symbol at grey 0 to 24 | contrast x2, threshold 10, spread 1 to 2, floor 8 or 16 |
| Binarization, contrast | bright_spots/image023 | 756 × 1008 | 4.0 | 0 finders, symbol at grey 0 to 34 | contrast x2, thresholds 10 to 15, floor 16 |
| Binarization, contrast | bright_spots/image016 | 3024 × 4032 | 3.3 | 1 finder | contrast x2, thresholds 40 to 50 |
| Binarization, contrast | glare/image026 | 900 × 1200 | 10.0 | 1 finder, symbol at grey 54 to 157 | contrast x2, threshold 110, spread 1, floor 8 or 16 |
| Binarization, threshold | brightness/image012 | 3024 × 4032 | 17.7 | 0 finders, dark modules thinned, paper at 251 to 254, global threshold 127 | thresholds 195 to 245, spread 1 to 3 |
| Binarization, threshold | nominal/image003 | 550 × 308 | 3.2 | 1 finder, a symbol on a phone screen, global threshold 134 | thresholds 145 to 200 |
| Binarization, threshold | glare/image037 | 1056 × 1038 | 8.0 | 2 finders, a reflection over the third, the grid on an inferred third fails in error correction | threshold 190, spread 1 |
| Binarization, threshold | glare/image033 | 600 × 800 | 3.6 | 3 finders, version 3, fails in error correction | threshold 110 |
| Binarization, threshold | curved/image039 | 3024 × 4032 | 15.9 | 3 finders in the regional pass, version 3, fails in error correction | threshold 95, spread 2 to 3 |
| Binarization, threshold | qrcode-2/#258 (4 turns) | 300 × 300 | 7.1 | 1 finder at half scale in three turns, 0 in the fourth, finders drawn as a disc inside corner marks | thresholds 225 to 235, spread 1 |
| Binarization, threshold | qrcode-4/08 (4 turns) | 240 × 240 | | a triple at version 3, fails in error correction | thresholds 190 and 205 |
| Binarization, threshold | qrcode-4/29 (4 turns) | 240 × 240 | 5.2 | 3 finders, version 3, fails in error correction | thresholds 125 to 150, spread 1 |
| Binarization, broken modules | glare/image002 | 972 × 765 | 9.2 | 0 finders at full size, 2 at half, dot-printed modules | spread 1 to 2 |
| Binarization, broken modules | glare/image004 | 1512 × 2016 | 4.6 | 1 finder, dot-printed modules | spread 1 |
| Binarization, broken modules | glare/image034 | 1000 × 1034 | 8.7 | 3 finders, version 3, fails in error correction, dot-printed modules | spread 1 |
| Binarization, broken modules | pathological/image017 | 296 × 296 | 8.0 | 0 finders at full size, 1 at quarter scale, finder centres drawn as stars | spread 1 |
| Data stage | qrcode-3/03 (4 turns) | 159 × 148 | 2.9 | 3 finders, version 6, fails in error correction, a two-level image | none |
| Data stage | qrcode-4/30 (4 turns) | 240 × 240 | 4.6 | 3 finders, version 3, fails in error correction | none |
| Data stage | blurred/image008 | 651 × 564 | 8.9 | 3 finders in the regional pass, version 2, fails in error correction | none |
| Data stage | blurred/image016 | 3024 × 4032 | 16.6 | 3 finders at half and quarter scale, version 2, fails in error correction, one of three symbols | none |
| Data stage | glare/image005 | 756 × 1008 | 2.3 | 2 finders, the grid on an inferred third at version 2 fails in error correction | none |
| Finders lost | pathological/image003, image004 | 296 × 296 | 8.0 | 1 finder, the other two joined to a bar along the edge | none |
| Finders lost | pathological/image010 | 296 × 296 | 8.0 | 0 finders, rings drawn as corners only | none |
| Finders lost | blurred/image040 | 504 × 657 | 4.8 | 0 finders, motion blur | none |
| Finders lost | blurred/image021 | 3024 × 4032 | 19.0 | candidates on all three finders at half scale in the regional pass, and another triple selected, one of three symbols | none |
| Wrong version | high_version/image030 | 3345 × 1299 | 6.1 | 3 finders in the regional pass, a grid at version 24 for a version 25 symbol, fails in error correction | threshold 175, which read another symbol of the photograph |
| Binarization, threshold | curved/image016 | 756 × 1008 | 5.0 | a triple at version 1 at full and half scale, fails in error correction, one of two symbols | threshold 115 |
| Alignment search | qrcode-2/high-res-1 (90°, 270°) | 350 × 375 | 2.2 | 3 finders, the version information names 34, the grids at 34 fail in error correction, at 90° the four patterns on the top timing line not found | none. With the row scan widened, 90° reads |
| No gap | qrcode-2/16 (4 turns) | 260 × 260 | 1.9 | the one-symbol call reads the outer version 6 symbol, the several-symbol call the inner version 4 one too | |
| No image read | qrcode-2/33 (4 turns) | 87 × 107 | 3.0 | version 1, error correction finds no error, a Hanzi mode segment refused as an invalid bitstream | none |

## What the probes leave open

- On a flat grid through labelled or reported corners, qrcode-3/03, qrcode-4/30, blurred/image008 and glare/image005 do not read either. Whether this library's own grids hold the wrong modules among their least reliable is the probe Phase 5 starts with.
- The whole-image changes do not say which part of the decode the change helped. A threshold that reads gives a two-level image, on which no stage that measures grey levels runs. Phase 2 reads the grey image at its threshold instead, so its count can differ.
- On the photographs of several symbols, some changes read another symbol of the photograph. Two of those texts are not confirmed by another reader in these probes: one in nominal/image003, and the read at threshold 175 in high_version/image030.
- Which of the five data-stage images need erasures, and which need the modules classified again from the levels of the function patterns, is not measured on this library's grids.
- With the row scan widened, the alignment search still misses one interior pattern of qrcode-2/high-res-1 at 270°, 1.4 modules from its prediction, where it finds it at the other three turns. Its runs pass the column cross-check, and one sample of the dark ring, on the diagonal, falls on a light pixel where the pattern's corner is eroded. The cross-check reads the column that holds the hit's centre, the right pixel of a 2-pixel centre run, so the centre it measures moves by half a pixel with the turn, and with it that sample, between a dark and a light row. A later pass reads the symbol at every turn, at 270° with 266 errors corrected where the other turns correct 96. Nothing was changed for it.
