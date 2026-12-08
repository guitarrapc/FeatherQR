5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 28.87 | 26.10 | 25.18 to 27.31 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 29.59 | 24.15 | 22.83 to 26.85 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.32 | 0.23 | -0.70 to 0.89 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.03 | 0.57 | -0.16 to 0.96 | |
| encode/qr-numeric | fast_qr-default | default | 0.57 | 0.13 | 0.10 to 0.15 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.12 | 0.10 to 0.15 | |
| encode/qr-numeric | zxingcpp-default | default | 0.88 | 0.13 | 0.09 to 0.19 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.12 | 0.07 to 0.18 | |
| encode/qr-numeric | zint-default | default | 0.87 | 0.09 | 0.05 to 0.12 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 0.87 | 0.10 | 0.06 to 0.14 | |
| encode/qr-numeric | zxingcpp-net | jit | 26.69 | 1.54 | -0.39 to 3.90 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 28.11 | -0.08 | -3.16 to 4.29 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.23 | 8.18 | 5.36 to 12.03 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 28.07 | 20.75 | 19.50 to 21.86 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 28.44 | 21.03 | 19.42 to 23.35 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.08 | 0.20 | -0.22 to 0.56 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.07 | 0.54 | -0.16 to 1.03 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.57 | 0.07 | 0.04 to 0.13 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.07 | 0.03 to 0.16 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.90 | 0.09 | 0.04 to 0.13 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.10 | 0.04 to 0.12 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 76.39 | 3.16 | -0.60 to 5.57 | |
| decode-image/qr-numeric | featherqr-jit | jit | 28.29 | 40.98 | 36.88 to 42.88 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 27.69 | 41.96 | 40.65 to 44.26 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.14 | 0.40 | -0.15 to 0.86 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.26 | 0.32 | -0.12 to 0.80 | |
| decode-image/qr-numeric | rqrr-default | default | 0.61 | 3.14 | 3.09 to 3.24 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.60 | 2.06 | 2.01 to 2.12 | |
| decode-image/qr-numeric | zxingcpp-default | default | 0.97 | 0.17 | 0.13 to 0.20 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.98 | 0.16 | 0.13 to 0.20 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 27.04 | 3.70 | 2.51 to 7.45 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 27.60 | 3.26 | -0.38 to 6.63 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 172.53 | 32.61 | 25.94 to 39.95 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.11 | 12.20 | 9.20 to 17.59 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 28.93 | 27.49 | 23.27 to 29.85 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 29.38 | 26.93 | 24.11 to 31.36 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.14 | 0.64 | 0.07 to 1.06 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.16 | 0.43 | -0.29 to 0.74 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.56 | 0.14 | 0.11 to 0.16 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.13 | 0.11 to 0.15 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.90 | 0.16 | 0.11 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.17 | 0.14 to 0.23 | |
| encode/qr-alphanumeric | zint-default | default | 0.87 | 0.13 | 0.11 to 0.15 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.86 | 0.14 | 0.11 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 26.49 | 2.13 | 0.80 to 4.01 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 26.56 | 1.80 | 0.12 to 2.87 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.92 | 9.23 | 2.89 to 12.07 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 28.30 | 21.62 | 19.12 to 23.65 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 28.81 | 21.26 | 19.54 to 22.96 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.12 | 0.36 | -0.17 to 0.81 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.18 | 0.25 | -0.14 to 0.65 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.58 | 0.10 | 0.07 to 0.14 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.91 | 0.10 | 0.06 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.52 | 3.58 | -1.37 to 8.15 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 28.50 | 41.92 | 38.48 to 44.17 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 28.71 | 41.59 | 38.28 to 43.10 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.15 | 0.52 | 0.06 to 0.80 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.09 | 0.52 | -0.02 to 0.99 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.64 | 3.92 | 3.84 to 3.97 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.63 | 2.59 | 2.53 to 2.63 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.04 | 0.19 | 0.01 to 0.25 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.04 | 0.17 | 0.07 to 0.21 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 29.03 | 3.35 | 0.05 to 9.07 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 28.60 | 3.47 | -0.53 to 5.85 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 174.35 | 36.88 | 29.24 to 45.33 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.92 | 16.23 | 10.60 to 20.68 | |
| encode/qr-url | featherqr-jit | jit | 28.51 | 27.02 | 24.59 to 29.34 | |
| encode/qr-url | featherqr-jit-noavx | jit | 29.62 | 24.23 | 22.39 to 27.50 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.09 | 0.68 | 0.19 to 1.05 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.99 | 0.69 | 0.21 to 0.94 | |
| encode/qr-url | fast_qr-default | default | 0.56 | 0.16 | 0.13 to 0.19 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.15 | 0.13 to 0.16 | |
| encode/qr-url | zxingcpp-default | default | 0.90 | 0.20 | 0.18 to 0.23 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.21 | 0.16 to 0.26 | |
| encode/qr-url | zint-default | default | 0.87 | 0.16 | 0.13 to 0.18 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 0.85 | 0.16 | 0.13 to 0.20 | |
| encode/qr-url | zxingcpp-net | jit | 25.93 | 2.39 | 0.97 to 6.41 | |
| encode/qr-url | zxingcpp-net-own | jit | 26.67 | 1.26 | -2.20 to 6.01 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.54 | 9.85 | 4.98 to 14.58 | |
| decode-matrix/qr-url | featherqr-jit | jit | 28.43 | 21.76 | 19.86 to 23.71 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 27.83 | 21.82 | 20.73 to 23.30 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.09 | 0.35 | -0.02 to 0.81 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.10 | 0.33 | -0.05 to 0.88 | |
| decode-matrix/qr-url | rqrr-default | default | 0.58 | 0.18 | 0.15 to 0.20 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.18 | 0.15 to 0.21 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.90 | 0.09 | 0.04 to 0.12 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.10 | 0.08 to 0.13 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.65 | 6.92 | 2.40 to 12.07 | |
| decode-image/qr-url | featherqr-jit | jit | 28.40 | 41.32 | 37.95 to 45.50 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 28.60 | 41.05 | 38.82 to 44.60 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.12 | 0.41 | 0.04 to 0.97 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.10 | 0.47 | 0.02 to 0.87 | |
| decode-image/qr-url | rqrr-default | default | 0.64 | 4.27 | 4.19 to 4.33 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.63 | 2.88 | 2.81 to 2.93 | |
| decode-image/qr-url | zxingcpp-default | default | 1.04 | 0.17 | 0.14 to 0.24 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.03 | 0.19 | 0.14 to 0.21 | |
| decode-image/qr-url | zxingcpp-net | jit | 27.23 | 3.81 | 1.05 to 10.61 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 28.51 | 2.38 | -3.12 to 5.53 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 173.80 | 38.70 | 29.30 to 48.11 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.98 | 15.46 | 10.98 to 20.80 | |
| encode/qr-unicode | featherqr-jit | jit | 29.67 | 25.50 | 23.65 to 28.55 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 29.67 | 25.19 | 23.43 to 26.73 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.16 | 0.54 | 0.14 to 0.91 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.19 | 0.27 | -0.06 to 0.88 | |
| encode/qr-unicode | fast_qr-default | default | 0.55 | 0.16 | 0.12 to 0.20 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.16 | 0.13 to 0.18 | |
| encode/qr-unicode | zxingcpp-default | default | 0.88 | 0.27 | 0.23 to 0.31 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.27 | 0.21 to 0.32 | |
| encode/qr-unicode | zint-default | default | 0.86 | 0.21 | 0.17 to 0.26 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 0.88 | 0.20 | 0.11 to 0.26 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.82 | 25.61 | 20.55 to 31.05 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 27.82 | 22.06 | 20.38 to 24.72 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 28.20 | 22.26 | 20.82 to 23.35 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.19 | 0.30 | -0.19 to 0.71 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.02 | 0.44 | 0.09 to 0.83 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.58 | 0.29 | 0.25 to 0.33 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.30 | 0.27 to 0.33 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.89 | 0.10 | 0.06 to 0.16 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.11 | 0.07 to 0.19 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.12 | 18.37 | 13.90 to 23.87 | |
| decode-image/qr-unicode | featherqr-jit | jit | 27.68 | 43.32 | 39.49 to 45.34 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 29.28 | 42.28 | 39.44 to 45.36 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.20 | 0.38 | 0.04 to 0.73 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.17 | 0.25 | -0.07 to 0.54 | |
| decode-image/qr-unicode | rqrr-default | default | 0.66 | 4.68 | 4.62 to 4.76 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 3.26 | 3.21 to 3.32 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.07 | 0.22 | 0.17 to 0.28 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.07 | 0.20 | 0.18 to 0.24 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 28.00 | 3.39 | 2.16 to 4.74 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 28.28 | 4.31 | -2.35 to 9.40 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 172.13 | 46.52 | 35.57 to 57.47 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.67 | 26.22 | 20.10 to 31.98 | |
| encode/qr-wifi | featherqr-jit | jit | 29.37 | 26.51 | 24.53 to 29.95 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 29.67 | 25.11 | 22.79 to 27.79 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.05 | 0.70 | 0.46 to 0.98 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.20 | 0.57 | 0.30 to 1.04 | |
| encode/qr-wifi | fast_qr-default | default | 0.57 | 0.15 | 0.12 to 0.18 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.14 | 0.13 to 0.16 | |
| encode/qr-wifi | zxingcpp-default | default | 0.89 | 0.22 | 0.20 to 0.25 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.21 | 0.19 to 0.23 | |
| encode/qr-wifi | zint-default | default | 0.88 | 0.17 | 0.12 to 0.25 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 0.87 | 0.17 | 0.12 to 0.20 | |
| encode/qr-wifi | zxingcpp-net | jit | 27.81 | 1.29 | -2.10 to 4.15 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 27.59 | 1.81 | 0.03 to 3.71 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.69 | 10.21 | 3.44 to 14.72 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 28.81 | 21.61 | 19.00 to 24.40 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 28.77 | 21.85 | 19.23 to 23.79 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.07 | 0.31 | -0.02 to 0.57 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.21 | 0.20 | -0.13 to 0.56 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.58 | 0.18 | 0.14 to 0.22 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.18 | 0.14 to 0.20 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.91 | 0.09 | 0.05 to 0.13 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.08 | 0.03 to 0.12 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.99 | 7.24 | -1.02 to 12.75 | |
| decode-image/qr-wifi | featherqr-jit | jit | 28.71 | 41.89 | 38.88 to 45.03 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 28.98 | 43.41 | 40.47 to 46.22 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.31 | 0.47 | 0.09 to 0.96 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.31 | 0.21 | -0.23 to 0.77 | |
| decode-image/qr-wifi | rqrr-default | default | 0.65 | 4.27 | 4.21 to 4.37 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.63 | 2.89 | 2.84 to 2.97 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.06 | 0.20 | 0.14 to 0.25 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.20 | 0.15 to 0.24 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 29.28 | 3.30 | 1.56 to 6.01 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 29.76 | 1.63 | -1.73 to 4.48 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 175.51 | 38.79 | 28.94 to 50.44 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.88 | 14.76 | 6.58 to 19.88 | |
| encode/microqr-numeric | featherqr-jit | jit | 30.80 | 13.56 | 10.10 to 16.03 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 29.88 | 12.96 | 10.36 to 17.03 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.32 | 0.02 | -0.37 to 0.46 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.08 | 0.21 | -0.04 to 0.53 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.90 | 0.06 | 0.03 to 0.08 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.04 | 0.02 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 0.85 | 0.04 | 0.02 to 0.12 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 0.85 | 0.04 | -0.04 to 0.07 | |
| encode/microqr-numeric | zxingcpp-net | jit | 26.14 | 1.82 | -1.15 to 4.62 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 26.81 | 3.55 | -1.68 to 7.16 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 28.88 | 16.27 | 12.72 to 19.67 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 28.90 | 15.32 | 13.57 to 18.99 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.15 | 0.08 | -0.19 to 0.51 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.34 | -0.14 | -0.78 to 0.53 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.90 | 0.09 | 0.05 to 0.13 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.08 | 0.05 to 0.11 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 29.07 | 33.73 | 31.74 to 37.43 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 29.79 | 35.47 | 31.33 to 38.73 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.17 | 0.13 | -0.41 to 0.47 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.17 | 0.08 | -0.28 to 0.56 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.94 | 0.13 | 0.06 to 0.17 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.94 | 0.12 | 0.09 to 0.13 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 28.28 | 3.90 | -1.72 to 5.77 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 28.84 | 4.08 | -0.51 to 7.96 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 153.82 | 28.40 | 18.37 to 37.30 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 29.54 | 13.85 | 10.23 to 15.99 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 30.07 | 12.26 | 9.16 to 14.04 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.27 | 0.06 | -0.61 to 0.60 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.22 | 0.03 | -0.45 to 0.56 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.91 | 0.06 | 0.03 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.05 | 0.03 to 0.08 | |
| encode/microqr-alphanumeric | zint-default | default | 0.87 | 0.04 | 0.02 to 0.07 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.87 | 0.04 | 0.00 to 0.06 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 26.67 | 1.08 | -2.31 to 2.21 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 26.18 | 1.34 | -1.00 to 3.58 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 28.64 | 15.51 | 10.81 to 17.63 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.97 | 16.08 | 13.25 to 19.03 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.23 | 0.02 | -0.49 to 0.31 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.16 | 0.06 | -0.46 to 0.46 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.91 | 0.08 | 0.06 to 0.13 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.08 | 0.06 to 0.10 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 29.11 | 34.14 | 31.96 to 35.90 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.53 | 35.32 | 32.00 to 38.24 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.25 | 0.08 | -0.45 to 0.58 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.17 | 0.14 | -0.25 to 0.61 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.95 | 0.13 | 0.08 to 0.17 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.94 | 0.13 | 0.11 to 0.16 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 28.97 | 2.80 | -1.25 to 4.43 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 28.38 | 4.90 | 0.88 to 8.48 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 153.29 | 26.16 | 18.92 to 35.68 | |
| encode/microqr-byte | featherqr-jit | jit | 30.30 | 13.90 | 8.54 to 17.73 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 29.71 | 12.64 | 11.29 to 14.09 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.20 | 0.06 | -0.35 to 0.60 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.14 | 0.10 | -0.31 to 0.49 | |
| encode/microqr-byte | zxingcpp-default | default | 0.90 | 0.06 | 0.04 to 0.10 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.07 | 0.03 to 0.09 | |
| encode/microqr-byte | zint-default | default | 0.87 | 0.03 | -0.00 to 0.06 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 0.87 | 0.03 | -0.00 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 27.27 | 1.53 | -2.65 to 4.51 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 28.59 | 0.78 | -2.19 to 5.62 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 28.55 | 15.80 | 13.73 to 17.80 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 28.76 | 16.28 | 14.66 to 18.41 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.09 | 0.03 | -0.33 to 0.40 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.31 | -0.20 | -0.84 to 0.36 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.90 | 0.08 | 0.04 to 0.13 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.09 | 0.05 to 0.14 | |
| decode-image/microqr-byte | featherqr-jit | jit | 28.71 | 33.98 | 30.05 to 37.62 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 28.23 | 34.59 | 29.46 to 36.20 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.19 | 0.09 | -0.34 to 0.43 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.10 | 0.17 | -0.70 to 0.65 | |
| decode-image/microqr-byte | zxingcpp-default | default | 0.95 | 0.14 | 0.10 to 0.19 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.95 | 0.13 | 0.07 to 0.18 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 27.81 | 2.91 | 0.94 to 6.14 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 27.72 | 3.15 | -0.07 to 6.59 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 150.47 | 28.88 | 20.64 to 36.95 | |
| encode/rmqr-numeric | featherqr-jit | jit | 28.89 | 16.64 | 13.11 to 20.35 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 29.58 | 15.79 | 11.91 to 19.41 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.14 | 0.13 | -0.42 to 0.52 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.09 | 0.12 | -0.41 to 0.50 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.90 | 0.05 | 0.01 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.04 | 0.02 to 0.09 | |
| encode/rmqr-numeric | zint-default | default | 0.85 | 0.04 | 0.01 to 0.06 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 0.87 | 0.02 | -0.00 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 26.80 | 0.34 | -3.80 to 2.37 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 26.40 | 1.67 | -0.56 to 3.47 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 28.36 | 15.54 | 14.24 to 19.36 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 28.69 | 17.84 | 16.09 to 19.34 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.24 | -0.08 | -0.60 to 0.33 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.06 | 0.18 | -0.32 to 0.57 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.90 | 0.09 | 0.05 to 0.12 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.08 | 0.04 to 0.11 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 27.94 | 34.78 | 31.93 to 38.54 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 32.08 | 32.89 | 30.34 to 39.83 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.36 | -0.04 | -0.45 to 0.36 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.22 | 0.26 | -0.37 to 0.64 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 0.97 | 0.15 | 0.10 to 0.18 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.96 | 0.14 | 0.12 to 0.16 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 28.91 | 3.62 | -1.08 to 8.87 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 28.77 | 2.49 | -2.62 to 8.55 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 30.05 | 16.89 | 13.62 to 20.00 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 29.66 | 16.07 | 14.39 to 19.03 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.21 | 0.08 | -0.51 to 0.40 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.14 | 0.18 | -0.52 to 0.97 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.92 | 0.08 | 0.01 to 0.12 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.06 | -0.07 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.87 | 0.04 | -0.00 to 0.16 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.86 | 0.06 | 0.02 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 26.41 | 1.92 | 0.62 to 2.86 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 26.51 | 1.56 | -0.06 to 3.29 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 29.51 | 14.99 | 11.39 to 16.81 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 28.51 | 18.53 | 13.41 to 21.33 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.24 | 0.15 | -0.58 to 0.57 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.18 | -0.07 | -0.47 to 0.35 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.91 | 0.09 | 0.06 to 0.13 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.08 | 0.05 to 0.12 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 29.10 | 34.84 | 30.94 to 37.36 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 28.65 | 36.93 | 33.91 to 40.71 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.28 | 0.21 | -0.33 to 0.52 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.32 | 0.11 | -0.87 to 0.57 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.02 | 0.18 | 0.12 to 0.24 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.01 | 0.17 | 0.14 to 0.21 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 28.05 | 4.03 | 0.76 to 7.32 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 27.79 | 3.48 | 1.75 to 5.59 | |
| encode/rmqr-byte | featherqr-jit | jit | 29.85 | 16.59 | 14.76 to 18.83 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 29.91 | 16.85 | 12.79 to 18.27 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.24 | 0.22 | -0.26 to 0.77 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.30 | -0.06 | -0.54 to 0.27 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.90 | 0.10 | 0.07 to 0.12 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.10 | 0.08 to 0.12 | |
| encode/rmqr-byte | zint-default | default | 0.86 | 0.06 | 0.03 to 0.08 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 0.86 | 0.05 | 0.03 to 0.07 | |
| encode/rmqr-byte | zxingcpp-net | jit | 27.61 | 0.72 | -3.84 to 2.93 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 26.53 | 1.90 | -2.14 to 6.76 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 28.34 | 16.25 | 14.20 to 17.80 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 28.91 | 19.48 | 17.13 to 21.25 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.20 | 0.21 | -0.30 to 0.65 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.11 | 0.11 | -0.45 to 0.58 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.92 | 0.11 | 0.08 to 0.16 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.11 | 0.04 to 0.17 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 28.67 | 38.05 | 34.53 to 39.96 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 28.73 | 39.48 | 36.19 to 41.98 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.37 | 0.23 | -0.27 to 0.76 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.20 | 0.23 | -0.37 to 0.55 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.29 | 0.39 | 0.34 to 0.46 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.30 | 0.38 | 0.29 to 0.43 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 28.40 | 3.63 | -1.20 to 6.08 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 30.00 | 4.65 | -1.77 to 8.59 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | rqrr-v3 | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 54.97 (26.10) | 53.74 (24.15) | 2.54 (0.23) | 2.60 (0.57) | 0.69 (0.13) | 0.67 (0.12) | 1.01 (0.13) | 1.02 (0.12) | 0.96 (0.09) | 0.96 (0.10) | 28.23 (1.54) | 28.02 (-0.08) | 82.41 (8.18) |  |  |  |
| decode-matrix/qr-numeric | 48.82 (20.75) | 49.47 (21.03) | 2.28 (0.20) | 2.60 (0.54) |  |  | 0.99 (0.09) | 0.98 (0.10) |  |  |  |  | 79.55 (3.16) | 0.64 (0.07) | 0.63 (0.07) |  |
| decode-image/qr-numeric | 69.27 (40.98) | 69.66 (41.96) | 2.53 (0.40) | 2.58 (0.32) |  |  | 1.14 (0.17) | 1.14 (0.16) |  |  | 30.74 (3.70) | 30.87 (3.26) | 90.31 (12.20) | 3.75 (3.14) | 2.66 (2.06) | 205.14 (32.61) |
| encode/qr-alphanumeric | 56.43 (27.49) | 56.31 (26.93) | 2.77 (0.64) | 2.59 (0.43) | 0.70 (0.14) | 0.69 (0.13) | 1.06 (0.16) | 1.07 (0.17) | 1.00 (0.13) | 0.99 (0.14) | 28.62 (2.13) | 28.36 (1.80) | 85.14 (9.23) |  |  |  |
| decode-matrix/qr-alphanumeric | 49.92 (21.62) | 50.07 (21.26) | 2.49 (0.36) | 2.43 (0.25) |  |  | 1.01 (0.10) | 0.99 (0.10) |  |  |  |  | 82.10 (3.58) | 0.68 (0.10) | 0.67 (0.10) |  |
| decode-image/qr-alphanumeric | 70.42 (41.92) | 70.30 (41.59) | 2.67 (0.52) | 2.61 (0.52) |  |  | 1.22 (0.19) | 1.21 (0.17) |  |  | 32.38 (3.35) | 32.07 (3.47) | 95.15 (16.23) | 4.56 (3.92) | 3.21 (2.59) | 211.23 (36.88) |
| encode/qr-url | 55.53 (27.02) | 53.85 (24.23) | 2.77 (0.68) | 2.68 (0.69) | 0.72 (0.16) | 0.70 (0.15) | 1.09 (0.20) | 1.09 (0.21) | 1.03 (0.16) | 1.01 (0.16) | 28.32 (2.39) | 27.93 (1.26) | 85.39 (9.85) |  |  |  |
| decode-matrix/qr-url | 50.19 (21.76) | 49.65 (21.82) | 2.44 (0.35) | 2.44 (0.33) |  |  | 0.99 (0.09) | 0.99 (0.10) |  |  |  |  | 82.56 (6.92) | 0.75 (0.18) | 0.75 (0.18) |  |
| decode-image/qr-url | 69.72 (41.32) | 69.65 (41.05) | 2.53 (0.41) | 2.57 (0.47) |  |  | 1.22 (0.17) | 1.22 (0.19) |  |  | 31.04 (3.81) | 30.89 (2.38) | 95.44 (15.46) | 4.91 (4.27) | 3.51 (2.88) | 212.51 (38.70) |
| encode/qr-unicode | 55.17 (25.50) | 54.86 (25.19) | 2.70 (0.54) | 2.46 (0.27) | 0.72 (0.16) | 0.72 (0.16) | 1.15 (0.27) | 1.14 (0.27) | 1.07 (0.21) | 1.08 (0.20) | rejected | rejected | 101.42 (25.61) |  |  |  |
| decode-matrix/qr-unicode | 49.88 (22.06) | 50.46 (22.26) | 2.49 (0.30) | 2.46 (0.44) |  |  | 0.99 (0.10) | 0.99 (0.11) |  |  |  |  | 95.49 (18.37) | 0.87 (0.29) | 0.86 (0.30) |  |
| decode-image/qr-unicode | 71.00 (43.32) | 71.56 (42.28) | 2.58 (0.38) | 2.42 (0.25) |  |  | 1.30 (0.22) | 1.27 (0.20) |  |  | 31.39 (3.39) | 32.58 (4.31) | 105.89 (26.22) | 5.34 (4.68) | 3.92 (3.26) | 218.65 (46.52) |
| encode/qr-wifi | 55.88 (26.51) | 54.78 (25.11) | 2.75 (0.70) | 2.77 (0.57) | 0.72 (0.15) | 0.71 (0.14) | 1.11 (0.22) | 1.11 (0.21) | 1.05 (0.17) | 1.04 (0.17) | 29.10 (1.29) | 29.40 (1.81) | 87.90 (10.21) |  |  |  |
| decode-matrix/qr-wifi | 50.42 (21.61) | 50.62 (21.85) | 2.38 (0.31) | 2.40 (0.20) |  |  | 1.00 (0.09) | 0.99 (0.08) |  |  |  |  | 85.23 (7.24) | 0.76 (0.18) | 0.75 (0.18) |  |
| decode-image/qr-wifi | 70.60 (41.89) | 72.39 (43.41) | 2.78 (0.47) | 2.53 (0.21) |  |  | 1.26 (0.20) | 1.25 (0.20) |  |  | 32.57 (3.30) | 31.39 (1.63) | 95.64 (14.76) | 4.92 (4.27) | 3.52 (2.89) | 214.30 (38.79) |
| encode/microqr-numeric | 44.36 (13.56) | 42.84 (12.96) | 2.34 (0.02) | 2.29 (0.21) |  |  | 0.95 (0.06) | 0.94 (0.04) | 0.89 (0.04) | 0.89 (0.04) | 27.95 (1.82) | 30.37 (3.55) |  |  |  |  |
| decode-matrix/microqr-numeric | 45.15 (16.27) | 44.22 (15.32) | 2.22 (0.08) | 2.20 (-0.14) |  |  | 0.99 (0.09) | 0.97 (0.08) |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 62.79 (33.73) | 65.27 (35.47) | 2.29 (0.13) | 2.24 (0.08) |  |  | 1.07 (0.13) | 1.06 (0.12) |  |  | 32.18 (3.90) | 32.92 (4.08) |  |  |  | 182.22 (28.40) |
| encode/microqr-alphanumeric | 43.39 (13.85) | 42.33 (12.26) | 2.32 (0.06) | 2.25 (0.03) |  |  | 0.97 (0.06) | 0.96 (0.05) | 0.91 (0.04) | 0.91 (0.04) | 27.75 (1.08) | 27.52 (1.34) |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 44.15 (15.51) | 45.05 (16.08) | 2.24 (0.02) | 2.22 (0.06) |  |  | 0.99 (0.08) | 0.98 (0.08) |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 63.25 (34.14) | 63.85 (35.32) | 2.33 (0.08) | 2.31 (0.14) |  |  | 1.09 (0.13) | 1.07 (0.13) |  |  | 31.77 (2.80) | 33.28 (4.90) |  |  |  | 179.45 (26.16) |
| encode/microqr-byte | 44.21 (13.90) | 42.35 (12.64) | 2.26 (0.06) | 2.24 (0.10) |  |  | 0.97 (0.06) | 0.96 (0.07) | 0.90 (0.03) | 0.90 (0.03) | 28.80 (1.53) | 29.37 (0.78) |  |  |  |  |
| decode-matrix/microqr-byte | 44.36 (15.80) | 45.05 (16.28) | 2.13 (0.03) | 2.11 (-0.20) |  |  | 0.98 (0.08) | 0.97 (0.09) |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 62.69 (33.98) | 62.81 (34.59) | 2.28 (0.09) | 2.27 (0.17) |  |  | 1.09 (0.14) | 1.08 (0.13) |  |  | 30.72 (2.91) | 30.88 (3.15) |  |  |  | 179.35 (28.88) |
| encode/rmqr-numeric | 45.53 (16.64) | 45.37 (15.79) | 2.27 (0.13) | 2.21 (0.12) |  |  | 0.95 (0.05) | 0.93 (0.04) | 0.89 (0.04) | 0.89 (0.02) | 27.14 (0.34) | 28.06 (1.67) |  |  |  |  |
| decode-matrix/rmqr-numeric | 43.90 (15.54) | 46.52 (17.84) | 2.17 (-0.08) | 2.24 (0.18) |  |  | 0.99 (0.09) | 0.97 (0.08) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 62.72 (34.78) | 64.98 (32.89) | 2.31 (-0.04) | 2.47 (0.26) |  |  | 1.12 (0.15) | 1.10 (0.14) |  |  | 32.53 (3.62) | 31.26 (2.49) |  |  |  |  |
| encode/rmqr-alphanumeric | 46.94 (16.89) | 45.73 (16.07) | 2.29 (0.08) | 2.32 (0.18) |  |  | 0.99 (0.08) | 0.95 (0.06) | 0.92 (0.04) | 0.91 (0.06) | 28.33 (1.92) | 28.07 (1.56) |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 44.50 (14.99) | 47.04 (18.53) | 2.40 (0.15) | 2.12 (-0.07) |  |  | 1.00 (0.09) | 0.97 (0.08) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 63.94 (34.84) | 65.58 (36.93) | 2.48 (0.21) | 2.42 (0.11) |  |  | 1.21 (0.18) | 1.19 (0.17) |  |  | 32.08 (4.03) | 31.26 (3.48) |  |  |  |  |
| encode/rmqr-byte | 46.45 (16.59) | 46.75 (16.85) | 2.46 (0.22) | 2.25 (-0.06) |  |  | 1.00 (0.10) | 0.99 (0.10) | 0.92 (0.06) | 0.91 (0.05) | 28.33 (0.72) | 28.43 (1.90) |  |  |  |  |
| decode-matrix/rmqr-byte | 44.58 (16.25) | 48.39 (19.48) | 2.41 (0.21) | 2.22 (0.11) |  |  | 1.03 (0.11) | 1.01 (0.11) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 66.72 (38.05) | 68.21 (39.48) | 2.60 (0.23) | 2.43 (0.23) |  |  | 1.68 (0.39) | 1.67 (0.38) |  |  | 32.03 (3.63) | 34.65 (4.65) |  |  |  |  |
