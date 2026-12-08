# Cross-language benchmark, 2026-10-05

FeatherQR 2.0.0-preview.4 at [08c4b48](https://github.com/guitarrapc/FeatherQR/commit/08c4b489157f5da2da58deb64250a3acb8ba0af6) on `main`, [Actions run 37340573682](https://github.com/guitarrapc/FeatherQR/actions/runs/37340573682). Only ratios within one run are results, as [the spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) explains.

| Architecture | CPU | Entries | CLIs | Kernel | Runtime | Image | Reports |
|---|---|---:|---:|---|---|---|---|
| linux-arm64 | Neoverse-N2 | 33 | 11 | 6.17.0-1022-azure | .NET 10.0.12 linux-arm64 | `sha256:712ad5e18e55` | [cold.md](linux-arm64/cold.md), [run.md](linux-arm64/run.md) |
| linux-x64 | AMD EPYC 9V45 96-Core Processor | 33 | 16 | 6.17.0-1022-azure | .NET 10.0.12 linux-x64 | `sha256:70e7a1cafaad` | [cold.md](linux-x64/cold.md), [run.md](linux-x64/run.md) |

Each architecture folder also holds every report's JSON, gzipped. The collector's `agree` command reads two `run.json` files.
