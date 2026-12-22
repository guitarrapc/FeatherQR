# Standard QR Decoder

This is the design record for the Standard QR decoder (`QRCodeDecoder`): what it does, why it is scoped this way, and what implementing it taught. Implementation details are in code comments (see the [spec-to-code map](standardqr-spec-map.md)). Micro QR and rMQR have their own records, [Micro QR Decoder](microqr-decoder.md) and [rMQR Decoder](rmqr-decoder.md), and what the three share is in [QR Symbology Architecture](qrcode-symbologies.md).

---

## What

`QRCodeDecoder` decodes QR codes back into text at two levels.

### Matrix level

The input is `QRCodeData` or a byte-per-module span, the format `QRCodeGenerator.Create(Span<byte>)` produces.

The decoder runs the inverse pipeline: format info → unmask → codeword extraction → deinterleave → Reed-Solomon correction → bit stream parsing. The `Span<char>` overloads allocate nothing in steady state.

### Image level

The input is `SKBitmap`, a grayscale luminance span, or an encoded image read from a stream, which is decoded into a bitmap first ([qrcode-symbologies.md](qrcode-symbologies.md#public-api-direction)).

The image level locates the symbol, samples its module grid and hands the grid to the matrix level. On a clean image the first try reads. When it does not, the decoder binarizes the image again, tries other corners and triples, other dimensions and other grids, reads a failed grid again, infers a lost third finder, and reads the image at reduced scale. Each retry runs only after the readings ahead of it fail, so an image the first try reads runs nothing else. At `ImageDecodeEffort.Fast` two retries are left out: the scan of the rows the strided finder search skipped, and the regional pass's rule for dim blocks ([Decisions](#decisions), Decode effort). A read ends the search, and so does a verdict on the content, except that a verdict from the positive global pass still lets the negative global pass run ([image decode passes](qrcode-symbologies.md#image-decode-passes)). The [spec-to-code map](standardqr-spec-map.md#image-level) draws every stage in order, the [Decisions](#decisions) give the reason for each retry, and the [figures](#image-decode-figures) below show which stages each kind of input depends on.

On success the result carries the symbol's four corners (`QRCodeDecodeInfo.Corners`, contract in [qrcode-symbologies.md](qrcode-symbologies.md#public-api-direction)) from the mapping that decoded, in the pixels of the image given, even when the symbol was read at a reduced level. The public remarks of `SymbolCorners` bound them. The bounds were measured on two-level images, and a grey-level image, where the alignment centre is refined to a fraction of a pixel, was not measured again.

### Image decode figures

These figures show how the image decoder reads each kind of input. [decode_figures.cs](../../../tools/decode_figures.cs) draws them from the library's own symbols and decodes every rendered input through the public API, so every figure shows a real read. Rerun it when the pipeline changes.

#### Stage by stage

This figure shows a clean symbol on the main path.

![Stage by stage: luminance, global threshold, finder triple, corner from the triangle, alignment search, matrix decode](../images/standardqr/decode-overview.svg)

- Luminance: a grey image comes in.
- Global threshold: one Otsu split of the histogram separates ink from paper.
- Finder triple: each finder reads 1:1:3:1:1 along a line through its centre.
- Corner from the triangle: the top-left finder is the one opposite the longest side.
- Alignment search: the pattern is searched for where the finders' frame predicts it and anchors the four-point transform that samples the grid.
- Matrix decode: format information, unmasking, deinterleaving and Reed-Solomon give the text.

#### Reading the input figures

Each figure shows the input, with the decoder's findings drawn over it, beside its path through the [image-level stages](standardqr-spec-map.md#image-level). Every binarization pass runs this path: the global threshold, then the inverted image, then the regional pass (see [image decode passes](qrcode-symbologies.md#image-decode-passes)). The matrix decode at the bottom reads every grid, and reads it again transposed unless the first read decodes it or gives a verdict on the content.

Green and grey boxes run for this input. Green marks the stages it depends on.

- Key (green): without this stage the input would not read, or would read only after more grids fail than with it. A grid is one sampling of the symbol. Reading it again transposed, by coverage or in module space is the same grid.
- Runs (grey): the stage runs as it does for any input.
- Only if needed (dashed): the stage runs only when the grids before it fail.
- Skipped (faded): the stage does not run for this input.

Numbers on the boxes match the numbered notes under each figure.

#### Clean

The input is a screenshot, a render or a flat scan: upright, crisp and flat. The first grid decodes.

![Clean input and its path through the pipeline](../images/standardqr/decode-input-clean.svg)

With only two grey levels, one global threshold splits ink from paper and the grey-level stages stay off. The strided row scan crosses each finder's centre band, and the column, the row again and the falling diagonal confirm each candidate. The top-left finder is opposite the longest side, and the cross product tells the other two apart. In whole pixels the module sizes agree at both ends of each finder line, so the finders' frame is the parallelogram of the centres. The alignment pattern is found where the frame predicts it and anchors the fourth corner.

#### Rotated or mirrored

The symbol is at any angle, mirrored or not.

![Rotated and mirrored input and its path through the pipeline](../images/standardqr/decode-input-rotated.svg)

1. Finder centres and module sizes: sizes are measured along the finder lines, because an image row crosses a turned finder on the slant and reads it up to √2 too long.
2. Matrix decode: a mirrored capture has the same finders but a transposed grid, so a grid that neither reads nor gives a verdict on the content is decoded again, transposed.

A finder reads 1:1:3:1:1 along any line through its centre, so the row scan finds it at any angle. The longest side of the centres' triangle is still the diagonal, so the corner does not depend on the angle. The transform includes the turn, so sampling works as it does upright.

#### Keystone distortion

A flat symbol is tilted away at the bottom, so near modules look larger than far ones.

![Keystone input and its path through the pipeline](../images/standardqr/decode-input-keystone.svg)

1. Finder centres and module sizes: along a finder line that runs into the distance (here the left one), the module size differs at its two ends.
2. Finders' frame and dimension candidates: the frame is the one plane that fits the three centres and both lines' size changes.
3. Alignment search: the frame predicts where the alignment pattern sits and how the grid turns there. The parallelogram of the centres drifts away from it as the tilt grows.
4. Four-point transform: the three finder centres and the alignment centre anchor a four-point transform, which samples the grid.
5. Parallelogram or frame grid: if the anchored grid fails, the parallelogram grid is tried. With no alignment pattern found, the parallelogram comes first and the frame after it.

Perspective also makes a finder taller or shorter than it is wide, as here. The column cross-check accepts that stretch within a window relative to its row, and beyond it only if the rising diagonal also reads 1:1:3:1:1, which a steeper tilt needs. Whenever the frame foreshortens, each finder line's count uses the geometric mean of its end sizes. On a version this small the plain mean snaps to the same size, and on a large one it would come up short. Here every finder column stays within its row's window, the shape's corner is right, and only three candidates are found.

#### Grey edges and wrong modules

The edges are anti-aliased or resampled, and a few modules read the wrong way.

![Input with grey edges and wrong modules, and its path through the pipeline](../images/standardqr/decode-input-degraded.svg)

1. Coverage re-read: if the grid fails, it is read again by coverage, which interpolates each module centre and splits it halfway between the two levels.
2. Matrix decode: Reed-Solomon corrects the wrong modules, up to each block's capacity.

Grey edge pixels fall between the histogram's two levels and turn on the grey-level stages. Each finder centre moves to the centroid of its centre square's darkness, a fraction of a pixel, and the module sizes are measured again to sub-pixel edges. Here the grid reads without the refined centres and sizes. At a lower density, a finder whose runs just miss 1:1:3:1:1 is measured again from the grey levels before it is rejected. Heavy blur and heavy damage are out of scope.

#### Thin or thick rings

A thin print, ink spread or a blurred ring cut by one threshold moves every dark edge the same way, here inward.

![Input with thin rings and its path through the pipeline](../images/standardqr/decode-input-thin-rings.svg)

1. Finder triple: through a finder's centre every dark run is shorter than its modules and every light run longer, so the column, the row again and both diagonals miss 1:1:3:1:1. Each is read again by its same-polarity edge distances, which a uniform shift of the dark edges leaves at 2, 4, 4 and 2 modules, and the finder must then also read along its rising diagonal, as a closed ring does.

The row scan still accepts only 1:1:3:1:1 and finds each finder on an off-centre row that reads that ratio. A finder whose edges moved by a quarter of a module or more, or that no row reads as 1:1:3:1:1, is not found (see [Input envelope](#input-envelope)). The first grid then reads.

#### Uneven lighting

A soft-edged shadow covers part of the symbol. The global threshold falls between lit and shadowed paper, so shadowed paper reads as ink.

![Input under a soft shadow and its path through the pipeline](../images/standardqr/decode-input-lighting.svg)

1. Binarization pass: when no single threshold splits ink from paper, the global passes read nothing and the regional pass runs, comparing each pixel with the mean black point of the blocks around its own.
2. Binarization pass: the regional pass binarizes the positive image first and runs the same path on it. Here that reads, so the negative is never binarized.

The result has only two levels, so the grey-level stages stay off: the centres are not refined and no grid is read by coverage. A grid that fails there is still read again in module space, from the grey image the binarization was made from. The regional pass is skipped in three cases: after a global pass gives a verdict on the content, for an image too small for one neighbourhood of blocks, and for a polarity it would binarize exactly as the global threshold did. A hard-edged shadow is out of scope.

#### Low density

A crisp render near one pixel per module has modules one or two pixels wide.

![Low-density input and its path through the pipeline](../images/standardqr/decode-input-low-density.svg)

1. Finder triple: the runs come out in whole pixels, one or two per module, too coarse for a ratio check. A crisp finder is accepted when the row above or below repeats its runs pixel for pixel and all 49 of its modules read through the edges its row and column measured.
2. Low density: for an upright or right-angle symbol, the module boundaries are read off the two timing patterns, finder to finder, and off the finders' own lines. The grid is sampled between them, each module wherever its edges fell.
3. Low density: both timing lines must read as timing patterns of the same dimension, which names the version.

This path is tried first for every corner. When it reads, nothing after it runs.

#### Light on dark

The modules are light on a dark background, as on a dark-mode screen.

![Light-on-dark input and its path through the pipeline](../images/standardqr/decode-input-light-on-dark.svg)

1. Binarization pass: in the positive image the finders' rings do not read 1:1:3:1:1, so the global positive pass reads nothing.
2. Binarization pass: the inverted pass decodes the inverted image, mirroring the histogram instead of counting it again, and runs the same path.

From the finder triple on, the path is the clean one.

#### Large version

The symbol is version 14 or up, in perspective, with the bottom-right alignment pattern lost, so the rest of the alignment lattice anchors a mesh.

![Large-version input with the alignment lattice, and its path through the pipeline](../images/standardqr/decode-input-large-version.svg)

1. Mesh over the alignment lattice: nothing anchors the four-point transform's fourth corner, so the mesh is decoded first. Without it, the parallelogram and its coverage re-read fail, and the frame grid reads after them.

An intact symbol reads through the anchored four-point transform, as in the keystone figure. A flat symbol in perspective is one projective map, which four correct points fix, while the mesh only interpolates between measured nodes. So when the alignment search anchors the transform, the mesh runs after it and its coverage re-read, for a symbol bent off the plane or a fourth anchor found on another mark.

From version 7 the alignment patterns form a lattice of 3 × 3 positions or more, whose row and column at coordinate 6 lie on the timing patterns. Every node is measured on the image, around where the finders' frame puts it, moved by what the nodes already placed beside it were off the frame by. The three corner nodes have no pattern and are placed by the finders' own outlines. A node not found keeps its prediction, and the mesh is kept when half the interior nodes are found. A module is placed through three nodes of its lattice line, the two of its cell and the one beyond the nearer of them, so a line of modules carries the curvature its nodes measure. A 3 × 3 lattice, versions 7 to 13, is one such cell over the whole symbol.

### Support tiers

"Tier" is this project's shorthand for image-input difficulty, not standard QR terminology. Tiers 1 and 2 have a measured envelope that tests hold. Tier 3 has none.

| Tier | Input class | Status |
|---|---|---|
| Tier 1 | Clean images: screenshots, rendered QR codes, flatbed scans, arbitrary rotation, mirroring, reflectance reversal, a shading gradient or a soft-edged shadow over part of the symbol. No meaningful perspective distortion | Supported, see [Input envelope](#input-envelope) |
| Tier 2 | Tier-1-clean images in perspective (keystone) | Supported within the measured envelope, see [Input envelope](#input-envelope) |
| Tier 3 | Camera photographs: strong perspective, hard-edged shadows, blur, glare, a curved or damaged symbol, a symbol on a screen | Measured on photograph sets, with no envelope promised. See [Photographs](#photographs) and [Why](#why) |

Matrix-level decoding takes an exact module matrix as input, so the tiers apply only to the image level.

### Supported

| Area | Coverage |
|---|---|
| Versions | 1–40 |
| ECC levels | All |
| Segment modes | Numeric, Alphanumeric, Byte, Kanji (JIS X 0208, which the generator writes on request for text JIS X 0208 holds) |
| ECI | Read as text under ISO-8859-1, UTF-8 and Shift_JIS (ASCII, JIS X 0201 half-width katakana and the JIS X 0208 cells Kanji mode reads), and as bytes under every assignment. On the text calls `QRCodeDecodeInfo.EciAssignment` reports the first assignment the stream declares, on a read and on a read whose content is no text (`UnsupportedContent`, `UnmappedCharacter`). On a bytes read it reports the assignment the bytes of its Byte and Kanji segments are under. A designator number past 999999 is `UnsupportedContent` in both |
| Text handling | UTF-8 BOM, multi-segment streams, and a Byte segment with no ECI header read as UTF-8, Shift_JIS or ISO-8859-1 by its bytes ([Decisions](#decisions), Byte-mode charset heuristic). A guessed Shift_JIS pair with no JIS X 0208 cell fails the read with `UnmappedCharacter`, as in Kanji mode |
| Bytes | `TryDecodeBytes`, `TryDecodeImageBytes`, `DecodeImageSymbolsBytes` and the SkiaSharp `TryDecodeBytes(SKBitmap)` return the bytes the symbol carries, with no charset applied: a Byte segment as written (a byte order mark kept), Numeric and Alphanumeric as ASCII, Kanji as the Shift_JIS pair of each character whether or not JIS X 0208 assigns it, and the FNC1 separator as 0x1D. A stream whose Byte and Kanji segments fall under two assignments is `UnsupportedContent` ([Decisions](#decisions), Bytes output) |
| Structured Append | The header is read wherever it sits in the stream and reported as `QRCodeDecodeInfo.StructuredAppend` (0-based index, count, parity), and the caller reassembles the parts by the rules on `QRStructuredAppend`. A header past its count, a second header or a truncated one is `InvalidBitstream`, and a set of one is accepted. The bytes calls return each part's bytes, which joined in index order are the set's bytes wherever the cut fell. The text calls return each part as text, so a cut inside a multi-byte character shows as U+FFFD at both edges where the symbols declare UTF-8, and as each Byte segment read by its own bytes where they declare nothing. This library and the pinned encoder oracles cut between characters |
| FNC1 | Both modes are read and reported as `QRCodeDecodeInfo.Fnc1` (`Fnc1Mode`): `IsFirstPosition` for GS1 data, `IsSecondPosition` with `ApplicationIndicator`, the 8-bit codeword, for an AIM industry format. The text is the data, the element string in first position. Each separator is U+001D, whether it came as `%` in an Alphanumeric segment or as 0x1D in a Byte segment, and `%%` in an Alphanumeric segment is one `%`. No symbology identifier or application indicator is put in the text, and the remarks of `Fnc1Mode` show how to build the standard's transmission. `Gs1ElementString.TryRead` in the `FeatherQR.Gs1` package reads the text and the mode as GS1 data ([GS1 data](qrcode-gs1-data.md)). FNC1 is accepted once, before the first data segment, with the ECI and Structured Append headers on either side of it in either order. An indicator after a data segment (an empty one included), a second indicator, or an application indicator outside 00-99, 165-190 and 197-222 is `InvalidBitstream` |
| Image transforms | Arbitrary rotation, mirroring, reflectance reversal (light-on-dark) |
| Lighting | A shading gradient, or a soft-edged shadow (its edge a few modules wide) over part of the symbol, on images at least 33 px a side. It is read through a regional binarization, tried after both polarities fail on the global threshold. Limits are under [Input envelope](#input-envelope) |
| Perspective (Tier 2) | Keystone in every version, within the bounds under [Input envelope](#input-envelope) |

### Unsupported

These are detected and reported, never misdecoded:

- Other ECI charsets as text. The text calls return `UnsupportedContent` with the assignment named, and the bytes calls read the symbol

### Input envelope

The envelope covers the Tier 1 and 2 inputs above, with perspective limited to the keystone bounds below. Photographs are measured apart, under [Photographs](#photographs). The [image decode sweep](qrcode-test-fixtures.md#image-decode-sweep) measures these bounds on synthetic renders, and tests assert levels inside them with margin. Reflectance reversal (light-on-dark) costs one inverted retry. Non-square modules from thermal printers and laser markers decode, as on the other symbologies ([qrcode-symbologies.md](qrcode-symbologies.md#data-model-direction)).

A crisp render (every pixel wholly dark or light, the symbol along the image axes) reads from 1 px/module, whole or fractional. Anti-aliased or resampled edges read from about 1.5 px/module, and rotated or keystoned symbols from about 2.

When rings print or read thicker or thinner than their modules (ink spread, a thin print, blur), a finder is found as long as every dark edge moved by under a quarter of a module and some row through it still reads 1:1:3:1:1. Fewer symbols read as the shift nears a quarter of a module.

A keystone shortens one edge of the symbol by its share of the width. On every version, at any turn, a keystone reads to about 40 % at 3-6 px/module and to about 20 % at 2-3 px/module, and most renders still read to about 50 % and 30 %. The same bounds hold when the plane is tilted about both axes, in any direction or toward a corner.

Lighting is measured with ink at 30 on paper at 220 (about 7:1), on renders cropped to the symbol and its quiet zone, under a shadow edge three modules wide and light from eight directions, on all three symbologies. The bounds are measurements, not a contract, and a single placement often reads further. The README and the public remarks carry no number, because each number put there kept needing a condition it did not state (density, anti-aliasing, rotation, contrast, margin).

- Under a linear ramp that takes 80 % of the light across the image, a crisp symbol at 4 px/module reads in every direction, except rMQR R7x43, which loses some directions.
- Under a 40 % shadow, a crisp symbol along the image axes reads from about 2.6 px/module, a crisp turned symbol from about 3.6, and anti-aliased edges from about 4.5. Below these densities losses start at shallower shadows. Micro QR M1 holds the same shadow.
- Lower contrast holds less. Ink at 60 on paper at 200 holds to about 30 %, and ink at 100 on paper at 170 to about 17 %.
- A margin wider than the quiet zone makes the global threshold split lit paper from shadowed paper instead of ink from paper. The regional pass reads most of what that loses, and losses start between about 26 % and 36 %, by symbol, margin and density.
- A symbol on paper in a dim part of the image, at or below level 64, beside a lit part that sets the global threshold, reads through the regional pass when its ink and paper lie 17 or more levels apart. Version 3 with ink at 2 reads so from 3 px/module, along the axes and turned 30°, wherever the lit part lies, and so does ink at 30 on paper at 50. With paper at 64 some shapes read, and from paper at 65 no shape reads at 20 levels apart. Where the lit part lies above or to the left, the paper must also stand 17 or more levels off the board around it, and at 14 few shapes read, because flat blocks pass the lit blocks' black point to the right and down until a block whose range passes the floor. Where the lit part lies below or to the right, ink and paper 10 to 16 levels apart read from 4 px/module.
- At 4 and 6 px/module, in whole pixels along the axes, deeper shadows read to about 54 %. Where the modules line up with the 8 × 8 blocks (8 and 16 px/module), every block is flat and takes its black point from the lit blocks above and to its left, so the regional pass reads only the directions whose shadow falls away from those blocks. Reading past half a shadow on block-aligned modules is open.
- An image under 33 px a side has no 5 × 5 neighbourhood of blocks and is read with the global threshold only.

#### Photographs

Camera photographs have no envelope. They are measured image for image on two public photograph sets, one of them sorted by capture condition, and on photograph-like camera renders. The classes still open against other readers are listed in [qrcode-test-fixtures.md](qrcode-test-fixtures.md#where-the-gap-stands).

The camera renders read through a tilt to 55°, blur of up to 0.45 module, noise to 30 grey levels, a bow of 1 to 4 modules, a small symbol in a textured scene, and the lens of a phone. Barrel distortion reads well to about 10 % and falls off past it.

No read on either set has returned a text other than the expected one. The unread photographs that were probed have separate causes, mostly capture conditions such as an over-exposure or a reflection over a finder, and none forms a class. The README and the API docs name no other reader for the photographs this decoder does not read. That choice is the caller's.

---

## Why

- Tiers 1 and 2 are promised and photographs are measured. An input class joins the envelope when a set shows it reads and a test can draw it. Read rates differ widely from one photograph set to another, so one sentence about photographs would be wrong whichever way it leans. The records give the sets and the classes, the README names the classes without numbers, and each symbology's scope sentence is written from what was measured for it. rMQR has no photograph set, so its XML doc names tilted, blurred or noisy images, not photographs. The core takes no dependency outside the BCL and stays auditable, so it uses no learned detector.
- The decoder is built on the encoder's own tables, so the two sides cannot drift apart. It reads the encoder's per-version placement tables for its blocked-module map and its codeword runs, and the format-information decoder matches against patterns from the encoder's `GetFormatBits`. A round trip therefore cannot catch a wrong table, because both sides would be wrong together. So the per-module zigzag walk, which reads none of the run tables, stays in the assembly as the reference, and a parity test checks the run walk against it for every version and mask.
- Round-trip testing strengthens the encoder. Every `Create` output can be verified in-process (`encode → decode == input`) without ZXing, and tests in both directions between this library and ZXing cross-validate against an independent implementation.
- Decoding fails closed, because a wrong decode is worse than a failed one. Reed-Solomon correction re-verifies syndromes after applying corrections, and format decoding requires Hamming distance ≤ 3 (the BCH(15,5) correction bound).
- Decoding allocates nothing in steady state. Matrix decoding works in stack or pooled buffers, and a Release-only test holds the `Span<char>` overloads to no heap allocation.

---

## Decisions

| Decision | Choice | Revisit when |
|---|---|---|
| Version | On the matrix path the size gives the version exactly. On the image path the version information (version 7 and up) is read on every symbol, because clean anti-aliased renders at 3 to 4 px/module put the dimension estimate two or more versions off | - |
| Codeword extraction | Walk the encoder's placement runs, which add one small table in all. A cached mask stream per version and mask is slightly faster, but it stays resident and grows with every version and mask seen. Reading `QRCodeData`'s packed bits directly was slower than unpacking first | - |
| Matrix decode performance | Tuning stopped where further gains would no longer show in an image read, of which the matrix decode is a few percent | A caller that decodes a `QRCodeData` or a module matrix directly turns up with a profile |
| Image path performance | An image stage is made faster only when it keeps the same result bit for bit on every fixture (threshold, candidates, sampled pixels, text, status and corners), judged per input class, with the replaced stage kept as its reference and nothing resident growing with the images seen | A profile that points at one of the open leads, the coverage measurement on near misses, the `SKBitmap` conversion, or two-level images whose levels are not 0 and 255 |
| Correction capacity | Each block is corrected to the full strength of its code, half its ECC codewords rounded down. The misdecode protection codewords p of ISO/IEC 18004 Table 9 would lower that only on 1-L, from 3 to 2, and on 1-M and 2-L, from 5 to 4. The cap is not applied, because photographs of these symbols read with exactly the full count and are lost under it, and no image of random modules between three finders gave a text without it. Micro QR keeps the cap ([microqr-decoder.md](microqr-decoder.md#decisions)), where one finder is all that stands before the correction | A version 1 or 2 read gives a text its symbol does not hold |
| Format decoding | Only 32 patterns are valid, so they are matched exhaustively by Hamming distance instead of BCH syndrome decoding, which is simpler, branch-free and gives the minimum-distance decision directly | - |
| Failure diagnostics | When an image does not read, each level of the search reports its main path's attempt, unless another attempt reads or gives a verdict on the content. It does not report the failure that got furthest, which Micro QR and rMQR report, because Standard QR's format word does not name a version. A triple or grid that is not the symbol's own gets past it about half the time and reaches Reed-Solomon with the wrong version ([qrcode-symbologies.md](qrcode-symbologies.md#internal-organization), `SearchResult`) | A signal of its own that a grid lies on the symbol, such as a format word read with no bit corrected (by chance about 1 word in 1,000), measured the same way |
| Decode effort | `Fast` leaves out the scan of the rows the strided finder search skipped, in the reads for one symbol and for every symbol, and the regional pass's widening of dim blocks. Those two cost much of the time of a camera frame that does not read, and read few symbols, while a camera tries again on the next frame. The reduced-scale search stays, because a phone screen held close to the camera shows its pixel grid and reads only halved. A symbol that only the two read is missed. On its image, a read that stops at the first symbol usually takes longer than at `Standard`, which stops at that symbol. A read of every symbol usually does not, because it goes on searching after a read at either effort. The read of every symbology keeps both at `Fast`, because each finder of a QR code it missed would be decoded as a Micro QR and an rMQR candidate, which costs more than the two. `Standard`, the default, keeps them for an image read once and for many images | A set of camera frames shows a stage that `Fast` keeps reading too little for its cost, or one it leaves out that frames need |
| Reduced-scale search | When no pass settles at full size, the image is read again halved, level by level, because averaging removes detail finer than a module, such as sensor noise or a screen's pixel grid, that breaks a finder's runs. Images of only 0 and 255 are searched too: dithering, a 1-bit scan and salt-and-pepper noise are two-level, and leaving them out lost most reads of such images to save a failing two-level image a small cost. A 2× upsample is not used, because it searches four times the pixels where the halves add a third. Micro QR and rMQR are left out, because the search gained them almost nothing for what their failures cost | A photograph set for Micro QR or rMQR. A two-level input class whose failures cost more than its reads gain |
| Finder agreement of a triple | After the timing frame, a triple's grids from the finders are sampled only when one of its finders reads at least 37 of its 49 module centres along the triple's sides, or its timing patterns read (`FindersWorthDecoding`). Texture the finder scan accepts makes triples too, and each costs every dimension candidate a sampling and a decode. A triple is judged at every size, where a single finder's frame is not judged under 1.5 px per module: of three finders drawn near 1 px one still reads 43 centres or more, or the timing patterns read, and nearly all of texture's triples are that fine. The corner finder is read at its size along each side and at their mean, because either size alone can be off. The finders are read where the finder scan found them, before the grids' refine. That refine, a centroid of each finder's darkness, moves a centre under perspective off the module grid along the sides, and a refine of the rule's own costs most on a close photograph's large modules. The bound is under a single finder's 39 ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)), because the sides are the corner finder's own axes and the other two finders lie square to them only on a flat symbol seen square on | A read lost at a triple under 37 whose timing patterns do not read |
| Inferred hypotheses on texture | In an image without grey levels, an inferred third finder's centre is searched only when one of the two finders found reads at least 37 module centres along the sides the hypothesis gives them, or the mean module or any finder's run is under 1.5 px (`InferredWorthSearching`). With grey levels every hypothesis is searched, because a pair of real finders reads fewer there | A read lost through an inferred finder in a binarized image |
| Inferred third finder | After a full row scan, or at `Fast` after the strided scan alone, when no triple reads or fewer than three candidates were found, two confirmed candidates imply the third, so a symbol whose third finder is lost to glare or damage can still read. The inference also runs on the strided candidates when the failed triple is well sampled, the list is uncrowded and no corner's timing patterns read, because such a triple can hold finders of two symbols that each lack one, and scanning the skipped rows first costs failing images more. The inferred finder's centre is searched for where the timing patterns read best, and its lines are taken flat, which bounds the keystone it reads at about 20 % and its corner to a few modules under keystone | A way to measure the lines through the inferred finder. A photograph set where the two decodes a pass allows are too few |
| Selection among many | The strided scan's triple is trusted until it fails, and the skipped rows are scanned only after a failure. On a list that holds two symbols' worth of confirmed candidates, a well-shaped triple is decoded only if its timing patterns read, because where three symbols of one size meet, their finders form a triple as well shaped and more compact than any symbol's own | A strided list of exactly three candidates that fails, which is neither completed nor scored. A photograph set where the crowded list's four decodes are too few |
| Fourth point from the edges | When nothing anchors the fourth corner and the parallelogram and the finders' frame have failed, the fourth point is taken where lines fitted along two finders' edges meet. A symbol bent round a cylinder and seen at a tilt needs it, because a fourth point placed from the centres lands a module or more out, past what a flat grid's error correction absorbs | A grid that follows the bend below version 7, where no lattice measures it |
| Mesh that follows a lens | From version 7 the mesh measures every alignment lattice node, each predicted from the offsets of the nodes already placed, because a lens bows the rows so that no plane fits the lattice, but moves it little from one node to the next. A module is placed through three nodes of its lattice line, because two read fewer renders through a lens and at a steep tilt | A lens past about 10 %, where reads fall off. A cubic lens term on top of the measured nodes, which was not tried |
| Module-space re-read | A grid that fails by the threshold, by coverage and through the mesh is read once more in module space, where blur and noise average out of each module and its level follows the light. It is a re-read, not the first read, because some photographs read by the threshold and not in module space. It runs only on a grid whose timing row and column alternate, which refuses a grid at another dimension or on other marks and keeps its cost off images with no symbol | The mesh's grid read in module space. A first read in module space, if a class of images shows the threshold read to be the wasted one |
| Plane fitted to the finders' outlines | Below version 7, when every grid through the three finder centres and a fourth point has failed, a plane fitted to the corners of the finders' inner outlines is sampled, because each outline carries the perspective where its finder stands and nothing is extrapolated from one point. Where the alignment search anchored, the fit with the anchor comes first and the outlines alone after it, because each reads symbols the other does not | The other two nested squares of each finder as more points, if a class of small symbols still fails with the outline measured. The bound at version 7, if photographs of larger symbols show a read the mesh does not give |
| Finders the cross-checks refused | The cross-checks accept a finder up to three and a half times as tall as wide, as a card tilted steeply away draws it, a centre row broken by a hole or a worn ring, and a ring drawn without corners, because photographs showed real finders of each kind refused. Each of these asks one more line through the finder to read, which keeps texture out ([Image detection and sampling](#image-detection-and-sampling)) | A card tilted past about 72°. A finder drawn only as its corners, or with a star for a centre. The thin rings an over-exposure leaves, which the row scan never proposes |
| Version read at the finders | From version 7 the version information beside the far finders goes ahead of the dimension estimate, because a lens makes the corner finders measure small and bends the lines the estimate measures along, and a wrong estimate then does not pay a failed sampling first. Each copy is read through its finder's own outline, unless both copies read through the finders' frame already state the estimate's dimension. The read is skipped below version 7, where data stands in place of the copies and random bits pass the match one time in eight a copy | A pincushion lens, which would put the estimate low. A symbol that states the estimate's dimension through the frame where the estimate is wrong, which no render or photograph has shown |
| Runner-up dimension | The second-nearest dimension is tried only when the estimate lies at least halfway from the nearest one to the boundary between the two. Nearer than that the estimate is not in doubt, and the extra dimension only adds failed decodes to every symbol that does not read | A symbol whose estimate is a version off while it lies close to the wrong dimension, and whose timing patterns and version information do not correct it |
| Other grids after a format failure | The other grids of a dimension are tried even when the first did not get past its format information or its timing patterns look wrong. Most failed grids get past the format information, so stopping there saves nothing, and stopping on the timing patterns loses photographs that read | - |
| Several symbols of one image | `QRCodeDecoder.DecodeImageSymbols` and `DecodeSymbols` on an `SKBitmap` or a stream read the image once through the one-symbol call's passes, none ended by a read, and allocate only the texts and the array returned. A read symbol's candidates leave the finder list and the same stages select again from the rest, which reads what painting each symbol over and calling again reads, in less time. A candidate inside a read symbol stays in the list only as a finder of a symbol drawn inside it: its module measures from 0.15 to under 0.6 of that symbol's and it is not where that symbol's own finders stand. A finder-like pattern in the data is made of the symbol's modules and measures about one, and the texture of a screen measures far less. Each symbol is returned once, one whose content gives a verdict is left out, and the first can differ from the one-symbol call's read | A symbol inside a symbol whose modules are under 0.15 or from 0.6 of the outer one's, which is not read once the outer one is. A symbol inside a Micro QR or rMQR symbol |
| Byte-mode charset heuristic | A Byte segment with no ECI header is UTF-8 when it validates strictly (RFC 3629), else Shift_JIS when it is well formed Shift_JIS with no C0 control but tab, CR, LF and, under FNC1, 0x1D, and holds three half-width katakana in a row or a byte from 0x80 to 0x9F, which ISO-8859-1 never holds, and else ISO-8859-1, the standard's default. Shift_JIS is guessed because Japanese encoders write it with no ECI header. A rule on three double-byte characters in a row is not used, because an accented lowercase letter before a letter is a well formed pair, and French holds three in a row (`générée`). What the encoders write by default depends on the rule (Micro QR, which has no ECI, writes UTF-8 where its ISO-8859-1 bytes would read as another text), so a change to it waits for a major release | A request to read Windows-1252 or the CP932 vendor rows, or a measured symbol the rule misguesses. The known misguesses are ISO-8859-1 text with three characters from 0xA1 to 0xDF in a row (`ÄÖÜ`), read as half-width katakana, Windows-1252 text with a typographic apostrophe before a letter, read as Japanese, and kanji whose bytes are all ISO-8859-1 letters with no kana or commoner kanji in the segment (`薔薇`), read as ISO-8859-1 |
| Bytes UTF-8 does not hold | A Byte segment read as UTF-8, under ECI 26 or behind a byte order mark, gets one U+FFFD for each maximal subpart of an ill-formed sequence (The Unicode Standard, 3.9), the rule `Utf8.ToUtf16` follows on .NET 8 and later. The netstandard builds read it with a loop of their own, so every build reads the same text and none allocates, where the runtime decoders there allocated on such bytes and .NET Framework's replaced some sequences differently | A netstandard runtime's decoder that replaces by the same rule without allocating |
| Structured Append | `Index` is 0-based, as on the wire, so `Index < Count` holds directly. The header is accepted anywhere in the stream, because refusing one after its ECI would refuse symbols other readers accept, and `Parity` identifies the set and is not a checksum to recompute, since a reader cannot know which charset the encoder XORed. No combine helper ships, because the policy it would fix (a missing symbol, a duplicate, a parity mismatch) could not be removed later | A request for a combine helper |
| Kanji mode | Decoded, because Japanese-market encoders emit it and a decoder that rejects those symbols leaves callers no way to read them. The mapping is JIS X 0208 through the library's own table, not `System.Text.Encoding.CodePages`, so no dependency is added ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)) | - |
| FNC1 | One value type, `Fnc1Mode`, unprefixed like `EciMode` because rMQR reports it too, built only as `None`, `FirstPosition` or `SecondPosition`, so no contradiction can be expressed and a decoded mode goes back into the options unchanged. `ApplicationIndicator` is an `int?`, `null` outside second position, because an `int`'s default 0 would also be the indicator 00. The `%` rule reads left to right within one segment, `%%` first, as the oracle readers do (the standard does not say), and a late or repeated indicator is `InvalidBitstream`, because the mode changes how every Alphanumeric segment reads and no probed writer puts it late | A writer that puts FNC1 after a data segment |
| Bytes output | The bytes calls give what the standard models every mode as producing, with no charset applied. A stream whose Byte and Kanji segments fall under two assignments (no ECI counting as one, and Numeric, Alphanumeric and empty segments not counting) is `UnsupportedContent`, because bytes from two charsets joined without a boundary have no reading | A request for bytes from the `Stream`, async or `SKBitmap` reads for every symbol, or for a result segment by segment |
| ECI assignment | `QRCodeDecodeInfo.EciAssignment` is an `int?` and not an `EciMode`, the encoder's policy whose `Default` means "choose", and `null` says none without a sentinel that collides with ECI 0. A bytes read reports the assignment its Byte and Kanji bytes are under, since the first may cover only digits and letters, so the bytes and the number go back to `Create` together | - |
| Kanji under an ECI | The text reads a Kanji segment as JIS X 0208 whatever ECI precedes it, where the standard reads the byte pairs Kanji mode compacts in the ECI's charset, because under ECI 26 the standard's reading gives U+FFFD where the writer meant Japanese. The bytes calls give the pairs and the assignment, so the standard's reading is one conversion away | A writer that means the standard's reading |

## Lessons Learned

### Image detection and sampling

- Distances are measured between edges of the same polarity. Ink spread moves a dark-to-light edge and a light-to-dark edge in opposite directions, so a span between unlike edges carries both shifts as an asymmetry that averaging does not remove.
- One pixel convention holds everywhere. Integers are pixel edges, the pixel that holds a point is its floor, and a run walk reports a boundary half a pixel before its first pixel past the run. Rounding a point with `(int)(x + 0.5f)` reads the neighbouring module at 1 px/module, and a boundary at the first pixel past a run puts the dimension estimate a version low at small pitches.
- The alignment search needs the whole pattern, both its dark and its light ring, because a light-dark-light run matches every isolated dark data module and one false hit shears the sampling transform.
- The alignment search reaches as far across image rows as along columns. A hit counts when its centre lies within the allowance of the prediction along both image axes. When the row scan read only the window's columns, a bent symbol whose patterns lay three or four modules off across rows read at some turns and not at others. When a hit counted by the run or the row that met it, a pattern up to half a module past the window was found along one axis and not the other, depending on where the scan's rows fell.
- A window centred four modules along a grid axis from a pattern takes that pattern's outer ring as its own, and on a timing line or among padding data the look-alike can pass every check. The search takes the hit nearest the prediction, so the look-alike wins only where the pattern itself fails. Bowed symbols at 2.5 px a module failed so: ring samples fell on pixel corners, and float error in the mesh's axes decided which pixel truncation read, one of them an edge pixel of the wrong level. A sample within float error of a pixel edge therefore matches when a pixel it touches matches. A mesh window narrower than four modules kept the look-alikes out too, but it lost a photograph that reads.
- A whole pattern can still be the wrong one. From version 7 the bottom-right alignment pattern has neighbours one lattice step left and up, which pass every check, so the corner search's widest window stops halfway to them, measured in the module length at the corner. At 16 modules it reached them at version 7 and anchored the transform on one. Measured in the finders' module size, it still reached them on a turned symbol whose corner was foreshortened.
- The finder triple is chosen by shape, because module size cannot tell a false finder from a real one. Data around the alignment pattern can form a 1:1:3:1:1 cross that passes every cross-check, and under keystone a false candidate at the fourth corner of the square can score slightly better than the real triple.
- A count taken under a row stride is an undercount, so at `Standard` a doubtful triple from the strided scan is not an answer until the skipped rows are scanned.
- The row stride comes from the smallest modules a supported symbol can have, and a failed strided pass scans only the rows it skipped, so the union is one full scan. At `ImageDecodeEffort.Standard` a decoder's envelope is never narrower than a full sweep's, and cost is not a reason to break that ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)). At `Fast`, Standard QR's own reads narrow it on purpose, for a caller that tries again on the next frame, and the read of every symbology does not ([Decisions](#decisions), Decode effort).
- A stretched finder is still an affine image of concentric squares, so every line through its centre reads 1:1:3:1:1, while a texture cross that fits the ratio on three lines rarely fits a fourth. That is why each loosened cross-check asks one more line.
- A triangle's shape names the corner only while its hypotenuse is its longest side, which a tilt toward the top-left finder breaks past about 43 % keystone, and only the true corner has both timing patterns running from it. A content verdict from the shape's corner still ends the triple, because decodes from the two wrong corners did not get past Reed-Solomon on any render measured.
- Loosening the 1:1:3:1:1 ratio is the wrong repair for whole-pixel runs on grey edges at about 2 px/module, because a tolerance floor filled the candidate list on noise and slowed the failures of the single-finder symbologies. Runs that miss narrowly are measured again from the grey levels instead, whatever the share of grey pixels, because a symbol's only grey pixels can be its finders' edges.
- Like-edge distances read only the cross-check lines the ratio refuses. Like edges in the row scan read more symbols but admitted more noise, slowed failures and lost a photograph, so they remain a lead.
- Between 1 and 1.5 px/module a crisp symbol holds all its information, but ratios and finder centres do not read it, so the grid is a table of the module boundaries the timing patterns and finders cross. A least-squares grid through the same boundaries left renders unread.
- The darkness-weighted centroid of a finder's centre square runs only on grey-level images, because on a camera-binarized photograph it moved a blobby centre square enough to lose the image.
- Blur puts the finders' module size several percent off, a version or more at large versions, so the timing match samples each dimension within four versions of the estimate. The timing count is a fallback after the estimate's grid fails, because tried first it cost every successful decode, and a fallback must be reachable from every early exit before it.
- The version information does not verify a triple. A copy within three errors of a codeword is about 13 % of random 18-bit words, the timing check already refuses false alternatives, and a symbol whose version blocks alone are damaged still decodes through the timing dimension.
- The regional binarization is an added attempt after both global polarities fail, not a replacement. It has no grey levels for the finder's second look, and a block-local threshold moves edges the global one had right.
- No bound on the share of pixels a regional binarization moves gates the pass, because that share does not separate reads from cost.
- A block's flat floor follows the blocks around it. Where the 5 × 5 blocks around it are all dim and span little, a block of close levels is a dim symbol's ink and paper, read against its own mean. Elsewhere the same levels are noise beside the contrast, which the neighbours' black points carry. The dim bound keeps mid-grey noise flat, and the low floor of 16 keeps the dark end of a dithered gradient flat, so neither takes longer to fail. Texture in a dim region beside a lit one is read as content, as a dim symbol is, and no bound on a block's levels tells the two apart, because grains 2 or 3 px wide change level as often as modules of that size. Such an image fails about as slowly as an image of noise: 640 × 480 noise at 20 and 40 beside a region at 200 fails in up to 1.2 ms for each symbology, where one floor for every block failed it in 0.3 ms. In grains of 1 px nearly all of that time goes to scanning the rows of the binarized texture in both polarities, because the rows confirm none of its candidates ([single-finder candidate scan](qrcode-symbologies.md#single-finder-candidate-scan)). In grains of 2 and 3 px the rows confirm a few, and their frames read as texture, so they are not sampled (Finder agreement of a triple, in [Decisions](#decisions)). One floor for every block traded photographs: each floor from 8 to 20 read some dim symbols and lost others.
- At `Standard` the regional attempts keep the full sweep of finder rows, because a strided scan misses a finder whose band falls between its rows. No measured set has shown that loss, since the turned and offset sets are evenly lit and the unevenly lit one is axis-aligned.
- Without an alignment anchor, the parallelogram grid comes before the grid of the finders' frame, because at low density the frame can read finder-size noise as perspective.
- A binarized image's whole-pixel runs feed the finders' frame only when the change between a line's two ends exceeds their resolution, since otherwise flat renders read as keystoned. Both ends of a line are measured at one resolution.
- A size ratio for the lines through the inferred finder is not used, because it moved neither the envelope nor the corner. No test pins the inferred stage's centre search.
- Compactness is never a tie rule in the selection, only the order of the triples the timing patterns gate, where a wrong guess costs a gate and not a read.
- A curved photograph is reproduced by a cylinder seen at a tilt, not by the bowed renderer's sine.
- At `Standard` the read of every symbol scans the rows between strided rows after a read as before it, because those rows find hard symbols beside a read one, such as a symbol glare keeps out of the strided rows. Every rule that scanned fewer lost codes or kept them on one set alone.

### Piecewise mesh (version 7+)

- Each node is predicted from the offsets of the nodes placed beside it, because a prediction from one upstream estimate put nodes a module or more out, and a wide window then passed a false hit into every later prediction.
- Every node is measured, the corners by each finder's inner outline, because edge nodes extrapolated from the interior carried its noise several times over into the outer bands.
- The alignment lattice is not symmetric about the symbol's centre, since the first gap is shorter than the others. A corner node is not on the diagonal from its finder's centre to the diagonal node.
- No one plane fits a bend. A plane fitted to the finder centres and every found node put the corners a module out on bent paper.

### Matrix and format decoding

- A mirrored matrix does not reliably fail at the format stage. The transposed format bits can land within correction distance of another valid pattern and surface as `DataUncorrectable`, so the mirror retry runs on any failure.
- A negative format test picks a pattern more than distance 3 from all 32 valid ones. Flipping all 15 bits gives the complement, which may be close to another codeword.
- The Reed-Solomon convention is read off the encoder. QR's generator roots are α^0 to α^(n−1) (b = 0), which puts an X_k factor in the Forney formula that b = 1 conventions omit.
- An early "too small" answer from the UTF-8 reading holds for the char-per-byte reading too, because UTF-16 units never outnumber UTF-8 bytes. A Shift_JIS reading needs fewer chars than bytes, so the early answer is given only for a segment that is valid UTF-8 or that the Shift_JIS guess excludes.
- A rule enforced by one conditional needs a test that fails without it, written by hand at its boundary, because a fixed fuzz seed covers only the branches it reaches. A mapping of two ranges, such as the Kanji lead bytes, needs a case in each range.
- A writer's output is not evidence of a reading rule. Some FNC1 writers' symbols read as a text other than their input, so the `%` rule is pinned on readers' behaviour ([qrcode-test-fixtures.md](qrcode-test-fixtures.md)).
- Tests and fixtures built from the standard follow its text, not a summary of it. A summary gave the wrong final byte for the second example of 6.4.8.
- A second entry over the same input takes the first's route, because a route of its own can fail an input the first reads.
- An oracle's raw bytes may hold what this library reports apart. In FNC1 second position the interop oracle's bytes start with the application indicator, which this library reports on `Fnc1`.

### Performance

`QRCodeDecodeEndToEnd` and `QRCodeImageDecodeEndToEnd` in `src/FeatherQR.Benchmark` hold the end-to-end shapes. Every image class has a fractional pitch, a rotation and a soft render beside the hard ones, because a shape at a whole number of pixels per module measures an alignment as much as a stage. Every change to the shared threshold and finder scan is also measured on the Micro QR and rMQR image classes.

- Two benchmark arms are comparable only when the stage under them does not depend on something they choose differently, such as the mask. The Structured Append arms re-encode their content, so they can differ in mask and in whether a Byte payload is byte-aligned.
- A stage built for photographs is also measured on the report project's clean shapes, in instructions a call, because photographs are mostly small versions and hide a stage's cost on a large clean symbol.
- Every sampler, grid or single point, takes a coordinate to the pixel the scalar reference takes, on every runtime and tier. A fused multiply-add and a reciprocal estimate are excluded, because either can move a coordinate into the next pixel, and a coordinate is clamped as a float before its conversion, because the float-to-int cast differs between runtimes.
- Sampler parity scenes hold non-square images, pixels on either side of the threshold, bent meshes, symbols past the image edges, and nodes that are NaN, infinite or past int range, and the parity test runs on more than one runtime. Square scenes, two-valued pixels and one runtime each hid a defect.
- ARM64 samples the mesh through the portable 128-bit tier. A tier of ARM64's own ran no faster, so the kernel declares none. A tier written for one architecture is checked against the portable tier on that architecture.
- The syndrome destination is `EccBinaryDecoder.SyndromeLanes` bytes wide, not the ECC count, a caller contract across symbologies. A short span throws on x64 but corrupts memory on ARM64, so each kernel has a test of its own store width.
- The ARM64 syndrome kernel does not split the accumulator chain across the codeword, because a split's combine multiplier depends on the block length and its fixed cost lost at rMQR's block sizes.
- There is no 512-bit histogram tier. No CI runner is sure to execute it, and it would be the library's only 512-bit tier.
- The inverted retry searches the threshold of the reversed histogram again rather than mirroring the first threshold, because the search keeps the first of equal splits and a two-valued image ties at every split.
- Candidate parity cannot test a finder row kernel, because a window reported too many changes no result once the cross-checks refuse it again. So the kernel's stages are tested on their own, and the cross-check walk is compared on its runs and its bounds, not on its verdict.
- On texture as fine as a module the row kernel flags many windows its follow-ups refuse, and each refusal is a walk that mispredicts its way out. So the kernel asks their first questions of two bit masks, the column through a window's centre and the row through that column's centre run. It refuses only what the follow-ups are certain to refuse, so the candidates stay the same bit for bit. The tests hold each refusal to the follow-ups and also ask that most windows they refuse are refused early, because masks that refuse nothing change no candidate.
- x64 and ARM64 run one form of the row loop, so x64 CI exercises the logic ARM64 runs. A default NativeAOT publish and WebAssembly never run the test suite, so the report project's `--parity` checks the kernels' candidates on them.
- Targets without vectors run the finder edge list, the regional binarization and the inversion a 64-bit word at a time, because a reading that selects no triple sweeps every row, and a pixel at a time is what those builds would pay on every failing image.
- The halving's vector tiers are held to their spans at a page end, because a one-byte overrun changes no output a comparison sees.
- A scan holds one module buffer at a time, and the regional pass writes both polarities into the buffer the inverted retry rented, because a second array of one size can allocate under concurrent decodes and on runtimes whose shared pool stops at 1 MB.
- Code written beside a hot path is held to the hot path's own listings, pools included. A pool of a new element type changes the code of every other pool's `Rent` and `Return`, so the several-symbol call's candidate list is rented as bytes.

### Measuring and verifying a hot-path change

- The figure quoted for a change is the end-to-end A/B of the committed tree against the working tree, both exported outside the repository, because a second copy of the benchmark project under the repository stops the host from building. An isolated stage's figure is only a hint and a floor.
- Warm up by time, long enough for the slowest machine, because a warmup enough on x64 left ARM64 at Tier0. Across alternating passes the figure is the median of at least three, and two arms of identical code size the noise.
- Instructions a call name the change that added work, where cycles and time move with the code's placement.
- A loss on one class averages away in a single image-decode number, so a variant is judged per input class, the fractional, soft and rotated classes first.
- Code the decode path never runs can still slow the method it is written into, so a branch only the parity tests take goes in a method of its own, and a span is converted once, where it is read.
- A code generation switch is verified in the disassembly, and a FullOpts disassembly does not show what Tier1 inlines under dynamic PGO. .NET 10 ignores `DOTNET_EnableAVX512F=0` and reads `DOTNET_EnableAVX512=0`.
- A mutation run starts from a baseline that shows the expected test count, because a TUnit tree filter that matched no test still printed `failed: 0`. It ends with a rebuilt, counted green baseline, because a restored file keeps its old timestamp and the incremental build keeps the faulted binary.
- Parity is checked on a dirty buffer, because a comparison on zeros passes whether the code stores or ORs.

### Measuring an accuracy change

The sweep's rules are in [qrcode-test-fixtures.md](qrcode-test-fixtures.md#image-decode-sweep).

- Diagnose stage by stage from the input the decode had. Count each stage against the truth (the candidates, the triple, the dimension, the grid at the true dimension) and repair the stage the counts point to.
- Each piece is switched off alone on the final code, over every set, because a piece removed for changing nothing may have been hidden by a stage in front of it.
- "Nothing lost over every set" is about the sets. A cut that removes a fallback needs the case the fallback exists for, built on purpose.
- A test asserts its premises both ways, which pass reads the case and that the other attempts fail. When a change makes a premise false, the test moves to a case whose premise holds and is not loosened.
- A parity test guards only a boundary its inputs sit on, because a reference written from the same description as the code shares its boundaries.
- Another reader's corners are not the truth. A probe that takes them for the truth measures agreement, not error.
- A class is counted from the pass that holds it, over every pass and scale.
- A photograph's grid is known from a corrected read, not from its text, because encoding the text again can give another grid.
