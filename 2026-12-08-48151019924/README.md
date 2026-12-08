# Cross-language benchmark, 2026-12-08

FeatherQR 2.0.0-rc.2 at [c0386ed](https://github.com/guitarrapc/FeatherQR/commit/c0386ed279efbda66423c5bbba471ccb91789685) on `main`, [Actions run 48151019924](https://github.com/guitarrapc/FeatherQR/actions/runs/48151019924). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 21 | 7.0.0-1020-azure | .NET 10.0.15 linux-arm64 | `sha256:64b00d91a5ec` | [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | AMD EPYC 9V45 96-Core Processor | 33 | 30 | 7.0.0-1020-azure | .NET 10.0.15 linux-x64 | `sha256:6f19dd3921e0` | [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.

## linux-arm64, Neoverse-N2

![linux-arm64 summary](linux-arm64/charts/summary.svg)

![linux-arm64 time](linux-arm64/charts/time.svg)

![linux-arm64 encode](linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](linux-arm64/charts/decode-image.svg)

## linux-x64, AMD EPYC 9V45 96-Core Processor

![linux-x64 summary](linux-x64/charts/summary.svg)

![linux-x64 time](linux-x64/charts/time.svg)

![linux-x64 encode](linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](linux-x64/charts/decode-image.svg)
