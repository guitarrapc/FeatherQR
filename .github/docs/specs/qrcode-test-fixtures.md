# QR Test Fixtures

This design record covers what the committed fixture corpus is, why it exists, its generator (`tools/QRInteropFixtures`) and the external oracles it draws from. [Why](#why) covers the testing strategy it serves.

---

## What

### Purpose

The corpus holds symbols from encoders other than FeatherQR, and the verdicts of the GS1 data oracles on GS1 text (the GS1 data section below). It is committed so PR CI can check this library against independent implementations with no external toolchain at test time.

It exists because round-trip tests alone cannot catch a bug the encoder and decoder share, and fixtures from other encoders can.

### Layout

```
tests/FeatherQR.Tests/Fixtures/
├── StandardQr/
│   └── zxing-net/              (one directory per generator)
│       ├── case-name.json       manifest
│       ├── case-name.matrix.txt core module matrix, '1' dark / '0' light, row-major, LF, no quiet zone
│       └── case-name.png        clean black-on-white render (quiet zone 4, 8 px/module)
├── StandardQrStructuredAppend/
│   ├── qrcodegenerator/        (same three files per symbol; one set = case-name-{index}of{count})
│   ├── codeglyphx/
│   └── zxing-cpp-samples/      (third-party captures: json + png only, no matrix; PROVENANCE.md + LICENSE beside them)
├── StandardQrFnc1/
│   ├── zint-libzint/           (same three files per symbol; FNC1 in first position, from libzint's gs1 option)
│   ├── zxing-net/              (FNC1 in first position, from the GS1_FORMAT hint)
│   └── codeglyphx/             (first position through EncodeGs1, second position with an application indicator)
├── MicroQR/
│   ├── zint-libzint/           (same three files; PNG quiet zone 2 per the Micro QR spec)
│   └── qrtool/
├── RmQr/
│   ├── zint-libzint/           (same three files; rectangular matrix / PNG, quiet zone 2 per ISO/IEC 23941)
│   └── qrtool/
├── RmQrFnc1/
│   ├── zint-libzint/           (rMQR FNC1 in first position; rectangular matrix / PNG, quiet zone 2)
│   └── codeglyphx/
├── Gs1/                        (GS1 data, no symbols: each case is an input with every pinned oracle's verdict beside it)
│   ├── corpus/                 (this repository's cases: genspecs, digital-link-standard, equivalence-classes, per-ai, linter-mutations .json)
│   ├── syntax-engine/          (the Syntax Engine's own unit-test vectors, one file per test group, with the source's expectation kept)
│   └── syntax-dictionary/      (the pinned dictionary release, its LICENSE, the seven list-linter sources and PROVENANCE.md; linters/ holds the dictionary's linter unit tests, one file per linter)
└── RealImages/
    └── zxing-cpp-samples/      (third-party photographs, scans and renders: image + .txt with its text, one directory per sample set; PROVENANCE.md + LICENSE beside them; measured by the image decode sweep, a few images pinned by the tests that read them)
```

### Manifest schema (case-name.json, camelCase)

| Field | Meaning |
|---|---|
| `id` | Case name (= file stem) |
| `generator`, `generatorVersion` | Producing implementation and its pinned version |
| `symbolType` | `StandardQR`, `MicroQR` or `rMQR` |
| `version`, `width`, `height` | Symbol version and core module dimensions. For rMQR, `version` is the ISO/IEC 23941 version index + 1 (the `RmQRVersion` value and the libzint version number), and `width` ≠ `height` |
| `versionName` | Human-readable version, present only where the version is not a plain integer (rMQR: `R7x43`) |
| `errorCorrectionLevel` | `L` / `M` / `Q` / `H`, as requested (the generator honors the request) |
| `mode` | Data segment mode reported by the generator |
| `maskPattern` | Generator's mask, or `-1` when unknown. For Micro QR and rMQR the sanity gate takes it from the reader. rMQR is always `4`, its single mask as a Standard QR pattern number |
| `payloadText`, `payloadUtf8Hex` | Expected decode result (text and UTF-8 bytes) |
| `eciCharset` | `UTF-8` when the generator was asked for an ECI segment, else null |
| `quietZoneModules`, `pixelsPerModule` | PNG render parameters (`0` for third-party captures, which are not renders) |
| `structuredAppend` | Only on Structured Append symbols: `setId` (the case name), `index` (0-based, as on the wire), `count` (1..16) and `parity` (0..255), all as the zxing-cpp reader reports them, not as the encoder was asked |
| `fnc1` | Only on FNC1 symbols: `position` (`First` for GS1 data, `Second` for an AIM application indicator), `applicationIndicator` (second position only: the 8-bit codeword as on the wire, 0-99 as its value or a letter's ASCII value plus 100), `symbologyIdentifier` (`]Q3` or `]Q5`, as the zxing-cpp reader reports it) and `writerInput` (the writer's input, only where it is not `payloadText`). `payloadText` is the data (an element string in first position) with each separator as U+001D and without the identifier or the indicator, the text this library's decoder returns |

The loader (`FixtureLoader` in the test project) mirrors this schema, so the two must change together.

`mode` is `Unknown` where no generator reports it (the Structured Append lineages and the third-party captures), except `Kanji`, which the gate sets when the set's bytes are the case text in Shift_JIS with no ECI header.

The reader exposes segment bytes, not modes, so a Byte segment of raw Shift_JIS bytes without an ECI would look the same. No Structured Append lineage writes one. The gate refuses the other case it cannot name, an ECI header over ASCII-only bytes, rather than guess the ECI.

### Corpus contents (Standard QR, 28 cases)

The cases cover every mode (Numeric / Alphanumeric / Byte) × ECC level at small versions, the version 1-L alphanumeric capacity boundary (25 chars), mid versions (v10/v15/v25), the maximum (v40-L, 7089 digits), the full alphanumeric charset, and UTF-8/ECI payloads (Japanese, emoji).

Seven cases are in Kanji mode (ISO/IEC 18004 8.4.5). Two of them cover the 12-bit count band (versions 27-40), one just past 26-M and one filling 40-L, and both include the edges of both Shift_JIS ranges. ZXing.Net reports Kanji mode itself, so the manifest mode is the generator's own report. It encodes through .NET CP932, so these payloads avoid the seven cells where CP932 and JIS X 0208 disagree. Those cells are in the qrtool rMQR lineage, which takes raw Shift_JIS bytes.

Payloads are fixed literals or repetitions with no randomness or timestamps, so regeneration is byte-reproducible for a given generator version.

### Corpus contents (Standard QR Structured Append, 7 sets × 2 lineages + 1 third-party set)

Two in-process encoder lineages write seven sets each. The sets cover every mode, ISO-8859-1 and UTF-8 text, the smallest set (2, at version 1), the largest (16, at version 2), and sizes between at versions 3 to 9. `qrcodegenerator` is a balancing encoder that picks the count and a shared version itself and boosts ECC per symbol. `codeglyphx` takes the text pre-split into equal character runs and picks each symbol's version independently.

Both write the same wire header for the same ASCII input, and the two non-ASCII texts tell them apart. The balancing lineage writes the Latin-1 sentence as ISO-8859-1 without ECI and the Japanese sentence as UTF-8 with ECI. The `codeglyphx` lineage writes the first as UTF-8 with ECI and the second in Kanji mode with no ECI.

A decoder must report whichever is on the wire, and a parity computed over the wrong bytes fails the gate. So every repetition count is odd (an even one XORs to 0 in every charset), and the Latin-1 sentence has an odd number of accented characters (an even number makes the ISO-8859-1 and UTF-8 parities coincide).

The third-party set (`zxing-cpp-samples/sample01`, four captures at version 15-L, with `PROVENANCE.md` and the Apache-2.0 `LICENSE` beside them) is the only set not made by this repository's tooling. Its photographs have no module matrix, so they exercise only the image path, and every manifest field comes from the reader.

In `codeglyphx/sixteen-symbols-max-v2-l-2of16`, the alignment pattern's ring and two data modules form a false finder that the row scan confirms from 5 px/module up. `FinderPatternSelectionTest` renders that symbol.

Before writing a symbol, the sanity gate (`StructuredAppendSanityGate`) reads its render with the pinned zxing-cpp reader. Index and count must match the encoder's claim, and version, ECC and mask the manifest. The parity must be the XOR of the bytes the set carries, and those bytes a known encoding of the case text. The symbols' texts in index order must equal the case text.

### Corpus contents (Micro QR, 17 zint-libzint + 23 qrtool cases)

The cases cover every version × legal ECC combination (M1 detection-only, M2/M3 L+M, M4 L+M+Q) and every supported mode. They hold capacity-boundary payloads (padding-free), short payloads (terminator and pad paths), and a UTF-8 byte-mode case, qrtool-only because libzint rejects UTF-8 input.

Both lineages share the case list (`MicroQRCorpus`). The five Kanji cases are qrtool-only, because libzint emits Byte mode for the same input, and at M3 and M4 only, whose mode indicator is wide enough.

Version and ECC are pinned per case. Before writing a fixture, the sanity gate decodes its render with the pinned zxing-cpp reader. Payload, version and ECC level must match the manifest, so a broken generator cannot corrupt the committed corpus. The mask comes from the reader during the gate, so it is also external.

### Corpus contents (rMQR, 108 zint-libzint + 44 qrtool cases)

The rMQR corpus predates the rMQR encoder's tables, because its symbols are the table tests' oracle. The two lineages carry different case lists (`RmQRCorpus`):

- zint-libzint (ASCII only) is the systematic sweep. It has a single-character case for each of the 32 versions × Numeric, Alphanumeric and Byte (96), with ECC alternating so every version appears at M and H, and leading data codewords that show each version × mode's count-indicator width. Per-height capacity boundaries add 12.
- qrtool has one capacity-boundary case per version with rotating mode and ECC (32), UTF-8 and Japanese byte-mode cases (4, because libzint rejects non-ASCII) and Kanji-mode cases (8, because libzint cannot write Kanji). Four of the Kanji cases fill a version at the count widths of 2, 3 and 6 bits, which the other four do not test. All four are under 11 modules high and so clear of qrtool's tail defect. One Kanji case, `r15x59-m-kanji-jisx0208-divergent`, carries exactly the seven Shift_JIS cells where JIS X 0208 and CP932 disagree, with bytes pinned on the case because .NET cannot encode the JIS X 0208 readings. It fails if the decode table is ever rebuilt from CP932.

Neither lineage writes an ECI header. Payloads are fixed literals or cyclic patterns. The tool keeps its own version and capacity table (`RmQRVersionTable`, values from [rMQR Encoder](rmqr-encoder.md)) so it does not depend on the library it produces oracles for.

Before writing a fixture, the sanity gate (`RmQRSanityGate`) decodes its render with the pinned zxing-cpp reader. It compares payloads on raw bytes (`Bytes` against `payloadUtf8Hex`), because the reader gives UTF-8 without ECI a legacy-charset guess in `Text`. Version and ECC must match the manifest, and the reader's mask (4) is recorded. For Kanji fixtures it compares `Text`, the reader's JIS X 0208 reading that this library's decoder must reproduce, because a Kanji segment puts Shift_JIS bytes in `Bytes`.

### Corpus contents (FNC1, 21 Standard QR + 7 rMQR cases)

Three writer lineages each have their own case list (`Fnc1Corpus`), because they take different input forms and write different modes. The cases cover each data mode under FNC1 (Numeric, Alphanumeric with the separator written as `%`, Byte with it as 0x1D), a literal `%` written `%%`, the two separator pairs an Alphanumeric segment cannot hold, FNC1 beside an ECI header in both orders the writers produce, and each form of the application indicator. The standard puts the ECI header before FNC1 and ZXing.Net follows it, while libzint and CodeGlyphX write FNC1 first. zxing-cpp reads both, so the corpus holds both.

`zint-libzint` (5 Standard QR, 5 rMQR) and `zxing-net` (4 Standard QR) write first position only. `codeglyphx` (12 Standard QR, 2 rMQR) also writes second position in Standard QR, with the indicators 00, 37 (on the text of the ISO/IEC 18004 6.4.8.2 example), 99, `A` (165) and `z` (222). The FNC1 row of the [oracle capability matrix](#oracle-capability-matrix) gives each writer's input form and header order. The GS1 element strings are GS1's own examples, so their check digits pass every validator.

Four fixtures carry a text other than the writer's input, recorded as `writerInput`, because the writer got the `%` rule wrong and the symbol means what the standard says it does. The same matrix row says how each writer errs. The libzint and CodeGlyphX bracketed cases record their input too, which is the AI syntax rather than the element string.

Before writing a fixture, the sanity gate (`Fnc1SanityGate`) reads its render with the pinned zxing-cpp reader in `TextMode.Plain`, because the default `HRI` mode reformats GS1 data as `(AI)` text. It checks the symbology identifier (`]Q3` first position, `]Q5` second), GS1 content in first position, the application indicator before the text in second position, an ECI header exactly where the case asked for one, the version, ECC and mask, and the text the case expects. The identifier and libzint's mask come from the reader.

### Consuming tests

Every fixture decodes through the matrix path and the image path, and its payload, version and ECC level are asserted. On the matrix path the Standard QR and Micro QR tests also assert the manifest's mask, so this library's format-information decode must reproduce the mask the symbol carries.

- A clean fixture decodes with zero corrected codewords. The exception is qrtool's rMQR tail defect, where the decoder corrects one codeword.
- Each fixture class has a negative control for that assertion. The fixture with its first codeword module flipped must decode with exactly one corrected codeword, because a dead `ErrorsCorrected` counter (always 0) passes every zero-corrections assertion. Micro QR leaves out M1, which rejects any data damage. rMQR runs the control on the libzint lineage only, since qrtool's tail defect leaves no zero-corrections baseline.
- A failed decode reports no Structured Append header and no FNC1 mode.
- Each corpus's test pins the shapes a regeneration could silently drop, such as every lineage, every rMQR version at both ECC levels, a minimum Kanji case count per symbology and every Kanji count width, the Structured Append set sizes and charset-divergent parities, and every FNC1 position and indicator form.
- The image decode sweep measures the real images, and no test asserts them as a set. A few decode tests read the images a decoder change was built for.

### Corpus contents (GS1 data, 1,248 cases and 5,656 linter vectors)

The GS1 corpus under `Fixtures/Gs1/` holds no symbols. It is the oracle for the GS1 data layer ([qrcode-gs1-data.md](qrcode-gs1-data.md)), which works on text, so each case is an input and the verdict of every pinned oracle on it. It was built before any GS1 code, so no case was shaped by this library's behaviour.

Each case file (`corpus/*.json`, `syntax-engine/*.json`) is `{ oracles, source, cases }`, where `oracles` names each oracle's version and the dictionary release its verdicts come from. A case has:

| Field | Meaning |
|---|---|
| `id`, `group`, `source`, `note` | The case name, its file (`corpus/per-ai`, `syntax-engine/parse-dl-uri`), where the input comes from, and what it tests |
| `inputKind`, `input` | `Bracketed` (`(01)…(10)…`, a literal parenthesis escaped `\(`), `ElementString` (separators as U+001D, no leading FNC1), `DigitalLink` (a URI) or `ScanData` (`]Q3…`, `]Q1…`) |
| `expected` | Imported vectors only: what the source asserts, `valid` and the `output` in the source's own notation (`^` for FNC1 and the separator, element strings sorted by AI for the Digital Link parse vectors). Absent on this repository's corpus, which asserts nothing of its own |
| `syntaxEngine` | `valid`, `dataString` (the engine's barcode message verbatim), `elementString` (U+001D form, for a URI the engine's bracketed reading run back through it), `bracketed`, `hri` (its lines, `(01) 0952…`), `digitalLink` or `digitalLinkError`, and on refusal `error` with `errorMarkup` |
| `codeGlyphX` | `valid`, `elementString`, `hri` (its elements as `(AI)value`), `digitalLink` or `digitalLinkError`, `issues` as `Code(AI)`. Absent on scan data, which it does not read |
| `libzint` | Bracketed input only: `valid` and `error`. zint refuses an unknown or malformed AI, a wrong length, an empty field, a control character, unmatched brackets and input that does not start with an AI, and writes the symbol for everything else (the oracle matrix says why, and records the exceptions: an AI typed with a leading zero, and a URI), so `valid` means a symbol was written |
| `reader` | The zxing-cpp reader over a symbol of the data: `writer` (`zint-libzint` from the bracketed input, `zxing-net` from an element string through `GS1_FORMAT`), `symbologyIdentifier`, `elementString` (`TextMode.Plain`) and `hri` (`TextMode.HRI`, `(01)0952…`). Absent where no symbol could carry the input unchanged (ZXing.Net writes a lone `%` for a literal `%` and takes ISO-8859-1 only) |

The corpus (779 cases, `Gs1Corpus`):

- `genspecs` (21): the General Specifications' own element strings, with the section or figure each comes from in `source`, the `]Q3` transmission example of 5.7.4.3, and the real-image corpus's GS1 figure as an element string and bracketed. The Syntax Engine refuses five, because the figure shows an attribute without its key.
- `digital-link-standard` (27): the example URIs of URI Syntax 1.7.0, every stem the standard uses, the canonical and non-canonical attribute orders, a percent-encoded qualifier and the reserved `linkType` key.
- `equivalence-classes` (156): the data layer's equivalence classes, one case per branch, ids `eq-*`. They cover AI lengths and shapes, separators, the four character sets, check digits and the GMN pair, dates, `req` and `ex` pairings, repeated and unknown AIs, the bracketed text forms, Digital Link URIs and scan data under each symbology identifier. Two-digit years stay inside the -49/+50 window, so no verdict moves with the clock before 2050.
- `per-ai` (541): one bracketed element string per AI of the committed dictionary, built from the AI's components, with the first alternative of each `req` group added until the set is closed. The Syntax Engine and CodeGlyphX accept all 541, and zxing-cpp's `(AI)` text of libzint's symbol equals the engine's HRI on all 541, which pins the table's lengths across three implementations.
- `linter-mutations` (34): for each linter the dictionary names, a valid case with that component replaced by the first failing value of the linter's own unit tests that fits the component, so the refusal is the linter's. The engine refuses all 34.

The Syntax Engine's unit tests (469 cases, `SyntaxEngineVectors`) are read from its pinned source at tag 1.4.1, with the comment on each test kept as the note. Tests that build their input in a buffer, or that need an element string without the leading FNC1 the console app cannot express, are not imported. The source's expectation stays beside the console app's verdict. Where they disagree, the source's test calls a layer below the app's requisite check, runs with a flag the app does not set, or passes a string the C parser refuses as a URI and the app reads as plain text. The outputs agree on every vector where both accept.

The Syntax Dictionary's linter unit tests (5,656 vectors, `Gs1LinterVectors`) are read from `src/lint_*.c` at tag 2026-01-27 into `syntax-dictionary/linters/<name>.json`, each `{ value, pass, error, markup }` as the source writes them, one line per vector. The 39 files are the 34 linters the dictionary names, the four character-set linters (`cset39`, `cset64`, `cset82`, `csetnumeric`) and `yyyymmd0`. Tests that build their value in code are not imported.

Where the oracles disagree, by cause (the ids are in the files):

- libzint writes inputs the engine refuses, because zint 2.16.0 downgrades the linter findings it does not refuse to a warning the wrapper drops (the GS1 data row of the [oracle capability matrix](#oracle-capability-matrix)). The one unknown AI it writes is `(010)`, which it checks as AI 10 and which reads back as AI 01 (`eq-text-ai-with-leading-zero`).
- libzint writes no separator after AI 235, and zxing-cpp's `(AI)` text of those symbols runs (235) to the end. Those are the only symbols it writes whose `(AI)` text differs from the engine's HRI.
- CodeGlyphX 2.1.0 differs from the engine on some element string verdicts. It refuses a redundant separator after a predefined-length AI and a trailing separator, which the engine tolerates as 7.8.6.3 asks. It accepts a repeated AI with different values, a 9-digit (8008), `123=` as base64url padding and a serialised key beside (8030) without its serial component, all of which the engine refuses. It has no `\(` escape.
- CodeGlyphX also differs on URIs. It accepts mixed qualifier alternatives and an IPv6 zone host, refuses a malformed percent escape, a URI without a scheme, an empty or singleton query key and a 13-digit GTIN in the query, and keeps a query `+` the engine decodes as a space. It refuses to build from any repeated AI, and it places (235) after (10) in a path, which the dictionary's alternatives forbid.
- URI Syntax 1.7.0 section 4.12 orders the canonical query in the lexical order of the AIs. CodeGlyphX does, and the engine's `getDLuri` does not, so the engine's URIs are valid and not canonical. Both put a second primary key in the query (`/01/…?00=…`).
- This library differs from the engine on Digital Link in four places, each held by a test as a listed exception. The scheme is case-insensitive where the engine takes `HtTp://` for plain data. A 13-digit GTIN in the query is not padded to 14 where the engine pads it. A malformed escape is refused where the engine keeps it as text. (01)(235)(10) builds as `/01/…/235/…?10=…` where the engine strands (235) by taking the first longest qualifier sequence. Its URIs equal CodeGlyphX's on every element string both built from.
- The data attributes of URI Syntax 1.7.0 include (7041) and (8040) to (8043), which dictionary 2026-01-27 does not flag `?`, and both dictionary-driven oracles refuse `?8040=`. Every other attribute, key and qualifier of 1.7.0 is in the dictionary with the same flags.

The GS1 tests hold every linter, the validation, the element split, the `(AI)` text and Digital Link conversions, the scan-data read and the GS1 symbols to these verdicts. The symbol tests take the bracketed and element string inputs whose verdict agrees with the fixture year, and check rMQR symbol contents when the element string fits. All agree except the listed differences and one more. A bracketed fixture with no opening parenthesis is an element string to the generator entry points, which take it, where the engine refuses it as bracketed text. The rules between elements are also held, on every input of the corpus, to a reference copy of the rules as they were before they took linear time.

### Regeneration

`tools/QRInteropFixtures` regenerates the corpus (`regenerate`, or one part of it), and its usage text lists every command. It wipes and rewrites each available generator's directory. Commit fixture updates as an explicit, reviewed change, because the corpus exists to catch a generator-version bump that silently alters fixtures.

The native oracles are fetched once per machine, pinned. `tools/get_qrtool.cs` fetches the qrtool build for Windows x64 or Linux x64 and stops on another platform. There the same release's build is fetched by hand into `tools/QRInteropFixtures/external/qrtool` and held to the release's `sha256sums.txt`, which carries the hashes the app pins. `tools/get_gs1_syntax_engine.cs` fetches the Syntax Engine console app pinned by SHA-256, and its source and the Syntax Dictionary pinned by commit. `import-gs1-syntax-dictionary` copies the pinned dictionary into the fixtures with its provenance. `regenerate` skips the GS1 data when the engine is absent.

The third-party captures and images are never regenerated. They are re-imported from a zxing-cpp checkout, recording its commit.

The spot checks and probes in the same tool need the native oracle on the machine, so they run by hand, and their findings go in the [oracle capability matrix](#oracle-capability-matrix) rather than in CI assertions. `sweep-fnc1` draws its texts from a seed, so a failure is reproduced by its case number. A symbol ZXing.Net returns nothing for counts as a miss of that reader only once it reads the same modules with its detector skipped, or the same stream under another mask.

`generate-kanji-table` emits the library's `ShiftJisKanjiTable` from the Kanji sweep (`probe-kanji-sweep`). It refuses unless the data matches the published JIS X 0208 totals and its CP932 delta is exactly the seven documented cells. `kanji-sweep.tsv` is committed beside the tool. It is the provenance for a generated table that ships in `src/`, it carries the CP932 column the divergence claim rests on, and it lets the table be regenerated and reviewed without the native oracles.

### Encode digest

`tools/encode_digest.cs` checks whether a change altered what the generators write, which the fixtures and the sweeps do not. The same source run against two commits prints the same line for each case of a fixed pseudo-random corpus unless the output changed, so it needs no expected values. It is the check for a refactoring, for an optimization, and for a new option, which must change nothing while it is unset. It is evidence only for what its corpus reaches, and only once it has been shown to fail with a defect planted.

### Image decode sweep

The fixtures above prove a foreign symbol decodes from its matrix and from a clean render at 8 px/module. They do not show how the image decoders cope with harder images.

`tools/QRImageDecodeSweep` measures that against other readers, image for image, and its usage text lists its commands. Its main number is the gap, the images zxing-cpp reads and this library does not get through. Failing classes found with this project's own renders only grow and cannot show whether the decoder improved or the tests got easier. A gap to another reader closes, no test change moves it, and it ends at zero or at a residual with a cause. The reverse counts images this library reads and zxing-cpp does not. zxing-cpp reads far fewer Micro QR and rMQR images than this library, so those two symbologies are also tracked by their own read rate.

The readers are this library, zxing-cpp and ZXing.Net, each given the same grayscale buffer and told the symbology. With `--effort fast` this library reads every image at `ImageDecodeEffort.Fast`, so `compare` against a run at the default shows the images that effort gives up, and `--time` what it saves. They read these sets:

- Synthetic renders of every encoder's symbol of the same ASCII payload, level and version, so a failure is an image failure, not a character-set convention. The encoders are this library, ZXing.Net, QRCoder, QrCodeGenerator, CodeGlyphX, libzint and qrtool for Standard QR, and this library, libzint and qrtool for Micro QR and rMQR, without qrtool's R17x43 (oracle matrix). Every kind measured is one a test draws.
- Camera renders of this library's symbol only, since the encoder does not decide whether a symbol reads. The Playground's photograph panel links the same `CameraRenderer` and `UnevenLightingRenderer`, so a change to either renderer moves the sweep's camera rows and the panel together.
- The committed real images, each at the four right angles, and photograph sets that are not committed, such as the ZXing black-box sets. Every gap image and every reverse image is listed by name, so each can be given a cause. Those sets are not imported, because they are several times the size of the committed corpus, and a photograph is committed only when a test needs it.
- BoofCV's QR photographs (the `detection` directory of `https://boofcv.org/notwiki/regression/fiducial/qrcodes_v3.zip`, SHA-256 `a136c676448e9bafbe5c2fe9487728b0da3c823aeace6bc74d1c7fb2f86fe7be`), never committed because the set's licence is not stated. The set labels corners and not texts, so a read counts only when another reader, or the same reader in another photograph, read the same text, and the counts are a floor. Every text this library read that no other read confirms is checked by hand, and only numbers and causes enter the records. The set holds Standard QR alone, so the call for every symbol of any symbology must return the reads of the call for every Standard QR symbol at the same centres, and any Micro QR or rMQR read is false.
- Sheets of several Micro QR or rMQR symbols, and of two and three symbologies. The texts of a sheet differ, so a text read twice, one not drawn, or one read as another symbology is a false read.
- Each symbol read, painted over and read again. A second read is false, and this is the floor of a call that continues after a read, measured before a bound is set for one. The call for every symbol must return the one-symbol read alone, at the same corners, because a looser check passes a symbol returned twice.
- Micro QR and rMQR renders read into a destination too short, against a sized call, to measure the [short-destination rule](qrcode-symbologies.md#single-finder-candidate-scan). Times depend on the machine, so only their ratio to the sized call compares between runs.

A reader run by hand in its own harness, such as go-qr, is scored beside the others on the grey images the sweep writes, because a reader that converts a photograph its own way moves the reads at the edge of a decoder. go-qr is never in CI and never a test's dependency, and no Go code or result file is committed. go-qr states that its thresholds were tuned on BoofCV's set, so ZXing's set is the fairer column, and both are recorded.

The [cross-language benchmark](qrcode-cross-language-benchmark.md) counts the committed zxing-cpp samples and BoofCV's photographs for every library it times, with the same grey conversion and scoring, and publishes the counts. The sweep stays the tool for finding and explaining a gap.

The sweep counts by these rules:

- Render parameters are seeded by arithmetic on the case and kind indices, never `GetHashCode`, which is randomized per process. So two runs write byte-identical result files and two trees pair render for render. The camera kinds follow the other kinds in the list, so the earlier kinds' seeds stay fixed.
- A pair of renders whose pixel digests differ between two trees is two different images, as when an encoder picks another mask or a renderer changes. A moved read there says nothing about the decoder, so `compare` counts such pairs apart from gained and lost.
- Every recorded table uses the default case counts.
- A content failure is not gap. An image this library decodes into another text, or whose bit stream it refuses, was still located, sampled and error-corrected, and is counted apart.
- Timings come from a separate single-thread pass, because the accuracy pass runs in parallel and its times do not compare.

The sweep is a hand-run measurement. It needs the native oracles, and its result is a table to compare, not a condition to assert.

A decoder change that moves reads is measured with the sweep against the commit before it, image for image, under these rules:

- No read may return anything but the encoded text, over every sweep and the corpus (the baseline is zero misreads).
- Nothing is lost silently. Every lost render is listed by kind, and the reverse does not shrink without a stated reason.
- Failure paths are measured on failures: two-level and blurred noise, a damaged symbol of each symbology and another symbology's image, each timed as the fastest of interleaved runs and reported beside the success-path benchmarks. A read that multiplies the cost of every unreadable image is a trade-off to state, not a side effect.
- A photograph set is timed in rounds, the build before and the changed one in turn, three rounds each, and each photograph's fastest round of each build compared. One round against one round is not enough, because two rounds of one build can differ by several percent.
- What already reads runs nothing new. A stage shows that on shapes that read as well as on photographs, with the report project's reading shapes counted in instructions a call beside the success-path benchmarks. Photographs are mostly small versions, so they hide a stage's cost on a large clean symbol.
- No switch exists in the library only so that a test or a measurement can disable a stage. A piece is disabled, or run twice, in a probe or as a planted fault.
- The finder's candidate counts on the two-level noise set stay identical unless the change is to the finder, in which case they are the change's headline number.
- Every report gives the corpus beside the sweep. A change that moves the threshold or the sampled grid says so and takes a new baseline. Only speed work and refactors are held to bit-identical results.
- The baseline is built apart. The commit before is checked out with `git worktree add --detach` and the sweep and corpus run there, so nothing built from the changed tree reaches it. zxing-cpp's column moves between runs and between machines with this library unchanged. So a refactor is held to this library's columns, the ones `compare` counts, and a managed reader's column is what says two machines drew the same images.

Before a repair is built, the true-transform column decodes each failing render through the geometry it was drawn with. A render that then reads failed in the frame (finder centres, dimension, perspective). One that does not failed in the pixels (threshold, where a module is sampled).

The change must then add a test render of the failing class with its drawn corners asserted, and the negative the repair must not admit (the same class with its data destroyed), each failing with the repair removed. Every new bound or gate must fail a test when moved. A guard no sweep or test can tell from its absence is deleted.

A kind's read rate differs between encoders by a few percent at most, from mask choice, and every library's own image writer reads in full. The encoder columns stay because a failure that does not move with the render is the encoder's (qrtool's R17x43, in the oracle matrix).

#### Where the gap stands

The sweep tool gives the current numbers (`sweep all`, `corpus`, `photos` and `boofcv`). The input classes still open against other readers are these:

- Standard QR renders: anti-aliased edges at about 1 px/module, below the decoder's envelope, and a few renders through a strong barrel lens.
- Micro QR renders: a few renders.
- rMQR renders: a few renders.
- Real images: Model 1 symbols and finder rings drawn as dots are out of scope, and symbols on curled or curved paper fail in the grid.
- Photographs: each gap photograph probed has a cause of its own, and none is a class.

### The fuzz layer

`tests/FeatherQR.Tests/Fuzz` holds properties every input must keep, over random cases, and `Gs1FuzzTest` runs the GS1 package's on the same runner. Each target is one test, named in the table by its replay name.

| Target | Input | Properties |
|---|---|---|
| `standardqr-stream`, `microqr-stream`, `rmqr-stream` | A symbol with correct error correction over arbitrary data codewords: random bytes, and for Standard QR also segments drawn from the stream grammar with its faults (counts past the end, undefined modes, ECI, FNC1 and Structured Append headers in any place) | No read throws. The string and span forms agree. A destination of the exact length is taken, a shorter one is reported short, and nothing is written outside either. The symbol reads as its own version, level and mask. A render of a symbol the matrix read takes reads as the same text or not at all |
| `roundtrip` | Text under Standard QR options valid or not, text under Micro QR and rMQR options, and bytes under the default options with any ECI assignment | The size form does not throw for arguments the case knows it takes, and it agrees with `Create`. Well-formed text that no U+FEFF leads, bytes and the ECI assignment read back as given, also across Structured Append parts |
| `serialized-form` | Serialized symbols cut, extended, bit-flipped, given to another type, or resized from their own modules | A restore throws only what it documents. What it returns has its version's size and its properties work. Up to 400 modules a side, every other member works on it too |
| `image-writer` | Any image options, any pixel layout, destinations and rows of any length | Options one form takes, every form takes. The image size, the symbol rectangle, the pixel buffer size and the PNG header agree, and the SVG is well-formed XML. Pixels stay inside the destination and off the bytes between rows and past the image |
| `damaged-image` | Renders covered, cropped, sheared, repeated, re-levelled or replaced by noise, with dimensions that do or do not fit the buffer | The image reads it calls refuse exactly a side below one and a buffer shorter than the image. A damaged symbol reads as its own text or not at all, except that the Micro QR reader may misread a damaged or foreign image, as its design allows |
| `luminance` | Any layout, size, row length and buffer lengths | The documented refusals and no other. Nothing written outside the destination |
| `gs1-mutated`, `gs1-random` | GS1 corpus inputs with characters inserted, deleted and replaced, and random strings | No `Try` form throws, and the generator entry points agree with the data layer, as [qrcode-gs1-data.md](qrcode-gs1-data.md) describes |

- A case draws from its own generator, seeded by the run's seed, the target's name and the case's index. A failing case prints `FEATHERQR_FUZZ_SEED` and `FEATHERQR_FUZZ_REPLAY=target:index`, and those two in the environment run that case alone. A replay without its seed, or naming no target, fails. The `Build` and `Fuzz` workflows also print the seed before the run, so a run that hangs or crashes can be seen again.
- The seed is new in every process, so every run tries cases no run has tried. A finding becomes a fixed test of its own beside the code it is about, and the fix follows that test.
- Each target names what its cases must reach, such as a read that succeeds and one that is refused. A run that never reaches one of them fails and prints its seed.
- Two budgets run the one code. The suite runs each target a fixed number of cases, a few seconds of CPU in all. The `Fuzz` workflow sets `FEATHERQR_FUZZ_SECONDS` and runs each target by time, on x64 and ARM64, daily and on a push to main that touches the library.
- A case that runs past 10 seconds is a finding, since a slow input is the cost an attacker would look for. One past a minute is taken for a hang: nothing can end it, so the run stops the process with the case's replay line, where the test host's own timeout would name no case.
- `FEATHERQR_FUZZ_REPORT` names a file each target appends its case count and five slowest cases to, with their replay lines. The `Fuzz` workflow shows it in the job summary, so a slow input is seen before it reaches the limit.
- A symbol the matrix read refuses is outside the render property. Its image can pass the error correction under another reading, such as the transposed one, and read as an empty text.

## Oracle capability matrix

In the Status column, verified means exercised in this repository, and claimed means the capability is reported elsewhere but not yet confirmed or run here. A row marked ZXingCpp 0.5.2 records a result from before the reader moved to 0.5.3, 0.5.4 and then 0.5.7. On 0.5.7, `spot-check-structured-append`, `spot-check-kanji`, `spot-check-fnc1` and `spot-check-gs1` give the counts their rows record.

| Oracle | Standard QR | Micro QR | rMQR | Status | Notes |
|---|---|---|---|---|---|
| ZXing.Net 0.16.11 (NuGet, pinned) | encode + decode | - | - | verified | Fixture generator and the reader of the in-CI cross test, run in-process with no toolchain |
| Net.Codecrete.QrCodeGenerator 3.2.1 (NuGet, pinned) | encode, Structured Append | - | - | verified | Balancing Structured Append encoder (`EncodeTextInMultipleBalancedCodes`) of the `qrcodegenerator` lineage, run in-process. It picks one charset for the whole text (ISO-8859-1 when lossless, else UTF-8 with an ECI in every symbol) and XORs those bytes once, the parity definition this library follows. Do not pin below 3.2.0, because 3.1.0 writes parity 0 on every set |
| CodeGlyphX 3.2.0 (NuGet, pinned) | encode + decode, Structured Append | - | - | verified | On 3.2.0, `regenerate-structured-append` writes every committed fixture unchanged but its `generatorVersion`. Explicit-parts Structured Append encoder (`EncodeStructuredAppend`) of the `codeglyphx` lineage, run in-process. It picks each part's version independently and writes Kanji mode for JIS X 0208 text with no ECI. Its parity is the XOR of the whole text's bytes as it encodes them, so the same text gets another parity than in the balancing lineage (176 against 6 for the Japanese set, 8 against 139 for Latin-1). The gate checks both against the bytes carried |
| zxing-cpp reader, Structured Append | decode | - | - | verified | Reports `SequenceIndex` (0-based), `SequenceSize` and `SequenceId` (the parity as a decimal string). `Bytes` holds the raw segment bytes the gate XORs. Its writer cannot produce Structured Append, because the bundled libzint has no `structapp` |
| Structured Append encode interop (`spot-check-structured-append`, ZXingCpp 0.5.2) | encode, read back by three lineages | - | - | verified | The seven corpus texts under seven option variants: single, `Optimal`, boost, forced UTF-8 ECI, UTF-8 with BOM, and `AllowKanji` under `Single` and under `Optimal`. zxing-cpp, ZXing.Net and CodeGlyphX read all 275 symbols with the position, count, parity and text this library's decoder reports. All 30 comparable parities equal those of QrCodeGenerator 3.2.1's balanced sets for the same text and level, and a Kanji set is held to the XOR of its Shift_JIS bytes (176 for the Japanese text). This library refuses the sixteen-symbol set at version 2-L under the variants that need an ECI header in every symbol. ZXing.Net keeps a byte order mark in `Text`. The check fails a planted UTF-8 set carrying 176 or Kanji set carrying 6 |
| [zxing-cpp](https://github.com/zxing-cpp/zxing-cpp) (via [ZXingCpp](https://www.nuget.org/packages/ZXingCpp) 0.5.7, zxing-cpp 3.2.3, pinned) | read + write | read | read | verified | On 0.5.7, `spot-check-microqr` reads 18 of 18 symbols and `spot-check-rmqr` 444 of 444, `probe-creator` and `probe-rmqr` give what this row records, and `regenerate`, `regenerate-structured-append` and `regenerate-fnc1` write every committed fixture unchanged but its `generatorVersion`. It is the Micro QR and rMQR sanity gate, and its `Extra("Version"/"EcLevel"/"DataMask")` supplies their manifests' external metadata (M1's implicit level reads as "L"). For rMQR it reports `"R7x43"`…`"R17x139"` (the `RmQRVersion` member spelling), `"M"`/`"H"` and mask `"4"` (rMQR's single mask is Standard QR mask pattern 4), verified on all 64 libzint version × ECC symbols and on qrtool rMQR output. For Byte-mode UTF-8 without ECI, `Text` gets a legacy charset guess while `Bytes` holds the exact UTF-8 bytes, and the wrapper offers no charset hint. The official .NET wrapper bundles native binaries, so no external toolchain is needed |
| [Zint](https://zint.org.uk/) (libzint via ZXingCpp `BarcodeCreator`) | encode | encode | encode | verified | zxing-cpp's writer is libzint, compiled into the same pinned native binary. As an encoder lineage it counts as zint, independent of this library. For Micro QR, `Options = "version=N,ecLevel=X"` is honored and `ToImage(Scale=1, AddQuietZones=false)` is module-exact. It rejects UTF-8 Micro QR input and transliterates Latin-1 diacritics, so zint-lineage payloads are ASCII. For rMQR (`probe-rmqr`), `version=1..32` maps to R7x43…R17x139 in height-major order (the ISO version index + 1, 32/32 verified by output dimensions), `version=33..38` gives fixed height 7/9/11/13/15/17 with automatic width, `ecLevel=M|H` is honored, and all 64 version × ECC symbols round-trip through the zxing-cpp reader |
| [qrcode2 / qrtool (Rust)](https://docs.rs/qrcode2) | encode | encode | encode | verified | The `qrtool` 0.13.2 prebuilt binary, the Windows x64 or the Linux x64 build, pinned by version + SHA-256 (`tools/get_qrtool.cs`). The two builds print the same symbols. Its `--type ascii` output is module-exact, so no image parsing is involved. It writes Micro QR at every version, ECC and mode including UTF-8 (M1's detection-only level is requested as `l`, because the qrcode crate models it as L), rMQR at all 32 versions × M/H with `--mode` honored, and Kanji mode (the Kanji row). Its rMQR output agrees with the tables in [rMQR Encoder](rmqr-encoder.md) in dimensions, capacities, format information and leading bit streams. With no `-v` it picks the version with the fewest modules, as libzint and this library's default do. On rMQR symbols 11 or more modules high, qrtool 0.13.2 never writes the last h − 10 modules of the placement walk (column 1, rows 8 to h − 3), so the last block's final ECC codeword loses its lowest (h − 10 − remainder) bits. zxing-cpp still reads every such symbol, correcting the one codeword error. All other codewords, the format copies and the remainder bits match the spec-derived encoding, and libzint symbols match byte for byte. Encoder-side oracle tests tolerate exactly this defect for the qrtool lineage, and decoder tests expect `ErrorsCorrected` = 1 (not 0) on the affected qrtool fixtures. Its R17x43-M has a second, uncorrectable defect. It differs from libzint's and this library's matrices (which agree byte for byte) in about 88 modules, and no reader decodes it. R17x43-H has only the tail defect. The image decode sweep excludes R17x43 from the qrtool lineage |
| rmqrcode-python | - | - | encode | claimed | Not independently confirmed yet. Verify before relying on it |
| Kanji mode, per lineage (`probe-kanji`, ZXingCpp 0.5.2) | zxing-net + qrtool | qrtool | qrtool | verified | ZXing.Net writes Kanji when the requested charset is Shift_JIS and every character is JIS X 0208 double-byte, and reports `Mode.KANJI` itself. .NET resolves Shift_JIS only after `CodePagesEncodingProvider` is registered, and ZXing.Net caches the lookup in static initializers, so the tool registers the provider before any encoding. qrtool's `--mode kanji` takes raw Shift_JIS bytes through `--read-from` (UTF-8 input fails) and is refused for M1 and M2. libzint cannot write Kanji. The wrapper's `From(string)` rejects every non-ASCII input, and `From(byte[])` writes Byte mode with ECI 20. zxing-cpp exposes a Kanji segment's `Bytes` as raw Shift_JIS, not UTF-8, so for these fixtures the sanity gate compares against Shift_JIS, not `payloadUtf8Hex`. JIS X 0208 and CP932 disagree on seven cells (`probe-kanji-sweep`, `kanji-sweep.tsv`) |
| Kanji encode interop (`spot-check-kanji`, ZXingCpp 0.5.2) | encode, read back by four readers | encode, read back by zxing-cpp | encode, read back by zxing-cpp | verified | This library (with `AllowKanji`) wrote all 6,872 encoder cells. Standard QR at 1-L, 13-L and 27-L (the 8-, 10- and 12-bit counts) was read by this library, zxing-cpp, ZXing.Net and CodeGlyphX. Micro QR at M3-L and M4-L and rMQR at R7x43-M, R7x59-M, R9x139-M and R17x139-M (counts of 2, 3, 6 and 7 bits) were read by this library and zxing-cpp. Every reader returned every symbol's text exactly. ZXing.Net found one 27-L symbol only with the pure-barcode hint, a detection miss, not a misread. ASCII `\` and `~` in Byte runs beside Kanji runs read as `\` and `~` in every reader, never as the JIS X 0201 ¥ and ‾. A Kanji segment after ECI 26 splits the readers. This library, ZXing.Net and CodeGlyphX read JIS X 0208 there. zxing-cpp drops every charset a mode set once the symbol has an ECI, so a symbol with an ECI anywhere loses its Kanji segments. ISO/IEC 18004:2015 is on zxing-cpp's side (an ECI governs the bytes of every mode). All four readers read the same segment with no ECI, which is what this library writes. By hand, the iPhone Camera app (iOS 26.5) read all six phone-test symbols as written. An Android 17 phone's own QR scanner and Google Lens read none of the Kanji symbols but read ECI 26 UTF-8. So Kanji is never written beside an ECI header, and Kanji mode is written only on request ([When Kanji mode is written](qrcode-symbologies.md#when-kanji-mode-is-written)) |
| FNC1, per lineage (`probe-fnc1`, ZXingCpp 0.5.2) | libzint and ZXing.Net write first position, CodeGlyphX both positions. zxing-cpp reads both, ZXing.Net reads first position | - | libzint and CodeGlyphX write first position. zxing-cpp reads both positions | verified | libzint (`gs1`) takes bracketed `[01]…` or parenthesized `(01)…` AI syntax. It refuses an unknown or malformed AI, a wrong length, an empty field and a raw separator, and writes every other linter failure (the GS1 data row says why). It writes FNC1 before an ECI header. For Micro QR it ignores the option and writes the bracketed text as plain text (`]Q1`). ZXing.Net's `GS1_FORMAT` hint takes the element string with U+001D separators and writes the ECI header first, the standard's order. It does not double a literal `%`, so its `123%` reads as `123` GS in every reader. Its reader reports `]Q3`, and `]Q4` under an ECI, and reads first position only. On second position it returns an empty text or throws `NullReferenceException`. CodeGlyphX writes both positions in Standard QR (`EncodeGs1`, and `Fnc1Mode` with `Fnc1ApplicationIndicator`) and first position in rMQR from bracketed syntax, through a validator that refuses a separator after a fixed-length AI. It writes FNC1 before an ECI header. It doubles a literal `%` but writes the separator pairs GS GS and GS `%` into one Alphanumeric segment as `%%` and `%%%`, which every reader reads as `%` and `%` GS. It writes an application indicator outside the standard's ranges (164) without an error, and zxing-cpp then returns no result. zxing-cpp reads both positions in both symbologies with `TextMode.Plain`, because the default `HRI` mode formats GS1 data as `(AI)` text. Its `SymbologyIdentifier` omits the ECI offset (`]Q3` with `HasECI` true where ZXing.Net reports `]Q4`), but `BytesECI` starts `]Q4` or `]Q6` when the symbol has an ECI header. In second position its text starts with the indicator as the standard transmits it. Both rMQR writers' GS1 symbols read as `]Q3` GS1, so rMQR indicator `101` is FNC1 in first position in two writers and the reference reader. zxing-cpp reads `110` as second position, and neither rMQR writer produces it |
| GS1 data, per oracle (`regenerate-gs1`, ZXingCpp 0.5.2) | the data layer, no symbol: the Syntax Engine console app, CodeGlyphX, libzint and the zxing-cpp reader | - | - | verified | The [GS1 Barcode Syntax Engine](https://github.com/gs1/gs1-syntax-engine) 1.4.1 console app (`gs1encoders-cpp-app.exe`, Apache-2.0, pinned by SHA-256 in `tools/get_gs1_syntax_engine.cs`) is the reference, one process per input. `--syndict` loads the committed dictionary 2026-01-27, so no verdict depends on its embedded table. `--version` reports the library's build date, not 1.4.1. The fixtures use its defaults, the requisite check on and the unknown-AI, zero-suppressed-GTIN and convenience-alpha flags off. CodeGlyphX 2.1.0 (`Gs1Validator`, `Gs1DigitalLink`) names dictionary 2026-01-27 and URI Syntax 1.6.0. libzint through ZXingCpp's `gs1` option is given the corpus's `Bracketed` inputs only. zint 2.16.0 reports every linter finding it does not refuse (check digit, character set, date, pairing) as `ZINT_WARN_NONCOMPLIANT` while writing the symbol, and the wrapper exposes no warning, so libzint's verdict in a fixture means only that a symbol was written. libzint reads an AI of two to four digits by its numeric value and writes the digits as typed, so an AI typed with a leading zero passes as the AI its value names, and the symbol can mean something else. Under such an AI the extra zeros count as the field's data, so an empty field can pass, and a separator after a variable-length field can be dropped. libzint also writes text that starts with `http://` or `https://`, in all lowercase or all uppercase, without checking it as a URI, and refuses other text that does not start with an AI. Its bracketed parser treats every AI starting with 23 as predefined length (a legacy of ISO/IEC 24724 Table D.1), so it writes no separator after AI 235. zxing-cpp's `TextMode.HRI` table cites dictionary 2025-12-08 and formats `(01)0952…` without a space |
| FNC1 encode, this library (`spot-check-fnc1`, ZXingCpp 0.5.2) | encode, read back by zxing-cpp and ZXing.Net | - | - | verified | 24 texts (the FNC1 corpus's data, the two examples of ISO/IEC 18004 6.4.8, adversarial `%` and separator sequences, each indicator form, FNC1 beside an ECI header) under `Single` and `Optimal` at the four levels, 192 symbols. zxing-cpp (`TextMode.Plain`) read all 192 with the mode's identifier, GS1 content for first position, and the text, with the indicator before it in second position. ZXing.Net read 124 of the 128 first-position symbols. The four it missed are two symbols, at 4 and 8 pixels a module, that it reads under every mask but the one chosen, so the misses are its reader's |
| FNC1 encode, this library, rMQR (`spot-check-fnc1`, ZXingCpp 0.5.2) | encode, read back by zxing-cpp | - | - | verified | The same 24 texts as rMQR symbols under `Single` and `Optimal` at M and H, 94 symbols (the two of the longest text at H fit no rMQR symbol and are reported as skipped). zxing-cpp (`RMQRCode`, `TextMode.Plain`) read all 94 with the mode's identifier, GS1 content for first position, the ECI flag and the text. ZXing.Net has no rMQR reader |
| FNC1 encode at scale, this library (`sweep-fnc1`, ZXingCpp 0.5.2) | encode, read back by zxing-cpp and ZXing.Net | - | encode, read back by zxing-cpp | verified | Generated texts under FNC1 (GS1 element strings from the Syntax Dictionary, `%` and U+001D sequences, mixed-mode runs, Latin-1, kana and Kanji), each as a Standard QR and an rMQR symbol under `Single` and `Optimal`, with the other options drawn at random. Two runs, 2,000 texts under seed 20261013 and 20,000 under seed 88172645463325252. zxing-cpp read all 7,702 and all 76,765 symbols with the mode's identifier, GS1 content for first position, the ECI flag and the text, and this library's decoders returned the text and the mode for the same symbols. ZXing.Net read 2,542 of 2,560 and 26,025 of 26,216 Standard QR symbols in first position, and it reads every one it missed with its detector skipped, so the misses are its detector's. Two faults planted in the Alphanumeric writers make a run of 300 texts fail |
| GS1 symbols, this library (`spot-check-gs1`, ZXingCpp 0.5.2) | encode, read back by zxing-cpp | - | encode, read back by zxing-cpp | verified | The 985 distinct bracketed and element string inputs of the GS1 fixtures through the generator entry points of `FeatherQR.Gs1`, which take 670 of them and refuse 315. Every size form answers as the data layer's verdict and the core's sizing say, 9,850 answers with none differing. `CreateGs1` wrote each of the 670 as a Standard QR and an rMQR symbol under `Single` and `Optimal` at level M, and zxing-cpp read all 2,680 with `]Q3`, GS1 content, no ECI header, the element string, and the (AI) text `TryToHri` gives, compared without this library's `\(` escape. `CreateGs1DigitalLink` wrote the 625 inputs a URI can carry in both symbologies, and zxing-cpp read all 1,250 with `]Q1`, text content, no ECI header and the URI. Each of six planted faults ends the run with exit code 1 |
| BoofCV (Java) | decode | decode | - | claimed | Candidate additional decode oracle. Not evaluated |

ZXing.Net and zxing-cpp descend from the same ZXing lineage, so they count as one independent implementation family, not two. Zint and the Rust crates are separate lineages. zxing-cpp's reader and the libzint writer share one native binary but are algorithmically independent codebases, so a create-then-read round trip within that binary still exercises two lineages.

zxing-cpp corrects rMQR at full Reed-Solomon strength, with no reserved misdecode-protection codewords `p`. ISO/IEC 23941 Table 8's capacity column is paywalled, so whether rMQR reserves `p` as ISO/IEC 18004 Table 9 does for Micro QR is measured against zxing-cpp. `probe-rmqr-capacity` damages a symbol of each of the 64 version × ECC combinations until this library's capacity saturates in every Reed-Solomon block. zxing-cpp decodes all 64 at saturation and none one error past it, so it reserves no `p` this library ignores, and this library's capacity is not too low. This is evidence from the reference implementation, not a reading of the standard, so the Correction cap decision in [rMQR Decoder](rmqr-decoder.md) stays open until someone reads Table 8.

zxing-cpp is the only maintained OSS decoder for Micro QR and rMQR. ZXing Java/.NET, rqrr (Rust) and gozxing (Go) do not read them, and BoofCV (Java) reads Micro QR only. Encoder verification therefore rests on one external decode lineage plus specification-derived vectors and the in-repo extraction tests, a structural limit rather than a tooling gap. Decoder verification has no such limit, because several independent encoder lineages (zint, Rust qrcode2) generate its fixture corpus.

Oracles must be pinned and obtainable without fragile, environment-dependent builds. NuGet packages, prebuilt static binaries and Rust tools' prebuilt release binaries qualify, and building C++/Python toolchains on dev machines or CI does not. Under this toolchain policy the Micro QR and rMQR fixture generators are libzint (via the pinned ZXingCpp package) and qrtool (prebuilt binary, pinned by version + checksum). The GS1 data oracle is the GS1 Barcode Syntax Engine 1.4.1 console app, a prebuilt release asset pinned by version and SHA-256, with its source and the Syntax Dictionary release fetched as shallow clones pinned by commit (`tools/get_gs1_syntax_engine.cs`), since the vectors they hold are data, not a build. Docker-pinned builds remain a fallback.

## Why

### Why the corpus sits where it does among the test layers

The corpus is one of five test layers, each catching a failure mode the others cannot.

- Module-matrix conformance is the primary oracle: fixed matrices with pinned masks, compared before any image is involved. It is the only layer that can fail when encoder and decoder share a wrong interpretation, which no round-trip test can detect by construction.
- This corpus covers external symbol → this library's decoder. The other direction, this library's encoder → external decoder, is tested separately. A single round trip through one external tool proves neither half on its own.
- Image degradation tests exercise detection and sampling deterministically (rotation, blur, noise, perspective) on symbols whose matrix the layers above have shown to be good.
- Fuzz targets hold properties over inputs nobody chose. The layers above hold the cases someone thought of, so an input outside every plan meets a check only here. See [The fuzz layer](#the-fuzz-layer).
- Physical scanners are acceptance, never proof. A phone failing to read a spec-conformant symbol is an interoperability fact, not a specification violation, so it can inform a decision but must never gate one. That is why no physical test suite exists (see the scope table in [qrcode-symbologies.md](qrcode-symbologies.md#scope-decisions)).

Two structural rules follow. Sampling and payload decoding need a testable boundary, so the matrix-level decoder entry points let an image failure trace to "sampled the wrong matrix" or "decoded the right matrix wrongly" instead of one opaque false. The coverage cross-product is cut by design, because version × mode × ECC × payload × degradation is unbounded. Matrix-level conformance is exhaustive, payload and degradation coverage focuses on boundaries, and anything larger is left to the fuzz workflow and manual runs rather than pull-request CI.

### Why the fuzz targets build their symbols

Random modules, pixels and serialized bytes stop at the format information or the error correction, so they exercise the refusal and nothing behind it. A target builds the symbol through the library's own stages and leaves only the part under test arbitrary, which puts every case in front of the code that reads it. Coverage feedback was not taken for the same reason: it does not pass error correction without that builder, and behind it the state left to search is small.

A fixed seed would run the same cases on every pull request and find nothing after its first run. A new seed can fail a pull request that did not cause the finding, which is accepted: the failure names the case, and the case is a defect on main too.

The case generator is the tests' own. The runtime's seeded generator gives related sequences for related seeds, and cases are seeded by consecutive indexes.

### Why ZXing.Net is the first generator

ZXing.Net is already a pinned test dependency, runs in-process and needs no external toolchain, so the harness rests on it for Standard QR. Generators that need a toolchain join through `IFixtureGenerator` without touching the harness.

### Why fixtures assert the decode direction only

Two conformant encoders may produce different final matrices, because mask selection and mode segmentation are implementation choices, not normative outputs, so matrix equality with an external fixture is not a valid encoder-conformance test. The Kanji fixtures are the exception. A single Kanji segment at a fixed version and level has one valid stream, and with the manifest's mask (rMQR has one) one valid matrix, so this library's symbol of the same text must equal the fixture module for module, except qrtool's rMQR tail modules. The corpus verifies this library's decoder against external symbols. Its encoder is verified by external decoders (ZXing.Net cross tests in CI, and zxing-cpp through the hand-run spot checks above, since no CI job runs it) and, for Micro QR and rMQR, by spec-derived matrix tests where the manifest pins the mask.

### Why fixtures are committed rather than generated in CI

Committed fixtures keep PR CI self-contained and deterministic (no Rust/C++/Python toolchains), and turn fixture drift into a reviewable diff instead of a silent side effect of a dependency upgrade.

## Lessons learned

### Generators and oracles

- Fixtures come from ZXing.Net's internal `ZXing.QrCode.Internal.Encoder`, not the public `BarcodeWriter`, because it returns the core matrix with its mask, where the public path scales and pads to a pixel size. The mask lets the tests assert that this library's format-information decode reproduces the generator's choice, a much stronger check than payload equality.
- A committed external symbol is not automatically a byte-exact oracle. The sanity gate passes qrtool's rMQR tail defect, because zxing-cpp silently corrects it, and only the encoder-side final-message comparison finds it. Where the reader corrects errors, cross-lineage agreement decides.
- The ZXingCpp wrapper passes only a creator's native handle to its call and frees the native options in the creator's finalizer. A collection during the call can then free them under libzint, and the process dies with an access violation it cannot catch. So callers hold the creator through the call, since holding only the writer's options is not enough. The fixture tool makes every such call through `ZXingCppCalls`.
- The sweep still runs the libzint creator in a worker process, as a guard against any other native fault. A case dropped after repeated worker deaths gets a row saying so and fails the run, because its images are no longer the set other runs have.
- An oracle's column that moves between runs of one build is a reason to suspect the harness before the oracle. The ZXingCpp wrapper before 0.5.4 handed the native reader an unpinned pointer to the caller's pixels and freed its image view and reader options in finalizers. A package that held neither showed a reader's counts changing from run to run and a creator dying in native code. The tools pin the buffer and keep the objects until the results are taken. Compare this library's columns between trees, and take the oracle's from more than one run.
- A reader check must confirm what it is reading. A text meant for a Kanji plan can be written as UTF-8 and read correctly while proving nothing, so the Kanji check requires zxing-cpp's raw bytes to be the text's Shift_JIS encoding.
- An oracle's "validates" is a claim about its return value. libzint's GS1 mode runs the linters and writes the symbol anyway, so a validation claim is tested with invalid input.
- A clone's working tree is not the upstream file. `git clone` under `core.autocrlf=true` rewrites text to CRLF, so the fetch script clones with `core.autocrlf=false`, and the imported files are marked `-text`.

### Corpus files

- Regenerating fixtures on Windows rewrites working-copy files with LF endings. When content is unchanged the only diff is line-ending churn (`git diff --ignore-cr-at-eol` is empty). Restore such no-op rewrites instead of committing them.
- The zxing-cpp sample sets are small because that repository recompressed them, so all eight sets are committed rather than fetched.
- The corpus import stays at zxing-cpp's 7e51e7b. Its samples at 2c3dcfe add only one photograph, of four Structured Append symbols, and otherwise rename and merge sets, so a re-import would move the files the decode tests read.
- Expected texts must reach the tool as committed. The corpus's `.txt` files are marked `-text`, but an older checkout can keep CRLF working copies, and a multi-line text then grades every read as another text. `git ls-files --eol` shows such files as `i/lf w/crlf`. Delete and check them out again.
- A tool's `\u` escapes can be written out as the characters, U+FEFF among them, which no reading of the text shows. Print the code points of a new file before trusting it. A lone surrogate stays an escape in a source literal, because saved as a character it becomes U+FFFD and the literal still compiles.
- A golden test that saves the sample it cannot find passes when its own input is wrong, so a missing sample fails on CI.

### Measuring against other readers

- A corpus someone else collected finds the class nobody here drew. The synthetic kinds came from failure classes this project knew, so none drew a lighting gradient, the largest cause on photographs.
- A stand-in renderer is checked against real readers before a test trusts it. A shadow depth picked to make this library fail can be one no reader reads in every direction, and as a test assertion it would set a target no reader meets.
- A yardstick saturates. A sweep where both readers read everything ranks nothing, so the next round needs sets where they fail.
- Level totals hide the leads. Two readers level on a set can each read many photographs the other does not, so readers are compared image for image.
- A candidate is ranked on the set that holds its class. A reduced-scale search reads none of a set of small photographs and many of a set of large ones.
- A pooled row hides where a limit lies. A mixed kind is split by strength and version, and one parameter switched off at a time, before it is read as a class.
- A renderer's geometry is tested where it has a closed form before its read rates are believed.
- A sweep's expectation is computed from the text, not from the family that drew it. Content drawn as "beyond ASCII" can be kana alone, which the library writes in Kanji mode with no ECI header.

### Tests, faults and timing

- A check is shown to fail, with a fault planted, before its pass is recorded.
- A premise must hold per case, or the case tests nothing.
- A render built to read one way is read the way the decoder samples it. A test of a read made one way is shown to fail with that way removed.
- A check that duplicates a rule can be the only thing that rule's planted fault meets, so a check that catches nothing of its own is removed.
- A test of a caller's room looks at the count returned, not only at the results the caller's span holds.
- A fuzz property that accepts any argument exception passes a length check off by one, because the range check the write then meets throws one too. The case states which arguments are refused, and an argument exception for any other is a failure.
- A fuzz mutation that cannot pass a check never tests what the check guards. Each planted fault a target misses is a mutation the target lacks.
- A rule that moves no read on part of a set is checked on the whole of it before it is kept. A rule that skips what a pass reads is measured on the images that pass is for, such as uneven light for the regional pass.
- A draw that throws is a draw the set lacks. A set states what it holds, version by version, before its figures are used, and a draw skips only a text that does not fit.
- A worst case over a render set moves between runs of one tree while the median holds. A comparison checks the median and 95th percentile, and the worst only against its spread.
- A timing test compares calls, not loops. Taking the calls in turn and comparing medians puts a machine stall in one call, which moves neither median.
- A parity test of a named tier is gated on instruction support, not on the dispatch's fast-PEXT check, so the BMI2 placement also runs where PEXT and PDEP are microcoded and only slower.
- A test that rewrites the file it checks outside CI corrupts a mutation run, because the tool restores only the source. `tools/mutation_check.cs` runs the tests with `CI` set, so they only assert. The value is not `true`, which would make the tests of stale netstandard builds fail instead of skip.
