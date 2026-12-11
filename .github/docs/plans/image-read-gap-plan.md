# Reading the images other readers read: thresholds, broken modules, erasures

## Purpose

The cross-language benchmark's accuracy pass counts what each library reads from the committed sample images and from a photograph set sorted by capture condition. In a local run on 2026-12-10, other readers read 27 images that this library does not, 42 reads when each turn of a sample image counts once. This plan closes that gap where a measured change reads those images with no misread, runs nothing new on images that already read, and states its price on images that read nothing. The probes behind it are in [references/image-read-gap-probes.md](references/image-read-gap-probes.md).

When the plan completes, its decisions and lessons move into [standardqr-decoder.md](../specs/standardqr-decoder.md), [qrcode-symbologies.md](../specs/qrcode-symbologies.md#image-decode-passes) and [qrcode-test-fixtures.md](../specs/qrcode-test-fixtures.md#where-the-gap-stands), and this file and its reference are deleted.

## What the decoder does today

- A Standard QR image is read at the global Otsu threshold in each polarity, then by the regional binarization in each polarity, then at half and quarter scale through the same passes. Micro QR and rMQR also have a midpoint pass. Standard QR has none.
- The regional binarization reads an 8 × 8 block whose range is 24 grey levels or less as flat (`LocalBinarizer.MinDynamicRange`). Since Phase 1, where the 5 × 5 blocks around a block all lie at or below level 64 and span 40 or less, only a block whose range is 16 or less is flat. A flat block takes its black point from the blocks above and to its left.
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
| 1 | Regional floor | The floor measured from 8 to 24 over every set. A floor relative to the image's grey range, or to the blocks around each block, replaces the constant only if it measures better | The three low-contrast images read. The finder's candidate counts on the two-level noise set reported, because the floor changes what the finder sees. D1 ruled |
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

2026-12-10: the probes in the reference.

2026-12-10, Phase 0, the baseline at main 66efe8d5, built apart:

- The accuracy pass, local run: 497 of 548 sample reads (each image at four turns), Micro QR 64 of 64, rMQR 12 of 12, and 457 of 536 photographs of the sorted set.
- The sweep tool: 66,800 Standard QR, 30,756 Micro QR and 49,306 rMQR synthetic images. The corpus reads 497 of 548, the unsorted photograph set 683 of 716, and the sorted set 457 photographs and 1,073 codes in the several-symbol call. Of the 79 sorted photographs it does not read, 49 end NotDetected, 26 DataUncorrectable and 4 FormatInformationInvalid.
- The failure paths: a probe times the public call on 640 × 480 two-level noise (0/255, 20/100, 100/116), blurred noise at full and low contrast, the rMQR no-symbol benchmark's dithered gradient (1144 × 168), a 740 × 740 diagonal gradient, a damaged symbol of each symbology, and each symbology's image read by the other two. Each time is the fastest of three process runs, base and change in turn, on two pinned cores. The times are in the Phase 1 entry.
- Candidates on two-level noise, 640 × 480, ten seeds a set: the global binarization finds 34 finder candidates in every set. The regional binarization differs from the global one at 100/108 to 100/124 and finds no candidate there.

2026-12-10, Phase 1, the regional floor:

- Done: a block of up to 24 is flat, as before, except among dim blocks. Where the 5 × 5 blocks around a block all lie at or below level 64 and span 40 or less, only a block of up to 16 is flat, so a dim symbol's modules are read against their own mean. The dim blocks this leaves not flat are found once an image, as the statistics both polarities share are taken, a row of blocks at a time.
- Tests: a Standard QR label at ink 2 and paper 20 on a board at 2, beside a region at 200 that sets the global threshold, at 3, 4 and 6 px a module, along the axes and turned 30°. Its corners are asserted, and its negative has its data destroyed. The old rule fails all six label renders. The parity test's reference takes the new rule, with both sides of each bound, in every kernel. Each of 45 planted faults fails the tests: each bound, the radius and the dim level moved by one each way, each comparison loosened, the edges of the neighbourhood, each kernel's lanes, last step and window, the field-wise minimum, the odd last column, marking each block as it is found, and the old rule.
- Reads: the sorted set reads bright_spots/image015 and image023, two of the three low-contrast images, so 459 of 536 photographs, with none lost. The several-symbol call reads 14 more codes and loses none, all in 10 bright_spots photographs. In 5 bright_spots photographs of several symbols the one-symbol call returns another of the symbols, so no photograph is lost. The corpus, the unsorted set and the synthetic sweep do not move, and nothing misreads. On 720 renders of a dim label beside a lit region, by side, levels and density, 148 more read and none is lost.
- Candidates: as in Phase 0. On dim noise the regional binarization now equals the global one, at 0/17, 20/37, 20/44 and 40/64, so the regional pass does not run there.
- Not read: glare/image026, a symbol that spans 54 to 157 under a reflection. A low floor of 8 reads it, at the losses below, so it moves to Phase 2, a threshold from the symbol's own finders.
- Price: no failure path of the Phase 0 set moves, each of the 28 timed inputs within 1 % of base. On the end-to-end benchmarks, the fastest of three runs on two pinned cores, every row lies within 4 % of base and no allocation moves. The sorted set's one-symbol call takes 1.5 % longer in all, from 3 % less on bright_spots to 4.7 % more on brightness, and the several-symbol call 4.9 % longer, 17 % on bright_spots where it reads 14 more codes. The unsorted set does not move beyond its noise. Single dim photographs of 12 megapixels take up to 34 % longer, with or without the vector kernels, because the widened blocks give the regional pass texture where it saw flat paper, so its finder sweep and attempts take longer. The search itself costs 0.15 ms on such a photograph with 256-bit vectors and 1 ms in the scalar form.
- Lessons:
  - A constant floor trades. At 8, 12, 16 and 20 the sorted set gains 3 to 6 photographs and loses 2 to 8, below 20 the corpus loses 3 reads, and at 8 the unsorted set loses 1. A floor scaled to each block's brightness gains 2 and loses 1.
  - A flat block takes its black point from the blocks above and to its left, so a lit flat region carries its black point into a dim label below or to the right of it, up to the first block whose range passes the floor. The first test scene drew the dim region as plain paper and failed with the change for that reason.
  - The radius, the low floor and the quiet bound were chosen code by code on the sorted set. Radius 1 with a low floor of 8 reads image015 and image026, but loses 4 codes in photographs of several symbols and 4 rMQR barrel renders of the sweep (DataUncorrectable). At radius 2 a low floor of 12 loses 1 code, and 14 and 16 lose none. A quiet bound of 32 misses image023, and 36 to 48 read it. Radius 3 reads fewer codes.
  - Price each rule as it is chosen. The low floor wherever the blocks around span 40 or less read the same photographs, but blurred low-contrast noise took 29 % longer to fail for Standard QR and the rMQR no-symbol gradient 18 % longer, because mid-grey blocks of range 15 to 24 that straddle the threshold were read as content. Keeping the low floor to blocks at or below 64 kept every read and every gain. At a low floor of 14 the dark end of the dithered gradient was still read as content, 3 to 7 % on that input. At 16 it is not, for one code fewer.
  - A dim bound at half the global threshold reads 13 codes where the fixed level reads 15, and fails the label test, because in an image with an empty band between its levels the Otsu threshold can sit just above dim paper.
  - The search has a price of its own. Run per block in each polarity it took 10 to 15 % of a binarization, and once an image 2 to 7 %. The end-to-end gradient benchmark and the photographs showed more. A 12-megapixel dim photograph holds some 30,000 dim blocks between the floors, and while each vector step that held one was checked a block at a time, the search took up to 1 ms with 256-bit vectors and up to 3.9 ms in the scalar form. The whole test read lane-wise, and in the scalar form a field-wise minimum two columns a word without a branch, brought these to 0.15 ms and 1 ms.
  - Edge blocks inside the two symbols read and dim noise elsewhere overlap. The neighbourhood's span less the block's range has a median of 6 to 11 inside the symbols and 7 to 14 elsewhere, so a bound on it cannot keep the gains and drop the texture cost.
  - Code counts move where photograph counts do not. A change to the binarization moves which symbol the one-symbol call returns from a photograph of several, so the comparison is code by code in the several-symbol call.
- D1: the maintainer asked on 2026-12-10 that nothing slow down, measured at each step. No failure path moves. The photographs' price above was put to the maintainer, who accepted it on 2026-12-10. Phases 2 and 3 add attempts, and D1 stays open for them.
- Exit: two of the three low-contrast images read. The candidate counts are above.

2026-12-11, Phase 1 review:

- Found: the failure set had no dim texture beside a lit region. Two-level noise at 20 and 40 over the left three quarters of a 640 × 480 image, beside a region at 200, sits below the global threshold the lit region sets, so the old rule read the noise as flat and failed in 0.24 to 0.31 ms. The new rule reads it as content, as it reads a dim symbol. In grains of 1 px it fails in 1.2 ms for Standard QR, 9.7 ms for Micro QR and 5.1 ms for rMQR, 4, 37 and 20 times as long. In grains of 2 px it takes 1.6, 3.7 and 4.8 ms, and in grains of 3 px 0.7, 0.7 and 1.7 ms. The noise images of the set take up to 2.6 ms for Standard QR, 9.7 ms for Micro QR and 8.3 ms for rMQR, so these lie at or below the slowest of them. The same noise over the whole image, which the global pass already reads, moves only for Standard QR in grains of 3 px, 15 % longer. The dithered ramp and the diagonal gradient stay within 1 %. Each time is the fastest of three process runs on two pinned cores.
- Candidates: the regional binarization of that noise now finds 5 finder candidates a polarity in grains of 1 px, 2 to 3 in grains of 2 px and up to 1 in grains of 3 px, where the old rule found none.
- Tried: the sum of level steps between neighbouring pixels over a block's range puts noise in grains of 1 px at 35 to 74, and the widened blocks at most at 39 in the label renders and at 28 in the dim photographs. Noise in grains of 2 px lies at 6 to 44, and noise in grains of 3 px changes level as modules of 3 px do. No bound on a block's levels keeps the gains and drops this cost, so the rule stays.
- Done: the noise beside the lit region in grains of 1, 2 and 3 px, and the same noise over the whole image in each grain, join the failure set. The negative of the label test now also decodes its regional binarization as the regional pass does, which ends DataUncorrectable with the new rule and NotDetected with the old, so the test shows the symbol found and its data refused. The decoder spec states the price.
- Lesson: a rule that reads a region by its own levels needs failure inputs where the global threshold leaves that region flat. Noise over the whole image never reaches that case, because the global threshold already splits it.
- D1: the maintainer chose on 2026-12-11 to merge with this price and to remove it next, by rejecting noise candidates before their decode. Most of the time goes to decoding the candidates noise gives, 50 to 70 %, against 8 to 30 % for the finder search and under 1 % for the binarization. A finder's centre square reads on the rows across three modules, and texture on the rows of one grain. The rows that confirmed a candidate in the sweep, over its module size, are 1.30 to 3.11 for the label finders and 1.2 or less for 78 of 80 noise candidates. A prototype that decodes no candidate of the single-finder sweep confirmed on fewer rows than its module size, and never on one row alone, passes every test. It takes 1-px dim noise from 9.6 to 3.9 ms for Micro QR and from 5.1 to 2.3 ms for rMQR, and the noise images of the set 25 to 71 % less. Left: the strided scan's candidates, which carry no row count, Standard QR's candidate list, and the reads over every set.

2026-12-11, rejecting noise candidates before their decode:

- Done: Micro QR and rMQR decode a candidate only if a full sweep confirms it on at least two rows, and on at least its module size over √2 rows. A row measures a finder turned 45° up to √2 times its module, which is why the rule divides the size by √2. An unconfirmed candidate takes none of the eight places, and the every-symbol scan skips it too, with three exceptions. The strided scan's only candidate is decoded, and so is the sweep's only unconfirmed candidate. In the every-symbol scan, every candidate is decoded once a symbol of the image has read, since texture reads nothing. The strided scan's candidates carry only the rows of its stride, so a candidate those do not confirm is counted on the rows within 2.5 modules of its centre, scanned as the sweep scans them and outward from the centre, until it is confirmed or cannot be. Where one pass made both lists, as for the array form, a strided candidate takes the count of the swept candidate its rows went into. The every-symbol sweep leaves out only the strided candidates the strided scan decoded, where it left out every one it found. Standard QR is left as it was (below).
- Tests: the rule's truth table on both sides of each bound, the fewest rows it takes at every module size, and the band count against the sweep on renders of each symbology at 2 to 8 px, 0 to 45°, and on noise over the whole image and beside a lit region. A row counts for a candidate as the sweep merges it, its module size within half the candidate's, on both sides of that bound. Neither scan decodes a candidate the sweep leaves unconfirmed unless a rule lets it through, and both strided scans decode every candidate the sweep confirms, the one-symbol scan its first eight. A Micro QR and an rMQR symbol whose finder reads on one row, its light ring broken on the other rows of the centre square, read alone, beside three symbols of the other symbology, where its finder is the sweep's only unconfirmed candidate, and in pairs beside two that read first. Scripted scans: unconfirmed candidates beside another take no place among the eight, a sweep's only unconfirmed candidate is decoded in its rank, two or three unconfirmed candidates are not, one alone is, and the module buffer is taken only with a candidate to decode. Of 24 planted faults in tools/mutants/finder-candidate-confirmation.tsv 22 fail the tests. The other two each rescan the rows the sweep's list would have counted, which costs time only.
- Reads: the sweep's 57,600 Standard QR, 21,600 Micro QR and 35,200 rMQR images, the corpus, the unsorted set, the sorted set's codes in the one-symbol and every-symbol calls, the sheets of 24,360 single-finder and 30,240 mixed codes, and reading again, all equal main's, and nothing misreads.
- Price, the fastest of three process runs on two pinned cores, base and change in turn: noise beside a lit region in grains of 1 px fails in 1.2 ms for Micro QR, from 9.6, and in 1.2 ms for rMQR, from 5.1. In grains of 2 px Micro QR takes 1.2 ms, from 3.6, and rMQR 3.9 ms, from 4.7. Grains of 3 px do not move. Noise over the whole image takes Micro QR 1.0 to 1.8 ms, from 1.5 to 9.6, and rMQR 1.4 to 3.1 ms, from 4.3 to 8.3, except in grains of 3 px, where Micro QR takes 4 % longer and rMQR 1 %. Standard QR, whose scan is unchanged, stays within 2 %, and every other input of the set within 2 % or 1 µs. The end-to-end benchmarks' inputs, timed the same way, stay within 2 %: the Micro QR M4 and M1 images, the four rMQR images, and the 1280 × 960 pages of one symbol, twelve symbols, no symbol and twelve Standard QR codes, read by each decoder and by every symbology at once. On the end-to-end benchmarks the gate alone moved no allocation, and the rules after it add no buffer. Over the sorted photograph set the every-symbology call takes 7.38 s, from 7.90, the monitor photographs 36 % less and the damaged ones 11 % less, and no photograph more than 0.4 ms longer. The one-symbol, read-again and entry calls stay within 1 % in every category.
- Tried:
  - The prototype's rule, rows at least the module size, failed four tests: a Micro QR M3 at 1.6 px turned 46°, whose finder measured 2.14 px on two rows, a damaged one at 2.5 px turned 45°, 3.43 px on three rows, and two rMQR renders under keystone. A row measures a turned finder wider than its module, hence √2.
  - The √2 rule alone lost 2 Micro QR and 7 rMQR images of the sweep, under camera noise, blur and barrel distortion, and two rows alone lost 5 rMQR images and gave up the gains on grains of 2 and 3 px. In each lost image the real finder read on one row and was the only candidate. Of the sweep's 54,588 single-finder reads, 24 came from a candidate the rule leaves unconfirmed, and each was alone in its scan's list. Texture gives 25 or more.
  - The rule with only the lone candidate let through lost 8 of the sheets' 54,600 codes: 1 single-finder code and 7 mixed. Each real finder read on 1 to 3 rows among the confirmed finders of other symbols. Rescanning every strided candidate's rows the width of a 12 MP photograph of many finders also took 4.5 % longer on one of them, which the swept list's count removed.
  - Decoding the unconfirmed candidates of a list that holds no more of them than confirmed ones read all 8 codes. It gave back the gains on grains of 2 and 3 px, whose candidates are mostly confirmed. Decoding a list's only unconfirmed candidate in the strided scan too gave them back as well, since finding a second one there meant rescanning the rows of each candidate. Decoding every candidate once a symbol has read changes nothing where nothing reads, and read 7 of the 8. The eighth is the only rMQR code of a sheet beside a Standard QR and a Micro QR code, and the sweep's only unconfirmed candidate rule reads it. On grains of 3 px that rule also lets through a texture candidate a hair short of confirmed, 2.86 px on 2 rows in a sweep of 3, which is the 4 % above.
  - Standard QR with the same rule on every pass failed ten tests, among them a sample photograph whose spread rings leave one finder on two rows, and small tilted symbols whose finders read on one row. Two rows alone failed four. In the regional pass only it still lost the photograph, and saved 1 % on dim noise in grains of 1 px and 14 % in grains of 2 px. Its time there is not in decodes: each regional reading takes about 0.4 ms, nearly all of it scanning the rows the stride skipped, for 6 candidates.
- Lessons:
  - Rows confirm a finder only on clean images. Noise, blur and a bent lens leave a real finder few rows, and what tells it from texture there is that it stands alone, or among symbols that read.
  - The review's split, most of a failure's time in decoding candidates, held for Micro QR and rMQR but not for Standard QR, whose time goes to the row scan. Split each decoder's time before choosing its lever.
  - A parity test does not pin a tolerance its scenes never reach. The band count matched the sweep on every scene with its module tolerance halved, because no row there read more than a quarter off its candidate. A bound copied from another rule needs a test at its boundary.
  - A gate that refuses a candidate must be checked against every place that assumes the candidate was decoded. The every-symbol sweep left out each candidate equal to a strided one as already tried, and a finder on one row is found equal by both.
  - Tests that ask only whether each decoded candidate was allowed cannot see a scan that decodes too few. Once the sweep made up for the strided scan's refusals, three planted faults went quiet until the tests also asked that the strided scans decode every candidate the sweep confirms.
  - The sweep, corpus and photograph sets read one symbol an image, and none of them saw the 8 sheet codes. The sheets are the read check for the every-symbol scan.
- D1: the dim-texture price of Phase 1 is gone for Micro QR, and for rMQR it is down to 3.9 ms in grains of 2 px. Standard QR's stays at up to 1.6 ms, as ruled. Its lever is the row scan over binarized texture, or not scanning texture blocks at all, and it is open.
