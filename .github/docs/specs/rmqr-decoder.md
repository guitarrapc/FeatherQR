# rMQR Decoder

This record covers what the rMQR Code (ISO/IEC 23941) decoder (`RmQRCodeDecoder`) does, why it is scoped as it is, and what building it taught. The [spec-to-code map](rmqr-spec-map.md) indexes the implementation, [rMQR Encoder](rmqr-encoder.md) covers the encoder, and what the three symbologies share is in [QR Symbology Architecture](qrcode-symbologies.md).

---

## What

`RmQRCodeDecoder` decodes rMQR symbols back into text.

### Matrix level

The input is `RmQRCodeData`, or a span with one byte per module plus its `width` and `height` (the format `RmQRCodeGenerator.Create(Span<byte>)` produces), with or without a light quiet zone. Uniform or asymmetric borders are stripped automatically.

The decoder takes the version from the physical dimensions and reads both format-information copies. `RmQRCodeDecodeInfo` reports the status, version, ECC level and corrected codewords. One overload returns a string, and another writes to a span destination sized by `GetMaxDecodedLength(version)`. A padded matrix can require a pooled copy of the core. The [spec-to-code map](rmqr-spec-map.md#decoding-pipeline-overview-matrix-level) draws the stages.

### Image level

The input is an `SKBitmap`, or a grayscale luminance span with its width and height (`TryDecodeImage`). A caller-supplied text span avoids allocating a result string. Scratch buffers backed by the pool can allocate on a cold call. When the version is unknown, size the span with `GetMaxDecodedLength(RmQRVersion.R17x139)`. An encoded image read from a stream (`Decode`, `DecodeAsync`) is decoded into a bitmap first.

Each [shared image decode pass](qrcode-symbologies.md#image-decode-passes) tries the finder candidates that the [shared candidate scan](qrcode-symbologies.md#single-finder-candidate-scan) ranks. Around each finder the version comes before any grid, and the grids are anchored on the sub-finder or fitted to the timing patterns along the symbol's edges. The [spec-to-code map](rmqr-spec-map.md#image-detection-and-sampling) draws the stages and their order.

On success, the result carries the symbol's four corners in image coordinates, in symbol order for a mirrored capture too (`RmQRCodeDecodeInfo.Corners`, with the contract and its bounds in [qrcode-symbologies.md](qrcode-symbologies.md#public-api-direction)). The perimeter is not traced again after a read to tighten a keystone's corners, because a trace costs about as much as a clean decode.

`DecodeImageSymbols` on luminance and `DecodeSymbols` on a bitmap or a stream, with an async form, return every rMQR symbol that decodes, each once, in the order found, with its corners. The array forms scan the whole image, and a span the caller lends stops the scan once it is full ([every symbol of an image](qrcode-symbologies.md#every-symbol-of-an-image)). The read of every symbology tries each candidate as rMQR when it does not read as Micro QR ([every symbol of any symbology](qrcode-symbologies.md#every-symbol-of-any-symbology)).

### Image decode figures

These figures show how the decoder reads each kind of input. [decode_figures.cs](../../../tools/decode_figures.cs) draws them from the library's own symbols and decodes each input through the public API, so every figure shows a real read. Rerun it when the pipeline changes.

#### Stage by stage

This clean R11x43 takes the main path.

![Stage by stage: luminance, global threshold, finder candidates, finder-side format copy, sub-finder, isotropic grid](../images/rmqr/decode-overview.svg)

- Luminance: the grey input.
- Global threshold: one Otsu split of the histogram into ink and paper.
- Finder candidates: patterns that read 1:1:3:1:1 along a line through their centre and pass the cross-checks, most confirmed first.
- Finder-side format copy: read beside the finder before any grid is fitted. It gives the version, and so the width and height.
- Sub-finder: searched for near the corner the version predicts.
- Isotropic grid: one rotation and one scale map the finder centre onto the sub-finder centre, and the grid is sampled at every module.

#### Reading the input figures

Each figure shows the input, with the decoder's findings drawn over it, above its path through the [image-level stages](rmqr-spec-map.md#image-detection-and-sampling). Every pass runs this path, in the order global threshold, inverted image, regional pass, midpoint sweep ([image decode passes](qrcode-symbologies.md#image-decode-passes)).

Green and grey boxes run for this input. Green marks the stages it depends on.

- Key (green): without this stage, the input would not read, or would read only after more failed grids. A grid is one sampling. Its coverage read counts as the same grid.
- Runs (grey): runs as for any input.
- Only if needed (dashed): runs only when the grids before it fail.
- Skipped (faded): does not run for this input.

The numbers on the boxes match the numbered notes.

#### Clean

This R11x77 is upright and crisp.

![Clean R11x77 and its path through the pipeline](../images/rmqr/decode-input-clean.svg)

The format copy reads at the measured scale and gives R11x77, the sub-finder is where that version puts it, and the isotropic grid anchored on it reads first. With only two grey levels, the grey-level stages stay off. At this density, so does the boundary table.

#### Rotated or mirrored

This R11x77 is turned and seen in a mirror.

![Rotated and mirrored R11x77 and its path through the pipeline](../images/rmqr/decode-input-rotated.svg)

1. Finder outline: the axis-aligned frames sample no grid. From the angular sweep on, the inner edges of the light ring give the finder's own axes, and one of the outline's frames, axes swapped, reads the format copy and so the mirror.
2. Perimeter trace: from that frame, the top row, left column and bottom row are followed run by run, and the grid fitted to their edges reads. Without the outline, a sweep frame and its isotropic grid read the symbol after the same number of grids.

#### Keystone distortion

This R11x77 is in perspective, its top edge shortened by 16 %, 8 % at each end.

![Keystoned R11x77 and its path through the pipeline](../images/rmqr/decode-input-keystone.svg)

1. Finder outline: the columns lean 30° at the finder. The square frame built from the finder's runs (dashed) misplaces the format copy, so no axis-aligned frame reads it. The light ring's outline includes the lean, and one of its frames reads the copy.
2. Perimeter trace: each dark run of the top row, left column and bottom row is found where the step of the runs before it predicts. One homography fitted to their edges reads with no correction. Without the trace, nothing reads.

With the top edge shortened 4 % at each end, the perspective search anchored on the sub-finder reads this symbol through error correction, before the outline is measured. At 8 %, only the trace reads it.

#### Non-square modules

This upright R11x77 has modules wider than tall.

![R11x77 with non-square modules and its path through the pipeline](../images/rmqr/decode-input-non-square.svg)

1. Axis-aligned frames: the module size is measured separately along each axis, from a six-module dark-light-dark run through the finder centre. Without the two sizes, the outline's frame reads after one more failed grid.

The isotropic grid scales the frame uniformly, so it keeps both sizes and reads first. The anisotropic grid is not needed.

#### Grey edges

This anti-aliased R11x77 is at about one and a half pixels per module, slightly turned.

![Anti-aliased R11x77 and its path through the pipeline](../images/rmqr/decode-input-grey-edges.svg)

1. Sub-finder: found several modules from where the version predicts it, and refined to its centre.
2. Isotropic grid: its rotation, set by the line from the finder to the sub-finder, follows the symbol's turn, which the axis-aligned frame does not.
3. Coverage re-read: the grid fails but gets past its format information, so it is re-read with each module's luminance interpolated at its centre and split halfway between the two levels, and that read succeeds.

#### Hidden sub-finder

This upright R11x77 has its sub-finder painted out, as damage or a label would.

![R11x77 with its sub-finder painted out, and its path through the pipeline](../images/rmqr/decode-input-hidden-sub-finder.svg)

1. Perimeter trace: no sub-finder is found, so no grid can be anchored on one. The trace needs none: it finds the runs of its three edges all the way to the painted-out corner, and the grid fitted to them reads.
2. Unrefined frame: without the trace, the frame at the scale that read the format copy is sampled on its own and reads the symbol after the same number of grids.

#### Snapped scale

This crisp R11x77 is at a non-integer scale, with modules snapped to whole pixels.

![R11x77 at a snapped scale and its path through the pipeline](../images/rmqr/decode-input-snapped.svg)

1. Finder-side format copy: at the scale measured at the finder, a few percent over the symbol's pitch, the copy does not decode. A few percent smaller, it reads and gives the version.
2. Sub-finder: found about a module from where the version predicts it. The isotropic grid anchored on it corrects the scale and reads. Without the sub-finder, the perimeter traced from the same frame reads after the same number of grids.

#### Low density

This crisp R11x77 is at a little over one pixel per module.

![R11x77 at low density and its path through the pipeline](../images/rmqr/decode-input-low-density.svg)

1. Finder candidates: the row-strided scan misses the finder, and the sweep of every row finds it.
2. Low density: each module is one or two whole pixels, which a fitted grid rarely follows, so the module boundaries are read along the top row and left column and each module is sampled between its own. The width and height counted from the boundaries give the version, and this grid reads before the format copy is tried. Two-pixel modules are marked.

### Supported

| Area | Coverage |
|---|---|
| Versions | All 32 (R7x43 … R17x139), identified by width × height and cross-checked against the format information |
| ECC levels | M, H |
| Data modes | Numeric, Alphanumeric, Byte (UTF-8, Shift_JIS or ISO-8859-1, chosen by the [shared heuristic](standardqr-decoder.md#decisions)), Kanji (JIS X 0208). ECI headers 1, 3, 20, 26 and 27 are read as text, and every assignment as bytes. `RmQRCodeDecodeInfo.EciAssignment` and the bytes calls follow [Standard QR](standardqr-decoder.md#supported) |
| FNC1 | Both modes, indicator `101` for first position and `110` for second (ISO/IEC 23941 7.4.8), reported as `RmQRCodeDecodeInfo.Fnc1` (`Fnc1Mode`) under the rules of [Standard QR](standardqr-decoder.md#supported). `Gs1ElementString.TryRead` reads the text and the mode as GS1 data ([GS1 data](qrcode-gs1-data.md)) |
| Quiet zone | Matrix: any light border, uniform or not (the dark modules' bounding box is the core). Image: 1, 2 and 4 modules verified. The finder scan needs some light margin around the finder |
| Error correction | Reed-Solomon per block at full strength (⌊ecc/2⌋ codewords per block), with corrections reported |
| Format information | Matrix: either copy alone is enough, with up to 3 bit errors per copy corrected. Image: the finder-side copy must be readable because it gives the version before any grid is fitted (at low density, the counted width × height does) |
| Output | `string` or `Span<char>`. With the lookup tables initialized and scratch buffers available in the pool, the string form allocates only the result and the span form allocates nothing |
| Image envelope | See below |

The measured image envelope (Tier 1 to 2) holds these inputs.

- Clean renders of every version and ECC level at 3 to 13 px/module and at non-integer scales, every version at 1.5 to 6 px/module in four rotations, and pixel-aligned renders from 1 px/module.
- Translation, right-angle and arbitrary rotation, mirroring and reflectance reversal.
- A shading gradient or a soft-edged shadow over part of the symbol, in images at least 33 px a side ([measured on all three symbologies](standardqr-decoder.md#input-envelope)).
- Non-square modules, tolerated as on every symbology ([qrcode-symbologies.md](qrcode-symbologies.md#data-model-direction)), and extreme aspect ratios.
- Rings printed or read thicker or thinner than their modules, through the shared finder check ([drawn for Standard QR](standardqr-decoder.md#thin-or-thick-rings)), with dark edges moved by up to about 0.15 of a module.
- Mild optical degradation (JPEG at quality 60, low contrast, additive noise).
- Keystone to 20 % at 2 to 6 px/module and to 40 % at 3 to 6 px/module, in any turn, mirrored too, narrowed along either axis or toward a corner. At 8 px/module, an edge shortened up to 8 % a side, except R7x139 and R9x139 at 8 %.
- The external PNG corpus.

The [image decode sweep](qrcode-test-fixtures.md#image-decode-sweep) measures this envelope on three encoders' symbols. Every drawn kind reads nearly every render, except anti-aliased edges under 1.25 px/module, where fewer than half read.

Photographs have no envelope, and no set holds rMQR photographs in number. On the sweep's renders through a pinhole camera, tilt to 55°, blur, noise, a bow and a small symbol in a scene read nearly every render, and barrel distortion of 5 to 20 % reads most. rMQR does not run Standard QR's search at reduced scale or the stages built on photographs after it, a measured choice ([standardqr-decoder.md](standardqr-decoder.md#decisions), Reduced-scale search).

### Not supported

- ECI assignments other than the five above, as text (`UnsupportedContent`, with the assignment named). The bytes calls read them.
- Structured Append, which rMQR does not define and has no mode indicator for.
- Kanji cells outside the JIS X 0208 repertoire, reported separately as `UnmappedCharacter`.
- Keystone past 40 %, and past 20 % below 3 px/module.
- Hard-edged shadows and heavy blur.
- Heavily styled symbols below about 5 px/module, because gradients make the finder runs too fuzzy.

## Why

- The decoder is explicitly typed, as for Micro QR, so Standard QR scanning keeps its performance and behavior. A caller with an rMQR matrix knows it.
- The version comes from the dimensions. A matrix whose format copies name another version is corrupt or wrongly cropped, not a smaller symbol, so the contradiction is rejected (`FormatInformationInvalid`).
- The quiet zone is stripped to the dark modules' bounding box, which is exactly the core, because rMQR has dark modules at all four core corners and timing patterns on every edge.
- Format is read before geometry, so every full grid is sampled with the dimensions known. Trying all 32 sizes would sample each frame 32 times, and the finder-side copy sits within 12 modules of the finder, where a coarse local frame reads it.
- The sub-finder is the far anchor, because the finder's scale, good to about a pixel over 12 modules, is 2 to 3 modules off at the far end of a 139-module symbol. The sub-finder gives the scale and rotation exactly, in closed form.
- Row-axis shear is searched with the two projective coefficients, because the line to the sub-finder runs almost along a row and so fixes rotation and row scale but not the columns' lean.
- The perimeter measures strong perspective, because every edge of an rMQR symbol is a timing pattern. One homography fitted to a few hundred edges averages out each edge's pixel error and needs no sub-finder.
- The finder's own outline comes before the sweep's square frames, because a finder in strong perspective is a parallelogram and a square frame puts the format copy a module or two off.
- Two cheap gates precede every full sample on the perspective path. The sub-finder-side copy must decode to the same version within distance 1, and the edge timing patterns must alternate, because wrong coefficients bend the symbol's middle even when both anchors are right.

## Decisions

| Decision | Choice | Revisit when |
|---|---|---|
| Correction cap | Each block is capped at full Reed-Solomon strength `t = ⌊ecc/2⌋` (`RmQRConstants.GetErrorCorrectionCapacity`), because rMQR appears to reserve no misdecode-protection codewords `p`. The values are inferred, not read from ISO/IEC 23941 Table 8, which is paywalled. The evidence is a block structure that leaves at most one unused ECC codeword per block, and `probe-rmqr-capacity`, which finds zxing-cpp agreeing on all 64 rows ([QR Test Fixtures](qrcode-test-fixtures.md)) | Someone reads Table 8 in the published standard (open, and due before a release that advertises rMQR conformance), or `probe-rmqr-capacity` fails against a newer zxing-cpp |
| Format copy arbitration | On the matrix path only copies whose version matches the dimensions count, the closer wins and a tie goes to the finder side, so a copy miscorrected toward another version's word cannot veto the valid one | A need to recover a damaged finder-side copy at the image level |
| ECI on decode | The shared segment reader maps the assignments to ISO-8859-1, UTF-8 or Shift_JIS as for Standard QR ([Standard QR](standardqr-decoder.md#decisions), Bytes output) | Demand for other charsets (a cross-symbology decision) |
| Corpus expectations | libzint symbols decode with 0 corrections, and qrtool symbols with at most 1 (a documented tail defect), on both paths | qrtool fixes the defect (then regenerate, and tighten to 0) |
| Image search budgets | The shared scan's eight finder candidates ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)) and at most 256 full-grid decodes per candidate | A measured input class needs more, or the budget dominates a common failure |
| Decode effort | At `Fast` a grid that is the symbol's and whose data does not correct leaves its candidate one decode, the bent grid's. The grid is the symbol's when its modules are 2 px or longer, at most one in twenty of its fixed modules (the function modules but the two format words) differ from the version's, and nine in ten edges of the two timing rows lie within a quarter module of it. `Standard` searches on, and reads some symbols damaged past their error correction through a grid a fraction of a module off, where a sample falls on a neighbouring module. `Fast` gives those reads up for the time of an image that does not read. The read of every symbology gives rMQR its caller's effort, and ends the candidate for Micro QR too where this rule ends it for rMQR ([every symbol of any symbology](qrcode-symbologies.md#every-symbol-of-any-symbology)) | A read of a symbol within its error correction is lost at `Fast`, or the reads `Standard` keeps are found another way |
| Sub-finder search order | Outward ring by ring, stopping at the first perfect 25 of 25 match, because the version's prediction is usually within a few modules | Noisy inputs where the true position scores under 25 while a nearer position scores 25 |
| Perspective search gate | The search opens once the isotropic or anisotropic grid gets past its format information. The unrefined frame does not open it, because it reads the finder-side copy through the samples that gave the version and so passes even on a Standard QR image. Opening the search from it made failing decodes up to several times slower | A condition that tells a keystoned rMQR from a Standard QR image or noise, at most +3 % on common failures and at most twice the time on any unreadable distorted rMQR |
| Perspective search cost | The 325 pairs of projective coefficients of a shear step go through the format copy gate together, a pair a vector lane, because some 13,000 grids a search fail there and that gate was most of the time of an image that does not read. The edge timing gate goes from the middle column, farthest from both anchors, outward, past the columns beside an alignment pattern, and gives up once over an eighth of its samples are off. Neither changes which grids are decoded or their order. A search with the arguments, to the bit, of one of the last eight that failed in the same reading is not run again where the reading has both finder scans. The midpoint pass of a one-symbol read is a sweep alone and keeps none, since only the two scans together repeat a search: the strided scan and the sweep can give one finder two module sizes whose frames come out the same. A search from a finder placed a fraction of a pixel off is run, since it can read ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)) | The grid decodes behind the gates, or their reads by coverage, become most of a failing read |
| Strong perspective | The perimeter trace ([Why](#why)) runs in the finder's outline frames and in each axis-aligned or sweep frame whose copy read an exact codeword. The perspective search stays beside it, because it still reads renders the trace misses | A distortion the trace cannot follow, or a finder sheared past about 45° |
| Lens distortion | A lens shortens a wide symbol's module pitch toward both ends, which no plane follows, so a grid bent onto the traced top and bottom rows is tried when the traced grid fails and those rows bend off its plane. One is tried per finder candidate and tracing policy, because later ones sample nearly the same pixels | A column the bent grid cannot follow, or a top or bottom row lost at its end |
| Long-axis bend | A card bent about the long axis bows each column, so the bent grid also traces the right column and moves the rows by each column's bow. That trace stops above the sub-finder, whose run it meets about a module off. After a frame fails with a turned left walk, one retry per finder candidate runs without turning, because a turn can send the bottom trace off its timing row | A column bowed below its sub-finder, a column whose trace misses its first run, or a bottom row lost under a strong bend |
| Lost timing stretch | A stretch of the top or bottom row the trace misses, as a scuff, faint print or glare leaves, is projected from a polynomial fit to the row's measured runs ([Lessons learned](#lessons-learned)), because through a lens a carried step drifts a module off within 8 modules. A projection gives up past 16 modules, and a trace that ends in more than two missed runs fails rather than extrapolate the far corner | A stretch longer than 16 modules, one that reaches a row's corner, or a stretch of the left column lost |
| Failed-decode cost | The finder-side copy is accepted within 3 bits, because anti-aliased, bilinear and keystoned renders read it 2 to 3 bits off at the unrefined frame. So it passes random data about a quarter of the time, and the sub-finder search, run on many wrong frames, stops as early as its result allows (a template off the image, a position below the acceptance floor, a lean its lattice screen empties). The screen counts a point near a pixel edge as a match either way, so its result equals the unscreened search's bit for bit. For the same reason, a format read that only an exact word or a copy within a bit of the version can pass stops at the first bit that rules it out | A per-candidate budget on sub-finder searches, which is untried |
| Finder agreement | A candidate's square frames are tried only when one reads at least 39 of the finder's module centres as the pattern ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)). The outline's frames are tried either way, because a symbol tilted 55° reads through them while none of its square frames reaches 39 | A read lost at a finder whose square frames and outline all fail the bound |
| Corner agreement of a frame | A frame of an axis pair is tried only when at least 40 of the 64 module centres at its finder corner read as the pattern: the finder's 49, and the 15 of the light separator past its right and lower sides (`FinderShapeProbe.CornerFollows`). The eight frames of a pair share the 49 and differ in the sides the separator lies on. A symbol's frame reads nearly all 64 and texture's about half, and every format read on texture's frame is a search lost. A separator centre off the image agrees, as the quiet zone of a symbol at the image's edge does. A frame under 1.5 px per module is not judged, as for the finder agreement: frames that read through their module boundaries read as few as 29. The outline's frames are not asked | A read lost on a frame of 1.5 px per module or more whose corner reads under 40 |
| A Standard QR symbol's finder | After the axis-aligned frames and the frames of the finder's outline, before the square frames of the angular sweep, the decode asks whether the candidate is a Standard QR symbol's finder with two others of its finder scan, and ends on a yes ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)). Nearly all of the time such a finder took went to the sweep's frames, and on sheets of rMQR symbols every read came before them, so no symbol there is judged. A Standard QR image read as rMQR then reports `NotDetected` where its finders give their evidence, since a finder that got a yes reports nothing | An rMQR read lost beside a Standard QR symbol, or a caller that told a Standard QR image by `DataUncorrectable` |
| Finder candidate scan performance | When the strided scan reads nothing, the decoder reruns the whole decode over the full finder sweep. The trigger sits in the caller, because only "did anything decode" asks about the symbol, and a trigger inside the scan lets a second code or noise suppress the sweep ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)) | - |
| Luminance conversion performance | All three symbologies share the converter ([qrcode-simd-tiers.md](qrcode-simd-tiers.md)). The AVX2 tier is bit-exact, and the ARM64 dot-product tier vectorizes every alpha shape by classifying each row once. On WebAssembly partially transparent blocks and composite-mode rows stay off the vector composite, which ran slower there | A layout beyond BGRA, RGBA and RGB888x |
| Grid sampling performance | The projective sampler divides by the denominator, where Standard QR's row kernel multiplies by one reciprocal, because reciprocal rounding can select a different pixel. A faster sampler needs a different data layout, because the gather sets the floor and NEON has no gather instruction | - |
| Too-small destination is terminal per finder candidate | As in the [single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan). A noise frame holding no symbol can rarely report `DestinationTooSmall` with a one-character destination, a residual accepted | A caller reports growing its buffer for an image with nothing in it |
| Codeword extraction performance | Per-version tables built from the encoder's own predicates hold the walk order with the mask fused in (up to about 100 KB for all 32 versions), and every tier is tested against the per-module reference walk. The ARM64 tier has no size switch, because its cost per bit falls smoothly with the symbol's bit count and it beats the table walk on every version. On WebAssembly the 128-bit tier skips sparse symbols, which lose there | Extraction stops being a material share of matrix decode |
| Every symbol of an image | In Standard QR's shape, over the shared scan ([every symbol of an image](qrcode-symbologies.md#every-symbol-of-an-image)). On an image of one symbol it costs about the one-symbol read plus a search of the rest of the image, and photographs full of Standard QR finders cost several times the one-symbol call | A failing search made cheaper for the one-symbol call too, which would move the entry with it |
| FNC1 indicators | `101` and `110` are FNC1 in first and second position, read as in Standard QR ([standardqr-decoder.md](standardqr-decoder.md#decisions)), and are not reserved. The mode tables of two readers, zxing-cpp among them, and two writers, libzint among them, agree, and zxing-cpp, the fixture gate's reader, reads both writers' rMQR GS1 symbols as `]Q3`. The standard's public preview lists the clauses 7.3.8 "FNC1 mode" and 7.4.8 "FNC1 modes", but its mode table was not read | ISO/IEC 23941's mode table, if it is read and disagrees |

## Lessons learned

- A grid whose fixed modules all read as the version's can still lie a third of a module off the symbol, and the next grid of the search reads what it did not. The fixed modules say which modules were sampled, and only their edges say where the grid lies. Renders with damage near the correction capacity showed it, and neither undamaged renders nor renders far past capacity did.
- The rule that ends a search at the symbol's own grid needs a least module length. Without the 2 px bound it lost reads of symbols within their error correction, each a bilinear render at 1.5 to 1.75 px a module.
- A claim that a standard lacks something needs a source, and a test pins the decoder to that source, not to this record (FNC1 indicators). A test vector from an independent reader's suite is worth more than one computed by hand.
- Once the encoder is module-exact against external lineages, a round trip is a weak test, so the decoder's tests rest on the external corpus and on damage classes.
- Damage tests check what Reed-Solomon can do, not the constant that claims it, since a test that reads `GetErrorCorrectionCapacity` agrees with any capacity.
- Two format copies hide a fault in reading one, so a format reader's test damages the copy it does not read, or reads each bit alone.
- Reverting the perspective quadratic's `|sv|²` correction to `|v|²` stays below the gates' tolerance, so no read shows it. `RmQRPerspectiveSearchParityTest` compares each grid's transform with a second derivation of it instead.
- The bound of 256 grid decodes a candidate looked like the cost of an image that does not read. The previews before the decodes were, about nine tenths of the time, so a lower bound would have given up reads for little.
- The scale search for a snapped render's format copy is not bounded by the finder's smaller axis and does not search the row pitch, because both make failures slower. It does not reuse an earlier scale's sub-finder, which moves between scales.
- The anisotropic grid stays for crisp renders with rows under 2 px, where the isotropic grid's small turn misses the far rows.
- Edges are located at the midpoint of the two levels, not at the threshold, which on a two-level image moves every edge half a pixel into the dark.
- Chords across a finder stay off the edge of its centre square. Under 2.5 px/module two-module chords show shear that is not there, so the shear gate judges the second measurement.
- A trace is not skipped where another frame already traced that side, and a failed traced grid does not end the search over scales, because a later attempt can be the one that reads.
- An edge fit takes the degree its scatter allows. Along a row it is cubic when the measured runs span at least 20 modules and at most quadratic below that, and across the row one degree lower, because a cubic through points scattered by a few tenths of a pixel carries the prediction onto the next row.
- A trace part is measured on renders that tell its variants apart, and a rule that moves corners is judged by each read's corners against the drawn ones, not by a count of reads.
- A planted fault that survives the suite asks for a probe of the class the rule guards, because two sets can rank a rule opposite ways.
- The trace marks a missed edge as NaN, which passes a distance bound, so tests assert the edge was met before they measure it.
- Clean-only benchmarks cannot rank the correction path, because a corrected block runs the syndrome pass twice. The corrected-decode benchmarks keep a damage draw only when the decoder reports exactly the intended corrections.
- An early exit on the failure path is tested once per row, not per sample, because a per-sample test slowed the successful path.
- Column pairs are not split into clean and irregular ones, because PEXT and PDEP take arbitrary masks and the split left most bits of the 27-wide versions on a per-bit loop.
