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
| encode/qr-numeric | featherqr-jit | 1.703 | 1.702 to 1.708 | 0.3 % | 11422 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.704 | 1.704 to 1.716 | 0.7 % | 11455 |  |
| encode/qr-numeric | featherqr-aot-default | 1.778 | 1.777 to 1.790 | 0.7 % | 10964 |  |
| encode/qr-numeric | fast_qr-default | 30.619 | 30.592 to 30.715 | 0.4 % | 650 |  |
| encode/qr-numeric | zxingcpp-default | 42.353 | 42.089 to 42.454 | 0.9 % | 470 |  |
| encode/qr-numeric | zint-default | 18.936 | 18.457 to 19.092 | 3.4 % | 1033 |  |
| encode/qr-numeric | zxingcpp-net | 39.779 | 39.653 to 39.853 | 0.5 % | 497 |  |
| encode/qr-numeric | zxingcpp-net-own | 39.629 | 39.214 to 40.003 | 2.0 % | 497 |  |
| encode/qr-numeric | zxing-net | 55.673 | 55.483 to 56.585 | 2.0 % | 353 |  |
| encode/qr-numeric | qrcoder | 31.527 | 30.602 to 32.805 | 7.0 % | 605 |  |
| encode/qr-numeric | qrcodegenerator | 4.501 | 4.485 to 4.545 | 1.3 % | 4349 |  |
| encode/qr-numeric | codeglyphx | 70.092 | 69.135 to 71.070 | 2.8 % | 278 |  |
| encode/qr-numeric | zxing-java | 36.901 | 36.498 to 38.839 | 6.3 % | 2584 |  |
| encode/qr-numeric | libqrencode | 17.442 | 17.408 to 17.452 | 0.3 % | 1141 |  |
| encode/qr-numeric | qrcode-default | 148.600 | 148.410 to 149.042 | 0.4 % | 134 |  |
| encode/qr-numeric | gozxing-default | 73.842 | 72.975 to 74.540 | 2.1 % | 269 |  |
| encode/qr-numeric | go-qrcode-default | 95.482 | 93.634 to 95.830 | 2.3 % | 210 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.454 | 0.452 to 0.455 | 0.6 % | 40568 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.453 | 0.452 to 0.454 | 0.5 % | 40627 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.473 | 0.471 to 0.474 | 0.6 % | 39249 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.082 | 22.053 to 22.088 | 0.2 % | 903 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.837 | 3.835 to 3.840 | 0.1 % | 5168 |  |
| decode-matrix/qr-numeric | zxing-net | 2.323 | 2.304 to 2.329 | 1.1 % | 8381 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.379 | 3.358 to 3.385 | 0.8 % | 5782 |  |
| decode-matrix/qr-numeric | zxing-java | 2.159 | 2.071 to 2.176 | 4.9 % | 45320 |  |
| decode-matrix/qr-numeric | quirc-default | 1.656 | 1.649 to 1.659 | 0.6 % | 11829 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.877 | 3.749 to 3.893 | 3.7 % | 5118 |  |
| decode-image/qr-numeric | featherqr-jit | 17.946 | 17.814 to 18.052 | 1.3 % | 1105 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.924 | 17.814 to 17.970 | 0.9 % | 1109 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.444 | 19.386 to 19.473 | 0.4 % | 1024 |  |
| decode-image/qr-numeric | rqrr-default | 2023.132 | 2022.438 to 2023.701 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 77.459 | 77.141 to 77.506 | 0.5 % | 257 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.087 | 80.864 to 81.252 | 0.5 % | 245 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 80.938 | 80.647 to 81.161 | 0.6 % | 245 |  |
| decode-image/qr-numeric | zxing-net | 175.556 | 175.335 to 176.911 | 0.9 % | 111 |  |
| decode-image/qr-numeric | codeglyphx | 342.190 | 339.907 to 368.347 | 8.3 % | 54 |  |
| decode-image/qr-numeric | boofcv | 408.808 | 405.039 to 416.320 | 2.8 % | 235 |  |
| decode-image/qr-numeric | zxing-java | 133.525 | 131.529 to 138.000 | 4.8 % | 742 |  |
| decode-image/qr-numeric | quirc-default | 475.633 | 475.558 to 475.930 | 0.1 % | 42 |  |
| decode-image/qr-numeric | zbar | 698.964 | 698.607 to 701.490 | 0.4 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 170.784 | 170.622 to 171.275 | 0.4 % | 117 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.255 | 2.251 to 2.263 | 0.5 % | 8649 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.255 | 2.254 to 2.263 | 0.4 % | 8670 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.344 | 2.342 to 2.354 | 0.5 % | 8371 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.966 | 40.926 to 41.003 | 0.2 % | 487 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.720 | 68.604 to 68.861 | 0.4 % | 289 |  |
| encode/qr-alphanumeric | zint-default | 40.326 | 39.993 to 40.467 | 1.2 % | 494 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.089 | 68.938 to 69.245 | 0.4 % | 287 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 69.167 | 68.743 to 69.577 | 1.2 % | 286 |  |
| encode/qr-alphanumeric | zxing-net | 106.978 | 106.008 to 108.711 | 2.5 % | 183 |  |
| encode/qr-alphanumeric | qrcoder | 62.529 | 62.176 to 65.062 | 4.6 % | 305 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.688 | 5.676 to 5.692 | 0.3 % | 3482 |  |
| encode/qr-alphanumeric | codeglyphx | 111.070 | 109.148 to 112.480 | 3.0 % | 175 |  |
| encode/qr-alphanumeric | zxing-java | 77.001 | 76.590 to 78.634 | 2.7 % | 1273 |  |
| encode/qr-alphanumeric | libqrencode | 25.839 | 25.644 to 25.977 | 1.3 % | 766 |  |
| encode/qr-alphanumeric | qrcode-default | 229.432 | 229.298 to 230.095 | 0.3 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 136.825 | 134.860 to 137.862 | 2.2 % | 146 |  |
| encode/qr-alphanumeric | go-qrcode-default | 168.042 | 166.814 to 172.673 | 3.5 % | 116 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.573 | 0.566 to 0.573 | 1.2 % | 32945 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.571 | 0.564 to 0.572 | 1.4 % | 32913 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.600 | 0.600 to 0.601 | 0.2 % | 31410 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.190 | 46.153 to 46.237 | 0.2 % | 432 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.509 | 5.499 to 5.531 | 0.6 % | 3595 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.017 | 4.012 to 4.024 | 0.3 % | 4875 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.980 | 4.977 to 4.990 | 0.3 % | 3947 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.071 | 4.047 to 4.083 | 0.9 % | 24246 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.683 | 3.663 to 3.695 | 0.9 % | 5356 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.238 | 6.145 to 6.261 | 1.9 % | 3166 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.481 | 22.450 to 22.573 | 0.5 % | 886 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.454 | 22.433 to 22.567 | 0.6 % | 886 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.807 | 24.778 to 24.850 | 0.3 % | 804 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2513.434 | 2512.377 to 2514.656 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.730 | 62.671 to 62.818 | 0.2 % | 317 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 66.855 | 66.782 to 67.322 | 0.8 % | 296 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.390 | 67.103 to 67.707 | 0.9 % | 294 |  |
| decode-image/qr-alphanumeric | zxing-net | 230.459 | 228.315 to 240.284 | 5.2 % | 81 |  |
| decode-image/qr-alphanumeric | codeglyphx | 447.306 | 446.601 to 449.119 | 0.6 % | 44 |  |
| decode-image/qr-alphanumeric | boofcv | 494.986 | 490.900 to 509.156 | 3.7 % | 196 |  |
| decode-image/qr-alphanumeric | zxing-java | 176.572 | 175.055 to 186.296 | 6.4 % | 545 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.281 | 590.237 to 590.398 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 920.935 | 917.582 to 921.689 | 0.4 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 225.998 | 225.780 to 226.284 | 0.2 % | 88 |  |
| encode/qr-url | featherqr-jit | 2.819 | 2.816 to 2.822 | 0.2 % | 6991 |  |
| encode/qr-url | featherqr-jit-noavx | 2.823 | 2.812 to 2.834 | 0.8 % | 6993 |  |
| encode/qr-url | featherqr-aot-default | 2.874 | 2.870 to 2.885 | 0.5 % | 6843 |  |
| encode/qr-url | fast_qr-default | 53.325 | 53.313 to 53.450 | 0.3 % | 373 |  |
| encode/qr-url | zxingcpp-default | 102.004 | 101.882 to 102.244 | 0.4 % | 194 |  |
| encode/qr-url | zint-default | 65.611 | 65.497 to 65.941 | 0.7 % | 302 |  |
| encode/qr-url | zxingcpp-net | 103.574 | 103.301 to 103.879 | 0.6 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 103.907 | 103.574 to 103.975 | 0.4 % | 191 |  |
| encode/qr-url | zxing-net | 167.953 | 166.091 to 169.143 | 1.8 % | 116 |  |
| encode/qr-url | qrcoder | 103.506 | 102.424 to 107.684 | 5.1 % | 182 |  |
| encode/qr-url | qrcodegenerator | 5.932 | 5.928 to 5.940 | 0.2 % | 3342 |  |
| encode/qr-url | codeglyphx | 157.098 | 156.727 to 159.317 | 1.6 % | 122 |  |
| encode/qr-url | zxing-java | 122.345 | 122.160 to 123.001 | 0.7 % | 810 |  |
| encode/qr-url | libqrencode | 38.495 | 38.310 to 38.607 | 0.8 % | 515 |  |
| encode/qr-url | qrcode-default | 327.289 | 326.987 to 327.657 | 0.2 % | 61 |  |
| encode/qr-url | gozxing-default | 215.834 | 215.024 to 216.511 | 0.7 % | 92 |  |
| encode/qr-url | go-qrcode-default | 284.272 | 263.098 to 290.961 | 9.8 % | 69 |  |
| decode-matrix/qr-url | featherqr-jit | 0.687 | 0.681 to 0.689 | 1.1 % | 27451 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.683 | 0.682 to 0.689 | 1.1 % | 27572 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.741 | 0.740 to 0.741 | 0.1 % | 25686 |  |
| decode-matrix/qr-url | rqrr-default | 101.381 | 101.319 to 101.485 | 0.2 % | 197 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.928 | 7.918 to 7.938 | 0.3 % | 2512 |  |
| decode-matrix/qr-url | zxing-net | 7.614 | 7.599 to 7.671 | 1.0 % | 2567 |  |
| decode-matrix/qr-url | codeglyphx | 9.023 | 8.993 to 9.031 | 0.4 % | 2191 |  |
| decode-matrix/qr-url | zxing-java | 8.189 | 8.146 to 8.205 | 0.7 % | 11902 |  |
| decode-matrix/qr-url | quirc-default | 6.112 | 6.091 to 6.122 | 0.5 % | 3248 |  |
| decode-matrix/qr-url | gozxing-default | 10.601 | 10.497 to 10.623 | 1.2 % | 1874 |  |
| decode-image/qr-url | featherqr-jit | 27.173 | 27.122 to 27.242 | 0.4 % | 734 |  |
| decode-image/qr-url | featherqr-jit-noavx | 27.155 | 26.959 to 27.230 | 1.0 % | 734 |  |
| decode-image/qr-url | featherqr-aot-default | 29.646 | 29.635 to 29.652 | 0.1 % | 673 |  |
| decode-image/qr-url | rqrr-default | 2858.066 | 2857.462 to 2859.035 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 76.149 | 75.956 to 76.357 | 0.5 % | 261 |  |
| decode-image/qr-url | zxingcpp-net | 81.008 | 80.553 to 81.148 | 0.7 % | 245 |  |
| decode-image/qr-url | zxingcpp-net-own | 80.920 | 80.739 to 81.676 | 1.2 % | 244 |  |
| decode-image/qr-url | zxing-net | 304.215 | 298.411 to 318.173 | 6.5 % | 63 |  |
| decode-image/qr-url | codeglyphx | 571.050 | 570.260 to 571.339 | 0.2 % | 34 |  |
| decode-image/qr-url | boofcv | 576.863 | 571.451 to 581.483 | 1.7 % | 173 |  |
| decode-image/qr-url | zxing-java | 225.599 | 222.862 to 227.575 | 2.1 % | 446 |  |
| decode-image/qr-url | quirc-default | 663.100 | 662.668 to 664.245 | 0.2 % | 30 |  |
| decode-image/qr-url | zbar | 1157.149 | 1155.332 to 1163.451 | 0.7 % | 17 |  |
| decode-image/qr-url | gozxing-default | 285.611 | 285.046 to 285.917 | 0.3 % | 70 |  |
| encode/qr-unicode | featherqr-jit | 3.164 | 3.159 to 3.168 | 0.3 % | 6236 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.165 | 3.161 to 3.172 | 0.3 % | 6236 |  |
| encode/qr-unicode | featherqr-aot-default | 3.309 | 3.304 to 3.321 | 0.5 % | 5957 |  |
| encode/qr-unicode | fast_qr-default | 67.895 | 67.826 to 68.090 | 0.4 % | 293 |  |
| encode/qr-unicode | zxingcpp-default | 144.742 | 144.665 to 145.074 | 0.3 % | 137 |  |
| encode/qr-unicode | zint-default | 97.176 | 96.805 to 97.466 | 0.7 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 235.912 | 231.983 to 238.105 | 2.6 % | 83 |  |
| encode/qr-unicode | qrcoder | 160.733 | 159.079 to 161.736 | 1.7 % | 121 |  |
| encode/qr-unicode | qrcodegenerator | 6.746 | 6.694 to 6.753 | 0.9 % | 2940 |  |
| encode/qr-unicode | codeglyphx | 220.349 | 220.032 to 221.752 | 0.8 % | 88 |  |
| encode/qr-unicode | zxing-java | 178.820 | 177.021 to 187.210 | 5.7 % | 532 |  |
| encode/qr-unicode | libqrencode | 55.968 | 55.918 to 56.482 | 1.0 % | 351 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 314.904 | 312.272 to 317.682 | 1.7 % | 63 |  |
| encode/qr-unicode | go-qrcode-default | 492.837 | 467.154 to 505.650 | 7.8 % | 40 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.922 | 0.921 to 0.927 | 0.7 % | 20752 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.922 | 0.917 to 0.924 | 0.7 % | 20853 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.990 | 0.988 to 0.998 | 1.0 % | 19379 |  |
| decode-matrix/qr-unicode | rqrr-default | 187.196 | 187.119 to 187.393 | 0.1 % | 106 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.937 | 10.934 to 10.939 | 0.1 % | 1819 |  |
| decode-matrix/qr-unicode | zxing-net | 13.064 | 13.053 to 13.083 | 0.2 % | 1510 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.829 | 12.821 to 12.838 | 0.1 % | 1545 |  |
| decode-matrix/qr-unicode | zxing-java | 14.442 | 14.417 to 14.447 | 0.2 % | 6799 |  |
| decode-matrix/qr-unicode | quirc-default | 9.126 | 9.104 to 9.136 | 0.4 % | 2179 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.782 | 16.717 to 16.867 | 0.9 % | 1180 |  |
| decode-image/qr-unicode | featherqr-jit | 30.119 | 29.977 to 30.300 | 1.1 % | 662 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 29.928 | 29.877 to 30.076 | 0.7 % | 665 |  |
| decode-image/qr-unicode | featherqr-aot-default | 33.078 | 33.041 to 33.110 | 0.2 % | 603 |  |
| decode-image/qr-unicode | rqrr-default | 3189.232 | 3188.019 to 3194.896 | 0.2 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 92.460 | 92.311 to 92.517 | 0.2 % | 215 |  |
| decode-image/qr-unicode | zxingcpp-net | 99.037 | 98.828 to 99.266 | 0.4 % | 200 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 98.853 | 98.235 to 99.632 | 1.4 % | 200 |  |
| decode-image/qr-unicode | zxing-net | 372.853 | 369.672 to 379.681 | 2.7 % | 52 |  |
| decode-image/qr-unicode | codeglyphx | 711.511 | 709.499 to 774.183 | 9.1 % | 25 |  |
| decode-image/qr-unicode | boofcv | 674.339 | 671.547 to 679.369 | 1.2 % | 148 |  |
| decode-image/qr-unicode | zxing-java | 273.050 | 268.004 to 275.537 | 2.8 % | 359 |  |
| decode-image/qr-unicode | quirc-default | 714.928 | 714.386 to 715.267 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1455.304 | 1447.319 to 1458.522 | 0.8 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 354.211 | 353.673 to 355.044 | 0.4 % | 56 |  |
| encode/qr-wifi | featherqr-jit | 2.719 | 2.714 to 2.724 | 0.4 % | 7254 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.709 | 2.706 to 2.723 | 0.6 % | 7253 |  |
| encode/qr-wifi | featherqr-aot-default | 2.755 | 2.750 to 2.760 | 0.4 % | 7155 |  |
| encode/qr-wifi | fast_qr-default | 53.207 | 53.124 to 53.271 | 0.3 % | 375 |  |
| encode/qr-wifi | zxingcpp-default | 102.391 | 102.046 to 103.277 | 1.2 % | 193 |  |
| encode/qr-wifi | zint-default | 66.891 | 66.628 to 67.130 | 0.8 % | 297 |  |
| encode/qr-wifi | zxingcpp-net | 104.177 | 103.846 to 104.499 | 0.6 % | 190 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.057 | 103.849 to 104.199 | 0.3 % | 191 |  |
| encode/qr-wifi | zxing-net | 165.126 | 163.867 to 166.617 | 1.7 % | 114 |  |
| encode/qr-wifi | qrcoder | 104.282 | 102.659 to 108.128 | 5.2 % | 181 |  |
| encode/qr-wifi | qrcodegenerator | 6.034 | 6.018 to 6.072 | 0.9 % | 3269 |  |
| encode/qr-wifi | codeglyphx | 158.856 | 157.530 to 160.068 | 1.6 % | 121 |  |
| encode/qr-wifi | zxing-java | 120.788 | 120.132 to 121.357 | 1.0 % | 822 |  |
| encode/qr-wifi | libqrencode | 38.179 | 37.962 to 38.293 | 0.9 % | 519 |  |
| encode/qr-wifi | qrcode-default | 326.434 | 326.175 to 326.754 | 0.2 % | 61 |  |
| encode/qr-wifi | gozxing-default | 216.581 | 213.620 to 217.035 | 1.6 % | 92 |  |
| encode/qr-wifi | go-qrcode-default | 289.903 | 262.820 to 301.267 | 13.3 % | 67 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.697 | 0.696 to 0.699 | 0.5 % | 27233 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.697 | 0.693 to 0.700 | 1.0 % | 27277 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.753 | 0.753 to 0.755 | 0.4 % | 25224 |  |
| decode-matrix/qr-wifi | rqrr-default | 101.056 | 100.955 to 101.137 | 0.2 % | 197 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.958 | 7.948 to 7.966 | 0.2 % | 2499 |  |
| decode-matrix/qr-wifi | zxing-net | 7.796 | 7.784 to 7.800 | 0.2 % | 2525 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.976 | 7.970 to 7.982 | 0.2 % | 2480 |  |
| decode-matrix/qr-wifi | zxing-java | 8.361 | 8.328 to 8.374 | 0.6 % | 11666 |  |
| decode-matrix/qr-wifi | quirc-default | 6.059 | 6.050 to 6.067 | 0.3 % | 3270 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.726 | 10.548 to 10.742 | 1.8 % | 1860 |  |
| decode-image/qr-wifi | featherqr-jit | 25.371 | 25.297 to 25.521 | 0.9 % | 783 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.344 | 25.327 to 25.477 | 0.6 % | 785 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.689 | 27.665 to 27.740 | 0.3 % | 719 |  |
| decode-image/qr-wifi | rqrr-default | 2839.435 | 2838.278 to 2841.245 | 0.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 77.978 | 77.921 to 78.089 | 0.2 % | 255 |  |
| decode-image/qr-wifi | zxingcpp-net | 83.204 | 82.630 to 83.382 | 0.9 % | 239 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 83.061 | 82.711 to 85.044 | 2.8 % | 234 |  |
| decode-image/qr-wifi | zxing-net | 301.422 | 300.733 to 307.947 | 2.4 % | 65 |  |
| decode-image/qr-wifi | codeglyphx | 567.464 | 566.405 to 611.491 | 7.9 % | 32 |  |
| decode-image/qr-wifi | boofcv | 575.138 | 561.026 to 578.057 | 3.0 % | 171 |  |
| decode-image/qr-wifi | zxing-java | 226.338 | 225.810 to 230.043 | 1.9 % | 442 |  |
| decode-image/qr-wifi | quirc-default | 652.733 | 652.659 to 657.108 | 0.7 % | 30 |  |
| decode-image/qr-wifi | zbar | 1176.866 | 1173.245 to 1179.566 | 0.5 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 282.918 | 282.631 to 284.028 | 0.5 % | 70 |  |
| encode/microqr-numeric | featherqr-jit | 0.291 | 0.291 to 0.291 | 0.3 % | 61180 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.292 | 0.291 to 0.292 | 0.3 % | 61185 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.306 | 0.305 to 0.307 | 0.7 % | 59051 |  |
| encode/microqr-numeric | zxingcpp-default | 5.123 | 5.122 to 5.139 | 0.3 % | 3857 |  |
| encode/microqr-numeric | zint-default | 1.800 | 1.798 to 1.816 | 1.0 % | 10836 |  |
| encode/microqr-numeric | zxingcpp-net | 5.824 | 5.820 to 5.832 | 0.2 % | 3389 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.835 | 5.812 to 5.870 | 1.0 % | 3369 |  |
| encode/microqr-numeric | qrcoder | 5.028 | 4.991 to 5.322 | 6.6 % | 3927 |  |
| encode/microqr-numeric | codeglyphx | 3.593 | 3.575 to 3.606 | 0.9 % | 5619 |  |
| encode/microqr-numeric | libqrencode | 1.334 | 1.333 to 1.335 | 0.1 % | 14674 |  |
| encode/microqr-numeric | qrcode-default | 2.895 | 2.894 to 2.897 | 0.1 % | 6822 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.300 | 0.298 to 0.308 | 3.2 % | 60850 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.297 | 0.293 to 0.301 | 2.6 % | 60828 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.318 | 0.318 to 0.319 | 0.4 % | 57198 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.866 | 1.863 to 1.876 | 0.7 % | 10466 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.779 | 1.773 to 1.787 | 0.8 % | 10948 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.005 | 6.986 to 7.029 | 0.6 % | 2836 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.982 | 6.970 to 7.010 | 0.6 % | 2840 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.634 | 7.610 to 7.653 | 0.6 % | 2603 |  |
| decode-image/microqr-numeric | zxingcpp-default | 92.009 | 91.784 to 92.151 | 0.4 % | 216 |  |
| decode-image/microqr-numeric | zxingcpp-net | 94.475 | 94.284 to 94.790 | 0.5 % | 210 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 94.559 | 94.261 to 94.755 | 0.5 % | 210 |  |
| decode-image/microqr-numeric | codeglyphx | 118.729 | 117.558 to 118.760 | 1.0 % | 168 |  |
| decode-image/microqr-numeric | boofcv | 181.171 | 179.511 to 186.981 | 4.1 % | 529 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.368 | 0.368 to 0.370 | 0.8 % | 49470 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.369 | 0.368 to 0.370 | 0.5 % | 49482 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.378 | 0.376 to 0.380 | 0.9 % | 48482 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.063 | 6.055 to 6.080 | 0.4 % | 3267 |  |
| encode/microqr-alphanumeric | zint-default | 2.221 | 2.205 to 2.227 | 1.0 % | 8866 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.835 | 6.769 to 6.900 | 1.9 % | 2892 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.774 | 6.754 to 6.951 | 2.9 % | 2859 |  |
| encode/microqr-alphanumeric | qrcoder | 6.979 | 6.945 to 6.986 | 0.6 % | 2842 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.829 | 4.799 to 4.864 | 1.3 % | 4036 |  |
| encode/microqr-alphanumeric | libqrencode | 1.812 | 1.811 to 1.817 | 0.3 % | 10841 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.382 | 0.379 to 0.383 | 0.9 % | 48576 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.381 | 0.378 to 0.382 | 1.2 % | 48523 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.419 | 0.418 to 0.420 | 0.4 % | 44428 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.868 | 2.862 to 2.879 | 0.6 % | 6843 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.323 | 2.316 to 2.333 | 0.7 % | 8440 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.873 | 8.866 to 8.901 | 0.4 % | 2238 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.881 | 8.853 to 9.217 | 4.1 % | 2235 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.725 | 9.678 to 9.766 | 0.9 % | 2040 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 99.599 | 99.488 to 99.755 | 0.3 % | 200 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.979 | 102.928 to 103.388 | 0.4 % | 193 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 103.015 | 102.874 to 103.342 | 0.5 % | 192 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.739 | 155.953 to 157.039 | 0.7 % | 126 |  |
| decode-image/microqr-alphanumeric | boofcv | 233.043 | 226.870 to 233.552 | 2.9 % | 419 |  |
| encode/microqr-byte | featherqr-jit | 0.398 | 0.397 to 0.400 | 0.7 % | 46198 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.398 | 0.396 to 0.400 | 1.1 % | 46290 |  |
| encode/microqr-byte | featherqr-aot-default | 0.409 | 0.408 to 0.414 | 1.3 % | 44518 |  |
| encode/microqr-byte | zxingcpp-default | 6.442 | 6.428 to 6.460 | 0.5 % | 3076 |  |
| encode/microqr-byte | zint-default | 2.350 | 2.344 to 2.353 | 0.4 % | 8388 |  |
| encode/microqr-byte | zxingcpp-net | 7.101 | 7.076 to 7.168 | 1.3 % | 2759 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.177 | 7.057 to 7.352 | 4.1 % | 2699 |  |
| encode/microqr-byte | qrcoder | 8.707 | 8.698 to 8.757 | 0.7 % | 2264 |  |
| encode/microqr-byte | codeglyphx | 6.461 | 6.376 to 6.573 | 3.0 % | 3030 |  |
| encode/microqr-byte | libqrencode | 2.393 | 2.391 to 2.394 | 0.1 % | 8254 |  |
| encode/microqr-byte | qrcode-default | 4.644 | 4.636 to 4.647 | 0.2 % | 4269 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.476 | 0.467 to 0.480 | 2.8 % | 40595 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.477 | 0.468 to 0.480 | 2.5 % | 40473 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.502 | 0.502 to 0.503 | 0.3 % | 37398 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.118 | 3.111 to 3.130 | 0.6 % | 6317 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.350 | 3.333 to 3.364 | 0.9 % | 5870 |  |
| decode-image/microqr-byte | featherqr-jit | 8.825 | 8.793 to 8.844 | 0.6 % | 2254 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.788 | 8.780 to 8.817 | 0.4 % | 2259 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.622 | 9.621 to 9.638 | 0.2 % | 2066 |  |
| decode-image/microqr-byte | zxingcpp-default | 100.046 | 99.930 to 100.135 | 0.2 % | 199 |  |
| decode-image/microqr-byte | zxingcpp-net | 103.221 | 102.966 to 103.560 | 0.6 % | 192 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 103.072 | 103.001 to 103.169 | 0.2 % | 193 |  |
| decode-image/microqr-byte | codeglyphx | 197.181 | 196.665 to 198.976 | 1.2 % | 100 |  |
| decode-image/microqr-byte | boofcv | 237.532 | 235.613 to 239.456 | 1.6 % | 410 |  |
| encode/rmqr-numeric | featherqr-jit | 0.307 | 0.306 to 0.311 | 1.4 % | 57134 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.308 | 0.306 to 0.310 | 1.3 % | 57666 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.310 | 0.308 to 0.311 | 1.2 % | 57949 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.008 | 5.000 to 5.028 | 0.6 % | 3943 |  |
| encode/rmqr-numeric | zint-default | 1.587 | 1.574 to 1.690 | 7.4 % | 11635 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.771 | 5.721 to 5.784 | 1.1 % | 3421 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.757 | 5.726 to 5.784 | 1.0 % | 3424 |  |
| encode/rmqr-numeric | codeglyphx | 1.967 | 1.965 to 1.973 | 0.4 % | 9931 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.264 | 0.263 to 0.264 | 0.6 % | 65124 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.264 to 0.265 | 0.3 % | 64873 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.285 | 0.285 to 0.287 | 0.6 % | 62753 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.617 | 2.614 to 2.670 | 2.1 % | 7392 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.064 | 3.057 to 3.079 | 0.7 % | 6423 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.737 | 8.704 to 8.794 | 1.0 % | 2276 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.738 | 8.723 to 8.788 | 0.7 % | 2266 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.752 | 9.720 to 9.796 | 0.8 % | 2034 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 113.517 | 113.383 to 113.946 | 0.5 % | 175 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 117.045 | 116.528 to 117.284 | 0.6 % | 169 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 117.060 | 116.543 to 117.399 | 0.7 % | 169 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.512 | 0.511 to 0.515 | 0.8 % | 36349 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.514 | 0.510 to 0.515 | 0.9 % | 36047 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.519 | 0.518 to 0.519 | 0.3 % | 36114 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.334 | 10.320 to 10.354 | 0.3 % | 1924 |  |
| encode/rmqr-alphanumeric | zint-default | 3.903 | 3.887 to 3.930 | 1.1 % | 5047 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.312 | 11.241 to 11.331 | 0.8 % | 1754 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 11.363 | 11.294 to 11.414 | 1.1 % | 1743 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.001 | 4.988 to 5.021 | 0.7 % | 3947 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.479 | 0.479 to 0.480 | 0.2 % | 38240 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.480 | 0.479 to 0.480 | 0.3 % | 38271 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.498 | 0.497 to 0.499 | 0.3 % | 37702 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.298 | 6.281 to 6.302 | 0.3 % | 3154 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.480 | 8.475 to 8.494 | 0.2 % | 2339 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.484 | 14.423 to 14.689 | 1.8 % | 1352 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.475 | 14.423 to 14.546 | 0.9 % | 1364 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.774 | 16.738 to 16.794 | 0.3 % | 1188 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 224.025 | 223.425 to 224.260 | 0.4 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 229.570 | 229.313 to 230.875 | 0.7 % | 85 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 229.356 | 228.986 to 230.541 | 0.7 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.481 | 1.480 to 1.501 | 1.5 % | 12978 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.486 | 1.486 to 1.487 | 0.1 % | 13066 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.539 | 1.534 to 1.551 | 1.1 % | 12602 |  |
| encode/rmqr-byte | zxingcpp-default | 33.326 | 33.246 to 33.387 | 0.4 % | 596 |  |
| encode/rmqr-byte | zint-default | 13.643 | 13.548 to 13.842 | 2.2 % | 1441 |  |
| encode/rmqr-byte | zxingcpp-net | 34.835 | 34.682 to 35.027 | 1.0 % | 565 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.882 | 34.744 to 35.038 | 0.8 % | 564 |  |
| encode/rmqr-byte | codeglyphx | 18.705 | 18.654 to 18.832 | 1.0 % | 1058 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.313 | 1.310 to 1.326 | 1.2 % | 14572 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.325 | 1.308 to 1.329 | 1.5 % | 14561 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.326 | 1.325 to 1.326 | 0.1 % | 14687 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 24.132 | 24.118 to 24.152 | 0.1 % | 826 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.594 | 35.537 to 35.693 | 0.4 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.702 | 40.004 to 40.801 | 2.0 % | 487 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 40.206 | 40.133 to 40.778 | 1.6 % | 487 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 46.950 | 46.774 to 47.074 | 0.6 % | 424 |  |
| decode-image/rmqr-byte | zxingcpp-default | 485.112 | 483.831 to 489.031 | 1.1 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 501.301 | 500.957 to 504.998 | 0.8 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 499.558 | 497.925 to 502.588 | 0.9 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.703 (1.00) | 1.704 (1.00) | 1.778 (1.04) | 30.619 (17.98) | 42.353 (24.86) | 18.936 (11.12) | 39.779 (23.35) | 39.629 (23.27) | 55.673 (32.68) | 31.527 (18.51) | 4.501 (2.64) | 70.092 (41.15) | 36.901 (21.66) | 17.442 (10.24) | 148.600 (87.24) | 73.842 (43.35) | 95.482 (56.06) |  |  |  |  |
| decode-matrix/qr-numeric | 0.454 (1.00) | 0.453 (1.00) | 0.473 (1.04) |  | 3.837 (8.45) |  |  |  | 2.323 (5.12) |  |  | 3.379 (7.45) | 2.159 (4.76) |  |  | 3.877 (8.54) |  | 22.082 (48.65) | 1.656 (3.65) |  |  |
| decode-image/qr-numeric | 17.946 (1.00) | 17.924 (1.00) | 19.444 (1.08) |  | 77.459 (4.32) |  | 81.087 (4.52) | 80.938 (4.51) | 175.556 (9.78) |  |  | 342.190 (19.07) | 133.525 (7.44) |  |  | 170.784 (9.52) |  | 2023.132 (112.73) | 475.633 (26.50) | 408.808 (22.78) | 698.964 (38.95) |
| encode/qr-alphanumeric | 2.255 (1.00) | 2.255 (1.00) | 2.344 (1.04) | 40.966 (18.16) | 68.720 (30.47) | 40.326 (17.88) | 69.089 (30.63) | 69.167 (30.67) | 106.978 (47.43) | 62.529 (27.72) | 5.688 (2.52) | 111.070 (49.25) | 77.001 (34.14) | 25.839 (11.46) | 229.432 (101.72) | 136.825 (60.66) | 168.042 (74.51) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.573 (1.00) | 0.571 (1.00) | 0.600 (1.05) |  | 5.509 (9.62) |  |  |  | 4.017 (7.01) |  |  | 4.980 (8.69) | 4.071 (7.11) |  |  | 6.238 (10.89) |  | 46.190 (80.64) | 3.683 (6.43) |  |  |
| decode-image/qr-alphanumeric | 22.481 (1.00) | 22.454 (1.00) | 24.807 (1.10) |  | 62.730 (2.79) |  | 66.855 (2.97) | 67.390 (3.00) | 230.459 (10.25) |  |  | 447.306 (19.90) | 176.572 (7.85) |  |  | 225.998 (10.05) |  | 2513.434 (111.80) | 590.281 (26.26) | 494.986 (22.02) | 920.935 (40.97) |
| encode/qr-url | 2.819 (1.00) | 2.823 (1.00) | 2.874 (1.02) | 53.325 (18.92) | 102.004 (36.19) | 65.611 (23.28) | 103.574 (36.75) | 103.907 (36.86) | 167.953 (59.59) | 103.506 (36.72) | 5.932 (2.10) | 157.098 (55.73) | 122.345 (43.40) | 38.495 (13.66) | 327.289 (116.11) | 215.834 (76.57) | 284.272 (100.85) |  |  |  |  |
| decode-matrix/qr-url | 0.687 (1.00) | 0.683 (1.00) | 0.741 (1.08) |  | 7.928 (11.54) |  |  |  | 7.614 (11.09) |  |  | 9.023 (13.14) | 8.189 (11.92) |  |  | 10.601 (15.44) |  | 101.381 (147.63) | 6.112 (8.90) |  |  |
| decode-image/qr-url | 27.173 (1.00) | 27.155 (1.00) | 29.646 (1.09) |  | 76.149 (2.80) |  | 81.008 (2.98) | 80.920 (2.98) | 304.215 (11.20) |  |  | 571.050 (21.02) | 225.599 (8.30) |  |  | 285.611 (10.51) |  | 2858.066 (105.18) | 663.100 (24.40) | 576.863 (21.23) | 1157.149 (42.58) |
| encode/qr-unicode | 3.164 (1.00) | 3.165 (1.00) | 3.309 (1.05) | 67.895 (21.46) | 144.742 (45.75) | 97.176 (30.72) | rejected | rejected | 235.912 (74.57) | 160.733 (50.81) | 6.746 (2.13) | 220.349 (69.65) | 178.820 (56.52) | 55.968 (17.69) | rejected | 314.904 (99.54) | 492.837 (155.78) |  |  |  |  |
| decode-matrix/qr-unicode | 0.922 (1.00) | 0.922 (1.00) | 0.990 (1.07) |  | 10.937 (11.86) |  |  |  | 13.064 (14.17) |  |  | 12.829 (13.91) | 14.442 (15.66) |  |  | 16.782 (18.20) |  | 187.196 (202.98) | 9.126 (9.90) |  |  |
| decode-image/qr-unicode | 30.119 (1.00) | 29.928 (0.99) | 33.078 (1.10) |  | 92.460 (3.07) |  | 99.037 (3.29) | 98.853 (3.28) | 372.853 (12.38) |  |  | 711.511 (23.62) | 273.050 (9.07) |  |  | 354.211 (11.76) |  | 3189.232 (105.89) | 714.928 (23.74) | 674.339 (22.39) | 1455.304 (48.32) |
| encode/qr-wifi | 2.719 (1.00) | 2.709 (1.00) | 2.755 (1.01) | 53.207 (19.57) | 102.391 (37.65) | 66.891 (24.60) | 104.177 (38.31) | 104.057 (38.27) | 165.126 (60.72) | 104.282 (38.35) | 6.034 (2.22) | 158.856 (58.42) | 120.788 (44.42) | 38.179 (14.04) | 326.434 (120.04) | 216.581 (79.64) | 289.903 (106.61) |  |  |  |  |
| decode-matrix/qr-wifi | 0.697 (1.00) | 0.697 (1.00) | 0.753 (1.08) |  | 7.958 (11.41) |  |  |  | 7.796 (11.18) |  |  | 7.976 (11.44) | 8.361 (11.99) |  |  | 10.726 (15.39) |  | 101.056 (144.95) | 6.059 (8.69) |  |  |
| decode-image/qr-wifi | 25.371 (1.00) | 25.344 (1.00) | 27.689 (1.09) |  | 77.978 (3.07) |  | 83.204 (3.28) | 83.061 (3.27) | 301.422 (11.88) |  |  | 567.464 (22.37) | 226.338 (8.92) |  |  | 282.918 (11.15) |  | 2839.435 (111.91) | 652.733 (25.73) | 575.138 (22.67) | 1176.866 (46.39) |
| encode/microqr-numeric | 0.291 (1.00) | 0.292 (1.00) | 0.306 (1.05) |  | 5.123 (17.59) | 1.800 (6.18) | 5.824 (19.99) | 5.835 (20.03) |  | 5.028 (17.26) |  | 3.593 (12.33) |  | 1.334 (4.58) | 2.895 (9.94) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.300 (1.00) | 0.297 (0.99) | 0.318 (1.06) |  | 1.866 (6.22) |  |  |  |  |  |  | 1.779 (5.93) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.005 (1.00) | 6.982 (1.00) | 7.634 (1.09) |  | 92.009 (13.13) |  | 94.475 (13.49) | 94.559 (13.50) |  |  |  | 118.729 (16.95) |  |  |  |  |  |  |  | 181.171 (25.86) |  |
| encode/microqr-alphanumeric | 0.368 (1.00) | 0.369 (1.00) | 0.378 (1.03) |  | 6.063 (16.46) | 2.221 (6.03) | 6.835 (18.55) | 6.774 (18.39) |  | 6.979 (18.94) |  | 4.829 (13.11) |  | 1.812 (4.92) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.382 (1.00) | 0.381 (1.00) | 0.419 (1.10) |  | 2.868 (7.52) |  |  |  |  |  |  | 2.323 (6.09) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.873 (1.00) | 8.881 (1.00) | 9.725 (1.10) |  | 99.599 (11.23) |  | 102.979 (11.61) | 103.015 (11.61) |  |  |  | 156.739 (17.67) |  |  |  |  |  |  |  | 233.043 (26.26) |  |
| encode/microqr-byte | 0.398 (1.00) | 0.398 (1.00) | 0.409 (1.03) |  | 6.442 (16.17) | 2.350 (5.90) | 7.101 (17.82) | 7.177 (18.01) |  | 8.707 (21.85) |  | 6.461 (16.22) |  | 2.393 (6.01) | 4.644 (11.65) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.476 (1.00) | 0.477 (1.00) | 0.502 (1.05) |  | 3.118 (6.55) |  |  |  |  |  |  | 3.350 (7.04) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.825 (1.00) | 8.788 (1.00) | 9.622 (1.09) |  | 100.046 (11.34) |  | 103.221 (11.70) | 103.072 (11.68) |  |  |  | 197.181 (22.34) |  |  |  |  |  |  |  | 237.532 (26.92) |  |
| encode/rmqr-numeric | 0.307 (1.00) | 0.308 (1.00) | 0.310 (1.01) |  | 5.008 (16.34) | 1.587 (5.18) | 5.771 (18.83) | 5.757 (18.78) |  |  |  | 1.967 (6.42) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.264 (1.00) | 0.264 (1.00) | 0.285 (1.08) |  | 2.617 (9.93) |  |  |  |  |  |  | 3.064 (11.62) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.737 (1.00) | 8.738 (1.00) | 9.752 (1.12) |  | 113.517 (12.99) |  | 117.045 (13.40) | 117.060 (13.40) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.512 (1.00) | 0.514 (1.01) | 0.519 (1.01) |  | 10.334 (20.20) | 3.903 (7.63) | 11.312 (22.11) | 11.363 (22.21) |  |  |  | 5.001 (9.78) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.479 (1.00) | 0.480 (1.00) | 0.498 (1.04) |  | 6.298 (13.14) |  |  |  |  |  |  | 8.480 (17.68) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.484 (1.00) | 14.475 (1.00) | 16.774 (1.16) |  | 224.025 (15.47) |  | 229.570 (15.85) | 229.356 (15.84) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.481 (1.00) | 1.486 (1.00) | 1.539 (1.04) |  | 33.326 (22.50) | 13.643 (9.21) | 34.835 (23.52) | 34.882 (23.55) |  |  |  | 18.705 (12.63) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.313 (1.00) | 1.325 (1.01) | 1.326 (1.01) |  | 24.132 (18.38) |  |  |  |  |  |  | 35.594 (27.11) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.702 (1.00) | 40.206 (0.99) | 46.950 (1.15) |  | 485.112 (11.92) |  | 501.301 (12.32) | 499.558 (12.27) |  |  |  |  |  |  |  |  |  |  |  |  |  |
