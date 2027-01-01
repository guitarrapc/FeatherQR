5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0 | .NET 10.0.16 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-jit-noavx | FeatherQR 2.0.0 | .NET 10.0.16 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-aot-default | FeatherQR 2.0.0 | .NET 10.0.16 linux-arm64 | nativeaot default | vector128 vectorByteCount=16 advSimd dp |
| fast_qr-default | fast_qr 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| zxingcpp-default | zxing-cpp 3.2.3 | g++ 13.3.0 | default |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zxingcpp-net | ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | .NET 10.0.16 linux-arm64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | .NET 10.0.16 linux-arm64 | jit |  |
| zxing-net | ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | .NET 10.0.16 linux-arm64 | jit |  |
| qrcoder | QRCoder 1.10.0+5b9e5213b89adacf5354a7297b1c32ffb6507676 | .NET 10.0.16 linux-arm64 | jit |  |
| qrcodegenerator | Net.Codecrete.QrCodeGenerator 3.2.1+6d9546ee4c8fd514e9aa4a5a65ea7133ab9c19e4 | .NET 10.0.16 linux-arm64 | jit |  |
| codeglyphx | CodeGlyphX 3.2.0+fa41cdcb99e64c1ca531359e01bce7c998a53864 | .NET 10.0.16 linux-arm64 | jit |  |
| zxing-java | ZXing 3.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| gozxing-default | gozxing 0.1.1 | go1.27.5 | default |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.5 | default |  |
| go-qr-default | go-qr 2.7.0 | go1.27.5 | default |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| featherqr-jit-fast | FeatherQR Fast 2.0.0 | .NET 10.0.16 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.709 | 1.700 to 1.712 | 0.7 % | 11451 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.700 | 1.699 to 1.710 | 0.6 % | 11428 |  |
| encode/qr-numeric | featherqr-aot-default | 1.789 | 1.778 to 1.816 | 2.1 % | 10805 |  |
| encode/qr-numeric | fast_qr-default | 26.273 | 26.201 to 26.350 | 0.6 % | 758 |  |
| encode/qr-numeric | zxingcpp-default | 41.770 | 41.520 to 41.869 | 0.8 % | 476 |  |
| encode/qr-numeric | zint-default | 19.054 | 18.777 to 19.133 | 1.9 % | 1036 |  |
| encode/qr-numeric | zxingcpp-net | 41.894 | 41.817 to 42.494 | 1.6 % | 468 |  |
| encode/qr-numeric | zxingcpp-net-own | 41.935 | 41.777 to 42.035 | 0.6 % | 472 |  |
| encode/qr-numeric | zxing-net | 54.870 | 53.636 to 56.224 | 4.7 % | 357 |  |
| encode/qr-numeric | qrcoder | 18.526 | 18.507 to 18.705 | 1.1 % | 1068 |  |
| encode/qr-numeric | qrcodegenerator | 4.505 | 4.487 to 4.516 | 0.7 % | 4381 |  |
| encode/qr-numeric | codeglyphx | 71.744 | 71.072 to 73.195 | 3.0 % | 270 |  |
| encode/qr-numeric | zxing-java | 37.982 | 35.919 to 40.378 | 11.7 % | 2478 |  |
| encode/qr-numeric | libqrencode | 17.458 | 17.389 to 17.496 | 0.6 % | 1139 |  |
| encode/qr-numeric | qrcode-default | 153.684 | 153.297 to 154.082 | 0.5 % | 129 |  |
| encode/qr-numeric | gozxing-default | 73.335 | 73.069 to 73.592 | 0.7 % | 271 |  |
| encode/qr-numeric | go-qrcode-default | 89.940 | 89.735 to 92.785 | 3.4 % | 220 |  |
| encode/qr-numeric | go-qr-default | 13.520 | 13.387 to 13.549 | 1.2 % | 1465 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.453 | 0.451 to 0.458 | 1.5 % | 40929 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.456 | 0.451 to 0.457 | 1.3 % | 40793 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.472 | 0.471 to 0.473 | 0.5 % | 39158 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.074 | 22.051 to 22.122 | 0.3 % | 902 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.923 | 3.916 to 3.932 | 0.4 % | 5043 |  |
| decode-matrix/qr-numeric | zxing-net | 2.310 | 2.309 to 2.363 | 2.4 % | 8268 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.379 | 3.363 to 3.388 | 0.7 % | 5766 |  |
| decode-matrix/qr-numeric | zxing-java | 1.937 | 1.819 to 1.945 | 6.5 % | 50591 |  |
| decode-matrix/qr-numeric | quirc-default | 1.648 | 1.644 to 1.655 | 0.7 % | 11833 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.785 | 3.767 to 3.822 | 1.4 % | 5144 |  |
| decode-image/qr-numeric | featherqr-jit | 18.130 | 18.035 to 18.174 | 0.8 % | 1098 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 18.131 | 18.015 to 18.174 | 0.9 % | 1098 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.468 | 19.430 to 19.554 | 0.6 % | 1021 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 18.096 | 17.943 to 18.129 | 1.0 % | 1101 |  |
| decode-image/qr-numeric | rqrr-default | 2021.349 | 2020.942 to 2023.262 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 75.792 | 75.649 to 75.991 | 0.5 % | 262 |  |
| decode-image/qr-numeric | zxingcpp-net | 79.186 | 79.121 to 79.269 | 0.2 % | 251 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 79.118 | 78.904 to 79.856 | 1.2 % | 249 |  |
| decode-image/qr-numeric | zxing-net | 177.803 | 175.483 to 178.532 | 1.7 % | 110 |  |
| decode-image/qr-numeric | codeglyphx | 341.355 | 340.249 to 365.804 | 7.5 % | 54 |  |
| decode-image/qr-numeric | boofcv | 423.562 | 419.957 to 435.128 | 3.6 % | 223 |  |
| decode-image/qr-numeric | zxing-java | 95.252 | 93.099 to 95.615 | 2.6 % | 1025 |  |
| decode-image/qr-numeric | quirc-default | 475.584 | 475.442 to 475.666 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 699.638 | 697.273 to 700.594 | 0.5 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.506 | 171.362 to 171.832 | 0.3 % | 116 |  |
| decode-image/qr-numeric | go-qr-default | 70.747 | 70.626 to 70.764 | 0.2 % | 281 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.257 | 2.253 to 2.258 | 0.2 % | 8676 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.259 | 2.254 to 2.260 | 0.3 % | 8647 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.352 | 2.339 to 2.359 | 0.9 % | 8352 |  |
| encode/qr-alphanumeric | fast_qr-default | 35.063 | 35.045 to 35.146 | 0.3 % | 568 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.727 | 68.559 to 68.977 | 0.6 % | 290 |  |
| encode/qr-alphanumeric | zint-default | 40.009 | 39.682 to 40.172 | 1.2 % | 496 |  |
| encode/qr-alphanumeric | zxingcpp-net | 70.211 | 70.168 to 70.411 | 0.3 % | 283 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 70.098 | 69.883 to 70.330 | 0.6 % | 283 |  |
| encode/qr-alphanumeric | zxing-net | 107.712 | 106.569 to 108.679 | 2.0 % | 182 |  |
| encode/qr-alphanumeric | qrcoder | 26.322 | 26.136 to 27.615 | 5.6 % | 723 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.672 | 5.660 to 5.683 | 0.4 % | 3490 |  |
| encode/qr-alphanumeric | codeglyphx | 109.791 | 109.524 to 111.301 | 1.6 % | 177 |  |
| encode/qr-alphanumeric | zxing-java | 77.980 | 76.648 to 78.752 | 2.7 % | 1259 |  |
| encode/qr-alphanumeric | libqrencode | 25.730 | 25.571 to 25.875 | 1.2 % | 768 |  |
| encode/qr-alphanumeric | qrcode-default | 235.600 | 235.349 to 236.825 | 0.6 % | 84 |  |
| encode/qr-alphanumeric | gozxing-default | 136.666 | 134.964 to 138.112 | 2.3 % | 144 |  |
| encode/qr-alphanumeric | go-qrcode-default | 162.321 | 160.546 to 174.541 | 8.6 % | 117 |  |
| encode/qr-alphanumeric | go-qr-default | 16.823 | 16.465 to 16.982 | 3.1 % | 1172 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.573 | 0.571 to 0.575 | 0.7 % | 32758 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.574 | 0.572 to 0.576 | 0.7 % | 32857 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.600 | 0.599 to 0.607 | 1.2 % | 31378 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.140 | 46.124 to 46.157 | 0.1 % | 433 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.622 | 5.614 to 5.643 | 0.5 % | 3523 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.031 | 4.012 to 4.060 | 1.2 % | 4846 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 5.008 | 4.992 to 5.017 | 0.5 % | 3907 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.306 | 3.286 to 3.398 | 3.4 % | 29299 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.655 | 3.652 to 3.687 | 1.0 % | 5386 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.149 | 6.120 to 6.311 | 3.1 % | 3163 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.532 | 22.479 to 22.672 | 0.9 % | 877 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.600 | 22.538 to 22.660 | 0.5 % | 883 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.925 | 24.920 to 24.957 | 0.1 % | 800 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 22.661 | 22.497 to 22.705 | 0.9 % | 881 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2515.185 | 2514.615 to 2515.519 | 0.0 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 61.192 | 61.103 to 61.380 | 0.5 % | 325 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 64.807 | 64.586 to 64.834 | 0.4 % | 307 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 65.006 | 64.592 to 65.226 | 1.0 % | 305 |  |
| decode-image/qr-alphanumeric | zxing-net | 229.993 | 228.663 to 243.308 | 6.4 % | 81 |  |
| decode-image/qr-alphanumeric | codeglyphx | 448.404 | 446.879 to 448.899 | 0.5 % | 44 |  |
| decode-image/qr-alphanumeric | boofcv | 505.793 | 498.193 to 508.537 | 2.0 % | 189 |  |
| decode-image/qr-alphanumeric | zxing-java | 125.461 | 125.017 to 126.126 | 0.9 % | 778 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.346 | 590.288 to 590.551 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 921.097 | 917.579 to 922.251 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 226.980 | 226.633 to 227.112 | 0.2 % | 88 |  |
| decode-image/qr-alphanumeric | go-qr-default | 85.040 | 84.930 to 85.142 | 0.2 % | 234 |  |
| encode/qr-url | featherqr-jit | 2.819 | 2.815 to 2.827 | 0.4 % | 6987 |  |
| encode/qr-url | featherqr-jit-noavx | 2.820 | 2.815 to 2.830 | 0.5 % | 6999 |  |
| encode/qr-url | featherqr-aot-default | 2.866 | 2.857 to 2.871 | 0.5 % | 6885 |  |
| encode/qr-url | fast_qr-default | 44.631 | 44.587 to 44.638 | 0.1 % | 447 |  |
| encode/qr-url | zxingcpp-default | 102.001 | 101.720 to 102.265 | 0.5 % | 195 |  |
| encode/qr-url | zint-default | 65.581 | 65.250 to 65.751 | 0.8 % | 303 |  |
| encode/qr-url | zxingcpp-net | 104.224 | 103.773 to 104.671 | 0.9 % | 190 |  |
| encode/qr-url | zxingcpp-net-own | 104.032 | 103.727 to 104.280 | 0.5 % | 191 |  |
| encode/qr-url | zxing-net | 168.117 | 165.145 to 170.819 | 3.4 % | 115 |  |
| encode/qr-url | qrcoder | 36.516 | 35.822 to 36.702 | 2.4 % | 541 |  |
| encode/qr-url | qrcodegenerator | 5.930 | 5.926 to 5.951 | 0.4 % | 3334 |  |
| encode/qr-url | codeglyphx | 157.090 | 156.627 to 158.537 | 1.2 % | 123 |  |
| encode/qr-url | zxing-java | 121.815 | 119.874 to 123.248 | 2.8 % | 810 |  |
| encode/qr-url | libqrencode | 38.662 | 38.354 to 38.763 | 1.1 % | 515 |  |
| encode/qr-url | qrcode-default | 334.018 | 333.759 to 334.485 | 0.2 % | 59 |  |
| encode/qr-url | gozxing-default | 219.731 | 216.708 to 220.839 | 1.9 % | 90 |  |
| encode/qr-url | go-qrcode-default | 281.259 | 271.946 to 291.490 | 6.9 % | 67 |  |
| encode/qr-url | go-qr-default | 20.707 | 20.219 to 20.800 | 2.8 % | 955 |  |
| decode-matrix/qr-url | featherqr-jit | 0.686 | 0.683 to 0.692 | 1.5 % | 27331 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.685 | 0.681 to 0.690 | 1.4 % | 27582 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.743 | 0.741 to 0.744 | 0.5 % | 25621 |  |
| decode-matrix/qr-url | rqrr-default | 101.356 | 101.294 to 101.410 | 0.1 % | 197 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.918 | 7.914 to 7.920 | 0.1 % | 2516 |  |
| decode-matrix/qr-url | zxing-net | 7.621 | 7.609 to 7.701 | 1.2 % | 2560 |  |
| decode-matrix/qr-url | codeglyphx | 9.019 | 9.002 to 9.046 | 0.5 % | 2194 |  |
| decode-matrix/qr-url | zxing-java | 6.259 | 6.257 to 6.269 | 0.2 % | 15681 |  |
| decode-matrix/qr-url | quirc-default | 6.127 | 6.106 to 6.136 | 0.5 % | 3238 |  |
| decode-matrix/qr-url | gozxing-default | 10.520 | 10.509 to 10.673 | 1.6 % | 1869 |  |
| decode-image/qr-url | featherqr-jit | 27.364 | 27.341 to 27.482 | 0.5 % | 727 |  |
| decode-image/qr-url | featherqr-jit-noavx | 27.432 | 27.370 to 27.550 | 0.7 % | 725 |  |
| decode-image/qr-url | featherqr-aot-default | 30.079 | 29.977 to 30.092 | 0.4 % | 663 |  |
| decode-image/qr-url | featherqr-jit-fast | 27.470 | 27.429 to 27.534 | 0.4 % | 725 |  |
| decode-image/qr-url | rqrr-default | 2860.017 | 2858.931 to 2862.245 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 74.109 | 74.020 to 74.261 | 0.3 % | 269 |  |
| decode-image/qr-url | zxingcpp-net | 78.426 | 78.197 to 79.421 | 1.6 % | 251 |  |
| decode-image/qr-url | zxingcpp-net-own | 78.925 | 78.311 to 79.785 | 1.9 % | 250 |  |
| decode-image/qr-url | zxing-net | 305.021 | 301.341 to 314.825 | 4.4 % | 63 |  |
| decode-image/qr-url | codeglyphx | 573.762 | 572.105 to 622.187 | 8.7 % | 32 |  |
| decode-image/qr-url | boofcv | 585.704 | 569.234 to 591.190 | 3.7 % | 168 |  |
| decode-image/qr-url | zxing-java | 159.052 | 157.856 to 159.553 | 1.1 % | 614 |  |
| decode-image/qr-url | quirc-default | 662.933 | 662.394 to 668.332 | 0.9 % | 29 |  |
| decode-image/qr-url | zbar | 1164.517 | 1157.786 to 1166.256 | 0.7 % | 17 |  |
| decode-image/qr-url | gozxing-default | 287.145 | 286.278 to 287.371 | 0.4 % | 69 |  |
| decode-image/qr-url | go-qr-default | 105.025 | 104.966 to 105.115 | 0.1 % | 189 |  |
| encode/qr-unicode | featherqr-jit | 3.164 | 3.155 to 3.172 | 0.5 % | 6210 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.163 | 3.157 to 3.168 | 0.4 % | 6227 |  |
| encode/qr-unicode | featherqr-aot-default | 3.306 | 3.303 to 3.306 | 0.1 % | 5979 |  |
| encode/qr-unicode | fast_qr-default | 56.379 | 56.323 to 56.402 | 0.1 % | 354 |  |
| encode/qr-unicode | zxingcpp-default | 144.778 | 144.626 to 145.005 | 0.3 % | 137 |  |
| encode/qr-unicode | zint-default | 97.475 | 97.196 to 97.656 | 0.5 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 236.966 | 232.454 to 240.272 | 3.3 % | 82 |  |
| encode/qr-unicode | qrcoder | 49.969 | 49.592 to 50.124 | 1.1 % | 396 |  |
| encode/qr-unicode | qrcodegenerator | 6.749 | 6.719 to 6.768 | 0.7 % | 2934 |  |
| encode/qr-unicode | codeglyphx | 221.638 | 220.647 to 224.640 | 1.8 % | 87 |  |
| encode/qr-unicode | zxing-java | 176.517 | 174.487 to 183.148 | 4.9 % | 544 |  |
| encode/qr-unicode | libqrencode | 56.340 | 55.893 to 56.452 | 1.0 % | 353 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 322.137 | 321.009 to 323.835 | 0.9 % | 61 |  |
| encode/qr-unicode | go-qrcode-default | 492.471 | 467.045 to 502.605 | 7.2 % | 39 |  |
| encode/qr-unicode | go-qr-default | 25.125 | 25.034 to 25.268 | 0.9 % | 790 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.923 | 0.915 to 0.928 | 1.4 % | 20666 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.922 | 0.921 to 0.926 | 0.5 % | 21004 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.990 | 0.990 to 0.994 | 0.4 % | 19385 |  |
| decode-matrix/qr-unicode | rqrr-default | 187.141 | 187.060 to 187.336 | 0.1 % | 106 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 11.108 | 11.088 to 11.111 | 0.2 % | 1794 |  |
| decode-matrix/qr-unicode | zxing-net | 13.124 | 13.082 to 13.127 | 0.3 % | 1504 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.839 | 12.693 to 12.858 | 1.3 % | 1544 |  |
| decode-matrix/qr-unicode | zxing-java | 10.849 | 10.760 to 10.872 | 1.0 % | 9061 |  |
| decode-matrix/qr-unicode | quirc-default | 9.126 | 9.084 to 9.170 | 0.9 % | 2171 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.806 | 16.778 to 16.830 | 0.3 % | 1185 |  |
| decode-image/qr-unicode | featherqr-jit | 30.347 | 29.969 to 30.422 | 1.5 % | 657 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 30.302 | 29.976 to 30.360 | 1.3 % | 646 |  |
| decode-image/qr-unicode | featherqr-aot-default | 33.270 | 33.238 to 33.310 | 0.2 % | 599 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 30.287 | 30.189 to 30.325 | 0.5 % | 659 |  |
| decode-image/qr-unicode | rqrr-default | 3194.475 | 3192.687 to 3194.952 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 90.707 | 90.486 to 93.270 | 3.1 % | 214 |  |
| decode-image/qr-unicode | zxingcpp-net | 96.743 | 95.965 to 97.108 | 1.2 % | 205 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 96.653 | 95.786 to 96.941 | 1.2 % | 205 |  |
| decode-image/qr-unicode | zxing-net | 375.899 | 371.075 to 379.704 | 2.3 % | 52 |  |
| decode-image/qr-unicode | codeglyphx | 710.033 | 708.486 to 776.826 | 9.6 % | 25 |  |
| decode-image/qr-unicode | boofcv | 686.072 | 682.784 to 701.188 | 2.7 % | 143 |  |
| decode-image/qr-unicode | zxing-java | 197.406 | 196.773 to 197.600 | 0.4 % | 497 |  |
| decode-image/qr-unicode | quirc-default | 714.235 | 714.097 to 714.708 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1459.072 | 1453.398 to 1464.891 | 0.8 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 355.204 | 354.735 to 356.542 | 0.5 % | 56 |  |
| decode-image/qr-unicode | go-qr-default | 124.075 | 123.958 to 124.231 | 0.2 % | 160 |  |
| encode/qr-wifi | featherqr-jit | 2.714 | 2.704 to 2.717 | 0.5 % | 7270 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.710 | 2.706 to 2.721 | 0.6 % | 7287 |  |
| encode/qr-wifi | featherqr-aot-default | 2.763 | 2.762 to 2.768 | 0.2 % | 7136 |  |
| encode/qr-wifi | fast_qr-default | 44.615 | 44.538 to 44.629 | 0.2 % | 447 |  |
| encode/qr-wifi | zxingcpp-default | 102.590 | 102.155 to 102.983 | 0.8 % | 193 |  |
| encode/qr-wifi | zint-default | 66.783 | 66.569 to 67.209 | 1.0 % | 298 |  |
| encode/qr-wifi | zxingcpp-net | 104.880 | 104.389 to 104.970 | 0.6 % | 189 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.892 | 104.648 to 105.212 | 0.5 % | 189 |  |
| encode/qr-wifi | zxing-net | 167.966 | 165.408 to 168.928 | 2.1 % | 116 |  |
| encode/qr-wifi | qrcoder | 36.174 | 35.963 to 36.637 | 1.9 % | 545 |  |
| encode/qr-wifi | qrcodegenerator | 6.061 | 6.005 to 6.096 | 1.5 % | 3252 |  |
| encode/qr-wifi | codeglyphx | 159.666 | 157.965 to 161.581 | 2.3 % | 121 |  |
| encode/qr-wifi | zxing-java | 120.999 | 119.275 to 121.679 | 2.0 % | 820 |  |
| encode/qr-wifi | libqrencode | 38.124 | 37.974 to 38.726 | 2.0 % | 513 |  |
| encode/qr-wifi | qrcode-default | 332.995 | 332.443 to 337.574 | 1.5 % | 59 |  |
| encode/qr-wifi | gozxing-default | 219.871 | 217.889 to 220.742 | 1.3 % | 90 |  |
| encode/qr-wifi | go-qrcode-default | 296.738 | 281.424 to 314.302 | 11.1 % | 67 |  |
| encode/qr-wifi | go-qr-default | 19.755 | 19.704 to 20.246 | 2.7 % | 985 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.700 | 0.695 to 0.702 | 1.0 % | 27209 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.700 | 0.699 to 0.703 | 0.6 % | 26969 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.755 | 0.754 to 0.761 | 0.8 % | 25089 |  |
| decode-matrix/qr-wifi | rqrr-default | 101.035 | 100.977 to 101.044 | 0.1 % | 197 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.988 | 7.978 to 8.004 | 0.3 % | 2489 |  |
| decode-matrix/qr-wifi | zxing-net | 7.802 | 7.790 to 7.828 | 0.5 % | 2517 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.987 | 7.981 to 7.988 | 0.1 % | 2478 |  |
| decode-matrix/qr-wifi | zxing-java | 6.426 | 6.402 to 6.495 | 1.4 % | 15117 |  |
| decode-matrix/qr-wifi | quirc-default | 6.066 | 6.012 to 6.108 | 1.6 % | 3270 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.581 | 10.571 to 10.770 | 1.9 % | 1857 |  |
| decode-image/qr-wifi | featherqr-jit | 25.576 | 25.292 to 25.963 | 2.6 % | 777 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.655 | 25.446 to 25.699 | 1.0 % | 776 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.961 | 27.902 to 28.069 | 0.6 % | 711 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 25.604 | 25.540 to 25.671 | 0.5 % | 779 |  |
| decode-image/qr-wifi | rqrr-default | 2840.659 | 2839.559 to 2841.645 | 0.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 76.173 | 76.053 to 76.438 | 0.5 % | 261 |  |
| decode-image/qr-wifi | zxingcpp-net | 80.206 | 80.067 to 80.957 | 1.1 % | 245 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 80.494 | 80.136 to 81.438 | 1.6 % | 245 |  |
| decode-image/qr-wifi | zxing-net | 306.967 | 299.749 to 322.365 | 7.4 % | 62 |  |
| decode-image/qr-wifi | codeglyphx | 569.509 | 568.469 to 620.694 | 9.2 % | 32 |  |
| decode-image/qr-wifi | boofcv | 592.711 | 588.976 to 597.064 | 1.4 % | 169 |  |
| decode-image/qr-wifi | zxing-java | 157.803 | 156.049 to 158.735 | 1.7 % | 620 |  |
| decode-image/qr-wifi | quirc-default | 653.192 | 652.480 to 657.405 | 0.8 % | 30 |  |
| decode-image/qr-wifi | zbar | 1180.774 | 1180.437 to 1190.388 | 0.8 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 284.868 | 283.911 to 285.051 | 0.4 % | 70 |  |
| decode-image/qr-wifi | go-qr-default | 105.234 | 105.007 to 105.267 | 0.2 % | 189 |  |
| encode/microqr-numeric | featherqr-jit | 0.293 | 0.293 to 0.295 | 0.7 % | 61370 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.294 | 0.292 to 0.295 | 1.0 % | 61354 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.305 | 0.304 to 0.306 | 0.5 % | 59107 |  |
| encode/microqr-numeric | zxingcpp-default | 5.345 | 5.338 to 5.352 | 0.3 % | 3699 |  |
| encode/microqr-numeric | zint-default | 1.812 | 1.805 to 1.822 | 0.9 % | 10768 |  |
| encode/microqr-numeric | zxingcpp-net | 5.805 | 5.792 to 5.835 | 0.7 % | 3386 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.802 | 5.777 to 5.820 | 0.7 % | 3397 |  |
| encode/microqr-numeric | qrcoder | 2.210 | 2.204 to 2.229 | 1.1 % | 8771 |  |
| encode/microqr-numeric | codeglyphx | 3.586 | 3.581 to 3.609 | 0.8 % | 5615 |  |
| encode/microqr-numeric | libqrencode | 1.334 | 1.333 to 1.335 | 0.1 % | 14680 |  |
| encode/microqr-numeric | qrcode-default | 3.133 | 3.125 to 3.134 | 0.3 % | 6304 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.302 | 0.300 to 0.310 | 3.4 % | 61101 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.302 | 0.298 to 0.303 | 1.9 % | 61145 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.316 | 0.315 to 0.317 | 0.7 % | 57388 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.963 | 1.956 to 1.970 | 0.7 % | 9955 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.796 | 1.776 to 1.802 | 1.4 % | 10853 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.788 | 6.756 to 6.804 | 0.7 % | 2919 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.775 | 6.718 to 6.817 | 1.5 % | 2924 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.564 | 7.555 to 7.592 | 0.5 % | 2616 |  |
| decode-image/microqr-numeric | zxingcpp-default | 91.092 | 90.893 to 91.377 | 0.5 % | 218 |  |
| decode-image/microqr-numeric | zxingcpp-net | 93.577 | 93.421 to 93.720 | 0.3 % | 213 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 93.824 | 93.393 to 93.852 | 0.5 % | 212 |  |
| decode-image/microqr-numeric | codeglyphx | 118.864 | 118.658 to 119.916 | 1.1 % | 166 |  |
| decode-image/microqr-numeric | boofcv | 186.252 | 183.032 to 188.568 | 3.0 % | 515 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.370 | 0.369 to 0.372 | 0.6 % | 49756 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.369 | 0.367 to 0.370 | 0.7 % | 49489 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.379 | 0.377 to 0.380 | 0.8 % | 48169 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.208 | 6.191 to 6.212 | 0.3 % | 3190 |  |
| encode/microqr-alphanumeric | zint-default | 2.185 | 2.173 to 2.189 | 0.7 % | 8975 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.695 | 6.683 to 6.709 | 0.4 % | 2951 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.668 | 6.661 to 6.684 | 0.3 % | 2959 |  |
| encode/microqr-alphanumeric | qrcoder | 2.954 | 2.943 to 3.001 | 2.0 % | 6579 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.876 | 4.824 to 4.884 | 1.2 % | 4028 |  |
| encode/microqr-alphanumeric | libqrencode | 1.810 | 1.810 to 1.813 | 0.2 % | 10838 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.385 | 0.382 to 0.388 | 1.4 % | 47984 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.382 | 0.378 to 0.390 | 3.2 % | 48100 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.418 | 0.416 to 0.419 | 0.6 % | 44411 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.987 | 2.985 to 2.992 | 0.2 % | 6601 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.333 | 2.328 to 2.346 | 0.7 % | 8361 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.796 | 8.786 to 8.815 | 0.3 % | 2261 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.793 | 8.769 to 8.798 | 0.3 % | 2252 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.777 | 9.769 to 9.819 | 0.5 % | 2030 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 99.424 | 99.357 to 99.535 | 0.2 % | 200 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.038 | 101.894 to 102.231 | 0.3 % | 195 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 101.868 | 101.813 to 102.406 | 0.6 % | 194 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.834 | 156.315 to 157.428 | 0.7 % | 127 |  |
| decode-image/microqr-alphanumeric | boofcv | 242.678 | 241.827 to 242.917 | 0.4 % | 402 |  |
| encode/microqr-byte | featherqr-jit | 0.399 | 0.396 to 0.400 | 0.8 % | 46453 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.398 | 0.396 to 0.399 | 0.9 % | 46377 |  |
| encode/microqr-byte | featherqr-aot-default | 0.412 | 0.408 to 0.414 | 1.3 % | 44320 |  |
| encode/microqr-byte | zxingcpp-default | 6.597 | 6.588 to 6.604 | 0.2 % | 3002 |  |
| encode/microqr-byte | zint-default | 2.326 | 2.314 to 2.334 | 0.8 % | 8435 |  |
| encode/microqr-byte | zxingcpp-net | 7.096 | 7.083 to 7.107 | 0.3 % | 2782 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.108 | 7.069 to 7.122 | 0.7 % | 2780 |  |
| encode/microqr-byte | qrcoder | 3.863 | 3.844 to 3.870 | 0.7 % | 5092 |  |
| encode/microqr-byte | codeglyphx | 6.467 | 6.375 to 6.495 | 1.9 % | 3050 |  |
| encode/microqr-byte | libqrencode | 2.392 | 2.389 to 2.395 | 0.2 % | 8249 |  |
| encode/microqr-byte | qrcode-default | 5.149 | 5.138 to 5.253 | 2.2 % | 3785 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.477 | 0.472 to 0.480 | 1.6 % | 40320 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.474 | 0.470 to 0.480 | 2.0 % | 40331 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.501 | 0.501 to 0.502 | 0.2 % | 37488 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.110 | 3.102 to 3.116 | 0.5 % | 6348 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.356 | 3.343 to 3.363 | 0.6 % | 5860 |  |
| decode-image/microqr-byte | featherqr-jit | 8.586 | 8.547 to 8.655 | 1.3 % | 2313 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.571 | 8.552 to 8.580 | 0.3 % | 2322 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.565 | 9.546 to 9.619 | 0.8 % | 2067 |  |
| decode-image/microqr-byte | zxingcpp-default | 99.805 | 99.542 to 99.919 | 0.4 % | 199 |  |
| decode-image/microqr-byte | zxingcpp-net | 102.160 | 101.850 to 102.300 | 0.4 % | 195 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 102.017 | 101.725 to 102.230 | 0.5 % | 195 |  |
| decode-image/microqr-byte | codeglyphx | 198.357 | 196.832 to 199.470 | 1.3 % | 99 |  |
| decode-image/microqr-byte | boofcv | 249.539 | 249.112 to 260.619 | 4.6 % | 382 |  |
| encode/rmqr-numeric | featherqr-jit | 0.310 | 0.308 to 0.311 | 1.0 % | 57488 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.308 | 0.304 to 0.316 | 3.9 % | 57103 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.315 | 0.311 to 0.315 | 1.3 % | 57347 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.258 | 5.242 to 5.269 | 0.5 % | 3749 |  |
| encode/rmqr-numeric | zint-default | 1.617 | 1.613 to 1.633 | 1.3 % | 12012 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.724 | 5.678 to 5.771 | 1.6 % | 3425 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.698 | 5.679 to 5.737 | 1.0 % | 3448 |  |
| encode/rmqr-numeric | codeglyphx | 1.969 | 1.965 to 1.978 | 0.7 % | 9908 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.264 | 0.263 to 0.264 | 0.4 % | 65102 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.264 to 0.264 | 0.3 % | 65063 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.286 | 0.285 to 0.286 | 0.5 % | 62526 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.661 | 2.647 to 2.664 | 0.6 % | 7430 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.081 | 3.072 to 3.087 | 0.5 % | 6388 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.395 | 8.379 to 8.429 | 0.6 % | 2349 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.423 | 8.379 to 8.457 | 0.9 % | 2343 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.526 | 9.502 to 9.545 | 0.4 % | 2083 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 113.096 | 112.757 to 113.290 | 0.5 % | 176 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 115.457 | 115.402 to 115.534 | 0.1 % | 172 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 115.602 | 115.384 to 115.746 | 0.3 % | 172 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.515 | 0.513 to 0.522 | 1.7 % | 36138 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.515 | 0.514 to 0.517 | 0.7 % | 36360 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.513 | 0.512 to 0.518 | 1.1 % | 36226 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.481 | 10.427 to 10.498 | 0.7 % | 1893 |  |
| encode/rmqr-alphanumeric | zint-default | 4.015 | 3.984 to 4.023 | 1.0 % | 4929 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 10.988 | 10.937 to 11.007 | 0.6 % | 1803 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.980 | 10.957 to 10.988 | 0.3 % | 1806 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.016 | 4.983 to 5.024 | 0.8 % | 3947 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.481 | 0.479 to 0.481 | 0.5 % | 38078 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.479 | 0.478 to 0.480 | 0.4 % | 38036 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.497 | 0.496 to 0.498 | 0.4 % | 37769 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.274 | 6.247 to 6.285 | 0.6 % | 3168 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.486 | 8.474 to 8.506 | 0.4 % | 2335 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.457 | 14.443 to 14.566 | 0.9 % | 1366 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.454 | 14.406 to 14.609 | 1.4 % | 1365 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.748 | 16.690 to 16.768 | 0.5 % | 1187 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 223.027 | 222.803 to 223.162 | 0.2 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 227.512 | 227.008 to 228.426 | 0.6 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 227.709 | 226.841 to 227.952 | 0.5 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.492 | 1.487 to 1.494 | 0.5 % | 13058 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.494 | 1.476 to 1.501 | 1.6 % | 12971 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.541 | 1.533 to 1.559 | 1.7 % | 12514 |  |
| encode/rmqr-byte | zxingcpp-default | 32.905 | 32.843 to 32.981 | 0.4 % | 604 |  |
| encode/rmqr-byte | zint-default | 13.828 | 13.727 to 14.013 | 2.1 % | 1424 |  |
| encode/rmqr-byte | zxingcpp-net | 33.649 | 33.529 to 33.746 | 0.6 % | 585 |  |
| encode/rmqr-byte | zxingcpp-net-own | 33.620 | 33.547 to 33.911 | 1.1 % | 585 |  |
| encode/rmqr-byte | codeglyphx | 18.844 | 18.702 to 18.943 | 1.3 % | 1052 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.318 | 1.317 to 1.331 | 1.0 % | 14535 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.319 | 1.314 to 1.330 | 1.2 % | 14544 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.326 | 1.324 to 1.332 | 0.6 % | 14549 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.750 | 23.715 to 23.846 | 0.6 % | 836 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.617 | 35.553 to 35.668 | 0.3 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 41.167 | 41.084 to 41.301 | 0.5 % | 483 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 41.237 | 41.056 to 41.349 | 0.7 % | 484 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 47.700 | 47.669 to 47.867 | 0.4 % | 416 |  |
| decode-image/rmqr-byte | zxingcpp-default | 486.409 | 486.033 to 490.117 | 0.8 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 499.307 | 497.902 to 500.306 | 0.5 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 497.374 | 496.035 to 499.192 | 0.6 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.709 (1.00) | 1.700 (1.00) | 1.789 (1.05) | 26.273 (15.38) | 41.770 (24.44) | 19.054 (11.15) | 41.894 (24.52) | 41.935 (24.54) | 54.870 (32.11) | 18.526 (10.84) | 4.505 (2.64) | 71.744 (41.99) | 37.982 (22.23) | 17.458 (10.22) | 153.684 (89.94) | 73.335 (42.92) | 89.940 (52.63) | 13.520 (7.91) |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.453 (1.00) | 0.456 (1.01) | 0.472 (1.04) |  | 3.923 (8.67) |  |  |  | 2.310 (5.10) |  |  | 3.379 (7.46) | 1.937 (4.28) |  |  | 3.785 (8.36) |  |  | 22.074 (48.76) | 1.648 (3.64) |  |  |  |
| decode-image/qr-numeric | 18.130 (1.00) | 18.131 (1.00) | 19.468 (1.07) |  | 75.792 (4.18) |  | 79.186 (4.37) | 79.118 (4.36) | 177.803 (9.81) |  |  | 341.355 (18.83) | 95.252 (5.25) |  |  | 171.506 (9.46) |  | 70.747 (3.90) | 2021.349 (111.49) | 475.584 (26.23) | 18.096 (1.00) | 423.562 (23.36) | 699.638 (38.59) |
| encode/qr-alphanumeric | 2.257 (1.00) | 2.259 (1.00) | 2.352 (1.04) | 35.063 (15.54) | 68.727 (30.45) | 40.009 (17.73) | 70.211 (31.11) | 70.098 (31.06) | 107.712 (47.73) | 26.322 (11.66) | 5.672 (2.51) | 109.791 (48.65) | 77.980 (34.55) | 25.730 (11.40) | 235.600 (104.40) | 136.666 (60.56) | 162.321 (71.93) | 16.823 (7.45) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.573 (1.00) | 0.574 (1.00) | 0.600 (1.05) |  | 5.622 (9.81) |  |  |  | 4.031 (7.03) |  |  | 5.008 (8.73) | 3.306 (5.77) |  |  | 6.149 (10.72) |  |  | 46.140 (80.47) | 3.655 (6.37) |  |  |  |
| decode-image/qr-alphanumeric | 22.532 (1.00) | 22.600 (1.00) | 24.925 (1.11) |  | 61.192 (2.72) |  | 64.807 (2.88) | 65.006 (2.89) | 229.993 (10.21) |  |  | 448.404 (19.90) | 125.461 (5.57) |  |  | 226.980 (10.07) |  | 85.040 (3.77) | 2515.185 (111.63) | 590.346 (26.20) | 22.661 (1.01) | 505.793 (22.45) | 921.097 (40.88) |
| encode/qr-url | 2.819 (1.00) | 2.820 (1.00) | 2.866 (1.02) | 44.631 (15.83) | 102.001 (36.18) | 65.581 (23.26) | 104.224 (36.97) | 104.032 (36.90) | 168.117 (59.64) | 36.516 (12.95) | 5.930 (2.10) | 157.090 (55.73) | 121.815 (43.21) | 38.662 (13.71) | 334.018 (118.49) | 219.731 (77.95) | 281.259 (99.77) | 20.707 (7.35) |  |  |  |  |  |
| decode-matrix/qr-url | 0.686 (1.00) | 0.685 (1.00) | 0.743 (1.08) |  | 7.918 (11.54) |  |  |  | 7.621 (11.11) |  |  | 9.019 (13.15) | 6.259 (9.12) |  |  | 10.520 (15.34) |  |  | 101.356 (147.75) | 6.127 (8.93) |  |  |  |
| decode-image/qr-url | 27.364 (1.00) | 27.432 (1.00) | 30.079 (1.10) |  | 74.109 (2.71) |  | 78.426 (2.87) | 78.925 (2.88) | 305.021 (11.15) |  |  | 573.762 (20.97) | 159.052 (5.81) |  |  | 287.145 (10.49) |  | 105.025 (3.84) | 2860.017 (104.52) | 662.933 (24.23) | 27.470 (1.00) | 585.704 (21.40) | 1164.517 (42.56) |
| encode/qr-unicode | 3.164 (1.00) | 3.163 (1.00) | 3.306 (1.04) | 56.379 (17.82) | 144.778 (45.76) | 97.475 (30.81) | rejected | rejected | 236.966 (74.91) | 49.969 (15.80) | 6.749 (2.13) | 221.638 (70.06) | 176.517 (55.80) | 56.340 (17.81) | rejected | 322.137 (101.83) | 492.471 (155.67) | 25.125 (7.94) |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.923 (1.00) | 0.922 (1.00) | 0.990 (1.07) |  | 11.108 (12.04) |  |  |  | 13.124 (14.23) |  |  | 12.839 (13.92) | 10.849 (11.76) |  |  | 16.806 (18.22) |  |  | 187.141 (202.85) | 9.126 (9.89) |  |  |  |
| decode-image/qr-unicode | 30.347 (1.00) | 30.302 (1.00) | 33.270 (1.10) |  | 90.707 (2.99) |  | 96.743 (3.19) | 96.653 (3.18) | 375.899 (12.39) |  |  | 710.033 (23.40) | 197.406 (6.50) |  |  | 355.204 (11.70) |  | 124.075 (4.09) | 3194.475 (105.26) | 714.235 (23.54) | 30.287 (1.00) | 686.072 (22.61) | 1459.072 (48.08) |
| encode/qr-wifi | 2.714 (1.00) | 2.710 (1.00) | 2.763 (1.02) | 44.615 (16.44) | 102.590 (37.80) | 66.783 (24.61) | 104.880 (38.65) | 104.892 (38.65) | 167.966 (61.89) | 36.174 (13.33) | 6.061 (2.23) | 159.666 (58.83) | 120.999 (44.58) | 38.124 (14.05) | 332.995 (122.70) | 219.871 (81.02) | 296.738 (109.34) | 19.755 (7.28) |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.700 (1.00) | 0.700 (1.00) | 0.755 (1.08) |  | 7.988 (11.42) |  |  |  | 7.802 (11.15) |  |  | 7.987 (11.42) | 6.426 (9.18) |  |  | 10.581 (15.12) |  |  | 101.035 (144.41) | 6.066 (8.67) |  |  |  |
| decode-image/qr-wifi | 25.576 (1.00) | 25.655 (1.00) | 27.961 (1.09) |  | 76.173 (2.98) |  | 80.206 (3.14) | 80.494 (3.15) | 306.967 (12.00) |  |  | 569.509 (22.27) | 157.803 (6.17) |  |  | 284.868 (11.14) |  | 105.234 (4.11) | 2840.659 (111.07) | 653.192 (25.54) | 25.604 (1.00) | 592.711 (23.17) | 1180.774 (46.17) |
| encode/microqr-numeric | 0.293 (1.00) | 0.294 (1.00) | 0.305 (1.04) |  | 5.345 (18.25) | 1.812 (6.19) | 5.805 (19.82) | 5.802 (19.81) |  | 2.210 (7.55) |  | 3.586 (12.24) |  | 1.334 (4.55) | 3.133 (10.70) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.302 (1.00) | 0.302 (1.00) | 0.316 (1.05) |  | 1.963 (6.51) |  |  |  |  |  |  | 1.796 (5.95) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.788 (1.00) | 6.775 (1.00) | 7.564 (1.11) |  | 91.092 (13.42) |  | 93.577 (13.79) | 93.824 (13.82) |  |  |  | 118.864 (17.51) |  |  |  |  |  |  |  |  |  | 186.252 (27.44) |  |
| encode/microqr-alphanumeric | 0.370 (1.00) | 0.369 (1.00) | 0.379 (1.02) |  | 6.208 (16.78) | 2.185 (5.91) | 6.695 (18.10) | 6.668 (18.02) |  | 2.954 (7.98) |  | 4.876 (13.18) |  | 1.810 (4.89) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.385 (1.00) | 0.382 (0.99) | 0.418 (1.09) |  | 2.987 (7.76) |  |  |  |  |  |  | 2.333 (6.06) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.796 (1.00) | 8.793 (1.00) | 9.777 (1.11) |  | 99.424 (11.30) |  | 102.038 (11.60) | 101.868 (11.58) |  |  |  | 156.834 (17.83) |  |  |  |  |  |  |  |  |  | 242.678 (27.59) |  |
| encode/microqr-byte | 0.399 (1.00) | 0.398 (1.00) | 0.412 (1.03) |  | 6.597 (16.52) | 2.326 (5.83) | 7.096 (17.77) | 7.108 (17.80) |  | 3.863 (9.68) |  | 6.467 (16.20) |  | 2.392 (5.99) | 5.149 (12.90) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.477 (1.00) | 0.474 (0.99) | 0.501 (1.05) |  | 3.110 (6.52) |  |  |  |  |  |  | 3.356 (7.03) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.586 (1.00) | 8.571 (1.00) | 9.565 (1.11) |  | 99.805 (11.62) |  | 102.160 (11.90) | 102.017 (11.88) |  |  |  | 198.357 (23.10) |  |  |  |  |  |  |  |  |  | 249.539 (29.06) |  |
| encode/rmqr-numeric | 0.310 (1.00) | 0.308 (0.99) | 0.315 (1.02) |  | 5.258 (16.99) | 1.617 (5.22) | 5.724 (18.49) | 5.698 (18.41) |  |  |  | 1.969 (6.36) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.264 (1.00) | 0.264 (1.00) | 0.286 (1.08) |  | 2.661 (10.08) |  |  |  |  |  |  | 3.081 (11.67) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.395 (1.00) | 8.423 (1.00) | 9.526 (1.13) |  | 113.096 (13.47) |  | 115.457 (13.75) | 115.602 (13.77) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.515 (1.00) | 0.515 (1.00) | 0.513 (0.99) |  | 10.481 (20.34) | 4.015 (7.79) | 10.988 (21.32) | 10.980 (21.31) |  |  |  | 5.016 (9.73) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.481 (1.00) | 0.479 (1.00) | 0.497 (1.03) |  | 6.274 (13.06) |  |  |  |  |  |  | 8.486 (17.66) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.457 (1.00) | 14.454 (1.00) | 16.748 (1.16) |  | 223.027 (15.43) |  | 227.512 (15.74) | 227.709 (15.75) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.492 (1.00) | 1.494 (1.00) | 1.541 (1.03) |  | 32.905 (22.05) | 13.828 (9.27) | 33.649 (22.55) | 33.620 (22.53) |  |  |  | 18.844 (12.63) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.318 (1.00) | 1.319 (1.00) | 1.326 (1.01) |  | 23.750 (18.02) |  |  |  |  |  |  | 35.617 (27.02) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 41.167 (1.00) | 41.237 (1.00) | 47.700 (1.16) |  | 486.409 (11.82) |  | 499.307 (12.13) | 497.374 (12.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
