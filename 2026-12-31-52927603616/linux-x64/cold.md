5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 44.14 | 40.20 | 31.86 to 44.86 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 45.51 | 40.04 | 31.82 to 49.24 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.77 | 0.68 | 0.05 to 1.34 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.59 | -0.03 to 1.30 | |
| encode/qr-numeric | fast_qr-default | default | 0.79 | 0.16 | 0.13 to 0.19 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.16 | 0.14 to 0.19 | |
| encode/qr-numeric | zxingcpp-default | default | 1.24 | 0.15 | 0.12 to 0.19 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.15 | 0.11 to 0.18 | |
| encode/qr-numeric | zint-default | default | 1.21 | 0.10 | 0.06 to 0.14 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.10 | 0.03 to 0.17 | |
| encode/qr-numeric | zxingcpp-net | jit | 40.01 | 3.87 | -4.43 to 11.10 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 39.55 | 4.23 | -2.79 to 11.93 | |
| encode/qr-numeric | zxing-net | jit | 38.68 | 27.67 | 21.51 to 32.81 | |
| encode/qr-numeric | qrcoder | jit | 41.07 | 15.02 | 8.51 to 20.17 | |
| encode/qr-numeric | qrcodegenerator | jit | 43.50 | 18.80 | 15.68 to 26.41 | |
| encode/qr-numeric | codeglyphx | jit | 40.14 | 16.38 | 10.12 to 24.21 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.64 | 13.43 | 6.49 to 18.36 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.06 | 0.02 to 0.11 | |
| encode/qr-numeric | qrcode-default | default | 0.78 | 0.21 | 0.19 to 0.24 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.21 | 0.19 to 0.25 | |
| encode/qr-numeric | gozxing-default | default | 1.72 | 0.22 | 0.14 to 0.33 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.22 | 0.10 to 0.36 | |
| encode/qr-numeric | go-qrcode-default | default | 1.50 | 0.24 | 0.12 to 0.36 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.49 | 0.24 | 0.13 to 0.34 | |
| encode/qr-numeric | go-qr-default | default | 1.80 | 0.12 | 0.04 to 0.20 | |
| encode/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.77 | 0.09 | -0.01 to 0.20 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 41.62 | 33.03 | 27.25 to 36.35 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 42.47 | 33.98 | 26.03 to 40.88 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 3.00 | 0.40 | -0.13 to 1.14 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.39 | -0.02 to 0.99 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.79 | 0.09 | 0.05 to 0.15 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.08 | 0.06 to 0.12 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.25 | 0.11 | 0.06 to 0.14 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.10 | 0.06 to 0.14 | |
| decode-matrix/qr-numeric | zxing-net | jit | 39.27 | 17.09 | 9.73 to 25.09 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 38.89 | 51.11 | 42.92 to 58.66 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.34 | 7.55 | -0.12 to 13.33 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.20 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.01 | -0.02 to 0.05 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.71 | 0.03 | -0.08 to 0.12 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.01 | -0.08 to 0.12 | |
| decode-image/qr-numeric | featherqr-jit | jit | 41.60 | 61.57 | 52.56 to 68.14 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 44.37 | 61.07 | 52.41 to 68.66 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 3.17 | 0.38 | -0.28 to 1.12 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.85 | 0.75 | 0.28 to 1.39 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 41.60 | 62.56 | 59.21 to 70.14 | |
| decode-image/qr-numeric | rqrr-default | default | 0.85 | 4.22 | 4.19 to 4.25 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.85 | 3.05 | 3.03 to 3.07 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.42 | 0.24 | 0.21 to 0.29 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.42 | 0.25 | 0.22 to 0.29 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 41.22 | 7.72 | 1.16 to 15.07 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 41.53 | 7.73 | 3.18 to 12.11 | |
| decode-image/qr-numeric | zxing-net | jit | 39.19 | 36.67 | 29.33 to 43.39 | |
| decode-image/qr-numeric | codeglyphx | jit | 39.74 | 60.52 | 51.51 to 65.56 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 272.74 | 60.81 | 49.58 to 67.09 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 116.70 | 22.19 | 15.27 to 29.72 | |
| decode-image/qr-numeric | quirc-default | default | 1.38 | 0.73 | 0.70 to 0.78 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.39 | 0.55 | 0.51 to 0.59 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.71 | 1.15 | 1.11 to 1.20 | |
| decode-image/qr-numeric | gozxing-default | default | 1.77 | 0.29 | 0.19 to 0.40 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.76 | 0.30 | 0.18 to 0.45 | |
| decode-image/qr-numeric | go-qr-default | default | 1.85 | 0.12 | 0.02 to 0.23 | |
| decode-image/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.83 | 0.10 | 0.02 to 0.21 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 44.30 | 42.64 | 35.72 to 46.13 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 44.09 | 42.41 | 33.95 to 50.37 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.89 | 0.63 | 0.01 to 1.21 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.10 | 0.40 | -0.18 to 0.89 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.79 | 0.17 | 0.15 to 0.24 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.17 | 0.14 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.24 | 0.20 | 0.16 to 0.25 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.21 | 0.17 to 0.25 | |
| encode/qr-alphanumeric | zint-default | default | 1.20 | 0.15 | 0.12 to 0.18 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.15 | 0.11 to 0.18 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 40.31 | 3.54 | -3.82 to 11.17 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 39.99 | 4.03 | -0.42 to 11.80 | |
| encode/qr-alphanumeric | zxing-net | jit | 39.69 | 28.52 | 21.32 to 34.44 | |
| encode/qr-alphanumeric | qrcoder | jit | 40.57 | 17.49 | 8.60 to 25.85 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 36.69 | 27.86 | 23.17 to 30.46 | |
| encode/qr-alphanumeric | codeglyphx | jit | 40.85 | 16.61 | 7.92 to 22.43 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.13 | 12.88 | 2.36 to 22.66 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.08 | 0.06 to 0.13 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.79 | 0.31 | 0.29 to 0.34 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.31 | 0.28 to 0.34 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.72 | 0.34 | 0.23 to 0.47 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.38 | 0.24 to 0.47 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.49 | 0.36 | 0.26 to 0.47 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.51 | 0.31 | 0.23 to 0.43 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.82 | 0.14 | 0.04 to 0.21 | |
| encode/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.78 | 0.15 | 0.09 to 0.22 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 43.01 | 37.53 | 24.13 to 42.39 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 44.00 | 32.96 | 23.37 to 41.10 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.84 | 0.64 | 0.02 to 1.28 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.00 | 0.33 | -0.26 to 1.11 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.78 | 0.13 | 0.10 to 0.16 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.12 | 0.07 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.24 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 39.08 | 17.58 | 14.68 to 23.59 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 38.46 | 49.68 | 47.00 to 57.78 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.55 | 8.36 | 0.22 to 12.81 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.20 | 0.02 | -0.02 to 0.07 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.21 | 0.01 | -0.02 to 0.06 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.73 | 0.03 | -0.08 to 0.15 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.02 | -0.07 to 0.13 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 43.32 | 66.27 | 57.55 to 72.32 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 45.72 | 64.82 | 55.61 to 74.21 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.03 | 0.77 | 0.11 to 1.20 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.12 | 0.49 | -0.08 to 1.09 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 42.93 | 68.03 | 58.91 to 74.70 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.87 | 5.19 | 5.15 to 5.24 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 3.78 | 3.74 to 3.82 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.51 | 0.20 | 0.16 to 0.24 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.52 | 0.20 | 0.15 to 0.24 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 40.96 | 11.06 | 2.10 to 17.12 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 42.49 | 6.84 | -1.49 to 10.79 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 40.06 | 36.15 | 27.55 to 42.90 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 41.49 | 59.39 | 51.74 to 64.73 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 274.34 | 66.52 | 56.06 to 77.78 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 116.44 | 25.91 | 15.24 to 33.03 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.48 | 0.90 | 0.87 to 0.94 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.48 | 0.70 | 0.66 to 0.73 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.80 | 1.41 | 1.34 to 1.47 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.79 | 0.39 | 0.29 to 0.50 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.79 | 0.39 | 0.30 to 0.52 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.84 | 0.17 | 0.07 to 0.26 | |
| decode-image/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.80 | 0.16 | 0.08 to 0.26 | |
| encode/qr-url | featherqr-jit | jit | 45.73 | 41.05 | 33.95 to 48.83 | |
| encode/qr-url | featherqr-jit-noavx | jit | 45.21 | 42.08 | 33.57 to 48.17 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 3.05 | 0.62 | 0.06 to 1.29 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.96 | 0.64 | 0.00 to 1.16 | |
| encode/qr-url | fast_qr-default | default | 0.79 | 0.19 | 0.16 to 0.22 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.20 | 0.16 to 0.23 | |
| encode/qr-url | zxingcpp-default | default | 1.24 | 0.27 | 0.21 to 0.30 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.26 | 0.22 to 0.29 | |
| encode/qr-url | zint-default | default | 1.22 | 0.18 | 0.12 to 0.27 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.21 | 0.21 | 0.16 to 0.24 | |
| encode/qr-url | zxingcpp-net | jit | 40.86 | 3.30 | -4.60 to 7.05 | |
| encode/qr-url | zxingcpp-net-own | jit | 39.99 | 4.39 | -2.84 to 12.76 | |
| encode/qr-url | zxing-net | jit | 40.43 | 27.36 | 18.74 to 35.89 | |
| encode/qr-url | qrcoder | jit | 40.00 | 17.69 | 13.61 to 24.85 | |
| encode/qr-url | qrcodegenerator | jit | 37.05 | 27.91 | 22.73 to 36.38 | |
| encode/qr-url | codeglyphx | jit | 40.64 | 19.36 | 9.91 to 27.60 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.98 | 15.03 | 9.71 to 19.23 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.11 | 0.07 to 0.15 | |
| encode/qr-url | qrcode-default | default | 0.78 | 0.42 | 0.40 to 0.47 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.43 | 0.40 to 0.46 | |
| encode/qr-url | gozxing-default | default | 1.73 | 0.48 | 0.41 to 0.58 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.53 | 0.43 to 0.62 | |
| encode/qr-url | go-qrcode-default | default | 1.47 | 0.56 | 0.45 to 0.69 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.46 | 0.53 | 0.42 to 0.65 | |
| encode/qr-url | go-qr-default | default | 1.83 | 0.17 | 0.10 to 0.23 | |
| encode/qr-url | go-qr-v3 | GOAMD64=v3 | 1.75 | 0.18 | 0.07 to 0.29 | |
| decode-matrix/qr-url | featherqr-jit | jit | 42.11 | 33.98 | 24.40 to 40.24 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 43.24 | 32.93 | 24.26 to 40.60 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.99 | 0.58 | -0.08 to 1.20 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.74 | 0.66 | 0.11 to 1.21 | |
| decode-matrix/qr-url | rqrr-default | default | 0.78 | 0.23 | 0.20 to 0.26 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.23 | 0.21 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.24 | 0.12 | 0.08 to 0.15 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.10 | 0.08 to 0.15 | |
| decode-matrix/qr-url | zxing-net | jit | 39.18 | 23.35 | 15.52 to 30.25 | |
| decode-matrix/qr-url | codeglyphx | jit | 39.04 | 58.97 | 50.03 to 67.35 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.84 | 7.88 | 4.20 to 11.44 | |
| decode-matrix/qr-url | quirc-default | default | 1.21 | 0.02 | -0.01 to 0.07 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-url | gozxing-default | default | 1.73 | 0.02 | -0.09 to 0.15 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.02 | -0.09 to 0.11 | |
| decode-image/qr-url | featherqr-jit | jit | 41.51 | 66.73 | 59.15 to 73.30 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 42.74 | 69.13 | 57.80 to 74.67 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 3.25 | 0.62 | 0.12 to 1.29 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.16 | 0.50 | -0.26 to 1.03 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 41.45 | 68.46 | 62.11 to 75.65 | |
| decode-image/qr-url | rqrr-default | default | 0.90 | 5.73 | 5.70 to 5.78 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.90 | 4.26 | 4.24 to 4.31 | |
| decode-image/qr-url | zxingcpp-default | default | 1.56 | 0.22 | 0.18 to 0.26 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.57 | 0.22 | 0.18 to 0.26 | |
| decode-image/qr-url | zxingcpp-net | jit | 41.47 | 8.69 | 5.35 to 13.64 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 41.01 | 8.21 | 5.95 to 10.00 | |
| decode-image/qr-url | zxing-net | jit | 39.99 | 42.11 | 33.23 to 50.31 | |
| decode-image/qr-url | codeglyphx | jit | 41.25 | 71.99 | 61.74 to 78.65 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 274.00 | 71.65 | 53.44 to 83.56 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.09 | 28.85 | 20.35 to 38.05 | |
| decode-image/qr-url | quirc-default | default | 1.52 | 1.00 | 0.95 to 1.03 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.52 | 0.78 | 0.75 to 0.81 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.84 | 1.69 | 1.64 to 1.79 | |
| decode-image/qr-url | gozxing-default | default | 1.78 | 0.44 | 0.36 to 0.58 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.78 | 0.45 | 0.36 to 0.60 | |
| decode-image/qr-url | go-qr-default | default | 1.87 | 0.17 | 0.08 to 0.27 | |
| decode-image/qr-url | go-qr-v3 | GOAMD64=v3 | 1.81 | 0.19 | 0.07 to 0.26 | |
| encode/qr-unicode | featherqr-jit | jit | 43.79 | 42.28 | 40.16 to 46.62 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 45.00 | 43.04 | 33.23 to 49.86 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.79 | 0.65 | 0.09 to 1.13 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.90 | 0.56 | -0.13 to 1.23 | |
| encode/qr-unicode | fast_qr-default | default | 0.79 | 0.21 | 0.18 to 0.24 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.21 | 0.18 to 0.24 | |
| encode/qr-unicode | zxingcpp-default | default | 1.25 | 0.32 | 0.29 to 0.35 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.33 | 0.29 to 0.37 | |
| encode/qr-unicode | zint-default | default | 1.21 | 0.25 | 0.21 to 0.28 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.21 | 0.23 | 0.20 to 0.27 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 39.80 | 27.86 | 19.01 to 31.67 | |
| encode/qr-unicode | qrcoder | jit | 40.50 | 19.08 | 9.06 to 25.86 | |
| encode/qr-unicode | qrcodegenerator | jit | 37.50 | 24.52 | 16.84 to 28.53 | |
| encode/qr-unicode | codeglyphx | jit | 40.88 | 23.68 | 15.02 to 30.46 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.59 | 19.71 | 11.01 to 27.96 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.15 | 0.12 to 0.17 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.74 | 0.70 | 0.59 to 0.82 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.75 | 0.73 | 0.62 to 0.82 | |
| encode/qr-unicode | go-qrcode-default | default | 1.49 | 0.90 | 0.76 to 1.01 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.50 | 0.79 | 0.71 to 0.90 | |
| encode/qr-unicode | go-qr-default | default | 1.79 | 0.21 | 0.11 to 0.31 | |
| encode/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.76 | 0.22 | 0.11 to 0.29 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 42.27 | 33.52 | 24.96 to 39.65 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 44.67 | 34.35 | 25.29 to 42.49 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.99 | 0.61 | 0.00 to 1.17 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.46 | -0.03 to 0.88 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.79 | 0.39 | 0.36 to 0.42 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.39 | 0.36 to 0.42 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.26 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/qr-unicode | zxing-net | jit | 40.03 | 21.29 | 11.75 to 27.38 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 39.05 | 48.14 | 39.53 to 55.40 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.61 | 5.60 | -1.07 to 13.95 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.21 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.03 | -0.01 to 0.07 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.75 | 0.08 | -0.02 to 0.21 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.09 | -0.00 to 0.17 | |
| decode-image/qr-unicode | featherqr-jit | jit | 41.58 | 66.44 | 64.81 to 68.44 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 42.33 | 68.73 | 59.43 to 74.48 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 3.25 | 0.66 | -0.14 to 1.40 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.02 | 0.62 | -0.03 to 1.12 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 42.00 | 66.87 | 64.08 to 75.64 | |
| decode-image/qr-unicode | rqrr-default | default | 0.92 | 6.29 | 6.26 to 6.36 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.91 | 4.79 | 4.75 to 4.81 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.61 | 0.24 | 0.21 to 0.30 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.61 | 0.27 | 0.22 to 0.30 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 41.45 | 8.96 | 1.97 to 16.36 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 41.55 | 10.55 | 0.68 to 16.97 | |
| decode-image/qr-unicode | zxing-net | jit | 39.15 | 40.82 | 33.62 to 45.20 | |
| decode-image/qr-unicode | codeglyphx | jit | 40.13 | 61.71 | 50.57 to 66.90 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 272.87 | 73.32 | 64.34 to 83.86 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.69 | 34.48 | 20.91 to 39.89 | |
| decode-image/qr-unicode | quirc-default | default | 1.56 | 1.07 | 1.04 to 1.11 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.58 | 0.83 | 0.80 to 0.86 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.89 | 2.05 | 2.01 to 2.10 | |
| decode-image/qr-unicode | gozxing-default | default | 1.77 | 0.60 | 0.46 to 0.67 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.79 | 0.60 | 0.48 to 0.71 | |
| decode-image/qr-unicode | go-qr-default | default | 1.87 | 0.18 | 0.11 to 0.26 | |
| decode-image/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.85 | 0.19 | 0.11 to 0.31 | |
| encode/qr-wifi | featherqr-jit | jit | 43.23 | 43.41 | 38.27 to 45.68 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 45.27 | 39.97 | 31.00 to 48.67 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.87 | 0.76 | 0.08 to 1.18 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.10 | 0.39 | -0.11 to 1.01 | |
| encode/qr-wifi | fast_qr-default | default | 0.79 | 0.19 | 0.16 to 0.22 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.19 | 0.17 to 0.23 | |
| encode/qr-wifi | zxingcpp-default | default | 1.24 | 0.26 | 0.23 to 0.30 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.26 | 0.22 to 0.30 | |
| encode/qr-wifi | zint-default | default | 1.20 | 0.19 | 0.15 to 0.23 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.20 | 0.19 | 0.16 to 0.23 | |
| encode/qr-wifi | zxingcpp-net | jit | 39.49 | 4.40 | -3.59 to 12.90 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 39.36 | 3.98 | -3.09 to 13.30 | |
| encode/qr-wifi | zxing-net | jit | 39.71 | 27.81 | 21.70 to 34.59 | |
| encode/qr-wifi | qrcoder | jit | 39.61 | 22.25 | 14.88 to 26.29 | |
| encode/qr-wifi | qrcodegenerator | jit | 37.34 | 27.76 | 18.27 to 33.16 | |
| encode/qr-wifi | codeglyphx | jit | 40.78 | 19.55 | 11.64 to 28.46 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.82 | 15.82 | 9.58 to 23.36 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.10 | 0.07 to 0.16 | |
| encode/qr-wifi | qrcode-default | default | 0.79 | 0.42 | 0.39 to 0.45 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.43 | 0.39 to 0.47 | |
| encode/qr-wifi | gozxing-default | default | 1.71 | 0.52 | 0.41 to 0.62 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.47 | 0.40 to 0.61 | |
| encode/qr-wifi | go-qrcode-default | default | 1.46 | 0.57 | 0.45 to 0.65 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.49 | 0.40 to 0.64 | |
| encode/qr-wifi | go-qr-default | default | 1.78 | 0.20 | 0.10 to 0.30 | |
| encode/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.78 | 0.16 | 0.06 to 0.27 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 42.22 | 33.73 | 24.79 to 39.00 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 43.18 | 33.48 | 23.88 to 36.12 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 3.13 | 0.43 | -0.17 to 1.18 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.73 | -0.11 to 1.43 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.79 | 0.22 | 0.19 to 0.25 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.23 | 0.20 to 0.26 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.25 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-wifi | zxing-net | jit | 39.02 | 24.76 | 18.06 to 32.15 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 38.68 | 49.56 | 44.94 to 54.75 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.44 | 10.94 | 7.01 to 15.44 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.21 | 0.02 | 0.00 to 0.05 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.02 | -0.00 to 0.06 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.71 | 0.05 | -0.05 to 0.15 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.05 | -0.05 to 0.14 | |
| decode-image/qr-wifi | featherqr-jit | jit | 42.49 | 67.24 | 61.39 to 71.17 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 42.82 | 67.11 | 57.65 to 75.32 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 3.15 | 0.52 | -0.03 to 1.21 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.01 | 0.74 | -0.12 to 1.06 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 41.45 | 67.46 | 62.52 to 74.43 | |
| decode-image/qr-wifi | rqrr-default | default | 0.89 | 5.72 | 5.69 to 5.76 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.89 | 4.25 | 4.22 to 4.28 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.56 | 0.22 | 0.18 to 0.26 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.57 | 0.22 | 0.19 to 0.26 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 40.74 | 8.06 | 6.50 to 16.43 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 42.51 | 7.02 | -0.77 to 15.96 | |
| decode-image/qr-wifi | zxing-net | jit | 39.66 | 41.64 | 32.81 to 49.92 | |
| decode-image/qr-wifi | codeglyphx | jit | 40.12 | 56.53 | 49.03 to 64.68 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 273.67 | 66.00 | 53.68 to 77.04 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.81 | 29.63 | 19.09 to 36.15 | |
| decode-image/qr-wifi | quirc-default | default | 1.52 | 0.99 | 0.91 to 1.06 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.53 | 0.76 | 0.70 to 0.83 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.85 | 1.74 | 1.64 to 1.82 | |
| decode-image/qr-wifi | gozxing-default | default | 1.81 | 0.45 | 0.33 to 0.58 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.81 | 0.48 | 0.33 to 0.56 | |
| decode-image/qr-wifi | go-qr-default | default | 1.85 | 0.18 | 0.08 to 0.29 | |
| decode-image/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.83 | 0.19 | 0.09 to 0.25 | |
| encode/microqr-numeric | featherqr-jit | jit | 44.92 | 22.81 | 13.59 to 29.30 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 47.10 | 17.80 | 8.86 to 28.06 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 3.03 | -0.01 | -0.59 to 0.68 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.12 | -0.38 to 0.78 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.25 | 0.05 | 0.01 to 0.09 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.05 | 0.03 to 0.08 | |
| encode/microqr-numeric | zint-default | default | 1.21 | 0.03 | -0.00 to 0.06 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.05 | 0.01 to 0.07 | |
| encode/microqr-numeric | zxingcpp-net | jit | 39.55 | 8.39 | -4.32 to 13.31 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 39.36 | 4.43 | -3.24 to 12.21 | |
| encode/microqr-numeric | qrcoder | jit | 40.04 | 14.03 | 6.47 to 22.62 | |
| encode/microqr-numeric | codeglyphx | jit | 40.55 | 8.99 | -0.49 to 17.35 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.02 | -0.02 to 0.07 | |
| encode/microqr-numeric | qrcode-default | default | 0.79 | 0.01 | -0.02 to 0.04 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.01 | -0.01 to 0.05 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 42.09 | 26.28 | 16.10 to 34.37 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 42.91 | 26.23 | 16.48 to 32.72 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.97 | 0.28 | -0.31 to 0.80 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.01 | -0.08 | -0.84 to 0.44 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.24 | 0.10 | 0.06 to 0.14 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 40.26 | 27.18 | 18.54 to 35.68 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 42.09 | 57.66 | 48.56 to 65.40 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 42.86 | 55.43 | 47.32 to 63.62 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.91 | 0.18 | -0.46 to 0.79 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.34 | -0.31 to 0.80 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.33 | 0.26 | 0.22 to 0.30 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.31 | 0.27 | 0.22 to 0.30 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 42.28 | 6.76 | -1.62 to 16.77 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 41.74 | 8.51 | 1.17 to 15.95 | |
| decode-image/microqr-numeric | codeglyphx | jit | 39.78 | 40.80 | 33.26 to 46.60 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 231.36 | 41.95 | 33.41 to 53.31 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 44.26 | 23.63 | 12.30 to 30.38 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 44.76 | 20.08 | 13.85 to 26.65 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.97 | 0.04 | -0.56 to 0.79 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.37 | -0.31 to 0.84 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.06 | 0.03 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.06 | 0.02 to 0.10 | |
| encode/microqr-alphanumeric | zint-default | default | 1.21 | 0.03 | 0.00 to 0.07 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.03 | -0.00 to 0.07 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 39.44 | 3.79 | -0.41 to 9.89 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 38.95 | 4.64 | -3.58 to 10.73 | |
| encode/microqr-alphanumeric | qrcoder | jit | 39.16 | 14.96 | 8.59 to 22.36 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 40.50 | 8.12 | 3.87 to 14.36 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.02 | -0.02 to 0.05 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 41.64 | 24.70 | 18.26 to 33.41 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 42.20 | 24.50 | 17.71 to 31.27 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.82 | 0.20 | -0.27 to 0.69 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.09 | -0.42 to 0.69 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.11 | 0.06 to 0.14 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 38.87 | 30.19 | 21.98 to 37.01 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 41.63 | 56.94 | 47.62 to 62.64 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 42.27 | 55.44 | 47.91 to 63.91 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.02 | 0.35 | -0.53 to 0.85 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.05 | -0.44 to 0.71 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.32 | 0.28 | 0.25 to 0.32 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.32 | 0.27 | 0.24 to 0.30 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 40.84 | 8.27 | 0.93 to 16.96 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 40.87 | 7.61 | 0.51 to 15.26 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 39.88 | 41.62 | 35.22 to 47.65 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 228.54 | 45.65 | 37.56 to 55.96 | |
| encode/microqr-byte | featherqr-jit | jit | 43.99 | 23.26 | 15.26 to 31.23 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 44.45 | 24.75 | 10.33 to 28.85 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.97 | 0.07 | -0.63 to 0.70 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.88 | 0.13 | -0.33 to 0.60 | |
| encode/microqr-byte | zxingcpp-default | default | 1.24 | 0.05 | 0.02 to 0.10 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.06 | 0.03 to 0.10 | |
| encode/microqr-byte | zint-default | default | 1.20 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.20 | 0.03 | -0.00 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 39.54 | 4.73 | -3.32 to 13.46 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 39.87 | 6.88 | -2.17 to 11.11 | |
| encode/microqr-byte | qrcoder | jit | 41.15 | 18.72 | 8.68 to 25.99 | |
| encode/microqr-byte | codeglyphx | jit | 41.52 | 11.72 | 4.24 to 19.61 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.03 | -0.02 to 0.07 | |
| encode/microqr-byte | qrcode-default | default | 0.78 | 0.02 | 0.00 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 42.51 | 25.25 | 17.64 to 32.63 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 44.22 | 23.30 | 14.67 to 29.92 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 3.14 | -0.00 | -0.48 to 0.60 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.04 | 0.01 | -0.52 to 0.76 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.25 | 0.09 | 0.06 to 0.13 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.07 to 0.13 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 41.30 | 25.89 | 18.85 to 35.14 | |
| decode-image/microqr-byte | featherqr-jit | jit | 42.27 | 56.61 | 46.62 to 64.53 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 43.07 | 56.46 | 46.94 to 61.52 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 3.06 | 0.28 | -0.42 to 0.79 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.90 | 0.31 | -0.32 to 0.78 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.35 | 0.29 | 0.26 to 0.32 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.35 | 0.27 | 0.22 to 0.30 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 41.89 | 7.32 | -0.34 to 11.43 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 41.10 | 8.90 | 5.96 to 14.60 | |
| decode-image/microqr-byte | codeglyphx | jit | 40.31 | 42.46 | 34.45 to 47.29 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 231.16 | 46.21 | 37.53 to 54.93 | |
| encode/rmqr-numeric | featherqr-jit | jit | 44.17 | 25.69 | 17.92 to 28.84 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 45.57 | 25.09 | 15.51 to 33.35 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.88 | 0.24 | -0.39 to 0.99 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.14 | -0.37 to 0.77 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.26 | 0.05 | 0.02 to 0.10 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.04 | 0.00 to 0.08 | |
| encode/rmqr-numeric | zint-default | default | 1.20 | 0.04 | 0.00 to 0.07 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.03 | -0.01 to 0.07 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 45.36 | -1.78 | -5.07 to 6.79 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 39.68 | 5.32 | -4.79 to 12.90 | |
| encode/rmqr-numeric | codeglyphx | jit | 41.23 | 9.57 | 1.12 to 16.93 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 44.57 | 25.79 | 16.84 to 35.16 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 42.64 | 32.58 | 21.05 to 37.25 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.89 | 0.04 | -0.61 to 0.87 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.30 | -0.44 to 0.69 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.25 | 0.09 | 0.05 to 0.13 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 39.45 | 26.17 | 17.32 to 32.94 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 42.41 | 58.69 | 48.46 to 65.83 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 42.53 | 62.02 | 52.70 to 67.17 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.08 | 0.33 | -0.40 to 1.02 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.90 | 0.15 | -0.31 to 0.70 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.37 | 0.32 | 0.25 to 0.34 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.37 | 0.29 | 0.24 to 0.33 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 41.77 | 8.26 | -0.54 to 10.75 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 41.96 | 9.36 | 1.23 to 16.87 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 44.64 | 27.23 | 22.76 to 30.97 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 46.39 | 24.98 | 15.90 to 33.86 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.09 | 0.04 | -0.54 to 0.80 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.03 | 0.21 | -0.40 to 0.64 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.20 | 0.05 | 0.00 to 0.08 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.04 | 0.01 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 41.47 | 3.23 | -5.01 to 12.35 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 40.57 | 4.12 | -4.73 to 12.39 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 40.73 | 9.90 | 5.92 to 18.10 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 42.69 | 26.66 | 22.38 to 31.17 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.11 | 28.34 | 22.43 to 34.31 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.82 | 0.26 | -0.47 to 0.68 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.86 | 0.36 | -0.32 to 0.67 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 40.57 | 26.66 | 19.10 to 33.44 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 45.41 | 57.26 | 49.52 to 64.31 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 44.39 | 60.17 | 50.34 to 66.68 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.00 | 0.14 | -0.37 to 0.84 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.37 | -0.43 to 0.88 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.49 | 0.48 | 0.44 to 0.52 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.51 | 0.46 | 0.41 to 0.50 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 42.59 | 9.86 | 4.78 to 17.07 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 42.95 | 7.90 | 0.78 to 14.01 | |
| encode/rmqr-byte | featherqr-jit | jit | 45.84 | 28.08 | 20.02 to 35.57 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 47.90 | 28.24 | 17.59 to 33.50 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.89 | 0.50 | -0.24 to 0.86 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.34 | -0.34 to 0.96 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.25 | 0.11 | 0.07 to 0.15 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.12 | 0.09 to 0.16 | |
| encode/rmqr-byte | zint-default | default | 1.20 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.20 | 0.07 | 0.04 to 0.11 | |
| encode/rmqr-byte | zxingcpp-net | jit | 40.37 | 4.70 | -1.72 to 8.75 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 42.46 | 2.60 | -5.10 to 11.84 | |
| encode/rmqr-byte | codeglyphx | jit | 41.29 | 13.88 | 7.03 to 21.24 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 43.59 | 27.57 | 18.65 to 35.43 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 44.09 | 30.50 | 22.04 to 37.29 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 3.03 | 0.09 | -0.50 to 0.79 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.11 | 0.14 | -0.48 to 0.72 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.27 | 0.12 | 0.09 to 0.17 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.27 | 0.13 | 0.09 to 0.17 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 39.95 | 29.22 | 21.56 to 37.87 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 42.58 | 63.64 | 57.97 to 69.90 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 43.32 | 65.70 | 55.29 to 71.52 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 3.20 | 0.31 | -0.32 to 0.83 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.09 | 0.47 | -0.14 to 0.88 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 2.01 | 0.92 | 0.88 to 0.98 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 2.01 | 0.92 | 0.87 to 0.96 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 43.45 | 7.62 | 0.77 to 14.83 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 42.46 | 8.98 | 1.21 to 15.35 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 84.35 (40.20) | 85.55 (40.04) | 3.45 (0.68) | 3.45 (0.59) | 0.95 (0.16) | 0.95 (0.16) | 1.39 (0.15) | 1.39 (0.15) | 1.31 (0.10) | 1.32 (0.10) | 43.87 (3.87) | 43.78 (4.23) | 66.35 (27.67) | 56.09 (15.02) | 62.30 (18.80) | 56.52 (16.38) | 122.07 (13.43) | 1.32 (0.06) | 0.99 (0.21) | 0.99 (0.21) | 1.94 (0.22) | 1.94 (0.22) | 1.75 (0.24) | 1.72 (0.24) | 1.91 (0.12) | 1.86 (0.09) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 74.65 (33.03) | 76.45 (33.98) | 3.40 (0.40) | 3.37 (0.39) |  |  | 1.36 (0.11) | 1.35 (0.10) |  |  |  |  | 56.36 (17.09) |  |  | 89.99 (51.11) | 119.89 (7.55) |  |  |  | 1.74 (0.03) | 1.75 (0.01) |  |  |  |  | 0.87 (0.09) | 0.87 (0.08) | 1.22 (0.02) | 1.21 (0.01) |  |  |  |
| decode-image/qr-numeric | 103.18 (61.57) | 105.44 (61.07) | 3.55 (0.38) | 3.59 (0.75) |  |  | 1.67 (0.24) | 1.67 (0.25) |  |  | 48.94 (7.72) | 49.26 (7.73) | 75.86 (36.67) |  |  | 100.25 (60.52) | 138.89 (22.19) |  |  |  | 2.06 (0.29) | 2.05 (0.30) |  |  | 1.97 (0.12) | 1.93 (0.10) | 5.07 (4.22) | 3.90 (3.05) | 2.12 (0.73) | 1.94 (0.55) | 104.16 (62.56) | 333.54 (60.81) | 3.86 (1.15) |
| encode/qr-alphanumeric | 86.94 (42.64) | 86.50 (42.41) | 3.52 (0.63) | 3.50 (0.40) | 0.96 (0.17) | 0.96 (0.17) | 1.44 (0.20) | 1.45 (0.21) | 1.36 (0.15) | 1.36 (0.15) | 43.85 (3.54) | 44.02 (4.03) | 68.21 (28.52) | 58.06 (17.49) | 64.55 (27.86) | 57.47 (16.61) | 125.01 (12.88) | 1.35 (0.08) | 1.10 (0.31) | 1.09 (0.31) | 2.06 (0.34) | 2.10 (0.38) | 1.85 (0.36) | 1.81 (0.31) | 1.96 (0.14) | 1.93 (0.15) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 80.54 (37.53) | 76.96 (32.96) | 3.48 (0.64) | 3.33 (0.33) |  |  | 1.35 (0.11) | 1.34 (0.11) |  |  |  |  | 56.66 (17.58) |  |  | 88.14 (49.68) | 119.91 (8.36) |  |  |  | 1.76 (0.03) | 1.74 (0.02) |  |  |  |  | 0.91 (0.13) | 0.91 (0.12) | 1.22 (0.02) | 1.22 (0.01) |  |  |  |
| decode-image/qr-alphanumeric | 109.59 (66.27) | 110.54 (64.82) | 3.80 (0.77) | 3.60 (0.49) |  |  | 1.72 (0.20) | 1.72 (0.20) |  |  | 52.02 (11.06) | 49.33 (6.84) | 76.21 (36.15) |  |  | 100.88 (59.39) | 142.35 (25.91) |  |  |  | 2.18 (0.39) | 2.18 (0.39) |  |  | 2.00 (0.17) | 1.96 (0.16) | 6.06 (5.19) | 4.66 (3.78) | 2.38 (0.90) | 2.18 (0.70) | 110.97 (68.03) | 340.87 (66.52) | 4.22 (1.41) |
| encode/qr-url | 86.78 (41.05) | 87.29 (42.08) | 3.67 (0.62) | 3.60 (0.64) | 0.98 (0.19) | 0.98 (0.20) | 1.50 (0.27) | 1.50 (0.26) | 1.40 (0.18) | 1.42 (0.21) | 44.15 (3.30) | 44.38 (4.39) | 67.79 (27.36) | 57.69 (17.69) | 64.96 (27.91) | 60.00 (19.36) | 124.01 (15.03) | 1.38 (0.11) | 1.21 (0.42) | 1.21 (0.43) | 2.21 (0.48) | 2.24 (0.53) | 2.03 (0.56) | 1.99 (0.53) | 1.99 (0.17) | 1.93 (0.18) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 76.08 (33.98) | 76.17 (32.93) | 3.57 (0.58) | 3.40 (0.66) |  |  | 1.35 (0.12) | 1.35 (0.10) |  |  |  |  | 62.53 (23.35) |  |  | 98.02 (58.97) | 119.72 (7.88) |  |  |  | 1.75 (0.02) | 1.73 (0.02) |  |  |  |  | 1.01 (0.23) | 1.01 (0.23) | 1.23 (0.02) | 1.22 (0.02) |  |  |  |
| decode-image/qr-url | 108.24 (66.73) | 111.87 (69.13) | 3.87 (0.62) | 3.66 (0.50) |  |  | 1.78 (0.22) | 1.79 (0.22) |  |  | 50.15 (8.69) | 49.22 (8.21) | 82.11 (42.11) |  |  | 113.25 (71.99) | 143.94 (28.85) |  |  |  | 2.22 (0.44) | 2.24 (0.45) |  |  | 2.04 (0.17) | 2.00 (0.19) | 6.63 (5.73) | 5.16 (4.26) | 2.52 (1.00) | 2.30 (0.78) | 109.91 (68.46) | 345.65 (71.65) | 4.53 (1.69) |
| encode/qr-unicode | 86.07 (42.28) | 88.05 (43.04) | 3.44 (0.65) | 3.46 (0.56) | 1.00 (0.21) | 1.00 (0.21) | 1.57 (0.32) | 1.58 (0.33) | 1.46 (0.25) | 1.45 (0.23) | rejected | rejected | 67.65 (27.86) | 59.57 (19.08) | 62.02 (24.52) | 64.56 (23.68) | 129.29 (19.71) | 1.41 (0.15) | rejected | rejected | 2.44 (0.70) | 2.48 (0.73) | 2.39 (0.90) | 2.29 (0.79) | 2.00 (0.21) | 1.98 (0.22) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 75.79 (33.52) | 79.02 (34.35) | 3.60 (0.61) | 3.33 (0.46) |  |  | 1.37 (0.11) | 1.36 (0.11) |  |  |  |  | 61.31 (21.29) |  |  | 87.20 (48.14) | 120.21 (5.60) |  |  |  | 1.84 (0.08) | 1.84 (0.09) |  |  |  |  | 1.18 (0.39) | 1.18 (0.39) | 1.24 (0.02) | 1.23 (0.03) |  |  |  |
| decode-image/qr-unicode | 108.02 (66.44) | 111.05 (68.73) | 3.91 (0.66) | 3.63 (0.62) |  |  | 1.85 (0.24) | 1.87 (0.27) |  |  | 50.41 (8.96) | 52.10 (10.55) | 79.97 (40.82) |  |  | 101.84 (61.71) | 149.17 (34.48) |  |  |  | 2.37 (0.60) | 2.39 (0.60) |  |  | 2.05 (0.18) | 2.04 (0.19) | 7.22 (6.29) | 5.71 (4.79) | 2.64 (1.07) | 2.41 (0.83) | 108.87 (66.87) | 346.19 (73.32) | 4.94 (2.05) |
| encode/qr-wifi | 86.64 (43.41) | 85.24 (39.97) | 3.63 (0.76) | 3.49 (0.39) | 0.98 (0.19) | 0.97 (0.19) | 1.50 (0.26) | 1.50 (0.26) | 1.39 (0.19) | 1.39 (0.19) | 43.89 (4.40) | 43.34 (3.98) | 67.51 (27.81) | 61.85 (22.25) | 65.10 (27.76) | 60.33 (19.55) | 125.64 (15.82) | 1.38 (0.10) | 1.21 (0.42) | 1.21 (0.43) | 2.23 (0.52) | 2.20 (0.47) | 2.03 (0.57) | 1.97 (0.49) | 1.98 (0.20) | 1.95 (0.16) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 75.95 (33.73) | 76.65 (33.48) | 3.56 (0.43) | 3.61 (0.73) |  |  | 1.36 (0.11) | 1.35 (0.11) |  |  |  |  | 63.78 (24.76) |  |  | 88.23 (49.56) | 121.39 (10.94) |  |  |  | 1.76 (0.05) | 1.80 (0.05) |  |  |  |  | 1.02 (0.22) | 1.01 (0.23) | 1.23 (0.02) | 1.22 (0.02) |  |  |  |
| decode-image/qr-wifi | 109.74 (67.24) | 109.94 (67.11) | 3.67 (0.52) | 3.75 (0.74) |  |  | 1.78 (0.22) | 1.79 (0.22) |  |  | 48.79 (8.06) | 49.53 (7.02) | 81.30 (41.64) |  |  | 96.65 (56.53) | 145.45 (29.63) |  |  |  | 2.26 (0.45) | 2.29 (0.48) |  |  | 2.03 (0.18) | 2.02 (0.19) | 6.61 (5.72) | 5.14 (4.25) | 2.51 (0.99) | 2.30 (0.76) | 108.91 (67.46) | 339.67 (66.00) | 4.59 (1.74) |
| encode/microqr-numeric | 67.73 (22.81) | 64.90 (17.80) | 3.02 (-0.01) | 3.09 (0.12) |  |  | 1.30 (0.05) | 1.29 (0.05) | 1.23 (0.03) | 1.25 (0.05) | 47.94 (8.39) | 43.79 (4.43) |  | 54.06 (14.03) |  | 49.54 (8.99) |  | 1.28 (0.02) | 0.80 (0.01) | 0.80 (0.01) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 68.37 (26.28) | 69.14 (26.23) | 3.25 (0.28) | 2.93 (-0.08) |  |  | 1.34 (0.10) | 1.32 (0.09) |  |  |  |  |  |  |  | 67.44 (27.18) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 99.76 (57.66) | 98.28 (55.43) | 3.09 (0.18) | 3.23 (0.34) |  |  | 1.58 (0.26) | 1.58 (0.27) |  |  | 49.05 (6.76) | 50.25 (8.51) |  |  |  | 80.58 (40.80) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 273.31 (41.95) |  |
| encode/microqr-alphanumeric | 67.89 (23.63) | 64.85 (20.08) | 3.00 (0.04) | 3.25 (0.37) |  |  | 1.30 (0.06) | 1.30 (0.06) | 1.24 (0.03) | 1.23 (0.03) | 43.23 (3.79) | 43.59 (4.64) |  | 54.12 (14.96) |  | 48.62 (8.12) |  | 1.27 (0.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 66.33 (24.70) | 66.70 (24.50) | 3.01 (0.20) | 2.95 (0.09) |  |  | 1.35 (0.11) | 1.33 (0.10) |  |  |  |  |  |  |  | 69.06 (30.19) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 98.57 (56.94) | 97.70 (55.44) | 3.37 (0.35) | 3.00 (0.05) |  |  | 1.61 (0.28) | 1.60 (0.27) |  |  | 49.11 (8.27) | 48.49 (7.61) |  |  |  | 81.50 (41.62) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 274.19 (45.65) |  |
| encode/microqr-byte | 67.25 (23.26) | 69.20 (24.75) | 3.04 (0.07) | 3.01 (0.13) |  |  | 1.30 (0.05) | 1.30 (0.06) | 1.24 (0.03) | 1.23 (0.03) | 44.27 (4.73) | 46.75 (6.88) |  | 59.87 (18.72) |  | 53.24 (11.72) |  | 1.28 (0.03) | 0.80 (0.02) | 0.80 (0.02) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 67.76 (25.25) | 67.52 (23.30) | 3.14 (-0.00) | 3.05 (0.01) |  |  | 1.35 (0.09) | 1.34 (0.11) |  |  |  |  |  |  |  | 67.20 (25.89) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 98.88 (56.61) | 99.53 (56.46) | 3.34 (0.28) | 3.21 (0.31) |  |  | 1.64 (0.29) | 1.62 (0.27) |  |  | 49.21 (7.32) | 50.00 (8.90) |  |  |  | 82.77 (42.46) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 277.36 (46.21) |  |
| encode/rmqr-numeric | 69.86 (25.69) | 70.65 (25.09) | 3.12 (0.24) | 3.10 (0.14) |  |  | 1.31 (0.05) | 1.29 (0.04) | 1.25 (0.04) | 1.24 (0.03) | 43.58 (-1.78) | 45.00 (5.32) |  |  |  | 50.80 (9.57) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 70.36 (25.79) | 75.22 (32.58) | 2.93 (0.04) | 3.17 (0.30) |  |  | 1.34 (0.09) | 1.34 (0.11) |  |  |  |  |  |  |  | 65.62 (26.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 101.10 (58.69) | 104.54 (62.02) | 3.41 (0.33) | 3.06 (0.15) |  |  | 1.69 (0.32) | 1.67 (0.29) |  |  | 50.03 (8.26) | 51.31 (9.36) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 71.87 (27.23) | 71.37 (24.98) | 3.13 (0.04) | 3.24 (0.21) |  |  | 1.32 (0.08) | 1.32 (0.08) | 1.25 (0.05) | 1.25 (0.04) | 44.69 (3.23) | 44.69 (4.12) |  |  |  | 50.63 (9.90) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 69.35 (26.66) | 71.44 (28.34) | 3.08 (0.26) | 3.22 (0.36) |  |  | 1.35 (0.11) | 1.36 (0.11) |  |  |  |  |  |  |  | 67.23 (26.66) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 102.67 (57.26) | 104.56 (60.17) | 3.14 (0.14) | 3.34 (0.37) |  |  | 1.98 (0.48) | 1.97 (0.46) |  |  | 52.45 (9.86) | 50.85 (7.90) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 73.92 (28.08) | 76.15 (28.24) | 3.39 (0.50) | 3.43 (0.34) |  |  | 1.36 (0.11) | 1.37 (0.12) | 1.29 (0.08) | 1.27 (0.07) | 45.07 (4.70) | 45.06 (2.60) |  |  |  | 55.18 (13.88) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 71.16 (27.57) | 74.60 (30.50) | 3.11 (0.09) | 3.25 (0.14) |  |  | 1.39 (0.12) | 1.39 (0.13) |  |  |  |  |  |  |  | 69.17 (29.22) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 106.23 (63.64) | 109.01 (65.70) | 3.52 (0.31) | 3.56 (0.47) |  |  | 2.93 (0.92) | 2.93 (0.92) |  |  | 51.07 (7.62) | 51.44 (8.98) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
