# Cross-language benchmark, 2026-12-08

FeatherQR 2.0.0-rc.2 at [ce96756](https://github.com/guitarrapc/FeatherQR/commit/ce967560a428e15fe4eefef22a0b3b7734d657a9) on `main`, [Actions run 48103857066](https://github.com/guitarrapc/FeatherQR/actions/runs/48103857066). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 21 | 7.0.0-1020-azure | .NET 10.0.15 linux-arm64 | `sha256:7ad61c818acb` | [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | AMD EPYC 7763 64-Core Processor | 33 | 30 | 7.0.0-1020-azure | .NET 10.0.15 linux-x64 | `sha256:acc2479e0bd9` | [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.

## linux-arm64, Neoverse-N2

![linux-arm64 summary](linux-arm64/charts/summary.svg)

![linux-arm64 time](linux-arm64/charts/time.svg)

![linux-arm64 encode](linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](linux-arm64/charts/decode-image.svg)

## linux-x64, AMD EPYC 7763 64-Core Processor

![linux-x64 summary](linux-x64/charts/summary.svg)

![linux-x64 time](linux-x64/charts/time.svg)

![linux-x64 encode](linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](linux-x64/charts/decode-image.svg)
