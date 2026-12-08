5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 42.10 | 39.18 | 37.55 to 41.21 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 42.24 | 38.17 | 36.35 to 40.17 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.98 | 0.76 | -0.01 to 1.30 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.93 | 0.86 | 0.16 to 1.37 | |
| encode/qr-numeric | fast_qr-default | default | 0.77 | 0.17 | 0.14 to 0.20 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.15 | 0.13 to 0.17 | |
| encode/qr-numeric | zxingcpp-default | default | 1.19 | 0.17 | 0.13 to 0.21 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.14 | 0.07 to 0.22 | |
| encode/qr-numeric | zint-default | default | 1.17 | 0.11 | 0.04 to 0.24 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.16 | 0.11 | 0.09 to 0.13 | |
| encode/qr-numeric | zxingcpp-net | jit | 38.53 | 2.48 | -2.35 to 8.62 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 38.19 | 1.83 | 0.25 to 4.74 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 107.77 | 13.02 | 9.18 to 16.62 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 40.45 | 33.12 | 30.30 to 34.68 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 40.51 | 33.49 | 31.85 to 35.51 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.91 | 0.51 | -0.05 to 1.22 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.78 | 0.60 | -0.16 to 1.25 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.77 | 0.08 | 0.06 to 0.10 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.07 | -0.04 to 0.15 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.20 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.18 | 0.11 | 0.08 to 0.14 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.11 | 7.05 | 2.43 to 11.43 | |
| decode-image/qr-numeric | featherqr-jit | jit | 41.24 | 62.21 | 59.46 to 68.45 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 41.04 | 63.16 | 60.17 to 65.31 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.92 | 0.73 | 0.13 to 1.31 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.00 | 0.80 | 0.09 to 1.40 | |
| decode-image/qr-numeric | rqrr-default | default | 0.83 | 4.22 | 4.18 to 4.28 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.82 | 3.02 | 2.98 to 3.12 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.39 | 0.20 | 0.13 to 0.32 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.37 | 0.21 | 0.16 to 0.28 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 41.79 | 3.34 | -3.97 to 12.97 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 40.14 | 5.34 | -2.62 to 13.66 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 259.98 | 59.91 | 50.78 to 68.95 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.74 | 19.88 | 16.67 to 24.62 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 44.64 | 39.92 | 32.67 to 47.51 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 43.65 | 39.74 | 36.56 to 46.48 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.89 | 0.99 | 0.13 to 1.89 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.05 | 0.67 | 0.06 to 1.21 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.77 | 0.17 | 0.14 to 0.20 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.18 | 0.16 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.20 | 0.21 | 0.17 to 0.26 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.21 | 0.17 to 0.26 | |
| encode/qr-alphanumeric | zint-default | default | 1.17 | 0.16 | 0.03 to 0.20 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.17 | 0.15 | 0.04 to 0.27 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 38.63 | 1.77 | -5.17 to 5.94 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 39.26 | 4.87 | -0.67 to 12.79 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.39 | 14.24 | 9.27 to 19.46 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 40.99 | 32.65 | 28.25 to 34.44 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 40.58 | 33.90 | 31.86 to 36.07 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.90 | 0.39 | -0.16 to 1.14 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.96 | 0.70 | 0.00 to 1.17 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.77 | 0.12 | 0.11 to 0.15 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.13 | 0.10 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.20 | 0.11 | 0.06 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.98 | 6.07 | 2.57 to 10.14 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 40.85 | 66.06 | 62.48 to 71.06 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 41.40 | 68.09 | 62.68 to 73.05 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.06 | 0.69 | 0.04 to 1.42 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.99 | 0.68 | 0.26 to 1.25 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.86 | 5.25 | 5.18 to 5.29 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.85 | 3.75 | 3.69 to 3.82 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.47 | 0.21 | 0.11 to 0.33 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.46 | 0.22 | 0.12 to 0.27 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 42.91 | 2.46 | -5.22 to 10.07 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 42.90 | 2.40 | -2.13 to 11.08 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 262.67 | 63.59 | 50.64 to 73.12 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 117.16 | 22.67 | 17.46 to 28.14 | |
| encode/qr-url | featherqr-jit | jit | 42.81 | 41.17 | 39.40 to 43.57 | |
| encode/qr-url | featherqr-jit-noavx | jit | 43.35 | 39.54 | 37.14 to 45.80 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.93 | 0.77 | 0.18 to 1.34 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.88 | 0.91 | 0.15 to 1.57 | |
| encode/qr-url | fast_qr-default | default | 0.77 | 0.20 | 0.15 to 0.28 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.20 | 0.14 to 0.24 | |
| encode/qr-url | zxingcpp-default | default | 1.21 | 0.25 | 0.09 to 0.34 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.25 | 0.16 to 0.28 | |
| encode/qr-url | zint-default | default | 1.15 | 0.19 | 0.16 to 0.22 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.16 | 0.19 | 0.16 to 0.22 | |
| encode/qr-url | zxingcpp-net | jit | 39.34 | 1.61 | -2.78 to 6.57 | |
| encode/qr-url | zxingcpp-net-own | jit | 38.46 | 2.83 | -1.86 to 8.00 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.66 | 16.12 | 11.67 to 21.03 | |
| decode-matrix/qr-url | featherqr-jit | jit | 41.02 | 33.77 | 31.28 to 37.91 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 41.45 | 34.79 | 31.24 to 37.26 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.99 | 0.71 | -0.00 to 1.27 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.57 | -0.05 to 1.26 | |
| decode-matrix/qr-url | rqrr-default | default | 0.78 | 0.22 | 0.20 to 0.24 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.22 | 0.20 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.20 | 0.11 | 0.07 to 0.16 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.12 | 0.07 to 0.18 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.02 | 9.56 | 5.67 to 12.17 | |
| decode-image/qr-url | featherqr-jit | jit | 41.05 | 64.51 | 61.65 to 67.50 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 40.69 | 64.89 | 62.79 to 68.06 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 3.07 | 0.59 | 0.00 to 1.26 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.23 | 0.37 | -0.19 to 1.09 | |
| decode-image/qr-url | rqrr-default | default | 0.88 | 5.77 | 5.67 to 5.86 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.87 | 4.21 | 4.17 to 4.28 | |
| decode-image/qr-url | zxingcpp-default | default | 1.51 | 0.23 | 0.19 to 0.27 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.51 | 0.24 | 0.15 to 0.30 | |
| decode-image/qr-url | zxingcpp-net | jit | 40.00 | 6.45 | -2.13 to 15.00 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 39.45 | 5.42 | 2.27 to 12.46 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 265.57 | 63.57 | 55.55 to 78.22 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 117.35 | 22.00 | 14.83 to 27.42 | |
| encode/qr-unicode | featherqr-jit | jit | 42.87 | 42.19 | 39.66 to 49.25 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 43.34 | 39.33 | 36.46 to 41.85 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 3.07 | 0.69 | 0.10 to 1.41 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.99 | 0.60 | -0.08 to 1.38 | |
| encode/qr-unicode | fast_qr-default | default | 0.77 | 0.22 | 0.19 to 0.25 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.21 | 0.19 to 0.24 | |
| encode/qr-unicode | zxingcpp-default | default | 1.19 | 0.34 | 0.29 to 0.38 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.33 | 0.30 to 0.37 | |
| encode/qr-unicode | zint-default | default | 1.16 | 0.25 | 0.21 to 0.31 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.17 | 0.25 | 0.21 to 0.33 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.01 | 40.94 | 35.05 to 46.23 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 40.87 | 34.86 | 32.56 to 36.11 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 41.70 | 34.94 | 33.22 to 36.73 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 3.02 | 0.43 | -0.06 to 1.04 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.44 | -0.21 to 1.33 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.76 | 0.39 | 0.36 to 0.42 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.40 | 0.37 to 0.44 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.20 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.26 | 30.35 | 25.08 to 34.34 | |
| decode-image/qr-unicode | featherqr-jit | jit | 40.94 | 64.02 | 57.11 to 66.23 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 41.68 | 65.23 | 62.03 to 67.87 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 3.26 | 0.50 | -0.06 to 1.13 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 1.05 | 0.08 to 1.58 | |
| decode-image/qr-unicode | rqrr-default | default | 0.89 | 6.43 | 6.31 to 6.52 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 4.87 | 4.74 to 4.93 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.57 | 0.29 | 0.20 to 0.37 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.58 | 0.27 | 0.19 to 0.35 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 40.75 | 4.98 | 2.65 to 7.17 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 40.10 | 5.67 | 3.82 to 8.07 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 265.52 | 74.74 | 64.77 to 85.05 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.55 | 46.37 | 42.29 to 52.92 | |
| encode/qr-wifi | featherqr-jit | jit | 42.52 | 42.43 | 38.67 to 44.25 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 43.50 | 40.44 | 36.62 to 46.11 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.85 | 0.96 | 0.22 to 1.40 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.96 | 0.81 | 0.15 to 1.32 | |
| encode/qr-wifi | fast_qr-default | default | 0.77 | 0.20 | 0.17 to 0.22 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.20 | 0.18 to 0.22 | |
| encode/qr-wifi | zxingcpp-default | default | 1.20 | 0.26 | 0.22 to 0.33 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.26 | 0.23 to 0.31 | |
| encode/qr-wifi | zint-default | default | 1.18 | 0.19 | 0.10 to 0.28 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.17 | 0.20 | 0.16 to 0.23 | |
| encode/qr-wifi | zxingcpp-net | jit | 40.17 | 0.30 | -6.76 to 4.17 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 38.61 | 2.09 | -0.12 to 5.24 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.51 | 16.89 | 10.45 to 21.36 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 40.55 | 33.76 | 32.41 to 35.74 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 41.27 | 33.63 | 30.94 to 36.78 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.74 | 0.71 | 0.10 to 1.19 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.62 | -0.01 to 1.27 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.77 | 0.22 | 0.21 to 0.25 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.22 | 0.20 to 0.24 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.20 | 0.11 | 0.06 to 0.14 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.11 | 0.09 to 0.14 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.35 | 7.26 | 1.92 to 13.54 | |
| decode-image/qr-wifi | featherqr-jit | jit | 40.69 | 66.84 | 62.04 to 69.77 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 41.14 | 65.51 | 63.02 to 68.14 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.96 | 0.64 | -0.00 to 1.37 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.46 | 0.01 to 1.07 | |
| decode-image/qr-wifi | rqrr-default | default | 0.87 | 5.75 | 5.71 to 5.80 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.85 | 4.21 | 4.18 to 4.25 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.50 | 0.25 | 0.19 to 0.30 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.51 | 0.24 | 0.20 to 0.28 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 41.66 | 3.35 | -4.26 to 6.69 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 40.19 | 4.30 | -1.47 to 6.37 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 262.52 | 63.75 | 51.97 to 71.45 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.87 | 26.40 | 18.95 to 31.05 | |
| encode/microqr-numeric | featherqr-jit | jit | 42.88 | 21.49 | 20.12 to 24.57 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 43.80 | 18.74 | 14.72 to 20.57 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 3.02 | -0.06 | -0.56 to 0.56 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.22 | -0.26 to 0.71 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.20 | 0.04 | 0.00 to 0.08 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.06 | 0.01 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 1.16 | 0.05 | -0.00 to 0.09 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.16 | 0.04 | 0.01 to 0.07 | |
| encode/microqr-numeric | zxingcpp-net | jit | 38.77 | 2.55 | -6.80 to 10.50 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 38.74 | 1.91 | -5.49 to 8.64 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 40.84 | 25.39 | 23.38 to 29.87 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 42.17 | 24.39 | 20.66 to 29.32 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 3.07 | 0.17 | -0.24 to 0.69 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.86 | 0.22 | -0.42 to 0.69 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.19 | 0.10 | 0.06 to 0.13 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.09 | 0.06 to 0.13 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 40.63 | 52.28 | 49.49 to 55.18 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 41.85 | 53.44 | 49.10 to 59.10 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 3.08 | 0.16 | -0.35 to 0.72 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.99 | 0.20 | -0.43 to 0.99 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.32 | 0.11 | 0.07 to 0.20 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.29 | 0.15 | 0.08 to 0.25 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 40.14 | 4.69 | 0.71 to 8.24 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 40.13 | 4.74 | -1.73 to 10.57 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 227.10 | 43.16 | 31.22 to 50.21 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 44.84 | 20.01 | 10.78 to 24.65 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 43.03 | 20.22 | 17.32 to 24.81 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.04 | -0.04 | -0.65 to 0.67 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.99 | 0.00 | -0.41 to 0.49 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.19 | 0.06 | 0.04 to 0.09 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.18 | 0.06 | 0.01 to 0.10 | |
| encode/microqr-alphanumeric | zint-default | default | 1.16 | 0.04 | -0.02 to 0.09 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.16 | 0.03 | 0.00 to 0.06 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 38.34 | 1.46 | -4.70 to 4.34 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 40.91 | -1.16 | -8.69 to 5.88 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 41.36 | 24.91 | 20.17 to 26.78 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.66 | 24.59 | 22.75 to 32.13 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.88 | 0.06 | -0.41 to 0.61 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.92 | 0.20 | -0.43 to 0.88 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.20 | 0.10 | 0.05 to 0.13 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.10 | 0.08 to 0.14 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 40.95 | 52.21 | 43.63 to 55.09 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.27 | 52.15 | 49.47 to 56.14 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.91 | 0.10 | -0.27 to 0.68 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.20 | -0.47 to 0.77 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.29 | 0.15 | 0.10 to 0.20 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.28 | 0.16 | 0.12 to 0.19 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 39.90 | 4.62 | 1.63 to 6.49 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 39.86 | 4.97 | 3.00 to 8.23 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 229.15 | 43.56 | 34.21 to 51.09 | |
| encode/microqr-byte | featherqr-jit | jit | 42.05 | 24.64 | 19.81 to 31.56 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 42.81 | 20.66 | 16.63 to 26.49 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.92 | 0.26 | -0.32 to 0.76 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.17 | -0.42 to 0.80 | |
| encode/microqr-byte | zxingcpp-default | default | 1.19 | 0.06 | 0.04 to 0.10 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.05 | 0.03 to 0.09 | |
| encode/microqr-byte | zint-default | default | 1.15 | 0.04 | 0.02 to 0.06 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.16 | 0.03 | 0.00 to 0.05 | |
| encode/microqr-byte | zxingcpp-net | jit | 37.95 | 2.03 | -0.03 to 6.59 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 37.71 | 2.34 | 0.53 to 8.46 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 41.32 | 24.99 | 18.26 to 27.12 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 40.54 | 26.12 | 24.48 to 28.80 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.83 | 0.25 | -0.35 to 0.78 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | -0.15 | -0.49 to 0.52 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.19 | 0.10 | 0.06 to 0.13 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.09 | 0.07 to 0.13 | |
| decode-image/microqr-byte | featherqr-jit | jit | 40.46 | 52.00 | 50.54 to 53.75 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 40.98 | 54.46 | 49.18 to 60.84 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 3.03 | 0.18 | -0.30 to 0.84 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.84 | 0.28 | -0.26 to 0.72 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.30 | 0.17 | 0.12 to 0.21 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.31 | 0.16 | 0.09 to 0.21 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 39.97 | 5.72 | 0.21 to 10.72 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 40.03 | 5.36 | 3.05 to 11.90 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 227.36 | 46.21 | 39.29 to 53.42 | |
| encode/rmqr-numeric | featherqr-jit | jit | 43.15 | 25.17 | 20.02 to 33.29 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 43.07 | 25.34 | 20.12 to 35.13 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.92 | 0.12 | -0.24 to 0.62 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.02 | 0.11 | -0.44 to 0.67 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.20 | 0.05 | 0.02 to 0.10 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.18 | 0.06 | 0.04 to 0.09 | |
| encode/rmqr-numeric | zint-default | default | 1.16 | 0.03 | 0.01 to 0.05 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.15 | 0.04 | 0.01 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 38.80 | 1.79 | -0.06 to 10.46 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 38.18 | 3.13 | -0.43 to 9.61 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 40.54 | 26.72 | 22.12 to 30.37 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 41.15 | 28.59 | 25.98 to 30.73 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.91 | 0.03 | -0.53 to 0.78 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.76 | 0.19 | -0.44 to 0.68 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.19 | 0.11 | 0.05 to 0.14 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.09 | 0.07 to 0.12 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 39.96 | 54.57 | 50.09 to 57.15 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 41.18 | 57.85 | 51.81 to 61.12 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.88 | 0.38 | -0.28 to 0.86 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.08 | -0.38 to 0.44 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.34 | 0.16 | 0.10 to 0.20 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.32 | 0.17 | 0.13 to 0.23 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 39.56 | 4.54 | 1.21 to 7.13 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 39.50 | 5.17 | 0.77 to 12.36 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 42.84 | 26.02 | 23.81 to 28.03 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 42.91 | 25.97 | 23.38 to 27.81 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.05 | -0.03 | -0.46 to 0.78 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.96 | 0.14 | -0.56 to 0.58 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.18 | 0.07 | 0.05 to 0.11 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.18 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.16 | 0.04 | 0.02 to 0.12 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.15 | 0.04 | 0.02 to 0.07 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 37.53 | 2.21 | -0.99 to 5.59 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 37.77 | 2.04 | 0.06 to 9.17 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 41.97 | 25.31 | 20.10 to 29.11 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 41.42 | 28.82 | 25.60 to 31.49 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.92 | 0.13 | -0.45 to 0.78 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.05 | 0.09 | -0.57 to 0.76 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.22 | 0.11 | 0.03 to 0.17 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.21 | 0.10 | 0.07 to 0.15 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 42.22 | 53.36 | 44.80 to 58.05 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 41.32 | 58.96 | 54.41 to 64.24 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.07 | 0.07 | -0.29 to 0.70 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.38 | -0.20 to 0.77 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.46 | 0.21 | 0.16 to 0.28 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.45 | 0.22 | 0.17 to 0.27 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 40.06 | 5.55 | 2.32 to 11.02 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 41.67 | 3.96 | -3.26 to 12.25 | |
| encode/rmqr-byte | featherqr-jit | jit | 42.05 | 26.55 | 24.61 to 28.36 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 42.43 | 26.72 | 23.53 to 30.61 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.84 | 0.57 | -0.22 to 1.31 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.20 | -0.77 to 0.85 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.19 | 0.13 | 0.10 to 0.16 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.14 | 0.11 to 0.17 | |
| encode/rmqr-byte | zint-default | default | 1.16 | 0.07 | 0.04 to 0.11 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.16 | 0.07 | 0.04 to 0.08 | |
| encode/rmqr-byte | zxingcpp-net | jit | 38.14 | 2.61 | 0.11 to 9.50 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 37.77 | 1.90 | -0.94 to 6.92 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 41.17 | 26.90 | 23.70 to 33.20 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 41.83 | 30.62 | 23.26 to 33.65 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.97 | 0.27 | -0.57 to 0.95 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.15 | -0.43 to 0.63 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.21 | 0.13 | 0.10 to 0.16 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.21 | 0.13 | 0.10 to 0.17 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 41.77 | 57.88 | 49.98 to 63.49 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 41.32 | 61.93 | 58.14 to 64.33 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 3.26 | 0.38 | -0.31 to 1.06 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.34 | 0.31 | -0.34 to 0.83 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.90 | 0.52 | 0.46 to 0.61 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.91 | 0.55 | 0.49 to 0.58 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 41.16 | 6.27 | -0.99 to 14.08 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 41.32 | 5.02 | -3.25 to 12.19 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | rqrr-v3 | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 81.27 (39.18) | 80.41 (38.17) | 3.74 (0.76) | 3.79 (0.86) | 0.93 (0.17) | 0.92 (0.15) | 1.35 (0.17) | 1.35 (0.14) | 1.27 (0.11) | 1.27 (0.11) | 41.01 (2.48) | 40.02 (1.83) | 120.79 (13.02) |  |  |  |
| decode-matrix/qr-numeric | 73.58 (33.12) | 74.00 (33.49) | 3.42 (0.51) | 3.38 (0.60) |  |  | 1.30 (0.11) | 1.29 (0.11) |  |  |  |  | 117.17 (7.05) | 0.85 (0.08) | 0.84 (0.07) |  |
| decode-image/qr-numeric | 103.44 (62.21) | 104.20 (63.16) | 3.65 (0.73) | 3.80 (0.80) |  |  | 1.59 (0.20) | 1.58 (0.21) |  |  | 45.13 (3.34) | 45.49 (5.34) | 134.63 (19.88) | 5.05 (4.22) | 3.84 (3.02) | 319.90 (59.91) |
| encode/qr-alphanumeric | 84.56 (39.92) | 83.39 (39.74) | 3.89 (0.99) | 3.72 (0.67) | 0.95 (0.17) | 0.95 (0.18) | 1.41 (0.21) | 1.41 (0.21) | 1.32 (0.16) | 1.32 (0.15) | 40.40 (1.77) | 44.12 (4.87) | 123.63 (14.24) |  |  |  |
| decode-matrix/qr-alphanumeric | 73.63 (32.65) | 74.48 (33.90) | 3.29 (0.39) | 3.67 (0.70) |  |  | 1.31 (0.11) | 1.30 (0.11) |  |  |  |  | 118.04 (6.07) | 0.89 (0.12) | 0.89 (0.13) |  |
| decode-image/qr-alphanumeric | 106.91 (66.06) | 109.49 (68.09) | 3.75 (0.69) | 3.68 (0.68) |  |  | 1.68 (0.21) | 1.68 (0.22) |  |  | 45.37 (2.46) | 45.30 (2.40) | 139.83 (22.67) | 6.10 (5.25) | 4.59 (3.75) | 326.26 (63.59) |
| encode/qr-url | 83.99 (41.17) | 82.88 (39.54) | 3.70 (0.77) | 3.79 (0.91) | 0.97 (0.20) | 0.97 (0.20) | 1.45 (0.25) | 1.45 (0.25) | 1.34 (0.19) | 1.35 (0.19) | 40.96 (1.61) | 41.29 (2.83) | 126.78 (16.12) |  |  |  |
| decode-matrix/qr-url | 74.80 (33.77) | 76.23 (34.79) | 3.71 (0.71) | 3.54 (0.57) |  |  | 1.32 (0.11) | 1.32 (0.12) |  |  |  |  | 119.58 (9.56) | 1.00 (0.22) | 0.99 (0.22) |  |
| decode-image/qr-url | 105.55 (64.51) | 105.57 (64.89) | 3.66 (0.59) | 3.60 (0.37) |  |  | 1.74 (0.23) | 1.75 (0.24) |  |  | 46.45 (6.45) | 44.88 (5.42) | 139.35 (22.00) | 6.65 (5.77) | 5.08 (4.21) | 329.15 (63.57) |
| encode/qr-unicode | 85.06 (42.19) | 82.66 (39.33) | 3.76 (0.69) | 3.59 (0.60) | 0.99 (0.22) | 0.98 (0.21) | 1.53 (0.34) | 1.52 (0.33) | 1.41 (0.25) | 1.42 (0.25) | rejected | rejected | 151.95 (40.94) |  |  |  |
| decode-matrix/qr-unicode | 75.73 (34.86) | 76.65 (34.94) | 3.45 (0.43) | 3.41 (0.44) |  |  | 1.31 (0.11) | 1.31 (0.11) |  |  |  |  | 142.62 (30.35) | 1.15 (0.39) | 1.15 (0.40) |  |
| decode-image/qr-unicode | 104.97 (64.02) | 106.91 (65.23) | 3.76 (0.50) | 3.99 (1.05) |  |  | 1.85 (0.29) | 1.85 (0.27) |  |  | 45.73 (4.98) | 45.77 (5.67) | 160.92 (46.37) | 7.32 (6.43) | 5.75 (4.87) | 340.26 (74.74) |
| encode/qr-wifi | 84.94 (42.43) | 83.94 (40.44) | 3.81 (0.96) | 3.78 (0.81) | 0.96 (0.20) | 0.96 (0.20) | 1.46 (0.26) | 1.46 (0.26) | 1.37 (0.19) | 1.36 (0.20) | 40.48 (0.30) | 40.70 (2.09) | 125.41 (16.89) |  |  |  |
| decode-matrix/qr-wifi | 74.30 (33.76) | 74.90 (33.63) | 3.45 (0.71) | 3.55 (0.62) |  |  | 1.31 (0.11) | 1.31 (0.11) |  |  |  |  | 119.61 (7.26) | 0.99 (0.22) | 0.98 (0.22) |  |
| decode-image/qr-wifi | 107.53 (66.84) | 106.65 (65.51) | 3.60 (0.64) | 3.54 (0.46) |  |  | 1.75 (0.25) | 1.75 (0.24) |  |  | 45.01 (3.35) | 44.50 (4.30) | 140.28 (26.40) | 6.62 (5.75) | 5.06 (4.21) | 326.27 (63.75) |
| encode/microqr-numeric | 64.37 (21.49) | 62.54 (18.74) | 2.95 (-0.06) | 3.09 (0.22) |  |  | 1.24 (0.04) | 1.24 (0.06) | 1.21 (0.05) | 1.19 (0.04) | 41.33 (2.55) | 40.64 (1.91) |  |  |  |  |
| decode-matrix/microqr-numeric | 66.22 (25.39) | 66.56 (24.39) | 3.24 (0.17) | 3.08 (0.22) |  |  | 1.29 (0.10) | 1.29 (0.09) |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 92.92 (52.28) | 95.29 (53.44) | 3.24 (0.16) | 3.19 (0.20) |  |  | 1.43 (0.11) | 1.44 (0.15) |  |  | 44.83 (4.69) | 44.87 (4.74) |  |  |  | 270.27 (43.16) |
| encode/microqr-alphanumeric | 64.85 (20.01) | 63.25 (20.22) | 3.00 (-0.04) | 2.99 (0.00) |  |  | 1.25 (0.06) | 1.24 (0.06) | 1.20 (0.04) | 1.19 (0.03) | 39.80 (1.46) | 39.75 (-1.16) |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 66.27 (24.91) | 66.25 (24.59) | 2.94 (0.06) | 3.12 (0.20) |  |  | 1.30 (0.10) | 1.29 (0.10) |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 93.16 (52.21) | 93.42 (52.15) | 3.01 (0.10) | 3.27 (0.20) |  |  | 1.44 (0.15) | 1.44 (0.16) |  |  | 44.52 (4.62) | 44.82 (4.97) |  |  |  | 272.70 (43.56) |
| encode/microqr-byte | 66.69 (24.64) | 63.47 (20.66) | 3.18 (0.26) | 3.13 (0.17) |  |  | 1.26 (0.06) | 1.25 (0.05) | 1.19 (0.04) | 1.19 (0.03) | 39.98 (2.03) | 40.05 (2.34) |  |  |  |  |
| decode-matrix/microqr-byte | 66.31 (24.99) | 66.66 (26.12) | 3.08 (0.25) | 2.93 (-0.15) |  |  | 1.30 (0.10) | 1.29 (0.09) |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 92.47 (52.00) | 95.45 (54.46) | 3.21 (0.18) | 3.12 (0.28) |  |  | 1.47 (0.17) | 1.47 (0.16) |  |  | 45.69 (5.72) | 45.39 (5.36) |  |  |  | 273.57 (46.21) |
| encode/rmqr-numeric | 68.33 (25.17) | 68.41 (25.34) | 3.04 (0.12) | 3.12 (0.11) |  |  | 1.25 (0.05) | 1.24 (0.06) | 1.19 (0.03) | 1.19 (0.04) | 40.59 (1.79) | 41.31 (3.13) |  |  |  |  |
| decode-matrix/rmqr-numeric | 67.26 (26.72) | 69.73 (28.59) | 2.94 (0.03) | 2.95 (0.19) |  |  | 1.31 (0.11) | 1.28 (0.09) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 94.53 (54.57) | 99.04 (57.85) | 3.26 (0.38) | 3.01 (0.08) |  |  | 1.49 (0.16) | 1.49 (0.17) |  |  | 44.10 (4.54) | 44.67 (5.17) |  |  |  |  |
| encode/rmqr-alphanumeric | 68.86 (26.02) | 68.88 (25.97) | 3.02 (-0.03) | 3.10 (0.14) |  |  | 1.25 (0.07) | 1.26 (0.08) | 1.20 (0.04) | 1.19 (0.04) | 39.74 (2.21) | 39.82 (2.04) |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 67.28 (25.31) | 70.25 (28.82) | 3.05 (0.13) | 3.15 (0.09) |  |  | 1.32 (0.11) | 1.31 (0.10) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 95.58 (53.36) | 100.28 (58.96) | 3.14 (0.07) | 3.44 (0.38) |  |  | 1.67 (0.21) | 1.67 (0.22) |  |  | 45.61 (5.55) | 45.63 (3.96) |  |  |  |  |
| encode/rmqr-byte | 68.60 (26.55) | 69.16 (26.72) | 3.42 (0.57) | 3.28 (0.20) |  |  | 1.33 (0.13) | 1.32 (0.14) | 1.23 (0.07) | 1.23 (0.07) | 40.75 (2.61) | 39.66 (1.90) |  |  |  |  |
| decode-matrix/rmqr-byte | 68.07 (26.90) | 72.44 (30.62) | 3.25 (0.27) | 3.12 (0.15) |  |  | 1.34 (0.13) | 1.34 (0.13) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 99.64 (57.88) | 103.25 (61.93) | 3.64 (0.38) | 3.65 (0.31) |  |  | 2.42 (0.52) | 2.46 (0.55) |  |  | 47.43 (6.27) | 46.33 (5.02) |  |  |  |  |
