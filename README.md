# Cross-language benchmark results

Every run of the `Cross-language benchmark` workflow, newest first. [The spec](https://github.com/guitarrapc/FeatherQR/blob/main/.github/docs/specs/qrcode-cross-language-benchmark.md) describes what is measured and how to read it: only ratios within one run are results, since a hosted runner's CPU model changes between jobs.

## 2027-01-01: FeatherQR 2.0.0 on `main`

[The run](2027-01-01-53115237554/README.md) has the reports these charts are drawn from.

### linux-arm64, Neoverse-N2

![linux-arm64 encode](2027-01-01-53115237554/linux-arm64/charts/encode.svg)

![linux-arm64 decode-matrix](2027-01-01-53115237554/linux-arm64/charts/decode-matrix.svg)

![linux-arm64 decode-image](2027-01-01-53115237554/linux-arm64/charts/decode-image.svg)

![linux-arm64 summary](2027-01-01-53115237554/linux-arm64/charts/summary.svg)

![linux-arm64 time](2027-01-01-53115237554/linux-arm64/charts/time.svg)

![linux-arm64 accuracy](2027-01-01-53115237554/linux-arm64/charts/accuracy.svg)

### linux-x64, AMD EPYC 7763 64-Core Processor

![linux-x64 encode](2027-01-01-53115237554/linux-x64/charts/encode.svg)

![linux-x64 decode-matrix](2027-01-01-53115237554/linux-x64/charts/decode-matrix.svg)

![linux-x64 decode-image](2027-01-01-53115237554/linux-x64/charts/decode-image.svg)

![linux-x64 summary](2027-01-01-53115237554/linux-x64/charts/summary.svg)

![linux-x64 time](2027-01-01-53115237554/linux-x64/charts/time.svg)

![linux-x64 accuracy](2027-01-01-53115237554/linux-x64/charts/accuracy.svg)

## Runs

| Date | FeatherQR | Commit | Branch | Machines | Actions run |
|---|---|---|---|---|---|
| [2027-01-01](2027-01-01-53115237554/README.md) | 2.0.0 | [41b969c](https://github.com/guitarrapc/FeatherQR/commit/41b969c0417f3863b3c83ee520abc35b812000cc) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 7763 64-Core Processor | [53115237554](https://github.com/guitarrapc/FeatherQR/actions/runs/53115237554) |
| [2026-12-31](2026-12-31-52937036862/README.md) | 2.0.0-rc.3 | [fd38e47](https://github.com/guitarrapc/FeatherQR/commit/fd38e479faade01a44fa6ea5513aefe23f568cd2) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 9V74 80-Core Processor | [52937036862](https://github.com/guitarrapc/FeatherQR/actions/runs/52937036862) |
| [2026-12-31](2026-12-31-52927603616/README.md) | 2.0.0-rc.3 | [35b1da7](https://github.com/guitarrapc/FeatherQR/commit/35b1da7be90a2e571b3df2fcea8b06ccc33d42fb) | `claude/project-thread-m3onk1` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 7763 64-Core Processor | [52927603616](https://github.com/guitarrapc/FeatherQR/actions/runs/52927603616) |
| [2026-12-22](2026-12-22-50953083070/README.md) | 2.0.0-rc.3 | [0df5e03](https://github.com/guitarrapc/FeatherQR/commit/0df5e034d5c561976a8d31bb43bce43e9081ff27) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 9V45 96-Core Processor | [50953083070](https://github.com/guitarrapc/FeatherQR/actions/runs/50953083070) |
| [2026-12-14](2026-12-14-49243819183/README.md) | 2.0.0-rc.2 | [20bacc9](https://github.com/guitarrapc/FeatherQR/commit/20bacc9e4d92d8735029cbb03dadf9247aa92221) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 7763 64-Core Processor | [49243819183](https://github.com/guitarrapc/FeatherQR/actions/runs/49243819183) |
| [2026-12-10](2026-12-10-48476136138/README.md) | 2.0.0-rc.2 | [f9b7ab8](https://github.com/guitarrapc/FeatherQR/commit/f9b7ab819d43dcaad3842840313b0e1fd931ced4) | `cross-language-accuracy` | linux-arm64 Neoverse-N2<br>linux-x64 Intel(R) Xeon(R) 6975P-C | [48476136138](https://github.com/guitarrapc/FeatherQR/actions/runs/48476136138) |
| [2026-12-08](2026-12-08-48151019924/README.md) | 2.0.0-rc.2 | [c0386ed](https://github.com/guitarrapc/FeatherQR/commit/c0386ed279efbda66423c5bbba471ccb91789685) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 9V45 96-Core Processor | [48151019924](https://github.com/guitarrapc/FeatherQR/actions/runs/48151019924) |
| [2026-12-08](2026-12-08-48103857066/README.md) | 2.0.0-rc.2 | [ce96756](https://github.com/guitarrapc/FeatherQR/commit/ce967560a428e15fe4eefef22a0b3b7734d657a9) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 7763 64-Core Processor | [48103857066](https://github.com/guitarrapc/FeatherQR/actions/runs/48103857066) |
| [2026-12-02](2026-12-02-46791783206/README.md) | 2.0.0-rc.1 | [702f2b0](https://github.com/guitarrapc/FeatherQR/commit/702f2b08e50322f840417c5bbf960da7983a5621) | `benchmark-refresh` | linux-arm64 Neoverse-N2<br>linux-x64 Intel(R) Xeon(R) 6975P-C | [46791783206](https://github.com/guitarrapc/FeatherQR/actions/runs/46791783206) |
| [2026-10-06](2026-10-06-37392043344/README.md) | 2.0.0-preview.4 | [b6db98b](https://github.com/guitarrapc/FeatherQR/commit/b6db98bf0730cc9239fa13fcfdd4e79ec2c823ea) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 7763 64-Core Processor | [37392043344](https://github.com/guitarrapc/FeatherQR/actions/runs/37392043344) |
| [2026-10-05](2026-10-05-37340573682/README.md) | 2.0.0-preview.4 | [08c4b48](https://github.com/guitarrapc/FeatherQR/commit/08c4b489157f5da2da58deb64250a3acb8ba0af6) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 9V45 96-Core Processor | [37340573682](https://github.com/guitarrapc/FeatherQR/actions/runs/37340573682) |
| [2026-10-05](2026-10-05-37321094156/README.md) | 2.0.0-preview.4 | [1df5b10](https://github.com/guitarrapc/FeatherQR/commit/1df5b10aef939a25386f8abe0e5becbb77bc0720) | `main` | linux-arm64 Neoverse-N2<br>linux-x64 AMD EPYC 7763 64-Core Processor | [37321094156](https://github.com/guitarrapc/FeatherQR/actions/runs/37321094156) |
