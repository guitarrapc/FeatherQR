# Cross-language benchmark, 2026-12-31

FeatherQR 2.0.0-rc.3 at [35b1da7](https://github.com/guitarrapc/FeatherQR/commit/35b1da7be90a2e571b3df2fcea8b06ccc33d42fb) on `claude/project-thread-m3onk1`, [Actions run 52927603616](https://github.com/guitarrapc/FeatherQR/actions/runs/52927603616). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 23 | 7.0.0-1020-azure | .NET 10.0.16 linux-arm64 | `sha256:f24c11033de4` | [accuracy.md](linux-arm64/accuracy.md), [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | AMD EPYC 7763 64-Core Processor | 33 | 33 | 7.0.0-1020-azure | .NET 10.0.16 linux-x64 | `sha256:06597ae994ae` | [accuracy.md](linux-x64/accuracy.md), [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.

## linux-arm64, Neoverse-N2

![linux-arm64 encode](linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](linux-arm64/charts/decode-image.svg)

![linux-arm64 summary](linux-arm64/charts/summary.svg)

![linux-arm64 time](linux-arm64/charts/time.svg)

![linux-arm64 accuracy](linux-arm64/charts/accuracy.svg)

![linux-arm64 accuracy-boofcv](linux-arm64/charts/accuracy-boofcv.svg)

## linux-x64, AMD EPYC 7763 64-Core Processor

![linux-x64 encode](linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](linux-x64/charts/decode-image.svg)

![linux-x64 summary](linux-x64/charts/summary.svg)

![linux-x64 time](linux-x64/charts/time.svg)

![linux-x64 accuracy](linux-x64/charts/accuracy.svg)

![linux-x64 accuracy-boofcv](linux-x64/charts/accuracy-boofcv.svg)
