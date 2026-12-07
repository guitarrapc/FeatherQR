---
name: test-first-development
description: Mandatory test-first workflow for all implementation, modification, and bug fix tasks in this project. Covers red-green test cycle, regression tests, benchmark verification, spec updates, equivalence-class coverage, and Playground (WASM) verification. Applies whenever code under src/ is added or changed.
---

# Test-First Development

**Mandatory for every task that adds or modifies code under `src/`.** Skip it only when the change is limited to documentation, configuration, samples, or CI workflow metadata with no production behavior change.

## Workflow

1. **Red.** Before any production code, write a test for the new or corrected behavior and run it to see it fail.
2. **Green.** Write the minimum production code that passes it, then run the full suite with `dotnet test`. Every test must pass before you go on.
3. **Widen coverage.** Add edge cases for a feature, and the remaining [equivalence classes](#classification-logic-equivalence-classes) for classification logic.
4. **Benchmark** a hot-path change ([Benchmarks](#benchmarks)).
5. **Update specs** when observable behavior changes ([Specs](#specs)).

## Test projects

| Project | Checks | Run |
|---|---|---|
| `tests/FeatherQR.Tests` | TUnit suite for FeatherQR, FeatherQR.SkiaSharp, and FeatherQR.Gs1 | `dotnet test` |
| `tests/FeatherQR.Playground.Tests` | Playground `wwwroot` scripts | `node --test tests/FeatherQR.Playground.Tests/*.test.mjs` |
| `tests/FeatherQR.AotAnalysis` | NativeAOT warnings, and SIMD tiers and their parity for each build class | CI `aot-analysis` job |
| `tests/FeatherQR.WasmReport` | SIMD tiers and their parity on WebAssembly | CI `wasm-simd` job |

The TUnit suite reaches only the SIMD tier this machine's CPU takes. A lower tier is reached only by a parity test that calls it directly.

TUnit takes `--treenode-filter`, not `--filter`:

```shell
dotnet test --project tests/FeatherQR.Tests --treenode-filter /*/*/QRCodeDecoderRoundTripTest/RoundTrip_Numeric*
```

## Test rules

- Follow the naming and data sources of the test files beside the change.
- Test integration behavior through the public API. Test kernels through internal entry points (`InternalsVisibleTo`), never by reflection on private methods.
- Assert the observable matrix, decode result, or rendered output.
- A SIMD kernel, a fast path, or any optimization that has a simpler reference needs a `*ParityTest`. The reference must not share the production algorithm.
- Compare collections with `IsEquivalentTo(expected, CollectionOrdering.Matching)`. Without an ordering it compares as a multiset, so a mirrored bitmap passes, and it is super-linear on large arrays.
- When a bug is about accepting externally generated symbols, cross-validate with ZXing.Net (`QRCodeDecoderZXingCrossTest`).
- An image decoder change that moves reads follows "Image decode sweep" in `.github/docs/specs/qrcode-test-fixtures.md`.
- Size a heavy test's data against planted faults with `tools/mutation_check.cs`, not by feel.

## Classification logic: equivalence classes

For decision logic (version selection, mask scoring, format-information decode, finder acceptance, decode-status routing, tier gates), build the truth table of the inputs that affect the decision, and write at least one test per combination. Cover the false positives, which are the class most often missed. A decode acceptance rule gets at least as many negative cases as positive ones, because a false decode costs more trust than a false rejection. A fix for one false positive or negative still builds the full table first.

## Benchmarks

For a hot-path encode, decode, image-render, or SIMD change, run the benchmark for the changed area on `main` and on the change. Mean and Allocated must not grow by more than 10%.

```shell
cd src/FeatherQR.Benchmark
dotnet run -c Release -- --filter "*QRCodeDecodeEndToEnd*"
```

## Specs

Update the specs the change touches (`.github/docs/README.md` lists them), `docs/migration.md` for a public API change, and `docs/data-capacity.md` for a capacity change. A decode stage or retry that is added, removed, or reordered also needs `dotnet run tools/decode_figures.cs -- .github/docs/images` and a check of each figure against the code. Specs hold WHAT and WHY, not HOW.

## Playground (`src/FeatherQR.Playground`)

The WASM host, the page in a browser, and SkiaSharp's native relink have no automated test. SkiaSharp links native code only on publish, so publish, serve `publish/playground/wwwroot`, and check the change by hand. `-c Release` adds AOT and trimming. Publish to a clean output directory each time, because stale fingerprinted assets can break the build. Do not pass `-r browser-wasm`, because it propagates to the multi-targeted library.

```shell
dotnet workload install wasm-tools

# Fast inner loop (no AOT)
dotnet publish src/FeatherQR.Playground/FeatherQR.Playground.csproj -c Debug -p:PlaygroundSoftFingerprint=true -o publish/playground

# Production-like (AOT + trimming)
dotnet publish src/FeatherQR.Playground/FeatherQR.Playground.csproj -c Release -p:PlaygroundSoftFingerprint=true -o publish/playground
```
