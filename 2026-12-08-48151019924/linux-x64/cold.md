5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 28.46 | 27.18 | 23.62 to 30.77 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 30.58 | 24.03 | 18.36 to 28.86 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.96 | 0.51 | -0.12 to 0.86 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.03 | 0.36 | -0.13 to 0.62 | |
| encode/qr-numeric | fast_qr-default | default | 0.58 | 0.12 | 0.06 to 0.16 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.12 | 0.06 to 0.19 | |
| encode/qr-numeric | zxingcpp-default | default | 0.89 | 0.13 | 0.10 to 0.16 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.89 | 0.13 | 0.10 to 0.16 | |
| encode/qr-numeric | zint-default | default | 0.87 | 0.09 | 0.06 to 0.13 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 0.87 | 0.09 | 0.03 to 0.13 | |
| encode/qr-numeric | zxingcpp-net | jit | 28.31 | 3.41 | -0.63 to 7.85 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 27.71 | 2.29 | -2.72 to 7.15 | |
| encode/qr-numeric | zxing-net | jit | 28.89 | 13.38 | 9.95 to 18.53 | |
| encode/qr-numeric | qrcoder | jit | 26.45 | 14.11 | 12.31 to 17.91 | |
| encode/qr-numeric | qrcodegenerator | jit | 25.48 | 14.49 | 9.00 to 18.36 | |
| encode/qr-numeric | codeglyphx | jit | 26.95 | 9.87 | 6.27 to 14.27 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 74.40 | 11.35 | 6.26 to 17.96 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.92 | 0.07 | 0.02 to 0.11 | |
| encode/qr-numeric | qrcode-default | default | 0.55 | 0.15 | 0.12 to 0.20 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.56 | 0.14 | 0.11 to 0.19 | |
| encode/qr-numeric | gozxing-default | default | 1.17 | 0.13 | 0.07 to 0.20 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.16 | 0.15 | 0.09 to 0.20 | |
| encode/qr-numeric | go-qrcode-default | default | 1.01 | 0.14 | 0.06 to 0.19 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 1.02 | 0.11 | 0.02 to 0.18 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 29.40 | 21.04 | 16.34 to 24.78 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 29.85 | 21.26 | 17.28 to 25.80 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.99 | 0.43 | -0.10 to 0.77 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.97 | 0.22 | -0.21 to 0.65 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.57 | 0.06 | 0.02 to 0.10 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.06 | 0.02 to 0.12 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.91 | 0.09 | 0.04 to 0.15 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.09 | 0.05 to 0.12 | |
| decode-matrix/qr-numeric | zxing-net | jit | 27.78 | 9.77 | 4.66 to 14.72 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 26.49 | 33.89 | 29.08 to 37.92 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.45 | 3.98 | -1.09 to 10.56 | |
| decode-matrix/qr-numeric | quirc-default | default | 0.89 | 0.02 | -0.04 to 0.09 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.88 | 0.01 | -0.03 to 0.06 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.18 | 0.02 | -0.06 to 0.11 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.18 | 0.03 | -0.04 to 0.12 | |
| decode-image/qr-numeric | featherqr-jit | jit | 28.09 | 39.60 | 36.53 to 42.52 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 29.66 | 38.85 | 32.59 to 43.68 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.14 | 0.34 | -0.02 to 0.72 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.16 | 0.27 | -0.17 to 0.69 | |
| decode-image/qr-numeric | rqrr-default | default | 0.61 | 2.97 | 2.92 to 3.04 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.61 | 1.96 | 1.92 to 1.99 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.00 | 0.19 | 0.16 to 0.24 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.99 | 0.21 | 0.16 to 0.24 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 28.92 | 6.45 | 0.99 to 10.07 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 28.88 | 4.97 | 0.93 to 8.90 | |
| decode-image/qr-numeric | zxing-net | jit | 28.27 | 20.11 | 15.04 to 24.24 | |
| decode-image/qr-numeric | codeglyphx | jit | 27.79 | 40.90 | 34.51 to 43.34 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 178.46 | 37.80 | 31.82 to 46.92 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.26 | 12.87 | 7.24 to 18.90 | |
| decode-image/qr-numeric | quirc-default | default | 0.96 | 0.43 | 0.39 to 0.47 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.95 | 0.34 | 0.31 to 0.37 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.90 | 0.69 | 0.63 to 0.76 | |
| decode-image/qr-numeric | gozxing-default | default | 1.19 | 0.17 | 0.10 to 0.26 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.17 | 0.19 | 0.13 to 0.28 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 30.12 | 26.55 | 23.32 to 31.93 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 30.43 | 25.45 | 22.38 to 28.38 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.41 | -0.04 to 0.91 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.98 | 0.39 | -0.13 to 0.76 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.56 | 0.13 | 0.11 to 0.16 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.55 | 0.14 | 0.11 to 0.16 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.89 | 0.17 | 0.12 to 0.20 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.17 | 0.12 to 0.19 | |
| encode/qr-alphanumeric | zint-default | default | 0.87 | 0.12 | 0.08 to 0.16 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.88 | 0.12 | 0.07 to 0.18 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 27.19 | 3.17 | -2.19 to 8.35 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 27.87 | 3.64 | -1.45 to 7.47 | |
| encode/qr-alphanumeric | zxing-net | jit | 27.34 | 16.21 | 11.53 to 21.09 | |
| encode/qr-alphanumeric | qrcoder | jit | 27.45 | 14.45 | 7.93 to 18.46 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 25.70 | 17.02 | 12.09 to 19.54 | |
| encode/qr-alphanumeric | codeglyphx | jit | 27.64 | 11.28 | 6.47 to 15.44 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 76.23 | 9.82 | 4.86 to 14.61 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.93 | 0.07 | 0.04 to 0.12 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.57 | 0.21 | 0.17 to 0.27 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.21 | 0.16 to 0.25 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.19 | 0.23 | 0.16 to 0.29 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.18 | 0.25 | 0.18 to 0.32 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.01 | 0.22 | 0.14 to 0.28 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 1.01 | 0.20 | 0.14 to 0.27 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 28.89 | 20.90 | 17.89 to 23.35 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 29.56 | 21.62 | 17.30 to 26.86 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.97 | 0.36 | -0.09 to 0.69 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.06 | 0.26 | -0.10 to 0.55 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.59 | 0.10 | 0.06 to 0.14 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.09 | 0.06 to 0.14 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.92 | 0.09 | 0.05 to 0.14 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.09 | 0.04 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 26.65 | 12.76 | 9.38 to 16.14 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 27.10 | 34.47 | 30.94 to 39.60 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.88 | 3.09 | -1.24 to 8.82 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 0.89 | 0.01 | -0.03 to 0.06 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.88 | 0.02 | -0.03 to 0.06 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.16 | 0.03 | -0.05 to 0.10 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.18 | 0.03 | -0.06 to 0.16 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 28.81 | 41.41 | 37.00 to 45.24 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 28.71 | 41.03 | 35.37 to 44.33 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.25 | 0.04 to 0.59 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.10 | 0.25 | -0.10 to 0.64 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.65 | 3.79 | 3.57 to 3.87 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.65 | 2.51 | 2.35 to 2.60 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.09 | 0.15 | 0.10 to 0.25 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.07 | 0.16 | 0.10 to 0.23 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 28.97 | 5.87 | 2.89 to 8.93 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 29.44 | 5.37 | 1.04 to 8.93 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 27.59 | 22.40 | 19.60 to 27.13 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 30.00 | 39.10 | 33.87 to 45.14 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 184.86 | 39.28 | 16.78 to 53.70 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.21 | 13.82 | 4.50 to 21.21 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.05 | 0.58 | 0.45 to 0.67 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 1.05 | 0.46 | 0.35 to 0.55 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.07 | 0.91 | 0.65 to 1.09 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.23 | 0.24 | 0.14 to 0.34 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 1.21 | 0.26 | 0.17 to 0.34 | |
| encode/qr-url | featherqr-jit | jit | 30.35 | 28.35 | 21.87 to 31.79 | |
| encode/qr-url | featherqr-jit-noavx | jit | 31.80 | 25.92 | 20.81 to 33.83 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.02 | 0.57 | 0.23 to 0.95 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.99 | 0.54 | 0.25 to 0.76 | |
| encode/qr-url | fast_qr-default | default | 0.57 | 0.15 | 0.12 to 0.20 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.15 | 0.11 to 0.19 | |
| encode/qr-url | zxingcpp-default | default | 0.91 | 0.20 | 0.17 to 0.24 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.92 | 0.20 | 0.16 to 0.26 | |
| encode/qr-url | zint-default | default | 0.89 | 0.16 | 0.11 to 0.22 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 0.92 | 0.15 | 0.09 to 0.22 | |
| encode/qr-url | zxingcpp-net | jit | 27.32 | 3.67 | 0.06 to 8.26 | |
| encode/qr-url | zxingcpp-net-own | jit | 28.57 | 2.60 | -0.52 to 6.01 | |
| encode/qr-url | zxing-net | jit | 29.35 | 15.50 | 11.47 to 21.66 | |
| encode/qr-url | qrcoder | jit | 29.09 | 13.11 | 7.67 to 15.96 | |
| encode/qr-url | qrcodegenerator | jit | 26.60 | 16.23 | 11.40 to 19.16 | |
| encode/qr-url | codeglyphx | jit | 28.49 | 11.36 | 6.51 to 14.95 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.96 | 8.52 | 1.90 to 15.53 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.94 | 0.11 | 0.04 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.58 | 0.30 | 0.25 to 0.35 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.58 | 0.30 | 0.23 to 0.34 | |
| encode/qr-url | gozxing-default | default | 1.19 | 0.38 | 0.30 to 0.45 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 1.19 | 0.38 | 0.26 to 0.46 | |
| encode/qr-url | go-qrcode-default | default | 1.02 | 0.35 | 0.26 to 0.46 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 1.02 | 0.34 | 0.29 to 0.40 | |
| decode-matrix/qr-url | featherqr-jit | jit | 29.08 | 21.32 | 16.83 to 26.67 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 28.88 | 23.24 | 18.89 to 27.54 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.05 | 0.38 | -0.14 to 0.60 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.95 | 0.34 | -0.01 to 0.89 | |
| decode-matrix/qr-url | rqrr-default | default | 0.58 | 0.16 | 0.13 to 0.24 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.17 | 0.14 to 0.21 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.94 | 0.09 | 0.03 to 0.15 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.93 | 0.09 | 0.04 to 0.15 | |
| decode-matrix/qr-url | zxing-net | jit | 27.84 | 15.33 | 6.96 to 18.31 | |
| decode-matrix/qr-url | codeglyphx | jit | 27.27 | 38.72 | 33.09 to 44.26 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.44 | 3.63 | -3.36 to 11.11 | |
| decode-matrix/qr-url | quirc-default | default | 0.90 | 0.04 | -0.03 to 0.07 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 0.89 | 0.03 | -0.04 to 0.08 | |
| decode-matrix/qr-url | gozxing-default | default | 1.20 | 0.05 | -0.02 to 0.14 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 1.17 | 0.03 | -0.06 to 0.08 | |
| decode-image/qr-url | featherqr-jit | jit | 29.64 | 41.16 | 35.77 to 45.01 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 30.18 | 41.20 | 35.04 to 44.99 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.19 | 0.32 | -0.11 to 0.74 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.14 | 0.37 | 0.01 to 0.88 | |
| decode-image/qr-url | rqrr-default | default | 0.67 | 4.11 | 4.00 to 4.39 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 2.85 | 2.71 to 2.97 | |
| decode-image/qr-url | zxingcpp-default | default | 1.11 | 0.17 | 0.09 to 0.25 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 1.08 | 0.19 | 0.12 to 0.27 | |
| decode-image/qr-url | zxingcpp-net | jit | 29.84 | 6.80 | 2.15 to 11.74 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 28.71 | 5.75 | -0.06 to 9.90 | |
| decode-image/qr-url | zxing-net | jit | 26.88 | 26.97 | 21.12 to 32.05 | |
| decode-image/qr-url | codeglyphx | jit | 26.95 | 47.78 | 39.37 to 53.17 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 178.67 | 43.89 | 22.13 to 62.84 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.97 | 18.32 | 10.11 to 23.67 | |
| decode-image/qr-url | quirc-default | default | 1.07 | 0.63 | 0.56 to 0.70 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 1.06 | 0.49 | 0.42 to 0.59 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.07 | 1.05 | 0.84 to 1.28 | |
| decode-image/qr-url | gozxing-default | default | 1.25 | 0.29 | 0.19 to 0.43 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.26 | 0.27 | 0.16 to 0.45 | |
| encode/qr-unicode | featherqr-jit | jit | 30.95 | 25.27 | 20.15 to 31.38 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 29.59 | 28.42 | 22.82 to 30.90 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.15 | 0.18 | -0.10 to 0.63 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.06 | 0.24 | 0.01 to 0.58 | |
| encode/qr-unicode | fast_qr-default | default | 0.59 | 0.18 | 0.12 to 0.21 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.58 | 0.16 | 0.12 to 0.21 | |
| encode/qr-unicode | zxingcpp-default | default | 0.93 | 0.26 | 0.20 to 0.36 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.93 | 0.27 | 0.20 to 0.34 | |
| encode/qr-unicode | zint-default | default | 0.89 | 0.23 | 0.14 to 0.29 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 0.89 | 0.20 | 0.14 to 0.27 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 27.67 | 17.27 | 13.75 to 20.87 | |
| encode/qr-unicode | qrcoder | jit | 26.98 | 15.21 | 11.80 to 18.71 | |
| encode/qr-unicode | qrcodegenerator | jit | 25.33 | 16.04 | 11.46 to 20.61 | |
| encode/qr-unicode | codeglyphx | jit | 27.43 | 15.10 | 12.13 to 17.51 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.25 | 25.00 | 17.35 to 34.95 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.94 | 0.12 | 0.03 to 0.23 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.20 | 0.48 | 0.36 to 0.59 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.19 | 0.47 | 0.39 to 0.61 | |
| encode/qr-unicode | go-qrcode-default | default | 1.04 | 0.54 | 0.43 to 0.67 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 1.04 | 0.54 | 0.45 to 0.65 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 29.54 | 21.82 | 15.23 to 27.99 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 30.30 | 23.00 | 17.55 to 27.56 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.11 | 0.33 | 0.01 to 0.72 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.06 | 0.35 | -0.05 to 0.86 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.60 | 0.29 | 0.19 to 0.34 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.30 | 0.23 to 0.34 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.93 | 0.10 | 0.03 to 0.19 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.96 | 0.06 | -0.03 to 0.16 | |
| decode-matrix/qr-unicode | zxing-net | jit | 27.83 | 13.82 | 9.87 to 17.29 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 28.28 | 32.98 | 26.59 to 36.57 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 81.55 | 17.07 | 7.86 to 24.89 | |
| decode-matrix/qr-unicode | quirc-default | default | 0.91 | 0.03 | -0.06 to 0.12 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 0.90 | 0.05 | -0.00 to 0.14 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.22 | 0.04 | -0.06 to 0.13 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.20 | 0.08 | -0.03 to 0.16 | |
| decode-image/qr-unicode | featherqr-jit | jit | 29.06 | 43.32 | 37.17 to 47.98 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 31.03 | 42.42 | 35.58 to 46.82 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.22 | 0.35 | -0.06 to 0.72 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.20 | 0.31 | -0.06 to 0.59 | |
| decode-image/qr-unicode | rqrr-default | default | 0.68 | 4.39 | 4.34 to 4.84 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.67 | 3.12 | 3.02 to 3.36 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.14 | 0.21 | 0.14 to 0.32 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 1.13 | 0.20 | 0.13 to 0.30 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 29.75 | 5.03 | 2.34 to 8.67 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 29.35 | 7.52 | 4.43 to 10.74 | |
| decode-image/qr-unicode | zxing-net | jit | 30.71 | 23.91 | 17.97 to 28.31 | |
| decode-image/qr-unicode | codeglyphx | jit | 29.26 | 41.88 | 34.48 to 44.88 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 184.21 | 46.33 | 32.06 to 61.16 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.84 | 30.33 | 20.39 to 39.92 | |
| decode-image/qr-unicode | quirc-default | default | 1.11 | 0.65 | 0.58 to 0.77 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 1.10 | 0.57 | 0.49 to 0.64 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.12 | 1.30 | 1.06 to 1.42 | |
| decode-image/qr-unicode | gozxing-default | default | 1.25 | 0.35 | 0.25 to 0.45 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.25 | 0.33 | 0.22 to 0.48 | |
| encode/qr-wifi | featherqr-jit | jit | 30.04 | 29.44 | 23.88 to 33.19 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 31.44 | 25.20 | 20.41 to 30.77 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.05 | 0.64 | 0.12 to 0.92 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.14 | 0.47 | -0.01 to 0.89 | |
| encode/qr-wifi | fast_qr-default | default | 0.59 | 0.14 | 0.08 to 0.20 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.16 | 0.09 to 0.21 | |
| encode/qr-wifi | zxingcpp-default | default | 0.92 | 0.22 | 0.13 to 0.28 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.20 | 0.13 to 0.28 | |
| encode/qr-wifi | zint-default | default | 0.89 | 0.17 | 0.09 to 0.24 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 0.89 | 0.16 | 0.09 to 0.25 | |
| encode/qr-wifi | zxingcpp-net | jit | 28.24 | 4.22 | -0.04 to 7.27 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 27.84 | 4.74 | -0.27 to 8.44 | |
| encode/qr-wifi | zxing-net | jit | 26.90 | 20.23 | 14.66 to 22.95 | |
| encode/qr-wifi | qrcoder | jit | 28.07 | 16.17 | 9.66 to 19.73 | |
| encode/qr-wifi | qrcodegenerator | jit | 25.64 | 17.80 | 9.67 to 21.35 | |
| encode/qr-wifi | codeglyphx | jit | 28.37 | 11.29 | 5.12 to 16.41 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.75 | 8.69 | 1.67 to 19.89 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.95 | 0.10 | 0.03 to 0.18 | |
| encode/qr-wifi | qrcode-default | default | 0.57 | 0.31 | 0.25 to 0.36 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.58 | 0.30 | 0.24 to 0.36 | |
| encode/qr-wifi | gozxing-default | default | 1.19 | 0.33 | 0.21 to 0.42 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.20 | 0.34 | 0.23 to 0.46 | |
| encode/qr-wifi | go-qrcode-default | default | 1.02 | 0.35 | 0.22 to 0.46 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 1.04 | 0.33 | 0.27 to 0.46 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 29.69 | 22.73 | 18.08 to 26.47 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 30.84 | 21.63 | 17.30 to 25.33 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.06 | 0.32 | -0.03 to 0.72 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.18 | 0.22 | -0.11 to 0.63 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.58 | 0.18 | 0.12 to 0.21 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.18 | 0.13 to 0.22 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.94 | 0.09 | 0.01 to 0.17 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.93 | 0.10 | 0.02 to 0.15 | |
| decode-matrix/qr-wifi | zxing-net | jit | 29.46 | 12.15 | 8.51 to 17.10 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 27.76 | 29.34 | 24.05 to 35.34 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 78.41 | 3.30 | -2.85 to 14.67 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.90 | 0.04 | -0.06 to 0.09 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 0.89 | 0.02 | -0.05 to 0.09 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.18 | 0.04 | -0.08 to 0.14 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.19 | 0.04 | -0.02 to 0.12 | |
| decode-image/qr-wifi | featherqr-jit | jit | 29.84 | 42.37 | 38.43 to 46.74 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 30.52 | 41.89 | 35.48 to 46.52 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.14 | 0.35 | -0.00 to 0.62 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.15 | 0.44 | 0.05 to 0.81 | |
| decode-image/qr-wifi | rqrr-default | default | 0.68 | 4.23 | 4.12 to 4.36 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.66 | 2.91 | 2.82 to 3.01 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.13 | 0.19 | 0.14 to 0.26 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 1.11 | 0.20 | 0.13 to 0.27 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 29.85 | 8.50 | 1.88 to 11.58 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 29.56 | 7.59 | 3.87 to 12.55 | |
| decode-image/qr-wifi | zxing-net | jit | 28.39 | 27.68 | 22.18 to 30.75 | |
| decode-image/qr-wifi | codeglyphx | jit | 28.89 | 41.06 | 34.97 to 42.65 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 187.80 | 44.99 | 26.03 to 57.91 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.19 | 14.90 | 8.03 to 26.05 | |
| decode-image/qr-wifi | quirc-default | default | 1.05 | 0.58 | 0.52 to 0.71 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 1.05 | 0.48 | 0.39 to 0.59 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.04 | 1.00 | 0.88 to 1.22 | |
| decode-image/qr-wifi | gozxing-default | default | 1.22 | 0.26 | 0.18 to 0.35 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 1.23 | 0.26 | 0.17 to 0.38 | |
| encode/microqr-numeric | featherqr-jit | jit | 29.38 | 14.34 | 10.00 to 18.88 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 31.70 | 12.51 | 7.69 to 17.01 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.11 | -0.39 to 0.55 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.03 | 0.06 | -0.34 to 0.35 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.92 | 0.04 | -0.02 to 0.15 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.06 | -0.02 to 0.14 | |
| encode/microqr-numeric | zint-default | default | 0.89 | 0.02 | -0.02 to 0.10 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 0.89 | 0.04 | -0.05 to 0.09 | |
| encode/microqr-numeric | zxingcpp-net | jit | 27.40 | 2.78 | -1.80 to 7.85 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 29.76 | 0.31 | -3.05 to 6.71 | |
| encode/microqr-numeric | qrcoder | jit | 29.35 | 11.39 | 7.74 to 16.93 | |
| encode/microqr-numeric | codeglyphx | jit | 27.50 | 6.01 | 1.18 to 8.99 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.93 | 0.01 | -0.07 to 0.11 | |
| encode/microqr-numeric | qrcode-default | default | 0.57 | 0.01 | -0.03 to 0.07 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.01 | -0.04 to 0.07 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 30.46 | 16.34 | 9.65 to 21.90 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 29.52 | 17.58 | 11.90 to 20.58 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.13 | 0.11 | -0.23 to 0.84 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.03 | 0.07 | -0.29 to 0.45 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.92 | 0.09 | 0.03 to 0.15 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.10 | 0.03 to 0.15 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 27.84 | 21.65 | 15.69 to 24.19 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 28.85 | 33.51 | 29.98 to 37.05 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 31.45 | 31.76 | 26.90 to 39.60 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.01 | 0.11 | -0.28 to 0.36 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.98 | 0.09 | -0.28 to 0.32 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.97 | 0.21 | 0.15 to 0.25 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.96 | 0.19 | 0.14 to 0.26 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 29.71 | 6.59 | 1.10 to 10.68 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 29.67 | 6.06 | 0.79 to 9.90 | |
| decode-image/microqr-numeric | codeglyphx | jit | 29.26 | 26.48 | 21.34 to 31.66 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 156.57 | 24.29 | 13.66 to 41.50 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 30.15 | 17.34 | 10.08 to 19.20 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 31.11 | 11.96 | 7.50 to 16.93 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.12 | 0.05 | -0.47 to 0.41 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.03 | 0.08 | -0.35 to 0.56 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.92 | 0.04 | -0.03 to 0.12 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.06 | 0.00 to 0.11 | |
| encode/microqr-alphanumeric | zint-default | default | 0.90 | 0.04 | -0.02 to 0.10 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.90 | 0.03 | -0.02 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 29.51 | 2.08 | -2.26 to 6.46 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 28.28 | 4.18 | -1.55 to 7.45 | |
| encode/microqr-alphanumeric | qrcoder | jit | 29.59 | 15.11 | 8.26 to 20.43 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 30.14 | 3.21 | -0.90 to 9.87 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.93 | 0.01 | -0.06 to 0.05 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 28.86 | 15.93 | 11.30 to 21.57 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 31.09 | 17.45 | 11.14 to 21.63 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.10 | -0.30 to 0.54 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.11 | -0.02 | -0.33 to 0.36 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.92 | 0.09 | 0.01 to 0.17 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.92 | 0.09 | 0.02 to 0.16 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 27.51 | 18.96 | 14.64 to 22.91 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 28.08 | 33.73 | 30.08 to 37.21 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 29.90 | 35.23 | 28.54 to 37.52 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.13 | 0.08 | -0.32 to 0.50 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.06 | 0.16 | -0.35 to 0.37 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.99 | 0.22 | 0.18 to 0.29 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.98 | 0.22 | 0.13 to 0.30 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 31.47 | 5.81 | -0.26 to 10.98 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 30.10 | 5.34 | 0.12 to 10.42 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 28.30 | 26.22 | 21.47 to 31.35 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 150.33 | 30.54 | 23.33 to 38.17 | |
| encode/microqr-byte | featherqr-jit | jit | 31.09 | 15.12 | 7.87 to 19.88 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 30.78 | 12.08 | 5.73 to 15.40 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.09 | 0.08 | -0.31 to 0.62 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.02 | 0.06 | -0.34 to 0.39 | |
| encode/microqr-byte | zxingcpp-default | default | 0.93 | 0.05 | 0.02 to 0.11 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.92 | 0.06 | 0.03 to 0.10 | |
| encode/microqr-byte | zint-default | default | 0.90 | 0.02 | -0.02 to 0.05 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 0.89 | 0.05 | 0.01 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 27.73 | 3.80 | -0.58 to 7.76 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 27.73 | 2.53 | -2.17 to 5.09 | |
| encode/microqr-byte | qrcoder | jit | 29.44 | 13.15 | 10.10 to 19.72 | |
| encode/microqr-byte | codeglyphx | jit | 27.76 | 7.50 | 3.66 to 9.92 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.91 | 0.02 | -0.02 to 0.06 | |
| encode/microqr-byte | qrcode-default | default | 0.56 | 0.02 | -0.00 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.57 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 29.48 | 15.33 | 11.51 to 19.67 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 29.77 | 16.85 | 12.57 to 21.21 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.04 | 0.11 | -0.19 to 0.36 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.99 | 0.07 | -0.22 to 0.33 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.93 | 0.08 | 0.04 to 0.12 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.92 | 0.08 | 0.03 to 0.13 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 27.71 | 19.06 | 13.25 to 23.42 | |
| decode-image/microqr-byte | featherqr-jit | jit | 30.55 | 30.91 | 27.58 to 36.35 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 30.14 | 33.22 | 26.89 to 35.91 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.12 | 0.13 | -0.33 to 0.45 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.95 | 0.19 | -0.12 to 0.50 | |
| decode-image/microqr-byte | zxingcpp-default | default | 0.99 | 0.22 | 0.16 to 0.27 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.97 | 0.21 | 0.17 to 0.26 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 28.24 | 6.89 | 2.39 to 10.31 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 28.17 | 5.95 | 0.80 to 10.27 | |
| decode-image/microqr-byte | codeglyphx | jit | 27.22 | 29.07 | 23.77 to 33.23 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 148.78 | 29.70 | 15.01 to 40.18 | |
| encode/rmqr-numeric | featherqr-jit | jit | 30.78 | 14.25 | 9.19 to 18.46 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 30.05 | 14.33 | 10.23 to 19.92 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.06 | 0.06 | -0.26 to 0.44 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.99 | 0.09 | -0.33 to 0.31 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.91 | 0.07 | 0.02 to 0.10 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.05 | 0.01 to 0.08 | |
| encode/rmqr-numeric | zint-default | default | 0.90 | 0.03 | -0.02 to 0.09 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 0.90 | 0.03 | -0.02 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 28.43 | 2.76 | -0.85 to 7.80 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 27.68 | 3.06 | -0.81 to 5.25 | |
| encode/rmqr-numeric | codeglyphx | jit | 28.22 | 5.22 | 2.31 to 9.01 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 30.75 | 14.91 | 9.13 to 20.49 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 30.36 | 17.86 | 12.86 to 20.22 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.95 | 0.07 | -0.23 to 0.58 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.11 | -0.09 | -0.43 to 0.33 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.93 | 0.08 | 0.04 to 0.13 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.91 | 0.09 | 0.05 to 0.13 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 27.58 | 15.15 | 9.60 to 18.27 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 29.05 | 36.53 | 29.94 to 40.03 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 31.06 | 34.84 | 30.02 to 40.72 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.05 | 0.05 | -0.34 to 0.47 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.98 | 0.04 | -0.33 to 0.36 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 0.98 | 0.23 | 0.18 to 0.27 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.97 | 0.22 | 0.19 to 0.26 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 29.23 | 5.55 | 2.09 to 10.80 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 28.57 | 5.35 | 2.30 to 7.94 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 28.98 | 16.00 | 12.31 to 21.02 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 28.98 | 15.23 | 10.66 to 19.15 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.98 | 0.10 | -0.26 to 0.43 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.97 | 0.07 | -0.18 to 0.40 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.90 | 0.06 | 0.03 to 0.09 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.06 | 0.03 to 0.09 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.88 | 0.04 | 0.01 to 0.07 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.88 | 0.04 | 0.00 to 0.06 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 27.99 | 3.13 | -2.19 to 7.51 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 27.42 | 2.64 | -2.58 to 5.26 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 27.65 | 4.23 | -0.00 to 6.13 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 28.35 | 16.20 | 12.09 to 20.18 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 27.58 | 19.57 | 13.42 to 22.69 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.99 | 0.01 | -0.29 to 0.49 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.93 | 0.05 | -0.29 to 0.37 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.90 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.08 | 0.05 to 0.13 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 26.17 | 16.34 | 12.25 to 20.26 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 28.87 | 34.12 | 29.60 to 38.36 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 27.36 | 36.85 | 33.08 to 39.77 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.03 | 0.15 | -0.23 to 0.55 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.04 | 0.02 | -0.38 to 0.39 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.05 | 0.33 | 0.30 to 0.38 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 1.02 | 0.32 | 0.30 to 0.36 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 27.85 | 5.97 | 1.32 to 9.37 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 30.93 | 2.72 | 0.07 to 6.88 | |
| encode/rmqr-byte | featherqr-jit | jit | 30.39 | 16.51 | 10.48 to 21.18 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 29.71 | 15.18 | 10.82 to 20.37 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.03 | 0.12 | -0.22 to 0.54 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.99 | 0.23 | -0.24 to 0.58 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.89 | 0.09 | 0.07 to 0.13 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.10 | 0.06 to 0.13 | |
| encode/rmqr-byte | zint-default | default | 0.87 | 0.06 | 0.02 to 0.10 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 0.87 | 0.05 | 0.03 to 0.09 | |
| encode/rmqr-byte | zxingcpp-net | jit | 27.94 | 1.75 | -1.55 to 7.91 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 29.30 | 0.60 | -2.33 to 6.29 | |
| encode/rmqr-byte | codeglyphx | jit | 27.16 | 7.56 | 3.48 to 11.00 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 30.09 | 16.40 | 11.68 to 22.65 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 29.48 | 20.44 | 14.20 to 24.37 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.00 | 0.19 | -0.13 to 0.46 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.99 | 0.04 | -0.36 to 0.42 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.92 | 0.10 | 0.08 to 0.15 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.92 | 0.10 | 0.05 to 0.15 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 27.89 | 17.65 | 13.63 to 21.27 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 29.24 | 38.14 | 32.59 to 42.41 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 31.34 | 37.56 | 33.02 to 43.76 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.25 | 0.19 | -0.12 to 0.59 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 2.17 | 0.18 | -0.16 to 0.57 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.32 | 0.63 | 0.56 to 0.68 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.29 | 0.62 | 0.56 to 0.65 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 28.91 | 6.05 | 1.62 to 9.68 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 28.69 | 6.76 | 4.39 to 10.43 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 55.64 (27.18) | 54.62 (24.03) | 2.47 (0.51) | 2.39 (0.36) | 0.70 (0.12) | 0.68 (0.12) | 1.02 (0.13) | 1.02 (0.13) | 0.95 (0.09) | 0.96 (0.09) | 31.72 (3.41) | 30.00 (2.29) | 42.28 (13.38) | 40.56 (14.11) | 39.98 (14.49) | 36.82 (9.87) | 85.75 (11.35) | 0.99 (0.07) | 0.71 (0.15) | 0.70 (0.14) | 1.30 (0.13) | 1.31 (0.15) | 1.15 (0.14) | 1.13 (0.11) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 50.44 (21.04) | 51.11 (21.26) | 2.43 (0.43) | 2.19 (0.22) |  |  | 1.00 (0.09) | 0.99 (0.09) |  |  |  |  | 37.55 (9.77) |  |  | 60.38 (33.89) | 81.43 (3.98) |  |  |  | 1.20 (0.02) | 1.22 (0.03) |  |  | 0.63 (0.06) | 0.63 (0.06) | 0.92 (0.02) | 0.89 (0.01) |  |  |
| decode-image/qr-numeric | 67.69 (39.60) | 68.50 (38.85) | 2.47 (0.34) | 2.43 (0.27) |  |  | 1.20 (0.19) | 1.20 (0.21) |  |  | 35.37 (6.45) | 33.85 (4.97) | 48.38 (20.11) |  |  | 68.69 (40.90) | 92.13 (12.87) |  |  |  | 1.36 (0.17) | 1.37 (0.19) |  |  | 3.58 (2.97) | 2.57 (1.96) | 1.39 (0.43) | 1.29 (0.34) | 216.26 (37.80) | 2.59 (0.69) |
| encode/qr-alphanumeric | 56.67 (26.55) | 55.88 (25.45) | 2.48 (0.41) | 2.37 (0.39) | 0.70 (0.13) | 0.69 (0.14) | 1.06 (0.17) | 1.07 (0.17) | 0.99 (0.12) | 1.00 (0.12) | 30.37 (3.17) | 31.51 (3.64) | 43.56 (16.21) | 41.89 (14.45) | 42.71 (17.02) | 38.93 (11.28) | 86.06 (9.82) | 1.00 (0.07) | 0.79 (0.21) | 0.78 (0.21) | 1.41 (0.23) | 1.42 (0.25) | 1.24 (0.22) | 1.21 (0.20) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 49.80 (20.90) | 51.18 (21.62) | 2.32 (0.36) | 2.32 (0.26) |  |  | 1.01 (0.09) | 1.01 (0.09) |  |  |  |  | 39.41 (12.76) |  |  | 61.57 (34.47) | 80.97 (3.09) |  |  |  | 1.19 (0.03) | 1.21 (0.03) |  |  | 0.68 (0.10) | 0.67 (0.09) | 0.90 (0.01) | 0.90 (0.02) |  |  |
| decode-image/qr-alphanumeric | 70.22 (41.41) | 69.74 (41.03) | 2.35 (0.25) | 2.35 (0.25) |  |  | 1.25 (0.15) | 1.23 (0.16) |  |  | 34.84 (5.87) | 34.81 (5.37) | 49.99 (22.40) |  |  | 69.10 (39.10) | 97.02 (13.82) |  |  |  | 1.47 (0.24) | 1.47 (0.26) |  |  | 4.45 (3.79) | 3.16 (2.51) | 1.63 (0.58) | 1.51 (0.46) | 224.14 (39.28) | 2.98 (0.91) |
| encode/qr-url | 58.71 (28.35) | 57.71 (25.92) | 2.59 (0.57) | 2.53 (0.54) | 0.72 (0.15) | 0.72 (0.15) | 1.12 (0.20) | 1.12 (0.20) | 1.05 (0.16) | 1.07 (0.15) | 30.98 (3.67) | 31.17 (2.60) | 44.85 (15.50) | 42.20 (13.11) | 42.83 (16.23) | 39.85 (11.36) | 86.48 (8.52) | 1.04 (0.11) | 0.88 (0.30) | 0.88 (0.30) | 1.57 (0.38) | 1.57 (0.38) | 1.37 (0.35) | 1.36 (0.34) |  |  |  |  |  |  |
| decode-matrix/qr-url | 50.41 (21.32) | 52.12 (23.24) | 2.43 (0.38) | 2.30 (0.34) |  |  | 1.02 (0.09) | 1.02 (0.09) |  |  |  |  | 43.17 (15.33) |  |  | 65.99 (38.72) | 84.07 (3.63) |  |  |  | 1.24 (0.05) | 1.20 (0.03) |  |  | 0.74 (0.16) | 0.74 (0.17) | 0.94 (0.04) | 0.92 (0.03) |  |  |
| decode-image/qr-url | 70.80 (41.16) | 71.38 (41.20) | 2.51 (0.32) | 2.51 (0.37) |  |  | 1.28 (0.17) | 1.26 (0.19) |  |  | 36.64 (6.80) | 34.45 (5.75) | 53.85 (26.97) |  |  | 74.73 (47.78) | 97.29 (18.32) |  |  |  | 1.54 (0.29) | 1.53 (0.27) |  |  | 4.78 (4.11) | 3.51 (2.85) | 1.70 (0.63) | 1.55 (0.49) | 222.56 (43.89) | 3.13 (1.05) |
| encode/qr-unicode | 56.22 (25.27) | 58.01 (28.42) | 2.32 (0.18) | 2.31 (0.24) | 0.77 (0.18) | 0.75 (0.16) | 1.19 (0.26) | 1.21 (0.27) | 1.12 (0.23) | 1.09 (0.20) | rejected | rejected | 44.94 (17.27) | 42.19 (15.21) | 41.37 (16.04) | 42.53 (15.10) | 102.25 (25.00) | 1.06 (0.12) | rejected | rejected | 1.68 (0.48) | 1.66 (0.47) | 1.58 (0.54) | 1.58 (0.54) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 51.36 (21.82) | 53.30 (23.00) | 2.44 (0.33) | 2.41 (0.35) |  |  | 1.02 (0.10) | 1.02 (0.06) |  |  |  |  | 41.65 (13.82) |  |  | 61.26 (32.98) | 98.62 (17.07) |  |  |  | 1.26 (0.04) | 1.28 (0.08) |  |  | 0.89 (0.29) | 0.87 (0.30) | 0.94 (0.03) | 0.95 (0.05) |  |  |
| decode-image/qr-unicode | 72.38 (43.32) | 73.45 (42.42) | 2.57 (0.35) | 2.51 (0.31) |  |  | 1.34 (0.21) | 1.33 (0.20) |  |  | 34.79 (5.03) | 36.87 (7.52) | 54.62 (23.91) |  |  | 71.14 (41.88) | 110.18 (30.33) |  |  |  | 1.59 (0.35) | 1.58 (0.33) |  |  | 5.07 (4.39) | 3.78 (3.12) | 1.76 (0.65) | 1.67 (0.57) | 230.54 (46.33) | 3.42 (1.30) |
| encode/qr-wifi | 59.48 (29.44) | 56.63 (25.20) | 2.70 (0.64) | 2.61 (0.47) | 0.74 (0.14) | 0.73 (0.16) | 1.13 (0.22) | 1.11 (0.20) | 1.05 (0.17) | 1.05 (0.16) | 32.45 (4.22) | 32.58 (4.74) | 47.13 (20.23) | 44.24 (16.17) | 43.44 (17.80) | 39.65 (11.29) | 87.44 (8.69) | 1.05 (0.10) | 0.88 (0.31) | 0.88 (0.30) | 1.52 (0.33) | 1.54 (0.34) | 1.37 (0.35) | 1.37 (0.33) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 52.41 (22.73) | 52.47 (21.63) | 2.38 (0.32) | 2.39 (0.22) |  |  | 1.04 (0.09) | 1.03 (0.10) |  |  |  |  | 41.62 (12.15) |  |  | 57.10 (29.34) | 81.71 (3.30) |  |  |  | 1.22 (0.04) | 1.22 (0.04) |  |  | 0.76 (0.18) | 0.75 (0.18) | 0.94 (0.04) | 0.90 (0.02) |  |  |
| decode-image/qr-wifi | 72.21 (42.37) | 72.41 (41.89) | 2.50 (0.35) | 2.59 (0.44) |  |  | 1.32 (0.19) | 1.31 (0.20) |  |  | 38.36 (8.50) | 37.15 (7.59) | 56.07 (27.68) |  |  | 69.95 (41.06) | 99.09 (14.90) |  |  |  | 1.48 (0.26) | 1.49 (0.26) |  |  | 4.90 (4.23) | 3.56 (2.91) | 1.64 (0.58) | 1.53 (0.48) | 232.79 (44.99) | 3.04 (1.00) |
| encode/microqr-numeric | 43.73 (14.34) | 44.21 (12.51) | 2.17 (0.11) | 2.09 (0.06) |  |  | 0.97 (0.04) | 0.97 (0.06) | 0.91 (0.02) | 0.93 (0.04) | 30.18 (2.78) | 30.08 (0.31) |  | 40.74 (11.39) |  | 33.51 (6.01) |  | 0.94 (0.01) | 0.58 (0.01) | 0.59 (0.01) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 46.81 (16.34) | 47.10 (17.58) | 2.24 (0.11) | 2.09 (0.07) |  |  | 1.01 (0.09) | 1.01 (0.10) |  |  |  |  |  |  |  | 49.49 (21.65) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 62.36 (33.51) | 63.21 (31.76) | 2.11 (0.11) | 2.07 (0.09) |  |  | 1.18 (0.21) | 1.15 (0.19) |  |  | 36.30 (6.59) | 35.73 (6.06) |  |  |  | 55.74 (26.48) |  |  |  |  |  |  |  |  |  |  |  |  | 180.87 (24.29) |  |
| encode/microqr-alphanumeric | 47.50 (17.34) | 43.07 (11.96) | 2.17 (0.05) | 2.11 (0.08) |  |  | 0.96 (0.04) | 0.96 (0.06) | 0.93 (0.04) | 0.93 (0.03) | 31.59 (2.08) | 32.46 (4.18) |  | 44.71 (15.11) |  | 33.35 (3.21) |  | 0.94 (0.01) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 44.80 (15.93) | 48.54 (17.45) | 2.20 (0.10) | 2.09 (-0.02) |  |  | 1.01 (0.09) | 1.00 (0.09) |  |  |  |  |  |  |  | 46.47 (18.96) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 61.81 (33.73) | 65.13 (35.23) | 2.22 (0.08) | 2.22 (0.16) |  |  | 1.22 (0.22) | 1.20 (0.22) |  |  | 37.28 (5.81) | 35.44 (5.34) |  |  |  | 54.51 (26.22) |  |  |  |  |  |  |  |  |  |  |  |  | 180.87 (30.54) |  |
| encode/microqr-byte | 46.21 (15.12) | 42.86 (12.08) | 2.17 (0.08) | 2.08 (0.06) |  |  | 0.98 (0.05) | 0.98 (0.06) | 0.92 (0.02) | 0.94 (0.05) | 31.52 (3.80) | 30.26 (2.53) |  | 42.59 (13.15) |  | 35.26 (7.50) |  | 0.94 (0.02) | 0.57 (0.02) | 0.59 (0.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 44.81 (15.33) | 46.62 (16.85) | 2.15 (0.11) | 2.06 (0.07) |  |  | 1.01 (0.08) | 1.00 (0.08) |  |  |  |  |  |  |  | 46.78 (19.06) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 61.46 (30.91) | 63.36 (33.22) | 2.25 (0.13) | 2.14 (0.19) |  |  | 1.21 (0.22) | 1.18 (0.21) |  |  | 35.13 (6.89) | 34.12 (5.95) |  |  |  | 56.29 (29.07) |  |  |  |  |  |  |  |  |  |  |  |  | 178.48 (29.70) |  |
| encode/rmqr-numeric | 45.03 (14.25) | 44.38 (14.33) | 2.12 (0.06) | 2.07 (0.09) |  |  | 0.98 (0.07) | 0.96 (0.05) | 0.93 (0.03) | 0.92 (0.03) | 31.19 (2.76) | 30.74 (3.06) |  |  |  | 33.44 (5.22) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 45.65 (14.91) | 48.22 (17.86) | 2.02 (0.07) | 2.02 (-0.09) |  |  | 1.00 (0.08) | 0.99 (0.09) |  |  |  |  |  |  |  | 42.73 (15.15) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 65.58 (36.53) | 65.91 (34.84) | 2.10 (0.05) | 2.02 (0.04) |  |  | 1.21 (0.23) | 1.19 (0.22) |  |  | 34.78 (5.55) | 33.93 (5.35) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 44.98 (16.00) | 44.21 (15.23) | 2.08 (0.10) | 2.04 (0.07) |  |  | 0.96 (0.06) | 0.95 (0.06) | 0.92 (0.04) | 0.91 (0.04) | 31.11 (3.13) | 30.06 (2.64) |  |  |  | 31.87 (4.23) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 44.55 (16.20) | 47.16 (19.57) | 2.00 (0.01) | 1.98 (0.05) |  |  | 0.99 (0.09) | 0.98 (0.08) |  |  |  |  |  |  |  | 42.51 (16.34) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 62.98 (34.12) | 64.21 (36.85) | 2.17 (0.15) | 2.06 (0.02) |  |  | 1.38 (0.33) | 1.35 (0.32) |  |  | 33.82 (5.97) | 33.65 (2.72) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 46.89 (16.51) | 44.89 (15.18) | 2.16 (0.12) | 2.21 (0.23) |  |  | 0.99 (0.09) | 0.99 (0.10) | 0.92 (0.06) | 0.92 (0.05) | 29.68 (1.75) | 29.90 (0.60) |  |  |  | 34.72 (7.56) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 46.49 (16.40) | 49.92 (20.44) | 2.19 (0.19) | 2.03 (0.04) |  |  | 1.02 (0.10) | 1.02 (0.10) |  |  |  |  |  |  |  | 45.53 (17.65) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 67.38 (38.14) | 68.90 (37.56) | 2.44 (0.19) | 2.35 (0.18) |  |  | 1.94 (0.63) | 1.91 (0.62) |  |  | 34.95 (6.05) | 35.46 (6.76) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
