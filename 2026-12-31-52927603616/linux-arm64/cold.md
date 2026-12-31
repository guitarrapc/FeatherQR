5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 38.27 | 36.33 | 34.35 to 39.40 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 39.37 | 35.82 | 33.94 to 38.44 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.14 | 0.29 | -0.04 to 0.56 | |
| encode/qr-numeric | fast_qr-default | default | 0.66 | 0.26 | 0.20 to 0.31 | |
| encode/qr-numeric | zxingcpp-default | default | 1.10 | 0.13 | 0.05 to 0.20 | |
| encode/qr-numeric | zint-default | default | 1.06 | 0.08 | -0.01 to 0.13 | |
| encode/qr-numeric | zxingcpp-net | jit | 35.31 | 3.56 | 1.21 to 6.50 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 35.18 | 3.79 | 1.68 to 6.41 | |
| encode/qr-numeric | zxing-net | jit | 34.88 | 25.18 | 23.80 to 27.48 | |
| encode/qr-numeric | qrcoder | jit | 35.30 | 15.60 | 13.36 to 17.95 | |
| encode/qr-numeric | qrcodegenerator | jit | 32.41 | 22.96 | 20.53 to 25.34 | |
| encode/qr-numeric | codeglyphx | jit | 34.75 | 15.16 | 12.44 to 17.65 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.15 | 8.68 | 0.50 to 14.55 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.07 | -0.02 to 0.14 | |
| encode/qr-numeric | qrcode-default | default | 0.65 | 0.20 | 0.14 to 0.25 | |
| encode/qr-numeric | gozxing-default | default | 1.48 | 0.20 | 0.07 to 0.28 | |
| encode/qr-numeric | go-qrcode-default | default | 1.30 | 0.19 | 0.10 to 0.27 | |
| encode/qr-numeric | go-qr-default | default | 1.51 | 0.06 | -0.06 to 0.20 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 37.10 | 28.61 | 26.41 to 31.18 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 36.94 | 29.26 | 26.70 to 31.20 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.33 | 0.12 to 0.53 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.65 | 0.10 | 0.04 to 0.16 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.11 | 0.10 | 0.05 to 0.17 | |
| decode-matrix/qr-numeric | zxing-net | jit | 34.64 | 15.86 | 13.07 to 19.20 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 34.07 | 43.08 | 40.70 to 46.42 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.88 | 2.86 | -4.26 to 14.82 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.04 | 0.02 | -0.07 to 0.12 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.54 | -0.01 | -0.09 to 0.10 | |
| decode-image/qr-numeric | featherqr-jit | jit | 37.04 | 55.02 | 51.71 to 59.25 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 36.68 | 55.52 | 52.54 to 58.72 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.42 | 0.15 to 0.66 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 37.19 | 55.25 | 51.96 to 58.47 | |
| decode-image/qr-numeric | rqrr-default | default | 0.70 | 2.24 | 2.19 to 2.29 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.27 | 0.18 | 0.09 to 0.28 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 37.13 | 5.58 | 4.20 to 8.70 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 36.52 | 6.51 | 3.85 to 8.24 | |
| decode-image/qr-numeric | zxing-net | jit | 34.99 | 30.37 | 28.10 to 32.90 | |
| decode-image/qr-numeric | codeglyphx | jit | 35.35 | 53.38 | 50.48 to 56.07 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 204.26 | 43.12 | 34.14 to 53.89 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.56 | 15.82 | 8.89 to 23.02 | |
| decode-image/qr-numeric | quirc-default | default | 1.22 | 0.54 | 0.45 to 0.60 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.26 | 0.93 | 0.84 to 1.07 | |
| decode-image/qr-numeric | gozxing-default | default | 1.51 | 0.27 | 0.16 to 0.41 | |
| decode-image/qr-numeric | go-qr-default | default | 1.54 | 0.11 | -0.00 to 0.23 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 38.49 | 38.15 | 35.81 to 40.34 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 38.96 | 38.70 | 36.15 to 41.32 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.09 | 0.30 | 0.06 to 0.54 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.66 | 0.24 | 0.17 to 0.28 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.10 | 0.14 | 0.07 to 0.23 | |
| encode/qr-alphanumeric | zint-default | default | 1.05 | 0.09 | 0.03 to 0.18 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 35.09 | 3.98 | 2.02 to 6.14 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 35.06 | 4.15 | 2.46 to 6.32 | |
| encode/qr-alphanumeric | zxing-net | jit | 34.03 | 26.16 | 23.88 to 28.00 | |
| encode/qr-alphanumeric | qrcoder | jit | 34.31 | 16.07 | 13.62 to 17.97 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 31.83 | 24.62 | 21.98 to 26.41 | |
| encode/qr-alphanumeric | codeglyphx | jit | 35.08 | 15.91 | 13.69 to 17.52 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.83 | 10.38 | 3.79 to 16.31 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.09 | 0.10 | 0.02 to 0.15 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.66 | 0.27 | 0.24 to 0.31 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.49 | 0.27 | 0.20 to 0.37 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.32 | 0.28 | 0.19 to 0.37 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.49 | 0.14 | 0.06 to 0.20 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 37.40 | 28.81 | 26.65 to 30.98 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 37.19 | 29.11 | 26.69 to 31.25 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | 0.34 | 0.11 to 0.56 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.64 | 0.14 | 0.07 to 0.20 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.10 | 0.09 | 0.04 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 34.32 | 15.29 | 13.51 to 17.52 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 34.40 | 42.98 | 39.92 to 45.47 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.50 | 4.22 | -2.12 to 10.81 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.05 | 0.02 | -0.06 to 0.09 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.52 | 0.00 | -0.09 to 0.12 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 36.18 | 59.07 | 55.78 to 62.19 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 37.03 | 58.60 | 56.35 to 60.95 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.13 | 0.44 | 0.21 to 0.90 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 36.74 | 59.02 | 56.06 to 60.69 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.73 | 2.76 | 2.71 to 2.81 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.32 | 0.15 | 0.08 to 0.22 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 36.07 | 6.28 | 3.53 to 8.16 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 36.87 | 5.57 | 3.66 to 7.84 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 33.64 | 33.48 | 30.91 to 35.08 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 35.25 | 53.02 | 51.09 to 55.45 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 203.60 | 41.46 | 31.60 to 53.19 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.47 | 18.32 | 11.99 to 26.02 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.27 | 0.68 | 0.58 to 0.74 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.28 | 1.21 | 1.09 to 1.30 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.50 | 0.32 | 0.26 to 0.41 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.53 | 0.10 | 0.02 to 0.18 | |
| encode/qr-url | featherqr-jit | jit | 38.53 | 38.31 | 36.60 to 40.34 | |
| encode/qr-url | featherqr-jit-noavx | jit | 38.93 | 38.38 | 35.63 to 40.93 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.05 | 0.70 | 0.37 to 1.14 | |
| encode/qr-url | fast_qr-default | default | 0.67 | 0.25 | 0.18 to 0.31 | |
| encode/qr-url | zxingcpp-default | default | 1.10 | 0.19 | 0.12 to 0.25 | |
| encode/qr-url | zint-default | default | 1.06 | 0.12 | 0.06 to 0.18 | |
| encode/qr-url | zxingcpp-net | jit | 35.32 | 4.22 | 1.82 to 6.14 | |
| encode/qr-url | zxingcpp-net-own | jit | 35.40 | 3.95 | 1.84 to 6.21 | |
| encode/qr-url | zxing-net | jit | 34.04 | 26.95 | 24.14 to 29.76 | |
| encode/qr-url | qrcoder | jit | 34.56 | 15.90 | 13.36 to 17.78 | |
| encode/qr-url | qrcodegenerator | jit | 32.12 | 23.29 | 21.43 to 25.30 | |
| encode/qr-url | codeglyphx | jit | 35.43 | 16.94 | 14.87 to 19.32 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.21 | 9.86 | 2.77 to 16.13 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.07 | 0.01 to 0.13 | |
| encode/qr-url | qrcode-default | default | 0.65 | 0.40 | 0.33 to 0.44 | |
| encode/qr-url | gozxing-default | default | 1.49 | 0.37 | 0.25 to 0.46 | |
| encode/qr-url | go-qrcode-default | default | 1.30 | 0.39 | 0.31 to 0.46 | |
| encode/qr-url | go-qr-default | default | 1.48 | 0.15 | 0.04 to 0.23 | |
| decode-matrix/qr-url | featherqr-jit | jit | 37.56 | 29.26 | 27.04 to 32.23 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 37.74 | 29.47 | 27.55 to 31.78 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.16 | 0.31 | 0.06 to 0.64 | |
| decode-matrix/qr-url | rqrr-default | default | 0.68 | 0.19 | 0.13 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.11 | 0.11 | 0.03 to 0.16 | |
| decode-matrix/qr-url | zxing-net | jit | 34.84 | 21.56 | 19.43 to 25.26 | |
| decode-matrix/qr-url | codeglyphx | jit | 34.76 | 47.91 | 45.90 to 50.10 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.58 | 6.42 | 0.81 to 12.51 | |
| decode-matrix/qr-url | quirc-default | default | 1.03 | 0.02 | -0.04 to 0.10 | |
| decode-matrix/qr-url | gozxing-default | default | 1.50 | 0.04 | -0.03 to 0.13 | |
| decode-image/qr-url | featherqr-jit | jit | 36.88 | 60.68 | 57.78 to 63.28 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 37.44 | 59.66 | 56.60 to 61.48 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.19 | 0.38 | -0.07 to 0.66 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 37.36 | 60.06 | 57.11 to 62.19 | |
| decode-image/qr-url | rqrr-default | default | 0.73 | 3.15 | 3.08 to 3.21 | |
| decode-image/qr-url | zxingcpp-default | default | 1.37 | 0.19 | 0.11 to 0.28 | |
| decode-image/qr-url | zxingcpp-net | jit | 36.86 | 5.71 | 4.05 to 7.36 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 36.67 | 6.30 | 4.14 to 7.88 | |
| decode-image/qr-url | zxing-net | jit | 34.80 | 38.22 | 36.24 to 40.47 | |
| decode-image/qr-url | codeglyphx | jit | 35.58 | 58.53 | 56.66 to 60.61 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 206.91 | 44.27 | 36.79 to 51.06 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 91.05 | 18.92 | 11.07 to 25.51 | |
| decode-image/qr-url | quirc-default | default | 1.34 | 0.72 | 0.64 to 0.79 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.49 | 1.32 to 1.61 | |
| decode-image/qr-url | gozxing-default | default | 1.52 | 0.40 | 0.27 to 0.50 | |
| decode-image/qr-url | go-qr-default | default | 1.54 | 0.14 | -0.01 to 0.34 | |
| encode/qr-unicode | featherqr-jit | jit | 37.97 | 38.45 | 35.64 to 40.64 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 38.93 | 38.82 | 35.78 to 41.36 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.08 | 0.48 | 0.11 to 1.10 | |
| encode/qr-unicode | fast_qr-default | default | 0.66 | 0.28 | 0.24 to 0.32 | |
| encode/qr-unicode | zxingcpp-default | default | 1.09 | 0.25 | 0.17 to 0.32 | |
| encode/qr-unicode | zint-default | default | 1.05 | 0.18 | 0.12 to 0.24 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 34.63 | 27.74 | 25.58 to 30.01 | |
| encode/qr-unicode | qrcoder | jit | 35.30 | 14.99 | 13.28 to 17.79 | |
| encode/qr-unicode | qrcodegenerator | jit | 32.42 | 23.01 | 21.33 to 25.13 | |
| encode/qr-unicode | codeglyphx | jit | 35.74 | 21.05 | 18.58 to 22.69 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.24 | 13.48 | 7.58 to 21.00 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.11 | 0.05 to 0.18 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.48 | 0.55 | 0.42 to 0.68 | |
| encode/qr-unicode | go-qrcode-default | default | 1.33 | 0.60 | 0.48 to 0.71 | |
| encode/qr-unicode | go-qr-default | default | 1.49 | 0.17 | 0.08 to 0.28 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 37.07 | 29.25 | 26.61 to 31.84 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 36.71 | 30.87 | 28.24 to 33.26 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.07 | 0.31 | -0.02 to 0.60 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.67 | 0.29 | 0.25 to 0.38 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.11 | 0.08 | 0.01 to 0.18 | |
| decode-matrix/qr-unicode | zxing-net | jit | 34.43 | 18.84 | 16.42 to 21.45 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 34.73 | 39.79 | 37.79 to 42.56 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.60 | 4.86 | 0.25 to 12.46 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.03 | 0.06 | -0.01 to 0.12 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.53 | 0.04 | -0.06 to 0.14 | |
| decode-image/qr-unicode | featherqr-jit | jit | 36.78 | 59.76 | 57.29 to 62.30 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 37.24 | 59.80 | 57.36 to 62.90 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.17 | 0.74 | 0.15 to 1.37 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 36.65 | 59.66 | 57.15 to 61.58 | |
| decode-image/qr-unicode | rqrr-default | default | 0.74 | 3.49 | 3.44 to 3.56 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.42 | 0.20 | 0.10 to 0.27 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 37.23 | 5.65 | 3.55 to 7.68 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 37.07 | 6.20 | 4.45 to 7.86 | |
| decode-image/qr-unicode | zxing-net | jit | 34.78 | 36.16 | 34.04 to 38.07 | |
| decode-image/qr-unicode | codeglyphx | jit | 35.45 | 50.99 | 48.21 to 53.90 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 206.11 | 47.10 | 38.80 to 56.30 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.48 | 20.75 | 13.74 to 26.58 | |
| decode-image/qr-unicode | quirc-default | default | 1.37 | 0.79 | 0.70 to 0.84 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.37 | 1.75 | 1.67 to 1.85 | |
| decode-image/qr-unicode | gozxing-default | default | 1.50 | 0.44 | 0.34 to 0.56 | |
| decode-image/qr-unicode | go-qr-default | default | 1.52 | 0.19 | 0.08 to 0.28 | |
| encode/qr-wifi | featherqr-jit | jit | 38.86 | 38.78 | 36.66 to 40.54 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 38.89 | 38.31 | 36.36 to 40.58 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.12 | 0.77 | 0.38 to 1.31 | |
| encode/qr-wifi | fast_qr-default | default | 0.68 | 0.25 | 0.17 to 0.32 | |
| encode/qr-wifi | zxingcpp-default | default | 1.11 | 0.18 | 0.09 to 0.25 | |
| encode/qr-wifi | zint-default | default | 1.06 | 0.14 | 0.07 to 0.24 | |
| encode/qr-wifi | zxingcpp-net | jit | 34.79 | 4.61 | 2.21 to 7.41 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 34.55 | 4.74 | 2.54 to 6.32 | |
| encode/qr-wifi | zxing-net | jit | 34.71 | 26.49 | 24.28 to 28.14 | |
| encode/qr-wifi | qrcoder | jit | 35.29 | 15.68 | 13.93 to 17.77 | |
| encode/qr-wifi | qrcodegenerator | jit | 32.18 | 24.13 | 22.30 to 25.60 | |
| encode/qr-wifi | codeglyphx | jit | 35.61 | 18.05 | 16.21 to 19.83 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.39 | 10.37 | 4.41 to 18.43 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.07 | 0.02 to 0.15 | |
| encode/qr-wifi | qrcode-default | default | 0.66 | 0.39 | 0.35 to 0.45 | |
| encode/qr-wifi | gozxing-default | default | 1.51 | 0.36 | 0.27 to 0.43 | |
| encode/qr-wifi | go-qrcode-default | default | 1.31 | 0.41 | 0.33 to 0.50 | |
| encode/qr-wifi | go-qr-default | default | 1.48 | 0.16 | 0.06 to 0.26 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 36.79 | 29.94 | 27.42 to 31.82 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 38.17 | 29.25 | 27.09 to 31.14 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.10 | 0.34 | 0.04 to 0.53 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.68 | 0.20 | 0.07 to 0.37 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.14 | 0.06 | -0.04 to 0.15 | |
| decode-matrix/qr-wifi | zxing-net | jit | 34.67 | 21.55 | 19.43 to 23.71 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 34.33 | 40.03 | 37.79 to 41.87 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.77 | 7.46 | 2.71 to 14.58 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.03 | 0.02 | -0.06 to 0.10 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.51 | 0.03 | -0.04 to 0.11 | |
| decode-image/qr-wifi | featherqr-jit | jit | 36.35 | 60.43 | 58.74 to 63.35 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 37.27 | 59.84 | 57.24 to 61.62 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.11 | 0.59 | 0.14 to 1.26 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 37.15 | 59.95 | 58.01 to 62.19 | |
| decode-image/qr-wifi | rqrr-default | default | 0.75 | 3.13 | 3.09 to 3.19 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.40 | 0.14 | 0.08 to 0.22 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 36.71 | 5.79 | 3.77 to 7.37 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 37.11 | 5.98 | 3.86 to 7.56 | |
| decode-image/qr-wifi | zxing-net | jit | 34.93 | 38.57 | 35.82 to 40.21 | |
| decode-image/qr-wifi | codeglyphx | jit | 35.57 | 50.42 | 48.91 to 53.15 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 206.04 | 46.76 | 38.39 to 55.73 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 91.03 | 18.67 | 12.90 to 23.83 | |
| decode-image/qr-wifi | quirc-default | default | 1.32 | 0.73 | 0.66 to 0.81 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.30 | 1.55 | 1.39 to 1.65 | |
| decode-image/qr-wifi | gozxing-default | default | 1.53 | 0.38 | 0.32 to 0.46 | |
| decode-image/qr-wifi | go-qr-default | default | 1.54 | 0.17 | 0.10 to 0.25 | |
| encode/microqr-numeric | featherqr-jit | jit | 38.64 | 18.06 | 16.53 to 20.18 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 39.54 | 18.32 | 16.03 to 20.33 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.14 | 0.13 | -0.38 to 0.60 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.09 | 0.07 | -0.02 to 0.15 | |
| encode/microqr-numeric | zint-default | default | 1.04 | 0.03 | -0.03 to 0.08 | |
| encode/microqr-numeric | zxingcpp-net | jit | 34.66 | 4.06 | 2.54 to 5.49 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 34.52 | 4.44 | 2.99 to 5.91 | |
| encode/microqr-numeric | qrcoder | jit | 34.94 | 12.34 | 10.59 to 13.64 | |
| encode/microqr-numeric | codeglyphx | jit | 35.88 | 6.45 | 5.57 to 8.61 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | -0.02 | -0.07 to 0.09 | |
| encode/microqr-numeric | qrcode-default | default | 0.66 | 0.01 | -0.04 to 0.06 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 37.05 | 21.00 | 19.13 to 23.41 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 37.54 | 20.85 | 18.44 to 22.78 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.06 | -0.16 to 0.32 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.10 | 0.07 | 0.00 to 0.13 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 34.27 | 23.71 | 21.73 to 25.39 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 36.69 | 49.05 | 47.37 to 51.20 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 37.06 | 49.29 | 47.85 to 51.22 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.06 | 0.13 | -0.06 to 0.33 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.17 | 0.19 | 0.14 to 0.26 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 35.86 | 6.35 | 4.56 to 7.60 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 36.54 | 5.48 | 3.33 to 7.36 | |
| decode-image/microqr-numeric | codeglyphx | jit | 34.92 | 36.84 | 34.86 to 38.63 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 174.08 | 32.84 | 25.43 to 38.39 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 37.88 | 18.83 | 17.16 to 20.35 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 38.99 | 18.00 | 16.42 to 19.66 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.11 | 0.05 | -0.33 to 0.43 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.11 | 0.05 | -0.00 to 0.14 | |
| encode/microqr-alphanumeric | zint-default | default | 1.05 | 0.01 | -0.05 to 0.08 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 34.55 | 4.07 | 1.76 to 5.45 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 34.68 | 4.23 | 2.36 to 6.13 | |
| encode/microqr-alphanumeric | qrcoder | jit | 35.10 | 12.07 | 10.60 to 13.66 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 35.89 | 6.90 | 5.52 to 8.36 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.09 | 0.01 | -0.06 to 0.08 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 36.54 | 21.28 | 19.29 to 22.88 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 37.17 | 20.65 | 18.98 to 22.74 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.03 | 0.06 | -0.08 to 0.29 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.08 | 0.02 to 0.13 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 33.98 | 23.54 | 21.91 to 25.09 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 36.36 | 49.60 | 47.12 to 51.94 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 37.24 | 49.10 | 46.56 to 51.30 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.16 | -0.08 to 0.51 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.18 | 0.24 | 0.16 to 0.30 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 36.60 | 5.64 | 4.31 to 7.91 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 35.98 | 6.89 | 4.56 to 8.74 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 35.24 | 36.24 | 33.98 to 38.75 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 174.15 | 34.64 | 24.79 to 40.51 | |
| encode/microqr-byte | featherqr-jit | jit | 38.89 | 17.86 | 16.52 to 19.17 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 38.92 | 18.51 | 16.62 to 20.34 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.12 | 0.04 | -0.42 to 0.34 | |
| encode/microqr-byte | zxingcpp-default | default | 1.09 | 0.04 | -0.04 to 0.11 | |
| encode/microqr-byte | zint-default | default | 1.06 | 0.02 | -0.05 to 0.10 | |
| encode/microqr-byte | zxingcpp-net | jit | 34.45 | 4.49 | 2.08 to 6.61 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 34.20 | 3.98 | 1.75 to 6.02 | |
| encode/microqr-byte | qrcoder | jit | 34.43 | 13.45 | 11.58 to 15.19 | |
| encode/microqr-byte | codeglyphx | jit | 35.70 | 10.48 | 9.14 to 12.38 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.01 | -0.07 to 0.07 | |
| encode/microqr-byte | qrcode-default | default | 0.64 | 0.01 | -0.04 to 0.06 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 37.08 | 20.96 | 18.64 to 23.01 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 37.58 | 21.15 | 19.61 to 23.49 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.15 | 0.03 | -0.33 to 0.36 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.11 | 0.04 | -0.03 to 0.10 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 34.12 | 23.39 | 22.15 to 25.02 | |
| decode-image/microqr-byte | featherqr-jit | jit | 36.46 | 50.04 | 47.96 to 51.85 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 37.73 | 48.77 | 46.75 to 50.59 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.15 | 0.09 | -0.27 to 0.67 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.19 | 0.22 | 0.13 to 0.30 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 36.38 | 6.40 | 4.43 to 8.76 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 35.96 | 6.23 | 4.22 to 8.57 | |
| decode-image/microqr-byte | codeglyphx | jit | 34.87 | 36.29 | 33.96 to 38.27 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 174.81 | 35.20 | 25.51 to 42.70 | |
| encode/rmqr-numeric | featherqr-jit | jit | 39.03 | 23.21 | 21.72 to 25.71 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 39.10 | 23.77 | 21.33 to 25.45 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.15 | 0.06 | -0.58 to 0.32 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.11 | 0.06 | -0.03 to 0.12 | |
| encode/rmqr-numeric | zint-default | default | 1.06 | 0.03 | -0.05 to 0.11 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 35.58 | 3.60 | 2.39 to 4.92 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 34.69 | 4.81 | 3.53 to 6.50 | |
| encode/rmqr-numeric | codeglyphx | jit | 35.28 | 8.16 | 6.47 to 10.09 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 37.32 | 22.97 | 20.92 to 24.66 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 37.42 | 23.28 | 21.07 to 25.30 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.02 | 0.12 | -0.07 to 0.32 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.10 | 0.09 | 0.03 to 0.14 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 34.53 | 21.03 | 19.47 to 23.34 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 36.38 | 52.66 | 50.34 to 55.17 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 37.36 | 52.06 | 49.18 to 53.85 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.10 | 0.16 | -0.07 to 0.54 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.21 | 0.25 | 0.16 to 0.30 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 37.07 | 5.74 | 4.47 to 7.77 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 36.50 | 5.91 | 3.97 to 7.81 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 38.83 | 24.36 | 22.31 to 26.60 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 39.60 | 24.44 | 22.95 to 26.22 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.20 | 0.00 | -0.36 to 0.26 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.10 | 0.07 | -0.01 to 0.13 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.06 | 0.07 | -0.01 to 0.10 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 34.81 | 4.46 | 2.82 to 5.78 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.78 | 4.96 | 3.50 to 6.93 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 35.72 | 8.26 | 6.51 to 9.85 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 37.10 | 23.58 | 21.47 to 25.14 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 37.53 | 23.36 | 21.47 to 25.81 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.04 | -0.17 to 0.33 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.10 | 0.08 | 0.03 to 0.15 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 34.23 | 21.19 | 19.68 to 22.50 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 36.81 | 53.43 | 50.99 to 55.21 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 38.04 | 52.26 | 49.67 to 54.21 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.17 | 0.07 | -0.20 to 0.35 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.34 | 0.35 | 0.28 to 0.43 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 36.63 | 7.34 | 3.68 to 11.29 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 36.81 | 6.53 | 3.96 to 8.61 | |
| encode/rmqr-byte | featherqr-jit | jit | 38.85 | 25.93 | 23.65 to 28.30 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 39.29 | 25.85 | 24.08 to 28.07 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.10 | 0.17 | 0.02 to 0.36 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.09 | 0.12 | 0.04 to 0.17 | |
| encode/rmqr-byte | zint-default | default | 1.05 | 0.07 | 0.01 to 0.12 | |
| encode/rmqr-byte | zxingcpp-net | jit | 34.53 | 5.15 | 3.03 to 7.18 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 34.92 | 4.75 | 2.62 to 7.03 | |
| encode/rmqr-byte | codeglyphx | jit | 35.03 | 13.51 | 11.95 to 14.63 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 37.47 | 25.36 | 23.07 to 27.90 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 37.63 | 25.44 | 22.90 to 27.69 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.09 | 0.06 | -0.14 to 0.35 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.13 | 0.10 | 0.03 to 0.18 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 34.37 | 24.77 | 22.24 to 26.82 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 37.17 | 54.58 | 52.37 to 56.72 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 37.86 | 54.88 | 52.30 to 58.15 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.26 | 0.16 | -0.07 to 0.39 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.77 | 0.70 | 0.60 to 0.79 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 36.84 | 6.71 | 5.01 to 8.51 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 36.93 | 7.17 | 5.40 to 8.93 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 74.60 (36.33) | 75.19 (35.82) | 2.43 (0.29) | 0.92 (0.26) | 1.23 (0.13) | 1.14 (0.08) | 38.87 (3.56) | 38.96 (3.79) | 60.06 (25.18) | 50.89 (15.60) | 55.37 (22.96) | 49.91 (15.16) | 93.84 (8.68) | 1.15 (0.07) | 0.85 (0.20) | 1.67 (0.20) | 1.49 (0.19) | 1.57 (0.06) |  |  |  |  |  |
| decode-matrix/qr-numeric | 65.71 (28.61) | 66.20 (29.26) | 2.40 (0.33) |  | 1.21 (0.10) |  |  |  | 50.49 (15.86) |  |  | 77.15 (43.08) | 91.74 (2.86) |  |  | 1.54 (-0.01) |  |  | 0.76 (0.10) | 1.06 (0.02) |  |  |  |
| decode-image/qr-numeric | 92.06 (55.02) | 92.19 (55.52) | 2.49 (0.42) |  | 1.45 (0.18) |  | 42.71 (5.58) | 43.03 (6.51) | 65.36 (30.37) |  |  | 88.73 (53.38) | 106.38 (15.82) |  |  | 1.79 (0.27) |  | 1.65 (0.11) | 2.94 (2.24) | 1.76 (0.54) | 92.44 (55.25) | 247.39 (43.12) | 3.19 (0.93) |
| encode/qr-alphanumeric | 76.64 (38.15) | 77.65 (38.70) | 2.39 (0.30) | 0.91 (0.24) | 1.24 (0.14) | 1.14 (0.09) | 39.07 (3.98) | 39.21 (4.15) | 60.20 (26.16) | 50.38 (16.07) | 56.45 (24.62) | 50.99 (15.91) | 96.21 (10.38) | 1.19 (0.10) | 0.93 (0.27) | 1.77 (0.27) | 1.59 (0.28) | 1.63 (0.14) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 66.21 (28.81) | 66.30 (29.11) | 2.37 (0.34) |  | 1.19 (0.09) |  |  |  | 49.61 (15.29) |  |  | 77.38 (42.98) | 92.73 (4.22) |  |  | 1.52 (0.00) |  |  | 0.78 (0.14) | 1.07 (0.02) |  |  |  |
| decode-image/qr-alphanumeric | 95.25 (59.07) | 95.63 (58.60) | 2.57 (0.44) |  | 1.48 (0.15) |  | 42.35 (6.28) | 42.43 (5.57) | 67.12 (33.48) |  |  | 88.27 (53.02) | 107.79 (18.32) |  |  | 1.83 (0.32) |  | 1.63 (0.10) | 3.48 (2.76) | 1.95 (0.68) | 95.75 (59.02) | 245.06 (41.46) | 3.48 (1.21) |
| encode/qr-url | 76.84 (38.31) | 77.31 (38.38) | 2.75 (0.70) | 0.92 (0.25) | 1.29 (0.19) | 1.18 (0.12) | 39.54 (4.22) | 39.35 (3.95) | 60.99 (26.95) | 50.46 (15.90) | 55.41 (23.29) | 52.37 (16.94) | 96.07 (9.86) | 1.17 (0.07) | 1.04 (0.40) | 1.86 (0.37) | 1.69 (0.39) | 1.63 (0.15) |  |  |  |  |  |
| decode-matrix/qr-url | 66.82 (29.26) | 67.21 (29.47) | 2.47 (0.31) |  | 1.22 (0.11) |  |  |  | 56.40 (21.56) |  |  | 82.66 (47.91) | 94.00 (6.42) |  |  | 1.54 (0.04) |  |  | 0.86 (0.19) | 1.05 (0.02) |  |  |  |
| decode-image/qr-url | 97.56 (60.68) | 97.09 (59.66) | 2.58 (0.38) |  | 1.56 (0.19) |  | 42.58 (5.71) | 42.98 (6.30) | 73.02 (38.22) |  |  | 94.12 (58.53) | 109.97 (18.92) |  |  | 1.93 (0.40) |  | 1.68 (0.14) | 3.88 (3.15) | 2.06 (0.72) | 97.42 (60.06) | 251.17 (44.27) | 3.83 (1.49) |
| encode/qr-unicode | 76.43 (38.45) | 77.76 (38.82) | 2.56 (0.48) | 0.94 (0.28) | 1.34 (0.25) | 1.23 (0.18) | rejected | rejected | 62.37 (27.74) | 50.29 (14.99) | 55.44 (23.01) | 56.79 (21.05) | 98.72 (13.48) | 1.22 (0.11) | rejected | 2.03 (0.55) | 1.94 (0.60) | 1.67 (0.17) |  |  |  |  |  |
| decode-matrix/qr-unicode | 66.32 (29.25) | 67.58 (30.87) | 2.38 (0.31) |  | 1.20 (0.08) |  |  |  | 53.27 (18.84) |  |  | 74.53 (39.79) | 92.46 (4.86) |  |  | 1.57 (0.04) |  |  | 0.96 (0.29) | 1.08 (0.06) |  |  |  |
| decode-image/qr-unicode | 96.54 (59.76) | 97.05 (59.80) | 2.90 (0.74) |  | 1.62 (0.20) |  | 42.88 (5.65) | 43.27 (6.20) | 70.94 (36.16) |  |  | 86.44 (50.99) | 110.22 (20.75) |  |  | 1.95 (0.44) |  | 1.70 (0.19) | 4.23 (3.49) | 2.16 (0.79) | 96.31 (59.66) | 253.21 (47.10) | 4.13 (1.75) |
| encode/qr-wifi | 77.63 (38.78) | 77.20 (38.31) | 2.89 (0.77) | 0.92 (0.25) | 1.30 (0.18) | 1.20 (0.14) | 39.40 (4.61) | 39.29 (4.74) | 61.20 (26.49) | 50.97 (15.68) | 56.31 (24.13) | 53.66 (18.05) | 96.77 (10.37) | 1.17 (0.07) | 1.05 (0.39) | 1.88 (0.36) | 1.72 (0.41) | 1.64 (0.16) |  |  |  |  |  |
| decode-matrix/qr-wifi | 66.73 (29.94) | 67.41 (29.25) | 2.44 (0.34) |  | 1.20 (0.06) |  |  |  | 56.21 (21.55) |  |  | 74.37 (40.03) | 95.23 (7.46) |  |  | 1.55 (0.03) |  |  | 0.88 (0.20) | 1.05 (0.02) |  |  |  |
| decode-image/qr-wifi | 96.78 (60.43) | 97.11 (59.84) | 2.70 (0.59) |  | 1.55 (0.14) |  | 42.50 (5.79) | 43.09 (5.98) | 73.50 (38.57) |  |  | 85.98 (50.42) | 109.69 (18.67) |  |  | 1.91 (0.38) |  | 1.70 (0.17) | 3.87 (3.13) | 2.05 (0.73) | 97.10 (59.95) | 252.80 (46.76) | 3.85 (1.55) |
| encode/microqr-numeric | 56.69 (18.06) | 57.86 (18.32) | 2.26 (0.13) |  | 1.16 (0.07) | 1.07 (0.03) | 38.72 (4.06) | 38.96 (4.44) |  | 47.27 (12.34) |  | 42.33 (6.45) |  | 1.06 (-0.02) | 0.67 (0.01) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 58.05 (21.00) | 58.39 (20.85) | 2.13 (0.06) |  | 1.17 (0.07) |  |  |  |  |  |  | 57.97 (23.71) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 85.74 (49.05) | 86.35 (49.29) | 2.19 (0.13) |  | 1.37 (0.19) |  | 42.21 (6.35) | 42.03 (5.48) |  |  |  | 71.76 (36.84) |  |  |  |  |  |  |  |  |  | 206.92 (32.84) |  |
| encode/microqr-alphanumeric | 56.71 (18.83) | 56.99 (18.00) | 2.16 (0.05) |  | 1.15 (0.05) | 1.07 (0.01) | 38.63 (4.07) | 38.91 (4.23) |  | 47.17 (12.07) |  | 42.79 (6.90) |  | 1.09 (0.01) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 57.81 (21.28) | 57.82 (20.65) | 2.09 (0.06) |  | 1.15 (0.08) |  |  |  |  |  |  | 57.52 (23.54) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 85.97 (49.60) | 86.34 (49.10) | 2.24 (0.16) |  | 1.42 (0.24) |  | 42.25 (5.64) | 42.87 (6.89) |  |  |  | 71.49 (36.24) |  |  |  |  |  |  |  |  |  | 208.79 (34.64) |  |
| encode/microqr-byte | 56.75 (17.86) | 57.42 (18.51) | 2.16 (0.04) |  | 1.14 (0.04) | 1.07 (0.02) | 38.95 (4.49) | 38.17 (3.98) |  | 47.88 (13.45) |  | 46.18 (10.48) |  | 1.09 (0.01) | 0.66 (0.01) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 58.04 (20.96) | 58.73 (21.15) | 2.18 (0.03) |  | 1.16 (0.04) |  |  |  |  |  |  | 57.50 (23.39) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 86.50 (50.04) | 86.50 (48.77) | 2.25 (0.09) |  | 1.41 (0.22) |  | 42.78 (6.40) | 42.19 (6.23) |  |  |  | 71.16 (36.29) |  |  |  |  |  |  |  |  |  | 210.01 (35.20) |  |
| encode/rmqr-numeric | 62.24 (23.21) | 62.87 (23.77) | 2.21 (0.06) |  | 1.16 (0.06) | 1.09 (0.03) | 39.17 (3.60) | 39.50 (4.81) |  |  |  | 43.44 (8.16) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 60.28 (22.97) | 60.70 (23.28) | 2.14 (0.12) |  | 1.19 (0.09) |  |  |  |  |  |  | 55.57 (21.03) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 89.03 (52.66) | 89.43 (52.06) | 2.26 (0.16) |  | 1.46 (0.25) |  | 42.80 (5.74) | 42.41 (5.91) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 63.19 (24.36) | 64.05 (24.44) | 2.20 (0.00) |  | 1.16 (0.07) | 1.13 (0.07) | 39.27 (4.46) | 39.74 (4.96) |  |  |  | 43.98 (8.26) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 60.69 (23.58) | 60.89 (23.36) | 2.14 (0.04) |  | 1.18 (0.08) |  |  |  |  |  |  | 55.42 (21.19) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 90.24 (53.43) | 90.30 (52.26) | 2.24 (0.07) |  | 1.70 (0.35) |  | 43.98 (7.34) | 43.34 (6.53) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 64.78 (25.93) | 65.14 (25.85) | 2.27 (0.17) |  | 1.20 (0.12) | 1.12 (0.07) | 39.68 (5.15) | 39.68 (4.75) |  |  |  | 48.54 (13.51) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 62.83 (25.36) | 63.06 (25.44) | 2.15 (0.06) |  | 1.23 (0.10) |  |  |  |  |  |  | 59.13 (24.77) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 91.75 (54.58) | 92.74 (54.88) | 2.42 (0.16) |  | 2.48 (0.70) |  | 43.56 (6.71) | 44.10 (7.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
