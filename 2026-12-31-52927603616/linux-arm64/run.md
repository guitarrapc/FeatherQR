5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-aot-default | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-arm64 | nativeaot default | vector128 vectorByteCount=16 advSimd dp |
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
| featherqr-jit-fast | FeatherQR Fast 2.0.0-rc.3 | .NET 10.0.16 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.713 | 1.705 to 1.725 | 1.2 % | 11397 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.705 | 1.700 to 1.716 | 0.9 % | 11447 |  |
| encode/qr-numeric | featherqr-aot-default | 1.788 | 1.776 to 1.798 | 1.2 % | 10934 |  |
| encode/qr-numeric | fast_qr-default | 26.289 | 26.209 to 26.404 | 0.7 % | 757 |  |
| encode/qr-numeric | zxingcpp-default | 41.901 | 41.559 to 42.164 | 1.4 % | 472 |  |
| encode/qr-numeric | zint-default | 18.847 | 18.670 to 18.978 | 1.6 % | 1041 |  |
| encode/qr-numeric | zxingcpp-net | 41.947 | 41.705 to 42.315 | 1.5 % | 470 |  |
| encode/qr-numeric | zxingcpp-net-own | 42.038 | 41.969 to 42.184 | 0.5 % | 472 |  |
| encode/qr-numeric | zxing-net | 55.296 | 54.721 to 55.909 | 2.1 % | 357 |  |
| encode/qr-numeric | qrcoder | 18.487 | 18.387 to 18.533 | 0.8 % | 1074 |  |
| encode/qr-numeric | qrcodegenerator | 4.505 | 4.492 to 4.521 | 0.6 % | 4377 |  |
| encode/qr-numeric | codeglyphx | 71.305 | 69.934 to 71.591 | 2.3 % | 278 |  |
| encode/qr-numeric | zxing-java | 36.402 | 35.710 to 38.920 | 8.8 % | 2557 |  |
| encode/qr-numeric | libqrencode | 17.431 | 17.414 to 17.507 | 0.5 % | 1137 |  |
| encode/qr-numeric | qrcode-default | 153.556 | 153.394 to 153.803 | 0.3 % | 130 |  |
| encode/qr-numeric | gozxing-default | 72.969 | 72.729 to 73.903 | 1.6 % | 272 |  |
| encode/qr-numeric | go-qrcode-default | 91.271 | 89.355 to 91.819 | 2.7 % | 219 |  |
| encode/qr-numeric | go-qr-default | 13.375 | 13.285 to 13.408 | 0.9 % | 1483 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.455 | 0.450 to 0.457 | 1.5 % | 40853 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.454 | 0.450 to 0.457 | 1.6 % | 40619 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.472 | 0.470 to 0.473 | 0.7 % | 39133 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.069 | 22.051 to 22.081 | 0.1 % | 904 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.917 | 3.910 to 3.936 | 0.7 % | 5040 |  |
| decode-matrix/qr-numeric | zxing-net | 2.325 | 2.309 to 2.355 | 2.0 % | 8297 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.370 | 3.362 to 3.388 | 0.8 % | 5777 |  |
| decode-matrix/qr-numeric | zxing-java | 1.940 | 1.814 to 1.955 | 7.3 % | 50560 |  |
| decode-matrix/qr-numeric | quirc-default | 1.649 | 1.646 to 1.656 | 0.6 % | 11776 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.751 | 3.740 to 3.805 | 1.7 % | 5215 |  |
| decode-image/qr-numeric | featherqr-jit | 18.089 | 18.042 to 18.151 | 0.6 % | 1100 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 18.140 | 17.922 to 18.194 | 1.5 % | 1098 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.489 | 19.461 to 19.499 | 0.2 % | 1023 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 18.084 | 18.071 to 18.139 | 0.4 % | 1100 |  |
| decode-image/qr-numeric | rqrr-default | 2020.497 | 2020.273 to 2021.443 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 75.692 | 75.652 to 75.793 | 0.2 % | 263 |  |
| decode-image/qr-numeric | zxingcpp-net | 78.893 | 78.780 to 79.309 | 0.7 % | 251 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 79.275 | 78.727 to 79.494 | 1.0 % | 251 |  |
| decode-image/qr-numeric | zxing-net | 178.637 | 175.297 to 187.559 | 6.9 % | 106 |  |
| decode-image/qr-numeric | codeglyphx | 340.873 | 340.311 to 341.387 | 0.3 % | 58 |  |
| decode-image/qr-numeric | boofcv | 414.784 | 407.844 to 423.928 | 3.9 % | 234 |  |
| decode-image/qr-numeric | zxing-java | 95.014 | 92.867 to 95.238 | 2.5 % | 1031 |  |
| decode-image/qr-numeric | quirc-default | 475.548 | 475.485 to 476.642 | 0.2 % | 41 |  |
| decode-image/qr-numeric | zbar | 698.271 | 697.929 to 698.754 | 0.1 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.222 | 171.025 to 171.310 | 0.2 % | 116 |  |
| decode-image/qr-numeric | go-qr-default | 70.654 | 70.628 to 70.693 | 0.1 % | 282 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.261 | 2.257 to 2.267 | 0.4 % | 8674 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.260 | 2.252 to 2.270 | 0.8 % | 8660 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.350 | 2.339 to 2.352 | 0.6 % | 8378 |  |
| encode/qr-alphanumeric | fast_qr-default | 35.085 | 35.048 to 35.123 | 0.2 % | 568 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.701 | 68.413 to 69.128 | 1.0 % | 289 |  |
| encode/qr-alphanumeric | zint-default | 39.790 | 39.753 to 40.127 | 0.9 % | 496 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.904 | 69.803 to 70.136 | 0.5 % | 284 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 70.078 | 69.898 to 70.157 | 0.4 % | 283 |  |
| encode/qr-alphanumeric | zxing-net | 108.665 | 107.967 to 110.192 | 2.0 % | 180 |  |
| encode/qr-alphanumeric | qrcoder | 26.311 | 26.171 to 27.250 | 4.1 % | 732 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.684 | 5.646 to 5.708 | 1.1 % | 3474 |  |
| encode/qr-alphanumeric | codeglyphx | 111.499 | 110.463 to 113.678 | 2.9 % | 174 |  |
| encode/qr-alphanumeric | zxing-java | 77.363 | 76.787 to 78.027 | 1.6 % | 1275 |  |
| encode/qr-alphanumeric | libqrencode | 25.807 | 25.652 to 26.059 | 1.6 % | 762 |  |
| encode/qr-alphanumeric | qrcode-default | 235.527 | 235.240 to 236.014 | 0.3 % | 84 |  |
| encode/qr-alphanumeric | gozxing-default | 135.920 | 134.798 to 137.580 | 2.0 % | 146 |  |
| encode/qr-alphanumeric | go-qrcode-default | 167.160 | 160.681 to 170.587 | 5.9 % | 117 |  |
| encode/qr-alphanumeric | go-qr-default | 16.589 | 16.506 to 16.779 | 1.6 % | 1186 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.573 | 0.571 to 0.577 | 1.1 % | 32746 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.572 | 0.568 to 0.574 | 0.9 % | 32739 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.600 | 0.600 to 0.606 | 1.0 % | 31217 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.154 | 46.106 to 46.171 | 0.1 % | 433 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.619 | 5.611 to 5.628 | 0.3 % | 3533 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.041 | 4.018 to 4.058 | 1.0 % | 4838 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.993 | 4.986 to 5.001 | 0.3 % | 3939 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.323 | 3.321 to 3.381 | 1.8 % | 29306 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.655 | 3.646 to 3.683 | 1.0 % | 5389 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.144 | 6.081 to 6.184 | 1.7 % | 3216 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.575 | 22.521 to 22.679 | 0.7 % | 882 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.639 | 22.535 to 22.660 | 0.5 % | 881 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.927 | 24.894 to 24.975 | 0.3 % | 799 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 22.533 | 22.513 to 22.692 | 0.8 % | 883 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2514.146 | 2514.023 to 2514.942 | 0.0 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 61.146 | 61.099 to 61.223 | 0.2 % | 326 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 64.836 | 64.671 to 65.072 | 0.6 % | 306 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 65.125 | 64.588 to 65.374 | 1.2 % | 304 |  |
| decode-image/qr-alphanumeric | zxing-net | 232.967 | 228.731 to 242.851 | 6.1 % | 81 |  |
| decode-image/qr-alphanumeric | codeglyphx | 448.201 | 447.003 to 486.213 | 8.7 % | 41 |  |
| decode-image/qr-alphanumeric | boofcv | 505.283 | 486.753 to 512.125 | 5.0 % | 195 |  |
| decode-image/qr-alphanumeric | zxing-java | 125.385 | 122.680 to 126.151 | 2.8 % | 779 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.111 | 590.066 to 590.172 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 920.245 | 916.989 to 921.906 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 226.343 | 225.941 to 226.615 | 0.3 % | 88 |  |
| decode-image/qr-alphanumeric | go-qr-default | 84.916 | 84.886 to 85.026 | 0.2 % | 234 |  |
| encode/qr-url | featherqr-jit | 2.813 | 2.811 to 2.819 | 0.3 % | 6995 |  |
| encode/qr-url | featherqr-jit-noavx | 2.815 | 2.812 to 2.824 | 0.4 % | 7020 |  |
| encode/qr-url | featherqr-aot-default | 2.862 | 2.856 to 2.874 | 0.6 % | 6881 |  |
| encode/qr-url | fast_qr-default | 44.577 | 44.455 to 44.596 | 0.3 % | 448 |  |
| encode/qr-url | zxingcpp-default | 101.976 | 101.800 to 102.452 | 0.6 % | 194 |  |
| encode/qr-url | zint-default | 65.418 | 65.197 to 65.937 | 1.1 % | 303 |  |
| encode/qr-url | zxingcpp-net | 104.065 | 103.888 to 104.141 | 0.2 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 104.100 | 103.737 to 104.378 | 0.6 % | 191 |  |
| encode/qr-url | zxing-net | 167.890 | 164.954 to 169.293 | 2.6 % | 115 |  |
| encode/qr-url | qrcoder | 35.918 | 35.854 to 36.917 | 3.0 % | 542 |  |
| encode/qr-url | qrcodegenerator | 5.925 | 5.915 to 5.932 | 0.3 % | 3342 |  |
| encode/qr-url | codeglyphx | 157.599 | 154.154 to 160.680 | 4.1 % | 121 |  |
| encode/qr-url | zxing-java | 121.927 | 119.723 to 122.327 | 2.1 % | 813 |  |
| encode/qr-url | libqrencode | 38.331 | 38.230 to 38.603 | 1.0 % | 514 |  |
| encode/qr-url | qrcode-default | 332.884 | 332.840 to 333.883 | 0.3 % | 59 |  |
| encode/qr-url | gozxing-default | 216.473 | 214.442 to 216.893 | 1.1 % | 91 |  |
| encode/qr-url | go-qrcode-default | 290.909 | 279.880 to 296.833 | 5.8 % | 67 |  |
| encode/qr-url | go-qr-default | 20.368 | 20.158 to 20.624 | 2.3 % | 969 |  |
| decode-matrix/qr-url | featherqr-jit | 0.688 | 0.685 to 0.696 | 1.6 % | 27306 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.688 | 0.682 to 0.694 | 1.8 % | 27373 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.744 | 0.742 to 0.744 | 0.4 % | 25615 |  |
| decode-matrix/qr-url | rqrr-default | 101.302 | 101.265 to 101.357 | 0.1 % | 197 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.913 | 7.910 to 7.917 | 0.1 % | 2516 |  |
| decode-matrix/qr-url | zxing-net | 7.618 | 7.610 to 7.702 | 1.2 % | 2556 |  |
| decode-matrix/qr-url | codeglyphx | 9.018 | 8.999 to 9.026 | 0.3 % | 2193 |  |
| decode-matrix/qr-url | zxing-java | 6.271 | 6.244 to 6.329 | 1.4 % | 15569 |  |
| decode-matrix/qr-url | quirc-default | 6.112 | 6.078 to 6.122 | 0.7 % | 3248 |  |
| decode-matrix/qr-url | gozxing-default | 10.470 | 10.454 to 10.496 | 0.4 % | 1894 |  |
| decode-image/qr-url | featherqr-jit | 27.385 | 27.310 to 27.496 | 0.7 % | 725 |  |
| decode-image/qr-url | featherqr-jit-noavx | 27.392 | 27.295 to 27.484 | 0.7 % | 726 |  |
| decode-image/qr-url | featherqr-aot-default | 30.039 | 30.026 to 30.060 | 0.1 % | 664 |  |
| decode-image/qr-url | featherqr-jit-fast | 27.413 | 27.300 to 27.773 | 1.7 % | 726 |  |
| decode-image/qr-url | rqrr-default | 2859.994 | 2859.082 to 2860.667 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 74.090 | 74.015 to 74.181 | 0.2 % | 269 |  |
| decode-image/qr-url | zxingcpp-net | 78.323 | 78.181 to 78.582 | 0.5 % | 253 |  |
| decode-image/qr-url | zxingcpp-net-own | 78.396 | 78.029 to 79.960 | 2.5 % | 249 |  |
| decode-image/qr-url | zxing-net | 302.853 | 301.623 to 306.143 | 1.5 % | 65 |  |
| decode-image/qr-url | codeglyphx | 572.328 | 570.659 to 618.613 | 8.4 % | 32 |  |
| decode-image/qr-url | boofcv | 576.690 | 553.886 to 581.152 | 4.7 % | 174 |  |
| decode-image/qr-url | zxing-java | 159.476 | 158.730 to 159.901 | 0.7 % | 615 |  |
| decode-image/qr-url | quirc-default | 662.897 | 662.328 to 663.376 | 0.2 % | 30 |  |
| decode-image/qr-url | zbar | 1157.127 | 1155.991 to 1164.673 | 0.8 % | 17 |  |
| decode-image/qr-url | gozxing-default | 285.923 | 285.803 to 286.260 | 0.2 % | 69 |  |
| decode-image/qr-url | go-qr-default | 104.967 | 104.862 to 105.180 | 0.3 % | 189 |  |
| encode/qr-unicode | featherqr-jit | 3.163 | 3.160 to 3.168 | 0.3 % | 6240 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.163 | 3.161 to 3.170 | 0.3 % | 6243 |  |
| encode/qr-unicode | featherqr-aot-default | 3.313 | 3.309 to 3.319 | 0.3 % | 5959 |  |
| encode/qr-unicode | fast_qr-default | 56.366 | 56.335 to 56.380 | 0.1 % | 354 |  |
| encode/qr-unicode | zxingcpp-default | 144.571 | 144.513 to 144.819 | 0.2 % | 137 |  |
| encode/qr-unicode | zint-default | 97.414 | 97.311 to 97.936 | 0.6 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 238.090 | 234.469 to 242.145 | 3.2 % | 81 |  |
| encode/qr-unicode | qrcoder | 49.821 | 49.506 to 50.334 | 1.7 % | 397 |  |
| encode/qr-unicode | qrcodegenerator | 6.709 | 6.685 to 6.744 | 0.9 % | 2943 |  |
| encode/qr-unicode | codeglyphx | 222.074 | 220.526 to 222.610 | 0.9 % | 88 |  |
| encode/qr-unicode | zxing-java | 175.819 | 175.592 to 183.605 | 4.6 % | 543 |  |
| encode/qr-unicode | libqrencode | 56.134 | 56.094 to 56.525 | 0.8 % | 352 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 317.690 | 314.970 to 318.764 | 1.2 % | 62 |  |
| encode/qr-unicode | go-qrcode-default | 500.575 | 489.257 to 508.467 | 3.8 % | 39 |  |
| encode/qr-unicode | go-qr-default | 25.112 | 24.949 to 25.292 | 1.4 % | 792 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.922 | 0.921 to 0.927 | 0.7 % | 20751 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.925 | 0.920 to 0.928 | 0.9 % | 20794 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.991 | 0.990 to 0.992 | 0.2 % | 19447 |  |
| decode-matrix/qr-unicode | rqrr-default | 187.130 | 187.093 to 187.261 | 0.1 % | 106 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 11.100 | 11.084 to 11.112 | 0.3 % | 1795 |  |
| decode-matrix/qr-unicode | zxing-net | 13.085 | 13.078 to 13.135 | 0.4 % | 1505 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.830 | 12.682 to 12.837 | 1.2 % | 1546 |  |
| decode-matrix/qr-unicode | zxing-java | 10.856 | 10.745 to 10.868 | 1.1 % | 9075 |  |
| decode-matrix/qr-unicode | quirc-default | 9.153 | 9.143 to 9.200 | 0.6 % | 2165 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.775 | 16.744 to 16.797 | 0.3 % | 1187 |  |
| decode-image/qr-unicode | featherqr-jit | 30.300 | 30.263 to 30.451 | 0.6 % | 656 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 30.325 | 30.269 to 30.358 | 0.3 % | 657 |  |
| decode-image/qr-unicode | featherqr-aot-default | 33.216 | 33.179 to 33.269 | 0.3 % | 600 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 30.203 | 30.000 to 30.440 | 1.5 % | 657 |  |
| decode-image/qr-unicode | rqrr-default | 3191.414 | 3190.534 to 3192.468 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 90.546 | 90.386 to 90.709 | 0.4 % | 220 |  |
| decode-image/qr-unicode | zxingcpp-net | 96.983 | 96.494 to 97.463 | 1.0 % | 204 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 96.350 | 96.048 to 97.254 | 1.3 % | 204 |  |
| decode-image/qr-unicode | zxing-net | 379.109 | 373.960 to 394.973 | 5.5 % | 50 |  |
| decode-image/qr-unicode | codeglyphx | 714.778 | 708.420 to 777.946 | 9.7 % | 25 |  |
| decode-image/qr-unicode | boofcv | 677.287 | 673.518 to 680.272 | 1.0 % | 147 |  |
| decode-image/qr-unicode | zxing-java | 196.603 | 196.491 to 198.347 | 0.9 % | 494 |  |
| decode-image/qr-unicode | quirc-default | 714.443 | 714.269 to 714.629 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1458.741 | 1451.522 to 1467.084 | 1.1 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 355.452 | 354.783 to 356.007 | 0.3 % | 56 |  |
| decode-image/qr-unicode | go-qr-default | 123.942 | 123.845 to 124.209 | 0.3 % | 160 |  |
| encode/qr-wifi | featherqr-jit | 2.711 | 2.707 to 2.719 | 0.4 % | 7239 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.712 | 2.707 to 2.717 | 0.4 % | 7249 |  |
| encode/qr-wifi | featherqr-aot-default | 2.774 | 2.756 to 2.782 | 1.0 % | 7099 |  |
| encode/qr-wifi | fast_qr-default | 44.602 | 44.509 to 44.668 | 0.4 % | 446 |  |
| encode/qr-wifi | zxingcpp-default | 102.434 | 102.220 to 102.977 | 0.7 % | 194 |  |
| encode/qr-wifi | zint-default | 66.882 | 66.512 to 67.228 | 1.1 % | 295 |  |
| encode/qr-wifi | zxingcpp-net | 104.591 | 104.185 to 104.909 | 0.7 % | 189 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.889 | 104.546 to 105.195 | 0.6 % | 189 |  |
| encode/qr-wifi | zxing-net | 168.621 | 163.377 to 170.120 | 4.0 % | 115 |  |
| encode/qr-wifi | qrcoder | 35.932 | 35.889 to 35.979 | 0.3 % | 553 |  |
| encode/qr-wifi | qrcodegenerator | 6.058 | 6.028 to 6.066 | 0.6 % | 3271 |  |
| encode/qr-wifi | codeglyphx | 157.645 | 157.406 to 158.135 | 0.5 % | 123 |  |
| encode/qr-wifi | zxing-java | 120.361 | 120.199 to 121.146 | 0.8 % | 824 |  |
| encode/qr-wifi | libqrencode | 38.055 | 37.942 to 38.303 | 0.9 % | 518 |  |
| encode/qr-wifi | qrcode-default | 332.615 | 332.559 to 334.361 | 0.5 % | 59 |  |
| encode/qr-wifi | gozxing-default | 216.067 | 215.030 to 217.338 | 1.1 % | 92 |  |
| encode/qr-wifi | go-qrcode-default | 291.350 | 285.868 to 292.401 | 2.2 % | 68 |  |
| encode/qr-wifi | go-qr-default | 20.009 | 19.891 to 20.575 | 3.4 % | 995 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.700 | 0.696 to 0.703 | 1.0 % | 27028 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.696 | 0.691 to 0.701 | 1.5 % | 27187 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.756 | 0.753 to 0.757 | 0.6 % | 25170 |  |
| decode-matrix/qr-wifi | rqrr-default | 101.006 | 100.950 to 101.040 | 0.1 % | 197 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.981 | 7.976 to 7.996 | 0.2 % | 2491 |  |
| decode-matrix/qr-wifi | zxing-net | 7.798 | 7.790 to 7.812 | 0.3 % | 2521 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.971 | 7.967 to 7.979 | 0.2 % | 2477 |  |
| decode-matrix/qr-wifi | zxing-java | 6.436 | 6.365 to 6.515 | 2.3 % | 15140 |  |
| decode-matrix/qr-wifi | quirc-default | 6.054 | 6.037 to 6.078 | 0.7 % | 3270 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.545 | 10.539 to 10.571 | 0.3 % | 1886 |  |
| decode-image/qr-wifi | featherqr-jit | 25.626 | 25.549 to 25.659 | 0.4 % | 768 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.612 | 25.478 to 25.712 | 0.9 % | 779 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.874 | 27.847 to 27.899 | 0.2 % | 715 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 25.635 | 25.483 to 25.729 | 1.0 % | 779 |  |
| decode-image/qr-wifi | rqrr-default | 2840.053 | 2839.629 to 2840.587 | 0.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 76.071 | 76.001 to 76.449 | 0.6 % | 261 |  |
| decode-image/qr-wifi | zxingcpp-net | 80.276 | 80.010 to 80.434 | 0.5 % | 247 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 80.762 | 80.049 to 80.969 | 1.1 % | 246 |  |
| decode-image/qr-wifi | zxing-net | 303.813 | 301.659 to 308.006 | 2.1 % | 65 |  |
| decode-image/qr-wifi | codeglyphx | 568.420 | 566.746 to 571.099 | 0.8 % | 34 |  |
| decode-image/qr-wifi | boofcv | 578.121 | 568.478 to 582.058 | 2.3 % | 169 |  |
| decode-image/qr-wifi | zxing-java | 158.226 | 157.771 to 158.598 | 0.5 % | 620 |  |
| decode-image/qr-wifi | quirc-default | 654.926 | 653.986 to 656.873 | 0.4 % | 30 |  |
| decode-image/qr-wifi | zbar | 1185.259 | 1178.859 to 1191.425 | 1.1 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 283.849 | 283.456 to 284.088 | 0.2 % | 70 |  |
| decode-image/qr-wifi | go-qr-default | 104.949 | 104.899 to 105.009 | 0.1 % | 190 |  |
| encode/microqr-numeric | featherqr-jit | 0.292 | 0.291 to 0.293 | 0.9 % | 61503 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.292 | 0.291 to 0.294 | 1.1 % | 61640 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.305 | 0.305 to 0.306 | 0.4 % | 59097 |  |
| encode/microqr-numeric | zxingcpp-default | 5.336 | 5.316 to 5.349 | 0.6 % | 3697 |  |
| encode/microqr-numeric | zint-default | 1.802 | 1.800 to 1.808 | 0.4 % | 10860 |  |
| encode/microqr-numeric | zxingcpp-net | 5.804 | 5.786 to 5.841 | 1.0 % | 3382 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.798 | 5.785 to 5.810 | 0.4 % | 3402 |  |
| encode/microqr-numeric | qrcoder | 2.213 | 2.199 to 2.229 | 1.4 % | 8805 |  |
| encode/microqr-numeric | codeglyphx | 3.586 | 3.561 to 3.593 | 0.9 % | 5629 |  |
| encode/microqr-numeric | libqrencode | 1.334 | 1.334 to 1.335 | 0.1 % | 14685 |  |
| encode/microqr-numeric | qrcode-default | 3.136 | 3.126 to 3.141 | 0.5 % | 6294 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.299 | 0.298 to 0.307 | 3.2 % | 61301 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.300 | 0.296 to 0.304 | 2.7 % | 60902 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.315 | 0.314 to 0.316 | 0.5 % | 57479 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.960 | 1.959 to 1.971 | 0.6 % | 9966 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.795 | 1.790 to 1.815 | 1.3 % | 10791 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.763 | 6.758 to 6.795 | 0.5 % | 2929 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.785 | 6.752 to 6.790 | 0.6 % | 2925 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.582 | 7.566 to 7.585 | 0.3 % | 2620 |  |
| decode-image/microqr-numeric | zxingcpp-default | 91.237 | 91.128 to 91.611 | 0.5 % | 218 |  |
| decode-image/microqr-numeric | zxingcpp-net | 93.589 | 93.378 to 93.774 | 0.4 % | 212 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 93.572 | 93.387 to 93.799 | 0.4 % | 212 |  |
| decode-image/microqr-numeric | codeglyphx | 118.857 | 118.693 to 119.750 | 0.9 % | 168 |  |
| decode-image/microqr-numeric | boofcv | 182.723 | 180.641 to 186.040 | 3.0 % | 527 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.369 | 0.368 to 0.371 | 0.7 % | 49675 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.368 | 0.368 to 0.369 | 0.3 % | 49612 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.377 | 0.377 to 0.379 | 0.8 % | 48368 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.216 | 6.202 to 6.220 | 0.3 % | 3184 |  |
| encode/microqr-alphanumeric | zint-default | 2.180 | 2.170 to 2.333 | 7.5 % | 8427 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.667 | 6.647 to 6.679 | 0.5 % | 2959 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.673 | 6.641 to 6.688 | 0.7 % | 2955 |  |
| encode/microqr-alphanumeric | qrcoder | 2.970 | 2.943 to 2.987 | 1.5 % | 6558 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.849 | 4.800 to 4.862 | 1.3 % | 4054 |  |
| encode/microqr-alphanumeric | libqrencode | 1.810 | 1.809 to 1.813 | 0.2 % | 10861 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.381 | 0.380 to 0.389 | 2.4 % | 48142 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.381 | 0.377 to 0.386 | 2.3 % | 48116 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.418 | 0.417 to 0.418 | 0.2 % | 44474 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.986 | 2.982 to 2.992 | 0.3 % | 6614 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.332 | 2.329 to 2.341 | 0.5 % | 8410 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.796 | 8.771 to 8.990 | 2.5 % | 2265 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.791 | 8.770 to 8.807 | 0.4 % | 2265 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.781 | 9.777 to 9.811 | 0.3 % | 2027 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 99.360 | 99.256 to 99.550 | 0.3 % | 200 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 102.083 | 101.592 to 102.277 | 0.7 % | 195 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 101.821 | 101.373 to 101.867 | 0.5 % | 195 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.844 | 156.100 to 157.158 | 0.7 % | 125 |  |
| decode-image/microqr-alphanumeric | boofcv | 230.540 | 228.415 to 234.161 | 2.5 % | 412 |  |
| encode/microqr-byte | featherqr-jit | 0.396 | 0.395 to 0.400 | 1.3 % | 46062 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.397 | 0.395 to 0.399 | 1.0 % | 46448 |  |
| encode/microqr-byte | featherqr-aot-default | 0.412 | 0.409 to 0.413 | 1.0 % | 44621 |  |
| encode/microqr-byte | zxingcpp-default | 6.602 | 6.588 to 6.615 | 0.4 % | 2998 |  |
| encode/microqr-byte | zint-default | 2.328 | 2.322 to 2.331 | 0.4 % | 8441 |  |
| encode/microqr-byte | zxingcpp-net | 7.083 | 7.080 to 7.098 | 0.2 % | 2790 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.108 | 7.096 to 7.123 | 0.4 % | 2775 |  |
| encode/microqr-byte | qrcoder | 3.860 | 3.841 to 3.870 | 0.8 % | 5088 |  |
| encode/microqr-byte | codeglyphx | 6.459 | 6.370 to 6.680 | 4.8 % | 2979 |  |
| encode/microqr-byte | libqrencode | 2.392 | 2.391 to 2.395 | 0.2 % | 8244 |  |
| encode/microqr-byte | qrcode-default | 5.143 | 5.134 to 5.150 | 0.3 % | 3854 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.478 | 0.474 to 0.480 | 1.3 % | 40539 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.477 | 0.472 to 0.477 | 1.3 % | 40595 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.501 | 0.500 to 0.502 | 0.3 % | 37509 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.103 | 3.098 to 3.114 | 0.5 % | 6361 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.352 | 3.342 to 3.373 | 0.9 % | 5886 |  |
| decode-image/microqr-byte | featherqr-jit | 8.584 | 8.559 to 8.617 | 0.7 % | 2314 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.567 | 8.550 to 8.602 | 0.6 % | 2316 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.542 | 9.537 to 9.592 | 0.6 % | 2072 |  |
| decode-image/microqr-byte | zxingcpp-default | 99.849 | 99.580 to 99.958 | 0.4 % | 200 |  |
| decode-image/microqr-byte | zxingcpp-net | 101.980 | 101.963 to 102.590 | 0.6 % | 194 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 101.882 | 101.591 to 102.313 | 0.7 % | 195 |  |
| decode-image/microqr-byte | codeglyphx | 198.042 | 196.263 to 198.199 | 1.0 % | 100 |  |
| decode-image/microqr-byte | boofcv | 239.615 | 238.312 to 249.134 | 4.5 % | 405 |  |
| encode/rmqr-numeric | featherqr-jit | 0.311 | 0.306 to 0.316 | 3.1 % | 56955 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.310 | 0.309 to 0.313 | 1.3 % | 57312 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.312 | 0.310 to 0.313 | 0.7 % | 57674 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.256 | 5.249 to 5.265 | 0.3 % | 3752 |  |
| encode/rmqr-numeric | zint-default | 1.628 | 1.609 to 1.674 | 4.0 % | 11745 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.718 | 5.676 to 5.751 | 1.3 % | 3438 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.706 | 5.669 to 5.741 | 1.3 % | 3444 |  |
| encode/rmqr-numeric | codeglyphx | 1.966 | 1.960 to 1.972 | 0.6 % | 9949 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.264 | 0.263 to 0.265 | 0.8 % | 65046 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.264 to 0.265 | 0.4 % | 65084 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.285 | 0.284 to 0.285 | 0.4 % | 62819 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.658 | 2.647 to 2.660 | 0.5 % | 7430 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.072 | 3.069 to 3.080 | 0.3 % | 6407 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.447 | 8.406 to 8.458 | 0.6 % | 2357 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.430 | 8.395 to 8.467 | 0.9 % | 2364 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.534 | 9.471 to 9.567 | 1.0 % | 2076 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 113.000 | 112.486 to 113.182 | 0.6 % | 176 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 115.327 | 115.063 to 115.468 | 0.4 % | 172 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 115.370 | 115.261 to 115.676 | 0.4 % | 172 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.512 | 0.511 to 0.514 | 0.7 % | 36410 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.510 | 0.508 to 0.516 | 1.6 % | 36203 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.515 | 0.512 to 0.517 | 0.9 % | 36262 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.460 | 10.435 to 10.477 | 0.4 % | 1899 |  |
| encode/rmqr-alphanumeric | zint-default | 3.983 | 3.977 to 4.012 | 0.9 % | 4940 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 10.942 | 10.940 to 10.983 | 0.4 % | 1807 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.987 | 10.974 to 11.059 | 0.8 % | 1791 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.000 | 4.979 to 5.020 | 0.8 % | 3940 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.478 | 0.478 to 0.479 | 0.3 % | 38160 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.478 | 0.477 to 0.479 | 0.4 % | 38212 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.497 | 0.496 to 0.498 | 0.3 % | 37837 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.275 | 6.266 to 6.280 | 0.2 % | 3171 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.480 | 8.471 to 8.493 | 0.3 % | 2339 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.465 | 14.376 to 14.485 | 0.8 % | 1375 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.457 | 14.374 to 14.581 | 1.4 % | 1368 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.723 | 16.691 to 16.730 | 0.2 % | 1190 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 222.930 | 222.217 to 223.068 | 0.4 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 227.408 | 226.765 to 228.252 | 0.7 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 227.843 | 227.174 to 228.418 | 0.5 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.497 | 1.489 to 1.498 | 0.6 % | 12942 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.498 | 1.496 to 1.509 | 0.9 % | 12999 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.543 | 1.529 to 1.543 | 0.9 % | 12673 |  |
| encode/rmqr-byte | zxingcpp-default | 32.972 | 32.913 to 33.154 | 0.7 % | 600 |  |
| encode/rmqr-byte | zint-default | 13.839 | 13.761 to 13.985 | 1.6 % | 1427 |  |
| encode/rmqr-byte | zxingcpp-net | 33.670 | 33.472 to 33.838 | 1.1 % | 585 |  |
| encode/rmqr-byte | zxingcpp-net-own | 33.734 | 33.657 to 33.910 | 0.8 % | 584 |  |
| encode/rmqr-byte | codeglyphx | 18.736 | 18.635 to 18.926 | 1.6 % | 1055 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.311 | 1.310 to 1.323 | 1.0 % | 14598 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.319 | 1.311 to 1.328 | 1.2 % | 14631 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.325 | 1.324 to 1.331 | 0.5 % | 14592 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.752 | 23.716 to 23.795 | 0.3 % | 839 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.599 | 35.562 to 35.668 | 0.3 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 41.021 | 40.747 to 41.314 | 1.4 % | 483 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 41.153 | 40.947 to 41.197 | 0.6 % | 484 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 47.791 | 47.767 to 47.825 | 0.1 % | 417 |  |
| decode-image/rmqr-byte | zxingcpp-default | 488.644 | 483.741 to 490.433 | 1.4 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 495.865 | 495.120 to 498.658 | 0.7 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 495.926 | 494.089 to 497.820 | 0.8 % | 40 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.713 (1.00) | 1.705 (1.00) | 1.788 (1.04) | 26.289 (15.34) | 41.901 (24.45) | 18.847 (11.00) | 41.947 (24.48) | 42.038 (24.53) | 55.296 (32.27) | 18.487 (10.79) | 4.505 (2.63) | 71.305 (41.61) | 36.402 (21.24) | 17.431 (10.17) | 153.556 (89.62) | 72.969 (42.59) | 91.271 (53.27) | 13.375 (7.81) |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.455 (1.00) | 0.454 (1.00) | 0.472 (1.04) |  | 3.917 (8.61) |  |  |  | 2.325 (5.11) |  |  | 3.370 (7.41) | 1.940 (4.26) |  |  | 3.751 (8.24) |  |  | 22.069 (48.50) | 1.649 (3.62) |  |  |  |
| decode-image/qr-numeric | 18.089 (1.00) | 18.140 (1.00) | 19.489 (1.08) |  | 75.692 (4.18) |  | 78.893 (4.36) | 79.275 (4.38) | 178.637 (9.88) |  |  | 340.873 (18.84) | 95.014 (5.25) |  |  | 171.222 (9.47) |  | 70.654 (3.91) | 2020.497 (111.70) | 475.548 (26.29) | 18.084 (1.00) | 414.784 (22.93) | 698.271 (38.60) |
| encode/qr-alphanumeric | 2.261 (1.00) | 2.260 (1.00) | 2.350 (1.04) | 35.085 (15.52) | 68.701 (30.38) | 39.790 (17.60) | 69.904 (30.91) | 70.078 (30.99) | 108.665 (48.06) | 26.311 (11.64) | 5.684 (2.51) | 111.499 (49.31) | 77.363 (34.21) | 25.807 (11.41) | 235.527 (104.16) | 135.920 (60.11) | 167.160 (73.93) | 16.589 (7.34) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.573 (1.00) | 0.572 (1.00) | 0.600 (1.05) |  | 5.619 (9.80) |  |  |  | 4.041 (7.05) |  |  | 4.993 (8.71) | 3.323 (5.79) |  |  | 6.144 (10.71) |  |  | 46.154 (80.49) | 3.655 (6.37) |  |  |  |
| decode-image/qr-alphanumeric | 22.575 (1.00) | 22.639 (1.00) | 24.927 (1.10) |  | 61.146 (2.71) |  | 64.836 (2.87) | 65.125 (2.88) | 232.967 (10.32) |  |  | 448.201 (19.85) | 125.385 (5.55) |  |  | 226.343 (10.03) |  | 84.916 (3.76) | 2514.146 (111.37) | 590.111 (26.14) | 22.533 (1.00) | 505.283 (22.38) | 920.245 (40.76) |
| encode/qr-url | 2.813 (1.00) | 2.815 (1.00) | 2.862 (1.02) | 44.577 (15.85) | 101.976 (36.26) | 65.418 (23.26) | 104.065 (37.00) | 104.100 (37.01) | 167.890 (59.69) | 35.918 (12.77) | 5.925 (2.11) | 157.599 (56.03) | 121.927 (43.35) | 38.331 (13.63) | 332.884 (118.36) | 216.473 (76.97) | 290.909 (103.43) | 20.368 (7.24) |  |  |  |  |  |
| decode-matrix/qr-url | 0.688 (1.00) | 0.688 (1.00) | 0.744 (1.08) |  | 7.913 (11.50) |  |  |  | 7.618 (11.07) |  |  | 9.018 (13.10) | 6.271 (9.11) |  |  | 10.470 (15.21) |  |  | 101.302 (147.16) | 6.112 (8.88) |  |  |  |
| decode-image/qr-url | 27.385 (1.00) | 27.392 (1.00) | 30.039 (1.10) |  | 74.090 (2.71) |  | 78.323 (2.86) | 78.396 (2.86) | 302.853 (11.06) |  |  | 572.328 (20.90) | 159.476 (5.82) |  |  | 285.923 (10.44) |  | 104.967 (3.83) | 2859.994 (104.44) | 662.897 (24.21) | 27.413 (1.00) | 576.690 (21.06) | 1157.127 (42.25) |
| encode/qr-unicode | 3.163 (1.00) | 3.163 (1.00) | 3.313 (1.05) | 56.366 (17.82) | 144.571 (45.71) | 97.414 (30.80) | rejected | rejected | 238.090 (75.27) | 49.821 (15.75) | 6.709 (2.12) | 222.074 (70.21) | 175.819 (55.59) | 56.134 (17.75) | rejected | 317.690 (100.44) | 500.575 (158.26) | 25.112 (7.94) |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.922 (1.00) | 0.925 (1.00) | 0.991 (1.07) |  | 11.100 (12.03) |  |  |  | 13.085 (14.19) |  |  | 12.830 (13.91) | 10.856 (11.77) |  |  | 16.775 (18.19) |  |  | 187.130 (202.86) | 9.153 (9.92) |  |  |  |
| decode-image/qr-unicode | 30.300 (1.00) | 30.325 (1.00) | 33.216 (1.10) |  | 90.546 (2.99) |  | 96.983 (3.20) | 96.350 (3.18) | 379.109 (12.51) |  |  | 714.778 (23.59) | 196.603 (6.49) |  |  | 355.452 (11.73) |  | 123.942 (4.09) | 3191.414 (105.33) | 714.443 (23.58) | 30.203 (1.00) | 677.287 (22.35) | 1458.741 (48.14) |
| encode/qr-wifi | 2.711 (1.00) | 2.712 (1.00) | 2.774 (1.02) | 44.602 (16.45) | 102.434 (37.78) | 66.882 (24.67) | 104.591 (38.58) | 104.889 (38.69) | 168.621 (62.20) | 35.932 (13.25) | 6.058 (2.23) | 157.645 (58.15) | 120.361 (44.40) | 38.055 (14.04) | 332.615 (122.69) | 216.067 (79.70) | 291.350 (107.47) | 20.009 (7.38) |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.700 (1.00) | 0.696 (1.00) | 0.756 (1.08) |  | 7.981 (11.41) |  |  |  | 7.798 (11.15) |  |  | 7.971 (11.39) | 6.436 (9.20) |  |  | 10.545 (15.07) |  |  | 101.006 (144.36) | 6.054 (8.65) |  |  |  |
| decode-image/qr-wifi | 25.626 (1.00) | 25.612 (1.00) | 27.874 (1.09) |  | 76.071 (2.97) |  | 80.276 (3.13) | 80.762 (3.15) | 303.813 (11.86) |  |  | 568.420 (22.18) | 158.226 (6.17) |  |  | 283.849 (11.08) |  | 104.949 (4.10) | 2840.053 (110.83) | 654.926 (25.56) | 25.635 (1.00) | 578.121 (22.56) | 1185.259 (46.25) |
| encode/microqr-numeric | 0.292 (1.00) | 0.292 (1.00) | 0.305 (1.05) |  | 5.336 (18.28) | 1.802 (6.17) | 5.804 (19.88) | 5.798 (19.87) |  | 2.213 (7.58) |  | 3.586 (12.29) |  | 1.334 (4.57) | 3.136 (10.74) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.299 (1.00) | 0.300 (1.01) | 0.315 (1.06) |  | 1.960 (6.56) |  |  |  |  |  |  | 1.795 (6.01) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.763 (1.00) | 6.785 (1.00) | 7.582 (1.12) |  | 91.237 (13.49) |  | 93.589 (13.84) | 93.572 (13.84) |  |  |  | 118.857 (17.57) |  |  |  |  |  |  |  |  |  | 182.723 (27.02) |  |
| encode/microqr-alphanumeric | 0.369 (1.00) | 0.368 (1.00) | 0.377 (1.02) |  | 6.216 (16.86) | 2.180 (5.91) | 6.667 (18.08) | 6.673 (18.10) |  | 2.970 (8.06) |  | 4.849 (13.15) |  | 1.810 (4.91) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.381 (1.00) | 0.381 (1.00) | 0.418 (1.10) |  | 2.986 (7.84) |  |  |  |  |  |  | 2.332 (6.12) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.796 (1.00) | 8.791 (1.00) | 9.781 (1.11) |  | 99.360 (11.30) |  | 102.083 (11.61) | 101.821 (11.58) |  |  |  | 156.844 (17.83) |  |  |  |  |  |  |  |  |  | 230.540 (26.21) |  |
| encode/microqr-byte | 0.396 (1.00) | 0.397 (1.00) | 0.412 (1.04) |  | 6.602 (16.68) | 2.328 (5.88) | 7.083 (17.90) | 7.108 (17.96) |  | 3.860 (9.75) |  | 6.459 (16.32) |  | 2.392 (6.05) | 5.143 (13.00) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.478 (1.00) | 0.477 (1.00) | 0.501 (1.05) |  | 3.103 (6.49) |  |  |  |  |  |  | 3.352 (7.01) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.584 (1.00) | 8.567 (1.00) | 9.542 (1.11) |  | 99.849 (11.63) |  | 101.980 (11.88) | 101.882 (11.87) |  |  |  | 198.042 (23.07) |  |  |  |  |  |  |  |  |  | 239.615 (27.91) |  |
| encode/rmqr-numeric | 0.311 (1.00) | 0.310 (1.00) | 0.312 (1.00) |  | 5.256 (16.90) | 1.628 (5.23) | 5.718 (18.39) | 5.706 (18.35) |  |  |  | 1.966 (6.32) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.264 (1.00) | 0.264 (1.00) | 0.285 (1.08) |  | 2.658 (10.06) |  |  |  |  |  |  | 3.072 (11.63) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.447 (1.00) | 8.430 (1.00) | 9.534 (1.13) |  | 113.000 (13.38) |  | 115.327 (13.65) | 115.370 (13.66) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.512 (1.00) | 0.510 (1.00) | 0.515 (1.01) |  | 10.460 (20.43) | 3.983 (7.78) | 10.942 (21.37) | 10.987 (21.46) |  |  |  | 5.000 (9.77) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.478 (1.00) | 0.478 (1.00) | 0.497 (1.04) |  | 6.275 (13.12) |  |  |  |  |  |  | 8.480 (17.73) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.465 (1.00) | 14.457 (1.00) | 16.723 (1.16) |  | 222.930 (15.41) |  | 227.408 (15.72) | 227.843 (15.75) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.497 (1.00) | 1.498 (1.00) | 1.543 (1.03) |  | 32.972 (22.03) | 13.839 (9.25) | 33.670 (22.50) | 33.734 (22.54) |  |  |  | 18.736 (12.52) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.311 (1.00) | 1.319 (1.01) | 1.325 (1.01) |  | 23.752 (18.12) |  |  |  |  |  |  | 35.599 (27.16) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 41.021 (1.00) | 41.153 (1.00) | 47.791 (1.17) |  | 488.644 (11.91) |  | 495.865 (12.09) | 495.926 (12.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
