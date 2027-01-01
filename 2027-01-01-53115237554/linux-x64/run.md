5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 |
| featherqr-jit-noavx | FeatherQR 2.0.0 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=16 |
| featherqr-aot-default | FeatherQR 2.0.0 | .NET 10.0.16 linux-x64 | nativeaot default | vector128 vectorByteCount=16 |
| featherqr-aot-v3 | FeatherQR 2.0.0 | .NET 10.0.16 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 |
| fast_qr-default | fast_qr 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| fast_qr-v3 | fast_qr 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | -C target-cpu=x86-64-v3 |  |
| zxingcpp-default | zxing-cpp 3.2.3 | g++ 13.3.0 | default |  |
| zxingcpp-v3 | zxing-cpp 3.2.3 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zint-v3 | libzint 2.16.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zxingcpp-net | ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | .NET 10.0.16 linux-x64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | .NET 10.0.16 linux-x64 | jit |  |
| zxing-net | ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | .NET 10.0.16 linux-x64 | jit |  |
| qrcoder | QRCoder 1.10.0+5b9e5213b89adacf5354a7297b1c32ffb6507676 | .NET 10.0.16 linux-x64 | jit |  |
| qrcodegenerator | Net.Codecrete.QrCodeGenerator 3.2.1+6d9546ee4c8fd514e9aa4a5a65ea7133ab9c19e4 | .NET 10.0.16 linux-x64 | jit |  |
| codeglyphx | CodeGlyphX 3.2.0+fa41cdcb99e64c1ca531359e01bce7c998a53864 | .NET 10.0.16 linux-x64 | jit |  |
| zxing-java | ZXing 3.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| qrcode-v3 | qrcode 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | -C target-cpu=x86-64-v3 |  |
| gozxing-default | gozxing 0.1.1 | go1.27.5 | default |  |
| gozxing-v3 | gozxing 0.1.1 | go1.27.5 | GOAMD64=v3 |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.5 | default |  |
| go-qrcode-v3 | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.5 | GOAMD64=v3 |  |
| go-qr-default | go-qr 2.7.0 | go1.27.5 | default |  |
| go-qr-v3 | go-qr 2.7.0 | go1.27.5 | GOAMD64=v3 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | -C target-cpu=x86-64-v3 |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| quirc-v3 | quirc 1.2 | g++ 13.3.0 | -march=x86-64-v3 |  |
| featherqr-jit-fast | FeatherQR Fast 2.0.0 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.319 | 1.314 to 1.368 | 4.0 % | 10700 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.024 | 2.006 to 2.027 | 1.1 % | 9672 |  |
| encode/qr-numeric | featherqr-aot-default | 2.600 | 2.595 to 2.608 | 0.5 % | 7594 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.663 | 1.637 to 1.738 | 6.1 % | 11347 |  |
| encode/qr-numeric | fast_qr-default | 33.511 | 33.443 to 35.491 | 6.1 % | 562 |  |
| encode/qr-numeric | fast_qr-v3 | 32.509 | 32.226 to 34.104 | 5.8 % | 584 |  |
| encode/qr-numeric | zxingcpp-default | 47.925 | 47.756 to 48.065 | 0.6 % | 413 |  |
| encode/qr-numeric | zxingcpp-v3 | 47.903 | 47.011 to 47.919 | 1.9 % | 415 |  |
| encode/qr-numeric | zint-default | 23.791 | 23.663 to 23.824 | 0.7 % | 837 |  |
| encode/qr-numeric | zint-v3 | 23.541 | 23.452 to 23.587 | 0.6 % | 845 |  |
| encode/qr-numeric | zxingcpp-net | 46.007 | 45.971 to 46.693 | 1.6 % | 427 |  |
| encode/qr-numeric | zxingcpp-net-own | 46.278 | 45.379 to 48.768 | 7.3 % | 409 |  |
| encode/qr-numeric | zxing-net | 52.123 | 50.253 to 52.939 | 5.2 % | 377 |  |
| encode/qr-numeric | qrcoder | 22.141 | 22.069 to 22.225 | 0.7 % | 889 |  |
| encode/qr-numeric | qrcodegenerator | 4.190 | 4.096 to 4.237 | 3.4 % | 4678 |  |
| encode/qr-numeric | codeglyphx | 74.631 | 74.244 to 75.480 | 1.7 % | 264 |  |
| encode/qr-numeric | zxing-java | 44.821 | 44.734 to 45.091 | 0.8 % | 2191 |  |
| encode/qr-numeric | libqrencode | 22.522 | 22.438 to 22.537 | 0.4 % | 884 |  |
| encode/qr-numeric | qrcode-default | 141.680 | 137.444 to 142.456 | 3.5 % | 140 |  |
| encode/qr-numeric | qrcode-v3 | 139.203 | 137.519 to 139.559 | 1.5 % | 142 |  |
| encode/qr-numeric | gozxing-default | 68.873 | 67.140 to 70.545 | 4.9 % | 283 |  |
| encode/qr-numeric | gozxing-v3 | 73.057 | 71.918 to 73.464 | 2.1 % | 265 |  |
| encode/qr-numeric | go-qrcode-default | 100.057 | 98.693 to 101.762 | 3.1 % | 195 |  |
| encode/qr-numeric | go-qrcode-v3 | 98.651 | 98.124 to 100.292 | 2.2 % | 200 |  |
| encode/qr-numeric | go-qr-default | 16.400 | 16.118 to 16.516 | 2.4 % | 1207 |  |
| encode/qr-numeric | go-qr-v3 | 15.485 | 15.279 to 15.618 | 2.2 % | 1276 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.524 | 0.511 to 0.526 | 2.9 % | 35787 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.554 | 0.547 to 0.561 | 2.5 % | 33024 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.637 | 0.632 to 0.637 | 0.7 % | 29953 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.602 | 0.595 to 0.618 | 3.9 % | 31519 |  |
| decode-matrix/qr-numeric | rqrr-default | 37.441 | 37.342 to 37.722 | 1.0 % | 530 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 37.543 | 37.372 to 38.059 | 1.8 % | 522 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 6.052 | 6.038 to 6.063 | 0.4 % | 3285 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 4.983 | 4.971 to 5.312 | 6.8 % | 3750 |  |
| decode-matrix/qr-numeric | zxing-net | 3.091 | 3.023 to 3.122 | 3.2 % | 6368 |  |
| decode-matrix/qr-numeric | codeglyphx | 4.069 | 4.031 to 4.128 | 2.4 % | 4794 |  |
| decode-matrix/qr-numeric | zxing-java | 2.259 | 2.011 to 2.296 | 12.6 % | 42577 |  |
| decode-matrix/qr-numeric | quirc-default | 3.006 | 3.004 to 3.036 | 1.0 % | 6521 |  |
| decode-matrix/qr-numeric | quirc-v3 | 3.091 | 3.081 to 3.177 | 3.1 % | 6240 |  |
| decode-matrix/qr-numeric | gozxing-default | 4.953 | 4.886 to 4.965 | 1.6 % | 3988 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 5.031 | 4.968 to 5.060 | 1.8 % | 3901 |  |
| decode-image/qr-numeric | featherqr-jit | 20.251 | 19.658 to 20.593 | 4.6 % | 968 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 23.003 | 22.413 to 23.198 | 3.4 % | 859 |  |
| decode-image/qr-numeric | featherqr-aot-default | 25.376 | 25.300 to 25.688 | 1.5 % | 772 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 20.537 | 20.524 to 20.623 | 0.5 % | 943 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 20.389 | 20.128 to 20.504 | 1.8 % | 964 |  |
| decode-image/qr-numeric | rqrr-default | 4015.942 | 4012.234 to 4027.517 | 0.4 % | 4 |  |
| decode-image/qr-numeric | rqrr-v3 | 2854.033 | 2852.549 to 2872.061 | 0.7 % | 6 |  |
| decode-image/qr-numeric | zxingcpp-default | 100.315 | 100.256 to 100.882 | 0.6 % | 197 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 105.060 | 104.814 to 106.266 | 1.4 % | 187 |  |
| decode-image/qr-numeric | zxingcpp-net | 95.469 | 95.187 to 95.862 | 0.7 % | 208 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 105.544 | 105.148 to 105.632 | 0.5 % | 185 |  |
| decode-image/qr-numeric | zxing-net | 232.780 | 215.037 to 236.775 | 9.3 % | 83 |  |
| decode-image/qr-numeric | codeglyphx | 423.193 | 411.739 to 428.121 | 3.9 % | 46 |  |
| decode-image/qr-numeric | boofcv | 500.050 | 497.279 to 504.502 | 1.4 % | 184 |  |
| decode-image/qr-numeric | zxing-java | 99.763 | 99.398 to 101.121 | 1.7 % | 939 |  |
| decode-image/qr-numeric | quirc-default | 668.659 | 668.285 to 669.170 | 0.1 % | 29 |  |
| decode-image/qr-numeric | quirc-v3 | 500.741 | 499.919 to 501.398 | 0.3 % | 39 |  |
| decode-image/qr-numeric | zbar | 856.845 | 855.872 to 857.510 | 0.2 % | 22 |  |
| decode-image/qr-numeric | gozxing-default | 179.267 | 177.400 to 180.876 | 1.9 % | 111 |  |
| decode-image/qr-numeric | gozxing-v3 | 179.051 | 177.383 to 179.966 | 1.4 % | 111 |  |
| decode-image/qr-numeric | go-qr-default | 69.279 | 69.176 to 69.532 | 0.5 % | 285 |  |
| decode-image/qr-numeric | go-qr-v3 | 65.207 | 64.836 to 65.226 | 0.6 % | 303 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.688 | 1.667 to 1.705 | 2.2 % | 11515 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.680 | 2.673 to 2.687 | 0.5 % | 7307 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.420 | 3.396 to 3.435 | 1.2 % | 5755 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 2.114 | 2.018 to 2.147 | 6.1 % | 9194 |  |
| encode/qr-alphanumeric | fast_qr-default | 43.578 | 43.383 to 45.481 | 4.8 % | 438 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 43.334 | 41.437 to 47.246 | 13.4 % | 431 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.189 | 68.015 to 69.730 | 2.5 % | 285 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 68.197 | 68.137 to 68.306 | 0.2 % | 289 |  |
| encode/qr-alphanumeric | zint-default | 33.659 | 33.553 to 33.733 | 0.5 % | 591 |  |
| encode/qr-alphanumeric | zint-v3 | 33.388 | 33.244 to 33.463 | 0.7 % | 597 |  |
| encode/qr-alphanumeric | zxingcpp-net | 65.753 | 64.623 to 66.046 | 2.2 % | 301 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 64.151 | 64.047 to 65.332 | 2.0 % | 305 |  |
| encode/qr-alphanumeric | zxing-net | 82.342 | 79.195 to 83.594 | 5.3 % | 239 |  |
| encode/qr-alphanumeric | qrcoder | 32.223 | 31.306 to 33.206 | 5.9 % | 600 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.055 | 4.971 to 5.080 | 2.1 % | 3876 |  |
| encode/qr-alphanumeric | codeglyphx | 101.328 | 94.595 to 107.526 | 12.8 % | 189 |  |
| encode/qr-alphanumeric | zxing-java | 65.833 | 64.674 to 66.658 | 3.0 % | 1490 |  |
| encode/qr-alphanumeric | libqrencode | 32.001 | 31.948 to 32.158 | 0.7 % | 611 |  |
| encode/qr-alphanumeric | qrcode-default | 229.294 | 227.561 to 230.274 | 1.2 % | 86 |  |
| encode/qr-alphanumeric | qrcode-v3 | 230.303 | 229.367 to 231.518 | 0.9 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 135.924 | 134.310 to 138.089 | 2.8 % | 143 |  |
| encode/qr-alphanumeric | gozxing-v3 | 144.701 | 142.182 to 146.708 | 3.1 % | 138 |  |
| encode/qr-alphanumeric | go-qrcode-default | 161.578 | 160.012 to 164.726 | 2.9 % | 121 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 156.810 | 155.297 to 158.535 | 2.1 % | 125 |  |
| encode/qr-alphanumeric | go-qr-default | 19.983 | 19.704 to 20.319 | 3.1 % | 984 |  |
| encode/qr-alphanumeric | go-qr-v3 | 18.896 | 18.605 to 19.071 | 2.5 % | 1046 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.661 | 0.648 to 0.661 | 2.0 % | 28321 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.719 | 0.698 to 0.722 | 3.4 % | 26746 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.782 | 0.778 to 0.787 | 1.2 % | 25088 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.764 | 0.758 to 0.779 | 2.7 % | 24884 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 77.998 | 77.821 to 78.673 | 1.1 % | 254 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 78.044 | 77.922 to 78.511 | 0.8 % | 254 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 8.276 | 8.264 to 8.311 | 0.6 % | 2394 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 7.040 | 7.019 to 7.077 | 0.8 % | 2811 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 5.315 | 5.262 to 5.408 | 2.7 % | 3688 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 6.110 | 6.073 to 6.165 | 1.5 % | 3219 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.474 | 3.458 to 3.835 | 10.9 % | 25783 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 5.551 | 5.543 to 5.590 | 0.9 % | 3504 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 5.352 | 4.925 to 5.405 | 9.0 % | 3627 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 7.887 | 7.825 to 7.958 | 1.7 % | 2496 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 7.932 | 7.865 to 8.010 | 1.8 % | 2488 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 24.583 | 24.345 to 24.864 | 2.1 % | 802 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 29.196 | 28.589 to 29.407 | 2.8 % | 677 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 32.190 | 31.981 to 32.884 | 2.8 % | 606 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 25.540 | 25.494 to 25.559 | 0.3 % | 774 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 24.672 | 24.198 to 24.913 | 2.9 % | 799 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4964.087 | 4951.691 to 4981.495 | 0.6 % | 3 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3556.825 | 3549.575 to 3567.015 | 0.5 % | 5 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 80.644 | 80.226 to 82.483 | 2.8 % | 241 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 88.725 | 88.690 to 88.877 | 0.2 % | 220 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 73.811 | 73.288 to 73.991 | 1.0 % | 266 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 85.188 | 85.030 to 85.988 | 1.1 % | 231 |  |
| decode-image/qr-alphanumeric | zxing-net | 283.305 | 280.374 to 303.588 | 8.2 % | 65 |  |
| decode-image/qr-alphanumeric | codeglyphx | 537.139 | 534.278 to 555.607 | 4.0 % | 36 |  |
| decode-image/qr-alphanumeric | boofcv | 603.466 | 597.569 to 612.906 | 2.5 % | 154 |  |
| decode-image/qr-alphanumeric | zxing-java | 134.083 | 131.176 to 134.657 | 2.6 % | 722 |  |
| decode-image/qr-alphanumeric | quirc-default | 831.171 | 830.428 to 832.093 | 0.2 % | 23 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 628.760 | 628.058 to 636.388 | 1.3 % | 31 |  |
| decode-image/qr-alphanumeric | zbar | 1118.291 | 1117.209 to 1123.538 | 0.6 % | 17 |  |
| decode-image/qr-alphanumeric | gozxing-default | 241.777 | 240.966 to 243.947 | 1.2 % | 82 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 240.378 | 239.896 to 242.534 | 1.1 % | 82 |  |
| decode-image/qr-alphanumeric | go-qr-default | 86.703 | 86.506 to 86.915 | 0.5 % | 228 |  |
| decode-image/qr-alphanumeric | go-qr-v3 | 81.762 | 81.582 to 82.250 | 0.8 % | 241 |  |
| encode/qr-url | featherqr-jit | 2.117 | 2.097 to 2.174 | 3.6 % | 8462 |  |
| encode/qr-url | featherqr-jit-noavx | 3.258 | 3.243 to 3.273 | 0.9 % | 6052 |  |
| encode/qr-url | featherqr-aot-default | 4.183 | 4.136 to 4.224 | 2.1 % | 4578 |  |
| encode/qr-url | featherqr-aot-v3 | 2.502 | 2.481 to 2.644 | 6.5 % | 7508 |  |
| encode/qr-url | fast_qr-default | 54.521 | 54.065 to 57.590 | 6.5 % | 342 |  |
| encode/qr-url | fast_qr-v3 | 51.987 | 51.729 to 53.859 | 4.1 % | 368 |  |
| encode/qr-url | zxingcpp-default | 94.460 | 93.078 to 94.860 | 1.9 % | 206 |  |
| encode/qr-url | zxingcpp-v3 | 94.188 | 93.948 to 94.452 | 0.5 % | 209 |  |
| encode/qr-url | zint-default | 46.687 | 46.668 to 46.760 | 0.2 % | 424 |  |
| encode/qr-url | zint-v3 | 46.301 | 46.168 to 46.397 | 0.5 % | 428 |  |
| encode/qr-url | zxingcpp-net | 90.779 | 88.176 to 90.859 | 3.0 % | 218 |  |
| encode/qr-url | zxingcpp-net-own | 90.147 | 88.283 to 92.522 | 4.7 % | 215 |  |
| encode/qr-url | zxing-net | 177.730 | 172.647 to 178.562 | 3.3 % | 110 |  |
| encode/qr-url | qrcoder | 45.156 | 43.232 to 47.887 | 10.3 % | 414 |  |
| encode/qr-url | qrcodegenerator | 5.378 | 5.356 to 5.448 | 1.7 % | 3647 |  |
| encode/qr-url | codeglyphx | 182.604 | 175.206 to 183.844 | 4.7 % | 107 |  |
| encode/qr-url | zxing-java | 92.827 | 91.612 to 93.489 | 2.0 % | 1053 |  |
| encode/qr-url | libqrencode | 43.548 | 43.508 to 43.705 | 0.5 % | 455 |  |
| encode/qr-url | qrcode-default | 333.439 | 331.948 to 334.821 | 0.9 % | 57 |  |
| encode/qr-url | qrcode-v3 | 333.167 | 331.856 to 336.658 | 1.4 % | 58 |  |
| encode/qr-url | gozxing-default | 241.818 | 240.398 to 244.384 | 1.6 % | 81 |  |
| encode/qr-url | gozxing-v3 | 245.571 | 244.137 to 247.944 | 1.6 % | 80 |  |
| encode/qr-url | go-qrcode-default | 287.767 | 285.301 to 290.176 | 1.7 % | 68 |  |
| encode/qr-url | go-qrcode-v3 | 271.020 | 268.506 to 273.071 | 1.7 % | 73 |  |
| encode/qr-url | go-qr-default | 23.576 | 23.545 to 24.040 | 2.1 % | 833 |  |
| encode/qr-url | go-qr-v3 | 23.150 | 22.831 to 23.244 | 1.8 % | 854 |  |
| decode-matrix/qr-url | featherqr-jit | 0.779 | 0.769 to 0.788 | 2.4 % | 24309 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.834 | 0.829 to 0.849 | 2.3 % | 22757 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.953 | 0.949 to 0.972 | 2.4 % | 20284 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.905 | 0.902 to 0.907 | 0.6 % | 21364 |  |
| decode-matrix/qr-url | rqrr-default | 173.196 | 172.669 to 173.860 | 0.7 % | 113 |  |
| decode-matrix/qr-url | rqrr-v3 | 173.191 | 173.160 to 173.850 | 0.4 % | 115 |  |
| decode-matrix/qr-url | zxingcpp-default | 10.956 | 10.922 to 10.998 | 0.7 % | 1799 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 9.811 | 9.760 to 9.835 | 0.8 % | 2024 |  |
| decode-matrix/qr-url | zxing-net | 10.239 | 10.147 to 10.351 | 2.0 % | 1907 |  |
| decode-matrix/qr-url | codeglyphx | 11.117 | 11.062 to 11.160 | 0.9 % | 1754 |  |
| decode-matrix/qr-url | zxing-java | 6.442 | 6.415 to 6.455 | 0.6 % | 15139 |  |
| decode-matrix/qr-url | quirc-default | 7.842 | 7.837 to 7.897 | 0.8 % | 2536 |  |
| decode-matrix/qr-url | quirc-v3 | 7.754 | 7.694 to 7.756 | 0.8 % | 2556 |  |
| decode-matrix/qr-url | gozxing-default | 14.043 | 14.024 to 14.170 | 1.0 % | 1410 |  |
| decode-matrix/qr-url | gozxing-v3 | 14.047 | 13.997 to 14.171 | 1.2 % | 1405 |  |
| decode-image/qr-url | featherqr-jit | 29.110 | 28.908 to 29.231 | 1.1 % | 676 |  |
| decode-image/qr-url | featherqr-jit-noavx | 34.072 | 33.815 to 34.114 | 0.9 % | 570 |  |
| decode-image/qr-url | featherqr-aot-default | 38.394 | 38.246 to 38.462 | 0.6 % | 515 |  |
| decode-image/qr-url | featherqr-aot-v3 | 30.269 | 30.179 to 30.286 | 0.4 % | 657 |  |
| decode-image/qr-url | featherqr-jit-fast | 29.041 | 28.905 to 30.151 | 4.3 % | 676 |  |
| decode-image/qr-url | rqrr-default | 5465.395 | 5457.050 to 5499.041 | 0.8 % | 3 |  |
| decode-image/qr-url | rqrr-v3 | 4009.676 | 4006.182 to 4019.838 | 0.3 % | 4 |  |
| decode-image/qr-url | zxingcpp-default | 97.270 | 96.556 to 97.511 | 1.0 % | 204 |  |
| decode-image/qr-url | zxingcpp-v3 | 107.571 | 107.424 to 107.929 | 0.5 % | 185 |  |
| decode-image/qr-url | zxingcpp-net | 87.977 | 87.884 to 88.157 | 0.3 % | 226 |  |
| decode-image/qr-url | zxingcpp-net-own | 103.117 | 102.926 to 103.496 | 0.6 % | 190 |  |
| decode-image/qr-url | zxing-net | 364.308 | 354.957 to 387.658 | 9.0 % | 51 |  |
| decode-image/qr-url | codeglyphx | 687.507 | 684.548 to 699.576 | 2.2 % | 28 |  |
| decode-image/qr-url | boofcv | 677.394 | 674.686 to 685.914 | 1.7 % | 135 |  |
| decode-image/qr-url | zxing-java | 166.871 | 165.444 to 167.394 | 1.2 % | 580 |  |
| decode-image/qr-url | quirc-default | 920.494 | 918.230 to 921.131 | 0.3 % | 21 |  |
| decode-image/qr-url | quirc-v3 | 709.850 | 709.215 to 711.201 | 0.3 % | 28 |  |
| decode-image/qr-url | zbar | 1409.107 | 1407.791 to 1570.193 | 11.5 % | 12 |  |
| decode-image/qr-url | gozxing-default | 308.313 | 307.434 to 311.887 | 1.4 % | 64 |  |
| decode-image/qr-url | gozxing-v3 | 307.841 | 307.402 to 310.438 | 1.0 % | 64 |  |
| decode-image/qr-url | go-qr-default | 107.340 | 106.914 to 107.957 | 1.0 % | 184 |  |
| decode-image/qr-url | go-qr-v3 | 101.679 | 101.049 to 101.840 | 0.8 % | 195 |  |
| encode/qr-unicode | featherqr-jit | 2.190 | 2.171 to 3.018 | 38.7 % | 8674 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.745 | 3.723 to 3.852 | 3.4 % | 5103 |  |
| encode/qr-unicode | featherqr-aot-default | 4.677 | 4.635 to 4.733 | 2.1 % | 4184 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.635 | 2.610 to 2.787 | 6.7 % | 7120 |  |
| encode/qr-unicode | fast_qr-default | 67.753 | 67.527 to 71.434 | 5.8 % | 278 |  |
| encode/qr-unicode | fast_qr-v3 | 65.866 | 65.334 to 67.731 | 3.6 % | 294 |  |
| encode/qr-unicode | zxingcpp-default | 185.687 | 184.621 to 186.659 | 1.1 % | 106 |  |
| encode/qr-unicode | zxingcpp-v3 | 184.784 | 184.494 to 185.206 | 0.4 % | 107 |  |
| encode/qr-unicode | zint-default | 67.487 | 66.306 to 68.721 | 3.6 % | 284 |  |
| encode/qr-unicode | zint-v3 | 65.933 | 64.905 to 66.125 | 1.9 % | 296 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 273.038 | 264.937 to 275.281 | 3.8 % | 72 |  |
| encode/qr-unicode | qrcoder | 61.318 | 60.568 to 61.684 | 1.8 % | 321 |  |
| encode/qr-unicode | qrcodegenerator | 6.453 | 6.412 to 6.565 | 2.4 % | 3021 |  |
| encode/qr-unicode | codeglyphx | 251.199 | 242.430 to 254.666 | 4.9 % | 75 |  |
| encode/qr-unicode | zxing-java | 191.653 | 185.880 to 192.154 | 3.3 % | 515 |  |
| encode/qr-unicode | libqrencode | 58.283 | 58.198 to 58.521 | 0.6 % | 336 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 366.565 | 365.996 to 371.936 | 1.6 % | 53 |  |
| encode/qr-unicode | gozxing-v3 | 371.767 | 369.107 to 375.720 | 1.8 % | 53 |  |
| encode/qr-unicode | go-qrcode-default | 553.980 | 553.028 to 559.057 | 1.1 % | 35 |  |
| encode/qr-unicode | go-qrcode-v3 | 499.033 | 496.589 to 500.815 | 0.8 % | 39 |  |
| encode/qr-unicode | go-qr-default | 28.870 | 28.370 to 29.182 | 2.8 % | 684 |  |
| encode/qr-unicode | go-qr-v3 | 27.662 | 27.451 to 28.355 | 3.3 % | 705 |  |
| decode-matrix/qr-unicode | featherqr-jit | 1.121 | 1.109 to 1.127 | 1.7 % | 17054 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 1.184 | 1.180 to 1.207 | 2.2 % | 16191 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.333 | 1.330 to 1.334 | 0.3 % | 14651 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 1.250 | 1.242 to 1.254 | 1.0 % | 15513 |  |
| decode-matrix/qr-unicode | rqrr-default | 320.466 | 320.030 to 320.887 | 0.3 % | 62 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 320.656 | 320.457 to 321.155 | 0.2 % | 61 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 14.655 | 14.627 to 14.665 | 0.3 % | 1354 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 13.476 | 13.446 to 13.951 | 3.7 % | 1418 |  |
| decode-matrix/qr-unicode | zxing-net | 17.671 | 17.624 to 17.866 | 1.4 % | 1115 |  |
| decode-matrix/qr-unicode | codeglyphx | 16.216 | 16.161 to 16.302 | 0.9 % | 1223 |  |
| decode-matrix/qr-unicode | zxing-java | 10.962 | 10.688 to 11.009 | 2.9 % | 8918 |  |
| decode-matrix/qr-unicode | quirc-default | 12.944 | 12.821 to 13.037 | 1.7 % | 1530 |  |
| decode-matrix/qr-unicode | quirc-v3 | 12.387 | 11.446 to 12.509 | 8.6 % | 1608 |  |
| decode-matrix/qr-unicode | gozxing-default | 23.676 | 23.502 to 23.778 | 1.2 % | 840 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 22.552 | 22.291 to 22.616 | 1.4 % | 882 |  |
| decode-image/qr-unicode | featherqr-jit | 32.084 | 31.331 to 32.167 | 2.6 % | 620 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 38.526 | 38.197 to 38.856 | 1.7 % | 513 |  |
| decode-image/qr-unicode | featherqr-aot-default | 43.100 | 42.977 to 43.203 | 0.5 % | 460 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 33.189 | 33.126 to 33.342 | 0.7 % | 598 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 32.017 | 31.817 to 32.366 | 1.7 % | 621 |  |
| decode-image/qr-unicode | rqrr-default | 5998.903 | 5985.793 to 6014.650 | 0.5 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 4494.547 | 4492.866 to 4502.015 | 0.2 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 118.594 | 118.463 to 118.761 | 0.3 % | 166 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 131.474 | 131.310 to 132.199 | 0.7 % | 151 |  |
| decode-image/qr-unicode | zxingcpp-net | 106.258 | 105.979 to 106.814 | 0.8 % | 186 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 126.109 | 125.738 to 126.343 | 0.5 % | 155 |  |
| decode-image/qr-unicode | zxing-net | 457.249 | 450.007 to 487.822 | 8.3 % | 41 |  |
| decode-image/qr-unicode | codeglyphx | 846.243 | 840.975 to 868.186 | 3.2 % | 23 |  |
| decode-image/qr-unicode | boofcv | 818.384 | 805.751 to 827.713 | 2.7 % | 114 |  |
| decode-image/qr-unicode | zxing-java | 206.063 | 204.372 to 208.669 | 2.1 % | 463 |  |
| decode-image/qr-unicode | quirc-default | 980.795 | 980.017 to 981.561 | 0.2 % | 20 |  |
| decode-image/qr-unicode | quirc-v3 | 763.802 | 763.022 to 764.159 | 0.1 % | 25 |  |
| decode-image/qr-unicode | zbar | 1772.647 | 1761.558 to 1778.543 | 1.0 % | 11 |  |
| decode-image/qr-unicode | gozxing-default | 388.982 | 387.830 to 391.576 | 1.0 % | 51 |  |
| decode-image/qr-unicode | gozxing-v3 | 384.781 | 383.703 to 387.972 | 1.1 % | 51 |  |
| decode-image/qr-unicode | go-qr-default | 128.810 | 128.523 to 128.846 | 0.3 % | 153 |  |
| decode-image/qr-unicode | go-qr-v3 | 122.962 | 121.938 to 123.178 | 1.0 % | 161 |  |
| encode/qr-wifi | featherqr-jit | 2.026 | 2.017 to 2.069 | 2.5 % | 9537 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.131 | 3.111 to 3.158 | 1.5 % | 6264 |  |
| encode/qr-wifi | featherqr-aot-default | 3.984 | 3.959 to 4.009 | 1.2 % | 4942 |  |
| encode/qr-wifi | featherqr-aot-v3 | 2.409 | 2.378 to 2.512 | 5.6 % | 7854 |  |
| encode/qr-wifi | fast_qr-default | 54.585 | 54.231 to 58.549 | 7.9 % | 354 |  |
| encode/qr-wifi | fast_qr-v3 | 52.764 | 52.284 to 54.251 | 3.7 % | 366 |  |
| encode/qr-wifi | zxingcpp-default | 93.909 | 91.702 to 94.847 | 3.3 % | 210 |  |
| encode/qr-wifi | zxingcpp-v3 | 94.284 | 94.046 to 94.316 | 0.3 % | 211 |  |
| encode/qr-wifi | zint-default | 46.056 | 45.975 to 46.362 | 0.8 % | 428 |  |
| encode/qr-wifi | zint-v3 | 45.578 | 45.493 to 45.622 | 0.3 % | 426 |  |
| encode/qr-wifi | zxingcpp-net | 90.288 | 88.188 to 90.886 | 3.0 % | 220 |  |
| encode/qr-wifi | zxingcpp-net-own | 89.789 | 88.459 to 90.342 | 2.1 % | 220 |  |
| encode/qr-wifi | zxing-net | 179.480 | 168.267 to 180.559 | 6.8 % | 109 |  |
| encode/qr-wifi | qrcoder | 44.693 | 43.375 to 45.402 | 4.5 % | 436 |  |
| encode/qr-wifi | qrcodegenerator | 5.534 | 5.457 to 5.654 | 3.6 % | 3510 |  |
| encode/qr-wifi | codeglyphx | 178.588 | 165.908 to 185.292 | 10.9 % | 104 |  |
| encode/qr-wifi | zxing-java | 96.232 | 88.905 to 98.013 | 9.5 % | 1012 |  |
| encode/qr-wifi | libqrencode | 43.499 | 43.465 to 43.687 | 0.5 % | 456 |  |
| encode/qr-wifi | qrcode-default | 335.254 | 334.189 to 337.392 | 1.0 % | 59 |  |
| encode/qr-wifi | qrcode-v3 | 334.859 | 330.736 to 334.962 | 1.3 % | 59 |  |
| encode/qr-wifi | gozxing-default | 240.071 | 238.621 to 242.795 | 1.7 % | 82 |  |
| encode/qr-wifi | gozxing-v3 | 247.392 | 243.789 to 248.503 | 1.9 % | 80 |  |
| encode/qr-wifi | go-qrcode-default | 288.266 | 287.182 to 290.190 | 1.0 % | 68 |  |
| encode/qr-wifi | go-qrcode-v3 | 273.954 | 269.101 to 274.157 | 1.8 % | 72 |  |
| encode/qr-wifi | go-qr-default | 23.182 | 23.114 to 23.528 | 1.8 % | 845 |  |
| encode/qr-wifi | go-qr-v3 | 22.593 | 22.398 to 22.659 | 1.2 % | 878 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.812 | 0.792 to 0.820 | 3.4 % | 23354 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.884 | 0.859 to 0.895 | 4.1 % | 21870 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.967 | 0.963 to 0.979 | 1.7 % | 19943 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.940 | 0.937 to 0.943 | 0.7 % | 20497 |  |
| decode-matrix/qr-wifi | rqrr-default | 172.262 | 171.936 to 172.851 | 0.5 % | 115 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 172.195 | 172.124 to 172.293 | 0.1 % | 115 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 10.901 | 10.866 to 10.914 | 0.4 % | 1827 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 9.752 | 9.722 to 9.780 | 0.6 % | 2024 |  |
| decode-matrix/qr-wifi | zxing-net | 10.403 | 10.220 to 10.439 | 2.1 % | 1895 |  |
| decode-matrix/qr-wifi | codeglyphx | 10.015 | 9.957 to 10.023 | 0.7 % | 1978 |  |
| decode-matrix/qr-wifi | zxing-java | 6.949 | 6.474 to 6.991 | 7.4 % | 13872 |  |
| decode-matrix/qr-wifi | quirc-default | 8.649 | 7.951 to 8.687 | 8.5 % | 2291 |  |
| decode-matrix/qr-wifi | quirc-v3 | 8.369 | 7.715 to 8.561 | 10.1 % | 2281 |  |
| decode-matrix/qr-wifi | gozxing-default | 15.104 | 15.063 to 15.178 | 0.8 % | 1275 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 14.001 | 13.993 to 14.137 | 1.0 % | 1412 |  |
| decode-image/qr-wifi | featherqr-jit | 27.488 | 26.944 to 27.546 | 2.2 % | 725 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 32.294 | 32.155 to 32.516 | 1.1 % | 613 |  |
| decode-image/qr-wifi | featherqr-aot-default | 36.096 | 36.068 to 36.120 | 0.1 % | 550 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 28.277 | 28.224 to 28.354 | 0.5 % | 690 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 27.468 | 27.142 to 27.491 | 1.3 % | 725 |  |
| decode-image/qr-wifi | rqrr-default | 5440.715 | 5433.033 to 5445.599 | 0.2 % | 3 |  |
| decode-image/qr-wifi | rqrr-v3 | 3987.758 | 3983.551 to 3994.519 | 0.3 % | 4 |  |
| decode-image/qr-wifi | zxingcpp-default | 99.445 | 99.114 to 99.830 | 0.7 % | 199 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 110.367 | 110.037 to 110.487 | 0.4 % | 180 |  |
| decode-image/qr-wifi | zxingcpp-net | 89.693 | 89.243 to 89.949 | 0.8 % | 221 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 105.598 | 105.424 to 107.498 | 2.0 % | 185 |  |
| decode-image/qr-wifi | zxing-net | 367.094 | 352.629 to 395.040 | 11.6 % | 50 |  |
| decode-image/qr-wifi | codeglyphx | 681.036 | 675.770 to 696.917 | 3.1 % | 28 |  |
| decode-image/qr-wifi | boofcv | 682.256 | 680.456 to 693.178 | 1.9 % | 134 |  |
| decode-image/qr-wifi | zxing-java | 163.981 | 163.253 to 165.549 | 1.4 % | 585 |  |
| decode-image/qr-wifi | quirc-default | 904.082 | 903.853 to 904.535 | 0.1 % | 22 |  |
| decode-image/qr-wifi | quirc-v3 | 693.856 | 693.362 to 694.839 | 0.2 % | 28 |  |
| decode-image/qr-wifi | zbar | 1439.433 | 1432.859 to 1447.508 | 1.0 % | 13 |  |
| decode-image/qr-wifi | gozxing-default | 308.215 | 304.926 to 308.432 | 1.1 % | 64 |  |
| decode-image/qr-wifi | gozxing-v3 | 305.986 | 303.754 to 307.016 | 1.1 % | 65 |  |
| decode-image/qr-wifi | go-qr-default | 107.419 | 107.072 to 107.568 | 0.5 % | 184 |  |
| decode-image/qr-wifi | go-qr-v3 | 101.952 | 101.558 to 102.279 | 0.7 % | 194 |  |
| encode/microqr-numeric | featherqr-jit | 0.244 | 0.242 to 0.256 | 5.7 % | 70252 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.332 | 0.326 to 0.364 | 11.4 % | 54581 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.369 | 0.366 to 0.380 | 3.9 % | 50407 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.319 | 0.313 to 0.323 | 3.2 % | 58703 |  |
| encode/microqr-numeric | zxingcpp-default | 7.357 | 7.325 to 7.390 | 0.9 % | 2664 |  |
| encode/microqr-numeric | zxingcpp-v3 | 7.494 | 7.452 to 7.628 | 2.3 % | 2435 |  |
| encode/microqr-numeric | zint-default | 2.547 | 2.541 to 2.554 | 0.5 % | 7755 |  |
| encode/microqr-numeric | zint-v3 | 2.534 | 2.531 to 2.555 | 0.9 % | 7682 |  |
| encode/microqr-numeric | zxingcpp-net | 8.412 | 8.384 to 8.462 | 0.9 % | 2327 |  |
| encode/microqr-numeric | zxingcpp-net-own | 7.643 | 7.555 to 7.734 | 2.3 % | 2571 |  |
| encode/microqr-numeric | qrcoder | 2.317 | 2.268 to 2.341 | 3.1 % | 8408 |  |
| encode/microqr-numeric | codeglyphx | 4.103 | 4.024 to 4.349 | 7.9 % | 4584 |  |
| encode/microqr-numeric | libqrencode | 1.643 | 1.638 to 1.665 | 1.6 % | 11834 |  |
| encode/microqr-numeric | qrcode-default | 3.663 | 3.648 to 3.702 | 1.5 % | 5299 |  |
| encode/microqr-numeric | qrcode-v3 | 3.502 | 3.463 to 3.601 | 3.9 % | 5636 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.337 | 0.335 to 0.342 | 2.1 % | 56244 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.358 | 0.356 to 0.364 | 2.2 % | 53168 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.385 | 0.383 to 0.388 | 1.1 % | 48830 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.371 | 0.370 to 0.372 | 0.5 % | 47960 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 2.779 | 2.740 to 2.859 | 4.3 % | 7028 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 2.669 | 2.654 to 2.729 | 2.8 % | 7261 |  |
| decode-matrix/microqr-numeric | codeglyphx | 2.083 | 2.051 to 2.089 | 1.8 % | 9421 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.458 | 7.426 to 7.757 | 4.4 % | 2643 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 8.408 | 8.281 to 8.422 | 1.7 % | 2333 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 9.852 | 9.819 to 9.982 | 1.7 % | 1994 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 8.066 | 8.058 to 8.082 | 0.3 % | 2416 |  |
| decode-image/microqr-numeric | zxingcpp-default | 124.317 | 124.137 to 124.371 | 0.2 % | 159 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 120.568 | 120.151 to 121.105 | 0.8 % | 164 |  |
| decode-image/microqr-numeric | zxingcpp-net | 121.121 | 120.884 to 121.869 | 0.8 % | 159 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 127.670 | 127.175 to 128.311 | 0.9 % | 155 |  |
| decode-image/microqr-numeric | codeglyphx | 152.989 | 151.060 to 153.031 | 1.3 % | 122 |  |
| decode-image/microqr-numeric | boofcv | 229.597 | 227.963 to 232.798 | 2.1 % | 410 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.322 | 0.319 to 0.332 | 4.0 % | 56932 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.404 | 0.394 to 0.443 | 12.3 % | 44739 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.460 | 0.459 to 0.462 | 0.6 % | 42041 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.377 | 0.373 to 0.383 | 2.7 % | 48795 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 8.524 | 8.499 to 8.584 | 1.0 % | 2310 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 8.859 | 8.837 to 8.869 | 0.4 % | 2237 |  |
| encode/microqr-alphanumeric | zint-default | 3.043 | 3.040 to 3.056 | 0.5 % | 6498 |  |
| encode/microqr-alphanumeric | zint-v3 | 3.050 | 3.033 to 3.067 | 1.1 % | 6463 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 9.608 | 9.543 to 10.105 | 5.9 % | 1963 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 8.895 | 8.793 to 8.941 | 1.7 % | 2221 |  |
| encode/microqr-alphanumeric | qrcoder | 3.204 | 3.149 to 3.263 | 3.5 % | 6053 |  |
| encode/microqr-alphanumeric | codeglyphx | 5.992 | 5.712 to 6.080 | 6.1 % | 3389 |  |
| encode/microqr-alphanumeric | libqrencode | 2.274 | 2.270 to 2.287 | 0.7 % | 8600 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.462 | 0.455 to 0.464 | 1.8 % | 42335 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.514 | 0.509 to 0.525 | 3.3 % | 39370 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.500 | 0.499 to 0.515 | 3.2 % | 36545 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.500 | 0.499 to 0.501 | 0.3 % | 36568 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 4.193 | 4.161 to 4.215 | 1.3 % | 4718 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 3.940 | 3.895 to 4.037 | 3.6 % | 4926 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.619 | 2.537 to 2.766 | 8.7 % | 7309 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 9.827 | 9.794 to 9.893 | 1.0 % | 2003 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 10.751 | 10.679 to 10.908 | 2.1 % | 1826 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 12.424 | 12.404 to 12.549 | 1.2 % | 1582 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 10.823 | 10.812 to 10.857 | 0.4 % | 1830 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 134.602 | 134.505 to 134.891 | 0.3 % | 148 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 131.415 | 130.918 to 134.363 | 2.6 % | 149 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 129.408 | 128.981 to 130.555 | 1.2 % | 153 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 138.144 | 138.030 to 138.461 | 0.3 % | 142 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 199.632 | 198.423 to 201.852 | 1.7 % | 96 |  |
| decode-image/microqr-alphanumeric | boofcv | 284.329 | 283.452 to 287.347 | 1.4 % | 339 |  |
| encode/microqr-byte | featherqr-jit | 0.322 | 0.320 to 0.341 | 6.6 % | 56409 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.484 | 0.471 to 0.487 | 3.3 % | 39434 |  |
| encode/microqr-byte | featherqr-aot-default | 0.529 | 0.527 to 0.540 | 2.4 % | 36228 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.380 | 0.376 to 0.404 | 7.2 % | 47237 |  |
| encode/microqr-byte | zxingcpp-default | 9.083 | 9.058 to 9.250 | 2.1 % | 2142 |  |
| encode/microqr-byte | zxingcpp-v3 | 9.460 | 9.414 to 9.464 | 0.5 % | 2090 |  |
| encode/microqr-byte | zint-default | 3.249 | 3.227 to 3.268 | 1.3 % | 6016 |  |
| encode/microqr-byte | zint-v3 | 3.245 | 3.235 to 3.250 | 0.5 % | 6110 |  |
| encode/microqr-byte | zxingcpp-net | 10.231 | 10.192 to 10.239 | 0.5 % | 1937 |  |
| encode/microqr-byte | zxingcpp-net-own | 9.515 | 9.453 to 9.562 | 1.2 % | 2077 |  |
| encode/microqr-byte | qrcoder | 4.150 | 4.081 to 4.260 | 4.3 % | 4560 |  |
| encode/microqr-byte | codeglyphx | 7.698 | 7.575 to 7.916 | 4.4 % | 2503 |  |
| encode/microqr-byte | libqrencode | 2.976 | 2.973 to 2.996 | 0.8 % | 6631 |  |
| encode/microqr-byte | qrcode-default | 6.202 | 6.139 to 6.300 | 2.6 % | 3161 |  |
| encode/microqr-byte | qrcode-v3 | 5.978 | 5.754 to 6.061 | 5.1 % | 3275 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.556 | 0.548 to 0.581 | 5.9 % | 34560 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.599 | 0.586 to 0.619 | 5.5 % | 33219 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.622 | 0.622 to 0.665 | 7.0 % | 29136 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.619 | 0.617 to 0.642 | 4.1 % | 29945 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 4.219 | 4.212 to 4.232 | 0.5 % | 4684 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 3.946 | 3.935 to 3.965 | 0.7 % | 5015 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.755 | 3.692 to 3.768 | 2.0 % | 5171 |  |
| decode-image/microqr-byte | featherqr-jit | 9.151 | 9.116 to 9.253 | 1.5 % | 2155 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 10.550 | 10.477 to 10.611 | 1.3 % | 1876 |  |
| decode-image/microqr-byte | featherqr-aot-default | 12.251 | 12.220 to 12.260 | 0.3 % | 1621 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 9.833 | 9.776 to 9.886 | 1.1 % | 2007 |  |
| decode-image/microqr-byte | zxingcpp-default | 135.178 | 134.997 to 135.571 | 0.4 % | 146 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 132.565 | 132.235 to 132.863 | 0.5 % | 150 |  |
| decode-image/microqr-byte | zxingcpp-net | 129.924 | 128.971 to 130.401 | 1.1 % | 152 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 139.439 | 137.929 to 139.796 | 1.3 % | 142 |  |
| decode-image/microqr-byte | codeglyphx | 254.753 | 250.710 to 257.017 | 2.5 % | 76 |  |
| decode-image/microqr-byte | boofcv | 301.210 | 300.373 to 302.274 | 0.6 % | 321 |  |
| encode/rmqr-numeric | featherqr-jit | 0.306 | 0.298 to 0.309 | 3.5 % | 60344 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.310 | 0.302 to 0.313 | 3.5 % | 58878 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.359 | 0.353 to 0.361 | 2.4 % | 51745 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.322 | 0.321 to 0.323 | 0.8 % | 54654 |  |
| encode/rmqr-numeric | zxingcpp-default | 7.508 | 7.412 to 7.580 | 2.2 % | 2622 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 7.577 | 7.534 to 7.705 | 2.3 % | 2604 |  |
| encode/rmqr-numeric | zint-default | 2.284 | 2.282 to 2.314 | 1.4 % | 8507 |  |
| encode/rmqr-numeric | zint-v3 | 2.322 | 2.306 to 2.328 | 1.0 % | 8403 |  |
| encode/rmqr-numeric | zxingcpp-net | 8.608 | 8.542 to 8.634 | 1.1 % | 2278 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 7.770 | 7.732 to 7.798 | 0.9 % | 2513 |  |
| encode/rmqr-numeric | codeglyphx | 2.297 | 2.269 to 2.317 | 2.1 % | 8509 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.254 | 0.251 to 0.261 | 4.0 % | 66299 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.304 | 0.287 to 0.326 | 12.7 % | 58814 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.343 | 0.341 to 0.344 | 0.9 % | 52321 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.312 | 0.310 to 0.315 | 1.6 % | 60902 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 3.843 | 3.819 to 3.881 | 1.6 % | 5123 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 3.552 | 3.544 to 3.577 | 0.9 % | 5529 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.311 | 3.257 to 3.328 | 2.1 % | 5922 |  |
| decode-image/rmqr-numeric | featherqr-jit | 9.094 | 9.008 to 9.152 | 1.6 % | 2158 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 10.652 | 10.609 to 10.743 | 1.3 % | 1848 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 12.737 | 12.714 to 12.784 | 0.5 % | 1560 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 9.912 | 9.860 to 9.921 | 0.6 % | 1984 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 150.829 | 150.606 to 151.433 | 0.5 % | 130 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 147.207 | 147.091 to 148.754 | 1.1 % | 134 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 144.946 | 144.014 to 145.724 | 1.2 % | 137 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 155.366 | 155.162 to 158.217 | 2.0 % | 125 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.528 | 0.515 to 0.537 | 4.2 % | 34871 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.571 | 0.559 to 0.587 | 4.9 % | 30788 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.600 | 0.594 to 0.602 | 1.4 % | 31251 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.537 | 0.532 to 0.541 | 1.7 % | 34976 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 14.430 | 14.386 to 14.471 | 0.6 % | 1377 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 14.536 | 14.490 to 14.575 | 0.6 % | 1368 |  |
| encode/rmqr-alphanumeric | zint-default | 5.856 | 5.845 to 5.894 | 0.8 % | 3381 |  |
| encode/rmqr-alphanumeric | zint-v3 | 5.761 | 5.749 to 5.798 | 0.9 % | 3437 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 15.405 | 15.313 to 15.507 | 1.3 % | 1279 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 14.653 | 14.637 to 14.732 | 0.6 % | 1333 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.810 | 5.747 to 5.857 | 1.9 % | 3349 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.475 | 0.467 to 0.478 | 2.4 % | 36429 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.518 | 0.516 to 0.535 | 3.7 % | 32743 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.605 | 0.602 to 0.606 | 0.7 % | 31881 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.532 | 0.530 to 0.540 | 1.8 % | 35573 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 8.288 | 8.248 to 8.299 | 0.6 % | 2405 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 7.973 | 7.956 to 8.088 | 1.7 % | 2464 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 9.238 | 9.109 to 9.275 | 1.8 % | 2150 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 15.003 | 14.787 to 15.595 | 5.4 % | 1268 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 18.140 | 17.671 to 18.681 | 5.6 % | 1065 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 21.627 | 21.582 to 21.709 | 0.6 % | 908 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 16.577 | 16.533 to 16.637 | 0.6 % | 1193 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 299.901 | 299.108 to 303.006 | 1.3 % | 65 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 293.468 | 293.141 to 294.270 | 0.4 % | 67 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 283.219 | 280.564 to 283.728 | 1.1 % | 69 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 307.161 | 306.413 to 308.524 | 0.7 % | 64 |  |
| encode/rmqr-byte | featherqr-jit | 1.798 | 1.773 to 1.845 | 4.0 % | 10657 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 2.063 | 2.012 to 2.150 | 6.7 % | 9012 |  |
| encode/rmqr-byte | featherqr-aot-default | 2.164 | 2.151 to 2.168 | 0.8 % | 8936 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.852 | 1.826 to 1.880 | 2.9 % | 10457 |  |
| encode/rmqr-byte | zxingcpp-default | 42.724 | 42.710 to 43.004 | 0.7 % | 455 |  |
| encode/rmqr-byte | zxingcpp-v3 | 42.668 | 42.592 to 42.756 | 0.4 % | 465 |  |
| encode/rmqr-byte | zint-default | 20.515 | 20.485 to 20.569 | 0.4 % | 969 |  |
| encode/rmqr-byte | zint-v3 | 19.882 | 19.690 to 19.978 | 1.4 % | 995 |  |
| encode/rmqr-byte | zxingcpp-net | 44.371 | 43.859 to 45.060 | 2.7 % | 438 |  |
| encode/rmqr-byte | zxingcpp-net-own | 43.140 | 42.935 to 43.203 | 0.6 % | 455 |  |
| encode/rmqr-byte | codeglyphx | 21.537 | 21.341 to 22.079 | 3.4 % | 907 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.369 | 1.348 to 1.393 | 3.3 % | 13484 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.599 | 1.596 to 1.660 | 4.0 % | 11549 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.769 | 1.764 to 1.774 | 0.6 % | 11026 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.535 | 1.527 to 1.541 | 0.9 % | 12640 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 28.833 | 28.784 to 29.045 | 0.9 % | 687 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 29.582 | 29.533 to 29.612 | 0.3 % | 672 |  |
| decode-matrix/rmqr-byte | codeglyphx | 38.082 | 37.936 to 38.236 | 0.8 % | 520 |  |
| decode-image/rmqr-byte | featherqr-jit | 41.061 | 40.671 to 41.422 | 1.8 % | 483 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 51.116 | 50.659 to 51.672 | 2.0 % | 386 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 60.798 | 60.735 to 61.083 | 0.6 % | 324 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 44.896 | 44.763 to 45.292 | 1.2 % | 436 |  |
| decode-image/rmqr-byte | zxingcpp-default | 650.422 | 648.982 to 657.364 | 1.3 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 646.910 | 646.048 to 650.369 | 0.7 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-net | 591.614 | 590.700 to 594.612 | 0.7 % | 33 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 671.188 | 668.593 to 673.757 | 0.8 % | 29 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.319 (1.00) | 2.024 (1.53) | 2.600 (1.97) | 1.663 (1.26) | 33.511 (25.41) | 32.509 (24.65) | 47.925 (36.34) | 47.903 (36.32) | 23.791 (18.04) | 23.541 (17.85) | 46.007 (34.89) | 46.278 (35.09) | 52.123 (39.52) | 22.141 (16.79) | 4.190 (3.18) | 74.631 (56.59) | 44.821 (33.99) | 22.522 (17.08) | 141.680 (107.44) | 139.203 (105.56) | 68.873 (52.23) | 73.057 (55.40) | 100.057 (75.87) | 98.651 (74.81) | 16.400 (12.44) | 15.485 (11.74) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.524 (1.00) | 0.554 (1.06) | 0.637 (1.21) | 0.602 (1.15) |  |  | 6.052 (11.55) | 4.983 (9.51) |  |  |  |  | 3.091 (5.90) |  |  | 4.069 (7.76) | 2.259 (4.31) |  |  |  | 4.953 (9.45) | 5.031 (9.60) |  |  |  |  | 37.441 (71.43) | 37.543 (71.63) | 3.006 (5.74) | 3.091 (5.90) |  |  |  |
| decode-image/qr-numeric | 20.251 (1.00) | 23.003 (1.14) | 25.376 (1.25) | 20.537 (1.01) |  |  | 100.315 (4.95) | 105.060 (5.19) |  |  | 95.469 (4.71) | 105.544 (5.21) | 232.780 (11.49) |  |  | 423.193 (20.90) | 99.763 (4.93) |  |  |  | 179.267 (8.85) | 179.051 (8.84) |  |  | 69.279 (3.42) | 65.207 (3.22) | 4015.942 (198.30) | 2854.033 (140.93) | 668.659 (33.02) | 500.741 (24.73) | 20.389 (1.01) | 500.050 (24.69) | 856.845 (42.31) |
| encode/qr-alphanumeric | 1.688 (1.00) | 2.680 (1.59) | 3.420 (2.03) | 2.114 (1.25) | 43.578 (25.82) | 43.334 (25.67) | 68.189 (40.40) | 68.197 (40.40) | 33.659 (19.94) | 33.388 (19.78) | 65.753 (38.95) | 64.151 (38.00) | 82.342 (48.78) | 32.223 (19.09) | 5.055 (2.99) | 101.328 (60.03) | 65.833 (39.00) | 32.001 (18.96) | 229.294 (135.84) | 230.303 (136.44) | 135.924 (80.52) | 144.701 (85.72) | 161.578 (95.72) | 156.810 (92.90) | 19.983 (11.84) | 18.896 (11.19) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.661 (1.00) | 0.719 (1.09) | 0.782 (1.18) | 0.764 (1.16) |  |  | 8.276 (12.52) | 7.040 (10.65) |  |  |  |  | 5.315 (8.04) |  |  | 6.110 (9.24) | 3.474 (5.26) |  |  |  | 7.887 (11.93) | 7.932 (12.00) |  |  |  |  | 77.998 (118.01) | 78.044 (118.08) | 5.551 (8.40) | 5.352 (8.10) |  |  |  |
| decode-image/qr-alphanumeric | 24.583 (1.00) | 29.196 (1.19) | 32.190 (1.31) | 25.540 (1.04) |  |  | 80.644 (3.28) | 88.725 (3.61) |  |  | 73.811 (3.00) | 85.188 (3.47) | 283.305 (11.52) |  |  | 537.139 (21.85) | 134.083 (5.45) |  |  |  | 241.777 (9.84) | 240.378 (9.78) |  |  | 86.703 (3.53) | 81.762 (3.33) | 4964.087 (201.93) | 3556.825 (144.69) | 831.171 (33.81) | 628.760 (25.58) | 24.672 (1.00) | 603.466 (24.55) | 1118.291 (45.49) |
| encode/qr-url | 2.117 (1.00) | 3.258 (1.54) | 4.183 (1.98) | 2.502 (1.18) | 54.521 (25.75) | 51.987 (24.56) | 94.460 (44.62) | 94.188 (44.49) | 46.687 (22.05) | 46.301 (21.87) | 90.779 (42.88) | 90.147 (42.58) | 177.730 (83.95) | 45.156 (21.33) | 5.378 (2.54) | 182.604 (86.25) | 92.827 (43.85) | 43.548 (20.57) | 333.439 (157.49) | 333.167 (157.37) | 241.818 (114.22) | 245.571 (115.99) | 287.767 (135.92) | 271.020 (128.01) | 23.576 (11.14) | 23.150 (10.93) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.779 (1.00) | 0.834 (1.07) | 0.953 (1.22) | 0.905 (1.16) |  |  | 10.956 (14.06) | 9.811 (12.59) |  |  |  |  | 10.239 (13.14) |  |  | 11.117 (14.26) | 6.442 (8.26) |  |  |  | 14.043 (18.02) | 14.047 (18.02) |  |  |  |  | 173.196 (222.21) | 173.191 (222.21) | 7.842 (10.06) | 7.754 (9.95) |  |  |  |
| decode-image/qr-url | 29.110 (1.00) | 34.072 (1.17) | 38.394 (1.32) | 30.269 (1.04) |  |  | 97.270 (3.34) | 107.571 (3.70) |  |  | 87.977 (3.02) | 103.117 (3.54) | 364.308 (12.52) |  |  | 687.507 (23.62) | 166.871 (5.73) |  |  |  | 308.313 (10.59) | 307.841 (10.58) |  |  | 107.340 (3.69) | 101.679 (3.49) | 5465.395 (187.75) | 4009.676 (137.74) | 920.494 (31.62) | 709.850 (24.39) | 29.041 (1.00) | 677.394 (23.27) | 1409.107 (48.41) |
| encode/qr-unicode | 2.190 (1.00) | 3.745 (1.71) | 4.677 (2.14) | 2.635 (1.20) | 67.753 (30.93) | 65.866 (30.07) | 185.687 (84.78) | 184.784 (84.36) | 67.487 (30.81) | 65.933 (30.10) | rejected | rejected | 273.038 (124.66) | 61.318 (27.99) | 6.453 (2.95) | 251.199 (114.68) | 191.653 (87.50) | 58.283 (26.61) | rejected | rejected | 366.565 (167.36) | 371.767 (169.73) | 553.980 (252.92) | 499.033 (227.83) | 28.870 (13.18) | 27.662 (12.63) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 1.121 (1.00) | 1.184 (1.06) | 1.333 (1.19) | 1.250 (1.12) |  |  | 14.655 (13.07) | 13.476 (12.02) |  |  |  |  | 17.671 (15.77) |  |  | 16.216 (14.47) | 10.962 (9.78) |  |  |  | 23.676 (21.12) | 22.552 (20.12) |  |  |  |  | 320.466 (285.91) | 320.656 (286.08) | 12.944 (11.55) | 12.387 (11.05) |  |  |  |
| decode-image/qr-unicode | 32.084 (1.00) | 38.526 (1.20) | 43.100 (1.34) | 33.189 (1.03) |  |  | 118.594 (3.70) | 131.474 (4.10) |  |  | 106.258 (3.31) | 126.109 (3.93) | 457.249 (14.25) |  |  | 846.243 (26.38) | 206.063 (6.42) |  |  |  | 388.982 (12.12) | 384.781 (11.99) |  |  | 128.810 (4.01) | 122.962 (3.83) | 5998.903 (186.97) | 4494.547 (140.09) | 980.795 (30.57) | 763.802 (23.81) | 32.017 (1.00) | 818.384 (25.51) | 1772.647 (55.25) |
| encode/qr-wifi | 2.026 (1.00) | 3.131 (1.55) | 3.984 (1.97) | 2.409 (1.19) | 54.585 (26.95) | 52.764 (26.05) | 93.909 (46.36) | 94.284 (46.55) | 46.056 (22.74) | 45.578 (22.50) | 90.288 (44.57) | 89.789 (44.33) | 179.480 (88.60) | 44.693 (22.06) | 5.534 (2.73) | 178.588 (88.16) | 96.232 (47.51) | 43.499 (21.47) | 335.254 (165.51) | 334.859 (165.31) | 240.071 (118.52) | 247.392 (122.13) | 288.266 (142.31) | 273.954 (135.24) | 23.182 (11.44) | 22.593 (11.15) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.812 (1.00) | 0.884 (1.09) | 0.967 (1.19) | 0.940 (1.16) |  |  | 10.901 (13.43) | 9.752 (12.01) |  |  |  |  | 10.403 (12.82) |  |  | 10.015 (12.34) | 6.949 (8.56) |  |  |  | 15.104 (18.61) | 14.001 (17.25) |  |  |  |  | 172.262 (212.24) | 172.195 (212.16) | 8.649 (10.66) | 8.369 (10.31) |  |  |  |
| decode-image/qr-wifi | 27.488 (1.00) | 32.294 (1.17) | 36.096 (1.31) | 28.277 (1.03) |  |  | 99.445 (3.62) | 110.367 (4.02) |  |  | 89.693 (3.26) | 105.598 (3.84) | 367.094 (13.35) |  |  | 681.036 (24.78) | 163.981 (5.97) |  |  |  | 308.215 (11.21) | 305.986 (11.13) |  |  | 107.419 (3.91) | 101.952 (3.71) | 5440.715 (197.93) | 3987.758 (145.07) | 904.082 (32.89) | 693.856 (25.24) | 27.468 (1.00) | 682.256 (24.82) | 1439.433 (52.37) |
| encode/microqr-numeric | 0.244 (1.00) | 0.332 (1.36) | 0.369 (1.51) | 0.319 (1.31) |  |  | 7.357 (30.18) | 7.494 (30.74) | 2.547 (10.45) | 2.534 (10.40) | 8.412 (34.50) | 7.643 (31.35) |  | 2.317 (9.50) |  | 4.103 (16.83) |  | 1.643 (6.74) | 3.663 (15.02) | 3.502 (14.36) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.337 (1.00) | 0.358 (1.06) | 0.385 (1.14) | 0.371 (1.10) |  |  | 2.779 (8.26) | 2.669 (7.93) |  |  |  |  |  |  |  | 2.083 (6.19) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.458 (1.00) | 8.408 (1.13) | 9.852 (1.32) | 8.066 (1.08) |  |  | 124.317 (16.67) | 120.568 (16.17) |  |  | 121.121 (16.24) | 127.670 (17.12) |  |  |  | 152.989 (20.51) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 229.597 (30.79) |  |
| encode/microqr-alphanumeric | 0.322 (1.00) | 0.404 (1.25) | 0.460 (1.43) | 0.377 (1.17) |  |  | 8.524 (26.48) | 8.859 (27.52) | 3.043 (9.45) | 3.050 (9.47) | 9.608 (29.84) | 8.895 (27.63) |  | 3.204 (9.95) |  | 5.992 (18.61) |  | 2.274 (7.06) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.462 (1.00) | 0.514 (1.11) | 0.500 (1.08) | 0.500 (1.08) |  |  | 4.193 (9.07) | 3.940 (8.52) |  |  |  |  |  |  |  | 2.619 (5.67) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 9.827 (1.00) | 10.751 (1.09) | 12.424 (1.26) | 10.823 (1.10) |  |  | 134.602 (13.70) | 131.415 (13.37) |  |  | 129.408 (13.17) | 138.144 (14.06) |  |  |  | 199.632 (20.32) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 284.329 (28.93) |  |
| encode/microqr-byte | 0.322 (1.00) | 0.484 (1.50) | 0.529 (1.64) | 0.380 (1.18) |  |  | 9.083 (28.19) | 9.460 (29.36) | 3.249 (10.08) | 3.245 (10.07) | 10.231 (31.75) | 9.515 (29.53) |  | 4.150 (12.88) |  | 7.698 (23.89) |  | 2.976 (9.24) | 6.202 (19.25) | 5.978 (18.55) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.556 (1.00) | 0.599 (1.08) | 0.622 (1.12) | 0.619 (1.11) |  |  | 4.219 (7.58) | 3.946 (7.09) |  |  |  |  |  |  |  | 3.755 (6.75) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 9.151 (1.00) | 10.550 (1.15) | 12.251 (1.34) | 9.833 (1.07) |  |  | 135.178 (14.77) | 132.565 (14.49) |  |  | 129.924 (14.20) | 139.439 (15.24) |  |  |  | 254.753 (27.84) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 301.210 (32.92) |  |
| encode/rmqr-numeric | 0.306 (1.00) | 0.310 (1.01) | 0.359 (1.17) | 0.322 (1.05) |  |  | 7.508 (24.53) | 7.577 (24.76) | 2.284 (7.46) | 2.322 (7.59) | 8.608 (28.13) | 7.770 (25.39) |  |  |  | 2.297 (7.51) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.254 (1.00) | 0.304 (1.20) | 0.343 (1.35) | 0.312 (1.23) |  |  | 3.843 (15.16) | 3.552 (14.01) |  |  |  |  |  |  |  | 3.311 (13.06) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 9.094 (1.00) | 10.652 (1.17) | 12.737 (1.40) | 9.912 (1.09) |  |  | 150.829 (16.59) | 147.207 (16.19) |  |  | 144.946 (15.94) | 155.366 (17.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.528 (1.00) | 0.571 (1.08) | 0.600 (1.14) | 0.537 (1.02) |  |  | 14.430 (27.35) | 14.536 (27.55) | 5.856 (11.10) | 5.761 (10.92) | 15.405 (29.20) | 14.653 (27.77) |  |  |  | 5.810 (11.01) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.475 (1.00) | 0.518 (1.09) | 0.605 (1.27) | 0.532 (1.12) |  |  | 8.288 (17.44) | 7.973 (16.78) |  |  |  |  |  |  |  | 9.238 (19.44) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 15.003 (1.00) | 18.140 (1.21) | 21.627 (1.44) | 16.577 (1.10) |  |  | 299.901 (19.99) | 293.468 (19.56) |  |  | 283.219 (18.88) | 307.161 (20.47) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.798 (1.00) | 2.063 (1.15) | 2.164 (1.20) | 1.852 (1.03) |  |  | 42.724 (23.76) | 42.668 (23.73) | 20.515 (11.41) | 19.882 (11.06) | 44.371 (24.68) | 43.140 (24.00) |  |  |  | 21.537 (11.98) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.369 (1.00) | 1.599 (1.17) | 1.769 (1.29) | 1.535 (1.12) |  |  | 28.833 (21.06) | 29.582 (21.61) |  |  |  |  |  |  |  | 38.082 (27.82) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 41.061 (1.00) | 51.116 (1.24) | 60.798 (1.48) | 44.896 (1.09) |  |  | 650.422 (15.84) | 646.910 (15.75) |  |  | 591.614 (14.41) | 671.188 (16.35) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
