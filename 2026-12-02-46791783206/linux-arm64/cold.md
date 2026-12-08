5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 36.72 | 36.72 | 33.84 to 42.32 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 37.46 | 36.52 | 32.77 to 43.26 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.04 | 0.50 | -0.19 to 1.05 | |
| encode/qr-numeric | fast_qr-default | default | 0.65 | 0.20 | 0.14 to 0.28 | |
| encode/qr-numeric | zxingcpp-default | default | 1.09 | 0.11 | 0.02 to 0.21 | |
| encode/qr-numeric | zint-default | default | 1.07 | 0.06 | -0.01 to 0.15 | |
| encode/qr-numeric | zxingcpp-net | jit | 33.82 | 4.07 | 0.63 to 7.12 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 33.54 | 4.30 | 0.85 to 8.34 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.29 | 7.48 | -0.28 to 20.63 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.03 | -0.04 to 0.12 | |
| encode/qr-numeric | qrcode-default | default | 0.65 | 0.18 | 0.12 to 0.26 | |
| encode/qr-numeric | gozxing-default | default | 1.49 | 0.19 | 0.05 to 0.31 | |
| encode/qr-numeric | go-qrcode-default | default | 1.30 | 0.16 | 0.07 to 0.31 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 34.95 | 29.44 | 25.88 to 32.44 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 35.47 | 29.31 | 25.98 to 33.16 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 1.96 | 0.46 | -0.12 to 1.21 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.65 | 0.07 | -0.03 to 0.16 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.08 | 0.05 | -0.01 to 0.15 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.57 | 6.57 | -6.63 to 19.17 | |
| decode-matrix/qr-numeric | quirc-default | default | 1.02 | 0.02 | -0.08 to 0.12 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.47 | 0.03 | -0.09 to 0.10 | |
| decode-image/qr-numeric | featherqr-jit | jit | 35.25 | 54.73 | 51.64 to 59.09 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 34.70 | 54.47 | 51.86 to 57.68 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.01 | 0.48 | -0.12 to 1.15 | |
| decode-image/qr-numeric | rqrr-default | default | 0.69 | 2.22 | 2.13 to 2.33 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.27 | 0.18 | 0.09 to 0.31 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 34.85 | 6.24 | 3.57 to 9.35 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 35.33 | 5.71 | 3.91 to 8.28 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.52 | 42.61 | 28.67 to 54.56 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.48 | 14.67 | 4.11 to 25.84 | |
| decode-image/qr-numeric | quirc-default | default | 1.21 | 0.51 | 0.44 to 0.58 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.22 | 0.95 | 0.83 to 1.08 | |
| decode-image/qr-numeric | gozxing-default | default | 1.50 | 0.24 | 0.12 to 0.35 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 36.29 | 39.12 | 35.43 to 41.94 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 36.65 | 39.11 | 36.01 to 42.37 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.98 | 0.39 | -0.14 to 0.95 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.63 | 0.22 | 0.11 to 0.31 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.07 | 0.14 | 0.03 to 0.25 | |
| encode/qr-alphanumeric | zint-default | default | 1.02 | 0.10 | -0.00 to 0.18 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 32.78 | 4.10 | 1.85 to 6.46 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 32.86 | 3.67 | 1.83 to 6.47 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.89 | 10.13 | 2.76 to 18.37 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | 0.06 | -0.03 to 0.16 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.65 | 0.29 | 0.21 to 0.36 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.46 | 0.25 | 0.13 to 0.36 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.28 | 0.23 | 0.14 to 0.32 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 35.28 | 28.87 | 24.95 to 32.80 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 35.73 | 29.13 | 25.31 to 32.89 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 1.97 | 0.31 | -0.31 to 0.72 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.64 | 0.10 | -0.00 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.05 | 0.09 | 0.02 to 0.20 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.43 | 7.60 | 0.58 to 15.75 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 1.03 | 0.01 | -0.06 to 0.08 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.49 | 0.00 | -0.10 to 0.12 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 34.54 | 58.41 | 53.56 to 60.77 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 35.06 | 58.78 | 53.22 to 61.39 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.08 | 0.51 | 0.11 to 1.18 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.72 | 2.71 | 2.64 to 2.84 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.30 | 0.15 | 0.04 to 0.24 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 35.29 | 4.94 | 0.41 to 8.10 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 35.02 | 6.27 | -0.90 to 10.99 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 202.68 | 44.89 | 29.83 to 56.97 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.77 | 18.68 | 7.62 to 27.19 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.25 | 0.65 | 0.57 to 0.70 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.15 | 1.07 to 1.31 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.46 | 0.31 | 0.20 to 0.40 | |
| encode/qr-url | featherqr-jit | jit | 36.45 | 39.04 | 36.85 to 42.15 | |
| encode/qr-url | featherqr-jit-noavx | jit | 36.81 | 39.04 | 36.25 to 42.69 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.02 | 0.75 | 0.22 to 1.14 | |
| encode/qr-url | fast_qr-default | default | 0.62 | 0.26 | 0.20 to 0.31 | |
| encode/qr-url | zxingcpp-default | default | 1.05 | 0.20 | 0.10 to 0.25 | |
| encode/qr-url | zint-default | default | 1.02 | 0.13 | 0.06 to 0.21 | |
| encode/qr-url | zxingcpp-net | jit | 32.76 | 4.81 | 1.01 to 7.64 | |
| encode/qr-url | zxingcpp-net-own | jit | 33.36 | 3.40 | 0.66 to 7.30 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.97 | 9.06 | 1.31 to 20.70 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | 0.08 | 0.02 to 0.16 | |
| encode/qr-url | qrcode-default | default | 0.65 | 0.37 | 0.34 to 0.42 | |
| encode/qr-url | gozxing-default | default | 1.47 | 0.34 | 0.29 to 0.44 | |
| encode/qr-url | go-qrcode-default | default | 1.27 | 0.39 | 0.32 to 0.46 | |
| decode-matrix/qr-url | featherqr-jit | jit | 34.87 | 29.77 | 26.81 to 32.82 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 35.61 | 30.00 | 27.43 to 32.15 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.01 | 0.39 | 0.03 to 1.11 | |
| decode-matrix/qr-url | rqrr-default | default | 0.63 | 0.17 | 0.11 to 0.25 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.10 | 0.08 | 0.02 to 0.19 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.59 | 5.31 | -0.95 to 14.66 | |
| decode-matrix/qr-url | quirc-default | default | 1.00 | 0.03 | -0.04 to 0.07 | |
| decode-matrix/qr-url | gozxing-default | default | 1.46 | 0.06 | -0.03 to 0.15 | |
| decode-image/qr-url | featherqr-jit | jit | 33.50 | 58.54 | 55.20 to 60.94 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 34.59 | 58.21 | 55.40 to 60.96 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.21 | 0.62 | -0.36 to 1.15 | |
| decode-image/qr-url | rqrr-default | default | 0.71 | 3.11 | 3.02 to 3.18 | |
| decode-image/qr-url | zxingcpp-default | default | 1.35 | 0.17 | 0.10 to 0.25 | |
| decode-image/qr-url | zxingcpp-net | jit | 34.20 | 6.30 | 3.81 to 7.95 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 34.24 | 6.58 | 4.43 to 9.35 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 200.79 | 45.45 | 34.73 to 54.01 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.46 | 18.94 | 10.24 to 26.58 | |
| decode-image/qr-url | quirc-default | default | 1.27 | 0.72 | 0.65 to 0.79 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.25 | 1.44 | 1.28 to 1.56 | |
| decode-image/qr-url | gozxing-default | default | 1.47 | 0.37 | 0.25 to 0.45 | |
| encode/qr-unicode | featherqr-jit | jit | 35.63 | 38.72 | 34.87 to 41.59 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 36.19 | 38.75 | 35.62 to 40.78 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.05 | 0.33 | -0.39 to 0.64 | |
| encode/qr-unicode | fast_qr-default | default | 0.64 | 0.26 | 0.17 to 0.34 | |
| encode/qr-unicode | zxingcpp-default | default | 1.06 | 0.23 | 0.16 to 0.31 | |
| encode/qr-unicode | zint-default | default | 1.02 | 0.18 | 0.09 to 0.26 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.24 | 24.05 | 15.12 to 33.02 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.10 | 0.02 to 0.19 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.45 | 0.50 | 0.37 to 0.61 | |
| encode/qr-unicode | go-qrcode-default | default | 1.28 | 0.57 | 0.47 to 0.67 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 34.38 | 29.99 | 27.67 to 33.14 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 34.42 | 30.54 | 27.49 to 32.24 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 1.94 | 0.42 | 0.07 to 0.83 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.61 | 0.27 | 0.22 to 0.34 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.06 | 0.10 | 0.02 to 0.15 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.22 | 19.72 | 11.78 to 27.80 | |
| decode-matrix/qr-unicode | quirc-default | default | 1.00 | 0.02 | -0.02 to 0.09 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.45 | 0.06 | -0.05 to 0.15 | |
| decode-image/qr-unicode | featherqr-jit | jit | 34.06 | 58.26 | 55.17 to 59.91 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 34.28 | 58.76 | 56.10 to 61.07 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.03 | 0.45 | 0.18 to 0.80 | |
| decode-image/qr-unicode | rqrr-default | default | 0.71 | 3.45 | 3.40 to 3.51 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.38 | 0.20 | 0.13 to 0.27 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 33.87 | 5.94 | 4.32 to 7.87 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 34.28 | 6.07 | 5.02 to 7.96 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 201.33 | 47.10 | 38.76 to 55.37 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.37 | 31.15 | 21.01 to 39.15 | |
| decode-image/qr-unicode | quirc-default | default | 1.33 | 0.78 | 0.73 to 0.83 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.34 | 1.72 | 1.65 to 1.80 | |
| decode-image/qr-unicode | gozxing-default | default | 1.46 | 0.44 | 0.35 to 0.52 | |
| encode/qr-wifi | featherqr-jit | jit | 36.27 | 38.81 | 37.11 to 40.78 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 36.41 | 38.85 | 36.53 to 41.46 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 1.93 | 0.63 | 0.35 to 1.08 | |
| encode/qr-wifi | fast_qr-default | default | 0.62 | 0.25 | 0.20 to 0.29 | |
| encode/qr-wifi | zxingcpp-default | default | 1.05 | 0.19 | 0.12 to 0.26 | |
| encode/qr-wifi | zint-default | default | 0.99 | 0.15 | 0.07 to 0.20 | |
| encode/qr-wifi | zxingcpp-net | jit | 32.59 | 5.05 | 3.14 to 6.66 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 32.47 | 4.51 | 2.59 to 5.92 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 81.23 | 12.47 | 4.59 to 18.37 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.02 | 0.10 | 0.03 to 0.14 | |
| encode/qr-wifi | qrcode-default | default | 0.63 | 0.38 | 0.33 to 0.43 | |
| encode/qr-wifi | gozxing-default | default | 1.45 | 0.37 | 0.30 to 0.44 | |
| encode/qr-wifi | go-qrcode-default | default | 1.28 | 0.36 | 0.29 to 0.42 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 35.16 | 29.06 | 27.07 to 31.61 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 35.29 | 29.93 | 24.03 to 33.03 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.22 | 0.19 | -0.27 to 1.05 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.62 | 0.18 | 0.13 to 0.28 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.05 | 0.07 | 0.02 to 0.12 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 82.83 | 7.56 | 1.67 to 14.74 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.99 | 0.03 | -0.04 to 0.08 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.46 | 0.03 | -0.05 to 0.10 | |
| decode-image/qr-wifi | featherqr-jit | jit | 33.86 | 58.05 | 55.42 to 60.93 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 34.53 | 57.57 | 55.31 to 60.27 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.07 | 0.31 | 0.09 to 0.75 | |
| decode-image/qr-wifi | rqrr-default | default | 0.71 | 3.06 | 3.00 to 3.13 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.38 | 0.17 | 0.09 to 0.29 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 34.01 | 6.63 | 3.70 to 9.30 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 34.18 | 5.95 | 4.33 to 7.73 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 200.59 | 45.13 | 38.55 to 52.06 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 87.97 | 17.06 | 12.01 to 22.43 | |
| decode-image/qr-wifi | quirc-default | default | 1.27 | 0.69 | 0.66 to 0.75 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.29 | 1.42 | 1.31 to 1.49 | |
| decode-image/qr-wifi | gozxing-default | default | 1.47 | 0.37 | 0.30 to 0.46 | |
| encode/microqr-numeric | featherqr-jit | jit | 37.03 | 17.71 | 15.52 to 19.94 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 36.94 | 18.76 | 16.76 to 21.22 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 1.98 | 0.02 | -0.14 to 0.23 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.04 | 0.06 | -0.01 to 0.10 | |
| encode/microqr-numeric | zint-default | default | 1.02 | 0.04 | -0.05 to 0.10 | |
| encode/microqr-numeric | zxingcpp-net | jit | 32.84 | 3.49 | 1.82 to 5.41 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 32.17 | 4.38 | 1.83 to 5.97 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.05 | 0.00 | -0.04 to 0.05 | |
| encode/microqr-numeric | qrcode-default | default | 0.63 | 0.02 | -0.02 to 0.06 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 35.07 | 20.80 | 18.76 to 22.62 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 35.38 | 20.33 | 18.20 to 22.45 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.00 | 0.05 | -0.20 to 0.35 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.04 | 0.07 | 0.01 to 0.12 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 34.78 | 46.73 | 44.30 to 48.78 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 35.40 | 46.38 | 43.10 to 49.45 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.00 | 0.15 | -0.23 to 0.43 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.13 | 0.20 | 0.13 to 0.24 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 34.17 | 6.26 | 4.46 to 8.05 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 34.86 | 6.26 | 4.25 to 7.90 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 176.94 | 30.97 | 24.43 to 39.48 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 36.96 | 18.45 | 16.77 to 20.85 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 37.55 | 18.12 | 16.13 to 21.30 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.00 | 0.18 | -0.09 to 0.39 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.04 | -0.05 to 0.12 | |
| encode/microqr-alphanumeric | zint-default | default | 1.04 | 0.03 | -0.02 to 0.10 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 32.79 | 4.17 | 2.15 to 6.13 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 32.45 | 4.51 | 1.62 to 6.56 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.06 | 0.01 | -0.06 to 0.08 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 35.47 | 21.09 | 18.73 to 23.12 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.58 | 20.50 | 17.81 to 23.67 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.04 | 0.15 | -0.30 to 0.47 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.05 | 0.07 | -0.01 to 0.13 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 34.52 | 46.99 | 44.70 to 49.77 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 35.83 | 45.96 | 43.41 to 49.41 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.09 | -0.80 to 0.72 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.19 | 0.18 | 0.10 to 0.28 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 34.55 | 5.71 | 3.66 to 8.60 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 34.64 | 6.87 | 3.79 to 8.86 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 176.35 | 33.06 | 24.60 to 39.03 | |
| encode/microqr-byte | featherqr-jit | jit | 37.26 | 19.31 | 16.00 to 22.25 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 37.36 | 18.97 | 15.90 to 21.84 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.16 | -0.01 | -0.43 to 0.54 | |
| encode/microqr-byte | zxingcpp-default | default | 1.07 | 0.04 | -0.05 to 0.11 | |
| encode/microqr-byte | zint-default | default | 1.06 | 0.01 | -0.08 to 0.12 | |
| encode/microqr-byte | zxingcpp-net | jit | 33.79 | 3.05 | 0.45 to 7.57 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 33.44 | 4.08 | 1.78 to 6.58 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.07 | 0.01 | -0.08 to 0.08 | |
| encode/microqr-byte | qrcode-default | default | 0.65 | 0.02 | -0.05 to 0.10 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 35.70 | 21.34 | 18.26 to 24.77 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 36.21 | 21.88 | 18.93 to 24.70 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.05 | 0.21 | -0.33 to 0.74 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.08 | 0.05 | -0.04 to 0.13 | |
| decode-image/microqr-byte | featherqr-jit | jit | 35.36 | 46.08 | 43.78 to 48.50 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 35.47 | 46.46 | 42.94 to 49.64 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.13 | 0.07 | -0.32 to 0.48 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.19 | 0.18 | 0.07 to 0.29 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 34.86 | 6.78 | 4.34 to 9.09 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 35.41 | 5.82 | 2.47 to 8.19 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 177.61 | 32.78 | 22.72 to 44.14 | |
| encode/rmqr-numeric | featherqr-jit | jit | 37.16 | 27.25 | 25.91 to 29.34 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 37.94 | 27.23 | 25.68 to 29.74 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.04 | 0.12 | -0.30 to 0.44 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.08 | 0.03 | -0.05 to 0.13 | |
| encode/rmqr-numeric | zint-default | default | 1.04 | 0.03 | -0.06 to 0.11 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 33.29 | 4.11 | 2.34 to 6.04 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 33.56 | 3.86 | 2.31 to 5.36 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 35.65 | 25.11 | 22.40 to 27.17 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 35.81 | 25.75 | 22.43 to 28.47 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.00 | 0.07 | -0.29 to 0.37 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.08 | 0.06 | -0.01 to 0.15 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 35.74 | 50.45 | 47.98 to 53.39 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 35.30 | 50.95 | 48.62 to 52.36 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.00 | 0.14 | -0.00 to 0.33 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.19 | 0.22 | 0.13 to 0.29 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 35.46 | 5.49 | 2.73 to 7.73 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 34.68 | 6.58 | 4.20 to 9.00 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 37.07 | 28.11 | 26.47 to 30.87 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 37.65 | 27.69 | 24.66 to 30.27 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.07 | 0.06 | -0.25 to 0.30 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.08 | 0.06 | -0.03 to 0.12 | |
| encode/rmqr-alphanumeric | zint-default | default | 1.04 | 0.04 | -0.03 to 0.11 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 33.20 | 4.09 | 2.10 to 5.66 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 33.22 | 4.27 | 2.02 to 6.29 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 35.88 | 25.44 | 23.18 to 28.97 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.17 | 25.05 | 21.56 to 27.63 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.02 | 0.11 | -0.18 to 0.43 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 1.10 | 0.06 | -0.01 to 0.18 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 36.60 | 51.18 | 49.33 to 53.95 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.62 | 51.39 | 49.09 to 54.30 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.06 | 0.11 | -0.30 to 0.43 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.34 | 0.34 | 0.25 to 0.42 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 35.42 | 6.46 | 4.32 to 8.88 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 35.24 | 7.10 | 3.96 to 9.76 | |
| encode/rmqr-byte | featherqr-jit | jit | 37.72 | 29.67 | 27.66 to 31.75 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 37.45 | 30.01 | 27.27 to 32.08 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 2.03 | 0.21 | 0.04 to 0.56 | |
| encode/rmqr-byte | zxingcpp-default | default | 1.09 | 0.08 | 0.00 to 0.19 | |
| encode/rmqr-byte | zint-default | default | 1.04 | 0.06 | -0.03 to 0.13 | |
| encode/rmqr-byte | zxingcpp-net | jit | 33.24 | 4.56 | 1.76 to 7.43 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 33.61 | 4.27 | 2.25 to 6.93 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 35.37 | 27.67 | 25.25 to 29.64 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 35.84 | 26.74 | 24.98 to 29.37 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.99 | 0.12 | -0.18 to 0.34 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.08 | 0.11 | 0.04 to 0.18 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 35.58 | 54.18 | 51.81 to 56.09 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 36.33 | 54.02 | 49.49 to 56.64 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.21 | 0.26 | -0.18 to 0.83 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.74 | 0.69 | 0.60 to 0.78 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 35.41 | 6.35 | 4.72 to 8.29 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 34.98 | 6.94 | 4.25 to 9.53 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 73.44 (36.72) | 73.98 (36.52) | 2.54 (0.50) | 0.85 (0.20) | 1.20 (0.11) | 1.13 (0.06) | 37.89 (4.07) | 37.83 (4.30) | 92.77 (7.48) | 1.10 (0.03) | 0.83 (0.18) | 1.67 (0.19) | 1.46 (0.16) |  |  |  |  |
| decode-matrix/qr-numeric | 64.39 (29.44) | 64.79 (29.31) | 2.42 (0.46) |  | 1.13 (0.05) |  |  |  | 91.14 (6.57) |  |  | 1.50 (0.03) |  | 0.72 (0.07) | 1.04 (0.02) |  |  |
| decode-image/qr-numeric | 89.97 (54.73) | 89.17 (54.47) | 2.49 (0.48) |  | 1.45 (0.18) |  | 41.09 (6.24) | 41.03 (5.71) | 102.15 (14.67) |  |  | 1.73 (0.24) |  | 2.91 (2.22) | 1.71 (0.51) | 244.13 (42.61) | 3.17 (0.95) |
| encode/qr-alphanumeric | 75.42 (39.12) | 75.76 (39.11) | 2.36 (0.39) | 0.85 (0.22) | 1.21 (0.14) | 1.13 (0.10) | 36.89 (4.10) | 36.53 (3.67) | 93.01 (10.13) | 1.12 (0.06) | 0.93 (0.29) | 1.71 (0.25) | 1.51 (0.23) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 64.15 (28.87) | 64.86 (29.13) | 2.29 (0.31) |  | 1.14 (0.09) |  |  |  | 90.03 (7.60) |  |  | 1.49 (0.00) |  | 0.74 (0.10) | 1.03 (0.01) |  |  |
| decode-image/qr-alphanumeric | 92.95 (58.41) | 93.84 (58.78) | 2.60 (0.51) |  | 1.45 (0.15) |  | 40.22 (4.94) | 41.29 (6.27) | 105.45 (18.68) |  |  | 1.77 (0.31) |  | 3.43 (2.71) | 1.90 (0.65) | 247.57 (44.89) | 3.44 (1.15) |
| encode/qr-url | 75.49 (39.04) | 75.85 (39.04) | 2.77 (0.75) | 0.88 (0.26) | 1.24 (0.20) | 1.15 (0.13) | 37.56 (4.81) | 36.76 (3.40) | 93.03 (9.06) | 1.13 (0.08) | 1.02 (0.37) | 1.81 (0.34) | 1.66 (0.39) |  |  |  |  |
| decode-matrix/qr-url | 64.64 (29.77) | 65.61 (30.00) | 2.40 (0.39) |  | 1.18 (0.08) |  |  |  | 92.90 (5.31) |  |  | 1.52 (0.06) |  | 0.80 (0.17) | 1.03 (0.03) |  |  |
| decode-image/qr-url | 92.04 (58.54) | 92.80 (58.21) | 2.84 (0.62) |  | 1.52 (0.17) |  | 40.50 (6.30) | 40.83 (6.58) | 104.40 (18.94) |  |  | 1.83 (0.37) |  | 3.83 (3.11) | 1.98 (0.72) | 246.24 (45.45) | 3.69 (1.44) |
| encode/qr-unicode | 74.35 (38.72) | 74.95 (38.75) | 2.38 (0.33) | 0.90 (0.26) | 1.29 (0.23) | 1.20 (0.18) | rejected | rejected | 106.30 (24.05) | 1.17 (0.10) | rejected | 1.95 (0.50) | 1.85 (0.57) |  |  |  |  |
| decode-matrix/qr-unicode | 64.37 (29.99) | 64.95 (30.54) | 2.36 (0.42) |  | 1.17 (0.10) |  |  |  | 103.93 (19.72) |  |  | 1.50 (0.06) |  | 0.89 (0.27) | 1.03 (0.02) |  |  |
| decode-image/qr-unicode | 92.32 (58.26) | 93.04 (58.76) | 2.48 (0.45) |  | 1.57 (0.20) |  | 39.81 (5.94) | 40.36 (6.07) | 119.52 (31.15) |  |  | 1.90 (0.44) |  | 4.16 (3.45) | 2.11 (0.78) | 248.43 (47.10) | 4.06 (1.72) |
| encode/qr-wifi | 75.08 (38.81) | 75.26 (38.85) | 2.56 (0.63) | 0.87 (0.25) | 1.24 (0.19) | 1.14 (0.15) | 37.64 (5.05) | 36.99 (4.51) | 93.70 (12.47) | 1.12 (0.10) | 1.00 (0.38) | 1.82 (0.37) | 1.64 (0.36) |  |  |  |  |
| decode-matrix/qr-wifi | 64.22 (29.06) | 65.23 (29.93) | 2.41 (0.19) |  | 1.12 (0.07) |  |  |  | 90.39 (7.56) |  |  | 1.49 (0.03) |  | 0.80 (0.18) | 1.02 (0.03) |  |  |
| decode-image/qr-wifi | 91.91 (58.05) | 92.10 (57.57) | 2.38 (0.31) |  | 1.55 (0.17) |  | 40.64 (6.63) | 40.14 (5.95) | 105.03 (17.06) |  |  | 1.85 (0.37) |  | 3.77 (3.06) | 1.97 (0.69) | 245.72 (45.13) | 3.71 (1.42) |
| encode/microqr-numeric | 54.73 (17.71) | 55.70 (18.76) | 2.00 (0.02) |  | 1.10 (0.06) | 1.05 (0.04) | 36.34 (3.49) | 36.55 (4.38) |  | 1.05 (0.00) | 0.65 (0.02) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 55.87 (20.80) | 55.70 (20.33) | 2.05 (0.05) |  | 1.11 (0.07) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 81.51 (46.73) | 81.78 (46.38) | 2.15 (0.15) |  | 1.33 (0.20) |  | 40.43 (6.26) | 41.12 (6.26) |  |  |  |  |  |  |  | 207.91 (30.97) |  |
| encode/microqr-alphanumeric | 55.41 (18.45) | 55.68 (18.12) | 2.18 (0.18) |  | 1.12 (0.04) | 1.07 (0.03) | 36.96 (4.17) | 36.96 (4.51) |  | 1.07 (0.01) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 56.56 (21.09) | 56.08 (20.50) | 2.19 (0.15) |  | 1.12 (0.07) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 81.51 (46.99) | 81.79 (45.96) | 2.19 (0.09) |  | 1.36 (0.18) |  | 40.25 (5.71) | 41.52 (6.87) |  |  |  |  |  |  |  | 209.41 (33.06) |  |
| encode/microqr-byte | 56.57 (19.31) | 56.34 (18.97) | 2.15 (-0.01) |  | 1.11 (0.04) | 1.08 (0.01) | 36.84 (3.05) | 37.52 (4.08) |  | 1.08 (0.01) | 0.67 (0.02) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 57.05 (21.34) | 58.09 (21.88) | 2.26 (0.21) |  | 1.13 (0.05) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 81.44 (46.08) | 81.93 (46.46) | 2.20 (0.07) |  | 1.37 (0.18) |  | 41.63 (6.78) | 41.24 (5.82) |  |  |  |  |  |  |  | 210.39 (32.78) |  |
| encode/rmqr-numeric | 64.41 (27.25) | 65.17 (27.23) | 2.17 (0.12) |  | 1.11 (0.03) | 1.06 (0.03) | 37.40 (4.11) | 37.43 (3.86) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 60.76 (25.11) | 61.55 (25.75) | 2.07 (0.07) |  | 1.14 (0.06) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 86.19 (50.45) | 86.25 (50.95) | 2.13 (0.14) |  | 1.41 (0.22) |  | 40.95 (5.49) | 41.26 (6.58) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 65.18 (28.11) | 65.34 (27.69) | 2.13 (0.06) |  | 1.14 (0.06) | 1.08 (0.04) | 37.29 (4.09) | 37.49 (4.27) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 61.32 (25.44) | 61.22 (25.05) | 2.13 (0.11) |  | 1.16 (0.06) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 87.78 (51.18) | 88.01 (51.39) | 2.18 (0.11) |  | 1.68 (0.34) |  | 41.88 (6.46) | 42.34 (7.10) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 67.39 (29.67) | 67.46 (30.01) | 2.24 (0.21) |  | 1.17 (0.08) | 1.10 (0.06) | 37.80 (4.56) | 37.89 (4.27) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 63.04 (27.67) | 62.58 (26.74) | 2.12 (0.12) |  | 1.19 (0.11) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 89.76 (54.18) | 90.35 (54.02) | 2.46 (0.26) |  | 2.43 (0.69) |  | 41.76 (6.35) | 41.92 (6.94) |  |  |  |  |  |  |  |  |  |
