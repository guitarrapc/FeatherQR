5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 26.92 | 25.21 | 20.35 to 27.80 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 27.82 | 23.80 | 21.24 to 25.54 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.98 | 0.24 | -0.12 to 0.67 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.97 | 0.19 | -0.22 to 0.72 | |
| encode/qr-numeric | fast_qr-default | default | 0.56 | 0.12 | 0.10 to 0.14 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.12 | 0.10 to 0.13 | |
| encode/qr-numeric | zxingcpp-default | default | 0.87 | 0.13 | 0.12 to 0.15 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.12 | 0.11 to 0.14 | |
| encode/qr-numeric | zint-default | default | 0.85 | 0.09 | 0.06 to 0.11 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 0.85 | 0.09 | 0.07 to 0.12 | |
| encode/qr-numeric | zxingcpp-net | jit | 25.36 | 5.55 | -0.50 to 7.58 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 25.86 | 5.09 | -1.57 to 7.66 | |
| encode/qr-numeric | zxing-net | jit | 24.61 | 14.51 | 9.48 to 15.67 | |
| encode/qr-numeric | qrcoder | jit | 25.52 | 12.63 | 8.20 to 17.41 | |
| encode/qr-numeric | qrcodegenerator | jit | 23.64 | 14.23 | 9.39 to 17.40 | |
| encode/qr-numeric | codeglyphx | jit | 25.60 | 9.11 | 4.37 to 14.27 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 70.71 | 8.42 | 5.29 to 14.71 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.06 | 0.03 to 0.08 | |
| encode/qr-numeric | qrcode-default | default | 0.54 | 0.14 | 0.12 to 0.16 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.54 | 0.14 | 0.13 to 0.16 | |
| encode/qr-numeric | gozxing-default | default | 1.13 | 0.15 | 0.10 to 0.20 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.15 | 0.13 | 0.06 to 0.18 | |
| encode/qr-numeric | go-qrcode-default | default | 0.96 | 0.16 | 0.10 to 0.21 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 0.97 | 0.14 | 0.08 to 0.19 | |
| encode/qr-numeric | go-qr-default | default | 1.16 | 0.05 | 0.00 to 0.13 | |
| encode/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.14 | 0.06 | -0.00 to 0.12 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 27.19 | 18.86 | 14.64 to 22.94 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 27.50 | 19.71 | 15.78 to 22.50 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.91 | 0.37 | -0.01 to 0.70 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.90 | 0.27 | -0.11 to 0.68 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.56 | 0.06 | 0.05 to 0.12 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.06 | 0.04 to 0.08 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.88 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.09 | 0.07 to 0.11 | |
| decode-matrix/qr-numeric | zxing-net | jit | 25.80 | 9.02 | 6.31 to 13.76 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 25.39 | 30.53 | 27.49 to 33.99 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 73.94 | 4.96 | -1.10 to 11.52 | |
| decode-matrix/qr-numeric | quirc-default | default | 0.87 | 0.00 | -0.03 to 0.05 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.85 | 0.01 | -0.03 to 0.06 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.14 | 0.02 | -0.05 to 0.07 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.14 | 0.03 | -0.03 to 0.09 | |
| decode-image/qr-numeric | featherqr-jit | jit | 26.80 | 37.35 | 34.99 to 41.48 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 27.12 | 37.52 | 34.66 to 42.41 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.05 | 0.29 | -0.20 to 0.64 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.90 | 0.49 | 0.02 to 0.80 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 26.84 | 37.25 | 32.06 to 41.57 | |
| decode-image/qr-numeric | rqrr-default | default | 0.60 | 2.93 | 2.91 to 2.95 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.60 | 1.94 | 1.92 to 1.96 | |
| decode-image/qr-numeric | zxingcpp-default | default | 0.98 | 0.20 | 0.17 to 0.24 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.97 | 0.20 | 0.17 to 0.22 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 26.73 | 7.88 | 3.32 to 11.15 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 27.26 | 5.53 | 0.42 to 9.59 | |
| decode-image/qr-numeric | zxing-net | jit | 25.71 | 19.77 | 15.28 to 23.60 | |
| decode-image/qr-numeric | codeglyphx | jit | 27.06 | 37.39 | 33.33 to 42.41 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 171.22 | 34.79 | 22.90 to 46.65 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.10 | 12.04 | 6.21 to 18.92 | |
| decode-image/qr-numeric | quirc-default | default | 0.95 | 0.42 | 0.38 to 0.45 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.94 | 0.34 | 0.31 to 0.36 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.90 | 0.67 | 0.57 to 0.73 | |
| decode-image/qr-numeric | gozxing-default | default | 1.15 | 0.19 | 0.13 to 0.25 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.16 | 0.19 | 0.12 to 0.26 | |
| decode-image/qr-numeric | go-qr-default | default | 1.17 | 0.11 | 0.05 to 0.16 | |
| decode-image/qr-numeric | go-qr-v3 | GOAMD64=v3 | 1.17 | 0.09 | 0.02 to 0.14 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 27.39 | 25.77 | 20.81 to 29.29 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 27.98 | 25.36 | 22.50 to 29.11 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.92 | 0.44 | -0.07 to 0.78 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.95 | 0.29 | -0.07 to 0.73 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.55 | 0.14 | 0.11 to 0.16 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.54 | 0.13 | 0.12 to 0.15 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.87 | 0.17 | 0.13 to 0.20 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.87 | 0.16 | 0.14 to 0.18 | |
| encode/qr-alphanumeric | zint-default | default | 0.86 | 0.13 | 0.11 to 0.16 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.86 | 0.12 | 0.10 to 0.15 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 26.40 | 2.41 | -1.86 to 4.62 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 27.48 | 1.22 | -2.68 to 4.55 | |
| encode/qr-alphanumeric | zxing-net | jit | 26.74 | 16.18 | 10.19 to 20.34 | |
| encode/qr-alphanumeric | qrcoder | jit | 26.64 | 13.08 | 7.89 to 17.53 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 24.25 | 14.93 | 10.91 to 18.42 | |
| encode/qr-alphanumeric | codeglyphx | jit | 26.19 | 9.78 | 4.96 to 15.77 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.51 | 8.78 | 3.03 to 13.17 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.89 | 0.08 | 0.05 to 0.11 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.55 | 0.21 | 0.19 to 0.23 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.21 | 0.19 to 0.23 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.12 | 0.22 | 0.17 to 0.27 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.14 | 0.22 | 0.16 to 0.27 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 0.98 | 0.20 | 0.14 to 0.25 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 0.95 | 0.23 | 0.17 to 0.28 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.15 | 0.08 | 0.03 to 0.12 | |
| encode/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.15 | 0.08 | 0.05 to 0.13 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 27.31 | 19.47 | 13.98 to 24.37 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 27.28 | 19.38 | 15.24 to 24.40 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.87 | 0.48 | -0.13 to 0.69 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.94 | 0.20 | -0.20 to 0.60 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.55 | 0.10 | 0.08 to 0.12 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.10 | 0.08 to 0.11 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.88 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.87 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 25.39 | 9.45 | 4.74 to 13.27 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 26.19 | 30.38 | 25.21 to 34.27 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.77 | 4.95 | 0.82 to 9.27 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 0.86 | 0.01 | -0.01 to 0.03 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.85 | 0.01 | -0.02 to 0.03 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.14 | 0.03 | -0.03 to 0.08 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.14 | 0.03 | -0.02 to 0.08 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 27.68 | 40.14 | 35.66 to 43.36 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 27.18 | 40.37 | 36.24 to 43.85 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.37 | -0.03 to 0.82 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.88 | 0.39 | -0.07 to 0.69 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 25.89 | 40.62 | 36.97 to 43.43 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.63 | 3.60 | 3.57 to 3.62 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.62 | 2.39 | 2.38 to 2.41 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.02 | 0.16 | 0.14 to 0.18 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.02 | 0.16 | 0.15 to 0.18 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 25.89 | 5.63 | 3.39 to 9.59 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 26.43 | 5.17 | 0.55 to 10.09 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 24.50 | 20.43 | 17.60 to 23.41 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 25.15 | 38.61 | 36.43 to 42.30 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 169.56 | 35.96 | 29.36 to 44.46 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.23 | 15.91 | 9.34 to 21.56 | |
| decode-image/qr-alphanumeric | quirc-default | default | 0.99 | 0.53 | 0.50 to 0.56 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.99 | 0.43 | 0.40 to 0.45 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.95 | 0.81 | 0.77 to 0.86 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.17 | 0.22 | 0.16 to 0.28 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.17 | 0.23 | 0.18 to 0.29 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.18 | 0.10 | 0.05 to 0.16 | |
| decode-image/qr-alphanumeric | go-qr-v3 | GOAMD64=v3 | 1.19 | 0.10 | 0.05 to 0.15 | |
| encode/qr-url | featherqr-jit | jit | 27.24 | 26.42 | 24.66 to 31.14 | |
| encode/qr-url | featherqr-jit-noavx | jit | 27.99 | 24.71 | 18.87 to 28.82 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.89 | 0.61 | 0.25 to 0.90 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.92 | 0.53 | 0.22 to 0.78 | |
| encode/qr-url | fast_qr-default | default | 0.55 | 0.15 | 0.12 to 0.17 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.15 | 0.12 to 0.17 | |
| encode/qr-url | zxingcpp-default | default | 0.88 | 0.20 | 0.18 to 0.23 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.20 | 0.18 to 0.22 | |
| encode/qr-url | zint-default | default | 0.86 | 0.16 | 0.13 to 0.18 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 0.86 | 0.15 | 0.13 to 0.17 | |
| encode/qr-url | zxingcpp-net | jit | 25.44 | 3.02 | 0.74 to 7.12 | |
| encode/qr-url | zxingcpp-net-own | jit | 26.07 | 5.14 | -1.18 to 8.62 | |
| encode/qr-url | zxing-net | jit | 25.23 | 15.12 | 10.95 to 18.70 | |
| encode/qr-url | qrcoder | jit | 25.42 | 13.56 | 9.12 to 18.09 | |
| encode/qr-url | qrcodegenerator | jit | 23.61 | 16.15 | 11.43 to 19.85 | |
| encode/qr-url | codeglyphx | jit | 25.51 | 10.77 | 6.61 to 15.37 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.19 | 9.15 | 5.85 to 13.00 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.09 | 0.07 to 0.13 | |
| encode/qr-url | qrcode-default | default | 0.54 | 0.29 | 0.26 to 0.31 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.28 | 0.26 to 0.31 | |
| encode/qr-url | gozxing-default | default | 1.14 | 0.32 | 0.26 to 0.37 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.13 | 0.34 | 0.29 to 0.40 | |
| encode/qr-url | go-qrcode-default | default | 0.98 | 0.34 | 0.28 to 0.39 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 0.98 | 0.32 | 0.28 to 0.38 | |
| encode/qr-url | go-qr-default | default | 1.15 | 0.10 | 0.05 to 0.16 | |
| encode/qr-url | go-qr-v3 | GOAMD64=v3 | 1.13 | 0.12 | 0.04 to 0.17 | |
| decode-matrix/qr-url | featherqr-jit | jit | 26.48 | 19.78 | 16.52 to 23.12 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 27.10 | 19.94 | 15.06 to 23.88 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.90 | 0.35 | -0.12 to 0.76 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.89 | 0.29 | -0.14 to 0.58 | |
| decode-matrix/qr-url | rqrr-default | default | 0.56 | 0.17 | 0.15 to 0.19 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.17 | 0.15 to 0.19 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.88 | 0.09 | 0.07 to 0.11 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.09 | 0.07 to 0.11 | |
| decode-matrix/qr-url | zxing-net | jit | 24.57 | 14.14 | 9.25 to 17.95 | |
| decode-matrix/qr-url | codeglyphx | jit | 25.27 | 35.64 | 31.65 to 40.90 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.99 | 5.98 | 1.58 to 14.29 | |
| decode-matrix/qr-url | quirc-default | default | 0.85 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 0.85 | 0.02 | -0.00 to 0.04 | |
| decode-matrix/qr-url | gozxing-default | default | 1.14 | 0.02 | -0.02 to 0.08 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.12 | 0.04 | -0.03 to 0.09 | |
| decode-image/qr-url | featherqr-jit | jit | 26.25 | 39.57 | 34.76 to 43.59 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 26.21 | 42.61 | 36.19 to 45.02 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.09 | 0.34 | -0.09 to 0.69 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.92 | 0.35 | -0.08 to 0.66 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 26.71 | 39.97 | 34.84 to 44.51 | |
| decode-image/qr-url | rqrr-default | default | 0.63 | 3.96 | 3.94 to 3.98 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.63 | 2.71 | 2.69 to 2.72 | |
| decode-image/qr-url | zxingcpp-default | default | 1.03 | 0.18 | 0.15 to 0.21 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.03 | 0.18 | 0.16 to 0.21 | |
| decode-image/qr-url | zxingcpp-net | jit | 25.68 | 5.63 | 3.83 to 10.30 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 26.07 | 6.09 | 1.93 to 10.21 | |
| decode-image/qr-url | zxing-net | jit | 24.05 | 24.26 | 22.17 to 26.03 | |
| decode-image/qr-url | codeglyphx | jit | 24.93 | 44.04 | 42.51 to 45.22 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 167.77 | 39.22 | 31.36 to 43.79 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.92 | 14.73 | 8.33 to 21.34 | |
| decode-image/qr-url | quirc-default | default | 1.01 | 0.58 | 0.55 to 0.61 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.00 | 0.48 | 0.46 to 0.51 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.94 | 0.99 | 0.96 to 1.02 | |
| decode-image/qr-url | gozxing-default | default | 1.18 | 0.28 | 0.21 to 0.33 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.16 | 0.28 | 0.22 to 0.32 | |
| decode-image/qr-url | go-qr-default | default | 1.19 | 0.10 | 0.06 to 0.14 | |
| decode-image/qr-url | go-qr-v3 | GOAMD64=v3 | 1.18 | 0.12 | 0.08 to 0.18 | |
| encode/qr-unicode | featherqr-jit | jit | 27.40 | 24.90 | 20.06 to 27.10 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 31.23 | 20.27 | 18.48 to 25.26 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 1.85 | 0.38 | -0.01 to 0.78 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.90 | 0.37 | 0.03 to 0.74 | |
| encode/qr-unicode | fast_qr-default | default | 0.56 | 0.16 | 0.14 to 0.19 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.15 | 0.14 to 0.18 | |
| encode/qr-unicode | zxingcpp-default | default | 0.88 | 0.25 | 0.23 to 0.28 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.26 | 0.23 to 0.29 | |
| encode/qr-unicode | zint-default | default | 0.86 | 0.21 | 0.17 to 0.24 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 0.86 | 0.20 | 0.19 to 0.23 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 24.47 | 16.34 | 13.29 to 21.10 | |
| encode/qr-unicode | qrcoder | jit | 24.54 | 13.56 | 8.94 to 15.42 | |
| encode/qr-unicode | qrcodegenerator | jit | 23.45 | 14.24 | 9.23 to 18.50 | |
| encode/qr-unicode | codeglyphx | jit | 25.74 | 12.90 | 7.92 to 16.98 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 70.77 | 21.96 | 19.03 to 25.63 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.12 | 0.10 to 0.15 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.14 | 0.46 | 0.40 to 0.53 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.13 | 0.47 | 0.40 to 0.54 | |
| encode/qr-unicode | go-qrcode-default | default | 0.99 | 0.51 | 0.46 to 0.58 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 0.98 | 0.51 | 0.47 to 0.57 | |
| encode/qr-unicode | go-qr-default | default | 1.14 | 0.13 | 0.07 to 0.19 | |
| encode/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.15 | 0.12 | 0.06 to 0.17 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 25.80 | 19.85 | 18.77 to 23.75 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 26.21 | 20.58 | 18.96 to 25.15 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.98 | 0.19 | -0.11 to 0.61 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.88 | 0.29 | -0.13 to 0.77 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.55 | 0.27 | 0.26 to 0.30 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.28 | 0.25 to 0.29 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.88 | 0.09 | 0.07 to 0.11 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/qr-unicode | zxing-net | jit | 24.33 | 11.40 | 8.81 to 15.12 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 24.23 | 29.06 | 25.52 to 30.46 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 71.69 | 16.77 | 12.78 to 19.63 | |
| decode-matrix/qr-unicode | quirc-default | default | 0.85 | 0.03 | 0.00 to 0.05 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 0.85 | 0.02 | 0.00 to 0.04 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.15 | 0.03 | -0.01 to 0.09 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.13 | 0.05 | 0.00 to 0.11 | |
| decode-image/qr-unicode | featherqr-jit | jit | 26.47 | 40.41 | 35.13 to 44.59 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 26.77 | 39.91 | 34.87 to 45.43 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 1.94 | 0.47 | -0.03 to 0.72 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.89 | 0.44 | 0.12 to 0.72 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 27.25 | 38.58 | 34.44 to 41.02 | |
| decode-image/qr-unicode | rqrr-default | default | 0.64 | 4.33 | 4.31 to 4.35 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.64 | 3.04 | 3.02 to 3.06 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.04 | 0.20 | 0.18 to 0.23 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.05 | 0.21 | 0.18 to 0.23 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 26.47 | 4.71 | 0.26 to 9.20 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 25.81 | 6.02 | 1.12 to 10.32 | |
| decode-image/qr-unicode | zxing-net | jit | 24.47 | 23.22 | 21.84 to 27.89 | |
| decode-image/qr-unicode | codeglyphx | jit | 25.53 | 37.00 | 31.20 to 41.25 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 166.56 | 43.33 | 36.88 to 48.51 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.10 | 28.59 | 22.84 to 32.44 | |
| decode-image/qr-unicode | quirc-default | default | 1.03 | 0.62 | 0.60 to 0.65 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.02 | 0.52 | 0.50 to 0.54 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.97 | 1.19 | 1.15 to 1.22 | |
| decode-image/qr-unicode | gozxing-default | default | 1.18 | 0.32 | 0.25 to 0.37 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.18 | 0.33 | 0.27 to 0.39 | |
| decode-image/qr-unicode | go-qr-default | default | 1.20 | 0.14 | 0.08 to 0.20 | |
| decode-image/qr-unicode | go-qr-v3 | GOAMD64=v3 | 1.19 | 0.13 | 0.08 to 0.20 | |
| encode/qr-wifi | featherqr-jit | jit | 26.87 | 26.17 | 21.80 to 27.58 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 28.53 | 23.32 | 20.10 to 27.95 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.86 | 0.67 | 0.31 to 0.93 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.84 | 0.62 | 0.23 to 0.88 | |
| encode/qr-wifi | fast_qr-default | default | 0.56 | 0.15 | 0.13 to 0.17 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.54 | 0.15 | 0.12 to 0.16 | |
| encode/qr-wifi | zxingcpp-default | default | 0.88 | 0.21 | 0.19 to 0.23 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.19 | 0.17 to 0.23 | |
| encode/qr-wifi | zint-default | default | 0.85 | 0.17 | 0.13 to 0.18 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 0.85 | 0.16 | 0.13 to 0.18 | |
| encode/qr-wifi | zxingcpp-net | jit | 25.09 | 2.58 | 0.90 to 3.79 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 24.69 | 3.23 | -0.79 to 5.10 | |
| encode/qr-wifi | zxing-net | jit | 25.04 | 16.17 | 11.29 to 20.15 | |
| encode/qr-wifi | qrcoder | jit | 24.48 | 13.92 | 11.33 to 15.96 | |
| encode/qr-wifi | qrcodegenerator | jit | 22.98 | 16.67 | 11.29 to 20.73 | |
| encode/qr-wifi | codeglyphx | jit | 24.82 | 10.73 | 5.82 to 13.51 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 70.53 | 9.72 | 6.49 to 12.57 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.09 | 0.07 to 0.11 | |
| encode/qr-wifi | qrcode-default | default | 0.54 | 0.29 | 0.27 to 0.31 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.28 | 0.24 to 0.30 | |
| encode/qr-wifi | gozxing-default | default | 1.14 | 0.30 | 0.24 to 0.35 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.14 | 0.34 | 0.28 to 0.42 | |
| encode/qr-wifi | go-qrcode-default | default | 1.00 | 0.32 | 0.26 to 0.37 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 0.98 | 0.33 | 0.28 to 0.38 | |
| encode/qr-wifi | go-qr-default | default | 1.14 | 0.10 | 0.06 to 0.16 | |
| encode/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.16 | 0.09 | 0.05 to 0.17 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 25.99 | 21.11 | 19.30 to 25.49 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 27.23 | 20.50 | 15.47 to 24.63 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 1.88 | 0.39 | 0.06 to 0.73 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.88 | 0.27 | -0.14 to 0.66 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.55 | 0.17 | 0.15 to 0.19 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.54 | 0.17 | 0.15 to 0.19 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.88 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.09 | 0.07 to 0.11 | |
| decode-matrix/qr-wifi | zxing-net | jit | 24.88 | 13.24 | 8.52 to 17.85 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 24.67 | 29.04 | 25.34 to 33.79 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 73.01 | 6.13 | 0.43 to 12.17 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.86 | 0.02 | -0.00 to 0.04 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 0.85 | 0.02 | -0.00 to 0.03 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.14 | 0.01 | -0.02 to 0.06 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.13 | 0.04 | -0.01 to 0.07 | |
| decode-image/qr-wifi | featherqr-jit | jit | 26.42 | 39.57 | 35.44 to 44.95 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 27.07 | 39.50 | 36.03 to 44.36 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.02 | 0.51 | -0.06 to 0.87 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.95 | 0.34 | -0.06 to 0.69 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 26.01 | 40.86 | 38.90 to 44.25 | |
| decode-image/qr-wifi | rqrr-default | default | 0.63 | 3.95 | 3.93 to 3.96 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.63 | 2.69 | 2.67 to 2.73 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.03 | 0.18 | 0.14 to 0.21 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.04 | 0.18 | 0.15 to 0.22 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 26.19 | 5.07 | 1.08 to 9.68 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 27.05 | 5.19 | 0.52 to 9.91 | |
| decode-image/qr-wifi | zxing-net | jit | 24.28 | 24.51 | 20.72 to 28.21 | |
| decode-image/qr-wifi | codeglyphx | jit | 26.65 | 36.18 | 31.20 to 40.85 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 168.67 | 38.22 | 33.79 to 45.71 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 75.89 | 13.33 | 6.40 to 19.43 | |
| decode-image/qr-wifi | quirc-default | default | 1.02 | 0.58 | 0.53 to 0.60 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.02 | 0.47 | 0.43 to 0.50 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.97 | 0.97 | 0.92 to 1.03 | |
| decode-image/qr-wifi | gozxing-default | default | 1.17 | 0.28 | 0.19 to 0.33 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.17 | 0.27 | 0.21 to 0.34 | |
| decode-image/qr-wifi | go-qr-default | default | 1.18 | 0.12 | 0.06 to 0.16 | |
| decode-image/qr-wifi | go-qr-v3 | GOAMD64=v3 | 1.18 | 0.12 | 0.07 to 0.15 | |
| encode/microqr-numeric | featherqr-jit | jit | 27.88 | 12.82 | 8.01 to 17.97 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 31.33 | 7.82 | 5.56 to 14.79 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.00 | -0.42 to 0.37 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.94 | 0.17 | -0.37 to 0.56 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.89 | 0.05 | 0.01 to 0.09 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.05 | 0.02 to 0.08 | |
| encode/microqr-numeric | zint-default | default | 0.87 | 0.02 | -0.01 to 0.05 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 0.86 | 0.03 | 0.01 to 0.05 | |
| encode/microqr-numeric | zxingcpp-net | jit | 27.29 | 1.47 | -2.02 to 8.23 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 25.05 | 4.07 | -2.10 to 7.45 | |
| encode/microqr-numeric | qrcoder | jit | 24.81 | 14.98 | 8.27 to 18.23 | |
| encode/microqr-numeric | codeglyphx | jit | 25.69 | 4.36 | -0.81 to 8.96 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.01 | -0.02 to 0.03 | |
| encode/microqr-numeric | qrcode-default | default | 0.55 | 0.02 | 0.00 to 0.03 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.01 | 0.00 to 0.03 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 28.43 | 13.91 | 9.87 to 18.80 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 29.27 | 11.91 | 8.47 to 19.81 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.97 | 0.05 | -0.36 to 0.65 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.95 | -0.03 | -0.30 to 0.31 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.89 | 0.08 | 0.05 to 0.12 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 25.17 | 20.04 | 12.62 to 22.45 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 25.99 | 32.63 | 30.18 to 38.07 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 26.91 | 35.67 | 27.97 to 38.32 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 1.91 | 0.16 | -0.19 to 0.52 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.00 | -0.06 | -0.33 to 0.36 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.93 | 0.21 | 0.17 to 0.22 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.93 | 0.19 | 0.16 to 0.22 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 26.66 | 4.57 | 0.55 to 9.88 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 27.76 | 4.36 | 0.37 to 9.23 | |
| decode-image/microqr-numeric | codeglyphx | jit | 25.32 | 26.25 | 21.17 to 30.63 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 143.11 | 26.70 | 15.24 to 33.96 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 29.53 | 11.12 | 8.10 to 17.75 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 27.80 | 12.22 | 7.04 to 16.13 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | -0.03 | -0.34 to 0.39 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.89 | 0.07 | -0.21 to 0.51 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.88 | 0.05 | 0.02 to 0.08 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.06 | 0.03 to 0.07 | |
| encode/microqr-alphanumeric | zint-default | default | 0.86 | 0.03 | 0.00 to 0.05 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.86 | 0.03 | 0.01 to 0.06 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 25.77 | 2.80 | -1.75 to 7.21 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 25.55 | 5.66 | -2.10 to 7.78 | |
| encode/microqr-alphanumeric | qrcoder | jit | 25.17 | 15.39 | 8.18 to 17.70 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 25.73 | 3.79 | -0.20 to 8.68 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.02 | -0.03 to 0.04 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 28.20 | 15.41 | 9.50 to 19.02 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.10 | 14.30 | 9.95 to 19.49 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.90 | 0.09 | -0.21 to 0.43 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.97 | 0.02 | -0.34 to 0.36 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.89 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.09 | 0.06 to 0.10 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 26.11 | 17.32 | 12.77 to 21.25 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 30.06 | 30.93 | 26.85 to 37.15 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.70 | 33.55 | 27.81 to 37.21 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.00 | 0.05 | -0.51 to 0.53 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.91 | 0.09 | -0.30 to 0.39 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.94 | 0.22 | 0.19 to 0.25 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.93 | 0.21 | 0.18 to 0.24 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 27.53 | 5.11 | 0.83 to 9.83 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 27.41 | 7.07 | 0.44 to 10.87 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 26.13 | 27.55 | 20.96 to 31.45 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 144.77 | 26.17 | 16.35 to 39.43 | |
| encode/microqr-byte | featherqr-jit | jit | 27.75 | 13.98 | 9.74 to 17.46 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 28.02 | 11.98 | 8.48 to 15.80 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.99 | 0.03 | -0.28 to 0.51 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.91 | 0.04 | -0.40 to 0.44 | |
| encode/microqr-byte | zxingcpp-default | default | 0.89 | 0.05 | 0.02 to 0.08 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.06 | 0.04 to 0.08 | |
| encode/microqr-byte | zint-default | default | 0.86 | 0.03 | 0.00 to 0.06 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 0.86 | 0.03 | 0.00 to 0.05 | |
| encode/microqr-byte | zxingcpp-net | jit | 28.06 | 2.44 | -1.67 to 7.49 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 27.48 | 2.37 | -1.15 to 6.67 | |
| encode/microqr-byte | qrcoder | jit | 25.08 | 14.56 | 10.14 to 19.57 | |
| encode/microqr-byte | codeglyphx | jit | 25.38 | 6.80 | 2.87 to 9.52 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.90 | 0.02 | -0.02 to 0.04 | |
| encode/microqr-byte | qrcode-default | default | 0.54 | 0.02 | 0.00 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.54 | 0.02 | 0.00 to 0.04 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 28.00 | 14.93 | 10.07 to 19.75 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 28.72 | 16.33 | 10.20 to 19.68 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 1.93 | 0.11 | -0.35 to 0.47 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.92 | -0.02 | -0.20 to 0.44 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.89 | 0.09 | 0.05 to 0.11 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 25.74 | 16.69 | 12.62 to 20.96 | |
| decode-image/microqr-byte | featherqr-jit | jit | 27.52 | 33.35 | 28.45 to 37.52 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 26.48 | 34.04 | 30.10 to 36.54 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.93 | 0.15 | -0.15 to 0.47 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.96 | 0.10 | -0.33 to 0.54 | |
| decode-image/microqr-byte | zxingcpp-default | default | 0.95 | 0.21 | 0.18 to 0.26 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.94 | 0.21 | 0.17 to 0.24 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 28.20 | 4.62 | 0.78 to 10.04 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 26.68 | 6.31 | 1.86 to 10.59 | |
| decode-image/microqr-byte | codeglyphx | jit | 26.41 | 27.28 | 21.88 to 31.49 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 143.40 | 27.70 | 12.82 to 34.95 | |
| encode/rmqr-numeric | featherqr-jit | jit | 27.63 | 14.36 | 9.47 to 18.95 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 29.13 | 11.78 | 8.78 to 15.85 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.88 | 0.18 | -0.37 to 0.49 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.96 | 0.04 | -0.34 to 0.38 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.88 | 0.05 | 0.03 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.87 | 0.05 | 0.03 to 0.08 | |
| encode/rmqr-numeric | zint-default | default | 0.85 | 0.03 | 0.01 to 0.06 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 0.85 | 0.03 | 0.00 to 0.05 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 25.79 | 3.17 | -2.01 to 7.03 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 25.02 | 3.97 | -1.83 to 7.28 | |
| encode/rmqr-numeric | codeglyphx | jit | 26.97 | 4.64 | -0.36 to 9.73 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 25.81 | 16.92 | 11.90 to 20.41 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 28.06 | 15.23 | 10.89 to 19.68 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.85 | 0.17 | -0.19 to 0.48 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.93 | 0.04 | -0.36 to 0.40 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.89 | 0.08 | 0.05 to 0.12 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 24.85 | 15.69 | 10.67 to 20.03 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 25.95 | 33.78 | 31.01 to 38.03 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 28.11 | 33.03 | 29.63 to 38.47 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.94 | 0.18 | -0.27 to 0.54 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.89 | 0.15 | -0.21 to 0.45 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 0.95 | 0.22 | 0.19 to 0.26 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.94 | 0.23 | 0.20 to 0.24 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 26.90 | 5.00 | 0.72 to 9.26 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 28.33 | 4.17 | 0.20 to 10.04 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 27.69 | 15.66 | 9.91 to 19.93 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 29.01 | 12.90 | 8.54 to 16.39 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.88 | 0.24 | -0.18 to 0.56 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.87 | 0.17 | -0.24 to 0.47 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.88 | 0.06 | 0.04 to 0.11 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.06 | 0.04 to 0.09 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.86 | 0.03 | 0.01 to 0.06 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.86 | 0.04 | 0.02 to 0.06 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 27.48 | 2.04 | -2.51 to 7.04 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 25.10 | 2.54 | -1.41 to 5.22 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 25.22 | 4.84 | 0.57 to 7.71 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 27.51 | 16.25 | 11.14 to 20.50 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 30.04 | 14.64 | 11.31 to 20.55 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.03 | -0.03 | -0.47 to 0.54 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.86 | 0.08 | -0.31 to 0.37 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.88 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.08 | 0.07 to 0.10 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 25.94 | 15.25 | 9.98 to 18.08 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 26.95 | 34.94 | 29.69 to 38.63 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 28.46 | 36.02 | 30.26 to 39.38 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.01 | 0.07 | -0.31 to 0.50 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.87 | 0.17 | -0.19 to 0.39 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.01 | 0.34 | 0.31 to 0.36 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.01 | 0.32 | 0.30 to 0.35 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 28.48 | 3.66 | 0.36 to 7.35 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 29.10 | 3.77 | 0.19 to 8.78 | |
| encode/rmqr-byte | featherqr-jit | jit | 28.57 | 15.43 | 11.43 to 21.35 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 29.06 | 13.51 | 9.59 to 18.17 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.94 | 0.20 | -0.30 to 0.60 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.92 | 0.16 | -0.18 to 0.38 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.89 | 0.09 | 0.07 to 0.13 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.10 | 0.07 to 0.11 | |
| encode/rmqr-byte | zint-default | default | 0.86 | 0.05 | 0.03 to 0.06 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 0.85 | 0.05 | 0.03 to 0.07 | |
| encode/rmqr-byte | zxingcpp-net | jit | 25.96 | 3.17 | -1.17 to 8.45 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 26.06 | 3.14 | -2.51 to 7.25 | |
| encode/rmqr-byte | codeglyphx | jit | 25.91 | 7.92 | 2.22 to 10.08 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 28.01 | 16.08 | 10.93 to 19.66 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 28.64 | 17.16 | 12.21 to 22.30 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.95 | 0.16 | -0.51 to 0.54 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.93 | 0.03 | -0.34 to 0.54 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.90 | 0.10 | 0.08 to 0.14 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.11 | 0.09 to 0.13 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 25.44 | 18.65 | 12.53 to 21.40 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 27.42 | 37.18 | 31.73 to 40.52 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 28.07 | 36.12 | 32.29 to 41.36 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.14 | 0.13 | -0.27 to 0.49 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.11 | 0.19 | -0.26 to 0.61 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.27 | 0.61 | 0.58 to 0.67 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.26 | 0.60 | 0.57 to 0.62 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 28.08 | 5.23 | 0.50 to 9.72 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 27.12 | 5.09 | 1.26 to 8.80 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 52.13 (25.21) | 51.62 (23.80) | 2.22 (0.24) | 2.16 (0.19) | 0.68 (0.12) | 0.67 (0.12) | 1.01 (0.13) | 1.01 (0.12) | 0.94 (0.09) | 0.95 (0.09) | 30.91 (5.55) | 30.95 (5.09) | 39.12 (14.51) | 38.15 (12.63) | 37.87 (14.23) | 34.72 (9.11) | 79.13 (8.42) | 0.95 (0.06) | 0.68 (0.14) | 0.68 (0.14) | 1.27 (0.15) | 1.27 (0.13) | 1.12 (0.16) | 1.11 (0.14) | 1.21 (0.05) | 1.20 (0.06) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 46.04 (18.86) | 47.21 (19.71) | 2.29 (0.37) | 2.16 (0.27) |  |  | 0.96 (0.09) | 0.97 (0.09) |  |  |  |  | 34.82 (9.02) |  |  | 55.92 (30.53) | 78.90 (4.96) |  |  |  | 1.16 (0.02) | 1.16 (0.03) |  |  |  |  | 0.62 (0.06) | 0.61 (0.06) | 0.87 (0.00) | 0.86 (0.01) |  |  |  |
| decode-image/qr-numeric | 64.16 (37.35) | 64.63 (37.52) | 2.33 (0.29) | 2.40 (0.49) |  |  | 1.17 (0.20) | 1.17 (0.20) |  |  | 34.61 (7.88) | 32.80 (5.53) | 45.48 (19.77) |  |  | 64.45 (37.39) | 89.15 (12.04) |  |  |  | 1.34 (0.19) | 1.35 (0.19) |  |  | 1.27 (0.11) | 1.26 (0.09) | 3.53 (2.93) | 2.53 (1.94) | 1.37 (0.42) | 1.28 (0.34) | 64.09 (37.25) | 206.01 (34.79) | 2.57 (0.67) |
| encode/qr-alphanumeric | 53.16 (25.77) | 53.34 (25.36) | 2.36 (0.44) | 2.24 (0.29) | 0.68 (0.14) | 0.67 (0.13) | 1.04 (0.17) | 1.04 (0.16) | 0.99 (0.13) | 0.98 (0.12) | 28.81 (2.41) | 28.70 (1.22) | 42.92 (16.18) | 39.72 (13.08) | 39.18 (14.93) | 35.97 (9.78) | 80.29 (8.78) | 0.97 (0.08) | 0.76 (0.21) | 0.76 (0.21) | 1.34 (0.22) | 1.36 (0.22) | 1.18 (0.20) | 1.18 (0.23) | 1.23 (0.08) | 1.23 (0.08) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 46.78 (19.47) | 46.66 (19.38) | 2.35 (0.48) | 2.14 (0.20) |  |  | 0.96 (0.08) | 0.96 (0.09) |  |  |  |  | 34.84 (9.45) |  |  | 56.58 (30.38) | 76.72 (4.95) |  |  |  | 1.17 (0.03) | 1.17 (0.03) |  |  |  |  | 0.65 (0.10) | 0.64 (0.10) | 0.87 (0.01) | 0.86 (0.01) |  |  |  |
| decode-image/qr-alphanumeric | 67.82 (40.14) | 67.55 (40.37) | 2.44 (0.37) | 2.27 (0.39) |  |  | 1.18 (0.16) | 1.18 (0.16) |  |  | 31.52 (5.63) | 31.61 (5.17) | 44.93 (20.43) |  |  | 63.76 (38.61) | 90.14 (15.91) |  |  |  | 1.39 (0.22) | 1.40 (0.23) |  |  | 1.27 (0.10) | 1.29 (0.10) | 4.22 (3.60) | 3.01 (2.39) | 1.51 (0.53) | 1.42 (0.43) | 66.51 (40.62) | 205.53 (35.96) | 2.76 (0.81) |
| encode/qr-url | 53.66 (26.42) | 52.70 (24.71) | 2.50 (0.61) | 2.45 (0.53) | 0.70 (0.15) | 0.69 (0.15) | 1.08 (0.20) | 1.07 (0.20) | 1.02 (0.16) | 1.01 (0.15) | 28.46 (3.02) | 31.21 (5.14) | 40.35 (15.12) | 38.98 (13.56) | 39.76 (16.15) | 36.28 (10.77) | 80.34 (9.15) | 0.99 (0.09) | 0.83 (0.29) | 0.83 (0.28) | 1.46 (0.32) | 1.46 (0.34) | 1.32 (0.34) | 1.30 (0.32) | 1.24 (0.10) | 1.24 (0.12) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 46.25 (19.78) | 47.05 (19.94) | 2.25 (0.35) | 2.17 (0.29) |  |  | 0.97 (0.09) | 0.97 (0.09) |  |  |  |  | 38.71 (14.14) |  |  | 60.91 (35.64) | 77.97 (5.98) |  |  |  | 1.16 (0.02) | 1.16 (0.04) |  |  |  |  | 0.72 (0.17) | 0.72 (0.17) | 0.87 (0.02) | 0.87 (0.02) |  |  |  |
| decode-image/qr-url | 65.82 (39.57) | 68.82 (42.61) | 2.43 (0.34) | 2.28 (0.35) |  |  | 1.21 (0.18) | 1.22 (0.18) |  |  | 31.31 (5.63) | 32.16 (6.09) | 48.31 (24.26) |  |  | 68.97 (44.04) | 89.65 (14.73) |  |  |  | 1.45 (0.28) | 1.44 (0.28) |  |  | 1.29 (0.10) | 1.30 (0.12) | 4.59 (3.96) | 3.34 (2.71) | 1.59 (0.58) | 1.48 (0.48) | 66.68 (39.97) | 206.99 (39.22) | 2.93 (0.99) |
| encode/qr-unicode | 52.30 (24.90) | 51.50 (20.27) | 2.23 (0.38) | 2.27 (0.37) | 0.72 (0.16) | 0.70 (0.15) | 1.13 (0.25) | 1.14 (0.26) | 1.07 (0.21) | 1.07 (0.20) | rejected | rejected | 40.81 (16.34) | 38.11 (13.56) | 37.69 (14.24) | 38.65 (12.90) | 92.73 (21.96) | 1.02 (0.12) | rejected | rejected | 1.59 (0.46) | 1.60 (0.47) | 1.50 (0.51) | 1.49 (0.51) | 1.28 (0.13) | 1.26 (0.12) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 45.65 (19.85) | 46.79 (20.58) | 2.17 (0.19) | 2.18 (0.29) |  |  | 0.98 (0.09) | 0.99 (0.10) |  |  |  |  | 35.73 (11.40) |  |  | 53.29 (29.06) | 88.47 (16.77) |  |  |  | 1.18 (0.03) | 1.18 (0.05) |  |  |  |  | 0.83 (0.27) | 0.83 (0.28) | 0.88 (0.03) | 0.87 (0.02) |  |  |  |
| decode-image/qr-unicode | 66.88 (40.41) | 66.68 (39.91) | 2.41 (0.47) | 2.33 (0.44) |  |  | 1.24 (0.20) | 1.26 (0.21) |  |  | 31.18 (4.71) | 31.83 (6.02) | 47.69 (23.22) |  |  | 62.54 (37.00) | 102.69 (28.59) |  |  |  | 1.50 (0.32) | 1.51 (0.33) |  |  | 1.34 (0.14) | 1.32 (0.13) | 4.98 (4.33) | 3.68 (3.04) | 1.66 (0.62) | 1.54 (0.52) | 65.83 (38.58) | 209.88 (43.33) | 3.16 (1.19) |
| encode/qr-wifi | 53.04 (26.17) | 51.85 (23.32) | 2.52 (0.67) | 2.46 (0.62) | 0.70 (0.15) | 0.69 (0.15) | 1.09 (0.21) | 1.07 (0.19) | 1.02 (0.17) | 1.01 (0.16) | 27.67 (2.58) | 27.92 (3.23) | 41.20 (16.17) | 38.40 (13.92) | 39.65 (16.67) | 35.55 (10.73) | 80.25 (9.72) | 0.99 (0.09) | 0.83 (0.29) | 0.83 (0.28) | 1.44 (0.30) | 1.48 (0.34) | 1.32 (0.32) | 1.31 (0.33) | 1.24 (0.10) | 1.25 (0.09) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 47.09 (21.11) | 47.72 (20.50) | 2.26 (0.39) | 2.15 (0.27) |  |  | 0.97 (0.09) | 0.97 (0.09) |  |  |  |  | 38.13 (13.24) |  |  | 53.71 (29.04) | 79.14 (6.13) |  |  |  | 1.16 (0.01) | 1.16 (0.04) |  |  |  |  | 0.72 (0.17) | 0.71 (0.17) | 0.88 (0.02) | 0.86 (0.02) |  |  |  |
| decode-image/qr-wifi | 65.99 (39.57) | 66.57 (39.50) | 2.53 (0.51) | 2.30 (0.34) |  |  | 1.20 (0.18) | 1.22 (0.18) |  |  | 31.25 (5.07) | 32.24 (5.19) | 48.79 (24.51) |  |  | 62.83 (36.18) | 89.22 (13.33) |  |  |  | 1.45 (0.28) | 1.44 (0.27) |  |  | 1.30 (0.12) | 1.30 (0.12) | 4.58 (3.95) | 3.32 (2.69) | 1.59 (0.58) | 1.49 (0.47) | 66.87 (40.86) | 206.89 (38.22) | 2.93 (0.97) |
| encode/microqr-numeric | 40.70 (12.82) | 39.15 (7.82) | 2.07 (0.00) | 2.12 (0.17) |  |  | 0.94 (0.05) | 0.94 (0.05) | 0.89 (0.02) | 0.89 (0.03) | 28.76 (1.47) | 29.13 (4.07) |  | 39.79 (14.98) |  | 30.06 (4.36) |  | 0.91 (0.01) | 0.56 (0.02) | 0.56 (0.01) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 42.34 (13.91) | 41.18 (11.91) | 2.02 (0.05) | 1.91 (-0.03) |  |  | 0.97 (0.08) | 0.97 (0.08) |  |  |  |  |  |  |  | 45.21 (20.04) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 58.62 (32.63) | 62.59 (35.67) | 2.07 (0.16) | 1.94 (-0.06) |  |  | 1.14 (0.21) | 1.12 (0.19) |  |  | 31.24 (4.57) | 32.12 (4.36) |  |  |  | 51.57 (26.25) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 169.81 (26.70) |  |
| encode/microqr-alphanumeric | 40.65 (11.12) | 40.01 (12.22) | 2.01 (-0.03) | 1.96 (0.07) |  |  | 0.93 (0.05) | 0.94 (0.06) | 0.88 (0.03) | 0.89 (0.03) | 28.57 (2.80) | 31.20 (5.66) |  | 40.56 (15.39) |  | 29.51 (3.79) |  | 0.91 (0.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 43.61 (15.41) | 42.40 (14.30) | 1.99 (0.09) | 1.99 (0.02) |  |  | 0.98 (0.09) | 0.97 (0.09) |  |  |  |  |  |  |  | 43.44 (17.32) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 60.99 (30.93) | 62.25 (33.55) | 2.05 (0.05) | 2.00 (0.09) |  |  | 1.16 (0.22) | 1.14 (0.21) |  |  | 32.65 (5.11) | 34.48 (7.07) |  |  |  | 53.68 (27.55) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 170.94 (26.17) |  |
| encode/microqr-byte | 41.73 (13.98) | 40.00 (11.98) | 2.02 (0.03) | 1.95 (0.04) |  |  | 0.94 (0.05) | 0.93 (0.06) | 0.89 (0.03) | 0.89 (0.03) | 30.50 (2.44) | 29.85 (2.37) |  | 39.65 (14.56) |  | 32.18 (6.80) |  | 0.92 (0.02) | 0.56 (0.02) | 0.56 (0.02) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 42.93 (14.93) | 45.05 (16.33) | 2.04 (0.11) | 1.90 (-0.02) |  |  | 0.97 (0.09) | 0.97 (0.08) |  |  |  |  |  |  |  | 42.44 (16.69) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 60.87 (33.35) | 60.52 (34.04) | 2.09 (0.15) | 2.06 (0.10) |  |  | 1.17 (0.21) | 1.15 (0.21) |  |  | 32.82 (4.62) | 32.99 (6.31) |  |  |  | 53.69 (27.28) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 171.10 (27.70) |  |
| encode/rmqr-numeric | 41.99 (14.36) | 40.91 (11.78) | 2.06 (0.18) | 2.00 (0.04) |  |  | 0.93 (0.05) | 0.93 (0.05) | 0.88 (0.03) | 0.88 (0.03) | 28.96 (3.17) | 28.99 (3.97) |  |  |  | 31.60 (4.64) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 42.74 (16.92) | 43.29 (15.23) | 2.02 (0.17) | 1.97 (0.04) |  |  | 0.97 (0.08) | 0.97 (0.08) |  |  |  |  |  |  |  | 40.54 (15.69) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 59.73 (33.78) | 61.13 (33.03) | 2.11 (0.18) | 2.04 (0.15) |  |  | 1.17 (0.22) | 1.17 (0.23) |  |  | 31.91 (5.00) | 32.51 (4.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 43.36 (15.66) | 41.92 (12.90) | 2.12 (0.24) | 2.05 (0.17) |  |  | 0.94 (0.06) | 0.94 (0.06) | 0.89 (0.03) | 0.90 (0.04) | 29.52 (2.04) | 27.65 (2.54) |  |  |  | 30.06 (4.84) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 43.76 (16.25) | 44.68 (14.64) | 2.00 (-0.03) | 1.94 (0.08) |  |  | 0.97 (0.09) | 0.97 (0.08) |  |  |  |  |  |  |  | 41.18 (15.25) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 61.88 (34.94) | 64.48 (36.02) | 2.08 (0.07) | 2.05 (0.17) |  |  | 1.35 (0.34) | 1.33 (0.32) |  |  | 32.14 (3.66) | 32.86 (3.77) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 44.00 (15.43) | 42.57 (13.51) | 2.15 (0.20) | 2.08 (0.16) |  |  | 0.98 (0.09) | 0.98 (0.10) | 0.90 (0.05) | 0.90 (0.05) | 29.13 (3.17) | 29.20 (3.14) |  |  |  | 33.82 (7.92) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 44.10 (16.08) | 45.79 (17.16) | 2.11 (0.16) | 1.96 (0.03) |  |  | 1.00 (0.10) | 1.00 (0.11) |  |  |  |  |  |  |  | 44.08 (18.65) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 64.60 (37.18) | 64.19 (36.12) | 2.27 (0.13) | 2.31 (0.19) |  |  | 1.88 (0.61) | 1.86 (0.60) |  |  | 33.31 (5.23) | 32.21 (5.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
