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
| go-qr-default | go-qr 2.7.0 | go1.27.4 | default |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.703 | 1.701 to 1.713 | 0.7 % | 11468 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.703 | 1.702 to 1.710 | 0.5 % | 11462 |  |
| encode/qr-numeric | featherqr-aot-default | 1.784 | 1.779 to 1.792 | 0.7 % | 10951 |  |
| encode/qr-numeric | fast_qr-default | 30.592 | 30.589 to 30.686 | 0.3 % | 650 |  |
| encode/qr-numeric | zxingcpp-default | 40.761 | 40.738 to 41.036 | 0.7 % | 486 |  |
| encode/qr-numeric | zint-default | 18.952 | 18.822 to 19.148 | 1.7 % | 1032 |  |
| encode/qr-numeric | zxingcpp-net | 39.561 | 39.380 to 39.808 | 1.1 % | 500 |  |
| encode/qr-numeric | zxingcpp-net-own | 39.683 | 39.458 to 39.890 | 1.1 % | 497 |  |
| encode/qr-numeric | zxing-net | 55.215 | 54.663 to 56.660 | 3.6 % | 349 |  |
| encode/qr-numeric | qrcoder | 31.031 | 30.739 to 31.289 | 1.8 % | 629 |  |
| encode/qr-numeric | qrcodegenerator | 4.499 | 4.482 to 4.509 | 0.6 % | 4386 |  |
| encode/qr-numeric | codeglyphx | 71.181 | 70.318 to 73.445 | 4.4 % | 269 |  |
| encode/qr-numeric | zxing-java | 38.081 | 36.553 to 38.850 | 6.0 % | 2551 |  |
| encode/qr-numeric | libqrencode | 17.459 | 17.432 to 17.467 | 0.2 % | 1141 |  |
| encode/qr-numeric | qrcode-default | 149.753 | 149.625 to 150.161 | 0.4 % | 132 |  |
| encode/qr-numeric | gozxing-default | 72.905 | 72.817 to 73.715 | 1.2 % | 272 |  |
| encode/qr-numeric | go-qrcode-default | 92.869 | 92.255 to 95.911 | 3.9 % | 210 |  |
| encode/qr-numeric | go-qr-default | 12.556 | 12.511 to 12.635 | 1.0 % | 1580 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.456 | 0.452 to 0.457 | 1.0 % | 40499 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.453 | 0.450 to 0.455 | 1.0 % | 41297 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.472 | 0.470 to 0.474 | 0.9 % | 39067 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.607 | 22.602 to 22.636 | 0.2 % | 882 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.848 | 3.846 to 3.852 | 0.2 % | 5152 |  |
| decode-matrix/qr-numeric | zxing-net | 2.328 | 2.311 to 2.344 | 1.4 % | 8326 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.369 | 3.359 to 3.375 | 0.5 % | 5786 |  |
| decode-matrix/qr-numeric | zxing-java | 2.159 | 2.088 to 2.164 | 3.5 % | 45498 |  |
| decode-matrix/qr-numeric | quirc-default | 1.648 | 1.642 to 1.652 | 0.6 % | 11858 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.764 | 3.734 to 3.838 | 2.8 % | 5170 |  |
| decode-image/qr-numeric | featherqr-jit | 17.520 | 17.479 to 17.627 | 0.8 % | 1132 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.537 | 17.514 to 17.620 | 0.6 % | 1136 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.082 | 19.056 to 19.187 | 0.7 % | 1038 |  |
| decode-image/qr-numeric | rqrr-default | 2027.667 | 2026.875 to 2028.314 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 77.558 | 77.448 to 77.614 | 0.2 % | 256 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.144 | 80.873 to 81.412 | 0.7 % | 244 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.033 | 80.780 to 81.278 | 0.6 % | 245 |  |
| decode-image/qr-numeric | zxing-net | 176.652 | 175.655 to 178.460 | 1.6 % | 111 |  |
| decode-image/qr-numeric | codeglyphx | 340.311 | 340.147 to 341.498 | 0.4 % | 58 |  |
| decode-image/qr-numeric | boofcv | 411.689 | 405.029 to 417.171 | 2.9 % | 235 |  |
| decode-image/qr-numeric | zxing-java | 133.670 | 133.324 to 136.350 | 2.3 % | 747 |  |
| decode-image/qr-numeric | quirc-default | 475.541 | 475.492 to 475.655 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 699.137 | 698.439 to 699.503 | 0.2 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.165 | 170.986 to 171.220 | 0.1 % | 116 |  |
| decode-image/qr-numeric | go-qr-default | 69.770 | 69.764 to 69.809 | 0.1 % | 285 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.253 | 2.252 to 2.262 | 0.5 % | 8658 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.264 | 2.254 to 2.268 | 0.7 % | 8662 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.346 | 2.338 to 2.357 | 0.8 % | 8370 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.965 | 40.941 to 40.994 | 0.1 % | 486 |  |
| encode/qr-alphanumeric | zxingcpp-default | 66.948 | 66.673 to 67.252 | 0.9 % | 296 |  |
| encode/qr-alphanumeric | zint-default | 39.809 | 39.749 to 40.049 | 0.8 % | 497 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.388 | 68.877 to 69.553 | 1.0 % | 286 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 69.192 | 69.014 to 69.402 | 0.6 % | 287 |  |
| encode/qr-alphanumeric | zxing-net | 107.710 | 106.554 to 108.031 | 1.4 % | 183 |  |
| encode/qr-alphanumeric | qrcoder | 62.480 | 62.052 to 63.479 | 2.3 % | 309 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.685 | 5.672 to 5.707 | 0.6 % | 3475 |  |
| encode/qr-alphanumeric | codeglyphx | 110.967 | 109.713 to 111.705 | 1.8 % | 177 |  |
| encode/qr-alphanumeric | zxing-java | 78.178 | 76.906 to 79.226 | 3.0 % | 1257 |  |
| encode/qr-alphanumeric | libqrencode | 25.801 | 25.735 to 25.949 | 0.8 % | 767 |  |
| encode/qr-alphanumeric | qrcode-default | 231.730 | 231.389 to 232.598 | 0.5 % | 85 |  |
| encode/qr-alphanumeric | gozxing-default | 133.975 | 133.228 to 134.768 | 1.1 % | 147 |  |
| encode/qr-alphanumeric | go-qrcode-default | 169.691 | 166.851 to 170.323 | 2.0 % | 118 |  |
| encode/qr-alphanumeric | go-qr-default | 15.421 | 15.356 to 15.563 | 1.3 % | 1280 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.571 | 0.567 to 0.574 | 1.3 % | 32802 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.568 | 0.568 to 0.571 | 0.6 % | 32873 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.599 | 0.598 to 0.601 | 0.5 % | 31369 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 47.843 | 47.792 to 47.878 | 0.2 % | 417 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.565 | 5.557 to 5.603 | 0.8 % | 3556 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.040 | 4.015 to 4.065 | 1.2 % | 4825 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.991 | 4.985 to 4.995 | 0.2 % | 3942 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.048 | 4.019 to 4.070 | 1.3 % | 24371 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.655 | 3.641 to 3.694 | 1.4 % | 5378 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.107 | 6.103 to 6.204 | 1.6 % | 3223 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.228 | 22.209 to 22.273 | 0.3 % | 895 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.170 | 22.075 to 22.267 | 0.9 % | 892 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.536 | 24.520 to 24.563 | 0.2 % | 812 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2520.019 | 2519.789 to 2521.215 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 63.043 | 62.986 to 63.265 | 0.4 % | 315 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 67.146 | 66.803 to 67.647 | 1.3 % | 294 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.280 | 67.022 to 67.465 | 0.7 % | 294 |  |
| decode-image/qr-alphanumeric | zxing-net | 232.742 | 230.704 to 243.038 | 5.3 % | 81 |  |
| decode-image/qr-alphanumeric | codeglyphx | 446.940 | 446.452 to 447.462 | 0.2 % | 44 |  |
| decode-image/qr-alphanumeric | boofcv | 504.850 | 495.762 to 507.046 | 2.2 % | 196 |  |
| decode-image/qr-alphanumeric | zxing-java | 185.175 | 174.016 to 190.945 | 9.1 % | 530 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.294 | 590.269 to 590.449 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 917.283 | 917.111 to 921.483 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 225.897 | 225.801 to 225.939 | 0.1 % | 88 |  |
| decode-image/qr-alphanumeric | go-qr-default | 84.408 | 84.355 to 84.445 | 0.1 % | 236 |  |
| encode/qr-url | featherqr-jit | 2.820 | 2.817 to 2.826 | 0.3 % | 6991 |  |
| encode/qr-url | featherqr-jit-noavx | 2.822 | 2.820 to 2.826 | 0.2 % | 7000 |  |
| encode/qr-url | featherqr-aot-default | 2.879 | 2.876 to 2.884 | 0.3 % | 6857 |  |
| encode/qr-url | fast_qr-default | 53.438 | 53.330 to 53.455 | 0.2 % | 373 |  |
| encode/qr-url | zxingcpp-default | 100.639 | 100.532 to 100.715 | 0.2 % | 198 |  |
| encode/qr-url | zint-default | 65.445 | 65.340 to 65.856 | 0.8 % | 303 |  |
| encode/qr-url | zxingcpp-net | 103.579 | 103.558 to 103.961 | 0.4 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 103.919 | 103.540 to 104.169 | 0.6 % | 191 |  |
| encode/qr-url | zxing-net | 166.518 | 165.777 to 167.868 | 1.3 % | 117 |  |
| encode/qr-url | qrcoder | 107.587 | 103.226 to 109.328 | 5.7 % | 180 |  |
| encode/qr-url | qrcodegenerator | 5.943 | 5.926 to 5.961 | 0.6 % | 3328 |  |
| encode/qr-url | codeglyphx | 157.304 | 156.593 to 159.231 | 1.7 % | 122 |  |
| encode/qr-url | zxing-java | 121.970 | 119.810 to 122.768 | 2.4 % | 814 |  |
| encode/qr-url | libqrencode | 38.782 | 38.566 to 39.153 | 1.5 % | 509 |  |
| encode/qr-url | qrcode-default | 328.549 | 328.383 to 328.986 | 0.2 % | 60 |  |
| encode/qr-url | gozxing-default | 213.051 | 212.523 to 214.374 | 0.9 % | 93 |  |
| encode/qr-url | go-qrcode-default | 292.675 | 284.070 to 299.542 | 5.3 % | 67 |  |
| encode/qr-url | go-qr-default | 19.441 | 19.301 to 19.707 | 2.1 % | 1012 |  |
| decode-matrix/qr-url | featherqr-jit | 0.687 | 0.680 to 0.691 | 1.6 % | 27414 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.688 | 0.681 to 0.689 | 1.2 % | 27395 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.741 | 0.741 to 0.742 | 0.2 % | 25670 |  |
| decode-matrix/qr-url | rqrr-default | 104.915 | 104.894 to 105.028 | 0.1 % | 190 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.941 | 7.933 to 7.952 | 0.2 % | 2506 |  |
| decode-matrix/qr-url | zxing-net | 7.616 | 7.613 to 7.701 | 1.2 % | 2561 |  |
| decode-matrix/qr-url | codeglyphx | 9.000 | 8.991 to 9.020 | 0.3 % | 2196 |  |
| decode-matrix/qr-url | zxing-java | 8.189 | 8.183 to 8.191 | 0.1 % | 11907 |  |
| decode-matrix/qr-url | quirc-default | 6.144 | 6.119 to 6.153 | 0.6 % | 3236 |  |
| decode-matrix/qr-url | gozxing-default | 10.467 | 10.449 to 10.486 | 0.3 % | 1887 |  |
| decode-image/qr-url | featherqr-jit | 26.868 | 26.731 to 26.880 | 0.6 % | 744 |  |
| decode-image/qr-url | featherqr-jit-noavx | 26.874 | 26.621 to 26.962 | 1.3 % | 741 |  |
| decode-image/qr-url | featherqr-aot-default | 29.446 | 29.417 to 29.494 | 0.3 % | 677 |  |
| decode-image/qr-url | rqrr-default | 2868.244 | 2867.163 to 2868.841 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 76.842 | 76.723 to 76.988 | 0.3 % | 259 |  |
| decode-image/qr-url | zxingcpp-net | 80.906 | 80.527 to 81.504 | 1.2 % | 244 |  |
| decode-image/qr-url | zxingcpp-net-own | 80.766 | 80.674 to 81.365 | 0.9 % | 244 |  |
| decode-image/qr-url | zxing-net | 302.302 | 299.836 to 304.184 | 1.4 % | 65 |  |
| decode-image/qr-url | codeglyphx | 570.971 | 569.750 to 619.162 | 8.7 % | 32 |  |
| decode-image/qr-url | boofcv | 573.480 | 569.888 to 580.215 | 1.8 % | 175 |  |
| decode-image/qr-url | zxing-java | 224.205 | 220.629 to 227.546 | 3.1 % | 446 |  |
| decode-image/qr-url | quirc-default | 663.125 | 662.538 to 666.835 | 0.6 % | 29 |  |
| decode-image/qr-url | zbar | 1158.040 | 1155.534 to 1158.422 | 0.2 % | 17 |  |
| decode-image/qr-url | gozxing-default | 285.725 | 285.530 to 287.039 | 0.5 % | 69 |  |
| decode-image/qr-url | go-qr-default | 102.378 | 102.343 to 102.472 | 0.1 % | 194 |  |
| encode/qr-unicode | featherqr-jit | 3.166 | 3.156 to 3.171 | 0.5 % | 6233 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.161 | 3.160 to 3.164 | 0.1 % | 6230 |  |
| encode/qr-unicode | featherqr-aot-default | 3.316 | 3.311 to 3.318 | 0.2 % | 5963 |  |
| encode/qr-unicode | fast_qr-default | 67.924 | 67.868 to 68.046 | 0.3 % | 293 |  |
| encode/qr-unicode | zxingcpp-default | 142.619 | 142.270 to 142.701 | 0.3 % | 139 |  |
| encode/qr-unicode | zint-default | 97.279 | 96.785 to 97.461 | 0.7 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 236.139 | 232.627 to 240.058 | 3.1 % | 82 |  |
| encode/qr-unicode | qrcoder | 160.660 | 158.397 to 161.746 | 2.1 % | 121 |  |
| encode/qr-unicode | qrcodegenerator | 6.732 | 6.700 to 6.761 | 0.9 % | 2935 |  |
| encode/qr-unicode | codeglyphx | 221.222 | 219.236 to 225.038 | 2.6 % | 87 |  |
| encode/qr-unicode | zxing-java | 178.541 | 176.152 to 186.006 | 5.5 % | 534 |  |
| encode/qr-unicode | libqrencode | 56.145 | 55.821 to 56.540 | 1.3 % | 353 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 313.731 | 310.531 to 314.327 | 1.2 % | 63 |  |
| encode/qr-unicode | go-qrcode-default | 499.914 | 487.075 to 505.868 | 3.8 % | 40 |  |
| encode/qr-unicode | go-qr-default | 23.991 | 23.641 to 24.077 | 1.8 % | 831 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.924 | 0.920 to 0.932 | 1.3 % | 20753 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.924 | 0.920 to 0.926 | 0.7 % | 20778 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.988 | 0.987 to 0.990 | 0.2 % | 19477 |  |
| decode-matrix/qr-unicode | rqrr-default | 193.804 | 193.701 to 193.916 | 0.1 % | 103 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 11.032 | 11.019 to 11.057 | 0.3 % | 1803 |  |
| decode-matrix/qr-unicode | zxing-net | 13.113 | 13.084 to 13.325 | 1.8 % | 1484 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.835 | 12.680 to 12.861 | 1.4 % | 1548 |  |
| decode-matrix/qr-unicode | zxing-java | 14.388 | 14.275 to 14.444 | 1.2 % | 6783 |  |
| decode-matrix/qr-unicode | quirc-default | 9.150 | 9.123 to 9.164 | 0.5 % | 2173 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.738 | 16.718 to 16.874 | 0.9 % | 1182 |  |
| decode-image/qr-unicode | featherqr-jit | 29.724 | 29.665 to 29.843 | 0.6 % | 669 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 29.797 | 29.761 to 29.842 | 0.3 % | 670 |  |
| decode-image/qr-unicode | featherqr-aot-default | 32.710 | 32.696 to 32.747 | 0.2 % | 610 |  |
| decode-image/qr-unicode | rqrr-default | 3203.697 | 3202.725 to 3207.010 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 93.242 | 93.187 to 93.459 | 0.3 % | 213 |  |
| decode-image/qr-unicode | zxingcpp-net | 98.632 | 98.153 to 99.191 | 1.1 % | 200 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 98.744 | 98.411 to 100.347 | 2.0 % | 199 |  |
| decode-image/qr-unicode | zxing-net | 372.096 | 370.560 to 395.413 | 6.7 % | 50 |  |
| decode-image/qr-unicode | codeglyphx | 710.370 | 708.186 to 711.221 | 0.4 % | 27 |  |
| decode-image/qr-unicode | boofcv | 672.299 | 668.478 to 678.410 | 1.5 % | 146 |  |
| decode-image/qr-unicode | zxing-java | 274.006 | 267.110 to 277.596 | 3.8 % | 355 |  |
| decode-image/qr-unicode | quirc-default | 714.042 | 713.898 to 714.495 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1453.333 | 1450.619 to 1458.445 | 0.5 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 354.355 | 353.841 to 354.769 | 0.3 % | 56 |  |
| decode-image/qr-unicode | go-qr-default | 122.663 | 122.594 to 122.699 | 0.1 % | 162 |  |
| encode/qr-wifi | featherqr-jit | 2.725 | 2.714 to 2.727 | 0.5 % | 7206 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.721 | 2.719 to 2.728 | 0.3 % | 7258 |  |
| encode/qr-wifi | featherqr-aot-default | 2.776 | 2.772 to 2.789 | 0.6 % | 7087 |  |
| encode/qr-wifi | fast_qr-default | 53.193 | 53.105 to 53.212 | 0.2 % | 375 |  |
| encode/qr-wifi | zxingcpp-default | 100.675 | 100.523 to 101.190 | 0.7 % | 196 |  |
| encode/qr-wifi | zint-default | 67.031 | 66.666 to 67.365 | 1.0 % | 296 |  |
| encode/qr-wifi | zxingcpp-net | 104.180 | 103.972 to 104.516 | 0.5 % | 191 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.111 | 103.700 to 104.381 | 0.7 % | 190 |  |
| encode/qr-wifi | zxing-net | 168.100 | 165.675 to 170.067 | 2.6 % | 115 |  |
| encode/qr-wifi | qrcoder | 103.541 | 103.153 to 105.622 | 2.4 % | 185 |  |
| encode/qr-wifi | qrcodegenerator | 6.027 | 6.011 to 6.081 | 1.2 % | 3262 |  |
| encode/qr-wifi | codeglyphx | 158.285 | 157.420 to 161.073 | 2.3 % | 121 |  |
| encode/qr-wifi | zxing-java | 121.469 | 120.816 to 121.951 | 0.9 % | 816 |  |
| encode/qr-wifi | libqrencode | 38.380 | 38.203 to 38.754 | 1.4 % | 514 |  |
| encode/qr-wifi | qrcode-default | 328.540 | 328.175 to 328.765 | 0.2 % | 60 |  |
| encode/qr-wifi | gozxing-default | 214.831 | 213.651 to 215.757 | 1.0 % | 92 |  |
| encode/qr-wifi | go-qrcode-default | 297.574 | 283.713 to 298.862 | 5.1 % | 67 |  |
| encode/qr-wifi | go-qr-default | 18.932 | 18.877 to 19.089 | 1.1 % | 1045 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.698 | 0.695 to 0.702 | 0.9 % | 27190 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.698 | 0.696 to 0.701 | 0.8 % | 27205 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.756 | 0.754 to 0.767 | 1.7 % | 24859 |  |
| decode-matrix/qr-wifi | rqrr-default | 104.696 | 104.589 to 104.752 | 0.2 % | 190 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 8.019 | 8.013 to 8.079 | 0.8 % | 2467 |  |
| decode-matrix/qr-wifi | zxing-net | 7.790 | 7.783 to 7.840 | 0.7 % | 2513 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.974 | 7.970 to 7.981 | 0.1 % | 2482 |  |
| decode-matrix/qr-wifi | zxing-java | 8.357 | 8.339 to 8.369 | 0.4 % | 11651 |  |
| decode-matrix/qr-wifi | quirc-default | 6.057 | 6.034 to 6.094 | 1.0 % | 3281 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.580 | 10.545 to 10.587 | 0.4 % | 1885 |  |
| decode-image/qr-wifi | featherqr-jit | 25.054 | 25.016 to 25.161 | 0.6 % | 794 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.147 | 25.017 to 25.243 | 0.9 % | 790 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.487 | 27.418 to 27.552 | 0.5 % | 725 |  |
| decode-image/qr-wifi | rqrr-default | 2848.528 | 2848.190 to 2849.921 | 0.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 78.458 | 78.258 to 78.694 | 0.6 % | 254 |  |
| decode-image/qr-wifi | zxingcpp-net | 83.127 | 82.767 to 83.360 | 0.7 % | 239 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 82.840 | 82.726 to 83.325 | 0.7 % | 239 |  |
| decode-image/qr-wifi | zxing-net | 303.604 | 301.034 to 317.122 | 5.3 % | 63 |  |
| decode-image/qr-wifi | codeglyphx | 570.225 | 567.070 to 617.779 | 8.9 % | 32 |  |
| decode-image/qr-wifi | boofcv | 573.318 | 562.938 to 574.431 | 2.0 % | 175 |  |
| decode-image/qr-wifi | zxing-java | 228.274 | 218.720 to 230.477 | 5.2 % | 440 |  |
| decode-image/qr-wifi | quirc-default | 652.971 | 652.493 to 657.254 | 0.7 % | 30 |  |
| decode-image/qr-wifi | zbar | 1176.962 | 1171.117 to 1181.633 | 0.9 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 283.511 | 283.079 to 283.802 | 0.3 % | 70 |  |
| decode-image/qr-wifi | go-qr-default | 103.971 | 103.556 to 103.989 | 0.4 % | 191 |  |
| encode/microqr-numeric | featherqr-jit | 0.293 | 0.292 to 0.296 | 1.3 % | 61217 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.293 | 0.292 to 0.294 | 0.6 % | 60324 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.304 | 0.304 to 0.306 | 0.7 % | 59400 |  |
| encode/microqr-numeric | zxingcpp-default | 5.229 | 5.207 to 5.234 | 0.5 % | 3783 |  |
| encode/microqr-numeric | zint-default | 1.807 | 1.800 to 1.825 | 1.4 % | 10755 |  |
| encode/microqr-numeric | zxingcpp-net | 5.836 | 5.826 to 5.862 | 0.6 % | 3375 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.850 | 5.830 to 5.867 | 0.6 % | 3369 |  |
| encode/microqr-numeric | qrcoder | 5.028 | 5.002 to 5.077 | 1.5 % | 3886 |  |
| encode/microqr-numeric | codeglyphx | 3.603 | 3.579 to 3.629 | 1.4 % | 5594 |  |
| encode/microqr-numeric | libqrencode | 1.333 | 1.332 to 1.340 | 0.6 % | 14619 |  |
| encode/microqr-numeric | qrcode-default | 3.151 | 3.141 to 3.167 | 0.8 % | 6256 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.298 | 0.295 to 0.306 | 3.5 % | 60789 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.299 | 0.294 to 0.303 | 3.1 % | 60771 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.319 | 0.318 to 0.319 | 0.4 % | 57433 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.903 | 1.900 to 1.919 | 1.0 % | 10209 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.774 | 1.758 to 1.783 | 1.4 % | 10979 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.495 | 6.473 to 6.510 | 0.6 % | 3042 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.499 | 6.497 to 6.505 | 0.1 % | 3048 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.249 | 7.239 to 7.297 | 0.8 % | 2727 |  |
| decode-image/microqr-numeric | zxingcpp-default | 92.175 | 92.010 to 92.252 | 0.3 % | 216 |  |
| decode-image/microqr-numeric | zxingcpp-net | 94.728 | 94.371 to 94.879 | 0.5 % | 210 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 94.407 | 94.297 to 94.629 | 0.4 % | 210 |  |
| decode-image/microqr-numeric | codeglyphx | 118.694 | 118.019 to 119.603 | 1.3 % | 166 |  |
| decode-image/microqr-numeric | boofcv | 179.553 | 178.875 to 181.199 | 1.3 % | 534 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.369 | 0.368 to 0.371 | 0.8 % | 49671 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.370 | 0.369 to 0.371 | 0.5 % | 49450 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.378 | 0.377 to 0.380 | 0.8 % | 48318 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.084 | 6.070 to 6.090 | 0.3 % | 3250 |  |
| encode/microqr-alphanumeric | zint-default | 2.174 | 2.166 to 2.185 | 0.9 % | 9025 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.806 | 6.728 to 6.834 | 1.6 % | 2881 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.761 | 6.759 to 6.913 | 2.3 % | 2879 |  |
| encode/microqr-alphanumeric | qrcoder | 6.987 | 6.949 to 7.074 | 1.8 % | 2808 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.843 | 4.784 to 4.889 | 2.2 % | 4034 |  |
| encode/microqr-alphanumeric | libqrencode | 1.810 | 1.808 to 1.819 | 0.6 % | 10822 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.378 | 0.377 to 0.380 | 0.8 % | 48247 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.379 | 0.376 to 0.380 | 1.0 % | 48338 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.419 | 0.419 to 0.420 | 0.3 % | 44394 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.903 | 2.899 to 2.908 | 0.3 % | 6795 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.326 | 2.321 to 2.336 | 0.6 % | 8422 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.395 | 8.370 to 8.430 | 0.7 % | 2363 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.390 | 8.352 to 8.417 | 0.8 % | 2361 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.319 | 9.296 to 9.325 | 0.3 % | 2138 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 100.172 | 99.886 to 100.505 | 0.6 % | 199 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.975 | 102.692 to 103.368 | 0.7 % | 192 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 103.097 | 102.885 to 103.545 | 0.6 % | 192 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.950 | 155.932 to 157.893 | 1.2 % | 125 |  |
| decode-image/microqr-alphanumeric | boofcv | 229.293 | 228.110 to 231.516 | 1.5 % | 423 |  |
| encode/microqr-byte | featherqr-jit | 0.397 | 0.396 to 0.401 | 1.1 % | 46019 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.398 | 0.398 to 0.400 | 0.5 % | 46383 |  |
| encode/microqr-byte | featherqr-aot-default | 0.412 | 0.408 to 0.415 | 1.6 % | 44653 |  |
| encode/microqr-byte | zxingcpp-default | 6.391 | 6.383 to 6.411 | 0.4 % | 3096 |  |
| encode/microqr-byte | zint-default | 2.323 | 2.319 to 2.339 | 0.9 % | 8445 |  |
| encode/microqr-byte | zxingcpp-net | 7.145 | 7.118 to 7.160 | 0.6 % | 2757 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.158 | 7.148 to 7.278 | 1.8 % | 2715 |  |
| encode/microqr-byte | qrcoder | 8.754 | 8.683 to 8.796 | 1.3 % | 2260 |  |
| encode/microqr-byte | codeglyphx | 6.389 | 6.370 to 6.421 | 0.8 % | 3061 |  |
| encode/microqr-byte | libqrencode | 2.392 | 2.388 to 2.393 | 0.2 % | 8228 |  |
| encode/microqr-byte | qrcode-default | 5.150 | 5.142 to 5.159 | 0.3 % | 3847 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.472 | 0.471 to 0.474 | 0.6 % | 40487 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.476 | 0.468 to 0.482 | 3.0 % | 40399 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.504 | 0.503 to 0.505 | 0.5 % | 37173 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.142 | 3.140 to 3.157 | 0.5 % | 6266 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.341 | 3.322 to 3.373 | 1.5 % | 5854 |  |
| decode-image/microqr-byte | featherqr-jit | 8.292 | 8.281 to 8.298 | 0.2 % | 2395 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.287 | 8.266 to 8.309 | 0.5 % | 2393 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.278 | 9.270 to 9.284 | 0.1 % | 2144 |  |
| decode-image/microqr-byte | zxingcpp-default | 100.803 | 100.643 to 100.844 | 0.2 % | 197 |  |
| decode-image/microqr-byte | zxingcpp-net | 103.093 | 102.798 to 103.309 | 0.5 % | 193 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 103.220 | 103.016 to 103.358 | 0.3 % | 192 |  |
| decode-image/microqr-byte | codeglyphx | 198.998 | 197.482 to 199.215 | 0.9 % | 99 |  |
| decode-image/microqr-byte | boofcv | 239.269 | 234.402 to 246.040 | 4.9 % | 411 |  |
| encode/rmqr-numeric | featherqr-jit | 0.310 | 0.306 to 0.310 | 1.2 % | 58091 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.309 | 0.306 to 0.311 | 1.5 % | 58091 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.313 | 0.305 to 0.316 | 3.4 % | 57139 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.066 | 5.062 to 5.098 | 0.7 % | 3884 |  |
| encode/rmqr-numeric | zint-default | 1.628 | 1.619 to 1.635 | 1.0 % | 11989 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.785 | 5.705 to 5.792 | 1.5 % | 3419 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.738 | 5.722 to 5.790 | 1.2 % | 3421 |  |
| encode/rmqr-numeric | codeglyphx | 1.970 | 1.967 to 1.974 | 0.3 % | 9934 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.265 | 0.264 to 0.266 | 0.5 % | 64980 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.264 to 0.266 | 0.5 % | 65313 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.286 | 0.286 to 0.286 | 0.3 % | 62916 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.610 | 2.605 to 2.611 | 0.2 % | 7555 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.071 | 3.054 to 3.079 | 0.8 % | 6396 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.342 | 8.331 to 8.365 | 0.4 % | 2370 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.322 | 8.303 to 8.341 | 0.5 % | 2384 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.348 | 9.326 to 9.361 | 0.4 % | 2128 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 114.048 | 113.820 to 114.301 | 0.4 % | 174 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 116.931 | 116.622 to 117.083 | 0.4 % | 170 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 117.060 | 116.536 to 117.296 | 0.6 % | 169 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.512 | 0.510 to 0.516 | 1.2 % | 36354 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.513 | 0.509 to 0.516 | 1.3 % | 36090 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.513 | 0.512 to 0.515 | 0.5 % | 36462 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.339 | 10.336 to 10.397 | 0.6 % | 1915 |  |
| encode/rmqr-alphanumeric | zint-default | 3.998 | 3.989 to 4.014 | 0.6 % | 4947 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.348 | 11.265 to 11.372 | 0.9 % | 1747 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 11.320 | 11.315 to 11.338 | 0.2 % | 1752 |  |
| encode/rmqr-alphanumeric | codeglyphx | 4.984 | 4.978 to 4.997 | 0.4 % | 3961 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.480 | 0.478 to 0.480 | 0.5 % | 37992 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.479 | 0.478 to 0.480 | 0.4 % | 38186 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.495 | 0.495 to 0.496 | 0.2 % | 37780 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.269 | 6.256 to 6.272 | 0.2 % | 3170 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.491 | 8.479 to 8.509 | 0.4 % | 2337 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.257 | 14.080 to 14.389 | 2.2 % | 1381 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.186 | 14.061 to 14.235 | 1.2 % | 1400 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.493 | 16.490 to 16.532 | 0.3 % | 1205 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 225.573 | 225.273 to 225.749 | 0.2 % | 88 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 229.542 | 229.000 to 230.010 | 0.4 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 230.014 | 229.489 to 230.714 | 0.5 % | 85 |  |
| encode/rmqr-byte | featherqr-jit | 1.485 | 1.484 to 1.501 | 1.1 % | 13075 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.485 | 1.476 to 1.488 | 0.8 % | 13098 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.538 | 1.527 to 1.550 | 1.5 % | 12612 |  |
| encode/rmqr-byte | zxingcpp-default | 32.870 | 32.792 to 33.499 | 2.1 % | 595 |  |
| encode/rmqr-byte | zint-default | 13.825 | 13.712 to 13.977 | 1.9 % | 1428 |  |
| encode/rmqr-byte | zxingcpp-net | 35.037 | 34.853 to 35.105 | 0.7 % | 565 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.942 | 34.835 to 35.029 | 0.6 % | 564 |  |
| encode/rmqr-byte | codeglyphx | 18.751 | 18.687 to 18.987 | 1.6 % | 1047 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.325 | 1.312 to 1.334 | 1.7 % | 14552 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.326 | 1.311 to 1.327 | 1.2 % | 14562 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.326 | 1.324 to 1.330 | 0.4 % | 14672 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.797 | 23.783 to 23.829 | 0.2 % | 837 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.594 | 35.517 to 35.642 | 0.4 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.439 | 40.190 to 40.710 | 1.3 % | 493 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 40.116 | 40.085 to 40.319 | 0.6 % | 489 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 46.834 | 46.746 to 46.949 | 0.4 % | 425 |  |
| decode-image/rmqr-byte | zxingcpp-default | 486.578 | 484.160 to 488.622 | 0.9 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 501.723 | 499.495 to 503.493 | 0.8 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 500.062 | 498.655 to 504.758 | 1.2 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.703 (1.00) | 1.703 (1.00) | 1.784 (1.05) | 30.592 (17.96) | 40.761 (23.93) | 18.952 (11.13) | 39.561 (23.22) | 39.683 (23.30) | 55.215 (32.41) | 31.031 (18.22) | 4.499 (2.64) | 71.181 (41.79) | 38.081 (22.36) | 17.459 (10.25) | 149.753 (87.91) | 72.905 (42.80) | 92.869 (54.52) | 12.556 (7.37) |  |  |  |  |
| decode-matrix/qr-numeric | 0.456 (1.00) | 0.453 (1.00) | 0.472 (1.04) |  | 3.848 (8.44) |  |  |  | 2.328 (5.11) |  |  | 3.369 (7.39) | 2.159 (4.74) |  |  | 3.764 (8.26) |  |  | 22.607 (49.61) | 1.648 (3.62) |  |  |
| decode-image/qr-numeric | 17.520 (1.00) | 17.537 (1.00) | 19.082 (1.09) |  | 77.558 (4.43) |  | 81.144 (4.63) | 81.033 (4.63) | 176.652 (10.08) |  |  | 340.311 (19.42) | 133.670 (7.63) |  |  | 171.165 (9.77) |  | 69.770 (3.98) | 2027.667 (115.74) | 475.541 (27.14) | 411.689 (23.50) | 699.137 (39.91) |
| encode/qr-alphanumeric | 2.253 (1.00) | 2.264 (1.01) | 2.346 (1.04) | 40.965 (18.18) | 66.948 (29.72) | 39.809 (17.67) | 69.388 (30.80) | 69.192 (30.71) | 107.710 (47.81) | 62.480 (27.73) | 5.685 (2.52) | 110.967 (49.25) | 78.178 (34.70) | 25.801 (11.45) | 231.730 (102.85) | 133.975 (59.46) | 169.691 (75.32) | 15.421 (6.84) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.571 (1.00) | 0.568 (1.00) | 0.599 (1.05) |  | 5.565 (9.75) |  |  |  | 4.040 (7.08) |  |  | 4.991 (8.75) | 4.048 (7.10) |  |  | 6.107 (10.70) |  |  | 47.843 (83.85) | 3.655 (6.41) |  |  |
| decode-image/qr-alphanumeric | 22.228 (1.00) | 22.170 (1.00) | 24.536 (1.10) |  | 63.043 (2.84) |  | 67.146 (3.02) | 67.280 (3.03) | 232.742 (10.47) |  |  | 446.940 (20.11) | 185.175 (8.33) |  |  | 225.897 (10.16) |  | 84.408 (3.80) | 2520.019 (113.37) | 590.294 (26.56) | 504.850 (22.71) | 917.283 (41.27) |
| encode/qr-url | 2.820 (1.00) | 2.822 (1.00) | 2.879 (1.02) | 53.438 (18.95) | 100.639 (35.69) | 65.445 (23.21) | 103.579 (36.73) | 103.919 (36.85) | 166.518 (59.05) | 107.587 (38.15) | 5.943 (2.11) | 157.304 (55.78) | 121.970 (43.25) | 38.782 (13.75) | 328.549 (116.50) | 213.051 (75.55) | 292.675 (103.78) | 19.441 (6.89) |  |  |  |  |
| decode-matrix/qr-url | 0.687 (1.00) | 0.688 (1.00) | 0.741 (1.08) |  | 7.941 (11.55) |  |  |  | 7.616 (11.08) |  |  | 9.000 (13.09) | 8.189 (11.91) |  |  | 10.467 (15.23) |  |  | 104.915 (152.63) | 6.144 (8.94) |  |  |
| decode-image/qr-url | 26.868 (1.00) | 26.874 (1.00) | 29.446 (1.10) |  | 76.842 (2.86) |  | 80.906 (3.01) | 80.766 (3.01) | 302.302 (11.25) |  |  | 570.971 (21.25) | 224.205 (8.34) |  |  | 285.725 (10.63) |  | 102.378 (3.81) | 2868.244 (106.75) | 663.125 (24.68) | 573.480 (21.34) | 1158.040 (43.10) |
| encode/qr-unicode | 3.166 (1.00) | 3.161 (1.00) | 3.316 (1.05) | 67.924 (21.46) | 142.619 (45.05) | 97.279 (30.73) | rejected | rejected | 236.139 (74.59) | 160.660 (50.75) | 6.732 (2.13) | 221.222 (69.88) | 178.541 (56.40) | 56.145 (17.74) | rejected | 313.731 (99.10) | 499.914 (157.92) | 23.991 (7.58) |  |  |  |  |
| decode-matrix/qr-unicode | 0.924 (1.00) | 0.924 (1.00) | 0.988 (1.07) |  | 11.032 (11.94) |  |  |  | 13.113 (14.20) |  |  | 12.835 (13.89) | 14.388 (15.58) |  |  | 16.738 (18.12) |  |  | 193.804 (209.80) | 9.150 (9.90) |  |  |
| decode-image/qr-unicode | 29.724 (1.00) | 29.797 (1.00) | 32.710 (1.10) |  | 93.242 (3.14) |  | 98.632 (3.32) | 98.744 (3.32) | 372.096 (12.52) |  |  | 710.370 (23.90) | 274.006 (9.22) |  |  | 354.355 (11.92) |  | 122.663 (4.13) | 3203.697 (107.78) | 714.042 (24.02) | 672.299 (22.62) | 1453.333 (48.89) |
| encode/qr-wifi | 2.725 (1.00) | 2.721 (1.00) | 2.776 (1.02) | 53.193 (19.52) | 100.675 (36.94) | 67.031 (24.60) | 104.180 (38.23) | 104.111 (38.20) | 168.100 (61.68) | 103.541 (37.99) | 6.027 (2.21) | 158.285 (58.08) | 121.469 (44.57) | 38.380 (14.08) | 328.540 (120.55) | 214.831 (78.83) | 297.574 (109.19) | 18.932 (6.95) |  |  |  |  |
| decode-matrix/qr-wifi | 0.698 (1.00) | 0.698 (1.00) | 0.756 (1.08) |  | 8.019 (11.48) |  |  |  | 7.790 (11.15) |  |  | 7.974 (11.42) | 8.357 (11.97) |  |  | 10.580 (15.15) |  |  | 104.696 (149.91) | 6.057 (8.67) |  |  |
| decode-image/qr-wifi | 25.054 (1.00) | 25.147 (1.00) | 27.487 (1.10) |  | 78.458 (3.13) |  | 83.127 (3.32) | 82.840 (3.31) | 303.604 (12.12) |  |  | 570.225 (22.76) | 228.274 (9.11) |  |  | 283.511 (11.32) |  | 103.971 (4.15) | 2848.528 (113.70) | 652.971 (26.06) | 573.318 (22.88) | 1176.962 (46.98) |
| encode/microqr-numeric | 0.293 (1.00) | 0.293 (1.00) | 0.304 (1.04) |  | 5.229 (17.86) | 1.807 (6.17) | 5.836 (19.93) | 5.850 (19.97) |  | 5.028 (17.17) |  | 3.603 (12.30) |  | 1.333 (4.55) | 3.151 (10.76) |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.298 (1.00) | 0.299 (1.00) | 0.319 (1.07) |  | 1.903 (6.39) |  |  |  |  |  |  | 1.774 (5.96) |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.495 (1.00) | 6.499 (1.00) | 7.249 (1.12) |  | 92.175 (14.19) |  | 94.728 (14.58) | 94.407 (14.54) |  |  |  | 118.694 (18.27) |  |  |  |  |  |  |  |  | 179.553 (27.65) |  |
| encode/microqr-alphanumeric | 0.369 (1.00) | 0.370 (1.00) | 0.378 (1.02) |  | 6.084 (16.48) | 2.174 (5.89) | 6.806 (18.44) | 6.761 (18.32) |  | 6.987 (18.93) |  | 4.843 (13.12) |  | 1.810 (4.90) | rejected |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.378 (1.00) | 0.379 (1.00) | 0.419 (1.11) |  | 2.903 (7.69) |  |  |  |  |  |  | 2.326 (6.16) |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.395 (1.00) | 8.390 (1.00) | 9.319 (1.11) |  | 100.172 (11.93) |  | 102.975 (12.27) | 103.097 (12.28) |  |  |  | 156.950 (18.70) |  |  |  |  |  |  |  |  | 229.293 (27.31) |  |
| encode/microqr-byte | 0.397 (1.00) | 0.398 (1.00) | 0.412 (1.04) |  | 6.391 (16.08) | 2.323 (5.85) | 7.145 (17.98) | 7.158 (18.01) |  | 8.754 (22.03) |  | 6.389 (16.08) |  | 2.392 (6.02) | 5.150 (12.96) |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.472 (1.00) | 0.476 (1.01) | 0.504 (1.07) |  | 3.142 (6.66) |  |  |  |  |  |  | 3.341 (7.08) |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.292 (1.00) | 8.287 (1.00) | 9.278 (1.12) |  | 100.803 (12.16) |  | 103.093 (12.43) | 103.220 (12.45) |  |  |  | 198.998 (24.00) |  |  |  |  |  |  |  |  | 239.269 (28.85) |  |
| encode/rmqr-numeric | 0.310 (1.00) | 0.309 (1.00) | 0.313 (1.01) |  | 5.066 (16.36) | 1.628 (5.26) | 5.785 (18.68) | 5.738 (18.53) |  |  |  | 1.970 (6.36) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.265 (1.00) | 0.264 (1.00) | 0.286 (1.08) |  | 2.610 (9.85) |  |  |  |  |  |  | 3.071 (11.60) |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.342 (1.00) | 8.322 (1.00) | 9.348 (1.12) |  | 114.048 (13.67) |  | 116.931 (14.02) | 117.060 (14.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.512 (1.00) | 0.513 (1.00) | 0.513 (1.00) |  | 10.339 (20.18) | 3.998 (7.81) | 11.348 (22.15) | 11.320 (22.10) |  |  |  | 4.984 (9.73) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.480 (1.00) | 0.479 (1.00) | 0.495 (1.03) |  | 6.269 (13.07) |  |  |  |  |  |  | 8.491 (17.70) |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.257 (1.00) | 14.186 (1.00) | 16.493 (1.16) |  | 225.573 (15.82) |  | 229.542 (16.10) | 230.014 (16.13) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.485 (1.00) | 1.485 (1.00) | 1.538 (1.04) |  | 32.870 (22.14) | 13.825 (9.31) | 35.037 (23.59) | 34.942 (23.53) |  |  |  | 18.751 (12.63) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.325 (1.00) | 1.326 (1.00) | 1.326 (1.00) |  | 23.797 (17.95) |  |  |  |  |  |  | 35.594 (26.86) |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.439 (1.00) | 40.116 (0.99) | 46.834 (1.16) |  | 486.578 (12.03) |  | 501.723 (12.41) | 500.062 (12.37) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
