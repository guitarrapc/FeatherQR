5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 32.46 | 34.43 | 32.96 to 36.00 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 33.71 | 33.81 | 31.75 to 35.21 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.72 | 0.33 | 0.16 to 0.45 | |
| encode/qr-numeric | fast_qr-default | default | 0.53 | 0.15 | 0.12 to 0.19 | |
| encode/qr-numeric | zxingcpp-default | default | 0.91 | 0.09 | 0.06 to 0.13 | |
| encode/qr-numeric | zint-default | default | 0.87 | 0.07 | 0.03 to 0.10 | |
| encode/qr-numeric | zxingcpp-net | jit | 29.07 | 1.84 | 0.44 to 3.28 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 29.26 | 1.75 | 0.61 to 3.63 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.01 | 9.56 | 4.42 to 14.65 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 31.41 | 27.53 | 26.17 to 29.46 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 31.58 | 27.52 | 25.39 to 29.45 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.73 | 0.25 | 0.05 to 0.42 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.53 | 0.07 | 0.05 to 0.10 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.93 | 0.06 | 0.01 to 0.11 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.83 | 7.16 | -0.12 to 11.80 | |
| decode-image/qr-numeric | featherqr-jit | jit | 31.05 | 54.19 | 52.25 to 56.15 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 31.97 | 53.98 | 52.40 to 55.97 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 1.76 | 0.44 | 0.22 to 0.61 | |
| decode-image/qr-numeric | rqrr-default | default | 0.58 | 2.17 | 2.12 to 2.21 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.08 | 0.14 | 0.10 to 0.17 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 31.12 | 2.73 | 1.35 to 4.17 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 31.18 | 2.64 | 1.03 to 4.48 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 189.48 | 40.25 | 32.05 to 47.27 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.40 | 15.73 | 9.33 to 21.25 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 33.01 | 34.93 | 33.64 to 36.75 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 32.72 | 36.27 | 34.24 to 37.47 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.72 | 0.37 | 0.20 to 0.52 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.54 | 0.15 | 0.12 to 0.20 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.93 | 0.13 | 0.09 to 0.18 | |
| encode/qr-alphanumeric | zint-default | default | 0.89 | 0.09 | 0.07 to 0.13 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 29.77 | 1.95 | 0.49 to 3.52 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 29.62 | 2.02 | 0.92 to 4.07 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.97 | 10.16 | 5.98 to 15.27 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 31.43 | 27.65 | 25.62 to 29.27 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 31.88 | 26.94 | 25.85 to 28.38 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.77 | 0.26 | -0.44 to 0.49 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.52 | 0.10 | 0.07 to 0.14 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.90 | 0.07 | 0.03 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.64 | 6.32 | 1.00 to 12.72 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 31.47 | 54.53 | 53.26 to 56.75 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 31.42 | 55.65 | 54.38 to 57.13 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.78 | 0.38 | 0.18 to 0.62 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.60 | 2.67 | 2.63 to 2.73 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.12 | 0.17 | 0.12 to 0.26 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 31.29 | 2.32 | 0.86 to 4.13 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 30.96 | 3.03 | 1.33 to 5.05 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 189.89 | 41.02 | 31.71 to 48.42 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.87 | 17.00 | 11.99 to 20.65 | |
| encode/qr-url | featherqr-jit | jit | 32.72 | 35.01 | 33.21 to 36.91 | |
| encode/qr-url | featherqr-jit-noavx | jit | 32.85 | 35.35 | 32.93 to 36.68 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.72 | 0.58 | 0.43 to 0.92 | |
| encode/qr-url | fast_qr-default | default | 0.53 | 0.17 | 0.14 to 0.21 | |
| encode/qr-url | zxingcpp-default | default | 0.91 | 0.17 | 0.14 to 0.20 | |
| encode/qr-url | zint-default | default | 0.88 | 0.12 | 0.11 to 0.16 | |
| encode/qr-url | zxingcpp-net | jit | 29.42 | 1.80 | 0.54 to 3.18 | |
| encode/qr-url | zxingcpp-net-own | jit | 29.70 | 2.02 | 0.08 to 3.44 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.38 | 11.31 | 4.24 to 15.63 | |
| decode-matrix/qr-url | featherqr-jit | jit | 31.04 | 28.74 | 26.81 to 30.13 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 31.86 | 28.23 | 25.99 to 30.11 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.75 | 0.31 | -0.11 to 0.43 | |
| decode-matrix/qr-url | rqrr-default | default | 0.53 | 0.16 | 0.12 to 0.19 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.93 | 0.08 | 0.04 to 0.14 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.72 | 6.71 | -0.23 to 12.63 | |
| decode-image/qr-url | featherqr-jit | jit | 31.86 | 55.62 | 54.15 to 56.75 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 32.25 | 56.22 | 54.44 to 57.46 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 1.77 | 0.43 | -0.12 to 0.64 | |
| decode-image/qr-url | rqrr-default | default | 0.61 | 3.06 | 3.00 to 3.11 | |
| decode-image/qr-url | zxingcpp-default | default | 1.20 | 0.17 | 0.12 to 0.21 | |
| decode-image/qr-url | zxingcpp-net | jit | 30.96 | 3.08 | 1.62 to 4.48 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 30.98 | 3.17 | 2.12 to 4.31 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 188.42 | 48.04 | 39.52 to 54.47 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.36 | 19.31 | 13.11 to 24.07 | |
| encode/qr-unicode | featherqr-jit | jit | 33.42 | 35.05 | 32.55 to 37.00 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 33.86 | 34.95 | 33.22 to 36.63 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 1.72 | 0.38 | 0.09 to 0.54 | |
| encode/qr-unicode | fast_qr-default | default | 0.53 | 0.22 | 0.17 to 0.26 | |
| encode/qr-unicode | zxingcpp-default | default | 0.93 | 0.21 | 0.16 to 0.28 | |
| encode/qr-unicode | zint-default | default | 0.87 | 0.19 | 0.10 to 0.24 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 76.52 | 22.51 | 17.65 to 28.01 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 31.81 | 28.26 | 26.58 to 30.33 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 32.47 | 27.37 | 26.16 to 29.65 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.72 | 0.36 | 0.10 to 0.56 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.54 | 0.23 | 0.19 to 0.28 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.93 | 0.07 | 0.04 to 0.13 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.47 | 18.95 | 13.29 to 23.74 | |
| decode-image/qr-unicode | featherqr-jit | jit | 31.26 | 56.06 | 54.08 to 57.68 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 31.76 | 55.68 | 53.92 to 56.75 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 1.82 | 0.35 | 0.18 to 0.67 | |
| decode-image/qr-unicode | rqrr-default | default | 0.61 | 3.39 | 3.33 to 3.44 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.21 | 0.20 | 0.14 to 0.24 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 31.98 | 1.95 | 0.54 to 3.70 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 31.41 | 3.11 | 1.48 to 4.38 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 188.63 | 51.24 | 43.26 to 55.79 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.86 | 30.94 | 24.27 to 35.76 | |
| encode/qr-wifi | featherqr-jit | jit | 33.60 | 34.38 | 33.18 to 36.29 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 33.21 | 35.57 | 33.67 to 37.32 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.73 | 0.59 | 0.44 to 0.74 | |
| encode/qr-wifi | fast_qr-default | default | 0.53 | 0.20 | 0.16 to 0.23 | |
| encode/qr-wifi | zxingcpp-default | default | 0.92 | 0.17 | 0.15 to 0.22 | |
| encode/qr-wifi | zint-default | default | 0.89 | 0.12 | 0.09 to 0.16 | |
| encode/qr-wifi | zxingcpp-net | jit | 29.76 | 1.55 | 0.65 to 2.60 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 29.50 | 2.18 | 0.94 to 3.00 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.90 | 11.39 | 6.74 to 15.97 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 31.89 | 28.06 | 26.37 to 29.93 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 31.96 | 27.61 | 25.96 to 29.92 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 1.70 | 0.33 | 0.14 to 0.56 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.52 | 0.16 | 0.13 to 0.19 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.91 | 0.08 | 0.04 to 0.11 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 76.74 | 7.07 | 1.24 to 13.27 | |
| decode-image/qr-wifi | featherqr-jit | jit | 31.13 | 55.65 | 54.49 to 57.01 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 32.20 | 55.15 | 53.71 to 57.08 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 1.78 | 0.37 | -0.09 to 0.58 | |
| decode-image/qr-wifi | rqrr-default | default | 0.59 | 3.01 | 2.97 to 3.07 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.16 | 0.15 | 0.12 to 0.21 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 31.00 | 2.98 | 1.93 to 4.15 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 31.53 | 2.66 | 1.47 to 3.84 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 192.09 | 44.50 | 34.72 to 54.10 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.40 | 20.37 | 13.28 to 32.03 | |
| encode/microqr-numeric | featherqr-jit | jit | 32.83 | 17.68 | 16.33 to 19.19 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 32.83 | 17.58 | 16.37 to 18.89 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 1.73 | 0.09 | -0.35 to 0.28 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.91 | 0.03 | 0.01 to 0.07 | |
| encode/microqr-numeric | zint-default | default | 0.86 | 0.03 | 0.00 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 29.50 | 1.74 | 0.74 to 2.79 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 29.34 | 2.39 | 1.25 to 3.19 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 32.05 | 19.55 | 18.22 to 20.73 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 32.19 | 19.66 | 18.60 to 20.69 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.69 | 0.13 | -0.10 to 0.50 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.91 | 0.05 | 0.02 to 0.10 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 31.15 | 44.48 | 43.11 to 45.82 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 31.95 | 44.39 | 43.04 to 45.36 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 1.73 | 0.14 | -0.05 to 0.42 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.97 | 0.10 | 0.06 to 0.15 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 31.17 | 2.78 | 1.45 to 3.84 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 31.47 | 2.19 | 1.09 to 3.72 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 163.20 | 30.63 | 23.99 to 37.75 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 33.33 | 16.64 | 14.94 to 17.80 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 33.59 | 16.55 | 14.97 to 18.25 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.73 | 0.09 | -0.23 to 0.45 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.90 | 0.05 | 0.01 to 0.07 | |
| encode/microqr-alphanumeric | zint-default | default | 0.87 | 0.04 | -0.01 to 0.07 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 29.37 | 2.05 | 0.40 to 3.25 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 29.50 | 1.33 | -0.14 to 2.59 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 32.13 | 19.20 | 17.55 to 20.76 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 31.72 | 19.77 | 18.25 to 21.45 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.68 | 0.09 | -0.05 to 0.29 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.93 | 0.07 | 0.02 to 0.10 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 31.08 | 44.85 | 43.28 to 46.33 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 32.13 | 44.37 | 42.86 to 46.18 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.77 | 0.11 | -0.28 to 0.35 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.96 | 0.12 | 0.08 to 0.14 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 31.46 | 2.80 | 1.70 to 4.02 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 30.66 | 3.62 | 1.88 to 4.92 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 163.89 | 31.65 | 25.28 to 38.62 | |
| encode/microqr-byte | featherqr-jit | jit | 33.58 | 16.60 | 15.12 to 18.80 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 33.26 | 18.04 | 16.25 to 19.52 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.79 | 0.00 | -0.30 to 0.17 | |
| encode/microqr-byte | zxingcpp-default | default | 0.91 | 0.04 | 0.02 to 0.08 | |
| encode/microqr-byte | zint-default | default | 0.88 | 0.02 | -0.01 to 0.06 | |
| encode/microqr-byte | zxingcpp-net | jit | 29.34 | 2.23 | 0.77 to 3.82 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 29.16 | 1.96 | 0.45 to 3.12 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 31.75 | 20.42 | 18.96 to 22.17 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 32.18 | 20.58 | 18.93 to 21.73 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 1.72 | 0.12 | -0.03 to 0.35 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.92 | 0.06 | 0.02 to 0.12 | |
| decode-image/microqr-byte | featherqr-jit | jit | 30.99 | 44.47 | 42.46 to 46.36 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 32.20 | 43.99 | 42.94 to 45.16 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.74 | 0.17 | -0.03 to 0.50 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.01 | 0.08 | 0.02 to 0.16 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 31.33 | 2.35 | 1.08 to 3.63 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 31.25 | 2.36 | 0.90 to 4.32 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 162.80 | 34.49 | 28.34 to 40.90 | |
| encode/rmqr-numeric | featherqr-jit | jit | 33.57 | 22.45 | 21.02 to 23.78 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 33.41 | 23.06 | 21.58 to 24.80 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.70 | 0.09 | -0.19 to 0.20 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.89 | 0.04 | -0.00 to 0.07 | |
| encode/rmqr-numeric | zint-default | default | 0.87 | 0.04 | -0.02 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 29.53 | 1.79 | 0.59 to 3.42 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 29.44 | 2.05 | -0.06 to 3.81 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 31.82 | 23.01 | 21.44 to 24.44 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 31.93 | 22.85 | 21.19 to 24.09 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.76 | -0.00 | -0.30 to 0.14 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.91 | 0.05 | 0.02 to 0.10 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 31.60 | 48.16 | 46.44 to 49.89 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 32.14 | 47.89 | 45.99 to 48.61 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.74 | 0.12 | -0.15 to 0.29 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.01 | 0.12 | 0.07 to 0.15 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 31.04 | 2.81 | 1.56 to 4.59 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 31.31 | 2.13 | 0.80 to 4.04 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 33.65 | 23.66 | 22.09 to 25.21 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 33.51 | 24.62 | 22.63 to 25.63 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.71 | 0.14 | -0.06 to 0.31 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.92 | 0.04 | -0.01 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.89 | 0.03 | -0.01 to 0.07 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 30.24 | 0.60 | -0.37 to 2.39 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 30.14 | 1.52 | 0.14 to 3.56 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 31.41 | 23.52 | 21.62 to 24.73 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 32.02 | 22.95 | 21.56 to 24.75 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.78 | -0.00 | -0.26 to 0.14 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.90 | 0.06 | 0.02 to 0.12 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 32.09 | 48.32 | 46.47 to 49.70 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 32.05 | 48.21 | 46.70 to 50.03 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.77 | 0.09 | -0.24 to 0.24 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.12 | 0.13 | 0.08 to 0.19 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 30.90 | 3.48 | 1.98 to 4.83 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 30.72 | 4.02 | 2.06 to 5.23 | |
| encode/rmqr-byte | featherqr-jit | jit | 33.74 | 25.18 | 23.13 to 27.00 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 34.31 | 24.48 | 22.93 to 26.24 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.74 | 0.21 | -0.02 to 0.35 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.88 | 0.08 | 0.04 to 0.10 | |
| encode/rmqr-byte | zint-default | default | 0.86 | 0.05 | -0.00 to 0.09 | |
| encode/rmqr-byte | zxingcpp-net | jit | 29.68 | 1.76 | 0.00 to 3.41 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 29.81 | 1.95 | 0.43 to 3.31 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 31.71 | 26.04 | 23.48 to 27.31 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 32.35 | 24.92 | 23.24 to 26.61 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.74 | 0.14 | 0.01 to 0.30 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.93 | 0.08 | 0.04 to 0.12 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 31.62 | 50.63 | 49.33 to 52.24 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 32.04 | 51.31 | 49.04 to 52.62 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 1.85 | 0.25 | -0.05 to 0.80 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.50 | 0.34 | 0.27 to 0.42 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 31.62 | 3.20 | 2.38 to 4.54 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 31.15 | 3.59 | 2.77 to 5.01 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 66.90 (34.43) | 67.52 (33.81) | 2.05 (0.33) | 0.68 (0.15) | 1.00 (0.09) | 0.95 (0.07) | 30.91 (1.84) | 31.01 (1.75) | 84.57 (9.56) |  |  |
| decode-matrix/qr-numeric | 58.93 (27.53) | 59.10 (27.52) | 1.98 (0.25) |  | 0.98 (0.06) |  |  |  | 82.99 (7.16) | 0.60 (0.07) |  |
| decode-image/qr-numeric | 85.24 (54.19) | 85.95 (53.98) | 2.20 (0.44) |  | 1.22 (0.14) |  | 33.85 (2.73) | 33.82 (2.64) | 95.13 (15.73) | 2.74 (2.17) | 229.73 (40.25) |
| encode/qr-alphanumeric | 67.94 (34.93) | 69.00 (36.27) | 2.09 (0.37) | 0.68 (0.15) | 1.05 (0.13) | 0.98 (0.09) | 31.72 (1.95) | 31.64 (2.02) | 85.13 (10.16) |  |  |
| decode-matrix/qr-alphanumeric | 59.08 (27.65) | 58.82 (26.94) | 2.03 (0.26) |  | 0.97 (0.07) |  |  |  | 81.96 (6.32) | 0.62 (0.10) |  |
| decode-image/qr-alphanumeric | 86.00 (54.53) | 87.07 (55.65) | 2.16 (0.38) |  | 1.29 (0.17) |  | 33.61 (2.32) | 33.99 (3.03) | 95.87 (17.00) | 3.27 (2.67) | 230.91 (41.02) |
| encode/qr-url | 67.73 (35.01) | 68.20 (35.35) | 2.30 (0.58) | 0.71 (0.17) | 1.09 (0.17) | 1.01 (0.12) | 31.22 (1.80) | 31.72 (2.02) | 85.69 (11.31) |  |  |
| decode-matrix/qr-url | 59.78 (28.74) | 60.09 (28.23) | 2.07 (0.31) |  | 1.01 (0.08) |  |  |  | 84.43 (6.71) | 0.69 (0.16) |  |
| decode-image/qr-url | 87.48 (55.62) | 88.47 (56.22) | 2.20 (0.43) |  | 1.37 (0.17) |  | 34.04 (3.08) | 34.15 (3.17) | 99.67 (19.31) | 3.67 (3.06) | 236.47 (48.04) |
| encode/qr-unicode | 68.47 (35.05) | 68.81 (34.95) | 2.09 (0.38) | 0.75 (0.22) | 1.14 (0.21) | 1.06 (0.19) | rejected | rejected | 99.03 (22.51) |  |  |
| decode-matrix/qr-unicode | 60.07 (28.26) | 59.84 (27.37) | 2.08 (0.36) |  | 1.01 (0.07) |  |  |  | 96.43 (18.95) | 0.77 (0.23) |  |
| decode-image/qr-unicode | 87.32 (56.06) | 87.45 (55.68) | 2.17 (0.35) |  | 1.41 (0.20) |  | 33.92 (1.95) | 34.52 (3.11) | 109.80 (30.94) | 4.00 (3.39) | 239.87 (51.24) |
| encode/qr-wifi | 67.98 (34.38) | 68.78 (35.57) | 2.33 (0.59) | 0.72 (0.20) | 1.09 (0.17) | 1.00 (0.12) | 31.32 (1.55) | 31.68 (2.18) | 86.30 (11.39) |  |  |
| decode-matrix/qr-wifi | 59.96 (28.06) | 59.58 (27.61) | 2.04 (0.33) |  | 0.99 (0.08) |  |  |  | 83.81 (7.07) | 0.68 (0.16) |  |
| decode-image/qr-wifi | 86.78 (55.65) | 87.34 (55.15) | 2.15 (0.37) |  | 1.32 (0.15) |  | 33.98 (2.98) | 34.18 (2.66) | 99.78 (20.37) | 3.60 (3.01) | 236.59 (44.50) |
| encode/microqr-numeric | 50.51 (17.68) | 50.41 (17.58) | 1.83 (0.09) |  | 0.94 (0.03) | 0.90 (0.03) | 31.23 (1.74) | 31.73 (2.39) |  |  |  |
| decode-matrix/microqr-numeric | 51.59 (19.55) | 51.86 (19.66) | 1.82 (0.13) |  | 0.96 (0.05) |  |  |  |  |  |  |
| decode-image/microqr-numeric | 75.64 (44.48) | 76.33 (44.39) | 1.87 (0.14) |  | 1.08 (0.10) |  | 33.95 (2.78) | 33.67 (2.19) |  |  | 193.83 (30.63) |
| encode/microqr-alphanumeric | 49.97 (16.64) | 50.15 (16.55) | 1.82 (0.09) |  | 0.95 (0.05) | 0.91 (0.04) | 31.42 (2.05) | 30.83 (1.33) |  |  |  |
| decode-matrix/microqr-alphanumeric | 51.33 (19.20) | 51.49 (19.77) | 1.76 (0.09) |  | 0.99 (0.07) |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 75.93 (44.85) | 76.51 (44.37) | 1.88 (0.11) |  | 1.08 (0.12) |  | 34.26 (2.80) | 34.28 (3.62) |  |  | 195.54 (31.65) |
| encode/microqr-byte | 50.18 (16.60) | 51.29 (18.04) | 1.80 (0.00) |  | 0.95 (0.04) | 0.90 (0.02) | 31.57 (2.23) | 31.12 (1.96) |  |  |  |
| decode-matrix/microqr-byte | 52.17 (20.42) | 52.76 (20.58) | 1.85 (0.12) |  | 0.98 (0.06) |  |  |  |  |  |  |
| decode-image/microqr-byte | 75.46 (44.47) | 76.18 (43.99) | 1.90 (0.17) |  | 1.09 (0.08) |  | 33.68 (2.35) | 33.61 (2.36) |  |  | 197.30 (34.49) |
| encode/rmqr-numeric | 56.02 (22.45) | 56.47 (23.06) | 1.79 (0.09) |  | 0.93 (0.04) | 0.90 (0.04) | 31.32 (1.79) | 31.49 (2.05) |  |  |  |
| decode-matrix/rmqr-numeric | 54.83 (23.01) | 54.78 (22.85) | 1.76 (-0.00) |  | 0.96 (0.05) |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 79.76 (48.16) | 80.03 (47.89) | 1.86 (0.12) |  | 1.13 (0.12) |  | 33.85 (2.81) | 33.44 (2.13) |  |  |  |
| encode/rmqr-alphanumeric | 57.32 (23.66) | 58.13 (24.62) | 1.85 (0.14) |  | 0.96 (0.04) | 0.91 (0.03) | 30.84 (0.60) | 31.65 (1.52) |  |  |  |
| decode-matrix/rmqr-alphanumeric | 54.93 (23.52) | 54.97 (22.95) | 1.78 (-0.00) |  | 0.96 (0.06) |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 80.41 (48.32) | 80.27 (48.21) | 1.86 (0.09) |  | 1.25 (0.13) |  | 34.38 (3.48) | 34.75 (4.02) |  |  |  |
| encode/rmqr-byte | 58.93 (25.18) | 58.79 (24.48) | 1.95 (0.21) |  | 0.96 (0.08) | 0.91 (0.05) | 31.44 (1.76) | 31.76 (1.95) |  |  |  |
| decode-matrix/rmqr-byte | 57.74 (26.04) | 57.27 (24.92) | 1.88 (0.14) |  | 1.01 (0.08) |  |  |  |  |  |  |
| decode-image/rmqr-byte | 82.25 (50.63) | 83.35 (51.31) | 2.10 (0.25) |  | 1.84 (0.34) |  | 34.82 (3.20) | 34.73 (3.59) |  |  |  |
