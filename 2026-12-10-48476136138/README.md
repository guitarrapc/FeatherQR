# Cross-language benchmark, 2026-12-10

FeatherQR 2.0.0-rc.2 at [f9b7ab8](https://github.com/guitarrapc/FeatherQR/commit/f9b7ab819d43dcaad3842840313b0e1fd931ced4) on `cross-language-accuracy`, [Actions run 48476136138](https://github.com/guitarrapc/FeatherQR/actions/runs/48476136138). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 21 | 7.0.0-1020-azure | .NET 10.0.15 linux-arm64 | `sha256:565ab27eb22f` | [accuracy.md](linux-arm64/accuracy.md), [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | Intel(R) Xeon(R) 6975P-C | 33 | 30 | 7.0.0-1018-aws | .NET 10.0.15 linux-x64 | `sha256:5f467a0b98cd` | [accuracy.md](linux-x64/accuracy.md), [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.

## linux-arm64, Neoverse-N2

![linux-arm64 summary](linux-arm64/charts/summary.svg)

![linux-arm64 time](linux-arm64/charts/time.svg)

![linux-arm64 encode](linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](linux-arm64/charts/decode-image.svg)

![linux-arm64 accuracy](linux-arm64/charts/accuracy.svg)

![linux-arm64 accuracy-boofcv](linux-arm64/charts/accuracy-boofcv.svg)

## linux-x64, Intel(R) Xeon(R) 6975P-C

![linux-x64 summary](linux-x64/charts/summary.svg)

![linux-x64 time](linux-x64/charts/time.svg)

![linux-x64 encode](linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](linux-x64/charts/decode-image.svg)

![linux-x64 accuracy](linux-x64/charts/accuracy.svg)

![linux-x64 accuracy-boofcv](linux-x64/charts/accuracy-boofcv.svg)
