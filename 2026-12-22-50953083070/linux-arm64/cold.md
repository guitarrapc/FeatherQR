5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 37.57 | 36.88 | 34.93 to 38.32 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 38.16 | 37.06 | 35.50 to 38.92 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.05 | 0.32 | 0.13 to 0.58 | |
| encode/qr-numeric | fast_qr-default | default | 0.66 | 0.20 | 0.15 to 0.23 | |
| encode/qr-numeric | zxingcpp-default | default | 1.08 | 0.11 | 0.06 to 0.16 | |
| encode/qr-numeric | zint-default | default | 1.06 | 0.06 | 0.01 to 0.10 | |
| encode/qr-numeric | zxingcpp-net | jit | 33.87 | 4.38 | 2.48 to 5.96 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 33.68 | 4.80 | 3.01 to 6.60 | |
| encode/qr-numeric | zxing-net | jit | 33.50 | 25.05 | 23.54 to 26.71 | |
| encode/qr-numeric | qrcoder | jit | 34.31 | 22.23 | 20.56 to 24.06 | |
| encode/qr-numeric | qrcodegenerator | jit | 31.12 | 24.20 | 22.46 to 25.62 | |
| encode/qr-numeric | codeglyphx | jit | 34.18 | 15.51 | 13.39 to 16.96 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.43 | 9.89 | 4.47 to 14.74 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.04 | 0.00 to 0.10 | |
| encode/qr-numeric | qrcode-default | default | 0.66 | 0.19 | 0.15 to 0.23 | |
| encode/qr-numeric | gozxing-default | default | 1.53 | 0.15 | 0.05 to 0.20 | |
| encode/qr-numeric | go-qrcode-default | default | 1.30 | 0.17 | 0.10 to 0.24 | |
| encode/qr-numeric | go-qr-default | default | 1.49 | 0.12 | 0.02 to 0.18 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 35.68 | 29.21 | 27.78 to 31.08 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 35.96 | 29.77 | 27.88 to 31.46 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.05 | 0.30 | 0.10 to 0.49 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.64 | 0.10 | 0.06 to 0.14 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.08 | 0.07 | 0.01 to 0.12 | |
| decode-matrix/qr-numeric | zxing-net | jit | 33.19 | 16.39 | 14.19 to 17.79 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 33.01 | 43.46 | 40.83 to 45.36 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.51 | 9.47 | 1.52 to 13.50 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.03 | 0.01 | -0.04 to 0.05 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.52 | -0.03 | -0.10 to 0.07 | |
| decode-image/qr-numeric | featherqr-jit | jit | 35.13 | 56.31 | 54.39 to 58.18 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 35.81 | 56.41 | 54.48 to 58.43 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.15 | 0.26 | -0.19 to 0.58 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 35.78 | 55.64 | 53.58 to 57.83 | |
| decode-image/qr-numeric | rqrr-default | default | 0.71 | 2.23 | 2.17 to 2.27 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.27 | 0.18 | 0.13 to 0.25 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 35.38 | 6.29 | 4.80 to 7.84 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 34.91 | 6.65 | 5.03 to 8.03 | |
| decode-image/qr-numeric | zxing-net | jit | 32.89 | 30.98 | 28.81 to 32.87 | |
| decode-image/qr-numeric | codeglyphx | jit | 33.41 | 54.00 | 51.98 to 55.82 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 204.85 | 40.02 | 33.88 to 46.99 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.50 | 17.43 | 10.85 to 22.58 | |
| decode-image/qr-numeric | quirc-default | default | 1.21 | 0.52 | 0.47 to 0.58 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.25 | 0.96 | 0.85 to 1.05 | |
| decode-image/qr-numeric | gozxing-default | default | 1.51 | 0.24 | 0.17 to 0.31 | |
| decode-image/qr-numeric | go-qr-default | default | 1.50 | 0.12 | 0.06 to 0.19 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 37.03 | 39.32 | 37.15 to 41.00 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 38.00 | 38.91 | 36.19 to 41.03 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.02 | 0.37 | 0.02 to 0.59 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.63 | 0.23 | 0.19 to 0.27 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.10 | 0.13 | 0.05 to 0.21 | |
| encode/qr-alphanumeric | zint-default | default | 1.04 | 0.10 | 0.03 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 33.66 | 4.06 | 2.11 to 5.83 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 33.65 | 4.15 | 2.00 to 6.06 | |
| encode/qr-alphanumeric | zxing-net | jit | 33.18 | 25.57 | 23.62 to 27.53 | |
| encode/qr-alphanumeric | qrcoder | jit | 33.59 | 23.04 | 21.01 to 24.85 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 30.73 | 23.96 | 21.85 to 25.81 | |
| encode/qr-alphanumeric | codeglyphx | jit | 33.58 | 15.97 | 13.81 to 17.64 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.54 | 9.99 | 4.39 to 15.89 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.09 | 0.08 | 0.02 to 0.12 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.68 | 0.27 | 0.24 to 0.31 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.50 | 0.27 | 0.17 to 0.33 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.30 | 0.26 | 0.13 to 0.35 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.48 | 0.12 | 0.05 to 0.20 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 35.08 | 29.92 | 27.25 to 31.76 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 35.73 | 29.36 | 27.25 to 31.32 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.32 | -0.02 to 0.83 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.66 | 0.11 | 0.07 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.09 | 0.07 | 0.02 to 0.12 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 32.98 | 15.57 | 13.77 to 17.52 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 33.06 | 43.39 | 41.07 to 45.24 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.20 | 6.63 | 1.27 to 11.99 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.04 | 0.02 | -0.04 to 0.06 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.48 | 0.05 | -0.02 to 0.10 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 35.23 | 60.14 | 58.72 to 62.15 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 35.55 | 60.59 | 58.10 to 62.51 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.37 | 0.05 to 0.83 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 35.76 | 59.61 | 57.55 to 61.56 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.72 | 2.73 | 2.68 to 2.78 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.32 | 0.15 | 0.10 to 0.22 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 35.65 | 5.40 | 4.05 to 6.98 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 34.92 | 5.60 | 4.21 to 7.17 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 32.86 | 32.60 | 30.93 to 34.11 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 33.82 | 54.01 | 51.97 to 55.88 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 203.92 | 42.57 | 35.86 to 49.55 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.67 | 17.88 | 11.46 to 22.77 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.26 | 0.65 | 0.58 to 0.69 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.15 | 1.08 to 1.26 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.53 | 0.31 | 0.21 to 0.37 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.52 | 0.15 | 0.05 to 0.22 | |
| encode/qr-url | featherqr-jit | jit | 37.06 | 40.05 | 38.62 to 41.48 | |
| encode/qr-url | featherqr-jit-noavx | jit | 37.40 | 39.50 | 37.27 to 41.41 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.06 | 0.92 | -0.02 to 1.57 | |
| encode/qr-url | fast_qr-default | default | 0.66 | 0.25 | 0.19 to 0.29 | |
| encode/qr-url | zxingcpp-default | default | 1.08 | 0.17 | 0.11 to 0.24 | |
| encode/qr-url | zint-default | default | 1.05 | 0.13 | 0.07 to 0.17 | |
| encode/qr-url | zxingcpp-net | jit | 34.17 | 3.85 | 2.24 to 5.76 | |
| encode/qr-url | zxingcpp-net-own | jit | 33.43 | 4.54 | 2.87 to 5.91 | |
| encode/qr-url | zxing-net | jit | 33.36 | 26.21 | 24.54 to 27.49 | |
| encode/qr-url | qrcoder | jit | 33.74 | 22.65 | 21.01 to 24.19 | |
| encode/qr-url | qrcodegenerator | jit | 31.21 | 23.92 | 22.12 to 25.72 | |
| encode/qr-url | codeglyphx | jit | 34.04 | 17.44 | 16.18 to 19.42 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.24 | 13.69 | 8.31 to 18.31 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.09 | 0.05 to 0.15 | |
| encode/qr-url | qrcode-default | default | 0.65 | 0.39 | 0.35 to 0.43 | |
| encode/qr-url | gozxing-default | default | 1.49 | 0.38 | 0.29 to 0.45 | |
| encode/qr-url | go-qrcode-default | default | 1.32 | 0.39 | 0.31 to 0.44 | |
| encode/qr-url | go-qr-default | default | 1.50 | 0.13 | 0.06 to 0.19 | |
| decode-matrix/qr-url | featherqr-jit | jit | 35.42 | 30.19 | 29.04 to 31.96 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 35.82 | 29.92 | 28.16 to 31.55 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.05 | 0.25 | -0.61 to 0.44 | |
| decode-matrix/qr-url | rqrr-default | default | 0.64 | 0.19 | 0.13 to 0.23 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.07 | 0.09 | 0.04 to 0.13 | |
| decode-matrix/qr-url | zxing-net | jit | 33.03 | 21.81 | 20.35 to 24.05 | |
| decode-matrix/qr-url | codeglyphx | jit | 32.83 | 48.53 | 46.68 to 50.29 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.06 | 4.84 | 0.03 to 11.19 | |
| decode-matrix/qr-url | quirc-default | default | 1.03 | 0.02 | -0.03 to 0.08 | |
| decode-matrix/qr-url | gozxing-default | default | 1.51 | 0.05 | -0.01 to 0.11 | |
| decode-image/qr-url | featherqr-jit | jit | 35.48 | 60.37 | 58.44 to 62.33 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 36.08 | 60.40 | 58.54 to 62.71 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.10 | 0.39 | 0.12 to 0.91 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 35.32 | 60.60 | 58.20 to 62.46 | |
| decode-image/qr-url | rqrr-default | default | 0.75 | 3.08 | 3.04 to 3.12 | |
| decode-image/qr-url | zxingcpp-default | default | 1.37 | 0.16 | 0.10 to 0.21 | |
| decode-image/qr-url | zxingcpp-net | jit | 35.56 | 5.97 | 4.61 to 8.35 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 35.05 | 6.01 | 4.51 to 8.15 | |
| decode-image/qr-url | zxing-net | jit | 33.12 | 38.25 | 36.23 to 40.00 | |
| decode-image/qr-url | codeglyphx | jit | 34.23 | 58.85 | 56.99 to 60.93 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 204.19 | 48.03 | 39.68 to 56.29 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.72 | 19.98 | 12.39 to 25.18 | |
| decode-image/qr-url | quirc-default | default | 1.32 | 0.71 | 0.66 to 0.76 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.35 | 1.42 | 1.34 to 1.50 | |
| decode-image/qr-url | gozxing-default | default | 1.51 | 0.37 | 0.32 to 0.45 | |
| decode-image/qr-url | go-qr-default | default | 1.52 | 0.14 | 0.07 to 0.22 | |
| encode/qr-unicode | featherqr-jit | jit | 36.73 | 38.97 | 37.35 to 41.24 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 36.82 | 39.70 | 37.41 to 41.47 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.05 | 0.32 | -0.15 to 0.51 | |
| encode/qr-unicode | fast_qr-default | default | 0.66 | 0.27 | 0.21 to 0.30 | |
| encode/qr-unicode | zxingcpp-default | default | 1.08 | 0.24 | 0.19 to 0.29 | |
| encode/qr-unicode | zint-default | default | 1.04 | 0.17 | 0.12 to 0.23 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 33.49 | 27.28 | 25.73 to 29.23 | |
| encode/qr-unicode | qrcoder | jit | 34.01 | 22.76 | 20.61 to 24.56 | |
| encode/qr-unicode | qrcodegenerator | jit | 31.28 | 23.20 | 21.54 to 25.42 | |
| encode/qr-unicode | codeglyphx | jit | 33.90 | 22.08 | 20.20 to 24.02 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.22 | 22.58 | 17.09 to 30.60 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.11 | 0.05 to 0.17 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.50 | 0.49 | 0.41 to 0.55 | |
| encode/qr-unicode | go-qrcode-default | default | 1.29 | 0.60 | 0.54 to 0.68 | |
| encode/qr-unicode | go-qr-default | default | 1.49 | 0.15 | 0.08 to 0.23 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 35.85 | 30.03 | 28.11 to 32.00 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 36.25 | 29.99 | 28.35 to 31.98 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.01 | 0.34 | 0.01 to 0.59 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.63 | 0.30 | 0.25 to 0.33 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.10 | 0.08 | 0.03 to 0.15 | |
| decode-matrix/qr-unicode | zxing-net | jit | 33.27 | 18.29 | 16.73 to 19.45 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 32.70 | 41.12 | 39.82 to 42.98 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.54 | 19.48 | 12.48 to 25.13 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.04 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.50 | 0.04 | -0.05 to 0.12 | |
| decode-image/qr-unicode | featherqr-jit | jit | 35.12 | 61.12 | 59.55 to 63.09 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 35.57 | 61.17 | 59.44 to 62.26 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.15 | 0.44 | -0.46 to 0.92 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 35.29 | 60.97 | 58.49 to 62.61 | |
| decode-image/qr-unicode | rqrr-default | default | 0.77 | 3.46 | 3.42 to 3.49 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.42 | 0.20 | 0.15 to 0.27 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 35.06 | 6.12 | 4.49 to 7.57 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 35.23 | 5.77 | 4.73 to 7.41 | |
| decode-image/qr-unicode | zxing-net | jit | 32.95 | 37.16 | 35.79 to 38.78 | |
| decode-image/qr-unicode | codeglyphx | jit | 33.83 | 51.84 | 50.33 to 53.27 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 203.96 | 48.96 | 41.29 to 58.29 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.87 | 33.44 | 28.06 to 40.17 | |
| decode-image/qr-unicode | quirc-default | default | 1.36 | 0.78 | 0.72 to 0.84 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.78 | 1.69 to 1.83 | |
| decode-image/qr-unicode | gozxing-default | default | 1.53 | 0.45 | 0.36 to 0.52 | |
| decode-image/qr-unicode | go-qr-default | default | 1.54 | 0.16 | 0.12 to 0.24 | |
| encode/qr-wifi | featherqr-jit | jit | 36.33 | 39.85 | 37.86 to 41.02 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 37.32 | 39.01 | 37.24 to 40.66 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.09 | 0.54 | 0.05 to 1.11 | |
| encode/qr-wifi | fast_qr-default | default | 0.66 | 0.27 | 0.21 to 0.32 | |
| encode/qr-wifi | zxingcpp-default | default | 1.09 | 0.18 | 0.14 to 0.24 | |
| encode/qr-wifi | zint-default | default | 1.05 | 0.13 | 0.08 to 0.19 | |
| encode/qr-wifi | zxingcpp-net | jit | 33.77 | 4.45 | 2.75 to 5.63 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 33.40 | 4.78 | 3.22 to 6.50 | |
| encode/qr-wifi | zxing-net | jit | 33.06 | 26.44 | 24.95 to 28.80 | |
| encode/qr-wifi | qrcoder | jit | 33.57 | 23.45 | 21.78 to 25.15 | |
| encode/qr-wifi | qrcodegenerator | jit | 30.59 | 24.57 | 23.11 to 26.13 | |
| encode/qr-wifi | codeglyphx | jit | 33.80 | 18.56 | 16.81 to 20.00 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.14 | 12.18 | 4.32 to 17.69 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.08 | 0.03 to 0.13 | |
| encode/qr-wifi | qrcode-default | default | 0.66 | 0.38 | 0.35 to 0.42 | |
| encode/qr-wifi | gozxing-default | default | 1.50 | 0.37 | 0.29 to 0.46 | |
| encode/qr-wifi | go-qrcode-default | default | 1.32 | 0.36 | 0.27 to 0.42 | |
| encode/qr-wifi | go-qr-default | default | 1.50 | 0.12 | 0.05 to 0.21 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 35.11 | 30.26 | 28.09 to 31.35 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 35.70 | 29.90 | 27.82 to 31.57 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.01 | 0.33 | -0.08 to 0.65 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.65 | 0.18 | 0.15 to 0.22 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.10 | 0.07 | 0.02 to 0.14 | |
| decode-matrix/qr-wifi | zxing-net | jit | 32.91 | 20.99 | 19.20 to 22.95 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 32.71 | 39.55 | 37.53 to 41.43 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.88 | 8.30 | 4.03 to 14.49 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.03 | 0.02 | -0.03 to 0.05 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.48 | 0.06 | -0.04 to 0.12 | |
| decode-image/qr-wifi | featherqr-jit | jit | 35.27 | 61.00 | 59.21 to 62.38 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 35.84 | 60.85 | 58.92 to 62.79 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.10 | 0.39 | 0.00 to 0.84 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 35.42 | 60.19 | 58.37 to 62.02 | |
| decode-image/qr-wifi | rqrr-default | default | 0.74 | 3.09 | 3.05 to 3.13 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.38 | 0.16 | 0.11 to 0.23 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 35.30 | 5.94 | 3.98 to 7.54 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 35.61 | 5.32 | 3.87 to 6.97 | |
| decode-image/qr-wifi | zxing-net | jit | 33.20 | 38.66 | 36.50 to 40.57 | |
| decode-image/qr-wifi | codeglyphx | jit | 33.81 | 49.99 | 48.10 to 52.71 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 203.96 | 45.94 | 39.94 to 52.99 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.87 | 20.66 | 15.13 to 26.55 | |
| decode-image/qr-wifi | quirc-default | default | 1.32 | 0.70 | 0.64 to 0.77 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.47 | 1.41 to 1.55 | |
| decode-image/qr-wifi | gozxing-default | default | 1.53 | 0.35 | 0.29 to 0.42 | |
| decode-image/qr-wifi | go-qr-default | default | 1.53 | 0.14 | 0.08 to 0.21 | |
| encode/microqr-numeric | featherqr-jit | jit | 36.87 | 18.72 | 16.80 to 20.23 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 37.24 | 19.22 | 16.63 to 20.32 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.01 | 0.11 | -0.10 to 0.28 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.07 | 0.05 | -0.00 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 1.03 | 0.03 | -0.02 to 0.09 | |
| encode/microqr-numeric | zxingcpp-net | jit | 32.89 | 3.95 | 2.36 to 5.17 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 33.36 | 3.59 | 1.91 to 5.17 | |
| encode/microqr-numeric | qrcoder | jit | 33.57 | 21.50 | 20.03 to 23.25 | |
| encode/microqr-numeric | codeglyphx | jit | 34.54 | 6.45 | 5.32 to 7.88 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.00 | -0.04 to 0.07 | |
| encode/microqr-numeric | qrcode-default | default | 0.67 | 0.00 | -0.03 to 0.05 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 35.77 | 20.79 | 19.14 to 22.91 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 35.78 | 21.04 | 19.23 to 23.04 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.01 | 0.07 | -0.25 to 0.25 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.06 | 0.07 | 0.03 to 0.13 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 33.23 | 23.36 | 21.51 to 25.42 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 35.35 | 48.00 | 46.04 to 50.11 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 35.54 | 48.71 | 46.72 to 50.99 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.04 | 0.09 | -0.22 to 0.31 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.13 | 0.20 | 0.15 to 0.24 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 34.58 | 6.45 | 4.82 to 7.82 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 34.47 | 6.77 | 4.89 to 7.74 | |
| decode-image/microqr-numeric | codeglyphx | jit | 33.59 | 36.92 | 35.30 to 38.45 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 174.15 | 34.10 | 27.87 to 39.23 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 37.46 | 18.10 | 16.66 to 20.00 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 37.62 | 18.96 | 16.54 to 21.02 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | 0.04 | -0.54 to 0.25 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.07 | 0.07 | -0.00 to 0.16 | |
| encode/microqr-alphanumeric | zint-default | default | 1.06 | 0.01 | -0.05 to 0.05 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 33.27 | 4.13 | 2.39 to 6.11 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 33.48 | 4.30 | 2.42 to 5.68 | |
| encode/microqr-alphanumeric | qrcoder | jit | 33.33 | 22.37 | 20.65 to 24.04 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 34.28 | 7.16 | 5.36 to 8.88 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.02 | -0.05 to 0.08 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 35.73 | 21.16 | 19.56 to 22.48 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.25 | 20.56 | 19.12 to 23.28 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.07 | -0.18 to 0.40 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.07 | 0.01 to 0.11 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 32.65 | 24.42 | 21.87 to 25.68 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 35.07 | 48.90 | 46.91 to 50.49 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.36 | 49.12 | 46.59 to 50.84 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.09 | -0.12 to 0.53 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.18 | 0.21 | 0.16 to 0.26 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 35.07 | 6.28 | 4.58 to 8.50 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 35.35 | 6.06 | 4.24 to 7.53 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 33.88 | 37.37 | 35.51 to 39.10 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 175.95 | 33.28 | 27.23 to 39.40 | |
| encode/microqr-byte | featherqr-jit | jit | 37.37 | 18.77 | 17.29 to 20.49 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 37.75 | 18.87 | 16.94 to 20.23 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.01 | 0.13 | -0.17 to 0.32 | |
| encode/microqr-byte | zxingcpp-default | default | 1.09 | 0.04 | -0.03 to 0.10 | |
| encode/microqr-byte | zint-default | default | 1.04 | 0.04 | -0.03 to 0.08 | |
| encode/microqr-byte | zxingcpp-net | jit | 33.76 | 3.79 | 2.26 to 5.09 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 33.96 | 3.82 | 2.28 to 5.63 | |
| encode/microqr-byte | qrcoder | jit | 33.37 | 23.78 | 21.95 to 25.60 | |
| encode/microqr-byte | codeglyphx | jit | 34.99 | 10.51 | 8.81 to 12.03 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.09 | 0.00 | -0.04 to 0.06 | |
| encode/microqr-byte | qrcode-default | default | 0.65 | 0.01 | -0.03 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 35.88 | 21.92 | 20.35 to 23.77 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 35.95 | 21.84 | 20.17 to 23.29 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.04 | 0.03 | -0.34 to 0.24 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.07 | 0.06 | -0.00 to 0.11 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 33.15 | 23.86 | 22.37 to 26.21 | |
| decode-image/microqr-byte | featherqr-jit | jit | 35.36 | 48.71 | 46.84 to 50.13 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 35.93 | 48.28 | 46.18 to 50.19 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.06 | 0.10 | -0.06 to 0.54 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.18 | 0.20 | 0.13 to 0.27 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 35.04 | 6.40 | 4.54 to 7.89 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 35.48 | 5.88 | 4.41 to 7.20 | |
| decode-image/microqr-byte | codeglyphx | jit | 34.13 | 37.09 | 35.59 to 38.99 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 175.45 | 35.72 | 28.25 to 40.77 | |
| encode/rmqr-numeric | featherqr-jit | jit | 37.66 | 23.76 | 21.33 to 25.77 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 38.10 | 23.93 | 22.07 to 25.13 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.03 | 0.20 | -0.02 to 0.83 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.07 | 0.07 | 0.02 to 0.12 | |
| encode/rmqr-numeric | zint-default | default | 1.06 | 0.00 | -0.05 to 0.06 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 33.91 | 3.63 | 1.78 to 5.35 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 33.71 | 4.36 | 2.35 to 6.43 | |
| encode/rmqr-numeric | codeglyphx | jit | 33.95 | 9.03 | 7.33 to 11.29 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 35.93 | 24.21 | 22.38 to 25.94 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 36.66 | 23.40 | 21.59 to 25.16 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.03 | 0.10 | -0.49 to 0.38 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.07 | 0.08 | 0.03 to 0.15 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 32.81 | 21.14 | 19.69 to 22.95 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 36.02 | 52.03 | 50.19 to 54.28 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 35.94 | 52.15 | 50.05 to 54.17 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.06 | 0.04 | -0.19 to 0.24 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.21 | 0.22 | 0.17 to 0.26 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 35.86 | 5.90 | 4.45 to 7.85 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 35.02 | 7.04 | 4.28 to 8.51 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 37.05 | 25.40 | 23.10 to 26.80 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 37.85 | 24.97 | 23.10 to 26.80 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.02 | 0.16 | -0.10 to 0.29 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.08 | 0.01 to 0.13 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.04 | 0.03 | -0.02 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 34.05 | 4.54 | 2.88 to 6.27 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.43 | 3.76 | 2.05 to 5.79 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 34.27 | 8.58 | 7.10 to 9.97 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 35.85 | 24.79 | 22.43 to 25.98 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.82 | 23.59 | 21.30 to 25.77 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.05 | 0.06 | -0.75 to 0.42 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.09 | 0.09 | 0.05 to 0.13 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 33.44 | 20.97 | 19.28 to 22.73 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 35.75 | 51.85 | 50.16 to 54.45 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.82 | 52.20 | 50.18 to 54.17 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.13 | 0.05 | -0.19 to 0.27 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.31 | 0.34 | 0.27 to 0.40 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 35.57 | 6.71 | 4.69 to 8.12 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 35.14 | 7.16 | 5.41 to 8.56 | |
| encode/rmqr-byte | featherqr-jit | jit | 37.77 | 26.21 | 24.39 to 28.29 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 38.04 | 26.68 | 23.85 to 28.17 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.03 | 0.23 | -0.12 to 0.50 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.08 | 0.11 | 0.05 to 0.18 | |
| encode/rmqr-byte | zint-default | default | 1.05 | 0.05 | -0.00 to 0.10 | |
| encode/rmqr-byte | zxingcpp-net | jit | 34.56 | 3.86 | 2.37 to 5.95 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 33.47 | 5.16 | 3.21 to 6.22 | |
| encode/rmqr-byte | codeglyphx | jit | 34.97 | 12.81 | 10.84 to 14.56 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 36.36 | 25.21 | 23.88 to 26.87 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 36.80 | 25.71 | 23.65 to 27.19 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.03 | 0.10 | -0.23 to 0.28 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.08 | 0.10 | 0.02 to 0.15 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 33.58 | 23.90 | 22.10 to 26.01 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 36.14 | 54.87 | 51.97 to 56.36 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 36.94 | 54.39 | 51.77 to 56.17 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.21 | 0.17 | 0.01 to 0.40 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.73 | 0.71 | 0.62 to 0.79 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 36.37 | 6.48 | 4.69 to 7.78 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 35.94 | 6.79 | 5.02 to 8.11 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 74.45 (36.88) | 75.22 (37.06) | 2.36 (0.32) | 0.85 (0.20) | 1.20 (0.11) | 1.12 (0.06) | 38.25 (4.38) | 38.48 (4.80) | 58.55 (25.05) | 56.55 (22.23) | 55.32 (24.20) | 49.69 (15.51) | 93.33 (9.89) | 1.14 (0.04) | 0.85 (0.19) | 1.68 (0.15) | 1.47 (0.17) | 1.61 (0.12) |  |  |  |  |  |
| decode-matrix/qr-numeric | 64.89 (29.21) | 65.73 (29.77) | 2.36 (0.30) |  | 1.15 (0.07) |  |  |  | 49.58 (16.39) |  |  | 76.47 (43.46) | 92.98 (9.47) |  |  | 1.50 (-0.03) |  |  | 0.74 (0.10) | 1.04 (0.01) |  |  |  |
| decode-image/qr-numeric | 91.44 (56.31) | 92.22 (56.41) | 2.40 (0.26) |  | 1.45 (0.18) |  | 41.67 (6.29) | 41.55 (6.65) | 63.88 (30.98) |  |  | 87.41 (54.00) | 102.93 (17.43) |  |  | 1.75 (0.24) |  | 1.62 (0.12) | 2.93 (2.23) | 1.73 (0.52) | 91.42 (55.64) | 244.88 (40.02) | 3.21 (0.96) |
| encode/qr-alphanumeric | 76.35 (39.32) | 76.91 (38.91) | 2.39 (0.37) | 0.86 (0.23) | 1.24 (0.13) | 1.14 (0.10) | 37.72 (4.06) | 37.79 (4.15) | 58.75 (25.57) | 56.64 (23.04) | 54.69 (23.96) | 49.56 (15.97) | 92.53 (9.99) | 1.16 (0.08) | 0.95 (0.27) | 1.77 (0.27) | 1.55 (0.26) | 1.59 (0.12) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 65.00 (29.92) | 65.09 (29.36) | 2.39 (0.32) |  | 1.16 (0.07) |  |  |  | 48.55 (15.57) |  |  | 76.46 (43.39) | 89.83 (6.63) |  |  | 1.53 (0.05) |  |  | 0.77 (0.11) | 1.06 (0.02) |  |  |  |
| decode-image/qr-alphanumeric | 95.37 (60.14) | 96.14 (60.59) | 2.48 (0.37) |  | 1.47 (0.15) |  | 41.05 (5.40) | 40.52 (5.60) | 65.46 (32.60) |  |  | 87.82 (54.01) | 104.55 (17.88) |  |  | 1.83 (0.31) |  | 1.67 (0.15) | 3.46 (2.73) | 1.92 (0.65) | 95.37 (59.61) | 246.50 (42.57) | 3.44 (1.15) |
| encode/qr-url | 77.11 (40.05) | 76.90 (39.50) | 2.98 (0.92) | 0.91 (0.25) | 1.25 (0.17) | 1.18 (0.13) | 38.03 (3.85) | 37.97 (4.54) | 59.57 (26.21) | 56.39 (22.65) | 55.13 (23.92) | 51.47 (17.44) | 93.93 (13.69) | 1.17 (0.09) | 1.04 (0.39) | 1.87 (0.38) | 1.71 (0.39) | 1.63 (0.13) |  |  |  |  |  |
| decode-matrix/qr-url | 65.60 (30.19) | 65.74 (29.92) | 2.30 (0.25) |  | 1.16 (0.09) |  |  |  | 54.84 (21.81) |  |  | 81.36 (48.53) | 90.90 (4.84) |  |  | 1.55 (0.05) |  |  | 0.83 (0.19) | 1.05 (0.02) |  |  |  |
| decode-image/qr-url | 95.85 (60.37) | 96.48 (60.40) | 2.49 (0.39) |  | 1.53 (0.16) |  | 41.52 (5.97) | 41.06 (6.01) | 71.37 (38.25) |  |  | 93.08 (58.85) | 105.70 (19.98) |  |  | 1.88 (0.37) |  | 1.66 (0.14) | 3.83 (3.08) | 2.03 (0.71) | 95.93 (60.60) | 252.21 (48.03) | 3.76 (1.42) |
| encode/qr-unicode | 75.70 (38.97) | 76.52 (39.70) | 2.37 (0.32) | 0.92 (0.27) | 1.32 (0.24) | 1.21 (0.17) | rejected | rejected | 60.77 (27.28) | 56.76 (22.76) | 54.47 (23.20) | 55.98 (22.08) | 105.80 (22.58) | 1.19 (0.11) | rejected | 1.99 (0.49) | 1.90 (0.60) | 1.63 (0.15) |  |  |  |  |  |
| decode-matrix/qr-unicode | 65.88 (30.03) | 66.23 (29.99) | 2.36 (0.34) |  | 1.18 (0.08) |  |  |  | 51.56 (18.29) |  |  | 73.82 (41.12) | 104.02 (19.48) |  |  | 1.54 (0.04) |  |  | 0.93 (0.30) | 1.06 (0.02) |  |  |  |
| decode-image/qr-unicode | 96.24 (61.12) | 96.75 (61.17) | 2.59 (0.44) |  | 1.62 (0.20) |  | 41.19 (6.12) | 41.00 (5.77) | 70.11 (37.16) |  |  | 85.67 (51.84) | 120.31 (33.44) |  |  | 1.98 (0.45) |  | 1.70 (0.16) | 4.23 (3.46) | 2.14 (0.78) | 96.27 (60.97) | 252.92 (48.96) | 4.12 (1.78) |
| encode/qr-wifi | 76.18 (39.85) | 76.33 (39.01) | 2.63 (0.54) | 0.93 (0.27) | 1.27 (0.18) | 1.18 (0.13) | 38.22 (4.45) | 38.18 (4.78) | 59.50 (26.44) | 57.02 (23.45) | 55.16 (24.57) | 52.36 (18.56) | 92.33 (12.18) | 1.16 (0.08) | 1.04 (0.38) | 1.87 (0.37) | 1.68 (0.36) | 1.62 (0.12) |  |  |  |  |  |
| decode-matrix/qr-wifi | 65.38 (30.26) | 65.60 (29.90) | 2.34 (0.33) |  | 1.17 (0.07) |  |  |  | 53.90 (20.99) |  |  | 72.26 (39.55) | 91.18 (8.30) |  |  | 1.54 (0.06) |  |  | 0.83 (0.18) | 1.05 (0.02) |  |  |  |
| decode-image/qr-wifi | 96.26 (61.00) | 96.70 (60.85) | 2.49 (0.39) |  | 1.54 (0.16) |  | 41.24 (5.94) | 40.93 (5.32) | 71.86 (38.66) |  |  | 83.80 (49.99) | 106.53 (20.66) |  |  | 1.88 (0.35) |  | 1.67 (0.14) | 3.83 (3.09) | 2.01 (0.70) | 95.61 (60.19) | 249.90 (45.94) | 3.81 (1.47) |
| encode/microqr-numeric | 55.58 (18.72) | 56.45 (19.22) | 2.12 (0.11) |  | 1.12 (0.05) | 1.06 (0.03) | 36.85 (3.95) | 36.95 (3.59) |  | 55.07 (21.50) |  | 40.99 (6.45) |  | 1.08 (0.00) | 0.67 (0.00) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 56.56 (20.79) | 56.82 (21.04) | 2.08 (0.07) |  | 1.13 (0.07) |  |  |  |  |  |  | 56.59 (23.36) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 83.35 (48.00) | 84.25 (48.71) | 2.12 (0.09) |  | 1.33 (0.20) |  | 41.03 (6.45) | 41.25 (6.77) |  |  |  | 70.51 (36.92) |  |  |  |  |  |  |  |  |  | 208.25 (34.10) |  |
| encode/microqr-alphanumeric | 55.56 (18.10) | 56.58 (18.96) | 2.07 (0.04) |  | 1.14 (0.07) | 1.07 (0.01) | 37.40 (4.13) | 37.78 (4.30) |  | 55.71 (22.37) |  | 41.44 (7.16) |  | 1.10 (0.02) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 56.89 (21.16) | 56.80 (20.56) | 2.16 (0.07) |  | 1.15 (0.07) |  |  |  |  |  |  | 57.07 (24.42) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 83.97 (48.90) | 84.48 (49.12) | 2.16 (0.09) |  | 1.39 (0.21) |  | 41.35 (6.28) | 41.41 (6.06) |  |  |  | 71.24 (37.37) |  |  |  |  |  |  |  |  |  | 209.23 (33.28) |  |
| encode/microqr-byte | 56.15 (18.77) | 56.63 (18.87) | 2.14 (0.13) |  | 1.13 (0.04) | 1.08 (0.04) | 37.55 (3.79) | 37.77 (3.82) |  | 57.14 (23.78) |  | 45.50 (10.51) |  | 1.10 (0.00) | 0.67 (0.01) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 57.80 (21.92) | 57.79 (21.84) | 2.07 (0.03) |  | 1.13 (0.06) |  |  |  |  |  |  | 57.01 (23.86) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 84.07 (48.71) | 84.22 (48.28) | 2.16 (0.10) |  | 1.38 (0.20) |  | 41.44 (6.40) | 41.36 (5.88) |  |  |  | 71.21 (37.09) |  |  |  |  |  |  |  |  |  | 211.16 (35.72) |  |
| encode/rmqr-numeric | 61.42 (23.76) | 62.03 (23.93) | 2.23 (0.20) |  | 1.14 (0.07) | 1.06 (0.00) | 37.53 (3.63) | 38.07 (4.36) |  |  |  | 42.99 (9.03) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 60.13 (24.21) | 60.06 (23.40) | 2.13 (0.10) |  | 1.15 (0.08) |  |  |  |  |  |  | 53.95 (21.14) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 88.06 (52.03) | 88.09 (52.15) | 2.10 (0.04) |  | 1.43 (0.22) |  | 41.77 (5.90) | 42.06 (7.04) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 62.45 (25.40) | 62.82 (24.97) | 2.17 (0.16) |  | 1.16 (0.08) | 1.07 (0.03) | 38.58 (4.54) | 38.19 (3.76) |  |  |  | 42.85 (8.58) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 60.64 (24.79) | 60.40 (23.59) | 2.11 (0.06) |  | 1.18 (0.09) |  |  |  |  |  |  | 54.41 (20.97) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 87.60 (51.85) | 88.03 (52.20) | 2.18 (0.05) |  | 1.65 (0.34) |  | 42.28 (6.71) | 42.31 (7.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 63.99 (26.21) | 64.71 (26.68) | 2.26 (0.23) |  | 1.19 (0.11) | 1.10 (0.05) | 38.42 (3.86) | 38.63 (5.16) |  |  |  | 47.79 (12.81) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 61.58 (25.21) | 62.52 (25.71) | 2.13 (0.10) |  | 1.18 (0.10) |  |  |  |  |  |  | 57.49 (23.90) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 91.01 (54.87) | 91.33 (54.39) | 2.38 (0.17) |  | 2.45 (0.71) |  | 42.85 (6.48) | 42.73 (6.79) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
