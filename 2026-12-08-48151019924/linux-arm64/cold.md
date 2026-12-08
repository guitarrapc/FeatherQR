5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 37.20 | 36.23 | 34.72 to 38.60 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 37.75 | 35.67 | 34.25 to 37.63 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.03 | 0.40 | 0.03 to 0.80 | |
| encode/qr-numeric | fast_qr-default | default | 0.64 | 0.22 | 0.18 to 0.26 | |
| encode/qr-numeric | zxingcpp-default | default | 1.06 | 0.11 | 0.06 to 0.18 | |
| encode/qr-numeric | zint-default | default | 1.01 | 0.08 | 0.02 to 0.14 | |
| encode/qr-numeric | zxingcpp-net | jit | 33.68 | 3.73 | 2.24 to 5.78 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 33.18 | 4.41 | 2.93 to 5.91 | |
| encode/qr-numeric | zxing-net | jit | 33.04 | 24.83 | 23.11 to 27.03 | |
| encode/qr-numeric | qrcoder | jit | 33.57 | 21.93 | 20.07 to 23.69 | |
| encode/qr-numeric | qrcodegenerator | jit | 31.55 | 22.48 | 20.96 to 23.82 | |
| encode/qr-numeric | codeglyphx | jit | 34.01 | 15.15 | 13.56 to 16.40 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.07 | 10.29 | 6.16 to 16.82 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.07 | 0.01 to 0.13 | |
| encode/qr-numeric | qrcode-default | default | 0.65 | 0.18 | 0.13 to 0.23 | |
| encode/qr-numeric | gozxing-default | default | 1.46 | 0.18 | 0.11 to 0.28 | |
| encode/qr-numeric | go-qrcode-default | default | 1.28 | 0.16 | 0.09 to 0.25 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 36.27 | 28.01 | 26.01 to 29.82 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 36.48 | 28.70 | 26.56 to 30.74 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.95 | 0.33 | 0.10 to 0.54 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.63 | 0.09 | 0.04 to 0.14 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.08 | 0.07 | 0.02 to 0.12 | |
| decode-matrix/qr-numeric | zxing-net | jit | 33.14 | 15.94 | 13.60 to 16.97 | |
| decode-matrix/qr-numeric | codeglyphx | jit | 33.21 | 43.05 | 41.36 to 45.40 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.19 | 4.65 | -0.46 to 10.58 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.02 | 0.01 | -0.05 to 0.06 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.49 | 0.00 | -0.07 to 0.11 | |
| decode-image/qr-numeric | featherqr-jit | jit | 35.30 | 53.59 | 51.46 to 55.38 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 35.89 | 53.06 | 51.06 to 55.27 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.05 | 0.47 | 0.19 to 1.10 | |
| decode-image/qr-numeric | rqrr-default | default | 0.70 | 2.24 | 2.19 to 2.27 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.25 | 0.22 | 0.15 to 0.26 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 35.86 | 5.81 | 3.90 to 7.28 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 35.90 | 6.38 | 4.54 to 8.20 | |
| decode-image/qr-numeric | zxing-net | jit | 33.78 | 30.65 | 28.78 to 32.22 | |
| decode-image/qr-numeric | codeglyphx | jit | 34.05 | 52.69 | 50.82 to 55.78 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.29 | 40.26 | 34.28 to 48.25 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.62 | 14.78 | 7.24 to 20.50 | |
| decode-image/qr-numeric | quirc-default | default | 1.21 | 0.53 | 0.45 to 0.67 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.23 | 1.02 | 0.79 to 1.22 | |
| decode-image/qr-numeric | gozxing-default | default | 1.48 | 0.26 | 0.14 to 0.38 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 37.34 | 38.17 | 36.13 to 41.11 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 37.56 | 38.39 | 36.84 to 39.88 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.02 | 0.38 | -0.13 to 1.11 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.65 | 0.25 | 0.20 to 0.29 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.07 | 0.15 | 0.10 to 0.21 | |
| encode/qr-alphanumeric | zint-default | default | 1.03 | 0.11 | 0.08 to 0.16 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 33.42 | 4.28 | 2.35 to 5.75 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 33.18 | 4.91 | 3.05 to 6.47 | |
| encode/qr-alphanumeric | zxing-net | jit | 33.10 | 24.80 | 23.72 to 26.00 | |
| encode/qr-alphanumeric | qrcoder | jit | 33.04 | 21.92 | 20.06 to 23.88 | |
| encode/qr-alphanumeric | qrcodegenerator | jit | 30.70 | 23.28 | 21.65 to 24.81 | |
| encode/qr-alphanumeric | codeglyphx | jit | 33.32 | 15.91 | 14.16 to 17.07 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 81.67 | 11.52 | 6.24 to 15.40 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.04 | 0.07 | 0.03 to 0.11 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.64 | 0.28 | 0.25 to 0.31 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.47 | 0.24 | 0.15 to 0.34 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.27 | 0.27 | 0.18 to 0.33 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 35.29 | 29.79 | 26.82 to 32.07 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 36.09 | 28.29 | 26.11 to 30.51 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.96 | 0.30 | -0.12 to 0.80 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.64 | 0.14 | 0.06 to 0.19 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.09 | 0.09 | -0.02 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-net | jit | 32.69 | 15.80 | 13.37 to 18.88 | |
| decode-matrix/qr-alphanumeric | codeglyphx | jit | 32.73 | 42.76 | 40.18 to 44.84 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.65 | 5.31 | -1.15 to 13.13 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.02 | 0.01 | -0.06 to 0.05 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.46 | 0.03 | -0.06 to 0.09 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 35.72 | 56.74 | 54.64 to 58.38 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 36.43 | 56.32 | 54.45 to 59.11 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.12 | 0.46 | -0.03 to 1.26 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.72 | 2.75 | 2.69 to 2.81 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.31 | 0.15 | 0.10 to 0.22 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 34.57 | 6.53 | 4.20 to 8.55 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 35.06 | 6.80 | 4.05 to 8.90 | |
| decode-image/qr-alphanumeric | zxing-net | jit | 33.55 | 32.63 | 30.56 to 35.13 | |
| decode-image/qr-alphanumeric | codeglyphx | jit | 34.58 | 52.37 | 50.79 to 54.82 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 202.78 | 41.64 | 33.47 to 53.13 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.09 | 16.47 | 10.94 to 23.00 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.25 | 0.66 | 0.59 to 0.71 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.26 | 1.18 | 1.08 to 1.26 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.46 | 0.31 | 0.24 to 0.45 | |
| encode/qr-url | featherqr-jit | jit | 37.21 | 38.64 | 36.93 to 40.40 | |
| encode/qr-url | featherqr-jit-noavx | jit | 37.40 | 37.66 | 36.27 to 39.76 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 1.98 | 0.81 | 0.48 to 1.20 | |
| encode/qr-url | fast_qr-default | default | 0.64 | 0.25 | 0.20 to 0.30 | |
| encode/qr-url | zxingcpp-default | default | 1.06 | 0.18 | 0.13 to 0.22 | |
| encode/qr-url | zint-default | default | 1.02 | 0.13 | 0.07 to 0.21 | |
| encode/qr-url | zxingcpp-net | jit | 33.71 | 4.77 | 3.64 to 6.39 | |
| encode/qr-url | zxingcpp-net-own | jit | 33.79 | 4.87 | 2.90 to 6.09 | |
| encode/qr-url | zxing-net | jit | 33.83 | 25.36 | 23.00 to 26.86 | |
| encode/qr-url | qrcoder | jit | 33.68 | 22.42 | 20.69 to 23.72 | |
| encode/qr-url | qrcodegenerator | jit | 31.19 | 23.51 | 21.69 to 24.66 | |
| encode/qr-url | codeglyphx | jit | 34.14 | 17.64 | 16.51 to 18.96 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.74 | 10.85 | 4.38 to 16.41 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | 0.11 | 0.05 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.64 | 0.38 | 0.34 to 0.43 | |
| encode/qr-url | gozxing-default | default | 1.45 | 0.36 | 0.27 to 0.47 | |
| encode/qr-url | go-qrcode-default | default | 1.27 | 0.39 | 0.30 to 0.46 | |
| decode-matrix/qr-url | featherqr-jit | jit | 36.18 | 28.82 | 27.17 to 31.06 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 36.00 | 29.63 | 27.67 to 31.25 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 1.98 | 0.35 | 0.07 to 0.60 | |
| decode-matrix/qr-url | rqrr-default | default | 0.62 | 0.19 | 0.14 to 0.23 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.08 | 0.07 | 0.01 to 0.13 | |
| decode-matrix/qr-url | zxing-net | jit | 33.77 | 20.66 | 19.11 to 22.75 | |
| decode-matrix/qr-url | codeglyphx | jit | 33.36 | 47.55 | 45.72 to 49.13 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.14 | 5.32 | 0.52 to 11.11 | |
| decode-matrix/qr-url | quirc-default | default | 1.01 | 0.02 | -0.04 to 0.08 | |
| decode-matrix/qr-url | gozxing-default | default | 1.47 | 0.03 | -0.07 to 0.13 | |
| decode-image/qr-url | featherqr-jit | jit | 35.78 | 57.74 | 55.50 to 59.00 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 36.01 | 57.41 | 55.72 to 58.85 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.07 | 0.53 | 0.29 to 1.43 | |
| decode-image/qr-url | rqrr-default | default | 0.73 | 3.12 | 3.08 to 3.17 | |
| decode-image/qr-url | zxingcpp-default | default | 1.35 | 0.16 | 0.10 to 0.22 | |
| decode-image/qr-url | zxingcpp-net | jit | 35.47 | 6.45 | 4.71 to 7.74 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 35.30 | 6.08 | 4.16 to 7.84 | |
| decode-image/qr-url | zxing-net | jit | 33.33 | 38.16 | 36.32 to 40.01 | |
| decode-image/qr-url | codeglyphx | jit | 34.37 | 57.43 | 55.81 to 59.19 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 200.17 | 43.89 | 35.65 to 52.30 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.79 | 19.85 | 13.18 to 25.16 | |
| decode-image/qr-url | quirc-default | default | 1.29 | 0.74 | 0.65 to 0.79 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.45 | 1.32 to 1.54 | |
| decode-image/qr-url | gozxing-default | default | 1.49 | 0.33 | 0.25 to 0.41 | |
| encode/qr-unicode | featherqr-jit | jit | 37.22 | 38.14 | 36.19 to 39.86 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 37.39 | 38.37 | 35.25 to 40.46 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.05 | 0.40 | 0.01 to 1.10 | |
| encode/qr-unicode | fast_qr-default | default | 0.64 | 0.29 | 0.24 to 0.33 | |
| encode/qr-unicode | zxingcpp-default | default | 1.09 | 0.22 | 0.17 to 0.28 | |
| encode/qr-unicode | zint-default | default | 1.03 | 0.17 | 0.10 to 0.23 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | jit | 34.10 | 26.22 | 24.78 to 27.75 | |
| encode/qr-unicode | qrcoder | jit | 34.56 | 22.29 | 20.85 to 23.85 | |
| encode/qr-unicode | qrcodegenerator | jit | 31.36 | 22.43 | 21.35 to 24.26 | |
| encode/qr-unicode | codeglyphx | jit | 34.84 | 20.77 | 19.44 to 21.96 | |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.54 | 28.67 | 19.19 to 36.07 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.08 | 0.03 to 0.15 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.49 | 0.50 | 0.40 to 0.60 | |
| encode/qr-unicode | go-qrcode-default | default | 1.28 | 0.59 | 0.52 to 0.67 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 36.02 | 30.27 | 28.16 to 32.32 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 36.29 | 30.05 | 28.35 to 31.96 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.03 | 0.36 | 0.00 to 0.77 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.66 | 0.27 | 0.23 to 0.33 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.08 | 0.09 | 0.02 to 0.13 | |
| decode-matrix/qr-unicode | zxing-net | jit | 33.32 | 18.45 | 16.71 to 20.12 | |
| decode-matrix/qr-unicode | codeglyphx | jit | 33.31 | 40.67 | 39.03 to 42.56 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.60 | 19.56 | 13.80 to 24.12 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.03 | 0.02 | -0.04 to 0.06 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.47 | 0.04 | -0.05 to 0.15 | |
| decode-image/qr-unicode | featherqr-jit | jit | 36.50 | 57.11 | 55.09 to 59.39 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 36.64 | 57.87 | 55.87 to 59.76 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.13 | 0.41 | 0.23 to 0.75 | |
| decode-image/qr-unicode | rqrr-default | default | 0.76 | 3.48 | 3.44 to 3.55 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.43 | 0.20 | 0.12 to 0.27 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 36.40 | 5.12 | 3.19 to 7.46 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 36.74 | 5.36 | 3.03 to 6.67 | |
| decode-image/qr-unicode | zxing-net | jit | 33.87 | 36.91 | 34.68 to 38.89 | |
| decode-image/qr-unicode | codeglyphx | jit | 34.59 | 51.93 | 49.13 to 53.74 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.80 | 50.55 | 42.96 to 57.96 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.15 | 30.80 | 24.90 to 36.88 | |
| decode-image/qr-unicode | quirc-default | default | 1.34 | 0.81 | 0.72 to 0.87 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.35 | 1.74 | 1.63 to 1.87 | |
| decode-image/qr-unicode | gozxing-default | default | 1.52 | 0.45 | 0.33 to 0.57 | |
| encode/qr-wifi | featherqr-jit | jit | 37.69 | 38.88 | 37.36 to 41.29 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 37.93 | 38.11 | 36.78 to 40.31 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.99 | 0.73 | 0.50 to 1.31 | |
| encode/qr-wifi | fast_qr-default | default | 0.65 | 0.29 | 0.20 to 0.35 | |
| encode/qr-wifi | zxingcpp-default | default | 1.11 | 0.18 | 0.09 to 0.27 | |
| encode/qr-wifi | zint-default | default | 1.05 | 0.14 | 0.07 to 0.23 | |
| encode/qr-wifi | zxingcpp-net | jit | 34.32 | 4.81 | 2.93 to 6.29 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 34.41 | 4.29 | 2.53 to 6.46 | |
| encode/qr-wifi | zxing-net | jit | 34.00 | 26.75 | 24.50 to 29.17 | |
| encode/qr-wifi | qrcoder | jit | 34.99 | 23.01 | 20.34 to 25.90 | |
| encode/qr-wifi | qrcodegenerator | jit | 31.99 | 23.64 | 21.55 to 25.95 | |
| encode/qr-wifi | codeglyphx | jit | 34.99 | 17.93 | 16.08 to 20.98 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.07 | 12.10 | 4.66 to 18.36 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.08 | 0.08 | 0.03 to 0.17 | |
| encode/qr-wifi | qrcode-default | default | 0.66 | 0.38 | 0.32 to 0.43 | |
| encode/qr-wifi | gozxing-default | default | 1.52 | 0.33 | 0.21 to 0.46 | |
| encode/qr-wifi | go-qrcode-default | default | 1.32 | 0.40 | 0.26 to 0.52 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 36.08 | 28.95 | 26.68 to 32.21 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 36.69 | 28.37 | 25.99 to 32.95 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.27 | 0.23 | -0.47 to 0.98 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.68 | 0.21 | 0.11 to 0.29 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.13 | 0.08 | -0.04 to 0.19 | |
| decode-matrix/qr-wifi | zxing-net | jit | 33.35 | 22.16 | 18.34 to 24.20 | |
| decode-matrix/qr-wifi | codeglyphx | jit | 33.64 | 38.87 | 37.34 to 41.76 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.39 | 7.41 | 0.94 to 15.01 | |
| decode-matrix/qr-wifi | quirc-default | default | 1.03 | 0.02 | -0.05 to 0.15 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.47 | 0.03 | -0.04 to 0.10 | |
| decode-image/qr-wifi | featherqr-jit | jit | 36.69 | 56.66 | 54.14 to 61.02 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 36.40 | 56.86 | 53.79 to 60.30 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.19 | 0.56 | -0.17 to 1.16 | |
| decode-image/qr-wifi | rqrr-default | default | 0.73 | 3.09 | 3.03 to 3.17 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.35 | 0.16 | 0.10 to 0.22 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 35.24 | 6.27 | 3.78 to 7.91 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 36.03 | 5.64 | 3.93 to 8.02 | |
| decode-image/qr-wifi | zxing-net | jit | 34.20 | 38.09 | 35.71 to 40.77 | |
| decode-image/qr-wifi | codeglyphx | jit | 35.03 | 49.66 | 46.81 to 52.38 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.35 | 45.96 | 36.94 to 55.42 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.73 | 17.98 | 9.30 to 24.09 | |
| decode-image/qr-wifi | quirc-default | default | 1.31 | 0.73 | 0.66 to 0.78 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.28 | 1.48 | 1.38 to 1.60 | |
| decode-image/qr-wifi | gozxing-default | default | 1.55 | 0.34 | 0.21 to 0.43 | |
| encode/microqr-numeric | featherqr-jit | jit | 38.13 | 18.04 | 15.64 to 19.80 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 38.48 | 18.29 | 15.61 to 20.93 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.09 | 0.06 | -0.35 to 0.36 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.07 | 0.06 | -0.06 to 0.12 | |
| encode/microqr-numeric | zint-default | default | 1.03 | 0.02 | -0.03 to 0.09 | |
| encode/microqr-numeric | zxingcpp-net | jit | 33.75 | 4.21 | 2.17 to 5.96 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 33.64 | 3.44 | 1.50 to 5.37 | |
| encode/microqr-numeric | qrcoder | jit | 34.75 | 20.61 | 17.85 to 23.97 | |
| encode/microqr-numeric | codeglyphx | jit | 35.70 | 6.26 | 3.30 to 8.61 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | -0.00 | -0.05 to 0.06 | |
| encode/microqr-numeric | qrcode-default | default | 0.65 | 0.01 | -0.03 to 0.05 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 35.35 | 20.90 | 18.86 to 22.72 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 36.03 | 20.43 | 18.93 to 21.95 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 1.98 | 0.06 | -0.25 to 0.31 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.07 | 0.07 | 0.03 to 0.12 | |
| decode-matrix/microqr-numeric | codeglyphx | jit | 32.88 | 23.33 | 22.13 to 24.55 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 35.28 | 45.50 | 44.07 to 47.48 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 35.58 | 45.16 | 43.29 to 46.83 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.04 | 0.08 | -0.37 to 0.40 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.14 | 0.20 | 0.13 to 0.28 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 34.76 | 6.36 | 4.84 to 7.90 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 35.90 | 4.89 | 3.69 to 6.32 | |
| decode-image/microqr-numeric | codeglyphx | jit | 33.73 | 35.70 | 34.53 to 37.07 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 171.17 | 32.99 | 26.13 to 39.43 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 37.05 | 18.66 | 16.67 to 19.88 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 37.47 | 18.53 | 16.66 to 20.98 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.96 | 0.11 | -0.20 to 0.31 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.05 | 0.05 | -0.04 to 0.13 | |
| encode/microqr-alphanumeric | zint-default | default | 1.03 | 0.03 | -0.03 to 0.08 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 33.65 | 3.27 | 2.16 to 4.85 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 33.20 | 3.73 | 2.58 to 5.14 | |
| encode/microqr-alphanumeric | qrcoder | jit | 33.71 | 21.02 | 19.51 to 22.72 | |
| encode/microqr-alphanumeric | codeglyphx | jit | 34.42 | 7.01 | 5.90 to 8.36 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.03 | -0.04 to 0.08 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 35.10 | 20.39 | 18.84 to 22.20 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.48 | 20.82 | 18.84 to 22.48 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.96 | 0.06 | -0.09 to 0.24 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.05 | 0.07 | 0.02 to 0.12 | |
| decode-matrix/microqr-alphanumeric | codeglyphx | jit | 32.40 | 23.20 | 21.71 to 24.89 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 34.93 | 45.50 | 43.91 to 47.41 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.56 | 45.18 | 43.61 to 47.47 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.94 | 0.13 | -0.09 to 0.25 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.16 | 0.21 | 0.13 to 0.28 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 34.86 | 6.05 | 4.60 to 7.46 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 34.92 | 6.26 | 4.67 to 7.66 | |
| decode-image/microqr-alphanumeric | codeglyphx | jit | 33.39 | 36.65 | 33.75 to 38.75 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 171.36 | 32.00 | 22.04 to 38.04 | |
| encode/microqr-byte | featherqr-jit | jit | 36.77 | 18.41 | 16.66 to 19.50 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 37.49 | 17.97 | 16.48 to 19.40 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 1.96 | 0.06 | -0.07 to 0.22 | |
| encode/microqr-byte | zxingcpp-default | default | 1.05 | 0.05 | -0.01 to 0.09 | |
| encode/microqr-byte | zint-default | default | 1.02 | 0.03 | -0.02 to 0.09 | |
| encode/microqr-byte | zxingcpp-net | jit | 33.07 | 3.62 | 2.13 to 5.15 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 33.63 | 3.62 | 2.30 to 5.38 | |
| encode/microqr-byte | qrcoder | jit | 33.51 | 22.82 | 21.29 to 24.12 | |
| encode/microqr-byte | codeglyphx | jit | 34.52 | 10.69 | 9.36 to 11.62 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | -0.00 | -0.04 to 0.05 | |
| encode/microqr-byte | qrcode-default | default | 0.64 | 0.01 | -0.03 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 35.62 | 20.56 | 18.89 to 22.26 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 36.14 | 21.03 | 19.38 to 23.50 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.01 | 0.07 | -0.17 to 0.50 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.07 | 0.05 | -0.00 to 0.09 | |
| decode-matrix/microqr-byte | codeglyphx | jit | 32.77 | 23.20 | 21.71 to 25.13 | |
| decode-image/microqr-byte | featherqr-jit | jit | 35.79 | 45.86 | 44.64 to 48.09 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 35.80 | 44.41 | 42.77 to 46.46 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 1.95 | 0.19 | -0.05 to 0.45 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.17 | 0.20 | 0.14 to 0.28 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 35.37 | 6.27 | 4.87 to 7.85 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 35.30 | 5.93 | 4.31 to 7.49 | |
| decode-image/microqr-byte | codeglyphx | jit | 33.86 | 36.15 | 34.27 to 38.39 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 171.66 | 34.88 | 28.21 to 41.76 | |
| encode/rmqr-numeric | featherqr-jit | jit | 37.30 | 23.56 | 21.76 to 25.15 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 38.69 | 23.12 | 21.39 to 25.14 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.96 | 0.12 | -0.09 to 0.32 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.05 | 0.04 | -0.04 to 0.13 | |
| encode/rmqr-numeric | zint-default | default | 1.02 | 0.02 | -0.03 to 0.10 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 34.08 | 4.09 | 2.03 to 5.43 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 34.24 | 3.48 | 1.36 to 5.32 | |
| encode/rmqr-numeric | codeglyphx | jit | 34.45 | 8.05 | 6.54 to 9.86 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 35.44 | 24.61 | 22.27 to 26.94 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 36.19 | 24.11 | 21.66 to 26.31 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.09 | 0.06 | -0.76 to 0.80 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.06 | 0.10 | -0.00 to 0.20 | |
| decode-matrix/rmqr-numeric | codeglyphx | jit | 33.42 | 19.94 | 18.52 to 21.89 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 35.56 | 49.79 | 47.03 to 51.95 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 35.76 | 49.87 | 47.98 to 51.86 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.99 | 0.11 | -0.16 to 0.28 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.19 | 0.22 | 0.14 to 0.30 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 35.28 | 6.53 | 3.97 to 8.12 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 35.24 | 6.30 | 4.06 to 7.82 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 37.43 | 23.28 | 21.84 to 25.47 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 38.05 | 23.83 | 21.88 to 25.69 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.01 | 0.13 | -0.08 to 0.27 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.06 | 0.06 | -0.02 to 0.14 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.02 | 0.03 | -0.02 to 0.10 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 34.19 | 4.51 | 2.79 to 5.93 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.22 | 4.11 | 1.26 to 5.73 | |
| encode/rmqr-alphanumeric | codeglyphx | jit | 34.53 | 7.57 | 6.25 to 9.39 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 35.21 | 24.89 | 23.34 to 26.41 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.01 | 23.93 | 22.76 to 26.39 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.00 | 0.02 | -0.25 to 0.18 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.06 | 0.08 | 0.03 to 0.16 | |
| decode-matrix/rmqr-alphanumeric | codeglyphx | jit | 32.62 | 21.04 | 19.48 to 22.41 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 34.88 | 50.23 | 48.77 to 53.11 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.49 | 50.17 | 48.20 to 51.93 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.00 | 0.07 | -0.09 to 0.29 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.29 | 0.33 | 0.26 to 0.40 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 35.59 | 5.93 | 4.66 to 7.25 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.98 | 6.12 | 4.71 to 7.53 | |
| encode/rmqr-byte | featherqr-jit | jit | 37.39 | 25.48 | 23.41 to 27.24 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 37.38 | 25.82 | 23.93 to 27.64 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.99 | 0.20 | -0.01 to 0.43 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.04 | 0.09 | 0.03 to 0.18 | |
| encode/rmqr-byte | zint-default | default | 1.02 | 0.05 | 0.01 to 0.12 | |
| encode/rmqr-byte | zxingcpp-net | jit | 33.44 | 4.47 | 2.85 to 6.14 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 33.37 | 4.43 | 2.99 to 5.76 | |
| encode/rmqr-byte | codeglyphx | jit | 34.00 | 13.22 | 11.28 to 14.48 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 35.76 | 26.68 | 25.09 to 28.48 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 35.90 | 26.60 | 25.14 to 28.45 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.97 | 0.16 | -0.11 to 0.40 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.08 | 0.10 | 0.05 to 0.14 | |
| decode-matrix/rmqr-byte | codeglyphx | jit | 32.58 | 23.68 | 22.38 to 24.94 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 35.25 | 52.90 | 50.88 to 54.52 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 35.24 | 53.74 | 50.52 to 55.88 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.11 | 0.36 | 0.08 to 1.21 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.73 | 0.71 | 0.64 to 0.78 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 35.07 | 6.58 | 4.32 to 8.75 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 35.13 | 6.74 | 4.58 to 8.59 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 73.42 (36.23) | 73.42 (35.67) | 2.43 (0.40) | 0.86 (0.22) | 1.17 (0.11) | 1.09 (0.08) | 37.41 (3.73) | 37.60 (4.41) | 57.87 (24.83) | 55.49 (21.93) | 54.03 (22.48) | 49.16 (15.15) | 93.36 (10.29) | 1.12 (0.07) | 0.83 (0.18) | 1.64 (0.18) | 1.45 (0.16) |  |  |  |  |
| decode-matrix/qr-numeric | 64.27 (28.01) | 65.17 (28.70) | 2.28 (0.33) |  | 1.15 (0.07) |  |  |  | 49.08 (15.94) |  |  | 76.25 (43.05) | 89.84 (4.65) |  |  | 1.50 (0.00) |  | 0.72 (0.09) | 1.03 (0.01) |  |  |
| decode-image/qr-numeric | 88.89 (53.59) | 88.95 (53.06) | 2.52 (0.47) |  | 1.47 (0.22) |  | 41.67 (5.81) | 42.28 (6.38) | 64.43 (30.65) |  |  | 86.74 (52.69) | 104.39 (14.78) |  |  | 1.74 (0.26) |  | 2.93 (2.24) | 1.73 (0.53) | 241.55 (40.26) | 3.24 (1.02) |
| encode/qr-alphanumeric | 75.52 (38.17) | 75.95 (38.39) | 2.39 (0.38) | 0.90 (0.25) | 1.22 (0.15) | 1.13 (0.11) | 37.70 (4.28) | 38.09 (4.91) | 57.90 (24.80) | 54.96 (21.92) | 53.97 (23.28) | 49.22 (15.91) | 93.19 (11.52) | 1.11 (0.07) | 0.92 (0.28) | 1.71 (0.24) | 1.53 (0.27) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 65.08 (29.79) | 64.38 (28.29) | 2.26 (0.30) |  | 1.18 (0.09) |  |  |  | 48.49 (15.80) |  |  | 75.49 (42.76) | 89.96 (5.31) |  |  | 1.49 (0.03) |  | 0.78 (0.14) | 1.03 (0.01) |  |  |
| decode-image/qr-alphanumeric | 92.45 (56.74) | 92.75 (56.32) | 2.58 (0.46) |  | 1.46 (0.15) |  | 41.10 (6.53) | 41.86 (6.80) | 66.18 (32.63) |  |  | 86.95 (52.37) | 104.56 (16.47) |  |  | 1.77 (0.31) |  | 3.47 (2.75) | 1.91 (0.66) | 244.41 (41.64) | 3.44 (1.18) |
| encode/qr-url | 75.84 (38.64) | 75.05 (37.66) | 2.79 (0.81) | 0.89 (0.25) | 1.24 (0.18) | 1.15 (0.13) | 38.47 (4.77) | 38.66 (4.87) | 59.18 (25.36) | 56.10 (22.42) | 54.70 (23.51) | 51.78 (17.64) | 93.60 (10.85) | 1.16 (0.11) | 1.03 (0.38) | 1.81 (0.36) | 1.66 (0.39) |  |  |  |  |
| decode-matrix/qr-url | 65.00 (28.82) | 65.64 (29.63) | 2.33 (0.35) |  | 1.15 (0.07) |  |  |  | 54.44 (20.66) |  |  | 80.91 (47.55) | 91.46 (5.32) |  |  | 1.51 (0.03) |  | 0.81 (0.19) | 1.03 (0.02) |  |  |
| decode-image/qr-url | 93.52 (57.74) | 93.42 (57.41) | 2.60 (0.53) |  | 1.51 (0.16) |  | 41.92 (6.45) | 41.39 (6.08) | 71.50 (38.16) |  |  | 91.81 (57.43) | 107.64 (19.85) |  |  | 1.83 (0.33) |  | 3.85 (3.12) | 2.03 (0.74) | 244.06 (43.89) | 3.74 (1.45) |
| encode/qr-unicode | 75.36 (38.14) | 75.75 (38.37) | 2.45 (0.40) | 0.94 (0.29) | 1.31 (0.22) | 1.20 (0.17) | rejected | rejected | 60.32 (26.22) | 56.86 (22.29) | 53.79 (22.43) | 55.61 (20.77) | 111.21 (28.67) | 1.15 (0.08) | rejected | 1.99 (0.50) | 1.86 (0.59) |  |  |  |  |
| decode-matrix/qr-unicode | 66.30 (30.27) | 66.35 (30.05) | 2.39 (0.36) |  | 1.17 (0.09) |  |  |  | 51.77 (18.45) |  |  | 73.98 (40.67) | 106.16 (19.56) |  |  | 1.51 (0.04) |  | 0.93 (0.27) | 1.05 (0.02) |  |  |
| decode-image/qr-unicode | 93.62 (57.11) | 94.51 (57.87) | 2.53 (0.41) |  | 1.62 (0.20) |  | 41.52 (5.12) | 42.11 (5.36) | 70.78 (36.91) |  |  | 86.52 (51.93) | 117.95 (30.80) |  |  | 1.97 (0.45) |  | 4.24 (3.48) | 2.14 (0.81) | 252.34 (50.55) | 4.09 (1.74) |
| encode/qr-wifi | 76.57 (38.88) | 76.04 (38.11) | 2.72 (0.73) | 0.94 (0.29) | 1.29 (0.18) | 1.18 (0.14) | 39.13 (4.81) | 38.70 (4.29) | 60.75 (26.75) | 58.00 (23.01) | 55.63 (23.64) | 52.93 (17.93) | 96.17 (12.10) | 1.16 (0.08) | 1.04 (0.38) | 1.86 (0.33) | 1.72 (0.40) |  |  |  |  |
| decode-matrix/qr-wifi | 65.03 (28.95) | 65.07 (28.37) | 2.51 (0.23) |  | 1.21 (0.08) |  |  |  | 55.51 (22.16) |  |  | 72.51 (38.87) | 92.81 (7.41) |  |  | 1.50 (0.03) |  | 0.88 (0.21) | 1.05 (0.02) |  |  |
| decode-image/qr-wifi | 93.35 (56.66) | 93.26 (56.86) | 2.75 (0.56) |  | 1.51 (0.16) |  | 41.51 (6.27) | 41.68 (5.64) | 72.29 (38.09) |  |  | 84.68 (49.66) | 106.72 (17.98) |  |  | 1.89 (0.34) |  | 3.82 (3.09) | 2.04 (0.73) | 247.31 (45.96) | 3.76 (1.48) |
| encode/microqr-numeric | 56.17 (18.04) | 56.77 (18.29) | 2.15 (0.06) |  | 1.13 (0.06) | 1.05 (0.02) | 37.95 (4.21) | 37.08 (3.44) |  | 55.36 (20.61) |  | 41.95 (6.26) |  | 1.07 (-0.00) | 0.66 (0.01) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 56.25 (20.90) | 56.45 (20.43) | 2.04 (0.06) |  | 1.14 (0.07) |  |  |  |  |  |  | 56.20 (23.33) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 80.78 (45.50) | 80.75 (45.16) | 2.11 (0.08) |  | 1.34 (0.20) |  | 41.12 (6.36) | 40.79 (4.89) |  |  |  | 69.43 (35.70) |  |  |  |  |  |  |  | 204.15 (32.99) |  |
| encode/microqr-alphanumeric | 55.71 (18.66) | 56.01 (18.53) | 2.06 (0.11) |  | 1.10 (0.05) | 1.05 (0.03) | 36.92 (3.27) | 36.93 (3.73) |  | 54.73 (21.02) |  | 41.43 (7.01) |  | 1.09 (0.03) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 55.49 (20.39) | 56.29 (20.82) | 2.03 (0.06) |  | 1.12 (0.07) |  |  |  |  |  |  | 55.60 (23.20) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 80.43 (45.50) | 80.75 (45.18) | 2.07 (0.13) |  | 1.37 (0.21) |  | 40.91 (6.05) | 41.18 (6.26) |  |  |  | 70.04 (36.65) |  |  |  |  |  |  |  | 203.36 (32.00) |  |
| encode/microqr-byte | 55.18 (18.41) | 55.46 (17.97) | 2.02 (0.06) |  | 1.10 (0.05) | 1.05 (0.03) | 36.70 (3.62) | 37.25 (3.62) |  | 56.33 (22.82) |  | 45.21 (10.69) |  | 1.05 (-0.00) | 0.65 (0.01) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 56.18 (20.56) | 57.17 (21.03) | 2.08 (0.07) |  | 1.12 (0.05) |  |  |  |  |  |  | 55.97 (23.20) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 81.65 (45.86) | 80.21 (44.41) | 2.14 (0.19) |  | 1.38 (0.20) |  | 41.64 (6.27) | 41.23 (5.93) |  |  |  | 70.01 (36.15) |  |  |  |  |  |  |  | 206.54 (34.88) |  |
| encode/rmqr-numeric | 60.86 (23.56) | 61.81 (23.12) | 2.07 (0.12) |  | 1.09 (0.04) | 1.04 (0.02) | 38.16 (4.09) | 37.72 (3.48) |  |  |  | 42.50 (8.05) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 60.05 (24.61) | 60.29 (24.11) | 2.15 (0.06) |  | 1.16 (0.10) |  |  |  |  |  |  | 53.36 (19.94) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 85.35 (49.79) | 85.63 (49.87) | 2.10 (0.11) |  | 1.40 (0.22) |  | 41.81 (6.53) | 41.54 (6.30) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 60.71 (23.28) | 61.88 (23.83) | 2.14 (0.13) |  | 1.12 (0.06) | 1.05 (0.03) | 38.71 (4.51) | 38.33 (4.11) |  |  |  | 42.11 (7.57) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 60.10 (24.89) | 59.94 (23.93) | 2.02 (0.02) |  | 1.14 (0.08) |  |  |  |  |  |  | 53.66 (21.04) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 85.11 (50.23) | 85.65 (50.17) | 2.07 (0.07) |  | 1.61 (0.33) |  | 41.52 (5.93) | 41.10 (6.12) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 62.87 (25.48) | 63.20 (25.82) | 2.19 (0.20) |  | 1.13 (0.09) | 1.07 (0.05) | 37.91 (4.47) | 37.80 (4.43) |  |  |  | 47.23 (13.22) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 62.44 (26.68) | 62.50 (26.60) | 2.13 (0.16) |  | 1.18 (0.10) |  |  |  |  |  |  | 56.27 (23.68) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 88.15 (52.90) | 88.99 (53.74) | 2.47 (0.36) |  | 2.45 (0.71) |  | 41.65 (6.58) | 41.86 (6.74) |  |  |  |  |  |  |  |  |  |  |  |  |  |
