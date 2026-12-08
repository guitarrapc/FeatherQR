# Cross-language benchmark, 2026-10-05

FeatherQR 2.0.0-preview.4 at [1df5b10](https://github.com/guitarrapc/FeatherQR/commit/1df5b10aef939a25386f8abe0e5becbb77bc0720) on `main`, [Actions run 37321094156](https://github.com/guitarrapc/FeatherQR/actions/runs/37321094156). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 11 | 6.17.0-1022-azure | .NET 10.0.12 linux-arm64 | `sha256:98b1da4cfbe7` | [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | AMD EPYC 7763 64-Core Processor | 33 | 16 | 6.17.0-1022-azure | .NET 10.0.12 linux-x64 | `sha256:e7e6c402b858` | [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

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
