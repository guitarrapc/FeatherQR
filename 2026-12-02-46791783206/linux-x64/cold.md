5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 29.86 | 27.70 | 23.59 to 36.52 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 29.35 | 26.82 | 21.60 to 33.91 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.77 | 0.49 | 0.08 to 0.97 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.59 | 0.59 | 0.12 to 0.94 | |
| encode/qr-numeric | fast_qr-default | default | 0.43 | 0.10 | 0.07 to 0.13 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.12 | 0.10 to 0.15 | |
| encode/qr-numeric | zxingcpp-default | default | 0.76 | 0.13 | 0.11 to 0.16 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.14 | 0.12 to 0.17 | |
| encode/qr-numeric | zint-default | default | 0.73 | 0.11 | 0.08 to 0.14 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 0.73 | 0.11 | 0.09 to 0.14 | |
| encode/qr-numeric | zxingcpp-net | jit | 26.76 | 4.05 | -2.21 to 8.90 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 25.25 | 3.25 | -2.77 to 7.35 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 68.91 | 6.90 | 3.54 to 14.36 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.76 | 0.07 | 0.05 to 0.09 | |
| encode/qr-numeric | qrcode-default | default | 0.42 | 0.19 | 0.17 to 0.21 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.19 | 0.16 to 0.22 | |
| encode/qr-numeric | gozxing-default | default | 1.01 | 0.15 | 0.08 to 0.21 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.16 | 0.11 to 0.23 | |
| encode/qr-numeric | go-qrcode-default | default | 0.85 | 0.17 | 0.10 to 0.21 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 0.84 | 0.16 | 0.10 to 0.21 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 26.60 | 23.75 | 18.62 to 29.78 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 26.77 | 22.57 | 18.26 to 25.12 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.81 | 0.43 | 0.23 to 0.90 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.75 | 0.38 | 0.06 to 0.70 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.43 | 0.07 | 0.04 to 0.10 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.06 | 0.05 to 0.09 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.76 | 0.08 | 0.06 to 0.10 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.09 | 0.07 to 0.12 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 70.41 | 2.56 | -2.50 to 7.75 | |
| decode-matrix/qr-numeric | quirc-default | default | 0.74 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.73 | 0.01 | -0.01 to 0.03 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.00 | 0.01 | -0.06 to 0.07 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.01 | -0.00 | -0.06 to 0.05 | |
| decode-image/qr-numeric | featherqr-jit | jit | 26.29 | 41.69 | 37.36 to 47.20 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 26.15 | 42.98 | 37.54 to 49.91 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 1.79 | 0.49 | 0.21 to 1.02 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.57 | 0.13 to 1.29 | |
| decode-image/qr-numeric | rqrr-default | default | 0.47 | 3.23 | 3.21 to 3.28 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.46 | 2.69 | 2.67 to 2.72 | |
| decode-image/qr-numeric | zxingcpp-default | default | 0.84 | 0.22 | 0.19 to 0.25 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.85 | 0.22 | 0.19 to 0.26 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 28.01 | 4.72 | -0.36 to 11.38 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 25.82 | 6.47 | 3.90 to 10.21 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 154.08 | 27.98 | 20.68 to 35.83 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.36 | 9.65 | 3.82 to 14.65 | |
| decode-image/qr-numeric | quirc-default | default | 0.82 | 0.65 | 0.63 to 0.68 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.82 | 0.56 | 0.54 to 0.60 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.49 | 0.77 | 0.73 to 0.81 | |
| decode-image/qr-numeric | gozxing-default | default | 1.02 | 0.20 | 0.13 to 0.26 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.21 | 0.13 to 0.26 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 29.46 | 29.71 | 25.66 to 38.37 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 27.31 | 32.35 | 25.37 to 37.09 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.75 | 0.46 | 0.04 to 0.71 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.80 | 0.41 | 0.11 to 0.75 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.44 | 0.12 | 0.09 to 0.15 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.12 | 0.10 to 0.15 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.77 | 0.19 | 0.15 to 0.23 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.18 | 0.16 to 0.21 | |
| encode/qr-alphanumeric | zint-default | default | 0.74 | 0.14 | 0.12 to 0.17 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.74 | 0.15 | 0.12 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 25.01 | 2.63 | -0.28 to 7.11 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 24.84 | 4.46 | -0.65 to 8.63 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 67.40 | 9.36 | 2.82 to 15.31 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.09 | 0.07 to 0.11 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.43 | 0.27 | 0.25 to 0.30 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.43 | 0.27 | 0.24 to 0.29 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.01 | 0.25 | 0.16 to 0.34 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.01 | 0.25 | 0.19 to 0.31 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 0.84 | 0.25 | 0.18 to 0.31 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 0.86 | 0.22 | 0.18 to 0.29 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 27.64 | 22.37 | 17.63 to 29.57 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 28.25 | 21.56 | 16.13 to 29.09 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.78 | 0.49 | 0.20 to 0.98 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.74 | 0.41 | 0.16 to 0.85 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.43 | 0.11 | 0.08 to 0.13 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.11 | 0.08 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.76 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.09 | 0.07 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 69.78 | 3.96 | -2.53 to 7.04 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 0.74 | 0.01 | -0.01 to 0.04 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.73 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.01 | 0.02 | -0.05 to 0.09 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.02 | -0.04 to 0.09 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 28.38 | 45.85 | 39.13 to 53.13 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 27.57 | 44.66 | 39.21 to 51.75 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.87 | 0.43 | 0.03 to 0.92 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.85 | 0.40 | 0.00 to 0.76 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.48 | 4.03 | 3.98 to 4.07 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.48 | 3.33 | 3.29 to 3.39 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 0.89 | 0.19 | 0.15 to 0.22 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.19 | 0.16 to 0.22 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 27.29 | 5.29 | -0.13 to 12.53 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 27.35 | 6.07 | 0.87 to 11.01 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 151.67 | 36.00 | 26.05 to 45.08 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.24 | 10.83 | 4.87 to 16.73 | |
| decode-image/qr-alphanumeric | quirc-default | default | 0.86 | 0.81 | 0.78 to 0.85 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.86 | 0.70 | 0.68 to 0.74 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.54 | 0.95 | 0.91 to 1.00 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.03 | 0.25 | 0.20 to 0.31 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.02 | 0.26 | 0.21 to 0.34 | |
| encode/qr-url | featherqr-jit | jit | 27.20 | 31.82 | 27.70 to 36.49 | |
| encode/qr-url | featherqr-jit-noavx | jit | 28.24 | 28.19 | 22.07 to 33.43 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.80 | 0.66 | 0.25 to 1.10 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.82 | 0.65 | 0.40 to 1.10 | |
| encode/qr-url | fast_qr-default | default | 0.43 | 0.14 | 0.11 to 0.16 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.14 | 0.12 to 0.17 | |
| encode/qr-url | zxingcpp-default | default | 0.76 | 0.25 | 0.22 to 0.27 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.23 | 0.21 to 0.26 | |
| encode/qr-url | zint-default | default | 0.74 | 0.18 | 0.15 to 0.20 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 0.74 | 0.18 | 0.16 to 0.20 | |
| encode/qr-url | zxingcpp-net | jit | 25.90 | 2.72 | -2.51 to 9.06 | |
| encode/qr-url | zxingcpp-net-own | jit | 25.31 | 6.27 | -1.27 to 9.42 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 67.90 | 9.32 | 3.26 to 14.71 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.76 | 0.11 | 0.08 to 0.13 | |
| encode/qr-url | qrcode-default | default | 0.43 | 0.36 | 0.33 to 0.38 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.43 | 0.36 | 0.33 to 0.38 | |
| encode/qr-url | gozxing-default | default | 1.01 | 0.38 | 0.32 to 0.45 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.38 | 0.30 to 0.46 | |
| encode/qr-url | go-qrcode-default | default | 0.84 | 0.38 | 0.33 to 0.42 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 0.84 | 0.40 | 0.34 to 0.45 | |
| decode-matrix/qr-url | featherqr-jit | jit | 26.85 | 25.15 | 16.46 to 30.62 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 27.51 | 22.63 | 17.45 to 29.37 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.76 | 0.49 | 0.06 to 0.76 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.77 | 0.39 | 0.10 to 0.69 | |
| decode-matrix/qr-url | rqrr-default | default | 0.43 | 0.20 | 0.19 to 0.23 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.21 | 0.19 to 0.23 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.77 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 68.43 | 6.28 | 0.06 to 10.49 | |
| decode-matrix/qr-url | quirc-default | default | 0.73 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 0.73 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-url | gozxing-default | default | 0.99 | 0.05 | -0.03 to 0.10 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.02 | -0.04 to 0.08 | |
| decode-image/qr-url | featherqr-jit | jit | 25.84 | 50.03 | 41.33 to 53.73 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 27.02 | 45.40 | 39.01 to 52.15 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 1.87 | 0.56 | 0.06 to 1.06 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.85 | 0.46 | 0.01 to 1.11 | |
| decode-image/qr-url | rqrr-default | default | 0.49 | 4.47 | 4.43 to 4.52 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.49 | 3.76 | 3.71 to 3.85 | |
| decode-image/qr-url | zxingcpp-default | default | 0.91 | 0.20 | 0.17 to 0.23 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.21 | 0.18 to 0.23 | |
| decode-image/qr-url | zxingcpp-net | jit | 29.31 | 3.69 | -1.49 to 10.51 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 26.09 | 5.44 | 1.33 to 11.77 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 151.46 | 34.74 | 26.65 to 43.35 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.60 | 12.70 | 6.98 to 17.30 | |
| decode-image/qr-url | quirc-default | default | 0.87 | 0.89 | 0.87 to 0.92 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 0.89 | 0.78 | 0.75 to 0.81 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.54 | 1.19 | 1.13 to 1.24 | |
| decode-image/qr-url | gozxing-default | default | 1.03 | 0.31 | 0.24 to 0.39 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.02 | 0.32 | 0.27 to 0.38 | |
| encode/qr-unicode | featherqr-jit | jit | 27.53 | 30.24 | 25.21 to 33.94 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 30.84 | 25.77 | 21.85 to 34.68 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 1.77 | 0.44 | 0.10 to 0.89 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.69 | 0.57 | 0.25 to 0.99 | |
| encode/qr-unicode | fast_qr-default | default | 0.43 | 0.16 | 0.13 to 0.18 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.16 | 0.13 to 0.18 | |
| encode/qr-unicode | zxingcpp-default | default | 0.76 | 0.30 | 0.28 to 0.33 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.29 | 0.27 to 0.32 | |
| encode/qr-unicode | zint-default | default | 0.73 | 0.24 | 0.21 to 0.26 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 0.74 | 0.23 | 0.21 to 0.26 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 68.78 | 19.43 | 13.04 to 25.45 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.76 | 0.14 | 0.11 to 0.18 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.03 | 0.53 | 0.45 to 0.61 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.54 | 0.47 to 0.61 | |
| encode/qr-unicode | go-qrcode-default | default | 0.84 | 0.58 | 0.50 to 0.64 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 0.85 | 0.59 | 0.54 to 0.66 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 26.24 | 26.24 | 19.37 to 31.49 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 27.26 | 23.67 | 17.84 to 30.63 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.81 | 0.37 | -0.35 to 0.85 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.78 | 0.46 | 0.23 to 1.02 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.42 | 0.36 | 0.34 to 0.37 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.43 | 0.36 | 0.33 to 0.38 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.77 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.10 | 0.08 to 0.13 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 69.44 | 14.74 | 8.60 to 18.59 | |
| decode-matrix/qr-unicode | quirc-default | default | 0.73 | 0.02 | -0.00 to 0.06 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 0.72 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.01 | 0.05 | -0.02 to 0.12 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.06 | -0.01 to 0.12 | |
| decode-image/qr-unicode | featherqr-jit | jit | 25.68 | 46.31 | 42.54 to 52.51 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 26.39 | 45.98 | 39.43 to 51.98 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 1.84 | 0.63 | 0.24 to 1.15 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.85 | 0.54 | 0.22 to 1.04 | |
| decode-image/qr-unicode | rqrr-default | default | 0.51 | 4.92 | 4.88 to 4.98 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.51 | 4.25 | 4.18 to 4.34 | |
| decode-image/qr-unicode | zxingcpp-default | default | 0.93 | 0.22 | 0.20 to 0.25 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.93 | 0.23 | 0.20 to 0.26 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 26.79 | 5.66 | 1.92 to 12.58 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 26.10 | 7.19 | 2.23 to 13.10 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 152.28 | 36.71 | 31.21 to 46.07 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.80 | 24.14 | 18.55 to 29.51 | |
| decode-image/qr-unicode | quirc-default | default | 0.90 | 0.96 | 0.93 to 0.98 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 0.91 | 0.84 | 0.81 to 0.87 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.57 | 1.44 | 1.36 to 1.52 | |
| decode-image/qr-unicode | gozxing-default | default | 1.03 | 0.38 | 0.33 to 0.45 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.03 | 0.39 | 0.34 to 0.45 | |
| encode/qr-wifi | featherqr-jit | jit | 28.50 | 30.25 | 26.03 to 36.20 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 28.16 | 30.20 | 23.53 to 36.11 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.65 | 0.83 | 0.46 to 1.30 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.74 | 0.68 | 0.40 to 1.13 | |
| encode/qr-wifi | fast_qr-default | default | 0.43 | 0.15 | 0.12 to 0.17 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.15 | 0.12 to 0.17 | |
| encode/qr-wifi | zxingcpp-default | default | 0.76 | 0.24 | 0.21 to 0.27 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.23 | 0.22 to 0.27 | |
| encode/qr-wifi | zint-default | default | 0.74 | 0.19 | 0.16 to 0.22 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 0.73 | 0.19 | 0.16 to 0.21 | |
| encode/qr-wifi | zxingcpp-net | jit | 25.60 | 3.07 | -1.36 to 8.37 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 25.55 | 2.50 | -1.68 to 11.09 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 68.06 | 9.03 | 4.28 to 12.97 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.76 | 0.11 | 0.08 to 0.13 | |
| encode/qr-wifi | qrcode-default | default | 0.43 | 0.36 | 0.34 to 0.38 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.36 | 0.33 to 0.38 | |
| encode/qr-wifi | gozxing-default | default | 1.00 | 0.38 | 0.30 to 0.44 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.02 | 0.37 | 0.30 to 0.44 | |
| encode/qr-wifi | go-qrcode-default | default | 0.85 | 0.39 | 0.34 to 0.45 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 0.84 | 0.39 | 0.33 to 0.44 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 28.96 | 20.17 | 17.18 to 27.26 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 25.93 | 25.71 | 20.35 to 31.35 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 1.69 | 0.54 | 0.20 to 0.94 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.72 | 0.42 | 0.04 to 0.81 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.43 | 0.20 | 0.18 to 0.22 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.21 | 0.19 to 0.24 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.76 | 0.10 | 0.07 to 0.12 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.10 | 0.08 to 0.13 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 69.67 | 3.68 | -2.13 to 8.04 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.74 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 0.73 | 0.01 | -0.01 to 0.04 | |
| decode-matrix/qr-wifi | gozxing-default | default | 0.99 | 0.04 | -0.01 to 0.09 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.01 | 0.02 | -0.03 to 0.07 | |
| decode-image/qr-wifi | featherqr-jit | jit | 26.02 | 45.79 | 39.94 to 52.38 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 25.51 | 46.73 | 41.88 to 53.25 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 1.86 | 0.48 | 0.15 to 1.22 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.81 | 0.49 | 0.25 to 1.00 | |
| decode-image/qr-wifi | rqrr-default | default | 0.50 | 4.43 | 4.38 to 4.48 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.49 | 3.73 | 3.68 to 3.78 | |
| decode-image/qr-wifi | zxingcpp-default | default | 0.90 | 0.19 | 0.17 to 0.23 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.22 | 0.18 to 0.25 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 26.12 | 6.22 | 0.58 to 10.35 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 26.01 | 6.08 | 1.13 to 11.52 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 152.90 | 33.59 | 25.42 to 40.62 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.88 | 11.42 | 7.35 to 16.60 | |
| decode-image/qr-wifi | quirc-default | default | 0.88 | 0.87 | 0.83 to 0.91 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 0.88 | 0.76 | 0.74 to 0.80 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.54 | 1.17 | 1.12 to 1.22 | |
| decode-image/qr-wifi | gozxing-default | default | 1.02 | 0.32 | 0.25 to 0.40 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.03 | 0.31 | 0.25 to 0.38 | |
| encode/microqr-numeric | featherqr-jit | jit | 26.98 | 15.72 | 11.75 to 20.82 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 27.76 | 13.35 | 9.33 to 15.45 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 1.77 | 0.01 | -0.39 to 0.33 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.71 | 0.13 | -0.25 to 0.39 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.75 | 0.06 | 0.03 to 0.08 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.06 | 0.03 to 0.08 | |
| encode/microqr-numeric | zint-default | default | 0.73 | 0.03 | 0.01 to 0.05 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 0.73 | 0.03 | -0.00 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 24.85 | 5.73 | -1.67 to 9.89 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 24.58 | 3.02 | -1.02 to 8.77 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.02 | -0.01 to 0.04 | |
| encode/microqr-numeric | qrcode-default | default | 0.42 | 0.02 | -0.01 to 0.04 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.01 | -0.01 to 0.03 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 27.16 | 15.67 | 10.32 to 23.22 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 27.09 | 17.35 | 12.21 to 23.38 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.69 | 0.19 | -0.28 to 0.41 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.69 | 0.09 | -0.21 to 0.42 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.76 | 0.07 | 0.04 to 0.10 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.08 | 0.05 to 0.11 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 29.73 | 34.30 | 31.03 to 43.98 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 26.63 | 37.70 | 31.44 to 43.86 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 1.79 | 0.05 | -0.29 to 0.42 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.77 | 0.08 | -0.29 to 0.37 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.80 | 0.23 | 0.19 to 0.26 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.80 | 0.22 | 0.20 to 0.24 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 26.70 | 6.21 | 0.14 to 10.38 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 27.02 | 6.17 | 0.95 to 11.73 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 131.11 | 22.23 | 15.32 to 28.15 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 28.39 | 14.82 | 11.16 to 17.83 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.38 | 14.12 | 9.74 to 19.42 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.76 | 0.05 | -0.46 to 0.39 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.09 | -0.32 to 0.42 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.76 | 0.06 | 0.03 to 0.09 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.05 | 0.03 to 0.08 | |
| encode/microqr-alphanumeric | zint-default | default | 0.73 | 0.03 | 0.01 to 0.06 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.73 | 0.04 | 0.01 to 0.06 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 25.44 | 3.05 | -1.18 to 7.52 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 25.25 | 2.68 | -0.59 to 7.25 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.76 | 0.01 | -0.01 to 0.03 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 29.02 | 14.96 | 9.83 to 23.01 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 26.11 | 18.02 | 11.82 to 23.49 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.72 | 0.17 | -0.31 to 0.49 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.79 | -0.02 | -0.23 to 0.31 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.76 | 0.09 | 0.07 to 0.10 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.09 | 0.06 to 0.10 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 27.70 | 36.23 | 31.95 to 43.22 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 26.48 | 37.21 | 31.39 to 43.54 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.77 | 0.08 | -0.25 to 0.54 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.10 | -0.18 to 0.42 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.80 | 0.24 | 0.21 to 0.27 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.81 | 0.23 | 0.21 to 0.26 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 27.52 | 6.05 | 1.39 to 12.99 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 26.62 | 6.39 | 1.58 to 12.71 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 130.94 | 24.54 | 16.74 to 30.60 | |
| encode/microqr-byte | featherqr-jit | jit | 27.89 | 15.38 | 10.30 to 21.28 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 27.14 | 13.74 | 11.11 to 20.86 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.80 | -0.07 | -0.28 to 0.40 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.12 | -0.15 to 0.44 | |
| encode/microqr-byte | zxingcpp-default | default | 0.76 | 0.05 | 0.03 to 0.08 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.05 | 0.02 to 0.08 | |
| encode/microqr-byte | zint-default | default | 0.73 | 0.03 | 0.00 to 0.06 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 0.73 | 0.03 | -0.00 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 25.04 | 3.00 | -1.95 to 7.91 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 25.28 | 3.32 | -1.85 to 7.94 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.02 | -0.02 to 0.04 | |
| encode/microqr-byte | qrcode-default | default | 0.42 | 0.02 | -0.00 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.02 | -0.00 to 0.04 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 27.12 | 16.10 | 10.64 to 22.20 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 26.23 | 17.32 | 12.71 to 21.84 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 1.77 | 0.01 | -0.38 to 0.38 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.77 | -0.05 | -0.34 to 0.37 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.76 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.09 | 0.05 to 0.11 | |
| decode-image/microqr-byte | featherqr-jit | jit | 26.04 | 37.33 | 30.66 to 43.70 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 27.37 | 36.10 | 33.14 to 42.58 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.73 | 0.23 | -0.33 to 0.54 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.77 | 0.13 | -0.13 to 0.68 | |
| decode-image/microqr-byte | zxingcpp-default | default | 0.81 | 0.25 | 0.21 to 0.28 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.81 | 0.23 | 0.21 to 0.27 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 27.93 | 6.18 | 0.84 to 12.08 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 25.86 | 6.64 | 3.60 to 9.40 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 130.15 | 24.40 | 17.18 to 30.56 | |
| encode/rmqr-numeric | featherqr-jit | jit | 27.02 | 20.46 | 16.25 to 25.93 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 27.91 | 17.71 | 13.84 to 23.14 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.75 | 0.05 | -0.43 to 0.40 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.80 | -0.00 | -0.31 to 0.33 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.75 | 0.06 | 0.03 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.05 | 0.02 to 0.07 | |
| encode/rmqr-numeric | zint-default | default | 0.74 | 0.02 | -0.01 to 0.05 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 0.73 | 0.03 | 0.01 to 0.05 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 25.02 | 3.76 | -0.92 to 8.24 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 26.24 | 0.78 | -2.36 to 5.90 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 26.23 | 18.29 | 13.24 to 25.41 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 26.81 | 20.46 | 15.64 to 26.92 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.80 | -0.06 | -0.44 to 0.33 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.74 | -0.02 | -0.32 to 0.33 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.77 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.09 | 0.07 to 0.12 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 26.45 | 38.47 | 35.24 to 45.67 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 28.59 | 39.70 | 34.14 to 46.99 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.66 | 0.27 | -0.10 to 0.47 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.82 | 0.06 | -0.27 to 0.36 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 0.83 | 0.26 | 0.23 to 0.28 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.83 | 0.25 | 0.21 to 0.28 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 26.12 | 6.10 | -0.62 to 9.57 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 26.66 | 6.37 | -0.42 to 10.27 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 27.91 | 20.07 | 14.70 to 22.88 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 28.38 | 19.10 | 14.56 to 25.82 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.69 | 0.24 | -0.11 to 0.49 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.75 | 0.11 | -0.26 to 0.41 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.76 | 0.06 | 0.04 to 0.09 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.06 | 0.04 to 0.08 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.73 | 0.04 | 0.01 to 0.05 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.73 | 0.04 | 0.01 to 0.06 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 25.48 | 3.94 | -1.98 to 10.25 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 26.12 | 2.03 | -3.00 to 8.89 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 26.24 | 17.91 | 12.95 to 24.49 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 28.05 | 18.91 | 14.38 to 22.63 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.74 | 0.09 | -0.22 to 0.54 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.08 | -0.25 to 0.42 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.76 | 0.09 | 0.07 to 0.11 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.10 | 0.06 to 0.13 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 25.95 | 39.95 | 36.24 to 46.68 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 27.59 | 40.52 | 35.82 to 46.92 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.85 | 0.05 | -0.28 to 0.44 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.82 | 0.09 | -0.15 to 0.33 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 0.88 | 0.39 | 0.36 to 0.43 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.37 | 0.35 to 0.41 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 27.01 | 6.42 | 1.16 to 12.21 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 27.03 | 7.04 | 2.29 to 11.19 | |
| encode/rmqr-byte | featherqr-jit | jit | 27.47 | 22.53 | 16.95 to 29.40 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 28.04 | 20.43 | 15.45 to 26.02 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.78 | 0.30 | -0.16 to 0.63 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.79 | 0.19 | -0.14 to 0.48 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.76 | 0.10 | 0.07 to 0.12 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.11 | 0.08 to 0.14 | |
| encode/rmqr-byte | zint-default | default | 0.74 | 0.06 | 0.04 to 0.09 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 0.74 | 0.05 | 0.02 to 0.10 | |
| encode/rmqr-byte | zxingcpp-net | jit | 24.53 | 4.44 | -0.08 to 9.67 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 28.57 | -0.10 | -2.75 to 7.14 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 26.97 | 18.66 | 15.25 to 24.42 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 27.79 | 20.63 | 16.30 to 26.56 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.77 | 0.22 | -0.09 to 0.52 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.77 | 0.05 | -0.24 to 0.44 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.77 | 0.11 | 0.08 to 0.13 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.78 | 0.12 | 0.09 to 0.14 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 26.37 | 42.22 | 38.33 to 49.03 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 26.93 | 44.11 | 38.87 to 51.01 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 1.87 | 0.41 | -0.11 to 0.84 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.01 | -0.01 | -0.43 to 0.50 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.11 | 0.72 | 0.71 to 0.75 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.12 | 0.72 | 0.69 to 0.76 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 29.00 | 4.87 | 0.88 to 11.22 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 28.69 | 4.40 | 0.62 to 11.04 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 57.56 (27.70) | 56.16 (26.82) | 2.27 (0.49) | 2.19 (0.59) | 0.53 (0.10) | 0.54 (0.12) | 0.90 (0.13) | 0.90 (0.14) | 0.84 (0.11) | 0.84 (0.11) | 30.80 (4.05) | 28.50 (3.25) | 75.81 (6.90) | 0.83 (0.07) | 0.61 (0.19) | 0.61 (0.19) | 1.15 (0.15) | 1.17 (0.16) | 1.02 (0.17) | 1.00 (0.16) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 50.35 (23.75) | 49.33 (22.57) | 2.24 (0.43) | 2.14 (0.38) |  |  | 0.85 (0.08) | 0.84 (0.09) |  |  |  |  | 72.98 (2.56) |  |  |  | 1.01 (0.01) | 1.01 (-0.00) |  |  | 0.50 (0.07) | 0.48 (0.06) | 0.75 (0.01) | 0.74 (0.01) |  |  |
| decode-image/qr-numeric | 67.98 (41.69) | 69.14 (42.98) | 2.28 (0.49) | 2.33 (0.57) |  |  | 1.06 (0.22) | 1.07 (0.22) |  |  | 32.73 (4.72) | 32.29 (6.47) | 81.01 (9.65) |  |  |  | 1.22 (0.20) | 1.21 (0.21) |  |  | 3.70 (3.23) | 3.15 (2.69) | 1.47 (0.65) | 1.39 (0.56) | 182.06 (27.98) | 2.25 (0.77) |
| encode/qr-alphanumeric | 59.17 (29.71) | 59.66 (32.35) | 2.21 (0.46) | 2.21 (0.41) | 0.55 (0.12) | 0.55 (0.12) | 0.96 (0.19) | 0.94 (0.18) | 0.88 (0.14) | 0.88 (0.15) | 27.63 (2.63) | 29.30 (4.46) | 76.76 (9.36) | 0.84 (0.09) | 0.69 (0.27) | 0.69 (0.27) | 1.26 (0.25) | 1.26 (0.25) | 1.09 (0.25) | 1.08 (0.22) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 50.02 (22.37) | 49.81 (21.56) | 2.27 (0.49) | 2.15 (0.41) |  |  | 0.85 (0.09) | 0.86 (0.09) |  |  |  |  | 73.74 (3.96) |  |  |  | 1.02 (0.02) | 1.02 (0.02) |  |  | 0.54 (0.11) | 0.54 (0.11) | 0.75 (0.01) | 0.74 (0.02) |  |  |
| decode-image/qr-alphanumeric | 74.23 (45.85) | 72.23 (44.66) | 2.29 (0.43) | 2.25 (0.40) |  |  | 1.08 (0.19) | 1.08 (0.19) |  |  | 32.58 (5.29) | 33.42 (6.07) | 82.07 (10.83) |  |  |  | 1.28 (0.25) | 1.28 (0.26) |  |  | 4.51 (4.03) | 3.81 (3.33) | 1.67 (0.81) | 1.56 (0.70) | 187.68 (36.00) | 2.49 (0.95) |
| encode/qr-url | 59.01 (31.82) | 56.43 (28.19) | 2.46 (0.66) | 2.47 (0.65) | 0.57 (0.14) | 0.57 (0.14) | 1.00 (0.25) | 0.99 (0.23) | 0.91 (0.18) | 0.91 (0.18) | 28.62 (2.72) | 31.57 (6.27) | 77.22 (9.32) | 0.87 (0.11) | 0.78 (0.36) | 0.78 (0.36) | 1.39 (0.38) | 1.38 (0.38) | 1.23 (0.38) | 1.24 (0.40) |  |  |  |  |  |  |
| decode-matrix/qr-url | 52.00 (25.15) | 50.14 (22.63) | 2.25 (0.49) | 2.16 (0.39) |  |  | 0.86 (0.09) | 0.85 (0.09) |  |  |  |  | 74.70 (6.28) |  |  |  | 1.04 (0.05) | 1.02 (0.02) |  |  | 0.63 (0.20) | 0.63 (0.21) | 0.75 (0.02) | 0.75 (0.02) |  |  |
| decode-image/qr-url | 75.87 (50.03) | 72.43 (45.40) | 2.43 (0.56) | 2.31 (0.46) |  |  | 1.11 (0.20) | 1.11 (0.21) |  |  | 33.01 (3.69) | 31.53 (5.44) | 84.30 (12.70) |  |  |  | 1.34 (0.31) | 1.34 (0.32) |  |  | 4.96 (4.47) | 4.26 (3.76) | 1.77 (0.89) | 1.67 (0.78) | 186.20 (34.74) | 2.74 (1.19) |
| encode/qr-unicode | 57.78 (30.24) | 56.60 (25.77) | 2.21 (0.44) | 2.26 (0.57) | 0.59 (0.16) | 0.59 (0.16) | 1.05 (0.30) | 1.05 (0.29) | 0.97 (0.24) | 0.97 (0.23) | rejected | rejected | 88.21 (19.43) | 0.89 (0.14) | rejected | rejected | 1.55 (0.53) | 1.54 (0.54) | 1.42 (0.58) | 1.44 (0.59) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 52.48 (26.24) | 50.92 (23.67) | 2.18 (0.37) | 2.24 (0.46) |  |  | 0.86 (0.08) | 0.86 (0.10) |  |  |  |  | 84.17 (14.74) |  |  |  | 1.06 (0.05) | 1.06 (0.06) |  |  | 0.78 (0.36) | 0.79 (0.36) | 0.76 (0.02) | 0.75 (0.02) |  |  |
| decode-image/qr-unicode | 71.99 (46.31) | 72.37 (45.98) | 2.47 (0.63) | 2.39 (0.54) |  |  | 1.15 (0.22) | 1.16 (0.23) |  |  | 32.45 (5.66) | 33.29 (7.19) | 95.95 (24.14) |  |  |  | 1.41 (0.38) | 1.42 (0.39) |  |  | 5.43 (4.92) | 4.76 (4.25) | 1.86 (0.96) | 1.74 (0.84) | 188.99 (36.71) | 3.00 (1.44) |
| encode/qr-wifi | 58.74 (30.25) | 58.37 (30.20) | 2.49 (0.83) | 2.42 (0.68) | 0.57 (0.15) | 0.57 (0.15) | 1.00 (0.24) | 0.99 (0.23) | 0.92 (0.19) | 0.92 (0.19) | 28.67 (3.07) | 28.05 (2.50) | 77.09 (9.03) | 0.86 (0.11) | 0.79 (0.36) | 0.78 (0.36) | 1.38 (0.38) | 1.39 (0.37) | 1.24 (0.39) | 1.23 (0.39) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 49.14 (20.17) | 51.64 (25.71) | 2.23 (0.54) | 2.13 (0.42) |  |  | 0.85 (0.10) | 0.86 (0.10) |  |  |  |  | 73.35 (3.68) |  |  |  | 1.03 (0.04) | 1.03 (0.02) |  |  | 0.63 (0.20) | 0.63 (0.21) | 0.76 (0.02) | 0.75 (0.01) |  |  |
| decode-image/qr-wifi | 71.81 (45.79) | 72.24 (46.73) | 2.34 (0.48) | 2.30 (0.49) |  |  | 1.10 (0.19) | 1.12 (0.22) |  |  | 32.34 (6.22) | 32.10 (6.08) | 83.30 (11.42) |  |  |  | 1.34 (0.32) | 1.34 (0.31) |  |  | 4.93 (4.43) | 4.22 (3.73) | 1.75 (0.87) | 1.64 (0.76) | 186.49 (33.59) | 2.71 (1.17) |
| encode/microqr-numeric | 42.70 (15.72) | 41.10 (13.35) | 1.79 (0.01) | 1.84 (0.13) |  |  | 0.81 (0.06) | 0.81 (0.06) | 0.76 (0.03) | 0.76 (0.03) | 30.58 (5.73) | 27.60 (3.02) |  | 0.77 (0.02) | 0.44 (0.02) | 0.43 (0.01) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 42.83 (15.67) | 44.44 (17.35) | 1.88 (0.19) | 1.77 (0.09) |  |  | 0.84 (0.07) | 0.84 (0.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 64.03 (34.30) | 64.33 (37.70) | 1.84 (0.05) | 1.85 (0.08) |  |  | 1.02 (0.23) | 1.02 (0.22) |  |  | 32.91 (6.21) | 33.19 (6.17) |  |  |  |  |  |  |  |  |  |  |  |  | 153.35 (22.23) |  |
| encode/microqr-alphanumeric | 43.21 (14.82) | 42.50 (14.12) | 1.80 (0.05) | 1.85 (0.09) |  |  | 0.82 (0.06) | 0.81 (0.05) | 0.76 (0.03) | 0.76 (0.04) | 28.49 (3.05) | 27.93 (2.68) |  | 0.77 (0.01) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 43.97 (14.96) | 44.12 (18.02) | 1.89 (0.17) | 1.78 (-0.02) |  |  | 0.84 (0.09) | 0.85 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 63.94 (36.23) | 63.69 (37.21) | 1.85 (0.08) | 1.86 (0.10) |  |  | 1.04 (0.24) | 1.03 (0.23) |  |  | 33.57 (6.05) | 33.01 (6.39) |  |  |  |  |  |  |  |  |  |  |  |  | 155.48 (24.54) |  |
| encode/microqr-byte | 43.27 (15.38) | 40.88 (13.74) | 1.72 (-0.07) | 1.88 (0.12) |  |  | 0.81 (0.05) | 0.81 (0.05) | 0.76 (0.03) | 0.77 (0.03) | 28.03 (3.00) | 28.60 (3.32) |  | 0.77 (0.02) | 0.44 (0.02) | 0.44 (0.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 43.22 (16.10) | 43.55 (17.32) | 1.78 (0.01) | 1.72 (-0.05) |  |  | 0.85 (0.08) | 0.84 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 63.37 (37.33) | 63.47 (36.10) | 1.96 (0.23) | 1.90 (0.13) |  |  | 1.06 (0.25) | 1.05 (0.23) |  |  | 34.11 (6.18) | 32.50 (6.64) |  |  |  |  |  |  |  |  |  |  |  |  | 154.56 (24.40) |  |
| encode/rmqr-numeric | 47.47 (20.46) | 45.63 (17.71) | 1.81 (0.05) | 1.80 (-0.00) |  |  | 0.81 (0.06) | 0.80 (0.05) | 0.76 (0.02) | 0.76 (0.03) | 28.79 (3.76) | 27.03 (0.78) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 44.53 (18.29) | 47.27 (20.46) | 1.74 (-0.06) | 1.72 (-0.02) |  |  | 0.85 (0.08) | 0.85 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 64.92 (38.47) | 68.29 (39.70) | 1.93 (0.27) | 1.88 (0.06) |  |  | 1.09 (0.26) | 1.08 (0.25) |  |  | 32.22 (6.10) | 33.03 (6.37) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 47.98 (20.07) | 47.48 (19.10) | 1.93 (0.24) | 1.87 (0.11) |  |  | 0.82 (0.06) | 0.82 (0.06) | 0.77 (0.04) | 0.77 (0.04) | 29.42 (3.94) | 28.15 (2.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 44.15 (17.91) | 46.96 (18.91) | 1.83 (0.09) | 1.84 (0.08) |  |  | 0.85 (0.09) | 0.86 (0.10) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 65.90 (39.95) | 68.11 (40.52) | 1.90 (0.05) | 1.92 (0.09) |  |  | 1.27 (0.39) | 1.26 (0.37) |  |  | 33.44 (6.42) | 34.07 (7.04) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 50.00 (22.53) | 48.47 (20.43) | 2.08 (0.30) | 1.98 (0.19) |  |  | 0.86 (0.10) | 0.87 (0.11) | 0.79 (0.06) | 0.79 (0.05) | 28.97 (4.44) | 28.48 (-0.10) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 45.63 (18.66) | 48.42 (20.63) | 1.99 (0.22) | 1.82 (0.05) |  |  | 0.88 (0.11) | 0.89 (0.12) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 68.59 (42.22) | 71.04 (44.11) | 2.28 (0.41) | 2.00 (-0.01) |  |  | 1.83 (0.72) | 1.84 (0.72) |  |  | 33.86 (4.87) | 33.08 (4.40) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
