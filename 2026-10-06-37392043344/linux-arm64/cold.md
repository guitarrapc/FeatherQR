5 rounds of hyperfine, 3 untimed and 10 timed runs per command. Start is the noop process (start and input load); first call is cold minus noop, with the range Q1 to Q3 allows.

| Entry | CLI | Build | Start ms | First call ms | Range ms | Rejected |
|---|---|---|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | jit | 37.10 | 36.06 | 34.40 to 37.66 | |
| encode/qr-numeric | featherqr-jit-noavx | jit | 37.60 | 36.02 | 34.73 to 37.43 | |
| encode/qr-numeric | featherqr-aot-default | nativeaot default | 2.00 | 0.38 | 0.24 to 0.67 | |
| encode/qr-numeric | fast_qr-default | default | 0.60 | 0.18 | 0.14 to 0.21 | |
| encode/qr-numeric | zxingcpp-default | default | 0.99 | 0.12 | 0.09 to 0.18 | |
| encode/qr-numeric | zint-default | default | 0.96 | 0.08 | -0.00 to 0.12 | |
| encode/qr-numeric | zxingcpp-net | jit | 33.29 | 1.81 | 0.82 to 3.05 | |
| encode/qr-numeric | zxingcpp-net-own | jit | 32.92 | 2.04 | 1.17 to 2.82 | |
| encode/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 83.62 | 9.42 | 4.48 to 15.80 | |
| encode/qr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.98 | 0.05 | 0.00 to 0.08 | |
| encode/qr-numeric | qrcode-default | default | 0.59 | 0.18 | 0.16 to 0.21 | |
| encode/qr-numeric | gozxing-default | default | 1.40 | 0.11 | 0.01 to 0.22 | |
| encode/qr-numeric | go-qrcode-default | default | 1.19 | 0.20 | 0.10 to 0.30 | |
| decode-matrix/qr-numeric | featherqr-jit | jit | 35.97 | 28.71 | 27.72 to 29.97 | |
| decode-matrix/qr-numeric | featherqr-jit-noavx | jit | 36.23 | 29.85 | 28.33 to 32.31 | |
| decode-matrix/qr-numeric | featherqr-aot-default | nativeaot default | 2.07 | 0.33 | 0.05 to 0.56 | |
| decode-matrix/qr-numeric | rqrr-default | default | 0.59 | 0.08 | 0.05 to 0.13 | |
| decode-matrix/qr-numeric | zxingcpp-default | default | 1.00 | 0.09 | 0.04 to 0.13 | |
| decode-matrix/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.73 | 5.73 | 0.60 to 11.94 | |
| decode-matrix/qr-numeric | quirc-default | default | 0.95 | -0.01 | -0.04 to 0.03 | |
| decode-matrix/qr-numeric | gozxing-default | default | 1.40 | 0.01 | -0.09 to 0.11 | |
| decode-image/qr-numeric | featherqr-jit | jit | 35.92 | 57.12 | 56.00 to 58.56 | |
| decode-image/qr-numeric | featherqr-jit-noavx | jit | 36.16 | 57.67 | 55.87 to 59.69 | |
| decode-image/qr-numeric | featherqr-aot-default | nativeaot default | 2.13 | 0.35 | 0.15 to 0.67 | |
| decode-image/qr-numeric | rqrr-default | default | 0.63 | 2.25 | 2.17 to 2.32 | |
| decode-image/qr-numeric | zxingcpp-default | default | 1.18 | 0.15 | 0.08 to 0.23 | |
| decode-image/qr-numeric | zxingcpp-net | jit | 35.58 | 3.83 | 1.43 to 4.96 | |
| decode-image/qr-numeric | zxingcpp-net-own | jit | 35.71 | 3.33 | 2.14 to 4.96 | |
| decode-image/qr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 208.93 | 43.03 | 34.88 to 49.14 | |
| decode-image/qr-numeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.15 | 17.85 | 9.60 to 23.49 | |
| decode-image/qr-numeric | quirc-default | default | 1.10 | 0.53 | 0.48 to 0.59 | |
| decode-image/qr-numeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.00 | 1.02 | 0.80 to 1.09 | |
| decode-image/qr-numeric | gozxing-default | default | 1.45 | 0.19 | 0.09 to 0.32 | |
| encode/qr-alphanumeric | featherqr-jit | jit | 37.81 | 37.52 | 35.66 to 39.56 | |
| encode/qr-alphanumeric | featherqr-jit-noavx | jit | 38.37 | 37.55 | 36.16 to 39.01 | |
| encode/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.10 | 0.39 | -0.15 to 0.69 | |
| encode/qr-alphanumeric | fast_qr-default | default | 0.60 | 0.20 | 0.18 to 0.24 | |
| encode/qr-alphanumeric | zxingcpp-default | default | 1.01 | 0.16 | 0.11 to 0.21 | |
| encode/qr-alphanumeric | zint-default | default | 0.96 | 0.13 | 0.07 to 0.16 | |
| encode/qr-alphanumeric | zxingcpp-net | jit | 34.50 | 1.75 | 0.33 to 3.60 | |
| encode/qr-alphanumeric | zxingcpp-net-own | jit | 34.59 | 1.68 | 0.74 to 3.31 | |
| encode/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 84.87 | 11.45 | 5.72 to 17.70 | |
| encode/qr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.01 | 0.04 | -0.04 to 0.09 | |
| encode/qr-alphanumeric | qrcode-default | default | 0.59 | 0.30 | 0.26 to 0.33 | |
| encode/qr-alphanumeric | gozxing-default | default | 1.43 | 0.29 | 0.14 to 0.46 | |
| encode/qr-alphanumeric | go-qrcode-default | default | 1.23 | 0.24 | 0.12 to 0.36 | |
| decode-matrix/qr-alphanumeric | featherqr-jit | jit | 36.46 | 29.71 | 28.51 to 31.62 | |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | jit | 36.63 | 30.22 | 27.65 to 31.52 | |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.11 | 0.32 | 0.12 to 0.63 | |
| decode-matrix/qr-alphanumeric | rqrr-default | default | 0.58 | 0.13 | 0.09 to 0.17 | |
| decode-matrix/qr-alphanumeric | zxingcpp-default | default | 1.02 | 0.08 | 0.04 to 0.13 | |
| decode-matrix/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.40 | 4.63 | 0.69 to 11.39 | |
| decode-matrix/qr-alphanumeric | quirc-default | default | 0.95 | 0.02 | -0.01 to 0.09 | |
| decode-matrix/qr-alphanumeric | gozxing-default | default | 1.46 | 0.02 | -0.12 to 0.19 | |
| decode-image/qr-alphanumeric | featherqr-jit | jit | 36.18 | 58.80 | 57.78 to 60.19 | |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | jit | 36.85 | 59.09 | 57.93 to 60.19 | |
| decode-image/qr-alphanumeric | featherqr-aot-default | nativeaot default | 2.17 | 0.43 | 0.19 to 0.72 | |
| decode-image/qr-alphanumeric | rqrr-default | default | 0.65 | 2.76 | 2.67 to 2.82 | |
| decode-image/qr-alphanumeric | zxingcpp-default | default | 1.28 | 0.15 | 0.05 to 0.24 | |
| decode-image/qr-alphanumeric | zxingcpp-net | jit | 36.27 | 3.20 | 1.72 to 4.85 | |
| decode-image/qr-alphanumeric | zxingcpp-net-own | jit | 36.54 | 2.95 | 1.44 to 4.42 | |
| decode-image/qr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 210.58 | 49.83 | 39.27 to 57.94 | |
| decode-image/qr-alphanumeric | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 91.76 | 16.71 | 9.46 to 24.89 | |
| decode-image/qr-alphanumeric | quirc-default | default | 1.17 | 0.67 | 0.61 to 0.76 | |
| decode-image/qr-alphanumeric | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.14 | 1.27 | 1.08 to 1.43 | |
| decode-image/qr-alphanumeric | gozxing-default | default | 1.47 | 0.32 | 0.22 to 0.43 | |
| encode/qr-url | featherqr-jit | jit | 37.80 | 37.66 | 36.37 to 38.33 | |
| encode/qr-url | featherqr-jit-noavx | jit | 38.24 | 37.69 | 36.84 to 38.48 | |
| encode/qr-url | featherqr-aot-default | nativeaot default | 2.08 | 0.69 | 0.49 to 1.10 | |
| encode/qr-url | fast_qr-default | default | 0.60 | 0.22 | 0.19 to 0.26 | |
| encode/qr-url | zxingcpp-default | default | 0.99 | 0.19 | 0.15 to 0.24 | |
| encode/qr-url | zint-default | default | 0.97 | 0.14 | 0.10 to 0.19 | |
| encode/qr-url | zxingcpp-net | jit | 34.25 | 2.34 | 1.66 to 3.19 | |
| encode/qr-url | zxingcpp-net-own | jit | 34.42 | 2.17 | 1.34 to 3.32 | |
| encode/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 86.27 | 11.97 | 6.18 to 16.91 | |
| encode/qr-url | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.99 | 0.09 | 0.04 to 0.13 | |
| encode/qr-url | qrcode-default | default | 0.60 | 0.40 | 0.36 to 0.43 | |
| encode/qr-url | gozxing-default | default | 1.45 | 0.37 | 0.29 to 0.52 | |
| encode/qr-url | go-qrcode-default | default | 1.26 | 0.39 | 0.30 to 0.48 | |
| decode-matrix/qr-url | featherqr-jit | jit | 36.74 | 30.68 | 29.46 to 31.51 | |
| decode-matrix/qr-url | featherqr-jit-noavx | jit | 36.59 | 29.98 | 29.00 to 31.13 | |
| decode-matrix/qr-url | featherqr-aot-default | nativeaot default | 2.02 | 0.41 | 0.14 to 0.71 | |
| decode-matrix/qr-url | rqrr-default | default | 0.60 | 0.19 | 0.15 to 0.26 | |
| decode-matrix/qr-url | zxingcpp-default | default | 1.00 | 0.10 | 0.06 to 0.15 | |
| decode-matrix/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.20 | 7.75 | 1.61 to 15.25 | |
| decode-matrix/qr-url | quirc-default | default | 0.97 | 0.01 | -0.03 to 0.05 | |
| decode-matrix/qr-url | gozxing-default | default | 1.47 | 0.05 | -0.11 to 0.16 | |
| decode-image/qr-url | featherqr-jit | jit | 35.84 | 59.23 | 57.35 to 61.09 | |
| decode-image/qr-url | featherqr-jit-noavx | jit | 37.27 | 59.57 | 58.04 to 61.82 | |
| decode-image/qr-url | featherqr-aot-default | nativeaot default | 2.22 | 0.49 | 0.09 to 0.97 | |
| decode-image/qr-url | rqrr-default | default | 0.66 | 3.17 | 3.10 to 3.24 | |
| decode-image/qr-url | zxingcpp-default | default | 1.28 | 0.19 | 0.14 to 0.28 | |
| decode-image/qr-url | zxingcpp-net | jit | 36.22 | 3.41 | 2.27 to 4.68 | |
| decode-image/qr-url | zxingcpp-net-own | jit | 36.16 | 3.48 | 2.30 to 4.55 | |
| decode-image/qr-url | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 212.98 | 46.25 | 38.75 to 56.00 | |
| decode-image/qr-url | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 92.01 | 17.49 | 11.13 to 25.76 | |
| decode-image/qr-url | quirc-default | default | 1.21 | 0.74 | 0.69 to 0.83 | |
| decode-image/qr-url | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.14 | 1.54 | 1.32 to 1.63 | |
| decode-image/qr-url | gozxing-default | default | 1.47 | 0.38 | 0.24 to 0.48 | |
| encode/qr-unicode | featherqr-jit | jit | 37.93 | 37.02 | 35.37 to 38.89 | |
| encode/qr-unicode | featherqr-jit-noavx | jit | 38.24 | 36.96 | 35.30 to 38.31 | |
| encode/qr-unicode | featherqr-aot-default | nativeaot default | 2.07 | 0.41 | 0.26 to 0.60 | |
| encode/qr-unicode | fast_qr-default | default | 0.61 | 0.24 | 0.20 to 0.30 | |
| encode/qr-unicode | zxingcpp-default | default | 1.02 | 0.25 | 0.20 to 0.34 | |
| encode/qr-unicode | zint-default | default | 0.99 | 0.17 | 0.13 to 0.24 | |
| encode/qr-unicode | zxingcpp-net | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | | | | | matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 85.52 | 26.80 | 18.88 to 33.96 | |
| encode/qr-unicode | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 1.00 | 0.10 | 0.05 to 0.16 | |
| encode/qr-unicode | qrcode-default | | | | | 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | default | 1.42 | 0.54 | 0.43 to 0.63 | |
| encode/qr-unicode | go-qrcode-default | default | 1.26 | 0.59 | 0.47 to 0.75 | |
| decode-matrix/qr-unicode | featherqr-jit | jit | 36.21 | 29.99 | 28.72 to 31.56 | |
| decode-matrix/qr-unicode | featherqr-jit-noavx | jit | 36.81 | 30.01 | 28.49 to 31.12 | |
| decode-matrix/qr-unicode | featherqr-aot-default | nativeaot default | 2.06 | 0.40 | 0.11 to 0.85 | |
| decode-matrix/qr-unicode | rqrr-default | default | 0.60 | 0.29 | 0.25 to 0.33 | |
| decode-matrix/qr-unicode | zxingcpp-default | default | 1.00 | 0.12 | 0.05 to 0.16 | |
| decode-matrix/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.79 | 19.12 | 13.72 to 27.61 | |
| decode-matrix/qr-unicode | quirc-default | default | 0.95 | 0.04 | 0.00 to 0.09 | |
| decode-matrix/qr-unicode | gozxing-default | default | 1.47 | 0.04 | -0.08 to 0.12 | |
| decode-image/qr-unicode | featherqr-jit | jit | 36.19 | 59.63 | 57.79 to 60.55 | |
| decode-image/qr-unicode | featherqr-jit-noavx | jit | 36.57 | 59.08 | 57.62 to 60.63 | |
| decode-image/qr-unicode | featherqr-aot-default | nativeaot default | 2.22 | 0.39 | 0.12 to 1.09 | |
| decode-image/qr-unicode | rqrr-default | default | 0.68 | 3.50 | 3.43 to 3.60 | |
| decode-image/qr-unicode | zxingcpp-default | default | 1.34 | 0.21 | 0.10 to 0.30 | |
| decode-image/qr-unicode | zxingcpp-net | jit | 36.80 | 2.70 | 0.36 to 4.69 | |
| decode-image/qr-unicode | zxingcpp-net-own | jit | 36.40 | 3.23 | 1.26 to 5.57 | |
| decode-image/qr-unicode | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 214.38 | 48.64 | 41.25 to 60.95 | |
| decode-image/qr-unicode | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.90 | 34.92 | 26.30 to 41.42 | |
| decode-image/qr-unicode | quirc-default | default | 1.27 | 0.81 | 0.70 to 0.88 | |
| decode-image/qr-unicode | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.21 | 1.82 | 1.67 to 2.04 | |
| decode-image/qr-unicode | gozxing-default | default | 1.50 | 0.44 | 0.33 to 0.56 | |
| encode/qr-wifi | featherqr-jit | jit | 37.91 | 38.39 | 36.19 to 40.51 | |
| encode/qr-wifi | featherqr-jit-noavx | jit | 38.74 | 37.72 | 35.76 to 38.87 | |
| encode/qr-wifi | featherqr-aot-default | nativeaot default | 2.17 | 0.64 | 0.14 to 1.02 | |
| encode/qr-wifi | fast_qr-default | default | 0.61 | 0.21 | 0.14 to 0.26 | |
| encode/qr-wifi | zxingcpp-default | default | 1.01 | 0.18 | 0.12 to 0.28 | |
| encode/qr-wifi | zint-default | default | 0.98 | 0.14 | 0.09 to 0.20 | |
| encode/qr-wifi | zxingcpp-net | jit | 34.30 | 2.14 | 0.34 to 3.94 | |
| encode/qr-wifi | zxingcpp-net-own | jit | 34.48 | 1.56 | 0.27 to 3.04 | |
| encode/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 88.26 | 11.97 | 4.51 to 20.28 | |
| encode/qr-wifi | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.99 | 0.10 | 0.05 to 0.21 | |
| encode/qr-wifi | qrcode-default | default | 0.59 | 0.40 | 0.37 to 0.45 | |
| encode/qr-wifi | gozxing-default | default | 1.45 | 0.36 | 0.25 to 0.51 | |
| encode/qr-wifi | go-qrcode-default | default | 1.24 | 0.40 | 0.22 to 0.56 | |
| decode-matrix/qr-wifi | featherqr-jit | jit | 36.26 | 30.28 | 27.76 to 32.30 | |
| decode-matrix/qr-wifi | featherqr-jit-noavx | jit | 36.78 | 30.08 | 27.35 to 32.34 | |
| decode-matrix/qr-wifi | featherqr-aot-default | nativeaot default | 2.11 | 0.48 | 0.15 to 0.92 | |
| decode-matrix/qr-wifi | rqrr-default | default | 0.61 | 0.19 | 0.14 to 0.25 | |
| decode-matrix/qr-wifi | zxingcpp-default | default | 1.02 | 0.14 | 0.00 to 0.19 | |
| decode-matrix/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 89.16 | 6.75 | -0.25 to 10.74 | |
| decode-matrix/qr-wifi | quirc-default | default | 0.96 | 0.02 | -0.02 to 0.07 | |
| decode-matrix/qr-wifi | gozxing-default | default | 1.45 | 0.04 | -0.07 to 0.16 | |
| decode-image/qr-wifi | featherqr-jit | jit | 36.31 | 60.12 | 57.59 to 61.85 | |
| decode-image/qr-wifi | featherqr-jit-noavx | jit | 37.01 | 59.73 | 58.19 to 62.30 | |
| decode-image/qr-wifi | featherqr-aot-default | nativeaot default | 2.24 | 0.34 | 0.02 to 0.90 | |
| decode-image/qr-wifi | rqrr-default | default | 0.66 | 3.12 | 3.06 to 3.21 | |
| decode-image/qr-wifi | zxingcpp-default | default | 1.27 | 0.18 | 0.12 to 0.32 | |
| decode-image/qr-wifi | zxingcpp-net | jit | 36.05 | 3.79 | 2.35 to 5.20 | |
| decode-image/qr-wifi | zxingcpp-net-own | jit | 36.03 | 3.81 | 1.48 to 6.20 | |
| decode-image/qr-wifi | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 211.57 | 47.47 | 38.30 to 55.56 | |
| decode-image/qr-wifi | zxing-java | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 90.45 | 18.37 | 14.20 to 23.68 | |
| decode-image/qr-wifi | quirc-default | default | 1.21 | 0.73 | 0.66 to 0.82 | |
| decode-image/qr-wifi | zbar | Ubuntu libzbar0t64 0.23.93-4build3 | 2.09 | 1.54 | 1.28 to 1.75 | |
| decode-image/qr-wifi | gozxing-default | default | 1.45 | 0.37 | 0.22 to 0.49 | |
| encode/microqr-numeric | featherqr-jit | jit | 38.30 | 18.36 | 16.80 to 19.52 | |
| encode/microqr-numeric | featherqr-jit-noavx | jit | 39.01 | 18.61 | 17.07 to 20.02 | |
| encode/microqr-numeric | featherqr-aot-default | nativeaot default | 2.09 | 0.17 | -0.07 to 0.56 | |
| encode/microqr-numeric | zxingcpp-default | default | 1.01 | 0.05 | 0.00 to 0.09 | |
| encode/microqr-numeric | zint-default | default | 0.97 | 0.02 | -0.02 to 0.07 | |
| encode/microqr-numeric | zxingcpp-net | jit | 34.32 | 1.91 | 0.48 to 3.06 | |
| encode/microqr-numeric | zxingcpp-net-own | jit | 34.11 | 2.07 | 0.64 to 3.34 | |
| encode/microqr-numeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.99 | 0.03 | -0.08 to 0.07 | |
| encode/microqr-numeric | qrcode-default | default | 0.59 | 0.03 | -0.01 to 0.07 | |
| decode-matrix/microqr-numeric | featherqr-jit | jit | 36.38 | 21.24 | 19.01 to 23.18 | |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | jit | 36.08 | 21.49 | 18.84 to 23.81 | |
| decode-matrix/microqr-numeric | featherqr-aot-default | nativeaot default | 2.10 | 0.03 | -0.22 to 0.52 | |
| decode-matrix/microqr-numeric | zxingcpp-default | default | 1.02 | 0.08 | 0.01 to 0.15 | |
| decode-image/microqr-numeric | featherqr-jit | jit | 35.79 | 47.74 | 45.01 to 49.09 | |
| decode-image/microqr-numeric | featherqr-jit-noavx | jit | 36.47 | 47.23 | 44.92 to 49.93 | |
| decode-image/microqr-numeric | featherqr-aot-default | nativeaot default | 2.12 | 0.20 | -0.18 to 0.59 | |
| decode-image/microqr-numeric | zxingcpp-default | default | 1.07 | 0.11 | 0.05 to 0.17 | |
| decode-image/microqr-numeric | zxingcpp-net | jit | 35.59 | 3.58 | 1.60 to 5.22 | |
| decode-image/microqr-numeric | zxingcpp-net-own | jit | 35.54 | 3.08 | 1.33 to 4.78 | |
| decode-image/microqr-numeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 183.62 | 31.73 | 23.21 to 39.07 | |
| encode/microqr-alphanumeric | featherqr-jit | jit | 38.25 | 18.03 | 15.53 to 20.34 | |
| encode/microqr-alphanumeric | featherqr-jit-noavx | jit | 38.72 | 18.30 | 16.85 to 20.37 | |
| encode/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.11 | 0.10 | -0.20 to 0.41 | |
| encode/microqr-alphanumeric | zxingcpp-default | default | 1.00 | 0.04 | -0.01 to 0.11 | |
| encode/microqr-alphanumeric | zint-default | default | 0.95 | 0.03 | -0.01 to 0.08 | |
| encode/microqr-alphanumeric | zxingcpp-net | jit | 34.06 | 1.85 | 0.25 to 3.80 | |
| encode/microqr-alphanumeric | zxingcpp-net-own | jit | 34.47 | 1.70 | 0.31 to 3.82 | |
| encode/microqr-alphanumeric | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.97 | 0.03 | -0.03 to 0.06 | |
| encode/microqr-alphanumeric | qrcode-default | | | | | 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | jit | 36.15 | 21.75 | 19.37 to 23.53 | |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.48 | 21.60 | 19.15 to 23.35 | |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.15 | 0.02 | -0.56 to 0.57 | |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | default | 1.00 | 0.09 | 0.05 to 0.12 | |
| decode-image/microqr-alphanumeric | featherqr-jit | jit | 35.46 | 47.16 | 44.01 to 50.49 | |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | jit | 36.26 | 46.18 | 44.21 to 50.03 | |
| decode-image/microqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.17 | 0.09 | -0.31 to 0.41 | |
| decode-image/microqr-alphanumeric | zxingcpp-default | default | 1.07 | 0.13 | 0.08 to 0.18 | |
| decode-image/microqr-alphanumeric | zxingcpp-net | jit | 36.21 | 2.59 | 1.25 to 4.84 | |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | jit | 35.23 | 3.75 | 1.99 to 5.58 | |
| decode-image/microqr-alphanumeric | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 181.89 | 35.93 | 27.30 to 43.58 | |
| encode/microqr-byte | featherqr-jit | jit | 37.17 | 18.41 | 16.63 to 20.14 | |
| encode/microqr-byte | featherqr-jit-noavx | jit | 37.67 | 18.04 | 16.15 to 19.99 | |
| encode/microqr-byte | featherqr-aot-default | nativeaot default | 2.03 | 0.09 | -0.20 to 0.37 | |
| encode/microqr-byte | zxingcpp-default | default | 1.01 | 0.05 | -0.02 to 0.09 | |
| encode/microqr-byte | zint-default | default | 0.96 | 0.03 | -0.04 to 0.08 | |
| encode/microqr-byte | zxingcpp-net | jit | 33.41 | 2.02 | 0.26 to 3.64 | |
| encode/microqr-byte | zxingcpp-net-own | jit | 33.27 | 1.81 | 0.10 to 3.50 | |
| encode/microqr-byte | libqrencode | Ubuntu libqrencode4 4.1.1-1build2 | 0.99 | -0.00 | -0.04 to 0.05 | |
| encode/microqr-byte | qrcode-default | default | 0.58 | 0.02 | -0.01 to 0.05 | |
| decode-matrix/microqr-byte | featherqr-jit | jit | 35.71 | 21.48 | 20.29 to 22.76 | |
| decode-matrix/microqr-byte | featherqr-jit-noavx | jit | 36.28 | 21.38 | 20.07 to 23.12 | |
| decode-matrix/microqr-byte | featherqr-aot-default | nativeaot default | 2.00 | 0.08 | -0.21 to 0.31 | |
| decode-matrix/microqr-byte | zxingcpp-default | default | 1.02 | 0.07 | 0.00 to 0.15 | |
| decode-image/microqr-byte | featherqr-jit | jit | 35.85 | 46.24 | 44.51 to 48.88 | |
| decode-image/microqr-byte | featherqr-jit-noavx | jit | 36.41 | 46.63 | 44.07 to 49.34 | |
| decode-image/microqr-byte | featherqr-aot-default | nativeaot default | 2.12 | 0.17 | -0.38 to 0.53 | |
| decode-image/microqr-byte | zxingcpp-default | default | 1.10 | 0.11 | 0.07 to 0.16 | |
| decode-image/microqr-byte | zxingcpp-net | jit | 35.38 | 3.02 | 1.29 to 4.93 | |
| decode-image/microqr-byte | zxingcpp-net-own | jit | 34.83 | 3.08 | 1.20 to 5.13 | |
| decode-image/microqr-byte | boofcv | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 | 178.16 | 37.41 | 25.97 to 44.97 | |
| encode/rmqr-numeric | featherqr-jit | jit | 36.96 | 23.82 | 22.18 to 25.06 | |
| encode/rmqr-numeric | featherqr-jit-noavx | jit | 37.34 | 23.86 | 22.53 to 26.05 | |
| encode/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.98 | 0.22 | -0.14 to 0.64 | |
| encode/rmqr-numeric | zxingcpp-default | default | 1.01 | 0.04 | -0.02 to 0.10 | |
| encode/rmqr-numeric | zint-default | default | 0.96 | 0.03 | -0.01 to 0.08 | |
| encode/rmqr-numeric | zxingcpp-net | jit | 33.06 | 2.36 | 0.95 to 3.47 | |
| encode/rmqr-numeric | zxingcpp-net-own | jit | 32.74 | 2.41 | 1.03 to 3.97 | |
| decode-matrix/rmqr-numeric | featherqr-jit | jit | 35.14 | 23.61 | 22.02 to 25.39 | |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | jit | 35.12 | 24.55 | 22.67 to 25.95 | |
| decode-matrix/rmqr-numeric | featherqr-aot-default | nativeaot default | 2.02 | 0.12 | -0.72 to 0.64 | |
| decode-matrix/rmqr-numeric | zxingcpp-default | default | 1.00 | 0.08 | 0.01 to 0.12 | |
| decode-image/rmqr-numeric | featherqr-jit | jit | 35.32 | 49.48 | 47.70 to 51.18 | |
| decode-image/rmqr-numeric | featherqr-jit-noavx | jit | 35.47 | 50.23 | 48.89 to 51.71 | |
| decode-image/rmqr-numeric | featherqr-aot-default | nativeaot default | 1.96 | 0.15 | -0.07 to 0.30 | |
| decode-image/rmqr-numeric | zxingcpp-default | default | 1.12 | 0.12 | 0.02 to 0.18 | |
| decode-image/rmqr-numeric | zxingcpp-net | jit | 34.26 | 3.42 | 1.83 to 4.55 | |
| decode-image/rmqr-numeric | zxingcpp-net-own | jit | 34.59 | 3.11 | 1.81 to 4.68 | |
| encode/rmqr-alphanumeric | featherqr-jit | jit | 36.40 | 24.72 | 22.44 to 26.51 | |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | jit | 36.71 | 24.69 | 23.07 to 26.16 | |
| encode/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.97 | 0.08 | -0.18 to 0.52 | |
| encode/rmqr-alphanumeric | zxingcpp-default | default | 1.00 | 0.05 | 0.02 to 0.10 | |
| encode/rmqr-alphanumeric | zint-default | default | 0.96 | 0.03 | -0.01 to 0.07 | |
| encode/rmqr-alphanumeric | zxingcpp-net | jit | 32.89 | 2.06 | 1.02 to 3.20 | |
| encode/rmqr-alphanumeric | zxingcpp-net-own | jit | 32.63 | 2.08 | 1.00 to 3.37 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | jit | 35.08 | 24.01 | 21.73 to 25.97 | |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.38 | 24.66 | 22.52 to 26.22 | |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 1.92 | 0.07 | -0.38 to 0.27 | |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | default | 0.99 | 0.09 | 0.05 to 0.12 | |
| decode-image/rmqr-alphanumeric | featherqr-jit | jit | 34.86 | 50.62 | 49.17 to 52.03 | |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | jit | 35.07 | 50.42 | 49.31 to 51.64 | |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | nativeaot default | 2.02 | 0.13 | -0.06 to 0.37 | |
| decode-image/rmqr-alphanumeric | zxingcpp-default | default | 1.21 | 0.16 | 0.11 to 0.22 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net | jit | 34.86 | 2.82 | 1.44 to 4.24 | |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | jit | 34.09 | 3.60 | 2.22 to 4.80 | |
| encode/rmqr-byte | featherqr-jit | jit | 37.26 | 25.64 | 24.36 to 27.77 | |
| encode/rmqr-byte | featherqr-jit-noavx | jit | 37.19 | 25.71 | 24.24 to 27.33 | |
| encode/rmqr-byte | featherqr-aot-default | nativeaot default | 1.96 | 0.22 | -0.13 to 0.43 | |
| encode/rmqr-byte | zxingcpp-default | default | 0.99 | 0.11 | 0.07 to 0.15 | |
| encode/rmqr-byte | zint-default | default | 0.95 | 0.05 | 0.00 to 0.11 | |
| encode/rmqr-byte | zxingcpp-net | jit | 32.76 | 1.95 | 0.42 to 3.47 | |
| encode/rmqr-byte | zxingcpp-net-own | jit | 32.76 | 2.05 | 0.88 to 3.31 | |
| decode-matrix/rmqr-byte | featherqr-jit | jit | 34.97 | 26.39 | 24.91 to 27.59 | |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | jit | 35.61 | 26.21 | 24.22 to 27.58 | |
| decode-matrix/rmqr-byte | featherqr-aot-default | nativeaot default | 1.94 | 0.15 | -0.10 to 0.36 | |
| decode-matrix/rmqr-byte | zxingcpp-default | default | 1.01 | 0.09 | 0.06 to 0.13 | |
| decode-image/rmqr-byte | featherqr-jit | jit | 35.33 | 53.48 | 51.73 to 55.36 | |
| decode-image/rmqr-byte | featherqr-jit-noavx | jit | 36.18 | 53.01 | 51.29 to 54.88 | |
| decode-image/rmqr-byte | featherqr-aot-default | nativeaot default | 2.17 | 0.30 | 0.05 to 0.72 | |
| decode-image/rmqr-byte | zxingcpp-default | default | 1.61 | 0.40 | 0.31 to 0.46 | |
| decode-image/rmqr-byte | zxingcpp-net | jit | 35.07 | 3.73 | 2.35 to 4.82 | |
| decode-image/rmqr-byte | zxingcpp-net-own | jit | 35.09 | 3.94 | 2.91 to 5.49 | |

Start plus first call in ms (the cold process), and in brackets the first call alone. An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 73.16 (36.06) | 73.63 (36.02) | 2.38 (0.38) | 0.78 (0.18) | 1.11 (0.12) | 1.04 (0.08) | 35.11 (1.81) | 34.96 (2.04) | 93.05 (9.42) | 1.03 (0.05) | 0.76 (0.18) | 1.51 (0.11) | 1.38 (0.20) |  |  |  |  |
| decode-matrix/qr-numeric | 64.68 (28.71) | 66.08 (29.85) | 2.41 (0.33) |  | 1.09 (0.09) |  |  |  | 92.45 (5.73) |  |  | 1.41 (0.01) |  | 0.67 (0.08) | 0.94 (-0.01) |  |  |
| decode-image/qr-numeric | 93.04 (57.12) | 93.83 (57.67) | 2.49 (0.35) |  | 1.33 (0.15) |  | 39.40 (3.83) | 39.04 (3.33) | 108.00 (17.85) |  |  | 1.64 (0.19) |  | 2.88 (2.25) | 1.63 (0.53) | 251.95 (43.03) | 3.02 (1.02) |
| encode/qr-alphanumeric | 75.33 (37.52) | 75.91 (37.55) | 2.49 (0.39) | 0.80 (0.20) | 1.17 (0.16) | 1.09 (0.13) | 36.24 (1.75) | 36.26 (1.68) | 96.32 (11.45) | 1.04 (0.04) | 0.88 (0.30) | 1.72 (0.29) | 1.47 (0.24) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 66.16 (29.71) | 66.85 (30.22) | 2.42 (0.32) |  | 1.10 (0.08) |  |  |  | 95.03 (4.63) |  |  | 1.48 (0.02) |  | 0.71 (0.13) | 0.97 (0.02) |  |  |
| decode-image/qr-alphanumeric | 94.99 (58.80) | 95.94 (59.09) | 2.60 (0.43) |  | 1.43 (0.15) |  | 39.47 (3.20) | 39.49 (2.95) | 108.47 (16.71) |  |  | 1.79 (0.32) |  | 3.42 (2.76) | 1.84 (0.67) | 260.41 (49.83) | 3.40 (1.27) |
| encode/qr-url | 75.46 (37.66) | 75.93 (37.69) | 2.77 (0.69) | 0.82 (0.22) | 1.19 (0.19) | 1.11 (0.14) | 36.59 (2.34) | 36.59 (2.17) | 98.24 (11.97) | 1.08 (0.09) | 1.00 (0.40) | 1.82 (0.37) | 1.65 (0.39) |  |  |  |  |
| decode-matrix/qr-url | 67.43 (30.68) | 66.57 (29.98) | 2.43 (0.41) |  | 1.10 (0.10) |  |  |  | 95.96 (7.75) |  |  | 1.52 (0.05) |  | 0.79 (0.19) | 0.98 (0.01) |  |  |
| decode-image/qr-url | 95.07 (59.23) | 96.84 (59.57) | 2.70 (0.49) |  | 1.47 (0.19) |  | 39.63 (3.41) | 39.64 (3.48) | 109.50 (17.49) |  |  | 1.85 (0.38) |  | 3.83 (3.17) | 1.95 (0.74) | 259.23 (46.25) | 3.68 (1.54) |
| encode/qr-unicode | 74.95 (37.02) | 75.19 (36.96) | 2.48 (0.41) | 0.85 (0.24) | 1.26 (0.25) | 1.16 (0.17) | rejected | rejected | 112.31 (26.80) | 1.10 (0.10) | rejected | 1.95 (0.54) | 1.85 (0.59) |  |  |  |  |
| decode-matrix/qr-unicode | 66.21 (29.99) | 66.82 (30.01) | 2.47 (0.40) |  | 1.12 (0.12) |  |  |  | 107.91 (19.12) |  |  | 1.50 (0.04) |  | 0.89 (0.29) | 0.99 (0.04) |  |  |
| decode-image/qr-unicode | 95.82 (59.63) | 95.65 (59.08) | 2.61 (0.39) |  | 1.55 (0.21) |  | 39.50 (2.70) | 39.63 (3.23) | 125.82 (34.92) |  |  | 1.94 (0.44) |  | 4.19 (3.50) | 2.08 (0.81) | 263.02 (48.64) | 4.03 (1.82) |
| encode/qr-wifi | 76.30 (38.39) | 76.46 (37.72) | 2.81 (0.64) | 0.82 (0.21) | 1.19 (0.18) | 1.11 (0.14) | 36.44 (2.14) | 36.05 (1.56) | 100.23 (11.97) | 1.10 (0.10) | 1.00 (0.40) | 1.80 (0.36) | 1.64 (0.40) |  |  |  |  |
| decode-matrix/qr-wifi | 66.54 (30.28) | 66.87 (30.08) | 2.59 (0.48) |  | 1.16 (0.14) |  |  |  | 95.91 (6.75) |  |  | 1.49 (0.04) |  | 0.80 (0.19) | 0.98 (0.02) |  |  |
| decode-image/qr-wifi | 96.43 (60.12) | 96.73 (59.73) | 2.58 (0.34) |  | 1.46 (0.18) |  | 39.84 (3.79) | 39.84 (3.81) | 108.81 (18.37) |  |  | 1.82 (0.37) |  | 3.78 (3.12) | 1.94 (0.73) | 259.04 (47.47) | 3.64 (1.54) |
| encode/microqr-numeric | 56.66 (18.36) | 57.62 (18.61) | 2.26 (0.17) |  | 1.07 (0.05) | 1.00 (0.02) | 36.23 (1.91) | 36.18 (2.07) |  | 1.01 (0.03) | 0.61 (0.03) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 57.63 (21.24) | 57.57 (21.49) | 2.13 (0.03) |  | 1.10 (0.08) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 83.53 (47.74) | 83.70 (47.23) | 2.32 (0.20) |  | 1.17 (0.11) |  | 39.17 (3.58) | 38.63 (3.08) |  |  |  |  |  |  |  | 215.35 (31.73) |  |
| encode/microqr-alphanumeric | 56.28 (18.03) | 57.02 (18.30) | 2.21 (0.10) |  | 1.05 (0.04) | 0.99 (0.03) | 35.91 (1.85) | 36.17 (1.70) |  | 1.01 (0.03) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 57.90 (21.75) | 58.08 (21.60) | 2.18 (0.02) |  | 1.09 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 82.62 (47.16) | 82.44 (46.18) | 2.26 (0.09) |  | 1.21 (0.13) |  | 38.80 (2.59) | 38.98 (3.75) |  |  |  |  |  |  |  | 217.82 (35.93) |  |
| encode/microqr-byte | 55.58 (18.41) | 55.71 (18.04) | 2.13 (0.09) |  | 1.06 (0.05) | 0.99 (0.03) | 35.43 (2.02) | 35.09 (1.81) |  | 0.99 (-0.00) | 0.59 (0.02) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 57.20 (21.48) | 57.67 (21.38) | 2.08 (0.08) |  | 1.09 (0.07) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 82.09 (46.24) | 83.04 (46.63) | 2.29 (0.17) |  | 1.21 (0.11) |  | 38.39 (3.02) | 37.91 (3.08) |  |  |  |  |  |  |  | 215.56 (37.41) |  |
| encode/rmqr-numeric | 60.78 (23.82) | 61.20 (23.86) | 2.20 (0.22) |  | 1.05 (0.04) | 0.99 (0.03) | 35.42 (2.36) | 35.15 (2.41) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 58.74 (23.61) | 59.67 (24.55) | 2.14 (0.12) |  | 1.08 (0.08) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 84.80 (49.48) | 85.70 (50.23) | 2.12 (0.15) |  | 1.24 (0.12) |  | 37.67 (3.42) | 37.70 (3.11) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 61.12 (24.72) | 61.40 (24.69) | 2.05 (0.08) |  | 1.05 (0.05) | 0.99 (0.03) | 34.95 (2.06) | 34.70 (2.08) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 59.09 (24.01) | 60.03 (24.66) | 1.99 (0.07) |  | 1.07 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 85.48 (50.62) | 85.49 (50.42) | 2.15 (0.13) |  | 1.37 (0.16) |  | 37.68 (2.82) | 37.69 (3.60) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 62.89 (25.64) | 62.90 (25.71) | 2.19 (0.22) |  | 1.10 (0.11) | 1.00 (0.05) | 34.70 (1.95) | 34.81 (2.05) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 61.36 (26.39) | 61.82 (26.21) | 2.09 (0.15) |  | 1.10 (0.09) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 88.81 (53.48) | 89.19 (53.01) | 2.47 (0.30) |  | 2.01 (0.40) |  | 38.80 (3.73) | 39.03 (3.94) |  |  |  |  |  |  |  |  |  |
