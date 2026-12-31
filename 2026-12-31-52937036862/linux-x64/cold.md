5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 35.19 | 33.88 | 28.50 to 36.42 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 36.06 | 32.10 | 23.76 to 35.76 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.36 | 0.65 | 0.10 to 1.17 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.28 | 0.44 | 0.04 to 1.00 | |
| encode/qr-numeric | fast_qr-default | default | 0.66 | 0.15 | 0.12 to 0.18 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.65 | 0.15 | 0.13 to 0.18 | |
| encode/qr-numeric | zxingcpp-default | default | 1.05 | 0.14 | 0.10 to 0.18 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.14 | 0.11 to 0.16 | |
| encode/qr-numeric | zint-default | default | 1.02 | 0.10 | 0.06 to 0.14 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 1.02 | 0.11 | 0.07 to 0.14 | |
| encode/qr-numeric | zxingcpp-net | jit | 32.27 | 2.90 | 0.96 to 8.94 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 31.76 | 3.85 | 1.35 to 5.66 | |
| encode/qr-numeric | zxing-net | jit | 32.08 | 20.40 | 13.61 to 24.94 | |
| encode/qr-numeric | qrcoder | jit | 32.18 | 14.07 | 11.14 to 17.21 | |
| encode/qr-numeric | qrcodegenerator | jit | 30.10 | 20.16 | 18.85 to 23.72 | |
| encode/qr-numeric | codeglyphx | jit | 33.08 | 12.02 | 6.19 to 16.14 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.96 | 9.59 | 1.20 to 16.40 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.06 | 0.01 to 0.11 | |
| encode/qr-numeric | qrcode-default | default | 0.66 | 0.18 | 0.15 to 0.21 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.18 | 0.15 to 0.21 | |
| encode/qr-numeric | gozxing-default | default | 1.45 | 0.23 | 0.15 to 0.30 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.46 | 0.20 | 0.13 to 0.29 | |
| encode/qr-numeric | go-qrcode-default | default | 1.27 | 0.19 | 0.08 to 0.26 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.29 | 0.17 | 0.09 to 0.27 | |
| encode/qr-numeric | go-qr-default | default | 1.49 | 0.09 | 0.04 to 0.17 | |
| encode/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.47 | 0.09 | 0.01 to 0.17 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 33.95 | 26.06 | 23.35 to 31.67 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 34.68 | 26.76 | 19.91 to 33.05 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.50 | 0.44 | -0.10 to 0.91 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.34 | 0.47 | -0.04 to 0.81 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.65 | 0.07 | 0.04 to 0.11 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.07 | 0.04 to 0.09 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.04 | 0.10 | 0.06 to 0.13 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.09 | 0.05 to 0.12 | |
| decode-matrix/qr-numeric | zxing-net | jit | 31.59 | 14.49 | 10.03 to 19.77 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 31.98 | 39.74 | 33.05 to 45.05 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.36 | 4.72 | 0.09 to 12.48 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.01 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.01 | 0.01 | -0.01 to 0.03 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.47 | 0.02 | -0.03 to 0.06 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.47 | -0.00 | -0.06 to 0.05 | |
| decode-image/qr-numeric | featherqr-jit | jit | 33.77 | 50.40 | 43.40 to 53.60 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 34.20 | 50.88 | 45.12 to 55.59 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.50 | 0.54 | 0.04 to 1.01 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.42 | 0.66 | 0.08 to 1.17 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 33.84 | 49.40 | 44.37 to 54.02 | |
| decode-image/qr-numeric | rqrr-default | default | 0.72 | 3.61 | 3.57 to 3.66 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.71 | 2.51 | 2.48 to 2.54 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.17 | 0.21 | 0.17 to 0.25 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.17 | 0.23 | 0.18 to 0.27 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 33.55 | 6.62 | 0.94 to 12.19 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 33.93 | 6.77 | 2.10 to 12.74 | |
| decode-image/qr-numeric | zxing-net | jit | 31.77 | 26.77 | 20.74 to 30.77 | |
| decode-image/qr-numeric | codeglyphx | jit | 32.40 | 51.11 | 46.10 to 55.39 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 218.06 | 47.25 | 38.48 to 56.89 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 94.91 | 17.63 | 7.01 to 26.32 | |
| decode-image/qr-numeric | quirc-default | default | 1.13 | 0.58 | 0.55 to 0.61 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 1.14 | 0.49 | 0.45 to 0.52 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.22 | 0.89 | 0.80 to 1.02 | |
| decode-image/qr-numeric | gozxing-default | default | 1.49 | 0.25 | 0.17 to 0.32 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.47 | 0.26 | 0.18 to 0.39 | |
| decode-image/qr-numeric | go-qr-default | default | 1.48 | 0.13 | 0.05 to 0.19 | |
| decode-image/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.47 | 0.11 | 0.05 to 0.16 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 35.11 | 34.80 | 32.07 to 37.03 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 35.49 | 32.90 | 28.56 to 37.09 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.33 | 0.52 | 0.05 to 1.02 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.33 | 0.49 | 0.09 to 0.93 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.67 | 0.16 | 0.13 to 0.18 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.15 | 0.13 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.06 | 0.18 | 0.14 to 0.22 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.18 | 0.15 to 0.22 | |
| encode/qr-alphanumeric | zint-default | default | 1.02 | 0.13 | 0.09 to 0.16 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.03 | 0.12 | 0.09 to 0.16 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 31.78 | 3.62 | 0.51 to 4.98 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 32.16 | 3.55 | -1.84 to 9.64 | |
| encode/qr-alphanumeric | zxing-net | jit | 31.76 | 20.94 | 16.30 to 25.99 | |
| encode/qr-alphanumeric | qrcoder | jit | 31.85 | 14.58 | 7.78 to 21.23 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 31.43 | 19.90 | 14.49 to 26.82 | |
| encode/qr-alphanumeric | codeglyphx | jit | 32.50 | 14.67 | 6.23 to 19.98 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.41 | 9.37 | 1.16 to 17.23 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | 0.08 | 0.04 to 0.10 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.65 | 0.28 | 0.25 to 0.31 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.65 | 0.27 | 0.24 to 0.28 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.47 | 0.30 | 0.24 to 0.36 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.46 | 0.30 | 0.23 to 0.35 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.25 | 0.27 | 0.22 to 0.32 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.26 | 0.27 | 0.23 to 0.32 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.46 | 0.11 | 0.08 to 0.17 | |
| encode/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.45 | 0.11 | 0.06 to 0.16 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 33.78 | 25.43 | 18.86 to 30.92 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 34.32 | 26.63 | 18.81 to 31.17 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.38 | 0.50 | 0.03 to 1.14 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.38 | 0.44 | -0.05 to 0.70 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.67 | 0.12 | 0.06 to 0.18 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.11 | 0.06 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.06 | 0.09 | 0.05 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.10 | 0.04 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 31.80 | 13.59 | 11.78 to 20.25 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 31.40 | 39.75 | 31.98 to 45.40 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.79 | 6.34 | 1.01 to 14.83 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.01 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.01 | 0.01 | -0.01 to 0.03 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.45 | 0.03 | -0.02 to 0.08 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.45 | 0.03 | -0.02 to 0.06 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 33.53 | 53.26 | 51.39 to 55.38 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 34.54 | 52.49 | 45.13 to 58.10 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.60 | 0.47 | -0.03 to 1.04 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.32 | 0.52 | 0.09 to 0.88 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 34.63 | 52.20 | 46.08 to 55.68 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.74 | 4.43 | 4.38 to 4.47 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.74 | 3.11 | 3.08 to 3.14 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.23 | 0.16 | 0.12 to 0.20 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.24 | 0.16 | 0.13 to 0.20 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 33.11 | 6.87 | 4.08 to 13.17 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 33.53 | 6.38 | 1.93 to 8.91 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 31.33 | 28.92 | 25.11 to 34.44 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 32.24 | 48.51 | 45.97 to 53.68 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 218.43 | 49.52 | 38.72 to 59.58 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 94.27 | 19.47 | 13.31 to 30.25 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.20 | 0.74 | 0.69 to 0.78 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.22 | 0.60 | 0.57 to 0.67 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.12 | 0.97 to 1.19 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.50 | 0.31 | 0.23 to 0.38 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.51 | 0.31 | 0.23 to 0.40 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.54 | 0.13 | 0.04 to 0.19 | |
| decode-image/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.51 | 0.13 | 0.06 to 0.19 | |
| encode/qr-url | featherqr-jit | jit | 35.07 | 34.76 | 32.64 to 37.12 | |
| encode/qr-url | featherqr-jit-noavx | jit | 35.90 | 32.82 | 25.23 to 37.91 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.32 | 0.63 | 0.06 to 1.11 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.24 | 0.65 | 0.13 to 1.16 | |
| encode/qr-url | fast_qr-default | default | 0.67 | 0.17 | 0.14 to 0.20 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.16 | 0.14 to 0.20 | |
| encode/qr-url | zxingcpp-default | default | 1.06 | 0.23 | 0.19 to 0.27 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.23 | 0.18 to 0.27 | |
| encode/qr-url | zint-default | default | 1.02 | 0.16 | 0.11 to 0.22 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 1.02 | 0.16 | 0.13 to 0.20 | |
| encode/qr-url | zxingcpp-net | jit | 31.50 | 3.76 | 2.01 to 4.93 | |
| encode/qr-url | zxingcpp-net-own | jit | 31.88 | 3.53 | -2.15 to 10.79 | |
| encode/qr-url | zxing-net | jit | 32.19 | 21.56 | 15.02 to 24.31 | |
| encode/qr-url | qrcoder | jit | 33.13 | 12.14 | 6.74 to 18.86 | |
| encode/qr-url | qrcodegenerator | jit | 30.57 | 20.78 | 13.77 to 27.31 | |
| encode/qr-url | codeglyphx | jit | 32.19 | 15.14 | 11.27 to 19.20 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.38 | 14.63 | 9.48 to 21.90 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.10 | 0.06 to 0.15 | |
| encode/qr-url | qrcode-default | default | 0.66 | 0.36 | 0.35 to 0.39 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.36 | 0.34 to 0.38 | |
| encode/qr-url | gozxing-default | default | 1.47 | 0.45 | 0.35 to 0.51 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.46 | 0.43 | 0.40 to 0.51 | |
| encode/qr-url | go-qrcode-default | default | 1.26 | 0.46 | 0.42 to 0.50 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.26 | 0.46 | 0.40 to 0.50 | |
| encode/qr-url | go-qr-default | default | 1.48 | 0.14 | 0.07 to 0.23 | |
| encode/qr-url | go-qr-v3 | GOAMD64=v3 | 1.49 | 0.11 | 0.04 to 0.17 | |
| decode-matrix/qr-url | featherqr-jit | jit | 34.09 | 26.97 | 21.55 to 31.47 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 34.50 | 28.04 | 20.80 to 33.05 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.14 | 0.84 | 0.18 to 1.22 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.39 | 0.34 | -0.11 to 0.79 | |
| decode-matrix/qr-url | rqrr-default | default | 0.66 | 0.20 | 0.18 to 0.22 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.20 | 0.17 to 0.22 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.06 | 0.09 | 0.05 to 0.15 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.07 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-url | zxing-net | jit | 32.46 | 17.57 | 10.86 to 24.45 | |
| decode-matrix/qr-url | codeglyphx | jit | 31.21 | 49.27 | 46.20 to 54.57 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 91.08 | 5.57 | -3.24 to 14.40 | |
| decode-matrix/qr-url | quirc-default | default | 1.03 | 0.01 | -0.02 to 0.05 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 1.03 | 0.01 | -0.02 to 0.03 | |
| decode-matrix/qr-url | gozxing-default | default | 1.48 | 0.03 | -0.04 to 0.07 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.46 | 0.03 | -0.03 to 0.08 | |
| decode-image/qr-url | featherqr-jit | jit | 33.81 | 54.61 | 52.33 to 57.85 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 34.07 | 54.18 | 47.44 to 57.67 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.46 | 0.55 | -0.01 to 0.98 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.40 | 0.60 | 0.13 to 1.03 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 34.52 | 55.45 | 50.43 to 60.30 | |
| decode-image/qr-url | rqrr-default | default | 0.75 | 4.89 | 4.84 to 4.96 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.74 | 3.54 | 3.50 to 3.60 | |
| decode-image/qr-url | zxingcpp-default | default | 1.27 | 0.19 | 0.13 to 0.24 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.29 | 0.19 | 0.14 to 0.24 | |
| decode-image/qr-url | zxingcpp-net | jit | 34.17 | 6.03 | 1.77 to 8.52 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 33.36 | 6.91 | 3.93 to 12.43 | |
| decode-image/qr-url | zxing-net | jit | 32.18 | 33.73 | 26.15 to 38.36 | |
| decode-image/qr-url | codeglyphx | jit | 32.12 | 59.38 | 56.16 to 62.70 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 217.33 | 55.01 | 45.17 to 64.81 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 94.87 | 20.86 | 13.40 to 26.99 | |
| decode-image/qr-url | quirc-default | default | 1.22 | 0.82 | 0.76 to 0.86 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.24 | 0.69 | 0.63 to 0.73 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.31 | 1.25 to 1.42 | |
| decode-image/qr-url | gozxing-default | default | 1.50 | 0.36 | 0.31 to 0.42 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.48 | 0.36 | 0.31 to 0.41 | |
| decode-image/qr-url | go-qr-default | default | 1.51 | 0.17 | 0.10 to 0.23 | |
| decode-image/qr-url | go-qr-v3 | GOAMD64=v3 | 1.47 | 0.18 | 0.12 to 0.25 | |
| encode/qr-unicode | featherqr-jit | jit | 35.27 | 35.32 | 32.99 to 40.03 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 35.37 | 33.03 | 30.88 to 35.52 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.39 | 0.44 | -0.04 to 0.77 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.34 | 0.57 | 0.10 to 1.06 | |
| encode/qr-unicode | fast_qr-default | default | 0.67 | 0.18 | 0.14 to 0.21 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.67 | 0.18 | 0.15 to 0.21 | |
| encode/qr-unicode | zxingcpp-default | default | 1.07 | 0.29 | 0.24 to 0.33 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.29 | 0.23 to 0.36 | |
| encode/qr-unicode | zint-default | default | 1.03 | 0.22 | 0.19 to 0.26 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 1.03 | 0.21 | 0.18 to 0.24 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 32.17 | 21.40 | 15.63 to 24.16 | |
| encode/qr-unicode | qrcoder | jit | 31.99 | 13.37 | 11.91 to 15.00 | |
| encode/qr-unicode | qrcodegenerator | jit | 29.47 | 20.30 | 14.60 to 22.03 | |
| encode/qr-unicode | codeglyphx | jit | 31.98 | 17.81 | 16.86 to 22.31 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.10 | 14.15 | 5.07 to 20.21 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.12 | 0.08 to 0.16 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.44 | 0.63 | 0.58 to 0.68 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.45 | 0.61 | 0.56 to 0.66 | |
| encode/qr-unicode | go-qrcode-default | default | 1.28 | 0.72 | 0.66 to 0.77 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.29 | 0.68 | 0.62 to 0.72 | |
| encode/qr-unicode | go-qr-default | default | 1.49 | 0.18 | 0.12 to 0.24 | |
| encode/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.45 | 0.18 | 0.11 to 0.24 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 33.93 | 26.42 | 24.51 to 33.13 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 34.04 | 27.36 | 25.37 to 29.02 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.31 | 0.54 | -0.02 to 1.01 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.41 | 0.21 | -0.13 to 0.66 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.66 | 0.33 | 0.32 to 0.36 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.34 | 0.31 to 0.36 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.05 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.10 | 0.07 to 0.14 | |
| decode-matrix/qr-unicode | zxing-net | jit | 31.81 | 15.69 | 9.47 to 18.49 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 31.24 | 38.58 | 36.64 to 43.10 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 94.02 | 4.30 | -4.14 to 12.17 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.02 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.02 | 0.02 | -0.00 to 0.05 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.48 | 0.05 | -0.01 to 0.13 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.49 | 0.03 | -0.03 to 0.11 | |
| decode-image/qr-unicode | featherqr-jit | jit | 34.63 | 52.97 | 50.67 to 58.02 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 34.52 | 55.82 | 50.50 to 58.51 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.53 | 0.44 | 0.03 to 1.00 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.45 | 0.63 | 0.11 to 1.16 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 33.63 | 54.52 | 45.94 to 59.28 | |
| decode-image/qr-unicode | rqrr-default | default | 0.76 | 5.33 | 5.30 to 5.39 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.76 | 3.93 | 3.90 to 3.97 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.28 | 0.22 | 0.19 to 0.25 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.30 | 0.22 | 0.18 to 0.26 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 33.50 | 7.27 | 2.92 to 13.06 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 33.47 | 6.79 | -0.41 to 12.92 | |
| decode-image/qr-unicode | zxing-net | jit | 31.50 | 32.90 | 26.35 to 35.62 | |
| decode-image/qr-unicode | codeglyphx | jit | 32.33 | 47.47 | 41.17 to 49.78 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 217.88 | 59.01 | 49.44 to 70.75 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 93.42 | 22.63 | 16.29 to 30.78 | |
| decode-image/qr-unicode | quirc-default | default | 1.26 | 0.90 | 0.82 to 0.98 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.28 | 0.76 | 0.69 to 0.81 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.43 | 1.59 | 1.40 to 1.93 | |
| decode-image/qr-unicode | gozxing-default | default | 1.51 | 0.45 | 0.39 to 0.54 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.51 | 0.45 | 0.37 to 0.53 | |
| decode-image/qr-unicode | go-qr-default | default | 1.53 | 0.18 | 0.11 to 0.26 | |
| decode-image/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.51 | 0.17 | 0.10 to 0.24 | |
| encode/qr-wifi | featherqr-jit | jit | 35.58 | 34.43 | 26.67 to 38.12 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 35.84 | 32.11 | 29.68 to 36.94 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.40 | 0.67 | 0.10 to 1.19 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.37 | 0.62 | 0.19 to 1.04 | |
| encode/qr-wifi | fast_qr-default | default | 0.67 | 0.16 | 0.14 to 0.21 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.16 | 0.14 to 0.20 | |
| encode/qr-wifi | zxingcpp-default | default | 1.07 | 0.22 | 0.16 to 0.29 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.23 | 0.19 to 0.28 | |
| encode/qr-wifi | zint-default | default | 1.02 | 0.17 | 0.12 to 0.20 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 1.02 | 0.17 | 0.14 to 0.21 | |
| encode/qr-wifi | zxingcpp-net | jit | 33.01 | 3.22 | -0.53 to 9.03 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 32.07 | 2.96 | -1.25 to 8.23 | |
| encode/qr-wifi | zxing-net | jit | 31.77 | 23.37 | 18.72 to 27.13 | |
| encode/qr-wifi | qrcoder | jit | 33.21 | 13.38 | 8.19 to 16.90 | |
| encode/qr-wifi | qrcodegenerator | jit | 30.23 | 22.96 | 15.88 to 28.32 | |
| encode/qr-wifi | codeglyphx | jit | 31.92 | 16.42 | 13.97 to 22.09 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.90 | 13.23 | 6.97 to 18.41 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.10 | 0.07 to 0.14 | |
| encode/qr-wifi | qrcode-default | default | 0.66 | 0.36 | 0.34 to 0.39 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.65 | 0.36 | 0.34 to 0.38 | |
| encode/qr-wifi | gozxing-default | default | 1.46 | 0.46 | 0.40 to 0.51 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.45 | 0.46 | 0.39 to 0.54 | |
| encode/qr-wifi | go-qrcode-default | default | 1.26 | 0.46 | 0.41 to 0.51 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.26 | 0.45 | 0.39 to 0.49 | |
| encode/qr-wifi | go-qr-default | default | 1.47 | 0.15 | 0.09 to 0.21 | |
| encode/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.45 | 0.16 | 0.09 to 0.22 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 34.40 | 26.50 | 25.31 to 31.09 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 34.51 | 27.59 | 22.11 to 33.72 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.31 | 0.60 | 0.07 to 1.08 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.32 | 0.47 | -0.10 to 0.90 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.67 | 0.19 | 0.15 to 0.22 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.20 | 0.18 to 0.22 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.07 | 0.10 | 0.03 to 0.14 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/qr-wifi | zxing-net | jit | 32.49 | 17.64 | 11.20 to 19.89 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 31.38 | 37.93 | 35.16 to 39.81 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.56 | 7.71 | 2.88 to 14.17 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.02 | 0.03 | -0.00 to 0.07 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.02 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.49 | 0.03 | -0.03 to 0.10 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.47 | 0.02 | -0.03 to 0.09 | |
| decode-image/qr-wifi | featherqr-jit | jit | 34.61 | 54.11 | 48.31 to 58.22 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 33.76 | 52.77 | 50.54 to 56.41 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.50 | 0.48 | 0.04 to 0.92 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.40 | 0.48 | 0.12 to 1.04 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 34.28 | 54.75 | 46.92 to 59.36 | |
| decode-image/qr-wifi | rqrr-default | default | 0.75 | 4.88 | 4.81 to 5.01 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.75 | 3.50 | 3.47 to 3.58 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.26 | 0.18 | 0.14 to 0.24 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.28 | 0.19 | 0.16 to 0.25 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 33.68 | 6.69 | 0.37 to 9.59 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 33.64 | 6.33 | -0.40 to 10.78 | |
| decode-image/qr-wifi | zxing-net | jit | 31.58 | 34.03 | 31.90 to 39.30 | |
| decode-image/qr-wifi | codeglyphx | jit | 32.95 | 45.80 | 38.91 to 50.70 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 220.64 | 49.29 | 38.21 to 63.18 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 93.39 | 23.58 | 16.03 to 35.07 | |
| decode-image/qr-wifi | quirc-default | default | 1.22 | 0.80 | 0.76 to 0.83 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.23 | 0.68 | 0.65 to 0.71 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.36 | 1.32 | 1.22 to 1.40 | |
| decode-image/qr-wifi | gozxing-default | default | 1.50 | 0.37 | 0.31 to 0.41 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.49 | 0.35 | 0.29 to 0.42 | |
| decode-image/qr-wifi | go-qr-default | default | 1.52 | 0.15 | 0.08 to 0.24 | |
| decode-image/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.49 | 0.15 | 0.08 to 0.21 | |
| encode/microqr-numeric | featherqr-jit | jit | 35.84 | 18.44 | 13.16 to 23.80 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 35.94 | 15.74 | 11.36 to 18.97 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.43 | 0.01 | -0.30 to 0.49 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.31 | 0.16 | -0.28 to 0.64 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.06 | 0.05 | 0.00 to 0.09 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.05 | 0.02 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 1.02 | 0.04 | -0.01 to 0.08 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 1.02 | 0.04 | 0.00 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 31.89 | 3.19 | -1.00 to 5.21 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 31.79 | 3.44 | -1.62 to 6.81 | |
| encode/microqr-numeric | qrcoder | jit | 31.70 | 10.99 | 9.58 to 13.80 | |
| encode/microqr-numeric | codeglyphx | jit | 32.77 | 6.08 | 0.96 to 12.03 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.01 | -0.02 to 0.03 | |
| encode/microqr-numeric | qrcode-default | default | 0.66 | 0.01 | -0.01 to 0.03 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.65 | 0.02 | -0.00 to 0.04 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 33.77 | 20.10 | 15.87 to 25.60 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 34.06 | 19.24 | 13.52 to 24.09 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.37 | 0.06 | -0.39 to 0.51 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.42 | -0.11 | -0.39 to 0.36 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.05 | 0.10 | 0.05 to 0.13 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 31.59 | 22.85 | 20.97 to 25.30 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 33.99 | 44.82 | 41.22 to 46.84 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 34.12 | 44.41 | 36.91 to 48.68 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.36 | 0.18 | -0.24 to 0.54 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.37 | 0.15 | -0.31 to 0.45 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.11 | 0.23 | 0.19 to 0.28 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.12 | 0.21 | 0.19 to 0.27 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 33.32 | 6.64 | 1.27 to 9.97 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 33.32 | 6.67 | 5.03 to 8.47 | |
| decode-image/microqr-numeric | codeglyphx | jit | 33.56 | 32.17 | 26.02 to 36.31 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 181.23 | 30.97 | 21.59 to 42.74 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 36.02 | 18.08 | 12.15 to 24.47 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.88 | 16.21 | 14.20 to 17.85 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.36 | 0.10 | -0.64 to 0.62 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.38 | 0.14 | -0.35 to 0.60 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.05 | 0.05 | 0.02 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.06 | 0.02 to 0.10 | |
| encode/microqr-alphanumeric | zint-default | default | 1.02 | 0.04 | -0.00 to 0.08 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.02 | 0.03 | 0.00 to 0.07 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 31.47 | 3.74 | 1.79 to 6.07 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 33.18 | 1.85 | -3.97 to 5.54 | |
| encode/microqr-alphanumeric | qrcoder | jit | 32.49 | 10.46 | 4.08 to 12.77 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 32.81 | 6.60 | 2.42 to 11.39 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | 0.02 | -0.01 to 0.06 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 34.26 | 19.84 | 12.19 to 25.86 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.62 | 19.52 | 12.28 to 24.42 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.33 | 0.34 | -0.25 to 0.80 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.41 | 0.08 | -0.37 to 0.54 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.07 | 0.09 | 0.04 to 0.13 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.09 | 0.05 to 0.14 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 34.75 | 21.08 | 16.20 to 28.70 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 33.31 | 46.68 | 43.24 to 49.19 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 34.47 | 44.45 | 36.92 to 48.87 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.39 | 0.30 | -0.29 to 0.84 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.35 | 0.13 | -0.41 to 0.53 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.13 | 0.24 | 0.19 to 0.30 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.13 | 0.23 | 0.19 to 0.27 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 33.41 | 6.78 | 4.19 to 10.27 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 34.50 | 6.81 | 2.22 to 13.57 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 33.75 | 35.11 | 26.91 to 39.23 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 182.79 | 36.93 | 23.95 to 50.54 | |
| encode/microqr-byte | featherqr-jit | jit | 36.34 | 18.12 | 10.99 to 24.27 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 36.33 | 15.08 | 7.87 to 21.54 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.28 | 0.16 | -0.32 to 0.46 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.31 | 0.18 | -0.21 to 0.63 | |
| encode/microqr-byte | zxingcpp-default | default | 1.04 | 0.07 | 0.03 to 0.10 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.04 | 0.06 | 0.03 to 0.09 | |
| encode/microqr-byte | zint-default | default | 1.01 | 0.03 | 0.01 to 0.06 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 1.01 | 0.03 | -0.01 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 31.95 | 2.75 | -3.17 to 9.47 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 32.58 | 2.67 | -4.39 to 4.54 | |
| encode/microqr-byte | qrcoder | jit | 31.53 | 14.40 | 11.16 to 19.72 | |
| encode/microqr-byte | codeglyphx | jit | 34.30 | 8.22 | 1.80 to 12.04 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.01 | -0.04 to 0.06 | |
| encode/microqr-byte | qrcode-default | default | 0.66 | 0.02 | -0.01 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.66 | 0.03 | -0.01 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 34.88 | 19.85 | 13.08 to 23.51 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 34.76 | 19.91 | 12.85 to 22.33 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.37 | 0.23 | -0.32 to 0.66 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.37 | 0.00 | -0.32 to 0.48 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.06 | 0.11 | 0.06 to 0.15 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.09 | 0.05 to 0.14 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 32.02 | 22.02 | 15.20 to 26.00 | |
| decode-image/microqr-byte | featherqr-jit | jit | 34.46 | 43.86 | 41.17 to 46.01 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 34.58 | 45.75 | 43.20 to 51.17 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.37 | 0.26 | -0.15 to 0.58 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.49 | 0.12 | -0.44 to 0.64 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.14 | 0.25 | 0.18 to 0.31 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.14 | 0.23 | 0.18 to 0.27 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 34.15 | 6.80 | -0.33 to 12.16 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 33.82 | 6.69 | 2.05 to 8.89 | |
| decode-image/microqr-byte | codeglyphx | jit | 32.93 | 35.03 | 27.12 to 37.96 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 182.00 | 42.24 | 30.58 to 53.55 | |
| encode/rmqr-numeric | featherqr-jit | jit | 35.83 | 20.34 | 18.61 to 24.50 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 36.10 | 19.13 | 12.30 to 23.91 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.54 | -0.01 | -0.60 to 0.56 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.41 | 0.06 | -0.42 to 0.48 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.05 | 0.06 | 0.02 to 0.10 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.06 | 0.02 to 0.09 | |
| encode/rmqr-numeric | zint-default | default | 1.02 | 0.04 | -0.01 to 0.07 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 1.02 | 0.03 | -0.00 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 31.76 | 4.01 | 0.60 to 7.37 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 32.60 | 2.64 | -3.57 to 7.85 | |
| encode/rmqr-numeric | codeglyphx | jit | 32.43 | 7.57 | 5.84 to 12.39 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 33.31 | 22.21 | 14.68 to 26.53 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 34.31 | 22.12 | 15.09 to 25.08 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.43 | -0.03 | -0.39 to 0.43 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.38 | 0.06 | -0.29 to 0.59 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.09 | 0.08 | 0.02 to 0.15 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.08 | 0.09 | 0.05 to 0.13 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 32.11 | 20.14 | 17.73 to 24.68 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 33.93 | 46.69 | 43.33 to 52.91 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 34.15 | 48.81 | 44.47 to 54.14 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.55 | -0.07 | -0.47 to 0.47 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.47 | -0.04 | -0.46 to 0.43 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.16 | 0.25 | 0.21 to 0.29 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 1.15 | 0.26 | 0.22 to 0.29 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 33.36 | 6.73 | 0.18 to 12.25 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 33.24 | 7.27 | 0.69 to 12.35 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 34.91 | 22.47 | 15.50 to 27.08 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.56 | 19.19 | 16.01 to 21.59 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.38 | 0.29 | -0.44 to 0.71 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.27 | 0.16 | -0.36 to 0.64 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.05 | 0.00 to 0.13 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.07 | 0.03 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.03 | 0.02 | -0.01 to 0.09 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 1.02 | 0.03 | -0.00 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 31.95 | 3.97 | 1.22 to 9.95 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 32.19 | 3.71 | -3.15 to 8.51 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 32.36 | 7.16 | 5.53 to 11.11 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 34.07 | 19.59 | 12.85 to 21.71 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 33.96 | 23.07 | 16.16 to 29.55 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.38 | 0.04 | -0.46 to 0.57 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.34 | -0.01 | -0.37 to 0.33 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.06 | 0.08 | 0.04 to 0.12 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.09 | 0.07 to 0.12 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 31.08 | 20.60 | 19.22 to 21.71 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 34.20 | 46.08 | 39.31 to 50.44 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 34.39 | 48.37 | 43.87 to 51.46 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.41 | 0.27 | -0.33 to 0.68 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.50 | 0.13 | -0.44 to 0.63 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.23 | 0.39 | 0.35 to 0.44 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.23 | 0.38 | 0.34 to 0.42 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 32.75 | 7.05 | 5.44 to 13.34 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 33.06 | 6.98 | 2.32 to 13.21 | |
| encode/rmqr-byte | featherqr-jit | jit | 35.31 | 24.67 | 19.81 to 29.89 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 36.37 | 18.67 | 12.89 to 20.94 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.45 | 0.12 | -0.26 to 0.60 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.40 | 0.28 | -0.23 to 0.86 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.06 | 0.10 | 0.07 to 0.13 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.10 | 0.07 to 0.13 | |
| encode/rmqr-byte | zint-default | default | 1.02 | 0.06 | 0.02 to 0.08 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 1.02 | 0.07 | 0.03 to 0.10 | |
| encode/rmqr-byte | zxingcpp-net | jit | 31.69 | 4.30 | -1.73 to 10.77 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 31.99 | 4.22 | -0.71 to 10.00 | |
| encode/rmqr-byte | codeglyphx | jit | 33.17 | 11.71 | 5.03 to 16.99 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 34.59 | 21.39 | 15.19 to 27.68 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 34.84 | 22.76 | 18.47 to 25.90 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.36 | 0.13 | -0.38 to 0.62 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.48 | 0.02 | -0.48 to 0.53 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.08 | 0.10 | 0.07 to 0.15 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.06 | 0.12 | 0.08 to 0.14 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 32.01 | 23.29 | 16.51 to 29.80 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 34.32 | 50.72 | 43.19 to 56.22 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 34.93 | 51.60 | 44.35 to 56.84 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.58 | 0.44 | -0.19 to 0.79 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.65 | 0.20 | -0.30 to 0.63 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.57 | 0.77 | 0.70 to 0.88 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.59 | 0.76 | 0.69 to 0.84 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 33.55 | 7.40 | 0.64 to 10.01 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 34.17 | 7.11 | 0.69 to 13.44 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 69.06 (33.88) | 68.17 (32.10) | 3.01 (0.65) | 2.72 (0.44) | 0.81 (0.15) | 0.80 (0.15) | 1.20 (0.14) | 1.19 (0.14) | 1.12 (0.10) | 1.13 (0.11) | 35.17 (2.90) | 35.61 (3.85) | 52.48 (20.40) | 46.25 (14.07) | 50.25 (20.16) | 45.10 (12.02) | 100.55 (9.59) | 1.13 (0.06) | 0.84 (0.18) | 0.83 (0.18) | 1.68 (0.23) | 1.66 (0.20) | 1.46 (0.19) | 1.46 (0.17) | 1.58 (0.09) | 1.57 (0.09) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 60.01 (26.06) | 61.44 (26.76) | 2.94 (0.44) | 2.81 (0.47) |  |  | 1.14 (0.10) | 1.14 (0.09) |  |  |  |  | 46.08 (14.49) |  |  | 71.71 (39.74) | 95.08 (4.72) |  |  |  | 1.48 (0.02) | 1.46 (-0.00) |  |  |  |  | 0.72 (0.07) | 0.72 (0.07) | 1.02 (0.01) | 1.02 (0.01) |  |  |  |
| decode-image/qr-numeric | 84.17 (50.40) | 85.08 (50.88) | 3.04 (0.54) | 3.08 (0.66) |  |  | 1.38 (0.21) | 1.40 (0.23) |  |  | 40.16 (6.62) | 40.70 (6.77) | 58.54 (26.77) |  |  | 83.50 (51.11) | 112.54 (17.63) |  |  |  | 1.74 (0.25) | 1.72 (0.26) |  |  | 1.61 (0.13) | 1.58 (0.11) | 4.33 (3.61) | 3.22 (2.51) | 1.72 (0.58) | 1.63 (0.49) | 83.25 (49.40) | 265.31 (47.25) | 3.11 (0.89) |
| encode/qr-alphanumeric | 69.91 (34.80) | 68.39 (32.90) | 2.85 (0.52) | 2.82 (0.49) | 0.82 (0.16) | 0.81 (0.15) | 1.24 (0.18) | 1.24 (0.18) | 1.16 (0.13) | 1.15 (0.12) | 35.40 (3.62) | 35.71 (3.55) | 52.70 (20.94) | 46.42 (14.58) | 51.34 (19.90) | 47.18 (14.67) | 98.78 (9.37) | 1.13 (0.08) | 0.93 (0.28) | 0.92 (0.27) | 1.78 (0.30) | 1.76 (0.30) | 1.53 (0.27) | 1.53 (0.27) | 1.57 (0.11) | 1.56 (0.11) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 59.21 (25.43) | 60.95 (26.63) | 2.88 (0.50) | 2.83 (0.44) |  |  | 1.14 (0.09) | 1.16 (0.10) |  |  |  |  | 45.39 (13.59) |  |  | 71.16 (39.75) | 96.13 (6.34) |  |  |  | 1.48 (0.03) | 1.47 (0.03) |  |  |  |  | 0.79 (0.12) | 0.78 (0.11) | 1.03 (0.01) | 1.02 (0.01) |  |  |  |
| decode-image/qr-alphanumeric | 86.78 (53.26) | 87.03 (52.49) | 3.07 (0.47) | 2.84 (0.52) |  |  | 1.39 (0.16) | 1.40 (0.16) |  |  | 39.98 (6.87) | 39.91 (6.38) | 60.25 (28.92) |  |  | 80.75 (48.51) | 113.74 (19.47) |  |  |  | 1.82 (0.31) | 1.82 (0.31) |  |  | 1.67 (0.13) | 1.64 (0.13) | 5.17 (4.43) | 3.84 (3.11) | 1.93 (0.74) | 1.82 (0.60) | 86.82 (52.20) | 267.96 (49.52) | 3.45 (1.12) |
| encode/qr-url | 69.82 (34.76) | 68.72 (32.82) | 2.94 (0.63) | 2.89 (0.65) | 0.84 (0.17) | 0.82 (0.16) | 1.28 (0.23) | 1.28 (0.23) | 1.19 (0.16) | 1.18 (0.16) | 35.26 (3.76) | 35.41 (3.53) | 53.74 (21.56) | 45.27 (12.14) | 51.35 (20.78) | 47.34 (15.14) | 102.01 (14.63) | 1.16 (0.10) | 1.02 (0.36) | 1.02 (0.36) | 1.91 (0.45) | 1.89 (0.43) | 1.72 (0.46) | 1.72 (0.46) | 1.62 (0.14) | 1.60 (0.11) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 61.06 (26.97) | 62.54 (28.04) | 2.98 (0.84) | 2.73 (0.34) |  |  | 1.15 (0.09) | 1.16 (0.09) |  |  |  |  | 50.03 (17.57) |  |  | 80.48 (49.27) | 96.65 (5.57) |  |  |  | 1.51 (0.03) | 1.49 (0.03) |  |  |  |  | 0.86 (0.20) | 0.86 (0.20) | 1.04 (0.01) | 1.04 (0.01) |  |  |  |
| decode-image/qr-url | 88.42 (54.61) | 88.25 (54.18) | 3.00 (0.55) | 3.00 (0.60) |  |  | 1.45 (0.19) | 1.48 (0.19) |  |  | 40.21 (6.03) | 40.28 (6.91) | 65.92 (33.73) |  |  | 91.50 (59.38) | 115.73 (20.86) |  |  |  | 1.85 (0.36) | 1.84 (0.36) |  |  | 1.67 (0.17) | 1.65 (0.18) | 5.64 (4.89) | 4.28 (3.54) | 2.04 (0.82) | 1.93 (0.69) | 89.97 (55.45) | 272.34 (55.01) | 3.65 (1.31) |
| encode/qr-unicode | 70.59 (35.32) | 68.39 (33.03) | 2.83 (0.44) | 2.92 (0.57) | 0.86 (0.18) | 0.85 (0.18) | 1.36 (0.29) | 1.35 (0.29) | 1.25 (0.22) | 1.24 (0.21) | rejected | rejected | 53.58 (21.40) | 45.36 (13.37) | 49.78 (20.30) | 49.79 (17.81) | 104.25 (14.15) | 1.18 (0.12) | rejected | rejected | 2.07 (0.63) | 2.06 (0.61) | 2.00 (0.72) | 1.96 (0.68) | 1.67 (0.18) | 1.63 (0.18) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 60.36 (26.42) | 61.41 (27.36) | 2.85 (0.54) | 2.62 (0.21) |  |  | 1.17 (0.11) | 1.16 (0.10) |  |  |  |  | 47.49 (15.69) |  |  | 69.81 (38.58) | 98.33 (4.30) |  |  |  | 1.52 (0.05) | 1.52 (0.03) |  |  |  |  | 1.00 (0.33) | 0.99 (0.34) | 1.04 (0.02) | 1.05 (0.02) |  |  |  |
| decode-image/qr-unicode | 87.59 (52.97) | 90.35 (55.82) | 2.98 (0.44) | 3.09 (0.63) |  |  | 1.50 (0.22) | 1.52 (0.22) |  |  | 40.77 (7.27) | 40.26 (6.79) | 64.39 (32.90) |  |  | 79.80 (47.47) | 116.04 (22.63) |  |  |  | 1.96 (0.45) | 1.96 (0.45) |  |  | 1.71 (0.18) | 1.68 (0.17) | 6.09 (5.33) | 4.69 (3.93) | 2.16 (0.90) | 2.03 (0.76) | 88.15 (54.52) | 276.89 (59.01) | 4.02 (1.59) |
| encode/qr-wifi | 70.01 (34.43) | 67.95 (32.11) | 3.07 (0.67) | 2.99 (0.62) | 0.84 (0.16) | 0.82 (0.16) | 1.29 (0.22) | 1.28 (0.23) | 1.19 (0.17) | 1.19 (0.17) | 36.23 (3.22) | 35.03 (2.96) | 55.14 (23.37) | 46.59 (13.38) | 53.19 (22.96) | 48.34 (16.42) | 101.14 (13.23) | 1.16 (0.10) | 1.02 (0.36) | 1.01 (0.36) | 1.93 (0.46) | 1.92 (0.46) | 1.72 (0.46) | 1.71 (0.45) | 1.63 (0.15) | 1.61 (0.16) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 60.90 (26.50) | 62.10 (27.59) | 2.90 (0.60) | 2.79 (0.47) |  |  | 1.17 (0.10) | 1.16 (0.10) |  |  |  |  | 50.13 (17.64) |  |  | 69.32 (37.93) | 97.27 (7.71) |  |  |  | 1.52 (0.03) | 1.50 (0.02) |  |  |  |  | 0.86 (0.19) | 0.86 (0.20) | 1.05 (0.03) | 1.04 (0.02) |  |  |  |
| decode-image/qr-wifi | 88.72 (54.11) | 86.52 (52.77) | 2.98 (0.48) | 2.88 (0.48) |  |  | 1.45 (0.18) | 1.47 (0.19) |  |  | 40.37 (6.69) | 39.98 (6.33) | 65.61 (34.03) |  |  | 78.75 (45.80) | 116.97 (23.58) |  |  |  | 1.87 (0.37) | 1.84 (0.35) |  |  | 1.67 (0.15) | 1.65 (0.15) | 5.63 (4.88) | 4.26 (3.50) | 2.03 (0.80) | 1.91 (0.68) | 89.03 (54.75) | 269.93 (49.29) | 3.69 (1.32) |
| encode/microqr-numeric | 54.28 (18.44) | 51.67 (15.74) | 2.43 (0.01) | 2.47 (0.16) |  |  | 1.11 (0.05) | 1.10 (0.05) | 1.06 (0.04) | 1.05 (0.04) | 35.08 (3.19) | 35.23 (3.44) |  | 42.69 (10.99) |  | 38.85 (6.08) |  | 1.06 (0.01) | 0.67 (0.01) | 0.67 (0.02) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 53.87 (20.10) | 53.31 (19.24) | 2.42 (0.06) | 2.31 (-0.11) |  |  | 1.14 (0.10) | 1.14 (0.09) |  |  |  |  |  |  |  | 54.44 (22.85) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 78.81 (44.82) | 78.53 (44.41) | 2.55 (0.18) | 2.53 (0.15) |  |  | 1.34 (0.23) | 1.33 (0.21) |  |  | 39.95 (6.64) | 39.98 (6.67) |  |  |  | 65.73 (32.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 212.21 (30.97) |  |
| encode/microqr-alphanumeric | 54.09 (18.08) | 52.09 (16.21) | 2.46 (0.10) | 2.52 (0.14) |  |  | 1.11 (0.05) | 1.11 (0.06) | 1.05 (0.04) | 1.05 (0.03) | 35.21 (3.74) | 35.03 (1.85) |  | 42.95 (10.46) |  | 39.41 (6.60) |  | 1.07 (0.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 54.10 (19.84) | 55.14 (19.52) | 2.67 (0.34) | 2.49 (0.08) |  |  | 1.15 (0.09) | 1.15 (0.09) |  |  |  |  |  |  |  | 55.83 (21.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 79.99 (46.68) | 78.92 (44.45) | 2.69 (0.30) | 2.48 (0.13) |  |  | 1.37 (0.24) | 1.36 (0.23) |  |  | 40.19 (6.78) | 41.31 (6.81) |  |  |  | 68.86 (35.11) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 219.72 (36.93) |  |
| encode/microqr-byte | 54.46 (18.12) | 51.41 (15.08) | 2.44 (0.16) | 2.50 (0.18) |  |  | 1.11 (0.07) | 1.10 (0.06) | 1.05 (0.03) | 1.04 (0.03) | 34.71 (2.75) | 35.26 (2.67) |  | 45.93 (14.40) |  | 42.52 (8.22) |  | 1.08 (0.01) | 0.68 (0.02) | 0.69 (0.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 54.72 (19.85) | 54.66 (19.91) | 2.60 (0.23) | 2.37 (0.00) |  |  | 1.17 (0.11) | 1.15 (0.09) |  |  |  |  |  |  |  | 54.04 (22.02) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 78.32 (43.86) | 80.33 (45.75) | 2.63 (0.26) | 2.61 (0.12) |  |  | 1.39 (0.25) | 1.37 (0.23) |  |  | 40.95 (6.80) | 40.51 (6.69) |  |  |  | 67.96 (35.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 224.24 (42.24) |  |
| encode/rmqr-numeric | 56.16 (20.34) | 55.23 (19.13) | 2.53 (-0.01) | 2.47 (0.06) |  |  | 1.11 (0.06) | 1.10 (0.06) | 1.06 (0.04) | 1.05 (0.03) | 35.77 (4.01) | 35.24 (2.64) |  |  |  | 40.00 (7.57) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 55.52 (22.21) | 56.43 (22.12) | 2.40 (-0.03) | 2.44 (0.06) |  |  | 1.16 (0.08) | 1.17 (0.09) |  |  |  |  |  |  |  | 52.25 (20.14) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 80.62 (46.69) | 82.96 (48.81) | 2.48 (-0.07) | 2.43 (-0.04) |  |  | 1.41 (0.25) | 1.41 (0.26) |  |  | 40.08 (6.73) | 40.51 (7.27) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 57.39 (22.47) | 54.75 (19.19) | 2.67 (0.29) | 2.44 (0.16) |  |  | 1.12 (0.05) | 1.12 (0.07) | 1.06 (0.02) | 1.05 (0.03) | 35.92 (3.97) | 35.90 (3.71) |  |  |  | 39.52 (7.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 53.67 (19.59) | 57.04 (23.07) | 2.42 (0.04) | 2.34 (-0.01) |  |  | 1.14 (0.08) | 1.14 (0.09) |  |  |  |  |  |  |  | 51.69 (20.60) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 80.28 (46.08) | 82.76 (48.37) | 2.68 (0.27) | 2.63 (0.13) |  |  | 1.62 (0.39) | 1.61 (0.38) |  |  | 39.81 (7.05) | 40.04 (6.98) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 59.98 (24.67) | 55.04 (18.67) | 2.57 (0.12) | 2.68 (0.28) |  |  | 1.16 (0.10) | 1.16 (0.10) | 1.08 (0.06) | 1.09 (0.07) | 35.99 (4.30) | 36.20 (4.22) |  |  |  | 44.88 (11.71) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 55.98 (21.39) | 57.60 (22.76) | 2.49 (0.13) | 2.50 (0.02) |  |  | 1.18 (0.10) | 1.18 (0.12) |  |  |  |  |  |  |  | 55.31 (23.29) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 85.04 (50.72) | 86.52 (51.60) | 3.02 (0.44) | 2.85 (0.20) |  |  | 2.34 (0.77) | 2.35 (0.76) |  |  | 40.95 (7.40) | 41.28 (7.11) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
