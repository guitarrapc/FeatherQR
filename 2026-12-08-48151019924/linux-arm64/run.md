5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-aot-default | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-arm64 | nativeaot default | vector128 vectorByteCount=16 advSimd dp |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| zxingcpp-default | zxing-cpp 3.2.0 | g++ 13.3.0 | default |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zxingcpp-net | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-arm64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-arm64 | jit |  |
| zxing-net | ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | .NET 10.0.15 linux-arm64 | jit |  |
| qrcoder | QRCoder 1.9.0+9bfb5c881abce1ea64145ac14195929468c7fbdd | .NET 10.0.15 linux-arm64 | jit |  |
| qrcodegenerator | Net.Codecrete.QrCodeGenerator 3.2.1+6d9546ee4c8fd514e9aa4a5a65ea7133ab9c19e4 | .NET 10.0.15 linux-arm64 | jit |  |
| codeglyphx | CodeGlyphX 3.1.0+fdfaacde2c0f30d2b62351fe739a3163e0995671 | .NET 10.0.15 linux-arm64 | jit |  |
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
| encode/qr-numeric | featherqr-jit | 1.704 | 1.703 to 1.718 | 0.9 % | 11415 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.705 | 1.704 to 1.713 | 0.5 % | 11451 |  |
| encode/qr-numeric | featherqr-aot-default | 1.787 | 1.777 to 1.788 | 0.6 % | 10960 |  |
| encode/qr-numeric | fast_qr-default | 30.592 | 30.515 to 30.764 | 0.8 % | 649 |  |
| encode/qr-numeric | zxingcpp-default | 42.260 | 42.188 to 42.618 | 1.0 % | 467 |  |
| encode/qr-numeric | zint-default | 18.887 | 18.704 to 19.157 | 2.4 % | 1032 |  |
| encode/qr-numeric | zxingcpp-net | 39.475 | 39.264 to 39.823 | 1.4 % | 498 |  |
| encode/qr-numeric | zxingcpp-net-own | 39.724 | 39.457 to 40.016 | 1.4 % | 497 |  |
| encode/qr-numeric | zxing-net | 55.040 | 54.244 to 55.260 | 1.8 % | 358 |  |
| encode/qr-numeric | qrcoder | 31.030 | 30.344 to 32.013 | 5.4 % | 621 |  |
| encode/qr-numeric | qrcodegenerator | 4.489 | 4.485 to 4.498 | 0.3 % | 4397 |  |
| encode/qr-numeric | codeglyphx | 70.768 | 68.588 to 72.612 | 5.7 % | 269 |  |
| encode/qr-numeric | zxing-java | 36.920 | 35.833 to 38.754 | 7.9 % | 2586 |  |
| encode/qr-numeric | libqrencode | 17.444 | 17.408 to 17.499 | 0.5 % | 1139 |  |
| encode/qr-numeric | qrcode-default | 148.675 | 148.230 to 149.109 | 0.6 % | 133 |  |
| encode/qr-numeric | gozxing-default | 73.118 | 72.787 to 74.074 | 1.8 % | 270 |  |
| encode/qr-numeric | go-qrcode-default | 91.412 | 90.747 to 95.590 | 5.3 % | 211 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.451 | 0.449 to 0.455 | 1.4 % | 40495 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.453 | 0.452 to 0.458 | 1.4 % | 40364 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.472 | 0.471 to 0.473 | 0.4 % | 39258 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.080 | 22.059 to 22.110 | 0.2 % | 903 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.840 | 3.834 to 3.846 | 0.3 % | 5164 |  |
| decode-matrix/qr-numeric | zxing-net | 2.319 | 2.305 to 2.332 | 1.2 % | 8365 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.362 | 3.356 to 3.378 | 0.7 % | 5793 |  |
| decode-matrix/qr-numeric | zxing-java | 2.162 | 2.074 to 2.169 | 4.4 % | 45458 |  |
| decode-matrix/qr-numeric | quirc-default | 1.665 | 1.647 to 1.668 | 1.2 % | 11747 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.774 | 3.736 to 3.873 | 3.6 % | 5136 |  |
| decode-image/qr-numeric | featherqr-jit | 17.884 | 17.732 to 18.015 | 1.6 % | 1106 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.926 | 17.778 to 18.086 | 1.7 % | 1105 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.429 | 19.400 to 19.443 | 0.2 % | 1026 |  |
| decode-image/qr-numeric | rqrr-default | 2022.367 | 2021.563 to 2022.432 | 0.0 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 77.238 | 77.205 to 77.348 | 0.2 % | 258 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.199 | 80.906 to 81.574 | 0.8 % | 244 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.304 | 81.056 to 81.418 | 0.4 % | 245 |  |
| decode-image/qr-numeric | zxing-net | 178.158 | 175.430 to 180.258 | 2.7 % | 110 |  |
| decode-image/qr-numeric | codeglyphx | 341.001 | 339.503 to 366.558 | 7.9 % | 54 |  |
| decode-image/qr-numeric | boofcv | 412.162 | 403.110 to 416.087 | 3.1 % | 235 |  |
| decode-image/qr-numeric | zxing-java | 136.203 | 133.689 to 137.119 | 2.5 % | 745 |  |
| decode-image/qr-numeric | quirc-default | 475.593 | 475.510 to 475.674 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 699.711 | 699.317 to 702.062 | 0.4 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 170.978 | 170.931 to 171.312 | 0.2 % | 116 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.256 | 2.253 to 2.268 | 0.6 % | 8654 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.260 | 2.250 to 2.263 | 0.6 % | 8660 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.345 | 2.338 to 2.351 | 0.6 % | 8400 |  |
| encode/qr-alphanumeric | fast_qr-default | 41.003 | 40.914 to 41.029 | 0.3 % | 486 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.629 | 68.375 to 68.781 | 0.6 % | 289 |  |
| encode/qr-alphanumeric | zint-default | 40.379 | 40.072 to 40.548 | 1.2 % | 491 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.357 | 68.685 to 69.366 | 1.0 % | 286 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 69.097 | 68.684 to 69.507 | 1.2 % | 287 |  |
| encode/qr-alphanumeric | zxing-net | 108.171 | 106.006 to 108.979 | 2.7 % | 181 |  |
| encode/qr-alphanumeric | qrcoder | 62.970 | 61.892 to 63.935 | 3.2 % | 311 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.680 | 5.677 to 5.695 | 0.3 % | 3487 |  |
| encode/qr-alphanumeric | codeglyphx | 110.069 | 108.906 to 110.956 | 1.9 % | 177 |  |
| encode/qr-alphanumeric | zxing-java | 78.278 | 77.769 to 78.650 | 1.1 % | 1269 |  |
| encode/qr-alphanumeric | libqrencode | 25.845 | 25.681 to 25.912 | 0.9 % | 766 |  |
| encode/qr-alphanumeric | qrcode-default | 229.824 | 229.563 to 230.457 | 0.4 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 134.453 | 133.324 to 136.698 | 2.5 % | 147 |  |
| encode/qr-alphanumeric | go-qrcode-default | 164.356 | 161.118 to 168.922 | 4.7 % | 119 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.569 | 0.567 to 0.572 | 0.9 % | 32921 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.571 | 0.569 to 0.572 | 0.5 % | 32719 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.602 | 0.600 to 0.608 | 1.3 % | 31081 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.201 | 46.126 to 46.232 | 0.2 % | 432 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.515 | 5.504 to 5.522 | 0.3 % | 3600 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.018 | 4.015 to 4.076 | 1.5 % | 4852 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.981 | 4.977 to 4.991 | 0.3 % | 3949 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.058 | 4.027 to 4.086 | 1.4 % | 24289 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.687 | 3.665 to 3.690 | 0.7 % | 5366 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.113 | 6.099 to 6.215 | 1.9 % | 3181 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.470 | 22.270 to 22.512 | 1.1 % | 885 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.455 | 22.419 to 22.516 | 0.4 % | 884 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.800 | 24.773 to 24.836 | 0.3 % | 804 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2511.638 | 2511.337 to 2513.334 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.727 | 62.716 to 62.844 | 0.2 % | 317 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 66.963 | 66.842 to 67.670 | 1.2 % | 295 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.458 | 67.330 to 67.663 | 0.5 % | 294 |  |
| decode-image/qr-alphanumeric | zxing-net | 230.212 | 229.259 to 234.521 | 2.3 % | 84 |  |
| decode-image/qr-alphanumeric | codeglyphx | 446.921 | 446.467 to 448.057 | 0.4 % | 44 |  |
| decode-image/qr-alphanumeric | boofcv | 502.098 | 498.209 to 503.779 | 1.1 % | 195 |  |
| decode-image/qr-alphanumeric | zxing-java | 177.135 | 175.435 to 190.479 | 8.5 % | 537 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.328 | 590.219 to 590.619 | 0.1 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 920.612 | 920.265 to 921.872 | 0.2 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 225.808 | 225.401 to 226.184 | 0.3 % | 88 |  |
| encode/qr-url | featherqr-jit | 2.825 | 2.822 to 2.832 | 0.3 % | 7008 |  |
| encode/qr-url | featherqr-jit-noavx | 2.821 | 2.816 to 2.823 | 0.2 % | 6976 |  |
| encode/qr-url | featherqr-aot-default | 2.866 | 2.863 to 2.880 | 0.6 % | 6862 |  |
| encode/qr-url | fast_qr-default | 53.401 | 53.373 to 53.507 | 0.2 % | 373 |  |
| encode/qr-url | zxingcpp-default | 102.163 | 102.073 to 102.510 | 0.4 % | 194 |  |
| encode/qr-url | zint-default | 65.523 | 65.285 to 66.126 | 1.3 % | 303 |  |
| encode/qr-url | zxingcpp-net | 103.800 | 103.478 to 104.111 | 0.6 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 103.901 | 103.445 to 104.007 | 0.5 % | 191 |  |
| encode/qr-url | zxing-net | 167.226 | 163.594 to 168.569 | 3.0 % | 116 |  |
| encode/qr-url | qrcoder | 106.465 | 102.414 to 107.633 | 4.9 % | 181 |  |
| encode/qr-url | qrcodegenerator | 5.933 | 5.920 to 5.962 | 0.7 % | 3328 |  |
| encode/qr-url | codeglyphx | 156.596 | 156.050 to 157.790 | 1.1 % | 123 |  |
| encode/qr-url | zxing-java | 121.651 | 121.268 to 122.224 | 0.8 % | 813 |  |
| encode/qr-url | libqrencode | 38.505 | 38.275 to 38.816 | 1.4 % | 512 |  |
| encode/qr-url | qrcode-default | 326.867 | 326.696 to 327.648 | 0.3 % | 60 |  |
| encode/qr-url | gozxing-default | 213.014 | 211.400 to 214.357 | 1.4 % | 93 |  |
| encode/qr-url | go-qrcode-default | 284.418 | 275.193 to 303.454 | 9.9 % | 67 |  |
| decode-matrix/qr-url | featherqr-jit | 0.684 | 0.682 to 0.691 | 1.2 % | 27506 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.686 | 0.683 to 0.690 | 0.9 % | 27542 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.743 | 0.742 to 0.751 | 1.2 % | 25612 |  |
| decode-matrix/qr-url | rqrr-default | 101.409 | 101.352 to 101.488 | 0.1 % | 197 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.928 | 7.922 to 7.932 | 0.1 % | 2509 |  |
| decode-matrix/qr-url | zxing-net | 7.603 | 7.594 to 7.688 | 1.2 % | 2561 |  |
| decode-matrix/qr-url | codeglyphx | 9.012 | 8.992 to 9.020 | 0.3 % | 2192 |  |
| decode-matrix/qr-url | zxing-java | 8.189 | 8.153 to 8.204 | 0.6 % | 11876 |  |
| decode-matrix/qr-url | quirc-default | 6.111 | 6.094 to 6.119 | 0.4 % | 3249 |  |
| decode-matrix/qr-url | gozxing-default | 10.474 | 10.463 to 10.653 | 1.8 % | 1876 |  |
| decode-image/qr-url | featherqr-jit | 26.994 | 26.921 to 27.054 | 0.5 % | 736 |  |
| decode-image/qr-url | featherqr-jit-noavx | 26.966 | 26.903 to 26.996 | 0.3 % | 736 |  |
| decode-image/qr-url | featherqr-aot-default | 29.651 | 29.646 to 29.689 | 0.1 % | 672 |  |
| decode-image/qr-url | rqrr-default | 2857.357 | 2856.983 to 2859.083 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 76.120 | 75.984 to 76.996 | 1.3 % | 259 |  |
| decode-image/qr-url | zxingcpp-net | 80.953 | 80.734 to 81.262 | 0.7 % | 245 |  |
| decode-image/qr-url | zxingcpp-net-own | 80.986 | 80.550 to 81.323 | 1.0 % | 244 |  |
| decode-image/qr-url | zxing-net | 303.151 | 300.665 to 307.831 | 2.4 % | 65 |  |
| decode-image/qr-url | codeglyphx | 570.950 | 570.810 to 571.875 | 0.2 % | 34 |  |
| decode-image/qr-url | boofcv | 565.731 | 546.335 to 579.996 | 6.0 % | 173 |  |
| decode-image/qr-url | zxing-java | 224.432 | 220.488 to 226.355 | 2.6 % | 447 |  |
| decode-image/qr-url | quirc-default | 663.018 | 662.280 to 664.021 | 0.3 % | 30 |  |
| decode-image/qr-url | zbar | 1157.079 | 1154.792 to 1163.551 | 0.8 % | 17 |  |
| decode-image/qr-url | gozxing-default | 285.806 | 285.205 to 286.019 | 0.3 % | 69 |  |
| encode/qr-unicode | featherqr-jit | 3.161 | 3.158 to 3.163 | 0.2 % | 6245 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.164 | 3.162 to 3.175 | 0.4 % | 6230 |  |
| encode/qr-unicode | featherqr-aot-default | 3.310 | 3.308 to 3.316 | 0.3 % | 5968 |  |
| encode/qr-unicode | fast_qr-default | 67.863 | 67.682 to 67.978 | 0.4 % | 294 |  |
| encode/qr-unicode | zxingcpp-default | 144.248 | 144.067 to 144.602 | 0.4 % | 137 |  |
| encode/qr-unicode | zint-default | 97.514 | 96.849 to 97.642 | 0.8 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 235.767 | 232.105 to 239.700 | 3.2 % | 82 |  |
| encode/qr-unicode | qrcoder | 160.048 | 155.255 to 162.111 | 4.3 % | 121 |  |
| encode/qr-unicode | qrcodegenerator | 6.734 | 6.696 to 6.778 | 1.2 % | 2927 |  |
| encode/qr-unicode | codeglyphx | 222.512 | 219.190 to 225.367 | 2.8 % | 87 |  |
| encode/qr-unicode | zxing-java | 183.244 | 176.279 to 186.626 | 5.6 % | 535 |  |
| encode/qr-unicode | libqrencode | 56.208 | 55.825 to 56.734 | 1.6 % | 351 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 313.391 | 308.127 to 315.875 | 2.5 % | 63 |  |
| encode/qr-unicode | go-qrcode-default | 491.174 | 466.789 to 496.524 | 6.1 % | 40 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.926 | 0.919 to 0.928 | 1.0 % | 20737 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.922 | 0.920 to 0.925 | 0.5 % | 20825 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.988 | 0.986 to 0.991 | 0.5 % | 19433 |  |
| decode-matrix/qr-unicode | rqrr-default | 187.201 | 187.170 to 187.313 | 0.1 % | 106 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.934 | 10.928 to 10.948 | 0.2 % | 1817 |  |
| decode-matrix/qr-unicode | zxing-net | 13.101 | 13.073 to 13.123 | 0.4 % | 1507 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.828 | 12.791 to 13.173 | 3.0 % | 1511 |  |
| decode-matrix/qr-unicode | zxing-java | 14.364 | 14.328 to 14.438 | 0.8 % | 6796 |  |
| decode-matrix/qr-unicode | quirc-default | 9.125 | 9.096 to 9.158 | 0.7 % | 2178 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.797 | 16.718 to 16.895 | 1.1 % | 1184 |  |
| decode-image/qr-unicode | featherqr-jit | 30.040 | 29.847 to 30.142 | 1.0 % | 664 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 29.955 | 29.923 to 30.166 | 0.8 % | 663 |  |
| decode-image/qr-unicode | featherqr-aot-default | 33.063 | 33.010 to 33.081 | 0.2 % | 604 |  |
| decode-image/qr-unicode | rqrr-default | 3188.070 | 3187.499 to 3188.347 | 0.0 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 92.414 | 92.303 to 92.973 | 0.7 % | 214 |  |
| decode-image/qr-unicode | zxingcpp-net | 98.564 | 98.040 to 99.216 | 1.2 % | 200 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 99.099 | 98.189 to 99.267 | 1.1 % | 201 |  |
| decode-image/qr-unicode | zxing-net | 371.117 | 368.283 to 376.245 | 2.1 % | 53 |  |
| decode-image/qr-unicode | codeglyphx | 709.766 | 707.842 to 710.281 | 0.3 % | 28 |  |
| decode-image/qr-unicode | boofcv | 669.440 | 666.656 to 674.557 | 1.2 % | 149 |  |
| decode-image/qr-unicode | zxing-java | 274.671 | 267.584 to 279.165 | 4.2 % | 355 |  |
| decode-image/qr-unicode | quirc-default | 714.774 | 714.278 to 715.017 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1449.538 | 1448.041 to 1453.257 | 0.4 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 354.534 | 353.508 to 355.177 | 0.5 % | 56 |  |
| encode/qr-wifi | featherqr-jit | 2.715 | 2.709 to 2.715 | 0.2 % | 7256 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.713 | 2.707 to 2.732 | 0.9 % | 7253 |  |
| encode/qr-wifi | featherqr-aot-default | 2.761 | 2.759 to 2.772 | 0.5 % | 7126 |  |
| encode/qr-wifi | fast_qr-default | 53.235 | 53.044 to 53.357 | 0.6 % | 375 |  |
| encode/qr-wifi | zxingcpp-default | 102.370 | 102.131 to 102.608 | 0.5 % | 194 |  |
| encode/qr-wifi | zint-default | 66.872 | 66.690 to 67.082 | 0.6 % | 298 |  |
| encode/qr-wifi | zxingcpp-net | 104.156 | 103.898 to 104.404 | 0.5 % | 190 |  |
| encode/qr-wifi | zxingcpp-net-own | 103.861 | 103.727 to 104.047 | 0.3 % | 191 |  |
| encode/qr-wifi | zxing-net | 169.063 | 164.700 to 169.321 | 2.7 % | 116 |  |
| encode/qr-wifi | qrcoder | 104.254 | 103.745 to 107.522 | 3.6 % | 180 |  |
| encode/qr-wifi | qrcodegenerator | 6.053 | 5.965 to 6.080 | 1.9 % | 3265 |  |
| encode/qr-wifi | codeglyphx | 158.057 | 156.409 to 160.686 | 2.7 % | 121 |  |
| encode/qr-wifi | zxing-java | 121.251 | 120.683 to 122.159 | 1.2 % | 818 |  |
| encode/qr-wifi | libqrencode | 38.053 | 37.723 to 38.529 | 2.1 % | 518 |  |
| encode/qr-wifi | qrcode-default | 326.675 | 325.784 to 327.303 | 0.5 % | 61 |  |
| encode/qr-wifi | gozxing-default | 215.372 | 214.389 to 216.125 | 0.8 % | 92 |  |
| encode/qr-wifi | go-qrcode-default | 290.336 | 278.544 to 305.287 | 9.2 % | 67 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.698 | 0.693 to 0.700 | 0.9 % | 27121 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.699 | 0.697 to 0.704 | 0.9 % | 27045 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.753 | 0.752 to 0.754 | 0.2 % | 25252 |  |
| decode-matrix/qr-wifi | rqrr-default | 101.053 | 101.004 to 101.068 | 0.1 % | 197 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.960 | 7.951 to 7.984 | 0.4 % | 2495 |  |
| decode-matrix/qr-wifi | zxing-net | 7.794 | 7.785 to 7.846 | 0.8 % | 2511 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.972 | 7.963 to 7.986 | 0.3 % | 2480 |  |
| decode-matrix/qr-wifi | zxing-java | 8.340 | 8.322 to 8.346 | 0.3 % | 11681 |  |
| decode-matrix/qr-wifi | quirc-default | 6.062 | 6.054 to 6.083 | 0.5 % | 3266 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.552 | 10.532 to 10.724 | 1.8 % | 1858 |  |
| decode-image/qr-wifi | featherqr-jit | 25.422 | 25.318 to 25.491 | 0.7 % | 785 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.454 | 25.363 to 25.539 | 0.7 % | 783 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.703 | 27.657 to 27.728 | 0.3 % | 720 |  |
| decode-image/qr-wifi | rqrr-default | 2837.855 | 2837.471 to 2838.446 | 0.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 77.910 | 77.882 to 77.977 | 0.1 % | 256 |  |
| decode-image/qr-wifi | zxingcpp-net | 82.817 | 82.419 to 84.090 | 2.0 % | 236 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 83.063 | 82.712 to 83.270 | 0.7 % | 239 |  |
| decode-image/qr-wifi | zxing-net | 301.619 | 297.841 to 306.823 | 3.0 % | 65 |  |
| decode-image/qr-wifi | codeglyphx | 570.024 | 567.179 to 617.223 | 8.8 % | 32 |  |
| decode-image/qr-wifi | boofcv | 571.507 | 555.771 to 574.092 | 3.2 % | 175 |  |
| decode-image/qr-wifi | zxing-java | 223.951 | 218.094 to 230.025 | 5.3 % | 440 |  |
| decode-image/qr-wifi | quirc-default | 652.639 | 652.436 to 654.203 | 0.3 % | 30 |  |
| decode-image/qr-wifi | zbar | 1174.991 | 1174.138 to 1180.746 | 0.6 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 283.429 | 283.256 to 283.792 | 0.2 % | 70 |  |
| encode/microqr-numeric | featherqr-jit | 0.292 | 0.290 to 0.293 | 1.0 % | 61471 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.292 | 0.291 to 0.294 | 0.9 % | 61403 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.306 | 0.305 to 0.307 | 0.7 % | 59079 |  |
| encode/microqr-numeric | zxingcpp-default | 5.123 | 5.116 to 5.130 | 0.3 % | 3865 |  |
| encode/microqr-numeric | zint-default | 1.799 | 1.795 to 1.813 | 1.0 % | 10851 |  |
| encode/microqr-numeric | zxingcpp-net | 5.828 | 5.819 to 5.832 | 0.2 % | 3388 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.824 | 5.809 to 5.875 | 1.1 % | 3366 |  |
| encode/microqr-numeric | qrcoder | 5.018 | 5.009 to 5.054 | 0.9 % | 3928 |  |
| encode/microqr-numeric | codeglyphx | 3.589 | 3.585 to 3.602 | 0.5 % | 5627 |  |
| encode/microqr-numeric | libqrencode | 1.335 | 1.333 to 1.337 | 0.3 % | 14638 |  |
| encode/microqr-numeric | qrcode-default | 2.897 | 2.894 to 2.898 | 0.1 % | 6821 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.299 | 0.299 to 0.302 | 1.0 % | 61008 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.300 | 0.294 to 0.301 | 2.3 % | 60869 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.318 | 0.318 to 0.319 | 0.3 % | 57224 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.869 | 1.867 to 1.881 | 0.8 % | 10452 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.784 | 1.782 to 1.792 | 0.6 % | 10932 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.985 | 6.956 to 6.998 | 0.6 % | 2835 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.984 | 6.978 to 7.009 | 0.5 % | 2840 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.628 | 7.607 to 7.644 | 0.5 % | 2602 |  |
| decode-image/microqr-numeric | zxingcpp-default | 92.230 | 91.830 to 92.338 | 0.6 % | 216 |  |
| decode-image/microqr-numeric | zxingcpp-net | 94.400 | 94.073 to 94.568 | 0.5 % | 210 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 94.365 | 94.040 to 94.613 | 0.6 % | 210 |  |
| decode-image/microqr-numeric | codeglyphx | 119.448 | 117.816 to 119.722 | 1.6 % | 167 |  |
| decode-image/microqr-numeric | boofcv | 179.606 | 177.422 to 184.832 | 4.1 % | 533 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.370 | 0.369 to 0.371 | 0.6 % | 49704 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.370 | 0.365 to 0.371 | 1.4 % | 49734 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.379 | 0.375 to 0.380 | 1.1 % | 48338 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.058 | 6.055 to 6.062 | 0.1 % | 3271 |  |
| encode/microqr-alphanumeric | zint-default | 2.209 | 2.200 to 2.216 | 0.7 % | 8895 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.822 | 6.767 to 6.949 | 2.7 % | 2887 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.771 | 6.754 to 6.839 | 1.3 % | 2867 |  |
| encode/microqr-alphanumeric | qrcoder | 7.014 | 6.978 to 7.027 | 0.7 % | 2827 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.838 | 4.824 to 4.885 | 1.2 % | 4039 |  |
| encode/microqr-alphanumeric | libqrencode | 1.811 | 1.810 to 1.813 | 0.2 % | 10843 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.381 | 0.378 to 0.382 | 1.1 % | 48521 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.381 | 0.379 to 0.381 | 0.6 % | 48395 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.419 | 0.419 to 0.420 | 0.4 % | 44377 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.864 | 2.859 to 2.879 | 0.7 % | 6865 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.333 | 2.329 to 2.337 | 0.3 % | 8412 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.880 | 8.874 to 8.897 | 0.3 % | 2235 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.881 | 8.861 to 8.902 | 0.5 % | 2238 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.725 | 9.687 to 9.760 | 0.7 % | 2039 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 99.848 | 99.663 to 99.990 | 0.3 % | 199 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.861 | 102.820 to 102.998 | 0.2 % | 193 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 102.866 | 102.658 to 103.067 | 0.4 % | 193 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.841 | 155.587 to 157.145 | 1.0 % | 125 |  |
| decode-image/microqr-alphanumeric | boofcv | 229.624 | 227.698 to 233.486 | 2.5 % | 422 |  |
| encode/microqr-byte | featherqr-jit | 0.399 | 0.396 to 0.400 | 0.9 % | 46061 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.399 | 0.397 to 0.399 | 0.7 % | 45902 |  |
| encode/microqr-byte | featherqr-aot-default | 0.412 | 0.408 to 0.413 | 1.1 % | 44591 |  |
| encode/microqr-byte | zxingcpp-default | 6.446 | 6.422 to 6.451 | 0.5 % | 3080 |  |
| encode/microqr-byte | zint-default | 2.347 | 2.338 to 2.366 | 1.2 % | 8372 |  |
| encode/microqr-byte | zxingcpp-net | 7.157 | 7.061 to 7.317 | 3.6 % | 2704 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.150 | 7.092 to 7.166 | 1.0 % | 2761 |  |
| encode/microqr-byte | qrcoder | 8.719 | 8.684 to 8.762 | 0.9 % | 2266 |  |
| encode/microqr-byte | codeglyphx | 6.568 | 6.451 to 6.664 | 3.3 % | 2979 |  |
| encode/microqr-byte | libqrencode | 2.394 | 2.392 to 2.396 | 0.2 % | 8216 |  |
| encode/microqr-byte | qrcode-default | 4.646 | 4.642 to 4.683 | 0.9 % | 4236 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.479 | 0.466 to 0.481 | 3.1 % | 40360 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.471 | 0.466 to 0.480 | 3.0 % | 40455 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.502 | 0.502 to 0.503 | 0.2 % | 37376 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.120 | 3.115 to 3.127 | 0.4 % | 6324 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.350 | 3.323 to 3.368 | 1.4 % | 5866 |  |
| decode-image/microqr-byte | featherqr-jit | 8.792 | 8.783 to 8.892 | 1.2 % | 2253 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.776 | 8.773 to 8.858 | 1.0 % | 2255 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.626 | 9.612 to 9.629 | 0.2 % | 2066 |  |
| decode-image/microqr-byte | zxingcpp-default | 99.789 | 99.704 to 100.077 | 0.4 % | 199 |  |
| decode-image/microqr-byte | zxingcpp-net | 103.292 | 102.842 to 103.309 | 0.5 % | 192 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 102.977 | 102.490 to 103.130 | 0.6 % | 193 |  |
| decode-image/microqr-byte | codeglyphx | 197.087 | 196.393 to 197.600 | 0.6 % | 100 |  |
| decode-image/microqr-byte | boofcv | 235.154 | 233.762 to 237.109 | 1.4 % | 413 |  |
| encode/rmqr-numeric | featherqr-jit | 0.309 | 0.307 to 0.313 | 1.9 % | 57788 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.308 | 0.307 to 0.313 | 2.0 % | 57633 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.311 | 0.308 to 0.312 | 1.2 % | 57893 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.001 | 4.997 to 5.008 | 0.2 % | 3957 |  |
| encode/rmqr-numeric | zint-default | 1.576 | 1.575 to 1.588 | 0.8 % | 12338 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.788 | 5.716 to 5.797 | 1.4 % | 3419 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.741 | 5.723 to 5.799 | 1.3 % | 3414 |  |
| encode/rmqr-numeric | codeglyphx | 1.968 | 1.962 to 1.983 | 1.0 % | 9908 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.264 | 0.263 to 0.265 | 0.7 % | 65112 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.265 | 0.264 to 0.266 | 0.8 % | 65065 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.286 | 0.285 to 0.286 | 0.2 % | 62927 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.616 | 2.614 to 2.617 | 0.1 % | 7528 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.066 | 3.059 to 3.069 | 0.3 % | 6433 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.704 | 8.683 to 8.752 | 0.8 % | 2267 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.687 | 8.666 to 8.744 | 0.9 % | 2281 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.748 | 9.732 to 9.803 | 0.7 % | 2032 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 113.549 | 113.247 to 114.038 | 0.7 % | 175 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 116.901 | 116.542 to 117.211 | 0.6 % | 170 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 116.966 | 116.765 to 117.207 | 0.4 % | 170 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.512 | 0.509 to 0.515 | 1.2 % | 36358 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.513 | 0.512 to 0.518 | 1.1 % | 36392 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.521 | 0.519 to 0.524 | 1.0 % | 35844 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.318 | 10.310 to 10.345 | 0.3 % | 1927 |  |
| encode/rmqr-alphanumeric | zint-default | 3.933 | 3.894 to 3.947 | 1.3 % | 5019 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.281 | 11.273 to 11.306 | 0.3 % | 1757 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 11.354 | 11.331 to 11.388 | 0.5 % | 1744 |  |
| encode/rmqr-alphanumeric | codeglyphx | 4.989 | 4.980 to 5.027 | 0.9 % | 3944 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.480 | 0.479 to 0.481 | 0.4 % | 38142 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.480 | 0.479 to 0.480 | 0.2 % | 38027 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.498 | 0.497 to 0.499 | 0.4 % | 37673 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.278 | 6.274 to 6.303 | 0.5 % | 3154 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.470 | 8.460 to 8.478 | 0.2 % | 2342 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.533 | 14.462 to 14.736 | 1.9 % | 1349 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.521 | 14.412 to 14.562 | 1.0 % | 1370 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.777 | 16.734 to 16.795 | 0.4 % | 1188 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 223.702 | 223.333 to 223.781 | 0.2 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 229.376 | 229.126 to 230.442 | 0.6 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 229.748 | 229.024 to 230.308 | 0.6 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.481 | 1.474 to 1.490 | 1.1 % | 13068 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.489 | 1.482 to 1.495 | 0.8 % | 12976 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.546 | 1.539 to 1.552 | 0.9 % | 12590 |  |
| encode/rmqr-byte | zxingcpp-default | 33.311 | 33.248 to 33.414 | 0.5 % | 596 |  |
| encode/rmqr-byte | zint-default | 13.797 | 13.520 to 13.834 | 2.3 % | 1442 |  |
| encode/rmqr-byte | zxingcpp-net | 34.970 | 34.689 to 35.042 | 1.0 % | 565 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.740 | 34.666 to 35.117 | 1.3 % | 566 |  |
| encode/rmqr-byte | codeglyphx | 18.725 | 18.654 to 18.806 | 0.8 % | 1059 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.328 | 1.308 to 1.331 | 1.7 % | 14545 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.312 | 1.310 to 1.326 | 1.3 % | 14568 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.326 | 1.325 to 1.329 | 0.3 % | 14660 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 24.136 | 24.130 to 24.148 | 0.1 % | 826 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.613 | 35.559 to 35.704 | 0.4 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.266 | 40.050 to 40.805 | 1.9 % | 495 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 40.058 | 40.038 to 40.093 | 0.1 % | 489 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 46.901 | 46.784 to 47.029 | 0.5 % | 424 |  |
| decode-image/rmqr-byte | zxingcpp-default | 486.586 | 485.280 to 487.812 | 0.5 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 499.681 | 497.135 to 501.699 | 0.9 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 501.637 | 499.693 to 507.783 | 1.6 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.704 (1.00) | 1.705 (1.00) | 1.787 (1.05) | 30.592 (17.96) | 42.260 (24.80) | 18.887 (11.09) | 39.475 (23.17) | 39.724 (23.32) | 55.040 (32.31) | 31.030 (18.21) | 4.489 (2.63) | 70.768 (41.54) | 36.920 (21.67) | 17.444 (10.24) | 148.675 (87.26) | 73.118 (42.92) | 91.412 (53.65) |  |  |  |  |
| decode-matrix/qr-numeric | 0.451 (1.00) | 0.453 (1.00) | 0.472 (1.05) |  | 3.840 (8.52) |  |  |  | 2.319 (5.14) |  |  | 3.362 (7.46) | 2.162 (4.80) |  |  | 3.774 (8.37) |  | 22.080 (48.98) | 1.665 (3.69) |  |  |
| decode-image/qr-numeric | 17.884 (1.00) | 17.926 (1.00) | 19.429 (1.09) |  | 77.238 (4.32) |  | 81.199 (4.54) | 81.304 (4.55) | 178.158 (9.96) |  |  | 341.001 (19.07) | 136.203 (7.62) |  |  | 170.978 (9.56) |  | 2022.367 (113.08) | 475.593 (26.59) | 412.162 (23.05) | 699.711 (39.13) |
| encode/qr-alphanumeric | 2.256 (1.00) | 2.260 (1.00) | 2.345 (1.04) | 41.003 (18.18) | 68.629 (30.43) | 40.379 (17.90) | 69.357 (30.75) | 69.097 (30.63) | 108.171 (47.96) | 62.970 (27.92) | 5.680 (2.52) | 110.069 (48.80) | 78.278 (34.70) | 25.845 (11.46) | 229.824 (101.89) | 134.453 (59.61) | 164.356 (72.87) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.569 (1.00) | 0.571 (1.00) | 0.602 (1.06) |  | 5.515 (9.69) |  |  |  | 4.018 (7.06) |  |  | 4.981 (8.75) | 4.058 (7.13) |  |  | 6.113 (10.74) |  | 46.201 (81.15) | 3.687 (6.48) |  |  |
| decode-image/qr-alphanumeric | 22.470 (1.00) | 22.455 (1.00) | 24.800 (1.10) |  | 62.727 (2.79) |  | 66.963 (2.98) | 67.458 (3.00) | 230.212 (10.25) |  |  | 446.921 (19.89) | 177.135 (7.88) |  |  | 225.808 (10.05) |  | 2511.638 (111.78) | 590.328 (26.27) | 502.098 (22.34) | 920.612 (40.97) |
| encode/qr-url | 2.825 (1.00) | 2.821 (1.00) | 2.866 (1.01) | 53.401 (18.90) | 102.163 (36.16) | 65.523 (23.19) | 103.800 (36.74) | 103.901 (36.78) | 167.226 (59.20) | 106.465 (37.69) | 5.933 (2.10) | 156.596 (55.43) | 121.651 (43.06) | 38.505 (13.63) | 326.867 (115.71) | 213.014 (75.40) | 284.418 (100.68) |  |  |  |  |
| decode-matrix/qr-url | 0.684 (1.00) | 0.686 (1.00) | 0.743 (1.09) |  | 7.928 (11.59) |  |  |  | 7.603 (11.12) |  |  | 9.012 (13.18) | 8.189 (11.97) |  |  | 10.474 (15.32) |  | 101.409 (148.30) | 6.111 (8.94) |  |  |
| decode-image/qr-url | 26.994 (1.00) | 26.966 (1.00) | 29.651 (1.10) |  | 76.120 (2.82) |  | 80.953 (3.00) | 80.986 (3.00) | 303.151 (11.23) |  |  | 570.950 (21.15) | 224.432 (8.31) |  |  | 285.806 (10.59) |  | 2857.357 (105.85) | 663.018 (24.56) | 565.731 (20.96) | 1157.079 (42.86) |
| encode/qr-unicode | 3.161 (1.00) | 3.164 (1.00) | 3.310 (1.05) | 67.863 (21.47) | 144.248 (45.64) | 97.514 (30.85) | rejected | rejected | 235.767 (74.59) | 160.048 (50.64) | 6.734 (2.13) | 222.512 (70.40) | 183.244 (57.98) | 56.208 (17.78) | rejected | 313.391 (99.15) | 491.174 (155.40) |  |  |  |  |
| decode-matrix/qr-unicode | 0.926 (1.00) | 0.922 (0.99) | 0.988 (1.07) |  | 10.934 (11.80) |  |  |  | 13.101 (14.14) |  |  | 12.828 (13.85) | 14.364 (15.51) |  |  | 16.797 (18.13) |  | 187.201 (202.10) | 9.125 (9.85) |  |  |
| decode-image/qr-unicode | 30.040 (1.00) | 29.955 (1.00) | 33.063 (1.10) |  | 92.414 (3.08) |  | 98.564 (3.28) | 99.099 (3.30) | 371.117 (12.35) |  |  | 709.766 (23.63) | 274.671 (9.14) |  |  | 354.534 (11.80) |  | 3188.070 (106.13) | 714.774 (23.79) | 669.440 (22.29) | 1449.538 (48.25) |
| encode/qr-wifi | 2.715 (1.00) | 2.713 (1.00) | 2.761 (1.02) | 53.235 (19.61) | 102.370 (37.71) | 66.872 (24.63) | 104.156 (38.36) | 103.861 (38.26) | 169.063 (62.27) | 104.254 (38.40) | 6.053 (2.23) | 158.057 (58.22) | 121.251 (44.66) | 38.053 (14.02) | 326.675 (120.33) | 215.372 (79.33) | 290.336 (106.94) |  |  |  |  |
| decode-matrix/qr-wifi | 0.698 (1.00) | 0.699 (1.00) | 0.753 (1.08) |  | 7.960 (11.40) |  |  |  | 7.794 (11.16) |  |  | 7.972 (11.42) | 8.340 (11.94) |  |  | 10.552 (15.11) |  | 101.053 (144.70) | 6.062 (8.68) |  |  |
| decode-image/qr-wifi | 25.422 (1.00) | 25.454 (1.00) | 27.703 (1.09) |  | 77.910 (3.06) |  | 82.817 (3.26) | 83.063 (3.27) | 301.619 (11.86) |  |  | 570.024 (22.42) | 223.951 (8.81) |  |  | 283.429 (11.15) |  | 2837.855 (111.63) | 652.639 (25.67) | 571.507 (22.48) | 1174.991 (46.22) |
| encode/microqr-numeric | 0.292 (1.00) | 0.292 (1.00) | 0.306 (1.05) |  | 5.123 (17.54) | 1.799 (6.16) | 5.828 (19.96) | 5.824 (19.94) |  | 5.018 (17.18) |  | 3.589 (12.29) |  | 1.335 (4.57) | 2.897 (9.92) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.299 (1.00) | 0.300 (1.00) | 0.318 (1.06) |  | 1.869 (6.24) |  |  |  |  |  |  | 1.784 (5.96) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.985 (1.00) | 6.984 (1.00) | 7.628 (1.09) |  | 92.230 (13.20) |  | 94.400 (13.51) | 94.365 (13.51) |  |  |  | 119.448 (17.10) |  |  |  |  |  |  |  | 179.606 (25.71) |  |
| encode/microqr-alphanumeric | 0.370 (1.00) | 0.370 (1.00) | 0.379 (1.02) |  | 6.058 (16.37) | 2.209 (5.97) | 6.822 (18.44) | 6.771 (18.30) |  | 7.014 (18.96) |  | 4.838 (13.08) |  | 1.811 (4.90) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.381 (1.00) | 0.381 (1.00) | 0.419 (1.10) |  | 2.864 (7.51) |  |  |  |  |  |  | 2.333 (6.12) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.880 (1.00) | 8.881 (1.00) | 9.725 (1.10) |  | 99.848 (11.24) |  | 102.861 (11.58) | 102.866 (11.58) |  |  |  | 156.841 (17.66) |  |  |  |  |  |  |  | 229.624 (25.86) |  |
| encode/microqr-byte | 0.399 (1.00) | 0.399 (1.00) | 0.412 (1.03) |  | 6.446 (16.16) | 2.347 (5.88) | 7.157 (17.94) | 7.150 (17.92) |  | 8.719 (21.86) |  | 6.568 (16.47) |  | 2.394 (6.00) | 4.646 (11.65) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.479 (1.00) | 0.471 (0.98) | 0.502 (1.05) |  | 3.120 (6.51) |  |  |  |  |  |  | 3.350 (6.99) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.792 (1.00) | 8.776 (1.00) | 9.626 (1.09) |  | 99.789 (11.35) |  | 103.292 (11.75) | 102.977 (11.71) |  |  |  | 197.087 (22.42) |  |  |  |  |  |  |  | 235.154 (26.75) |  |
| encode/rmqr-numeric | 0.309 (1.00) | 0.308 (1.00) | 0.311 (1.01) |  | 5.001 (16.20) | 1.576 (5.10) | 5.788 (18.75) | 5.741 (18.60) |  |  |  | 1.968 (6.37) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.264 (1.00) | 0.265 (1.00) | 0.286 (1.08) |  | 2.616 (9.90) |  |  |  |  |  |  | 3.066 (11.61) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.704 (1.00) | 8.687 (1.00) | 9.748 (1.12) |  | 113.549 (13.05) |  | 116.901 (13.43) | 116.966 (13.44) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.512 (1.00) | 0.513 (1.00) | 0.521 (1.02) |  | 10.318 (20.16) | 3.933 (7.68) | 11.281 (22.04) | 11.354 (22.18) |  |  |  | 4.989 (9.75) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.480 (1.00) | 0.480 (1.00) | 0.498 (1.04) |  | 6.278 (13.08) |  |  |  |  |  |  | 8.470 (17.65) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.533 (1.00) | 14.521 (1.00) | 16.777 (1.15) |  | 223.702 (15.39) |  | 229.376 (15.78) | 229.748 (15.81) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.481 (1.00) | 1.489 (1.01) | 1.546 (1.04) |  | 33.311 (22.49) | 13.797 (9.31) | 34.970 (23.61) | 34.740 (23.45) |  |  |  | 18.725 (12.64) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.328 (1.00) | 1.312 (0.99) | 1.326 (1.00) |  | 24.136 (18.18) |  |  |  |  |  |  | 35.613 (26.82) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.266 (1.00) | 40.058 (0.99) | 46.901 (1.16) |  | 486.586 (12.08) |  | 499.681 (12.41) | 501.637 (12.46) |  |  |  |  |  |  |  |  |  |  |  |  |  |
