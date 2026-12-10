# Reading the images other readers read: thresholds, broken modules, erasures

## Purpose

The cross-language benchmark's accuracy pass counts what each library reads from the committed sample images and from a photograph set sorted by capture condition. In a local run on 2026-12-10, other readers read 27 images that this library does not, 42 reads when each turn of a sample image counts once. This plan closes that gap where a measured change reads those images with no misread, runs nothing new on images that already read, and states its price on images that read nothing. The probes behind it are in [references/image-read-gap-probes.md](references/image-read-gap-probes.md).

When the plan completes, its decisions and lessons move into [standardqr-decoder.md](../specs/standardqr-decoder.md), [qrcode-symbologies.md](../specs/qrcode-symbologies.md#image-decode-passes) and [qrcode-test-fixtures.md](../specs/qrcode-test-fixtures.md#where-the-gap-stands), and this file and its reference are deleted.

## What the decoder does today

- A Standard QR image is read at the global Otsu threshold in each polarity, then by the regional binarization in each polarity, then at half and quarter scale through the same passes. Micro QR and rMQR also have a midpoint pass. Standard QR has none.
- The regional binarization reads an 8 × 8 block whose range is 24 grey levels or less as flat (`LocalBinarizer.MinDynamicRange`). Such a block takes its black point from the blocks above and to its left.
- A grid is decoded by hard decisions. Each block is corrected to the code's full strength, half its error correction codewords, with no misdecode protection kept back. Nothing is erased.
- A failed grid on a grey image is read again by coverage and then in module space, where each module is the mean of samples over its middle and is dark when no lighter than the modules around it. Each module then has a level, and nothing uses how far that level lies from the level it was split at.
- A third finder is inferred from two. Nothing is inferred from one.

## Where the gap stands

Each image was read through the public call with the accuracy pass's grey conversion, which misses all 42. It was then read stage by stage: the finder candidates near each finder of the symbol, the triple selected and the status, in every pass and at every scale. Each image was also read after three changes to the whole image: binarized at one fixed threshold (10 to 245 in steps of 5), its contrast doubled, and its dark spread by one pixel (a 3 × 3 minimum filter).

| Class | Images | Reads | What the probes show |
|---|---:|---:|---|
| Binarization | 16 | 25 | One of the three whole-image changes reads it |
| Data stage | 5 | 11 | The grid reaches error correction at the right version, and error correction fails. No change reads it |
| Finders lost | 5 | 5 | Too few finders are found, or the triple selected is not the symbol's. No change reads it |
| Wrong version | 1 | 1 | The triple is right, and the grid is read at version 24 for a version 25 symbol |

The binarization class splits three ways.

- Too little contrast (4 images), read with contrast doubled: two symbols span only 25 and 35 grey levels while light elsewhere in the photograph sets the global threshold, one spans 54 to 157 under a reflection, and one is at 3.3 px a module. With the regional floor at 16 instead of 24, the first three read.
- A threshold away from the global one (8 images): for example, an over-exposed symbol whose dark modules thinned reads at 195 to 245 where the global threshold is 127. The others are a symbol on a phone screen, two under reflections, a curved one, a render whose finders are a disc inside corner marks, and two sample images.
- Dark modules broken by light gaps (4 images): three are dot-printed, so a finder's centre is nine dots and no row through it reads 1:1:3:1:1. The fourth is a render with its finder centres drawn as stars. All four read with dark spread by one pixel.

On a photograph of one symbol, every text these changes read matched another reader's read of it. On a photograph of several symbols they sometimes read another symbol of it. Two such texts, in the phone-screen photograph and in the version 25 photograph, are not confirmed by another reader in these probes. The changes are probes of where the information is, not repairs. Each one ran on the whole image and paid for a full set of passes.

## Scope

| In | Out |
|---|---|
| The regional floor (Phase 1) | A grid from a crisp render's dark extent, with no finder found, for renders whose finders are joined to a bar along the edge or drawn as corners only. These are synthetic renders with defaced finders. Revisit when a real image needs it |
| A threshold measured from the symbol's own finders, on a pass that found finders and read nothing, and the midpoint pass for Standard QR (Phase 2) | Two finders inferred from one. Same reason |
| A reading with dark spread by one pixel, for broken dark modules (Phase 3) | Motion blur. One image, which no phase here reaches |
| The version 25 symbol's dimension (Phase 4) | The triple selection in a blurred photograph of three symbols, where candidates lie on all three finders and another triple is selected. One image. Revisit after Phases 1 to 3, which change what the finder sees |
| Erasures from module levels in the error correction, behind a misdecode margin (Phase 5) | |

## Decisions

The maintainer rules on each before the phase that needs it.

| # | Decision | Proposal |
|---|---|---|
| D1 | What a new attempt may cost an image that reads nothing | Every attempt runs only after the passes before it failed, so only such images pay. Each phase reports its price on the failure-path benchmarks beside the reads it buys, and the maintainer rules on the pair. No bound is fixed before Phase 0 measures the baseline |
| D2 | Whether Phases 2 and 3 run for Micro QR and rMQR | The passes are shared. Standard QR first. Each phase measures the other two with its attempt on and off, and the maintainer rules from that |
| D3 | The misdecode margin for erasures | Erasures run only where the hard decision failed, and each block leaves some redundancy unused. Phase 5 sets the margin from random grids with intact function patterns, which must read none |
| D4 | The classes left out | Out, as the Scope table lists them, until a real image needs one |

## Phases

Each phase follows the test-first workflow and the rules for a decoder change in [qrcode-test-fixtures.md](../specs/qrcode-test-fixtures.md#image-decode-sweep):

- The sweep and the corpus run against the commit before, built apart.
- No read returns anything but the encoded text.
- The failure paths are timed, and the photograph sets are timed in rounds.
- A test render of the class has its corners asserted, and its negative is tested beside it. Each fails with the change removed.

Each phase also reports the accuracy pass's counts from a local run and appends a Progress log entry. A phase that adds an attempt adds it to the several-symbol call's passes too (`QRImageDecoder.Symbols.cs`), after checking the open branches that change that file.

| # | Phase | Contents | Exit |
|---|---|---|---|
| 0 | Baseline | The sweep over every set, the corpus, the accuracy pass and the failure-path benchmarks on main, built apart | The numbers in the Progress log |
| 1 | Regional floor | The floor measured from 8 to 24 over every set. A floor relative to the image's grey range replaces the constant only if it measures better | The three low-contrast images read. The finder's candidate counts on the two-level noise set reported, because the floor changes what the finder sees. D1 ruled |
| 2 | A threshold from the symbol | On a pass that found one or two finders, or a triple whose grid failed past its format information, the levels of those finders' rings and centres give a threshold, and the grey image is read again at it, so the stages that measure grey levels still run. The midpoint pass measured for Standard QR beside it | Reads among the eight threshold images. D1 and D2 ruled |
| 3 | Broken dark modules | A reading with dark spread by one pixel, on a trigger the measurements choose | The four broken-module images read. A crisp render at one pixel a module, which this reading would merge, still reads in the passes before it. D1 and D2 ruled |
| 4 | Version 25 read as 24 | The dimension stage counted against the truth on that photograph, and a repair only if the cause is a class with a test render of its own | The symbol reads, or its cause is stated |
| 5 | Erasures | First a probe on this library's own failing grids, each grid known from a corrected read: how many of the wrong codewords are among the least reliable by module level. Built only if the ranking puts them there. A second probe asks whether classifying the modules again, by dark and light levels fitted to the function patterns, leaves fewer wrong codewords. Then erasure decoding in the error correction, with the margin D3 sets | The five data-stage images read, or each one's cause stated. Random grids with intact function patterns read none |
| 6 | Fold | The decisions, lessons and scope rows into the specs, the spec map's diagrams and the decode figures where a stage was added. This file and its reference deleted | Nothing of this plan left only here |

## Tests

The classes each phase is tested over, with its negative (the same render with its data destroyed) beside each:

- Phase 1: ink at 0 and paper at 20 next to a light region that sets the global threshold, at several densities, along the axes and turned.
- Phase 2: dark modules thinned as over-exposure thins them, and a symbol under a reflection, each at the densities the global threshold misses.
- Phase 3: modules drawn as dots with a one-pixel gap between neighbours, and a crisp render at one pixel a module, which must still read in the passes before this one.
- Phase 5: renders with modules made ambiguous in a stated number of codewords, at and past the hard decision's strength, and random grids with intact function patterns, which must read none.
- Each class in every symbology D2 puts the attempt in.

## Progress log

2026-12-10: the probes in the reference. No phase has run.
