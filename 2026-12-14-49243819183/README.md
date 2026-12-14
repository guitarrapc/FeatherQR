# Cross-language benchmark, 2026-12-14

FeatherQR 2.0.0-rc.2 at [20bacc9](https://github.com/guitarrapc/FeatherQR/commit/20bacc9e4d92d8735029cbb03dadf9247aa92221) on `main`, [Actions run 49243819183](https://github.com/guitarrapc/FeatherQR/actions/runs/49243819183). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 22 | 7.0.0-1020-azure | .NET 10.0.15 linux-arm64 | `sha256:91a792f168c8` | [accuracy.md](linux-arm64/accuracy.md), [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | AMD EPYC 7763 64-Core Processor | 33 | 32 | 7.0.0-1020-azure | .NET 10.0.15 linux-x64 | `sha256:1f03ea0b44c7` | [accuracy.md](linux-x64/accuracy.md), [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.

## linux-arm64, Neoverse-N2

![linux-arm64 summary](linux-arm64/charts/summary.svg)

![linux-arm64 time](linux-arm64/charts/time.svg)

![linux-arm64 encode](linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](linux-arm64/charts/decode-image.svg)

![linux-arm64 accuracy](linux-arm64/charts/accuracy.svg)

![linux-arm64 accuracy-boofcv](linux-arm64/charts/accuracy-boofcv.svg)

## linux-x64, AMD EPYC 7763 64-Core Processor

![linux-x64 summary](linux-x64/charts/summary.svg)

![linux-x64 time](linux-x64/charts/time.svg)

![linux-x64 encode](linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](linux-x64/charts/decode-image.svg)

![linux-x64 accuracy](linux-x64/charts/accuracy.svg)

![linux-x64 accuracy-boofcv](linux-x64/charts/accuracy-boofcv.svg)
