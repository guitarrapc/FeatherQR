5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 35.27 | 36.26 | 34.37 to 37.88 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 35.59 | 35.86 | 34.09 to 37.19 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 1.92 | 0.33 | -0.20 to 0.55 | |
| encode/qr-numeric | fast_qr-default | default | 0.61 | 0.20 | 0.14 to 0.26 | |
| encode/qr-numeric | zxingcpp-default | default | 1.01 | 0.13 | 0.08 to 0.18 | |
| encode/qr-numeric | zint-default | default | 0.99 | 0.08 | 0.01 to 0.13 | |
| encode/qr-numeric | zxingcpp-net | jit | 31.90 | 4.49 | 2.74 to 5.52 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 32.06 | 4.29 | 2.53 to 6.02 | |
| encode/qr-numeric | zxing-net | jit | 31.41 | 24.65 | 23.21 to 26.55 | |
| encode/qr-numeric | qrcoder | jit | 31.71 | 22.06 | 20.34 to 23.37 | |
| encode/qr-numeric | qrcodegenerator | jit | 29.45 | 22.71 | 20.96 to 24.06 | |
| encode/qr-numeric | codeglyphx | jit | 32.24 | 14.80 | 13.39 to 16.75 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.27 | 7.50 | 3.31 to 13.80 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.99 | 0.07 | 0.03 to 0.11 | |
| encode/qr-numeric | qrcode-default | default | 0.61 | 0.19 | 0.15 to 0.23 | |
| encode/qr-numeric | gozxing-default | default | 1.41 | 0.18 | 0.11 to 0.24 | |
| encode/qr-numeric | go-qrcode-default | default | 1.24 | 0.16 | 0.11 to 0.20 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 33.56 | 27.91 | 26.34 to 29.96 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 33.82 | 28.19 | 26.51 to 29.81 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.83 | 0.36 | 0.17 to 0.50 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.60 | 0.10 | 0.05 to 0.15 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.03 | 0.07 | 0.02 to 0.11 | |
| decode-matrix/qr-numeric | zxing-net | jit | 31.98 | 15.32 | 13.90 to 16.94 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 31.53 | 41.98 | 40.61 to 43.30 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.64 | 5.62 | 0.30 to 9.80 | |
| decode-matrix/qr-numeric | quirc-default | default | 0.98 | 0.02 | -0.02 to 0.08 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.44 | -0.01 | -0.08 to 0.06 | |
| decode-image/qr-numeric | featherqr-jit | jit | 34.09 | 52.89 | 50.85 to 54.78 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 34.51 | 53.21 | 50.79 to 55.65 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 1.95 | 0.36 | 0.17 to 0.58 | |
| decode-image/qr-numeric | rqrr-default | default | 0.68 | 2.22 | 2.16 to 2.26 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.21 | 0.18 | 0.13 to 0.23 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 33.04 | 6.32 | 5.05 to 7.45 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 33.15 | 6.02 | 4.69 to 7.06 | |
| decode-image/qr-numeric | zxing-net | jit | 31.50 | 30.15 | 28.47 to 31.86 | |
| decode-image/qr-numeric | codeglyphx | jit | 31.75 | 52.26 | 50.66 to 54.52 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 193.97 | 38.43 | 32.09 to 47.58 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.40 | 15.20 | 7.40 to 21.13 | |
| decode-image/qr-numeric | quirc-default | default | 1.17 | 0.50 | 0.44 to 0.56 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.11 | 0.96 | 0.80 to 1.05 | |
| decode-image/qr-numeric | gozxing-default | default | 1.44 | 0.25 | 0.20 to 0.32 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 35.12 | 38.72 | 37.12 to 39.83 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 35.83 | 37.83 | 35.74 to 39.83 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.91 | 0.44 | 0.27 to 0.93 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.60 | 0.23 | 0.18 to 0.28 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.03 | 0.15 | 0.11 to 0.20 | |
| encode/qr-alphanumeric | zint-default | default | 0.98 | 0.12 | 0.06 to 0.16 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 32.33 | 3.83 | 2.35 to 5.67 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 32.14 | 3.51 | 2.22 to 5.37 | |
| encode/qr-alphanumeric | zxing-net | jit | 31.73 | 24.89 | 23.14 to 27.07 | |
| encode/qr-alphanumeric | qrcoder | jit | 31.96 | 22.38 | 20.33 to 24.27 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 29.71 | 23.21 | 21.25 to 25.39 | |
| encode/qr-alphanumeric | codeglyphx | jit | 32.65 | 15.10 | 13.25 to 16.87 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 79.21 | 11.38 | 5.06 to 16.86 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.02 | 0.08 | 0.03 to 0.12 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.62 | 0.29 | 0.24 to 0.32 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.45 | 0.25 | 0.20 to 0.31 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.23 | 0.25 | 0.18 to 0.34 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 34.00 | 28.04 | 26.23 to 30.74 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 34.27 | 28.30 | 25.86 to 30.54 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.91 | 0.37 | 0.15 to 0.88 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.61 | 0.11 | 0.06 to 0.16 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.02 | 0.06 | 0.01 to 0.14 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 31.79 | 15.03 | 13.92 to 16.72 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 31.87 | 41.49 | 40.17 to 43.27 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.33 | 2.57 | -2.90 to 10.20 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 0.98 | 0.01 | -0.05 to 0.07 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.41 | 0.04 | -0.04 to 0.10 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 33.95 | 56.17 | 54.18 to 57.55 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 33.74 | 56.58 | 54.66 to 58.95 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.97 | 0.47 | 0.06 to 0.98 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.67 | 2.74 | 2.68 to 2.81 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.28 | 0.16 | 0.11 to 0.20 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 33.63 | 5.59 | 3.78 to 7.25 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 33.24 | 5.91 | 4.02 to 7.40 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 31.32 | 32.03 | 30.82 to 33.68 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 32.45 | 51.75 | 50.02 to 53.69 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 193.62 | 42.92 | 38.39 to 49.02 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.38 | 17.64 | 9.22 to 23.10 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.22 | 0.65 | 0.57 to 0.71 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.24 | 1.16 | 1.07 to 1.26 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.45 | 0.28 | 0.22 to 0.36 | |
| encode/qr-url | featherqr-jit | jit | 36.10 | 37.80 | 35.88 to 39.45 | |
| encode/qr-url | featherqr-jit-noavx | jit | 35.53 | 38.10 | 36.91 to 39.59 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.90 | 0.76 | 0.47 to 1.43 | |
| encode/qr-url | fast_qr-default | default | 0.62 | 0.27 | 0.22 to 0.30 | |
| encode/qr-url | zxingcpp-default | default | 1.04 | 0.19 | 0.15 to 0.23 | |
| encode/qr-url | zint-default | default | 1.00 | 0.12 | 0.04 to 0.17 | |
| encode/qr-url | zxingcpp-net | jit | 32.22 | 4.04 | 2.86 to 5.73 | |
| encode/qr-url | zxingcpp-net-own | jit | 31.99 | 4.79 | 3.15 to 6.62 | |
| encode/qr-url | zxing-net | jit | 31.90 | 25.63 | 23.58 to 27.36 | |
| encode/qr-url | qrcoder | jit | 32.50 | 22.38 | 20.93 to 24.84 | |
| encode/qr-url | qrcodegenerator | jit | 29.64 | 22.99 | 21.25 to 24.62 | |
| encode/qr-url | codeglyphx | jit | 32.63 | 17.39 | 15.61 to 19.95 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.82 | 10.56 | 4.96 to 17.96 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.03 | 0.09 | 0.02 to 0.15 | |
| encode/qr-url | qrcode-default | default | 0.64 | 0.38 | 0.34 to 0.43 | |
| encode/qr-url | gozxing-default | default | 1.47 | 0.34 | 0.28 to 0.43 | |
| encode/qr-url | go-qrcode-default | default | 1.27 | 0.40 | 0.32 to 0.45 | |
| decode-matrix/qr-url | featherqr-jit | jit | 33.25 | 29.48 | 27.63 to 30.93 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 33.97 | 29.32 | 27.55 to 30.85 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.98 | 0.24 | -0.02 to 0.51 | |
| decode-matrix/qr-url | rqrr-default | default | 0.60 | 0.18 | 0.15 to 0.22 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.02 | 0.09 | 0.04 to 0.15 | |
| decode-matrix/qr-url | zxing-net | jit | 31.51 | 20.61 | 18.90 to 21.84 | |
| decode-matrix/qr-url | codeglyphx | jit | 31.66 | 47.12 | 45.15 to 48.31 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.37 | 5.38 | -0.20 to 10.71 | |
| decode-matrix/qr-url | quirc-default | default | 0.99 | 0.02 | -0.02 to 0.05 | |
| decode-matrix/qr-url | gozxing-default | default | 1.43 | 0.06 | -0.00 to 0.11 | |
| decode-image/qr-url | featherqr-jit | jit | 33.39 | 57.48 | 54.99 to 59.23 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 33.48 | 57.38 | 55.08 to 59.05 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.00 | 0.46 | 0.15 to 1.18 | |
| decode-image/qr-url | rqrr-default | default | 0.70 | 3.13 | 3.04 to 3.17 | |
| decode-image/qr-url | zxingcpp-default | default | 1.34 | 0.15 | 0.09 to 0.20 | |
| decode-image/qr-url | zxingcpp-net | jit | 33.78 | 5.83 | 4.23 to 7.27 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 33.49 | 5.93 | 4.30 to 7.08 | |
| decode-image/qr-url | zxing-net | jit | 31.17 | 37.78 | 36.30 to 39.26 | |
| decode-image/qr-url | codeglyphx | jit | 32.20 | 57.31 | 54.75 to 59.19 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 196.36 | 43.64 | 35.59 to 51.31 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.04 | 16.91 | 10.75 to 23.28 | |
| decode-image/qr-url | quirc-default | default | 1.27 | 0.71 | 0.64 to 0.81 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.23 | 1.41 | 1.29 to 1.52 | |
| decode-image/qr-url | gozxing-default | default | 1.48 | 0.34 | 0.26 to 0.42 | |
| encode/qr-unicode | featherqr-jit | jit | 35.44 | 38.04 | 36.07 to 39.43 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 35.47 | 38.11 | 35.89 to 39.94 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 1.90 | 0.48 | 0.22 to 0.88 | |
| encode/qr-unicode | fast_qr-default | default | 0.61 | 0.26 | 0.21 to 0.30 | |
| encode/qr-unicode | zxingcpp-default | default | 1.02 | 0.25 | 0.18 to 0.30 | |
| encode/qr-unicode | zint-default | default | 1.01 | 0.17 | 0.10 to 0.23 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 31.84 | 25.97 | 23.92 to 27.50 | |
| encode/qr-unicode | qrcoder | jit | 31.95 | 22.15 | 20.52 to 23.94 | |
| encode/qr-unicode | qrcodegenerator | jit | 29.72 | 21.91 | 20.06 to 23.29 | |
| encode/qr-unicode | codeglyphx | jit | 32.44 | 21.01 | 19.74 to 22.61 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 80.41 | 23.97 | 18.12 to 28.54 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.03 | 0.10 | 0.04 to 0.17 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.44 | 0.52 | 0.42 to 0.58 | |
| encode/qr-unicode | go-qrcode-default | default | 1.27 | 0.60 | 0.49 to 0.70 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 34.01 | 29.16 | 27.28 to 30.98 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 34.19 | 29.13 | 27.97 to 31.07 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.96 | 0.27 | 0.02 to 0.52 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.60 | 0.29 | 0.23 to 0.32 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.05 | 0.08 | 0.03 to 0.13 | |
| decode-matrix/qr-unicode | zxing-net | jit | 31.79 | 17.91 | 16.28 to 19.76 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 31.09 | 40.66 | 39.06 to 41.75 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 81.47 | 19.14 | 12.45 to 24.61 | |
| decode-matrix/qr-unicode | quirc-default | default | 0.99 | 0.01 | -0.03 to 0.06 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.44 | 0.05 | -0.03 to 0.13 | |
| decode-image/qr-unicode | featherqr-jit | jit | 33.30 | 56.51 | 54.73 to 57.69 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 34.12 | 56.23 | 54.42 to 57.94 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 1.99 | 0.44 | 0.27 to 0.79 | |
| decode-image/qr-unicode | rqrr-default | default | 0.72 | 3.45 | 3.36 to 3.49 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.40 | 0.19 | 0.10 to 0.26 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 33.74 | 5.81 | 3.99 to 7.82 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 33.54 | 5.80 | 4.45 to 7.47 | |
| decode-image/qr-unicode | zxing-net | jit | 31.86 | 35.21 | 33.85 to 36.61 | |
| decode-image/qr-unicode | codeglyphx | jit | 31.94 | 50.76 | 49.29 to 51.85 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 193.38 | 47.66 | 37.46 to 53.49 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.23 | 31.29 | 25.97 to 37.02 | |
| decode-image/qr-unicode | quirc-default | default | 1.30 | 0.77 | 0.72 to 0.82 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.66 | 1.62 to 1.74 | |
| decode-image/qr-unicode | gozxing-default | default | 1.49 | 0.42 | 0.38 to 0.50 | |
| encode/qr-wifi | featherqr-jit | jit | 35.00 | 38.09 | 35.98 to 39.70 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 35.68 | 37.63 | 35.79 to 39.43 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.92 | 1.07 | 0.45 to 1.47 | |
| encode/qr-wifi | fast_qr-default | default | 0.61 | 0.24 | 0.18 to 0.31 | |
| encode/qr-wifi | zxingcpp-default | default | 1.03 | 0.18 | 0.12 to 0.25 | |
| encode/qr-wifi | zint-default | default | 0.98 | 0.13 | 0.09 to 0.18 | |
| encode/qr-wifi | zxingcpp-net | jit | 31.89 | 3.73 | 2.41 to 5.46 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 31.70 | 3.92 | 1.98 to 5.88 | |
| encode/qr-wifi | zxing-net | jit | 31.49 | 25.63 | 24.11 to 27.33 | |
| encode/qr-wifi | qrcoder | jit | 31.91 | 22.22 | 20.80 to 23.80 | |
| encode/qr-wifi | qrcodegenerator | jit | 29.18 | 23.11 | 21.84 to 24.92 | |
| encode/qr-wifi | codeglyphx | jit | 31.76 | 17.95 | 16.56 to 19.19 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 77.46 | 13.51 | 7.62 to 17.59 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.01 | 0.08 | 0.02 to 0.13 | |
| encode/qr-wifi | qrcode-default | default | 0.62 | 0.38 | 0.34 to 0.42 | |
| encode/qr-wifi | gozxing-default | default | 1.42 | 0.37 | 0.29 to 0.43 | |
| encode/qr-wifi | go-qrcode-default | default | 1.24 | 0.39 | 0.33 to 0.45 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 33.54 | 28.70 | 27.49 to 30.69 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 33.69 | 29.08 | 27.70 to 30.28 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 1.94 | 0.30 | -0.06 to 0.56 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.60 | 0.18 | 0.14 to 0.21 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.04 | 0.06 | 0.01 to 0.12 | |
| decode-matrix/qr-wifi | zxing-net | jit | 31.63 | 20.44 | 18.80 to 21.84 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 31.26 | 38.43 | 37.16 to 39.93 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 81.56 | 6.73 | 1.66 to 13.66 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.98 | 0.01 | -0.03 to 0.07 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.43 | 0.03 | -0.03 to 0.10 | |
| decode-image/qr-wifi | featherqr-jit | jit | 32.71 | 56.80 | 54.43 to 58.87 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 33.38 | 56.75 | 54.96 to 57.94 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 1.98 | 0.40 | 0.18 to 0.74 | |
| decode-image/qr-wifi | rqrr-default | default | 0.71 | 3.04 | 2.99 to 3.11 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.31 | 0.16 | 0.12 to 0.21 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 33.36 | 5.23 | 3.92 to 6.58 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 32.91 | 6.82 | 4.92 to 8.09 | |
| decode-image/qr-wifi | zxing-net | jit | 31.64 | 38.00 | 36.29 to 40.23 | |
| decode-image/qr-wifi | codeglyphx | jit | 32.24 | 49.11 | 47.26 to 50.77 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 196.33 | 41.57 | 33.50 to 49.35 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.90 | 20.18 | 14.14 to 24.54 | |
| decode-image/qr-wifi | quirc-default | default | 1.25 | 0.72 | 0.65 to 0.75 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.27 | 1.43 | 1.28 to 1.53 | |
| decode-image/qr-wifi | gozxing-default | default | 1.48 | 0.33 | 0.26 to 0.39 | |
| encode/microqr-numeric | featherqr-jit | jit | 34.63 | 18.74 | 16.83 to 20.39 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 35.14 | 18.65 | 17.38 to 19.96 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 1.91 | 0.07 | -0.08 to 0.30 | |
| encode/microqr-numeric | zxingcpp-default | default | 0.99 | 0.05 | 0.01 to 0.11 | |
| encode/microqr-numeric | zint-default | default | 0.97 | 0.02 | -0.03 to 0.08 | |
| encode/microqr-numeric | zxingcpp-net | jit | 31.20 | 3.87 | 2.15 to 5.34 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 30.85 | 4.29 | 2.62 to 5.44 | |
| encode/microqr-numeric | qrcoder | jit | 31.18 | 21.58 | 19.86 to 23.56 | |
| encode/microqr-numeric | codeglyphx | jit | 32.20 | 6.41 | 4.55 to 7.93 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.00 | 0.01 | -0.04 to 0.05 | |
| encode/microqr-numeric | qrcode-default | default | 0.62 | -0.00 | -0.04 to 0.04 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 32.93 | 20.50 | 18.92 to 22.11 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 33.48 | 20.58 | 18.73 to 22.01 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.95 | 0.04 | -0.29 to 0.48 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.02 | 0.04 | -0.01 to 0.12 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 31.44 | 22.23 | 20.75 to 24.20 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 33.30 | 45.23 | 42.56 to 46.94 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 33.40 | 45.17 | 43.09 to 46.90 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 1.95 | 0.09 | -0.30 to 0.34 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.09 | 0.17 | 0.12 to 0.22 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 32.59 | 6.14 | 4.23 to 7.92 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 32.97 | 5.66 | 3.73 to 7.47 | |
| decode-image/microqr-numeric | codeglyphx | jit | 31.72 | 35.91 | 33.70 to 37.57 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 166.52 | 31.57 | 23.21 to 39.88 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 36.04 | 17.55 | 16.17 to 19.55 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.83 | 18.36 | 16.38 to 20.04 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.91 | 0.06 | -0.23 to 0.45 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.02 | 0.04 | -0.01 to 0.10 | |
| encode/microqr-alphanumeric | zint-default | default | 0.97 | 0.03 | 0.00 to 0.09 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 31.87 | 3.39 | 1.77 to 5.31 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 31.48 | 4.06 | 2.25 to 6.21 | |
| encode/microqr-alphanumeric | qrcoder | jit | 31.80 | 21.67 | 19.96 to 23.43 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 33.09 | 6.78 | 4.99 to 8.65 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.04 | -0.00 | -0.07 to 0.06 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 34.05 | 20.50 | 18.38 to 22.49 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 34.62 | 20.50 | 18.66 to 22.74 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.90 | 0.10 | -0.12 to 0.36 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.01 | 0.07 | 0.00 to 0.15 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 31.72 | 23.23 | 20.73 to 26.00 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 33.34 | 44.94 | 43.70 to 46.46 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 34.04 | 45.03 | 42.45 to 47.77 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.96 | 0.13 | -0.16 to 0.45 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.12 | 0.20 | 0.11 to 0.25 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 33.84 | 5.77 | 3.83 to 8.00 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 33.75 | 5.75 | 3.91 to 7.86 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 32.48 | 35.98 | 33.85 to 38.24 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 167.19 | 31.37 | 21.48 to 38.10 | |
| encode/microqr-byte | featherqr-jit | jit | 35.00 | 18.09 | 16.33 to 19.97 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 36.17 | 17.60 | 15.97 to 19.06 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.90 | 0.13 | -0.18 to 0.40 | |
| encode/microqr-byte | zxingcpp-default | default | 1.02 | 0.02 | -0.05 to 0.12 | |
| encode/microqr-byte | zint-default | default | 0.98 | 0.02 | -0.02 to 0.06 | |
| encode/microqr-byte | zxingcpp-net | jit | 31.17 | 3.99 | 2.55 to 5.44 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 31.75 | 3.78 | 2.60 to 5.06 | |
| encode/microqr-byte | qrcoder | jit | 31.65 | 22.48 | 20.84 to 24.20 | |
| encode/microqr-byte | codeglyphx | jit | 33.13 | 10.04 | 8.34 to 12.28 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.00 | 0.03 | -0.02 to 0.07 | |
| encode/microqr-byte | qrcode-default | default | 0.61 | 0.01 | -0.02 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 33.97 | 20.39 | 18.19 to 22.81 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 33.96 | 21.37 | 19.59 to 22.94 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 1.93 | 0.06 | -0.15 to 0.24 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.02 | 0.06 | 0.03 to 0.10 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 31.58 | 22.64 | 20.78 to 24.38 | |
| decode-image/microqr-byte | featherqr-jit | jit | 33.80 | 44.80 | 42.81 to 46.28 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 34.22 | 44.18 | 42.11 to 46.29 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.98 | 0.10 | -0.24 to 0.31 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.15 | 0.20 | 0.14 to 0.28 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 33.13 | 6.18 | 4.81 to 8.09 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 33.36 | 6.44 | 4.72 to 8.14 | |
| decode-image/microqr-byte | codeglyphx | jit | 31.77 | 36.30 | 34.26 to 38.08 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 168.52 | 32.87 | 25.58 to 39.34 | |
| encode/rmqr-numeric | featherqr-jit | jit | 35.43 | 23.29 | 21.63 to 25.19 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 35.58 | 23.20 | 21.63 to 25.12 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.94 | 0.04 | -0.21 to 0.28 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.02 | 0.04 | -0.01 to 0.09 | |
| encode/rmqr-numeric | zint-default | default | 0.98 | 0.02 | -0.01 to 0.07 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 31.78 | 3.61 | 2.40 to 5.16 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 31.60 | 3.75 | 2.30 to 5.46 | |
| encode/rmqr-numeric | codeglyphx | jit | 32.18 | 8.30 | 6.86 to 9.68 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 34.25 | 22.92 | 21.20 to 24.76 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 34.57 | 23.91 | 22.49 to 25.36 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.94 | 0.03 | -0.20 to 0.24 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.03 | 0.06 | 0.02 to 0.13 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 30.85 | 20.83 | 18.66 to 22.26 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 33.52 | 49.09 | 47.02 to 50.56 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 34.07 | 48.42 | 46.91 to 50.65 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.97 | 0.05 | -0.14 to 0.23 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.14 | 0.23 | 0.17 to 0.29 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 34.08 | 5.28 | 3.47 to 6.71 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 33.60 | 5.20 | 3.79 to 7.50 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 35.72 | 23.93 | 22.12 to 25.56 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.51 | 24.09 | 22.32 to 25.83 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.96 | 0.11 | -0.31 to 0.32 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.01 | 0.05 | 0.01 to 0.12 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.01 | 0.01 | -0.04 to 0.07 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 31.98 | 3.61 | 2.31 to 5.36 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 32.02 | 3.54 | 1.96 to 4.91 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 32.86 | 7.78 | 6.42 to 9.21 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 33.72 | 24.29 | 22.11 to 26.01 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 34.61 | 23.85 | 21.96 to 26.23 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.95 | 0.06 | -0.15 to 0.29 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.02 | 0.06 | 0.02 to 0.11 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 31.29 | 20.57 | 18.15 to 21.99 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 33.88 | 49.53 | 48.04 to 51.65 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 33.76 | 50.37 | 47.61 to 52.37 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.94 | 0.17 | -0.07 to 0.43 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.23 | 0.34 | 0.27 to 0.44 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 34.17 | 5.05 | 3.58 to 7.16 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 33.61 | 5.98 | 4.15 to 7.73 | |
| encode/rmqr-byte | featherqr-jit | jit | 35.39 | 25.25 | 24.17 to 27.50 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 35.66 | 25.70 | 23.53 to 27.52 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.97 | 0.16 | -0.03 to 0.31 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.06 | 0.08 | -0.01 to 0.14 | |
| encode/rmqr-byte | zint-default | default | 1.02 | 0.05 | 0.00 to 0.11 | |
| encode/rmqr-byte | zxingcpp-net | jit | 31.70 | 4.68 | 2.54 to 6.15 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 31.77 | 3.96 | 2.38 to 5.53 | |
| encode/rmqr-byte | codeglyphx | jit | 32.44 | 12.09 | 10.57 to 14.08 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 33.33 | 26.65 | 24.63 to 28.26 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 34.22 | 26.82 | 25.13 to 28.19 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.92 | 0.13 | -0.05 to 0.37 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.03 | 0.08 | 0.02 to 0.14 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 31.26 | 23.58 | 22.25 to 25.76 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 33.77 | 52.31 | 50.17 to 54.41 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 33.76 | 52.72 | 50.61 to 54.11 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.06 | 0.27 | 0.03 to 0.49 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.69 | 0.68 | 0.59 to 0.76 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 33.79 | 6.50 | 5.00 to 7.94 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 33.40 | 6.87 | 4.87 to 8.95 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 71.53 (36.26) | 71.45 (35.86) | 2.25 (0.33) | 0.81 (0.20) | 1.14 (0.13) | 1.07 (0.08) | 36.39 (4.49) | 36.35 (4.29) | 56.06 (24.65) | 53.76 (22.06) | 52.16 (22.71) | 47.05 (14.80) | 87.77 (7.50) | 1.06 (0.07) | 0.80 (0.19) | 1.60 (0.18) | 1.40 (0.16) |  |  |  |  |
| decode-matrix/qr-numeric | 61.47 (27.91) | 62.02 (28.19) | 2.19 (0.36) |  | 1.10 (0.07) |  |  |  | 47.30 (15.32) |  |  | 73.51 (41.98) | 86.25 (5.62) |  |  | 1.44 (-0.01) |  | 0.70 (0.10) | 0.99 (0.02) |  |  |
| decode-image/qr-numeric | 86.98 (52.89) | 87.72 (53.21) | 2.32 (0.36) |  | 1.40 (0.18) |  | 39.36 (6.32) | 39.17 (6.02) | 61.66 (30.15) |  |  | 84.02 (52.26) | 98.60 (15.20) |  |  | 1.69 (0.25) |  | 2.89 (2.22) | 1.67 (0.50) | 232.41 (38.43) | 3.07 (0.96) |
| encode/qr-alphanumeric | 73.84 (38.72) | 73.66 (37.83) | 2.35 (0.44) | 0.83 (0.23) | 1.17 (0.15) | 1.10 (0.12) | 36.16 (3.83) | 35.66 (3.51) | 56.62 (24.89) | 54.33 (22.38) | 52.92 (23.21) | 47.74 (15.10) | 90.59 (11.38) | 1.10 (0.08) | 0.90 (0.29) | 1.69 (0.25) | 1.49 (0.25) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 62.03 (28.04) | 62.57 (28.30) | 2.28 (0.37) |  | 1.08 (0.06) |  |  |  | 46.82 (15.03) |  |  | 73.36 (41.49) | 86.90 (2.57) |  |  | 1.45 (0.04) |  | 0.72 (0.11) | 0.99 (0.01) |  |  |
| decode-image/qr-alphanumeric | 90.12 (56.17) | 90.32 (56.58) | 2.44 (0.47) |  | 1.43 (0.16) |  | 39.22 (5.59) | 39.15 (5.91) | 63.35 (32.03) |  |  | 84.20 (51.75) | 102.02 (17.64) |  |  | 1.73 (0.28) |  | 3.41 (2.74) | 1.87 (0.65) | 236.54 (42.92) | 3.41 (1.16) |
| encode/qr-url | 73.90 (37.80) | 73.63 (38.10) | 2.66 (0.76) | 0.89 (0.27) | 1.23 (0.19) | 1.12 (0.12) | 36.26 (4.04) | 36.78 (4.79) | 57.52 (25.63) | 54.89 (22.38) | 52.63 (22.99) | 50.02 (17.39) | 91.38 (10.56) | 1.12 (0.09) | 1.02 (0.38) | 1.81 (0.34) | 1.66 (0.40) |  |  |  |  |
| decode-matrix/qr-url | 62.73 (29.48) | 63.29 (29.32) | 2.22 (0.24) |  | 1.11 (0.09) |  |  |  | 52.12 (20.61) |  |  | 78.78 (47.12) | 87.74 (5.38) |  |  | 1.49 (0.06) |  | 0.78 (0.18) | 1.01 (0.02) |  |  |
| decode-image/qr-url | 90.87 (57.48) | 90.86 (57.38) | 2.45 (0.46) |  | 1.50 (0.15) |  | 39.61 (5.83) | 39.42 (5.93) | 68.95 (37.78) |  |  | 89.51 (57.31) | 101.94 (16.91) |  |  | 1.82 (0.34) |  | 3.83 (3.13) | 1.97 (0.71) | 240.00 (43.64) | 3.64 (1.41) |
| encode/qr-unicode | 73.47 (38.04) | 73.59 (38.11) | 2.38 (0.48) | 0.87 (0.26) | 1.27 (0.25) | 1.17 (0.17) | rejected | rejected | 57.81 (25.97) | 54.10 (22.15) | 51.64 (21.91) | 53.45 (21.01) | 104.38 (23.97) | 1.13 (0.10) | rejected | 1.96 (0.52) | 1.87 (0.60) |  |  |  |  |
| decode-matrix/qr-unicode | 63.17 (29.16) | 63.33 (29.13) | 2.23 (0.27) |  | 1.13 (0.08) |  |  |  | 49.70 (17.91) |  |  | 71.76 (40.66) | 100.61 (19.14) |  |  | 1.49 (0.05) |  | 0.89 (0.29) | 1.00 (0.01) |  |  |
| decode-image/qr-unicode | 89.81 (56.51) | 90.36 (56.23) | 2.44 (0.44) |  | 1.58 (0.19) |  | 39.55 (5.81) | 39.35 (5.80) | 67.07 (35.21) |  |  | 82.70 (50.76) | 114.52 (31.29) |  |  | 1.91 (0.42) |  | 4.17 (3.45) | 2.07 (0.77) | 241.04 (47.66) | 3.95 (1.66) |
| encode/qr-wifi | 73.09 (38.09) | 73.31 (37.63) | 2.99 (1.07) | 0.86 (0.24) | 1.21 (0.18) | 1.11 (0.13) | 35.62 (3.73) | 35.62 (3.92) | 57.13 (25.63) | 54.13 (22.22) | 52.29 (23.11) | 49.71 (17.95) | 90.97 (13.51) | 1.09 (0.08) | 1.00 (0.38) | 1.79 (0.37) | 1.63 (0.39) |  |  |  |  |
| decode-matrix/qr-wifi | 62.23 (28.70) | 62.76 (29.08) | 2.24 (0.30) |  | 1.10 (0.06) |  |  |  | 52.07 (20.44) |  |  | 69.70 (38.43) | 88.28 (6.73) |  |  | 1.46 (0.03) |  | 0.78 (0.18) | 0.99 (0.01) |  |  |
| decode-image/qr-wifi | 89.51 (56.80) | 90.13 (56.75) | 2.38 (0.40) |  | 1.47 (0.16) |  | 38.59 (5.23) | 39.72 (6.82) | 69.64 (38.00) |  |  | 81.35 (49.11) | 103.08 (20.18) |  |  | 1.81 (0.33) |  | 3.75 (3.04) | 1.96 (0.72) | 237.90 (41.57) | 3.70 (1.43) |
| encode/microqr-numeric | 53.37 (18.74) | 53.79 (18.65) | 1.99 (0.07) |  | 1.05 (0.05) | 1.00 (0.02) | 35.07 (3.87) | 35.14 (4.29) |  | 52.76 (21.58) |  | 38.61 (6.41) |  | 1.01 (0.01) | 0.62 (-0.00) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 53.42 (20.50) | 54.05 (20.58) | 1.98 (0.04) |  | 1.06 (0.04) |  |  |  |  |  |  | 53.67 (22.23) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 78.53 (45.23) | 78.57 (45.17) | 2.04 (0.09) |  | 1.26 (0.17) |  | 38.73 (6.14) | 38.63 (5.66) |  |  |  | 67.63 (35.91) |  |  |  |  |  |  |  | 198.09 (31.57) |  |
| encode/microqr-alphanumeric | 53.58 (17.55) | 54.19 (18.36) | 1.97 (0.06) |  | 1.06 (0.04) | 1.00 (0.03) | 35.26 (3.39) | 35.54 (4.06) |  | 53.47 (21.67) |  | 39.87 (6.78) |  | 1.04 (-0.00) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 54.55 (20.50) | 55.11 (20.50) | 2.00 (0.10) |  | 1.08 (0.07) |  |  |  |  |  |  | 54.95 (23.23) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 78.28 (44.94) | 79.07 (45.03) | 2.08 (0.13) |  | 1.32 (0.20) |  | 39.62 (5.77) | 39.50 (5.75) |  |  |  | 68.46 (35.98) |  |  |  |  |  |  |  | 198.57 (31.37) |  |
| encode/microqr-byte | 53.09 (18.09) | 53.77 (17.60) | 2.03 (0.13) |  | 1.05 (0.02) | 1.00 (0.02) | 35.16 (3.99) | 35.52 (3.78) |  | 54.13 (22.48) |  | 43.17 (10.04) |  | 1.03 (0.03) | 0.62 (0.01) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 54.36 (20.39) | 55.33 (21.37) | 1.99 (0.06) |  | 1.08 (0.06) |  |  |  |  |  |  | 54.21 (22.64) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 78.60 (44.80) | 78.41 (44.18) | 2.08 (0.10) |  | 1.35 (0.20) |  | 39.31 (6.18) | 39.81 (6.44) |  |  |  | 68.07 (36.30) |  |  |  |  |  |  |  | 201.39 (32.87) |  |
| encode/rmqr-numeric | 58.72 (23.29) | 58.78 (23.20) | 1.98 (0.04) |  | 1.06 (0.04) | 1.00 (0.02) | 35.39 (3.61) | 35.35 (3.75) |  |  |  | 40.48 (8.30) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 57.17 (22.92) | 58.47 (23.91) | 1.96 (0.03) |  | 1.09 (0.06) |  |  |  |  |  |  | 51.67 (20.83) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 82.61 (49.09) | 82.49 (48.42) | 2.02 (0.05) |  | 1.36 (0.23) |  | 39.36 (5.28) | 38.81 (5.20) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 59.64 (23.93) | 59.60 (24.09) | 2.06 (0.11) |  | 1.07 (0.05) | 1.02 (0.01) | 35.59 (3.61) | 35.56 (3.54) |  |  |  | 40.64 (7.78) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 58.02 (24.29) | 58.47 (23.85) | 2.00 (0.06) |  | 1.08 (0.06) |  |  |  |  |  |  | 51.86 (20.57) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 83.40 (49.53) | 84.14 (50.37) | 2.11 (0.17) |  | 1.57 (0.34) |  | 39.22 (5.05) | 39.59 (5.98) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 60.65 (25.25) | 61.36 (25.70) | 2.13 (0.16) |  | 1.14 (0.08) | 1.07 (0.05) | 36.38 (4.68) | 35.73 (3.96) |  |  |  | 44.53 (12.09) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 59.98 (26.65) | 61.04 (26.82) | 2.05 (0.13) |  | 1.11 (0.08) |  |  |  |  |  |  | 54.83 (23.58) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 86.08 (52.31) | 86.48 (52.72) | 2.33 (0.27) |  | 2.37 (0.68) |  | 40.28 (6.50) | 40.27 (6.87) |  |  |  |  |  |  |  |  |  |  |  |  |  |
