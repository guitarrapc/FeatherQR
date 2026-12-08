5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 43.33 | 41.22 | 32.40 to 44.66 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 43.79 | 39.06 | 36.36 to 41.58 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.95 | 0.80 | 0.12 to 1.56 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.89 | 0.24 to 1.52 | |
| encode/qr-numeric | fast_qr-default | default | 0.77 | 0.16 | 0.13 to 0.18 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.16 | 0.14 to 0.18 | |
| encode/qr-numeric | zxingcpp-default | default | 1.20 | 0.16 | 0.10 to 0.23 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.16 | 0.11 to 0.22 | |
| encode/qr-numeric | zint-default | default | 1.17 | 0.10 | 0.07 to 0.15 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.17 | 0.10 | 0.02 to 0.15 | |
| encode/qr-numeric | zxingcpp-net | jit | 38.55 | 2.69 | -5.32 to 9.93 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 38.99 | 1.82 | -4.88 to 5.68 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.30 | 12.36 | 6.65 to 19.91 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.07 | 0.02 to 0.14 | |
| encode/qr-numeric | qrcode-default | default | 0.76 | 0.21 | 0.19 to 0.25 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.75 | 0.21 | 0.18 to 0.24 | |
| encode/qr-numeric | gozxing-default | default | 1.50 | 0.19 | 0.04 to 0.37 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.45 | 0.20 | 0.02 to 0.36 | |
| encode/qr-numeric | go-qrcode-default | default | 1.34 | 0.22 | -0.06 to 0.47 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.30 | 0.19 | 0.04 to 0.37 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 41.75 | 31.87 | 29.45 to 36.40 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 41.47 | 33.77 | 30.94 to 36.62 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.96 | 0.55 | -0.10 to 1.15 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.48 | -0.21 to 1.05 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.77 | 0.10 | 0.07 to 0.16 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.08 | 0.06 to 0.13 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.20 | 0.12 | 0.06 to 0.20 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.12 | 0.07 to 0.20 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.87 | 6.15 | -1.55 to 11.55 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.16 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.16 | 0.02 | -0.10 to 0.14 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.45 | 0.04 | -0.12 to 0.19 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.42 | 0.02 | -0.12 to 0.15 | |
| decode-image/qr-numeric | featherqr-jit | jit | 41.12 | 64.21 | 61.66 to 67.21 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 41.66 | 63.51 | 60.39 to 67.05 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 3.06 | 0.89 | 0.05 to 1.59 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.02 | 0.96 | 0.11 to 1.62 | |
| decode-image/qr-numeric | rqrr-default | default | 0.82 | 4.19 | 4.12 to 4.31 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.81 | 3.05 | 3.00 to 3.12 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.37 | 0.24 | 0.17 to 0.35 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.37 | 0.20 | 0.15 to 0.27 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 39.85 | 5.36 | 2.90 to 9.29 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 40.56 | 4.98 | -0.24 to 11.05 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 258.82 | 59.60 | 47.06 to 72.97 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.40 | 20.68 | 14.99 to 26.25 | |
| decode-image/qr-numeric | quirc-default | default | 1.34 | 0.76 | 0.69 to 0.81 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.33 | 0.58 | 0.53 to 0.61 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.78 | 1.29 | 1.01 to 1.52 | |
| decode-image/qr-numeric | gozxing-default | default | 1.48 | 0.28 | 0.16 to 0.43 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.50 | 0.19 | 0.08 to 0.41 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 43.70 | 42.44 | 37.18 to 45.26 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 43.12 | 42.46 | 38.26 to 44.93 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.00 | 0.66 | -0.10 to 1.40 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.82 | 0.12 to 1.20 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.76 | 0.18 | 0.15 to 0.20 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.18 | 0.16 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.19 | 0.21 | 0.14 to 0.28 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.21 | 0.14 to 0.26 | |
| encode/qr-alphanumeric | zint-default | default | 1.15 | 0.14 | 0.10 to 0.19 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.16 | 0.15 | 0.11 to 0.19 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 39.08 | 1.86 | -0.25 to 11.84 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 38.58 | 1.94 | -7.05 to 6.24 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.86 | 14.86 | 6.54 to 22.22 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.09 | 0.05 to 0.15 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.76 | 0.32 | 0.30 to 0.34 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.31 | 0.29 to 0.34 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.50 | 0.28 | 0.13 to 0.46 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.45 | 0.36 | 0.17 to 0.52 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.29 | 0.31 | 0.19 to 0.44 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.29 | 0.29 | 0.15 to 0.44 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 41.19 | 34.70 | 31.47 to 37.32 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 41.53 | 34.70 | 32.23 to 39.35 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.93 | 0.59 | 0.04 to 1.38 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.83 | 1.01 | 0.29 to 1.48 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.77 | 0.12 | 0.10 to 0.16 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.13 | 0.11 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.21 | 0.11 | 0.03 to 0.19 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.79 | 6.98 | 2.12 to 12.51 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.16 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.15 | 0.02 | -0.02 to 0.07 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.45 | 0.04 | -0.09 to 0.15 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.44 | 0.01 | -0.12 to 0.15 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 41.48 | 65.50 | 59.04 to 68.21 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 42.50 | 65.61 | 56.09 to 70.08 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.02 | 0.65 | 0.04 to 1.33 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.18 | 0.65 | 0.06 to 1.29 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.85 | 5.19 | 5.08 to 5.32 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.85 | 3.80 | 3.74 to 3.95 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.48 | 0.24 | 0.15 to 0.34 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.48 | 0.22 | 0.14 to 0.27 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 40.46 | 4.92 | 0.43 to 7.66 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 39.66 | 5.62 | 3.07 to 7.21 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 261.13 | 67.61 | 55.13 to 76.06 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.61 | 23.15 | 15.77 to 32.28 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.42 | 0.96 | 0.89 to 1.03 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.42 | 0.72 | 0.64 to 0.79 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.82 | 1.43 | 1.20 to 1.80 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.48 | 0.36 | 0.19 to 0.51 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.45 | 0.40 | 0.23 to 0.55 | |
| encode/qr-url | featherqr-jit | jit | 42.74 | 42.43 | 39.26 to 44.53 | |
| encode/qr-url | featherqr-jit-noavx | jit | 43.89 | 40.71 | 37.69 to 44.47 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 3.04 | 0.52 | 0.07 to 1.20 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.80 | -0.01 to 1.35 | |
| encode/qr-url | fast_qr-default | default | 0.76 | 0.20 | 0.18 to 0.23 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.20 | 0.16 to 0.22 | |
| encode/qr-url | zxingcpp-default | default | 1.19 | 0.27 | 0.21 to 0.31 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.27 | 0.23 to 0.32 | |
| encode/qr-url | zint-default | default | 1.17 | 0.19 | 0.14 to 0.24 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.16 | 0.19 | 0.15 to 0.23 | |
| encode/qr-url | zxingcpp-net | jit | 38.18 | 2.58 | 0.09 to 5.63 | |
| encode/qr-url | zxingcpp-net-own | jit | 39.53 | 1.07 | -5.42 to 4.72 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 106.99 | 18.20 | 12.23 to 23.67 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.12 | 0.07 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.76 | 0.42 | 0.39 to 0.45 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.42 | 0.40 to 0.45 | |
| encode/qr-url | gozxing-default | default | 1.48 | 0.39 | 0.21 to 0.60 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.42 | 0.43 | 0.28 to 0.54 | |
| encode/qr-url | go-qrcode-default | default | 1.27 | 0.45 | 0.31 to 0.57 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.26 | 0.51 | 0.34 to 0.63 | |
| decode-matrix/qr-url | featherqr-jit | jit | 41.24 | 33.90 | 31.37 to 36.31 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 41.92 | 34.43 | 30.92 to 36.75 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 3.02 | 0.52 | -0.12 to 1.30 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.74 | 0.14 to 1.25 | |
| decode-matrix/qr-url | rqrr-default | default | 0.77 | 0.23 | 0.20 to 0.27 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.23 | 0.20 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.21 | 0.12 | 0.06 to 0.17 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.21 | 0.11 | 0.07 to 0.16 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.88 | 7.15 | -2.30 to 16.50 | |
| decode-matrix/qr-url | quirc-default | default | 1.17 | 0.01 | -0.03 to 0.07 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 1.16 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-url | gozxing-default | default | 1.50 | 0.02 | -0.19 to 0.21 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.50 | 0.01 | -0.11 to 0.15 | |
| decode-image/qr-url | featherqr-jit | jit | 40.53 | 64.04 | 61.84 to 66.70 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 41.00 | 65.40 | 61.74 to 68.37 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 3.07 | 0.76 | 0.17 to 1.59 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.07 | 0.77 | 0.10 to 1.37 | |
| decode-image/qr-url | rqrr-default | default | 0.86 | 5.76 | 5.61 to 5.95 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.86 | 4.36 | 4.22 to 4.52 | |
| decode-image/qr-url | zxingcpp-default | default | 1.53 | 0.24 | 0.16 to 0.35 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.54 | 0.22 | 0.13 to 0.35 | |
| decode-image/qr-url | zxingcpp-net | jit | 41.40 | 3.80 | 1.55 to 6.89 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 40.26 | 4.72 | 1.63 to 7.15 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 258.17 | 69.82 | 57.75 to 77.99 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.29 | 25.89 | 21.17 to 31.64 | |
| decode-image/qr-url | quirc-default | default | 1.46 | 1.06 | 1.00 to 1.16 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.48 | 0.81 | 0.72 to 0.88 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.85 | 1.75 | 1.46 to 2.18 | |
| decode-image/qr-url | gozxing-default | default | 1.50 | 0.42 | 0.22 to 0.62 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.49 | 0.37 | 0.19 to 0.63 | |
| encode/qr-unicode | featherqr-jit | jit | 42.86 | 41.14 | 37.75 to 43.67 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 44.01 | 40.13 | 35.21 to 44.84 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 3.10 | 0.80 | 0.02 to 1.46 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.11 | 0.84 | 0.02 to 1.39 | |
| encode/qr-unicode | fast_qr-default | default | 0.76 | 0.22 | 0.18 to 0.28 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.21 | 0.19 to 0.25 | |
| encode/qr-unicode | zxingcpp-default | default | 1.20 | 0.34 | 0.28 to 0.42 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.33 | 0.28 to 0.38 | |
| encode/qr-unicode | zint-default | default | 1.17 | 0.23 | 0.20 to 0.28 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.16 | 0.24 | 0.20 to 0.29 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 107.94 | 42.90 | 37.03 to 49.78 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.14 | 0.11 to 0.17 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.46 | 0.57 | 0.46 to 0.68 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.42 | 0.59 | 0.43 to 0.72 | |
| encode/qr-unicode | go-qrcode-default | default | 1.24 | 0.78 | 0.63 to 0.89 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.27 | 0.68 | 0.56 to 0.78 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 40.77 | 34.48 | 32.45 to 36.76 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 41.19 | 35.20 | 30.90 to 37.63 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 3.13 | 0.64 | 0.12 to 1.23 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.07 | 0.63 | -0.16 to 1.71 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.76 | 0.39 | 0.37 to 0.41 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.39 | 0.36 to 0.44 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.22 | 0.11 | 0.07 to 0.19 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.22 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.65 | 29.15 | 24.30 to 35.15 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.16 | 0.02 | -0.01 to 0.07 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.18 | 0.02 | -0.03 to 0.09 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.53 | 0.01 | -0.13 to 0.25 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.51 | 0.02 | -0.10 to 0.20 | |
| decode-image/qr-unicode | featherqr-jit | jit | 40.78 | 65.39 | 62.33 to 71.97 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 40.67 | 67.73 | 63.35 to 71.27 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 3.16 | 0.78 | -0.04 to 1.64 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.34 | 0.54 | -0.08 to 1.45 | |
| decode-image/qr-unicode | rqrr-default | default | 0.89 | 6.35 | 6.22 to 6.45 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.87 | 4.86 | 4.78 to 5.02 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.60 | 0.26 | 0.17 to 0.40 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.59 | 0.30 | 0.19 to 0.40 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 39.60 | 4.98 | 1.82 to 8.36 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 40.44 | 4.90 | 0.53 to 8.41 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 262.00 | 73.72 | 66.32 to 82.53 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.50 | 48.27 | 40.38 to 55.24 | |
| decode-image/qr-unicode | quirc-default | default | 1.51 | 1.16 | 1.10 to 1.22 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.53 | 0.87 | 0.79 to 0.94 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.96 | 2.11 | 1.86 to 2.37 | |
| decode-image/qr-unicode | gozxing-default | default | 1.53 | 0.52 | 0.37 to 0.68 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.50 | 0.50 | 0.33 to 0.66 | |
| encode/qr-wifi | featherqr-jit | jit | 42.56 | 43.05 | 39.72 to 46.73 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 43.60 | 39.87 | 37.70 to 42.18 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 3.00 | 0.55 | -0.14 to 1.33 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.15 | 0.62 | 0.10 to 1.37 | |
| encode/qr-wifi | fast_qr-default | default | 0.76 | 0.20 | 0.17 to 0.23 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.19 | 0.17 to 0.22 | |
| encode/qr-wifi | zxingcpp-default | default | 1.20 | 0.29 | 0.21 to 0.38 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.27 | 0.19 to 0.35 | |
| encode/qr-wifi | zint-default | default | 1.16 | 0.19 | 0.15 to 0.25 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.15 | 0.19 | 0.16 to 0.23 | |
| encode/qr-wifi | zxingcpp-net | jit | 38.37 | 1.95 | -0.44 to 4.17 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 38.55 | 2.10 | -3.08 to 4.03 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.30 | 14.83 | 8.81 to 20.09 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.12 | 0.07 to 0.18 | |
| encode/qr-wifi | qrcode-default | default | 0.75 | 0.43 | 0.40 to 0.45 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.75 | 0.43 | 0.40 to 0.46 | |
| encode/qr-wifi | gozxing-default | default | 1.45 | 0.41 | 0.24 to 0.54 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.46 | 0.41 | 0.31 to 0.57 | |
| encode/qr-wifi | go-qrcode-default | default | 1.27 | 0.49 | 0.37 to 0.63 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.27 | 0.47 | 0.34 to 0.59 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 41.02 | 34.24 | 32.05 to 38.19 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 41.92 | 35.45 | 32.01 to 40.02 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 3.10 | 0.49 | -0.22 to 1.23 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.00 | 0.55 | -0.19 to 1.22 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.77 | 0.23 | 0.20 to 0.28 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.23 | 0.20 to 0.27 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.21 | 0.13 | 0.04 to 0.19 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.22 | 0.11 | 0.07 to 0.18 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.64 | 7.89 | 3.24 to 14.41 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.15 | 0.03 | -0.01 to 0.06 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.16 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.46 | 0.08 | -0.09 to 0.21 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.49 | 0.02 | -0.12 to 0.21 | |
| decode-image/qr-wifi | featherqr-jit | jit | 41.33 | 67.69 | 60.34 to 71.85 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 41.21 | 67.56 | 62.44 to 72.83 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 3.05 | 0.61 | -0.17 to 1.32 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.22 | 0.76 | 0.14 to 1.36 | |
| decode-image/qr-wifi | rqrr-default | default | 0.86 | 5.83 | 5.68 to 5.92 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.86 | 4.30 | 4.23 to 4.40 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.53 | 0.26 | 0.18 to 0.32 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.52 | 0.25 | 0.19 to 0.31 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 39.80 | 5.55 | 2.58 to 10.57 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 40.76 | 5.08 | 1.82 to 7.51 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 259.34 | 67.98 | 57.97 to 75.90 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.90 | 26.51 | 19.91 to 33.40 | |
| decode-image/qr-wifi | quirc-default | default | 1.46 | 1.02 | 0.96 to 1.14 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.49 | 0.82 | 0.68 to 0.97 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.93 | 1.74 | 1.49 to 2.20 | |
| decode-image/qr-wifi | gozxing-default | default | 1.47 | 0.46 | 0.32 to 0.56 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.46 | 0.44 | 0.29 to 0.58 | |
| encode/microqr-numeric | featherqr-jit | jit | 42.98 | 22.31 | 18.49 to 28.95 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 43.10 | 20.08 | 16.26 to 25.28 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.90 | 0.24 | -0.49 to 0.64 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | -0.11 | -0.49 to 0.66 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.21 | 0.06 | -0.02 to 0.13 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.05 | 0.01 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 1.16 | 0.04 | -0.00 to 0.07 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.17 | 0.03 | -0.01 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 38.17 | 2.00 | -0.76 to 4.28 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 37.90 | 2.47 | -3.76 to 7.47 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.01 | -0.07 to 0.03 | |
| encode/microqr-numeric | qrcode-default | default | 0.76 | 0.01 | -0.01 to 0.04 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.75 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 41.09 | 25.73 | 22.62 to 27.54 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 41.55 | 26.25 | 23.55 to 29.52 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.98 | 0.34 | -0.47 to 1.03 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.27 | -0.36 to 0.71 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.21 | 0.09 | 0.02 to 0.16 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.09 | 0.06 to 0.14 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 40.59 | 54.37 | 50.83 to 57.46 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 41.33 | 57.67 | 45.61 to 62.65 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.81 | 0.42 | -0.38 to 0.80 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.09 | 0.10 | -0.35 to 0.74 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.29 | 0.13 | 0.09 to 0.20 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.29 | 0.14 | 0.09 to 0.19 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 40.34 | 5.64 | -3.55 to 10.96 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 39.76 | 4.78 | 2.93 to 6.89 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 227.16 | 41.85 | 28.56 to 50.08 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 42.90 | 22.34 | 19.79 to 26.11 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 43.80 | 19.30 | 17.25 to 22.77 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.15 | -0.15 | -0.53 to 0.79 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.84 | 0.24 | -0.41 to 0.67 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.20 | 0.05 | 0.00 to 0.12 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.05 | 0.02 to 0.11 | |
| encode/microqr-alphanumeric | zint-default | default | 1.17 | 0.03 | -0.01 to 0.06 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.17 | 0.03 | -0.02 to 0.09 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 38.46 | 1.63 | -0.35 to 3.57 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 38.03 | 2.53 | -0.31 to 5.20 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.20 | 0.01 | -0.03 to 0.08 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 42.22 | 23.93 | 17.50 to 28.70 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 42.25 | 24.38 | 15.92 to 29.91 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.84 | 0.18 | -0.35 to 0.77 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.28 | 0.05 | -0.45 to 0.58 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.20 | 0.11 | 0.05 to 0.20 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.09 | 0.01 to 0.17 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 41.67 | 54.02 | 49.19 to 58.42 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.08 | 53.63 | 49.64 to 58.27 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.18 | -0.04 | -0.81 to 0.79 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.07 | 0.18 | -0.43 to 1.03 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.30 | 0.16 | 0.08 to 0.28 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.28 | 0.16 | 0.11 to 0.22 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 41.21 | 4.25 | -1.65 to 8.38 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 39.98 | 5.27 | 2.50 to 7.48 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 226.29 | 48.61 | 33.75 to 57.67 | |
| encode/microqr-byte | featherqr-jit | jit | 43.73 | 22.94 | 19.67 to 25.67 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 44.61 | 19.83 | 17.50 to 25.96 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.90 | 0.21 | -0.38 to 0.75 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.99 | 0.15 | -0.44 to 0.70 | |
| encode/microqr-byte | zxingcpp-default | default | 1.21 | 0.06 | -0.01 to 0.12 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.07 | 0.00 to 0.13 | |
| encode/microqr-byte | zint-default | default | 1.17 | 0.02 | -0.01 to 0.09 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.17 | 0.04 | -0.01 to 0.09 | |
| encode/microqr-byte | zxingcpp-net | jit | 39.02 | 3.05 | -0.25 to 10.01 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 38.74 | 2.64 | -1.26 to 7.47 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.22 | 0.02 | -0.01 to 0.06 | |
| encode/microqr-byte | qrcode-default | default | 0.76 | 0.02 | -0.01 to 0.05 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.76 | 0.03 | -0.00 to 0.06 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 41.28 | 26.33 | 22.55 to 31.00 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 42.40 | 24.41 | 18.54 to 29.04 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 3.17 | -0.00 | -0.54 to 0.73 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.02 | 0.38 | -0.03 to 1.15 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.21 | 0.10 | 0.05 to 0.18 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.11 | 0.05 to 0.17 | |
| decode-image/microqr-byte | featherqr-jit | jit | 41.18 | 53.20 | 50.81 to 55.96 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 41.72 | 53.00 | 48.88 to 55.94 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 3.19 | 0.05 | -0.58 to 0.86 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.12 | 0.12 | -0.51 to 0.81 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.31 | 0.16 | 0.09 to 0.21 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.31 | 0.15 | 0.08 to 0.20 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 41.34 | 3.98 | -1.78 to 6.46 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 40.90 | 4.61 | 1.58 to 7.02 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 226.53 | 48.19 | 36.84 to 55.04 | |
| encode/rmqr-numeric | featherqr-jit | jit | 43.97 | 26.78 | 23.24 to 30.33 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 43.66 | 25.71 | 23.22 to 28.04 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.94 | 0.41 | -0.45 to 1.02 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.98 | 0.14 | -0.56 to 0.73 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.20 | 0.07 | -0.03 to 0.13 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.05 | 0.02 to 0.07 | |
| encode/rmqr-numeric | zint-default | default | 1.17 | 0.03 | -0.00 to 0.06 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.17 | 0.04 | -0.00 to 0.07 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 38.65 | 1.65 | -0.14 to 3.32 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 38.23 | 2.39 | 0.85 to 5.35 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 41.20 | 25.91 | 24.10 to 27.67 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 41.61 | 28.97 | 23.54 to 30.97 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.08 | 0.12 | -0.60 to 1.07 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.07 | 0.15 | -0.70 to 0.67 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.20 | 0.10 | 0.06 to 0.17 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.20 | 0.10 | 0.07 to 0.14 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 41.55 | 53.72 | 50.70 to 56.40 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 42.30 | 58.20 | 55.42 to 61.57 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.04 | 0.02 | -0.69 to 0.69 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.22 | -0.14 | -0.61 to 0.65 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.32 | 0.18 | 0.12 to 0.22 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.32 | 0.16 | 0.13 to 0.21 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 40.08 | 5.43 | -1.44 to 9.16 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 39.93 | 5.08 | 3.67 to 7.36 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 42.77 | 27.07 | 24.90 to 29.23 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.40 | 26.40 | 23.41 to 27.70 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.10 | 0.37 | -0.15 to 1.06 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.07 | 0.03 | -0.65 to 0.78 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.20 | 0.07 | 0.02 to 0.13 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.07 | 0.04 to 0.10 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.17 | 0.03 | 0.01 to 0.08 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.16 | 0.04 | 0.01 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 38.30 | 2.02 | -2.86 to 4.51 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 38.32 | 2.21 | -1.94 to 5.95 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 42.37 | 26.15 | 15.67 to 34.89 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 42.11 | 29.69 | 26.44 to 34.85 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.13 | 0.17 | -0.73 to 0.97 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | -0.03 | -0.51 to 0.95 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.23 | 0.10 | 0.06 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.21 | 0.10 | 0.06 to 0.13 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 42.25 | 55.89 | 42.99 to 61.12 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 41.99 | 58.65 | 55.45 to 62.08 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.97 | 0.22 | -0.46 to 0.80 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.05 | 0.30 | -0.57 to 0.92 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.47 | 0.21 | 0.11 to 0.28 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.44 | 0.25 | 0.16 to 0.32 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 40.65 | 5.54 | 3.15 to 11.17 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 41.58 | 5.70 | -3.25 to 13.84 | |
| encode/rmqr-byte | featherqr-jit | jit | 42.89 | 28.24 | 24.60 to 32.51 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 45.10 | 25.62 | 18.64 to 33.68 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 3.07 | 0.29 | -0.62 to 1.04 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.16 | 0.32 | -0.31 to 1.10 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.22 | 0.10 | 0.05 to 0.16 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.19 | 0.13 | 0.08 to 0.19 | |
| encode/rmqr-byte | zint-default | default | 1.15 | 0.08 | 0.02 to 0.13 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.16 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-byte | zxingcpp-net | jit | 38.04 | 2.42 | -1.09 to 4.68 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 38.53 | 1.91 | 0.16 to 3.78 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 41.67 | 28.06 | 24.96 to 37.66 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 42.51 | 30.28 | 21.22 to 32.77 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.88 | 0.33 | -0.34 to 0.91 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.86 | 0.45 | -0.62 to 1.08 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.23 | 0.14 | 0.07 to 0.20 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.21 | 0.14 | 0.08 to 0.18 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 42.10 | 57.65 | 55.23 to 60.81 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 43.10 | 63.09 | 52.14 to 66.12 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 3.30 | 0.58 | -0.33 to 1.12 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.40 | 0.16 | -0.44 to 0.78 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.95 | 0.55 | 0.44 to 0.67 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.95 | 0.58 | 0.45 to 0.64 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 41.21 | 5.17 | 1.57 to 8.31 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 41.08 | 5.21 | 3.25 to 7.12 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 84.54 (41.22) | 82.86 (39.06) | 3.75 (0.80) | 3.96 (0.89) | 0.92 (0.16) | 0.92 (0.16) | 1.36 (0.16) | 1.36 (0.16) | 1.27 (0.10) | 1.27 (0.10) | 41.23 (2.69) | 40.81 (1.82) | 121.67 (12.36) | 1.28 (0.07) | 0.97 (0.21) | 0.97 (0.21) | 1.68 (0.19) | 1.65 (0.20) | 1.56 (0.22) | 1.49 (0.19) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 73.62 (31.87) | 75.24 (33.77) | 3.52 (0.55) | 3.42 (0.48) |  |  | 1.32 (0.12) | 1.31 (0.12) |  |  |  |  | 117.03 (6.15) |  |  |  | 1.49 (0.04) | 1.44 (0.02) |  |  | 0.86 (0.10) | 0.84 (0.08) | 1.17 (0.01) | 1.19 (0.02) |  |  |
| decode-image/qr-numeric | 105.33 (64.21) | 105.17 (63.51) | 3.95 (0.89) | 3.98 (0.96) |  |  | 1.61 (0.24) | 1.57 (0.20) |  |  | 45.21 (5.36) | 45.54 (4.98) | 134.08 (20.68) |  |  |  | 1.76 (0.28) | 1.69 (0.19) |  |  | 5.01 (4.19) | 3.87 (3.05) | 2.09 (0.76) | 1.91 (0.58) | 318.42 (59.60) | 4.07 (1.29) |
| encode/qr-alphanumeric | 86.14 (42.44) | 85.59 (42.46) | 3.67 (0.66) | 3.79 (0.82) | 0.94 (0.18) | 0.94 (0.18) | 1.41 (0.21) | 1.40 (0.21) | 1.29 (0.14) | 1.31 (0.15) | 40.95 (1.86) | 40.52 (1.94) | 123.72 (14.86) | 1.30 (0.09) | 1.08 (0.32) | 1.08 (0.31) | 1.78 (0.28) | 1.81 (0.36) | 1.60 (0.31) | 1.58 (0.29) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 75.89 (34.70) | 76.24 (34.70) | 3.52 (0.59) | 3.85 (1.01) |  |  | 1.32 (0.11) | 1.31 (0.11) |  |  |  |  | 117.77 (6.98) |  |  |  | 1.49 (0.04) | 1.45 (0.01) |  |  | 0.90 (0.12) | 0.89 (0.13) | 1.17 (0.02) | 1.17 (0.02) |  |  |
| decode-image/qr-alphanumeric | 106.99 (65.50) | 108.11 (65.61) | 3.67 (0.65) | 3.83 (0.65) |  |  | 1.72 (0.24) | 1.69 (0.22) |  |  | 45.38 (4.92) | 45.28 (5.62) | 137.76 (23.15) |  |  |  | 1.84 (0.36) | 1.85 (0.40) |  |  | 6.04 (5.19) | 4.65 (3.80) | 2.37 (0.96) | 2.14 (0.72) | 328.74 (67.61) | 4.24 (1.43) |
| encode/qr-url | 85.16 (42.43) | 84.59 (40.71) | 3.56 (0.52) | 3.87 (0.80) | 0.97 (0.20) | 0.96 (0.20) | 1.46 (0.27) | 1.46 (0.27) | 1.36 (0.19) | 1.35 (0.19) | 40.76 (2.58) | 40.60 (1.07) | 125.19 (18.20) | 1.32 (0.12) | 1.18 (0.42) | 1.18 (0.42) | 1.88 (0.39) | 1.85 (0.43) | 1.72 (0.45) | 1.77 (0.51) |  |  |  |  |  |  |
| decode-matrix/qr-url | 75.14 (33.90) | 76.35 (34.43) | 3.54 (0.52) | 3.63 (0.74) |  |  | 1.33 (0.12) | 1.32 (0.11) |  |  |  |  | 121.03 (7.15) |  |  |  | 1.52 (0.02) | 1.50 (0.01) |  |  | 1.01 (0.23) | 0.99 (0.23) | 1.17 (0.01) | 1.17 (0.02) |  |  |
| decode-image/qr-url | 104.57 (64.04) | 106.40 (65.40) | 3.83 (0.76) | 3.84 (0.77) |  |  | 1.77 (0.24) | 1.76 (0.22) |  |  | 45.20 (3.80) | 44.97 (4.72) | 138.19 (25.89) |  |  |  | 1.91 (0.42) | 1.86 (0.37) |  |  | 6.63 (5.76) | 5.22 (4.36) | 2.52 (1.06) | 2.29 (0.81) | 327.99 (69.82) | 4.60 (1.75) |
| encode/qr-unicode | 84.01 (41.14) | 84.14 (40.13) | 3.90 (0.80) | 3.95 (0.84) | 0.98 (0.22) | 0.98 (0.21) | 1.54 (0.34) | 1.52 (0.33) | 1.40 (0.23) | 1.41 (0.24) | rejected | rejected | 150.85 (42.90) | 1.35 (0.14) | rejected | rejected | 2.03 (0.57) | 2.01 (0.59) | 2.02 (0.78) | 1.95 (0.68) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 75.26 (34.48) | 76.39 (35.20) | 3.77 (0.64) | 3.70 (0.63) |  |  | 1.33 (0.11) | 1.33 (0.11) |  |  |  |  | 141.80 (29.15) |  |  |  | 1.55 (0.01) | 1.52 (0.02) |  |  | 1.15 (0.39) | 1.15 (0.39) | 1.19 (0.02) | 1.20 (0.02) |  |  |
| decode-image/qr-unicode | 106.17 (65.39) | 108.40 (67.73) | 3.93 (0.78) | 3.89 (0.54) |  |  | 1.86 (0.26) | 1.90 (0.30) |  |  | 44.58 (4.98) | 45.34 (4.90) | 162.77 (48.27) |  |  |  | 2.04 (0.52) | 2.00 (0.50) |  |  | 7.23 (6.35) | 5.73 (4.86) | 2.67 (1.16) | 2.40 (0.87) | 335.72 (73.72) | 5.07 (2.11) |
| encode/qr-wifi | 85.61 (43.05) | 83.46 (39.87) | 3.55 (0.55) | 3.77 (0.62) | 0.96 (0.20) | 0.95 (0.19) | 1.49 (0.29) | 1.47 (0.27) | 1.36 (0.19) | 1.35 (0.19) | 40.31 (1.95) | 40.65 (2.10) | 124.12 (14.83) | 1.33 (0.12) | 1.18 (0.43) | 1.18 (0.43) | 1.85 (0.41) | 1.87 (0.41) | 1.76 (0.49) | 1.74 (0.47) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 75.26 (34.24) | 77.37 (35.45) | 3.59 (0.49) | 3.55 (0.55) |  |  | 1.33 (0.13) | 1.33 (0.11) |  |  |  |  | 119.53 (7.89) |  |  |  | 1.54 (0.08) | 1.51 (0.02) |  |  | 1.00 (0.23) | 0.99 (0.23) | 1.18 (0.03) | 1.17 (0.02) |  |  |
| decode-image/qr-wifi | 109.02 (67.69) | 108.77 (67.56) | 3.66 (0.61) | 3.98 (0.76) |  |  | 1.78 (0.26) | 1.77 (0.25) |  |  | 45.35 (5.55) | 45.84 (5.08) | 139.41 (26.51) |  |  |  | 1.93 (0.46) | 1.90 (0.44) |  |  | 6.69 (5.83) | 5.16 (4.30) | 2.49 (1.02) | 2.31 (0.82) | 327.32 (67.98) | 4.68 (1.74) |
| encode/microqr-numeric | 65.29 (22.31) | 63.18 (20.08) | 3.14 (0.24) | 2.96 (-0.11) |  |  | 1.27 (0.06) | 1.25 (0.05) | 1.20 (0.04) | 1.20 (0.03) | 40.17 (2.00) | 40.37 (2.47) |  | 1.22 (0.01) | 0.77 (0.01) | 0.78 (0.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 66.81 (25.73) | 67.80 (26.25) | 3.32 (0.34) | 3.24 (0.27) |  |  | 1.30 (0.09) | 1.29 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 94.95 (54.37) | 99.00 (57.67) | 3.23 (0.42) | 3.19 (0.10) |  |  | 1.42 (0.13) | 1.42 (0.14) |  |  | 45.98 (5.64) | 44.54 (4.78) |  |  |  |  |  |  |  |  |  |  |  |  | 269.01 (41.85) |  |
| encode/microqr-alphanumeric | 65.23 (22.34) | 63.10 (19.30) | 3.00 (-0.15) | 3.08 (0.24) |  |  | 1.25 (0.05) | 1.24 (0.05) | 1.20 (0.03) | 1.21 (0.03) | 40.09 (1.63) | 40.56 (2.53) |  | 1.21 (0.01) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 66.15 (23.93) | 66.63 (24.38) | 3.02 (0.18) | 3.33 (0.05) |  |  | 1.31 (0.11) | 1.29 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 95.69 (54.02) | 94.71 (53.63) | 3.14 (-0.04) | 3.25 (0.18) |  |  | 1.46 (0.16) | 1.44 (0.16) |  |  | 45.46 (4.25) | 45.25 (5.27) |  |  |  |  |  |  |  |  |  |  |  |  | 274.90 (48.61) |  |
| encode/microqr-byte | 66.67 (22.94) | 64.44 (19.83) | 3.11 (0.21) | 3.15 (0.15) |  |  | 1.27 (0.06) | 1.27 (0.07) | 1.19 (0.02) | 1.21 (0.04) | 42.07 (3.05) | 41.38 (2.64) |  | 1.24 (0.02) | 0.78 (0.02) | 0.79 (0.03) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 67.60 (26.33) | 66.82 (24.41) | 3.17 (-0.00) | 3.39 (0.38) |  |  | 1.31 (0.10) | 1.30 (0.11) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 94.38 (53.20) | 94.73 (53.00) | 3.24 (0.05) | 3.23 (0.12) |  |  | 1.47 (0.16) | 1.46 (0.15) |  |  | 45.32 (3.98) | 45.51 (4.61) |  |  |  |  |  |  |  |  |  |  |  |  | 274.72 (48.19) |  |
| encode/rmqr-numeric | 70.75 (26.78) | 69.37 (25.71) | 3.35 (0.41) | 3.12 (0.14) |  |  | 1.27 (0.07) | 1.25 (0.05) | 1.20 (0.03) | 1.21 (0.04) | 40.30 (1.65) | 40.63 (2.39) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 67.11 (25.91) | 70.58 (28.97) | 3.20 (0.12) | 3.21 (0.15) |  |  | 1.30 (0.10) | 1.30 (0.10) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 95.27 (53.72) | 100.50 (58.20) | 3.05 (0.02) | 3.08 (-0.14) |  |  | 1.50 (0.18) | 1.49 (0.16) |  |  | 45.51 (5.43) | 45.01 (5.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 69.84 (27.07) | 69.81 (26.40) | 3.46 (0.37) | 3.10 (0.03) |  |  | 1.27 (0.07) | 1.26 (0.07) | 1.20 (0.03) | 1.20 (0.04) | 40.32 (2.02) | 40.52 (2.21) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 68.52 (26.15) | 71.81 (29.69) | 3.30 (0.17) | 3.04 (-0.03) |  |  | 1.33 (0.10) | 1.31 (0.10) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 98.14 (55.89) | 100.65 (58.65) | 3.19 (0.22) | 3.34 (0.30) |  |  | 1.69 (0.21) | 1.69 (0.25) |  |  | 46.19 (5.54) | 47.28 (5.70) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 71.14 (28.24) | 70.71 (25.62) | 3.36 (0.29) | 3.48 (0.32) |  |  | 1.33 (0.10) | 1.33 (0.13) | 1.23 (0.08) | 1.24 (0.08) | 40.45 (2.42) | 40.44 (1.91) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 69.73 (28.06) | 72.79 (30.28) | 3.21 (0.33) | 3.32 (0.45) |  |  | 1.36 (0.14) | 1.35 (0.14) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 99.75 (57.65) | 106.19 (63.09) | 3.88 (0.58) | 3.57 (0.16) |  |  | 2.50 (0.55) | 2.53 (0.58) |  |  | 46.38 (5.17) | 46.28 (5.21) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
