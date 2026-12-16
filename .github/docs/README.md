# Documentation Index

This is the only index of the design documents under `.github/docs/`, which are written for contributors. User documentation (usage, migration, capacity tables) is in [docs/](../../docs/).

[docs_authoring_guidelines.md](docs_authoring_guidelines.md) gives the authoring rules, document types and naming conventions.

## Design principles

| Document | Covers |
|---|---|
| [DESIGN.md](DESIGN.md) | Library design principles (English + Japanese) |

## Specs (`specs/`)

This folder holds design records and spec-to-code maps for shipped behavior, organized symbology-first.

| Document | Type | Covers |
|---|---|---|
| [qrcode-symbologies.md](specs/qrcode-symbologies.md) | Architecture record | Symbology model, shared vs per-symbology components, API and data-model direction, scope decisions |
| [qrcode-simd-tiers.md](specs/qrcode-simd-tiers.md) | Generated tables | The SIMD tier each kernel runs on each build: the builds in each build class, what each class leaves to the CPU, the tier key, every kernel's tiers and cells. A test renders the tables from `SimdTiers.cs` |
| [standardqr-spec-map.md](specs/standardqr-spec-map.md) | Spec-to-code map | Standard QR pipeline vs ISO/IEC 18004 |
| [standardqr-encoder.md](specs/standardqr-encoder.md) | Design record | Standard QR encoder scope and decisions (mixed-mode segmentation, Structured Append, FNC1, Kanji on request for text that JIS X 0208 holds, ECI policy) |
| [standardqr-decoder.md](specs/standardqr-decoder.md) | Design record | Standard QR decoder scope, input tiers, input envelope, decode figures, decisions, lessons learned |
| [qrcode-test-fixtures.md](specs/qrcode-test-fixtures.md) | Design record | Committed fixture corpus, manifest schema, external-oracle capability matrix, the image decode sweep, the fuzz layer and the rules a decoder change meets |
| [qrcode-cross-language-benchmark.md](specs/qrcode-cross-language-benchmark.md) | Design record | Speed against readers and writers outside .NET (zxing-cpp, libzint, quirc, zbar, libqrencode, the Rust crates, the JVM readers, Go) and the benchmark project's .NET libraries: one protocol and collector for every language's CLI, whole-process timing as an outside check, one Docker image for linux-x64 and linux-arm64, the CI workflow, where results are kept ([`benchmark-results` branch](https://github.com/guitarrapc/FeatherQR/tree/benchmark-results)) and how they are charted and shown in the Playground, and lessons on measuring |
| [qrcode-gs1-data.md](specs/qrcode-gs1-data.md) | Design record | The `FeatherQR.Gs1` package: GS1's QR carriers, the AI table generated from the GS1 Barcode Syntax Dictionary and how a new release is noticed and shipped, the checks, `(AI)` text and Digital Link URIs in both directions, the read after a decode, the generator entry points, cost policy, scope, decisions and lessons |
| [microqr-spec-map.md](specs/microqr-spec-map.md) | Spec-to-code map | Micro QR encoding and decoding pipelines vs ISO/IEC 18004 |
| [microqr-decoder.md](specs/microqr-decoder.md) | Design record | Micro QR decoder scope (matrix and image level), single-finder image path, decode figures, decisions, lessons learned |
| [rmqr-spec-map.md](specs/rmqr-spec-map.md) | Spec-to-code map | rMQR pipeline vs ISO/IEC 23941 (encoder, rendering, matrix decoder and image detection implemented) |
| [rmqr-encoder.md](specs/rmqr-encoder.md) | Design record | rMQR encoder API, oracle-verified symbol parameter tables, decisions, verification record (spec-first) |
| [rmqr-decoder.md](specs/rmqr-decoder.md) | Design record | rMQR decoder scope (matrix and image level), image detection design (format-first, sub-finder anchored, gated perspective search), decisions including the open Table 8 misdecode-protection reading, lessons |

## Plans (`plans/`)

Plans hold forward-looking strategy. After implementation, durable decisions move into `specs/` and the plan is deleted, not kept as a parallel history.

| Document | Covers |
|---|---|
| [image-read-gap-plan.md](plans/image-read-gap-plan.md) | The images other readers read and this library does not: a regional contrast floor, a threshold from the symbol's own finders, dark modules broken by light gaps, a version 25 symbol read as 24, erasures from module levels in the error correction. Its research is in [plans/references/image-read-gap-probes.md](plans/references/image-read-gap-probes.md) |
