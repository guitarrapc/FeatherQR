5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 34.30 | 34.09 | 32.20 to 36.03 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 34.30 | 34.42 | 32.45 to 36.44 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.81 | 0.35 | 0.10 to 0.66 | |
| encode/qr-numeric | fast_qr-default | default | 0.54 | 0.17 | 0.13 to 0.20 | |
| encode/qr-numeric | zxingcpp-default | default | 0.94 | 0.11 | 0.07 to 0.15 | |
| encode/qr-numeric | zint-default | default | 0.89 | 0.09 | 0.03 to 0.12 | |
| encode/qr-numeric | zxingcpp-net | jit | 30.32 | 2.06 | 0.87 to 3.23 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 30.61 | 1.98 | 0.39 to 3.61 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.82 | 8.26 | 2.73 to 14.45 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 32.31 | 27.86 | 26.48 to 29.78 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 33.42 | 27.00 | 24.99 to 28.73 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.73 | 0.36 | 0.15 to 0.55 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.55 | 0.07 | 0.03 to 0.11 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.95 | 0.07 | 0.02 to 0.13 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.64 | 5.57 | -0.23 to 12.88 | |
| decode-image/qr-numeric | featherqr-jit | jit | 31.81 | 54.69 | 52.59 to 56.28 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 32.25 | 54.00 | 52.21 to 55.74 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 1.79 | 0.34 | 0.13 to 0.55 | |
| decode-image/qr-numeric | rqrr-default | default | 0.58 | 2.19 | 2.15 to 2.24 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.09 | 0.14 | 0.09 to 0.19 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 32.08 | 2.50 | 1.33 to 3.57 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 31.39 | 3.20 | 1.60 to 4.49 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 191.22 | 41.97 | 32.62 to 47.91 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.64 | 16.02 | 11.91 to 20.26 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 33.28 | 35.71 | 33.26 to 37.33 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 33.90 | 34.62 | 32.96 to 36.81 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.73 | 0.39 | 0.20 to 0.76 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.53 | 0.19 | 0.15 to 0.23 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.91 | 0.14 | 0.07 to 0.17 | |
| encode/qr-alphanumeric | zint-default | default | 0.90 | 0.09 | 0.04 to 0.14 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 30.48 | 1.71 | -0.07 to 3.01 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 30.28 | 2.19 | 0.89 to 3.61 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 76.37 | 11.60 | 4.81 to 15.82 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 31.92 | 28.04 | 25.15 to 29.75 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 33.14 | 27.61 | 25.52 to 29.77 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.77 | 0.30 | -0.07 to 0.58 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.53 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.95 | 0.05 | 0.03 to 0.10 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.01 | 5.72 | 1.03 to 11.24 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 31.60 | 54.76 | 52.65 to 57.26 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 32.29 | 55.28 | 52.77 to 57.87 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.76 | 0.49 | 0.24 to 0.74 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.60 | 2.70 | 2.65 to 2.74 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.17 | 0.16 | 0.12 to 0.20 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 31.52 | 2.92 | 1.22 to 4.55 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 31.47 | 3.52 | 1.59 to 4.95 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 192.66 | 41.15 | 31.94 to 51.18 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 81.57 | 15.27 | 10.41 to 22.38 | |
| encode/qr-url | featherqr-jit | jit | 33.38 | 34.61 | 32.88 to 36.83 | |
| encode/qr-url | featherqr-jit-noavx | jit | 33.65 | 35.71 | 33.58 to 38.05 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.81 | 0.51 | 0.05 to 0.80 | |
| encode/qr-url | fast_qr-default | default | 0.53 | 0.20 | 0.16 to 0.23 | |
| encode/qr-url | zxingcpp-default | default | 0.93 | 0.18 | 0.13 to 0.23 | |
| encode/qr-url | zint-default | default | 0.88 | 0.12 | 0.08 to 0.16 | |
| encode/qr-url | zxingcpp-net | jit | 30.55 | 1.38 | 0.40 to 2.32 | |
| encode/qr-url | zxingcpp-net-own | jit | 30.07 | 1.87 | 0.39 to 3.27 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.46 | 12.33 | 6.41 to 15.90 | |
| decode-matrix/qr-url | featherqr-jit | jit | 31.83 | 28.06 | 25.93 to 29.62 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 32.32 | 28.01 | 26.18 to 29.54 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.77 | 0.31 | 0.16 to 0.54 | |
| decode-matrix/qr-url | rqrr-default | default | 0.53 | 0.16 | 0.13 to 0.20 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.93 | 0.07 | 0.03 to 0.11 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.62 | 7.43 | 0.16 to 12.49 | |
| decode-image/qr-url | featherqr-jit | jit | 32.36 | 55.55 | 52.25 to 58.46 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 32.37 | 56.10 | 52.73 to 57.92 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 1.84 | 0.32 | 0.11 to 0.52 | |
| decode-image/qr-url | rqrr-default | default | 0.62 | 3.05 | 3.01 to 3.12 | |
| decode-image/qr-url | zxingcpp-default | default | 1.20 | 0.18 | 0.14 to 0.22 | |
| decode-image/qr-url | zxingcpp-net | jit | 31.86 | 2.90 | 1.21 to 4.05 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 31.51 | 2.84 | 1.15 to 4.36 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 188.86 | 47.27 | 38.85 to 56.88 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.60 | 20.33 | 12.58 to 27.44 | |
| encode/qr-unicode | featherqr-jit | jit | 33.43 | 34.78 | 31.56 to 36.81 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 33.90 | 34.91 | 33.01 to 36.23 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 1.73 | 0.43 | 0.13 to 0.77 | |
| encode/qr-unicode | fast_qr-default | default | 0.54 | 0.23 | 0.17 to 0.29 | |
| encode/qr-unicode | zxingcpp-default | default | 0.93 | 0.22 | 0.18 to 0.25 | |
| encode/qr-unicode | zint-default | default | 0.90 | 0.17 | 0.13 to 0.21 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 76.67 | 24.09 | 18.83 to 29.41 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 32.16 | 28.16 | 26.29 to 29.58 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 32.59 | 28.11 | 25.79 to 29.95 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.79 | 0.39 | -0.14 to 0.74 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.53 | 0.25 | 0.21 to 0.29 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.93 | 0.08 | 0.04 to 0.12 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.05 | 20.14 | 14.21 to 25.92 | |
| decode-image/qr-unicode | featherqr-jit | jit | 32.00 | 55.43 | 53.46 to 57.69 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 32.53 | 55.44 | 53.04 to 57.83 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 1.87 | 0.34 | -0.14 to 0.60 | |
| decode-image/qr-unicode | rqrr-default | default | 0.63 | 3.40 | 3.35 to 3.44 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.21 | 0.21 | 0.15 to 0.27 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 32.35 | 2.43 | 1.39 to 3.81 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 32.06 | 2.61 | 1.36 to 4.06 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 191.82 | 45.29 | 33.85 to 54.03 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.93 | 30.22 | 24.06 to 36.59 | |
| encode/qr-wifi | featherqr-jit | jit | 33.44 | 35.82 | 33.95 to 37.73 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 33.80 | 36.70 | 33.81 to 38.29 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.76 | 0.57 | 0.33 to 0.85 | |
| encode/qr-wifi | fast_qr-default | default | 0.53 | 0.20 | 0.17 to 0.24 | |
| encode/qr-wifi | zxingcpp-default | default | 0.94 | 0.16 | 0.10 to 0.22 | |
| encode/qr-wifi | zint-default | default | 0.88 | 0.12 | 0.08 to 0.18 | |
| encode/qr-wifi | zxingcpp-net | jit | 30.36 | 1.79 | 0.55 to 3.68 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 30.48 | 2.20 | 0.37 to 3.50 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.98 | 12.63 | 5.98 to 18.31 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 32.10 | 28.09 | 25.79 to 31.06 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 32.44 | 28.22 | 26.47 to 29.66 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 1.74 | 0.35 | 0.09 to 0.54 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.54 | 0.15 | 0.11 to 0.18 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.93 | 0.07 | 0.01 to 0.12 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.52 | 7.27 | 1.42 to 11.11 | |
| decode-image/qr-wifi | featherqr-jit | jit | 32.15 | 55.49 | 53.61 to 57.06 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 31.55 | 56.41 | 54.12 to 58.33 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 1.81 | 0.34 | -0.04 to 0.52 | |
| decode-image/qr-wifi | rqrr-default | default | 0.60 | 3.04 | 3.00 to 3.09 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.18 | 0.16 | 0.11 to 0.24 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 31.46 | 2.97 | 1.27 to 4.33 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 31.53 | 2.37 | 1.16 to 3.94 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 188.77 | 44.99 | 35.36 to 52.39 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.45 | 17.16 | 12.15 to 23.47 | |
| encode/microqr-numeric | featherqr-jit | jit | 34.50 | 16.78 | 15.69 to 18.97 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 34.71 | 16.61 | 14.99 to 18.36 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 1.82 | 0.05 | -0.23 to 0.37 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.94 | 0.04 | -0.01 to 0.11 | |
| encode/microqr-numeric | zint-default | default | 0.88 | 0.03 | -0.00 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 29.75 | 1.65 | 0.42 to 2.75 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 30.40 | 0.86 | -0.02 to 2.55 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 32.39 | 19.75 | 18.63 to 21.28 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 32.48 | 19.95 | 18.88 to 20.97 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.74 | 0.05 | -0.11 to 0.21 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.91 | 0.08 | 0.00 to 0.12 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 32.09 | 44.36 | 42.50 to 47.44 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 32.14 | 44.35 | 42.45 to 46.19 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 1.77 | 0.08 | -0.10 to 0.30 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.96 | 0.10 | 0.05 to 0.14 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 31.46 | 2.36 | 1.44 to 3.50 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 31.18 | 3.35 | 1.60 to 4.41 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 164.48 | 32.28 | 23.57 to 39.70 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 33.57 | 16.90 | 15.35 to 18.46 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 33.20 | 17.58 | 15.86 to 18.93 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.76 | 0.08 | -0.22 to 0.29 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.94 | 0.02 | -0.07 to 0.05 | |
| encode/microqr-alphanumeric | zint-default | default | 0.90 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 29.57 | 1.92 | 0.72 to 3.42 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 29.55 | 1.53 | 0.19 to 2.84 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 32.84 | 19.29 | 17.71 to 21.24 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 32.45 | 20.42 | 19.03 to 21.50 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.74 | 0.07 | -0.22 to 0.20 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.92 | 0.05 | 0.01 to 0.10 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 32.52 | 44.43 | 42.73 to 47.08 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 32.73 | 45.17 | 43.17 to 47.15 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.72 | 0.13 | -0.01 to 0.29 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.99 | 0.11 | 0.07 to 0.15 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 31.14 | 2.20 | 0.96 to 4.14 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 31.61 | 2.18 | 1.04 to 3.58 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 163.42 | 34.68 | 27.25 to 41.64 | |
| encode/microqr-byte | featherqr-jit | jit | 33.59 | 16.84 | 15.30 to 18.74 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 33.98 | 16.31 | 14.65 to 17.91 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.74 | 0.07 | -0.06 to 0.26 | |
| encode/microqr-byte | zxingcpp-default | default | 0.93 | 0.04 | -0.00 to 0.07 | |
| encode/microqr-byte | zint-default | default | 0.89 | 0.03 | -0.02 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 30.31 | 1.57 | -0.01 to 2.78 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 29.91 | 2.19 | 0.59 to 3.21 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 32.18 | 20.31 | 18.55 to 22.18 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 32.22 | 20.68 | 18.66 to 22.68 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 1.71 | 0.04 | -0.08 to 0.17 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.92 | 0.07 | 0.01 to 0.12 | |
| decode-image/microqr-byte | featherqr-jit | jit | 31.89 | 44.41 | 42.54 to 46.31 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 32.56 | 44.17 | 42.28 to 45.98 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.84 | 0.05 | -0.29 to 0.34 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.01 | 0.10 | 0.02 to 0.14 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 31.35 | 2.78 | 2.02 to 3.94 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 31.49 | 2.87 | 1.33 to 4.22 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 165.44 | 32.06 | 25.53 to 40.60 | |
| encode/rmqr-numeric | featherqr-jit | jit | 33.41 | 23.05 | 20.07 to 24.55 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 34.14 | 22.39 | 21.15 to 24.08 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.76 | 0.06 | -0.06 to 0.27 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.96 | 0.04 | 0.01 to 0.08 | |
| encode/rmqr-numeric | zint-default | default | 0.88 | 0.02 | -0.05 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 30.03 | 1.39 | 0.16 to 3.09 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 29.70 | 1.54 | -0.06 to 3.14 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 32.04 | 22.86 | 20.99 to 24.28 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 32.19 | 23.35 | 21.53 to 24.54 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.74 | 0.05 | -0.11 to 0.50 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.95 | 0.06 | 0.03 to 0.11 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 31.81 | 47.77 | 46.00 to 49.56 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 32.07 | 48.15 | 46.42 to 50.80 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.77 | 0.09 | -0.31 to 0.65 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.02 | 0.11 | 0.06 to 0.17 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 31.69 | 2.99 | 1.87 to 4.44 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 32.34 | 2.28 | 0.34 to 4.67 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 34.05 | 23.45 | 21.41 to 25.41 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 33.88 | 23.13 | 20.93 to 24.79 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.74 | 0.09 | -0.07 to 0.27 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.91 | 0.05 | 0.03 to 0.09 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.90 | 0.03 | -0.00 to 0.06 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 29.67 | 1.98 | 0.41 to 3.05 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 30.00 | 1.35 | 0.03 to 2.68 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 32.05 | 23.11 | 21.33 to 24.73 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 32.16 | 23.35 | 21.21 to 24.92 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.70 | 0.08 | -0.34 to 0.22 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.93 | 0.06 | 0.02 to 0.10 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 32.27 | 48.52 | 47.14 to 50.43 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 32.89 | 48.63 | 46.49 to 51.14 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.78 | 0.11 | -0.11 to 0.27 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.15 | 0.15 | 0.10 to 0.21 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 31.96 | 2.95 | 1.12 to 4.57 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 31.49 | 2.26 | 0.68 to 4.46 | |
| encode/rmqr-byte | featherqr-jit | jit | 33.51 | 25.15 | 23.18 to 27.31 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 33.90 | 25.31 | 23.69 to 26.57 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.75 | 0.20 | 0.02 to 0.80 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.91 | 0.07 | 0.03 to 0.10 | |
| encode/rmqr-byte | zint-default | default | 0.88 | 0.04 | 0.02 to 0.06 | |
| encode/rmqr-byte | zxingcpp-net | jit | 29.80 | 2.53 | 1.22 to 3.59 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 29.66 | 1.73 | -0.04 to 3.13 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 32.73 | 24.80 | 23.45 to 25.94 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 32.88 | 24.94 | 23.28 to 26.26 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.73 | 0.12 | -0.03 to 0.27 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.91 | 0.09 | 0.06 to 0.12 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 32.07 | 51.53 | 48.69 to 52.64 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 32.31 | 50.98 | 49.13 to 52.71 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 1.85 | 0.21 | 0.09 to 0.42 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.54 | 0.35 | 0.26 to 0.45 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 31.62 | 3.23 | 1.60 to 4.62 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 32.12 | 2.28 | 0.76 to 3.82 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 68.39 (34.09) | 68.73 (34.42) | 2.15 (0.35) | 0.71 (0.17) | 1.05 (0.11) | 0.98 (0.09) | 32.38 (2.06) | 32.60 (1.98) | 86.09 (8.26) |  |  |
| decode-matrix/qr-numeric | 60.16 (27.86) | 60.42 (27.00) | 2.09 (0.36) |  | 1.02 (0.07) |  |  |  | 85.22 (5.57) | 0.62 (0.07) |  |
| decode-image/qr-numeric | 86.50 (54.69) | 86.25 (54.00) | 2.13 (0.34) |  | 1.23 (0.14) |  | 34.58 (2.50) | 34.59 (3.20) | 96.66 (16.02) | 2.77 (2.19) | 233.19 (41.97) |
| encode/qr-alphanumeric | 68.99 (35.71) | 68.52 (34.62) | 2.11 (0.39) | 0.72 (0.19) | 1.05 (0.14) | 0.99 (0.09) | 32.18 (1.71) | 32.48 (2.19) | 87.96 (11.60) |  |  |
| decode-matrix/qr-alphanumeric | 59.96 (28.04) | 60.75 (27.61) | 2.08 (0.30) |  | 1.00 (0.05) |  |  |  | 84.72 (5.72) | 0.63 (0.10) |  |
| decode-image/qr-alphanumeric | 86.37 (54.76) | 87.57 (55.28) | 2.25 (0.49) |  | 1.34 (0.16) |  | 34.45 (2.92) | 34.99 (3.52) | 96.84 (15.27) | 3.29 (2.70) | 233.81 (41.15) |
| encode/qr-url | 67.99 (34.61) | 69.36 (35.71) | 2.32 (0.51) | 0.73 (0.20) | 1.10 (0.18) | 1.00 (0.12) | 31.93 (1.38) | 31.94 (1.87) | 87.79 (12.33) |  |  |
| decode-matrix/qr-url | 59.90 (28.06) | 60.33 (28.01) | 2.08 (0.31) |  | 1.00 (0.07) |  |  |  | 86.04 (7.43) | 0.69 (0.16) |  |
| decode-image/qr-url | 87.91 (55.55) | 88.47 (56.10) | 2.16 (0.32) |  | 1.38 (0.18) |  | 34.75 (2.90) | 34.35 (2.84) | 99.93 (20.33) | 3.67 (3.05) | 236.12 (47.27) |
| encode/qr-unicode | 68.20 (34.78) | 68.81 (34.91) | 2.16 (0.43) | 0.77 (0.23) | 1.14 (0.22) | 1.06 (0.17) | rejected | rejected | 100.76 (24.09) |  |  |
| decode-matrix/qr-unicode | 60.31 (28.16) | 60.70 (28.11) | 2.18 (0.39) |  | 1.01 (0.08) |  |  |  | 97.20 (20.14) | 0.79 (0.25) |  |
| decode-image/qr-unicode | 87.43 (55.43) | 87.97 (55.44) | 2.22 (0.34) |  | 1.42 (0.21) |  | 34.78 (2.43) | 34.67 (2.61) | 111.16 (30.22) | 4.02 (3.40) | 237.12 (45.29) |
| encode/qr-wifi | 69.26 (35.82) | 70.50 (36.70) | 2.34 (0.57) | 0.73 (0.20) | 1.10 (0.16) | 1.00 (0.12) | 32.15 (1.79) | 32.67 (2.20) | 88.60 (12.63) |  |  |
| decode-matrix/qr-wifi | 60.19 (28.09) | 60.66 (28.22) | 2.09 (0.35) |  | 1.00 (0.07) |  |  |  | 84.79 (7.27) | 0.68 (0.15) |  |
| decode-image/qr-wifi | 87.64 (55.49) | 87.96 (56.41) | 2.15 (0.34) |  | 1.34 (0.16) |  | 34.43 (2.97) | 33.91 (2.37) | 97.61 (17.16) | 3.64 (3.04) | 233.76 (44.99) |
| encode/microqr-numeric | 51.28 (16.78) | 51.32 (16.61) | 1.87 (0.05) |  | 0.98 (0.04) | 0.91 (0.03) | 31.40 (1.65) | 31.25 (0.86) |  |  |  |
| decode-matrix/microqr-numeric | 52.14 (19.75) | 52.43 (19.95) | 1.79 (0.05) |  | 0.99 (0.08) |  |  |  |  |  |  |
| decode-image/microqr-numeric | 76.45 (44.36) | 76.49 (44.35) | 1.85 (0.08) |  | 1.06 (0.10) |  | 33.82 (2.36) | 34.53 (3.35) |  |  | 196.76 (32.28) |
| encode/microqr-alphanumeric | 50.47 (16.90) | 50.78 (17.58) | 1.84 (0.08) |  | 0.96 (0.02) | 0.93 (0.03) | 31.49 (1.92) | 31.08 (1.53) |  |  |  |
| decode-matrix/microqr-alphanumeric | 52.13 (19.29) | 52.86 (20.42) | 1.81 (0.07) |  | 0.97 (0.05) |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 76.95 (44.43) | 77.90 (45.17) | 1.85 (0.13) |  | 1.10 (0.11) |  | 33.34 (2.20) | 33.79 (2.18) |  |  | 198.10 (34.68) |
| encode/microqr-byte | 50.43 (16.84) | 50.29 (16.31) | 1.81 (0.07) |  | 0.98 (0.04) | 0.92 (0.03) | 31.88 (1.57) | 32.10 (2.19) |  |  |  |
| decode-matrix/microqr-byte | 52.50 (20.31) | 52.90 (20.68) | 1.74 (0.04) |  | 1.00 (0.07) |  |  |  |  |  |  |
| decode-image/microqr-byte | 76.30 (44.41) | 76.73 (44.17) | 1.88 (0.05) |  | 1.11 (0.10) |  | 34.13 (2.78) | 34.36 (2.87) |  |  | 197.50 (32.06) |
| encode/rmqr-numeric | 56.46 (23.05) | 56.53 (22.39) | 1.82 (0.06) |  | 1.00 (0.04) | 0.90 (0.02) | 31.42 (1.39) | 31.24 (1.54) |  |  |  |
| decode-matrix/rmqr-numeric | 54.90 (22.86) | 55.55 (23.35) | 1.79 (0.05) |  | 1.01 (0.06) |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 79.58 (47.77) | 80.23 (48.15) | 1.86 (0.09) |  | 1.13 (0.11) |  | 34.68 (2.99) | 34.62 (2.28) |  |  |  |
| encode/rmqr-alphanumeric | 57.49 (23.45) | 57.01 (23.13) | 1.83 (0.09) |  | 0.96 (0.05) | 0.93 (0.03) | 31.65 (1.98) | 31.35 (1.35) |  |  |  |
| decode-matrix/rmqr-alphanumeric | 55.16 (23.11) | 55.50 (23.35) | 1.79 (0.08) |  | 1.00 (0.06) |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 80.79 (48.52) | 81.51 (48.63) | 1.88 (0.11) |  | 1.29 (0.15) |  | 34.92 (2.95) | 33.76 (2.26) |  |  |  |
| encode/rmqr-byte | 58.67 (25.15) | 59.21 (25.31) | 1.95 (0.20) |  | 0.98 (0.07) | 0.93 (0.04) | 32.33 (2.53) | 31.40 (1.73) |  |  |  |
| decode-matrix/rmqr-byte | 57.53 (24.80) | 57.81 (24.94) | 1.85 (0.12) |  | 1.00 (0.09) |  |  |  |  |  |  |
| decode-image/rmqr-byte | 83.60 (51.53) | 83.29 (50.98) | 2.06 (0.21) |  | 1.89 (0.35) |  | 34.85 (3.23) | 34.40 (2.28) |  |  |  |
