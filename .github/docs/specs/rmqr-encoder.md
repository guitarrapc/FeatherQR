# rMQR Encoder

This is the design record for the rMQR Code (ISO/IEC 23941) encoder, `RmQRCodeGenerator`: its behaviour, symbol parameters, pipeline rationale and decisions. The [spec-to-code map](rmqr-spec-map.md) indexes the normative details and their implementation. The decoder has its own record, [rMQR Decoder](rmqr-decoder.md).

Every parameter below is verified against external oracle symbols and pinned by tests ([Verification record](#verification-record)).

---

## What

`RmQRCodeGenerator` converts text into an rMQR module matrix through the ISO/IEC 23941 encoding pipeline:

```
Text
  -> mode analysis
  -> version fit (exact version, or fit strategy within an optional height constraint)
  -> data bit stream and padding
  -> Reed-Solomon ECC per block
  -> data / ECC interleaving
  -> function-pattern and data placement
  -> fixed data mask
  -> format information (two copies)
  -> RmQRCodeData or byte-per-module matrix
```

### Public entry points

The names and overload sets match the `MicroQR*` family member for member, adding only the rectangular geometry and the fit options ([qrcode-symbologies.md](qrcode-symbologies.md#public-api-direction)). Any deviation from this shape changes this record first.

Options travel in `RmQRCodeGeneratorOptions`, not a parameter list. In a parameter list a new option keeps source compatibility only at the end, so it either breaks the parameter order or moves into method names.

```csharp
public enum RmQREccLevel { M = 0, H = 1 }            // own domain like MicroQREccLevel, value = the ECC bit in the format information
public enum RmQRVersion  { R7x43 = 1, R7x59, R7x77, R7x99, R7x139, R9x43, …, R17x139 = 32 }   // height-major, value = version index + 1 = libzint version number
public enum RmQRFitStrategy { MinimizeArea = 0, MinimizeWidth = 1, MinimizeHeight = 2 }
public enum RmQRHeight { H7 = 7, H9 = 9, H11 = 11, H13 = 13, H15 = 15, H17 = 17 }
public enum RmQRSegmentation { Optimal = 0, Single = 1 }   // the mixed-mode split with the fewest bits, or one segment in one mode

public record struct RmQRCodeGeneratorOptions
{
    static RmQRCodeGeneratorOptions Default { get; }        // == default
    EciMode EciMode { get; set; }                           // Default. Only Default, Iso8859_1 and Utf8 are accepted
    RmQRVersion? Version { get; set; }                      // null = fit automatically
    RmQRFitStrategy FitStrategy { get; set; }               // MinimizeArea
    RmQRHeight? Height { get; set; }                        // null = every height
    int QuietZoneSize { get; set; }                         // 2 (ISO/IEC 23941)
    RmQRSegmentation Segmentation { get; set; }             // Optimal
    Fnc1Mode Fnc1 { get; set; }                             // None
    bool AllowKanji { get; set; }                           // false
}
```

`Create` returns an `RmQRCodeData`, which holds the core bit-packed and whose `Width`, `Height` and indexer include the quiet zone. Its "QRX" serialization is in the [spec-to-code map](rmqr-spec-map.md). `Create` into a `Span<byte>` writes one byte per module, row-major with the quiet zone, and returns the bytes written. `TryGetRequiredBufferSize` reports the buffer size, the width and height with the quiet zone, and the version. Each entry point takes text, or bytes with an optional ECI assignment.

Bytes follow Standard QR's rules ([Bytes input](standardqr-encoder.md#bytes-input)), with the assignment written as a designator of one to three codewords. An `EciMode` other than `Default`, `AllowKanji` and an FNC1 mode are refused.

`Version` and `Height` may be given together only when they agree. Otherwise the call throws `ArgumentException`. `FitStrategy` is ignored when `Version` is given.

`default(RmQRCodeGeneratorOptions)` must be the complete default configuration, because every call without options sends it. So `QuietZoneSize`, the one member whose default is not zero, stores its offset from 2. Writing 2 explicitly then equals omitting it under the generated equality.

The options have no version range, unlike Standard QR and Micro QR. Their versions are totally ordered by capacity, so "at least" and "at most" mean something. rMQR's 32 are not (R7x43, R9x43 and R7x59 have no min/max relation), so `FitStrategy` and `Height` constrain the fit instead. Any bound added later would be a width in modules, not a version range.

### Reporting "does not fit" without an exception

`TryGetRequiredBufferSize` is the only way to ask a symbol's size. It returns `false` only when the content does not fit. Argument errors throw with the same type, message and precedence as the `Create` overloads.

The method promises only that no length-related exception follows. Sizing and encode share one selection path, so the reported version is the encoded one, the encode fills the reported buffer exactly, and `false` implies the encode throws. Passing the returned `Version` back skips the fit on the next `Create`, but a too-small destination still throws.

There is no throwing twin. A `Get` paired with a `Try` copies `Parse` / `TryParse`, the precedent for parsing. Where the BCL sizes or formats into a caller's buffer, as `Utf8Formatter.TryFormat` does, the API is `Try`-first and usually has no throwing twin. A twin would also steer a hurried caller to the shorter name, which behaves worse.

It is a `Try`, not a dedicated exception type, because rMQR holds only 5 to 150 Byte-mode characters. An overflow of user content is an ordinary outcome, and a .NET exception costs one to two orders of magnitude more than the encode. A dedicated exception type would only narrow the `catch`, not remove the throw.

Argument errors still throw, as in the BCL's configurable `Try` overloads such as `int.TryParse(s, NumberStyles, ...)`, which reserve `false` for failing input. If an invalid ECC level returned `false`, the caller would report "content too long" for content that is not. Declaring `EciMode.Iso8859_1` for non-Latin-1 content throws for the same reason, since it is a broken promise about the text, not a capacity outcome.

### Supported

| Area | Coverage |
|---|---|
| Symbology | rMQR |
| Versions | All 32 (R7x43 … R17x139) |
| ECC levels | M, H |
| Data modes | Numeric, Alphanumeric, Byte (ECI 3 for ISO-8859-1, ECI 26 for UTF-8, no ECI for ASCII), and Kanji on request (`AllowKanji`, no ECI header) |
| Bytes input | Written as they are, with no ECI header or under the assignment the caller names, 0 to 999999 |
| Segmentation | The minimal-bit mixed-mode split by default (`RmQRSegmentation.Optimal`), or one segment in a single mode (`RmQRSegmentation.Single`) |
| FNC1 | First position (`101`) for GS1 data and second position (`110` and an application indicator) for an industry format registered with AIM, through `RmQRCodeGeneratorOptions.Fnc1` ([FNC1](#fnc1)) |
| Version selection | Exact version, or automatic fit by strategy, optionally within a fixed height |
| Quiet zone | Configurable non-negative size, default 2 (the ISO/IEC 23941 quiet zone) |
| Output | Bit-packed `RmQRCodeData` or byte-per-module `Span<byte>` |

### Not implemented

- Kanji beside an ECI header. Kanji mode is written only when the library chooses the charset ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)).
- Structured Append, which rMQR does not define.

### Symbol parameters (verified)

The version index is height-major (all widths of height 7, then of height 9, and so on) and is the 5-bit value stored in the format information. The alignment columns are the 0-based columns of the vertical timing patterns, each with a 3×3 alignment pattern at its top and bottom edge. Data codewords are split across blocks whose sizes differ by at most one, smaller blocks first. Every block has the same number of ECC codewords.

| Index | Version | Modules | Alignment columns | Total codewords | M: data / blocks / ECC per block | H: data / blocks / ECC per block | Count indicator bits N / A / B |
|---|---|---|---|---|---|---|---|
| 0 | R7x43 | 7 x 43 | 21 | 13 | 6 / 1 / 7 | 3 / 1 / 10 | 4 / 3 / 3 |
| 1 | R7x59 | 7 x 59 | 19, 39 | 21 | 12 / 1 / 9 | 7 / 1 / 14 | 5 / 5 / 4 |
| 2 | R7x77 | 7 x 77 | 25, 51 | 32 | 20 / 1 / 12 | 10 / 1 / 22 | 6 / 5 / 5 |
| 3 | R7x99 | 7 x 99 | 23, 49, 75 | 44 | 28 / 1 / 16 | 14 / 1 / 30 | 7 / 6 / 5 |
| 4 | R7x139 | 7 x 139 | 27, 55, 83, 111 | 68 | 44 / 1 / 24 | 24 / 2 / 22 | 7 / 6 / 6 |
| 5 | R9x43 | 9 x 43 | 21 | 21 | 12 / 1 / 9 | 7 / 1 / 14 | 5 / 5 / 4 |
| 6 | R9x59 | 9 x 59 | 19, 39 | 33 | 21 / 1 / 12 | 11 / 1 / 22 | 6 / 5 / 5 |
| 7 | R9x77 | 9 x 77 | 25, 51 | 49 | 31 / 1 / 18 | 17 / 2 / 16 | 7 / 6 / 5 |
| 8 | R9x99 | 9 x 99 | 23, 49, 75 | 66 | 42 / 1 / 24 | 22 / 2 / 22 | 7 / 6 / 6 |
| 9 | R9x139 | 9 x 139 | 27, 55, 83, 111 | 99 | 63 / 2 / 18 | 33 / 3 / 22 | 8 / 7 / 6 |
| 10 | R11x27 | 11 x 27 | - | 15 | 7 / 1 / 8 | 5 / 1 / 10 | 4 / 4 / 3 |
| 11 | R11x43 | 11 x 43 | 21 | 31 | 19 / 1 / 12 | 11 / 1 / 20 | 6 / 5 / 5 |
| 12 | R11x59 | 11 x 59 | 19, 39 | 47 | 31 / 1 / 16 | 15 / 2 / 16 | 7 / 6 / 5 |
| 13 | R11x77 | 11 x 77 | 25, 51 | 67 | 43 / 1 / 24 | 23 / 2 / 22 | 7 / 6 / 6 |
| 14 | R11x99 | 11 x 99 | 23, 49, 75 | 89 | 57 / 2 / 16 | 29 / 2 / 30 | 8 / 7 / 6 |
| 15 | R11x139 | 11 x 139 | 27, 55, 83, 111 | 132 | 84 / 2 / 24 | 42 / 3 / 30 | 8 / 7 / 7 |
| 16 | R13x27 | 13 x 27 | - | 21 | 12 / 1 / 9 | 7 / 1 / 14 | 5 / 5 / 4 |
| 17 | R13x43 | 13 x 43 | 21 | 41 | 27 / 1 / 14 | 13 / 1 / 28 | 6 / 6 / 5 |
| 18 | R13x59 | 13 x 59 | 19, 39 | 60 | 38 / 1 / 22 | 20 / 2 / 20 | 7 / 6 / 6 |
| 19 | R13x77 | 13 x 77 | 25, 51 | 85 | 53 / 2 / 16 | 29 / 2 / 28 | 7 / 7 / 6 |
| 20 | R13x99 | 13 x 99 | 23, 49, 75 | 113 | 73 / 2 / 20 | 35 / 3 / 26 | 8 / 7 / 7 |
| 21 | R13x139 | 13 x 139 | 27, 55, 83, 111 | 166 | 106 / 3 / 20 | 54 / 4 / 28 | 8 / 8 / 7 |
| 22 | R15x43 | 15 x 43 | 21 | 51 | 33 / 1 / 18 | 15 / 2 / 18 | 7 / 6 / 6 |
| 23 | R15x59 | 15 x 59 | 19, 39 | 74 | 48 / 1 / 26 | 26 / 2 / 24 | 7 / 7 / 6 |
| 24 | R15x77 | 15 x 77 | 25, 51 | 103 | 67 / 2 / 18 | 31 / 3 / 24 | 8 / 7 / 7 |
| 25 | R15x99 | 15 x 99 | 23, 49, 75 | 136 | 88 / 2 / 24 | 48 / 4 / 22 | 8 / 7 / 7 |
| 26 | R15x139 | 15 x 139 | 27, 55, 83, 111 | 199 | 127 / 3 / 24 | 69 / 5 / 26 | 9 / 8 / 7 |
| 27 | R17x43 | 17 x 43 | 21 | 61 | 39 / 1 / 22 | 21 / 2 / 20 | 7 / 6 / 6 |
| 28 | R17x59 | 17 x 59 | 19, 39 | 88 | 56 / 2 / 16 | 28 / 2 / 30 | 8 / 7 / 6 |
| 29 | R17x77 | 17 x 77 | 25, 51 | 122 | 78 / 2 / 22 | 38 / 3 / 28 | 8 / 7 / 7 |
| 30 | R17x99 | 17 x 99 | 23, 49, 75 | 160 | 100 / 3 / 20 | 56 / 4 / 26 | 8 / 8 / 7 |
| 31 | R17x139 | 17 x 139 | 27, 55, 83, 111 | 232 | 152 / 4 / 20 | 76 / 6 / 26 | 9 / 8 / 8 |

The table omits the Kanji count indicator widths (2 to 7, monotone, below the Byte widths), which `RmQRConstants.GetKanjiCountIndicatorLength` holds. They follow from Table 3's narrowest-field rule ([Verification record](#verification-record)), and qrtool fixtures that this library's symbols equal module for module cover every width. The Kanji capacities are checked against the English Wikipedia transcription of ISO/IEC 23941 Tables 3 and 7, whose R11x77-M row is corrupt, because its Numeric, Alphanumeric and Byte cells are R11x59-H's.

Data capacity in characters (Numeric / Alphanumeric / Byte), single segment, no ECI header:

| Version | M: Numeric / Alphanumeric / Byte | H: Numeric / Alphanumeric / Byte |
|---|---|---|
| R7x43 | 12 / 7 / 5 | 5 / 3 / 2 |
| R7x59 | 26 / 16 / 11 | 14 / 8 / 6 |
| R7x77 | 45 / 27 / 19 | 21 / 13 / 9 |
| R7x99 | 64 / 39 / 27 | 30 / 18 / 13 |
| R7x139 | 102 / 62 / 42 | 54 / 33 / 22 |
| R9x43 | 26 / 16 / 11 | 14 / 8 / 6 |
| R9x59 | 47 / 29 / 20 | 23 / 14 / 10 |
| R9x77 | 71 / 43 / 30 | 37 / 23 / 16 |
| R9x99 | 97 / 59 / 40 | 49 / 30 / 20 |
| R9x139 | 147 / 89 / 61 | 75 / 46 / 31 |
| R11x27 | 14 / 8 / 6 | 9 / 6 / 4 |
| R11x43 | 42 / 26 / 18 | 23 / 14 / 10 |
| R11x59 | 71 / 43 / 30 | 33 / 20 / 14 |
| R11x77 | 100 / 60 / 41 | 52 / 31 / 21 |
| R11x99 | 133 / 81 / 55 | 66 / 40 / 27 |
| R11x139 | 198 / 120 / 82 | 97 / 59 / 40 |
| R13x27 | 26 / 16 / 11 | 14 / 8 / 6 |
| R13x43 | 62 / 37 / 26 | 28 / 17 / 12 |
| R13x59 | 88 / 53 / 36 | 45 / 27 / 18 |
| R13x77 | 124 / 75 / 51 | 66 / 40 / 27 |
| R13x99 | 171 / 104 / 71 | 80 / 49 / 33 |
| R13x139 | 251 / 152 / 104 | 126 / 76 / 52 |
| R15x43 | 76 / 46 / 31 | 33 / 20 / 13 |
| R15x59 | 112 / 68 / 46 | 59 / 36 / 24 |
| R15x77 | 157 / 95 / 65 | 71 / 43 / 29 |
| R15x99 | 207 / 126 / 86 | 111 / 68 / 46 |
| R15x139 | 301 / 182 / 125 | 162 / 98 / 67 |
| R17x43 | 90 / 55 / 37 | 47 / 28 / 19 |
| R17x59 | 131 / 79 / 54 | 63 / 38 / 26 |
| R17x77 | 183 / 111 / 76 | 87 / 53 / 36 |
| R17x99 | 236 / 143 / 98 | 131 / 79 / 54 |
| R17x139 | 361 / 219 / 150 | 178 / 108 / 74 |

The pipeline also relies on these symbol facts, all verified ([Verification record](#verification-record)):

- A single data mask, `((row ⁄ 2) + (col ⁄ 3)) mod 2 = 0`, applied to the data modules.
- Format information: 6 data bits (the ECC bit, M = 0 / H = 1, above the 5-bit version index), BCH-extended to 18 bits, in two copies (finder side and sub-finder side), each with its own XOR mask.
- 3-bit mode indicators, the terminator `000`, and the pad codewords 0xEC / 0x11.
- Standard block interleaving.
- Two-column zigzag placement, starting at the column pair left of the right-edge timing column, upward first, right column first.
- A quiet zone of 2 modules.

### FNC1

ISO/IEC 23941 7.4.8 defines the two FNC1 modes as ISO/IEC 18004 6.4.8 does, with the 3-bit indicators `101` (first position, GS1 data) and `110` (second position, then the 8-bit application indicator). `RmQRCodeGeneratorOptions.Fnc1` writes either. The content, the `%` rule in Alphanumeric segments, the separator pairs that no segment can hold, and the GS1 layer's role ([GS1 data](qrcode-gs1-data.md)) are as in the Standard QR record ([FNC1](standardqr-encoder.md#fnc1)). rMQR has no Structured Append, so there is nothing to refuse.

The indicator costs 3 bits in first position and 11 in second, beside the 11-bit ECI prefix. The capacity tables the automatic fit reads have no FNC1 axis, so under FNC1 the fit prices each version in the strategy's order instead.

Under `Optimal` the FNC1 plan holds Numeric, Alphanumeric and Byte runs only. So a Kanji-eligible text with ASCII is planned over UTF-8, and an all-Kanji text under `AllowKanji` is one Kanji segment, as without FNC1.

FNC1 adds nothing to the route without it. The options struct holds the segmentation and the FNC1 mode in one field, so `Create` tells the default from every other configuration with the one compare it already made, and the others take the cold route.

## Pipeline

### 1. Validate the request

The generator rejects an unknown version, an unknown ECC level, a `Height` constraint combined with a `Version` of a different height, and a quiet zone outside 0 to 10,000. Span sizing and span output also reject dimensions that overflow `int`.

### 2. Analyze text

The shared `TextAnalyzer` chooses the mode and charset of the single-mode stream, which `Single` always writes. The default charset policy matches Standard QR: no ECI for ASCII, assignment 3 for ISO-8859-1 text, and UTF-8 with assignment 26 for other Unicode. An explicit `EciMode` can select ISO-8859-1 or UTF-8. Explicit ISO-8859-1 rejects input it cannot represent instead of narrowing it.

With `AllowKanji`, when the library chooses the charset, a text whose every character has an encoder cell becomes one Kanji segment with no ECI header. Bytes are analyzed the same way for their mode, and their charset is the assignment the caller names, or none.

### Mixed-mode segmentation

`RmQRSegmentation.Optimal`, the default, splits the content into the Numeric, Alphanumeric and Byte runs with the lowest total bit cost for a candidate version, and fits the version against that cost. The plan is the exact minimum for its version. `RmQRSegmentation.Single` keeps one run in one mode.

rMQR data capacities are small (5 Byte-mode characters at R7x43-M, 150 at R17x139-M), so the mode mix decides the symbol size far more often than in Standard QR. The common case is a URL followed by a numeric identifier. `https://example.com/p/1234567890123456` is R11x77 (847 modules) as one Byte run and R15x43 (645 modules) as Byte + Numeric.

These rules decide when a plan is written:

- Under the automatic fit, a single-mode fit, when one exists, caps the search. A plan is written only if a better-ranked version holds it. Otherwise the single-mode stream is written byte for byte.
- At a requested version, a plan is written only if the single-mode stream exceeds that version's capacity and the plan fits.
- When no single mode fits, the search runs to the end. This is the only case where `Optimal` accepts input that `Single` rejects, and here it is worth the most. A payload too large for both reports the same capacity error under both segmentations.
- Content that no plan can improve gets the single-mode fit, or its error, before any planning. This covers all-Numeric content (one run is provably optimal), all-Kanji content, empty content, and content at a requested version that the single-mode stream fits.
- Content longer than 361 characters, the most any rMQR symbol holds in any mode (Numeric at R17x139-M), is rejected before any planning. Since a mixed plan can encode content no single mode holds, this limit is a rejection rule, not only a cap on work.

Under `MinimizeArea` a better rank means fewer core modules. The quiet zone adds four modules to each dimension, so a flatter, wider symbol can have fewer core modules but a larger rendered grid. For example, 24 characters at ECC H go from R15x59 (885 core, 63×19 rendered) to R11x77 (847 core, 81×15 rendered), and a `TryGetRequiredBufferSize` computed under `Single` is too small. The fit strategy causes this, but segmentation exposes callers to it, so `RmQRSegmentation.Optimal`, the README and the migration notes document it.

Planning keeps small work tables on the stack and rents larger ones, and a rent can allocate if the pool has no suitable array. The more the split lowers the bit cost, the more candidate versions need pricing, so arbitrary user input trades some encode time per symbol for the chance of a smaller one.

Two lower bounds reject most candidates before the dynamic program runs. The trivial bound prices each character at the cheapest rate any mode could give it. A priced count indicator width triple bounds every version whose three widths are each at least as wide, because widening a count indicator only raises the price of the run that carries it. The 32 versions share 13 distinct count indicator width triples, and the trivial bound and the skip on a priced triple leave few to price. No upper bound accepts a candidate unpriced, since the build would then run the program again. So a floor run at the narrowest widths, with its plan re-priced at each candidate as a ceiling, is not used. The trivial bound cannot see that finely alternating content (`a7a7…`) never pays to split, because that needs the switch cost, which only the dynamic program models.

The cost model is `ModeSegmenter`, shared with the Standard QR and Micro QR planners so the cost models cannot drift apart. The version search and its bounds stay in `RmQRSegmentPlanner`, because they depend on rMQR's version space, not on the cost model. The written plan is re-costed from the byte counts the encoder will emit and rejected on disagreement, because the bit-stream writers store without a bounds check on each flush.

A plan has one ECI prefix, ahead of the first run, because an rMQR decoder applies the declared charset to all following runs. Its bits, 11 for text and up to 27 for bytes under an assignment, count in the cost the search compares.

The segmentation program never opens a Byte run at a mid-content U+FEFF, because the shared byte-segment decoder consumes a leading EF BB BF of every segment, even behind an explicit UTF-8 declaration. The run opens one character earlier and keeps the mark inside ([Standard QR Encoder](standardqr-encoder.md#mixed-mode-segmentation)).

A text whose every character has a Kanji cell is one Kanji run under both segmentations. No such character fits another mode more cheaply, and Byte would need an ECI header ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)).

Under `Optimal`, a Kanji-eligible text that contains ASCII has two plans ([Standard QR Encoder](standardqr-encoder.md#mixed-mode-segmentation) gives the rationale). The Kanji plan puts Kanji runs beside ASCII runs with no ECI header, and the UTF-8 plan is the one the text has without Kanji. The Kanji plan is taken where it fits, at each candidate ranked ahead of the single-mode fit and at a requested version the single-mode stream does not fit, and the UTF-8 plan otherwise. Each plan has the same two lower bounds, re-derived for the Kanji plan's fourth mode, and the two programs memoise in one store.

### 3. Fit the version

Required bits = optional ECI prefix (`111` + a designator of 8, 16 or 24 bits, so 11 bits for text's assignments 3 and 26) + 3 (data mode) + count indicator (per version, table above) + payload bits. The terminator may shrink to the remaining capacity, down to zero bits. Under `Optimal`, the required bits are the planned cost for the candidate version ([Mixed-mode segmentation](#mixed-mode-segmentation)).

- With `Version`, use it or fail with an actionable capacity error: the actual length, the applicable maximum in mode units, and the remedies (shorten the text, lower the ECC, choose a larger version, or use Standard QR).
- Otherwise the candidates are all 32 versions, or those of the constrained `Height`. Keep those whose data-codeword capacity holds the required bits and choose by `FitStrategy`:
  - `MinimizeArea`: fewest modules (height × width). A tie goes to the smaller height (the wider symbol).
  - `MinimizeWidth`: smallest width. A tie goes to the smaller height.
  - `MinimizeHeight`: smallest height. A tie goes to the smaller width.
- If no candidate fits, a capacity error states the maximum of the largest-capacity candidate in the set.

The automatic fit reads precomputed capacities in each strategy's best-first order, and a test holds it to the definitional scan above for every input.

### 4. Build the data codewords

The data codewords are written in this order:

- An optional ECI mode `111` plus the assignment's designator, one codeword up to 127, two up to 16383, three up to 999999.
- For each run, a 3-bit data-mode indicator, the count indicator and the payload bits. There is one run when the encoder writes the single-mode stream. Otherwise the planned runs follow in order.
- The terminator `000`, shortened at capacity.
- Zero bits up to a byte boundary.
- Alternating 0xEC / 0x11 pads up to the data-codeword count.

### 5. Reed-Solomon per block, 6. interleave

The data codewords are split into blocks as the table gives, and the shared `EccBinaryEncoder` computes each block's ECC. Interleaving follows Standard QR, with all data codewords column-wise across the blocks, then all ECC codewords. The remainder bits (free modules − 8 × total codewords, 0..7 per version) are light.

### 7. Place function patterns and data

The function modules are the finder (7×7 with separators), the sub-finder (5×5), the four edge timing patterns, the two corner patterns, the vertical timing columns with 3×3 alignment patterns at both ends, and both format regions. Data fills the rest in zigzag order. The coordinates are in the `RmQRModulePlacer` class remarks.

## Rendering

`RmQRCodeImageBuilder` derives from `SymbolImageBuilderBase<TSelf>`. Its text constructor takes the level and `RmQRCodeGeneratorOptions`, the arguments `RmQRCodeGenerator.Create` takes, so the version, fit strategy, height and quiet zone are the generator's. It has no icon overlay, because there is no ECC headroom for one. The finder shape option applies to rMQR's single finder.

Every rendering entry draws the symbol, quiet zone included, at a uniform module scale, centered in the target area or canvas (letterbox), under the [uniform-scale rule](qrcode-symbologies.md#data-model-direction) every symbology follows. rMQR adds two entries sized by width:

- `WithWidth(w)`, which only rMQR has, makes the image `w` wide with the height from the aspect ratio rounded up to whole pixels, and lays the symbol out as `WithSize` does. The leftover takes the clear colour or the background, since a second letterbox inside the aspect-derived canvas would leave transparent columns on some versions.
- The static helpers `GetPngBytes` and `GetSvgString` take the image width as `size` (default 512), and the height follows the symbol's aspect ratio.

## Why

- Separate `RmQR*` entry points, not `Create` overloads, because version, ECC and fit semantics differ between symbologies ([QR Symbology Architecture](qrcode-symbologies.md)).
- The two-dimensional fit is a strategy plus an optional height constraint. rMQR exists to fit narrow print lanes, and "fixed height, auto width" is the dominant request in practice. Minimizing area, width or height covers the rest without a free-form size search, which would mostly select sizes that do not exist.
- The mask is fixed, so the placer is a static permutation per version, and no mask-scoring machinery is designed in.
- The encoder does not emit UTF-8 without ECI, because that makes decoding depend on reader heuristics. Unlike Micro QR, rMQR supports ECI, so the encoder emits ISO-8859-1 under assignment 3 or UTF-8 under assignment 26, following Standard QR's policy. ECI with Byte mode is the interoperable path for Unicode.

## Decisions

| Decision | Choice | Revisit when |
|---|---|---|
| Naming | `RmQR*` family, `RmQRVersion` with 32 named members, mirroring the `MicroQR*` family | - |
| Version fit API | `RmQRFitStrategy` + `RmQRHeight?`. At a fixed height a narrower symbol never has smaller modules, so the largest modules in a frame come from `MinimizeWidth` at one of the six heights. The README shows those six calls instead of an option, since the generator has no pixels and the frame and the quiet zone decide the version. Neither the version closest to the frame's aspect nor `MinimizeArea` gives the largest modules | User demand for width constraints (would add `RmQRWidth?` symmetric to height), or a frame fit the six calls do not serve |
| Default fit strategy | `MinimizeArea` (fewest modules), for interoperability parity and the printable-area argument. With no version option, libzint and qrtool choose the same versions (12 digits at M → R11x27, 15 → R13x27, 100 → R11x77). The surprising case, R11x27 (297) rather than the flatter R7x43 (301) for 12 digits at M, is documented in the generator XML docs. `MinimizeHeight` or a fixed `RmQRHeight` gives the flattest symbol | User feedback after release |
| Explicit-canvas layout | Uniform scale, centered (letterbox). A rectangular symbol drawn into an arbitrary rectangle at a non-uniform scale is not the same symbol, and a reader can reject its finder when it compares run lengths across the two axes | - |
| ECI on encode | No ECI for ASCII, assignment 3 for ISO-8859-1, assignment 26 for UTF-8. Only R7x43-H cannot hold an ECI header plus a one-byte payload | Additional charset demand (cross-symbology decision) |
| Kanji | Written only on request (`AllowKanji`) and only when the charset is the library's choice, so no Kanji run sits beside an ECI header. Kanji is read with JIS X 0208 | Kanji beside an ECI header, if readers are measured to apply JIS X 0208 there ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)) |
| FNC1 | An option on the same `Create` (`RmQRCodeGeneratorOptions.Fnc1`), with the automatic fit as a priced walk of the strategy's order rather than a fifth capacity table axis. The route is cold, and the two indicator widths would add 96 tables for a compare | A hot FNC1 caller, which would want the tables |
| Mixed-mode segmentation | The default since 2.0.0 (`RmQRSegmentation.Optimal`). The change needed a major version because it can select a better-ranked symbol or encode content that previously failed to fit. When the same single-mode version still wins, its matrix stays identical. Bounds and the lane tier limit planning cost. `Single` remains for callers relying on the "too long" exception or on the rendered dimensions the single mode gave them | - |
| Segmentation surface | Two values. A middle value, `WhenNeeded` ("plan only when the single mode does not fit"), is not offered. For a requested version `Optimal` already costs nothing when the single mode fits, and the bounds make the ordinary case cheap, so the extra value would only add the rescue at the top end | A concrete caller needs the rescue without ever wanting a smaller symbol |
| Interleaver | `BinaryInterleaver` is shared in `Internals.BinaryEncoders`, because it uses only the `ECCInfo` block structure, never the version | - |
| Placer performance | A fast placer from per-version tables that the reference painters build once, about 150 KB across every version and ECC and about 16 KB more on ARM64. The reference per-module placer stays the source of truth for the tables and the decoder predicate, and the parity test checks both | Placement stops being about half of the encode pipeline, or a profile points at the template copy |
| Bit-stream performance | A raw-local writer with vector value kernels, each gated on CPU capability with a scalar fallback that writes the identical stream ([qrcode-simd-tiers.md](qrcode-simd-tiers.md) lists the tiers). The Numeric and Alphanumeric writers have no ARM64 or WebAssembly tier by decision. Alphanumeric batching is not used, because the three writers share one `switch` and enlarging one arm changes the codegen of the whole method | Encode is restructured so each mode compiles independently, which makes alphanumeric batching free |

## Lessons Learned

### Tables and oracles

- Published capacity tables cannot determine count indicator widths, because the slack from byte alignment lets several widths reproduce one capacity. Reading the width from an oracle's bit stream can, and it validates the mask, zigzag start and interleaving order at once.
- A transcribed table can be internally consistent and still wrong. Structural invariants that connect independent tables (geometry ↔ codewords ↔ ECC bounds) guard a transcription. Per-table plausibility checks do not.
- On multi-block versions the leading data bytes in placement order are interleaved, so a "read the first bits" check must deinterleave first or it silently reads block-2 codewords.
- A table column no oracle reaches can still be checked by derivation. Table 3's own rule (the narrowest count field that still holds the largest count the version's M-level data capacity allows) reproduces every measured Numeric, Alphanumeric and Byte width, which validates it for the Kanji column. A loose invariant on an unverified column (`b >= k >= 2`) is not coverage, because it passes on a wrong value.
- The same data at the same version is not a `Single` round trip. The FNC1 fixture writers split modes, so a mixed-case serial fits a version its single-mode stream does not. The fixture test fits `Single` automatically and holds `Optimal` to the fixture's version.

### Encode speed

- A memory-backed writer's cost is the range check on each flush, not the struct. The raw-local writer's stores need no slice bounds check per flush.
- In the value writers the bottleneck is the rate of writer-state updates, not character decoding. A gain comes from making one append cover more characters.
- At tens of nanoseconds per bit-stream encode, code-layout noise on identical code is the measurement floor. Only same-run, same-mode deltas above it count.
- On the ARM64 placer, a register transpose costs a fixed number of instructions per block whatever its height, so short blocks pay a tall block's price and take modules from the cheaper row-run path. Splitting column pairs out of walk order loses the bit array's read locality, which costs more than the branches it saves. A wider expand step does not pay, because the expand is not load-bound.

### Mixed-mode planning

- A bound computed by a throwing function is silently a rejection rule. A ceiling taken from the throwing single-mode selector rejects content that overflows every version in one mode but fits once split, where the feature is worth the most. When an optimisation bounds itself by an existing result, ask what happens when that result does not exist.
- A ceiling from an extra cost run at the widest count indicator widths is sound but slower. Its band widens with every run, so for the many-run content that needs the most help the band is wide rather than empty, and the extra run costs more than it saves.
- Test the decision, not the timing. Every bound here fails by choosing a wrong version, not by running slowly, so the guard is a parity test against a reference scan with no pruning, no memo and no ceiling.

## Verification record

Every constant in the symbol tables is verified against external oracle symbols, and each check is a permanent test. The oracles are the two encoder lineages of the [fixture record](qrcode-test-fixtures.md), zint-libzint and the pinned qrtool binary. The oracle checks run over the committed corpus: both lineages, all 32 versions × M/H, and 96 single-character libzint symbols for the count widths.

| Fact | How verified |
|---|---|
| Dimensions and version index order | Oracle output size |
| Data capacities | The longest payload the oracle accepts per version × ECC × mode, which also matches the published Denso capacities |
| Data and total codewords | Every capacity reproduced from the data codewords and count widths, and the free-module count of an independent function-pattern painter equal to 8 × total + remainder |
| Count indicator widths | Read from the bit streams of one-character oracle symbols. The Kanji widths by Table 3's narrowest-field rule and by qrtool Kanji symbols |
| Format information | Both copies of all 64 version × ECC symbols equal BCH(18,6) of (ECC bit, version index) XOR the copy's mask |
| Mask, zigzag and interleaving | The predicted codewords of the R7x43-M symbol for "1" (`22 20 EC 11`), and the predicted streams of multi-block versions after deinterleaving |
| Alignment columns, sub-finder and corner patterns | Visual inspection plus the free-module count |

Each pipeline layer above the tables is held to an independent reference, and every vector kernel to its scalar tier. The public generator is read back by zxing-cpp over every version × ECC × mode, ECI 3 and ECI 26 symbols included.

This record does not settle whether the ISO/IEC 23941 ECC counts reserve misdecode-protection codewords beyond the correction capacity. The block structure verified above leaves at most one unused ECC codeword per block, and zxing-cpp corrects rMQR at full Reed-Solomon strength. The Table 8 capacity column itself is unread (see the Correction cap decision in [rMQR Decoder](rmqr-decoder.md#decisions)).
