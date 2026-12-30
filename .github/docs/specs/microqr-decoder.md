# Micro QR Decoder

This records what the Micro QR decoder (`MicroQRCodeDecoder`, ISO/IEC 18004, M1 to M4) does, why, and what was learned. Code locations are in the [spec-to-code map](microqr-spec-map.md), and what the three symbologies share is in [QR Symbology Architecture](qrcode-symbologies.md).

---

## What

`MicroQRCodeDecoder` decodes Micro QR symbols into text.

### Matrix level

The input is `MicroQRCodeData` or a byte-per-module span with its size, with or without a light quiet zone.

The decoder takes the version from the core's size, reads the format information and corrects the codewords with Reed-Solomon up to the ISO capacity. `MicroQRCodeDecodeInfo` reports the status, version, ECC level, mask and corrected codewords. The [spec-to-code map](microqr-spec-map.md#decoding-pipeline-overview-matrix-level) draws the stages.

### Image level

The input is an `SKBitmap` or a grayscale luminance span with its width and height (`TryDecodeImage`). A caller-supplied text span avoids allocating a result string. Scratch buffers backed by the pool can allocate on a cold call. An encoded image read from a stream (`Decode`, `DecodeAsync`) is decoded into a bitmap first.

Each [shared image decode pass](qrcode-symbologies.md#image-decode-passes) tries the finder candidates that the [shared candidate scan](qrcode-symbologies.md#single-finder-candidate-scan) ranks, one at a time. Around each finder, grids are sampled along the image axes, then one grid is computed from the finder's sides and the timing patterns, and then grids are searched along the finder's own axes, larger sizes first. A computed grid that lies on the symbol and does not read tells that search which format word to look for, and its own scale and perspective variants are tried last ([Decisions](#decisions), Search after a confirmed grid). The [spec-to-code map](microqr-spec-map.md#image-detection-and-sampling) draws the stages and their order.

The matrix decode keeps a grid's read only when the grid's structure justifies its corrections ([Decisions](#decisions), Grid evidence). A grid that neither reads nor gives a verdict on the content is read again transposed. On an image with grey levels, a per-size or search grid whose format word reads exactly can also be read again by coverage. A read too long for the destination or a verdict on the content ends its candidate ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)).

`DecodeImageSymbols` on luminance and `DecodeSymbols` on a bitmap or a stream, with an async form, return every Micro QR symbol that decodes, each once, in the order found, with its corners. The array forms scan the whole image, and a span the caller lends stops the scan once it is full ([every symbol of an image](qrcode-symbologies.md#every-symbol-of-an-image)). The read of every symbology tries each candidate as Micro QR first ([every symbol of any symbology](qrcode-symbologies.md#every-symbol-of-any-symbology)).

### Image decode figures

These figures show how the decoder reads each kind of input. [decode_figures.cs](../../../tools/decode_figures.cs) draws them from the library's own symbols and decodes each input through the public API, so every figure shows a real read. Rerun it when the pipeline changes.

#### Stage by stage

The figure shows a clean M3 on the main path.

![Stage by stage: luminance, global threshold, finder candidates, module sizes and centre, sizes M4 to M1, matrix decode](../images/microqr/decode-overview.svg)

- Luminance: the grey input.
- Global threshold: one Otsu split of the histogram into ink and paper.
- Finder candidates: patterns that show the 1:1:3:1:1 ratio along a line through their centre and pass the cross-checks, ranked most confirmed first.
- Module sizes and centre: one size along the row and one along the column, each from a dark-light-dark run through the centre that spans six modules, from the ring's inner edge on one side to its outer edge on the other.
- Sizes M4 to M1: one grid per size, anchored on the finder centre, largest first. After the candidate's first grid, a size the format word does not name is left out. The first grid that decodes ends the search.
- Matrix decode: the format information gives the version, which must match the grid's size. Unmasking, Reed-Solomon and the text follow.

#### Reading the input figures

Each figure shows the input, overlaid with what the decoder finds, next to its path through the [image-level stages](microqr-spec-map.md#image-detection-and-sampling). Every pass runs this path: the global threshold, the inverted image, the regional pass, then the midpoint sweep ([image decode passes](qrcode-symbologies.md#image-decode-passes)). The bar at the bottom is the matrix decode, with the rules given under Image level.

Green and grey boxes run for the input. Green marks the stages it depends on.

- Key (green): without this stage, the input would not read, or would read only after more failed grids than with it. A grid is one sampling, and its transposed and coverage reads count as the same grid.
- Runs (grey): runs as for any input.
- Only if needed (dashed): runs only when the grids before it fail.
- Skipped (faded): does not run for this input.

The numbers on the boxes match the numbered notes.

#### Clean

The input is an upright, crisp M3.

![Clean M3 and its path through the pipeline](../images/microqr/decode-input-clean.svg)

The M4 grid comes first and fails at its format information both ways round, then the M3 grid reads. The image has only two grey levels, so the grey-level stages stay off, and at this density the boundary table is not used.

#### Rotated or mirrored

The symbol is at any angle, either way round.

![Rotated and mirrored M4 and its path through the pipeline](../images/microqr/decode-input-rotated.svg)

1. Arbitrary orientation: the axis-aligned grids follow the image's rows and columns, so they fail on a turned symbol. Through a square finder's centre the dark-light-dark span is shortest along the finder's own axes, so an angular sweep finds them, and a grid is sampled along each frame it gives. The leading frame must indicate an extent of at least 15 modules past the separator, and another frame must confirm it before the decoder skips the search.
2. Computed grid: in the first frame the finder's four outer sides are found in, the sides give the plane the finder lies in, and the timing patterns walked on it give the size and the far end. Here its grid reads. Without it the sweep's first frame, which lies along the symbol's axes, gives a first grid that reads, so the stage is not key here.
3. Matrix decode: a mirrored capture has the same finder and a transposed grid, so a grid that neither reads nor gives a verdict on the content is read again transposed.

#### Keystone distortion

The input is a flat M4 tilted away at the bottom, its far edge inset by 4 % of the width at each end.

![Keystoned M4 and its path through the pipeline](../images/microqr/decode-input-keystone.svg)

1. Arbitrary orientation: the axis-aligned grids fail, and the sweep gives the finder's frames.
2. Computed grid: the finder's four outer sides are fitted as four lines, which in perspective are not parallel, so their corners give the plane the finder lies in. The two timing patterns are walked on that plane out to the quiet zone. The walk counts the symbol's size, and the plane is fitted again to the module boundaries it met, which lie on the far edges the finder cannot measure. Here the grid reads with no correction. Without this stage the sweep's first frame gives a grid that gets past its format information and fails, and the scale search's first variant reads by coverage.
3. Scale search: a grid from the finder's frame is resampled with the centre moved slightly and each axis's module size changed by a few percent. It does not run here.
4. Perspective search: the grid is sampled through a projective transform over a small range of the two coefficients a finder's frame leaves unknown. It does not run here.

A grid from the finder's axes and module sizes is correct at the finder and drifts toward the far edge (dashed). The computed grid follows the symbol's edge.

#### Grey edges

The input is an anti-aliased M4 at a little under two pixels per module.

![Anti-aliased M4 and its path through the pipeline](../images/microqr/decode-input-grey-edges.svg)

1. Coverage re-read: the first grid fails, but its format word reads exactly, so the grid is read again by coverage and reads.
2. Matrix decode: Reed-Solomon corrects the few data modules the coverage read still gets wrong. Without correction, a later grid reads.

Grey levels also turn on the finder centroid, which here leaves the centre unchanged. The midpoint sweep runs only for a polarity whose global threshold found no finder, and here it found one.

#### Snapped scale

The input is a crisp M4 at a non-integer scale, with modules snapped to whole pixels.

![M4 at a snapped scale and its path through the pipeline](../images/microqr/decode-input-snapped.svg)

1. Timing frame: the finder measures a whole number of pixels per module, a few percent more than the symbol's pitch, so the grids scaled from it drift and fail. The timing patterns on row 0 and column 0 reach the far edge: their dark runs give the size, a line fitted to all their module boundaries gives the pitch and the corner, and the grid fitted this way reads.

The M4 grid fails at its format information. Its word names only M1, whose grid fails in Reed-Solomon.

#### Low density

The input is a crisp M4 at barely over one pixel per module.

![M4 at low density and its path through the pipeline](../images/microqr/decode-input-low-density.svg)

1. Low density: each module is one or two whole pixels wide, which no fitted grid follows, so the module boundaries are read off the timing patterns on row 0 and column 0 and each module is sampled between its own boundaries. Here one module on each timing line is two pixels wide (marked).

The grids scaled from the finder fail first, and no timing frame is fitted.

### Supported

| Area | Coverage |
|---|---|
| Versions | M1 to M4. The matrix size gives the version, and the format information must agree with it |
| ECC levels | L, M and Q, as each version defines them. M1 only detects errors |
| Data modes | Numeric, Alphanumeric, Byte (UTF-8, Shift_JIS or ISO-8859-1, chosen by the [shared heuristic](standardqr-decoder.md#decisions) because Micro QR has no ECI), Kanji (M3 and M4, JIS X 0208). The bytes calls (`TryDecodeBytes`, `TryDecodeImageBytes`) follow [Standard QR](standardqr-decoder.md#supported) |
| Quiet zone | Matrix: any light border, uniform or not (the dark modules' bounding box is the core) |
| Error correction | Reed-Solomon, capped at the capacity t of ISO Table 9. Corrections are reported |
| Format information | One 15-bit copy, with up to 3 bit errors corrected |
| Output | `string` or `Span<char>`. With the lookup tables initialized and scratch buffers available in the pool, the string form allocates only the result and the span form allocates nothing |
| Image envelope | See below |

The measured image envelope (Tier 1 to 2) holds these inputs. It is kept conservative because a single finder gives few correspondences.

- Clean screen-rendered or scanned images at non-integer scales down to 1.5 px/module, and crisp M2 to M4 renders between 1 and 1.5 px/module.
- Translation and quiet-zone variants, arbitrary rotation, mirroring and reflectance reversal.
- A shading gradient or a soft-edged shadow over part of the symbol, in images at least 33 px a side ([measured on all three symbologies](standardqr-decoder.md#input-envelope)).
- Anti-aliased and resampled renders from 1.5 px/module.
- Non-square modules, tolerated as on every symbology ([qrcode-symbologies.md](qrcode-symbologies.md#data-model-direction)).
- Rings printed or read thicker or thinner than their modules, through the shared finder check ([drawn for Standard QR](standardqr-decoder.md#thin-or-thick-rings)), with dark edges moved by up to about 0.15 of a module.
- Mild optical degradation (JPEG artifacts, low contrast, additive noise).
- Keystone with any one edge inset by up to 8 % of the symbol's width (quiet zone included) at each end, at any rotation, mirrored or not, from 5 px/module drawn crisp and from 3 px/module with grey edges.

The [image decode sweep](qrcode-test-fixtures.md#image-decode-sweep) measures this envelope on three encoders' symbols. Every drawn kind reads nearly every render, except anti-aliased edges under 1.25 px/module, where fewer than half read.

Photographs have no envelope. On the sweep's renders through a pinhole camera, blur, noise, a bow, barrel distortion and a small symbol in a scene read nearly every render. Tilt of 15 to 55° past the keystone envelope reads through the computed grid ([Why](#why)). Micro QR does not run Standard QR's search at reduced scale or the stages built on photographs after it, a measured choice ([standardqr-decoder.md](standardqr-decoder.md#decisions), Reduced-scale search).

### Not supported

- Perspective in which the finder's four outer sides or either timing pattern cannot be followed, because one finder gives no other correspondence: Standard QR has three finders and its alignment patterns. The sweep's camera renders stop at 55°.
- A turned symbol with a dense pattern inside its two-module quiet zone, when both extent probes follow the pattern ([Decisions](#decisions), Orientation search at a longer symbol's finder).

## Why

- Micro QR has its own explicitly typed decoder, and `QRCodeDecoder` stays Standard QR only, so default Standard QR scanning performance is unaffected.
- The quiet zone is stripped to the dark modules' bounding box, as for Standard QR and rMQR. The timing patterns run along row 0 and column 0 with dark modules at even positions, and a core's side is odd, so (0, n−1) and (n−1, 0) are always dark. Locating the core from the finder's corner would refuse any border that is not uniform.
- A size the format word does not name is not sampled. The word lies in rows and columns 1 to 8, so every grid from one origin reads the same word, and a grid of a size it names neither as sampled nor transposed fails its format information both ways. While a candidate has no result, that failure is its result, so its first grid is decoded whatever the size. A grid anchored on the finder that is smaller than the symbol samples a garbled sub-grid of it, so sizes go from M4 down and a symbol's own size comes before its sub-grids. On the arbitrary-orientation path a size left out is still charged to the budget, so the grids tried after it stay the same.
- The axes come from the finder alone. One finder cannot give the orientation the way Standard QR's three finders do, so an angular sweep of dark-light-dark runs gives its axes, and the decoder searches over the two projective coefficients it leaves unknown. The search covers arbitrary rotation and mild perspective, not strong perspective.
- A grid is computed before any is searched for, because the symbol fixes enough to place it. The finder's four outer sides are four lines whose corners give the plane the finder lies in, perspective included, and the timing patterns on row 0 and column 0 reach the two far edges, so walking them on that plane gives the symbol's size and the points the plane is fitted to again. The search's frames have fixed shapes, and a symbol in perspective fits none of them where its far end lies a module off. The computed grid is tried once for each turn of the finder that has both timing patterns, and when it does not read, the search runs. A computed grid that lies on the symbol narrows that search to the symbol's format word ([Decisions](#decisions), Search after a confirmed grid).
- The scale and perspective searches turn one grid into hundreds, so they start only once a grid's format information decodes, either way round. Most wrong grids never reach them.

## Decisions

| Decision | Choice | Revisit when |
|---|---|---|
| Correction capacity | Reed-Solomon corrections are capped at ISO Table 9's t, enforced after correction. Full strength would be wrong, because the ECC codeword counts include the misdecode-protection codewords p, so for M2-L it would correct 2 errors where the standard allows 1 | - |
| Half codeword | The last data codeword of M1 and M3 is four bits, and Reed-Solomon runs over it as a byte with a zero low nibble. The decoder reads that nibble as zero, and a correction that sets a bit there is an ordinary correction within the capacity. Refusing it is not used: two of the committed photographs carry error correction computed over 0xFF in that byte, so such symbols would never read, and on random module errors in M3 symbols the refusal stopped no wrong read | A wrong read measured with a correction in that nibble |
| Grid evidence | A read is kept only when the grid's structure justifies its corrections (`MicroQRGridEvidence`). The evidence, summed in bits from Reed-Solomon, the format word, the timing modules and, when those fall short, the quiet-zone ring next to the symbol, must reach 33 bits, about 2^-19 false reads an image at 2^14 grids, and a grid below it fails like a correction failure. Refusing by level or error count is not used, because it cannot tell a real symbol at its limit from a false one | M1 near-miss misreads ([Lessons learned](#lessons-learned)), for which the lead is a check that a second grid, its frame nudged by a fraction of a module, reads the same codewords |
| Format gate before the searches | A frame starts the scale and perspective searches when its format copy reads within 3 bits either way round, which thins the grids searched but lets up to about two fifths of random grids past. A tighter gate is not used, because anti-aliased and bilinear renders below 2.5 px/module and keystones past 6 % read their copy 2 to 3 bits off at the unrefined frame, and its timing modules are no better as a second test | - |
| Image search budgets | The shared scan's first eight candidates ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)), and at most 10,000 matrix decodes per candidate on the arbitrary-orientation path, coverage re-reads, the computed grid's decodes and the variants of a confirmed grid not counted. A count keeps the result independent of CPU speed, and a lower one would lose reads, since the hardest use nearly all of it | A measured input class needs more |
| Search after a confirmed grid | A computed grid is confirmed, which says it lies on the symbol, when its seed modules are 2.5 px or longer, 2 px at `Fast`, 60 or more of its finder corner's 64 modules read as a finder's, every boundary and edge of its timing patterns lies within a quarter module of it, and its format word does not name another size. The length was 2.5 px at both efforts until grids from 1.5 to 2.5 px that do not read were counted: nearly all pass the other three tests and were refused by the length alone, so `Fast` ended none of them. `Fast` confirms from 2 px. On intact symbols turned, in perspective and photographed at 1.8 to 3 px (30,000 renders) it then reads 25 it did not and loses 9, symbols in strong perspective or on bowed paper whose computed plane passes the tests while neither it nor a grid round it reads. At 1.5 px it also lost intact symbols scaled up bilinearly, under 1.7 px and at 2 px, and at 2 px none of 60,400 such renders. `Standard` stays at 2.5 px: a confirmed grid's format word narrows its search, and under 2.5 px a review found an intact M2 symbol, turned 75° in light perspective at 1.98 px, that the search read and the narrowed search did not. A symbol whose two timing patterns lost their last dark modules gives a grid of a smaller size that passes all but the last. The word is read both ways and the direction with fewer bits to correct is asked, because the other often lies within three bits of some word: on 480 such renders, asking whether either direction names the grid's size left 9 unread at `Fast`, all with three format modules inverted, that the nearer direction reads. When a confirmed grid does not read, one reading direction gives a format word exactly, of the grid's size, and the other direction decodes to no word of that size, the grids searched after it are decoded in that direction and only when they read that word within 3 bits. A grid of another word could only read something else. Grids of the other turns and sizes seldom read the word, so their scale and perspective searches do not run, and the attempts reach more of the finder's frames. The scale and perspective variants of the confirmed grid come after the search, within a budget of their own. Before it they took the same time on an image that does not read, and one M1 symbol of 11,261 renders that the search read right was read wrong through one of them. The turn and the size are not checked on their own, because the word already refuses the same grids. The other direction is asked within 3 bits because it reads the word in reverse, and the reverse of six of the 32 words lies three bits from another word of the same size: a symbol with those three modules inverted reads the wrong word exactly the wrong way round. A confirmed grid whose format is not known leaves the search as it is. The variants of the confirmed grid can read an M1 symbol wrong where the search read nothing, since M1 only detects errors: on 2,400 bowed M1 renders they read 40 right and 3 wrong, the 3 all symbols drawn with inverted modules | A read lost through a symbol whose exact format word is not its own |
| Decode effort | At `Fast` a confirmed grid (Search after a confirmed grid) that does not read ends the arbitrary-orientation search: its scale and perspective variants are tried within a budget of their own, and no other frame, turn or size is. `Standard` searches on, and reads some symbols damaged past their error correction through a grid a fraction of a module off, where a sample falls on a neighbouring module. `Fast` gives those reads up for the time of an image that does not read. It also loses a few symbols within their error correction, 3 of 3,824 renders, where the confirmed grid follows the finder and the timing patterns and not the far corner, or where blur or a bow leaves every grid around it one or two modules past the correction. Letting `Fast` search on whenever the format is not known exactly reads none of the 3 and doubled the mean time of an image that does not read. The read of every symbology gives Micro QR its caller's effort ([every symbol of any symbology](qrcode-symbologies.md#every-symbol-of-any-symbology)) | A read of a symbol within its error correction is lost at `Fast`, or the reads `Standard` keeps are found another way |
| Too-small destination is terminal per finder candidate | As in the [single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan). A read that does not fit also ends the transposed read of the same grid, because reading the transpose would let a scale search run at many times the cost of a sized call | As in the shared record's residuals |
| Every symbol of an image | In Standard QR's shape, over the shared scan ([every symbol of an image](qrcode-symbologies.md#every-symbol-of-an-image)). On an image of one symbol it costs about the one-symbol read plus a search of the rest of the image, and photographs full of Standard QR finders cost many times the one-symbol call, because each finder the extent rule does not spare spends the whole budget | A photograph set of several Micro QR symbols, which none of the sets holds |
| Orientation search at a longer symbol's finder | The arbitrary-orientation path, which runs after the axis-aligned reads, is skipped when the angular sweep's leading frame shows an extent of at least 15 modules past the separator and a second frame confirms it (`FinderExtentProbe`), because an M4 has nine there and a longer symbol's finder would otherwise spend the whole budget. Under 3 px/module the finder shape must also spare the candidate (Finder shape under the extent rule's density floor), since a distorted finder there can give two misleading extents. The walk samples its band at most a pixel apart along both axes, on large modules too, and stops counting a step once its answer is certain. Sampling a large module at 8 points a side is not used: over 7,900 renders at 8 to 60 px/module, turned, in perspective, blurred and beside other print, about one answer in a hundred changed, and a wrong yes loses the read the search would have made. The walk, the lengths and the shapes set aside are in [qrcode-symbologies.md](qrcode-symbologies.md#every-symbol-of-any-symbology) | Finders the rule does not spare met in number, such as those of version 1 Standard QR codes, which end 13 modules past the separator, or of rMQR symbols turned about 20° |
| Finder shape under the extent rule's density floor | Under 3 px/module the extent rule spares a candidate only when the mean level where the finder pattern is light, less the mean where it is dark, is under 32 on the leading frame (`FinderShapeProbe`), because speckle the row scan accepts there measures near zero and every finder read measures far above 32. A count of modules on the right side of the threshold is not used, because one wrong module on a damaged finder takes it under any value that still spares speckle | A read lost under 3 px/module at a finder whose contrast is under 32 |
| A Standard QR symbol's finder | When a searched grid first gets past its format information, before its scale and perspective searches, the decode asks whether the candidate is a Standard QR symbol's finder with two others of its finder scan, and ends on a yes ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)). Such a finder's grids get past their format information as texture's do and none reads, so each spent the whole budget, where the extent rule (Orientation search at a longer symbol's finder) spares only a finder with 15 modules past its separator. The question comes that late so that a symbol read by the axis-aligned grids, the computed grid or the search's first grids is not judged | A Micro QR read lost beside a Standard QR symbol, or a sheet of Micro QR symbols whose reads the question slows by more than the few percent measured |
| Another symbology's decode before the search | After the question above is answered no, the decode gives a caller that tries the candidate as another symbology too that decode's turn, and ends when it read the candidate ([every symbol of any symbology](qrcode-symbologies.md#every-symbol-of-any-symbology)). The grids round a confirmed grid are not searched then either. Micro QR's own reads give no turn, so they are as they were. The turn comes that late for the question's reason: a symbol read before the search does not wait for the other decode | A Micro QR read lost in the read of every symbology that Micro QR's own read makes |
| Finder agreement without grey levels | In an image without grey levels, a candidate none of whose square frames reads at least 39 of the finder's module centres as the pattern is not decoded ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)). With grey levels every candidate is decoded, because a tilted symbol's frames read fewer there and still reach its content. The bound counts centres where the extent rule's finder shape does not, because it leaves ten of them wrong where every read measured at 1.5 px/module and up reads 44 or more | A read lost in a binarized image at a finder whose frames read under 39 centres |
| Corner agreement of a variant | On the arbitrary-orientation path, a scale or perspective variant of a grid is decoded only when at least 48 of the 64 modules at its finder corner read as the pattern: the finder, and the separator along its two inner sides. A symbol's grid reads nearly all of them. Texture's format word reads within 3 bits about half the time, each grid that does has some 300 variants, and their corners read about half the 64, so one candidate of texture otherwise spends the whole budget. Each variant is asked, not the grid they start from, because a scale step moves the separator by half a module: a finder measured 8 % small reads 37 on its grid and reads the symbol on the variant that corrects it. After a variant that read as texture the corner is sampled alone before the grid, and a variant spared is still charged to the budget, so a symbol is read through the grids it was read through without the rule | A read lost through a variant whose corner reads under 48 |
| Coverage re-read gate | A grid is read again by coverage only on an image with grey levels and when it read its format word exactly, because a real symbol's format modules sit next to the finder, where the frame is most accurate. Texture reads a format word within 3 bits about half the time, and an exact one about 1 in 1,000 | - |

## Lessons learned

- The timing patterns say whether a computed grid lies on the symbol. Without the quarter-module bound on them, the fast effort's rule lost reads of bowed paper and barrel distortion, where a plane leaves the symbol and the search reads through another grid. A condition that the grid got past its format information changed no read in 42,000 renders and was deleted.
- Changing the order of the search alone does not shorten an image that does not read, because every grid is still tried. Most of its decodes were of grids at the wrong turn or size, which often read some format word within 3 bits, and of grids read transposed. Asking for the confirmed grid's word took the matrix decodes of such an image to about a quarter and its time to about two thirds.
- Ending the search at the confirmed grid itself lost reads of symbols within their error correction. Ending it after the scale and perspective variants of that grid lost none on the same renders, and read a few renders the standard effort does not.
- A set of damaged symbols has to include damage near the correction capacity, sorted by whether the drawn matrix corrects. Undamaged symbols and symbols far past capacity agreed on rules that end the grid search early, and symbols near capacity lost reads to each of them: the search reads some of those through a grid a fraction of a module off the computed one.
- A guard on the computed grid stays only where a measuring set or a test tells it from its absence. Of those first written, the outlier drop in a side's fit, the least count of rays on a side's line, the walks that follow the timing modules, and the refits changed a read, and the rest were deleted.
- A terminator truncated at capacity still reads, because the terminator is decoded as a zero-count Numeric segment, whose mode bits (v−1) and count bits (v+2) make the terminator's 2v+1 bits.
- libzint, through the ZXingCpp wrapper, rejects UTF-8 Micro QR payloads and transliterates Latin-1 diacritics, so UTF-8 fixtures come only from qrtool, and the sanity gate's payload comparison catches such drift.
- Clean-only benchmarks cannot rank the correction path, because a clean symbol exits after its syndromes. The corrected-decode benchmarks keep a draw only when the decoder reports exactly the flipped errors, because a flip on a function pattern carries no codeword.
- Texture and a near-miss grid are different adversaries, so each has its own measuring set. Only the quiet-zone ring next to the symbol sees a near-miss grid. The ring 1.5 modules out loses fewer low-density M1 reads but lets more near-miss misreads through, so it is not counted.
- The finder and separator count as no evidence, because a Standard QR corner has them too. The structure is counted after Reed-Solomon, because M2 to M4 already reach the bar at zero corrections and a check before Reed-Solomon slowed noise.
- M1 near-miss misreads remain. A grid near the real symbol with the right finder, timing, format and quiet zone but data mis-sampled in 3 or more codewords passes M1's 16 bits of detection once in 65,536, and re-sampling nudged grids from the kept read's corners does not help, because the corner transform is not faithful at 1 to 2 px/module.
- The perspective search stays, because from about 8 % keystone a side it reads what the scale search cannot. Below 4 px/module drawn crisp, the two searches compete for the attempt budget.
- Every search uses the refined finder centre and the coverage re-read, because without either the searches lose low-density reads.
- Each grid is sampled once and read both ways round. Reading modules on demand through the transform is not used, because both orientations read more modules than one whole-grid sample.
- Reed-Solomon does not stop once the error locator's degree passes the cap, because a block the cap rejects still reports its corrected-error count, which only the full correction computes.
- A nudge seldom moves the format modules beside the finder, so many search grids get past the format word and repeat a grid already sampled. A grid fails on its modules alone when its format word names no word of its size or its block does not correct. The searches skip the decode of a grid whose modules match such a failure and charge it its decodes. A grid whose block corrects is decoded again, because the quiet zone read from the image can still decide.
- Codeword extraction does not branch on each module. A benchmark that decodes one symbol over and over lets the branch predictor learn its modules and hides that cost, so extraction is timed on symbols that change from call to call, and a parity test against a per-module walk holds its result.
- Kanji is decoded from a branch of its own, not a fourth arm of the mode `switch`, because the fourth arm measured slower on the other modes' decodes. Code layout is the likelier cause, so the shape is measured better, not explained.
