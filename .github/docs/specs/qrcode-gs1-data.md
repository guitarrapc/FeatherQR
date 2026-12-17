# GS1 Data

This record covers the `FeatherQR.Gs1` package: the application identifier (AI) table generated from the GS1 Barcode Syntax Dictionary and how it is kept current, the checks the GS1 General Specifications define, `(AI)` text and GS1 Digital Link URIs in both directions, the read after a decode, and the GS1 entry points the package adds to the Standard QR and rMQR generators. The bit stream below it, FNC1 and the `%` rule, is in [standardqr-encoder.md](standardqr-encoder.md), [rmqr-encoder.md](rmqr-encoder.md) (FNC1) and the two decoder records. Why the layer is a package of its own is in [qrcode-symbologies.md](qrcode-symbologies.md) (Package architecture, Why four packages under a new name). Its oracles and its fixture corpus are in [qrcode-test-fixtures.md](qrcode-test-fixtures.md). The README's GS1 section is the user's guide.

## What

### GS1's carriers in the QR family

GS1 uses two QR carriers, and they need different things. The rules below are from the General Specifications Release 26.0, the Digital Link URI Syntax 1.7.0 and the 2D Barcodes at Retail POS Implementation Guideline 1.1.0. The General Specifications were read through GS1 Portugal's copy of the PDF, whose identity with the official file was not confirmed.

- GS1 QR Code carries an element string behind FNC1 in first position and is transmitted as `]Q3` (5.7, Table 5-2). It is not a retail point-of-sale option. It takes no ECI, Structured Append or Kanji mode (5.7.2, 5.7.3). A separator is written as GS or `%` and always transmitted as GS (7.8.4). The quiet zone is 4X on every side (5.7.4.2), which is Standard QR's default.
- QR Code with a Digital Link URI is plain QR with no FNC1, transmitted as `]Q1` (5.10). It is the retail carrier, and at retail the URI is uncompressed (GSCN 22-309). The retail guideline sets the end of 2027 as a goal for the move to 2D at the point of sale, not a mandate.
- Micro QR is "not supported in the GS1 system" (5.7.1). rMQR is not a GS1 carrier. Release 26.0 does not mention rMQR or ISO/IEC 23941, and the GSCN index of 2013 to 2026 has no entry for it.

GS1 data is ASCII (CSET 82, 39 and 64, 7.11). With `EciMode.Default` the encoders write no ECI header or Kanji segment for ASCII text, and Structured Append refuses FNC1. `CreateGs1` writes FNC1 in first position, no ECI header and no Kanji segment under both segmentations. Tests hold this over the corpus cases whose verdict agrees with the pinned fixture year, in rMQR for the inputs that fit.

### The data layer

The element string, with U+001D as the separator, is the hub. Every conversion is one hop to or from it, and it is the form the FNC1 encoder takes and the decoders return. A Digital Link URI goes into a symbol as plain text.

```text
(AI) text ── FromHri ──┐                       ┌── ToHri ──> (AI) text
                       ▼                       │
DL URI ── FromDigitalLink ──> element string (GS as U+001D) ── ToDigitalLink ──> DL URI
                                  │           ▲
              Fnc1 = FirstPosition│           │ info.Fnc1.IsFirstPosition
                                  ▼           │
                QRCodeGenerator / RmQRCodeGenerator / decoders
```

| Member | From and to | Checks |
|---|---|---|
| `TryFromHri` | `(AI)` text to an element string | every check, pairings included |
| `TryToDigitalLink` | an element string to a URI, under an optional stem | every check, pairings included, and what a URI can carry |
| `TryToHri` | an element string to `(AI)` text | what splitting needs, unknown AIs read |
| `TryFromDigitalLink` | a URI to an element string | what reading needs: the URI's structure, and what the element string needs to split back into the same elements |
| `TryValidate` | an element string | every check |
| `EnumerateElements` | an element string to its AIs and values as spans | what splitting needs |
| `TryRead` | a decoder's text and its `Fnc1Mode` to `(AI)` text | what reading needs |
| `CreateGs1`, `CreateGs1DigitalLink` | `(AI)` text or an element string to a symbol | every check, pairings included |

- No `Try` form throws for any input text, which a fuzz test holds over every conversion and the read. Rejected data comes back as a `Gs1Error`, and an invalid Digital Link stem is a configuration error that throws. The span forms allocate nothing, which a Release-only test holds, and each has a `TryGet…Length` twin that gives the exact length after the same checks.
- The AI table is generated from the GS1 Barcode Syntax Dictionary, release 2026-01-27, by a test that fails on drift. It is byte span data with no allocation and no static constructor. The dictionary is committed under the test fixtures with its license and provenance. It is Apache-2.0, so this package carries `THIRD-PARTY-NOTICES.md` and the core packages carry nothing. The General Specifications' two frozen tables, AI length by the first two digits (Table 7-5) and the predefined element string lengths (Table 7-6), are hand-coded and cross-checked against the dictionary.
- The 34 linters the dictionary names are managed code, held to the reference linters' own unit tests, which also settle a rule the text leaves open. The code lists the dictionary file lacks (ISO 3166, ISO 4217, media types and package types) come from the reference linters' sources at the same tag.
- One split serves every reader and check. An AI's length comes from its first two digits, so an AI newer than the table is still read. Only an element string of predefined length (Table 7-6) is read by its length, known AI or not, because that table is frozen and a newer AI under prefixes 31 to 36 or 41 is written with no separator after it. A separator inside that window cuts the value short. Every other value, a fixed-length format such as (8005) included, runs to the next separator and has its length checked after, because the General Specifications require a separator after it (7.8.6.2). A reader that took the format's length would pass a missing separator in silence. One separator after any value is consumed whether or not the AI needed it (7.8.6.3), and a separator at the start or two in a row is refused.
- `TryValidate` runs every check in the Syntax Engine's order and agrees with the engine on every comparable fixture. Beside the dictionary's pairings it runs the engine's rule that a digital signature (8030) signs a serialised key, so (253), (255) and (8003) must carry their optional serial component when (8030) is present.
- The rules between elements take time in proportion to the length of the text and allocate nothing, because the generator entry points run them on text of any length.
- Two-digit years resolve to the century within -49 to +50 years of the current year (7.12), read from the clock. The reference linter compiles a fixed pivot year instead, and the two agree on every vector until 2050, when a YY of 00 leaves the window.
- The (AI) text form (`TryToHri`, `TryFromHri` and their span forms) is `(AI)value` pairs with nothing between them. A literal `(` in a value is written `\(` and a `\` as `\\`, because a decoded symbol can hold a `\`, and unescaped it would let a value run into the next pair when the text is read back. A blank after the closing parenthesis is an invalid character in the value, although GS1's HRI style allows one. Building places a separator after every element but the last unless its AI is of predefined length (7.8), and never reorders the elements. Its errors point into the caller's text, escapes included, and a pairing error names the whole pair. A short destination is reported only for data that passes.
- The Digital Link form (`TryToDigitalLink`, `TryFromDigitalLink` and their span forms) is URI Syntax 1.7.0, uncompressed. Building writes the canonical form. The first primary key leads, with the qualifier sequence that matches the most elements among those that leave only data attributes for the query, and the query lists each AI once in lexical order. The stem is `https://id.gs1.org` unless one is given, and a stem that is not an http or https prefix throws. Reading takes any stem and follows the Syntax Engine's parser, with four departures that [qrcode-test-fixtures.md](qrcode-test-fixtures.md) lists. Numeric query keys are AIs, an unknown one is refused, and other keys are ignored. Of a value, reading checks only a predefined length and that no escape decodes to a control character, and leaves the rest to `TryValidate`. The table decides which AIs a URI may carry (Decisions). A compressed URI is refused by a heuristic on its last path segment, asked only after no key was found, so no valid URI can hit it.
- A caller-supplied stem with a bracketed host must hold an IPv6 address under RFC 3986 section 3.2.2, with an optional dotted-decimal IPv4 tail, and a malformed address throws `ArgumentException`. Zone identifiers are not supported.
- `TryRead` is the decode side's one entry, so no decoder gained a GS1 member. It gives the (AI) text from the element string under FNC1 in first position and from the Digital Link URI otherwise. It checks only what reading needs, so an element string with a wrong check digit still reads, and a view that presents the data as GS1 data runs `TryValidate` beside it.

### The dictionary and its updates

- `Gs1ElementString.DictionaryRelease` names the release the table came from, so a caller refused with `UnknownAi` on building can tell an AI newer than the package from a typo. The table is compiled in, so an older dictionary means an older package (Not supported).
- In every other respect the design is closed to a dictionary release. AIs, flags, pairings, qualifier sequences and code lists are generated data. Past releases changed each of these, renamed and added linters, and changed the file's own syntax. A new or renamed linter stops the generator and a changed syntax stops the parser, instead of passing in silence. The reference vectors imported with the dictionary make a changed rule fail before the code follows, and the counts of entries and AIs are pinned. The steps of an update are in the header of `tools/get_gs1_syntax_engine.cs`, beside the pins they change.
- The dictionary's releases are date tags. Since 2025 there has been one a year, at the end of January, after the General Specifications release ratified that month. Before that there were several a year, so a mid-year release can still carry an urgent change.
- The four packages stay in lockstep, so an update, which changes `FeatherQR.Gs1` alone, ships all four at a minor version. Leaving the lockstep would mean changing `check_package_deps` and the release workflow for a release that comes about once a year.
- `.github/workflows/gs1-dictionary.yaml` notices a release. It runs monthly, compares the newest date tag of the dictionary's repository with the release the generated table names, and opens one issue for each release that differs, whether that issue is later closed or not. A reminder each February would miss a mid-year release. GitHub disables a public repository's scheduled workflows after 60 days with no activity in the repository, and a disabled check notices nothing until it is enabled again.

### Generator entry points

- The package adds `CreateGs1` and `CreateGs1DigitalLink` to the Standard QR and rMQR generators in each form of `Create`, as extension members with `Gs1QRCodeGenerator` and `Gs1RmQRCodeGenerator` as the named fallback. `CreateGs1` writes the data as an element string with FNC1 in first position, and `CreateGs1DigitalLink` writes its Digital Link URI as plain text. The symbol is the one `Create` writes for the same string and options, and the core gained no member.
- `CreateGs1DigitalLink` takes the stem as an optional parameter after the options. Its data form with the options and no stem keeps a bare `default` or a target-typed `new()` as the third argument on the options, as the generators promise for `Create(text, level, default)`, where it would otherwise select the destination form.
- Text whose first character is `(` is (AI) text, and other text is an element string, since an element string starts with an AI's digit. One rule serves both forms, where a second set of members would double the surface. (AI) text gets its separators placed. An element string is checked and written as given, redundant separators included, because a caller who wrote it chose them and a reader tolerates them.
- Data that fails a check throws `Gs1FormatException`, a `FormatException` that carries the `Gs1Error` placed in the caller's text. When a URI cannot carry data given as (AI) text, the place is mapped back to the pair, and a missing primary key covers the whole text. The exception is not serializable, because the serialization constructor is obsolete on the modern targets and would serve only .NET Framework code that lets the exception cross an application domain.
- `CreateGs1` sets the FNC1 mode itself, so it takes `Fnc1` at its default or first position and refuses second position. It also refuses an `EciMode` other than `Default`, since a GS1 QR Code takes no ECI, and the rMQR form keeps that rule. `CreateGs1DigitalLink` refuses any FNC1 mode, because a scanner would read a URI under FNC1 as an element string. A wrong option is reported before wrong data, the order `Create` keeps between an option and content that does not fit. The size forms throw for an option and for data as the `Create` forms do, and answer `false` only for content that does not fit, as the core's size forms do. A destination form names its own size form when the destination is too small, because `Create`'s message names a sizing member that sizes the text as plain text and so answers for another symbol.
- The destination and size forms allocate nothing while the shared pool holds an array of the size asked for, which on .NET Framework stops at 1,048,576 characters. The URI's buffer stops one character past the symbol's capacity (Lessons learned). A URI that fills it is longer than any symbol holds, so every `Create` form reports it, after the options, as content that does not fit (an `ArgumentException` naming no parameter), and the size forms answer `false`. The builder checks the data before it writes, so a short buffer never hides the data's error.
- The entry points run the data layer's checks on text of any length, except that the two `TryGetRequiredBufferSizeGs1` forms answer `false` from the length alone for text no symbol holds, which does not fit whatever it holds. That is more than 7,089 characters of element string in Standard QR and 361 in rMQR, and twice that of (AI) text, which sheds at most half its length on the way. The other members cannot do the same, because a `Create` form owes the caller the data's error before the fit's, and a Digital Link URI can be far shorter than its text.
- rMQR is not a carrier GS1 lists, so the rMQR members say so in their documentation. They refuse nothing, because the layer does not see the symbol and readers do read GS1 rMQR. Micro QR has no entry point, since it has no FNC1 mode and GS1 excludes it.

### Not supported

| Out of scope | Why | Revisit when |
|---|---|---|
| Scanner transmission strings (a `]Q3` prefix, keyboard-wedge forms) | The decoder reports the FNC1 mode instead, and an AIM symbology identifier follows from the mode and from whether the reader transmits under the ECI protocol (the FNC1 and GS1 row of the scope table in [qrcode-symbologies.md](qrcode-symbologies.md)) | A request for an AIM symbology identifier member |
| Data titles and non-HRI text (`GTIN`, `BEST BEFORE`) | They would add the titles to the table, and the General Specifications make them optional (4.14) | A caller's request |
| Compressed Digital Link URIs, resolvers and `linkType` | The legacy compression is frozen at Digital Link 1.1.4 and superseded by a separate EPC binary standard, and retail requires the uncompressed form | A caller's request to read compressed URIs |
| A switch that turns the pairing check off | Members that build run every check. Some of the General Specifications' own examples show an attribute without its key, as a second symbol on the item would, and they are refused | A caller who needs to build data split across carriers |
| A dictionary loaded at run time | It would decide what the library accepts and builds, and would put a file parser in reach of untrusted input | None. An older dictionary is an older package |
| GS1 DataMatrix, GS1-128 and DataBar | This library does not draw them | A symbology added to the library |
| Print guidance (X-dimension, print grade) | GS1 sets it per application. The README says only that the default quiet zone is GS1's | A caller's request |

The scheme and host of a Digital Link URI are case-insensitive, so an uppercase stem would let Alphanumeric mode carry it under `Optimal`. That waits until the Digital Link standard's view and phone readers are checked.

### Costs

The entry points add the data layer's work to an encode and nothing else. Under `Optimal` they plan the element string with the FNC1 program ([FNC1](standardqr-encoder.md#fnc1) in the Standard QR record). `TryToDigitalLink` scans the text once for each distinct AI it writes into the query, and the dictionary's AIs bound that count. Stack buffers stay zero-initialized, as [standardqr-encoder.md](standardqr-encoder.md) decides for the encoder, so a refusal still pays for clearing them.

## Why

A layer that stopped at FNC1 would miss retail, which uses Digital Link URIs in plain QR. Reading GS1 data needs the AI table as much as checking it does, because an element of predefined length carries no separator, so formatting a decoded symbol as `(AI)` text needs the lengths. Writing is where a caller goes wrong. An encoder that takes any element string cannot tell a missing separator from a long value, so it writes a wrong symbol with no error. FNC1 decode is safe without the layer, and FNC1 encode is not.

The table is generated because a hand-maintained table drifts, and a generated one changes only when the pinned release does. A hand-written table would not avoid the license notice, because a transcription of the same file is the same derivative work. In its own package the notice costs the core nothing.

A reader accepts AIs newer than its table, because an AI's length follows from its first two digits (Table 7-5) and GS1 says the predefined lengths (Table 7-6) "will remain unchanged". The Syntax Engine reads them the same way when it permits unknown AIs. A builder refuses them, because when building an unknown AI is more likely a typo than a new AI.

The pairing rules are checked per symbol although the dictionary defines them over all the carriers on an item. A per-symbol check can refuse data that is valid on the item, such as a QR with batch and expiry beside a linear barcode with the GTIN. The members that build follow the Syntax Engine, which checks pairings by default, and the refusals this costs carry a revisit condition (Not supported).

The generators take `(AI)` text and place the separators themselves, because an encoder that takes an element string behind a flag lets a missing separator through. Writers that place the separators can still drop a few, as the [oracle capability matrix](qrcode-test-fixtures.md#oracle-capability-matrix) records. The entry points run every check and set FNC1 themselves, so a caller needs to know nothing of the GS1 format and cannot forget the option. Composing the conversion with the FNC1 option on `Create` is not used for that reason. A reader owes only the mode, so the decoders gained no member, and `TryRead` serves every decode entry point without multiplying with them.

## Decisions

| Decision | Choice | Revisit when |
|---|---|---|
| The entry type's name | `Gs1ElementString`, after the hub every member converts to or from. Every public type carries the `Gs1` prefix, as `Fnc1Mode` carries `Fnc1`. A type named `Gs1` fails to compile (CS0234) for a caller inside another `FeatherQR` namespace, where the simple name binds to the namespace, and that is where this repository's tests and the Playground live | - |
| `Try` forms only on the data layer | No throwing `FromHri` or `ToDigitalLink`. The generator entry points take `(AI)` text directly, so a throwing conversion had no caller a `Try` form does not serve | - |
| Sizing the span forms | An exact-length `TryGet…Length` twin for each, named after the member it sizes, beside a documented bound. The decoders' `GetMaxDecodedLength` exists because their bound is not a function of the input, which it is here. Named after the output, two twins would collide, since two members produce an element string | - |
| The error | `Gs1Error`, a kind with an offset and a length, and `Gs1FormatException` from the one-line forms, derived from `FormatException` as `UriFormatException` is. A caller can point at the bad element, and an existing `catch (FormatException)` still works | - |
| A check digit and a check character pair | Two kinds, `InvalidCheckDigit` and `InvalidCheckCharacterPair`, because the message opens with the kind's name. The length at fault cannot choose the sentence, since a value too short for a pair is a single character, as a check digit is. So a one-character (8013) value such as `A` passes the character set check and returns `ValueTooShort` | - |
| `DictionaryRelease` | A static property, not a constant, so it is read from the package in use rather than inlined into the caller at compile time | - |
| Repeated AI in a URI | Refused, equal values included, as the Syntax Engine refuses it. URI Syntax 1.7.0 says the last value wins (3), but the engine is GS1's reference and a reader that drops data in silence is the worse default | - |
| Two primary keys in one element string | The first in element-string order leads the URI, as in the Syntax Engine | - |
| AIs the standard lists and the dictionary does not flag | Refused in a URI until the dictionary flags them ((7041), (8040) to (8043), which URI Syntax 1.7.0 lists). The flags are the dictionary's to give, both dictionary-driven oracles refuse them, and the next release the table is regenerated from lifts them | - |

## Lessons learned

### GS1 data

- A reference implementation's output shows its own dictionary release, not the standard, so a disagreement needs its release named before it is called a defect.
- A reader that converts must keep the split. Reading a URI value as it is would let `/01/123` through, and the element string `01123` splits as (01) with a value cut short, so `TryRead` could fail after `TryFromDigitalLink` succeeded.
- The URI Syntax ABNF gives lengths and character sets only. It leaves check digits and check character pairs to the General Specifications (4.5), so a value the ABNF derives, such as `(8013)ABC`, can still be refused.
- A buffer sized from the text is sized for nothing the text bounds. The text does not bound the URI, since an AI repeated with one value is written once, so the symbol's capacity bounds the URI buffer.
- A `ReadOnlySpan<ushort>` property written as a collection expression reads from a fresh array on every access on .NET 8. So the check character pair's primes are an array built once, and the allocation test validates a check character pair.

### API

- Check a built value before the join, not after. Validating the joined element string would report a value that overflows a predefined-length AI as an unknown AI at the overflow, because the joined string re-splits there.

### Oracles and tests

- The reference's unit tests are the cheapest complete oracle a linter can have. A list linter's tests name every code of its range, so the generated lists need no second transcription of ISO 3166 or ISO 4217.
- A join of bracketed text is not the element string the engine refused. Where the engine refused a value's length for a predefined AI, the join reparses into other elements, so a comparison checks that the join reads back into the same AIs before it asserts anything.
- A fixture's kind names the mode its oracle was run in, not what the text is. One bracketed fixture holds an element string, and the entry points take it as one.
- A range entry of Table 7-5, such as `91-99`, is one line and many prefixes.
- A file derived from its twin needs the twin's tests in full. A property shared by members behind one signature is held by one test over all of them.
- A pooled array keeps what the last test wrote in it, so a write one character short can pass when the array already holds the expected character. The edge tests of the stack buffer fill the pool's next array before each string form.

### Measuring

- A bound on the clock has to be measured on both sides in the build the suite runs in, Debug included, and holds only for the input shapes it runs. A shape is needed for each place a scan could meet what it looks for late.
- A test that shows by the clock that slow code did not run stops showing it when the code gets fast. The test of the size forms reads the pool's rent events instead.
- A probe that runs several versions of a class in one process compiles the methods they share once, with one profile. Each version is timed in a process of its own.
- A length twin is a second pass when a string form calls it, and a rent count does not show it. The string forms of `TryToHri` and `TryToDigitalLink` make one pass for a result that fits their stack buffer.
- A span form slower than the string form beside it is the sign of an exhausted inline budget. The JIT's inline-failure events name the reason.
- A benchmark's setup has to check each call's answer. Otherwise a row whose buffer is one separator short times a refusal.
