5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-aot-default | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-arm64 | nativeaot default | vector128 vectorByteCount=16 advSimd dp |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| zxingcpp-default | zxing-cpp 3.2.0 | g++ 13.3.0 | default |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zxingcpp-net | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-arm64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-arm64 | jit |  |
| zxing-java | ZXing 3.5.4 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.15.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| gozxing-default | gozxing 0.1.1 | go1.27.4 | default |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.4 | default |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.712 | 1.703 to 1.714 | 0.6 % | 11481 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.704 | 1.702 to 1.712 | 0.6 % | 11418 |  |
| encode/qr-numeric | featherqr-aot-default | 1.783 | 1.778 to 1.788 | 0.6 % | 10965 |  |
| encode/qr-numeric | fast_qr-default | 30.586 | 30.568 to 30.700 | 0.4 % | 650 |  |
| encode/qr-numeric | zxingcpp-default | 42.381 | 42.207 to 42.412 | 0.5 % | 469 |  |
| encode/qr-numeric | zint-default | 18.907 | 18.771 to 19.592 | 4.3 % | 1020 |  |
| encode/qr-numeric | zxingcpp-net | 39.660 | 39.389 to 39.895 | 1.3 % | 495 |  |
| encode/qr-numeric | zxingcpp-net-own | 39.479 | 39.350 to 39.687 | 0.9 % | 500 |  |
| encode/qr-numeric | zxing-java | 37.144 | 36.231 to 38.717 | 6.7 % | 2589 |  |
| encode/qr-numeric | libqrencode | 17.454 | 17.395 to 17.496 | 0.6 % | 1139 |  |
| encode/qr-numeric | qrcode-default | 148.848 | 148.343 to 149.253 | 0.6 % | 133 |  |
| encode/qr-numeric | gozxing-default | 74.753 | 74.007 to 75.325 | 1.8 % | 267 |  |
| encode/qr-numeric | go-qrcode-default | 98.103 | 97.769 to 98.734 | 1.0 % | 205 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.462 | 0.460 to 0.463 | 0.6 % | 40037 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.460 | 0.458 to 0.469 | 2.4 % | 40336 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.483 | 0.481 to 0.484 | 0.6 % | 38473 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.055 | 22.039 to 22.082 | 0.2 % | 903 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.836 | 3.835 to 3.843 | 0.2 % | 5165 |  |
| decode-matrix/qr-numeric | zxing-java | 2.165 | 2.071 to 2.166 | 4.4 % | 45469 |  |
| decode-matrix/qr-numeric | quirc-default | 1.654 | 1.642 to 1.663 | 1.2 % | 11833 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.926 | 3.881 to 3.949 | 1.7 % | 5068 |  |
| decode-image/qr-numeric | featherqr-jit | 17.635 | 17.472 to 17.759 | 1.6 % | 1128 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.633 | 17.616 to 17.731 | 0.7 % | 1128 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.239 | 19.211 to 19.257 | 0.2 % | 1036 |  |
| decode-image/qr-numeric | rqrr-default | 2022.108 | 2021.982 to 2022.890 | 0.0 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 77.262 | 77.194 to 77.362 | 0.2 % | 257 |  |
| decode-image/qr-numeric | zxingcpp-net | 80.890 | 80.712 to 81.109 | 0.5 % | 245 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.289 | 81.035 to 81.642 | 0.7 % | 244 |  |
| decode-image/qr-numeric | boofcv | 409.008 | 403.960 to 415.361 | 2.8 % | 234 |  |
| decode-image/qr-numeric | zxing-java | 132.014 | 130.544 to 137.085 | 5.0 % | 743 |  |
| decode-image/qr-numeric | quirc-default | 475.530 | 475.511 to 475.673 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 698.421 | 697.110 to 703.155 | 0.9 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.183 | 171.004 to 171.299 | 0.2 % | 116 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.259 | 2.253 to 2.263 | 0.5 % | 8659 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.260 | 2.251 to 2.265 | 0.6 % | 8669 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.346 | 2.342 to 2.353 | 0.4 % | 8378 |  |
| encode/qr-alphanumeric | fast_qr-default | 41.004 | 40.974 to 41.032 | 0.1 % | 486 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.595 | 68.281 to 68.850 | 0.8 % | 289 |  |
| encode/qr-alphanumeric | zint-default | 40.023 | 39.812 to 40.431 | 1.5 % | 494 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.361 | 69.112 to 69.652 | 0.8 % | 286 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 69.033 | 68.932 to 69.279 | 0.5 % | 287 |  |
| encode/qr-alphanumeric | zxing-java | 78.210 | 76.291 to 79.155 | 3.7 % | 1257 |  |
| encode/qr-alphanumeric | libqrencode | 25.846 | 25.595 to 26.010 | 1.6 % | 765 |  |
| encode/qr-alphanumeric | qrcode-default | 229.904 | 229.323 to 230.671 | 0.6 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 138.953 | 137.138 to 139.308 | 1.6 % | 145 |  |
| encode/qr-alphanumeric | go-qrcode-default | 174.956 | 174.015 to 175.652 | 0.9 % | 114 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.585 | 0.583 to 0.588 | 0.8 % | 32036 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.584 | 0.583 to 0.586 | 0.5 % | 32174 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.607 | 0.607 to 0.612 | 0.7 % | 30894 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.165 | 46.129 to 46.206 | 0.2 % | 432 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.514 | 5.508 to 5.530 | 0.4 % | 3602 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.057 | 4.019 to 4.066 | 1.2 % | 24361 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.680 | 3.670 to 3.861 | 5.2 % | 5356 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.265 | 6.206 to 6.336 | 2.1 % | 3161 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.232 | 22.147 to 22.394 | 1.1 % | 893 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.198 | 22.045 to 22.310 | 1.2 % | 894 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.740 | 24.700 to 25.019 | 1.3 % | 798 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2511.874 | 2511.140 to 2513.145 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.739 | 62.651 to 62.785 | 0.2 % | 318 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 67.091 | 67.024 to 67.276 | 0.4 % | 296 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.731 | 67.465 to 67.738 | 0.4 % | 294 |  |
| decode-image/qr-alphanumeric | boofcv | 495.894 | 491.904 to 505.417 | 2.7 % | 197 |  |
| decode-image/qr-alphanumeric | zxing-java | 174.521 | 171.251 to 190.648 | 11.1 % | 532 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.280 | 590.098 to 590.425 | 0.1 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 920.452 | 916.803 to 921.375 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 226.069 | 225.928 to 226.135 | 0.1 % | 88 |  |
| encode/qr-url | featherqr-jit | 2.815 | 2.813 to 2.823 | 0.3 % | 7009 |  |
| encode/qr-url | featherqr-jit-noavx | 2.815 | 2.811 to 2.826 | 0.6 % | 7013 |  |
| encode/qr-url | featherqr-aot-default | 2.874 | 2.870 to 2.883 | 0.5 % | 6858 |  |
| encode/qr-url | fast_qr-default | 53.435 | 53.373 to 53.566 | 0.4 % | 372 |  |
| encode/qr-url | zxingcpp-default | 102.224 | 101.841 to 102.348 | 0.5 % | 194 |  |
| encode/qr-url | zint-default | 65.761 | 65.389 to 66.157 | 1.2 % | 301 |  |
| encode/qr-url | zxingcpp-net | 103.755 | 103.676 to 104.341 | 0.6 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 103.362 | 103.285 to 103.967 | 0.7 % | 192 |  |
| encode/qr-url | zxing-java | 121.886 | 121.716 to 123.185 | 1.2 % | 808 |  |
| encode/qr-url | libqrencode | 38.542 | 38.188 to 38.584 | 1.0 % | 515 |  |
| encode/qr-url | qrcode-default | 327.191 | 326.895 to 327.984 | 0.3 % | 60 |  |
| encode/qr-url | gozxing-default | 217.534 | 216.852 to 219.090 | 1.0 % | 91 |  |
| encode/qr-url | go-qrcode-default | 312.089 | 309.726 to 312.705 | 1.0 % | 65 |  |
| decode-matrix/qr-url | featherqr-jit | 0.705 | 0.702 to 0.707 | 0.7 % | 26800 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.705 | 0.701 to 0.710 | 1.3 % | 26637 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.735 | 0.734 to 0.736 | 0.2 % | 25801 |  |
| decode-matrix/qr-url | rqrr-default | 101.380 | 101.306 to 101.439 | 0.1 % | 197 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.929 | 7.923 to 7.941 | 0.2 % | 2507 |  |
| decode-matrix/qr-url | zxing-java | 8.166 | 8.138 to 8.193 | 0.7 % | 11899 |  |
| decode-matrix/qr-url | quirc-default | 6.129 | 6.094 to 6.143 | 0.8 % | 3232 |  |
| decode-matrix/qr-url | gozxing-default | 10.633 | 10.490 to 10.634 | 1.4 % | 1872 |  |
| decode-image/qr-url | featherqr-jit | 26.895 | 26.761 to 26.924 | 0.6 % | 741 |  |
| decode-image/qr-url | featherqr-jit-noavx | 26.966 | 26.740 to 27.001 | 1.0 % | 741 |  |
| decode-image/qr-url | featherqr-aot-default | 29.577 | 29.531 to 29.617 | 0.3 % | 674 |  |
| decode-image/qr-url | rqrr-default | 2857.556 | 2856.550 to 2858.911 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 76.131 | 76.062 to 76.166 | 0.1 % | 262 |  |
| decode-image/qr-url | zxingcpp-net | 81.327 | 80.809 to 81.712 | 1.1 % | 243 |  |
| decode-image/qr-url | zxingcpp-net-own | 80.921 | 80.883 to 81.045 | 0.2 % | 245 |  |
| decode-image/qr-url | boofcv | 573.039 | 547.723 to 580.165 | 5.7 % | 172 |  |
| decode-image/qr-url | zxing-java | 228.796 | 220.330 to 230.714 | 4.5 % | 439 |  |
| decode-image/qr-url | quirc-default | 664.124 | 662.196 to 664.196 | 0.3 % | 30 |  |
| decode-image/qr-url | zbar | 1157.002 | 1154.759 to 1163.865 | 0.8 % | 17 |  |
| decode-image/qr-url | gozxing-default | 285.750 | 285.621 to 285.872 | 0.1 % | 70 |  |
| encode/qr-unicode | featherqr-jit | 3.163 | 3.158 to 3.169 | 0.3 % | 6225 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.168 | 3.162 to 3.174 | 0.4 % | 6224 |  |
| encode/qr-unicode | featherqr-aot-default | 3.309 | 3.308 to 3.313 | 0.2 % | 5968 |  |
| encode/qr-unicode | fast_qr-default | 67.844 | 67.698 to 67.949 | 0.4 % | 293 |  |
| encode/qr-unicode | zxingcpp-default | 144.573 | 144.367 to 144.949 | 0.4 % | 137 |  |
| encode/qr-unicode | zint-default | 97.409 | 97.181 to 97.730 | 0.6 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 178.372 | 175.985 to 187.099 | 6.2 % | 532 |  |
| encode/qr-unicode | libqrencode | 56.350 | 55.909 to 56.723 | 1.4 % | 352 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 317.078 | 313.920 to 318.839 | 1.6 % | 62 |  |
| encode/qr-unicode | go-qrcode-default | 507.291 | 494.193 to 527.108 | 6.5 % | 38 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.953 | 0.952 to 0.955 | 0.4 % | 20172 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.953 | 0.948 to 0.955 | 0.8 % | 20171 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.988 | 0.987 to 0.989 | 0.3 % | 19503 |  |
| decode-matrix/qr-unicode | rqrr-default | 187.238 | 187.012 to 187.380 | 0.2 % | 106 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.943 | 10.921 to 10.948 | 0.2 % | 1817 |  |
| decode-matrix/qr-unicode | zxing-java | 14.431 | 14.338 to 14.437 | 0.7 % | 6802 |  |
| decode-matrix/qr-unicode | quirc-default | 9.135 | 9.103 to 9.159 | 0.6 % | 2172 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.935 | 16.884 to 17.044 | 0.9 % | 1173 |  |
| decode-image/qr-unicode | featherqr-jit | 29.617 | 29.470 to 30.023 | 1.9 % | 662 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 29.696 | 29.485 to 29.745 | 0.9 % | 669 |  |
| decode-image/qr-unicode | featherqr-aot-default | 32.912 | 32.887 to 32.956 | 0.2 % | 606 |  |
| decode-image/qr-unicode | rqrr-default | 3189.413 | 3188.264 to 3190.676 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 92.281 | 92.199 to 93.006 | 0.9 % | 214 |  |
| decode-image/qr-unicode | zxingcpp-net | 98.976 | 98.741 to 99.940 | 1.2 % | 199 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 98.611 | 98.105 to 100.663 | 2.6 % | 197 |  |
| decode-image/qr-unicode | boofcv | 673.076 | 666.083 to 680.340 | 2.1 % | 148 |  |
| decode-image/qr-unicode | zxing-java | 281.138 | 268.119 to 283.845 | 5.6 % | 356 |  |
| decode-image/qr-unicode | quirc-default | 714.725 | 714.065 to 714.850 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1449.055 | 1448.426 to 1456.353 | 0.5 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 354.005 | 353.697 to 354.667 | 0.3 % | 56 |  |
| encode/qr-wifi | featherqr-jit | 2.718 | 2.714 to 2.719 | 0.2 % | 7244 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.714 | 2.707 to 2.718 | 0.4 % | 7277 |  |
| encode/qr-wifi | featherqr-aot-default | 2.775 | 2.762 to 2.776 | 0.5 % | 7107 |  |
| encode/qr-wifi | fast_qr-default | 53.178 | 53.136 to 53.551 | 0.8 % | 373 |  |
| encode/qr-wifi | zxingcpp-default | 102.461 | 102.333 to 102.584 | 0.2 % | 194 |  |
| encode/qr-wifi | zint-default | 66.834 | 66.512 to 67.094 | 0.9 % | 297 |  |
| encode/qr-wifi | zxingcpp-net | 104.009 | 103.726 to 104.210 | 0.5 % | 191 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.064 | 103.898 to 104.320 | 0.4 % | 190 |  |
| encode/qr-wifi | zxing-java | 121.116 | 119.642 to 121.937 | 1.9 % | 822 |  |
| encode/qr-wifi | libqrencode | 38.272 | 37.994 to 38.398 | 1.1 % | 515 |  |
| encode/qr-wifi | qrcode-default | 326.387 | 326.002 to 326.679 | 0.2 % | 61 |  |
| encode/qr-wifi | gozxing-default | 219.374 | 217.894 to 220.238 | 1.1 % | 91 |  |
| encode/qr-wifi | go-qrcode-default | 308.313 | 288.337 to 314.223 | 8.4 % | 64 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.718 | 0.717 to 0.722 | 0.8 % | 26446 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.718 | 0.717 to 0.723 | 0.8 % | 26330 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.750 | 0.749 to 0.751 | 0.2 % | 25366 |  |
| decode-matrix/qr-wifi | rqrr-default | 101.033 | 100.935 to 101.089 | 0.2 % | 197 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.948 | 7.947 to 7.973 | 0.3 % | 2500 |  |
| decode-matrix/qr-wifi | zxing-java | 8.350 | 8.336 to 8.369 | 0.4 % | 11672 |  |
| decode-matrix/qr-wifi | quirc-default | 6.068 | 6.044 to 6.132 | 1.5 % | 3258 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.802 | 10.674 to 10.845 | 1.6 % | 1856 |  |
| decode-image/qr-wifi | featherqr-jit | 25.056 | 24.885 to 25.210 | 1.3 % | 795 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.122 | 24.995 to 25.158 | 0.6 % | 792 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.599 | 27.587 to 27.680 | 0.3 % | 721 |  |
| decode-image/qr-wifi | rqrr-default | 2838.928 | 2837.404 to 2840.827 | 0.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 78.027 | 77.936 to 78.142 | 0.3 % | 255 |  |
| decode-image/qr-wifi | zxingcpp-net | 82.999 | 82.475 to 83.351 | 1.1 % | 239 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 82.821 | 82.665 to 82.893 | 0.3 % | 240 |  |
| decode-image/qr-wifi | boofcv | 574.874 | 572.652 to 581.732 | 1.6 % | 175 |  |
| decode-image/qr-wifi | zxing-java | 225.213 | 217.030 to 229.865 | 5.7 % | 441 |  |
| decode-image/qr-wifi | quirc-default | 653.102 | 652.504 to 654.126 | 0.2 % | 30 |  |
| decode-image/qr-wifi | zbar | 1176.981 | 1172.850 to 1181.338 | 0.7 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 283.282 | 282.760 to 283.624 | 0.3 % | 70 |  |
| encode/microqr-numeric | featherqr-jit | 0.292 | 0.291 to 0.295 | 1.3 % | 61244 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.293 | 0.292 to 0.293 | 0.5 % | 61423 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.306 | 0.305 to 0.307 | 0.6 % | 59028 |  |
| encode/microqr-numeric | zxingcpp-default | 5.128 | 5.117 to 5.159 | 0.8 % | 3850 |  |
| encode/microqr-numeric | zint-default | 1.809 | 1.803 to 1.811 | 0.4 % | 10854 |  |
| encode/microqr-numeric | zxingcpp-net | 5.827 | 5.809 to 5.852 | 0.7 % | 3382 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.824 | 5.803 to 5.856 | 0.9 % | 3347 |  |
| encode/microqr-numeric | libqrencode | 1.334 | 1.333 to 1.337 | 0.2 % | 14661 |  |
| encode/microqr-numeric | qrcode-default | 2.896 | 2.893 to 2.898 | 0.2 % | 6810 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.297 | 0.291 to 0.299 | 2.5 % | 60471 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.296 | 0.288 to 0.298 | 3.3 % | 61134 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.318 | 0.317 to 0.318 | 0.3 % | 57240 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.868 | 1.866 to 1.871 | 0.3 % | 10489 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.968 | 6.947 to 7.003 | 0.8 % | 2841 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.966 | 6.958 to 6.991 | 0.5 % | 2845 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.621 | 7.602 to 7.659 | 0.8 % | 2600 |  |
| decode-image/microqr-numeric | zxingcpp-default | 92.092 | 91.942 to 92.148 | 0.2 % | 216 |  |
| decode-image/microqr-numeric | zxingcpp-net | 94.278 | 93.979 to 94.449 | 0.5 % | 211 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 94.455 | 94.167 to 94.588 | 0.4 % | 210 |  |
| decode-image/microqr-numeric | boofcv | 184.310 | 181.916 to 186.405 | 2.4 % | 530 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.369 | 0.367 to 0.371 | 1.1 % | 49678 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.368 | 0.367 to 0.371 | 1.0 % | 49521 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.378 | 0.376 to 0.379 | 0.9 % | 48424 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.070 | 6.049 to 6.093 | 0.7 % | 3262 |  |
| encode/microqr-alphanumeric | zint-default | 2.211 | 2.198 to 2.227 | 1.3 % | 8858 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.775 | 6.748 to 6.788 | 0.6 % | 2920 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.800 | 6.758 to 6.814 | 0.8 % | 2905 |  |
| encode/microqr-alphanumeric | libqrencode | 1.812 | 1.810 to 1.817 | 0.4 % | 10841 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.381 | 0.381 to 0.382 | 0.2 % | 48433 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.381 | 0.378 to 0.382 | 1.2 % | 48541 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.418 | 0.417 to 0.424 | 1.7 % | 42712 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.865 | 2.864 to 2.871 | 0.2 % | 6870 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.874 | 8.843 to 8.912 | 0.8 % | 2235 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.846 | 8.832 to 8.911 | 0.9 % | 2248 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.715 | 9.692 to 9.727 | 0.4 % | 2048 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 99.915 | 99.735 to 100.021 | 0.3 % | 199 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.898 | 102.798 to 103.132 | 0.3 % | 193 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 103.007 | 102.532 to 103.099 | 0.5 % | 193 |  |
| decode-image/microqr-alphanumeric | boofcv | 231.494 | 228.593 to 234.624 | 2.6 % | 421 |  |
| encode/microqr-byte | featherqr-jit | 0.400 | 0.397 to 0.401 | 0.9 % | 45714 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.399 | 0.396 to 0.401 | 1.3 % | 45890 |  |
| encode/microqr-byte | featherqr-aot-default | 0.412 | 0.411 to 0.412 | 0.3 % | 44698 |  |
| encode/microqr-byte | zxingcpp-default | 6.443 | 6.426 to 6.464 | 0.6 % | 3075 |  |
| encode/microqr-byte | zint-default | 2.352 | 2.347 to 2.358 | 0.4 % | 8371 |  |
| encode/microqr-byte | zxingcpp-net | 7.158 | 7.095 to 7.169 | 1.0 % | 2728 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.158 | 7.059 to 7.325 | 3.7 % | 2705 |  |
| encode/microqr-byte | libqrencode | 2.395 | 2.392 to 2.396 | 0.2 % | 8243 |  |
| encode/microqr-byte | qrcode-default | 4.643 | 4.640 to 4.664 | 0.5 % | 4252 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.475 | 0.471 to 0.477 | 1.3 % | 40532 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.471 | 0.469 to 0.480 | 2.5 % | 40499 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.504 | 0.504 to 0.504 | 0.2 % | 37420 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.118 | 3.115 to 3.126 | 0.3 % | 6300 |  |
| decode-image/microqr-byte | featherqr-jit | 8.736 | 8.697 to 8.767 | 0.8 % | 2273 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.741 | 8.706 to 8.793 | 1.0 % | 2269 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.612 | 9.587 to 9.651 | 0.7 % | 2067 |  |
| decode-image/microqr-byte | zxingcpp-default | 99.731 | 99.584 to 100.550 | 1.0 % | 198 |  |
| decode-image/microqr-byte | zxingcpp-net | 103.036 | 102.878 to 103.166 | 0.3 % | 193 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 103.117 | 102.921 to 103.176 | 0.2 % | 193 |  |
| decode-image/microqr-byte | boofcv | 237.799 | 234.404 to 244.160 | 4.1 % | 403 |  |
| encode/rmqr-numeric | featherqr-jit | 0.332 | 0.331 to 0.337 | 1.8 % | 55097 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.326 | 0.324 to 0.332 | 2.6 % | 54914 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.344 | 0.343 to 0.345 | 0.8 % | 52798 |  |
| encode/rmqr-numeric | zxingcpp-default | 4.999 | 4.979 to 5.011 | 0.6 % | 3956 |  |
| encode/rmqr-numeric | zint-default | 1.597 | 1.579 to 1.609 | 1.9 % | 12229 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.727 | 5.718 to 5.778 | 1.0 % | 3425 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.714 | 5.695 to 5.777 | 1.4 % | 3432 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.264 | 0.263 to 0.265 | 0.8 % | 65196 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.264 to 0.265 | 0.3 % | 64922 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.287 | 0.287 to 0.288 | 0.4 % | 62513 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.618 | 2.615 to 2.624 | 0.3 % | 7491 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.584 | 8.572 to 8.599 | 0.3 % | 2310 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.579 | 8.562 to 8.592 | 0.4 % | 2313 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.805 | 9.752 to 9.858 | 1.1 % | 2020 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 113.546 | 113.293 to 113.653 | 0.3 % | 175 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 116.591 | 116.391 to 116.951 | 0.5 % | 170 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 116.703 | 116.403 to 117.120 | 0.6 % | 170 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.551 | 0.548 to 0.554 | 1.0 % | 34036 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.549 | 0.548 to 0.551 | 0.5 % | 33999 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.561 | 0.557 to 0.561 | 0.8 % | 33480 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.324 | 10.310 to 10.504 | 1.9 % | 1898 |  |
| encode/rmqr-alphanumeric | zint-default | 3.899 | 3.891 to 3.951 | 1.5 % | 5023 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.298 | 11.229 to 11.387 | 1.4 % | 1748 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 11.244 | 11.218 to 11.293 | 0.7 % | 1757 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.480 | 0.479 to 0.480 | 0.2 % | 38230 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.479 | 0.479 to 0.480 | 0.3 % | 38228 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.497 | 0.496 to 0.502 | 1.1 % | 37517 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.284 | 6.283 to 6.303 | 0.3 % | 3152 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.460 | 14.430 to 14.501 | 0.5 % | 1366 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.436 | 14.386 to 14.509 | 0.9 % | 1372 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.744 | 16.728 to 16.786 | 0.3 % | 1189 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 223.898 | 223.481 to 224.249 | 0.3 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 229.280 | 229.069 to 230.262 | 0.5 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 229.630 | 229.541 to 230.173 | 0.3 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.521 | 1.515 to 1.530 | 1.0 % | 12767 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.522 | 1.516 to 1.533 | 1.1 % | 12739 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.585 | 1.571 to 1.592 | 1.3 % | 12225 |  |
| encode/rmqr-byte | zxingcpp-default | 33.343 | 33.290 to 33.487 | 0.6 % | 595 |  |
| encode/rmqr-byte | zint-default | 13.656 | 13.540 to 13.816 | 2.0 % | 1443 |  |
| encode/rmqr-byte | zxingcpp-net | 34.824 | 34.716 to 35.024 | 0.9 % | 567 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.917 | 34.794 to 34.996 | 0.6 % | 566 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.311 | 1.307 to 1.329 | 1.7 % | 14572 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.326 | 1.309 to 1.327 | 1.4 % | 14527 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.331 | 1.329 to 1.335 | 0.4 % | 14622 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 24.123 | 24.119 to 24.155 | 0.1 % | 826 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.045 | 39.888 to 41.037 | 2.9 % | 489 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 40.198 | 40.126 to 40.274 | 0.4 % | 488 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 46.988 | 46.930 to 47.106 | 0.4 % | 424 |  |
| decode-image/rmqr-byte | zxingcpp-default | 488.690 | 485.314 to 490.415 | 1.0 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 502.449 | 499.926 to 502.732 | 0.6 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 503.810 | 501.601 to 504.336 | 0.5 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.712 (1.00) | 1.704 (1.00) | 1.783 (1.04) | 30.586 (17.86) | 42.381 (24.75) | 18.907 (11.04) | 39.660 (23.16) | 39.479 (23.06) | 37.144 (21.69) | 17.454 (10.19) | 148.848 (86.94) | 74.753 (43.66) | 98.103 (57.30) |  |  |  |  |
| decode-matrix/qr-numeric | 0.462 (1.00) | 0.460 (1.00) | 0.483 (1.05) |  | 3.836 (8.31) |  |  |  | 2.165 (4.69) |  |  | 3.926 (8.51) |  | 22.055 (47.79) | 1.654 (3.58) |  |  |
| decode-image/qr-numeric | 17.635 (1.00) | 17.633 (1.00) | 19.239 (1.09) |  | 77.262 (4.38) |  | 80.890 (4.59) | 81.289 (4.61) | 132.014 (7.49) |  |  | 171.183 (9.71) |  | 2022.108 (114.67) | 475.530 (26.97) | 409.008 (23.19) | 698.421 (39.60) |
| encode/qr-alphanumeric | 2.259 (1.00) | 2.260 (1.00) | 2.346 (1.04) | 41.004 (18.15) | 68.595 (30.36) | 40.023 (17.71) | 69.361 (30.70) | 69.033 (30.55) | 78.210 (34.61) | 25.846 (11.44) | 229.904 (101.75) | 138.953 (61.50) | 174.956 (77.43) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.585 (1.00) | 0.584 (1.00) | 0.607 (1.04) |  | 5.514 (9.42) |  |  |  | 4.057 (6.93) |  |  | 6.265 (10.71) |  | 46.165 (78.89) | 3.680 (6.29) |  |  |
| decode-image/qr-alphanumeric | 22.232 (1.00) | 22.198 (1.00) | 24.740 (1.11) |  | 62.739 (2.82) |  | 67.091 (3.02) | 67.731 (3.05) | 174.521 (7.85) |  |  | 226.069 (10.17) |  | 2511.874 (112.98) | 590.280 (26.55) | 495.894 (22.30) | 920.452 (41.40) |
| encode/qr-url | 2.815 (1.00) | 2.815 (1.00) | 2.874 (1.02) | 53.435 (18.98) | 102.224 (36.31) | 65.761 (23.36) | 103.755 (36.86) | 103.362 (36.72) | 121.886 (43.30) | 38.542 (13.69) | 327.191 (116.23) | 217.534 (77.28) | 312.089 (110.87) |  |  |  |  |
| decode-matrix/qr-url | 0.705 (1.00) | 0.705 (1.00) | 0.735 (1.04) |  | 7.929 (11.25) |  |  |  | 8.166 (11.58) |  |  | 10.633 (15.08) |  | 101.380 (143.81) | 6.129 (8.69) |  |  |
| decode-image/qr-url | 26.895 (1.00) | 26.966 (1.00) | 29.577 (1.10) |  | 76.131 (2.83) |  | 81.327 (3.02) | 80.921 (3.01) | 228.796 (8.51) |  |  | 285.750 (10.62) |  | 2857.556 (106.25) | 664.124 (24.69) | 573.039 (21.31) | 1157.002 (43.02) |
| encode/qr-unicode | 3.163 (1.00) | 3.168 (1.00) | 3.309 (1.05) | 67.844 (21.45) | 144.573 (45.71) | 97.409 (30.80) | rejected | rejected | 178.372 (56.40) | 56.350 (17.82) | rejected | 317.078 (100.26) | 507.291 (160.40) |  |  |  |  |
| decode-matrix/qr-unicode | 0.953 (1.00) | 0.953 (1.00) | 0.988 (1.04) |  | 10.943 (11.48) |  |  |  | 14.431 (15.14) |  |  | 16.935 (17.77) |  | 187.238 (196.46) | 9.135 (9.59) |  |  |
| decode-image/qr-unicode | 29.617 (1.00) | 29.696 (1.00) | 32.912 (1.11) |  | 92.281 (3.12) |  | 98.976 (3.34) | 98.611 (3.33) | 281.138 (9.49) |  |  | 354.005 (11.95) |  | 3189.413 (107.69) | 714.725 (24.13) | 673.076 (22.73) | 1449.055 (48.93) |
| encode/qr-wifi | 2.718 (1.00) | 2.714 (1.00) | 2.775 (1.02) | 53.178 (19.56) | 102.461 (37.69) | 66.834 (24.59) | 104.009 (38.26) | 104.064 (38.28) | 121.116 (44.56) | 38.272 (14.08) | 326.387 (120.07) | 219.374 (80.70) | 308.313 (113.42) |  |  |  |  |
| decode-matrix/qr-wifi | 0.718 (1.00) | 0.718 (1.00) | 0.750 (1.04) |  | 7.948 (11.07) |  |  |  | 8.350 (11.63) |  |  | 10.802 (15.04) |  | 101.033 (140.72) | 6.068 (8.45) |  |  |
| decode-image/qr-wifi | 25.056 (1.00) | 25.122 (1.00) | 27.599 (1.10) |  | 78.027 (3.11) |  | 82.999 (3.31) | 82.821 (3.31) | 225.213 (8.99) |  |  | 283.282 (11.31) |  | 2838.928 (113.30) | 653.102 (26.07) | 574.874 (22.94) | 1176.981 (46.97) |
| encode/microqr-numeric | 0.292 (1.00) | 0.293 (1.00) | 0.306 (1.05) |  | 5.128 (17.54) | 1.809 (6.19) | 5.827 (19.93) | 5.824 (19.92) |  | 1.334 (4.56) | 2.896 (9.91) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.297 (1.00) | 0.296 (0.99) | 0.318 (1.07) |  | 1.868 (6.28) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.968 (1.00) | 6.966 (1.00) | 7.621 (1.09) |  | 92.092 (13.22) |  | 94.278 (13.53) | 94.455 (13.56) |  |  |  |  |  |  |  | 184.310 (26.45) |  |
| encode/microqr-alphanumeric | 0.369 (1.00) | 0.368 (1.00) | 0.378 (1.03) |  | 6.070 (16.44) | 2.211 (5.99) | 6.775 (18.35) | 6.800 (18.42) |  | 1.812 (4.91) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.381 (1.00) | 0.381 (1.00) | 0.418 (1.10) |  | 2.865 (7.51) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.874 (1.00) | 8.846 (1.00) | 9.715 (1.09) |  | 99.915 (11.26) |  | 102.898 (11.60) | 103.007 (11.61) |  |  |  |  |  |  |  | 231.494 (26.09) |  |
| encode/microqr-byte | 0.400 (1.00) | 0.399 (1.00) | 0.412 (1.03) |  | 6.443 (16.12) | 2.352 (5.89) | 7.158 (17.91) | 7.158 (17.91) |  | 2.395 (5.99) | 4.643 (11.62) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.475 (1.00) | 0.471 (0.99) | 0.504 (1.06) |  | 3.118 (6.57) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.736 (1.00) | 8.741 (1.00) | 9.612 (1.10) |  | 99.731 (11.42) |  | 103.036 (11.79) | 103.117 (11.80) |  |  |  |  |  |  |  | 237.799 (27.22) |  |
| encode/rmqr-numeric | 0.332 (1.00) | 0.326 (0.98) | 0.344 (1.03) |  | 4.999 (15.04) | 1.597 (4.81) | 5.727 (17.23) | 5.714 (17.19) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.264 (1.00) | 0.264 (1.00) | 0.287 (1.09) |  | 2.618 (9.90) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.584 (1.00) | 8.579 (1.00) | 9.805 (1.14) |  | 113.546 (13.23) |  | 116.591 (13.58) | 116.703 (13.60) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.551 (1.00) | 0.549 (1.00) | 0.561 (1.02) |  | 10.324 (18.73) | 3.899 (7.07) | 11.298 (20.50) | 11.244 (20.40) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.480 (1.00) | 0.479 (1.00) | 0.497 (1.04) |  | 6.284 (13.10) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.460 (1.00) | 14.436 (1.00) | 16.744 (1.16) |  | 223.898 (15.48) |  | 229.280 (15.86) | 229.630 (15.88) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.521 (1.00) | 1.522 (1.00) | 1.585 (1.04) |  | 33.343 (21.92) | 13.656 (8.98) | 34.824 (22.89) | 34.917 (22.95) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.311 (1.00) | 1.326 (1.01) | 1.331 (1.02) |  | 24.123 (18.40) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.045 (1.00) | 40.198 (1.00) | 46.988 (1.17) |  | 488.690 (12.20) |  | 502.449 (12.55) | 503.810 (12.58) |  |  |  |  |  |  |  |  |  |
