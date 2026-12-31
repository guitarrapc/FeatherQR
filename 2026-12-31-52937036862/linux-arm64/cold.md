5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 38.19 | 37.37 | 33.80 to 40.96 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 39.60 | 37.44 | 33.36 to 40.63 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.05 | 0.36 | 0.08 to 0.63 | |
| encode/qr-numeric | fast_qr-default | default | 0.67 | 0.22 | 0.17 to 0.29 | |
| encode/qr-numeric | zxingcpp-default | default | 1.12 | 0.10 | 0.05 to 0.16 | |
| encode/qr-numeric | zint-default | default | 1.07 | 0.07 | 0.01 to 0.12 | |
| encode/qr-numeric | zxingcpp-net | jit | 34.72 | 4.52 | 2.32 to 6.84 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 34.13 | 4.71 | 2.68 to 6.71 | |
| encode/qr-numeric | zxing-net | jit | 34.57 | 24.95 | 22.91 to 28.56 | |
| encode/qr-numeric | qrcoder | jit | 35.29 | 14.80 | 11.61 to 17.35 | |
| encode/qr-numeric | qrcodegenerator | jit | 32.00 | 24.13 | 20.62 to 25.90 | |
| encode/qr-numeric | codeglyphx | jit | 34.96 | 15.32 | 13.33 to 17.61 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.00 | 10.26 | 1.62 to 18.09 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.03 | -0.04 to 0.09 | |
| encode/qr-numeric | qrcode-default | default | 0.66 | 0.18 | 0.14 to 0.24 | |
| encode/qr-numeric | gozxing-default | default | 1.50 | 0.18 | 0.09 to 0.27 | |
| encode/qr-numeric | go-qrcode-default | default | 1.35 | 0.15 | 0.07 to 0.25 | |
| encode/qr-numeric | go-qr-default | default | 1.50 | 0.12 | 0.02 to 0.21 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 36.07 | 29.33 | 27.64 to 33.07 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 36.65 | 29.70 | 27.92 to 32.36 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.12 | 0.27 | -0.08 to 0.68 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.66 | 0.09 | 0.02 to 0.15 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.12 | 0.08 | 0.01 to 0.13 | |
| decode-matrix/qr-numeric | zxing-net | jit | 34.09 | 16.33 | 13.51 to 17.95 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 33.75 | 43.31 | 41.00 to 46.00 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.94 | 6.82 | -0.38 to 12.46 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.03 | 0.02 | -0.04 to 0.08 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.51 | 0.05 | -0.08 to 0.15 | |
| decode-image/qr-numeric | featherqr-jit | jit | 35.81 | 56.24 | 54.67 to 59.23 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 36.70 | 55.92 | 53.82 to 57.55 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.13 | 0.34 | 0.01 to 0.71 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 36.77 | 55.76 | 53.59 to 57.94 | |
| decode-image/qr-numeric | rqrr-default | default | 0.71 | 2.22 | 2.16 to 2.28 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.29 | 0.17 | 0.12 to 0.23 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 36.06 | 6.50 | 4.83 to 8.38 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 36.08 | 5.95 | 3.27 to 7.74 | |
| decode-image/qr-numeric | zxing-net | jit | 33.58 | 31.43 | 29.36 to 33.36 | |
| decode-image/qr-numeric | codeglyphx | jit | 33.52 | 54.53 | 52.06 to 56.36 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 204.61 | 40.80 | 31.03 to 47.86 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.78 | 16.21 | 10.07 to 24.12 | |
| decode-image/qr-numeric | quirc-default | default | 1.22 | 0.52 | 0.45 to 0.58 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.22 | 0.98 | 0.90 to 1.07 | |
| decode-image/qr-numeric | gozxing-default | default | 1.51 | 0.24 | 0.14 to 0.35 | |
| decode-image/qr-numeric | go-qr-default | default | 1.52 | 0.12 | 0.04 to 0.21 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 37.80 | 39.11 | 37.18 to 41.37 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 38.13 | 39.20 | 37.00 to 41.36 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | 0.36 | -0.34 to 0.70 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.66 | 0.24 | 0.19 to 0.28 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.10 | 0.16 | 0.12 to 0.20 | |
| encode/qr-alphanumeric | zint-default | default | 1.05 | 0.10 | 0.07 to 0.15 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 33.50 | 4.65 | 2.75 to 5.84 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 33.96 | 4.55 | 2.90 to 5.78 | |
| encode/qr-alphanumeric | zxing-net | jit | 33.88 | 25.71 | 23.43 to 27.83 | |
| encode/qr-alphanumeric | qrcoder | jit | 34.08 | 16.50 | 14.70 to 18.68 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 31.81 | 24.06 | 20.62 to 26.28 | |
| encode/qr-alphanumeric | codeglyphx | jit | 34.70 | 15.78 | 13.33 to 17.57 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.38 | 10.29 | 4.39 to 14.76 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.06 | 0.01 to 0.11 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.66 | 0.29 | 0.26 to 0.32 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.51 | 0.24 | 0.17 to 0.33 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.31 | 0.24 | 0.16 to 0.33 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.48 | 0.12 | 0.05 to 0.21 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 36.63 | 29.13 | 26.82 to 31.46 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 36.60 | 29.20 | 26.68 to 32.06 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.05 | 0.26 | -0.15 to 0.56 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.65 | 0.11 | 0.08 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.13 | 0.06 | 0.01 to 0.12 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 33.26 | 16.02 | 13.18 to 17.88 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 33.75 | 43.47 | 41.16 to 45.02 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.08 | 4.50 | -0.19 to 11.75 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.04 | 0.02 | -0.05 to 0.07 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.51 | 0.01 | -0.08 to 0.09 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 36.00 | 60.17 | 57.75 to 63.66 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 36.98 | 61.00 | 57.56 to 64.13 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.16 | 0.42 | 0.20 to 0.63 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 36.80 | 59.52 | 57.36 to 62.20 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.74 | 2.76 | 2.70 to 2.80 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.36 | 0.15 | 0.06 to 0.23 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 36.34 | 6.34 | 4.16 to 8.07 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 36.26 | 6.76 | 4.04 to 9.24 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 34.19 | 33.81 | 31.97 to 36.20 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 34.46 | 55.08 | 51.45 to 57.36 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 207.07 | 44.88 | 33.85 to 53.59 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 91.20 | 18.16 | 10.93 to 25.56 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.29 | 0.67 | 0.61 to 0.73 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.30 | 1.19 | 1.07 to 1.32 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.54 | 0.31 | 0.20 to 0.42 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.57 | 0.12 | 0.04 to 0.21 | |
| encode/qr-url | featherqr-jit | jit | 38.27 | 39.08 | 35.05 to 41.63 | |
| encode/qr-url | featherqr-jit-noavx | jit | 38.64 | 38.92 | 36.43 to 41.46 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.10 | 0.61 | 0.10 to 0.99 | |
| encode/qr-url | fast_qr-default | default | 0.67 | 0.23 | 0.18 to 0.30 | |
| encode/qr-url | zxingcpp-default | default | 1.11 | 0.18 | 0.11 to 0.22 | |
| encode/qr-url | zint-default | default | 1.05 | 0.15 | 0.09 to 0.19 | |
| encode/qr-url | zxingcpp-net | jit | 34.65 | 3.73 | 2.02 to 7.49 | |
| encode/qr-url | zxingcpp-net-own | jit | 34.36 | 4.64 | 1.76 to 7.25 | |
| encode/qr-url | zxing-net | jit | 34.15 | 26.18 | 23.25 to 28.50 | |
| encode/qr-url | qrcoder | jit | 34.46 | 15.52 | 13.29 to 18.75 | |
| encode/qr-url | qrcodegenerator | jit | 31.48 | 24.63 | 22.45 to 26.93 | |
| encode/qr-url | codeglyphx | jit | 35.12 | 18.47 | 15.08 to 20.31 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.55 | 12.00 | 4.44 to 18.69 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.10 | 0.03 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.67 | 0.40 | 0.33 to 0.43 | |
| encode/qr-url | gozxing-default | default | 1.49 | 0.36 | 0.28 to 0.43 | |
| encode/qr-url | go-qrcode-default | default | 1.31 | 0.39 | 0.31 to 0.45 | |
| encode/qr-url | go-qr-default | default | 1.49 | 0.15 | 0.05 to 0.22 | |
| decode-matrix/qr-url | featherqr-jit | jit | 36.07 | 29.83 | 27.23 to 32.32 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 36.54 | 30.57 | 27.79 to 32.54 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.17 | 0.27 | -0.44 to 0.61 | |
| decode-matrix/qr-url | rqrr-default | default | 0.67 | 0.18 | 0.13 to 0.23 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.11 | 0.09 | 0.02 to 0.14 | |
| decode-matrix/qr-url | zxing-net | jit | 33.73 | 21.58 | 19.41 to 23.99 | |
| decode-matrix/qr-url | codeglyphx | jit | 33.71 | 47.84 | 44.98 to 51.45 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.14 | 6.79 | 1.97 to 14.60 | |
| decode-matrix/qr-url | quirc-default | default | 1.05 | 0.02 | -0.04 to 0.07 | |
| decode-matrix/qr-url | gozxing-default | default | 1.53 | 0.03 | -0.05 to 0.14 | |
| decode-image/qr-url | featherqr-jit | jit | 36.65 | 60.30 | 58.16 to 62.83 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 36.93 | 60.16 | 57.95 to 63.24 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.16 | 0.56 | 0.07 to 1.13 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 36.22 | 59.94 | 57.66 to 64.52 | |
| decode-image/qr-url | rqrr-default | default | 0.75 | 3.13 | 3.07 to 3.23 | |
| decode-image/qr-url | zxingcpp-default | default | 1.39 | 0.18 | 0.08 to 0.25 | |
| decode-image/qr-url | zxingcpp-net | jit | 35.35 | 6.95 | 3.16 to 9.28 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 35.58 | 6.16 | 4.04 to 8.93 | |
| decode-image/qr-url | zxing-net | jit | 34.10 | 38.60 | 35.91 to 41.96 | |
| decode-image/qr-url | codeglyphx | jit | 34.64 | 59.75 | 57.04 to 62.61 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 207.75 | 46.40 | 37.39 to 55.54 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.77 | 20.91 | 14.27 to 27.47 | |
| decode-image/qr-url | quirc-default | default | 1.32 | 0.73 | 0.66 to 0.79 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.47 | 1.33 to 1.53 | |
| decode-image/qr-url | gozxing-default | default | 1.52 | 0.38 | 0.29 to 0.48 | |
| decode-image/qr-url | go-qr-default | default | 1.53 | 0.17 | 0.05 to 0.30 | |
| encode/qr-unicode | featherqr-jit | jit | 38.22 | 38.37 | 35.67 to 41.55 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 38.06 | 39.01 | 36.62 to 40.96 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.09 | 0.43 | -0.20 to 0.83 | |
| encode/qr-unicode | fast_qr-default | default | 0.67 | 0.25 | 0.21 to 0.29 | |
| encode/qr-unicode | zxingcpp-default | default | 1.11 | 0.23 | 0.18 to 0.27 | |
| encode/qr-unicode | zint-default | default | 1.06 | 0.18 | 0.12 to 0.25 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 34.02 | 27.51 | 25.50 to 29.72 | |
| encode/qr-unicode | qrcoder | jit | 34.57 | 15.84 | 14.03 to 17.79 | |
| encode/qr-unicode | qrcodegenerator | jit | 31.22 | 24.00 | 22.42 to 26.03 | |
| encode/qr-unicode | codeglyphx | jit | 35.16 | 20.91 | 19.17 to 24.25 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.63 | 12.76 | 7.06 to 18.10 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.12 | 0.07 to 0.18 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.53 | 0.48 | 0.39 to 0.54 | |
| encode/qr-unicode | go-qrcode-default | default | 1.32 | 0.60 | 0.52 to 0.70 | |
| encode/qr-unicode | go-qr-default | default | 1.48 | 0.17 | 0.05 to 0.26 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 36.26 | 30.80 | 28.90 to 32.56 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 36.59 | 29.69 | 27.23 to 33.13 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.11 | 0.34 | -0.10 to 0.93 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.66 | 0.29 | 0.24 to 0.34 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.10 | 0.08 | 0.04 to 0.14 | |
| decode-matrix/qr-unicode | zxing-net | jit | 33.84 | 19.32 | 16.96 to 21.27 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 34.04 | 41.31 | 38.85 to 44.28 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.40 | 7.25 | 0.08 to 15.03 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.05 | 0.01 | -0.04 to 0.08 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.53 | 0.06 | -0.04 to 0.14 | |
| decode-image/qr-unicode | featherqr-jit | jit | 36.64 | 60.03 | 57.61 to 63.09 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 36.79 | 60.90 | 58.69 to 63.71 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.20 | 0.37 | 0.02 to 0.67 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 36.27 | 60.88 | 57.97 to 63.47 | |
| decode-image/qr-unicode | rqrr-default | default | 0.77 | 3.47 | 3.42 to 3.51 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.43 | 0.20 | 0.15 to 0.26 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 36.33 | 5.76 | 3.72 to 8.13 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 36.25 | 6.51 | 4.40 to 8.94 | |
| decode-image/qr-unicode | zxing-net | jit | 34.14 | 37.20 | 35.08 to 38.61 | |
| decode-image/qr-unicode | codeglyphx | jit | 35.18 | 51.65 | 49.38 to 53.56 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 209.10 | 47.80 | 38.31 to 59.39 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.21 | 19.45 | 11.98 to 24.71 | |
| decode-image/qr-unicode | quirc-default | default | 1.39 | 0.78 | 0.71 to 0.83 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.43 | 1.74 | 1.63 to 1.82 | |
| decode-image/qr-unicode | gozxing-default | default | 1.57 | 0.43 | 0.32 to 0.51 | |
| decode-image/qr-unicode | go-qr-default | default | 1.55 | 0.18 | 0.11 to 0.28 | |
| encode/qr-wifi | featherqr-jit | jit | 38.01 | 39.52 | 37.27 to 41.60 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 38.47 | 39.48 | 37.05 to 41.93 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.13 | 0.58 | 0.10 to 1.01 | |
| encode/qr-wifi | fast_qr-default | default | 0.66 | 0.24 | 0.20 to 0.33 | |
| encode/qr-wifi | zxingcpp-default | default | 1.10 | 0.20 | 0.13 to 0.26 | |
| encode/qr-wifi | zint-default | default | 1.04 | 0.15 | 0.05 to 0.20 | |
| encode/qr-wifi | zxingcpp-net | jit | 33.97 | 4.73 | 2.93 to 6.69 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 34.25 | 4.76 | 2.65 to 7.37 | |
| encode/qr-wifi | zxing-net | jit | 34.28 | 26.65 | 24.86 to 28.54 | |
| encode/qr-wifi | qrcoder | jit | 33.86 | 16.64 | 13.78 to 18.16 | |
| encode/qr-wifi | qrcodegenerator | jit | 31.62 | 24.17 | 21.93 to 26.28 | |
| encode/qr-wifi | codeglyphx | jit | 34.87 | 18.51 | 16.68 to 21.30 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.34 | 10.37 | 4.71 to 17.50 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.10 | 0.02 to 0.17 | |
| encode/qr-wifi | qrcode-default | default | 0.65 | 0.40 | 0.35 to 0.44 | |
| encode/qr-wifi | gozxing-default | default | 1.50 | 0.37 | 0.27 to 0.49 | |
| encode/qr-wifi | go-qrcode-default | default | 1.32 | 0.36 | 0.27 to 0.43 | |
| encode/qr-wifi | go-qr-default | default | 1.48 | 0.14 | 0.07 to 0.22 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 36.61 | 30.46 | 27.85 to 32.09 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 36.65 | 30.65 | 27.28 to 33.20 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.07 | 0.35 | 0.00 to 0.55 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.66 | 0.18 | 0.13 to 0.23 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.11 | 0.08 | 0.01 to 0.14 | |
| decode-matrix/qr-wifi | zxing-net | jit | 34.11 | 22.17 | 19.13 to 24.45 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 33.77 | 40.79 | 38.26 to 43.37 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.17 | 8.33 | 3.05 to 14.18 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.03 | 0.04 | -0.03 to 0.09 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.52 | 0.05 | -0.05 to 0.11 | |
| decode-image/qr-wifi | featherqr-jit | jit | 35.95 | 60.50 | 58.73 to 62.60 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 36.82 | 61.05 | 58.93 to 62.95 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.21 | 0.48 | -0.33 to 1.18 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 36.73 | 60.08 | 58.23 to 62.73 | |
| decode-image/qr-wifi | rqrr-default | default | 0.74 | 3.10 | 3.03 to 3.17 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.39 | 0.16 | 0.10 to 0.25 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 35.75 | 6.56 | 5.19 to 8.84 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 35.97 | 6.52 | 3.93 to 8.68 | |
| decode-image/qr-wifi | zxing-net | jit | 33.97 | 38.69 | 36.83 to 40.68 | |
| decode-image/qr-wifi | codeglyphx | jit | 35.05 | 50.15 | 48.13 to 52.96 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 209.06 | 44.11 | 36.04 to 50.21 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.33 | 20.53 | 14.56 to 25.26 | |
| decode-image/qr-wifi | quirc-default | default | 1.34 | 0.72 | 0.65 to 0.78 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.48 | 1.40 to 1.57 | |
| decode-image/qr-wifi | gozxing-default | default | 1.55 | 0.35 | 0.26 to 0.42 | |
| decode-image/qr-wifi | go-qr-default | default | 1.53 | 0.16 | 0.07 to 0.26 | |
| encode/microqr-numeric | featherqr-jit | jit | 39.51 | 18.41 | 15.99 to 20.23 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 39.37 | 18.49 | 16.95 to 20.37 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.08 | 0.06 | -0.23 to 0.56 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.11 | 0.05 | -0.01 to 0.11 | |
| encode/microqr-numeric | zint-default | default | 1.08 | 0.01 | -0.04 to 0.07 | |
| encode/microqr-numeric | zxingcpp-net | jit | 34.06 | 4.79 | 2.45 to 6.33 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 34.17 | 4.61 | 2.89 to 6.95 | |
| encode/microqr-numeric | qrcoder | jit | 34.79 | 12.39 | 10.97 to 14.41 | |
| encode/microqr-numeric | codeglyphx | jit | 35.69 | 7.72 | 6.15 to 10.08 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.12 | 0.00 | -0.06 to 0.08 | |
| encode/microqr-numeric | qrcode-default | default | 0.68 | 0.01 | -0.05 to 0.06 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 37.05 | 21.17 | 18.85 to 23.50 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 37.45 | 21.23 | 19.38 to 23.54 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.10 | 0.04 | -0.23 to 0.50 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.12 | 0.04 | 0.01 to 0.13 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 34.00 | 23.97 | 21.85 to 26.14 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 37.21 | 50.28 | 47.51 to 53.69 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 37.35 | 51.12 | 48.20 to 53.69 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.17 | 0.09 | -0.31 to 0.81 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.20 | 0.19 | 0.10 to 0.28 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 36.41 | 6.41 | 4.27 to 8.36 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 36.01 | 7.12 | 4.67 to 9.40 | |
| decode-image/microqr-numeric | codeglyphx | jit | 34.53 | 37.70 | 35.96 to 39.28 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 178.49 | 35.58 | 25.42 to 40.91 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 38.72 | 18.38 | 16.45 to 20.21 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 38.36 | 18.50 | 16.59 to 19.95 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.11 | 0.05 | -0.31 to 0.60 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.10 | 0.05 | -0.04 to 0.13 | |
| encode/microqr-alphanumeric | zint-default | default | 1.06 | 0.04 | -0.04 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 34.35 | 4.95 | 2.26 to 7.52 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 34.09 | 5.56 | 2.61 to 9.81 | |
| encode/microqr-alphanumeric | qrcoder | jit | 34.92 | 12.86 | 11.05 to 15.58 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 35.71 | 7.17 | 5.43 to 9.73 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.11 | -0.01 | -0.05 to 0.04 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 36.73 | 20.96 | 19.46 to 22.41 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.30 | 21.30 | 19.65 to 22.95 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.01 | 0.09 | -0.22 to 0.36 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.06 | -0.00 to 0.15 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 33.22 | 24.00 | 22.26 to 25.73 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 35.66 | 50.69 | 48.20 to 52.52 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.28 | 50.44 | 47.81 to 52.43 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.09 | 0.05 | -0.18 to 0.27 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.20 | 0.19 | 0.12 to 0.24 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 35.33 | 6.00 | 4.04 to 7.64 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 34.94 | 7.20 | 4.39 to 8.63 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 34.24 | 36.93 | 34.42 to 38.71 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 177.02 | 33.58 | 27.66 to 40.96 | |
| encode/microqr-byte | featherqr-jit | jit | 37.80 | 18.78 | 16.54 to 20.75 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 38.26 | 18.87 | 16.92 to 20.74 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.00 | 0.08 | -0.32 to 0.59 | |
| encode/microqr-byte | zxingcpp-default | default | 1.09 | 0.05 | -0.01 to 0.12 | |
| encode/microqr-byte | zint-default | default | 1.05 | 0.03 | -0.03 to 0.07 | |
| encode/microqr-byte | zxingcpp-net | jit | 33.98 | 3.66 | 2.19 to 5.13 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 33.76 | 4.19 | 1.99 to 5.52 | |
| encode/microqr-byte | qrcoder | jit | 33.62 | 13.94 | 12.41 to 15.41 | |
| encode/microqr-byte | codeglyphx | jit | 35.20 | 10.14 | 7.80 to 12.19 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.02 | -0.04 to 0.07 | |
| encode/microqr-byte | qrcode-default | default | 0.66 | 0.02 | -0.04 to 0.06 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 36.08 | 22.27 | 19.55 to 24.30 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 36.71 | 21.77 | 18.75 to 24.19 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.07 | 0.08 | -0.34 to 0.50 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.10 | 0.07 | 0.02 to 0.12 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 33.21 | 23.64 | 22.14 to 25.31 | |
| decode-image/microqr-byte | featherqr-jit | jit | 35.78 | 49.62 | 46.86 to 52.89 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 36.26 | 49.59 | 46.69 to 52.34 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.12 | 0.08 | -0.16 to 0.30 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.21 | 0.20 | 0.13 to 0.29 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 36.13 | 5.94 | 3.79 to 8.23 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 35.45 | 6.31 | 3.76 to 8.34 | |
| decode-image/microqr-byte | codeglyphx | jit | 33.91 | 37.25 | 34.81 to 39.99 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 176.80 | 35.09 | 26.75 to 44.74 | |
| encode/rmqr-numeric | featherqr-jit | jit | 38.04 | 24.29 | 21.16 to 27.48 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 38.34 | 23.72 | 21.17 to 27.12 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.15 | 0.19 | -0.64 to 0.80 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.09 | 0.04 | -0.01 to 0.10 | |
| encode/rmqr-numeric | zint-default | default | 1.05 | 0.02 | -0.03 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 34.12 | 4.80 | 1.28 to 7.00 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 34.58 | 3.56 | 0.89 to 6.10 | |
| encode/rmqr-numeric | codeglyphx | jit | 34.39 | 8.38 | 5.03 to 10.92 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 36.28 | 23.85 | 21.20 to 26.49 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 36.39 | 23.34 | 20.39 to 26.04 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.06 | 0.12 | -0.43 to 0.69 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.09 | 0.07 | 0.00 to 0.13 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 33.86 | 20.58 | 18.67 to 23.42 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 36.45 | 52.62 | 49.50 to 56.10 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 36.73 | 52.91 | 50.91 to 55.61 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.08 | 0.06 | -0.27 to 0.37 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.22 | 0.21 | 0.15 to 0.27 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 35.74 | 6.24 | 3.74 to 9.19 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 36.38 | 5.32 | 3.04 to 9.15 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 38.32 | 23.87 | 21.76 to 27.13 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 38.56 | 24.80 | 22.27 to 28.10 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.18 | 0.03 | -0.75 to 0.44 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.10 | 0.05 | -0.04 to 0.14 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.08 | 0.02 | -0.06 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 33.91 | 4.54 | 1.58 to 7.05 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.24 | 4.21 | 1.68 to 6.03 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 34.94 | 8.46 | 5.96 to 11.45 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 36.25 | 24.67 | 22.02 to 26.40 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.14 | 24.72 | 20.63 to 26.53 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.08 | -0.47 to 0.43 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.10 | 0.06 | -0.01 to 0.13 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 33.74 | 20.98 | 19.02 to 23.05 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 37.02 | 53.67 | 50.64 to 56.97 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 37.56 | 54.33 | 51.30 to 57.52 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.16 | 0.10 | -0.12 to 0.43 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.34 | 0.36 | 0.31 to 0.47 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 36.22 | 7.06 | 4.78 to 9.98 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 37.04 | 6.17 | 2.75 to 8.72 | |
| encode/rmqr-byte | featherqr-jit | jit | 38.77 | 26.91 | 24.06 to 29.54 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 38.99 | 26.73 | 24.74 to 29.50 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.13 | 0.23 | -0.39 to 0.50 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.11 | 0.13 | 0.04 to 0.19 | |
| encode/rmqr-byte | zint-default | default | 1.07 | 0.07 | -0.02 to 0.16 | |
| encode/rmqr-byte | zxingcpp-net | jit | 35.53 | 3.89 | 2.20 to 6.76 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 35.71 | 3.42 | 2.25 to 6.47 | |
| encode/rmqr-byte | codeglyphx | jit | 36.07 | 12.66 | 10.33 to 14.96 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 37.54 | 26.04 | 23.16 to 28.60 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 37.59 | 26.29 | 23.59 to 28.33 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.05 | 0.22 | -0.15 to 0.49 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.12 | 0.12 | 0.05 to 0.20 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 34.83 | 24.15 | 21.96 to 27.04 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 37.41 | 55.96 | 53.11 to 58.63 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 37.99 | 55.61 | 53.70 to 58.67 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.29 | 0.24 | -0.06 to 0.68 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.79 | 0.71 | 0.60 to 0.78 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 37.25 | 6.89 | 4.92 to 9.25 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 37.04 | 7.03 | 4.63 to 8.88 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 75.57 (37.37) | 77.04 (37.44) | 2.41 (0.36) | 0.90 (0.22) | 1.22 (0.10) | 1.14 (0.07) | 39.24 (4.52) | 38.85 (4.71) | 59.53 (24.95) | 50.09 (14.80) | 56.13 (24.13) | 50.28 (15.32) | 95.26 (10.26) | 1.13 (0.03) | 0.85 (0.18) | 1.68 (0.18) | 1.50 (0.15) | 1.62 (0.12) |  |  |  |  |  |
| decode-matrix/qr-numeric | 65.40 (29.33) | 66.36 (29.70) | 2.40 (0.27) |  | 1.20 (0.08) |  |  |  | 50.43 (16.33) |  |  | 77.06 (43.31) | 92.76 (6.82) |  |  | 1.56 (0.05) |  |  | 0.75 (0.09) | 1.05 (0.02) |  |  |  |
| decode-image/qr-numeric | 92.05 (56.24) | 92.63 (55.92) | 2.47 (0.34) |  | 1.46 (0.17) |  | 42.56 (6.50) | 42.04 (5.95) | 65.01 (31.43) |  |  | 88.05 (54.53) | 106.99 (16.21) |  |  | 1.75 (0.24) |  | 1.63 (0.12) | 2.92 (2.22) | 1.73 (0.52) | 92.53 (55.76) | 245.41 (40.80) | 3.21 (0.98) |
| encode/qr-alphanumeric | 76.92 (39.11) | 77.33 (39.20) | 2.40 (0.36) | 0.90 (0.24) | 1.25 (0.16) | 1.15 (0.10) | 38.15 (4.65) | 38.51 (4.55) | 59.59 (25.71) | 50.59 (16.50) | 55.86 (24.06) | 50.49 (15.78) | 94.67 (10.29) | 1.16 (0.06) | 0.95 (0.29) | 1.75 (0.24) | 1.55 (0.24) | 1.60 (0.12) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 65.76 (29.13) | 65.80 (29.20) | 2.31 (0.26) |  | 1.19 (0.06) |  |  |  | 49.28 (16.02) |  |  | 77.23 (43.47) | 91.58 (4.50) |  |  | 1.52 (0.01) |  |  | 0.76 (0.11) | 1.06 (0.02) |  |  |  |
| decode-image/qr-alphanumeric | 96.17 (60.17) | 97.98 (61.00) | 2.58 (0.42) |  | 1.51 (0.15) |  | 42.68 (6.34) | 43.02 (6.76) | 68.00 (33.81) |  |  | 89.54 (55.08) | 109.36 (18.16) |  |  | 1.85 (0.31) |  | 1.69 (0.12) | 3.50 (2.76) | 1.96 (0.67) | 96.32 (59.52) | 251.95 (44.88) | 3.49 (1.19) |
| encode/qr-url | 77.34 (39.08) | 77.56 (38.92) | 2.71 (0.61) | 0.90 (0.23) | 1.28 (0.18) | 1.20 (0.15) | 38.38 (3.73) | 39.00 (4.64) | 60.33 (26.18) | 49.98 (15.52) | 56.11 (24.63) | 53.59 (18.47) | 97.56 (12.00) | 1.18 (0.10) | 1.06 (0.40) | 1.85 (0.36) | 1.70 (0.39) | 1.63 (0.15) |  |  |  |  |  |
| decode-matrix/qr-url | 65.90 (29.83) | 67.11 (30.57) | 2.44 (0.27) |  | 1.20 (0.09) |  |  |  | 55.31 (21.58) |  |  | 81.54 (47.84) | 93.92 (6.79) |  |  | 1.56 (0.03) |  |  | 0.85 (0.18) | 1.07 (0.02) |  |  |  |
| decode-image/qr-url | 96.96 (60.30) | 97.09 (60.16) | 2.72 (0.56) |  | 1.56 (0.18) |  | 42.30 (6.95) | 41.74 (6.16) | 72.71 (38.60) |  |  | 94.39 (59.75) | 109.68 (20.91) |  |  | 1.89 (0.38) |  | 1.71 (0.17) | 3.89 (3.13) | 2.05 (0.73) | 96.16 (59.94) | 254.14 (46.40) | 3.81 (1.47) |
| encode/qr-unicode | 76.60 (38.37) | 77.07 (39.01) | 2.52 (0.43) | 0.92 (0.25) | 1.34 (0.23) | 1.23 (0.18) | rejected | rejected | 61.52 (27.51) | 50.42 (15.84) | 55.22 (24.00) | 56.07 (20.91) | 97.39 (12.76) | 1.19 (0.12) | rejected | 2.01 (0.48) | 1.92 (0.60) | 1.65 (0.17) |  |  |  |  |  |
| decode-matrix/qr-unicode | 67.06 (30.80) | 66.28 (29.69) | 2.45 (0.34) |  | 1.19 (0.08) |  |  |  | 53.16 (19.32) |  |  | 75.35 (41.31) | 94.65 (7.25) |  |  | 1.59 (0.06) |  |  | 0.95 (0.29) | 1.06 (0.01) |  |  |  |
| decode-image/qr-unicode | 96.67 (60.03) | 97.69 (60.90) | 2.57 (0.37) |  | 1.63 (0.20) |  | 42.09 (5.76) | 42.76 (6.51) | 71.34 (37.20) |  |  | 86.83 (51.65) | 109.66 (19.45) |  |  | 1.99 (0.43) |  | 1.73 (0.18) | 4.24 (3.47) | 2.17 (0.78) | 97.15 (60.88) | 256.89 (47.80) | 4.17 (1.74) |
| encode/qr-wifi | 77.53 (39.52) | 77.95 (39.48) | 2.71 (0.58) | 0.90 (0.24) | 1.29 (0.20) | 1.19 (0.15) | 38.70 (4.73) | 39.01 (4.76) | 60.93 (26.65) | 50.50 (16.64) | 55.79 (24.17) | 53.38 (18.51) | 95.71 (10.37) | 1.19 (0.10) | 1.05 (0.40) | 1.87 (0.37) | 1.68 (0.36) | 1.62 (0.14) |  |  |  |  |  |
| decode-matrix/qr-wifi | 67.07 (30.46) | 67.30 (30.65) | 2.42 (0.35) |  | 1.19 (0.08) |  |  |  | 56.28 (22.17) |  |  | 74.56 (40.79) | 95.50 (8.33) |  |  | 1.57 (0.05) |  |  | 0.84 (0.18) | 1.08 (0.04) |  |  |  |
| decode-image/qr-wifi | 96.45 (60.50) | 97.88 (61.05) | 2.69 (0.48) |  | 1.55 (0.16) |  | 42.30 (6.56) | 42.49 (6.52) | 72.66 (38.69) |  |  | 85.20 (50.15) | 109.86 (20.53) |  |  | 1.91 (0.35) |  | 1.70 (0.16) | 3.84 (3.10) | 2.07 (0.72) | 96.81 (60.08) | 253.17 (44.11) | 3.83 (1.48) |
| encode/microqr-numeric | 57.92 (18.41) | 57.86 (18.49) | 2.14 (0.06) |  | 1.16 (0.05) | 1.09 (0.01) | 38.85 (4.79) | 38.77 (4.61) |  | 47.17 (12.39) |  | 43.41 (7.72) |  | 1.12 (0.00) | 0.69 (0.01) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 58.22 (21.17) | 58.68 (21.23) | 2.15 (0.04) |  | 1.16 (0.04) |  |  |  |  |  |  | 57.97 (23.97) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 87.48 (50.28) | 88.47 (51.12) | 2.26 (0.09) |  | 1.38 (0.19) |  | 42.81 (6.41) | 43.13 (7.12) |  |  |  | 72.23 (37.70) |  |  |  |  |  |  |  |  |  | 214.07 (35.58) |  |
| encode/microqr-alphanumeric | 57.10 (18.38) | 56.86 (18.50) | 2.16 (0.05) |  | 1.15 (0.05) | 1.10 (0.04) | 39.31 (4.95) | 39.64 (5.56) |  | 47.78 (12.86) |  | 42.88 (7.17) |  | 1.10 (-0.01) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 57.69 (20.96) | 57.60 (21.30) | 2.10 (0.09) |  | 1.14 (0.06) |  |  |  |  |  |  | 57.22 (24.00) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 86.34 (50.69) | 86.73 (50.44) | 2.14 (0.05) |  | 1.39 (0.19) |  | 41.33 (6.00) | 42.14 (7.20) |  |  |  | 71.18 (36.93) |  |  |  |  |  |  |  |  |  | 210.60 (33.58) |  |
| encode/microqr-byte | 56.58 (18.78) | 57.12 (18.87) | 2.08 (0.08) |  | 1.14 (0.05) | 1.08 (0.03) | 37.64 (3.66) | 37.95 (4.19) |  | 47.56 (13.94) |  | 45.35 (10.14) |  | 1.10 (0.02) | 0.68 (0.02) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 58.36 (22.27) | 58.48 (21.77) | 2.15 (0.08) |  | 1.17 (0.07) |  |  |  |  |  |  | 56.85 (23.64) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 85.40 (49.62) | 85.86 (49.59) | 2.20 (0.08) |  | 1.41 (0.20) |  | 42.06 (5.94) | 41.76 (6.31) |  |  |  | 71.16 (37.25) |  |  |  |  |  |  |  |  |  | 211.89 (35.09) |  |
| encode/rmqr-numeric | 62.33 (24.29) | 62.06 (23.72) | 2.34 (0.19) |  | 1.13 (0.04) | 1.06 (0.02) | 38.93 (4.80) | 38.13 (3.56) |  |  |  | 42.76 (8.38) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 60.13 (23.85) | 59.73 (23.34) | 2.18 (0.12) |  | 1.17 (0.07) |  |  |  |  |  |  | 54.44 (20.58) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 89.07 (52.62) | 89.64 (52.91) | 2.15 (0.06) |  | 1.44 (0.21) |  | 41.98 (6.24) | 41.70 (5.32) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 62.19 (23.87) | 63.36 (24.80) | 2.21 (0.03) |  | 1.15 (0.05) | 1.10 (0.02) | 38.45 (4.54) | 38.45 (4.21) |  |  |  | 43.41 (8.46) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 60.92 (24.67) | 60.86 (24.72) | 2.15 (0.08) |  | 1.16 (0.06) |  |  |  |  |  |  | 54.71 (20.98) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 90.69 (53.67) | 91.89 (54.33) | 2.27 (0.10) |  | 1.70 (0.36) |  | 43.27 (7.06) | 43.21 (6.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 65.68 (26.91) | 65.72 (26.73) | 2.36 (0.23) |  | 1.24 (0.13) | 1.14 (0.07) | 39.42 (3.89) | 39.14 (3.42) |  |  |  | 48.73 (12.66) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 63.58 (26.04) | 63.88 (26.29) | 2.27 (0.22) |  | 1.24 (0.12) |  |  |  |  |  |  | 58.98 (24.15) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 93.37 (55.96) | 93.60 (55.61) | 2.53 (0.24) |  | 2.50 (0.71) |  | 44.13 (6.89) | 44.07 (7.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
