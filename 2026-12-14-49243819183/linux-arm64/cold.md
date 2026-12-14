5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 37.57 | 35.77 | 34.00 to 37.74 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 37.93 | 35.97 | 33.74 to 38.00 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.09 | 0.32 | 0.09 to 0.49 | |
| encode/qr-numeric | fast_qr-default | default | 0.65 | 0.22 | 0.18 to 0.28 | |
| encode/qr-numeric | zxingcpp-default | default | 1.08 | 0.10 | 0.06 to 0.19 | |
| encode/qr-numeric | zint-default | default | 1.01 | 0.12 | 0.04 to 0.16 | |
| encode/qr-numeric | zxingcpp-net | jit | 34.17 | 4.39 | 2.81 to 6.02 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 34.62 | 4.05 | 2.59 to 5.57 | |
| encode/qr-numeric | zxing-net | jit | 33.56 | 25.01 | 23.34 to 26.47 | |
| encode/qr-numeric | qrcoder | jit | 34.04 | 21.69 | 19.87 to 22.95 | |
| encode/qr-numeric | qrcodegenerator | jit | 31.62 | 22.21 | 20.10 to 24.18 | |
| encode/qr-numeric | codeglyphx | jit | 34.38 | 14.82 | 13.15 to 17.09 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.39 | 9.20 | 2.03 to 14.48 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.09 | 0.05 | -0.01 to 0.12 | |
| encode/qr-numeric | qrcode-default | default | 0.65 | 0.20 | 0.15 to 0.24 | |
| encode/qr-numeric | gozxing-default | default | 1.46 | 0.20 | 0.11 to 0.28 | |
| encode/qr-numeric | go-qrcode-default | default | 1.28 | 0.17 | 0.11 to 0.25 | |
| encode/qr-numeric | go-qr-default | default | 1.49 | 0.11 | 0.02 to 0.23 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 36.22 | 28.12 | 26.51 to 30.37 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 36.62 | 28.76 | 27.61 to 30.44 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.04 | 0.33 | 0.09 to 0.56 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.65 | 0.10 | 0.04 to 0.14 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.08 | 0.07 | 0.01 to 0.14 | |
| decode-matrix/qr-numeric | zxing-net | jit | 33.84 | 15.26 | 13.50 to 17.22 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 33.95 | 42.53 | 40.12 to 44.56 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.68 | 6.66 | 0.74 to 12.84 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.04 | 0.02 | -0.05 to 0.06 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.48 | 0.02 | -0.07 to 0.08 | |
| decode-image/qr-numeric | featherqr-jit | jit | 36.07 | 54.10 | 52.39 to 56.08 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 36.56 | 54.69 | 52.92 to 56.34 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.10 | 0.38 | -0.08 to 1.25 | |
| decode-image/qr-numeric | rqrr-default | default | 0.70 | 2.25 | 2.21 to 2.30 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.25 | 0.20 | 0.14 to 0.27 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 35.73 | 5.97 | 4.70 to 7.99 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 36.02 | 5.86 | 4.76 to 7.54 | |
| decode-image/qr-numeric | zxing-net | jit | 33.81 | 30.75 | 29.43 to 32.24 | |
| decode-image/qr-numeric | codeglyphx | jit | 34.90 | 52.27 | 50.71 to 54.53 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.80 | 40.37 | 31.80 to 48.26 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.61 | 16.30 | 10.01 to 20.51 | |
| decode-image/qr-numeric | quirc-default | default | 1.21 | 0.53 | 0.48 to 0.58 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.20 | 1.01 | 0.92 to 1.11 | |
| decode-image/qr-numeric | gozxing-default | default | 1.50 | 0.24 | 0.17 to 0.33 | |
| decode-image/qr-numeric | go-qr-default | default | 1.52 | 0.13 | 0.07 to 0.19 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 37.99 | 38.04 | 36.42 to 40.34 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 38.26 | 37.67 | 36.16 to 39.49 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.09 | 0.39 | -0.16 to 0.84 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.65 | 0.26 | 0.19 to 0.33 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.09 | 0.12 | 0.02 to 0.18 | |
| encode/qr-alphanumeric | zint-default | default | 1.05 | 0.13 | 0.02 to 0.24 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 34.18 | 4.53 | 2.89 to 5.58 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 34.67 | 3.81 | 2.22 to 5.02 | |
| encode/qr-alphanumeric | zxing-net | jit | 34.09 | 25.49 | 23.54 to 27.69 | |
| encode/qr-alphanumeric | qrcoder | jit | 34.02 | 22.35 | 20.93 to 24.31 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 31.21 | 23.49 | 21.92 to 24.87 | |
| encode/qr-alphanumeric | codeglyphx | jit | 34.23 | 15.57 | 14.33 to 16.82 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.48 | 9.52 | 3.43 to 15.24 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.07 | 0.01 to 0.13 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.64 | 0.29 | 0.26 to 0.34 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.49 | 0.24 | 0.15 to 0.32 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.30 | 0.25 | 0.16 to 0.33 | |
| encode/qr-alphanumeric | go-qr-default | default | 1.48 | 0.14 | 0.06 to 0.27 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 35.93 | 28.45 | 26.61 to 30.38 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 36.52 | 28.65 | 26.66 to 30.22 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.32 | 0.15 to 0.50 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.65 | 0.13 | 0.08 to 0.18 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.10 | 0.08 | 0.03 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 33.76 | 15.54 | 14.19 to 16.88 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 33.04 | 42.87 | 41.14 to 44.35 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.20 | 5.57 | -1.37 to 11.43 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.01 | -0.00 | -0.05 to 0.06 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.48 | 0.00 | -0.10 to 0.10 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 35.95 | 57.84 | 56.10 to 59.55 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 36.22 | 58.04 | 56.09 to 59.45 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.15 | 0.39 | -0.01 to 0.74 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.72 | 2.77 | 2.72 to 2.81 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.31 | 0.16 | 0.10 to 0.23 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 35.37 | 6.14 | 4.58 to 7.58 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 35.70 | 5.82 | 4.35 to 7.50 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 33.70 | 32.42 | 31.10 to 33.79 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 33.88 | 53.04 | 51.29 to 54.66 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 200.16 | 44.85 | 39.93 to 52.05 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.94 | 16.72 | 8.94 to 22.31 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.26 | 0.68 | 0.59 to 0.74 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.20 | 1.12 to 1.31 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.50 | 0.32 | 0.22 to 0.41 | |
| decode-image/qr-alphanumeric | go-qr-default | default | 1.52 | 0.14 | 0.05 to 0.22 | |
| encode/qr-url | featherqr-jit | jit | 37.64 | 37.97 | 36.36 to 40.16 | |
| encode/qr-url | featherqr-jit-noavx | jit | 37.75 | 37.87 | 36.21 to 40.20 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.08 | 0.68 | 0.30 to 1.13 | |
| encode/qr-url | fast_qr-default | default | 0.66 | 0.25 | 0.20 to 0.31 | |
| encode/qr-url | zxingcpp-default | default | 1.07 | 0.20 | 0.15 to 0.28 | |
| encode/qr-url | zint-default | default | 1.05 | 0.14 | 0.11 to 0.18 | |
| encode/qr-url | zxingcpp-net | jit | 34.37 | 3.97 | 2.73 to 5.62 | |
| encode/qr-url | zxingcpp-net-own | jit | 33.94 | 4.63 | 3.27 to 5.88 | |
| encode/qr-url | zxing-net | jit | 33.66 | 26.26 | 24.51 to 27.58 | |
| encode/qr-url | qrcoder | jit | 34.06 | 22.44 | 21.00 to 23.92 | |
| encode/qr-url | qrcodegenerator | jit | 31.65 | 23.24 | 22.04 to 25.21 | |
| encode/qr-url | codeglyphx | jit | 34.55 | 17.66 | 15.73 to 18.88 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.02 | 13.49 | 6.60 to 18.70 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.10 | 0.05 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.65 | 0.38 | 0.34 to 0.43 | |
| encode/qr-url | gozxing-default | default | 1.49 | 0.33 | 0.26 to 0.40 | |
| encode/qr-url | go-qrcode-default | default | 1.30 | 0.39 | 0.33 to 0.45 | |
| encode/qr-url | go-qr-default | default | 1.48 | 0.14 | 0.05 to 0.25 | |
| decode-matrix/qr-url | featherqr-jit | jit | 35.89 | 28.94 | 27.30 to 30.86 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 35.88 | 29.61 | 27.81 to 31.47 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.05 | 0.34 | -0.24 to 0.56 | |
| decode-matrix/qr-url | rqrr-default | default | 0.64 | 0.20 | 0.14 to 0.26 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.09 | 0.09 | 0.02 to 0.15 | |
| decode-matrix/qr-url | zxing-net | jit | 33.40 | 21.28 | 19.40 to 22.82 | |
| decode-matrix/qr-url | codeglyphx | jit | 33.35 | 47.19 | 45.81 to 48.33 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.59 | 8.45 | 3.74 to 13.55 | |
| decode-matrix/qr-url | quirc-default | default | 1.02 | 0.00 | -0.06 to 0.03 | |
| decode-matrix/qr-url | gozxing-default | default | 1.44 | 0.05 | -0.04 to 0.11 | |
| decode-image/qr-url | featherqr-jit | jit | 35.92 | 57.76 | 56.37 to 59.93 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 35.81 | 58.18 | 56.12 to 60.15 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.13 | 0.40 | -0.08 to 0.76 | |
| decode-image/qr-url | rqrr-default | default | 0.73 | 3.14 | 3.10 to 3.19 | |
| decode-image/qr-url | zxingcpp-default | default | 1.37 | 0.15 | 0.07 to 0.24 | |
| decode-image/qr-url | zxingcpp-net | jit | 35.30 | 5.52 | 4.24 to 6.85 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 35.05 | 6.55 | 5.22 to 8.09 | |
| decode-image/qr-url | zxing-net | jit | 33.43 | 37.68 | 36.04 to 39.99 | |
| decode-image/qr-url | codeglyphx | jit | 34.30 | 57.94 | 56.11 to 59.19 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 200.25 | 45.03 | 37.04 to 51.93 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.31 | 16.78 | 10.14 to 23.74 | |
| decode-image/qr-url | quirc-default | default | 1.29 | 0.74 | 0.68 to 0.82 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.44 | 1.35 to 1.53 | |
| decode-image/qr-url | gozxing-default | default | 1.52 | 0.34 | 0.25 to 0.43 | |
| decode-image/qr-url | go-qr-default | default | 1.51 | 0.14 | 0.07 to 0.23 | |
| encode/qr-unicode | featherqr-jit | jit | 37.23 | 38.08 | 36.59 to 39.61 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 37.91 | 37.49 | 36.27 to 38.88 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.06 | 0.36 | 0.16 to 0.59 | |
| encode/qr-unicode | fast_qr-default | default | 0.65 | 0.29 | 0.23 to 0.33 | |
| encode/qr-unicode | zxingcpp-default | default | 1.09 | 0.22 | 0.17 to 0.30 | |
| encode/qr-unicode | zint-default | default | 1.04 | 0.18 | 0.12 to 0.23 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 33.92 | 26.90 | 25.25 to 28.13 | |
| encode/qr-unicode | qrcoder | jit | 33.59 | 22.77 | 21.20 to 24.16 | |
| encode/qr-unicode | qrcodegenerator | jit | 31.47 | 22.27 | 20.73 to 23.69 | |
| encode/qr-unicode | codeglyphx | jit | 34.66 | 20.91 | 19.77 to 22.57 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.43 | 23.98 | 18.03 to 31.36 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.11 | 0.07 to 0.16 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.50 | 0.47 | 0.36 to 0.52 | |
| encode/qr-unicode | go-qrcode-default | default | 1.28 | 0.62 | 0.53 to 0.68 | |
| encode/qr-unicode | go-qr-default | default | 1.50 | 0.16 | 0.06 to 0.23 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 36.25 | 29.00 | 27.81 to 31.04 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 36.20 | 29.55 | 27.52 to 31.56 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.04 | 0.38 | 0.07 to 0.70 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.65 | 0.29 | 0.25 to 0.34 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.07 | 0.10 | 0.02 to 0.17 | |
| decode-matrix/qr-unicode | zxing-net | jit | 33.55 | 17.94 | 16.42 to 19.78 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 33.53 | 40.08 | 38.44 to 41.90 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.80 | 21.92 | 14.51 to 29.82 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.01 | 0.02 | -0.03 to 0.06 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.46 | 0.08 | -0.03 to 0.17 | |
| decode-image/qr-unicode | featherqr-jit | jit | 35.85 | 58.34 | 56.18 to 60.18 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 36.31 | 58.35 | 56.98 to 60.42 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.11 | 0.42 | 0.20 to 0.71 | |
| decode-image/qr-unicode | rqrr-default | default | 0.73 | 3.51 | 3.46 to 3.56 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.41 | 0.20 | 0.11 to 0.26 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 35.87 | 5.39 | 3.60 to 7.50 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 35.63 | 6.23 | 4.76 to 7.97 | |
| decode-image/qr-unicode | zxing-net | jit | 33.15 | 36.63 | 35.10 to 38.07 | |
| decode-image/qr-unicode | codeglyphx | jit | 34.34 | 51.10 | 49.33 to 52.36 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 203.11 | 46.41 | 38.78 to 57.48 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.86 | 29.46 | 24.37 to 35.11 | |
| decode-image/qr-unicode | quirc-default | default | 1.36 | 0.80 | 0.71 to 0.87 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.36 | 1.75 | 1.67 to 1.84 | |
| decode-image/qr-unicode | gozxing-default | default | 1.51 | 0.48 | 0.36 to 0.60 | |
| decode-image/qr-unicode | go-qr-default | default | 1.54 | 0.14 | 0.05 to 0.24 | |
| encode/qr-wifi | featherqr-jit | jit | 37.32 | 38.78 | 36.65 to 40.93 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 37.85 | 38.25 | 36.41 to 39.84 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.01 | 0.62 | 0.36 to 0.91 | |
| encode/qr-wifi | fast_qr-default | default | 0.65 | 0.25 | 0.23 to 0.29 | |
| encode/qr-wifi | zxingcpp-default | default | 1.08 | 0.19 | 0.13 to 0.26 | |
| encode/qr-wifi | zint-default | default | 1.03 | 0.15 | 0.10 to 0.22 | |
| encode/qr-wifi | zxingcpp-net | jit | 34.28 | 3.64 | 2.22 to 5.08 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 34.05 | 4.32 | 2.30 to 5.43 | |
| encode/qr-wifi | zxing-net | jit | 34.11 | 25.17 | 23.94 to 27.59 | |
| encode/qr-wifi | qrcoder | jit | 33.67 | 22.79 | 21.46 to 23.88 | |
| encode/qr-wifi | qrcodegenerator | jit | 31.22 | 23.88 | 22.40 to 25.37 | |
| encode/qr-wifi | codeglyphx | jit | 34.12 | 18.29 | 16.57 to 19.40 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.86 | 11.10 | 5.21 to 16.96 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.11 | 0.05 to 0.17 | |
| encode/qr-wifi | qrcode-default | default | 0.65 | 0.38 | 0.34 to 0.42 | |
| encode/qr-wifi | gozxing-default | default | 1.52 | 0.32 | 0.24 to 0.41 | |
| encode/qr-wifi | go-qrcode-default | default | 1.27 | 0.41 | 0.28 to 0.55 | |
| encode/qr-wifi | go-qr-default | default | 1.49 | 0.12 | 0.02 to 0.26 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 35.42 | 29.79 | 27.74 to 31.83 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 35.76 | 29.84 | 27.97 to 31.27 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.00 | 0.36 | 0.06 to 1.02 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.64 | 0.19 | 0.14 to 0.24 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.08 | 0.11 | 0.06 to 0.17 | |
| decode-matrix/qr-wifi | zxing-net | jit | 33.90 | 20.78 | 18.98 to 22.87 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 33.52 | 39.13 | 37.21 to 40.78 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.11 | 3.18 | -1.45 to 10.98 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.04 | 0.01 | -0.09 to 0.08 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.47 | 0.05 | -0.07 to 0.24 | |
| decode-image/qr-wifi | featherqr-jit | jit | 35.44 | 57.99 | 55.74 to 60.38 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 36.52 | 57.69 | 55.44 to 60.27 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.13 | 0.33 | -0.04 to 0.68 | |
| decode-image/qr-wifi | rqrr-default | default | 0.74 | 3.13 | 3.05 to 3.22 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.37 | 0.18 | 0.11 to 0.26 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 35.60 | 6.14 | 4.00 to 8.08 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 35.58 | 6.29 | 4.47 to 7.70 | |
| decode-image/qr-wifi | zxing-net | jit | 33.48 | 38.43 | 36.88 to 39.63 | |
| decode-image/qr-wifi | codeglyphx | jit | 34.17 | 49.84 | 47.68 to 51.15 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 202.24 | 42.51 | 34.76 to 50.33 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.41 | 16.37 | 11.14 to 23.23 | |
| decode-image/qr-wifi | quirc-default | default | 1.29 | 0.74 | 0.66 to 0.80 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.31 | 1.44 | 1.34 to 1.57 | |
| decode-image/qr-wifi | gozxing-default | default | 1.51 | 0.37 | 0.25 to 0.44 | |
| decode-image/qr-wifi | go-qr-default | default | 1.52 | 0.16 | 0.06 to 0.23 | |
| encode/microqr-numeric | featherqr-jit | jit | 37.68 | 18.31 | 16.10 to 19.47 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 38.23 | 17.62 | 16.06 to 20.39 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.03 | 0.10 | -0.58 to 0.66 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.07 | 0.05 | -0.02 to 0.13 | |
| encode/microqr-numeric | zint-default | default | 1.03 | 0.05 | -0.04 to 0.10 | |
| encode/microqr-numeric | zxingcpp-net | jit | 33.29 | 4.13 | 2.30 to 6.03 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 33.03 | 4.38 | 1.65 to 5.85 | |
| encode/microqr-numeric | qrcoder | jit | 33.54 | 21.66 | 20.06 to 23.47 | |
| encode/microqr-numeric | codeglyphx | jit | 34.81 | 6.32 | 4.61 to 8.28 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | -0.02 | -0.07 to 0.05 | |
| encode/microqr-numeric | qrcode-default | default | 0.65 | 0.02 | -0.03 to 0.06 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 35.84 | 20.36 | 18.85 to 21.96 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 35.98 | 21.02 | 18.76 to 22.51 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.97 | 0.13 | -0.08 to 0.41 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.06 | 0.06 | -0.02 to 0.14 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 33.00 | 23.11 | 21.62 to 24.65 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 35.75 | 46.04 | 44.23 to 48.20 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 35.97 | 47.10 | 45.30 to 48.55 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.13 | -0.35 to 0.65 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.14 | 0.20 | 0.12 to 0.24 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 35.32 | 5.93 | 4.35 to 7.99 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 35.21 | 5.66 | 4.08 to 7.57 | |
| decode-image/microqr-numeric | codeglyphx | jit | 33.87 | 35.56 | 34.07 to 37.95 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 172.32 | 30.58 | 23.94 to 37.71 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 37.62 | 18.17 | 16.75 to 20.91 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 38.00 | 18.45 | 16.78 to 20.08 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | 0.11 | -0.08 to 0.68 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.07 | 0.05 | 0.01 to 0.12 | |
| encode/microqr-alphanumeric | zint-default | default | 1.03 | 0.02 | -0.02 to 0.06 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 34.07 | 3.63 | 2.06 to 5.67 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 34.01 | 3.96 | 1.71 to 6.10 | |
| encode/microqr-alphanumeric | qrcoder | jit | 34.07 | 21.60 | 19.97 to 22.82 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 35.34 | 6.76 | 5.55 to 8.20 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.01 | -0.04 to 0.07 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 35.96 | 20.55 | 18.63 to 22.10 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.48 | 20.06 | 18.12 to 21.60 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.02 | 0.06 | -0.41 to 0.39 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.09 | 0.06 | -0.02 to 0.14 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 34.07 | 22.86 | 21.11 to 25.31 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 35.62 | 47.34 | 45.41 to 49.14 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.60 | 46.50 | 44.60 to 47.93 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.12 | 0.06 | -0.23 to 0.29 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.17 | 0.19 | 0.13 to 0.25 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 36.33 | 5.44 | 3.62 to 7.72 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 35.57 | 6.19 | 4.60 to 7.84 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 34.62 | 35.90 | 33.96 to 37.66 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 171.59 | 31.34 | 25.64 to 36.86 | |
| encode/microqr-byte | featherqr-jit | jit | 37.46 | 18.41 | 16.71 to 19.83 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 38.28 | 17.61 | 15.92 to 19.66 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.02 | 0.13 | -0.58 to 0.79 | |
| encode/microqr-byte | zxingcpp-default | default | 1.07 | 0.05 | 0.01 to 0.09 | |
| encode/microqr-byte | zint-default | default | 1.04 | 0.03 | -0.04 to 0.08 | |
| encode/microqr-byte | zxingcpp-net | jit | 33.80 | 3.83 | 2.32 to 5.79 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 33.43 | 4.36 | 2.67 to 5.54 | |
| encode/microqr-byte | qrcoder | jit | 33.83 | 22.29 | 20.76 to 24.52 | |
| encode/microqr-byte | codeglyphx | jit | 34.87 | 10.17 | 8.76 to 11.64 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.01 | -0.03 to 0.05 | |
| encode/microqr-byte | qrcode-default | default | 0.64 | 0.02 | -0.01 to 0.06 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 35.53 | 21.44 | 19.67 to 22.74 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 36.01 | 21.01 | 19.00 to 22.55 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.02 | 0.13 | -0.22 to 0.44 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.06 | 0.08 | 0.01 to 0.13 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 33.12 | 23.44 | 21.34 to 25.29 | |
| decode-image/microqr-byte | featherqr-jit | jit | 34.99 | 47.03 | 45.50 to 48.36 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 35.82 | 46.43 | 44.55 to 48.22 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.07 | 0.06 | -0.42 to 0.45 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.17 | 0.21 | 0.14 to 0.27 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 35.64 | 5.97 | 4.46 to 7.32 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 35.70 | 5.39 | 3.33 to 7.18 | |
| decode-image/microqr-byte | codeglyphx | jit | 33.80 | 36.13 | 34.26 to 38.15 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 171.69 | 34.21 | 24.69 to 39.80 | |
| encode/rmqr-numeric | featherqr-jit | jit | 37.65 | 23.20 | 21.53 to 24.55 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 37.73 | 23.57 | 22.29 to 25.11 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.99 | 0.09 | -0.26 to 0.52 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.07 | 0.04 | -0.02 to 0.11 | |
| encode/rmqr-numeric | zint-default | default | 1.02 | 0.04 | -0.03 to 0.09 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 33.76 | 3.88 | 2.83 to 5.70 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 33.51 | 4.38 | 2.45 to 6.13 | |
| encode/rmqr-numeric | codeglyphx | jit | 34.00 | 8.40 | 6.23 to 9.37 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 35.93 | 23.94 | 21.95 to 25.28 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 36.41 | 24.11 | 22.91 to 25.85 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.02 | 0.07 | -0.34 to 0.52 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.10 | 0.04 | -0.02 to 0.11 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 33.04 | 20.95 | 19.02 to 22.32 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 35.91 | 50.41 | 48.78 to 52.40 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 36.61 | 49.94 | 48.11 to 52.15 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.02 | 0.15 | -0.09 to 0.41 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.19 | 0.21 | 0.16 to 0.29 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 35.06 | 6.55 | 4.46 to 7.70 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 35.49 | 6.16 | 4.44 to 7.61 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 37.65 | 24.11 | 22.85 to 26.45 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 38.55 | 24.24 | 22.73 to 26.19 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.09 | 0.07 | -0.19 to 0.44 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.07 | 0.08 | 0.02 to 0.13 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.05 | 0.03 | -0.02 to 0.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 33.89 | 4.88 | 2.69 to 6.08 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.37 | 4.17 | 2.30 to 5.70 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 34.66 | 8.02 | 6.41 to 10.05 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 35.75 | 24.50 | 23.10 to 26.58 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.98 | 25.12 | 22.99 to 26.95 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.07 | -0.17 to 0.36 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.08 | 0.02 to 0.14 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 33.28 | 21.40 | 19.74 to 22.67 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 36.27 | 50.64 | 49.14 to 52.99 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.83 | 51.09 | 49.76 to 52.52 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | 0.30 | 0.04 to 0.93 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.31 | 0.34 | 0.28 to 0.44 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 36.84 | 5.11 | 3.25 to 7.59 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 35.70 | 6.81 | 4.68 to 9.34 | |
| encode/rmqr-byte | featherqr-jit | jit | 37.63 | 25.47 | 23.31 to 27.52 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 38.46 | 25.69 | 23.64 to 27.48 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.13 | 0.16 | -0.51 to 0.61 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.11 | 0.07 | 0.03 to 0.12 | |
| encode/rmqr-byte | zint-default | default | 1.03 | 0.05 | -0.01 to 0.08 | |
| encode/rmqr-byte | zxingcpp-net | jit | 34.51 | 4.04 | 2.14 to 5.29 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 34.52 | 3.88 | 2.48 to 5.46 | |
| encode/rmqr-byte | codeglyphx | jit | 35.00 | 12.33 | 10.87 to 13.92 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 35.74 | 27.44 | 25.71 to 28.78 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 36.37 | 27.18 | 25.20 to 29.07 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 2.14 | 0.10 | -0.89 to 0.44 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.10 | 0.09 | 0.02 to 0.16 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 33.53 | 23.61 | 22.06 to 25.41 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 36.01 | 54.52 | 53.00 to 55.89 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 36.58 | 54.94 | 52.52 to 56.96 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.23 | 0.16 | -0.19 to 0.40 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.72 | 0.72 | 0.63 to 0.79 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 35.44 | 7.02 | 4.57 to 8.44 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 35.51 | 6.78 | 5.19 to 8.43 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 73.34 (35.77) | 73.90 (35.97) | 2.40 (0.32) | 0.87 (0.22) | 1.18 (0.10) | 1.13 (0.12) | 38.56 (4.39) | 38.68 (4.05) | 58.57 (25.01) | 55.72 (21.69) | 53.83 (22.21) | 49.21 (14.82) | 93.58 (9.20) | 1.14 (0.05) | 0.85 (0.20) | 1.66 (0.20) | 1.45 (0.17) | 1.61 (0.11) |  |  |  |  |
| decode-matrix/qr-numeric | 64.35 (28.12) | 65.38 (28.76) | 2.37 (0.33) |  | 1.14 (0.07) |  |  |  | 49.10 (15.26) |  |  | 76.48 (42.53) | 92.34 (6.66) |  |  | 1.50 (0.02) |  |  | 0.75 (0.10) | 1.06 (0.02) |  |  |
| decode-image/qr-numeric | 90.16 (54.10) | 91.25 (54.69) | 2.48 (0.38) |  | 1.45 (0.20) |  | 41.71 (5.97) | 41.88 (5.86) | 64.56 (30.75) |  |  | 87.16 (52.27) | 104.91 (16.30) |  |  | 1.75 (0.24) |  | 1.64 (0.13) | 2.94 (2.25) | 1.73 (0.53) | 242.17 (40.37) | 3.21 (1.01) |
| encode/qr-alphanumeric | 76.03 (38.04) | 75.93 (37.67) | 2.48 (0.39) | 0.91 (0.26) | 1.21 (0.12) | 1.17 (0.13) | 38.70 (4.53) | 38.48 (3.81) | 59.59 (25.49) | 56.37 (22.35) | 54.70 (23.49) | 49.80 (15.57) | 93.00 (9.52) | 1.16 (0.07) | 0.93 (0.29) | 1.73 (0.24) | 1.55 (0.25) | 1.62 (0.14) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 64.38 (28.45) | 65.16 (28.65) | 2.39 (0.32) |  | 1.17 (0.08) |  |  |  | 49.30 (15.54) |  |  | 75.91 (42.87) | 90.77 (5.57) |  |  | 1.48 (0.00) |  |  | 0.77 (0.13) | 1.01 (-0.00) |  |  |
| decode-image/qr-alphanumeric | 93.79 (57.84) | 94.27 (58.04) | 2.55 (0.39) |  | 1.47 (0.16) |  | 41.51 (6.14) | 41.52 (5.82) | 66.12 (32.42) |  |  | 86.92 (53.04) | 105.67 (16.72) |  |  | 1.83 (0.32) |  | 1.66 (0.14) | 3.48 (2.77) | 1.94 (0.68) | 245.00 (44.85) | 3.49 (1.20) |
| encode/qr-url | 75.61 (37.97) | 75.62 (37.87) | 2.77 (0.68) | 0.91 (0.25) | 1.27 (0.20) | 1.18 (0.14) | 38.34 (3.97) | 38.57 (4.63) | 59.92 (26.26) | 56.51 (22.44) | 54.89 (23.24) | 52.21 (17.66) | 96.51 (13.49) | 1.17 (0.10) | 1.03 (0.38) | 1.83 (0.33) | 1.68 (0.39) | 1.63 (0.14) |  |  |  |  |
| decode-matrix/qr-url | 64.83 (28.94) | 65.49 (29.61) | 2.39 (0.34) |  | 1.17 (0.09) |  |  |  | 54.68 (21.28) |  |  | 80.54 (47.19) | 92.04 (8.45) |  |  | 1.50 (0.05) |  |  | 0.85 (0.20) | 1.03 (0.00) |  |  |
| decode-image/qr-url | 93.67 (57.76) | 93.99 (58.18) | 2.53 (0.40) |  | 1.52 (0.15) |  | 40.82 (5.52) | 41.60 (6.55) | 71.11 (37.68) |  |  | 92.25 (57.94) | 105.09 (16.78) |  |  | 1.86 (0.34) |  | 1.65 (0.14) | 3.87 (3.14) | 2.03 (0.74) | 245.28 (45.03) | 3.73 (1.44) |
| encode/qr-unicode | 75.31 (38.08) | 75.41 (37.49) | 2.42 (0.36) | 0.94 (0.29) | 1.32 (0.22) | 1.23 (0.18) | rejected | rejected | 60.82 (26.90) | 56.36 (22.77) | 53.74 (22.27) | 55.57 (20.91) | 109.41 (23.98) | 1.19 (0.11) | rejected | 1.97 (0.47) | 1.89 (0.62) | 1.66 (0.16) |  |  |  |  |
| decode-matrix/qr-unicode | 65.25 (29.00) | 65.76 (29.55) | 2.41 (0.38) |  | 1.16 (0.10) |  |  |  | 51.49 (17.94) |  |  | 73.61 (40.08) | 107.71 (21.92) |  |  | 1.54 (0.08) |  |  | 0.94 (0.29) | 1.03 (0.02) |  |  |
| decode-image/qr-unicode | 94.19 (58.34) | 94.65 (58.35) | 2.53 (0.42) |  | 1.60 (0.20) |  | 41.26 (5.39) | 41.86 (6.23) | 69.79 (36.63) |  |  | 85.44 (51.10) | 117.32 (29.46) |  |  | 1.99 (0.48) |  | 1.68 (0.14) | 4.25 (3.51) | 2.16 (0.80) | 249.52 (46.41) | 4.12 (1.75) |
| encode/qr-wifi | 76.10 (38.78) | 76.10 (38.25) | 2.62 (0.62) | 0.90 (0.25) | 1.27 (0.19) | 1.19 (0.15) | 37.92 (3.64) | 38.37 (4.32) | 59.28 (25.17) | 56.47 (22.79) | 55.11 (23.88) | 52.42 (18.29) | 94.97 (11.10) | 1.17 (0.11) | 1.03 (0.38) | 1.84 (0.32) | 1.68 (0.41) | 1.60 (0.12) |  |  |  |  |
| decode-matrix/qr-wifi | 65.22 (29.79) | 65.60 (29.84) | 2.36 (0.36) |  | 1.18 (0.11) |  |  |  | 54.68 (20.78) |  |  | 72.66 (39.13) | 90.29 (3.18) |  |  | 1.53 (0.05) |  |  | 0.84 (0.19) | 1.05 (0.01) |  |  |
| decode-image/qr-wifi | 93.43 (57.99) | 94.21 (57.69) | 2.45 (0.33) |  | 1.55 (0.18) |  | 41.73 (6.14) | 41.87 (6.29) | 71.91 (38.43) |  |  | 84.01 (49.84) | 105.78 (16.37) |  |  | 1.87 (0.37) |  | 1.67 (0.16) | 3.87 (3.13) | 2.02 (0.74) | 244.75 (42.51) | 3.75 (1.44) |
| encode/microqr-numeric | 55.99 (18.31) | 55.86 (17.62) | 2.13 (0.10) |  | 1.13 (0.05) | 1.07 (0.05) | 37.42 (4.13) | 37.41 (4.38) |  | 55.20 (21.66) |  | 41.12 (6.32) |  | 1.04 (-0.02) | 0.67 (0.02) |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 56.20 (20.36) | 57.00 (21.02) | 2.10 (0.13) |  | 1.12 (0.06) |  |  |  |  |  |  | 56.11 (23.11) |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 81.79 (46.04) | 83.07 (47.10) | 2.19 (0.13) |  | 1.34 (0.20) |  | 41.25 (5.93) | 40.87 (5.66) |  |  |  | 69.43 (35.56) |  |  |  |  |  |  |  |  | 202.91 (30.58) |  |
| encode/microqr-alphanumeric | 55.79 (18.17) | 56.45 (18.45) | 2.15 (0.11) |  | 1.12 (0.05) | 1.05 (0.02) | 37.71 (3.63) | 37.97 (3.96) |  | 55.67 (21.60) |  | 42.10 (6.76) |  | 1.08 (0.01) | rejected |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 56.52 (20.55) | 56.55 (20.06) | 2.08 (0.06) |  | 1.15 (0.06) |  |  |  |  |  |  | 56.92 (22.86) |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 82.96 (47.34) | 83.11 (46.50) | 2.18 (0.06) |  | 1.36 (0.19) |  | 41.76 (5.44) | 41.76 (6.19) |  |  |  | 70.53 (35.90) |  |  |  |  |  |  |  |  | 202.93 (31.34) |  |
| encode/microqr-byte | 55.87 (18.41) | 55.88 (17.61) | 2.15 (0.13) |  | 1.12 (0.05) | 1.07 (0.03) | 37.63 (3.83) | 37.79 (4.36) |  | 56.12 (22.29) |  | 45.04 (10.17) |  | 1.08 (0.01) | 0.66 (0.02) |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 56.97 (21.44) | 57.02 (21.01) | 2.15 (0.13) |  | 1.14 (0.08) |  |  |  |  |  |  | 56.56 (23.44) |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 82.02 (47.03) | 82.25 (46.43) | 2.14 (0.06) |  | 1.39 (0.21) |  | 41.61 (5.97) | 41.09 (5.39) |  |  |  | 69.94 (36.13) |  |  |  |  |  |  |  |  | 205.90 (34.21) |  |
| encode/rmqr-numeric | 60.84 (23.20) | 61.30 (23.57) | 2.08 (0.09) |  | 1.11 (0.04) | 1.05 (0.04) | 37.64 (3.88) | 37.89 (4.38) |  |  |  | 42.39 (8.40) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 59.88 (23.94) | 60.53 (24.11) | 2.09 (0.07) |  | 1.13 (0.04) |  |  |  |  |  |  | 53.99 (20.95) |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 86.32 (50.41) | 86.56 (49.94) | 2.17 (0.15) |  | 1.41 (0.21) |  | 41.61 (6.55) | 41.65 (6.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 61.75 (24.11) | 62.79 (24.24) | 2.16 (0.07) |  | 1.15 (0.08) | 1.08 (0.03) | 38.77 (4.88) | 38.53 (4.17) |  |  |  | 42.68 (8.02) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 60.25 (24.50) | 61.10 (25.12) | 2.14 (0.07) |  | 1.16 (0.08) |  |  |  |  |  |  | 54.68 (21.40) |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 86.91 (50.64) | 87.92 (51.09) | 2.34 (0.30) |  | 1.65 (0.34) |  | 41.95 (5.11) | 42.51 (6.81) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 63.10 (25.47) | 64.15 (25.69) | 2.29 (0.16) |  | 1.18 (0.07) | 1.08 (0.05) | 38.55 (4.04) | 38.41 (3.88) |  |  |  | 47.32 (12.33) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 63.19 (27.44) | 63.55 (27.18) | 2.23 (0.10) |  | 1.19 (0.09) |  |  |  |  |  |  | 57.15 (23.61) |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 90.54 (54.52) | 91.52 (54.94) | 2.40 (0.16) |  | 2.44 (0.72) |  | 42.46 (7.02) | 42.29 (6.78) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
