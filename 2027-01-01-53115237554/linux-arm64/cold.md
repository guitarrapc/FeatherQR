5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 42.57 | 38.58 | 31.44 to 45.17 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 43.48 | 38.69 | 34.55 to 42.60 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.59 | 0.41 | -0.39 to 1.37 | |
| encode/qr-numeric | fast_qr-default | default | 0.76 | 0.26 | 0.18 to 0.36 | |
| encode/qr-numeric | zxingcpp-default | default | 1.25 | 0.10 | -0.06 to 0.25 | |
| encode/qr-numeric | zint-default | default | 1.17 | 0.06 | -0.07 to 0.22 | |
| encode/qr-numeric | zxingcpp-net | jit | 39.12 | 4.56 | 2.35 to 6.76 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 40.08 | 4.42 | 1.76 to 6.92 | |
| encode/qr-numeric | zxing-net | jit | 39.37 | 28.01 | 24.75 to 31.00 | |
| encode/qr-numeric | qrcoder | jit | 39.96 | 16.63 | 14.08 to 19.11 | |
| encode/qr-numeric | qrcodegenerator | jit | 36.01 | 25.64 | 22.72 to 27.93 | |
| encode/qr-numeric | codeglyphx | jit | 40.64 | 15.13 | 10.82 to 18.35 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 97.86 | 8.12 | -2.22 to 23.14 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.20 | 0.02 | -0.08 to 0.17 | |
| encode/qr-numeric | qrcode-default | default | 0.74 | 0.17 | 0.11 to 0.28 | |
| encode/qr-numeric | gozxing-default | default | 1.75 | 0.16 | -0.13 to 0.51 | |
| encode/qr-numeric | go-qrcode-default | default | 1.57 | 0.17 | -0.10 to 0.46 | |
| encode/qr-numeric | go-qr-default | default | 1.78 | 0.06 | -0.22 to 0.41 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 41.10 | 32.16 | 27.81 to 35.51 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 41.82 | 31.96 | 26.29 to 35.97 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.74 | 0.28 | -0.31 to 0.95 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.76 | 0.09 | 0.02 to 0.17 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.23 | 0.06 | -0.06 to 0.19 | |
| decode-matrix/qr-numeric | zxing-net | jit | 38.58 | 17.83 | 14.29 to 20.87 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 38.12 | 46.76 | 42.64 to 53.15 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 103.21 | 3.93 | -5.41 to 19.67 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.12 | -0.00 | -0.10 to 0.11 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.76 | 0.01 | -0.25 to 0.26 | |
| decode-image/qr-numeric | featherqr-jit | jit | 39.85 | 60.60 | 52.66 to 66.46 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 41.35 | 59.42 | 53.94 to 64.65 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.67 | 0.64 | -0.16 to 1.15 | |
| decode-image/qr-numeric | featherqr-jit-fast | jit | 41.30 | 62.46 | 52.11 to 69.33 | |
| decode-image/qr-numeric | rqrr-default | default | 0.76 | 2.33 | 2.22 to 2.50 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.35 | 0.21 | 0.07 to 0.34 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 40.57 | 5.90 | 1.06 to 11.44 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 40.36 | 7.31 | 2.59 to 11.53 | |
| decode-image/qr-numeric | zxing-net | jit | 38.33 | 33.17 | 28.31 to 37.52 | |
| decode-image/qr-numeric | codeglyphx | jit | 39.91 | 58.57 | 50.62 to 64.53 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 231.72 | 45.64 | 23.02 to 71.43 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 101.07 | 19.22 | 8.02 to 26.68 | |
| decode-image/qr-numeric | quirc-default | default | 1.29 | 0.55 | 0.45 to 0.70 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.55 | 1.01 | 0.66 to 1.57 | |
| decode-image/qr-numeric | gozxing-default | default | 1.74 | 0.32 | 0.04 to 0.48 | |
| decode-image/qr-numeric | go-qr-default | default | 1.83 | 0.08 | -0.13 to 0.39 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 41.71 | 41.04 | 35.16 to 46.40 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 43.07 | 41.86 | 36.30 to 47.49 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.58 | 0.39 | -0.20 to 1.32 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.75 | 0.23 | 0.18 to 0.35 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.18 | 0.17 | -0.01 to 0.32 | |
| encode/qr-alphanumeric | zint-default | default | 1.16 | 0.07 | -0.01 to 0.25 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 38.73 | 4.31 | 1.54 to 8.27 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 39.10 | 4.44 | 1.98 to 6.75 | |
| encode/qr-alphanumeric | zxing-net | jit | 38.26 | 27.77 | 25.02 to 31.19 | |
| encode/qr-alphanumeric | qrcoder | jit | 38.11 | 17.02 | 12.18 to 21.29 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 35.02 | 24.83 | 21.97 to 30.91 | |
| encode/qr-alphanumeric | codeglyphx | jit | 38.03 | 16.21 | 11.26 to 21.51 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 96.09 | 9.62 | -2.13 to 22.36 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.18 | 0.11 | -0.01 to 0.24 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.72 | 0.29 | 0.21 to 0.38 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.69 | 0.30 | 0.05 to 0.54 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.47 | 0.35 | 0.22 to 0.52 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.68 | 0.11 | -0.05 to 0.25 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 40.82 | 31.13 | 25.19 to 37.26 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 41.08 | 32.21 | 24.58 to 38.00 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.53 | 0.46 | -0.27 to 1.02 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.75 | 0.13 | 0.04 to 0.24 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.20 | 0.06 | -0.05 to 0.20 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 37.91 | 17.37 | 13.31 to 20.56 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 37.50 | 46.10 | 41.71 to 49.27 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 100.31 | 3.92 | -5.21 to 13.61 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.14 | 0.03 | -0.08 to 0.12 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.77 | -0.01 | -0.24 to 0.29 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 41.09 | 65.11 | 57.86 to 70.71 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 41.36 | 63.92 | 56.68 to 68.54 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.60 | 0.85 | 0.21 to 1.51 | |
| decode-image/qr-alphanumeric | featherqr-jit-fast | jit | 41.25 | 63.82 | 58.84 to 68.72 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.81 | 2.92 | 2.72 to 2.99 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.46 | 0.19 | 0.09 to 0.32 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 40.75 | 6.52 | 3.21 to 10.17 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 40.61 | 6.73 | 4.01 to 9.00 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 38.60 | 34.85 | 32.37 to 37.89 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 39.22 | 57.47 | 52.65 to 63.29 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 231.68 | 40.22 | 26.99 to 62.02 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 101.59 | 21.02 | 11.41 to 28.56 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.39 | 0.68 | 0.55 to 0.85 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.62 | 1.39 | 0.81 to 1.87 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.80 | 0.38 | 0.09 to 0.64 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.76 | 0.19 | -0.08 to 0.40 | |
| encode/qr-url | featherqr-jit | jit | 42.15 | 40.91 | 37.65 to 46.88 | |
| encode/qr-url | featherqr-jit-noavx | jit | 43.51 | 42.28 | 38.93 to 47.08 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.72 | 0.81 | 0.28 to 1.60 | |
| encode/qr-url | fast_qr-default | default | 0.77 | 0.28 | 0.14 to 0.42 | |
| encode/qr-url | zxingcpp-default | default | 1.22 | 0.20 | 0.03 to 0.34 | |
| encode/qr-url | zint-default | default | 1.18 | 0.15 | 0.02 to 0.31 | |
| encode/qr-url | zxingcpp-net | jit | 39.63 | 5.01 | 0.40 to 9.95 | |
| encode/qr-url | zxingcpp-net-own | jit | 39.17 | 5.52 | 2.02 to 8.46 | |
| encode/qr-url | zxing-net | jit | 39.31 | 27.85 | 25.08 to 31.43 | |
| encode/qr-url | qrcoder | jit | 39.60 | 16.49 | 13.34 to 20.38 | |
| encode/qr-url | qrcodegenerator | jit | 35.32 | 26.21 | 22.06 to 28.56 | |
| encode/qr-url | codeglyphx | jit | 39.41 | 19.25 | 15.48 to 21.71 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 100.68 | 9.77 | 0.14 to 20.67 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.22 | 0.06 | -0.02 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.73 | 0.42 | 0.33 to 0.50 | |
| encode/qr-url | gozxing-default | default | 1.74 | 0.43 | 0.18 to 0.61 | |
| encode/qr-url | go-qrcode-default | default | 1.53 | 0.42 | 0.19 to 0.62 | |
| encode/qr-url | go-qr-default | default | 1.70 | 0.16 | -0.06 to 0.37 | |
| decode-matrix/qr-url | featherqr-jit | jit | 40.85 | 32.65 | 27.94 to 36.92 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 41.27 | 33.16 | 29.50 to 36.41 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.54 | 0.46 | -0.17 to 1.33 | |
| decode-matrix/qr-url | rqrr-default | default | 0.74 | 0.19 | 0.13 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.22 | 0.10 | -0.05 to 0.23 | |
| decode-matrix/qr-url | zxing-net | jit | 39.33 | 22.56 | 16.22 to 29.02 | |
| decode-matrix/qr-url | codeglyphx | jit | 37.70 | 53.07 | 47.45 to 58.99 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 98.58 | 7.53 | -4.73 to 18.31 | |
| decode-matrix/qr-url | quirc-default | default | 1.15 | 0.01 | -0.10 to 0.09 | |
| decode-matrix/qr-url | gozxing-default | default | 1.79 | 0.08 | -0.26 to 0.39 | |
| decode-image/qr-url | featherqr-jit | jit | 41.78 | 65.23 | 58.49 to 69.22 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 41.77 | 65.01 | 58.54 to 69.93 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.71 | 0.54 | -0.06 to 1.29 | |
| decode-image/qr-url | featherqr-jit-fast | jit | 41.03 | 64.50 | 56.91 to 72.28 | |
| decode-image/qr-url | rqrr-default | default | 0.81 | 3.33 | 3.08 to 3.47 | |
| decode-image/qr-url | zxingcpp-default | default | 1.50 | 0.24 | 0.04 to 0.42 | |
| decode-image/qr-url | zxingcpp-net | jit | 41.18 | 6.53 | 0.63 to 11.06 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 40.28 | 7.20 | 2.86 to 11.92 | |
| decode-image/qr-url | zxing-net | jit | 37.94 | 41.06 | 36.35 to 45.58 | |
| decode-image/qr-url | codeglyphx | jit | 39.40 | 62.51 | 56.17 to 69.17 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 228.06 | 47.25 | 29.72 to 63.34 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 103.05 | 19.16 | 11.03 to 30.07 | |
| decode-image/qr-url | quirc-default | default | 1.45 | 0.75 | 0.63 to 0.85 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.69 | 1.66 | 1.28 to 1.93 | |
| decode-image/qr-url | gozxing-default | default | 1.82 | 0.40 | 0.24 to 0.63 | |
| decode-image/qr-url | go-qr-default | default | 1.85 | 0.20 | 0.01 to 0.41 | |
| encode/qr-unicode | featherqr-jit | jit | 41.68 | 42.47 | 34.91 to 46.25 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 44.40 | 40.89 | 36.67 to 46.83 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.68 | 0.56 | 0.03 to 1.33 | |
| encode/qr-unicode | fast_qr-default | default | 0.76 | 0.29 | 0.20 to 0.36 | |
| encode/qr-unicode | zxingcpp-default | default | 1.20 | 0.26 | 0.16 to 0.37 | |
| encode/qr-unicode | zint-default | default | 1.16 | 0.19 | 0.11 to 0.30 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 38.52 | 30.06 | 25.71 to 32.83 | |
| encode/qr-unicode | qrcoder | jit | 38.81 | 17.33 | 10.89 to 22.32 | |
| encode/qr-unicode | qrcodegenerator | jit | 36.13 | 24.52 | 19.65 to 29.32 | |
| encode/qr-unicode | codeglyphx | jit | 38.98 | 23.27 | 18.82 to 28.54 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 97.05 | 12.79 | 4.35 to 23.87 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.17 | 0.10 | 0.02 to 0.21 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.74 | 0.60 | 0.27 to 0.91 | |
| encode/qr-unicode | go-qrcode-default | default | 1.55 | 0.68 | 0.41 to 0.90 | |
| encode/qr-unicode | go-qr-default | default | 1.72 | 0.20 | -0.02 to 0.44 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 40.45 | 31.96 | 27.06 to 39.11 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 42.47 | 31.29 | 25.04 to 38.28 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.49 | 0.70 | -0.13 to 1.45 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.75 | 0.31 | 0.20 to 0.42 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.23 | 0.09 | -0.02 to 0.24 | |
| decode-matrix/qr-unicode | zxing-net | jit | 38.03 | 19.87 | 14.26 to 25.48 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 38.12 | 43.14 | 38.26 to 47.61 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 98.95 | 7.65 | -7.48 to 19.72 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.14 | 0.03 | -0.06 to 0.14 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.72 | 0.09 | -0.30 to 0.31 | |
| decode-image/qr-unicode | featherqr-jit | jit | 41.16 | 65.31 | 59.01 to 72.69 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 41.06 | 65.66 | 58.21 to 71.07 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.88 | 0.43 | -0.47 to 1.14 | |
| decode-image/qr-unicode | featherqr-jit-fast | jit | 40.46 | 63.50 | 58.67 to 69.57 | |
| decode-image/qr-unicode | rqrr-default | default | 0.83 | 3.60 | 3.41 to 3.76 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.55 | 0.21 | 0.06 to 0.37 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 40.82 | 6.12 | 1.33 to 10.86 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 40.18 | 7.16 | 0.27 to 12.79 | |
| decode-image/qr-unicode | zxing-net | jit | 38.27 | 39.76 | 32.79 to 44.49 | |
| decode-image/qr-unicode | codeglyphx | jit | 39.49 | 54.49 | 46.20 to 63.04 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 233.19 | 49.76 | 32.88 to 74.60 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 101.70 | 25.30 | 14.16 to 37.43 | |
| decode-image/qr-unicode | quirc-default | default | 1.51 | 0.83 | 0.70 to 0.97 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.74 | 2.07 | 1.66 to 2.38 | |
| decode-image/qr-unicode | gozxing-default | default | 1.85 | 0.48 | 0.25 to 0.70 | |
| decode-image/qr-unicode | go-qr-default | default | 1.86 | 0.24 | 0.03 to 0.41 | |
| encode/qr-wifi | featherqr-jit | jit | 43.03 | 40.85 | 37.25 to 46.03 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 43.52 | 40.90 | 36.93 to 47.28 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.61 | 0.86 | 0.48 to 1.32 | |
| encode/qr-wifi | fast_qr-default | default | 0.74 | 0.27 | 0.21 to 0.33 | |
| encode/qr-wifi | zxingcpp-default | default | 1.21 | 0.19 | 0.08 to 0.31 | |
| encode/qr-wifi | zint-default | default | 1.15 | 0.17 | 0.07 to 0.24 | |
| encode/qr-wifi | zxingcpp-net | jit | 39.11 | 4.38 | 1.49 to 7.82 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 40.00 | 3.52 | 1.13 to 7.28 | |
| encode/qr-wifi | zxing-net | jit | 38.07 | 27.60 | 24.42 to 31.99 | |
| encode/qr-wifi | qrcoder | jit | 39.28 | 16.17 | 12.68 to 19.58 | |
| encode/qr-wifi | qrcodegenerator | jit | 35.99 | 25.17 | 22.59 to 27.98 | |
| encode/qr-wifi | codeglyphx | jit | 39.02 | 19.80 | 17.36 to 22.43 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 98.49 | 10.96 | 3.69 to 18.25 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.18 | 0.10 | 0.01 to 0.18 | |
| encode/qr-wifi | qrcode-default | default | 0.72 | 0.42 | 0.35 to 0.50 | |
| encode/qr-wifi | gozxing-default | default | 1.73 | 0.33 | 0.17 to 0.51 | |
| encode/qr-wifi | go-qrcode-default | default | 1.54 | 0.42 | 0.31 to 0.52 | |
| encode/qr-wifi | go-qr-default | default | 1.77 | 0.15 | -0.01 to 0.32 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 42.11 | 32.39 | 29.93 to 35.60 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 42.81 | 31.72 | 28.97 to 35.28 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.48 | 0.40 | -0.06 to 1.09 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.74 | 0.21 | 0.16 to 0.29 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.25 | 0.08 | -0.04 to 0.21 | |
| decode-matrix/qr-wifi | zxing-net | jit | 39.21 | 22.45 | 19.27 to 27.21 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 38.81 | 41.68 | 39.02 to 47.71 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 100.71 | 7.78 | -0.16 to 15.68 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.13 | 0.05 | -0.08 to 0.13 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.82 | 0.04 | -0.13 to 0.20 | |
| decode-image/qr-wifi | featherqr-jit | jit | 40.68 | 64.85 | 60.35 to 69.09 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 41.02 | 65.07 | 62.36 to 68.18 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.50 | 0.78 | 0.21 to 1.48 | |
| decode-image/qr-wifi | featherqr-jit-fast | jit | 40.91 | 64.73 | 59.83 to 69.83 | |
| decode-image/qr-wifi | rqrr-default | default | 0.83 | 3.25 | 3.11 to 3.40 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.51 | 0.23 | 0.12 to 0.38 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 40.87 | 6.94 | 3.22 to 10.41 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 40.90 | 7.08 | 2.39 to 11.21 | |
| decode-image/qr-wifi | zxing-net | jit | 38.39 | 41.22 | 36.36 to 49.16 | |
| decode-image/qr-wifi | codeglyphx | jit | 39.20 | 53.78 | 48.47 to 60.64 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 226.22 | 51.85 | 36.81 to 67.58 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 99.25 | 23.99 | 14.23 to 32.51 | |
| decode-image/qr-wifi | quirc-default | default | 1.43 | 0.74 | 0.64 to 0.88 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.58 | 1.64 | 1.45 to 2.02 | |
| decode-image/qr-wifi | gozxing-default | default | 1.77 | 0.34 | 0.22 to 0.57 | |
| decode-image/qr-wifi | go-qr-default | default | 1.73 | 0.21 | -0.02 to 0.39 | |
| encode/microqr-numeric | featherqr-jit | jit | 42.13 | 19.50 | 16.81 to 21.33 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 42.78 | 19.90 | 16.38 to 22.95 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.48 | 0.07 | -0.24 to 0.44 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.18 | 0.07 | -0.00 to 0.17 | |
| encode/microqr-numeric | zint-default | default | 1.13 | 0.05 | -0.06 to 0.12 | |
| encode/microqr-numeric | zxingcpp-net | jit | 38.90 | 3.48 | 2.16 to 5.81 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 38.87 | 3.71 | 1.46 to 5.79 | |
| encode/microqr-numeric | qrcoder | jit | 38.37 | 13.90 | 10.80 to 15.97 | |
| encode/microqr-numeric | codeglyphx | jit | 39.11 | 7.25 | 5.58 to 9.67 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.19 | 0.02 | -0.08 to 0.15 | |
| encode/microqr-numeric | qrcode-default | default | 0.73 | -0.00 | -0.07 to 0.06 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 40.83 | 22.35 | 19.70 to 24.39 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 41.08 | 22.22 | 19.88 to 25.06 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.54 | 0.14 | -0.15 to 0.52 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.17 | 0.07 | 0.01 to 0.17 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 37.79 | 25.44 | 22.49 to 27.96 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 40.39 | 53.52 | 50.80 to 57.45 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 40.38 | 53.22 | 51.26 to 56.13 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.47 | 0.17 | -0.28 to 0.77 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.31 | 0.20 | 0.08 to 0.34 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 40.82 | 6.69 | 3.39 to 9.23 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 40.65 | 6.42 | 2.20 to 10.03 | |
| decode-image/microqr-numeric | codeglyphx | jit | 39.71 | 39.39 | 36.24 to 42.26 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 202.02 | 33.42 | 27.32 to 42.21 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 42.12 | 19.82 | 17.07 to 23.02 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 43.03 | 19.54 | 17.23 to 21.88 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.59 | 0.04 | -0.51 to 0.49 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.18 | 0.06 | -0.03 to 0.14 | |
| encode/microqr-alphanumeric | zint-default | default | 1.14 | 0.04 | -0.08 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 39.12 | 4.28 | 1.56 to 7.49 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 38.32 | 4.68 | 1.69 to 7.38 | |
| encode/microqr-alphanumeric | qrcoder | jit | 38.47 | 13.83 | 10.59 to 16.61 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 39.64 | 7.21 | 3.97 to 10.76 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.18 | 0.00 | -0.11 to 0.09 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 40.60 | 21.30 | 19.03 to 24.29 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.19 | 22.87 | 20.24 to 25.66 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.44 | 0.03 | -0.26 to 0.30 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.18 | 0.12 | 0.01 to 0.17 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 37.52 | 25.04 | 22.43 to 27.11 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 40.15 | 53.57 | 50.84 to 55.77 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 41.32 | 54.20 | 50.39 to 59.29 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.51 | 0.20 | -0.06 to 0.56 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.27 | 0.24 | 0.15 to 0.31 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 40.26 | 6.17 | 3.47 to 8.74 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 40.53 | 6.43 | 4.47 to 8.28 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 38.97 | 39.17 | 36.78 to 42.31 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 194.78 | 38.18 | 30.91 to 46.74 | |
| encode/microqr-byte | featherqr-jit | jit | 42.10 | 20.71 | 17.14 to 22.68 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 43.03 | 19.74 | 17.36 to 21.48 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.49 | 0.08 | -0.40 to 0.78 | |
| encode/microqr-byte | zxingcpp-default | default | 1.19 | 0.07 | -0.05 to 0.14 | |
| encode/microqr-byte | zint-default | default | 1.14 | 0.04 | -0.04 to 0.12 | |
| encode/microqr-byte | zxingcpp-net | jit | 37.88 | 4.19 | 2.47 to 6.10 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 38.41 | 4.40 | 1.92 to 6.31 | |
| encode/microqr-byte | qrcoder | jit | 38.46 | 14.47 | 12.38 to 17.09 | |
| encode/microqr-byte | codeglyphx | jit | 39.49 | 12.45 | 8.74 to 15.53 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.21 | 0.00 | -0.13 to 0.13 | |
| encode/microqr-byte | qrcode-default | default | 0.74 | 0.00 | -0.10 to 0.07 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 41.05 | 23.76 | 21.18 to 26.45 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 41.48 | 22.93 | 18.35 to 26.61 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.51 | 0.06 | -0.31 to 0.34 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.22 | 0.05 | -0.02 to 0.12 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 38.67 | 24.60 | 19.74 to 27.89 | |
| decode-image/microqr-byte | featherqr-jit | jit | 42.38 | 54.31 | 51.72 to 59.01 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 41.40 | 54.32 | 51.11 to 56.53 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.54 | 0.18 | -0.08 to 0.52 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.32 | 0.24 | 0.12 to 0.32 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 40.79 | 6.33 | 2.92 to 9.63 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 40.75 | 6.73 | 4.51 to 9.88 | |
| decode-image/microqr-byte | codeglyphx | jit | 39.18 | 39.55 | 37.23 to 43.30 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.60 | 38.97 | 24.20 to 52.85 | |
| encode/rmqr-numeric | featherqr-jit | jit | 43.02 | 25.35 | 23.06 to 27.64 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 43.66 | 24.65 | 21.99 to 26.60 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.52 | 0.28 | 0.02 to 0.64 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.24 | 0.07 | -0.03 to 0.15 | |
| encode/rmqr-numeric | zint-default | default | 1.15 | 0.06 | -0.04 to 0.15 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 39.87 | 3.68 | 1.88 to 6.01 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 39.65 | 4.70 | 2.67 to 6.45 | |
| encode/rmqr-numeric | codeglyphx | jit | 39.60 | 8.67 | 5.90 to 11.14 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 41.28 | 24.80 | 22.60 to 28.48 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 42.61 | 25.67 | 24.05 to 27.75 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.50 | 0.12 | -0.33 to 0.55 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.24 | 0.09 | -0.02 to 0.19 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 38.83 | 22.00 | 20.17 to 24.68 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 41.11 | 57.01 | 53.47 to 59.95 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 41.87 | 56.60 | 53.20 to 60.57 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.61 | 0.06 | -0.32 to 0.56 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.30 | 0.24 | 0.14 to 0.36 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 41.17 | 6.42 | 4.10 to 8.80 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 41.52 | 6.17 | 4.27 to 7.81 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 42.93 | 25.98 | 24.25 to 27.82 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 43.52 | 26.48 | 23.84 to 28.77 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.62 | -0.01 | -0.97 to 0.40 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.20 | 0.05 | -0.04 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.16 | 0.01 | -0.07 to 0.09 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 38.90 | 4.50 | 1.99 to 6.38 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 39.33 | 4.04 | 2.20 to 6.41 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 39.80 | 9.22 | 7.53 to 11.32 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 41.21 | 25.99 | 23.93 to 28.79 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 41.30 | 26.22 | 22.86 to 28.93 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.51 | -0.02 | -0.37 to 0.36 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.19 | 0.08 | 0.01 to 0.18 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 38.68 | 21.50 | 18.65 to 24.23 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 40.57 | 57.73 | 53.86 to 60.48 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 41.73 | 57.97 | 53.20 to 62.56 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.61 | 0.24 | -0.21 to 0.82 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.43 | 0.37 | 0.26 to 0.49 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 41.05 | 6.47 | 4.26 to 9.08 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 40.61 | 6.33 | 4.81 to 8.26 | |
| encode/rmqr-byte | featherqr-jit | jit | 42.27 | 27.53 | 25.17 to 30.79 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 42.14 | 28.01 | 25.71 to 30.33 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.54 | 0.39 | 0.03 to 0.90 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.20 | 0.13 | 0.04 to 0.24 | |
| encode/rmqr-byte | zint-default | default | 1.18 | 0.04 | -0.06 to 0.15 | |
| encode/rmqr-byte | zxingcpp-net | jit | 39.52 | 4.63 | 1.52 to 7.21 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 39.24 | 4.92 | 2.45 to 7.67 | |
| encode/rmqr-byte | codeglyphx | jit | 39.28 | 13.91 | 12.14 to 15.64 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 41.45 | 27.41 | 23.95 to 30.18 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 41.46 | 27.01 | 24.76 to 28.82 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.44 | 0.03 | -0.38 to 0.45 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.27 | 0.03 | -0.07 to 0.14 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 37.79 | 26.17 | 23.73 to 28.57 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 40.48 | 60.92 | 55.67 to 63.66 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 41.97 | 60.19 | 57.70 to 63.64 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.77 | 0.24 | -0.13 to 0.77 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.94 | 0.79 | 0.63 to 0.98 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 41.22 | 7.43 | 5.09 to 9.25 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 40.80 | 7.26 | 4.80 to 9.94 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 81.16 (38.58) | 82.17 (38.69) | 3.01 (0.41) | 1.03 (0.26) | 1.36 (0.10) | 1.23 (0.06) | 43.68 (4.56) | 44.51 (4.42) | 67.37 (28.01) | 56.59 (16.63) | 61.66 (25.64) | 55.78 (15.13) | 105.98 (8.12) | 1.23 (0.02) | 0.91 (0.17) | 1.91 (0.16) | 1.74 (0.17) | 1.83 (0.06) |  |  |  |  |  |
| decode-matrix/qr-numeric | 73.25 (32.16) | 73.78 (31.96) | 3.02 (0.28) |  | 1.29 (0.06) |  |  |  | 56.41 (17.83) |  |  | 84.87 (46.76) | 107.14 (3.93) |  |  | 1.77 (0.01) |  |  | 0.85 (0.09) | 1.12 (-0.00) |  |  |  |
| decode-image/qr-numeric | 100.45 (60.60) | 100.77 (59.42) | 3.31 (0.64) |  | 1.56 (0.21) |  | 46.47 (5.90) | 47.67 (7.31) | 71.49 (33.17) |  |  | 98.48 (58.57) | 120.29 (19.22) |  |  | 2.06 (0.32) |  | 1.91 (0.08) | 3.09 (2.33) | 1.84 (0.55) | 103.77 (62.46) | 277.36 (45.64) | 3.56 (1.01) |
| encode/qr-alphanumeric | 82.75 (41.04) | 84.93 (41.86) | 2.97 (0.39) | 0.97 (0.23) | 1.35 (0.17) | 1.23 (0.07) | 43.04 (4.31) | 43.54 (4.44) | 66.03 (27.77) | 55.12 (17.02) | 59.85 (24.83) | 54.24 (16.21) | 105.71 (9.62) | 1.28 (0.11) | 1.01 (0.29) | 1.99 (0.30) | 1.81 (0.35) | 1.79 (0.11) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 71.96 (31.13) | 73.28 (32.21) | 2.99 (0.46) |  | 1.27 (0.06) |  |  |  | 55.28 (17.37) |  |  | 83.59 (46.10) | 104.23 (3.92) |  |  | 1.76 (-0.01) |  |  | 0.89 (0.13) | 1.17 (0.03) |  |  |  |
| decode-image/qr-alphanumeric | 106.20 (65.11) | 105.28 (63.92) | 3.45 (0.85) |  | 1.65 (0.19) |  | 47.27 (6.52) | 47.34 (6.73) | 73.45 (34.85) |  |  | 96.69 (57.47) | 122.61 (21.02) |  |  | 2.18 (0.38) |  | 1.94 (0.19) | 3.72 (2.92) | 2.07 (0.68) | 105.08 (63.82) | 271.90 (40.22) | 4.00 (1.39) |
| encode/qr-url | 83.05 (40.91) | 85.78 (42.28) | 3.53 (0.81) | 1.05 (0.28) | 1.41 (0.20) | 1.33 (0.15) | 44.64 (5.01) | 44.69 (5.52) | 67.16 (27.85) | 56.09 (16.49) | 61.53 (26.21) | 58.66 (19.25) | 110.45 (9.77) | 1.28 (0.06) | 1.15 (0.42) | 2.17 (0.43) | 1.95 (0.42) | 1.86 (0.16) |  |  |  |  |  |
| decode-matrix/qr-url | 73.50 (32.65) | 74.44 (33.16) | 3.00 (0.46) |  | 1.32 (0.10) |  |  |  | 61.89 (22.56) |  |  | 90.77 (53.07) | 106.11 (7.53) |  |  | 1.87 (0.08) |  |  | 0.93 (0.19) | 1.16 (0.01) |  |  |  |
| decode-image/qr-url | 107.01 (65.23) | 106.78 (65.01) | 3.25 (0.54) |  | 1.73 (0.24) |  | 47.71 (6.53) | 47.47 (7.20) | 79.00 (41.06) |  |  | 101.91 (62.51) | 122.21 (19.16) |  |  | 2.23 (0.40) |  | 2.05 (0.20) | 4.14 (3.33) | 2.20 (0.75) | 105.53 (64.50) | 275.31 (47.25) | 4.35 (1.66) |
| encode/qr-unicode | 84.14 (42.47) | 85.29 (40.89) | 3.23 (0.56) | 1.05 (0.29) | 1.46 (0.26) | 1.35 (0.19) | rejected | rejected | 68.58 (30.06) | 56.14 (17.33) | 60.64 (24.52) | 62.25 (23.27) | 109.84 (12.79) | 1.27 (0.10) | rejected | 2.34 (0.60) | 2.23 (0.68) | 1.91 (0.20) |  |  |  |  |  |
| decode-matrix/qr-unicode | 72.41 (31.96) | 73.77 (31.29) | 3.19 (0.70) |  | 1.32 (0.09) |  |  |  | 57.90 (19.87) |  |  | 81.26 (43.14) | 106.60 (7.65) |  |  | 1.81 (0.09) |  |  | 1.06 (0.31) | 1.17 (0.03) |  |  |  |
| decode-image/qr-unicode | 106.47 (65.31) | 106.72 (65.66) | 3.31 (0.43) |  | 1.75 (0.21) |  | 46.94 (6.12) | 47.34 (7.16) | 78.03 (39.76) |  |  | 93.99 (54.49) | 127.00 (25.30) |  |  | 2.33 (0.48) |  | 2.10 (0.24) | 4.43 (3.60) | 2.34 (0.83) | 103.96 (63.50) | 282.94 (49.76) | 4.81 (2.07) |
| encode/qr-wifi | 83.88 (40.85) | 84.42 (40.90) | 3.47 (0.86) | 1.01 (0.27) | 1.40 (0.19) | 1.32 (0.17) | 43.49 (4.38) | 43.52 (3.52) | 65.67 (27.60) | 55.45 (16.17) | 61.17 (25.17) | 58.82 (19.80) | 109.45 (10.96) | 1.28 (0.10) | 1.14 (0.42) | 2.07 (0.33) | 1.97 (0.42) | 1.92 (0.15) |  |  |  |  |  |
| decode-matrix/qr-wifi | 74.50 (32.39) | 74.53 (31.72) | 2.88 (0.40) |  | 1.33 (0.08) |  |  |  | 61.66 (22.45) |  |  | 80.49 (41.68) | 108.49 (7.78) |  |  | 1.86 (0.04) |  |  | 0.95 (0.21) | 1.18 (0.05) |  |  |  |
| decode-image/qr-wifi | 105.52 (64.85) | 106.10 (65.07) | 3.29 (0.78) |  | 1.74 (0.23) |  | 47.81 (6.94) | 47.98 (7.08) | 79.61 (41.22) |  |  | 92.98 (53.78) | 123.24 (23.99) |  |  | 2.12 (0.34) |  | 1.94 (0.21) | 4.08 (3.25) | 2.17 (0.74) | 105.64 (64.73) | 278.07 (51.85) | 4.23 (1.64) |
| encode/microqr-numeric | 61.64 (19.50) | 62.68 (19.90) | 2.56 (0.07) |  | 1.26 (0.07) | 1.17 (0.05) | 42.39 (3.48) | 42.58 (3.71) |  | 52.26 (13.90) |  | 46.36 (7.25) |  | 1.21 (0.02) | 0.73 (-0.00) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 63.17 (22.35) | 63.29 (22.22) | 2.68 (0.14) |  | 1.24 (0.07) |  |  |  |  |  |  | 63.23 (25.44) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 93.91 (53.52) | 93.60 (53.22) | 2.64 (0.17) |  | 1.50 (0.20) |  | 47.51 (6.69) | 47.07 (6.42) |  |  |  | 79.11 (39.39) |  |  |  |  |  |  |  |  |  | 235.44 (33.42) |  |
| encode/microqr-alphanumeric | 61.94 (19.82) | 62.57 (19.54) | 2.64 (0.04) |  | 1.24 (0.06) | 1.18 (0.04) | 43.40 (4.28) | 42.99 (4.68) |  | 52.30 (13.83) |  | 46.85 (7.21) |  | 1.18 (0.00) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 61.90 (21.30) | 64.06 (22.87) | 2.47 (0.03) |  | 1.31 (0.12) |  |  |  |  |  |  | 62.56 (25.04) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 93.73 (53.57) | 95.52 (54.20) | 2.72 (0.20) |  | 1.51 (0.24) |  | 46.43 (6.17) | 46.96 (6.43) |  |  |  | 78.13 (39.17) |  |  |  |  |  |  |  |  |  | 232.96 (38.18) |  |
| encode/microqr-byte | 62.80 (20.71) | 62.77 (19.74) | 2.57 (0.08) |  | 1.26 (0.07) | 1.18 (0.04) | 42.07 (4.19) | 42.80 (4.40) |  | 52.93 (14.47) |  | 51.95 (12.45) |  | 1.22 (0.00) | 0.75 (0.00) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 64.82 (23.76) | 64.41 (22.93) | 2.56 (0.06) |  | 1.27 (0.05) |  |  |  |  |  |  | 63.28 (24.60) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 96.69 (54.31) | 95.72 (54.32) | 2.73 (0.18) |  | 1.56 (0.24) |  | 47.12 (6.33) | 47.48 (6.73) |  |  |  | 78.74 (39.55) |  |  |  |  |  |  |  |  |  | 240.57 (38.97) |  |
| encode/rmqr-numeric | 68.37 (25.35) | 68.31 (24.65) | 2.80 (0.28) |  | 1.31 (0.07) | 1.21 (0.06) | 43.55 (3.68) | 44.35 (4.70) |  |  |  | 48.27 (8.67) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 66.08 (24.80) | 68.28 (25.67) | 2.62 (0.12) |  | 1.33 (0.09) |  |  |  |  |  |  | 60.84 (22.00) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 98.12 (57.01) | 98.47 (56.60) | 2.67 (0.06) |  | 1.55 (0.24) |  | 47.59 (6.42) | 47.69 (6.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 68.90 (25.98) | 70.00 (26.48) | 2.61 (-0.01) |  | 1.25 (0.05) | 1.17 (0.01) | 43.40 (4.50) | 43.37 (4.04) |  |  |  | 49.02 (9.22) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 67.21 (25.99) | 67.51 (26.22) | 2.49 (-0.02) |  | 1.27 (0.08) |  |  |  |  |  |  | 60.17 (21.50) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 98.30 (57.73) | 99.71 (57.97) | 2.85 (0.24) |  | 1.80 (0.37) |  | 47.52 (6.47) | 46.94 (6.33) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 69.80 (27.53) | 70.15 (28.01) | 2.93 (0.39) |  | 1.33 (0.13) | 1.22 (0.04) | 44.15 (4.63) | 44.16 (4.92) |  |  |  | 53.19 (13.91) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 68.86 (27.41) | 68.47 (27.01) | 2.47 (0.03) |  | 1.30 (0.03) |  |  |  |  |  |  | 63.97 (26.17) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 101.40 (60.92) | 102.16 (60.19) | 3.01 (0.24) |  | 2.73 (0.79) |  | 48.66 (7.43) | 48.06 (7.26) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
