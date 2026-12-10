5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 25.46 | 30.07 | 24.94 to 35.58 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 26.18 | 26.36 | 20.71 to 31.07 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.74 | 0.42 | 0.12 to 0.77 | |
| encode/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.74 | 0.49 | 0.29 to 0.95 | |
| encode/qr-numeric | fast_qr-default | default | 0.43 | 0.11 | 0.08 to 0.14 | |
| encode/qr-numeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.11 | 0.08 to 0.13 | |
| encode/qr-numeric | zxingcpp-default | default | 0.74 | 0.15 | 0.11 to 0.17 | |
| encode/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.74 | 0.15 | 0.12 to 0.18 | |
| encode/qr-numeric | zint-default | default | 0.72 | 0.11 | 0.08 to 0.13 | |
| encode/qr-numeric | zint-v3 | -march=x86-64-v3 | 0.72 | 0.11 | 0.09 to 0.14 | |
| encode/qr-numeric | zxingcpp-net | jit | 24.53 | 2.27 | -1.79 to 8.18 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 24.31 | 2.53 | -2.48 to 8.72 | |
| encode/qr-numeric | zxing-net | jit | 24.85 | 18.20 | 11.43 to 22.77 | |
| encode/qr-numeric | qrcoder | jit | 24.04 | 15.88 | 10.47 to 21.16 | |
| encode/qr-numeric | qrcodegenerator | jit | 21.67 | 17.43 | 11.42 to 22.12 | |
| encode/qr-numeric | codeglyphx | jit | 25.34 | 8.63 | 3.87 to 14.41 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 64.11 | 7.29 | 2.07 to 11.57 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.06 | 0.03 to 0.08 | |
| encode/qr-numeric | qrcode-default | default | 0.41 | 0.18 | 0.16 to 0.20 | |
| encode/qr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.41 | 0.19 | 0.17 to 0.20 | |
| encode/qr-numeric | gozxing-default | default | 0.99 | 0.16 | 0.09 to 0.23 | |
| encode/qr-numeric | gozxing-v3 | GOAMD64=v3 | 0.97 | 0.18 | 0.12 to 0.24 | |
| encode/qr-numeric | go-qrcode-default | default | 0.83 | 0.16 | 0.12 to 0.20 | |
| encode/qr-numeric | go-qrcode-v3 | GOAMD64=v3 | 0.83 | 0.16 | 0.10 to 0.23 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 24.93 | 21.66 | 15.78 to 27.38 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 25.51 | 21.45 | 17.28 to 23.45 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.74 | 0.38 | -0.13 to 0.74 | |
| decode-matrix/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.70 | 0.37 | 0.07 to 0.71 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.42 | 0.06 | 0.04 to 0.09 | |
| decode-matrix/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.06 | 0.04 to 0.09 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 0.75 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-numeric | zxing-net | jit | 27.64 | 6.75 | 3.74 to 15.61 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 23.08 | 36.07 | 30.87 to 41.16 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 65.25 | 3.45 | -3.16 to 8.05 | |
| decode-matrix/qr-numeric | quirc-default | default | 0.72 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.72 | 0.01 | -0.01 to 0.04 | |
| decode-matrix/qr-numeric | gozxing-default | default | 0.97 | 0.01 | -0.04 to 0.08 | |
| decode-matrix/qr-numeric | gozxing-v3 | GOAMD64=v3 | 0.99 | -0.01 | -0.07 to 0.04 | |
| decode-image/qr-numeric | featherqr-jit | jit | 23.94 | 41.43 | 38.12 to 44.78 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 24.98 | 42.09 | 36.17 to 48.21 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 1.78 | 0.48 | 0.22 to 0.89 | |
| decode-image/qr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.78 | 0.36 | 0.00 to 0.79 | |
| decode-image/qr-numeric | rqrr-default | default | 0.46 | 3.23 | 3.21 to 3.26 | |
| decode-image/qr-numeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.46 | 2.69 | 2.67 to 2.72 | |
| decode-image/qr-numeric | zxingcpp-default | default | 0.83 | 0.22 | 0.19 to 0.24 | |
| decode-image/qr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.84 | 0.21 | 0.19 to 0.24 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 25.97 | 4.02 | 0.01 to 9.74 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 24.78 | 5.74 | 0.47 to 12.00 | |
| decode-image/qr-numeric | zxing-net | jit | 23.50 | 21.88 | 16.58 to 25.69 | |
| decode-image/qr-numeric | codeglyphx | jit | 24.05 | 45.39 | 38.25 to 49.52 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 146.63 | 29.47 | 19.22 to 37.58 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 66.07 | 11.12 | 5.27 to 15.91 | |
| decode-image/qr-numeric | quirc-default | default | 0.81 | 0.65 | 0.61 to 0.68 | |
| decode-image/qr-numeric | quirc-v3 | -march=x86-64-v3 | 0.81 | 0.55 | 0.52 to 0.58 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.46 | 0.76 | 0.71 to 0.80 | |
| decode-image/qr-numeric | gozxing-default | default | 1.00 | 0.19 | 0.13 to 0.26 | |
| decode-image/qr-numeric | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.18 | 0.11 to 0.26 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 29.20 | 27.12 | 24.63 to 34.54 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 27.05 | 28.04 | 23.74 to 32.56 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.78 | 0.36 | 0.07 to 0.71 | |
| encode/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.73 | 0.37 | 0.11 to 0.80 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.42 | 0.12 | 0.09 to 0.15 | |
| encode/qr-alphanumeric | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.41 | 0.13 | 0.11 to 0.14 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 0.75 | 0.19 | 0.17 to 0.21 | |
| encode/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.19 | 0.17 to 0.21 | |
| encode/qr-alphanumeric | zint-default | default | 0.72 | 0.14 | 0.12 to 0.17 | |
| encode/qr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.72 | 0.14 | 0.11 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 24.18 | 2.95 | -1.96 to 7.65 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 25.35 | 3.27 | -2.23 to 9.90 | |
| encode/qr-alphanumeric | zxing-net | jit | 23.77 | 16.38 | 12.26 to 21.91 | |
| encode/qr-alphanumeric | qrcoder | jit | 24.45 | 15.29 | 9.75 to 20.73 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 22.88 | 16.19 | 11.81 to 22.16 | |
| encode/qr-alphanumeric | codeglyphx | jit | 24.29 | 10.51 | 6.49 to 16.32 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 63.91 | 7.44 | 3.10 to 12.06 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.09 | 0.05 to 0.12 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.42 | 0.26 | 0.24 to 0.28 | |
| encode/qr-alphanumeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.26 | 0.23 to 0.28 | |
| encode/qr-alphanumeric | gozxing-default | default | 0.99 | 0.24 | 0.18 to 0.32 | |
| encode/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 0.97 | 0.26 | 0.20 to 0.34 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 0.82 | 0.24 | 0.18 to 0.29 | |
| encode/qr-alphanumeric | go-qrcode-v3 | GOAMD64=v3 | 0.83 | 0.24 | 0.18 to 0.30 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 25.70 | 21.01 | 14.74 to 28.75 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 25.02 | 22.86 | 16.82 to 29.43 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.74 | 0.41 | -0.01 to 1.11 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.32 | -0.06 to 0.79 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.42 | 0.11 | 0.09 to 0.13 | |
| decode-matrix/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.11 | 0.08 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 0.75 | 0.09 | 0.06 to 0.11 | |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.09 | 0.07 to 0.12 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 27.18 | 8.59 | 4.33 to 15.34 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 23.78 | 35.95 | 30.58 to 41.21 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 66.99 | 1.76 | -3.25 to 7.67 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 0.73 | 0.01 | -0.02 to 0.04 | |
| decode-matrix/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.72 | 0.01 | -0.01 to 0.04 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 0.99 | -0.01 | -0.06 to 0.07 | |
| decode-matrix/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 0.98 | 0.03 | -0.03 to 0.07 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 25.59 | 43.70 | 39.65 to 50.02 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 25.33 | 43.23 | 37.93 to 48.64 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.80 | 0.48 | 0.19 to 0.97 | |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.81 | 0.32 | 0.02 to 0.68 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.47 | 3.99 | 3.95 to 4.02 | |
| decode-image/qr-alphanumeric | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.47 | 3.34 | 3.31 to 3.35 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 0.87 | 0.18 | 0.15 to 0.20 | |
| decode-image/qr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.88 | 0.18 | 0.16 to 0.20 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 25.51 | 4.46 | 0.29 to 9.18 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 26.01 | 4.64 | -0.25 to 10.75 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 23.99 | 23.06 | 17.44 to 29.22 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 23.63 | 44.66 | 40.58 to 51.28 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 147.56 | 31.13 | 23.34 to 39.83 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 67.50 | 10.72 | 6.12 to 16.50 | |
| decode-image/qr-alphanumeric | quirc-default | default | 0.84 | 0.80 | 0.78 to 0.83 | |
| decode-image/qr-alphanumeric | quirc-v3 | -march=x86-64-v3 | 0.85 | 0.68 | 0.65 to 0.71 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.52 | 0.94 | 0.90 to 0.99 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.00 | 0.26 | 0.19 to 0.32 | |
| decode-image/qr-alphanumeric | gozxing-v3 | GOAMD64=v3 | 0.98 | 0.27 | 0.20 to 0.34 | |
| encode/qr-url | featherqr-jit | jit | 25.76 | 31.49 | 26.23 to 35.30 | |
| encode/qr-url | featherqr-jit-noavx | jit | 26.21 | 27.52 | 22.46 to 34.05 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.72 | 0.77 | 0.35 to 1.32 | |
| encode/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.72 | 0.66 | 0.30 to 1.04 | |
| encode/qr-url | fast_qr-default | default | 0.42 | 0.14 | 0.11 to 0.17 | |
| encode/qr-url | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.14 | 0.12 to 0.16 | |
| encode/qr-url | zxingcpp-default | default | 0.75 | 0.24 | 0.22 to 0.26 | |
| encode/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.74 | 0.24 | 0.22 to 0.26 | |
| encode/qr-url | zint-default | default | 0.72 | 0.18 | 0.16 to 0.21 | |
| encode/qr-url | zint-v3 | -march=x86-64-v3 | 0.72 | 0.18 | 0.15 to 0.21 | |
| encode/qr-url | zxingcpp-net | jit | 23.44 | 3.18 | -0.78 to 7.32 | |
| encode/qr-url | zxingcpp-net-own | jit | 22.85 | 4.42 | -0.11 to 8.11 | |
| encode/qr-url | zxing-net | jit | 23.44 | 18.13 | 13.91 to 25.85 | |
| encode/qr-url | qrcoder | jit | 24.21 | 14.94 | 10.40 to 21.42 | |
| encode/qr-url | qrcodegenerator | jit | 22.61 | 16.82 | 11.77 to 23.25 | |
| encode/qr-url | codeglyphx | jit | 24.61 | 11.51 | 6.31 to 16.99 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 63.57 | 8.69 | 1.89 to 13.38 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.74 | 0.11 | 0.08 to 0.14 | |
| encode/qr-url | qrcode-default | default | 0.42 | 0.35 | 0.33 to 0.37 | |
| encode/qr-url | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.36 | 0.33 to 0.38 | |
| encode/qr-url | gozxing-default | default | 0.97 | 0.40 | 0.33 to 0.45 | |
| encode/qr-url | gozxing-v3 | GOAMD64=v3 | 0.96 | 0.39 | 0.32 to 0.44 | |
| encode/qr-url | go-qrcode-default | default | 0.82 | 0.40 | 0.32 to 0.45 | |
| encode/qr-url | go-qrcode-v3 | GOAMD64=v3 | 0.83 | 0.38 | 0.30 to 0.44 | |
| decode-matrix/qr-url | featherqr-jit | jit | 24.31 | 22.88 | 20.63 to 28.13 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 25.65 | 24.37 | 19.17 to 30.24 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.70 | 0.60 | 0.05 to 1.25 | |
| decode-matrix/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.71 | 0.43 | -0.03 to 0.89 | |
| decode-matrix/qr-url | rqrr-default | default | 0.42 | 0.21 | 0.18 to 0.24 | |
| decode-matrix/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.41 | 0.21 | 0.18 to 0.23 | |
| decode-matrix/qr-url | zxingcpp-default | default | 0.75 | 0.09 | 0.07 to 0.12 | |
| decode-matrix/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.10 | 0.07 to 0.12 | |
| decode-matrix/qr-url | zxing-net | jit | 24.57 | 15.00 | 9.86 to 19.09 | |
| decode-matrix/qr-url | codeglyphx | jit | 23.97 | 42.02 | 36.70 to 47.74 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 65.50 | 4.70 | 1.03 to 7.92 | |
| decode-matrix/qr-url | quirc-default | default | 0.72 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-url | quirc-v3 | -march=x86-64-v3 | 0.72 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/qr-url | gozxing-default | default | 0.98 | 0.05 | -0.01 to 0.09 | |
| decode-matrix/qr-url | gozxing-v3 | GOAMD64=v3 | 0.97 | 0.02 | -0.04 to 0.08 | |
| decode-image/qr-url | featherqr-jit | jit | 27.62 | 41.37 | 37.76 to 50.70 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 24.61 | 45.95 | 38.00 to 51.05 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 1.78 | 0.62 | 0.17 to 1.28 | |
| decode-image/qr-url | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.85 | 0.48 | 0.19 to 0.77 | |
| decode-image/qr-url | rqrr-default | default | 0.49 | 4.40 | 4.38 to 4.43 | |
| decode-image/qr-url | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.48 | 3.73 | 3.71 to 3.78 | |
| decode-image/qr-url | zxingcpp-default | default | 0.89 | 0.19 | 0.17 to 0.22 | |
| decode-image/qr-url | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.20 | 0.18 to 0.22 | |
| decode-image/qr-url | zxingcpp-net | jit | 24.88 | 7.60 | 1.70 to 12.80 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 25.91 | 6.98 | 1.19 to 11.52 | |
| decode-image/qr-url | zxing-net | jit | 25.83 | 25.78 | 22.94 to 32.00 | |
| decode-image/qr-url | codeglyphx | jit | 23.75 | 52.48 | 48.28 to 56.62 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 146.99 | 33.26 | 25.14 to 44.06 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 67.55 | 12.42 | 6.35 to 17.58 | |
| decode-image/qr-url | quirc-default | default | 0.87 | 0.87 | 0.84 to 0.90 | |
| decode-image/qr-url | quirc-v3 | -march=x86-64-v3 | 0.87 | 0.76 | 0.74 to 0.78 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.52 | 1.17 | 1.12 to 1.22 | |
| decode-image/qr-url | gozxing-default | default | 1.00 | 0.32 | 0.24 to 0.39 | |
| decode-image/qr-url | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.30 | 0.23 to 0.38 | |
| encode/qr-unicode | featherqr-jit | jit | 25.70 | 29.97 | 25.13 to 35.38 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 26.38 | 27.00 | 22.95 to 30.29 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 1.74 | 0.52 | 0.16 to 1.10 | |
| encode/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.50 | -0.12 to 1.12 | |
| encode/qr-unicode | fast_qr-default | default | 0.43 | 0.15 | 0.12 to 0.18 | |
| encode/qr-unicode | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.16 | 0.14 to 0.18 | |
| encode/qr-unicode | zxingcpp-default | default | 0.75 | 0.30 | 0.27 to 0.33 | |
| encode/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.30 | 0.28 to 0.33 | |
| encode/qr-unicode | zint-default | default | 0.72 | 0.24 | 0.21 to 0.26 | |
| encode/qr-unicode | zint-v3 | -march=x86-64-v3 | 0.73 | 0.23 | 0.21 to 0.26 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 26.42 | 17.71 | 14.49 to 24.20 | |
| encode/qr-unicode | qrcoder | jit | 24.25 | 14.39 | 10.34 to 21.74 | |
| encode/qr-unicode | qrcodegenerator | jit | 24.43 | 13.37 | 9.81 to 21.29 | |
| encode/qr-unicode | codeglyphx | jit | 26.09 | 14.12 | 9.05 to 20.30 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 63.28 | 18.33 | 13.49 to 24.63 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.13 | 0.11 to 0.16 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 0.98 | 0.53 | 0.47 to 0.60 | |
| encode/qr-unicode | gozxing-v3 | GOAMD64=v3 | 0.97 | 0.52 | 0.44 to 0.60 | |
| encode/qr-unicode | go-qrcode-default | default | 0.81 | 0.59 | 0.52 to 0.66 | |
| encode/qr-unicode | go-qrcode-v3 | GOAMD64=v3 | 0.83 | 0.58 | 0.52 to 0.64 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 24.86 | 22.96 | 17.95 to 26.76 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 24.63 | 22.71 | 18.61 to 25.09 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.68 | 0.39 | -0.01 to 0.86 | |
| decode-matrix/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.69 | 0.45 | 0.10 to 0.93 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.42 | 0.35 | 0.33 to 0.37 | |
| decode-matrix/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.35 | 0.33 to 0.37 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 0.75 | 0.10 | 0.08 to 0.13 | |
| decode-matrix/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-unicode | zxing-net | jit | 24.39 | 15.22 | 7.86 to 19.24 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 24.20 | 33.89 | 30.04 to 39.63 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 65.65 | 13.98 | 7.94 to 19.73 | |
| decode-matrix/qr-unicode | quirc-default | default | 0.72 | 0.02 | -0.00 to 0.04 | |
| decode-matrix/qr-unicode | quirc-v3 | -march=x86-64-v3 | 0.72 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.00 | 0.05 | -0.01 to 0.13 | |
| decode-matrix/qr-unicode | gozxing-v3 | GOAMD64=v3 | 0.99 | 0.06 | -0.02 to 0.12 | |
| decode-image/qr-unicode | featherqr-jit | jit | 24.25 | 46.36 | 40.26 to 51.08 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 28.82 | 40.94 | 37.24 to 49.99 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 1.79 | 0.49 | 0.13 to 1.05 | |
| decode-image/qr-unicode | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.81 | 0.53 | 0.23 to 1.11 | |
| decode-image/qr-unicode | rqrr-default | default | 0.49 | 4.85 | 4.83 to 4.89 | |
| decode-image/qr-unicode | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.48 | 4.15 | 4.13 to 4.18 | |
| decode-image/qr-unicode | zxingcpp-default | default | 0.91 | 0.22 | 0.20 to 0.24 | |
| decode-image/qr-unicode | zxingcpp-v3 | -march=x86-64-v3 | 0.92 | 0.22 | 0.20 to 0.24 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 25.66 | 4.92 | -0.38 to 10.03 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 25.19 | 5.53 | 1.57 to 10.49 | |
| decode-image/qr-unicode | zxing-net | jit | 23.61 | 26.88 | 20.16 to 33.42 | |
| decode-image/qr-unicode | codeglyphx | jit | 24.11 | 43.29 | 39.04 to 47.47 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 147.95 | 36.67 | 27.42 to 46.03 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 66.82 | 23.59 | 16.62 to 27.64 | |
| decode-image/qr-unicode | quirc-default | default | 0.89 | 0.94 | 0.91 to 0.97 | |
| decode-image/qr-unicode | quirc-v3 | -march=x86-64-v3 | 0.89 | 0.81 | 0.79 to 0.84 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.55 | 1.42 | 1.37 to 1.47 | |
| decode-image/qr-unicode | gozxing-default | default | 1.00 | 0.41 | 0.33 to 0.46 | |
| decode-image/qr-unicode | gozxing-v3 | GOAMD64=v3 | 1.00 | 0.38 | 0.32 to 0.43 | |
| encode/qr-wifi | featherqr-jit | jit | 26.86 | 29.41 | 25.71 to 32.89 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 25.67 | 28.92 | 22.22 to 34.58 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.74 | 0.70 | 0.42 to 1.24 | |
| encode/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.72 | 0.64 | 0.31 to 1.21 | |
| encode/qr-wifi | fast_qr-default | default | 0.42 | 0.15 | 0.12 to 0.17 | |
| encode/qr-wifi | fast_qr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.15 | 0.12 to 0.18 | |
| encode/qr-wifi | zxingcpp-default | default | 0.75 | 0.24 | 0.22 to 0.27 | |
| encode/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.24 | 0.22 to 0.26 | |
| encode/qr-wifi | zint-default | default | 0.72 | 0.19 | 0.17 to 0.21 | |
| encode/qr-wifi | zint-v3 | -march=x86-64-v3 | 0.72 | 0.18 | 0.16 to 0.21 | |
| encode/qr-wifi | zxingcpp-net | jit | 25.92 | 1.52 | -2.48 to 6.14 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 24.00 | 2.87 | -0.42 to 7.07 | |
| encode/qr-wifi | zxing-net | jit | 23.75 | 17.50 | 12.67 to 20.84 | |
| encode/qr-wifi | qrcoder | jit | 23.88 | 16.18 | 10.90 to 21.43 | |
| encode/qr-wifi | qrcodegenerator | jit | 23.86 | 18.33 | 13.36 to 23.37 | |
| encode/qr-wifi | codeglyphx | jit | 24.91 | 11.42 | 6.22 to 17.51 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 64.94 | 8.43 | 2.58 to 13.23 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.75 | 0.11 | 0.08 to 0.13 | |
| encode/qr-wifi | qrcode-default | default | 0.41 | 0.36 | 0.33 to 0.37 | |
| encode/qr-wifi | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.35 | 0.33 to 0.37 | |
| encode/qr-wifi | gozxing-default | default | 0.99 | 0.37 | 0.30 to 0.45 | |
| encode/qr-wifi | gozxing-v3 | GOAMD64=v3 | 0.97 | 0.37 | 0.31 to 0.43 | |
| encode/qr-wifi | go-qrcode-default | default | 0.82 | 0.38 | 0.34 to 0.46 | |
| encode/qr-wifi | go-qrcode-v3 | GOAMD64=v3 | 0.83 | 0.39 | 0.33 to 0.45 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 26.00 | 22.25 | 17.92 to 26.77 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 25.67 | 23.69 | 18.52 to 29.31 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 1.70 | 0.43 | 0.11 to 0.76 | |
| decode-matrix/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.70 | 0.41 | 0.01 to 1.19 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.42 | 0.20 | 0.17 to 0.23 | |
| decode-matrix/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.21 | 0.19 to 0.23 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 0.75 | 0.09 | 0.07 to 0.12 | |
| decode-matrix/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/qr-wifi | zxing-net | jit | 24.73 | 16.42 | 10.43 to 20.84 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 24.61 | 33.15 | 27.99 to 39.85 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 66.98 | 2.67 | -2.12 to 8.60 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.72 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/qr-wifi | quirc-v3 | -march=x86-64-v3 | 0.72 | 0.02 | -0.01 to 0.04 | |
| decode-matrix/qr-wifi | gozxing-default | default | 0.99 | 0.03 | -0.03 to 0.10 | |
| decode-matrix/qr-wifi | gozxing-v3 | GOAMD64=v3 | 0.99 | 0.02 | -0.04 to 0.10 | |
| decode-image/qr-wifi | featherqr-jit | jit | 24.80 | 44.70 | 38.77 to 47.05 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 26.21 | 43.24 | 37.85 to 48.64 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 1.73 | 0.52 | 0.08 to 0.89 | |
| decode-image/qr-wifi | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.84 | 0.47 | 0.25 to 1.01 | |
| decode-image/qr-wifi | rqrr-default | default | 0.49 | 4.39 | 4.37 to 4.43 | |
| decode-image/qr-wifi | rqrr-v3 | -C target-cpu=x86-64-v3 | 0.48 | 3.71 | 3.68 to 3.75 | |
| decode-image/qr-wifi | zxingcpp-default | default | 0.90 | 0.20 | 0.18 to 0.23 | |
| decode-image/qr-wifi | zxingcpp-v3 | -march=x86-64-v3 | 0.90 | 0.20 | 0.18 to 0.23 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 25.33 | 5.81 | 3.25 to 11.23 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 25.11 | 8.06 | 3.56 to 11.54 | |
| decode-image/qr-wifi | zxing-net | jit | 24.82 | 27.82 | 22.63 to 33.47 | |
| decode-image/qr-wifi | codeglyphx | jit | 25.25 | 41.96 | 37.91 to 47.84 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 147.07 | 36.10 | 27.86 to 43.47 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 67.89 | 11.52 | 6.51 to 16.45 | |
| decode-image/qr-wifi | quirc-default | default | 0.87 | 0.87 | 0.84 to 0.89 | |
| decode-image/qr-wifi | quirc-v3 | -march=x86-64-v3 | 0.87 | 0.74 | 0.72 to 0.77 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 1.53 | 1.16 | 1.12 to 1.23 | |
| decode-image/qr-wifi | gozxing-default | default | 1.02 | 0.31 | 0.24 to 0.37 | |
| decode-image/qr-wifi | gozxing-v3 | GOAMD64=v3 | 0.99 | 0.32 | 0.26 to 0.40 | |
| encode/microqr-numeric | featherqr-jit | jit | 25.63 | 15.30 | 10.53 to 19.05 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 26.66 | 12.08 | 8.94 to 17.94 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 1.72 | 0.13 | -0.21 to 0.41 | |
| encode/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.05 | -0.18 to 0.26 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.75 | 0.05 | 0.03 to 0.08 | |
| encode/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.05 | 0.03 to 0.08 | |
| encode/microqr-numeric | zint-default | default | 0.72 | 0.03 | 0.00 to 0.05 | |
| encode/microqr-numeric | zint-v3 | -march=x86-64-v3 | 0.72 | 0.03 | 0.01 to 0.06 | |
| encode/microqr-numeric | zxingcpp-net | jit | 25.57 | 2.41 | -2.21 to 7.78 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 25.47 | 2.95 | -2.94 to 8.71 | |
| encode/microqr-numeric | qrcoder | jit | 23.50 | 16.41 | 10.66 to 21.78 | |
| encode/microqr-numeric | codeglyphx | jit | 25.88 | 2.39 | -0.41 to 8.07 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.74 | 0.01 | -0.01 to 0.03 | |
| encode/microqr-numeric | qrcode-default | default | 0.41 | 0.02 | -0.00 to 0.04 | |
| encode/microqr-numeric | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.42 | 0.01 | -0.01 to 0.03 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 24.55 | 16.65 | 12.34 to 22.76 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 24.31 | 17.66 | 14.86 to 22.82 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.70 | 0.19 | -0.22 to 0.38 | |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.67 | 0.11 | -0.28 to 0.38 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 0.75 | 0.08 | 0.06 to 0.10 | |
| decode-matrix/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.07 | 0.05 to 0.10 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 23.69 | 20.11 | 14.37 to 24.82 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 24.07 | 36.06 | 34.23 to 41.56 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 25.13 | 35.11 | 30.92 to 40.25 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 1.75 | 0.13 | -0.24 to 0.47 | |
| decode-image/microqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.71 | 0.13 | -0.24 to 0.39 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 0.78 | 0.23 | 0.21 to 0.25 | |
| decode-image/microqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.79 | 0.21 | 0.19 to 0.24 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 24.87 | 5.92 | 1.18 to 10.89 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 25.58 | 5.88 | 0.94 to 11.20 | |
| decode-image/microqr-numeric | codeglyphx | jit | 24.50 | 28.86 | 24.34 to 35.23 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 125.82 | 20.73 | 15.69 to 27.94 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 26.33 | 14.90 | 9.92 to 20.49 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.83 | 9.83 | 5.75 to 17.76 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.75 | -0.03 | -0.23 to 0.38 | |
| encode/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.72 | -0.01 | -0.42 to 0.40 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 0.75 | 0.06 | 0.04 to 0.08 | |
| encode/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.74 | 0.06 | 0.04 to 0.07 | |
| encode/microqr-alphanumeric | zint-default | default | 0.72 | 0.03 | 0.00 to 0.05 | |
| encode/microqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.72 | 0.03 | 0.00 to 0.05 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 24.36 | 2.52 | -1.04 to 7.16 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 24.53 | 3.04 | -1.53 to 7.86 | |
| encode/microqr-alphanumeric | qrcoder | jit | 25.39 | 15.26 | 9.64 to 20.72 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 25.32 | 4.87 | -0.82 to 8.78 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.74 | 0.02 | -0.01 to 0.04 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 25.33 | 15.59 | 10.67 to 20.22 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 25.22 | 16.18 | 10.29 to 20.66 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.76 | 0.06 | -0.23 to 0.33 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.72 | 0.02 | -0.27 to 0.42 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 0.75 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 24.63 | 17.76 | 13.03 to 22.00 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 25.08 | 35.70 | 31.17 to 40.09 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 28.03 | 31.85 | 28.83 to 40.14 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.67 | 0.18 | -0.23 to 0.48 | |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.78 | 0.05 | -0.33 to 0.41 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 0.79 | 0.24 | 0.21 to 0.25 | |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.79 | 0.23 | 0.21 to 0.26 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 25.41 | 5.63 | 1.41 to 9.82 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 24.37 | 7.24 | 1.83 to 11.57 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 25.25 | 28.10 | 23.72 to 34.57 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 124.50 | 23.83 | 15.88 to 31.54 | |
| encode/microqr-byte | featherqr-jit | jit | 26.17 | 14.46 | 9.62 to 19.20 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 25.51 | 13.50 | 10.17 to 17.82 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.68 | 0.16 | -0.09 to 0.44 | |
| encode/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.69 | 0.14 | -0.18 to 0.44 | |
| encode/microqr-byte | zxingcpp-default | default | 0.75 | 0.06 | 0.03 to 0.09 | |
| encode/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.74 | 0.06 | 0.04 to 0.09 | |
| encode/microqr-byte | zint-default | default | 0.72 | 0.03 | 0.00 to 0.04 | |
| encode/microqr-byte | zint-v3 | -march=x86-64-v3 | 0.72 | 0.03 | 0.01 to 0.06 | |
| encode/microqr-byte | zxingcpp-net | jit | 23.37 | 2.53 | -1.37 to 6.58 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 24.92 | 1.60 | -2.18 to 7.14 | |
| encode/microqr-byte | qrcoder | jit | 24.90 | 14.87 | 10.74 to 20.14 | |
| encode/microqr-byte | codeglyphx | jit | 24.15 | 7.15 | 2.69 to 12.11 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.74 | 0.02 | -0.01 to 0.04 | |
| encode/microqr-byte | qrcode-default | default | 0.41 | 0.01 | -0.01 to 0.04 | |
| encode/microqr-byte | qrcode-v3 | -C target-cpu=x86-64-v3 | 0.41 | 0.02 | 0.00 to 0.03 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 25.09 | 15.40 | 11.09 to 19.99 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 25.76 | 17.45 | 10.38 to 22.61 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 1.69 | 0.11 | -0.20 to 0.46 | |
| decode-matrix/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.74 | 0.03 | -0.27 to 0.26 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 0.75 | 0.09 | 0.05 to 0.11 | |
| decode-matrix/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 23.39 | 18.93 | 15.53 to 24.43 | |
| decode-image/microqr-byte | featherqr-jit | jit | 27.18 | 32.80 | 29.69 to 38.81 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 25.71 | 33.59 | 28.86 to 39.98 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.73 | 0.16 | -0.32 to 0.50 | |
| decode-image/microqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.71 | 0.12 | -0.21 to 0.49 | |
| decode-image/microqr-byte | zxingcpp-default | default | 0.80 | 0.24 | 0.21 to 0.26 | |
| decode-image/microqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.80 | 0.23 | 0.21 to 0.25 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 24.74 | 7.68 | 0.33 to 11.54 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 26.23 | 4.21 | 0.16 to 11.03 | |
| decode-image/microqr-byte | codeglyphx | jit | 24.51 | 30.67 | 24.16 to 36.41 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 124.58 | 22.96 | 16.94 to 28.18 | |
| encode/rmqr-numeric | featherqr-jit | jit | 28.70 | 15.99 | 11.08 to 21.69 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 26.32 | 14.78 | 11.39 to 21.32 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.77 | 0.02 | -0.31 to 0.31 | |
| encode/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.06 | -0.51 to 0.40 | |
| encode/rmqr-numeric | zxingcpp-default | default | 0.75 | 0.05 | 0.01 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.05 | 0.03 to 0.08 | |
| encode/rmqr-numeric | zint-default | default | 0.73 | 0.03 | 0.01 to 0.06 | |
| encode/rmqr-numeric | zint-v3 | -march=x86-64-v3 | 0.72 | 0.03 | -0.01 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 24.41 | 1.73 | -2.44 to 4.96 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 23.18 | 3.57 | -0.52 to 9.50 | |
| encode/rmqr-numeric | codeglyphx | jit | 24.00 | 6.16 | 1.17 to 10.57 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 25.19 | 15.78 | 11.69 to 20.72 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 24.88 | 19.10 | 14.26 to 25.17 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.71 | 0.13 | -0.16 to 0.54 | |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.69 | 0.08 | -0.34 to 0.34 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 0.75 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.08 | 0.06 to 0.11 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 25.19 | 15.81 | 12.55 to 21.18 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 25.23 | 36.84 | 32.37 to 44.16 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 25.41 | 38.54 | 33.92 to 45.81 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.72 | 0.19 | -0.12 to 0.47 | |
| decode-image/rmqr-numeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.72 | 0.09 | -0.24 to 0.46 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 0.81 | 0.25 | 0.22 to 0.28 | |
| decode-image/rmqr-numeric | zxingcpp-v3 | -march=x86-64-v3 | 0.81 | 0.25 | 0.23 to 0.27 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 25.15 | 5.39 | 0.62 to 9.54 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 25.78 | 6.24 | 1.70 to 10.08 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 26.81 | 17.42 | 12.49 to 23.31 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 27.45 | 16.10 | 11.94 to 21.47 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.71 | 0.06 | -0.28 to 0.44 | |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.76 | 0.07 | -0.29 to 0.44 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 0.75 | 0.07 | 0.04 to 0.10 | |
| encode/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.06 | 0.04 to 0.09 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.72 | 0.04 | 0.02 to 0.06 | |
| encode/rmqr-alphanumeric | zint-v3 | -march=x86-64-v3 | 0.72 | 0.04 | 0.01 to 0.07 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 24.79 | 3.28 | -1.45 to 8.52 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 23.32 | 6.77 | -1.63 to 10.02 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 25.41 | 3.79 | 0.75 to 9.53 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 24.82 | 17.09 | 11.71 to 23.14 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 25.80 | 18.33 | 12.39 to 24.92 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.70 | 0.14 | -0.25 to 0.43 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.73 | -0.01 | -0.34 to 0.35 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.76 | 0.09 | 0.06 to 0.12 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.76 | 0.08 | 0.05 to 0.11 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 23.99 | 17.60 | 13.27 to 21.33 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 24.67 | 38.25 | 32.29 to 43.12 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 25.35 | 39.71 | 34.85 to 44.69 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.78 | 0.08 | -0.32 to 0.47 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.78 | 0.09 | -0.17 to 0.28 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 0.86 | 0.40 | 0.36 to 0.42 | |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | -march=x86-64-v3 | 0.87 | 0.38 | 0.35 to 0.40 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 24.78 | 6.79 | 2.54 to 9.99 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 25.19 | 5.96 | 0.87 to 10.63 | |
| encode/rmqr-byte | featherqr-jit | jit | 27.69 | 17.45 | 12.89 to 25.35 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 26.65 | 15.64 | 11.46 to 18.51 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.71 | 0.21 | -0.10 to 0.49 | |
| encode/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.77 | 0.13 | -0.20 to 0.56 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.75 | 0.10 | 0.08 to 0.12 | |
| encode/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.75 | 0.11 | 0.08 to 0.13 | |
| encode/rmqr-byte | zint-default | default | 0.73 | 0.05 | 0.03 to 0.08 | |
| encode/rmqr-byte | zint-v3 | -march=x86-64-v3 | 0.72 | 0.06 | 0.03 to 0.08 | |
| encode/rmqr-byte | zxingcpp-net | jit | 26.49 | 0.22 | -3.28 to 7.52 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 23.04 | 3.24 | -1.90 to 6.43 | |
| encode/rmqr-byte | codeglyphx | jit | 24.78 | 8.34 | 3.68 to 13.07 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 25.66 | 18.16 | 14.41 to 23.17 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 25.15 | 20.81 | 16.29 to 26.38 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.68 | 0.22 | -0.08 to 0.54 | |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.74 | 0.15 | -0.10 to 0.46 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 0.77 | 0.10 | 0.08 to 0.13 | |
| decode-matrix/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 0.77 | 0.10 | 0.07 to 0.13 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 24.68 | 18.60 | 15.38 to 24.51 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 24.79 | 40.58 | 36.36 to 45.52 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 25.25 | 42.09 | 38.04 to 45.25 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 1.87 | 0.34 | -0.03 to 0.75 | |
| decode-image/rmqr-byte | featherqr-aot-v3 | nativeaot x86-64-v3 | 1.87 | 0.12 | -0.24 to 0.55 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.09 | 0.73 | 0.69 to 0.76 | |
| decode-image/rmqr-byte | zxingcpp-v3 | -march=x86-64-v3 | 1.11 | 0.70 | 0.68 to 0.73 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 25.29 | 10.31 | 2.71 to 13.50 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 25.93 | 6.91 | 2.37 to 11.83 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 55.53 (30.07) | 52.53 (26.36) | 2.16 (0.42) | 2.23 (0.49) | 0.53 (0.11) | 0.53 (0.11) | 0.89 (0.15) | 0.90 (0.15) | 0.83 (0.11) | 0.83 (0.11) | 26.80 (2.27) | 26.83 (2.53) | 43.05 (18.20) | 39.92 (15.88) | 39.10 (17.43) | 33.98 (8.63) | 71.41 (7.29) | 0.81 (0.06) | 0.59 (0.18) | 0.60 (0.19) | 1.15 (0.16) | 1.16 (0.18) | 0.99 (0.16) | 0.99 (0.16) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 46.59 (21.66) | 46.96 (21.45) | 2.12 (0.38) | 2.07 (0.37) |  |  | 0.84 (0.09) | 0.84 (0.09) |  |  |  |  | 34.40 (6.75) |  |  | 59.15 (36.07) | 68.70 (3.45) |  |  |  | 0.98 (0.01) | 0.98 (-0.01) |  |  | 0.49 (0.06) | 0.48 (0.06) | 0.74 (0.02) | 0.73 (0.01) |  |  |
| decode-image/qr-numeric | 65.37 (41.43) | 67.08 (42.09) | 2.26 (0.48) | 2.14 (0.36) |  |  | 1.05 (0.22) | 1.05 (0.21) |  |  | 29.99 (4.02) | 30.52 (5.74) | 45.38 (21.88) |  |  | 69.43 (45.39) | 77.19 (11.12) |  |  |  | 1.19 (0.19) | 1.18 (0.18) |  |  | 3.69 (3.23) | 3.15 (2.69) | 1.46 (0.65) | 1.36 (0.55) | 176.10 (29.47) | 2.23 (0.76) |
| encode/qr-alphanumeric | 56.32 (27.12) | 55.09 (28.04) | 2.14 (0.36) | 2.09 (0.37) | 0.54 (0.12) | 0.54 (0.13) | 0.94 (0.19) | 0.94 (0.19) | 0.86 (0.14) | 0.86 (0.14) | 27.13 (2.95) | 28.62 (3.27) | 40.15 (16.38) | 39.73 (15.29) | 39.07 (16.19) | 34.80 (10.51) | 71.35 (7.44) | 0.83 (0.09) | 0.68 (0.26) | 0.68 (0.26) | 1.23 (0.24) | 1.23 (0.26) | 1.06 (0.24) | 1.07 (0.24) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 46.70 (21.01) | 47.88 (22.86) | 2.15 (0.41) | 2.08 (0.32) |  |  | 0.84 (0.09) | 0.84 (0.09) |  |  |  |  | 35.78 (8.59) |  |  | 59.73 (35.95) | 68.75 (1.76) |  |  |  | 0.98 (-0.01) | 1.01 (0.03) |  |  | 0.53 (0.11) | 0.53 (0.11) | 0.74 (0.01) | 0.73 (0.01) |  |  |
| decode-image/qr-alphanumeric | 69.30 (43.70) | 68.56 (43.23) | 2.28 (0.48) | 2.12 (0.32) |  |  | 1.05 (0.18) | 1.05 (0.18) |  |  | 29.97 (4.46) | 30.65 (4.64) | 47.05 (23.06) |  |  | 68.29 (44.66) | 78.22 (10.72) |  |  |  | 1.26 (0.26) | 1.25 (0.27) |  |  | 4.46 (3.99) | 3.80 (3.34) | 1.65 (0.80) | 1.53 (0.68) | 178.69 (31.13) | 2.46 (0.94) |
| encode/qr-url | 57.25 (31.49) | 53.73 (27.52) | 2.49 (0.77) | 2.38 (0.66) | 0.56 (0.14) | 0.56 (0.14) | 0.98 (0.24) | 0.98 (0.24) | 0.90 (0.18) | 0.90 (0.18) | 26.62 (3.18) | 27.27 (4.42) | 41.57 (18.13) | 39.15 (14.94) | 39.42 (16.82) | 36.13 (11.51) | 72.26 (8.69) | 0.86 (0.11) | 0.77 (0.35) | 0.77 (0.36) | 1.38 (0.40) | 1.35 (0.39) | 1.22 (0.40) | 1.21 (0.38) |  |  |  |  |  |  |
| decode-matrix/qr-url | 47.19 (22.88) | 50.03 (24.37) | 2.30 (0.60) | 2.15 (0.43) |  |  | 0.84 (0.09) | 0.84 (0.10) |  |  |  |  | 39.57 (15.00) |  |  | 65.99 (42.02) | 70.20 (4.70) |  |  |  | 1.02 (0.05) | 1.00 (0.02) |  |  | 0.63 (0.21) | 0.62 (0.21) | 0.74 (0.02) | 0.73 (0.02) |  |  |
| decode-image/qr-url | 68.98 (41.37) | 70.56 (45.95) | 2.40 (0.62) | 2.33 (0.48) |  |  | 1.08 (0.19) | 1.10 (0.20) |  |  | 32.48 (7.60) | 32.89 (6.98) | 51.61 (25.78) |  |  | 76.23 (52.48) | 79.96 (12.42) |  |  |  | 1.32 (0.32) | 1.30 (0.30) |  |  | 4.89 (4.40) | 4.21 (3.73) | 1.74 (0.87) | 1.63 (0.76) | 180.25 (33.26) | 2.69 (1.17) |
| encode/qr-unicode | 55.67 (29.97) | 53.38 (27.00) | 2.26 (0.52) | 2.26 (0.50) | 0.58 (0.15) | 0.58 (0.16) | 1.05 (0.30) | 1.05 (0.30) | 0.96 (0.24) | 0.96 (0.23) | rejected | rejected | 44.13 (17.71) | 38.64 (14.39) | 37.80 (13.37) | 40.21 (14.12) | 81.61 (18.33) | 0.88 (0.13) | rejected | rejected | 1.50 (0.53) | 1.48 (0.52) | 1.40 (0.59) | 1.41 (0.58) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 47.82 (22.96) | 47.34 (22.71) | 2.07 (0.39) | 2.14 (0.45) |  |  | 0.85 (0.10) | 0.85 (0.09) |  |  |  |  | 39.61 (15.22) |  |  | 58.09 (33.89) | 79.63 (13.98) |  |  |  | 1.05 (0.05) | 1.05 (0.06) |  |  | 0.77 (0.35) | 0.77 (0.35) | 0.75 (0.02) | 0.75 (0.02) |  |  |
| decode-image/qr-unicode | 70.61 (46.36) | 69.76 (40.94) | 2.29 (0.49) | 2.34 (0.53) |  |  | 1.14 (0.22) | 1.14 (0.22) |  |  | 30.58 (4.92) | 30.73 (5.53) | 50.49 (26.88) |  |  | 67.40 (43.29) | 90.41 (23.59) |  |  |  | 1.41 (0.41) | 1.38 (0.38) |  |  | 5.34 (4.85) | 4.63 (4.15) | 1.83 (0.94) | 1.71 (0.81) | 184.62 (36.67) | 2.97 (1.42) |
| encode/qr-wifi | 56.27 (29.41) | 54.60 (28.92) | 2.44 (0.70) | 2.36 (0.64) | 0.57 (0.15) | 0.57 (0.15) | 0.99 (0.24) | 0.98 (0.24) | 0.91 (0.19) | 0.90 (0.18) | 27.44 (1.52) | 26.87 (2.87) | 41.25 (17.50) | 40.06 (16.18) | 42.19 (18.33) | 36.33 (11.42) | 73.37 (8.43) | 0.86 (0.11) | 0.77 (0.36) | 0.77 (0.35) | 1.36 (0.37) | 1.34 (0.37) | 1.20 (0.38) | 1.22 (0.39) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 48.24 (22.25) | 49.36 (23.69) | 2.13 (0.43) | 2.11 (0.41) |  |  | 0.84 (0.09) | 0.84 (0.09) |  |  |  |  | 41.15 (16.42) |  |  | 57.76 (33.15) | 69.65 (2.67) |  |  |  | 1.02 (0.03) | 1.01 (0.02) |  |  | 0.62 (0.20) | 0.63 (0.21) | 0.75 (0.02) | 0.74 (0.02) |  |  |
| decode-image/qr-wifi | 69.50 (44.70) | 69.45 (43.24) | 2.25 (0.52) | 2.31 (0.47) |  |  | 1.09 (0.20) | 1.11 (0.20) |  |  | 31.14 (5.81) | 33.17 (8.06) | 52.64 (27.82) |  |  | 67.21 (41.96) | 79.40 (11.52) |  |  |  | 1.32 (0.31) | 1.31 (0.32) |  |  | 4.88 (4.39) | 4.19 (3.71) | 1.74 (0.87) | 1.61 (0.74) | 183.17 (36.10) | 2.69 (1.16) |
| encode/microqr-numeric | 40.93 (15.30) | 38.74 (12.08) | 1.85 (0.13) | 1.81 (0.05) |  |  | 0.80 (0.05) | 0.80 (0.05) | 0.75 (0.03) | 0.75 (0.03) | 27.97 (2.41) | 28.42 (2.95) |  | 39.91 (16.41) |  | 28.28 (2.39) |  | 0.75 (0.01) | 0.43 (0.02) | 0.43 (0.01) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 41.20 (16.65) | 41.97 (17.66) | 1.90 (0.19) | 1.79 (0.11) |  |  | 0.83 (0.08) | 0.83 (0.07) |  |  |  |  |  |  |  | 43.80 (20.11) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 60.12 (36.06) | 60.24 (35.11) | 1.88 (0.13) | 1.84 (0.13) |  |  | 1.01 (0.23) | 1.00 (0.21) |  |  | 30.79 (5.92) | 31.46 (5.88) |  |  |  | 53.37 (28.86) |  |  |  |  |  |  |  |  |  |  |  |  | 146.56 (20.73) |  |
| encode/microqr-alphanumeric | 41.23 (14.90) | 38.66 (9.83) | 1.72 (-0.03) | 1.71 (-0.01) |  |  | 0.81 (0.06) | 0.80 (0.06) | 0.75 (0.03) | 0.75 (0.03) | 26.88 (2.52) | 27.57 (3.04) |  | 40.66 (15.26) |  | 30.20 (4.87) |  | 0.76 (0.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 40.92 (15.59) | 41.40 (16.18) | 1.82 (0.06) | 1.75 (0.02) |  |  | 0.83 (0.08) | 0.83 (0.08) |  |  |  |  |  |  |  | 42.39 (17.76) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 60.78 (35.70) | 59.88 (31.85) | 1.84 (0.18) | 1.83 (0.05) |  |  | 1.03 (0.24) | 1.02 (0.23) |  |  | 31.04 (5.63) | 31.62 (7.24) |  |  |  | 53.35 (28.10) |  |  |  |  |  |  |  |  |  |  |  |  | 148.33 (23.83) |  |
| encode/microqr-byte | 40.63 (14.46) | 39.01 (13.50) | 1.84 (0.16) | 1.83 (0.14) |  |  | 0.80 (0.06) | 0.80 (0.06) | 0.75 (0.03) | 0.75 (0.03) | 25.91 (2.53) | 26.53 (1.60) |  | 39.77 (14.87) |  | 31.30 (7.15) |  | 0.76 (0.02) | 0.43 (0.01) | 0.43 (0.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 40.50 (15.40) | 43.21 (17.45) | 1.80 (0.11) | 1.77 (0.03) |  |  | 0.83 (0.09) | 0.83 (0.08) |  |  |  |  |  |  |  | 42.32 (18.93) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 59.97 (32.80) | 59.30 (33.59) | 1.90 (0.16) | 1.83 (0.12) |  |  | 1.04 (0.24) | 1.03 (0.23) |  |  | 32.41 (7.68) | 30.44 (4.21) |  |  |  | 55.18 (30.67) |  |  |  |  |  |  |  |  |  |  |  |  | 147.54 (22.96) |  |
| encode/rmqr-numeric | 44.69 (15.99) | 41.09 (14.78) | 1.79 (0.02) | 1.83 (0.06) |  |  | 0.80 (0.05) | 0.80 (0.05) | 0.76 (0.03) | 0.75 (0.03) | 26.13 (1.73) | 26.75 (3.57) |  |  |  | 30.16 (6.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 40.97 (15.78) | 43.98 (19.10) | 1.84 (0.13) | 1.77 (0.08) |  |  | 0.83 (0.08) | 0.83 (0.08) |  |  |  |  |  |  |  | 41.01 (15.81) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 62.07 (36.84) | 63.95 (38.54) | 1.91 (0.19) | 1.81 (0.09) |  |  | 1.07 (0.25) | 1.06 (0.25) |  |  | 30.54 (5.39) | 32.02 (6.24) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 44.23 (17.42) | 43.55 (16.10) | 1.77 (0.06) | 1.84 (0.07) |  |  | 0.81 (0.07) | 0.81 (0.06) | 0.76 (0.04) | 0.76 (0.04) | 28.07 (3.28) | 30.08 (6.77) |  |  |  | 29.20 (3.79) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 41.90 (17.09) | 44.13 (18.33) | 1.85 (0.14) | 1.72 (-0.01) |  |  | 0.85 (0.09) | 0.84 (0.08) |  |  |  |  |  |  |  | 41.59 (17.60) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 62.92 (38.25) | 65.06 (39.71) | 1.86 (0.08) | 1.87 (0.09) |  |  | 1.26 (0.40) | 1.24 (0.38) |  |  | 31.57 (6.79) | 31.15 (5.96) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 45.14 (17.45) | 42.29 (15.64) | 1.92 (0.21) | 1.90 (0.13) |  |  | 0.85 (0.10) | 0.86 (0.11) | 0.78 (0.05) | 0.78 (0.06) | 26.71 (0.22) | 26.28 (3.24) |  |  |  | 33.12 (8.34) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 43.82 (18.16) | 45.96 (20.81) | 1.91 (0.22) | 1.90 (0.15) |  |  | 0.87 (0.10) | 0.87 (0.10) |  |  |  |  |  |  |  | 43.28 (18.60) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 65.37 (40.58) | 67.34 (42.09) | 2.21 (0.34) | 1.99 (0.12) |  |  | 1.81 (0.73) | 1.81 (0.70) |  |  | 35.60 (10.31) | 32.84 (6.91) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
