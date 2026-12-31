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
| encode/qr-numeric | featherqr-jit | 1.712 | 1.703 to 1.715 | 0.7 % | 11486 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.704 | 1.703 to 1.714 | 0.6 % | 11454 |  |
| encode/qr-numeric | featherqr-aot-default | 1.788 | 1.777 to 1.788 | 0.6 % | 10976 |  |
| encode/qr-numeric | fast_qr-default | 26.296 | 26.236 to 26.349 | 0.4 % | 757 |  |
| encode/qr-numeric | zxingcpp-default | 41.824 | 41.600 to 42.105 | 1.2 % | 473 |  |
| encode/qr-numeric | zint-default | 19.205 | 18.997 to 19.409 | 2.1 % | 1022 |  |
| encode/qr-numeric | zxingcpp-net | 42.198 | 41.845 to 42.257 | 1.0 % | 470 |  |
| encode/qr-numeric | zxingcpp-net-own | 41.959 | 41.569 to 42.142 | 1.4 % | 471 |  |
| encode/qr-numeric | zxing-net | 55.638 | 54.190 to 56.293 | 3.8 % | 352 |  |
| encode/qr-numeric | qrcoder | 18.490 | 18.414 to 18.569 | 0.8 % | 1072 |  |
| encode/qr-numeric | qrcodegenerator | 4.499 | 4.481 to 4.522 | 0.9 % | 4374 |  |
| encode/qr-numeric | codeglyphx | 70.874 | 70.141 to 71.494 | 1.9 % | 276 |  |
| encode/qr-numeric | zxing-java | 36.010 | 35.647 to 39.154 | 9.7 % | 2593 |  |
| encode/qr-numeric | libqrencode | 17.468 | 17.430 to 17.534 | 0.6 % | 1136 |  |
| encode/qr-numeric | qrcode-default | 153.383 | 152.884 to 153.477 | 0.4 % | 129 |  |
| encode/qr-numeric | gozxing-default | 74.063 | 73.451 to 74.959 | 2.0 % | 266 |  |
| encode/qr-numeric | go-qrcode-default | 96.159 | 89.967 to 96.366 | 6.7 % | 211 |  |
| encode/qr-numeric | go-qr-default | 13.364 | 13.256 to 13.503 | 1.8 % | 1481 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.451 | 0.449 to 0.457 | 1.7 % | 41273 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.453 | 0.452 to 0.457 | 1.1 % | 40722 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.472 | 0.471 to 0.473 | 0.5 % | 39274 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.073 | 22.049 to 22.080 | 0.1 % | 904 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.916 | 3.910 to 3.919 | 0.2 % | 5034 |  |
| decode-matrix/qr-numeric | zxing-net | 2.332 | 2.320 to 2.347 | 1.2 % | 8328 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.375 | 3.368 to 3.379 | 0.3 % | 5785 |  |
| decode-matrix/qr-numeric | zxing-java | 1.942 | 1.941 to 1.948 | 0.4 % | 50558 |  |
| decode-matrix/qr-numeric | quirc-default | 1.647 | 1.642 to 1.648 | 0.4 % | 11855 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.924 | 3.775 to 3.953 | 4.5 % | 5057 |  |
| decode-image/qr-numeric | featherqr-jit | 18.087 | 18.047 to 18.193 | 0.8 % | 1097 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 18.124 | 18.048 to 18.145 | 0.5 % | 1101 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.485 | 19.478 to 19.508 | 0.2 % | 1022 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 18.018 | 17.956 to 18.128 | 1.0 % | 1100 |  |
| decode-image/qr-numeric | rqrr-default | 2020.718 | 2020.435 to 2021.965 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 75.764 | 75.629 to 75.845 | 0.3 % | 263 |  |
| decode-image/qr-numeric | zxingcpp-net | 78.859 | 78.642 to 79.003 | 0.5 % | 252 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 79.117 | 78.958 to 79.204 | 0.3 % | 251 |  |
| decode-image/qr-numeric | zxing-net | 177.771 | 176.654 to 179.942 | 1.8 % | 110 |  |
| decode-image/qr-numeric | codeglyphx | 341.267 | 340.814 to 341.783 | 0.3 % | 58 |  |
| decode-image/qr-numeric | boofcv | 415.274 | 414.288 to 417.531 | 0.8 % | 231 |  |
| decode-image/qr-numeric | zxing-java | 93.144 | 92.977 to 95.684 | 2.9 % | 1028 |  |
| decode-image/qr-numeric | quirc-default | 475.558 | 475.495 to 475.644 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 697.758 | 697.082 to 701.893 | 0.7 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.377 | 171.031 to 171.572 | 0.3 % | 116 |  |
| decode-image/qr-numeric | go-qr-default | 70.726 | 70.653 to 70.772 | 0.2 % | 281 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.260 | 2.256 to 2.271 | 0.7 % | 8656 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.259 | 2.257 to 2.263 | 0.2 % | 8653 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.348 | 2.338 to 2.352 | 0.6 % | 8381 |  |
| encode/qr-alphanumeric | fast_qr-default | 35.124 | 35.052 to 35.215 | 0.5 % | 567 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.750 | 68.586 to 68.917 | 0.5 % | 290 |  |
| encode/qr-alphanumeric | zint-default | 39.968 | 39.744 to 40.148 | 1.0 % | 496 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.959 | 69.888 to 70.184 | 0.4 % | 283 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 70.146 | 69.973 to 70.721 | 1.1 % | 282 |  |
| encode/qr-alphanumeric | zxing-net | 106.689 | 105.896 to 108.459 | 2.4 % | 183 |  |
| encode/qr-alphanumeric | qrcoder | 26.276 | 26.105 to 27.085 | 3.7 % | 737 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.680 | 5.668 to 5.703 | 0.6 % | 3478 |  |
| encode/qr-alphanumeric | codeglyphx | 111.167 | 109.109 to 112.313 | 2.9 % | 175 |  |
| encode/qr-alphanumeric | zxing-java | 77.982 | 75.347 to 78.688 | 4.3 % | 1268 |  |
| encode/qr-alphanumeric | libqrencode | 25.945 | 25.852 to 26.012 | 0.6 % | 766 |  |
| encode/qr-alphanumeric | qrcode-default | 236.311 | 235.384 to 236.753 | 0.6 % | 84 |  |
| encode/qr-alphanumeric | gozxing-default | 138.305 | 136.377 to 140.124 | 2.7 % | 144 |  |
| encode/qr-alphanumeric | go-qrcode-default | 172.444 | 167.584 to 175.189 | 4.4 % | 115 |  |
| encode/qr-alphanumeric | go-qr-default | 16.556 | 16.319 to 16.741 | 2.5 % | 1186 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.575 | 0.572 to 0.576 | 0.7 % | 32584 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.575 | 0.572 to 0.576 | 0.6 % | 32686 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.601 | 0.600 to 0.605 | 1.0 % | 31447 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.155 | 46.105 to 46.193 | 0.2 % | 432 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.617 | 5.613 to 5.626 | 0.2 % | 3535 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.027 | 4.021 to 4.068 | 1.2 % | 4811 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.994 | 4.989 to 5.003 | 0.3 % | 3935 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.322 | 3.295 to 3.336 | 1.2 % | 29778 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.657 | 3.639 to 3.685 | 1.3 % | 5374 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.271 | 6.117 to 6.319 | 3.2 % | 3166 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.515 | 22.462 to 22.602 | 0.6 % | 884 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.576 | 22.485 to 22.650 | 0.7 % | 879 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.917 | 24.877 to 24.927 | 0.2 % | 799 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 22.572 | 22.459 to 22.647 | 0.8 % | 880 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2515.564 | 2514.070 to 2517.300 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 61.137 | 61.040 to 61.227 | 0.3 % | 326 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 64.725 | 64.487 to 64.743 | 0.4 % | 307 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 65.093 | 64.801 to 65.207 | 0.6 % | 305 |  |
| decode-image/qr-alphanumeric | zxing-net | 233.379 | 229.447 to 243.143 | 5.9 % | 81 |  |
| decode-image/qr-alphanumeric | codeglyphx | 448.948 | 447.228 to 485.835 | 8.6 % | 41 |  |
| decode-image/qr-alphanumeric | boofcv | 511.853 | 502.416 to 514.934 | 2.4 % | 194 |  |
| decode-image/qr-alphanumeric | zxing-java | 125.240 | 124.473 to 125.566 | 0.9 % | 783 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.244 | 590.198 to 590.265 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 921.086 | 916.934 to 921.788 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 226.742 | 226.336 to 226.958 | 0.3 % | 88 |  |
| decode-image/qr-alphanumeric | go-qr-default | 84.993 | 84.984 to 85.105 | 0.1 % | 234 |  |
| encode/qr-url | featherqr-jit | 2.817 | 2.809 to 2.822 | 0.5 % | 7013 |  |
| encode/qr-url | featherqr-jit-noavx | 2.815 | 2.814 to 2.832 | 0.6 % | 7012 |  |
| encode/qr-url | featherqr-aot-default | 2.861 | 2.855 to 2.869 | 0.5 % | 6887 |  |
| encode/qr-url | fast_qr-default | 44.573 | 44.433 to 44.679 | 0.6 % | 447 |  |
| encode/qr-url | zxingcpp-default | 102.214 | 101.727 to 102.487 | 0.7 % | 194 |  |
| encode/qr-url | zint-default | 65.468 | 65.334 to 65.801 | 0.7 % | 303 |  |
| encode/qr-url | zxingcpp-net | 104.068 | 103.736 to 104.459 | 0.7 % | 190 |  |
| encode/qr-url | zxingcpp-net-own | 104.103 | 103.764 to 104.431 | 0.6 % | 191 |  |
| encode/qr-url | zxing-net | 166.744 | 164.616 to 167.614 | 1.8 % | 117 |  |
| encode/qr-url | qrcoder | 36.316 | 36.238 to 36.718 | 1.3 % | 541 |  |
| encode/qr-url | qrcodegenerator | 5.943 | 5.931 to 5.956 | 0.4 % | 3332 |  |
| encode/qr-url | codeglyphx | 157.180 | 155.118 to 159.469 | 2.8 % | 122 |  |
| encode/qr-url | zxing-java | 121.371 | 119.642 to 121.836 | 1.8 % | 818 |  |
| encode/qr-url | libqrencode | 38.370 | 38.334 to 38.548 | 0.6 % | 517 |  |
| encode/qr-url | qrcode-default | 333.739 | 333.407 to 334.023 | 0.2 % | 59 |  |
| encode/qr-url | gozxing-default | 219.642 | 218.312 to 220.370 | 0.9 % | 90 |  |
| encode/qr-url | go-qrcode-default | 308.595 | 291.067 to 312.360 | 6.9 % | 65 |  |
| encode/qr-url | go-qr-default | 20.317 | 20.260 to 20.515 | 1.3 % | 972 |  |
| decode-matrix/qr-url | featherqr-jit | 0.690 | 0.682 to 0.695 | 1.9 % | 27334 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.687 | 0.682 to 0.693 | 1.6 % | 27465 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.743 | 0.742 to 0.744 | 0.3 % | 25589 |  |
| decode-matrix/qr-url | rqrr-default | 101.345 | 101.265 to 101.380 | 0.1 % | 197 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.920 | 7.913 to 7.959 | 0.6 % | 2506 |  |
| decode-matrix/qr-url | zxing-net | 7.626 | 7.610 to 7.635 | 0.3 % | 2579 |  |
| decode-matrix/qr-url | codeglyphx | 9.011 | 8.998 to 9.033 | 0.4 % | 2194 |  |
| decode-matrix/qr-url | zxing-java | 6.256 | 6.236 to 6.260 | 0.4 % | 15701 |  |
| decode-matrix/qr-url | quirc-default | 6.121 | 6.100 to 6.145 | 0.7 % | 3240 |  |
| decode-matrix/qr-url | gozxing-default | 10.543 | 10.489 to 10.634 | 1.4 % | 1879 |  |
| decode-image/qr-url | featherqr-jit | 27.374 | 27.301 to 27.532 | 0.8 % | 727 |  |
| decode-image/qr-url | featherqr-jit-noavx | 27.381 | 27.240 to 27.419 | 0.7 % | 728 |  |
| decode-image/qr-url | featherqr-aot-default | 30.037 | 30.032 to 30.047 | 0.0 % | 664 |  |
| decode-image/qr-url | featherqr-jit-fast | 27.377 | 27.370 to 27.414 | 0.2 % | 727 |  |
| decode-image/qr-url | rqrr-default | 2860.432 | 2860.136 to 2861.241 | 0.0 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 74.369 | 74.164 to 74.539 | 0.5 % | 268 |  |
| decode-image/qr-url | zxingcpp-net | 78.837 | 78.221 to 79.768 | 2.0 % | 249 |  |
| decode-image/qr-url | zxingcpp-net-own | 78.339 | 77.932 to 78.707 | 1.0 % | 253 |  |
| decode-image/qr-url | zxing-net | 307.653 | 304.919 to 316.919 | 3.9 % | 63 |  |
| decode-image/qr-url | codeglyphx | 572.265 | 571.621 to 572.977 | 0.2 % | 34 |  |
| decode-image/qr-url | boofcv | 565.017 | 557.451 to 587.912 | 5.4 % | 171 |  |
| decode-image/qr-url | zxing-java | 158.697 | 156.247 to 160.453 | 2.7 % | 614 |  |
| decode-image/qr-url | quirc-default | 664.128 | 662.551 to 666.946 | 0.7 % | 29 |  |
| decode-image/qr-url | zbar | 1158.940 | 1156.648 to 1164.158 | 0.6 % | 17 |  |
| decode-image/qr-url | gozxing-default | 286.189 | 285.953 to 286.443 | 0.2 % | 69 |  |
| decode-image/qr-url | go-qr-default | 104.957 | 104.889 to 105.036 | 0.1 % | 189 |  |
| encode/qr-unicode | featherqr-jit | 3.163 | 3.160 to 3.170 | 0.3 % | 6234 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.161 | 3.156 to 3.169 | 0.4 % | 6234 |  |
| encode/qr-unicode | featherqr-aot-default | 3.311 | 3.306 to 3.316 | 0.3 % | 5967 |  |
| encode/qr-unicode | fast_qr-default | 56.320 | 56.286 to 56.374 | 0.2 % | 354 |  |
| encode/qr-unicode | zxingcpp-default | 144.817 | 144.582 to 145.402 | 0.6 % | 137 |  |
| encode/qr-unicode | zint-default | 97.426 | 97.275 to 97.758 | 0.5 % | 203 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 236.954 | 235.820 to 243.029 | 3.0 % | 81 |  |
| encode/qr-unicode | qrcoder | 50.088 | 49.456 to 50.423 | 1.9 % | 396 |  |
| encode/qr-unicode | qrcodegenerator | 6.730 | 6.715 to 6.763 | 0.7 % | 2934 |  |
| encode/qr-unicode | codeglyphx | 220.108 | 219.367 to 221.588 | 1.0 % | 88 |  |
| encode/qr-unicode | zxing-java | 174.588 | 173.611 to 183.042 | 5.4 % | 543 |  |
| encode/qr-unicode | libqrencode | 56.310 | 56.292 to 56.508 | 0.4 % | 352 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 319.947 | 318.952 to 320.170 | 0.4 % | 62 |  |
| encode/qr-unicode | go-qrcode-default | 522.878 | 497.269 to 527.350 | 5.8 % | 38 |  |
| encode/qr-unicode | go-qr-default | 25.001 | 24.579 to 25.500 | 3.7 % | 790 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.925 | 0.923 to 0.927 | 0.4 % | 20737 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.921 | 0.915 to 0.927 | 1.3 % | 20936 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.991 | 0.991 to 0.994 | 0.3 % | 19416 |  |
| decode-matrix/qr-unicode | rqrr-default | 187.086 | 187.010 to 187.155 | 0.1 % | 106 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 11.103 | 11.091 to 11.115 | 0.2 % | 1794 |  |
| decode-matrix/qr-unicode | zxing-net | 13.095 | 13.092 to 13.125 | 0.3 % | 1504 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.845 | 12.829 to 12.871 | 0.3 % | 1546 |  |
| decode-matrix/qr-unicode | zxing-java | 10.857 | 10.855 to 10.866 | 0.1 % | 9061 |  |
| decode-matrix/qr-unicode | quirc-default | 9.157 | 9.128 to 9.195 | 0.7 % | 2164 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.953 | 16.855 to 16.968 | 0.7 % | 1176 |  |
| decode-image/qr-unicode | featherqr-jit | 30.274 | 30.099 to 30.406 | 1.0 % | 649 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 30.294 | 30.224 to 30.423 | 0.7 % | 657 |  |
| decode-image/qr-unicode | featherqr-aot-default | 33.206 | 33.193 to 33.231 | 0.1 % | 601 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 30.184 | 30.078 to 30.346 | 0.9 % | 658 |  |
| decode-image/qr-unicode | rqrr-default | 3192.340 | 3191.749 to 3194.625 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 90.572 | 90.355 to 90.654 | 0.3 % | 220 |  |
| decode-image/qr-unicode | zxingcpp-net | 96.743 | 96.241 to 97.297 | 1.1 % | 205 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 96.099 | 95.792 to 96.966 | 1.2 % | 205 |  |
| decode-image/qr-unicode | zxing-net | 373.674 | 369.806 to 375.410 | 1.5 % | 53 |  |
| decode-image/qr-unicode | codeglyphx | 709.508 | 708.205 to 775.875 | 9.5 % | 25 |  |
| decode-image/qr-unicode | boofcv | 682.304 | 681.833 to 687.612 | 0.8 % | 146 |  |
| decode-image/qr-unicode | zxing-java | 197.172 | 195.613 to 200.520 | 2.5 % | 491 |  |
| decode-image/qr-unicode | quirc-default | 714.123 | 713.974 to 714.435 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1460.648 | 1452.844 to 1463.993 | 0.8 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 355.067 | 354.789 to 355.773 | 0.3 % | 56 |  |
| decode-image/qr-unicode | go-qr-default | 123.998 | 123.936 to 124.024 | 0.1 % | 160 |  |
| encode/qr-wifi | featherqr-jit | 2.713 | 2.708 to 2.721 | 0.5 % | 7271 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.711 | 2.710 to 2.723 | 0.5 % | 7292 |  |
| encode/qr-wifi | featherqr-aot-default | 2.766 | 2.759 to 2.778 | 0.7 % | 7112 |  |
| encode/qr-wifi | fast_qr-default | 44.602 | 44.560 to 44.634 | 0.2 % | 447 |  |
| encode/qr-wifi | zxingcpp-default | 102.376 | 101.933 to 102.460 | 0.5 % | 194 |  |
| encode/qr-wifi | zint-default | 66.809 | 66.634 to 67.234 | 0.9 % | 296 |  |
| encode/qr-wifi | zxingcpp-net | 104.757 | 104.579 to 104.962 | 0.4 % | 190 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.468 | 104.427 to 104.648 | 0.2 % | 190 |  |
| encode/qr-wifi | zxing-net | 168.444 | 165.178 to 170.111 | 2.9 % | 115 |  |
| encode/qr-wifi | qrcoder | 35.963 | 35.936 to 36.583 | 1.8 % | 542 |  |
| encode/qr-wifi | qrcodegenerator | 6.062 | 6.009 to 6.069 | 1.0 % | 3267 |  |
| encode/qr-wifi | codeglyphx | 159.272 | 157.517 to 160.234 | 1.7 % | 121 |  |
| encode/qr-wifi | zxing-java | 119.992 | 118.630 to 122.666 | 3.4 % | 812 |  |
| encode/qr-wifi | libqrencode | 38.350 | 38.192 to 38.468 | 0.7 % | 516 |  |
| encode/qr-wifi | qrcode-default | 333.633 | 333.022 to 335.452 | 0.7 % | 59 |  |
| encode/qr-wifi | gozxing-default | 220.080 | 218.529 to 220.702 | 1.0 % | 90 |  |
| encode/qr-wifi | go-qrcode-default | 298.074 | 284.401 to 313.067 | 9.6 % | 65 |  |
| encode/qr-wifi | go-qr-default | 19.657 | 19.643 to 20.176 | 2.7 % | 988 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.693 | 0.691 to 0.696 | 0.7 % | 27220 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.695 | 0.690 to 0.697 | 1.1 % | 27325 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.754 | 0.753 to 0.756 | 0.4 % | 25230 |  |
| decode-matrix/qr-wifi | rqrr-default | 101.037 | 100.912 to 101.071 | 0.2 % | 197 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.979 | 7.978 to 7.989 | 0.1 % | 2492 |  |
| decode-matrix/qr-wifi | zxing-net | 7.798 | 7.784 to 7.827 | 0.6 % | 2518 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.974 | 7.972 to 7.999 | 0.3 % | 2481 |  |
| decode-matrix/qr-wifi | zxing-java | 6.456 | 6.425 to 6.488 | 1.0 % | 15181 |  |
| decode-matrix/qr-wifi | quirc-default | 6.058 | 6.037 to 6.087 | 0.8 % | 3265 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.738 | 10.554 to 10.775 | 2.1 % | 1862 |  |
| decode-image/qr-wifi | featherqr-jit | 25.563 | 25.514 to 25.742 | 0.9 % | 777 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.594 | 25.461 to 25.646 | 0.7 % | 778 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.893 | 27.870 to 27.918 | 0.2 % | 715 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 25.600 | 25.519 to 25.649 | 0.5 % | 779 |  |
| decode-image/qr-wifi | rqrr-default | 2841.032 | 2839.532 to 2841.149 | 0.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 76.076 | 76.043 to 76.151 | 0.1 % | 262 |  |
| decode-image/qr-wifi | zxingcpp-net | 80.407 | 80.164 to 80.702 | 0.7 % | 247 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 80.169 | 79.993 to 80.920 | 1.2 % | 246 |  |
| decode-image/qr-wifi | zxing-net | 303.492 | 301.790 to 306.217 | 1.5 % | 65 |  |
| decode-image/qr-wifi | codeglyphx | 567.970 | 566.476 to 570.301 | 0.7 % | 35 |  |
| decode-image/qr-wifi | boofcv | 578.266 | 568.916 to 591.785 | 4.0 % | 170 |  |
| decode-image/qr-wifi | zxing-java | 157.643 | 156.879 to 160.234 | 2.1 % | 616 |  |
| decode-image/qr-wifi | quirc-default | 653.844 | 652.621 to 656.534 | 0.6 % | 30 |  |
| decode-image/qr-wifi | zbar | 1177.984 | 1177.309 to 1192.369 | 1.3 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 284.142 | 283.674 to 284.194 | 0.2 % | 70 |  |
| decode-image/qr-wifi | go-qr-default | 104.976 | 104.898 to 105.135 | 0.2 % | 189 |  |
| encode/microqr-numeric | featherqr-jit | 0.294 | 0.292 to 0.295 | 1.1 % | 61327 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.292 | 0.291 to 0.293 | 0.4 % | 60994 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.306 | 0.306 to 0.307 | 0.6 % | 58985 |  |
| encode/microqr-numeric | zxingcpp-default | 5.341 | 5.334 to 5.358 | 0.4 % | 3697 |  |
| encode/microqr-numeric | zint-default | 1.803 | 1.799 to 1.813 | 0.8 % | 10806 |  |
| encode/microqr-numeric | zxingcpp-net | 5.810 | 5.788 to 5.814 | 0.4 % | 3398 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.802 | 5.793 to 5.804 | 0.2 % | 3404 |  |
| encode/microqr-numeric | qrcoder | 2.209 | 2.205 to 2.232 | 1.2 % | 8787 |  |
| encode/microqr-numeric | codeglyphx | 3.583 | 3.562 to 3.589 | 0.8 % | 5638 |  |
| encode/microqr-numeric | libqrencode | 1.334 | 1.334 to 1.336 | 0.2 % | 14671 |  |
| encode/microqr-numeric | qrcode-default | 3.130 | 3.126 to 3.146 | 0.6 % | 6285 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.299 | 0.295 to 0.301 | 1.9 % | 61471 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.301 | 0.296 to 0.306 | 3.5 % | 61311 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.316 | 0.315 to 0.316 | 0.3 % | 55674 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.966 | 1.962 to 1.967 | 0.2 % | 9957 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.785 | 1.774 to 1.796 | 1.2 % | 10868 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.744 | 6.737 to 6.810 | 1.1 % | 2922 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.782 | 6.765 to 6.813 | 0.7 % | 2929 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.574 | 7.557 to 7.594 | 0.5 % | 2618 |  |
| decode-image/microqr-numeric | zxingcpp-default | 91.327 | 91.167 to 91.538 | 0.4 % | 218 |  |
| decode-image/microqr-numeric | zxingcpp-net | 93.592 | 93.432 to 93.786 | 0.4 % | 212 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 93.675 | 93.522 to 93.692 | 0.2 % | 212 |  |
| decode-image/microqr-numeric | codeglyphx | 119.485 | 118.598 to 119.721 | 0.9 % | 165 |  |
| decode-image/microqr-numeric | boofcv | 184.249 | 181.684 to 186.255 | 2.5 % | 530 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.369 | 0.368 to 0.371 | 0.7 % | 49583 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.368 | 0.367 to 0.370 | 1.0 % | 49585 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.379 | 0.376 to 0.380 | 1.1 % | 48308 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.206 | 6.201 to 6.219 | 0.3 % | 3187 |  |
| encode/microqr-alphanumeric | zint-default | 2.176 | 2.176 to 2.177 | 0.1 % | 9023 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.676 | 6.664 to 6.690 | 0.4 % | 2956 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.687 | 6.667 to 6.698 | 0.5 % | 2951 |  |
| encode/microqr-alphanumeric | qrcoder | 2.953 | 2.933 to 2.976 | 1.4 % | 6595 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.813 | 4.789 to 4.851 | 1.3 % | 4055 |  |
| encode/microqr-alphanumeric | libqrencode | 1.812 | 1.811 to 1.814 | 0.2 % | 10843 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.381 | 0.377 to 0.400 | 6.0 % | 48274 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.381 | 0.377 to 0.390 | 3.5 % | 48176 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.417 | 0.416 to 0.418 | 0.4 % | 44543 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.992 | 2.983 to 2.994 | 0.4 % | 6593 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.335 | 2.328 to 2.337 | 0.4 % | 8414 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.798 | 8.760 to 8.831 | 0.8 % | 2256 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.782 | 8.776 to 8.807 | 0.3 % | 2261 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.773 | 9.738 to 9.781 | 0.4 % | 2031 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 99.167 | 99.088 to 99.517 | 0.4 % | 200 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 101.837 | 101.591 to 102.059 | 0.5 % | 195 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 101.654 | 101.524 to 102.282 | 0.7 % | 195 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.831 | 156.595 to 157.706 | 0.7 % | 125 |  |
| decode-image/microqr-alphanumeric | boofcv | 235.254 | 231.068 to 237.754 | 2.8 % | 412 |  |
| encode/microqr-byte | featherqr-jit | 0.398 | 0.395 to 0.401 | 1.5 % | 46524 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.399 | 0.396 to 0.399 | 0.8 % | 46178 |  |
| encode/microqr-byte | featherqr-aot-default | 0.409 | 0.409 to 0.413 | 1.1 % | 44564 |  |
| encode/microqr-byte | zxingcpp-default | 6.603 | 6.592 to 6.625 | 0.5 % | 2996 |  |
| encode/microqr-byte | zint-default | 2.328 | 2.319 to 2.358 | 1.6 % | 8357 |  |
| encode/microqr-byte | zxingcpp-net | 7.107 | 7.068 to 7.121 | 0.7 % | 2780 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.088 | 7.069 to 7.115 | 0.7 % | 2784 |  |
| encode/microqr-byte | qrcoder | 3.856 | 3.831 to 3.865 | 0.9 % | 5098 |  |
| encode/microqr-byte | codeglyphx | 6.503 | 6.373 to 6.540 | 2.6 % | 3005 |  |
| encode/microqr-byte | libqrencode | 2.391 | 2.390 to 2.393 | 0.1 % | 8251 |  |
| encode/microqr-byte | qrcode-default | 5.142 | 5.136 to 5.153 | 0.3 % | 3851 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.472 | 0.471 to 0.474 | 0.6 % | 40336 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.470 | 0.468 to 0.475 | 1.4 % | 40616 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.502 | 0.500 to 0.502 | 0.4 % | 37480 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.106 | 3.097 to 3.110 | 0.4 % | 6345 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.342 | 3.325 to 3.352 | 0.8 % | 5880 |  |
| decode-image/microqr-byte | featherqr-jit | 8.604 | 8.549 to 8.627 | 0.9 % | 2313 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.558 | 8.552 to 8.598 | 0.5 % | 2310 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.570 | 9.548 to 9.594 | 0.5 % | 2074 |  |
| decode-image/microqr-byte | zxingcpp-default | 99.777 | 99.576 to 99.927 | 0.4 % | 199 |  |
| decode-image/microqr-byte | zxingcpp-net | 101.976 | 101.810 to 102.055 | 0.2 % | 195 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 101.987 | 101.798 to 102.178 | 0.4 % | 195 |  |
| decode-image/microqr-byte | codeglyphx | 196.736 | 196.324 to 198.351 | 1.0 % | 98 |  |
| decode-image/microqr-byte | boofcv | 241.652 | 239.630 to 248.342 | 3.6 % | 396 |  |
| encode/rmqr-numeric | featherqr-jit | 0.309 | 0.307 to 0.315 | 2.4 % | 57121 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.311 | 0.306 to 0.319 | 4.2 % | 56932 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.311 | 0.310 to 0.320 | 3.0 % | 56617 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.260 | 5.258 to 5.276 | 0.3 % | 3748 |  |
| encode/rmqr-numeric | zint-default | 1.622 | 1.614 to 1.640 | 1.6 % | 11963 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.704 | 5.683 to 5.713 | 0.5 % | 3460 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.713 | 5.686 to 5.718 | 0.6 % | 3455 |  |
| encode/rmqr-numeric | codeglyphx | 1.967 | 1.959 to 1.969 | 0.5 % | 9961 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.263 | 0.262 to 0.264 | 0.5 % | 65194 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.264 to 0.265 | 0.3 % | 65119 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.286 | 0.285 to 0.286 | 0.4 % | 62746 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.654 | 2.650 to 2.659 | 0.3 % | 7425 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.073 | 3.073 to 3.096 | 0.7 % | 6379 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.440 | 8.415 to 8.575 | 1.9 % | 2356 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.431 | 8.424 to 8.461 | 0.4 % | 2351 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.560 | 9.497 to 9.639 | 1.5 % | 2059 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 112.863 | 112.776 to 113.234 | 0.4 % | 176 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 115.296 | 114.835 to 115.381 | 0.5 % | 172 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 115.633 | 115.489 to 115.953 | 0.4 % | 172 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.512 | 0.510 to 0.515 | 1.0 % | 36497 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.512 | 0.509 to 0.514 | 0.9 % | 35565 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.514 | 0.512 to 0.516 | 0.8 % | 36278 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.468 | 10.419 to 10.483 | 0.6 % | 1897 |  |
| encode/rmqr-alphanumeric | zint-default | 4.004 | 3.989 to 4.014 | 0.6 % | 4940 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 10.951 | 10.919 to 10.985 | 0.6 % | 1808 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.980 | 10.958 to 10.993 | 0.3 % | 1806 |  |
| encode/rmqr-alphanumeric | codeglyphx | 4.991 | 4.975 to 5.002 | 0.5 % | 3958 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.479 | 0.478 to 0.479 | 0.2 % | 38216 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.479 | 0.478 to 0.479 | 0.4 % | 38221 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.498 | 0.497 to 0.498 | 0.2 % | 37809 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.277 | 6.266 to 6.285 | 0.3 % | 3167 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.475 | 8.467 to 8.512 | 0.5 % | 2336 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.492 | 14.427 to 14.526 | 0.7 % | 1374 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.435 | 14.417 to 14.551 | 0.9 % | 1373 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.766 | 16.678 to 16.807 | 0.8 % | 1185 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 222.795 | 222.327 to 223.385 | 0.5 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 227.490 | 227.358 to 228.974 | 0.7 % | 87 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 227.575 | 227.075 to 227.724 | 0.3 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.495 | 1.491 to 1.505 | 0.9 % | 12970 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.499 | 1.490 to 1.503 | 0.9 % | 12947 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.534 | 1.531 to 1.542 | 0.8 % | 12670 |  |
| encode/rmqr-byte | zxingcpp-default | 33.003 | 32.919 to 33.114 | 0.6 % | 602 |  |
| encode/rmqr-byte | zint-default | 13.758 | 13.734 to 14.703 | 7.0 % | 1357 |  |
| encode/rmqr-byte | zxingcpp-net | 33.751 | 33.464 to 33.808 | 1.0 % | 585 |  |
| encode/rmqr-byte | zxingcpp-net-own | 33.777 | 33.458 to 33.935 | 1.4 % | 583 |  |
| encode/rmqr-byte | codeglyphx | 18.759 | 18.656 to 18.929 | 1.5 % | 1051 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.312 | 1.309 to 1.323 | 1.0 % | 14639 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.315 | 1.310 to 1.320 | 0.8 % | 14627 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.328 | 1.326 to 1.333 | 0.6 % | 14558 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.763 | 23.742 to 23.787 | 0.2 % | 838 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.611 | 35.571 to 35.623 | 0.1 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 41.042 | 40.705 to 41.161 | 1.1 % | 484 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 41.107 | 40.709 to 41.233 | 1.3 % | 484 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 47.835 | 47.717 to 47.895 | 0.4 % | 416 |  |
| decode-image/rmqr-byte | zxingcpp-default | 485.756 | 485.144 to 490.383 | 1.1 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 497.058 | 495.483 to 499.077 | 0.7 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 496.275 | 494.387 to 497.801 | 0.7 % | 40 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.712 (1.00) | 1.704 (1.00) | 1.788 (1.04) | 26.296 (15.36) | 41.824 (24.43) | 19.205 (11.22) | 42.198 (24.65) | 41.959 (24.51) | 55.638 (32.50) | 18.490 (10.80) | 4.499 (2.63) | 70.874 (41.40) | 36.010 (21.03) | 17.468 (10.20) | 153.383 (89.59) | 74.063 (43.26) | 96.159 (56.17) | 13.364 (7.81) |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.451 (1.00) | 0.453 (1.00) | 0.472 (1.05) |  | 3.916 (8.68) |  |  |  | 2.332 (5.17) |  |  | 3.375 (7.48) | 1.942 (4.30) |  |  | 3.924 (8.69) |  |  | 22.073 (48.90) | 1.647 (3.65) |  |  |  |
| decode-image/qr-numeric | 18.087 (1.00) | 18.124 (1.00) | 19.485 (1.08) |  | 75.764 (4.19) |  | 78.859 (4.36) | 79.117 (4.37) | 177.771 (9.83) |  |  | 341.267 (18.87) | 93.144 (5.15) |  |  | 171.377 (9.47) |  | 70.726 (3.91) | 2020.718 (111.72) | 475.558 (26.29) | 18.018 (1.00) | 415.274 (22.96) | 697.758 (38.58) |
| encode/qr-alphanumeric | 2.260 (1.00) | 2.259 (1.00) | 2.348 (1.04) | 35.124 (15.54) | 68.750 (30.42) | 39.968 (17.68) | 69.959 (30.95) | 70.146 (31.03) | 106.689 (47.20) | 26.276 (11.63) | 5.680 (2.51) | 111.167 (49.18) | 77.982 (34.50) | 25.945 (11.48) | 236.311 (104.55) | 138.305 (61.19) | 172.444 (76.29) | 16.556 (7.32) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.575 (1.00) | 0.575 (1.00) | 0.601 (1.04) |  | 5.617 (9.77) |  |  |  | 4.027 (7.00) |  |  | 4.994 (8.68) | 3.322 (5.78) |  |  | 6.271 (10.91) |  |  | 46.155 (80.26) | 3.657 (6.36) |  |  |  |
| decode-image/qr-alphanumeric | 22.515 (1.00) | 22.576 (1.00) | 24.917 (1.11) |  | 61.137 (2.72) |  | 64.725 (2.87) | 65.093 (2.89) | 233.379 (10.37) |  |  | 448.948 (19.94) | 125.240 (5.56) |  |  | 226.742 (10.07) |  | 84.993 (3.77) | 2515.564 (111.73) | 590.244 (26.22) | 22.572 (1.00) | 511.853 (22.73) | 921.086 (40.91) |
| encode/qr-url | 2.817 (1.00) | 2.815 (1.00) | 2.861 (1.02) | 44.573 (15.83) | 102.214 (36.29) | 65.468 (23.24) | 104.068 (36.95) | 104.103 (36.96) | 166.744 (59.20) | 36.316 (12.89) | 5.943 (2.11) | 157.180 (55.80) | 121.371 (43.09) | 38.370 (13.62) | 333.739 (118.49) | 219.642 (77.98) | 308.595 (109.56) | 20.317 (7.21) |  |  |  |  |  |
| decode-matrix/qr-url | 0.690 (1.00) | 0.687 (0.99) | 0.743 (1.08) |  | 7.920 (11.47) |  |  |  | 7.626 (11.05) |  |  | 9.011 (13.05) | 6.256 (9.06) |  |  | 10.543 (15.27) |  |  | 101.345 (146.80) | 6.121 (8.87) |  |  |  |
| decode-image/qr-url | 27.374 (1.00) | 27.381 (1.00) | 30.037 (1.10) |  | 74.369 (2.72) |  | 78.837 (2.88) | 78.339 (2.86) | 307.653 (11.24) |  |  | 572.265 (20.91) | 158.697 (5.80) |  |  | 286.189 (10.45) |  | 104.957 (3.83) | 2860.432 (104.49) | 664.128 (24.26) | 27.377 (1.00) | 565.017 (20.64) | 1158.940 (42.34) |
| encode/qr-unicode | 3.163 (1.00) | 3.161 (1.00) | 3.311 (1.05) | 56.320 (17.81) | 144.817 (45.79) | 97.426 (30.80) | rejected | rejected | 236.954 (74.92) | 50.088 (15.84) | 6.730 (2.13) | 220.108 (69.59) | 174.588 (55.20) | 56.310 (17.80) | rejected | 319.947 (101.15) | 522.878 (165.31) | 25.001 (7.90) |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.925 (1.00) | 0.921 (1.00) | 0.991 (1.07) |  | 11.103 (12.01) |  |  |  | 13.095 (14.16) |  |  | 12.845 (13.89) | 10.857 (11.74) |  |  | 16.953 (18.33) |  |  | 187.086 (202.29) | 9.157 (9.90) |  |  |  |
| decode-image/qr-unicode | 30.274 (1.00) | 30.294 (1.00) | 33.206 (1.10) |  | 90.572 (2.99) |  | 96.743 (3.20) | 96.099 (3.17) | 373.674 (12.34) |  |  | 709.508 (23.44) | 197.172 (6.51) |  |  | 355.067 (11.73) |  | 123.998 (4.10) | 3192.340 (105.45) | 714.123 (23.59) | 30.184 (1.00) | 682.304 (22.54) | 1460.648 (48.25) |
| encode/qr-wifi | 2.713 (1.00) | 2.711 (1.00) | 2.766 (1.02) | 44.602 (16.44) | 102.376 (37.73) | 66.809 (24.62) | 104.757 (38.61) | 104.468 (38.50) | 168.444 (62.08) | 35.963 (13.25) | 6.062 (2.23) | 159.272 (58.70) | 119.992 (44.22) | 38.350 (14.13) | 333.633 (122.95) | 220.080 (81.11) | 298.074 (109.85) | 19.657 (7.24) |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.693 (1.00) | 0.695 (1.00) | 0.754 (1.09) |  | 7.979 (11.51) |  |  |  | 7.798 (11.25) |  |  | 7.974 (11.50) | 6.456 (9.31) |  |  | 10.738 (15.49) |  |  | 101.037 (145.72) | 6.058 (8.74) |  |  |  |
| decode-image/qr-wifi | 25.563 (1.00) | 25.594 (1.00) | 27.893 (1.09) |  | 76.076 (2.98) |  | 80.407 (3.15) | 80.169 (3.14) | 303.492 (11.87) |  |  | 567.970 (22.22) | 157.643 (6.17) |  |  | 284.142 (11.12) |  | 104.976 (4.11) | 2841.032 (111.14) | 653.844 (25.58) | 25.600 (1.00) | 578.266 (22.62) | 1177.984 (46.08) |
| encode/microqr-numeric | 0.294 (1.00) | 0.292 (0.99) | 0.306 (1.04) |  | 5.341 (18.17) | 1.803 (6.13) | 5.810 (19.76) | 5.802 (19.74) |  | 2.209 (7.51) |  | 3.583 (12.19) |  | 1.334 (4.54) | 3.130 (10.65) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.299 (1.00) | 0.301 (1.01) | 0.316 (1.06) |  | 1.966 (6.57) |  |  |  |  |  |  | 1.785 (5.96) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.744 (1.00) | 6.782 (1.01) | 7.574 (1.12) |  | 91.327 (13.54) |  | 93.592 (13.88) | 93.675 (13.89) |  |  |  | 119.485 (17.72) |  |  |  |  |  |  |  |  |  | 184.249 (27.32) |  |
| encode/microqr-alphanumeric | 0.369 (1.00) | 0.368 (1.00) | 0.379 (1.03) |  | 6.206 (16.80) | 2.176 (5.89) | 6.676 (18.08) | 6.687 (18.11) |  | 2.953 (8.00) |  | 4.813 (13.03) |  | 1.812 (4.91) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.381 (1.00) | 0.381 (1.00) | 0.417 (1.09) |  | 2.992 (7.86) |  |  |  |  |  |  | 2.335 (6.13) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.798 (1.00) | 8.782 (1.00) | 9.773 (1.11) |  | 99.167 (11.27) |  | 101.837 (11.58) | 101.654 (11.55) |  |  |  | 156.831 (17.83) |  |  |  |  |  |  |  |  |  | 235.254 (26.74) |  |
| encode/microqr-byte | 0.398 (1.00) | 0.399 (1.00) | 0.409 (1.03) |  | 6.603 (16.59) | 2.328 (5.85) | 7.107 (17.85) | 7.088 (17.80) |  | 3.856 (9.68) |  | 6.503 (16.33) |  | 2.391 (6.00) | 5.142 (12.92) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.472 (1.00) | 0.470 (1.00) | 0.502 (1.06) |  | 3.106 (6.59) |  |  |  |  |  |  | 3.342 (7.09) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.604 (1.00) | 8.558 (0.99) | 9.570 (1.11) |  | 99.777 (11.60) |  | 101.976 (11.85) | 101.987 (11.85) |  |  |  | 196.736 (22.87) |  |  |  |  |  |  |  |  |  | 241.652 (28.09) |  |
| encode/rmqr-numeric | 0.309 (1.00) | 0.311 (1.00) | 0.311 (1.01) |  | 5.260 (17.00) | 1.622 (5.24) | 5.704 (18.44) | 5.713 (18.47) |  |  |  | 1.967 (6.36) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.263 (1.00) | 0.264 (1.00) | 0.286 (1.09) |  | 2.654 (10.08) |  |  |  |  |  |  | 3.073 (11.68) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.440 (1.00) | 8.431 (1.00) | 9.560 (1.13) |  | 112.863 (13.37) |  | 115.296 (13.66) | 115.633 (13.70) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.512 (1.00) | 0.512 (1.00) | 0.514 (1.00) |  | 10.468 (20.44) | 4.004 (7.82) | 10.951 (21.38) | 10.980 (21.44) |  |  |  | 4.991 (9.74) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.479 (1.00) | 0.479 (1.00) | 0.498 (1.04) |  | 6.277 (13.11) |  |  |  |  |  |  | 8.475 (17.70) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.492 (1.00) | 14.435 (1.00) | 16.766 (1.16) |  | 222.795 (15.37) |  | 227.490 (15.70) | 227.575 (15.70) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.495 (1.00) | 1.499 (1.00) | 1.534 (1.03) |  | 33.003 (22.07) | 13.758 (9.20) | 33.751 (22.57) | 33.777 (22.59) |  |  |  | 18.759 (12.55) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.312 (1.00) | 1.315 (1.00) | 1.328 (1.01) |  | 23.763 (18.12) |  |  |  |  |  |  | 35.611 (27.15) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 41.042 (1.00) | 41.107 (1.00) | 47.835 (1.17) |  | 485.756 (11.84) |  | 497.058 (12.11) | 496.275 (12.09) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
