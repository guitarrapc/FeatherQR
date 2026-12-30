# QR Symbology Architecture

This design record covers supporting multiple QR symbologies in one library: Standard QR (ISO/IEC 18004), Micro QR (ISO/IEC 18004) and rMQR (ISO/IEC 23941). It defines how the codebase is organized so that adding one symbology does not destabilize the others. Implementation details are in code comments next to the code.

---

## What

### Symbology status

| Symbology | Standard | Encode | Matrix decode | Image decode |
|---|---|---|---|---|
| Standard QR (versions 1–40) | ISO/IEC 18004 | Shipped | Shipped | Shipped (Tier 1–2, photographs as [measured](standardqr-decoder.md#photographs)) |
| Micro QR (M1–M4) | ISO/IEC 18004 | Shipped | Shipped | Shipped (Tier 1–2, conservative measured envelope, camera renders as [measured](microqr-decoder.md), no photograph set) |
| rMQR (R7x43–R17x139) | ISO/IEC 23941 | Shipped | Shipped | Shipped (Tier 1–2, camera renders as [measured](rmqr-decoder.md), no photograph set) |

### Document set

The specs are one set of files per symbology plus this cross-cutting record, listed in the [documentation index](../README.md). Structure and naming rules are in [docs_authoring_guidelines.md](../docs_authoring_guidelines.md).

### Internal organization

Internals are split into shared primitives and per-symbology pipelines.

Shared primitives (`Internals`, `Internals.BinaryEncoders`, `Internals.BinaryDecoders`, `Internals.ImageDecoders`) hold what is identical across all three symbologies:

| Component | Why it is shared |
|---|---|
| `GaloisField`, `EccBinaryEncoder`, `EccBinaryDecoder` | All three symbologies use Reed-Solomon over GF(256) with the same primitive polynomial (0x11D) |
| `BitWriter`, `BitReader` | Bit-stream packing is symbology-independent |
| `ModuleBitPacker` | The three data models store the core as MSB-first packed bits in row-major order |
| `QuietZoneWindow` | Every span output is the core in a window of the destination with light margins around it |
| `ECCInfo` | One RS block structure describes all three symbologies |
| `BinaryInterleaver` | Standard QR and rMQR interleave identically, given the remainder-bit count |
| `EccBlockDecoder` | Standard QR and rMQR deinterleave, correct and gather their blocks the same way. Micro QR corrects its one block itself |
| `EncodingMode`, `TextAnalyzer`, `CharacterSets` | The mode alphabets are shared, Kanji cells included. Only the indicator widths and the legal modes differ per symbology |
| `SegmentDecoders` | Segment payloads, the byte-charset heuristics and the ECI designator read the same in every symbology. The mode and count framing stays in each bitstream decoder |
| `LuminanceConverter`, `PixelLayout`, `PerspectiveTransform` | Image preprocessing and geometry are symbology-independent |
| `Point`, `Rectangle` | Plain geometry types |
| `ModuleRunScanner`, `ModuleRunEnumerator<TView>` | One run merge serves the renderer and `GetModuleRectangles`, so for an unstyled symbol the public API reports the geometry the renderer draws. A styled finder is drawn as one pattern and still reported as runs. A rotated canvas is outside this guarantee |

Per-symbology pipelines (`Internals.StandardQR`, `Internals.MicroQR`, `Internals.RmQR`) hold capacity, ECC and interleaving tables, version selection, indicator widths, format and version information, function pattern layout, data placement, masks, and symbol detection and sampling in images.

The dependency rule is that shared code never references a symbology namespace, and symbology namespaces never reference each other. The read of every symbology composes the three, so it sits outside the internals, beside the public decoders ([every symbol of any symbology](#every-symbol-of-any-symbology)). `SymbologyDependencyTest` enforces the rule on the build of every target framework, with a source check for constants and `nameof`, which compile to no reference. A pinned local, a call through a function pointer and a constant spelled in a way the source check does not know get past it. The Micro QR and rMQR image decoders tell a Standard QR symbol's finders by a test their callers hand them (`ThreeFinderSymbolTest`, `StandardQRFinders`), for the same reason: the public decoders compose the symbologies, and the internals of one name no other ([single-finder candidate scan](#single-finder-candidate-scan)).

The image decoders share these primitives in `Internals.ImageDecoders`:

- `ImageDecodePasses`, `Binarizer`, `LocalBinarizer` and `RegionalRetry` run the [image decode passes](#image-decode-passes), so the three decoders share the order and the skips. Each decoder supplies its symbol pass as a struct (`ISymbolPass`), so the calls stay direct.
- `FinderPatternFinder` is the 1:1:3:1:1 run-ratio scan and its cross-checks. Micro QR and rMQR take ranked candidates, most confirmed first, and Standard QR keeps its best-three selection. A cross-check line the ratio refuses is measured again by the distances between its same-polarity edges, which survive a ring printed or read too thick or too thin.
- `FinderAxisEstimator` measures a lone finder's axes by an angular sweep of dark-light-dark runs and fits their sizes, and Micro QR and rMQR start every turned grid from its frames. The vector form measures the same floats as the scalar walk, because a difference in the last digit moves sampling points. Its walk runs only where no line of the sweep can leave the image. It is 128-bit on every target, because a 256-bit form ran no faster.
- `ConcentricCentroid` refines a finder's centre to a fraction of a pixel by the darkness of the pixels round it. Its row sums are whole numbers, so the vector form gives the scalar loop's to the last digit. It reads every pixel of a window, four modules wide at a finder, so its time grows with the square of the module's length in pixels, as does that of `FinderExtentProbe`, which samples a band at most a pixel apart. On a 3-megapixel image filled by one symbol the two were at least two fifths of a Micro QR read.
- `CandidateScan`, `GridRead` and `SymbolGeometry` are the [single-finder candidate scan](#single-finder-candidate-scan). `StandardFinders` and `StandardFinderJudge` keep that scan from searching the finders of a Standard QR symbol. `FinderExtentProbe` and `SharedRowHits` serve the [read of every symbology](#every-symbol-of-any-symbology). `PerspectiveGridSampler` samples square grids only, so rMQR keeps its own sampler.
- `AttemptStatus` and `SearchResult` choose which result a search of many attempts reports. A read, or a read too long for the destination, is terminal, and a verdict on the content settles the symbol.
  - Micro QR and rMQR report the failure that went furthest, since none of their many grids of one finder comes first. Their format words encode the symbol or the version, so a grid of the wrong size fails at the format information.
  - Standard QR reports the main path's attempt unless another attempt settles. Its format word does not encode the version, so a grid sampled at a guessed dimension can pass the format information by chance, and the furthest failure would report `DataUncorrectable` at a wrong version instead of `FormatInformationInvalid`.
- The mirror retry is not shared, since each decoder reads a transposed capture its own way, and a transposed rMQR grid is not an rMQR grid.

### Image decode passes

One shared driver (`ImageDecodePasses`) runs the three image decoders through the same sequence of passes. A pass runs only when the earlier passes read nothing, and the rules below say which results end the sequence early. The spec-to-code maps draw the per-symbology pipelines: [Standard QR](standardqr-spec-map.md#decoding-pipeline), [Micro QR](microqr-spec-map.md#image-detection-and-sampling), [rMQR](rmqr-spec-map.md#image-detection-and-sampling).

```
Luminance ──> histogram, counted once
├─ Global, positive   Otsu threshold ──> symbol pass
├─ Global, negative   the image inverted; Otsu threshold of the mirrored histogram ──> symbol pass
├─ Regional           each pixel against the mean black point of the blocks around its own,
│                     positive then negative ──> symbol pass each
├─ Midpoint           Micro QR and rMQR, for each polarity whose global pass found no finder candidate:
│                     halfway between its two grey levels ──> full finder sweep ──> symbology pipeline
└─ Reduced scale      Standard QR, when nothing above settled:
                      the image halved, each pixel the mean of four ──> every pass above on it,
                      then halved again, while its shorter side stays 64 px or more

Symbol pass
├─ Standard QR        finder triple ──> symbology pipeline
│                     the triple comes from a strided row scan, which also scans the rows it skipped when it
│                     selects no triple, or selects a doubtful one after setting once-seen candidates aside
│                     the triple failed and the stride could not have confirmed it, or the list is crowded:
│                     the skipped rows scanned, the completed list selected from again ──> symbology pipeline
│                     a crowded list: its well-shaped triples, most compact first, gated by their timing patterns
│                     nothing read after a full scan, or a well-sampled strided triple failed in an uncrowded list
│                     with no valid timing corner: a third finder inferred from two ──> symbology pipeline
└─ Micro QR, rMQR     strided finder scan ──> symbology pipeline
                      nothing read: full finder sweep ──> symbology pipeline
```

- No pass runs on an image of more than `int.MaxValue - 64` pixels, which reads as `NotDetected`, because the scans step an `int` offset by up to 64 past the last pixel.
- A read, including decoded text that did not fit the destination, ends the sequence.
- A verdict on the content (`UnmappedCharacter`, `UnsupportedContent`) means the symbol was seen and ends the sequence the same way, with two exceptions. After a verdict from the global positive pass the global negative pass still runs, and a read there wins. A verdict from the strided scan of a Micro QR or rMQR symbol pass does not skip that pass's full sweep.
- When one attempt reaches more than one result, the symbology's own rule decides which it reports (see its map).
- The regional pass is skipped when a side of the image is 32 px or less or the image holds only 0 and 255. A polarity is not decoded when its binarization leaves every pixel in the class its global threshold gave it.
- The regional pass reads a two-level image, so no stage that measures grey levels on the reading runs in it. A stage that reads grey levels where the binarization placed the symbol takes the grey image the binarization was made from.
- A Standard QR symbol pass widens its finder search inside the pass, so the widening runs in every pass at every level ([standardqr-decoder.md](standardqr-decoder.md#decisions), Selection among many and Inferred third finder).
- At `ImageDecodeEffort.Fast` a Standard QR symbol pass does not scan the rows its stride skipped, and the stages after the strided scan take its list as the whole one. Its regional pass reads a block among dim blocks at the flat floor of any other block ([standardqr-decoder.md](standardqr-decoder.md#decisions), Decode effort). Micro QR and rMQR run the same passes at either effort, and at `Fast` each ends a candidate at a grid that is the symbol's and does not read ([microqr-decoder.md](microqr-decoder.md#decisions) and [rmqr-decoder.md](rmqr-decoder.md#decisions), Decode effort). The read of every symbology gives the effort to Micro QR and rMQR, which read as their own decoders do at it, and reads Standard QR at `Standard` at either effort: each finder of a QR code a `Fast` read missed goes on to the single-finder scan, which decodes it as a Micro QR and an rMQR candidate, and that costs more than the two stages save. Skipping the finders Standard QR tried or gave up on does not help, because Standard QR also groups the finders of neighbouring Micro QR codes into triples, and a sheet of Micro QR codes would go unread.
- The midpoint pass is skipped when the midpoint equals the global threshold.
- The reduced-scale search runs after every pass at full size has ended without a read or a verdict. Each level is read as an image of its own under the same rules, a level that settles ends the search, and a read there reports its corners in the pixels of the full image. The last level is about where a version 1 symbol with its quiet zone is 2 px a module.
- When no pass reads the symbol or gives a verdict, the result carries the full-size global positive pass's diagnostics, which for Micro QR and rMQR are those of its strided scan.
- With a wide, noisy background and the symbol a small part of the image, the global threshold can land inside the light background, and the finder is then never a candidate.

Why the passes are ordered this way:

- Every pass after the first runs only on an image the earlier passes failed to read, so an image the global threshold reads runs nothing else. The regional pass is an added attempt, not a replacement for the global threshold.
- The reduced-scale search is last because it costs the most. It reads a symbol under noise or a texture finer than its modules, which breaks a finder's runs at full size and averages out of the image halved ([standardqr-decoder.md](standardqr-decoder.md#decisions), Reduced-scale search).
- A read too long for the destination ends the sequence as a read does, because running the later passes after it made a call one character short cost more than a sized call, and many times more at worst.
- A verdict ends only what could not change the answer, because a rule stated for one symbol has to hold for the whole image. The price is that a symbol whose content gives a verdict costs more than one that reads, by the candidates, the sweep and the negative pass that still run.
- The midpoint pass is for a finder the global threshold cannot see. Edge greys pull that threshold toward light, so a blurred finder's light ring can keep too few pixels above it, while halfway between the two levels the ring reads at full width. Standard QR reads such renders without one, so adding one there is an accuracy change measured on an input class that needs it.
- The finder search widens in two ways because the trigger must be a question about the symbol. Standard QR asks whether the strided rows gave it a triple not in doubt, which a single-finder scan cannot ask, so Micro QR and rMQR ask whether the strided scan read the symbol ([rmqr-decoder.md](rmqr-decoder.md#decisions), Finder candidate scan performance).

### Single-finder candidate scan

Micro QR and rMQR read around a single finder and share how its candidates are scanned (`CandidateScan`) and how a grid that may be read again by coverage is read (`GridRead`). Each decoder supplies only its own parts on a struct, its decode of one candidate (`ICandidateDecoder`) and its grids (`IGridRead`). One test per rule checks both decoders through the public `TryDecodeImage`.

```
Symbol pass (Micro QR, rMQR)
├─ Strided finder scan ──> ranked candidates, most confirmed first ──> the first confirmed ones
│  └─ Each, unless a read that did not fit lies around it or it is a Standard QR symbol's finder met before
│     └─ A result of its own ──> the decoder's grids, those it reads again by coverage through GridRead
│        ──> before the search that costs most: a Standard QR symbol's finder, with two of the other candidates?
│            yes ends the candidate, and the three are decoded in no later scan or pass
│        ──> ends at a terminal result
└─ Neither a read nor a read too long: full finder sweep, the same way, less any candidate equal to one
   the strided scan tried, unless that scan settled on a verdict

GridRead: the grid's decode ──> on an image with grey levels, a grid past its format information that neither
          read nor read too long for the destination, and that the decoder's own condition allows,
          read again by coverage ──> decoded again only when a module changed; the further of the two returned
A read ends the scan. A read too long for the destination ends its candidate, keeps its corners for the skip,
and ends the scan once the other candidates of its finder scan have run. Otherwise each finder scan reports the
result that went furthest, its corners stripped, and the scan the sweep's if it settled, else the strided scan's
```

A one-symbol read whose text is longer than the caller's buffer is a read too long for the destination (`DestinationTooSmall`). It is terminal as a read is, so a call probing for the buffer's size stops where a sized call stops and costs what a sized call costs. A candidate's grids are tried in the same order whatever the destination, so the read too long is the symbol a sized call returns if its content allows. A read for every symbol writes each text into a buffer of the symbology's longest text, so no read there is too long.

The scan has these rules:

- It decodes the first eight confirmed candidates, most confirmed first. A confirmed candidate reads 1:1:3:1:1 on at least two rows, and on at least its module size over √2 rows, because a row measures a finder turned 45° up to √2 times its module. A finder's centre square reads on the rows across three modules, and texture on the rows of one grain. Decoding texture's candidates is most of the time an image of texture takes to fail, so an unconfirmed candidate takes none of the eight places, unless it is the only unconfirmed one of the sweep, or the strided scan's only candidate. Texture leaves many candidates unconfirmed, while noise, blur or a bent lens can leave a real finder fewer rows than its module asks, alone or among the confirmed finders of other symbols. The strided scan counts its candidates' rows around their centres, as the full sweep would, so finding a second unconfirmed one there can mean rescanning the rows of every candidate, and the sweep that follows counts them all anyway. The next in rank does not replace a skipped candidate.
- A candidate's square frames, on the image axes and from the angular sweep, are tried only when one of them reads at least 39 of the finder's 49 module centres on the side of the threshold the pattern puts them, from the candidate refined on that frame (`FinderShapeProbe.SquareFramesFollow`). A finder reads nearly all of them on its own frame. Texture the rows confirm mostly reads half to three quarters, and on its frames every format read at every scale is a decode lost. A large frame of texture can still give a few candidates that reach the bound, so the rule thins texture's decodes and does not end them. A frame under 1.5 px/module is not judged, because each centre falls within a pixel of the next module. rMQR asks in every pass and tries the frames of the finder's outline either way, because a finder under strong perspective is no square. Micro QR asks only in an image without grey levels, because with them a tilted symbol's frames can read fewer and still reach its content.
- A read ends the scan. After a failure, a verdict or a read too long, the other candidates of that finder scan still run, since another symbol in the image may read.
- After a read too long the full sweep does not run, since a sized call stops at that symbol as a read.
- A read too long or a verdict ends its candidate, because a later grid of that candidate could only read something else, at many times a read's cost.
- Each candidate keeps its own result, so a read that did not fit on one candidate cannot end a later one early and hide a second symbol that fits.
- A later candidate inside any symbol that read but did not fit is skipped. Symbols do not overlap, so it is a finder-like pattern in that symbol's data.
- A Standard QR symbol's finders are not searched. Each is a finder to these decoders too, of a symbol that does not read, so it spends the whole search, several times what the rest of such an image takes to fail. Before the search that costs it most, a candidate's decode asks whether the candidate is a Standard QR symbol's finder with two of the eight candidates nearest it (`StandardFinderJudge`), of those the scan found within twice its module size either way. Nearest and not first in rank, because on a page of Standard QR symbols the candidates ranked first are finders of other symbols, and a symbol's own are among the few round each. Micro QR asks when a searched grid first gets past its format information, before that grid's scale and perspective searches. rMQR asks after its axis-aligned frames and the frames of the finder's outline, before the square frames of the angular sweep. A yes ends the candidate's search, and a failure to read is not reported for it: it is no symbol of the decoder's that failed. A symbol read after the answer, in the grids Micro QR tries round a confirmed grid past its search, reports as any other, so one too long for the destination still says so. The three finders are kept for the rest of the call (`StandardFinders`, the finders of sixteen symbols at most, since a page of Standard QR symbols gives each scan other finders to judge). A later candidate within a module and a half of one, in the sweep or in another pass, is decoded up to the same question and gets its yes there without the test.
- A yes spares the search and nothing before it. What three finders state can be stated by chance. A Standard QR symbol cut short of one finder keeps a timing pattern and most of its format information, and a Micro QR or rMQR symbol whose finder stands in the cut finder's place gives the rest about once in thirty. Such a symbol reads before its search, so every finder a yes names is still decoded that far. A symbol in that place that reads only in the search is not read.
- A symbol that reads before that point is not judged, and nothing is prepared for the question before it is asked, so what already reads runs nothing new. A symbol that reads only in the search is judged first, which costs it the test of each pair of the other candidates. That is paid on a sheet of turned Micro QR symbols, a few percent over the sheets and up to a third on an image whose symbol reads after hundreds of grids. On sheets of rMQR symbols no candidate is judged.
- Three finders are a Standard QR symbol's only by what such a symbol draws at each of them (`QRImageDecoder.AreSymbolFinders`), read from one of the three as the corner. Each timing pattern reads on its own, under an eighth of its modules wrong, or the two copies of the version information are each within 3 bits of one version's codeword. And copy 1 of the format information is within a bit of a format word, the eight bits of copy 2 beside one finder and the seven beside the other are each within a bit of that word, and the three parts differ from it by two bits at most in all. The format and version information are read through the frame of the three centres and through each finder's own outline, as the symbol lies and transposed, so a symbol that a lens bends or the image mirrors still states them. Three candidates whose centres and sizes cannot be a corner are not read at all: one leg over twice the other, the legs under 60° or over 120° apart, or one finder over twice another's size.
- Each finder answers for the bits beside it, because finders of Micro QR and rMQR symbols can stand where a Standard QR symbol's would, and a yes takes them from their decoder. Two finders of a Standard QR symbol and a third beside them share a timing pattern and half of the format information. Standard QR's own decode of a triple is not the test, since its format check passes such triples ([every symbol of any symbology](#every-symbol-of-any-symbology)). Counted from the modules where a Standard QR symbol has its format information, no three Micro QR symbols in any of their turns are within two bits of one word in all, where a bit in each part lets one three in seven thousand through. Three rMQR symbols agree as often as random bits do, so there the timing patterns and the version information carry the rule. The renders that hold it are three symbols with their finders where a Standard QR symbol's are, and a Standard QR symbol with a Micro QR or rMQR symbol where a fourth finder could stand or close by: every read is kept at either effort.
- Two candidates and a third finder inferred from them are not judged. A strided scan or a binarization can leave one of the three finders out, but a finder judged in one scan is known in the next, and the inference costs more time than the searches it spares.
- The rule changes what a failure reports. An image of a Standard QR symbol holds no symbol of these decoders, and a finder that got a yes reports nothing, so an rMQR read of such an image reports `NotDetected` where the three finders give their evidence. Micro QR does the same for a version 1 symbol. From version 2 its decode ends unasked at a finder with a symbol longer than any Micro QR symbol beside it, and reports what it got to. A damaged Micro QR or rMQR symbol beside a Standard QR symbol keeps its own report.
- The full sweep does not decode a candidate bit-equal to one the strided scan already decoded without settling, because the same inputs give the same outcome. Nothing is skipped when the strided scan settled on a verdict. A candidate that is only near one already decoded is still decoded, because on a tilted, bent or noisy finder a small fraction of a module decides whether its grids read. A decoder can keep the last eight searches that failed in a reading of both scans (`FailedSearch`), and rMQR does, so a candidate that differs only in what its frames do not carry repeats none of those ([rmqr-decoder.md](rmqr-decoder.md#decisions)).
- The full sweep leaves out the strided rows that gave the strided scan no hit, since a row's hits do not depend on the list they go to. The strided scan has marks for the rows of an image 8,192 pixels tall. The sweep scans the rows past them again, which costs time and changes no candidate.
- Only a read is reported with its corners, so the public `Corners` is empty on a failure.
- Each finder scan reports the result that went furthest, the first on a tie (`SearchResult`). A read too long ranks above a verdict, since a larger destination reads that symbol while a verdict holds at any size. Across the two finder scans, the sweep's result is reported if it settled, else the strided scan's.
- The segment decoders check the declared character count against the remaining bits before the caller's buffer, so a malformed count cannot pass for a short buffer. They check the content after the buffer, which leaves a residual (below).

The grid read has these rules:

- A grid is read again by coverage only on an image with grey levels, when it got past its format information, neither read, read too long nor gave a verdict, and the decoder's own condition holds. The re-read is decoded only when it changes a module, and the further of the two decodes is returned.
- The re-read samples a vector of modules at a time (`CoverageSampler`), since a Micro QR image that does not read can sample hundreds of grids so. Each module is what the interpolation of one point (`LuminanceSampler`) gives it, to the bit, at the image's edges and at a point that is no number too: a module that differed would decode another grid.
- A grid is never read again after a read, a read too long or a verdict. Otherwise, on an image crafted to read another text by coverage, a call too short for the first text would get the other text back as a success, and a verdict would give way to that text.
- Micro QR's own condition is that an orientation past its format information read that word exactly, since its single format copy lets up to about a fifth of random grids past within three bits. rMQR's is budget left, since its two copies let few random grids past.

Standard QR uses neither shared part and keeps its own grid search, re-reads, mirror retry and budget. The Micro QR and rMQR budgets count decodes in different units, tuned to different envelopes, so they are not unified without a measured reason. Standard QR joins `GridRead` only if `GridRead` can take its coverage re-read without changing its main-path report rule.

A decoder's part is instance members on a struct, because a struct cannot hold a span unless it is a `ref struct`, and netstandard2.0 can neither pass a ref struct as a generic argument nor use static abstract members. The scan reads and strips corners through that struct, not through an interface on the public diagnostic records, which would change public types to serve internals.

The rules are held by tests and by planted faults in [`tools/mutants/single-finder-candidate-scan.tsv`](../../../tools/mutants/single-finder-candidate-scan.tsv), the confirmation of candidates in both scans by those in [`tools/mutants/finder-candidate-confirmation.tsv`](../../../tools/mutants/finder-candidate-confirmation.tsv), and the rule for a Standard QR symbol's finders by `StandardFinderJudgeTest` and those in [`tools/mutants/standard-finder-judge.tsv`](../../../tools/mutants/standard-finder-judge.tsv). The timing tests alternate calls with a 2-character destination and sized calls, with bounds below the cost of the regression each guards. No result reports which grid site a timed render reads through, so the faults are planted again whenever these renders change.

These residuals remain:

- A false finder candidate outside the symbol that read is still searched in full after a read that did not fit.
- A Standard QR symbol's finder is still searched where its three give no evidence, which is most often an anti-aliased symbol at 1 to 1.25 px/module. A candidate that is no finder, in a photograph's texture, is searched as before.
- A symbol that fits, beside one too long for the destination that the strided scan reads, is not read when only the full sweep finds it, since the sweep does not run after that read.
- A symbol of the opposite polarity, beside one too long for the destination, is not read, since the inverted pass does not run after a terminal result.
- A symbol whose content fails after the segment decoders' buffer check reads as too long for a destination shorter than its text, where a sized call reports the failure. The read too long is terminal, so it also ends the scan and the passes.
- rMQR noise frames can report a read too long for the destination with nothing in the image ([rmqr-decoder.md](rmqr-decoder.md#decisions)).

The first two are revisited if a caller probing its buffer size meets one.

#### Every symbol of an image

`MicroQRCodeDecoder.DecodeImageSymbols` and `RmQRCodeDecoder.DecodeImageSymbols`, and `DecodeSymbols` on a bitmap or a stream, run one scan written beside the one-symbol scan (`CandidateScan.DecodeSymbols`). Its rules differ from the one-symbol scan's:

- The passes run in order. The span form stops when its result span fills.
- Each reading runs the strided scan and then the full sweep, after a read too, since a symbol beside a read one can be found by the sweep alone. The sweep leaves out a candidate equal to one the strided scan decoded. Both find a candidate equal when the sweep saw it on no row the stride skipped, as a finder left one row, and the strided scan may have passed over it.
- Every ranked candidate is decoded, since a sheet of a hundred symbols holds a hundred finders, unless it is unconfirmed and not let through as in the one-symbol scan, while nothing has read.
- Once a symbol has read, the rows are not asked. Texture reads nothing, so an image where a symbol read is one of symbols, and a candidate its rows leave unconfirmed there is a finder that noise, blur or a bent lens left fewer rows.
- Where one pass made both lists, as for the array form, a strided candidate takes the count of the swept candidate its rows went into. Rescanning its rows the width of a large image of many finders costs more.
- A candidate inside a symbol read so far, in any pass, is skipped, which also returns each symbol once.
- A Standard QR symbol's finders are judged and kept as in the one-symbol scan, across all the passes of the call.
- A symbol whose content gives a verdict is left out.
- The token is checked as each reading starts and before each candidate.
- The span form allocates only the texts. The array form allocates the array it returns and the texts.

On one-symbol images the call returns the one-symbol call's read at the same corners, and nothing where that call reads nothing.

These limits remain:

- An image full of finders that are no symbol of the symbology costs far more, since each is searched in full in every reading. A Standard QR symbol's finders are the exception (above). The finders of an rMQR symbol read as Micro QR, and of a Micro QR symbol read as rMQR, are not.
- A symbol whose content gives a verdict reports no corners, so its finder is searched again in every reading. The cost is time only.
- Each candidate list has room for 4,096 candidates, and a finder past that is dropped with no signal.

The rules are held by tests and by faults planted from [`tools/mutants/single-finder-several-symbols.tsv`](../../../tools/mutants/single-finder-several-symbols.tsv).

#### Every symbol of any symbology

`SymbolDecoder.DecodeImageSymbols` on luminance, and `DecodeSymbols` on a bitmap or a stream with its async twin, read the symbols of the three symbologies in one call (`MixedImageDecoder`). The shape and the order are the maintainer's rulings:

- Standard QR's read for every symbol runs first, since a triple that reads is the strongest claim on three finders.
- Micro QR and rMQR then share one run of the single-finder scan ([every symbol of an image](#every-symbol-of-an-image)). A candidate inside a symbol read so far is decoded by neither, and a finder of a Standard QR symbol that Standard QR's read left unread is searched by neither.
- Each candidate is tried as a Micro QR symbol up to Micro QR's search of sizes and orientations, then as an rMQR symbol, and then through that search when rMQR did not read it. Micro QR asks before its search, where it asks whether the finder is a Standard QR symbol's, and rMQR's whole decode is the answer (`StandardFinderJudge.IsSettledByAnother`). The search is the most a candidate costs, and an rMQR symbol's finder would spend all of it before rMQR read the symbol. A Micro QR symbol reads before its search nearly always, so it does not wait for rMQR's decode. Where Micro QR's decode ends before its search, rMQR's decode follows it.
- At `Standard` every stage of both decoders runs once at a candidate neither reads, so the order gives up no read. At `Fast` a candidate rMQR's decode ends at a grid that is an rMQR symbol's and does not read ([rmqr-decoder.md](rmqr-decoder.md#decisions), Decode effort) is ended for Micro QR too (`SearchResult.SymbolsGridFailed`): the finder is that symbol's, and Micro QR's search of it is most of what such an image costs. A candidate whose search rMQR skips as a repeat of a failed one (`FailedSearch`) is ended when that search met such a grid: the record keeps whether the search itself did, and not what its candidate knew before it. Micro QR's own such grid ends Micro QR's search and leaves rMQR's decode, which is cheap at a Micro QR symbol's finder. A candidate that reads as an rMQR symbol and, through Micro QR's search, as a Micro QR one is returned as the rMQR symbol: one of the two is a misread, and Micro QR's search is where its misreads come from.
- When either reads anything, Standard QR reads again with every symbol read so far taken as read, since Micro QR and rMQR finders can keep the Standard QR stages from reading a QR code.
- The results come in that order. The histogram is filled once, and the single-finder scan reuses the hits of the strided rows of Standard QR's full-size readings (`SharedRowHits`).
- The span form allocates only the texts. The array form allocates the array it returns and the texts.

On one-symbol renders the call returns the symbology's own read at the same corners and nothing else. The maintainer accepted its cost over Standard QR's read alone.

Every Micro QR read skips its orientation search at a finder whose symbol extends further than any Micro QR symbol (`FinderExtentProbe`, [microqr-decoder.md](microqr-decoder.md#decisions), Orientation search at a longer symbol's finder). Micro QR's failure at the other symbologies' finders costs tens of times a read each, while rMQR's failure at a Micro QR finder is cheap, so rMQR has no such rule. The probe walks the finder's own axes, because on the image axes a turned rMQR's span and a Micro QR M4's diagonal overlap. Under 3 px/module the rule spares a candidate only when its grey levels also do not follow the finder pattern ([microqr-decoder.md](microqr-decoder.md#decisions), Finder shape under the extent rule's density floor).

These are not used, because each loses reads or changes Standard QR's handling:

- Trying a finder once across the passes, which loses the reads only the regional pass makes.
- Leaving out candidates at the finders of a triple Standard QR decoded past its format information, since such triples of single-finder symbols' finders pass Standard QR's format check. The rule the scan has asks more of a triple: each finder's own part of the format information, and the timing patterns or the version information ([single-finder candidate scan](#single-finder-candidate-scan)).
- rMQR's whole decode before Micro QR's, since a Micro QR symbol's finder would then pay rMQR's failure before the read Micro QR makes without its search.
- Micro QR's whole decode before rMQR's, since an rMQR symbol's finder then pays Micro QR's search before rMQR reads it.
- Sharing more passes than the rows' hits, which would change Standard QR's candidate handling or put Micro QR and rMQR reads before Standard QR's regional reading.

The rules are held by tests and by faults planted from [`tools/mutants/mixed-symbology-read.tsv`](../../../tools/mutants/mixed-symbology-read.tsv).

### Package architecture

The library ships as four NuGet packages built from three assemblies in this repository:

| Package | Assembly | Contents | Depends on |
|---|---|---|---|
| `FeatherQR` | `FeatherQR.dll` | Generators, decoders, data types, options, segmentation, `ModuleRect` geometry, the luminance kernels, the image writer ([Image output](#image-output)) | Nothing on net10.0. `System.Memory` (netstandard2.0) and `System.Runtime.CompilerServices.Unsafe` (netstandard2.1) |
| `FeatherQR.SkiaSharp` | `FeatherQR.SkiaSharp.dll` | `SymbolRenderer`, the image builders, `IconData` and shapes, `SKBitmap` decoding as extension members on the core decoders | `FeatherQR`, `SkiaSharp` |
| `SkiaSharp.QrCode` | none | An empty compatibility metapackage, so the ID the library shipped under through 1.x keeps restoring | `FeatherQR.SkiaSharp` |
| `FeatherQR.Gs1` | `FeatherQR.Gs1.dll` | The GS1 data layer ([qrcode-gs1-data.md](qrcode-gs1-data.md)), with `THIRD-PARTY-NOTICES.md` for its generated table packed into this nupkg only | `FeatherQR` |

Namespaces follow the packages, with internals under `FeatherQR.Internals`, `FeatherQR.SkiaSharp.Internals` and `FeatherQR.Gs1.Internals`.

The dependency rules are:

- The core references no package other than BCL shims, and those only where the framework lacks `Span<T>`, `ArrayPool<T>` and `Unsafe`. `CoreAssemblyDependencyTest` reads the assembly's references, and `tools/check_package_deps.cs` reads the packed nuspecs.
- The rendering package uses the core through its public surface plus the `InternalsVisibleTo` uses listed under "Package seam". The core never references the rendering package.
- The GS1 package uses the core through its public surface only and references no other package.
- Skia types appear only in the rendering assembly. Inside `namespace FeatherQR.SkiaSharp` the simple name `SkiaSharp` resolves to that namespace, so `using SkiaSharp;` goes above the file-scoped namespace declaration.
- No unified `Create(symbology, ...)` entry point is ever added. The three generators, decoders and data types do not reference each other, so a trimmed consumer that uses one symbology keeps one symbology.

The brand word "lightweight" means no dependencies in the core outside the BCL, zero allocations on the hot paths, and trim and NativeAOT safety, not assembly bytes. The core references no package on .NET 10 and later, and only the BCL compatibility packages on .NET Standard.

### Package seam: what the rendering package reaches through `InternalsVisibleTo`

`FeatherQR` grants `InternalsVisibleTo` to `FeatherQR.SkiaSharp`. A third-party renderer must be possible against the public surface alone, so every internal the first-party renderer uses is listed here with the reason it stays internal.

| Internal | Used by | Decision |
|---|---|---|
| `ImageDimensions.TryGetPixelCount` | The `SKBitmap` decode overloads | Stays internal. An adapter writes width × height with an overflow check in one line |
| The constructors of the three `*DecodeResult` types | The stream reads | Stays internal. A result comes from a read, as the decode information types do |
| The constructors of the three `*DecodeInfo` types | The `SKBitmap` decode overloads, for a bitmap too small to hold a symbol or with more pixels than an int counts | Stays internal. Decode information comes from a read, as a result does |
| `QRCodeData.GetCoreSize` | `SymbolRenderer`, for the icon limits and the finder rectangles | Stays internal. The public `GetFinderPatternRectangle(0)` starts at the quiet zone's width, and the core is `Size` less twice that |
| `IModuleMatrixView`, the three matrix views, `ModuleRunEnumerator<TView>` | `SymbolRenderer` drawing loops | Stays internal. The public `GetModuleRectangles` gives the same geometry, and exposing the struct-generic views would freeze an implementation detail for one caller |

### Package graph: what each nuspec declares

The four packages ship from one `dotnet pack` at one shared version. After every pack, `tools/check_package_deps.cs` asserts the exact dependency group of every target framework against a literal table, so a change to the graph is a diff someone has to accept. `FeatherQR.SkiaSharp` takes `FeatherQR` at exactly its own version, because it reaches the core internals listed above, which any release may change. A minimum would let a newer core fail it at run time, where an exact version makes restore warn (NU1608). The other sibling dependencies are minimums. Transitive pinning is off, because `CentralPackageTransitivePinningEnabled` writes every pinned transitive package into the nuspec as a direct dependency.

### Public API direction

Each symbology gets its own generator entry point with symbology-typed version and error-correction parameters.

One naming rule decides every public name in the core and rendering packages:

- A prefix says which symbology a type belongs to (`QR` for Standard QR, `MicroQR`, `RmQR`), and no prefix means all three share the type.
- A noun that means "a code" keeps the `{Sym}Code` form (`QRCodeData`, `MicroQRCodeGenerator`). Enums, ranges and strategies take the short prefix (`QREccLevel`, `QRVersionRange`).
- Three-letter acronyms are Pascal-cased (`Ecc`, `Eci`, `Bom`).
- A type for the whole family takes `Symbol` (`SymbolRenderer`, `SymbolDecoder`), so `QRCode` never means the whole family.
- An extension class is named after what it extends (`QRCodeDecoderExtensions`). Every public type in the GS1 package carries the `Gs1` prefix ([qrcode-gs1-data.md](qrcode-gs1-data.md#decisions)).
- A method name does not repeat its class, so every generator's entry point is `Create`.

Options live in a per-symbology options struct, which is the only way to configure a generator. `QRCodeGeneratorOptions`, `MicroQRCodeGeneratorOptions` and `RmQRCodeGeneratorOptions` are `record struct`s passed by `in`, so the allocation-free entry points stay allocation-free. An options type is named `{consuming generator}Options`, which leaves `{X}DecoderOptions` free.

- `default(T)` is the complete default configuration, and the `options` parameter defaults to it. A member whose default is not zero stores an offset from it, so writing the default equals omitting it. `QuietZoneSize` (4, 2 and 2) is the only such member.
- Options are not shared across symbologies, since a shared type would reject two thirds of its members at run time instead of compile time.
- The error correction level is a required parameter, because it is the only input with no correct default. The image builders default it to `M`.
- A version range exists only where versions are totally ordered. `QRVersionRange` (1-40) and `MicroQRVersionRange` (M1-M4) also express a single version as `Exactly`, and `null` and `int?` convert implicitly. rMQR's 32 versions have no order, so it constrains the fit with `RmQRFitStrategy` and `RmQRHeight` instead.

Every generator has two `Create` methods, span and span-plus-destination, plus `TryGetRequiredBufferSize`, with the text parameter named `text`. There are no `string` overloads, so on the netstandard2.0 asset a consumer through C# 13 gets `CS1503` for `Create("text", ecc)`, since only C# 14 converts a `string` to the `System.Memory` package's `ReadOnlySpan<T>`.

The generator options have `set` accessors and no constructor, so an object initializer configures them from C# 7.3. A constructor that lists every option breaks compiled callers each time an option is added. The generators keep no reference to the options, so a caller must not assign to the variable from another thread while a call runs. Every instance member except a setter is `readonly`, so reading one through `in` never copies it. IDE0251 as a build error, `TypeShapeTest` and faults planted from [tools/mutants/generator-options-settable.tsv](../../../tools/mutants/generator-options-settable.tsv) hold this. `init` and `set` cannot be exchanged inside a major version, because a compiled caller fails with `MissingMethodException`.

A change that removes or reshapes released public API waits for the next major version. Package validation checks each package against the last published one, and its baseline is unset until 2.0.0 ships. An addition cannot be taken back before the next major either, so `PublicAPI.approved.txt` in each library project records every exported member of every target framework, and `tools/check_public_api.cs` gates pull requests and releases on it. The Playground's API page must agree with the listing line for line.

On a builder option, `null` means the option is absent, never "the default value". A default with a name is passed by name (`RectangleModuleShape.Default`, `SKColors.Black`). `WithColors` takes both colours, both required, since optional colours there looked like "leave the rest alone" and behaved as "reset the rest". `WithCodeColor`, `WithBackgroundColor` and `WithClearColor` change one colour. `SymbolRenderer.Render` keeps `null` for its shape options because a C# optional parameter needs a constant default.

There are no `SKCanvas.Render` extensions, because they cleared the whole canvas and erased a picture outside the area without an error. Under a gradient the code colour is unused, unless the gradient's direction is `None`.

A finder shape draws its dark modules only. The light ring is a hole that shows what the renderer drew beneath it, because painting it light is wrong below alpha 255, and erasing it with `SKBlendMode.Clear` leaves an SVG with no finder patterns. `RequiresAntialiasing` is `abstract`, because an inherited default would silently draw curves aliased.

Matrix-level decoding entry points name their symbology explicitly, since rectangular input needs width and height. Image-level decoding reads Standard QR by default, and the other symbologies are opt-in, so the Standard QR detection path keeps its performance.

A successful image decode says where the symbol was. Every `*DecodeInfo` carries `Corners`, a `SymbolCorners` of four `ImagePoint`s, the outer corners of the module area, quiet zone excluded, in the input's continuous pixel coordinates. (0, 0) is the top-left corner of the top-left pixel. The corners are named in the symbol's own frame, so one quadrilateral reports rotation and, through reversed winding, mirroring. They are set only on `Success`. `System.Numerics.Vector2` is not used, because on netstandard2.0 it would add a package dependency.

The corners are an estimate, and the public contract states these bounds:

- Standard QR stays within half a module, flat, rotated, mirrored or keystoned, at 8 px per module or more. Below that the error stays near four pixels.
- When the bottom-right alignment pattern is not located, Standard QR fits the finders-only parallelogram and still returns `Success`, with that corner up to about a module and a half out. Nothing in `QRCodeDecodeInfo` tells which fit ran.
- Micro QR and rMQR stay within half a module flat and at right angles. An oblique or keystoned Micro QR is within about a module, and an rMQR keystone from 2 % within about two modules.

Each symbology has one image builder deriving from `SymbolImageBuilderBase<TSelf>`, so fluent chains keep the concrete type and no builder can leave a shared option out. A builder made from text takes its generator's `Create` arguments and encodes on the spot, so content that does not fit throws from `new`. A parity test holds the builders' surfaces to each other, against a documented list of allowed differences. Both packages name and size their options alike: a method spells out `Rectangle` where a type says `Rect`, and a value named a percent is a whole percent as an `int`, so `SymbolRenderer.Render` and `WithModuleShape` take the core `ModuleScalePercent` range of 50 to 100 and a fraction such as `0.9f` does not compile.

Capacity pricing computes cost in `long`, since Byte mode costs `8 × length` bits and a large length would wrap negative and look like a fit.

Every generator exposes a single sizing method, `TryGetRequiredBufferSize`, with one contract across all three symbologies. `false` means the content does not fit, an ordinary answer for a caller handling arbitrary content, and argument errors throw. `SizingSurfaceTest` asserts that no throwing `GetRequiredBufferSize` exists, because a throwing convenience is the kind of thing someone re-adds in good faith. The reasoning is in [rmqr-encoder.md](rmqr-encoder.md).

One symbol from memory, a bitmap, a luminance span or a matrix is read with `TryDecode` or `TryDecodeImage`, since a `false` leaves the input as it was. A read from a stream, which consumes the stream, and a read for every symbol return a result type and are named `Decode`, `DecodeSymbols` and `DecodeImageSymbols`. A result's `Success` is false for a failed read and for a default value. One result type for every symbology is not used, since the info types differ in version, level, mask, Structured Append and FNC1. A bitmap that has no pixel memory, at a size the read searches, is a bad argument, not an image without a symbol, so a bitmap read throws `ArgumentException` naming it.

I/O is asynchronous where the library does it, and nowhere else ([Why the async API stops at the I/O](#why-the-async-api-stops-at-the-io)). Every write to a stream has an `...Async` twin with a trailing token, and every stream read has both forms. Each async call is its synchronous twin with `Async` added.

- Under a caller's synchronization context or task scheduler, an async call moves to the thread pool before it computes. A call that moves reads copies of what it was given, except a caller-derived shape class.
- Arguments are checked before a task exists. Every other failure comes through the task.
- The token is checked before the computation and handed to the I/O. A read for every symbol checks it before each symbol it tries.
- The async writes render into a pooled buffer and send it in one write, so a failed render writes nothing. Neither form flushes the stream.

With C# 14 the reads are extension members on the decoders, and on C# 13 and older they are on `QRCodeDecoderExtensions` and its twins. A null `ImageStreamReadLimits` reads under `ImageStreamReadLimits.Default`.

Every image decode, from luminance, a bitmap or a stream, for one symbol or for every symbol, takes `in ImageDecodeOptions options = default`. It is the last parameter, or the last before the token, because the token stays last wherever there is one. `ImageDecodeOptions` is a `record struct` like the generator options, and its `default` is the decode of a call that passes none (`ImageDecodeEffort.Standard`), so a setting added later must mean that decode at zero. Where a bare `default` could also take a destination span, that form ranks below (`OverloadResolutionPriority(-1)`), so from C# 13 it takes the options, and reads the same. C# 12 and older ignore the rank, so there a bare `default` or `new()` with no argument after it takes the destination. A stream read has one form, with `ImageStreamReadLimits? limits = null` before the options, so its second argument is always the limits. A target-typed `new()` there is an `ImageStreamReadLimits` on every C# version, and the options without limits are passed by name. Two forms told apart by the type of that argument sent a bare `new()` meant for the limits to the options.

Bytes go in and come out beside text:

- Each generator's `Create` and `TryGetRequiredBufferSize`, and Standard QR's `CreateStructuredAppend`, have `ReadOnlySpan<byte>` overloads under the same names, written as given. On Standard QR and rMQR an `int? eciAssignment = null` names the ECI the bytes are under.
- The bytes overloads rank below the text ones (`OverloadResolutionPriority(-1)`), so from C# 13 an untyped empty argument takes the text overload.
- The decoders read bytes through `TryDecodeBytes` and `TryDecodeImageBytes`, because an `out byte[]` overload beside `out string` would make every `TryDecode(data, out var text)` ambiguous.
- The core reads for every symbol have `DecodeImageSymbolsBytes`, since the text reads leave out a symbol whose content is not text.

### ECI policy

An ECI header says how the bytes after it are to be interpreted. Standard QR and rMQR carry ECI, and Micro QR has none. One policy covers writing and reading:

1. Writing is always valid and declares only what is true. Text gets no header over ASCII, ECI 3 over text ISO-8859-1 holds, and ECI 26 over the rest. Bytes get the assignment the caller names, or by default no header.
2. Reading bytes is literal. Every mode yields the bytes the standard models it as producing, a Byte segment as written, Numeric and Alphanumeric as ASCII, and Kanji as the Shift_JIS pairs it compacts. Every assignment reads and is reported.
3. Reading text follows the standard where its reading gives the text the writer meant, with two named deviations. A Byte segment with no ECI is read by its bytes, and a Kanji segment under an ECI is read as JIS X 0208 ([standardqr-decoder.md](standardqr-decoder.md#decisions)). An assignment with no charset here is `UnsupportedContent` for text, so the caller can read the bytes and convert them.

| Topic | ISO/IEC 18004 and ISO/IEC 23941 | This library |
|---|---|---|
| Assignment range | 000000 to 999999, in a designator of one to three codewords | Read and written in full. Text writes only 3 and 26 |
| No ECI | ISO-8859-1 | Text: read by its bytes (UTF-8, Shift_JIS or ISO-8859-1). Bytes: no interpretation and no assignment |
| What an ECI governs | The bytes of every mode after it | Bytes: every mode. Text: Kanji stays JIS X 0208 |
| An assignment with no charset here | Passed on with the data | Bytes: read and reported. Text: `UnsupportedContent`, reported |
| Binary data | Assignment 899 | Written on request, read as bytes |
| Micro QR | No ECI | Text outside ISO-8859-1 written as undeclared UTF-8. Bytes undeclared |

The subclauses that state these rules are not public, so each statement was checked against the reference implementations kept for interop work. Where they split, this library takes the majority's side, and its bytes calls give the standard's literal reading. Where a symbol declares an ECI, reading the data before the first ECI as ISO-8859-1 would be closer to the standard than this library's guess. This library reports neither a symbology identifier nor the ECI protocol's escaped text. The specs cite ISO/IEC 18004:2015, since ISO/IEC 18004:2024 lists no changes to data encodation.

Text charsets stay ISO-8859-1, UTF-8 and Shift_JIS. `Encoding.GetEncoding` is not used, because the same symbol would read differently depending on whether the application registered a provider. The bytes and the assignment let a caller decode any charset with its own `Encoding`.

`EciMode` stays the text encoder's enum, whose `Default` means "choose". An assignment is an `int?` with `null` for none, the same number on the decode info and on the bytes calls, so an assignment read passes straight back to `Create`. Widening the enum would give `Default` two meanings and let through undefined values that the text calls refuse.

### GS1 data

The `FeatherQR.Gs1` package reads, checks and builds GS1 data and adds `CreateGs1` and `CreateGs1DigitalLink` to the Standard QR and rMQR generators. Its design record is [qrcode-gs1-data.md](qrcode-gs1-data.md). This record keeps its package row, its dependency rule, why it is a package of its own and the FNC1 and GS1 scope row.

### Image output

The core writes the three symbologies as images with no other package, through one static class, `SymbolImageWriter`. Gradients, icons drawn into the raster, JPEG and WebP stay in `FeatherQR.SkiaSharp`.

| Format | Calls | Shape |
|---|---|---|
| SVG | `GetSvgString`, `WriteSvg(IBufferWriter<byte>)` | One `<path>` of strokes along the horizontal runs of dark modules, over a `<rect>` in the light colour |
| PNG | `GetPngBytes`, `WritePng(IBufferWriter<byte>)` | 1-bit greyscale or two-colour palette, with `tRNS` when the light colour has an alpha. 4-bit with a style |
| Pixel buffer | `GetImageSize`, `GetPixelBufferSize`, `TryWritePixels` | `Gray8`, `Rgba8888`, `Bgra8888`, `Rgb888x`, `Bgr888x`, `Rgb24` or `Bgr24`, rows packed or a stride apart, alpha straight or premultiplied |
| Text for a terminal | `GetTerminalText(invert)` | Half blocks, two module rows a line, every line ended by `\n` |

Every output follows these rules:

- A module is a whole number of pixels, `ModulePixelSize` (8 by default) without a set size. With `Width` or `Height` set, every module is the largest whole number of pixels the canvas allows, the symbol is centred with the spare pixels rounded down on the left and above, and the light colour fills the rest. A side at 0 follows the other. A canvas that gives a module under one pixel is refused. The rendering package's `WithSize` writes the same image.
- `FillCanvas` fills the canvas instead, as `WithFillCanvas` does. Adjacent modules then differ by at most one pixel, and the PNG stays 1-bit. Equal modules are the default by the maintainer's ruling, and whether they read better was not measured.
- `GetSymbolRectangle` reports where the symbol lands as an `ImageRect`, quiet zone excluded.
- The quiet zone is the symbol's own, chosen at generation, so the output has no second setting to disagree with it.
- There are two colours, dark and light, each a `SymbolColor`, opaque unless an alpha is given. A fully transparent light colour leaves the SVG's background out and makes the PNG's light pixels transparent. Text has no colours, only `invert`.
- `SymbolImageOptions` is a settable `record struct` passed by `in`, whose `default` is 8 pixels a module, opaque black on opaque white.
- An image side past `int.MaxValue` pixels, a PNG drawn with soft edges wider than the largest array, or an output longer than the largest array, throws `ArgumentOutOfRangeException`.
- The same symbol and options give the same bytes on every target framework.
- The writer and span forms allocate nothing once warm, and the string and array forms allocate their result alone.

One static class serves the three data types, since the output does not differ by symbology, and a member on the data types would share a name with the renderer's different image. There is no `Stream` or async form, because the core does no I/O.

#### SVG

- Strokes along the runs are smaller than filled runs and draw the same in Chromium and Safari. They match the runs `GetModuleRectangles` reports.
- The root has a `viewBox` in modules, `width` and `height` in pixels, and no XML declaration, so the text embeds in HTML. It has `shape-rendering="crispEdges"` while the module and finder styles are both square, and leaves a document that may draw curves to the renderer's anti-aliasing. At a set size the `viewBox` grows by the light around the symbol.
- The writer reads the options once, at the call's start. The document is sized from them and written into that size without bounds checks, so a change the caller makes to the options during the call never reaches the document.

#### PNG

- The deflate is the core's own. The core takes no dependency beyond its own code, and the runtime's `DeflateStream` calls the host's native library, so its bytes would be the host's.
- At module sizes other than 1, 2, 4 and 8 pixels a module straddles bytes, and the writer takes the smaller file over the faster one.
- Fixed Huffman codes, a general hash matcher and filter Up are not used, because each gave larger files or no gain for the time.

#### Pixel buffer

`PixelLayout` is public, its values numbered. `Gray8` holds each colour's luminance as the decoders compute it, so a `Gray8` buffer goes straight into `TryDecodeImage`. The layouts without alpha hold each colour composited over white, with any padding byte 255, since straight channels would turn a transparent light colour black. A short span returns `false` and writes nothing.

Three members let a symbol go into another library's image, and that library's pixels into the decoders, with no buffer and copy between. The System.Drawing, WPF and ImageSharp samples use them in place of adapter packages.

- `GetImageSize` returns the image's size before anything is written, so a caller can make the image the pixels go into.
- A `TryWritePixels` overload takes `rowBytes` before the layout, as `LuminanceConverter.Convert` does. The bytes between rows keep what they held, and the last row may end at its last pixel, so a symbol is written in place into a padded image or a region of a larger buffer. A stride below one row throws.
- `Rgb24` and `Bgr24` are three bytes a pixel, written by the writer and read by the converter, since a layout one side lacked would throw at run time. They are named by bits a pixel, because `Rgb888` would sit one letter from `Rgb888x`.

`Bgr888x` reads a fourth byte that carries no colour. A 32-bit BMP whose fourth byte is 0 loads in GDI+ and WPF with that 0, and read as `Bgra8888` every pixel is transparent, so the image decodes nothing with no error.

Premultiplied alpha is a required `bool` after the layout, as `LuminanceConverter.Convert` takes it. It has no default because the consumers split between straight alpha (PNG, a browser canvas, ImageSharp, System.Drawing, WPF's `Bgra32`) and premultiplied (Direct2D, WPF's `Pbgra32`, Skia's default, Core Graphics), and a wrong default shows only on a translucent colour, with no error. A `SymbolImageOptions` property would mean nothing to the SVG and the PNG. The buffer reads back as the `Gray8` one to within one level.

#### Text for a terminal

Each character shows two modules, one above the other, so the halves of a monospace cell are close to square. `invert` fills the light modules instead, for a dark background. There are no colour escapes, since the terminal's colours belong to the caller. The last line's lower half is always light, since a symbol's row count is odd. A Windows console on a Chinese, Japanese or Korean code page prints some half blocks as `?`, so the documentation tells a caller to set UTF-8 output.

#### Styles

- The options take `ModuleStyle`, `ModuleScalePercent`, `FinderPatternStyle` and corner radii. They are enums, since the core has no canvas for a caller's drawing to reach, and named `Style` so that a consumer with both packages open does not have `ModuleShape` twice.
- The builders take shapes only, since only they carry a caller's own shape, and a second entry for the enums would give one look two spellings.
- Both packages draw the same shapes, and both packages' decodability tests read every style on all three symbologies from one list.
- The finder patterns never take the module style or scale. rMQR's sub-finder and corner patterns take the module style, since the decoder locates them from the finder and the format information.
- Shaped SVG modules are one stroked path with a subpath at each module. A `use` or a `circle` element at each module is several times larger, and a dashed segment draws nothing for a run of one module in Chromium. The `image` element carries `href` without the xlink namespace, which a consumer limited to SVG 1.1 does not resolve.
- The PNG and the pixel buffer get soft edges in sixteen levels between the colours, computed in whole numbers so every target writes the same levels.

#### Icon area

- `IconSizeModules`, `IconBorderModules` and `MaxCoreOccupancyPercent` leave a centred square of modules light on a Standard QR code, snapped to the grid as the rendering package snaps an icon sized in modules. `GetIconRectangle` reports where the icon lands. The SVG embeds `IconImage` over it, and the PNG and the pixel buffer leave the area to the caller. Micro QR and rMQR take no icon.
- The area is a hole. No output draws modules in it, and the rectangle matches the rendering package's `GetIconRectangles`.
- An icon that takes more than `MaxCoreOccupancyPercent` of the core's side, or reaches a finder pattern, is refused.
- Only a finder pattern bounds the area, so it may cover format information and the dark module. Readers take the closer of the two format copies and ignore the dark module.

#### Left out

| Left out | Why |
|---|---|
| BMP | PNG is read wherever BMP is, and is smaller |
| PDF and EPS | SVG is the vector output, and print tools convert it |
| JPEG, WebP, GIF, TIFF | Lossy, or no gain for two colours. `FeatherQR.SkiaSharp` writes JPEG and WebP |
| ANSI colour in text | The terminal's colours belong to the caller, and `invert` covers dark themes |
| Gradients, an icon drawn into the PNG or the pixel buffer, captions | `FeatherQR.SkiaSharp` draws them ([Icon area](#icon-area)) |
| Rows bottom to top, in the writer or the converter | The core uses top-first row order. The [Unity sample](../../../samples/Unity/README.md) reverses rows when moving between Unity textures and FeatherQR buffers |
| Adapter packages for System.Drawing, WPF and ImageSharp | The compiled samples stand in for them ([Pixel buffer](#pixel-buffer)) |
| `Stream` and async forms | The core does no I/O. A `PipeWriter` such as ASP.NET Core's `Response.BodyWriter` takes `WritePng` as it is |
| A data URI or Base64 form | One BCL call on the bytes |

### Data model direction

`QRCodeData` stays Standard-QR-only, and each other symbology has its own data type. The `QRR` serialization format is frozen for Standard QR. Other symbologies use a new header carrying symbol type, width and height, which old readers reject through their existing validation.

The three data types report their error correction level, and Standard QR and Micro QR the mask, read from the symbol's own format information. So every public instance holds a readable format. A restore throws `InvalidDataException` unless the format information is exactly a word a generator writes, because an all-light Micro QR format area is within the decoder's correction distance of a valid word. The types are sealed classes, and nothing public changes a module after construction.

`GetFinderPatternRectangle` gives each finder pattern as one `ModuleRect`, in the coordinates of the indexer and `GetModuleRectangles`. No public member counts from the symbol without its quiet zone, since a position taken from the indexer would then answer wrongly with no error. rMQR gives its 7 × 7 finder pattern and not the sub-finder.

A value the library hands back is a `readonly record struct` with an internal constructor and get-only properties, such as the `*CalculatedSize` and `*DecodeInfo` types, `ImageSize` and `ImageRect`. As the `out` parameter of a `Try` method it needs no half-built instance, and `init` would let a caller edit the library's answer. `ImageSize` and `ImageRect` declare `Deconstruct`. A public value is never a tuple, whose element names are not part of the signature, and `out` parameters are kept to `Try` calls. When a type's shape is wrong, remove the wrong member rather than change the kind of type, since a plain struct loses the generated printing and equality and a plain class loses `with`.

The three decode results report the same members under the same names, except that rMQR has no `MaskPattern` and only Standard QR has `StructuredAppend`, as their standards define. Sizing results match too, except that rMQR reports `Width` and `Height` and the square symbologies one `Size`.

`IconData` and `GradientOptions` are reference types a builder holds, and `GradientOptions.Default` is shared process-wide, so both are immutable `sealed record class`es. A member with a cross-member invariant is set through the constructor, because `with` assigns one member at a time. `GradientOptions` compares its elements and keeps its array private, so two identical gradients are equal and nobody can repaint the shared `Default`. The guarantee is "immutable through the API". The constructor refuses stops outside 0 to 1 or out of order, and the constructor and the `Direction` init accessor refuse an undefined direction, so a gradient that exists can be drawn.

`IconData` sizes its icon through one `IconSize` value, in modules, which land on the grid, or as a percentage, which holds its share of the image at any version. A percentage is held to `maxCoreOccupancyPercent` of the core as a size in modules is. Where a symbol stops reading under an icon varies with version and level, so the limit guards against a mistake and promises nothing.

Styling reaches the data modules, never the finder patterns. Only `WithFinderPatternShape` changes the finders, which are drawn as one concentric pattern whatever module style is asked for. A data module is sampled at its cell centre, so gaps around it cost nothing, while a finder is located by its 1:1:3:1:1 run, which a small gap destroys.

`WithSize(w, h)` keeps modules square at every canvas aspect ratio. Stretching can make a finder fail a reader's cross-check of the total run lengths on the two axes. The symbol is drawn at one uniform module scale, centred, and the leftover is padded with `clearColor` when set, else the background colour. Transparent is not the default, since it becomes black bands in a JPEG. The pad is painted around the content, not under it, so a translucent background is not blended twice. A canvas under one pixel a module is refused.

`SymbolRenderer.Render(canvas, area, …)` fits its area the same way, so the library has one geometry rule, and `GetFinderPatternRectangle` and `GetIconRectangles` answer for the fitted area. Fitting twice equals fitting once. A symbol pre-distorted for a device whose dots are not square goes through a non-uniform canvas scale.

An inverted or non-finite area is refused with `ArgumentException`, since an inverted rect can mean a mirror or the same bounds written backwards. A mirrored symbol is drawn with a canvas scale of -1. A zero-size area draws nothing, because a canvas before layout or a collapsed panel produces one, but invalid icon settings are still refused. The renderer checks every argument before it draws, so a refused call leaves the canvas as it was. The builders floor the centring offset to whole pixels, and the renderer does not, since its area may sit under the caller's transform.

The decoder tolerates non-square modules from thermal printers, laser markers and perspective. The finder cross-check compares the total run lengths across the two axes even when their individual run ratios pass. The decoder tests draw stretched symbols with a canvas scale and measure the finder's centre on both axes to confirm the rendered geometry.

A public class with no designed extension point is sealed. The extension points are the shape hierarchies (`ModuleShape`, `FinderPatternShape`, `IconShape`) and `SymbolImageBuilderBase<TSelf>`, whose `private protected` constructor keeps derivation inside the rendering package.

## Why

### Why four packages under a new name

A caller who wanted only the module matrices still paid for the native `libSkiaSharp`, which cannot be trimmed and needs CVE tracking. Only a package boundary changes a dependency graph, so the library is split into a core with no dependency outside the BCL and a rendering package.

The core is not `SkiaSharp.QrCode.Core`, because a package that does not depend on SkiaSharp must not carry its name. The brand became `FeatherQR`, and [Package architecture](#package-architecture) defines what "lightweight" may mean.

`SkiaSharp.QrCode` survives as an empty metapackage because NuGet has no redirect. It stays as long as 1.x packages are listed.

`FeatherQR.Gs1` is a package of its own for its license. Its AI table is generated from the GS1 Barcode Syntax Dictionary, which is Apache-2.0, so whatever ships the table must carry the dictionary's notice. In its own package the notice travels with the data, and the other packages stay plain MIT.

Nothing is type-forwarded, because the major version renames types and a forward would preserve nothing anyone can compile against.

The rendering package's reads are C# 14 extension members with a named fallback, because a static method cannot be added to a type from another assembly. A C# 14 consumer writes `QRCodeDecoder.TryDecode(bitmap, ...)` and an older one `QRCodeDecoderExtensions.TryDecode(bitmap, ...)`, from one source with no `#if`.

The packages ship in lockstep, from one tag and one `<Version>` ([releasing.md](../releasing.md)). GitHub redirects the old repository name but not a GitHub Pages project site, so pages on the owner's user site forward the old Playground URLs that 1.x READMEs on nuget.org print.

### Why separate entry points instead of extending `Create`

The existing parameters do not generalize:

| Parameter | Standard QR | Micro QR | rMQR |
|---|---|---|---|
| Version | `int` 1–40 | M1–M4 | R7x43–R17x139 (32 rectangular sizes) |
| ECC level | L/M/Q/H | Detection only on M1, L/M on M2–M3, L/M/Q on M4 | M/H only |
| Auto-selection | Smallest version | Smallest version, mode legality varies per version | Fit strategy is two-dimensional (width-first vs height-first) |

Overloading one method family with union-typed parameters would make illegal combinations representable and push validation to run time. Separate entry points make each symbology's constraints visible in the type system.

### Why sibling namespaces instead of a polymorphic abstraction

The Standard QR pipeline is heavily performance-tuned. A shared abstraction over the pipeline stages would put virtual dispatch on the hot path and tie all symbologies to one pipeline shape, though their stages differ. rMQR has no mask selection, Micro QR has no interleaving, and format information differs in size, location and BCH code. Sibling namespaces keep a Micro QR change from touching Standard QR code paths.

### Why `QRCodeData` is not generalized

`QRCodeData` is a shipped public type whose contract is square, 21–177 modules, versions 1–40, with a serialization format that encodes exactly that. Generalizing it would either break the serialization contract or turn every member into a symbology-conditional.

### When Kanji mode is written

All three decoders read Kanji mode, since Japanese-market encoders emit it.

All three generators write Kanji mode on request, through `AllowKanji` on each generator's options, off by default. The encoder cells are JIS X 0208 without the seven cells CP932 reads differently. The table gives the mode a text is written in.

| `AllowKanji` | Charset | Text | Written as |
|---|---|---|---|
| Off | Any | Any | Bit for bit as with no Kanji writer |
| On | Chosen by the caller (explicit UTF-8), or a byte order mark on Standard QR | Any | UTF-8, as with no Kanji writer |
| On | The library's choice | ASCII or ISO-8859-1 alone | As with no Kanji writer |
| On | The library's choice, UTF-8 | Every character has a cell | One Kanji segment with no ECI header, under both segmentations |
| On | The library's choice, UTF-8 | ASCII and characters with a cell | UTF-8 under `Single`, because one segment cannot hold both. `Optimal` also considers a Kanji plan, Kanji runs beside Numeric, Alphanumeric and Byte runs for the ASCII with no ECI header, and takes it where it needs a smaller version than the UTF-8 stream. At a version where both fit, the Kanji plan is taken |
| On | The library's choice, UTF-8 | A character with no cell, a divergent cell included | UTF-8 |

Micro QR has no charset option and no ECI, so `AllowKanji` is its one switch. The rule is no wider, for these reasons.

- Kanji mode is written only on request. An Android phone's own QR scanner and Google Lens on it read nothing from a Kanji-mode Standard QR symbol, with or without ECI 20, and read the same text as UTF-8 behind ECI 26. On Micro QR and rMQR no reader measured treated the two differently, so the default is the same on all three symbologies, which keeps one rule.
- It reaches the texts UTF-8 served worst and never grows a symbol. A character with a cell costs 13 bits against 16 or 24 in UTF-8, and the ECI header goes.
- A charset the caller chose is honoured.
- The seven divergent cells are never written, because a CP932 reader (ZXing.Net) and this library would decode either reading to different text.
- No Kanji segment is written beside an ECI header. ISO/IEC 18004:2015 has an ECI govern the bytes of every mode, and Kanji mode compacts Shift_JIS-range byte pairs, so a Kanji segment after ECI 26 means UTF-8 bytes. Readers split there, and no segment order avoids the problem (`spot-check-kanji`).
- Kanji segments carry no ECI. Every reader that decodes text reads a Kanji segment with no ECI as Shift_JIS. ECI 20 would remove the doubt, but the Android phone read no ECI 20 Kanji either.
- The rule is about what can be represented, not about script. Greek, Cyrillic and box drawing in JIS X 0208 are written in Kanji mode like kana.

A Structured Append set follows the same rule for the whole text, with no ECI header in any symbol of an eligible set. Under `Optimal` a text with ASCII becomes a Kanji set only when that set needs fewer symbols than the UTF-8 set, or as many at a lower version. A text that fits one symbol gets `Create`'s symbol.

`Decode(Encode(x)) == x` holds for Kanji output. `Encode(Decode(y))` reproduces a Kanji symbol only when it is what this library writes for its text.

The mapping is JIS X 0208, not CP932. The two disagree on seven Shift_JIS cells, 0x815F, 0x8160, 0x8161, 0x817C, 0x8191, 0x8192 and 0x81CA (reverse solidus, wave dash, double vertical line, minus sign, and the cent, pound and not signs). The set is seven, not the six usually quoted. 0x815F diverges though the common list leaves it out, and 0x815C agrees though the list has it. CP932 also assigns 83 characters of NEC row 13, which the standard does not. CP932 would mangle characters Japanese payloads use in URLs and price strings. A cell outside the 6,879-cell repertoire is `DecodeStatus.UnmappedCharacter`, not a replacement, so a corrupt symbol never becomes a plausible wrong answer. A caller can tell it from `UnsupportedContent`, an unmapped ECI, and from `InvalidBitstream`, a structurally impossible byte pair.

The table is derived from a measurement and gated by arithmetic, not transcribed. Its values come from a sweep of every structurally valid Kanji-mode cell, written by qrtool and decoded by zxing-cpp. The generator refuses to emit the table unless the sweep reproduces JIS X 0208's published 6,879 assigned cells and differs from CP932 by exactly the divergence set above. A golden digest over all entries checks the values.

The encoder's `ShiftJisKanjiReverseTable` maps a UTF-16 code unit to the 13-bit value of its cell, over the 6,872 cells left without the seven divergent ones. The generator refuses to emit it unless it is the exact inverse of the forward table on those cells and finds nothing for every other code unit, both readings of the seven included. The reverse table's layout is a directory over the high byte, a 10-byte record per 64 code units, and the values in code-unit order packed at 13 bits. It was the fastest layout measured within a 16 KB target.

A trimmed decode-only consumer keeps no Kanji table. An encoding consumer keeps the reverse table even if its text never reaches Kanji mode, because `AllowKanji` is a run-time option.

Byte segments are read as ISO-8859-1, UTF-8 or Shift_JIS, by their ECI header or, without one, by their bytes, in all three symbologies ([standardqr-decoder.md](standardqr-decoder.md#decisions)). Shift_JIS here is ASCII, the half-width katakana of JIS X 0201 and the JIS X 0208 cells. A pair outside those cells, such as the CP932 vendor rows, is `UnmappedCharacter`. A failed decode reports no characters written, whatever it left in the destination.

### Why the async API stops at the I/O

An `await` frees a thread only while it waits on I/O. This library's I/O is writing an encoded image to a stream and reading one from a stream. Generating, rendering and reading the symbol are computation, and running them through `Task.Run` would free no thread on a server. So the async API is the I/O and nothing more.

- In a web API the problem is the I/O. Kestrel refuses synchronous I/O on both bodies by default.
- On a UI thread the problem is the computation, which is why an async call leaves the caller's context before it computes. A call with no I/O is moved by the application's `Task.Run`.
- `PipeWriter` and `PipeReader` forms are not added. A `PipeWriter` already works through the `IBufferWriter<byte>` overloads, and a `PipeReader` would save one copy against a much longer decode. `ValueTask` needs a package on netstandard2.0 and buys nothing for calls of milliseconds.
- A call that leaves its caller's context runs after it has returned, which is why it reads copies. A caller-derived shape class cannot be copied, so its documentation says to keep it usable until the task completes.
- The limits live on the stream reads alone, because there the library decides what is decoded. A bitmap or luminance the caller passes is memory the caller already allocated.
- Inside a decode only the reads for every symbol check the token, between attempts, so the one-symbol reads keep their instructions.
- A stream read reports the pixels as encoded, not turned by the EXIF orientation. A caller that shows the image turned maps the corners.

### Allocation contract

The span-destination overloads allocate nothing per call. They may still touch the heap once, because the library builds immutable lookup tables lazily on first use and caches them for the process, bounded at about 100 KB if every rMQR version were exercised. A thread that counts the UTF-8 of text with a lone surrogate keeps a small fallback buffer from the first time ([standardqr-encoder.md](standardqr-encoder.md)). The stream reads and the async writes are outside the promise.

A test checks the promise on every allocation-free overload of the three decoders, on each image path and on images that fail, for every target framework. Measuring allocation has four traps:

- Allocation is measured in Release only, since Debug allocates for a span initialized from literals. A file-based script runs in Release only with `-c Release` on the command line.
- The test warms up, then takes the quietest of a few rounds, because the shared array pool can drop a buffer when a garbage collection runs.
- Such a test runs alone, because tests running alongside can drain the pool's per-core stacks.
- A planted allocation has to escape, because an array that never leaves the method need not be allocated.

### SIMD tier inventory

[SimdTiers.cs](../../../src/FeatherQR/Internals/SimdTiers.cs) is the one table of which SIMD tier each kernel runs on each build class, with each kernel's tiers in dispatch order and each tier's condition. [qrcode-simd-tiers.md](qrcode-simd-tiers.md) renders it. A new symbology or kernel reuses the shared kernels in the table.

A cell gives one tier, or, where an instruction set depends on the CPU in that class, the tiers the CPU chooses between. A few kernels run scalar on some builds, each with its reason beside its row ([qrcode-simd-tiers.md](qrcode-simd-tiers.md#kernels)), and no cell drops to scalar because the CPU lacks a feature. The netstandard builds run scalar everywhere. Interpreted and AOT-compiled WebAssembly run the same tiers, so one class covers both.

These keep the table accurate:

- Each build reports what it runs. `tests/FeatherQR.AotAnalysis` and `tests/FeatherQR.WasmReport` fail with `--simd-class` when the build disagrees with the table, and CI runs every build class with it. A hosted runner without GFNI leaves the GFNI side of the x64 cells to a developer machine. A tier list worked out by reading the gates was wrong where it mattered.
- `SimdTiersTest` ties the table to the code. Every instruction-set flag a kernel's files read must be the condition of a tier declared for that kernel, and the reverse. The dispatch does not read the table, because the JIT inlines a dispatch only when it reads `IsSupported` directly ([Code generation](#code-generation)).
- The table states the exact tier, not a minimum, since a minimum lets an understating table pass. `SimdTierTableTest` checks every CPU state each class allows, on any machine.
- `--parity` checks every vector tier against its scalar form, in the code the build emitted, by calling each tier directly. It is the only output check of `PackedSimd` operations and ILC's code.
- A file's name says which instruction families it may use (`{stem}.X86.cs`, `{stem}.Arm64.cs`, `{stem}.Vector256.cs`, `{stem}.Vector128.cs`, `{stem}.Wasm.cs`, or `{stem}.Simd.cs`). The stem file holds the entry point, the dispatch and the scalar tier, and only the stem files `SimdLayoutTest.InlineTiers` lists keep a tier inline. Tiers move between files only as whole methods.
- `SimdTiersDocTest` renders the tables in [qrcode-simd-tiers.md](qrcode-simd-tiers.md) and fails when they differ.

#### The 128-bit round

x64 without AVX (a default NativeAOT publish) and WebAssembly have a portable `Vector128` tier for every kernel where one beat the scalar code. A new tier ships only under these rules:

- It beats what the build runs, measured on that build, and loses nowhere beyond noise. A kernel under about 3 % of every benchmark shape on a build stays as it is there, with its reason beside its row. The rule holds on interpreted and AOT-compiled WebAssembly alike.
- It is portable `Vector128`. An operation slow on one build may use that platform's instruction behind its `IsSupported` check.
- A step only WebAssembly needs is gated on `PackedSimd.IsSupported`, because `Vector128.IsHardwareAccelerated` would compile it into a default NativeAOT publish.
- Its output matches the scalar tier's, and its machine code is read, not only timed. Unchanged cells must compile as before on the JIT and on ILC.
- It adds no public API and allocates nothing.
- x64 without AVX is timed as a default NativeAOT publish, because the JIT under `DOTNET_EnableAVX=0` compiles portable vectors differently.

#### NativeAOT's instruction-set target

A NativeAOT publish compiles for the instruction sets its target names, and the default target is the OS's minimum. So on x64 a default publish runs the tiers of a CPU without AVX on every CPU. [What .NET gives each build](qrcode-simd-tiers.md#what-net-gives-each-build) lists what each target gives. These facts hold for any target:

- A targeted instruction set is required. On a CPU without it the runtime exits non-zero before any user code runs.
- Sets outside the target are run-time checks. Explicit intrinsics can use them, but portable vector operations in a default publish compile for SSE2 only.
- With AVX in the target (`x86-64-v2,avx`), `Avx2`, `Bmi2` and `Gfni` become run-time checks, but `Vector256.IsHardwareAccelerated` reads false.
- The set is spelled `x86-64-v3`. The spelling `x86-x64-v3` is rejected as unknown.
- On ARM64 the JIT and a default publish take the same tier in every kernel. NativeAOT ignores `DOTNET_EnableArm64Dp`, so only a publish for `armv8-a,-dotprod` shows a CPU without the dot product.

On x64 a default publish is slower than the JIT, and the README's NativeAOT section states by how much and when to target `x86-64-v3`. The lost tiers and code without dynamic PGO multiply, and `x86-64-v3` removes the first. The target is the application's setting, so no library-side switch reaches a default publish, and the library controls only its 128-bit tiers ([The 128-bit round](#the-128-bit-round)). Gating the `Vector256` kernels on `Avx2.IsSupported` might let an `x86-64-v2,avx` target run them, but how ILC compiles `Vector256` when it is not accelerated is unknown, so the disassembly comes first.

## Scope decisions

| Decision | Choice | Revisit when |
|---|---|---|
| Package topology | `FeatherQR`, `FeatherQR.SkiaSharp`, `FeatherQR.Gs1` and the `SkiaSharp.QrCode` metapackage ([Why four packages under a new name](#why-four-packages-under-a-new-name)) | The metapackage is retired after the last 1.x listing is gone. A further leaf package needs a license or a data cadence of its own, not a size saving |
| Per-symbology core packages | Rejected. Trimmed consumers already keep one symbology, and the saving for untrimmed consumers does not pay for a public surface for the shared kernels | - |
| Luminance conversion API | Public as `LuminanceConverter.Convert`, so pixels from a browser canvas or an operating system's image API can be read with the core alone | A request for decode overloads that take pixels, a stride and a layout |
| `InternalsVisibleTo` to `FeatherQR.SkiaSharp` | Permanent for first-party packages, every use listed under "Package seam" | A listed use gains a public replacement |
| Image output in the core | SVG, PNG, a pixel buffer and terminal text ([Image output](#image-output)). Gradients, icons in the raster and other formats stay in `FeatherQR.SkiaSharp` | A request for a format under [Left out](#left-out) |
| A PNG reader in the core | Not built. It would need its own inflate, and browsers and operating systems already decode PNG into pixels `LuminanceConverter.Convert` reads | A case where no image decoder is available and the input is PNG |
| PNG file size | Smaller files are taken over speed at module sizes that straddle bytes ([PNG](#png)). Scanlines just short of a deflate copy's reach can make a very wide image's file several times larger | A request for faster PNGs, or smaller PNGs of very wide images |
| Additional renderer packages | None. A renderer draws from `GetModuleRectangles` and decodes through `TryDecodeImage` | A request with a concrete consumer |
| Pages fallback stub on the user site | Kept, since 1.x READMEs link the old Playground URL | - |
| Kanji mode | Read as JIS X 0208. Written on request ([When Kanji mode is written](#when-kanji-mode-is-written)) | Readers that follow the standard beside an ECI are measured to apply JIS X 0208. An Android phone's own scanners read Kanji mode |
| Shift_JIS byte segments | Read, never written by the text calls ([When Kanji mode is written](#when-kanji-mode-is-written)) | Demand for the CP932 vendor rows |
| Bytes in and out | On all three symbologies, with the ECI assignment ([ECI policy](#eci-policy)). Not from the stream and async reads, or the `SKBitmap` reads for every symbol. No text form such as Base45, because phone cameras show a payload that is not text as nothing | A request for bytes from those reads |
| Text charsets | ISO-8859-1, UTF-8 and Shift_JIS ([ECI policy](#eci-policy)) | A request for another text charset |
| FNC1 and GS1 (Standard QR and rMQR) | Both FNC1 modes are read, reported as `Fnc1Mode`, and written through the options' `Fnc1` ([standardqr-encoder.md](standardqr-encoder.md#fnc1), [rmqr-encoder.md](rmqr-encoder.md#fnc1)). The GS1 data layer is `FeatherQR.Gs1` ([qrcode-gs1-data.md](qrcode-gs1-data.md)). No member gives the AIM symbology identifier. Micro QR has no FNC1 mode | A request for an AIM symbology identifier member |
| Image detection default | `QRCodeDecoder` reads Standard QR only. `MicroQRCodeDecoder` and `RmQRCodeDecoder` are their own entry points, and `SymbolDecoder` reads every symbol of the three | A request for one symbol of any symbology in one call |
| Interoperability runs against external encoders and decoders | Manual before a release ([releasing.md](../releasing.md)). Pull-request CI stays self-contained on the committed fixture corpus | A regression the corpus cannot catch, or an external oracle that installs cleanly enough for scheduled CI ([qrcode-test-fixtures.md](qrcode-test-fixtures.md)) |
| Physical scanner acceptance | Run by hand before a release, never a conformance gate. A disagreeing phone scanner proves an interoperability problem, not a specification violation | A field report that the corpus and the image-degradation tests pass but real scanners fail |
| SIMD tier table | One table, checked by tests and every build class in CI ([SIMD tier inventory](#simd-tier-inventory)) | A JIT that inlines a dispatch through a property |
| NativeAOT instruction-set target | The application's setting ([NativeAOT's instruction-set target](#nativeaots-instruction-set-target)) | A .NET release that changes what a default publish targets |
| 128-bit tiers | Built where one beats what the build ran ([The 128-bit round](#the-128-bit-round)) | A new kernel or build class, or a profile that puts a scalar kernel over the bar |
| Changes on builds not timed | Shipped on every build that compiles them. Mono outside the browser, WASI, 32-bit x86 and some ARM64 paths were never timed | A machine or a profile from one of them |
| Several symbols in one image | For each symbology and for the three together, each symbol returned once with its corners | A request to return the symbols whose content gives a verdict |
| Stream read limits | 64 MiB of encoded bytes and 16,777,216 pixels declared by the header by default, checked before any pixel is allocated. A truncated image decodes to the size it declares, so a small file can take gigabytes. A low default fails at once with a message naming the limit, and raising it later breaks no caller | A limit the bytes and the pixels do not express |
| Image decode leads left open | A lens past about 10 % is not followed, and Micro QR does not read a tilt past its keystone envelope. The input classes still open are listed in [qrcode-test-fixtures.md](qrcode-test-fixtures.md#where-the-gap-stands) | A photograph set that holds one of the causes as a class |
| Decoder options | None. Inverted, mirrored and rotated symbols are always read. A time limit would make a result depend on the CPU's speed. An option added later is an overload and breaks no caller | A caller who needs one |
| Payload helpers (Wi-Fi, contact cards) | None. Content is the caller's text or bytes | A request with a concrete payload |
| Readability heuristics for styled output | None | A request that names a check and the readers it must hold for |
| A module size per axis | Not built ([Data model direction](#data-model-direction)) | A concrete request |
| Generator option accessors | `set`, with no constructor. `IconData` and `GradientOptions` stay immutable, because a builder holds the caller's instance | The next major version, only to make the structs immutable again |

## Lessons learned

### API and compatibility

- An extension block's enclosing class is in every caller's binary. Renaming it keeps a C# 14 caller's source compiling but breaks its build output until it is rebuilt.
- An exception type is the one part of a public API no compiler checks, so `ErrorContractTest` holds it.
- A removal is a rename in disguise, and the compiler finds only half of it. A mechanical rewrite of `requestedVersion: -1` compiles and throws.
- The tests see the library's internals, so a suite can pass with part of the public shape gone. Only the approved API listing shows a getter made `internal` or `record` taken off a type.
- Before an API is deleted, a test that compares against it gets its outputs frozen as expected values, since a rewrite can leave a test comparing a call with itself.

### Tests and guards

- A guard needs a negative test. Every artifact-level check runs once against an artifact that must fail it.
- ZXing.Net, the in-CI oracle for Standard QR, cannot decode Micro QR or rMQR, so committed external fixtures are their primary conformance oracle ([qrcode-test-fixtures.md](qrcode-test-fixtures.md)).
- A reflection rule covers only what its query reads, so each kind of member it must refuse is planted once.
- An option has to reach every path that analyses the text. Turning each call site's argument to `true` and to `false` finds the paths no test takes.
- A rendering option is tested where leaving it out would change the output, against a control that leaves it out. A whole-pixel grid or a white background can hide a lost option.
- A guard that a later pass paints over is not a guard. In the PNG and the pixels the finder pass paints over the styled modules.
- CI runs the tests in Release only, so a kernel that builds a 64-bit vector constant is also tested in Debug, where the unoptimized JIT once loaded one wrongly.
- The README's images are committed output of `samples/ConsoleApp` and `samples/ConsoleAppCore`, and nothing checks them against the renderer. Both run after a change to rendered output.

### Packaging and renames

- C# 14 extension blocks emit public nested marker types with unspeakable names. The documentation trimmer, the shipped-documentation test and the API listing skip them.
- A dropped target framework leaves its output folder in a working tree, and an API listing regenerated from `bin/Release/*` still names it.
- A repository-wide rename of a common identifier also reaches third-party API in the comparator benchmarks, so it is checked against the build.
- A case-only rename needs case-sensitive tools, because a case-insensitive filesystem resolves a stale link.

### Text and charsets

- A threshold test on UTF-16 chars is unsigned. A char compared as `Int16` is negative from U+8000. A tier the dispatch hides on the test machine has a parity test that calls it directly.
- An output default is judged by the readers people carry, so phones scan a new default before it changes.
- A hand edit to a generated file goes into the generator, so that regeneration reproduces the committed file byte for byte.

### Code generation

- A dispatch reads `IsSupported` itself to keep its inlining, so the tier table is checked against the dispatch, not read by it.
- Moving a loop out of its method changes the code around it. Tier steps moved into inlined methods added frame, spill and reload instructions in the JIT's and ILC's code, so tiers move between files only as whole methods.
- A dispatch change reaches callers on builds whose cell did not change, because the JIT judges inlining by the IL before branches fold. Callers' listings are compared too.
- An interpolated exception message is compiled into the method that throws it. Error paths keep their messages in a helper and pass it a reference and a length.
- Dynamic PGO can compile a hot loop badly. A loop loses its shape when it gains a rarely taken case or when a kernel entry becomes small enough to inline into it. A loop inlined into an entry is compiled on that entry's immature profile, and a method shared by two outputs takes its profile from whichever a process ran first. So the SVG run scan keeps its loop and takes masked rows as input, the plain and the shaped SVG documents are methods of their own, the plain image's loops are never inlined, and the PNG marks' entry stays a call.
- A clear of a few bytes is a call when its length is a variable, and a call a row can cost more than one clear of everything. A `Span.Clear` of a constant 8 or 16 bytes is one store on .NET 10 x64 but a call on 32-bit x86, while stores through `BinaryPrimitives` are inlined everywhere.
- A netstandard build is judged on the runtimes that load it, since a path faster on .NET can be slower on .NET Framework 4.8.

### Runtimes

- Unity's Mono JIT computed a wrong address for `Unsafe.Add` with a negative `int` offset from arithmetic, and every Standard QR read threw while the CoreCLR test suite passed. Offsets are `nint`. No test host runs Mono outside the browser, so the release runs the Unity player check on Mono and IL2CPP ([releasing.md](../releasing.md)).
- WebAssembly's interpreter casts NaN and values past 2^31 to `int.MinValue` where AOT-compiled code saturates, so every tier clamps before it converts.
- Mono's WebAssembly AOT compiles some portable operations as calls into a software fallback, so a new WebAssembly kernel's AOT profile is checked for corlib calls.
- The WebAssembly interpreter charges per operation and per call, so a refactor that adds a call a row is measured on the interpreter.

### Measurement

- A change of a few percent is judged by the fastest of interleaved runs, with rows the change cannot reach read as canaries, since code placement alone can move an untouched row by several percent.
- A change meant to leave machine code alone is checked by comparing listings, not by a benchmark.
- A stage's share comes from timing it alone, not from a per-function sample, and the decision comes from the end-to-end rows.
- Dynamic PGO can inline differently in each process, so a large loop's change is measured with PGO on and off over several processes.
- Under Node.js an interpreted WebAssembly process runs at one of two speeds, so comparisons run with `node --no-liftoff`.
- BenchmarkDotNet's in-process allocation column over-reads on long shapes, so a delta there is believed only after a count of the calling thread's bytes.

### SkiaSharp and streams

- `SKBitmap.Decode(Stream)` disposes its stream, so the stream reads make their own codec and leave the stream open.
- SkiaSharp encodes only PNG, JPEG and WebP. The WebP encoder returns no data past 16,383 pixels a side, and `SKSurface.Create` returns no surface over 2,147,483,647 bytes, so such a raster output throws `InvalidOperationException` with the size.
- `SKBitmap.Copy` loses the colour of an unpremultiplied pixel with no alpha, so the icon's copy reads the pixels.

### Image writing

- An SVG drawn at a size other than its own `width` and `height` is resampled, so a render check that compares path forms rewrites both to the target size first.
- An outline trace is not used for the SVG, because a QR pattern puts a corner at nearly every module edge.
- An option that names a size gets an image of that size, whichever rule places the symbol.
