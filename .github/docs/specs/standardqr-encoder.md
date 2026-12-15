# Standard QR Encoder

This record covers what the Standard QR encoder (`QRCodeGenerator`) does, why its pipeline is built this way, and what was learned making it spec-compatible and fast. The [spec-to-code map](standardqr-spec-map.md) indexes the normative details and their implementation. [Standard QR Decoder](standardqr-decoder.md) documents the inverse pipeline.

---

## What

`QRCodeGenerator` converts text or bytes into a Standard QR module matrix through the full ISO/IEC 18004 encoding pipeline:

```
Text or bytes
  -> mode / ECI analysis
  -> version selection
  -> data bit stream and padding
  -> Reed-Solomon ECC per block
  -> data / ECC interleaving
  -> function-pattern and data placement
  -> best-of-8 mask selection
  -> format and version information
  -> QRCodeData or byte-per-module matrix
```

### Public entry points

The encoder exposes two output models.

#### `QRCodeData`

`Create(ReadOnlySpan<char>, ...)` returns a `QRCodeData`. A `string` converts to the span implicitly, except on the netstandard2.0 asset below C# 14.

- The core matrix is stored bit-packed, one bit per module. Renderers and serialization use this object model.
- The quiet zone is virtual, since it is output policy, not symbol data. It changes the public coordinates but uses no payload storage, at the cost of one shift and mask per indexer read.
- The same text and options give the same matrix.
- Restoring QRR data accepts only core sizes 21, 25, …, 177 (versions 1–40). Other sizes throw `InvalidDataException`, so the restored size and version cannot disagree.
- `EccLevel` and `MaskPattern` are read from the format information when asked, so the generator does no extra work for them and they survive serialization. Restoring QRR data therefore requires both copies of the format information to be exactly the word a generator writes, not a word within the decoder's correction distance, and throws `InvalidDataException` otherwise.
- No public constructor makes an empty matrix, since nothing public could draw into one, so every public instance has a level and a mask to report.

#### Caller-provided matrix buffer

`Create(ReadOnlySpan<char>, ..., Span<byte> destination, ...)` writes:

- one byte per module.
- `0` for light and `1` for dark.
- flat row-major order.
- quiet zone included.

`TryGetRequiredBufferSize` returns the required matrix side, byte count and selected version. It returns `false` when the content exceeds every version in range. Argument errors (an undefined ECC level, a quiet zone outside 0 to 10,000) still throw, so `false` only means "does not fit". It is the only sizing method. [rmqr-encoder.md](rmqr-encoder.md) records why there is no throwing twin and why it is a `Try` method rather than a dedicated exception type. All three symbologies share this surface.

The encoder overwrites every byte of the region it writes. It accepts a dirty pooled destination and leaves any tail past the returned byte count untouched. After JIT and pool warm-up, the span path allocates nothing in Release builds.

#### Bytes input

`Create`, the span `Create`, `TryGetRequiredBufferSize` and `CreateStructuredAppend` each have an overload over `ReadOnlySpan<byte>`, with an optional `int? eciAssignment` after the options.

- The bytes given are the bytes in the symbol. Digits may take Numeric mode and the alphanumeric alphabet Alphanumeric mode, under both segmentations, since those modes carry the same ASCII bytes. ASCII bytes therefore write the text call's symbol.
- The assignment is written as a designator of one, two or three codewords (0 to 127, 128 to 16383, 16384 to 999999). A number outside 0 to 999999 is refused. With none, no header is written.
- The options only text uses are refused with `ArgumentException`: an `EciMode` other than `Default`, `Utf8Bom`, `AllowKanji` and an FNC1 mode. The version range, quiet zone, mask, boost and segmentation apply as they do to text.
- A Structured Append set splits between any two bytes, declares the assignment in every symbol and carries the XOR of all the bytes, so its parts joined in index order are the bytes.
- The assignment a bytes decode reports passes straight back. `Create(bytes, info.EccLevel, options, info.EciAssignment)` writes the bytes again under the declaration they were read under. Kanji mode, FNC1 and a Structured Append header are not part of the bytes and are not written again.
- Micro QR's generator has the same `Create`, span `Create` and `TryGetRequiredBufferSize` over bytes, without the assignment since Micro QR has no ECI, and refuses `AllowKanji`. Nothing in its symbol declares the bytes, so they are written as given, past the check that writes as UTF-8 a text its decoder would misread ([Mixed-mode segmentation](#mixed-mode-segmentation)). The decoder's bytes calls return them as written.

### Supported

| Area | Coverage |
|---|---|
| Symbology | Standard QR |
| Versions | 1–40 |
| ECC levels | L, M, Q, H |
| Input | Text, and bytes written as they are ([Bytes input](#bytes-input)) |
| Data modes | Numeric, Alphanumeric, Byte, and Kanji |
| ECI | Text: no header, ISO-8859-1 (assignment 3) or UTF-8 (assignment 26). Bytes: no header, or the assignment the caller names, 0 to 999999 |
| UTF-8 BOM | Optional and explicit, in UTF-8 Byte mode only |
| Version selection | Automatic minimum-fit, caller-requested version, or a version range |
| ECC boost | Optional: the requested level is a minimum, raised as far as the chosen version's capacity allows without changing the version |
| Segmentation | Mixed-mode by default (`QRSegmentation.Optimal`), or one segment in one mode (`QRSegmentation.Single`). See [Mixed-mode segmentation](#mixed-mode-segmentation) |
| Quiet zone | 0 to 10,000 modules |
| Structured Append | 2 to 16 symbols at one shared version. See [Structured Append](#structured-append) |
| FNC1 | First and second position. See [FNC1](#fnc1) |
| Output | Bit-packed `QRCodeData` or byte-per-module `Span<byte>` |

### Not implemented

- Charsets for text beyond ISO-8859-1 and UTF-8. Bytes in another charset are written with its assignment.
- Kanji mode for bytes. Shift_JIS bytes are written in Byte mode.
- Micro QR and rMQR

### Structured Append

ISO/IEC 18004 lets one message span up to sixteen symbols. Each starts with a 20-bit header of mode `0011`, a 4-bit position, a 4-bit count minus one and an 8-bit parity. `CreateStructuredAppend` writes such a set, and a reader reassembles it by the rules on `QRStructuredAppend`.

The caller's version cap decides the symbol count, so there is no count parameter. "Fewest symbols" needs a bound, since without one version 40's 2,953 bytes make it one symbol, and the largest symbol the caller can print is that bound. The caller passes `QRVersionRange.AtMost(n)`.

Three searches balance the split. They find the fewest symbols at the largest version, then the smallest version in the range that holds that count, then the smallest per-symbol budget at that version that holds it. So every symbol has one version and none is fuller than necessary. A greedy fill is not used, because it would leave three full symbols and one nearly empty, which looks like a defect on one label.

- Text that fits one symbol in the range gets `Create`'s symbol, with no header.
- Splits fall on `char` boundaries, never inside a surrogate pair.
- More than sixteen symbols at the largest version, or a single character that fits no symbol there, throws `ArgumentException` on the options.
- A chunk costs its single-mode stream or, under `QRSegmentation.Optimal`, the cheaper of that and its minimal mixed plan. Each symbol holds the Structured Append header, then the ECI header, then the mode segments `Create` would write for its chunk, so every invariant of the per-symbol pipeline holds for a set.
- Independent instances of the segmentation program may run as vector lanes, and plans and modules must be identical with and without them. When a lane closes a chunk, the lanes ahead wait until the one furthest behind is level, which marked text needs for correctness, not only for speed.

The charset is decided once and the parity is one XOR. The whole text is analysed once, and its charset is declared in every symbol, so even a pure-ASCII chunk of a UTF-8 set carries the UTF-8 ECI. Every symbol's parity is the XOR of the whole text's bytes in that charset. A reader cannot tell which bytes an encoder XORed, so the value must depend on the input and the charset alone, which a per-chunk charset would break.

When `Utf8Bom` asks for a byte order mark and the first chunk is in Byte mode, the mark goes into the first symbol only and counts in the parity as a prefix of the data. `BoostEccLevel` raises the whole set to the highest level at which every chunk still fits the shared version, so a set never has mixed levels. `MaskPattern` applies to every symbol. `Segmentation` and `QuietZoneSize` apply per symbol.

A Kanji-eligible text can be a Kanji set. The whole text is analysed as `Create` analyses it, so with `AllowKanji` a text the library would write in Kanji mode can be a set in Kanji mode ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)). Such a set declares no charset. Its parity is the XOR of the whole text's Shift_JIS bytes, an ASCII character as its byte and a character with a cell as its pair. Those bytes depend on the text, not its plan, so the parity is still one XOR before splitting.

- Under `Single` the set is a Kanji set only when every character has a cell, since a chunk must be one segment. Under `Optimal` each chunk of a Kanji set is its Kanji plan, with no UTF-8 fallback, since the set carries one charset.
- A text whose every character has a cell is a Kanji set under both segmentations, never larger than its UTF-8 set (13 bits a character against 16 or 24, and no ECI header).
- A text containing ASCII becomes a Kanji set only when that needs fewer symbols than its UTF-8 set, or as many at a lower version. Its Kanji runs pay a header wherever a character with a cell meets ASCII, so on interleaved text the UTF-8 set is smaller.
- The lanes carry the seven-state program, so a Kanji set's walks and plans run in scalar code under the same three searches, with the eighth-state program as the cost model. The lanes stay seven-state because the scalar path does not leave a Kanji set slower than its UTF-8 set.

A U+FEFF inside the text never opens a symbol or a Byte run, because the byte-segment decoder takes a U+FEFF at the start of a segment for a byte order mark and drops it. A cut just before a mark moves back past the character ahead of the mark, through a run of marks too. A run of marks longer than a symbol holds cannot be kept off a symbol's head, and such a text is refused like any text sixteen symbols do not hold. Inside a chunk, no Byte run opens at a mark (see "Plans the byte-segment decoder would misread are never built" under [Mixed-mode segmentation](#mixed-mode-segmentation)). Both rules live in the walk, not in a check after it, because a check after a search that did not know the rule is a second search. ISO-8859-1 cannot hold the mark, so the rules apply to UTF-8 only. A mark at the head of the text is lost on decode, as in a single symbol.

A refusal advises only what would work. It tries each change that keeps the text's bytes as asked (a wider range, a lower level, `QRSegmentation.Optimal`) by planning the text that way. It offers every single change that works. When no single change works, it gives the smallest working combination. A lower level is named as the highest level that works. The refusal also names a run of U+FEFF or kept-off cuts when those cost the text its sixteen symbols. It never advises dropping a byte order mark or a declared charset, because both change the bytes the caller asked for. The trials run on the throw path only.

---

### FNC1

ISO/IEC 18004 6.4.8 defines two modes that change how a whole symbol is read. FNC1 in first position (`0101`) marks GS1 data. FNC1 in second position (`1001`, then an 8-bit application indicator, a two-digit number or one letter) marks data in an industry format registered with AIM. `QRCodeGeneratorOptions.Fnc1` writes either. The content is the text a reader returns, with U+001D as the separator and no symbology identifier or application indicator. In first position it is a GS1 element string, with a separator after each variable-length value that another follows. Whether it is valid GS1 data is the business of the `FeatherQR.Gs1` package ([GS1 data](qrcode-gs1-data.md)).

The headers of a stream under FNC1 follow the standard's order: the ECI header when a charset is declared, the FNC1 indicator with its application indicator in second position, then the first data segment. A requested byte order mark follows the indicator as data. The indicator costs 4 bits in first position and 12 in second, so content at a version's edge can move to the next version. Sizing takes the same option. A Structured Append set refuses any FNC1 mode, since no reader is known to read FNC1 across a set.

In an Alphanumeric segment a separator is written as `%` and a literal `%` as `%%`, as the standard says. A reader reads them left to right within the segment with `%%` first, which is how every reader probed reads them. So a separator followed by a separator or a literal `%` cannot share an Alphanumeric segment. Under `QRSegmentation.Single` such content takes Byte mode, where the separator is the byte 0x1D. Under `QRSegmentation.Optimal` a long Alphanumeric run breaks in two at such a pair and a short one goes to Byte, whichever is smaller. No Kanji run is planned under FNC1. The plans reproduce the two examples of 6.4.8 bit for bit, and the FNC1 program is checked against an all-states reference.

The plan under FNC1 is built from the table the version scan left behind, as the other plans are ([Mixed-mode segmentation](#mixed-mode-segmentation)). The sizing member keeps a table the same way, so it reports the version the encode takes.

The route without FNC1 keeps its instructions. The FNC1 route is written as its own methods, not as parameters of the default route's, and `Create` tells the two apart with the one compare on the segmentation it already made. The mixed-mode route's single-mode fallback chooses the writer by the mode, because the FNC1 writer applies the `%` rule and, without FNC1, would write a literal `%` twice under a count that holds it once.

## Pipeline

### 1. Validate the matrix request

Every entry point (`Create`, `CreateStructuredAppend`, `TryGetRequiredBufferSize`) rejects these before it plans the content:

- an undefined ECC level.
- an `EciMode` other than `Default`, `Iso8859_1` and `Utf8`.
- `Iso8859_1` asked for over text with a char above U+00FF, the one check that reads the content.
- for bytes, the options only text uses and an assignment outside 0 to 999999.
- quiet-zone sizes outside 0 to 10,000, the bound Micro QR and rMQR use. The `QRCodeData` restore constructors apply it too.

Errors come in the order the other two symbologies report them: quiet zone, segmentation, ECI (rMQR's place for it, since Micro QR has none), ECC level, then whether the content fits. A version range is validated when it is constructed. At 10,000 the largest side squared still fits `int`, so the size arithmetic needs no overflow check. The span overload also rejects buffers smaller than the matrix.

### 2. Analyze text and choose mode / ECI

Empty input is a zero-length Byte segment, because the standard defines no empty-data mode and Byte mode is the least surprising representation.

With `EciMode.Default`, Byte mode picks its character encoding as follows:

| Input | Effective ECI | Header |
|---|---|---|
| ASCII only | Default | none |
| Contains non-ASCII, but every character is in U+0000..U+00FF | ISO-8859-1 | ECI 3 |
| Any character above U+00FF | UTF-8 | ECI 26 |

An explicitly requested non-default ECI is emitted before the data-mode indicator in every mode. An explicit ECI is a caller constraint. `Iso8859_1` is accepted only for text in U+0000..U+00FF and refused otherwise.

### 3. Select the version

Automatic selection takes the smallest version that holds the stream, headers included, and fails instead of truncating when none does. The terminator shrinks to the capacity left, so the fit does not reserve its four bits. The character-count indicator widens at versions 10 and 27, so the versions fall into three bands (1–9, 10–26, 27–40) with one set of widths each.

Byte-mode capacity counts encoded bytes, not UTF-16 `char`s, since `text.Length` would under-size every non-ASCII payload. A UTF-8 BOM adds three bytes to both the capacity and the Byte-mode character count. Left out of the count, it leaves the declared count three bytes short, and some readers reject the symbol.

#### Version ranges

`QRCodeGeneratorOptions.Version` is a `QRVersionRange`, and the scan runs over `[Min, Max]`. A pinned version is the degenerate `Exactly(n)` case, so one concept replaces a requested version and a range that could contradict each other. Both bounds are inclusive and validated when the range is constructed, which is why this is a domain type and not C#'s `..`, whose exclusive end would make `1..40` mean 1 through 39.

- `Exactly(n)` reports content that does not fit version n as `false` from `TryGetRequiredBufferSize`, or as an `ArgumentException` from `Create`.
- Sizing reports the version the range resolves to, as Micro QR and rMQR do.
- The default `QRVersionRange.Any` costs nothing extra. A constrained range or an ECC boost writes the symbol from the analysis that resolved the version and level, so the resolution and the stream cannot describe two different encodings.
- The scan does not rely on the fit being monotone in the version. A wider character-count indicator makes a larger version cost more header bits, so monotonicity is not obvious, though a test confirms it.

#### ECC boost

`QRCodeGeneratorOptions.BoostEccLevel` treats the requested ECC level as a minimum. The version is chosen for that level, then the level is raised while the next level still fits that version. So boosting never grows the symbol and turns padding into error-correction capacity. It is mainly for symbols with an icon overlay, whose spare capacity absorbs the covered modules.

- The boost is off by default. A raised level rewrites the format information and can change the winning mask, so a default boost would silently change every existing symbol, its golden pixels and its playground permalinks.
- Sizing ignores the flag, since the buffer size depends only on the version and the quiet zone.
- The error contract is unchanged. Content that fits no version in the range fails with the same exception and message as without the boost.
- The boost is Standard QR only. Micro QR ties its legal levels to the version (M1 has none, only M4 offers Q), so a boost there would interact with version selection instead of following it. rMQR has a single M→H step. Either can adopt the same contract later.

#### Mixed-mode segmentation

`QRSegmentation.Optimal`, the default, splits the content into the Numeric, Alphanumeric and Byte runs of minimal total bit cost for a candidate version, and fits the version to that cost. `QRSegmentation.Single` keeps one run in one mode.

In a single segment, a mixed payload pays the content's mode for every character. A URL prefix followed by a long numeric identifier is all Byte, so the digits cost 8 bits each instead of 3⅓. Splitting the digits off routinely makes the symbol a version or more smaller (`https://example.com/item?id=` + 30 digits is version 4-M as one Byte run and 3-M split).

A plan is emitted only when it fits a smaller version than the single-mode stream or makes the data fit the requested range. Otherwise the single-mode stream is emitted byte for byte. When no single mode fits, `Optimal` accepts input `Single` rejects. It throws only when a mixed plan fails too, and then throws the single-mode path's exception for each constraint shape, so turning segmentation on cannot reclassify an error.

The optimum is exact. Numeric packs 3 digits into 10 bits and Alphanumeric 2 characters into 11, so the program carries the packing remainder instead of rounding to a per-character average. The program is `ModeSegmenter`, shared with the rMQR and Micro QR planners, which pass their header widths and mode availability as parameters, so the cost models (UTF-8 surrogate rules included) cannot drift apart. It is checked against an independent exhaustive search over mode assignments, and its Kanji form against an independent eight-state reference.

The scan needs no bound beyond the single-mode fit, which caps it, because the optimal cost is constant within each version band and is computed at most once per band. rMQR's bounding serves its many width triples across a strategy-ordered ranking ([rMQR Encoder](rmqr-encoder.md#mixed-mode-segmentation)) and is not to be ported here by reflex. Only the trivial bound (`ModeSegmenter.CheapestSixths`) is shared, so content no split can shrink skips the cost run.

Every plan is built from the table the accepting run left behind, without running the program again, except a Kanji-eligible text's UTF-8 plan. A text the scan prices without splitting pays for a table it never walks, which is accepted because the texts that split are the ones the option is for.

All-Numeric content skips planning, since no mode prices a digit below Numeric. The skip is one named predicate (`QRSegmentPlanner.CanPlanBeatSingleMode`) that the version scan, the Structured Append chunk cost and the per-symbol writer all ask, because a caller with a wrong answer emits a different stream. The built plan is re-costed from the byte counts the encoder will emit and rejected if the two disagree, because the bit-stream writers store without per-flush bounds checks.

The BOM is a stream-level prefix that a split would move into the middle of the decoded text, so `Utf8Bom` keeps the single-mode stream whenever a BOM would be written. Content whose single mode is Numeric or Alphanumeric carries no BOM and still splits. The other options compose with the plan:

- A version range narrows the scan. A pinned version that only a mixed plan fits succeeds where `Single` throws.
- ECC boost keeps the version and raises the level while any stream Optimal writes at that version fits the next one, so the boosted symbol is the one Optimal writes with the version pinned at the raised level. Where the single-mode stream stops short, a plan can carry the level further. Where a Kanji plan stops, the smaller UTF-8 plan of the same text can too, since the version scan takes the Kanji plan wherever it fits. Each level is checked against the exact bit count of the stream that would be written.
- A pinned mask applies at the matrix stage, independently of the plan.
- An undefined segmentation value reports the same `segmentation` parameter name on the generators and the builder.

A plan is only as good as the decode it produces, so cost optimality is constrained by the decoder's per-segment charset rules.

Plans the byte-segment decoder would misread are never built. The shared byte-segment decoder consumes a leading EF BB BF in every segment without an explicit ISO-8859-1 declaration, even behind an explicit UTF-8 ECI. So under UTF-8 no Byte run opens at a U+FEFF past the first character, or the character would be dropped on decode. The optimum is the cheapest safe plan, and every text still has one, its single Byte run. The first character is exempt because the single-mode stream loses the mark the same way. All three planners share the rule.

Micro QR has no ECI to pin a charset. Its planner also rejects plans with a non-ASCII Latin-1 Byte run that its decoder's unspecified-charset guess (`SegmentDecoders.ResolvesToIso8859_1WhenUnspecified`) would read as UTF-8 or Shift_JIS once isolated from its neighbours. A whole text the guess would misread goes out as UTF-8. Standard QR and rMQR declare ISO-8859-1 with ECI 3 wherever they write a byte past ASCII, so the guess never sees their output. Bytes input skips both checks, because the bytes are written as given.

A plan has one ECI prefix, ahead of the first run, because a decoder carries the declared charset across the following runs. Its bits are part of the cost the version scan compares.

A text whose every character has a Kanji cell is one Kanji run under both segmentations, since no character fits another mode more cheaply and Byte would need an ECI header ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)). A Kanji-eligible text containing ASCII has two plans under `Optimal`, and the scan takes the first version either holds, preferring the Kanji plan where both do.

- The Kanji plan puts Kanji runs beside Numeric, Alphanumeric and Byte runs for the ASCII, with no ECI header. It comes from an eighth state in a program of its own, not a flag on the seven-state loops, so every ineligible text runs the program it ran before.
- The UTF-8 plan still competes, because a Kanji plan pays a header wherever a character with a cell meets ASCII. Interleaved kanji and digits (「1日」×20 then 60 digits) are a version smaller as one UTF-8 Byte run with the digits split off.

Speed is where a Kanji plan misses its target, "no slower than the same text with UTF-8 asked for". Where its UTF-8 twin plans nothing, a Kanji plan does more work, most visibly on small symbols. That is accepted, because Kanji mode is written only on request and a caller who asks gets the smaller symbol. Standard QR and Micro QR price a Kanji plan with its program at the selected version's widths before they accept it, so the build reads that run's table instead of running the program again.

### 8. Evaluate all eight masks

The encoder scores every mask pattern by the four ISO/IEC 18004 penalty rules and picks the lowest score, the lower mask index on a tie. Each candidate is scored as the final symbol will appear, with its format bits and, from version 7, its version bits in place. The format modules take part in every penalty rule, and a data-only score can pick a different winner. Parity tests compare each tier's scores with straightforward formulas, because a test that compares chosen patterns does not test a scorer.

A mask pinned by `QRCodeGeneratorOptions.MaskPattern` (0-7, `null` = automatic) skips the evaluation. Any pattern gives a legal symbol, since the specification only recommends the best scorer, so pinning serves byte-exact reproduction of symbols produced elsewhere (the decoder reports the pattern in `QRCodeDecodeInfo.MaskPattern`) and testing decoders against all eight patterns. Invalid values are rejected when the option is set. Micro QR offers the same option over its four patterns, with an unrelated numbering. rMQR has a single fixed mask.

### 9. Write format / version information and expose output

With a quiet zone, span output builds the core at the start of the destination and moves it row by row into its centered window, the last row first, clearing only the margins. No buffer is rented. The netstandard2.0 build copies a pooled core into the cleared destination instead, because on .NET Framework 4.8, which runs it, the move in place measured slower.

The encoder produces a module matrix, not an image. Color, pixels per module, shapes, gradients, icons, PNG/SVG encoding and other presentation concerns belong to `SymbolRenderer` / `QRCodeImageBuilder`.

---

## Why

- One canonical binary pipeline serves text and bytes inputs, object and span outputs, and all rendering APIs.
- Central Standard QR tables, not duplicated conditionals, supply capacity, block grouping, alignment centers and remainder counts.
- Encoder and decoder agree by construction. They share, or test in both directions, function-module layout, format generation and block conventions.
- Validation is independent. ZXing decodes generated symbols, and the in-process decoder adds all-version round trips and error injection.
- Optimizations change representations, not algorithms, and parity tests against simple reference implementations guard every kernel.
- Output is deterministic. Version scan order, block order, interleaving order and mask tie-breaking are fixed. The remainder bits are cleared explicitly, because stack and pooled buffers are not guaranteed zeroed and an untouched tail would make the matrix depend on prior memory contents.

---

## Decisions

- `QRSegmentation.Optimal` is the default. Its cost is close to the single-mode encode's on the benchmark labels, and it changes the stream only when it lowers the version. `Single` remains for the single-segment streams of earlier releases.
- Kanji mode is written only on request (`AllowKanji`), because an Android phone's own scanners read no Kanji mode, so default output stays UTF-8 Byte mode for such text. The Shift_JIS table is generated, not taken from `System.Text.Encoding.CodePages`, so no dependency is added. [When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written) gives the rule and why it is not wider.
- ASCII omits ECI by default, minimizing overhead and maximizing compatibility, while automatic selection declares Latin-1 and wider Unicode explicitly.
- A pinned `QRCodeGeneratorOptions.Version` bypasses minimum-fit selection instead of acting as a lower bound, for fixed-size applications.
- The chosen mask is part of the output, so selection is never shortened. Every tier scores all eight candidates by the standard's four rules. An early abort may only drop a candidate whose partial score already exceeds the best total, which cannot change the winner.
- Structured Append is one method. It has no explicit-count overload, no set sizing API and no combine helper. The first two can come in a minor release on request. A combine helper would fix an irreversible reassembly policy (a missing symbol, a duplicate, a parity mismatch), and the rules on `QRStructuredAppend` are all a caller needs.
- A set of one is never written, because its header costs 20 bits and tells a reader nothing. The decoder still accepts one.
- Stack buffers stay zero-initialized, and the encoder uses no `[SkipLocalsInit]`. Skipping the zeroing saves time only on small symbols. Under the memory safety rules C# 15 starts in preview, a `stackalloc` without an initializer in such a member is an unsafe operation, and in an encoder a read before a write would not fail but put stale stack bytes into a symbol that leaves the process. The zeroing's cost is cut instead by allocating less (see Lessons Learned, Performance).
- FNC1 is an option on the same `Create`, and the content is the text a reader returns, so a decoded symbol re-encodes from its decode info. Some writers put FNC1 before ECI, and the decoder reads both orders. The GS1 rule against ECI, Structured Append and Kanji mode in a GS1 QR Code belongs to the GS1 layer ([GS1 data](qrcode-gs1-data.md)), because second position has no such limit.
- Bytes take the text pipeline, widened one to a char under a charset of their own that carries the assignment or none. Every writer already writes such a char as its byte, so no second stream writer, planner or set planner has to be kept in step with the first. A declared assignment rides as an `EciMode` value no caller can pass. The header and the byte form compare a charset only with `Default` and `Utf8`, so such a value is written with its header and its bytes as they are.
- The assignment is a parameter of the bytes calls, not an option. It describes the bytes rather than how to encode them, so it cannot be given to a text call. `null` means no header, so ECI 0 needs no sentinel.
- Bytes carry no ECI header by default. A binary payload is expected to carry none, and a reader that does not know an assignment such as 899 refuses the symbol, as this library's text decoder does.
- The options only text uses are refused rather than ignored, so a caller cannot believe a setting applied that was not. Kanji mode for Shift_JIS bytes waits for a request, because Byte mode already writes those bytes exactly and the encoder cannot check that bytes are Shift_JIS.
- The parity follows the bytes, so a Kanji set of Japanese text carries the XOR of its Shift_JIS bytes, not UTF-8 ones. A pinned parity for Japanese input therefore depends on `AllowKanji`.

---

## Lessons Learned

### Capacity and text encoding

- ECI overhead can change the version and the mask. Twelve header bits can cross a version boundary, and otherwise still shift every later bit.
- A branch test whose fixture cannot reach the branch asserts nothing. Boost and threshold tests assert the exact resulting level, on a fixture whose arithmetic the test comment works out.
- `Encoding.Latin1` replaces by best fit ('ž' as 'z'), which writes another text than the caller's and breaks the Structured Append parity. So a forced ISO-8859-1 over text it cannot hold is refused.

### Matrix construction

- Function areas need one shared source of truth. Placement, data walking, masking and decoding depend on the same blocked-module geometry, and rebuilding it separately invites one-module drift. So the decoder reads the encoder's cached per-version mask.
- An argument checked where it is first used is checked only on the routes that use it. So the ECC level, the quiet zone's upper bound and the ECI are checked at every entry.
- The vector bit expansion's ARM64 alignment is only a performance hint, so an unaligned buffer or a moving GC does not change the result.

### Performance

- Mask selection is most of a Standard QR encode, so encoder speed work starts there.
- Bit-packing is the decisive mask optimization. Running eight byte-domain candidates in parallel still pays the byte-domain cost, and bit-packing also beats ending a score early.
- An early abort is kept only where its test costs less than it skips. A score checkpoint after the transposed pass alone almost never fired because half the score is left there, so the checkpoint sits before the last finder windows. The AVX2 tiers check once, not per row.
- The candidates are scored in the order 0 to 7, because mask totals sit too close together for an order by how often a pattern wins to matter.
- A carry-save adder for the popcounts is not built, because it would recover only part of what even a free popcount saves. A bit-sliced scorer is not built either, since packed rows already hold 64 module and pattern pairs a word. Full per-pattern tables cost eight times the memory of the periodic templates for a small gain.
- A per-module mask predicate costs more than the whole eight-pattern selection it skips, so a pinned mask uses the packed templates.
- On .NET Framework, rows as `Row192` in a `Span` are several times slower than plain words (24-byte results through the stack, the portable span's indexer), so rows are plain words. netstandard2.0's UTF-8 count and the netstandard builds' transcode read through refs for the same reason.
- A method compiled fully optimized at its first call can be slower than its Tier1 code. `ScoreColumnWords` is left to tiered compilation, and its callers keep `AggressiveOptimization` for a fresh process's first encodes.
- Strided byte scatter is bound by store issue, so wider stores per placement row do not help.
- A Reed-Solomon remainder is serial per block, not per symbol, so a group's blocks, which share their length and generator, run side by side (`EccBinaryEncoder.CalculateECCBlocks`). One block a vector lane is not used, because copying the blocks' bytes into lanes costs more than the lanes save. One-block symbols take an inlined path before the group dispatch, so they pay nothing for it.
- On small symbols the zeroing of stack buffers is a visible cost. The single-word AVX2 mask tier sizes its buffers to the symbol class, since a size taken at run time measured slower than a constant one.
- A vector step has to win on each build. x64 with AVX2 keeps the SSSE3 Numeric writer, because 24 digits a step ran no faster. WebAssembly keeps the portable Numeric writer, because its SIMD step was slower interpreted and one flag gates the AOT and interpreted builds. An intrinsic can keep a method interpreted on WebAssembly, which the output never shows. `PackedSimd.AnyTrue` does, and `PackedSimd.Bitmask` compiles.
- A load wider than what it uses is kept inside its input by its loop bound alone, which no output test can see. The writer tests put runs where readable memory ends, against a protected page.
- The quiet zone's gaps are cleared by one or two stores as each row moves. A clear by call after all the rows had moved cost more than the rented buffer it replaced ([qrcode-symbologies.md](qrcode-symbologies.md#lessons-learned)). A strided placer that writes the window directly is not used, because it is slower from version 6 down.
- A transcode allocates nothing on any build only if each build's form is checked, so `NetStandardBuildParityTest` holds each netstandard build to no allocation. `CharacterSets` transcodes without renting, because a pooled array is free only while it is the only one of its size out.
- `Encoding.UTF8` allocates in each call that meets a lone surrogate. So the net10.0 and netstandard2.1 builds count through an encoding whose fallback gives each call the thread's own buffer. A thread's first lone surrogate allocates once and nothing after. The count goes through the runtime's encoding, since a prescan or a count by transcoding costs several times as much.
- A benchmark that passes a constant where the caller passes a variable can time another program. A comparison over a few short payloads says nothing about large symbols, so `SimpleCorpusEncode` times a corpus by version range. On 32-bit x86 the AVX2 tier for versions 1-11 runs at a speed the stack placement decides, so an A/B there compares runs with the stack shifted by a few bytes.

### Structured Append

- A fast path that must agree with a definition keeps the definition beside it. A slip that costs only optimality passes every round-trip test, so the planner is tested against a walk that prices one character at a time, and no bound may refuse a count the walk reaches.
- Vector lanes win when a lane is a whole independent instance. A vector form of one program's step loses, because its broadcast and horizontal minimum lengthen the serial chain.
- A change whose point is that the output does not move needs a mutant showing that it would. A guard added later can empty an earlier test without failing it, so a rule's mutant is re-run whenever code ahead of the rule changes.
- A set's version is the smallest that holds its count of symbols, and a balanced split at L leaves no room for M. So a boost test on a set pins a version that leaves room.

### Kanji

- A comparison is benchmarked where it loses too. Arms where the Kanji set always wins hide the cost of planning one in full before it loses on interleaved text.
- A reference for a table-driven computation reaches every range of the table, Shift_JIS's second range included. A parity test needs a text not repeated an even number of times, which XORs to 0 in both charsets.

### FNC1 encode

- `Optimal` writes no split at a version the single-mode stream already fits, which hides the split the first example of 6.4.8 shows. At level L both streams fit version 2, so the example reproduces at level M, where only the split fits.
- A throw helper that recomputes a fit to choose the exception recomputes the fit the route used, the indicator's bits included.
- A field narrower than the value it stores refuses what it cannot hold rather than masking it.
- An option that forks a route is proven off as well as on, on every route that reaches the fork.
- The FNC1 program keeps its states in locals, because a program relaxed through arrays pays for its memory traffic. Rewrites that shortened the dependency chain of the table-writing loop lost to its spills.

### Bytes input

- The interop oracle reads the bytes calls' symbols as raw bytes and the declared assignment or none. It reads no empty payload from any writer.
- A premise worded "only" needs the grep of every comparison. The analyzer compares a charset too, and a Structured Append chunk analysed under the set's charset with `BoostEccLevel` reaches it.
- A test of a refusal needs content the refusal applies to. The decoder's guess reads a lone 0xFF run as ISO-8859-1, so Micro QR's planner never refuses it, while `C3 A9` and `C4 D6 DC` are runs it refuses.
- An untyped empty argument with options is not ambiguous on Standard QR and rMQR, where the text overload is the closer fit. Micro QR's bytes overloads have no assignment, so its call with options needs the priority attribute.

---

## Validation

Every stage and every tier is checked against a simple reference:

- the bit stream against the definition, at every bit alignment.
- capacity at exact-fit and one-over boundaries.
- ECC, interleaving and placement against naive references.
- mask scores against the textbook score.

Generated symbols are read by ZXing and by the in-process decoder at every version and ECC level. Each performance change hashes the public API's output before and after, across inputs, options and symbologies, with and without hardware intrinsics. That harness is not committed.

When the optimized implementation and a reference disagree, the simple reference and the external decoder are the specification oracle. Performance code must not define behavior.
