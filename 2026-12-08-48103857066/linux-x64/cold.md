5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 45.17 | 41.39 | 31.48 to 46.33 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 44.93 | 41.30 | 30.88 to 45.40 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 3.01 | 0.80 | 0.16 to 1.43 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.69 | -0.14 to 1.35 | |
| encode/qr-numeric | fast_qr-default | default | 0.79 | 0.17 | 0.13 to 0.21 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.16 | 0.13 to 0.20 | |
| encode/qr-numeric | zxingcpp-default | default | 1.24 | 0.16 | 0.11 to 0.22 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.16 | 0.11 to 0.21 | |
| encode/qr-numeric | zint-default | default | 1.21 | 0.10 | 0.06 to 0.15 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.10 | 0.04 to 0.14 | |
| encode/qr-numeric | zxingcpp-net | jit | 40.73 | 4.16 | -4.73 to 12.76 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 40.77 | 3.74 | -1.41 to 9.09 | |
| encode/qr-numeric | zxing-net | jit | 40.75 | 26.47 | 17.73 to 33.15 | |
| encode/qr-numeric | qrcoder | jit | 40.38 | 25.82 | 19.96 to 32.11 | |
| encode/qr-numeric | qrcodegenerator | jit | 36.89 | 26.14 | 15.96 to 32.23 | |
| encode/qr-numeric | codeglyphx | jit | 40.49 | 16.63 | 10.71 to 25.92 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.70 | 12.58 | 4.63 to 22.91 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.07 | 0.02 to 0.11 | |
| encode/qr-numeric | qrcode-default | default | 0.78 | 0.21 | 0.18 to 0.23 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.21 | 0.18 to 0.24 | |
| encode/qr-numeric | gozxing-default | default | 1.75 | 0.24 | 0.10 to 0.36 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.24 | 0.10 to 0.39 | |
| encode/qr-numeric | go-qrcode-default | default | 1.51 | 0.23 | 0.07 to 0.35 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.22 | 0.14 to 0.32 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 45.62 | 30.71 | 21.71 to 42.59 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 42.90 | 34.90 | 29.22 to 41.73 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 3.07 | 0.46 | -0.20 to 1.20 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.18 | 0.30 | -0.41 to 1.42 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.80 | 0.08 | 0.05 to 0.11 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.25 | 0.12 | 0.06 to 0.20 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/qr-numeric | zxing-net | jit | 40.38 | 18.20 | 10.72 to 25.35 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 39.83 | 51.51 | 43.70 to 57.52 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.80 | 7.99 | -2.93 to 14.81 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.21 | 0.02 | -0.02 to 0.05 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.02 | -0.03 to 0.05 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.72 | 0.03 | -0.08 to 0.13 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.74 | 0.03 | -0.10 to 0.16 | |
| decode-image/qr-numeric | featherqr-jit | jit | 42.24 | 60.28 | 50.23 to 66.23 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 43.32 | 60.30 | 54.15 to 69.04 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 3.36 | 0.22 | -0.21 to 0.95 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.98 | 0.88 | 0.21 to 1.50 | |
| decode-image/qr-numeric | rqrr-default | default | 0.85 | 4.23 | 4.15 to 4.29 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.86 | 3.07 | 2.98 to 3.11 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.43 | 0.27 | 0.21 to 0.33 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.43 | 0.26 | 0.20 to 0.31 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 42.84 | 8.12 | -0.90 to 16.46 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 45.99 | 5.19 | -1.81 to 14.67 | |
| decode-image/qr-numeric | zxing-net | jit | 39.40 | 35.07 | 29.56 to 42.43 | |
| decode-image/qr-numeric | codeglyphx | jit | 41.15 | 63.01 | 50.14 to 68.19 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 275.16 | 65.26 | 53.62 to 73.77 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 116.54 | 21.16 | 13.99 to 27.56 | |
| decode-image/qr-numeric | quirc-default | default | 1.38 | 0.75 | 0.70 to 0.79 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.39 | 0.56 | 0.53 to 0.60 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.73 | 1.14 | 1.06 to 1.31 | |
| decode-image/qr-numeric | gozxing-default | default | 1.73 | 0.35 | 0.22 to 0.47 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.77 | 0.32 | 0.22 to 0.42 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 44.20 | 43.39 | 34.38 to 49.86 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 47.46 | 41.44 | 32.15 to 48.57 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.07 | 0.64 | 0.07 to 1.43 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.13 | 0.77 | 0.05 to 1.53 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.79 | 0.19 | 0.16 to 0.23 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.18 | 0.14 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.25 | 0.20 | 0.16 to 0.24 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.19 | 0.13 to 0.25 | |
| encode/qr-alphanumeric | zint-default | default | 1.22 | 0.14 | 0.11 to 0.21 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.12 | 0.10 to 0.18 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 39.68 | 7.16 | 0.67 to 14.17 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 44.04 | 1.52 | -3.69 to 12.26 | |
| encode/qr-alphanumeric | zxing-net | jit | 40.16 | 27.35 | 19.17 to 30.67 | |
| encode/qr-alphanumeric | qrcoder | jit | 40.41 | 25.04 | 18.29 to 31.59 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 38.18 | 27.45 | 20.65 to 33.85 | |
| encode/qr-alphanumeric | codeglyphx | jit | 41.20 | 17.09 | 9.53 to 22.51 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.62 | 15.12 | 10.05 to 22.36 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.09 | 0.04 to 0.12 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.78 | 0.31 | 0.28 to 0.35 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.32 | 0.29 to 0.35 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.72 | 0.38 | 0.23 to 0.47 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.75 | 0.36 | 0.25 to 0.45 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.48 | 0.32 | 0.21 to 0.44 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.31 | 0.25 to 0.41 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 43.25 | 32.73 | 25.04 to 41.04 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 43.29 | 33.38 | 23.61 to 41.36 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.03 | 0.74 | -0.08 to 1.37 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.14 | 0.43 | -0.23 to 1.27 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.80 | 0.13 | 0.09 to 0.16 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.14 | 0.10 to 0.18 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.25 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.12 | 0.06 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 39.59 | 19.35 | 11.03 to 23.49 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 38.99 | 50.27 | 46.25 to 55.37 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.82 | 6.70 | 0.42 to 14.92 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.20 | 0.03 | -0.01 to 0.08 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.21 | 0.01 | -0.03 to 0.05 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.74 | 0.01 | -0.11 to 0.11 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.06 | -0.08 to 0.17 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 41.41 | 63.91 | 53.71 to 67.87 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 42.57 | 64.29 | 57.98 to 71.41 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.96 | 0.93 | 0.13 to 1.44 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.01 | 0.62 | -0.07 to 1.44 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.88 | 5.12 | 5.08 to 5.22 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 3.72 | 3.68 to 3.79 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.52 | 0.21 | 0.15 to 0.26 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.52 | 0.22 | 0.17 to 0.26 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 41.12 | 9.92 | 1.23 to 17.39 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 43.04 | 6.11 | -0.98 to 12.77 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 39.83 | 37.17 | 27.76 to 44.07 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 40.63 | 61.40 | 51.13 to 68.11 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 274.27 | 66.66 | 55.92 to 78.87 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.18 | 28.75 | 19.03 to 35.80 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.47 | 0.94 | 0.90 to 0.98 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.48 | 0.70 | 0.67 to 0.75 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.82 | 1.40 | 1.36 to 1.47 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.79 | 0.40 | 0.28 to 0.52 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.77 | 0.40 | 0.29 to 0.50 | |
| encode/qr-url | featherqr-jit | jit | 44.65 | 41.91 | 33.25 to 47.69 | |
| encode/qr-url | featherqr-jit-noavx | jit | 43.96 | 41.51 | 32.75 to 50.45 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.95 | 0.82 | 0.22 to 1.62 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.84 | 0.81 | -0.06 to 1.46 | |
| encode/qr-url | fast_qr-default | default | 0.78 | 0.20 | 0.18 to 0.23 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.20 | 0.17 to 0.23 | |
| encode/qr-url | zxingcpp-default | default | 1.23 | 0.26 | 0.23 to 0.29 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.25 | 0.21 to 0.30 | |
| encode/qr-url | zint-default | default | 1.20 | 0.18 | 0.15 to 0.21 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.20 | 0.19 | 0.15 to 0.23 | |
| encode/qr-url | zxingcpp-net | jit | 39.62 | 4.18 | -5.17 to 8.23 | |
| encode/qr-url | zxingcpp-net-own | jit | 40.00 | 3.84 | -4.90 to 10.77 | |
| encode/qr-url | zxing-net | jit | 39.13 | 28.99 | 20.51 to 36.54 | |
| encode/qr-url | qrcoder | jit | 40.13 | 28.10 | 18.99 to 33.50 | |
| encode/qr-url | qrcodegenerator | jit | 37.31 | 26.97 | 18.36 to 35.04 | |
| encode/qr-url | codeglyphx | jit | 40.26 | 19.02 | 13.52 to 27.16 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 108.38 | 17.00 | 11.36 to 23.41 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.11 | 0.07 to 0.14 | |
| encode/qr-url | qrcode-default | default | 0.78 | 0.42 | 0.40 to 0.46 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.41 | 0.39 to 0.44 | |
| encode/qr-url | gozxing-default | default | 1.71 | 0.51 | 0.40 to 0.59 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.52 | 0.41 to 0.62 | |
| encode/qr-url | go-qrcode-default | default | 1.46 | 0.52 | 0.40 to 0.62 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.46 | 0.54 | 0.45 to 0.64 | |
| decode-matrix/qr-url | featherqr-jit | jit | 41.70 | 34.71 | 27.31 to 42.89 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 42.36 | 33.83 | 29.18 to 39.01 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.90 | 0.55 | -0.07 to 1.10 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.92 | 0.56 | -0.12 to 1.35 | |
| decode-matrix/qr-url | rqrr-default | default | 0.79 | 0.23 | 0.20 to 0.29 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.22 | 0.19 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.25 | 0.11 | 0.07 to 0.16 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.12 | 0.08 to 0.16 | |
| decode-matrix/qr-url | zxing-net | jit | 39.58 | 23.37 | 15.19 to 28.74 | |
| decode-matrix/qr-url | codeglyphx | jit | 39.35 | 59.23 | 51.76 to 66.49 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.40 | 6.76 | 1.35 to 12.39 | |
| decode-matrix/qr-url | quirc-default | default | 1.20 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 1.19 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-url | gozxing-default | default | 1.72 | 0.05 | -0.06 to 0.15 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.06 | -0.06 to 0.15 | |
| decode-image/qr-url | featherqr-jit | jit | 41.63 | 62.86 | 54.14 to 71.78 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 41.99 | 69.66 | 61.72 to 72.79 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 3.09 | 0.52 | -0.21 to 1.19 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.17 | 0.55 | -0.09 to 1.28 | |
| decode-image/qr-url | rqrr-default | default | 0.90 | 5.66 | 5.61 to 5.71 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.89 | 4.19 | 4.16 to 4.22 | |
| decode-image/qr-url | zxingcpp-default | default | 1.55 | 0.22 | 0.18 to 0.27 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.56 | 0.23 | 0.20 to 0.28 | |
| decode-image/qr-url | zxingcpp-net | jit | 41.40 | 7.23 | 0.60 to 15.17 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 41.68 | 10.18 | -0.53 to 16.89 | |
| decode-image/qr-url | zxing-net | jit | 39.28 | 45.73 | 34.21 to 51.11 | |
| decode-image/qr-url | codeglyphx | jit | 40.64 | 69.74 | 61.26 to 77.71 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 272.26 | 67.24 | 59.07 to 75.73 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.98 | 25.78 | 17.95 to 34.79 | |
| decode-image/qr-url | quirc-default | default | 1.52 | 1.02 | 0.99 to 1.05 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.52 | 0.80 | 0.76 to 0.83 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.83 | 1.72 | 1.67 to 1.77 | |
| decode-image/qr-url | gozxing-default | default | 1.76 | 0.48 | 0.39 to 0.58 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.80 | 0.43 | 0.32 to 0.60 | |
| encode/qr-unicode | featherqr-jit | jit | 45.21 | 40.68 | 32.70 to 47.67 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 43.89 | 41.25 | 33.22 to 49.51 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.89 | 0.87 | 0.07 to 1.46 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.63 | -0.06 to 1.33 | |
| encode/qr-unicode | fast_qr-default | default | 0.79 | 0.22 | 0.19 to 0.25 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.22 | 0.20 to 0.24 | |
| encode/qr-unicode | zxingcpp-default | default | 1.23 | 0.34 | 0.29 to 0.37 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.34 | 0.29 to 0.37 | |
| encode/qr-unicode | zint-default | default | 1.20 | 0.24 | 0.21 to 0.27 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.20 | 0.24 | 0.22 to 0.27 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 38.74 | 27.72 | 25.10 to 34.31 | |
| encode/qr-unicode | qrcoder | jit | 39.35 | 24.51 | 18.88 to 30.17 | |
| encode/qr-unicode | qrcodegenerator | jit | 39.14 | 22.46 | 16.12 to 28.35 | |
| encode/qr-unicode | codeglyphx | jit | 40.06 | 22.35 | 15.50 to 24.90 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.18 | 37.80 | 31.07 to 46.66 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.15 | 0.11 to 0.19 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.69 | 0.73 | 0.62 to 0.81 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.74 | 0.62 to 0.84 | |
| encode/qr-unicode | go-qrcode-default | default | 1.49 | 0.79 | 0.70 to 0.92 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.88 | 0.78 to 0.98 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 46.68 | 28.81 | 23.18 to 41.69 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 42.74 | 34.08 | 25.39 to 43.20 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.90 | 0.60 | -0.04 to 1.21 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.85 | 0.68 | -0.05 to 1.20 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.79 | 0.38 | 0.35 to 0.42 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.39 | 0.36 to 0.42 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.25 | 0.11 | 0.06 to 0.16 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.12 | 0.07 to 0.15 | |
| decode-matrix/qr-unicode | zxing-net | jit | 39.60 | 20.67 | 12.30 to 27.93 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 38.51 | 48.59 | 45.05 to 56.45 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.92 | 31.77 | 21.74 to 36.75 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.21 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.03 | -0.01 to 0.06 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.75 | 0.05 | -0.03 to 0.15 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.09 | -0.01 to 0.18 | |
| decode-image/qr-unicode | featherqr-jit | jit | 41.48 | 64.28 | 56.11 to 69.60 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 42.30 | 63.97 | 56.70 to 67.16 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 3.05 | 0.62 | 0.01 to 1.36 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.00 | 0.63 | -0.06 to 1.18 | |
| decode-image/qr-unicode | rqrr-default | default | 0.90 | 6.20 | 6.16 to 6.28 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.91 | 4.67 | 4.63 to 4.72 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.57 | 0.28 | 0.23 to 0.31 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.59 | 0.28 | 0.24 to 0.34 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 40.72 | 8.37 | 5.53 to 14.95 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 40.54 | 9.10 | 6.27 to 17.10 | |
| decode-image/qr-unicode | zxing-net | jit | 43.18 | 37.43 | 29.87 to 47.08 | |
| decode-image/qr-unicode | codeglyphx | jit | 40.64 | 60.88 | 53.58 to 67.39 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 272.55 | 77.18 | 59.81 to 86.38 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.93 | 49.57 | 38.21 to 60.72 | |
| decode-image/qr-unicode | quirc-default | default | 1.57 | 1.11 | 1.07 to 1.15 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.58 | 0.86 | 0.81 to 0.89 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.90 | 2.04 | 1.98 to 2.10 | |
| decode-image/qr-unicode | gozxing-default | default | 1.80 | 0.57 | 0.44 to 0.70 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.75 | 0.61 | 0.48 to 0.71 | |
| encode/qr-wifi | featherqr-jit | jit | 44.66 | 43.04 | 36.26 to 49.54 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 44.63 | 41.33 | 31.03 to 45.28 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.73 | 1.07 | 0.31 to 1.53 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.82 | 0.87 | 0.12 to 1.40 | |
| encode/qr-wifi | fast_qr-default | default | 0.79 | 0.20 | 0.17 to 0.23 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.20 | 0.17 to 0.23 | |
| encode/qr-wifi | zxingcpp-default | default | 1.24 | 0.25 | 0.21 to 0.30 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.26 | 0.23 to 0.30 | |
| encode/qr-wifi | zint-default | default | 1.21 | 0.19 | 0.14 to 0.21 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.20 | 0.20 | 0.16 to 0.24 | |
| encode/qr-wifi | zxingcpp-net | jit | 40.10 | 4.18 | -5.52 to 6.83 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 39.71 | 4.50 | -3.35 to 13.20 | |
| encode/qr-wifi | zxing-net | jit | 39.17 | 29.50 | 25.27 to 35.47 | |
| encode/qr-wifi | qrcoder | jit | 40.16 | 25.09 | 17.69 to 31.94 | |
| encode/qr-wifi | qrcodegenerator | jit | 37.90 | 27.33 | 20.72 to 36.42 | |
| encode/qr-wifi | codeglyphx | jit | 40.48 | 19.99 | 12.83 to 26.73 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.91 | 16.76 | 9.83 to 24.09 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.12 | 0.08 to 0.17 | |
| encode/qr-wifi | qrcode-default | default | 0.78 | 0.44 | 0.41 to 0.46 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.42 | 0.40 to 0.45 | |
| encode/qr-wifi | gozxing-default | default | 1.74 | 0.52 | 0.43 to 0.66 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.54 | 0.40 to 0.64 | |
| encode/qr-wifi | go-qrcode-default | default | 1.47 | 0.57 | 0.44 to 0.68 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.54 | 0.46 to 0.66 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 42.86 | 35.20 | 25.77 to 41.88 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 42.68 | 35.26 | 25.44 to 40.82 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.89 | 0.64 | 0.04 to 1.23 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.07 | 0.62 | -0.02 to 1.55 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.79 | 0.23 | 0.20 to 0.27 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.24 | 0.21 to 0.27 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.25 | 0.12 | 0.07 to 0.16 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.12 | 0.08 to 0.16 | |
| decode-matrix/qr-wifi | zxing-net | jit | 40.45 | 23.62 | 13.59 to 30.54 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 44.09 | 47.40 | 37.50 to 54.80 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.69 | 11.44 | 1.04 to 18.96 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.21 | 0.03 | -0.02 to 0.07 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.21 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.74 | 0.05 | -0.07 to 0.15 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.75 | 0.05 | -0.06 to 0.13 | |
| decode-image/qr-wifi | featherqr-jit | jit | 44.31 | 65.19 | 54.56 to 72.01 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 42.81 | 65.55 | 56.98 to 72.38 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 3.08 | 0.69 | 0.02 to 1.11 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.10 | 0.72 | -0.04 to 1.42 | |
| decode-image/qr-wifi | rqrr-default | default | 0.89 | 5.69 | 5.64 to 5.76 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 4.17 | 4.13 to 4.25 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.55 | 0.24 | 0.19 to 0.28 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.55 | 0.25 | 0.21 to 0.29 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 42.91 | 6.85 | -0.82 to 10.72 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 44.12 | 6.89 | -0.98 to 14.57 | |
| decode-image/qr-wifi | zxing-net | jit | 40.92 | 43.04 | 33.47 to 49.17 | |
| decode-image/qr-wifi | codeglyphx | jit | 40.08 | 59.97 | 50.52 to 65.58 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 274.59 | 75.71 | 58.88 to 84.15 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 117.17 | 26.10 | 16.43 to 34.17 | |
| decode-image/qr-wifi | quirc-default | default | 1.51 | 1.03 | 0.97 to 1.11 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.53 | 0.77 | 0.73 to 0.83 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.86 | 1.71 | 1.61 to 1.82 | |
| decode-image/qr-wifi | gozxing-default | default | 1.80 | 0.46 | 0.36 to 0.61 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.77 | 0.51 | 0.38 to 0.61 | |
| encode/microqr-numeric | featherqr-jit | jit | 45.23 | 21.03 | 12.32 to 25.54 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 44.98 | 19.22 | 16.22 to 23.58 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.97 | 0.20 | -0.59 to 0.82 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.17 | -0.46 to 0.82 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.26 | 0.05 | 0.01 to 0.10 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.06 | 0.03 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 1.21 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.01 | -0.02 to 0.07 | |
| encode/microqr-numeric | zxingcpp-net | jit | 40.06 | 3.09 | -5.47 to 9.93 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 40.92 | 4.08 | -3.91 to 12.63 | |
| encode/microqr-numeric | qrcoder | jit | 39.81 | 23.60 | 20.06 to 28.81 | |
| encode/microqr-numeric | codeglyphx | jit | 40.94 | 8.63 | -1.12 to 16.82 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.01 | -0.03 to 0.05 | |
| encode/microqr-numeric | qrcode-default | default | 0.78 | 0.02 | -0.01 to 0.04 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 41.90 | 25.22 | 16.02 to 30.07 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 43.29 | 24.65 | 16.04 to 32.82 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.96 | 0.03 | -0.51 to 0.72 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.04 | 0.16 | -0.55 to 1.00 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.24 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.08 | 0.06 to 0.14 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 39.59 | 29.18 | 19.45 to 35.58 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 41.89 | 52.02 | 45.63 to 59.16 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 45.85 | 49.79 | 41.50 to 56.18 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.86 | 0.27 | -0.48 to 0.78 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.86 | 0.21 | -0.33 to 0.96 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.32 | 0.28 | 0.22 to 0.31 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.31 | 0.27 | 0.23 to 0.30 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 41.56 | 8.17 | -0.61 to 15.64 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 41.65 | 7.39 | -1.28 to 15.05 | |
| decode-image/microqr-numeric | codeglyphx | jit | 39.94 | 41.12 | 33.37 to 47.68 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 227.71 | 45.52 | 35.94 to 54.94 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 44.69 | 21.67 | 11.62 to 29.83 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 44.91 | 20.09 | 10.84 to 25.91 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.06 | 0.14 | -0.55 to 0.72 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.91 | 0.17 | -0.39 to 0.94 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.23 | 0.07 | 0.01 to 0.11 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.06 | 0.01 to 0.10 | |
| encode/microqr-alphanumeric | zint-default | default | 1.20 | 0.04 | 0.00 to 0.08 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 39.21 | 4.98 | -2.36 to 13.26 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 40.07 | 3.78 | -4.27 to 9.85 | |
| encode/microqr-alphanumeric | qrcoder | jit | 39.60 | 23.71 | 17.56 to 26.17 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 41.74 | 7.11 | -1.31 to 10.85 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.01 | -0.02 to 0.05 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 42.11 | 24.80 | 17.85 to 32.77 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 44.36 | 23.17 | 14.55 to 31.44 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.01 | 0.04 | -0.41 to 0.83 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | -0.14 | -0.58 to 0.67 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.23 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 39.57 | 27.45 | 18.35 to 35.98 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 42.60 | 51.84 | 42.71 to 58.81 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.92 | 51.67 | 43.96 to 57.68 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.05 | 0.03 | -0.57 to 0.82 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.93 | 0.63 | -0.46 to 1.13 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.33 | 0.28 | 0.24 to 0.33 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.33 | 0.28 | 0.25 to 0.31 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 42.40 | 7.80 | 0.38 to 16.20 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 42.01 | 8.39 | -0.43 to 16.14 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 39.00 | 44.27 | 40.33 to 50.67 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 227.96 | 46.92 | 40.19 to 55.30 | |
| encode/microqr-byte | featherqr-jit | jit | 44.11 | 21.43 | 15.96 to 30.06 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 44.52 | 19.24 | 11.60 to 27.69 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.93 | 0.10 | -0.48 to 0.81 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.98 | 0.20 | -0.49 to 0.87 | |
| encode/microqr-byte | zxingcpp-default | default | 1.25 | 0.07 | 0.03 to 0.10 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.06 | 0.03 to 0.11 | |
| encode/microqr-byte | zint-default | default | 1.20 | 0.04 | 0.01 to 0.07 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.21 | 0.03 | -0.00 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 40.54 | 3.60 | -4.99 to 12.23 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 39.32 | 3.51 | -4.57 to 5.65 | |
| encode/microqr-byte | qrcoder | jit | 39.26 | 28.11 | 20.87 to 34.79 | |
| encode/microqr-byte | codeglyphx | jit | 41.27 | 10.46 | 2.09 to 19.82 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.01 | -0.02 to 0.06 | |
| encode/microqr-byte | qrcode-default | default | 0.78 | 0.02 | -0.00 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 42.14 | 24.98 | 15.88 to 31.65 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 43.11 | 27.35 | 15.43 to 33.46 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.96 | 0.21 | -0.40 to 0.70 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.88 | 0.06 | -0.53 to 0.80 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.24 | 0.11 | 0.07 to 0.14 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.10 | 0.06 to 0.14 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 39.10 | 28.11 | 21.40 to 33.90 | |
| decode-image/microqr-byte | featherqr-jit | jit | 42.53 | 53.07 | 42.06 to 59.48 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 42.51 | 51.62 | 48.27 to 59.80 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 3.13 | 0.04 | -0.64 to 0.79 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.11 | -0.03 | -0.54 to 0.76 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.34 | 0.29 | 0.26 to 0.31 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.35 | 0.28 | 0.24 to 0.31 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 41.39 | 8.14 | 0.60 to 16.18 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 41.57 | 7.92 | -2.00 to 13.89 | |
| decode-image/microqr-byte | codeglyphx | jit | 39.92 | 42.43 | 35.11 to 49.77 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 229.37 | 46.55 | 37.67 to 57.49 | |
| encode/rmqr-numeric | featherqr-jit | jit | 44.51 | 25.10 | 15.96 to 34.66 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 44.72 | 24.33 | 16.12 to 32.55 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.84 | 0.38 | -0.42 to 0.83 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.93 | 0.16 | -0.49 to 0.85 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.23 | 0.07 | 0.02 to 0.10 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.05 | 0.01 to 0.09 | |
| encode/rmqr-numeric | zint-default | default | 1.19 | 0.04 | 0.01 to 0.08 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.04 | 0.00 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 39.88 | 4.14 | -3.50 to 13.60 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 39.47 | 4.58 | -0.92 to 12.77 | |
| encode/rmqr-numeric | codeglyphx | jit | 40.80 | 9.46 | 1.70 to 17.25 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 41.56 | 27.06 | 21.58 to 34.49 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 42.99 | 28.32 | 20.55 to 35.60 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.97 | 0.13 | -0.45 to 0.77 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.11 | -0.49 to 0.75 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.25 | 0.10 | 0.05 to 0.14 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.11 | 0.07 to 0.13 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 39.68 | 25.51 | 19.86 to 31.50 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 42.73 | 52.21 | 47.77 to 61.20 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 43.19 | 56.31 | 49.64 to 64.78 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.10 | -0.14 | -0.58 to 0.73 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.09 | -0.60 to 0.76 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.37 | 0.30 | 0.25 to 0.35 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.37 | 0.30 | 0.25 to 0.34 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 42.60 | 6.46 | -0.52 to 10.39 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 43.12 | 6.44 | -0.60 to 16.75 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 44.10 | 26.30 | 23.31 to 34.53 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 44.84 | 26.50 | 20.01 to 32.01 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.85 | 0.30 | -0.24 to 0.90 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.98 | 0.30 | -0.44 to 1.01 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.24 | 0.08 | 0.03 to 0.12 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.07 | 0.03 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.21 | 0.04 | 0.01 to 0.09 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.04 | -0.01 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 39.93 | 4.31 | -0.97 to 9.09 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 39.94 | 4.18 | -2.50 to 6.61 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 44.19 | 6.36 | -0.22 to 16.19 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 42.95 | 27.00 | 22.02 to 34.59 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.95 | 29.67 | 22.15 to 36.69 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.13 | -0.02 | -0.52 to 0.59 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.79 | 0.22 | -0.50 to 0.86 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.25 | 0.10 | 0.04 to 0.14 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 40.10 | 26.53 | 16.89 to 31.86 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 42.98 | 55.49 | 46.97 to 61.45 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.62 | 60.38 | 49.68 to 67.37 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.11 | 0.09 | -0.70 to 0.67 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.23 | 0.11 | -0.58 to 0.75 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.49 | 0.48 | 0.42 to 0.53 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.49 | 0.47 | 0.42 to 0.51 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 42.10 | 8.49 | 3.10 to 16.91 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 42.35 | 8.73 | 0.75 to 16.90 | |
| encode/rmqr-byte | featherqr-jit | jit | 45.17 | 27.18 | 19.43 to 32.39 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 45.72 | 27.50 | 18.61 to 33.71 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 3.12 | 0.19 | -0.52 to 1.03 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.51 | -0.42 to 1.02 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.24 | 0.14 | 0.10 to 0.19 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.13 | 0.09 to 0.16 | |
| encode/rmqr-byte | zint-default | default | 1.21 | 0.07 | 0.03 to 0.11 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.21 | 0.08 | 0.04 to 0.11 | |
| encode/rmqr-byte | zxingcpp-net | jit | 40.29 | 4.32 | -4.51 to 9.94 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 40.33 | 3.75 | -2.11 to 5.84 | |
| encode/rmqr-byte | codeglyphx | jit | 40.85 | 15.12 | 11.47 to 18.64 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 44.49 | 26.78 | 18.62 to 34.12 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 42.99 | 32.15 | 27.48 to 39.90 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.99 | 0.49 | -0.13 to 1.25 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.89 | 0.29 | -0.43 to 0.83 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.27 | 0.14 | 0.09 to 0.19 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.14 | 0.10 to 0.19 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 42.37 | 26.96 | 18.29 to 32.81 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 43.52 | 56.58 | 48.29 to 62.91 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 43.58 | 61.05 | 55.21 to 69.26 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 3.35 | 0.38 | -0.36 to 1.11 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.31 | 0.29 | -0.45 to 1.17 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.98 | 0.96 | 0.89 to 1.12 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.99 | 0.92 | 0.88 to 0.99 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 42.44 | 8.43 | 1.61 to 17.06 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 42.52 | 9.42 | 0.01 to 17.34 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 86.56 (41.39) | 86.23 (41.30) | 3.81 (0.80) | 3.62 (0.69) | 0.96 (0.17) | 0.96 (0.16) | 1.41 (0.16) | 1.40 (0.16) | 1.31 (0.10) | 1.32 (0.10) | 44.89 (4.16) | 44.51 (3.74) | 67.22 (26.47) | 66.20 (25.82) | 63.03 (26.14) | 57.12 (16.63) | 124.28 (12.58) | 1.34 (0.07) | 0.99 (0.21) | 1.00 (0.21) | 1.99 (0.24) | 1.97 (0.24) | 1.74 (0.23) | 1.70 (0.22) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 76.33 (30.71) | 77.80 (34.90) | 3.54 (0.46) | 3.48 (0.30) |  |  | 1.37 (0.12) | 1.35 (0.11) |  |  |  |  | 58.58 (18.20) |  |  | 91.34 (51.51) | 120.79 (7.99) |  |  |  | 1.75 (0.03) | 1.77 (0.03) |  |  | 0.88 (0.08) | 0.87 (0.09) | 1.23 (0.02) | 1.21 (0.02) |  |  |
| decode-image/qr-numeric | 102.52 (60.28) | 103.62 (60.30) | 3.58 (0.22) | 3.86 (0.88) |  |  | 1.70 (0.27) | 1.70 (0.26) |  |  | 50.96 (8.12) | 51.18 (5.19) | 74.46 (35.07) |  |  | 104.16 (63.01) | 137.70 (21.16) |  |  |  | 2.08 (0.35) | 2.09 (0.32) |  |  | 5.08 (4.23) | 3.93 (3.07) | 2.13 (0.75) | 1.95 (0.56) | 340.42 (65.26) | 3.87 (1.14) |
| encode/qr-alphanumeric | 87.59 (43.39) | 88.90 (41.44) | 3.71 (0.64) | 3.90 (0.77) | 0.98 (0.19) | 0.97 (0.18) | 1.45 (0.20) | 1.45 (0.19) | 1.35 (0.14) | 1.35 (0.12) | 46.84 (7.16) | 45.56 (1.52) | 67.50 (27.35) | 65.45 (25.04) | 65.63 (27.45) | 58.29 (17.09) | 125.73 (15.12) | 1.36 (0.09) | 1.09 (0.31) | 1.10 (0.32) | 2.10 (0.38) | 2.11 (0.36) | 1.81 (0.32) | 1.79 (0.31) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 75.98 (32.73) | 76.67 (33.38) | 3.77 (0.74) | 3.57 (0.43) |  |  | 1.36 (0.11) | 1.36 (0.12) |  |  |  |  | 58.94 (19.35) |  |  | 89.27 (50.27) | 120.52 (6.70) |  |  |  | 1.75 (0.01) | 1.77 (0.06) |  |  | 0.93 (0.13) | 0.93 (0.14) | 1.23 (0.03) | 1.22 (0.01) |  |  |
| decode-image/qr-alphanumeric | 105.32 (63.91) | 106.85 (64.29) | 3.89 (0.93) | 3.63 (0.62) |  |  | 1.73 (0.21) | 1.74 (0.22) |  |  | 51.05 (9.92) | 49.15 (6.11) | 77.00 (37.17) |  |  | 102.03 (61.40) | 143.93 (28.75) |  |  |  | 2.19 (0.40) | 2.16 (0.40) |  |  | 6.00 (5.12) | 4.60 (3.72) | 2.41 (0.94) | 2.18 (0.70) | 340.93 (66.66) | 4.22 (1.40) |
| encode/qr-url | 86.55 (41.91) | 85.48 (41.51) | 3.77 (0.82) | 3.65 (0.81) | 0.99 (0.20) | 0.98 (0.20) | 1.49 (0.26) | 1.48 (0.25) | 1.38 (0.18) | 1.39 (0.19) | 43.79 (4.18) | 43.83 (3.84) | 68.12 (28.99) | 68.24 (28.10) | 64.28 (26.97) | 59.29 (19.02) | 125.38 (17.00) | 1.37 (0.11) | 1.20 (0.42) | 1.20 (0.41) | 2.22 (0.51) | 2.25 (0.52) | 1.97 (0.52) | 2.00 (0.54) |  |  |  |  |  |  |
| decode-matrix/qr-url | 76.41 (34.71) | 76.19 (33.83) | 3.46 (0.55) | 3.48 (0.56) |  |  | 1.36 (0.11) | 1.36 (0.12) |  |  |  |  | 62.96 (23.37) |  |  | 98.57 (59.23) | 119.16 (6.76) |  |  |  | 1.77 (0.05) | 1.79 (0.06) |  |  | 1.02 (0.23) | 1.01 (0.22) | 1.22 (0.02) | 1.22 (0.02) |  |  |
| decode-image/qr-url | 104.49 (62.86) | 111.65 (69.66) | 3.62 (0.52) | 3.72 (0.55) |  |  | 1.78 (0.22) | 1.79 (0.23) |  |  | 48.63 (7.23) | 51.86 (10.18) | 85.01 (45.73) |  |  | 110.38 (69.74) | 141.76 (25.78) |  |  |  | 2.24 (0.48) | 2.23 (0.43) |  |  | 6.55 (5.66) | 5.07 (4.19) | 2.54 (1.02) | 2.32 (0.80) | 339.50 (67.24) | 4.55 (1.72) |
| encode/qr-unicode | 85.89 (40.68) | 85.14 (41.25) | 3.76 (0.87) | 3.50 (0.63) | 1.01 (0.22) | 1.00 (0.22) | 1.57 (0.34) | 1.57 (0.34) | 1.44 (0.24) | 1.44 (0.24) | rejected | rejected | 66.46 (27.72) | 63.86 (24.51) | 61.60 (22.46) | 62.41 (22.35) | 148.97 (37.80) | 1.40 (0.15) | rejected | rejected | 2.42 (0.73) | 2.46 (0.74) | 2.28 (0.79) | 2.36 (0.88) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 75.49 (28.81) | 76.82 (34.08) | 3.49 (0.60) | 3.52 (0.68) |  |  | 1.36 (0.11) | 1.36 (0.12) |  |  |  |  | 60.27 (20.67) |  |  | 87.11 (48.59) | 142.69 (31.77) |  |  |  | 1.80 (0.05) | 1.83 (0.09) |  |  | 1.17 (0.38) | 1.17 (0.39) | 1.23 (0.02) | 1.22 (0.03) |  |  |
| decode-image/qr-unicode | 105.76 (64.28) | 106.27 (63.97) | 3.68 (0.62) | 3.62 (0.63) |  |  | 1.86 (0.28) | 1.87 (0.28) |  |  | 49.09 (8.37) | 49.64 (9.10) | 80.61 (37.43) |  |  | 101.51 (60.88) | 165.50 (49.57) |  |  |  | 2.36 (0.57) | 2.36 (0.61) |  |  | 7.10 (6.20) | 5.57 (4.67) | 2.67 (1.11) | 2.43 (0.86) | 349.73 (77.18) | 4.94 (2.04) |
| encode/qr-wifi | 87.70 (43.04) | 85.96 (41.33) | 3.81 (1.07) | 3.68 (0.87) | 0.99 (0.20) | 0.99 (0.20) | 1.49 (0.25) | 1.49 (0.26) | 1.39 (0.19) | 1.40 (0.20) | 44.28 (4.18) | 44.21 (4.50) | 68.67 (29.50) | 65.24 (25.09) | 65.23 (27.33) | 60.48 (19.99) | 126.67 (16.76) | 1.38 (0.12) | 1.22 (0.44) | 1.20 (0.42) | 2.26 (0.52) | 2.27 (0.54) | 2.04 (0.57) | 2.02 (0.54) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 78.05 (35.20) | 77.94 (35.26) | 3.54 (0.64) | 3.69 (0.62) |  |  | 1.37 (0.12) | 1.36 (0.12) |  |  |  |  | 64.07 (23.62) |  |  | 91.49 (47.40) | 126.13 (11.44) |  |  |  | 1.79 (0.05) | 1.80 (0.05) |  |  | 1.02 (0.23) | 1.02 (0.24) | 1.24 (0.03) | 1.23 (0.02) |  |  |
| decode-image/qr-wifi | 109.51 (65.19) | 108.36 (65.55) | 3.76 (0.69) | 3.82 (0.72) |  |  | 1.79 (0.24) | 1.80 (0.25) |  |  | 49.76 (6.85) | 51.01 (6.89) | 83.96 (43.04) |  |  | 100.04 (59.97) | 143.27 (26.10) |  |  |  | 2.26 (0.46) | 2.28 (0.51) |  |  | 6.58 (5.69) | 5.05 (4.17) | 2.54 (1.03) | 2.30 (0.77) | 350.30 (75.71) | 4.56 (1.71) |
| encode/microqr-numeric | 66.26 (21.03) | 64.20 (19.22) | 3.18 (0.20) | 3.06 (0.17) |  |  | 1.30 (0.05) | 1.29 (0.06) | 1.24 (0.03) | 1.24 (0.01) | 43.15 (3.09) | 45.00 (4.08) |  | 63.41 (23.60) |  | 49.57 (8.63) |  | 1.28 (0.01) | 0.79 (0.02) | 0.80 (0.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 67.12 (25.22) | 67.94 (24.65) | 2.99 (0.03) | 3.20 (0.16) |  |  | 1.35 (0.11) | 1.33 (0.08) |  |  |  |  |  |  |  | 68.77 (29.18) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 93.91 (52.02) | 95.65 (49.79) | 3.13 (0.27) | 3.07 (0.21) |  |  | 1.59 (0.28) | 1.58 (0.27) |  |  | 49.73 (8.17) | 49.04 (7.39) |  |  |  | 81.06 (41.12) |  |  |  |  |  |  |  |  |  |  |  |  | 273.23 (45.52) |  |
| encode/microqr-alphanumeric | 66.37 (21.67) | 65.00 (20.09) | 3.21 (0.14) | 3.07 (0.17) |  |  | 1.30 (0.07) | 1.29 (0.06) | 1.24 (0.04) | 1.24 (0.03) | 44.20 (4.98) | 43.85 (3.78) |  | 63.31 (23.71) |  | 48.84 (7.11) |  | 1.27 (0.01) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 66.91 (24.80) | 67.52 (23.17) | 3.05 (0.04) | 2.93 (-0.14) |  |  | 1.34 (0.11) | 1.34 (0.11) |  |  |  |  |  |  |  | 67.01 (27.45) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 94.44 (51.84) | 93.59 (51.67) | 3.08 (0.03) | 3.57 (0.63) |  |  | 1.62 (0.28) | 1.61 (0.28) |  |  | 50.20 (7.80) | 50.40 (8.39) |  |  |  | 83.27 (44.27) |  |  |  |  |  |  |  |  |  |  |  |  | 274.88 (46.92) |  |
| encode/microqr-byte | 65.55 (21.43) | 63.75 (19.24) | 3.03 (0.10) | 3.17 (0.20) |  |  | 1.31 (0.07) | 1.30 (0.06) | 1.24 (0.04) | 1.24 (0.03) | 44.14 (3.60) | 42.83 (3.51) |  | 67.37 (28.11) |  | 51.72 (10.46) |  | 1.27 (0.01) | 0.79 (0.02) | 0.80 (0.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 67.12 (24.98) | 70.46 (27.35) | 3.17 (0.21) | 2.94 (0.06) |  |  | 1.34 (0.11) | 1.34 (0.10) |  |  |  |  |  |  |  | 67.21 (28.11) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 95.60 (53.07) | 94.13 (51.62) | 3.17 (0.04) | 3.08 (-0.03) |  |  | 1.63 (0.29) | 1.62 (0.28) |  |  | 49.54 (8.14) | 49.49 (7.92) |  |  |  | 82.35 (42.43) |  |  |  |  |  |  |  |  |  |  |  |  | 275.92 (46.55) |  |
| encode/rmqr-numeric | 69.61 (25.10) | 69.05 (24.33) | 3.22 (0.38) | 3.10 (0.16) |  |  | 1.29 (0.07) | 1.28 (0.05) | 1.23 (0.04) | 1.23 (0.04) | 44.02 (4.14) | 44.05 (4.58) |  |  |  | 50.26 (9.46) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 68.62 (27.06) | 71.31 (28.32) | 3.10 (0.13) | 3.00 (0.11) |  |  | 1.35 (0.10) | 1.34 (0.11) |  |  |  |  |  |  |  | 65.19 (25.51) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 94.94 (52.21) | 99.51 (56.31) | 2.95 (-0.14) | 3.17 (0.09) |  |  | 1.67 (0.30) | 1.67 (0.30) |  |  | 49.07 (6.46) | 49.56 (6.44) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 70.40 (26.30) | 71.34 (26.50) | 3.15 (0.30) | 3.29 (0.30) |  |  | 1.32 (0.08) | 1.31 (0.07) | 1.25 (0.04) | 1.24 (0.04) | 44.23 (4.31) | 44.12 (4.18) |  |  |  | 50.55 (6.36) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 69.95 (27.00) | 73.62 (29.67) | 3.11 (-0.02) | 3.01 (0.22) |  |  | 1.35 (0.10) | 1.34 (0.11) |  |  |  |  |  |  |  | 66.63 (26.53) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 98.47 (55.49) | 104.00 (60.38) | 3.20 (0.09) | 3.35 (0.11) |  |  | 1.97 (0.48) | 1.95 (0.47) |  |  | 50.58 (8.49) | 51.08 (8.73) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 72.36 (27.18) | 73.22 (27.50) | 3.31 (0.19) | 3.46 (0.51) |  |  | 1.38 (0.14) | 1.37 (0.13) | 1.28 (0.07) | 1.29 (0.08) | 44.62 (4.32) | 44.08 (3.75) |  |  |  | 55.97 (15.12) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 71.27 (26.78) | 75.14 (32.15) | 3.49 (0.49) | 3.17 (0.29) |  |  | 1.41 (0.14) | 1.40 (0.14) |  |  |  |  |  |  |  | 69.33 (26.96) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 100.09 (56.58) | 104.63 (61.05) | 3.73 (0.38) | 3.60 (0.29) |  |  | 2.94 (0.96) | 2.91 (0.92) |  |  | 50.86 (8.43) | 51.95 (9.42) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
