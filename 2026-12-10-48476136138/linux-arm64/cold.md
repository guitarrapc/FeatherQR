5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 39.17 | 37.61 | 34.83 to 40.48 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 39.98 | 37.18 | 34.69 to 39.65 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.30 | 0.27 | -0.04 to 0.55 | |
| encode/qr-numeric | fast_qr-default | default | 0.71 | 0.26 | 0.18 to 0.32 | |
| encode/qr-numeric | zxingcpp-default | default | 1.15 | 0.12 | 0.05 to 0.21 | |
| encode/qr-numeric | zint-default | default | 1.10 | 0.09 | 0.01 to 0.20 | |
| encode/qr-numeric | zxingcpp-net | jit | 36.58 | 5.45 | 2.36 to 8.81 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 37.58 | 3.66 | 1.65 to 6.19 | |
| encode/qr-numeric | zxing-net | jit | 36.71 | 25.67 | 22.75 to 28.91 | |
| encode/qr-numeric | qrcoder | jit | 36.72 | 22.10 | 19.65 to 24.47 | |
| encode/qr-numeric | qrcodegenerator | jit | 33.61 | 23.90 | 21.49 to 25.59 | |
| encode/qr-numeric | codeglyphx | jit | 36.66 | 15.12 | 12.88 to 17.74 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.43 | 11.84 | 4.74 to 17.77 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.13 | 0.04 | -0.02 to 0.10 | |
| encode/qr-numeric | qrcode-default | default | 0.68 | 0.20 | 0.16 to 0.26 | |
| encode/qr-numeric | gozxing-default | default | 1.55 | 0.21 | 0.06 to 0.33 | |
| encode/qr-numeric | go-qrcode-default | default | 1.39 | 0.14 | -0.00 to 0.29 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 38.19 | 29.85 | 27.51 to 33.00 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 38.27 | 29.84 | 27.74 to 32.11 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.19 | 0.43 | 0.10 to 1.46 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.70 | 0.12 | 0.07 to 0.17 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.14 | 0.09 | -0.00 to 0.15 | |
| decode-matrix/qr-numeric | zxing-net | jit | 35.24 | 16.88 | 14.32 to 18.57 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 35.54 | 44.50 | 41.12 to 46.91 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.94 | 5.35 | 0.15 to 11.55 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.07 | 0.02 | -0.04 to 0.08 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.54 | 0.03 | -0.08 to 0.11 | |
| decode-image/qr-numeric | featherqr-jit | jit | 37.69 | 54.77 | 52.34 to 58.11 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 37.70 | 56.12 | 53.30 to 58.60 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.21 | 0.41 | 0.13 to 0.87 | |
| decode-image/qr-numeric | rqrr-default | default | 0.73 | 2.27 | 2.22 to 2.33 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.30 | 0.20 | 0.14 to 0.29 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 37.57 | 6.24 | 4.16 to 8.01 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 37.64 | 6.41 | 5.15 to 7.76 | |
| decode-image/qr-numeric | zxing-net | jit | 35.43 | 31.22 | 29.83 to 33.23 | |
| decode-image/qr-numeric | codeglyphx | jit | 36.10 | 53.63 | 51.25 to 56.26 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 212.02 | 43.77 | 33.19 to 53.35 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 97.77 | 14.26 | 4.42 to 22.11 | |
| decode-image/qr-numeric | quirc-default | default | 1.22 | 0.53 | 0.46 to 0.61 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.32 | 1.02 | 0.87 to 1.15 | |
| decode-image/qr-numeric | gozxing-default | default | 1.61 | 0.23 | 0.13 to 0.40 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 39.64 | 39.46 | 36.08 to 42.24 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 40.12 | 39.52 | 36.39 to 42.27 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.22 | 0.42 | -0.01 to 0.87 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.71 | 0.25 | 0.18 to 0.34 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.14 | 0.15 | 0.06 to 0.23 | |
| encode/qr-alphanumeric | zint-default | default | 1.09 | 0.11 | 0.03 to 0.17 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 36.58 | 4.11 | 1.86 to 6.43 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 37.04 | 3.84 | 2.11 to 5.99 | |
| encode/qr-alphanumeric | zxing-net | jit | 36.96 | 25.23 | 23.49 to 27.38 | |
| encode/qr-alphanumeric | qrcoder | jit | 36.00 | 23.27 | 21.22 to 25.64 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 33.99 | 23.67 | 20.93 to 25.53 | |
| encode/qr-alphanumeric | codeglyphx | jit | 36.04 | 16.41 | 14.07 to 18.60 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.60 | 11.64 | 3.96 to 17.49 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.16 | 0.01 | -0.06 to 0.10 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.68 | 0.29 | 0.22 to 0.35 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.60 | 0.28 | 0.17 to 0.37 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.40 | 0.26 | 0.17 to 0.35 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 38.64 | 29.28 | 26.72 to 31.64 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 38.54 | 30.41 | 27.53 to 32.94 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.17 | 0.41 | 0.17 to 0.81 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.68 | 0.12 | 0.06 to 0.23 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.14 | 0.09 | 0.02 to 0.15 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 36.22 | 15.87 | 13.15 to 18.75 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 35.45 | 43.60 | 41.54 to 46.90 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 91.70 | 4.67 | -0.34 to 10.88 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.05 | 0.02 | -0.03 to 0.12 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.58 | 0.02 | -0.14 to 0.17 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 38.02 | 58.70 | 55.03 to 61.77 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 39.32 | 58.14 | 54.75 to 61.45 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.36 | 0.61 | 0.30 to 1.13 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.77 | 2.81 | 2.74 to 2.91 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.39 | 0.16 | 0.06 to 0.24 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 38.25 | 6.51 | 3.65 to 9.55 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 38.23 | 6.12 | 4.15 to 8.43 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 36.31 | 33.58 | 31.69 to 35.71 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 37.17 | 54.61 | 51.98 to 57.69 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 211.01 | 47.89 | 39.34 to 59.71 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 92.31 | 17.99 | 9.23 to 26.04 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.29 | 0.67 | 0.56 to 0.75 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.39 | 1.25 | 1.13 to 1.41 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.58 | 0.35 | 0.15 to 0.48 | |
| encode/qr-url | featherqr-jit | jit | 40.93 | 39.88 | 37.40 to 42.86 | |
| encode/qr-url | featherqr-jit-noavx | jit | 41.21 | 39.05 | 36.30 to 42.05 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.25 | 0.96 | 0.33 to 1.51 | |
| encode/qr-url | fast_qr-default | default | 0.70 | 0.27 | 0.21 to 0.34 | |
| encode/qr-url | zxingcpp-default | default | 1.13 | 0.20 | 0.10 to 0.27 | |
| encode/qr-url | zint-default | default | 1.11 | 0.15 | 0.05 to 0.22 | |
| encode/qr-url | zxingcpp-net | jit | 36.93 | 4.42 | 2.56 to 7.11 | |
| encode/qr-url | zxingcpp-net-own | jit | 36.12 | 4.93 | 2.43 to 6.50 | |
| encode/qr-url | zxing-net | jit | 36.24 | 25.72 | 23.12 to 27.55 | |
| encode/qr-url | qrcoder | jit | 36.92 | 22.31 | 19.73 to 24.31 | |
| encode/qr-url | qrcodegenerator | jit | 33.90 | 23.81 | 21.05 to 25.88 | |
| encode/qr-url | codeglyphx | jit | 36.94 | 17.85 | 16.40 to 19.91 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.12 | 12.23 | 8.37 to 16.73 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.14 | 0.13 | 0.00 to 0.22 | |
| encode/qr-url | qrcode-default | default | 0.70 | 0.40 | 0.33 to 0.46 | |
| encode/qr-url | gozxing-default | default | 1.60 | 0.41 | 0.29 to 0.50 | |
| encode/qr-url | go-qrcode-default | default | 1.44 | 0.41 | 0.29 to 0.49 | |
| decode-matrix/qr-url | featherqr-jit | jit | 38.69 | 30.64 | 28.18 to 32.47 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 38.94 | 30.53 | 28.05 to 33.48 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.37 | 0.42 | 0.01 to 0.98 | |
| decode-matrix/qr-url | rqrr-default | default | 0.69 | 0.22 | 0.16 to 0.28 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.15 | 0.13 | 0.05 to 0.22 | |
| decode-matrix/qr-url | zxing-net | jit | 36.17 | 22.63 | 19.56 to 25.01 | |
| decode-matrix/qr-url | codeglyphx | jit | 36.07 | 50.10 | 46.55 to 53.59 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 92.04 | 7.00 | 1.52 to 14.70 | |
| decode-matrix/qr-url | quirc-default | default | 1.12 | 0.02 | -0.08 to 0.11 | |
| decode-matrix/qr-url | gozxing-default | default | 1.61 | 0.04 | -0.10 to 0.14 | |
| decode-image/qr-url | featherqr-jit | jit | 37.15 | 60.27 | 55.93 to 62.31 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 39.10 | 58.09 | 55.38 to 61.98 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.30 | 0.53 | 0.12 to 1.18 | |
| decode-image/qr-url | rqrr-default | default | 0.78 | 3.19 | 3.10 to 3.27 | |
| decode-image/qr-url | zxingcpp-default | default | 1.44 | 0.18 | 0.08 to 0.28 | |
| decode-image/qr-url | zxingcpp-net | jit | 38.23 | 7.12 | 5.03 to 8.96 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 38.40 | 6.36 | 4.33 to 9.06 | |
| decode-image/qr-url | zxing-net | jit | 36.11 | 39.37 | 36.66 to 41.30 | |
| decode-image/qr-url | codeglyphx | jit | 36.18 | 61.25 | 57.69 to 64.65 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 211.50 | 47.25 | 37.61 to 64.08 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 92.85 | 19.15 | 13.84 to 26.34 | |
| decode-image/qr-url | quirc-default | default | 1.37 | 0.73 | 0.65 to 0.80 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.41 | 1.49 | 1.34 to 1.63 | |
| decode-image/qr-url | gozxing-default | default | 1.59 | 0.39 | 0.26 to 0.48 | |
| encode/qr-unicode | featherqr-jit | jit | 39.43 | 39.48 | 36.18 to 42.92 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 40.13 | 39.25 | 36.36 to 42.51 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.26 | 0.52 | 0.09 to 0.93 | |
| encode/qr-unicode | fast_qr-default | default | 0.70 | 0.32 | 0.27 to 0.39 | |
| encode/qr-unicode | zxingcpp-default | default | 1.15 | 0.26 | 0.19 to 0.36 | |
| encode/qr-unicode | zint-default | default | 1.09 | 0.20 | 0.14 to 0.28 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 34.80 | 28.66 | 26.37 to 30.70 | |
| encode/qr-unicode | qrcoder | jit | 35.73 | 23.54 | 20.65 to 25.86 | |
| encode/qr-unicode | qrcodegenerator | jit | 33.80 | 22.92 | 21.51 to 25.34 | |
| encode/qr-unicode | codeglyphx | jit | 36.24 | 22.47 | 19.63 to 24.65 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.39 | 25.72 | 18.20 to 31.54 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.13 | 0.11 | 0.02 to 0.19 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.57 | 0.54 | 0.40 to 0.64 | |
| encode/qr-unicode | go-qrcode-default | default | 1.41 | 0.61 | 0.49 to 0.73 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 38.09 | 30.85 | 28.35 to 33.51 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 38.25 | 31.28 | 28.72 to 33.76 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.25 | 0.42 | -0.27 to 0.79 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.69 | 0.30 | 0.22 to 0.36 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.17 | 0.06 | -0.04 to 0.14 | |
| decode-matrix/qr-unicode | zxing-net | jit | 36.46 | 17.94 | 15.96 to 21.10 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 36.52 | 41.14 | 39.11 to 44.29 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 93.78 | 19.05 | 13.31 to 24.00 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.10 | 0.02 | -0.08 to 0.13 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.66 | 0.01 | -0.15 to 0.16 | |
| decode-image/qr-unicode | featherqr-jit | jit | 37.94 | 59.75 | 56.84 to 62.23 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 38.65 | 58.96 | 56.41 to 62.78 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.36 | 0.53 | 0.23 to 1.15 | |
| decode-image/qr-unicode | rqrr-default | default | 0.79 | 3.57 | 3.50 to 3.63 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.48 | 0.22 | 0.09 to 0.30 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 38.32 | 6.27 | 4.32 to 8.51 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 37.92 | 6.68 | 5.04 to 8.20 | |
| decode-image/qr-unicode | zxing-net | jit | 35.95 | 37.75 | 35.89 to 39.56 | |
| decode-image/qr-unicode | codeglyphx | jit | 36.58 | 52.90 | 50.11 to 55.03 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 212.87 | 52.68 | 43.55 to 63.07 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 92.95 | 30.92 | 25.43 to 36.96 | |
| decode-image/qr-unicode | quirc-default | default | 1.40 | 0.82 | 0.71 to 0.93 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.47 | 1.78 | 1.65 to 1.90 | |
| decode-image/qr-unicode | gozxing-default | default | 1.59 | 0.51 | 0.41 to 0.61 | |
| encode/qr-wifi | featherqr-jit | jit | 39.68 | 39.28 | 36.41 to 42.56 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 40.13 | 38.40 | 36.17 to 41.60 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.22 | 0.58 | 0.23 to 1.21 | |
| encode/qr-wifi | fast_qr-default | default | 0.71 | 0.28 | 0.21 to 0.35 | |
| encode/qr-wifi | zxingcpp-default | default | 1.15 | 0.20 | 0.10 to 0.32 | |
| encode/qr-wifi | zint-default | default | 1.08 | 0.15 | 0.05 to 0.22 | |
| encode/qr-wifi | zxingcpp-net | jit | 36.62 | 4.10 | 2.16 to 6.45 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 36.35 | 4.08 | 2.65 to 6.32 | |
| encode/qr-wifi | zxing-net | jit | 35.45 | 27.21 | 24.76 to 29.42 | |
| encode/qr-wifi | qrcoder | jit | 35.77 | 23.06 | 20.47 to 25.23 | |
| encode/qr-wifi | qrcodegenerator | jit | 32.70 | 24.61 | 21.84 to 26.26 | |
| encode/qr-wifi | codeglyphx | jit | 36.49 | 18.41 | 17.10 to 20.03 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.98 | 11.39 | 4.52 to 17.26 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.10 | 0.11 | 0.05 to 0.17 | |
| encode/qr-wifi | qrcode-default | default | 0.68 | 0.39 | 0.34 to 0.44 | |
| encode/qr-wifi | gozxing-default | default | 1.54 | 0.38 | 0.30 to 0.48 | |
| encode/qr-wifi | go-qrcode-default | default | 1.36 | 0.40 | 0.28 to 0.55 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 37.92 | 30.48 | 28.06 to 32.40 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 38.59 | 30.90 | 28.95 to 32.82 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.19 | 0.47 | 0.09 to 1.11 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.70 | 0.20 | 0.13 to 0.23 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.14 | 0.08 | -0.01 to 0.17 | |
| decode-matrix/qr-wifi | zxing-net | jit | 35.99 | 22.14 | 19.76 to 25.10 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 34.96 | 40.19 | 37.82 to 43.20 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.31 | 7.04 | 1.98 to 11.27 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.07 | 0.02 | -0.05 to 0.08 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.58 | 0.06 | -0.09 to 0.19 | |
| decode-image/qr-wifi | featherqr-jit | jit | 37.98 | 57.99 | 55.15 to 61.56 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 38.66 | 58.66 | 55.97 to 61.53 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.24 | 0.78 | 0.29 to 1.42 | |
| decode-image/qr-wifi | rqrr-default | default | 0.77 | 3.15 | 3.07 to 3.26 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.44 | 0.20 | 0.09 to 0.28 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 38.67 | 5.54 | 2.85 to 7.29 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 38.36 | 6.44 | 4.26 to 9.09 | |
| decode-image/qr-wifi | zxing-net | jit | 35.36 | 40.03 | 37.96 to 43.31 | |
| decode-image/qr-wifi | codeglyphx | jit | 36.67 | 50.09 | 46.91 to 53.66 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 213.04 | 50.49 | 40.22 to 60.56 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 93.58 | 18.77 | 12.56 to 26.42 | |
| decode-image/qr-wifi | quirc-default | default | 1.36 | 0.75 | 0.67 to 0.82 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.44 | 1.50 | 1.29 to 1.68 | |
| decode-image/qr-wifi | gozxing-default | default | 1.62 | 0.38 | 0.20 to 0.49 | |
| encode/microqr-numeric | featherqr-jit | jit | 40.23 | 18.44 | 16.16 to 21.18 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 40.00 | 17.95 | 14.90 to 20.77 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.16 | 0.06 | -0.11 to 0.29 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.11 | 0.05 | -0.05 to 0.12 | |
| encode/microqr-numeric | zint-default | default | 1.11 | 0.03 | -0.07 to 0.10 | |
| encode/microqr-numeric | zxingcpp-net | jit | 36.30 | 2.72 | -0.79 to 4.91 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 35.70 | 3.85 | 2.16 to 5.97 | |
| encode/microqr-numeric | qrcoder | jit | 35.33 | 22.38 | 20.54 to 24.40 | |
| encode/microqr-numeric | codeglyphx | jit | 36.34 | 7.88 | 5.79 to 9.18 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.16 | -0.02 | -0.07 to 0.08 | |
| encode/microqr-numeric | qrcode-default | default | 0.69 | 0.01 | -0.06 to 0.06 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 38.09 | 22.13 | 18.79 to 24.40 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 38.51 | 22.25 | 18.89 to 24.21 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.23 | 0.08 | -0.14 to 0.39 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.14 | 0.10 | -0.00 to 0.15 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 35.99 | 24.16 | 21.68 to 26.93 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 38.08 | 47.02 | 44.10 to 49.51 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 38.89 | 46.71 | 44.54 to 50.06 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.27 | 0.12 | -0.17 to 0.43 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.25 | 0.22 | 0.10 to 0.31 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 37.21 | 7.32 | 5.05 to 9.21 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 37.48 | 6.17 | 4.25 to 8.14 | |
| decode-image/microqr-numeric | codeglyphx | jit | 36.52 | 36.82 | 33.30 to 39.11 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 183.20 | 33.63 | 24.31 to 41.69 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 40.02 | 18.40 | 16.70 to 21.07 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 40.32 | 18.93 | 16.70 to 21.50 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.19 | 0.07 | -0.17 to 0.27 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.16 | 0.06 | 0.00 to 0.14 | |
| encode/microqr-alphanumeric | zint-default | default | 1.09 | 0.03 | -0.04 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 36.27 | 4.27 | 2.33 to 6.11 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 35.58 | 4.31 | 2.61 to 5.92 | |
| encode/microqr-alphanumeric | qrcoder | jit | 35.91 | 22.64 | 20.52 to 25.07 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 37.53 | 7.05 | 5.08 to 9.84 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.14 | 0.04 | -0.04 to 0.13 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 38.35 | 21.77 | 19.51 to 23.31 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 39.38 | 20.90 | 18.66 to 23.77 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.27 | 0.05 | -0.29 to 0.30 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.14 | 0.10 | 0.01 to 0.15 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 36.36 | 23.36 | 21.65 to 25.91 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 37.72 | 48.04 | 45.03 to 51.10 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 38.58 | 46.94 | 43.82 to 49.51 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.30 | 0.21 | -0.10 to 0.53 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.25 | 0.23 | 0.15 to 0.31 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 38.53 | 6.09 | 4.33 to 8.15 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 38.01 | 5.96 | 3.84 to 8.40 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 36.97 | 36.45 | 33.95 to 39.17 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 186.16 | 32.55 | 24.41 to 40.96 | |
| encode/microqr-byte | featherqr-jit | jit | 39.96 | 19.08 | 17.34 to 21.13 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 41.06 | 17.69 | 15.42 to 20.60 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.20 | 0.11 | -0.08 to 0.32 | |
| encode/microqr-byte | zxingcpp-default | default | 1.14 | 0.06 | -0.04 to 0.14 | |
| encode/microqr-byte | zint-default | default | 1.09 | 0.06 | -0.01 to 0.13 | |
| encode/microqr-byte | zxingcpp-net | jit | 35.62 | 4.44 | 2.77 to 6.33 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 36.56 | 3.84 | 2.50 to 5.59 | |
| encode/microqr-byte | qrcoder | jit | 36.49 | 23.24 | 21.09 to 24.99 | |
| encode/microqr-byte | codeglyphx | jit | 37.87 | 10.00 | 8.33 to 12.65 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.15 | 0.04 | -0.07 to 0.12 | |
| encode/microqr-byte | qrcode-default | default | 0.70 | 0.01 | -0.04 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 38.91 | 21.55 | 19.00 to 24.13 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 38.88 | 22.06 | 20.12 to 24.12 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.23 | 0.12 | -0.07 to 0.32 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.18 | 0.07 | 0.01 to 0.17 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 35.87 | 23.87 | 22.01 to 25.49 | |
| decode-image/microqr-byte | featherqr-jit | jit | 37.07 | 46.58 | 44.05 to 49.51 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 38.04 | 45.83 | 43.01 to 49.53 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.25 | 0.06 | -0.45 to 0.38 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.25 | 0.24 | 0.19 to 0.30 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 37.17 | 7.01 | 5.26 to 9.80 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 38.06 | 5.50 | 3.52 to 7.86 | |
| decode-image/microqr-byte | codeglyphx | jit | 36.73 | 37.10 | 35.80 to 39.77 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 181.86 | 36.68 | 29.29 to 45.25 | |
| encode/rmqr-numeric | featherqr-jit | jit | 39.28 | 23.84 | 21.67 to 26.65 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 39.87 | 23.49 | 20.66 to 25.13 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.20 | 0.03 | -0.43 to 0.29 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.13 | 0.03 | -0.04 to 0.12 | |
| encode/rmqr-numeric | zint-default | default | 1.10 | 0.03 | -0.05 to 0.11 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 34.93 | 4.81 | 2.48 to 6.50 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 35.58 | 4.44 | 2.70 to 5.94 | |
| encode/rmqr-numeric | codeglyphx | jit | 35.60 | 8.39 | 6.56 to 10.20 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 37.16 | 25.41 | 22.86 to 27.92 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 37.72 | 24.74 | 22.39 to 26.91 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.12 | 0.09 | -0.37 to 0.43 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.12 | 0.09 | -0.00 to 0.18 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 34.21 | 21.19 | 18.67 to 23.64 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 37.79 | 50.67 | 47.94 to 52.62 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 38.14 | 50.50 | 47.11 to 53.15 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.18 | 0.10 | -0.18 to 0.39 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.26 | 0.21 | 0.14 to 0.32 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 37.51 | 6.64 | 4.74 to 8.72 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 38.76 | 4.66 | 1.27 to 7.41 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 39.13 | 25.20 | 22.24 to 28.01 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 39.66 | 24.49 | 21.59 to 26.92 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.11 | 0.17 | -0.33 to 0.40 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.15 | 0.04 | -0.02 to 0.11 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.07 | 0.04 | -0.04 to 0.13 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 35.25 | 4.86 | 3.26 to 6.44 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 35.65 | 4.13 | 2.17 to 6.15 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 36.19 | 8.67 | 6.20 to 11.10 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 37.72 | 25.14 | 23.27 to 27.68 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 38.27 | 25.50 | 23.05 to 27.65 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.12 | 0.04 | -0.17 to 0.23 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.15 | 0.08 | -0.00 to 0.16 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 34.76 | 21.17 | 18.88 to 23.05 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 37.31 | 52.76 | 49.91 to 55.84 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 38.24 | 51.81 | 49.83 to 54.64 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.17 | 0.12 | -0.10 to 0.27 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.35 | 0.34 | 0.29 to 0.41 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 37.86 | 6.41 | 4.00 to 8.10 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 37.53 | 6.51 | 4.76 to 8.41 | |
| encode/rmqr-byte | featherqr-jit | jit | 39.33 | 26.43 | 24.20 to 29.57 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 40.42 | 26.27 | 24.65 to 28.65 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.17 | 0.20 | -0.09 to 0.50 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.15 | 0.11 | 0.03 to 0.18 | |
| encode/rmqr-byte | zint-default | default | 1.11 | 0.06 | 0.00 to 0.16 | |
| encode/rmqr-byte | zxingcpp-net | jit | 36.40 | 4.20 | 2.50 to 5.68 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 36.55 | 4.39 | 1.96 to 5.94 | |
| encode/rmqr-byte | codeglyphx | jit | 36.96 | 13.15 | 10.70 to 15.12 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 38.08 | 27.67 | 24.85 to 30.02 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 37.90 | 28.34 | 25.17 to 30.46 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.12 | 0.19 | -0.01 to 0.37 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.17 | 0.09 | 0.04 to 0.16 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 35.20 | 24.48 | 22.05 to 27.27 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 37.78 | 54.50 | 51.07 to 57.07 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 38.60 | 54.33 | 51.55 to 57.18 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.43 | 0.61 | -0.41 to 1.41 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.82 | 0.73 | 0.63 to 0.82 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 37.60 | 7.00 | 5.13 to 8.93 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 38.00 | 6.71 | 5.30 to 9.03 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 76.78 (37.61) | 77.16 (37.18) | 2.57 (0.27) | 0.96 (0.26) | 1.27 (0.12) | 1.19 (0.09) | 42.03 (5.45) | 41.24 (3.66) | 62.38 (25.67) | 58.82 (22.10) | 57.50 (23.90) | 51.78 (15.12) | 100.27 (11.84) | 1.17 (0.04) | 0.89 (0.20) | 1.76 (0.21) | 1.53 (0.14) |  |  |  |  |
| decode-matrix/qr-numeric | 68.04 (29.85) | 68.11 (29.84) | 2.62 (0.43) |  | 1.23 (0.09) |  |  |  | 52.11 (16.88) |  |  | 80.04 (44.50) | 96.29 (5.35) |  |  | 1.57 (0.03) |  | 0.82 (0.12) | 1.08 (0.02) |  |  |
| decode-image/qr-numeric | 92.46 (54.77) | 93.82 (56.12) | 2.62 (0.41) |  | 1.50 (0.20) |  | 43.81 (6.24) | 44.05 (6.41) | 66.65 (31.22) |  |  | 89.73 (53.63) | 112.03 (14.26) |  |  | 1.85 (0.23) |  | 3.00 (2.27) | 1.76 (0.53) | 255.79 (43.77) | 3.34 (1.02) |
| encode/qr-alphanumeric | 79.10 (39.46) | 79.64 (39.52) | 2.64 (0.42) | 0.96 (0.25) | 1.29 (0.15) | 1.20 (0.11) | 40.68 (4.11) | 40.88 (3.84) | 62.19 (25.23) | 59.27 (23.27) | 57.65 (23.67) | 52.45 (16.41) | 100.24 (11.64) | 1.17 (0.01) | 0.97 (0.29) | 1.89 (0.28) | 1.67 (0.26) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 67.92 (29.28) | 68.94 (30.41) | 2.59 (0.41) |  | 1.23 (0.09) |  |  |  | 52.09 (15.87) |  |  | 79.04 (43.60) | 96.37 (4.67) |  |  | 1.60 (0.02) |  | 0.80 (0.12) | 1.07 (0.02) |  |  |
| decode-image/qr-alphanumeric | 96.71 (58.70) | 97.46 (58.14) | 2.97 (0.61) |  | 1.55 (0.16) |  | 44.76 (6.51) | 44.35 (6.12) | 69.88 (33.58) |  |  | 91.78 (54.61) | 110.31 (17.99) |  |  | 1.93 (0.35) |  | 3.58 (2.81) | 1.96 (0.67) | 258.90 (47.89) | 3.64 (1.25) |
| encode/qr-url | 80.81 (39.88) | 80.26 (39.05) | 3.20 (0.96) | 0.96 (0.27) | 1.34 (0.20) | 1.25 (0.15) | 41.34 (4.42) | 41.04 (4.93) | 61.95 (25.72) | 59.23 (22.31) | 57.72 (23.81) | 54.79 (17.85) | 102.35 (12.23) | 1.27 (0.13) | 1.10 (0.40) | 2.01 (0.41) | 1.85 (0.41) |  |  |  |  |
| decode-matrix/qr-url | 69.33 (30.64) | 69.47 (30.53) | 2.79 (0.42) |  | 1.28 (0.13) |  |  |  | 58.81 (22.63) |  |  | 86.17 (50.10) | 99.03 (7.00) |  |  | 1.65 (0.04) |  | 0.91 (0.22) | 1.13 (0.02) |  |  |
| decode-image/qr-url | 97.42 (60.27) | 97.20 (58.09) | 2.82 (0.53) |  | 1.62 (0.18) |  | 45.35 (7.12) | 44.76 (6.36) | 75.48 (39.37) |  |  | 97.43 (61.25) | 112.01 (19.15) |  |  | 1.97 (0.39) |  | 3.96 (3.19) | 2.10 (0.73) | 258.75 (47.25) | 3.90 (1.49) |
| encode/qr-unicode | 78.91 (39.48) | 79.38 (39.25) | 2.77 (0.52) | 1.03 (0.32) | 1.41 (0.26) | 1.29 (0.20) | rejected | rejected | 63.47 (28.66) | 59.27 (23.54) | 56.72 (22.92) | 58.72 (22.47) | 115.11 (25.72) | 1.24 (0.11) | rejected | 2.11 (0.54) | 2.02 (0.61) |  |  |  |  |
| decode-matrix/qr-unicode | 68.94 (30.85) | 69.53 (31.28) | 2.67 (0.42) |  | 1.23 (0.06) |  |  |  | 54.40 (17.94) |  |  | 77.66 (41.14) | 112.83 (19.05) |  |  | 1.67 (0.01) |  | 0.99 (0.30) | 1.12 (0.02) |  |  |
| decode-image/qr-unicode | 97.68 (59.75) | 97.61 (58.96) | 2.88 (0.53) |  | 1.70 (0.22) |  | 44.59 (6.27) | 44.60 (6.68) | 73.70 (37.75) |  |  | 89.48 (52.90) | 123.86 (30.92) |  |  | 2.10 (0.51) |  | 4.36 (3.57) | 2.22 (0.82) | 265.55 (52.68) | 4.25 (1.78) |
| encode/qr-wifi | 78.96 (39.28) | 78.53 (38.40) | 2.81 (0.58) | 1.00 (0.28) | 1.35 (0.20) | 1.23 (0.15) | 40.72 (4.10) | 40.43 (4.08) | 62.66 (27.21) | 58.82 (23.06) | 57.31 (24.61) | 54.89 (18.41) | 100.38 (11.39) | 1.21 (0.11) | 1.07 (0.39) | 1.92 (0.38) | 1.76 (0.40) |  |  |  |  |
| decode-matrix/qr-wifi | 68.39 (30.48) | 69.49 (30.90) | 2.66 (0.47) |  | 1.22 (0.08) |  |  |  | 58.13 (22.14) |  |  | 75.15 (40.19) | 97.35 (7.04) |  |  | 1.63 (0.06) |  | 0.89 (0.20) | 1.10 (0.02) |  |  |
| decode-image/qr-wifi | 95.98 (57.99) | 97.32 (58.66) | 3.02 (0.78) |  | 1.63 (0.20) |  | 44.21 (5.54) | 44.80 (6.44) | 75.39 (40.03) |  |  | 86.76 (50.09) | 112.35 (18.77) |  |  | 2.01 (0.38) |  | 3.92 (3.15) | 2.11 (0.75) | 263.52 (50.49) | 3.94 (1.50) |
| encode/microqr-numeric | 58.67 (18.44) | 57.96 (17.95) | 2.22 (0.06) |  | 1.16 (0.05) | 1.13 (0.03) | 39.02 (2.72) | 39.55 (3.85) |  | 57.70 (22.38) |  | 44.23 (7.88) |  | 1.15 (-0.02) | 0.70 (0.01) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 60.21 (22.13) | 60.76 (22.25) | 2.32 (0.08) |  | 1.23 (0.10) |  |  |  |  |  |  | 60.15 (24.16) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 85.10 (47.02) | 85.60 (46.71) | 2.40 (0.12) |  | 1.47 (0.22) |  | 44.52 (7.32) | 43.65 (6.17) |  |  |  | 73.34 (36.82) |  |  |  |  |  |  |  | 216.83 (33.63) |  |
| encode/microqr-alphanumeric | 58.42 (18.40) | 59.25 (18.93) | 2.26 (0.07) |  | 1.22 (0.06) | 1.12 (0.03) | 40.54 (4.27) | 39.90 (4.31) |  | 58.55 (22.64) |  | 44.58 (7.05) |  | 1.17 (0.04) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 60.12 (21.77) | 60.28 (20.90) | 2.32 (0.05) |  | 1.24 (0.10) |  |  |  |  |  |  | 59.73 (23.36) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 85.76 (48.04) | 85.52 (46.94) | 2.50 (0.21) |  | 1.48 (0.23) |  | 44.62 (6.09) | 43.97 (5.96) |  |  |  | 73.42 (36.45) |  |  |  |  |  |  |  | 218.71 (32.55) |  |
| encode/microqr-byte | 59.04 (19.08) | 58.75 (17.69) | 2.31 (0.11) |  | 1.21 (0.06) | 1.15 (0.06) | 40.06 (4.44) | 40.40 (3.84) |  | 59.74 (23.24) |  | 47.87 (10.00) |  | 1.18 (0.04) | 0.70 (0.01) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 60.46 (21.55) | 60.94 (22.06) | 2.35 (0.12) |  | 1.25 (0.07) |  |  |  |  |  |  | 59.73 (23.87) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 83.66 (46.58) | 83.86 (45.83) | 2.31 (0.06) |  | 1.49 (0.24) |  | 44.17 (7.01) | 43.57 (5.50) |  |  |  | 73.83 (37.10) |  |  |  |  |  |  |  | 218.54 (36.68) |  |
| encode/rmqr-numeric | 63.12 (23.84) | 63.36 (23.49) | 2.23 (0.03) |  | 1.16 (0.03) | 1.13 (0.03) | 39.75 (4.81) | 40.02 (4.44) |  |  |  | 43.98 (8.39) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 62.57 (25.41) | 62.46 (24.74) | 2.21 (0.09) |  | 1.21 (0.09) |  |  |  |  |  |  | 55.40 (21.19) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 88.46 (50.67) | 88.65 (50.50) | 2.28 (0.10) |  | 1.47 (0.21) |  | 44.15 (6.64) | 43.42 (4.66) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 64.34 (25.20) | 64.15 (24.49) | 2.28 (0.17) |  | 1.19 (0.04) | 1.11 (0.04) | 40.11 (4.86) | 39.79 (4.13) |  |  |  | 44.86 (8.67) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 62.86 (25.14) | 63.77 (25.50) | 2.17 (0.04) |  | 1.23 (0.08) |  |  |  |  |  |  | 55.93 (21.17) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 90.08 (52.76) | 90.04 (51.81) | 2.30 (0.12) |  | 1.70 (0.34) |  | 44.27 (6.41) | 44.04 (6.51) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 65.76 (26.43) | 66.69 (26.27) | 2.37 (0.20) |  | 1.26 (0.11) | 1.17 (0.06) | 40.60 (4.20) | 40.94 (4.39) |  |  |  | 50.11 (13.15) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 65.75 (27.67) | 66.24 (28.34) | 2.31 (0.19) |  | 1.26 (0.09) |  |  |  |  |  |  | 59.68 (24.48) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 92.28 (54.50) | 92.93 (54.33) | 3.04 (0.61) |  | 2.55 (0.73) |  | 44.60 (7.00) | 44.71 (6.71) |  |  |  |  |  |  |  |  |  |  |  |  |  |
