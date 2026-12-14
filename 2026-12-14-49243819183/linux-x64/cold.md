5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 43.21 | 41.23 | 33.75 to 50.02 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 43.86 | 38.26 | 28.72 to 41.93 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 3.05 | 0.56 | 0.17 to 1.37 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.99 | 0.46 | -0.17 to 1.00 | |
| encode/qr-numeric | fast_qr-default | default | 0.79 | 0.17 | 0.15 to 0.20 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.16 | 0.14 to 0.19 | |
| encode/qr-numeric | zxingcpp-default | default | 1.24 | 0.16 | 0.11 to 0.21 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.16 | 0.12 to 0.19 | |
| encode/qr-numeric | zint-default | default | 1.21 | 0.11 | 0.08 to 0.15 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.10 | 0.06 to 0.15 | |
| encode/qr-numeric | zxingcpp-net | jit | 40.56 | 6.55 | -4.53 to 13.68 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 39.37 | 6.90 | -2.34 to 13.14 | |
| encode/qr-numeric | zxing-net | jit | 38.84 | 26.01 | 17.35 to 34.44 | |
| encode/qr-numeric | qrcoder | jit | 39.42 | 24.30 | 15.73 to 33.07 | |
| encode/qr-numeric | qrcodegenerator | jit | 36.67 | 25.19 | 16.79 to 29.96 | |
| encode/qr-numeric | codeglyphx | jit | 43.69 | 12.13 | 6.52 to 23.11 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.13 | 13.15 | 6.57 to 20.41 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.07 | 0.03 to 0.10 | |
| encode/qr-numeric | qrcode-default | default | 0.79 | 0.20 | 0.17 to 0.24 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.21 | 0.19 to 0.24 | |
| encode/qr-numeric | gozxing-default | default | 1.73 | 0.22 | 0.12 to 0.34 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.22 | 0.10 to 0.33 | |
| encode/qr-numeric | go-qrcode-default | default | 1.52 | 0.23 | 0.10 to 0.37 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.47 | 0.26 | 0.16 to 0.35 | |
| encode/qr-numeric | go-qr-default | default | 1.79 | 0.10 | 0.01 to 0.17 | |
| encode/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.81 | 0.13 | -0.02 to 0.23 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 41.42 | 34.05 | 27.04 to 41.52 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 41.93 | 32.90 | 26.43 to 40.99 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 3.00 | 0.60 | -0.22 to 1.13 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.92 | 0.51 | -0.13 to 1.13 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.79 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.24 | 0.10 | 0.08 to 0.14 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.10 | 0.05 to 0.13 | |
| decode-matrix/qr-numeric | zxing-net | jit | 38.67 | 16.34 | 13.71 to 20.51 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 38.63 | 49.38 | 41.69 to 57.94 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.81 | 7.00 | -2.26 to 13.53 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.21 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.01 | -0.03 to 0.05 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.73 | 0.04 | -0.07 to 0.15 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.78 | -0.02 | -0.12 to 0.12 | |
| decode-image/qr-numeric | featherqr-jit | jit | 41.09 | 60.59 | 54.21 to 64.97 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 41.67 | 61.01 | 53.73 to 69.93 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 3.18 | 0.48 | -0.12 to 0.96 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.17 | 0.52 | 0.02 to 1.28 | |
| decode-image/qr-numeric | rqrr-default | default | 0.85 | 4.18 | 4.16 to 4.21 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.84 | 3.02 | 2.99 to 3.04 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.41 | 0.26 | 0.23 to 0.29 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.42 | 0.27 | 0.24 to 0.30 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 41.07 | 7.73 | 0.14 to 13.89 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 40.97 | 8.18 | 0.27 to 15.99 | |
| decode-image/qr-numeric | zxing-net | jit | 38.67 | 34.22 | 24.64 to 41.99 | |
| decode-image/qr-numeric | codeglyphx | jit | 41.09 | 58.22 | 49.68 to 63.62 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 273.00 | 57.33 | 48.61 to 63.70 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 116.22 | 20.39 | 12.48 to 27.79 | |
| decode-image/qr-numeric | quirc-default | default | 1.38 | 0.73 | 0.70 to 0.78 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.38 | 0.55 | 0.52 to 0.59 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.72 | 1.16 | 1.12 to 1.20 | |
| decode-image/qr-numeric | gozxing-default | default | 1.75 | 0.33 | 0.23 to 0.45 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.76 | 0.29 | 0.22 to 0.42 | |
| decode-image/qr-numeric | go-qr-default | default | 1.82 | 0.14 | 0.05 to 0.21 | |
| decode-image/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.84 | 0.13 | 0.04 to 0.20 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 44.88 | 40.96 | 33.10 to 48.08 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 44.00 | 41.17 | 32.48 to 48.98 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.98 | 0.58 | 0.06 to 1.25 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.37 | -0.11 to 1.04 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.79 | 0.18 | 0.15 to 0.22 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.18 | 0.16 to 0.20 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.24 | 0.21 | 0.17 to 0.24 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.22 | 0.17 to 0.26 | |
| encode/qr-alphanumeric | zint-default | default | 1.21 | 0.15 | 0.11 to 0.18 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.15 | 0.11 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 40.64 | 3.46 | -4.29 to 9.41 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 39.25 | 4.08 | -1.17 to 9.64 | |
| encode/qr-alphanumeric | zxing-net | jit | 39.40 | 24.73 | 16.16 to 31.06 | |
| encode/qr-alphanumeric | qrcoder | jit | 39.12 | 24.62 | 19.11 to 33.33 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 36.81 | 27.76 | 18.40 to 36.73 | |
| encode/qr-alphanumeric | codeglyphx | jit | 39.68 | 17.22 | 11.44 to 23.25 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.98 | 13.35 | 6.31 to 17.42 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.09 | 0.06 to 0.12 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.78 | 0.32 | 0.29 to 0.35 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.31 | 0.28 to 0.35 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.74 | 0.30 | 0.23 to 0.44 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.39 | 0.24 to 0.49 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.49 | 0.33 | 0.24 to 0.46 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.52 | 0.29 | 0.22 to 0.42 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.77 | 0.16 | 0.05 to 0.25 | |
| encode/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.80 | 0.17 | 0.06 to 0.26 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 41.00 | 33.15 | 30.54 to 41.22 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 41.84 | 33.79 | 30.65 to 42.46 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.83 | 0.69 | -0.03 to 1.20 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.47 | -0.09 to 1.03 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.80 | 0.13 | 0.09 to 0.16 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.13 | 0.11 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.24 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.08 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 39.06 | 15.98 | 7.63 to 25.65 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 38.37 | 50.30 | 46.06 to 58.70 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.66 | 8.51 | 3.07 to 15.22 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.20 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.19 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.74 | 0.02 | -0.10 to 0.13 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.02 | -0.07 to 0.13 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 41.37 | 63.86 | 55.12 to 70.84 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 42.12 | 71.04 | 54.68 to 74.07 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.98 | 0.79 | 0.04 to 1.26 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.02 | 0.56 | -0.12 to 1.10 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.88 | 5.15 | 5.12 to 5.19 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 3.75 | 3.70 to 3.77 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.50 | 0.21 | 0.17 to 0.25 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.51 | 0.22 | 0.17 to 0.26 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 41.01 | 7.47 | -1.18 to 16.57 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 40.63 | 8.22 | 0.76 to 17.49 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 38.51 | 35.92 | 30.26 to 44.08 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 39.80 | 59.03 | 51.15 to 67.81 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 271.88 | 66.43 | 56.36 to 73.66 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.95 | 23.76 | 19.48 to 29.28 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.47 | 0.91 | 0.87 to 0.95 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.48 | 0.69 | 0.66 to 0.73 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.80 | 1.41 | 1.36 to 1.47 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.76 | 0.45 | 0.27 to 0.56 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.77 | 0.35 | 0.28 to 0.46 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.80 | 0.17 | 0.07 to 0.24 | |
| decode-image/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.85 | 0.15 | 0.07 to 0.24 | |
| encode/qr-url | featherqr-jit | jit | 42.96 | 43.02 | 36.65 to 52.02 | |
| encode/qr-url | featherqr-jit-noavx | jit | 44.60 | 41.94 | 31.46 to 50.65 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.86 | 0.92 | 0.14 to 1.42 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.50 | -0.01 to 1.10 | |
| encode/qr-url | fast_qr-default | default | 0.80 | 0.20 | 0.17 to 0.24 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.21 | 0.18 to 0.24 | |
| encode/qr-url | zxingcpp-default | default | 1.24 | 0.26 | 0.23 to 0.30 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.26 | 0.23 to 0.29 | |
| encode/qr-url | zint-default | default | 1.20 | 0.19 | 0.16 to 0.21 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.21 | 0.19 | 0.16 to 0.22 | |
| encode/qr-url | zxingcpp-net | jit | 39.69 | 3.85 | -2.93 to 12.35 | |
| encode/qr-url | zxingcpp-net-own | jit | 39.07 | 4.03 | -3.49 to 5.49 | |
| encode/qr-url | zxing-net | jit | 38.85 | 27.48 | 25.48 to 33.48 | |
| encode/qr-url | qrcoder | jit | 39.56 | 26.80 | 16.45 to 33.68 | |
| encode/qr-url | qrcodegenerator | jit | 38.09 | 25.20 | 17.37 to 33.56 | |
| encode/qr-url | codeglyphx | jit | 40.13 | 17.91 | 9.59 to 23.02 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 107.15 | 16.81 | 10.96 to 20.15 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.11 | 0.07 to 0.15 | |
| encode/qr-url | qrcode-default | default | 0.79 | 0.42 | 0.40 to 0.46 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.43 | 0.40 to 0.47 | |
| encode/qr-url | gozxing-default | default | 1.71 | 0.51 | 0.42 to 0.61 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.49 | 0.38 to 0.61 | |
| encode/qr-url | go-qrcode-default | default | 1.49 | 0.55 | 0.43 to 0.65 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.52 | 0.42 to 0.64 | |
| encode/qr-url | go-qr-default | default | 1.76 | 0.17 | 0.07 to 0.29 | |
| encode/qr-url | go-qr-v3 | GOAMD64=v3 | 1.81 | 0.14 | 0.09 to 0.24 | |
| decode-matrix/qr-url | featherqr-jit | jit | 40.64 | 33.51 | 31.34 to 38.56 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 41.77 | 32.70 | 24.65 to 37.12 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.89 | 0.57 | -0.14 to 1.15 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.76 | 0.74 | 0.02 to 1.27 | |
| decode-matrix/qr-url | rqrr-default | default | 0.79 | 0.23 | 0.21 to 0.25 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.22 | 0.20 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.26 | 0.10 | 0.07 to 0.14 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.11 | 0.08 to 0.14 | |
| decode-matrix/qr-url | zxing-net | jit | 38.74 | 22.72 | 16.09 to 27.78 | |
| decode-matrix/qr-url | codeglyphx | jit | 39.14 | 57.09 | 48.05 to 60.87 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.53 | 7.54 | 2.74 to 12.68 | |
| decode-matrix/qr-url | quirc-default | default | 1.21 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 1.21 | 0.02 | -0.02 to 0.05 | |
| decode-matrix/qr-url | gozxing-default | default | 1.76 | -0.00 | -0.08 to 0.12 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.02 | -0.09 to 0.14 | |
| decode-image/qr-url | featherqr-jit | jit | 42.07 | 63.45 | 54.83 to 70.32 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 42.05 | 64.30 | 54.96 to 73.06 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.95 | 0.65 | -0.09 to 1.38 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.88 | 0.06 to 1.37 | |
| decode-image/qr-url | rqrr-default | default | 0.90 | 5.69 | 5.65 to 5.75 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 4.23 | 4.21 to 4.26 | |
| decode-image/qr-url | zxingcpp-default | default | 1.55 | 0.23 | 0.20 to 0.26 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.56 | 0.25 | 0.20 to 0.28 | |
| decode-image/qr-url | zxingcpp-net | jit | 40.77 | 7.72 | -0.27 to 15.81 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 40.95 | 10.88 | 0.50 to 17.52 | |
| decode-image/qr-url | zxing-net | jit | 39.12 | 40.49 | 34.65 to 45.91 | |
| decode-image/qr-url | codeglyphx | jit | 39.67 | 69.21 | 60.77 to 77.21 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 273.42 | 67.72 | 57.00 to 78.38 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.93 | 26.48 | 16.45 to 36.84 | |
| decode-image/qr-url | quirc-default | default | 1.52 | 0.99 | 0.97 to 1.02 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.53 | 0.77 | 0.74 to 0.81 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.87 | 1.70 | 1.66 to 1.75 | |
| decode-image/qr-url | gozxing-default | default | 1.79 | 0.52 | 0.43 to 0.64 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.81 | 0.46 | 0.36 to 0.59 | |
| decode-image/qr-url | go-qr-default | default | 1.84 | 0.18 | 0.07 to 0.25 | |
| decode-image/qr-url | go-qr-v3 | GOAMD64=v3 | 1.86 | 0.19 | 0.05 to 0.27 | |
| encode/qr-unicode | featherqr-jit | jit | 43.26 | 41.88 | 32.22 to 49.76 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 43.33 | 41.04 | 39.05 to 43.92 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 3.00 | 0.58 | -0.15 to 1.23 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.63 | -0.03 to 1.21 | |
| encode/qr-unicode | fast_qr-default | default | 0.79 | 0.22 | 0.19 to 0.26 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.23 | 0.18 to 0.26 | |
| encode/qr-unicode | zxingcpp-default | default | 1.23 | 0.33 | 0.29 to 0.38 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.33 | 0.30 to 0.36 | |
| encode/qr-unicode | zint-default | default | 1.20 | 0.24 | 0.21 to 0.29 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.20 | 0.24 | 0.21 to 0.28 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 39.26 | 26.59 | 18.57 to 36.30 | |
| encode/qr-unicode | qrcoder | jit | 40.35 | 23.71 | 15.29 to 32.32 | |
| encode/qr-unicode | qrcodegenerator | jit | 36.62 | 26.52 | 21.37 to 33.76 | |
| encode/qr-unicode | codeglyphx | jit | 41.91 | 21.28 | 13.42 to 31.67 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.89 | 39.52 | 29.79 to 45.00 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.14 | 0.10 to 0.18 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.74 | 0.73 | 0.63 to 0.83 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.74 | 0.60 to 0.84 | |
| encode/qr-unicode | go-qrcode-default | default | 1.46 | 0.86 | 0.72 to 0.97 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.89 | 0.79 to 1.00 | |
| encode/qr-unicode | go-qr-default | default | 1.79 | 0.21 | 0.11 to 0.28 | |
| encode/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.80 | 0.19 | 0.09 to 0.27 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 40.96 | 34.37 | 26.59 to 41.87 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 42.01 | 35.28 | 30.74 to 43.38 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 3.06 | 0.58 | 0.11 to 1.34 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.80 | 0.63 | -0.14 to 1.02 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.79 | 0.40 | 0.36 to 0.42 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.38 | 0.37 to 0.41 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.24 | 0.12 | 0.08 to 0.15 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.13 | 0.09 to 0.16 | |
| decode-matrix/qr-unicode | zxing-net | jit | 38.26 | 20.10 | 17.01 to 28.11 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 38.60 | 47.01 | 42.28 to 54.70 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.89 | 26.23 | 16.77 to 34.10 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.22 | 0.03 | -0.00 to 0.07 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.21 | 0.02 | -0.01 to 0.07 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.77 | 0.06 | -0.04 to 0.18 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.10 | -0.02 to 0.19 | |
| decode-image/qr-unicode | featherqr-jit | jit | 42.32 | 63.55 | 55.16 to 73.58 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 41.38 | 64.93 | 55.00 to 70.31 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 3.29 | 0.42 | -0.08 to 1.30 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.66 | -0.04 to 1.42 | |
| decode-image/qr-unicode | rqrr-default | default | 0.90 | 6.25 | 6.22 to 6.28 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.91 | 4.72 | 4.69 to 4.76 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.59 | 0.27 | 0.23 to 0.31 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.60 | 0.28 | 0.25 to 0.33 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 40.41 | 8.52 | 7.20 to 17.38 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 41.02 | 7.33 | 0.46 to 10.25 | |
| decode-image/qr-unicode | zxing-net | jit | 40.11 | 37.62 | 29.41 to 45.04 | |
| decode-image/qr-unicode | codeglyphx | jit | 40.02 | 58.18 | 49.90 to 65.84 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 273.09 | 77.24 | 67.55 to 85.22 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.94 | 50.70 | 42.69 to 58.68 | |
| decode-image/qr-unicode | quirc-default | default | 1.57 | 1.07 | 1.03 to 1.09 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.58 | 0.84 | 0.79 to 0.87 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.90 | 2.04 | 2.00 to 2.09 | |
| decode-image/qr-unicode | gozxing-default | default | 1.80 | 0.57 | 0.48 to 0.68 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.84 | 0.52 | 0.44 to 0.67 | |
| decode-image/qr-unicode | go-qr-default | default | 1.84 | 0.22 | 0.13 to 0.30 | |
| decode-image/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.88 | 0.21 | 0.11 to 0.31 | |
| encode/qr-wifi | featherqr-jit | jit | 43.47 | 41.97 | 32.58 to 43.63 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 43.70 | 40.69 | 33.86 to 50.17 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.93 | 0.81 | 0.08 to 1.21 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.55 | 0.05 to 1.06 | |
| encode/qr-wifi | fast_qr-default | default | 0.80 | 0.20 | 0.18 to 0.22 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.20 | 0.18 to 0.24 | |
| encode/qr-wifi | zxingcpp-default | default | 1.24 | 0.26 | 0.21 to 0.29 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.26 | 0.22 to 0.29 | |
| encode/qr-wifi | zint-default | default | 1.21 | 0.19 | 0.15 to 0.22 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.21 | 0.19 | 0.16 to 0.22 | |
| encode/qr-wifi | zxingcpp-net | jit | 39.15 | 4.18 | -4.14 to 12.23 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 39.57 | 3.92 | -1.58 to 6.08 | |
| encode/qr-wifi | zxing-net | jit | 38.81 | 28.09 | 20.11 to 36.41 | |
| encode/qr-wifi | qrcoder | jit | 39.82 | 25.45 | 14.90 to 33.39 | |
| encode/qr-wifi | qrcodegenerator | jit | 37.44 | 27.01 | 19.56 to 36.49 | |
| encode/qr-wifi | codeglyphx | jit | 39.80 | 19.22 | 10.51 to 28.00 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.98 | 15.59 | 8.23 to 21.81 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.12 | 0.08 to 0.15 | |
| encode/qr-wifi | qrcode-default | default | 0.78 | 0.43 | 0.41 to 0.45 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.42 | 0.40 to 0.47 | |
| encode/qr-wifi | gozxing-default | default | 1.74 | 0.53 | 0.39 to 0.62 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.52 | 0.40 to 0.62 | |
| encode/qr-wifi | go-qrcode-default | default | 1.51 | 0.51 | 0.39 to 0.60 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.51 | 0.52 | 0.42 to 0.64 | |
| encode/qr-wifi | go-qr-default | default | 1.78 | 0.19 | 0.11 to 0.29 | |
| encode/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.80 | 0.19 | 0.08 to 0.33 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 41.71 | 32.15 | 24.72 to 34.04 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 41.99 | 35.36 | 26.07 to 42.77 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.90 | 0.69 | -0.06 to 1.22 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.83 | 0.57 | -0.06 to 1.04 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.79 | 0.23 | 0.21 to 0.25 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.23 | 0.21 to 0.26 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.25 | 0.11 | 0.06 to 0.14 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.11 | 0.08 to 0.15 | |
| decode-matrix/qr-wifi | zxing-net | jit | 38.78 | 22.65 | 13.73 to 31.33 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 38.51 | 44.70 | 37.02 to 51.92 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.08 | 7.60 | -1.05 to 11.93 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.21 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.74 | -0.02 | -0.09 to 0.07 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.02 | -0.07 to 0.14 | |
| decode-image/qr-wifi | featherqr-jit | jit | 41.29 | 64.49 | 54.99 to 69.26 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 41.95 | 69.88 | 58.69 to 74.23 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 3.21 | 0.50 | -0.31 to 1.12 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.59 | -0.00 to 1.11 | |
| decode-image/qr-wifi | rqrr-default | default | 0.89 | 5.67 | 5.64 to 5.70 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.89 | 4.20 | 4.17 to 4.22 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.55 | 0.23 | 0.20 to 0.27 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.56 | 0.25 | 0.21 to 0.29 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 41.12 | 6.89 | -1.69 to 9.78 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 41.05 | 7.00 | -1.85 to 9.45 | |
| decode-image/qr-wifi | zxing-net | jit | 39.80 | 39.88 | 31.60 to 47.32 | |
| decode-image/qr-wifi | codeglyphx | jit | 39.17 | 56.78 | 49.97 to 63.19 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 272.43 | 67.32 | 57.75 to 76.66 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 116.17 | 22.42 | 11.52 to 33.01 | |
| decode-image/qr-wifi | quirc-default | default | 1.52 | 0.98 | 0.95 to 1.01 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.52 | 0.75 | 0.71 to 0.79 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.85 | 1.71 | 1.68 to 1.76 | |
| decode-image/qr-wifi | gozxing-default | default | 1.77 | 0.51 | 0.37 to 0.59 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.79 | 0.44 | 0.37 to 0.55 | |
| decode-image/qr-wifi | go-qr-default | default | 1.84 | 0.16 | 0.06 to 0.25 | |
| decode-image/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.86 | 0.14 | 0.06 to 0.28 | |
| encode/microqr-numeric | featherqr-jit | jit | 43.74 | 23.22 | 12.67 to 31.01 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 43.37 | 20.66 | 17.46 to 29.08 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.83 | 0.28 | -0.27 to 0.80 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.85 | 0.09 | -0.59 to 0.66 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.24 | 0.06 | 0.03 to 0.09 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.05 | 0.02 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 1.21 | 0.03 | 0.00 to 0.06 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.03 | 0.00 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 39.12 | 3.51 | -4.55 to 10.29 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 38.75 | 4.54 | -2.46 to 11.86 | |
| encode/microqr-numeric | qrcoder | jit | 39.37 | 25.22 | 14.67 to 32.57 | |
| encode/microqr-numeric | codeglyphx | jit | 40.11 | 7.02 | -2.17 to 13.75 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.01 | -0.03 to 0.05 | |
| encode/microqr-numeric | qrcode-default | default | 0.78 | 0.02 | -0.01 to 0.06 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 41.39 | 24.20 | 18.18 to 31.47 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 41.61 | 25.55 | 22.84 to 33.61 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 3.09 | -0.02 | -0.66 to 0.68 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.91 | 0.08 | -0.44 to 0.56 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.24 | 0.10 | 0.06 to 0.13 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 40.04 | 26.53 | 17.63 to 37.05 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 41.05 | 53.08 | 46.82 to 60.86 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 41.44 | 52.40 | 45.54 to 60.10 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.98 | 0.25 | -0.29 to 0.89 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.10 | -0.34 to 0.64 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.32 | 0.26 | 0.23 to 0.30 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.31 | 0.27 | 0.24 to 0.30 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 40.23 | 8.24 | 4.55 to 17.29 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 41.02 | 7.48 | 1.52 to 16.13 | |
| decode-image/microqr-numeric | codeglyphx | jit | 41.20 | 42.56 | 32.28 to 49.20 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 228.64 | 42.68 | 35.09 to 50.99 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 48.82 | 16.82 | 11.41 to 31.11 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 43.67 | 18.98 | 17.04 to 27.20 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.90 | 0.22 | -0.38 to 0.68 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.93 | 0.12 | -0.49 to 0.70 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.07 | 0.04 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.06 | 0.02 to 0.09 | |
| encode/microqr-alphanumeric | zint-default | default | 1.20 | 0.03 | -0.00 to 0.05 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 39.31 | 3.42 | -2.62 to 7.74 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 38.96 | 4.05 | -2.26 to 13.10 | |
| encode/microqr-alphanumeric | qrcoder | jit | 39.57 | 23.48 | 14.16 to 31.02 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 40.45 | 7.67 | -1.72 to 14.65 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.02 | -0.02 to 0.04 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 41.62 | 23.75 | 18.52 to 28.31 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.71 | 26.94 | 23.48 to 33.68 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.90 | 0.24 | -0.31 to 0.79 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.16 | -0.71 to 0.74 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.11 | 0.06 to 0.13 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.08 to 0.15 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 39.01 | 27.62 | 18.80 to 36.49 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 40.83 | 54.53 | 50.54 to 62.85 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 45.80 | 48.25 | 42.68 to 61.57 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.91 | 0.34 | -0.35 to 0.86 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.90 | 0.13 | -0.38 to 0.59 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.33 | 0.29 | 0.25 to 0.33 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.33 | 0.28 | 0.24 to 0.32 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 41.00 | 7.62 | -0.36 to 16.96 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 40.92 | 8.78 | 3.41 to 17.37 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 39.39 | 40.87 | 32.31 to 42.42 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 228.23 | 45.15 | 38.70 to 53.25 | |
| encode/microqr-byte | featherqr-jit | jit | 43.91 | 21.32 | 12.30 to 30.88 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 43.69 | 19.44 | 17.24 to 25.89 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.93 | 0.20 | -0.31 to 0.70 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.32 | -0.41 to 0.74 | |
| encode/microqr-byte | zxingcpp-default | default | 1.24 | 0.06 | 0.03 to 0.10 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.06 | 0.04 to 0.10 | |
| encode/microqr-byte | zint-default | default | 1.21 | 0.05 | 0.00 to 0.10 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.22 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 39.48 | 4.04 | -4.65 to 12.01 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 39.94 | 2.89 | -5.15 to 10.67 | |
| encode/microqr-byte | qrcoder | jit | 39.51 | 25.56 | 20.28 to 29.04 | |
| encode/microqr-byte | codeglyphx | jit | 40.83 | 11.01 | 5.19 to 19.25 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.02 | -0.02 to 0.06 | |
| encode/microqr-byte | qrcode-default | default | 0.78 | 0.01 | -0.00 to 0.05 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.02 | 0.00 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 41.47 | 24.58 | 17.69 to 27.49 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 42.95 | 23.61 | 14.97 to 33.77 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.99 | -0.00 | -0.51 to 0.64 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.01 | 0.05 | -0.30 to 0.65 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.25 | 0.10 | 0.06 to 0.13 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.10 | 0.07 to 0.14 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 38.44 | 26.97 | 19.86 to 31.39 | |
| decode-image/microqr-byte | featherqr-jit | jit | 41.19 | 52.83 | 43.36 to 56.56 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 41.74 | 52.23 | 44.59 to 61.14 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.90 | 0.62 | 0.02 to 0.97 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.92 | 0.27 | -0.24 to 0.65 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.36 | 0.29 | 0.25 to 0.32 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.36 | 0.28 | 0.24 to 0.31 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 40.29 | 10.52 | 6.71 to 17.27 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 41.24 | 7.71 | 0.88 to 15.85 | |
| decode-image/microqr-byte | codeglyphx | jit | 39.85 | 40.84 | 31.92 to 49.71 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 229.32 | 43.13 | 37.32 to 50.46 | |
| encode/rmqr-numeric | featherqr-jit | jit | 42.95 | 25.68 | 23.56 to 34.88 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 44.27 | 23.34 | 14.24 to 31.78 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.08 | -0.03 | -0.72 to 0.64 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.10 | -0.54 to 0.56 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.24 | 0.05 | 0.02 to 0.09 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.07 | 0.03 to 0.10 | |
| encode/rmqr-numeric | zint-default | default | 1.21 | 0.03 | -0.01 to 0.06 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.03 | -0.02 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 39.44 | 3.95 | -4.90 to 11.25 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 38.98 | 3.96 | -3.25 to 8.29 | |
| encode/rmqr-numeric | codeglyphx | jit | 39.60 | 10.32 | 5.88 to 18.60 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 41.37 | 27.85 | 24.16 to 35.51 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 42.31 | 27.61 | 17.69 to 36.62 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.91 | 0.07 | -0.50 to 0.75 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.85 | 0.18 | -0.49 to 0.70 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.25 | 0.10 | 0.06 to 0.14 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.08 to 0.15 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 38.90 | 24.03 | 14.91 to 30.26 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 40.83 | 56.09 | 50.94 to 64.61 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 42.70 | 56.64 | 47.83 to 64.65 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.10 | 0.21 | -0.56 to 0.67 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.92 | 0.14 | -0.47 to 0.65 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.37 | 0.31 | 0.26 to 0.33 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.38 | 0.30 | 0.26 to 0.34 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 40.88 | 7.99 | 0.73 to 12.71 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 41.09 | 7.66 | -1.62 to 16.91 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 43.20 | 29.82 | 20.21 to 35.83 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.72 | 25.16 | 15.59 to 34.51 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.89 | 0.29 | -0.26 to 0.91 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.92 | 0.14 | -0.40 to 0.70 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.08 | 0.04 to 0.10 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.21 | 0.04 | 0.01 to 0.08 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.04 | 0.01 to 0.06 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 38.99 | 3.84 | -4.81 to 9.60 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 39.01 | 4.32 | -1.77 to 12.86 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 40.83 | 9.30 | -0.59 to 18.47 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 41.12 | 26.86 | 23.31 to 35.50 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 41.78 | 28.69 | 18.77 to 37.00 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.86 | 0.23 | -0.42 to 1.01 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.04 | -0.11 | -0.74 to 0.65 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.08 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 39.87 | 24.16 | 15.57 to 34.02 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 42.35 | 58.36 | 46.41 to 64.34 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 42.13 | 63.80 | 52.65 to 68.13 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.06 | 0.14 | -0.73 to 0.88 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.47 | -0.43 to 0.85 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.49 | 0.50 | 0.45 to 0.53 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.50 | 0.47 | 0.41 to 0.50 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 41.29 | 8.15 | 1.12 to 15.38 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 41.02 | 7.97 | 2.60 to 12.61 | |
| encode/rmqr-byte | featherqr-jit | jit | 43.70 | 25.21 | 16.72 to 33.93 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 43.38 | 26.67 | 18.21 to 35.11 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 3.14 | 0.11 | -0.49 to 0.80 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.85 | 0.35 | -0.31 to 0.92 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.25 | 0.12 | 0.10 to 0.16 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.13 | 0.09 to 0.16 | |
| encode/rmqr-byte | zint-default | default | 1.21 | 0.07 | 0.04 to 0.10 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.21 | 0.07 | 0.03 to 0.11 | |
| encode/rmqr-byte | zxingcpp-net | jit | 39.85 | 3.91 | -4.20 to 11.06 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 39.58 | 4.47 | -3.92 to 10.59 | |
| encode/rmqr-byte | codeglyphx | jit | 39.79 | 13.39 | 11.25 to 21.38 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 41.26 | 27.33 | 20.08 to 34.26 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 41.52 | 35.54 | 29.34 to 40.02 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.79 | 0.50 | -0.05 to 1.00 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.16 | -0.46 to 0.68 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.26 | 0.13 | 0.09 to 0.17 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.13 | 0.09 to 0.17 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 38.81 | 27.63 | 22.34 to 35.10 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 41.12 | 59.44 | 54.00 to 67.82 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 42.24 | 61.23 | 52.05 to 70.63 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 3.16 | 0.46 | -0.18 to 1.07 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.03 | 0.39 | -0.17 to 1.03 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.97 | 0.93 | 0.90 to 0.96 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.99 | 0.92 | 0.89 to 0.94 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 41.25 | 8.64 | 1.98 to 17.76 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 40.48 | 9.40 | 7.08 to 16.68 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 84.44 (41.23) | 82.12 (38.26) | 3.62 (0.56) | 3.45 (0.46) | 0.96 (0.17) | 0.95 (0.16) | 1.39 (0.16) | 1.39 (0.16) | 1.32 (0.11) | 1.32 (0.10) | 47.11 (6.55) | 46.27 (6.90) | 64.85 (26.01) | 63.72 (24.30) | 61.85 (25.19) | 55.82 (12.13) | 122.28 (13.15) | 1.33 (0.07) | 0.99 (0.20) | 1.00 (0.21) | 1.96 (0.22) | 1.96 (0.22) | 1.75 (0.23) | 1.73 (0.26) | 1.89 (0.10) | 1.93 (0.13) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 75.47 (34.05) | 74.83 (32.90) | 3.60 (0.60) | 3.44 (0.51) |  |  | 1.34 (0.10) | 1.34 (0.10) |  |  |  |  | 55.01 (16.34) |  |  | 88.02 (49.38) | 117.81 (7.00) |  |  |  | 1.77 (0.04) | 1.76 (-0.02) |  |  |  |  | 0.88 (0.09) | 0.87 (0.09) | 1.22 (0.01) | 1.21 (0.01) |  |  |
| decode-image/qr-numeric | 101.68 (60.59) | 102.68 (61.01) | 3.67 (0.48) | 3.69 (0.52) |  |  | 1.67 (0.26) | 1.69 (0.27) |  |  | 48.81 (7.73) | 49.15 (8.18) | 72.89 (34.22) |  |  | 99.31 (58.22) | 136.61 (20.39) |  |  |  | 2.08 (0.33) | 2.05 (0.29) |  |  | 1.96 (0.14) | 1.97 (0.13) | 5.03 (4.18) | 3.87 (3.02) | 2.12 (0.73) | 1.94 (0.55) | 330.33 (57.33) | 3.88 (1.16) |
| encode/qr-alphanumeric | 85.84 (40.96) | 85.17 (41.17) | 3.56 (0.58) | 3.45 (0.37) | 0.98 (0.18) | 0.96 (0.18) | 1.45 (0.21) | 1.46 (0.22) | 1.35 (0.15) | 1.36 (0.15) | 44.10 (3.46) | 43.33 (4.08) | 64.13 (24.73) | 63.75 (24.62) | 64.57 (27.76) | 56.90 (17.22) | 122.33 (13.35) | 1.35 (0.09) | 1.10 (0.32) | 1.09 (0.31) | 2.05 (0.30) | 2.10 (0.39) | 1.82 (0.33) | 1.81 (0.29) | 1.94 (0.16) | 1.96 (0.17) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 74.15 (33.15) | 75.63 (33.79) | 3.52 (0.69) | 3.37 (0.47) |  |  | 1.35 (0.11) | 1.36 (0.11) |  |  |  |  | 55.04 (15.98) |  |  | 88.67 (50.30) | 119.17 (8.51) |  |  |  | 1.75 (0.02) | 1.76 (0.02) |  |  |  |  | 0.92 (0.13) | 0.92 (0.13) | 1.22 (0.02) | 1.22 (0.02) |  |  |
| decode-image/qr-alphanumeric | 105.22 (63.86) | 113.16 (71.04) | 3.77 (0.79) | 3.58 (0.56) |  |  | 1.71 (0.21) | 1.73 (0.22) |  |  | 48.48 (7.47) | 48.85 (8.22) | 74.43 (35.92) |  |  | 98.83 (59.03) | 136.70 (23.76) |  |  |  | 2.20 (0.45) | 2.12 (0.35) |  |  | 1.97 (0.17) | 2.00 (0.15) | 6.02 (5.15) | 4.62 (3.75) | 2.38 (0.91) | 2.18 (0.69) | 338.31 (66.43) | 4.21 (1.41) |
| encode/qr-url | 85.98 (43.02) | 86.54 (41.94) | 3.78 (0.92) | 3.56 (0.50) | 0.99 (0.20) | 0.99 (0.21) | 1.50 (0.26) | 1.49 (0.26) | 1.40 (0.19) | 1.39 (0.19) | 43.53 (3.85) | 43.10 (4.03) | 66.32 (27.48) | 66.36 (26.80) | 63.29 (25.20) | 58.05 (17.91) | 123.96 (16.81) | 1.37 (0.11) | 1.20 (0.42) | 1.21 (0.43) | 2.22 (0.51) | 2.20 (0.49) | 2.04 (0.55) | 2.00 (0.52) | 1.93 (0.17) | 1.95 (0.14) |  |  |  |  |  |  |
| decode-matrix/qr-url | 74.15 (33.51) | 74.48 (32.70) | 3.46 (0.57) | 3.50 (0.74) |  |  | 1.36 (0.10) | 1.36 (0.11) |  |  |  |  | 61.46 (22.72) |  |  | 96.23 (57.09) | 119.07 (7.54) |  |  |  | 1.76 (-0.00) | 1.76 (0.02) |  |  |  |  | 1.02 (0.23) | 1.01 (0.22) | 1.23 (0.02) | 1.23 (0.02) |  |  |
| decode-image/qr-url | 105.52 (63.45) | 106.34 (64.30) | 3.59 (0.65) | 3.85 (0.88) |  |  | 1.78 (0.23) | 1.81 (0.25) |  |  | 48.49 (7.72) | 51.83 (10.88) | 79.61 (40.49) |  |  | 108.88 (69.21) | 141.41 (26.48) |  |  |  | 2.31 (0.52) | 2.27 (0.46) |  |  | 2.02 (0.18) | 2.05 (0.19) | 6.59 (5.69) | 5.12 (4.23) | 2.51 (0.99) | 2.30 (0.77) | 341.14 (67.72) | 4.57 (1.70) |
| encode/qr-unicode | 85.14 (41.88) | 84.36 (41.04) | 3.59 (0.58) | 3.50 (0.63) | 1.02 (0.22) | 1.01 (0.23) | 1.56 (0.33) | 1.57 (0.33) | 1.44 (0.24) | 1.44 (0.24) | rejected | rejected | 65.85 (26.59) | 64.05 (23.71) | 63.14 (26.52) | 63.19 (21.28) | 148.41 (39.52) | 1.41 (0.14) | rejected | rejected | 2.47 (0.73) | 2.45 (0.74) | 2.33 (0.86) | 2.38 (0.89) | 1.99 (0.21) | 2.00 (0.19) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 75.33 (34.37) | 77.29 (35.28) | 3.64 (0.58) | 3.44 (0.63) |  |  | 1.36 (0.12) | 1.37 (0.13) |  |  |  |  | 58.36 (20.10) |  |  | 85.61 (47.01) | 140.12 (26.23) |  |  |  | 1.83 (0.06) | 1.84 (0.10) |  |  |  |  | 1.19 (0.40) | 1.17 (0.38) | 1.25 (0.03) | 1.23 (0.02) |  |  |
| decode-image/qr-unicode | 105.88 (63.55) | 106.31 (64.93) | 3.71 (0.42) | 3.71 (0.66) |  |  | 1.85 (0.27) | 1.88 (0.28) |  |  | 48.93 (8.52) | 48.35 (7.33) | 77.72 (37.62) |  |  | 98.20 (58.18) | 164.64 (50.70) |  |  |  | 2.37 (0.57) | 2.36 (0.52) |  |  | 2.05 (0.22) | 2.09 (0.21) | 7.15 (6.25) | 5.63 (4.72) | 2.63 (1.07) | 2.42 (0.84) | 350.33 (77.24) | 4.94 (2.04) |
| encode/qr-wifi | 85.44 (41.97) | 84.40 (40.69) | 3.74 (0.81) | 3.53 (0.55) | 1.00 (0.20) | 0.99 (0.20) | 1.50 (0.26) | 1.50 (0.26) | 1.40 (0.19) | 1.40 (0.19) | 43.33 (4.18) | 43.49 (3.92) | 66.91 (28.09) | 65.27 (25.45) | 64.44 (27.01) | 59.02 (19.22) | 124.57 (15.59) | 1.38 (0.12) | 1.21 (0.43) | 1.21 (0.42) | 2.27 (0.53) | 2.25 (0.52) | 2.03 (0.51) | 2.03 (0.52) | 1.97 (0.19) | 1.99 (0.19) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 73.86 (32.15) | 77.35 (35.36) | 3.58 (0.69) | 3.41 (0.57) |  |  | 1.35 (0.11) | 1.36 (0.11) |  |  |  |  | 61.43 (22.65) |  |  | 83.21 (44.70) | 118.68 (7.60) |  |  |  | 1.73 (-0.02) | 1.75 (0.02) |  |  |  |  | 1.02 (0.23) | 1.02 (0.23) | 1.23 (0.02) | 1.22 (0.02) |  |  |
| decode-image/qr-wifi | 105.78 (64.49) | 111.84 (69.88) | 3.71 (0.50) | 3.65 (0.59) |  |  | 1.78 (0.23) | 1.80 (0.25) |  |  | 48.01 (6.89) | 48.04 (7.00) | 79.68 (39.88) |  |  | 95.95 (56.78) | 138.58 (22.42) |  |  |  | 2.28 (0.51) | 2.23 (0.44) |  |  | 2.00 (0.16) | 2.00 (0.14) | 6.56 (5.67) | 5.08 (4.20) | 2.50 (0.98) | 2.28 (0.75) | 339.76 (67.32) | 4.56 (1.71) |
| encode/microqr-numeric | 66.96 (23.22) | 64.02 (20.66) | 3.11 (0.28) | 2.95 (0.09) |  |  | 1.30 (0.06) | 1.29 (0.05) | 1.24 (0.03) | 1.24 (0.03) | 42.64 (3.51) | 43.29 (4.54) |  | 64.58 (25.22) |  | 47.13 (7.02) |  | 1.27 (0.01) | 0.80 (0.02) | 0.80 (0.01) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 65.59 (24.20) | 67.16 (25.55) | 3.07 (-0.02) | 2.99 (0.08) |  |  | 1.34 (0.10) | 1.34 (0.10) |  |  |  |  |  |  |  | 66.57 (26.53) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 94.12 (53.08) | 93.84 (52.40) | 3.23 (0.25) | 3.07 (0.10) |  |  | 1.58 (0.26) | 1.58 (0.27) |  |  | 48.47 (8.24) | 48.50 (7.48) |  |  |  | 83.76 (42.56) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 271.32 (42.68) |  |
| encode/microqr-alphanumeric | 65.64 (16.82) | 62.65 (18.98) | 3.12 (0.22) | 3.05 (0.12) |  |  | 1.30 (0.07) | 1.30 (0.06) | 1.23 (0.03) | 1.24 (0.03) | 42.73 (3.42) | 43.01 (4.05) |  | 63.06 (23.48) |  | 48.12 (7.67) |  | 1.27 (0.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 65.37 (23.75) | 68.65 (26.94) | 3.15 (0.24) | 3.13 (0.16) |  |  | 1.35 (0.11) | 1.34 (0.11) |  |  |  |  |  |  |  | 66.63 (27.62) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 95.36 (54.53) | 94.05 (48.25) | 3.25 (0.34) | 3.03 (0.13) |  |  | 1.62 (0.29) | 1.61 (0.28) |  |  | 48.63 (7.62) | 49.70 (8.78) |  |  |  | 80.26 (40.87) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 273.38 (45.15) |  |
| encode/microqr-byte | 65.22 (21.32) | 63.12 (19.44) | 3.13 (0.20) | 3.27 (0.32) |  |  | 1.30 (0.06) | 1.30 (0.06) | 1.26 (0.05) | 1.25 (0.03) | 43.51 (4.04) | 42.83 (2.89) |  | 65.07 (25.56) |  | 51.84 (11.01) |  | 1.27 (0.02) | 0.80 (0.01) | 0.80 (0.02) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 66.05 (24.58) | 66.57 (23.61) | 2.99 (-0.00) | 3.06 (0.05) |  |  | 1.35 (0.10) | 1.35 (0.10) |  |  |  |  |  |  |  | 65.41 (26.97) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 94.02 (52.83) | 93.97 (52.23) | 3.51 (0.62) | 3.20 (0.27) |  |  | 1.64 (0.29) | 1.64 (0.28) |  |  | 50.81 (10.52) | 48.95 (7.71) |  |  |  | 80.69 (40.84) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 272.45 (43.13) |  |
| encode/rmqr-numeric | 68.63 (25.68) | 67.62 (23.34) | 3.06 (-0.03) | 3.04 (0.10) |  |  | 1.30 (0.05) | 1.30 (0.07) | 1.24 (0.03) | 1.24 (0.03) | 43.40 (3.95) | 42.94 (3.96) |  |  |  | 49.92 (10.32) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 69.22 (27.85) | 69.92 (27.61) | 2.97 (0.07) | 3.03 (0.18) |  |  | 1.35 (0.10) | 1.35 (0.11) |  |  |  |  |  |  |  | 62.93 (24.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 96.92 (56.09) | 99.34 (56.64) | 3.31 (0.21) | 3.07 (0.14) |  |  | 1.67 (0.31) | 1.67 (0.30) |  |  | 48.86 (7.99) | 48.75 (7.66) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 73.02 (29.82) | 68.88 (25.16) | 3.18 (0.29) | 3.06 (0.14) |  |  | 1.32 (0.08) | 1.32 (0.08) | 1.26 (0.04) | 1.25 (0.04) | 42.83 (3.84) | 43.33 (4.32) |  |  |  | 50.13 (9.30) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 67.98 (26.86) | 70.47 (28.69) | 3.09 (0.23) | 2.93 (-0.11) |  |  | 1.35 (0.11) | 1.35 (0.11) |  |  |  |  |  |  |  | 64.03 (24.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 100.71 (58.36) | 105.93 (63.80) | 3.20 (0.14) | 3.36 (0.47) |  |  | 1.99 (0.50) | 1.96 (0.47) |  |  | 49.44 (8.15) | 49.00 (7.97) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 68.91 (25.21) | 70.05 (26.67) | 3.26 (0.11) | 3.20 (0.35) |  |  | 1.37 (0.12) | 1.37 (0.13) | 1.28 (0.07) | 1.28 (0.07) | 43.76 (3.91) | 44.05 (4.47) |  |  |  | 53.18 (13.39) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 68.60 (27.33) | 77.06 (35.54) | 3.29 (0.50) | 3.11 (0.16) |  |  | 1.40 (0.13) | 1.39 (0.13) |  |  |  |  |  |  |  | 66.44 (27.63) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 100.56 (59.44) | 103.48 (61.23) | 3.63 (0.46) | 3.42 (0.39) |  |  | 2.91 (0.93) | 2.91 (0.92) |  |  | 49.89 (8.64) | 49.88 (9.40) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
