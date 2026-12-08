# Cross-language benchmark, 2026-12-02

FeatherQR 2.0.0-rc.1 at [702f2b0](https://github.com/guitarrapc/FeatherQR/commit/702f2b08e50322f840417c5bbf960da7983a5621) on `benchmark-refresh`, [Actions run 46791783206](https://github.com/guitarrapc/FeatherQR/actions/runs/46791783206). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 17 | 7.0.0-1020-azure | .NET 10.0.15 linux-arm64 | `sha256:2ee680829a01` | [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | Intel(R) Xeon(R) 6975P-C | 33 | 26 | 7.0.0-1018-aws | .NET 10.0.15 linux-x64 | `sha256:71092b27652d` | [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.

## linux-arm64, Neoverse-N2

![linux-arm64 summary](linux-arm64/charts/summary.svg)

![linux-arm64 time](linux-arm64/charts/time.svg)

![linux-arm64 encode](linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](linux-arm64/charts/decode-image.svg)

## linux-x64, Intel(R) Xeon(R) 6975P-C

![linux-x64 summary](linux-x64/charts/summary.svg)

![linux-x64 time](linux-x64/charts/time.svg)

![linux-x64 encode](linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](linux-x64/charts/decode-image.svg)
