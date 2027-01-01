5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 43.62 | 42.50 | 35.68 to 46.55 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 45.34 | 43.08 | 31.70 to 49.72 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 3.12 | 0.56 | 0.04 to 1.22 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.53 | -0.12 to 1.27 | |
| encode/qr-numeric | fast_qr-default | default | 0.79 | 0.15 | 0.11 to 0.21 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.17 | 0.14 to 0.20 | |
| encode/qr-numeric | zxingcpp-default | default | 1.24 | 0.15 | 0.09 to 0.23 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.15 | 0.09 to 0.21 | |
| encode/qr-numeric | zint-default | default | 1.23 | 0.10 | 0.06 to 0.16 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.24 | 0.12 | 0.01 to 0.20 | |
| encode/qr-numeric | zxingcpp-net | jit | 40.14 | 4.03 | -4.96 to 10.24 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 42.05 | 2.82 | -6.08 to 12.89 | |
| encode/qr-numeric | zxing-net | jit | 39.38 | 29.09 | 22.99 to 35.88 | |
| encode/qr-numeric | qrcoder | jit | 39.86 | 19.35 | 9.73 to 27.21 | |
| encode/qr-numeric | qrcodegenerator | jit | 40.96 | 22.97 | 15.41 to 32.18 | |
| encode/qr-numeric | codeglyphx | jit | 47.89 | 8.87 | 5.84 to 24.18 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.60 | 11.03 | 3.74 to 22.18 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.06 | 0.02 to 0.10 | |
| encode/qr-numeric | qrcode-default | default | 0.78 | 0.21 | 0.19 to 0.24 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.20 | 0.17 to 0.23 | |
| encode/qr-numeric | gozxing-default | default | 1.75 | 0.23 | 0.14 to 0.35 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.76 | 0.23 | 0.09 to 0.35 | |
| encode/qr-numeric | go-qrcode-default | default | 1.53 | 0.31 | 0.10 to 0.49 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.56 | 0.23 | 0.10 to 0.46 | |
| encode/qr-numeric | go-qr-default | default | 1.84 | 0.09 | -0.03 to 0.22 | |
| encode/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.78 | 0.13 | 0.06 to 0.23 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 41.58 | 34.79 | 31.20 to 42.11 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 42.38 | 34.49 | 23.26 to 40.36 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.84 | 0.63 | -0.05 to 1.05 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.91 | 0.53 | -0.01 to 1.08 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.78 | 0.10 | 0.05 to 0.17 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.08 | 0.05 to 0.11 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.23 | 0.11 | 0.07 to 0.16 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.10 | 0.06 to 0.15 | |
| decode-matrix/qr-numeric | zxing-net | jit | 39.30 | 17.40 | 10.52 to 25.21 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 39.02 | 51.01 | 41.72 to 57.82 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 113.38 | 9.36 | -0.36 to 20.95 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.20 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.19 | 0.02 | -0.03 to 0.06 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.73 | 0.06 | -0.08 to 0.22 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.03 | -0.09 to 0.14 | |
| decode-image/qr-numeric | featherqr-jit | jit | 42.36 | 61.78 | 51.31 to 66.29 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 45.44 | 60.21 | 51.88 to 70.12 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 3.03 | 0.70 | 0.03 to 1.41 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.02 | 0.66 | -0.10 to 1.35 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 41.41 | 63.22 | 55.91 to 68.46 | |
| decode-image/qr-numeric | rqrr-default | default | 0.84 | 4.21 | 4.19 to 4.24 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.84 | 3.05 | 3.01 to 3.08 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.41 | 0.24 | 0.20 to 0.29 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.43 | 0.24 | 0.20 to 0.29 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 41.40 | 7.96 | 0.18 to 12.22 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 41.46 | 8.07 | -0.98 to 17.14 | |
| decode-image/qr-numeric | zxing-net | jit | 39.65 | 33.30 | 25.98 to 42.11 | |
| decode-image/qr-numeric | codeglyphx | jit | 39.59 | 61.63 | 58.04 to 68.84 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 276.75 | 59.40 | 45.51 to 66.38 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 117.10 | 22.56 | 16.74 to 33.50 | |
| decode-image/qr-numeric | quirc-default | default | 1.39 | 0.72 | 0.68 to 0.76 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.39 | 0.54 | 0.50 to 0.58 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.77 | 1.16 | 1.05 to 1.47 | |
| decode-image/qr-numeric | gozxing-default | default | 1.81 | 0.31 | 0.19 to 0.45 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.79 | 0.36 | 0.20 to 0.55 | |
| decode-image/qr-numeric | go-qr-default | default | 1.86 | 0.12 | 0.04 to 0.22 | |
| decode-image/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.81 | 0.15 | 0.05 to 0.26 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 43.28 | 43.65 | 39.37 to 51.07 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 44.42 | 44.95 | 38.44 to 51.41 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.91 | 0.76 | -0.04 to 1.11 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.69 | 0.02 to 1.24 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.78 | 0.20 | 0.14 to 0.29 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.17 | 0.14 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.25 | 0.22 | 0.16 to 0.27 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.20 | 0.16 to 0.24 | |
| encode/qr-alphanumeric | zint-default | default | 1.21 | 0.16 | 0.10 to 0.20 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.20 | 0.16 | 0.12 to 0.20 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 39.73 | 4.67 | -4.87 to 12.58 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 39.46 | 5.69 | 1.27 to 14.01 | |
| encode/qr-alphanumeric | zxing-net | jit | 40.22 | 27.68 | 18.34 to 35.63 | |
| encode/qr-alphanumeric | qrcoder | jit | 44.94 | 12.77 | 7.09 to 21.71 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 41.03 | 23.71 | 17.73 to 35.13 | |
| encode/qr-alphanumeric | codeglyphx | jit | 40.96 | 15.93 | 7.27 to 22.31 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.27 | 15.78 | 5.11 to 25.24 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.09 | 0.04 to 0.14 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.78 | 0.32 | 0.29 to 0.35 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.31 | 0.28 to 0.35 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.70 | 0.40 | 0.25 to 0.51 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.37 | 0.24 to 0.50 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.48 | 0.34 | 0.24 to 0.48 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.48 | 0.31 | 0.23 to 0.47 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.80 | 0.15 | 0.06 to 0.21 | |
| encode/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.76 | 0.15 | 0.04 to 0.23 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 42.75 | 31.69 | 23.14 to 35.21 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 42.44 | 34.05 | 23.68 to 42.10 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.06 | 0.60 | -0.05 to 1.25 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.41 | -0.09 to 1.03 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.79 | 0.13 | 0.07 to 0.17 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.13 | 0.10 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.24 | 0.12 | 0.05 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.10 | 0.05 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 38.79 | 17.18 | 9.25 to 24.72 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 39.60 | 49.77 | 39.75 to 56.82 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.22 | 9.04 | 1.98 to 14.50 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.20 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.18 | 0.03 | -0.02 to 0.06 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.73 | 0.03 | -0.06 to 0.12 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.71 | 0.04 | -0.04 to 0.15 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 42.02 | 67.54 | 57.76 to 72.80 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 42.40 | 66.42 | 58.59 to 71.28 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 3.16 | 0.57 | 0.03 to 1.35 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.23 | 0.44 | -0.35 to 1.00 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 41.88 | 67.92 | 59.57 to 73.30 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.86 | 5.19 | 5.15 to 5.29 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.87 | 3.77 | 3.73 to 3.84 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.50 | 0.19 | 0.14 to 0.23 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.51 | 0.20 | 0.15 to 0.25 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 40.81 | 8.56 | 1.62 to 18.03 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 41.39 | 8.60 | 0.15 to 16.88 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 40.04 | 36.38 | 27.19 to 44.94 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 40.50 | 62.03 | 52.04 to 68.34 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 277.94 | 64.87 | 55.04 to 72.58 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 118.37 | 25.30 | 13.01 to 31.94 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.47 | 0.91 | 0.85 to 0.95 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.47 | 0.70 | 0.65 to 0.74 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.86 | 1.36 | 1.27 to 1.65 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.77 | 0.43 | 0.32 to 0.53 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.77 | 0.38 | 0.27 to 0.46 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.85 | 0.16 | 0.05 to 0.26 | |
| decode-image/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.82 | 0.15 | 0.06 to 0.23 | |
| encode/qr-url | featherqr-jit | jit | 44.24 | 43.55 | 33.39 to 50.15 | |
| encode/qr-url | featherqr-jit-noavx | jit | 44.84 | 42.99 | 38.73 to 50.31 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.97 | 0.82 | 0.10 to 1.41 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.87 | 0.92 | 0.15 to 1.44 | |
| encode/qr-url | fast_qr-default | default | 0.79 | 0.19 | 0.16 to 0.21 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.19 | 0.16 to 0.21 | |
| encode/qr-url | zxingcpp-default | default | 1.24 | 0.27 | 0.20 to 0.33 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.26 | 0.23 to 0.32 | |
| encode/qr-url | zint-default | default | 1.23 | 0.18 | 0.11 to 0.23 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.21 | 0.21 | 0.14 to 0.27 | |
| encode/qr-url | zxingcpp-net | jit | 39.55 | 4.89 | 1.32 to 12.17 | |
| encode/qr-url | zxingcpp-net-own | jit | 40.42 | 3.95 | -4.88 to 11.44 | |
| encode/qr-url | zxing-net | jit | 39.46 | 29.11 | 19.53 to 35.79 | |
| encode/qr-url | qrcoder | jit | 39.50 | 17.53 | 11.77 to 26.01 | |
| encode/qr-url | qrcodegenerator | jit | 36.28 | 28.89 | 24.70 to 36.63 | |
| encode/qr-url | codeglyphx | jit | 40.13 | 18.93 | 12.56 to 22.88 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 110.28 | 16.16 | 5.80 to 25.19 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.11 | 0.06 to 0.17 | |
| encode/qr-url | qrcode-default | default | 0.78 | 0.43 | 0.39 to 0.48 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.43 | 0.39 to 0.47 | |
| encode/qr-url | gozxing-default | default | 1.71 | 0.53 | 0.41 to 0.65 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.69 | 0.54 | 0.41 to 0.66 | |
| encode/qr-url | go-qrcode-default | default | 1.49 | 0.55 | 0.42 to 0.68 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.45 | 0.57 | 0.46 to 0.64 | |
| encode/qr-url | go-qr-default | default | 1.79 | 0.17 | 0.08 to 0.31 | |
| encode/qr-url | go-qr-v3 | GOAMD64=v3 | 1.76 | 0.17 | 0.10 to 0.29 | |
| decode-matrix/qr-url | featherqr-jit | jit | 42.66 | 33.32 | 26.59 to 38.88 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 42.70 | 34.27 | 26.63 to 42.86 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.83 | 0.60 | 0.06 to 1.39 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.04 | 0.44 | -0.03 to 1.20 | |
| decode-matrix/qr-url | rqrr-default | default | 0.78 | 0.23 | 0.20 to 0.25 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.23 | 0.20 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.23 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.11 | 0.07 to 0.13 | |
| decode-matrix/qr-url | zxing-net | jit | 39.12 | 23.34 | 16.04 to 31.53 | |
| decode-matrix/qr-url | codeglyphx | jit | 39.79 | 58.55 | 50.83 to 68.22 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 112.90 | 8.74 | 1.77 to 17.11 | |
| decode-matrix/qr-url | quirc-default | default | 1.21 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 1.19 | 0.03 | -0.02 to 0.07 | |
| decode-matrix/qr-url | gozxing-default | default | 1.71 | 0.05 | -0.08 to 0.14 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.04 | -0.07 to 0.14 | |
| decode-image/qr-url | featherqr-jit | jit | 41.09 | 68.27 | 63.38 to 71.37 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 42.54 | 68.02 | 57.11 to 73.85 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 3.10 | 0.67 | -0.08 to 1.28 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.95 | 0.61 | -0.13 to 1.17 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 42.69 | 67.72 | 57.48 to 75.23 | |
| decode-image/qr-url | rqrr-default | default | 0.89 | 5.78 | 5.69 to 5.86 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.89 | 4.29 | 4.23 to 4.36 | |
| decode-image/qr-url | zxingcpp-default | default | 1.55 | 0.22 | 0.18 to 0.27 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.56 | 0.23 | 0.16 to 0.27 | |
| decode-image/qr-url | zxingcpp-net | jit | 41.27 | 7.91 | 2.64 to 15.77 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 41.72 | 7.95 | 1.02 to 16.42 | |
| decode-image/qr-url | zxing-net | jit | 40.54 | 41.12 | 31.59 to 48.50 | |
| decode-image/qr-url | codeglyphx | jit | 40.09 | 74.38 | 65.39 to 79.72 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 275.73 | 69.61 | 55.61 to 84.64 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 116.36 | 27.51 | 17.33 to 37.80 | |
| decode-image/qr-url | quirc-default | default | 1.51 | 1.00 | 0.95 to 1.04 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.52 | 0.78 | 0.74 to 0.81 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.86 | 1.71 | 1.61 to 1.80 | |
| decode-image/qr-url | gozxing-default | default | 1.77 | 0.46 | 0.36 to 0.58 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.77 | 0.46 | 0.36 to 0.56 | |
| decode-image/qr-url | go-qr-default | default | 1.88 | 0.17 | 0.11 to 0.27 | |
| decode-image/qr-url | go-qr-v3 | GOAMD64=v3 | 1.83 | 0.17 | 0.10 to 0.25 | |
| encode/qr-unicode | featherqr-jit | jit | 43.16 | 43.00 | 38.73 to 46.94 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 43.15 | 43.11 | 38.41 to 50.57 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.90 | 0.54 | -0.12 to 1.09 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.93 | 0.46 | -0.13 to 1.20 | |
| encode/qr-unicode | fast_qr-default | default | 0.78 | 0.21 | 0.17 to 0.24 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.21 | 0.18 to 0.24 | |
| encode/qr-unicode | zxingcpp-default | default | 1.23 | 0.34 | 0.29 to 0.39 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.22 | 0.34 | 0.29 to 0.37 | |
| encode/qr-unicode | zint-default | default | 1.19 | 0.24 | 0.20 to 0.27 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.20 | 0.25 | 0.21 to 0.29 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 39.64 | 28.61 | 19.51 to 36.48 | |
| encode/qr-unicode | qrcoder | jit | 40.73 | 16.84 | 7.89 to 26.34 | |
| encode/qr-unicode | qrcodegenerator | jit | 36.20 | 25.81 | 16.66 to 33.05 | |
| encode/qr-unicode | codeglyphx | jit | 39.25 | 23.11 | 20.28 to 29.18 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 109.93 | 17.42 | 11.67 to 27.93 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.14 | 0.10 to 0.18 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.74 | 0.71 | 0.60 to 0.82 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.70 | 0.74 | 0.60 to 0.85 | |
| encode/qr-unicode | go-qrcode-default | default | 1.48 | 0.88 | 0.77 to 0.99 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.49 | 0.81 | 0.73 to 0.95 | |
| encode/qr-unicode | go-qr-default | default | 1.80 | 0.22 | 0.14 to 0.33 | |
| encode/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.78 | 0.19 | 0.09 to 0.30 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 42.05 | 33.43 | 25.09 to 41.04 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 43.64 | 33.16 | 23.45 to 40.73 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.95 | 0.49 | -0.21 to 1.08 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.82 | 0.63 | -0.05 to 1.28 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.78 | 0.40 | 0.36 to 0.43 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.77 | 0.39 | 0.36 to 0.42 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.24 | 0.12 | 0.06 to 0.15 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.07 to 0.17 | |
| decode-matrix/qr-unicode | zxing-net | jit | 38.89 | 19.79 | 9.34 to 26.04 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 38.70 | 48.83 | 39.45 to 56.23 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.63 | 4.13 | -2.85 to 15.43 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.19 | 0.04 | -0.01 to 0.07 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.19 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.74 | 0.06 | -0.03 to 0.17 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.10 | -0.02 to 0.18 | |
| decode-image/qr-unicode | featherqr-jit | jit | 41.57 | 68.06 | 56.64 to 73.84 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 42.65 | 68.84 | 57.16 to 74.03 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 3.04 | 0.69 | -0.21 to 1.39 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.24 | 0.72 | -0.03 to 1.22 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 42.16 | 67.08 | 57.46 to 71.63 | |
| decode-image/qr-unicode | rqrr-default | default | 0.91 | 6.28 | 6.25 to 6.41 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.91 | 4.77 | 4.74 to 4.84 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.61 | 0.24 | 0.20 to 0.31 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.61 | 0.27 | 0.22 to 0.32 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 41.22 | 8.38 | 2.15 to 16.22 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 43.09 | 5.92 | -2.49 to 12.19 | |
| decode-image/qr-unicode | zxing-net | jit | 39.30 | 41.67 | 31.01 to 48.36 | |
| decode-image/qr-unicode | codeglyphx | jit | 39.85 | 58.95 | 51.44 to 67.34 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 279.01 | 68.83 | 54.35 to 87.21 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 115.87 | 31.54 | 16.97 to 41.76 | |
| decode-image/qr-unicode | quirc-default | default | 1.56 | 1.06 | 1.01 to 1.10 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.57 | 0.83 | 0.77 to 0.88 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.90 | 2.05 | 1.85 to 2.36 | |
| decode-image/qr-unicode | gozxing-default | default | 1.81 | 0.56 | 0.42 to 0.69 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.82 | 0.54 | 0.39 to 0.72 | |
| decode-image/qr-unicode | go-qr-default | default | 1.88 | 0.18 | 0.10 to 0.31 | |
| decode-image/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.83 | 0.23 | 0.09 to 0.33 | |
| encode/qr-wifi | featherqr-jit | jit | 44.64 | 44.47 | 34.26 to 52.46 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 45.07 | 46.99 | 34.76 to 51.99 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 3.09 | 0.72 | -0.08 to 1.41 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.94 | 0.90 | 0.22 to 1.54 | |
| encode/qr-wifi | fast_qr-default | default | 0.79 | 0.18 | 0.14 to 0.24 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.20 | 0.15 to 0.24 | |
| encode/qr-wifi | zxingcpp-default | default | 1.23 | 0.26 | 0.21 to 0.33 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.26 | 0.22 to 0.33 | |
| encode/qr-wifi | zint-default | default | 1.20 | 0.19 | 0.16 to 0.23 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.19 | 0.21 | 0.15 to 0.24 | |
| encode/qr-wifi | zxingcpp-net | jit | 40.97 | 3.30 | -5.68 to 11.30 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 39.18 | 4.56 | 1.79 to 8.32 | |
| encode/qr-wifi | zxing-net | jit | 39.57 | 29.01 | 21.47 to 33.60 | |
| encode/qr-wifi | qrcoder | jit | 41.10 | 18.27 | 7.93 to 26.07 | |
| encode/qr-wifi | qrcodegenerator | jit | 36.68 | 27.58 | 21.96 to 33.05 | |
| encode/qr-wifi | codeglyphx | jit | 39.25 | 22.04 | 14.82 to 28.78 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 111.34 | 15.39 | 3.81 to 24.12 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.12 | 0.07 to 0.17 | |
| encode/qr-wifi | qrcode-default | default | 0.78 | 0.43 | 0.41 to 0.46 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.43 | 0.40 to 0.47 | |
| encode/qr-wifi | gozxing-default | default | 1.77 | 0.45 | 0.36 to 0.64 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.72 | 0.56 | 0.39 to 0.66 | |
| encode/qr-wifi | go-qrcode-default | default | 1.48 | 0.54 | 0.43 to 0.68 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.50 | 0.50 | 0.38 to 0.66 | |
| encode/qr-wifi | go-qr-default | default | 1.82 | 0.15 | -0.01 to 0.24 | |
| encode/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.77 | 0.21 | 0.08 to 0.27 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 43.36 | 33.32 | 23.66 to 40.16 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 43.23 | 34.52 | 26.40 to 43.62 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.93 | 0.68 | 0.01 to 1.27 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.20 | 0.51 | -0.15 to 1.15 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.78 | 0.23 | 0.20 to 0.27 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.79 | 0.23 | 0.19 to 0.27 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.25 | 0.11 | 0.06 to 0.17 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.10 | 0.05 to 0.15 | |
| decode-matrix/qr-wifi | zxing-net | jit | 39.82 | 27.58 | 15.67 to 33.29 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 39.12 | 47.36 | 36.09 to 52.89 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 114.58 | 8.94 | 0.77 to 20.14 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.19 | 0.03 | -0.00 to 0.07 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.20 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.70 | 0.02 | -0.08 to 0.15 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.73 | 0.05 | -0.06 to 0.17 | |
| decode-image/qr-wifi | featherqr-jit | jit | 43.45 | 67.11 | 57.14 to 73.53 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 43.02 | 69.51 | 59.35 to 74.52 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 3.22 | 0.62 | -0.04 to 1.45 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.18 | 0.59 | -0.14 to 1.24 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 42.12 | 70.60 | 65.89 to 76.16 | |
| decode-image/qr-wifi | rqrr-default | default | 0.88 | 5.73 | 5.67 to 5.84 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.88 | 4.24 | 4.19 to 4.42 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.58 | 0.20 | 0.13 to 0.30 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.57 | 0.23 | 0.15 to 0.27 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 40.87 | 8.95 | 4.55 to 16.57 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 42.27 | 7.64 | 0.46 to 15.52 | |
| decode-image/qr-wifi | zxing-net | jit | 40.83 | 42.57 | 32.43 to 50.87 | |
| decode-image/qr-wifi | codeglyphx | jit | 41.03 | 58.07 | 47.14 to 67.68 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 280.38 | 68.86 | 53.31 to 82.40 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 118.28 | 26.80 | 16.80 to 40.89 | |
| decode-image/qr-wifi | quirc-default | default | 1.55 | 0.96 | 0.89 to 1.05 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.54 | 0.75 | 0.67 to 0.87 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.89 | 1.77 | 1.50 to 2.15 | |
| decode-image/qr-wifi | gozxing-default | default | 1.80 | 0.47 | 0.35 to 0.58 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.81 | 0.44 | 0.33 to 0.58 | |
| decode-image/qr-wifi | go-qr-default | default | 1.86 | 0.18 | 0.07 to 0.29 | |
| decode-image/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.82 | 0.20 | 0.11 to 0.28 | |
| encode/microqr-numeric | featherqr-jit | jit | 44.36 | 22.16 | 13.77 to 25.92 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 44.68 | 19.82 | 13.32 to 27.80 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 3.01 | 0.15 | -0.76 to 1.05 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.19 | 0.05 | -0.39 to 0.80 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.25 | 0.05 | 0.00 to 0.12 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.05 | -0.01 to 0.11 | |
| encode/microqr-numeric | zint-default | default | 1.21 | 0.03 | -0.01 to 0.11 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.21 | 0.03 | -0.00 to 0.08 | |
| encode/microqr-numeric | zxingcpp-net | jit | 39.63 | 3.56 | -5.63 to 7.24 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 39.01 | 4.66 | -1.09 to 13.22 | |
| encode/microqr-numeric | qrcoder | jit | 41.29 | 13.50 | 4.09 to 22.98 | |
| encode/microqr-numeric | codeglyphx | jit | 41.24 | 7.38 | 0.29 to 12.48 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.26 | 0.01 | -0.04 to 0.05 | |
| encode/microqr-numeric | qrcode-default | default | 0.78 | 0.01 | -0.01 to 0.06 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.02 | -0.02 to 0.07 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 42.50 | 24.85 | 17.14 to 29.04 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 46.39 | 21.94 | 13.92 to 29.14 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.92 | 0.23 | -0.94 to 0.90 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.09 | 0.22 | -0.64 to 0.67 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.25 | 0.09 | 0.04 to 0.17 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.11 | 0.04 to 0.15 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 39.94 | 27.06 | 19.16 to 31.35 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 42.54 | 58.63 | 52.63 to 63.34 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 44.09 | 56.52 | 47.13 to 63.81 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 3.14 | 0.13 | -0.59 to 1.09 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.24 | -0.05 | -0.59 to 0.69 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.33 | 0.25 | 0.20 to 0.33 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.34 | 0.25 | 0.17 to 0.32 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 41.36 | 9.29 | 1.76 to 17.09 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 41.86 | 8.54 | 0.58 to 13.86 | |
| decode-image/microqr-numeric | codeglyphx | jit | 40.78 | 42.69 | 34.16 to 47.20 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 236.48 | 45.62 | 25.30 to 59.19 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 46.07 | 24.77 | 12.22 to 30.66 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 45.53 | 20.48 | 13.57 to 29.18 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.02 | 0.27 | -0.32 to 1.02 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.18 | -0.06 | -0.57 to 0.71 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.25 | 0.06 | -0.02 to 0.13 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.06 | 0.00 to 0.11 | |
| encode/microqr-alphanumeric | zint-default | default | 1.22 | 0.03 | -0.02 to 0.08 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.02 | -0.03 to 0.09 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 40.37 | 3.82 | -3.99 to 11.38 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 40.18 | 4.38 | -0.65 to 9.10 | |
| encode/microqr-alphanumeric | qrcoder | jit | 40.65 | 14.99 | 3.72 to 22.39 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 42.20 | 8.42 | -0.32 to 16.22 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.25 | 0.02 | -0.02 to 0.06 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 43.22 | 25.56 | 19.34 to 32.75 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 45.44 | 22.97 | 14.23 to 31.28 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.19 | 0.13 | -0.35 to 0.69 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.16 | 0.04 | -0.58 to 0.72 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.28 | 0.10 | 0.04 to 0.18 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.10 | 0.04 to 0.16 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 39.89 | 27.79 | 20.21 to 30.44 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 42.81 | 58.26 | 50.22 to 63.67 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 44.48 | 57.67 | 48.60 to 65.11 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.33 | 0.00 | -0.63 to 0.83 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.13 | 0.30 | -0.38 to 0.97 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.36 | 0.29 | 0.21 to 0.38 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.36 | 0.27 | 0.19 to 0.37 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 41.99 | 8.62 | 3.20 to 14.69 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 42.34 | 8.92 | 5.24 to 14.48 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 40.85 | 42.66 | 31.45 to 47.23 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 236.63 | 47.11 | 28.05 to 62.87 | |
| encode/microqr-byte | featherqr-jit | jit | 46.02 | 24.69 | 12.48 to 32.22 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 47.49 | 17.11 | 8.06 to 23.50 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 3.07 | 0.10 | -0.59 to 0.80 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.15 | 0.08 | -0.52 to 0.95 | |
| encode/microqr-byte | zxingcpp-default | default | 1.25 | 0.07 | -0.01 to 0.20 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.07 | -0.02 to 0.15 | |
| encode/microqr-byte | zint-default | default | 1.21 | 0.05 | -0.04 to 0.12 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.21 | 0.05 | -0.06 to 0.11 | |
| encode/microqr-byte | zxingcpp-net | jit | 41.13 | 3.48 | -4.26 to 9.67 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 41.14 | 4.20 | -3.83 to 13.55 | |
| encode/microqr-byte | qrcoder | jit | 44.51 | 14.17 | 6.07 to 24.76 | |
| encode/microqr-byte | codeglyphx | jit | 43.70 | 12.04 | 3.30 to 19.79 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.27 | 0.02 | -0.05 to 0.10 | |
| encode/microqr-byte | qrcode-default | default | 0.78 | 0.02 | -0.01 to 0.06 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.78 | 0.02 | -0.02 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 45.30 | 23.81 | 14.09 to 31.54 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 44.63 | 25.44 | 14.97 to 32.78 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 3.16 | 0.06 | -0.51 to 0.85 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.05 | 0.11 | -0.52 to 0.86 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.28 | 0.10 | 0.04 to 0.20 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.27 | 0.10 | 0.04 to 0.17 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 40.79 | 27.98 | 18.21 to 33.00 | |
| decode-image/microqr-byte | featherqr-jit | jit | 42.84 | 58.63 | 53.14 to 64.89 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 43.88 | 56.19 | 44.99 to 62.13 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 3.25 | 0.01 | -0.54 to 0.67 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.04 | 0.27 | -0.34 to 0.92 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.36 | 0.28 | 0.19 to 0.36 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.37 | 0.26 | 0.21 to 0.35 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 41.82 | 9.36 | 5.27 to 17.51 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 42.25 | 12.51 | 0.01 to 16.73 | |
| decode-image/microqr-byte | codeglyphx | jit | 41.34 | 42.30 | 32.81 to 48.26 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 235.88 | 47.48 | 33.75 to 61.51 | |
| encode/rmqr-numeric | featherqr-jit | jit | 45.68 | 25.09 | 16.04 to 31.54 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 45.79 | 24.92 | 15.74 to 32.56 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.00 | 0.12 | -0.55 to 0.79 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.11 | 0.14 | -0.42 to 0.76 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.24 | 0.06 | -0.01 to 0.12 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.25 | 0.06 | 0.01 to 0.12 | |
| encode/rmqr-numeric | zint-default | default | 1.21 | 0.04 | -0.02 to 0.09 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.02 | -0.02 to 0.07 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 40.53 | 10.73 | -2.34 to 15.76 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 41.07 | 2.99 | -5.15 to 5.96 | |
| encode/rmqr-numeric | codeglyphx | jit | 41.50 | 8.77 | 2.12 to 18.64 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 43.04 | 27.18 | 17.76 to 34.48 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 43.71 | 28.78 | 20.67 to 35.51 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.04 | 0.32 | -0.44 to 1.02 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.14 | 0.18 | -0.50 to 0.91 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.29 | 0.09 | -0.01 to 0.19 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.11 | 0.04 to 0.20 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 40.62 | 24.94 | 17.24 to 28.00 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 43.27 | 59.42 | 53.14 to 65.47 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 42.86 | 60.46 | 56.01 to 65.71 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 3.08 | 0.30 | -0.52 to 0.86 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.97 | 0.31 | -0.45 to 0.97 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.39 | 0.30 | 0.23 to 0.39 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.40 | 0.28 | 0.21 to 0.34 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 48.85 | 2.63 | -2.42 to 16.91 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 42.57 | 7.20 | -0.78 to 15.81 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 44.87 | 27.97 | 19.22 to 35.98 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 46.62 | 26.06 | 16.41 to 34.60 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.09 | 0.33 | -0.59 to 0.94 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.17 | 0.13 | -0.45 to 0.81 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.25 | 0.07 | 0.02 to 0.13 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.08 | 0.02 to 0.13 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.20 | 0.05 | -0.01 to 0.09 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.22 | 0.04 | -0.00 to 0.09 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 41.28 | 3.37 | -3.67 to 10.09 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 39.86 | 4.67 | -3.67 to 11.70 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 43.30 | 8.22 | -0.27 to 17.89 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 46.37 | 25.80 | 17.43 to 34.73 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 45.98 | 28.89 | 18.07 to 37.58 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.99 | 0.27 | -0.67 to 0.93 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.06 | 0.23 | -0.45 to 0.95 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.27 | 0.09 | -0.01 to 0.23 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.10 | 0.01 to 0.27 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 40.84 | 25.06 | 15.93 to 32.61 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 44.34 | 62.08 | 49.55 to 67.63 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.98 | 65.90 | 58.94 to 72.53 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 3.28 | 0.11 | -0.64 to 0.89 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.33 | -0.07 | -0.55 to 0.64 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.53 | 0.48 | 0.41 to 0.61 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.52 | 0.46 | 0.36 to 0.68 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 42.43 | 8.80 | -0.22 to 16.62 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 41.92 | 11.91 | 6.92 to 17.92 | |
| encode/rmqr-byte | featherqr-jit | jit | 44.72 | 26.11 | 19.42 to 29.60 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 46.83 | 24.28 | 15.42 to 31.01 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 3.20 | 0.19 | -0.37 to 1.14 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.30 | -0.53 to 1.09 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.26 | 0.15 | 0.03 to 0.22 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.28 | 0.12 | 0.01 to 0.24 | |
| encode/rmqr-byte | zint-default | default | 1.22 | 0.09 | 0.03 to 0.15 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.23 | 0.07 | 0.01 to 0.12 | |
| encode/rmqr-byte | zxingcpp-net | jit | 41.16 | 4.31 | -4.59 to 14.04 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 40.59 | 5.43 | -2.98 to 13.59 | |
| encode/rmqr-byte | codeglyphx | jit | 41.76 | 14.45 | 6.49 to 20.96 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 42.54 | 27.82 | 21.55 to 36.75 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 42.83 | 30.17 | 20.41 to 37.64 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.95 | 0.38 | -0.32 to 0.90 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.08 | 0.20 | -0.46 to 0.85 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.27 | 0.15 | 0.08 to 0.23 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.15 | 0.09 to 0.19 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 40.49 | 27.75 | 19.78 to 34.61 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 42.74 | 65.48 | 58.78 to 71.34 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 43.62 | 65.30 | 55.83 to 72.84 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 3.43 | 0.32 | -0.41 to 0.92 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 3.27 | 0.24 | -0.31 to 0.75 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.98 | 0.93 | 0.89 to 0.98 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.99 | 0.90 | 0.86 to 0.94 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 42.31 | 9.17 | -0.60 to 16.26 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 45.12 | 7.71 | -1.38 to 17.30 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 86.12 (42.50) | 88.42 (43.08) | 3.68 (0.56) | 3.48 (0.53) | 0.94 (0.15) | 0.94 (0.17) | 1.40 (0.15) | 1.39 (0.15) | 1.33 (0.10) | 1.36 (0.12) | 44.17 (4.03) | 44.86 (2.82) | 68.48 (29.09) | 59.21 (19.35) | 63.94 (22.97) | 56.76 (8.87) | 122.63 (11.03) | 1.32 (0.06) | 0.99 (0.21) | 0.98 (0.20) | 1.98 (0.23) | 1.99 (0.23) | 1.84 (0.31) | 1.78 (0.23) | 1.93 (0.09) | 1.91 (0.13) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 76.37 (34.79) | 76.86 (34.49) | 3.47 (0.63) | 3.44 (0.53) |  |  | 1.34 (0.11) | 1.35 (0.10) |  |  |  |  | 56.70 (17.40) |  |  | 90.03 (51.01) | 122.74 (9.36) |  |  |  | 1.79 (0.06) | 1.75 (0.03) |  |  |  |  | 0.88 (0.10) | 0.86 (0.08) | 1.22 (0.02) | 1.22 (0.02) |  |  |  |
| decode-image/qr-numeric | 104.14 (61.78) | 105.65 (60.21) | 3.73 (0.70) | 3.68 (0.66) |  |  | 1.65 (0.24) | 1.67 (0.24) |  |  | 49.36 (7.96) | 49.53 (8.07) | 72.95 (33.30) |  |  | 101.22 (61.63) | 139.66 (22.56) |  |  |  | 2.12 (0.31) | 2.14 (0.36) |  |  | 1.99 (0.12) | 1.96 (0.15) | 5.05 (4.21) | 3.89 (3.05) | 2.11 (0.72) | 1.93 (0.54) | 104.63 (63.22) | 336.15 (59.40) | 3.93 (1.16) |
| encode/qr-alphanumeric | 86.94 (43.65) | 89.37 (44.95) | 3.67 (0.76) | 3.64 (0.69) | 0.98 (0.20) | 0.96 (0.17) | 1.46 (0.22) | 1.44 (0.20) | 1.36 (0.16) | 1.36 (0.16) | 44.40 (4.67) | 45.15 (5.69) | 67.89 (27.68) | 57.71 (12.77) | 64.74 (23.71) | 56.89 (15.93) | 126.05 (15.78) | 1.34 (0.09) | 1.10 (0.32) | 1.09 (0.31) | 2.09 (0.40) | 2.11 (0.37) | 1.82 (0.34) | 1.79 (0.31) | 1.95 (0.15) | 1.91 (0.15) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 74.44 (31.69) | 76.49 (34.05) | 3.66 (0.60) | 3.36 (0.41) |  |  | 1.36 (0.12) | 1.35 (0.10) |  |  |  |  | 55.97 (17.18) |  |  | 89.38 (49.77) | 120.26 (9.04) |  |  |  | 1.76 (0.03) | 1.75 (0.04) |  |  |  |  | 0.91 (0.13) | 0.91 (0.13) | 1.22 (0.02) | 1.21 (0.03) |  |  |  |
| decode-image/qr-alphanumeric | 109.56 (67.54) | 108.82 (66.42) | 3.73 (0.57) | 3.66 (0.44) |  |  | 1.69 (0.19) | 1.71 (0.20) |  |  | 49.37 (8.56) | 49.99 (8.60) | 76.42 (36.38) |  |  | 102.52 (62.03) | 143.68 (25.30) |  |  |  | 2.19 (0.43) | 2.15 (0.38) |  |  | 2.00 (0.16) | 1.97 (0.15) | 6.06 (5.19) | 4.64 (3.77) | 2.38 (0.91) | 2.17 (0.70) | 109.80 (67.92) | 342.81 (64.87) | 4.21 (1.36) |
| encode/qr-url | 87.80 (43.55) | 87.83 (42.99) | 3.79 (0.82) | 3.80 (0.92) | 0.98 (0.19) | 0.97 (0.19) | 1.51 (0.27) | 1.50 (0.26) | 1.40 (0.18) | 1.42 (0.21) | 44.44 (4.89) | 44.36 (3.95) | 68.57 (29.11) | 57.03 (17.53) | 65.17 (28.89) | 59.06 (18.93) | 126.44 (16.16) | 1.37 (0.11) | 1.21 (0.43) | 1.21 (0.43) | 2.24 (0.53) | 2.23 (0.54) | 2.03 (0.55) | 2.02 (0.57) | 1.96 (0.17) | 1.93 (0.17) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 75.98 (33.32) | 76.97 (34.27) | 3.43 (0.60) | 3.48 (0.44) |  |  | 1.35 (0.11) | 1.34 (0.11) |  |  |  |  | 62.46 (23.34) |  |  | 98.34 (58.55) | 121.64 (8.74) |  |  |  | 1.75 (0.05) | 1.76 (0.04) |  |  |  |  | 1.01 (0.23) | 1.01 (0.23) | 1.23 (0.02) | 1.22 (0.03) |  |  |  |
| decode-image/qr-url | 109.36 (68.27) | 110.56 (68.02) | 3.77 (0.67) | 3.56 (0.61) |  |  | 1.77 (0.22) | 1.79 (0.23) |  |  | 49.18 (7.91) | 49.66 (7.95) | 81.66 (41.12) |  |  | 114.47 (74.38) | 143.87 (27.51) |  |  |  | 2.23 (0.46) | 2.23 (0.46) |  |  | 2.05 (0.17) | 2.00 (0.17) | 6.67 (5.78) | 5.18 (4.29) | 2.50 (1.00) | 2.29 (0.78) | 110.41 (67.72) | 345.34 (69.61) | 4.57 (1.71) |
| encode/qr-unicode | 86.16 (43.00) | 86.26 (43.11) | 3.44 (0.54) | 3.39 (0.46) | 0.99 (0.21) | 0.99 (0.21) | 1.57 (0.34) | 1.56 (0.34) | 1.43 (0.24) | 1.44 (0.25) | rejected | rejected | 68.25 (28.61) | 57.57 (16.84) | 62.01 (25.81) | 62.36 (23.11) | 127.35 (17.42) | 1.39 (0.14) | rejected | rejected | 2.45 (0.71) | 2.45 (0.74) | 2.36 (0.88) | 2.30 (0.81) | 2.02 (0.22) | 1.98 (0.19) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 75.48 (33.43) | 76.80 (33.16) | 3.44 (0.49) | 3.45 (0.63) |  |  | 1.35 (0.12) | 1.35 (0.11) |  |  |  |  | 58.68 (19.79) |  |  | 87.53 (48.83) | 119.76 (4.13) |  |  |  | 1.81 (0.06) | 1.82 (0.10) |  |  |  |  | 1.17 (0.40) | 1.16 (0.39) | 1.23 (0.04) | 1.22 (0.02) |  |  |  |
| decode-image/qr-unicode | 109.64 (68.06) | 111.49 (68.84) | 3.73 (0.69) | 3.96 (0.72) |  |  | 1.85 (0.24) | 1.88 (0.27) |  |  | 49.60 (8.38) | 49.01 (5.92) | 80.97 (41.67) |  |  | 98.80 (58.95) | 147.40 (31.54) |  |  |  | 2.37 (0.56) | 2.36 (0.54) |  |  | 2.06 (0.18) | 2.05 (0.23) | 7.19 (6.28) | 5.67 (4.77) | 2.62 (1.06) | 2.41 (0.83) | 109.25 (67.08) | 347.84 (68.83) | 4.95 (2.05) |
| encode/qr-wifi | 89.11 (44.47) | 92.06 (46.99) | 3.81 (0.72) | 3.83 (0.90) | 0.97 (0.18) | 0.98 (0.20) | 1.49 (0.26) | 1.50 (0.26) | 1.39 (0.19) | 1.40 (0.21) | 44.27 (3.30) | 43.75 (4.56) | 68.58 (29.01) | 59.36 (18.27) | 64.26 (27.58) | 61.29 (22.04) | 126.72 (15.39) | 1.37 (0.12) | 1.20 (0.43) | 1.21 (0.43) | 2.22 (0.45) | 2.28 (0.56) | 2.02 (0.54) | 2.00 (0.50) | 1.97 (0.15) | 1.97 (0.21) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 76.69 (33.32) | 77.76 (34.52) | 3.62 (0.68) | 3.71 (0.51) |  |  | 1.36 (0.11) | 1.35 (0.10) |  |  |  |  | 67.39 (27.58) |  |  | 86.48 (47.36) | 123.52 (8.94) |  |  |  | 1.73 (0.02) | 1.78 (0.05) |  |  |  |  | 1.01 (0.23) | 1.02 (0.23) | 1.22 (0.03) | 1.22 (0.02) |  |  |  |
| decode-image/qr-wifi | 110.56 (67.11) | 112.53 (69.51) | 3.84 (0.62) | 3.78 (0.59) |  |  | 1.78 (0.20) | 1.80 (0.23) |  |  | 49.82 (8.95) | 49.91 (7.64) | 83.40 (42.57) |  |  | 99.10 (58.07) | 145.08 (26.80) |  |  |  | 2.27 (0.47) | 2.25 (0.44) |  |  | 2.03 (0.18) | 2.02 (0.20) | 6.61 (5.73) | 5.12 (4.24) | 2.51 (0.96) | 2.30 (0.75) | 112.72 (70.60) | 349.24 (68.86) | 4.66 (1.77) |
| encode/microqr-numeric | 66.52 (22.16) | 64.50 (19.82) | 3.16 (0.15) | 3.24 (0.05) |  |  | 1.30 (0.05) | 1.29 (0.05) | 1.24 (0.03) | 1.24 (0.03) | 43.19 (3.56) | 43.67 (4.66) |  | 54.79 (13.50) |  | 48.62 (7.38) |  | 1.27 (0.01) | 0.79 (0.01) | 0.81 (0.02) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 67.35 (24.85) | 68.33 (21.94) | 3.15 (0.23) | 3.31 (0.22) |  |  | 1.34 (0.09) | 1.35 (0.11) |  |  |  |  |  |  |  | 67.00 (27.06) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 101.17 (58.63) | 100.61 (56.52) | 3.27 (0.13) | 3.19 (-0.05) |  |  | 1.58 (0.25) | 1.59 (0.25) |  |  | 50.65 (9.29) | 50.40 (8.54) |  |  |  | 83.47 (42.69) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 282.10 (45.62) |  |
| encode/microqr-alphanumeric | 70.84 (24.77) | 66.01 (20.48) | 3.29 (0.27) | 3.13 (-0.06) |  |  | 1.32 (0.06) | 1.31 (0.06) | 1.25 (0.03) | 1.25 (0.02) | 44.19 (3.82) | 44.56 (4.38) |  | 55.64 (14.99) |  | 50.62 (8.42) |  | 1.27 (0.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 68.78 (25.56) | 68.41 (22.97) | 3.32 (0.13) | 3.20 (0.04) |  |  | 1.37 (0.10) | 1.37 (0.10) |  |  |  |  |  |  |  | 67.69 (27.79) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 101.07 (58.26) | 102.16 (57.67) | 3.33 (0.00) | 3.43 (0.30) |  |  | 1.66 (0.29) | 1.63 (0.27) |  |  | 50.60 (8.62) | 51.26 (8.92) |  |  |  | 83.50 (42.66) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 283.74 (47.11) |  |
| encode/microqr-byte | 70.71 (24.69) | 64.60 (17.11) | 3.17 (0.10) | 3.23 (0.08) |  |  | 1.32 (0.07) | 1.32 (0.07) | 1.26 (0.05) | 1.26 (0.05) | 44.61 (3.48) | 45.35 (4.20) |  | 58.68 (14.17) |  | 55.74 (12.04) |  | 1.29 (0.02) | 0.80 (0.02) | 0.80 (0.02) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 69.11 (23.81) | 70.07 (25.44) | 3.21 (0.06) | 3.16 (0.11) |  |  | 1.38 (0.10) | 1.37 (0.10) |  |  |  |  |  |  |  | 68.76 (27.98) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 101.47 (58.63) | 100.07 (56.19) | 3.26 (0.01) | 3.31 (0.27) |  |  | 1.64 (0.28) | 1.63 (0.26) |  |  | 51.18 (9.36) | 54.76 (12.51) |  |  |  | 83.64 (42.30) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 283.36 (47.48) |  |
| encode/rmqr-numeric | 70.76 (25.09) | 70.72 (24.92) | 3.13 (0.12) | 3.25 (0.14) |  |  | 1.31 (0.06) | 1.31 (0.06) | 1.24 (0.04) | 1.24 (0.02) | 51.26 (10.73) | 44.06 (2.99) |  |  |  | 50.28 (8.77) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 70.22 (27.18) | 72.49 (28.78) | 3.36 (0.32) | 3.33 (0.18) |  |  | 1.38 (0.09) | 1.37 (0.11) |  |  |  |  |  |  |  | 65.56 (24.94) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 102.69 (59.42) | 103.32 (60.46) | 3.39 (0.30) | 3.28 (0.31) |  |  | 1.70 (0.30) | 1.69 (0.28) |  |  | 51.48 (2.63) | 49.77 (7.20) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 72.84 (27.97) | 72.68 (26.06) | 3.42 (0.33) | 3.30 (0.13) |  |  | 1.33 (0.07) | 1.33 (0.08) | 1.25 (0.05) | 1.26 (0.04) | 44.64 (3.37) | 44.53 (4.67) |  |  |  | 51.52 (8.22) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 72.17 (25.80) | 74.86 (28.89) | 3.26 (0.27) | 3.29 (0.23) |  |  | 1.36 (0.09) | 1.36 (0.10) |  |  |  |  |  |  |  | 65.90 (25.06) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 106.42 (62.08) | 109.88 (65.90) | 3.38 (0.11) | 3.26 (-0.07) |  |  | 2.01 (0.48) | 1.98 (0.46) |  |  | 51.24 (8.80) | 53.83 (11.91) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 70.83 (26.11) | 71.11 (24.28) | 3.38 (0.19) | 3.39 (0.30) |  |  | 1.41 (0.15) | 1.39 (0.12) | 1.31 (0.09) | 1.30 (0.07) | 45.46 (4.31) | 46.02 (5.43) |  |  |  | 56.21 (14.45) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 70.35 (27.82) | 73.00 (30.17) | 3.33 (0.38) | 3.28 (0.20) |  |  | 1.43 (0.15) | 1.41 (0.15) |  |  |  |  |  |  |  | 68.24 (27.75) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 108.22 (65.48) | 108.92 (65.30) | 3.75 (0.32) | 3.51 (0.24) |  |  | 2.91 (0.93) | 2.89 (0.90) |  |  | 51.48 (9.17) | 52.82 (7.71) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
