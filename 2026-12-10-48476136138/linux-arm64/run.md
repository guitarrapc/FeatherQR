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
| encode/qr-numeric | featherqr-jit | 1.704 | 1.702 to 1.705 | 0.2 % | 11461 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.704 | 1.703 to 1.711 | 0.5 % | 11439 |  |
| encode/qr-numeric | featherqr-aot-default | 1.787 | 1.784 to 1.789 | 0.3 % | 10973 |  |
| encode/qr-numeric | fast_qr-default | 30.639 | 30.546 to 30.759 | 0.7 % | 649 |  |
| encode/qr-numeric | zxingcpp-default | 40.804 | 40.570 to 40.885 | 0.8 % | 487 |  |
| encode/qr-numeric | zint-default | 18.982 | 18.796 to 19.315 | 2.7 % | 1028 |  |
| encode/qr-numeric | zxingcpp-net | 39.628 | 39.389 to 40.033 | 1.6 % | 497 |  |
| encode/qr-numeric | zxingcpp-net-own | 39.476 | 39.390 to 39.780 | 1.0 % | 497 |  |
| encode/qr-numeric | zxing-net | 54.897 | 54.176 to 56.379 | 4.0 % | 351 |  |
| encode/qr-numeric | qrcoder | 31.071 | 30.687 to 31.922 | 4.0 % | 615 |  |
| encode/qr-numeric | qrcodegenerator | 4.498 | 4.488 to 4.515 | 0.6 % | 4380 |  |
| encode/qr-numeric | codeglyphx | 71.392 | 69.925 to 72.605 | 3.8 % | 275 |  |
| encode/qr-numeric | zxing-java | 37.069 | 35.975 to 37.986 | 5.4 % | 2622 |  |
| encode/qr-numeric | libqrencode | 17.453 | 17.421 to 17.459 | 0.2 % | 1142 |  |
| encode/qr-numeric | qrcode-default | 150.194 | 149.643 to 150.344 | 0.5 % | 132 |  |
| encode/qr-numeric | gozxing-default | 73.373 | 72.676 to 74.796 | 2.9 % | 268 |  |
| encode/qr-numeric | go-qrcode-default | 91.112 | 90.887 to 97.159 | 6.9 % | 207 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.453 | 0.452 to 0.456 | 1.0 % | 40523 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.453 | 0.451 to 0.456 | 1.3 % | 40565 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.474 | 0.474 to 0.477 | 0.6 % | 39165 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.585 | 22.572 to 22.614 | 0.2 % | 883 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.852 | 3.846 to 3.897 | 1.3 % | 5148 |  |
| decode-matrix/qr-numeric | zxing-net | 2.324 | 2.304 to 2.366 | 2.7 % | 8250 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.371 | 3.366 to 3.379 | 0.4 % | 5770 |  |
| decode-matrix/qr-numeric | zxing-java | 2.159 | 2.084 to 2.167 | 3.8 % | 45443 |  |
| decode-matrix/qr-numeric | quirc-default | 1.655 | 1.649 to 1.666 | 1.0 % | 11814 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.752 | 3.750 to 3.866 | 3.1 % | 5088 |  |
| decode-image/qr-numeric | featherqr-jit | 17.842 | 17.768 to 17.982 | 1.2 % | 1114 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.944 | 17.894 to 18.002 | 0.6 % | 1112 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.346 | 19.306 to 19.457 | 0.8 % | 1026 |  |
| decode-image/qr-numeric | rqrr-default | 2027.493 | 2027.084 to 2027.643 | 0.0 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 77.580 | 77.456 to 77.606 | 0.2 % | 257 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.117 | 81.107 to 81.279 | 0.2 % | 245 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.249 | 81.040 to 81.292 | 0.3 % | 245 |  |
| decode-image/qr-numeric | zxing-net | 176.979 | 174.656 to 185.238 | 6.0 % | 107 |  |
| decode-image/qr-numeric | codeglyphx | 341.373 | 340.356 to 341.787 | 0.4 % | 58 |  |
| decode-image/qr-numeric | boofcv | 416.440 | 408.027 to 419.797 | 2.8 % | 232 |  |
| decode-image/qr-numeric | zxing-java | 133.790 | 130.070 to 135.236 | 3.9 % | 748 |  |
| decode-image/qr-numeric | quirc-default | 475.605 | 475.477 to 477.138 | 0.3 % | 41 |  |
| decode-image/qr-numeric | zbar | 698.370 | 697.210 to 703.597 | 0.9 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.363 | 171.136 to 171.792 | 0.4 % | 116 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.263 | 2.253 to 2.268 | 0.6 % | 8662 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.258 | 2.251 to 2.270 | 0.8 % | 8657 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.342 | 2.340 to 2.349 | 0.4 % | 8386 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.965 | 40.760 to 40.989 | 0.6 % | 487 |  |
| encode/qr-alphanumeric | zxingcpp-default | 67.221 | 66.762 to 67.347 | 0.9 % | 295 |  |
| encode/qr-alphanumeric | zint-default | 39.876 | 39.284 to 40.170 | 2.2 % | 495 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.381 | 68.997 to 69.534 | 0.8 % | 287 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 69.156 | 68.918 to 69.455 | 0.8 % | 287 |  |
| encode/qr-alphanumeric | zxing-net | 107.482 | 107.119 to 108.946 | 1.7 % | 181 |  |
| encode/qr-alphanumeric | qrcoder | 63.630 | 62.450 to 64.113 | 2.6 % | 310 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.694 | 5.676 to 5.731 | 1.0 % | 3460 |  |
| encode/qr-alphanumeric | codeglyphx | 110.755 | 110.041 to 111.063 | 0.9 % | 177 |  |
| encode/qr-alphanumeric | zxing-java | 77.581 | 77.069 to 78.669 | 2.1 % | 1259 |  |
| encode/qr-alphanumeric | libqrencode | 25.664 | 25.575 to 26.041 | 1.8 % | 765 |  |
| encode/qr-alphanumeric | qrcode-default | 231.733 | 231.639 to 232.208 | 0.2 % | 85 |  |
| encode/qr-alphanumeric | gozxing-default | 135.245 | 134.898 to 136.404 | 1.1 % | 147 |  |
| encode/qr-alphanumeric | go-qrcode-default | 162.615 | 161.352 to 165.836 | 2.8 % | 119 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.569 | 0.568 to 0.572 | 0.8 % | 32880 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.569 | 0.566 to 0.571 | 0.9 % | 32822 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.600 | 0.600 to 0.603 | 0.6 % | 31312 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 47.839 | 47.820 to 47.874 | 0.1 % | 417 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.564 | 5.551 to 5.569 | 0.3 % | 3572 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.032 | 4.027 to 4.047 | 0.5 % | 4849 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.999 | 4.980 to 5.009 | 0.6 % | 3932 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.079 | 4.026 to 4.089 | 1.5 % | 24268 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.659 | 3.627 to 3.663 | 1.0 % | 5401 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.117 | 6.097 to 6.194 | 1.6 % | 3198 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.586 | 22.456 to 22.891 | 1.9 % | 871 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.519 | 22.457 to 22.565 | 0.5 % | 883 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.776 | 24.765 to 24.844 | 0.3 % | 803 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2520.327 | 2519.062 to 2520.668 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 63.100 | 62.990 to 63.131 | 0.2 % | 316 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 67.179 | 66.842 to 67.187 | 0.5 % | 296 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.218 | 66.894 to 67.523 | 0.9 % | 295 |  |
| decode-image/qr-alphanumeric | zxing-net | 230.642 | 229.085 to 231.667 | 1.1 % | 85 |  |
| decode-image/qr-alphanumeric | codeglyphx | 447.438 | 446.040 to 449.945 | 0.9 % | 44 |  |
| decode-image/qr-alphanumeric | boofcv | 499.163 | 491.655 to 522.625 | 6.2 % | 193 |  |
| decode-image/qr-alphanumeric | zxing-java | 177.687 | 172.256 to 181.936 | 5.4 % | 559 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.207 | 590.163 to 590.392 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 920.562 | 916.735 to 921.525 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 226.006 | 225.539 to 226.612 | 0.5 % | 88 |  |
| encode/qr-url | featherqr-jit | 2.823 | 2.818 to 2.831 | 0.4 % | 6930 |  |
| encode/qr-url | featherqr-jit-noavx | 2.821 | 2.817 to 2.828 | 0.4 % | 6999 |  |
| encode/qr-url | featherqr-aot-default | 2.877 | 2.871 to 2.879 | 0.3 % | 6862 |  |
| encode/qr-url | fast_qr-default | 53.414 | 53.203 to 53.467 | 0.5 % | 373 |  |
| encode/qr-url | zxingcpp-default | 100.723 | 100.376 to 101.055 | 0.7 % | 197 |  |
| encode/qr-url | zint-default | 65.599 | 65.484 to 66.000 | 0.8 % | 302 |  |
| encode/qr-url | zxingcpp-net | 103.820 | 103.371 to 114.468 | 10.7 % | 174 |  |
| encode/qr-url | zxingcpp-net-own | 103.587 | 103.445 to 103.855 | 0.4 % | 192 |  |
| encode/qr-url | zxing-net | 166.664 | 165.032 to 168.808 | 2.3 % | 116 |  |
| encode/qr-url | qrcoder | 104.421 | 102.954 to 105.224 | 2.2 % | 186 |  |
| encode/qr-url | qrcodegenerator | 5.931 | 5.924 to 5.945 | 0.4 % | 3334 |  |
| encode/qr-url | codeglyphx | 157.089 | 156.293 to 158.133 | 1.2 % | 123 |  |
| encode/qr-url | zxing-java | 122.552 | 121.590 to 122.748 | 0.9 % | 811 |  |
| encode/qr-url | libqrencode | 38.469 | 38.364 to 38.948 | 1.5 % | 510 |  |
| encode/qr-url | qrcode-default | 328.212 | 327.873 to 329.462 | 0.5 % | 60 |  |
| encode/qr-url | gozxing-default | 215.568 | 214.385 to 218.114 | 1.7 % | 92 |  |
| encode/qr-url | go-qrcode-default | 284.967 | 278.202 to 293.830 | 5.5 % | 65 |  |
| decode-matrix/qr-url | featherqr-jit | 0.683 | 0.680 to 0.687 | 1.1 % | 27558 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.689 | 0.681 to 0.692 | 1.7 % | 27251 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.739 | 0.738 to 0.740 | 0.2 % | 25714 |  |
| decode-matrix/qr-url | rqrr-default | 105.001 | 104.902 to 105.028 | 0.1 % | 190 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.937 | 7.935 to 7.947 | 0.2 % | 2506 |  |
| decode-matrix/qr-url | zxing-net | 7.615 | 7.602 to 7.632 | 0.4 % | 2584 |  |
| decode-matrix/qr-url | codeglyphx | 9.003 | 8.993 to 9.016 | 0.3 % | 2204 |  |
| decode-matrix/qr-url | zxing-java | 8.191 | 8.123 to 8.204 | 1.0 % | 11883 |  |
| decode-matrix/qr-url | quirc-default | 6.131 | 6.116 to 6.137 | 0.3 % | 3242 |  |
| decode-matrix/qr-url | gozxing-default | 10.489 | 10.462 to 10.495 | 0.3 % | 1896 |  |
| decode-image/qr-url | featherqr-jit | 27.040 | 26.978 to 27.093 | 0.4 % | 735 |  |
| decode-image/qr-url | featherqr-jit-noavx | 26.990 | 26.966 to 27.090 | 0.5 % | 734 |  |
| decode-image/qr-url | featherqr-aot-default | 29.723 | 29.698 to 29.802 | 0.3 % | 670 |  |
| decode-image/qr-url | rqrr-default | 2868.012 | 2866.662 to 2868.655 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 76.779 | 76.736 to 77.089 | 0.5 % | 259 |  |
| decode-image/qr-url | zxingcpp-net | 80.778 | 80.578 to 81.321 | 0.9 % | 245 |  |
| decode-image/qr-url | zxingcpp-net-own | 80.920 | 80.599 to 81.176 | 0.7 % | 245 |  |
| decode-image/qr-url | zxing-net | 306.972 | 302.626 to 312.439 | 3.2 % | 64 |  |
| decode-image/qr-url | codeglyphx | 572.594 | 570.724 to 622.090 | 9.0 % | 32 |  |
| decode-image/qr-url | boofcv | 579.200 | 566.212 to 584.491 | 3.2 % | 171 |  |
| decode-image/qr-url | zxing-java | 221.225 | 220.908 to 233.435 | 5.7 % | 436 |  |
| decode-image/qr-url | quirc-default | 662.607 | 662.401 to 663.889 | 0.2 % | 30 |  |
| decode-image/qr-url | zbar | 1158.903 | 1158.550 to 1162.769 | 0.4 % | 17 |  |
| decode-image/qr-url | gozxing-default | 285.967 | 285.643 to 286.704 | 0.4 % | 69 |  |
| encode/qr-unicode | featherqr-jit | 3.159 | 3.156 to 3.165 | 0.3 % | 6237 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.166 | 3.158 to 3.171 | 0.4 % | 6225 |  |
| encode/qr-unicode | featherqr-aot-default | 3.313 | 3.307 to 3.320 | 0.4 % | 5958 |  |
| encode/qr-unicode | fast_qr-default | 67.857 | 67.719 to 67.974 | 0.4 % | 294 |  |
| encode/qr-unicode | zxingcpp-default | 142.913 | 142.578 to 143.107 | 0.4 % | 139 |  |
| encode/qr-unicode | zint-default | 97.478 | 97.182 to 97.826 | 0.7 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 241.873 | 238.238 to 246.446 | 3.4 % | 80 |  |
| encode/qr-unicode | qrcoder | 160.212 | 159.532 to 163.032 | 2.2 % | 120 |  |
| encode/qr-unicode | qrcodegenerator | 6.738 | 6.690 to 6.752 | 0.9 % | 2939 |  |
| encode/qr-unicode | codeglyphx | 221.702 | 219.236 to 224.106 | 2.2 % | 87 |  |
| encode/qr-unicode | zxing-java | 184.880 | 178.707 to 187.905 | 5.0 % | 529 |  |
| encode/qr-unicode | libqrencode | 55.929 | 55.797 to 56.252 | 0.8 % | 354 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 318.469 | 317.776 to 320.183 | 0.8 % | 62 |  |
| encode/qr-unicode | go-qrcode-default | 483.307 | 463.976 to 500.433 | 7.5 % | 39 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.925 | 0.921 to 0.927 | 0.7 % | 20792 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.927 | 0.918 to 0.930 | 1.3 % | 20711 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.990 | 0.987 to 0.991 | 0.4 % | 19479 |  |
| decode-matrix/qr-unicode | rqrr-default | 193.799 | 193.634 to 193.860 | 0.1 % | 103 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 11.040 | 11.034 to 11.058 | 0.2 % | 1802 |  |
| decode-matrix/qr-unicode | zxing-net | 13.116 | 13.097 to 13.149 | 0.4 % | 1504 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.818 | 12.700 to 12.848 | 1.2 % | 1548 |  |
| decode-matrix/qr-unicode | zxing-java | 14.388 | 14.336 to 14.447 | 0.8 % | 6793 |  |
| decode-matrix/qr-unicode | quirc-default | 9.149 | 9.125 to 9.191 | 0.7 % | 2165 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.778 | 16.746 to 16.823 | 0.5 % | 1185 |  |
| decode-image/qr-unicode | featherqr-jit | 30.133 | 29.941 to 30.259 | 1.1 % | 662 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 30.114 | 29.994 to 30.198 | 0.7 % | 661 |  |
| decode-image/qr-unicode | featherqr-aot-default | 32.944 | 32.912 to 32.963 | 0.2 % | 605 |  |
| decode-image/qr-unicode | rqrr-default | 3202.230 | 3200.953 to 3206.112 | 0.2 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 93.159 | 93.082 to 93.640 | 0.6 % | 213 |  |
| decode-image/qr-unicode | zxingcpp-net | 99.098 | 98.417 to 99.367 | 1.0 % | 200 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 99.783 | 98.909 to 100.285 | 1.4 % | 198 |  |
| decode-image/qr-unicode | zxing-net | 375.573 | 374.841 to 398.633 | 6.3 % | 50 |  |
| decode-image/qr-unicode | codeglyphx | 711.925 | 707.785 to 714.960 | 1.0 % | 27 |  |
| decode-image/qr-unicode | boofcv | 686.300 | 682.802 to 693.878 | 1.6 % | 145 |  |
| decode-image/qr-unicode | zxing-java | 274.967 | 269.935 to 283.282 | 4.9 % | 358 |  |
| decode-image/qr-unicode | quirc-default | 714.061 | 713.928 to 714.429 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1464.962 | 1450.383 to 1469.351 | 1.3 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 355.071 | 355.023 to 356.233 | 0.3 % | 56 |  |
| encode/qr-wifi | featherqr-jit | 2.719 | 2.718 to 2.725 | 0.2 % | 7256 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.720 | 2.714 to 2.723 | 0.3 % | 7258 |  |
| encode/qr-wifi | featherqr-aot-default | 2.784 | 2.771 to 2.790 | 0.7 % | 7085 |  |
| encode/qr-wifi | fast_qr-default | 53.244 | 53.164 to 53.287 | 0.2 % | 375 |  |
| encode/qr-wifi | zxingcpp-default | 100.726 | 100.506 to 101.238 | 0.7 % | 197 |  |
| encode/qr-wifi | zint-default | 66.844 | 66.711 to 67.190 | 0.7 % | 297 |  |
| encode/qr-wifi | zxingcpp-net | 104.290 | 103.856 to 104.539 | 0.7 % | 190 |  |
| encode/qr-wifi | zxingcpp-net-own | 103.967 | 103.748 to 104.243 | 0.5 % | 191 |  |
| encode/qr-wifi | zxing-net | 168.581 | 165.844 to 169.275 | 2.0 % | 116 |  |
| encode/qr-wifi | qrcoder | 104.055 | 102.102 to 108.125 | 5.8 % | 180 |  |
| encode/qr-wifi | qrcodegenerator | 6.067 | 6.065 to 6.096 | 0.5 % | 3252 |  |
| encode/qr-wifi | codeglyphx | 158.736 | 157.525 to 159.485 | 1.2 % | 122 |  |
| encode/qr-wifi | zxing-java | 121.000 | 120.614 to 123.750 | 2.6 % | 804 |  |
| encode/qr-wifi | libqrencode | 38.404 | 38.146 to 38.417 | 0.7 % | 517 |  |
| encode/qr-wifi | qrcode-default | 328.564 | 328.007 to 335.502 | 2.3 % | 59 |  |
| encode/qr-wifi | gozxing-default | 218.159 | 217.236 to 219.330 | 1.0 % | 91 |  |
| encode/qr-wifi | go-qrcode-default | 288.163 | 281.888 to 308.824 | 9.3 % | 65 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.700 | 0.697 to 0.702 | 0.7 % | 27233 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.700 | 0.695 to 0.709 | 2.1 % | 27055 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.758 | 0.757 to 0.759 | 0.2 % | 25146 |  |
| decode-matrix/qr-wifi | rqrr-default | 104.700 | 104.635 to 104.705 | 0.1 % | 190 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 8.025 | 7.988 to 8.031 | 0.5 % | 2480 |  |
| decode-matrix/qr-wifi | zxing-net | 7.811 | 7.790 to 7.828 | 0.5 % | 2514 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.974 | 7.964 to 7.988 | 0.3 % | 2458 |  |
| decode-matrix/qr-wifi | zxing-java | 8.346 | 8.341 to 8.359 | 0.2 % | 11647 |  |
| decode-matrix/qr-wifi | quirc-default | 6.058 | 6.053 to 6.080 | 0.5 % | 3277 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.576 | 10.554 to 10.665 | 1.1 % | 1868 |  |
| decode-image/qr-wifi | featherqr-jit | 25.482 | 25.395 to 25.955 | 2.2 % | 778 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.404 | 25.342 to 25.448 | 0.4 % | 783 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.747 | 27.736 to 27.785 | 0.2 % | 718 |  |
| decode-image/qr-wifi | rqrr-default | 2848.635 | 2846.383 to 2849.937 | 0.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 78.458 | 78.268 to 78.544 | 0.4 % | 254 |  |
| decode-image/qr-wifi | zxingcpp-net | 83.446 | 82.811 to 83.818 | 1.2 % | 238 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 83.214 | 82.735 to 83.532 | 1.0 % | 237 |  |
| decode-image/qr-wifi | zxing-net | 304.159 | 303.334 to 307.208 | 1.3 % | 65 |  |
| decode-image/qr-wifi | codeglyphx | 568.383 | 567.668 to 569.133 | 0.3 % | 35 |  |
| decode-image/qr-wifi | boofcv | 580.864 | 567.546 to 587.154 | 3.4 % | 171 |  |
| decode-image/qr-wifi | zxing-java | 226.384 | 224.550 to 229.992 | 2.4 % | 443 |  |
| decode-image/qr-wifi | quirc-default | 652.813 | 652.398 to 654.113 | 0.3 % | 30 |  |
| decode-image/qr-wifi | zbar | 1183.508 | 1177.825 to 1192.281 | 1.2 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 284.083 | 283.136 to 284.342 | 0.4 % | 70 |  |
| encode/microqr-numeric | featherqr-jit | 0.292 | 0.292 to 0.294 | 0.6 % | 61065 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.294 | 0.292 to 0.295 | 1.0 % | 61277 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.305 | 0.304 to 0.305 | 0.3 % | 58796 |  |
| encode/microqr-numeric | zxingcpp-default | 5.232 | 5.223 to 5.242 | 0.4 % | 3777 |  |
| encode/microqr-numeric | zint-default | 1.807 | 1.806 to 1.811 | 0.2 % | 10828 |  |
| encode/microqr-numeric | zxingcpp-net | 5.856 | 5.825 to 5.882 | 1.0 % | 3364 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.837 | 5.831 to 5.843 | 0.2 % | 3381 |  |
| encode/microqr-numeric | qrcoder | 5.050 | 5.009 to 5.067 | 1.1 % | 3924 |  |
| encode/microqr-numeric | codeglyphx | 3.599 | 3.574 to 3.612 | 1.0 % | 5594 |  |
| encode/microqr-numeric | libqrencode | 1.333 | 1.332 to 1.335 | 0.2 % | 14684 |  |
| encode/microqr-numeric | qrcode-default | 3.145 | 3.141 to 3.148 | 0.2 % | 6269 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.298 | 0.288 to 0.300 | 4.0 % | 60855 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.295 | 0.292 to 0.303 | 3.8 % | 60723 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.317 | 0.317 to 0.318 | 0.1 % | 57357 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.910 | 1.903 to 1.913 | 0.5 % | 10267 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.769 | 1.767 to 1.802 | 2.0 % | 10825 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.998 | 6.951 to 7.061 | 1.6 % | 2813 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.984 | 6.966 to 7.016 | 0.7 % | 2834 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.675 | 7.660 to 7.681 | 0.3 % | 2589 |  |
| decode-image/microqr-numeric | zxingcpp-default | 92.184 | 92.050 to 92.201 | 0.2 % | 216 |  |
| decode-image/microqr-numeric | zxingcpp-net | 94.398 | 94.296 to 94.458 | 0.2 % | 210 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 94.636 | 94.389 to 94.676 | 0.3 % | 210 |  |
| decode-image/microqr-numeric | codeglyphx | 118.802 | 118.170 to 119.508 | 1.1 % | 167 |  |
| decode-image/microqr-numeric | boofcv | 182.143 | 177.520 to 186.671 | 5.0 % | 520 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.370 | 0.368 to 0.371 | 0.8 % | 49443 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.369 | 0.368 to 0.371 | 0.8 % | 49535 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.377 | 0.377 to 0.378 | 0.5 % | 48533 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.080 | 6.075 to 6.091 | 0.3 % | 3252 |  |
| encode/microqr-alphanumeric | zint-default | 2.177 | 2.171 to 2.188 | 0.7 % | 9002 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.785 | 6.773 to 6.803 | 0.4 % | 2918 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.773 | 6.745 to 6.928 | 2.7 % | 2859 |  |
| encode/microqr-alphanumeric | qrcoder | 6.980 | 6.950 to 7.021 | 1.0 % | 2826 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.871 | 4.842 to 4.878 | 0.7 % | 4024 |  |
| encode/microqr-alphanumeric | libqrencode | 1.809 | 1.805 to 1.815 | 0.5 % | 10853 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.379 | 0.377 to 0.382 | 1.2 % | 48369 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.379 | 0.379 to 0.381 | 0.7 % | 48205 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.417 | 0.416 to 0.417 | 0.3 % | 44450 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.904 | 2.897 to 2.924 | 0.9 % | 6762 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.332 | 2.328 to 2.338 | 0.4 % | 8420 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.897 | 8.886 to 8.921 | 0.4 % | 2233 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.892 | 8.874 to 8.907 | 0.4 % | 2231 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.776 | 9.770 to 9.788 | 0.2 % | 2034 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 100.033 | 99.930 to 100.277 | 0.3 % | 199 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.982 | 102.833 to 103.018 | 0.2 % | 193 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 102.915 | 102.654 to 103.041 | 0.4 % | 193 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.590 | 156.021 to 157.601 | 1.0 % | 125 |  |
| decode-image/microqr-alphanumeric | boofcv | 234.991 | 231.190 to 235.741 | 1.9 % | 415 |  |
| encode/microqr-byte | featherqr-jit | 0.399 | 0.397 to 0.401 | 1.0 % | 46236 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.398 | 0.397 to 0.399 | 0.5 % | 46418 |  |
| encode/microqr-byte | featherqr-aot-default | 0.408 | 0.408 to 0.411 | 0.8 % | 44758 |  |
| encode/microqr-byte | zxingcpp-default | 6.397 | 6.377 to 6.412 | 0.5 % | 3095 |  |
| encode/microqr-byte | zint-default | 2.326 | 2.319 to 2.333 | 0.6 % | 8443 |  |
| encode/microqr-byte | zxingcpp-net | 7.148 | 7.096 to 7.196 | 1.4 % | 2747 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.167 | 7.066 to 7.344 | 3.9 % | 2701 |  |
| encode/microqr-byte | qrcoder | 8.749 | 8.691 to 8.768 | 0.9 % | 2270 |  |
| encode/microqr-byte | codeglyphx | 6.445 | 6.433 to 6.613 | 2.8 % | 3031 |  |
| encode/microqr-byte | libqrencode | 2.391 | 2.391 to 2.394 | 0.1 % | 8249 |  |
| encode/microqr-byte | qrcode-default | 5.150 | 5.148 to 5.152 | 0.1 % | 3852 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.476 | 0.471 to 0.479 | 1.6 % | 40596 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.474 | 0.469 to 0.480 | 2.2 % | 40445 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.505 | 0.504 to 0.506 | 0.3 % | 37339 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.145 | 3.138 to 3.225 | 2.8 % | 6248 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.358 | 3.343 to 3.365 | 0.6 % | 5877 |  |
| decode-image/microqr-byte | featherqr-jit | 8.797 | 8.775 to 8.834 | 0.7 % | 2253 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.796 | 8.771 to 8.816 | 0.5 % | 2262 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.684 | 9.664 to 9.697 | 0.3 % | 2049 |  |
| decode-image/microqr-byte | zxingcpp-default | 100.620 | 100.482 to 100.817 | 0.3 % | 198 |  |
| decode-image/microqr-byte | zxingcpp-net | 103.122 | 102.911 to 103.537 | 0.6 % | 192 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 103.053 | 102.747 to 103.548 | 0.8 % | 192 |  |
| decode-image/microqr-byte | codeglyphx | 197.385 | 196.188 to 198.372 | 1.1 % | 99 |  |
| decode-image/microqr-byte | boofcv | 242.344 | 236.089 to 249.616 | 5.6 % | 397 |  |
| encode/rmqr-numeric | featherqr-jit | 0.309 | 0.307 to 0.309 | 0.9 % | 57852 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.309 | 0.307 to 0.312 | 1.6 % | 57818 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.309 | 0.308 to 0.311 | 1.1 % | 58047 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.070 | 5.062 to 5.076 | 0.3 % | 3891 |  |
| encode/rmqr-numeric | zint-default | 1.623 | 1.612 to 1.631 | 1.2 % | 12026 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.745 | 5.735 to 5.786 | 0.9 % | 3421 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.746 | 5.733 to 5.773 | 0.7 % | 3426 |  |
| encode/rmqr-numeric | codeglyphx | 1.978 | 1.969 to 1.982 | 0.7 % | 9890 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.265 | 0.264 to 0.265 | 0.5 % | 65240 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.265 | 0.263 to 0.266 | 0.8 % | 65197 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.287 | 0.286 to 0.288 | 0.6 % | 62887 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.610 | 2.607 to 2.615 | 0.3 % | 7549 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.074 | 3.068 to 3.075 | 0.2 % | 6411 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.755 | 8.683 to 8.782 | 1.1 % | 2270 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.735 | 8.694 to 8.751 | 0.7 % | 2273 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.768 | 9.749 to 9.775 | 0.3 % | 2036 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 114.131 | 113.744 to 114.453 | 0.6 % | 174 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 116.953 | 116.760 to 117.264 | 0.4 % | 170 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 116.940 | 116.452 to 117.426 | 0.8 % | 169 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.517 | 0.511 to 0.518 | 1.5 % | 36296 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.513 | 0.510 to 0.514 | 0.8 % | 36416 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.513 | 0.513 to 0.514 | 0.2 % | 36481 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.368 | 10.324 to 10.435 | 1.1 % | 1909 |  |
| encode/rmqr-alphanumeric | zint-default | 4.004 | 3.986 to 4.010 | 0.6 % | 4951 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.309 | 11.280 to 11.358 | 0.7 % | 1751 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 11.330 | 11.288 to 11.391 | 0.9 % | 1744 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.000 | 4.987 to 5.029 | 0.9 % | 3947 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.480 | 0.477 to 0.480 | 0.7 % | 38185 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.479 | 0.475 to 0.480 | 1.2 % | 38002 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.498 | 0.496 to 0.499 | 0.5 % | 37793 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.272 | 6.248 to 6.275 | 0.4 % | 3171 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.512 | 8.467 to 8.580 | 1.3 % | 2321 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.568 | 14.518 to 14.612 | 0.6 % | 1362 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.482 | 14.467 to 14.572 | 0.7 % | 1368 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.827 | 16.769 to 16.849 | 0.5 % | 1183 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 225.260 | 224.963 to 225.495 | 0.2 % | 88 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 229.282 | 228.902 to 230.650 | 0.8 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 230.180 | 229.556 to 230.815 | 0.5 % | 85 |  |
| encode/rmqr-byte | featherqr-jit | 1.484 | 1.478 to 1.500 | 1.5 % | 12991 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.481 | 1.480 to 1.509 | 2.0 % | 13024 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.542 | 1.533 to 1.544 | 0.7 % | 12656 |  |
| encode/rmqr-byte | zxingcpp-default | 33.031 | 32.921 to 33.432 | 1.5 % | 597 |  |
| encode/rmqr-byte | zint-default | 13.841 | 13.827 to 13.967 | 1.0 % | 1426 |  |
| encode/rmqr-byte | zxingcpp-net | 34.974 | 34.703 to 35.099 | 1.1 % | 563 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.979 | 34.744 to 35.045 | 0.9 % | 564 |  |
| encode/rmqr-byte | codeglyphx | 18.715 | 18.679 to 18.772 | 0.5 % | 1060 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.310 | 1.310 to 1.329 | 1.4 % | 14550 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.310 | 1.307 to 1.324 | 1.3 % | 14607 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.325 | 1.323 to 1.328 | 0.3 % | 14714 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.819 | 23.787 to 23.835 | 0.2 % | 837 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.601 | 35.560 to 35.749 | 0.5 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.402 | 40.061 to 40.975 | 2.3 % | 489 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 40.353 | 40.152 to 40.784 | 1.6 % | 488 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 47.031 | 46.847 to 47.174 | 0.7 % | 423 |  |
| decode-image/rmqr-byte | zxingcpp-default | 488.161 | 484.626 to 489.444 | 1.0 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 502.415 | 500.076 to 503.726 | 0.7 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 501.957 | 499.234 to 505.481 | 1.2 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.704 (1.00) | 1.704 (1.00) | 1.787 (1.05) | 30.639 (17.98) | 40.804 (23.95) | 18.982 (11.14) | 39.628 (23.26) | 39.476 (23.17) | 54.897 (32.22) | 31.071 (18.23) | 4.498 (2.64) | 71.392 (41.90) | 37.069 (21.75) | 17.453 (10.24) | 150.194 (88.14) | 73.373 (43.06) | 91.112 (53.47) |  |  |  |  |
| decode-matrix/qr-numeric | 0.453 (1.00) | 0.453 (1.00) | 0.474 (1.05) |  | 3.852 (8.50) |  |  |  | 2.324 (5.13) |  |  | 3.371 (7.44) | 2.159 (4.77) |  |  | 3.752 (8.28) |  | 22.585 (49.85) | 1.655 (3.65) |  |  |
| decode-image/qr-numeric | 17.842 (1.00) | 17.944 (1.01) | 19.346 (1.08) |  | 77.580 (4.35) |  | 81.117 (4.55) | 81.249 (4.55) | 176.979 (9.92) |  |  | 341.373 (19.13) | 133.790 (7.50) |  |  | 171.363 (9.60) |  | 2027.493 (113.63) | 475.605 (26.66) | 416.440 (23.34) | 698.370 (39.14) |
| encode/qr-alphanumeric | 2.263 (1.00) | 2.258 (1.00) | 2.342 (1.03) | 40.965 (18.10) | 67.221 (29.70) | 39.876 (17.62) | 69.381 (30.66) | 69.156 (30.56) | 107.482 (47.49) | 63.630 (28.11) | 5.694 (2.52) | 110.755 (48.94) | 77.581 (34.28) | 25.664 (11.34) | 231.733 (102.39) | 135.245 (59.76) | 162.615 (71.85) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.569 (1.00) | 0.569 (1.00) | 0.600 (1.05) |  | 5.564 (9.78) |  |  |  | 4.032 (7.09) |  |  | 4.999 (8.78) | 4.079 (7.17) |  |  | 6.117 (10.75) |  | 47.839 (84.07) | 3.659 (6.43) |  |  |
| decode-image/qr-alphanumeric | 22.586 (1.00) | 22.519 (1.00) | 24.776 (1.10) |  | 63.100 (2.79) |  | 67.179 (2.97) | 67.218 (2.98) | 230.642 (10.21) |  |  | 447.438 (19.81) | 177.687 (7.87) |  |  | 226.006 (10.01) |  | 2520.327 (111.59) | 590.207 (26.13) | 499.163 (22.10) | 920.562 (40.76) |
| encode/qr-url | 2.823 (1.00) | 2.821 (1.00) | 2.877 (1.02) | 53.414 (18.92) | 100.723 (35.68) | 65.599 (23.24) | 103.820 (36.78) | 103.587 (36.69) | 166.664 (59.04) | 104.421 (36.99) | 5.931 (2.10) | 157.089 (55.65) | 122.552 (43.41) | 38.469 (13.63) | 328.212 (116.27) | 215.568 (76.36) | 284.967 (100.95) |  |  |  |  |
| decode-matrix/qr-url | 0.683 (1.00) | 0.689 (1.01) | 0.739 (1.08) |  | 7.937 (11.61) |  |  |  | 7.615 (11.14) |  |  | 9.003 (13.17) | 8.191 (11.99) |  |  | 10.489 (15.35) |  | 105.001 (153.65) | 6.131 (8.97) |  |  |
| decode-image/qr-url | 27.040 (1.00) | 26.990 (1.00) | 29.723 (1.10) |  | 76.779 (2.84) |  | 80.778 (2.99) | 80.920 (2.99) | 306.972 (11.35) |  |  | 572.594 (21.18) | 221.225 (8.18) |  |  | 285.967 (10.58) |  | 2868.012 (106.07) | 662.607 (24.50) | 579.200 (21.42) | 1158.903 (42.86) |
| encode/qr-unicode | 3.159 (1.00) | 3.166 (1.00) | 3.313 (1.05) | 67.857 (21.48) | 142.913 (45.24) | 97.478 (30.85) | rejected | rejected | 241.873 (76.56) | 160.212 (50.71) | 6.738 (2.13) | 221.702 (70.17) | 184.880 (58.52) | 55.929 (17.70) | rejected | 318.469 (100.80) | 483.307 (152.98) |  |  |  |  |
| decode-matrix/qr-unicode | 0.925 (1.00) | 0.927 (1.00) | 0.990 (1.07) |  | 11.040 (11.93) |  |  |  | 13.116 (14.17) |  |  | 12.818 (13.85) | 14.388 (15.55) |  |  | 16.778 (18.13) |  | 193.799 (209.41) | 9.149 (9.89) |  |  |
| decode-image/qr-unicode | 30.133 (1.00) | 30.114 (1.00) | 32.944 (1.09) |  | 93.159 (3.09) |  | 99.098 (3.29) | 99.783 (3.31) | 375.573 (12.46) |  |  | 711.925 (23.63) | 274.967 (9.13) |  |  | 355.071 (11.78) |  | 3202.230 (106.27) | 714.061 (23.70) | 686.300 (22.78) | 1464.962 (48.62) |
| encode/qr-wifi | 2.719 (1.00) | 2.720 (1.00) | 2.784 (1.02) | 53.244 (19.58) | 100.726 (37.05) | 66.844 (24.59) | 104.290 (38.36) | 103.967 (38.24) | 168.581 (62.01) | 104.055 (38.27) | 6.067 (2.23) | 158.736 (58.39) | 121.000 (44.51) | 38.404 (14.13) | 328.564 (120.85) | 218.159 (80.24) | 288.163 (105.99) |  |  |  |  |
| decode-matrix/qr-wifi | 0.700 (1.00) | 0.700 (1.00) | 0.758 (1.08) |  | 8.025 (11.46) |  |  |  | 7.811 (11.16) |  |  | 7.974 (11.39) | 8.346 (11.92) |  |  | 10.576 (15.11) |  | 104.700 (149.54) | 6.058 (8.65) |  |  |
| decode-image/qr-wifi | 25.482 (1.00) | 25.404 (1.00) | 27.747 (1.09) |  | 78.458 (3.08) |  | 83.446 (3.27) | 83.214 (3.27) | 304.159 (11.94) |  |  | 568.383 (22.31) | 226.384 (8.88) |  |  | 284.083 (11.15) |  | 2848.635 (111.79) | 652.813 (25.62) | 580.864 (22.80) | 1183.508 (46.45) |
| encode/microqr-numeric | 0.292 (1.00) | 0.294 (1.00) | 0.305 (1.04) |  | 5.232 (17.91) | 1.807 (6.18) | 5.856 (20.04) | 5.837 (19.98) |  | 5.050 (17.28) |  | 3.599 (12.32) |  | 1.333 (4.56) | 3.145 (10.76) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.298 (1.00) | 0.295 (0.99) | 0.317 (1.07) |  | 1.910 (6.41) |  |  |  |  |  |  | 1.769 (5.94) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.998 (1.00) | 6.984 (1.00) | 7.675 (1.10) |  | 92.184 (13.17) |  | 94.398 (13.49) | 94.636 (13.52) |  |  |  | 118.802 (16.98) |  |  |  |  |  |  |  | 182.143 (26.03) |  |
| encode/microqr-alphanumeric | 0.370 (1.00) | 0.369 (1.00) | 0.377 (1.02) |  | 6.080 (16.43) | 2.177 (5.88) | 6.785 (18.34) | 6.773 (18.31) |  | 6.980 (18.87) |  | 4.871 (13.17) |  | 1.809 (4.89) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.379 (1.00) | 0.379 (1.00) | 0.417 (1.10) |  | 2.904 (7.66) |  |  |  |  |  |  | 2.332 (6.15) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.897 (1.00) | 8.892 (1.00) | 9.776 (1.10) |  | 100.033 (11.24) |  | 102.982 (11.58) | 102.915 (11.57) |  |  |  | 156.590 (17.60) |  |  |  |  |  |  |  | 234.991 (26.41) |  |
| encode/microqr-byte | 0.399 (1.00) | 0.398 (1.00) | 0.408 (1.02) |  | 6.397 (16.02) | 2.326 (5.82) | 7.148 (17.90) | 7.167 (17.94) |  | 8.749 (21.90) |  | 6.445 (16.14) |  | 2.391 (5.99) | 5.150 (12.89) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.476 (1.00) | 0.474 (1.00) | 0.505 (1.06) |  | 3.145 (6.61) |  |  |  |  |  |  | 3.358 (7.05) |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.797 (1.00) | 8.796 (1.00) | 9.684 (1.10) |  | 100.620 (11.44) |  | 103.122 (11.72) | 103.053 (11.72) |  |  |  | 197.385 (22.44) |  |  |  |  |  |  |  | 242.344 (27.55) |  |
| encode/rmqr-numeric | 0.309 (1.00) | 0.309 (1.00) | 0.309 (1.00) |  | 5.070 (16.43) | 1.623 (5.26) | 5.745 (18.61) | 5.746 (18.62) |  |  |  | 1.978 (6.41) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.265 (1.00) | 0.265 (1.00) | 0.287 (1.08) |  | 2.610 (9.85) |  |  |  |  |  |  | 3.074 (11.60) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.755 (1.00) | 8.735 (1.00) | 9.768 (1.12) |  | 114.131 (13.04) |  | 116.953 (13.36) | 116.940 (13.36) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.517 (1.00) | 0.513 (0.99) | 0.513 (0.99) |  | 10.368 (20.07) | 4.004 (7.75) | 11.309 (21.89) | 11.330 (21.93) |  |  |  | 5.000 (9.68) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.480 (1.00) | 0.479 (1.00) | 0.498 (1.04) |  | 6.272 (13.07) |  |  |  |  |  |  | 8.512 (17.74) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.568 (1.00) | 14.482 (0.99) | 16.827 (1.16) |  | 225.260 (15.46) |  | 229.282 (15.74) | 230.180 (15.80) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.484 (1.00) | 1.481 (1.00) | 1.542 (1.04) |  | 33.031 (22.25) | 13.841 (9.32) | 34.974 (23.56) | 34.979 (23.56) |  |  |  | 18.715 (12.61) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.310 (1.00) | 1.310 (1.00) | 1.325 (1.01) |  | 23.819 (18.18) |  |  |  |  |  |  | 35.601 (27.17) |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.402 (1.00) | 40.353 (1.00) | 47.031 (1.16) |  | 488.161 (12.08) |  | 502.415 (12.44) | 501.957 (12.42) |  |  |  |  |  |  |  |  |  |  |  |  |  |
