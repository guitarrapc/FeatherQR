5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=16 gfni |
| featherqr-aot-default | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-x64 | nativeaot default | vector128 vectorByteCount=16 gfni |
| featherqr-aot-v3 | FeatherQR 2.0.0-rc.1 | .NET 10.0.15 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 gfni |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| fast_qr-v3 | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | -C target-cpu=x86-64-v3 |  |
| zxingcpp-default | zxing-cpp 3.2.0 | g++ 13.3.0 | default |  |
| zxingcpp-v3 | zxing-cpp 3.2.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zint-v3 | libzint 2.16.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zxingcpp-net | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-x64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-x64 | jit |  |
| zxing-java | ZXing 3.5.4 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.15.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| qrcode-v3 | qrcode 0.15.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | -C target-cpu=x86-64-v3 |  |
| gozxing-default | gozxing 0.1.1 | go1.27.4 | default |  |
| gozxing-v3 | gozxing 0.1.1 | go1.27.4 | GOAMD64=v3 |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.4 | default |  |
| go-qrcode-v3 | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.4 | GOAMD64=v3 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | -C target-cpu=x86-64-v3 |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| quirc-v3 | quirc 1.2 | g++ 13.3.0 | -march=x86-64-v3 |  |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 0.984 | 0.976 to 0.999 | 2.4 % | 19254 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.548 | 1.544 to 1.563 | 1.3 % | 12714 |  |
| encode/qr-numeric | featherqr-aot-default | 1.920 | 1.902 to 1.924 | 1.1 % | 10279 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.249 | 1.238 to 1.500 | 21.0 % | 12852 |  |
| encode/qr-numeric | fast_qr-default | 27.310 | 27.240 to 27.525 | 1.0 % | 727 |  |
| encode/qr-numeric | fast_qr-v3 | 27.364 | 27.264 to 29.373 | 7.7 % | 680 |  |
| encode/qr-numeric | zxingcpp-default | 37.853 | 37.633 to 38.200 | 1.5 % | 523 |  |
| encode/qr-numeric | zxingcpp-v3 | 44.965 | 44.481 to 45.212 | 1.6 % | 438 |  |
| encode/qr-numeric | zint-default | 26.876 | 26.815 to 27.032 | 0.8 % | 741 |  |
| encode/qr-numeric | zint-v3 | 24.431 | 24.322 to 24.693 | 1.5 % | 810 |  |
| encode/qr-numeric | zxingcpp-net | 39.542 | 39.339 to 39.766 | 1.1 % | 502 |  |
| encode/qr-numeric | zxingcpp-net-own | 41.417 | 41.134 to 41.671 | 1.3 % | 479 |  |
| encode/qr-numeric | zxing-java | 31.773 | 31.578 to 32.852 | 4.0 % | 3026 |  |
| encode/qr-numeric | libqrencode | 17.019 | 16.921 to 17.217 | 1.7 % | 1157 |  |
| encode/qr-numeric | qrcode-default | 93.724 | 92.865 to 94.800 | 2.1 % | 210 |  |
| encode/qr-numeric | qrcode-v3 | 89.922 | 89.399 to 90.180 | 0.9 % | 221 |  |
| encode/qr-numeric | gozxing-default | 64.174 | 63.568 to 64.922 | 2.1 % | 307 |  |
| encode/qr-numeric | gozxing-v3 | 66.410 | 65.990 to 67.389 | 2.1 % | 297 |  |
| encode/qr-numeric | go-qrcode-default | 82.553 | 81.578 to 86.449 | 5.9 % | 233 |  |
| encode/qr-numeric | go-qrcode-v3 | 81.863 | 80.748 to 86.072 | 6.5 % | 232 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.351 | 0.347 to 0.355 | 2.3 % | 50954 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.382 | 0.380 to 0.389 | 2.4 % | 47364 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.423 | 0.422 to 0.429 | 1.9 % | 43180 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.403 | 0.402 to 0.404 | 0.5 % | 46684 |  |
| decode-matrix/qr-numeric | rqrr-default | 34.603 | 34.592 to 35.039 | 1.3 % | 571 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 34.373 | 34.346 to 34.396 | 0.1 % | 577 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 4.037 | 4.026 to 4.086 | 1.5 % | 4895 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 3.922 | 3.917 to 3.961 | 1.1 % | 5022 |  |
| decode-matrix/qr-numeric | zxing-java | 2.074 | 1.882 to 2.097 | 10.4 % | 46988 |  |
| decode-matrix/qr-numeric | quirc-default | 1.854 | 1.828 to 1.867 | 2.1 % | 10502 |  |
| decode-matrix/qr-numeric | quirc-v3 | 1.906 | 1.892 to 1.922 | 1.6 % | 10237 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.893 | 3.881 to 3.911 | 0.8 % | 5071 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 3.999 | 3.983 to 4.035 | 1.3 % | 4936 |  |
| decode-image/qr-numeric | featherqr-jit | 13.156 | 13.077 to 13.241 | 1.3 % | 1507 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 14.150 | 14.060 to 14.190 | 0.9 % | 1405 |  |
| decode-image/qr-numeric | featherqr-aot-default | 17.322 | 17.285 to 17.549 | 1.5 % | 1141 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 14.052 | 13.963 to 14.104 | 1.0 % | 1415 |  |
| decode-image/qr-numeric | rqrr-default | 3123.103 | 3118.309 to 3125.481 | 0.2 % | 6 |  |
| decode-image/qr-numeric | rqrr-v3 | 2599.964 | 2586.515 to 2601.099 | 0.6 % | 7 |  |
| decode-image/qr-numeric | zxingcpp-default | 85.966 | 85.355 to 86.827 | 1.7 % | 230 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 87.314 | 87.016 to 88.014 | 1.1 % | 226 |  |
| decode-image/qr-numeric | zxingcpp-net | 71.933 | 71.580 to 72.658 | 1.5 % | 274 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 89.385 | 88.969 to 90.074 | 1.2 % | 221 |  |
| decode-image/qr-numeric | boofcv | 463.398 | 444.799 to 472.919 | 6.1 % | 212 |  |
| decode-image/qr-numeric | zxing-java | 114.616 | 109.123 to 115.870 | 5.9 % | 856 |  |
| decode-image/qr-numeric | quirc-default | 602.151 | 600.278 to 606.611 | 1.1 % | 32 |  |
| decode-image/qr-numeric | quirc-v3 | 512.394 | 510.599 to 517.026 | 1.3 % | 38 |  |
| decode-image/qr-numeric | zbar | 629.526 | 624.557 to 637.323 | 2.0 % | 31 |  |
| decode-image/qr-numeric | gozxing-default | 149.738 | 148.495 to 150.028 | 1.0 % | 133 |  |
| decode-image/qr-numeric | gozxing-v3 | 151.023 | 150.385 to 151.864 | 1.0 % | 131 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.233 | 1.213 to 1.264 | 4.1 % | 15347 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.053 | 2.032 to 2.071 | 1.9 % | 9561 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.598 | 2.578 to 2.600 | 0.9 % | 7601 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 1.628 | 1.622 to 2.209 | 36.0 % | 8949 |  |
| encode/qr-alphanumeric | fast_qr-default | 35.280 | 35.093 to 35.664 | 1.6 % | 559 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 35.671 | 35.556 to 35.981 | 1.2 % | 554 |  |
| encode/qr-alphanumeric | zxingcpp-default | 80.558 | 79.695 to 81.367 | 2.1 % | 245 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 84.721 | 84.092 to 85.264 | 1.4 % | 234 |  |
| encode/qr-alphanumeric | zint-default | 61.661 | 60.919 to 61.919 | 1.6 % | 320 |  |
| encode/qr-alphanumeric | zint-v3 | 57.914 | 57.740 to 58.037 | 0.5 % | 341 |  |
| encode/qr-alphanumeric | zxingcpp-net | 79.697 | 79.372 to 80.861 | 1.9 % | 246 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 76.820 | 76.355 to 77.861 | 2.0 % | 256 |  |
| encode/qr-alphanumeric | zxing-java | 86.482 | 84.370 to 89.465 | 5.9 % | 1115 |  |
| encode/qr-alphanumeric | libqrencode | 23.844 | 23.776 to 24.086 | 1.3 % | 830 |  |
| encode/qr-alphanumeric | qrcode-default | 165.919 | 165.467 to 167.671 | 1.3 % | 119 |  |
| encode/qr-alphanumeric | qrcode-v3 | 169.279 | 168.564 to 170.614 | 1.2 % | 117 |  |
| encode/qr-alphanumeric | gozxing-default | 136.538 | 136.091 to 138.294 | 1.6 % | 141 |  |
| encode/qr-alphanumeric | gozxing-v3 | 134.877 | 134.251 to 135.990 | 1.3 % | 147 |  |
| encode/qr-alphanumeric | go-qrcode-default | 156.613 | 154.636 to 161.231 | 4.2 % | 124 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 156.379 | 154.772 to 159.814 | 3.2 % | 125 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.467 | 0.453 to 0.471 | 3.8 % | 40491 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.505 | 0.493 to 0.507 | 2.8 % | 37277 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.557 | 0.555 to 0.563 | 1.3 % | 33930 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.517 | 0.513 to 0.518 | 1.0 % | 36604 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 72.657 | 72.593 to 73.445 | 1.2 % | 272 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 72.364 | 72.329 to 73.005 | 0.9 % | 273 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.582 | 5.570 to 5.800 | 4.1 % | 3460 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 5.462 | 5.438 to 5.521 | 1.5 % | 3617 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.822 | 3.800 to 3.838 | 1.0 % | 25894 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.450 | 3.440 to 3.507 | 1.9 % | 5668 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 3.544 | 3.530 to 3.565 | 1.0 % | 5581 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.839 | 6.813 to 6.856 | 0.6 % | 2888 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 6.886 | 6.876 to 6.904 | 0.4 % | 2875 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 16.034 | 15.992 to 16.473 | 3.0 % | 1236 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 17.651 | 17.592 to 17.966 | 2.1 % | 1113 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 21.835 | 21.706 to 21.945 | 1.1 % | 913 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 17.091 | 17.050 to 17.144 | 0.6 % | 1161 |  |
| decode-image/qr-alphanumeric | rqrr-default | 3855.258 | 3839.999 to 3857.615 | 0.5 % | 5 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3204.300 | 3191.471 to 3209.125 | 0.6 % | 6 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 70.867 | 70.606 to 71.610 | 1.4 % | 277 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 74.778 | 74.729 to 75.351 | 0.8 % | 265 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 53.658 | 53.509 to 54.516 | 1.9 % | 366 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 74.129 | 73.913 to 74.567 | 0.9 % | 267 |  |
| decode-image/qr-alphanumeric | boofcv | 517.343 | 495.655 to 522.403 | 5.2 % | 190 |  |
| decode-image/qr-alphanumeric | zxing-java | 158.858 | 158.007 to 160.708 | 1.7 % | 629 |  |
| decode-image/qr-alphanumeric | quirc-default | 738.559 | 737.959 to 746.676 | 1.2 % | 26 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 633.409 | 630.282 to 637.708 | 1.2 % | 31 |  |
| decode-image/qr-alphanumeric | zbar | 825.774 | 824.137 to 836.924 | 1.5 % | 23 |  |
| decode-image/qr-alphanumeric | gozxing-default | 201.257 | 200.210 to 202.334 | 1.1 % | 98 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 202.798 | 201.827 to 204.165 | 1.2 % | 97 |  |
| encode/qr-url | featherqr-jit | 1.562 | 1.554 to 1.573 | 1.2 % | 12329 |  |
| encode/qr-url | featherqr-jit-noavx | 2.620 | 2.544 to 2.697 | 5.9 % | 7352 |  |
| encode/qr-url | featherqr-aot-default | 3.158 | 3.148 to 3.159 | 0.4 % | 6267 |  |
| encode/qr-url | featherqr-aot-v3 | 1.984 | 1.964 to 2.504 | 27.2 % | 7893 |  |
| encode/qr-url | fast_qr-default | 45.644 | 45.571 to 45.689 | 0.3 % | 437 |  |
| encode/qr-url | fast_qr-v3 | 45.580 | 45.563 to 45.621 | 0.1 % | 437 |  |
| encode/qr-url | zxingcpp-default | 135.487 | 134.039 to 135.990 | 1.4 % | 146 |  |
| encode/qr-url | zxingcpp-v3 | 129.513 | 128.732 to 129.812 | 0.8 % | 154 |  |
| encode/qr-url | zint-default | 99.662 | 99.303 to 99.788 | 0.5 % | 199 |  |
| encode/qr-url | zint-v3 | 95.453 | 94.695 to 95.541 | 0.9 % | 208 |  |
| encode/qr-url | zxingcpp-net | 127.209 | 127.024 to 128.122 | 0.9 % | 155 |  |
| encode/qr-url | zxingcpp-net-own | 124.519 | 124.038 to 125.113 | 0.9 % | 159 |  |
| encode/qr-url | zxing-java | 148.345 | 145.747 to 148.694 | 2.0 % | 670 |  |
| encode/qr-url | libqrencode | 45.233 | 44.441 to 45.407 | 2.1 % | 437 |  |
| encode/qr-url | qrcode-default | 253.523 | 252.209 to 255.168 | 1.2 % | 78 |  |
| encode/qr-url | qrcode-v3 | 254.689 | 253.671 to 255.521 | 0.7 % | 77 |  |
| encode/qr-url | gozxing-default | 228.180 | 226.613 to 232.649 | 2.6 % | 85 |  |
| encode/qr-url | gozxing-v3 | 229.120 | 226.241 to 232.872 | 2.9 % | 86 |  |
| encode/qr-url | go-qrcode-default | 269.453 | 268.436 to 271.478 | 1.1 % | 73 |  |
| encode/qr-url | go-qrcode-v3 | 269.378 | 267.524 to 274.432 | 2.6 % | 73 |  |
| decode-matrix/qr-url | featherqr-jit | 0.543 | 0.539 to 0.544 | 0.8 % | 34487 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.597 | 0.596 to 0.598 | 0.4 % | 31583 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.670 | 0.665 to 0.675 | 1.4 % | 28761 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.614 | 0.611 to 0.619 | 1.4 % | 31078 |  |
| decode-matrix/qr-url | rqrr-default | 162.827 | 162.694 to 164.678 | 1.2 % | 121 |  |
| decode-matrix/qr-url | rqrr-v3 | 162.286 | 162.173 to 163.662 | 0.9 % | 122 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.636 | 7.613 to 7.847 | 3.1 % | 2544 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 7.902 | 7.855 to 7.960 | 1.3 % | 2515 |  |
| decode-matrix/qr-url | zxing-java | 8.811 | 8.791 to 8.826 | 0.4 % | 11062 |  |
| decode-matrix/qr-url | quirc-default | 5.344 | 5.340 to 5.359 | 0.4 % | 3691 |  |
| decode-matrix/qr-url | quirc-v3 | 5.390 | 5.363 to 5.403 | 0.7 % | 3692 |  |
| decode-matrix/qr-url | gozxing-default | 12.624 | 12.593 to 12.869 | 2.2 % | 1553 |  |
| decode-matrix/qr-url | gozxing-v3 | 12.798 | 12.774 to 12.866 | 0.7 % | 1547 |  |
| decode-image/qr-url | featherqr-jit | 19.191 | 19.042 to 19.507 | 2.4 % | 1033 |  |
| decode-image/qr-url | featherqr-jit-noavx | 20.805 | 20.756 to 21.050 | 1.4 % | 958 |  |
| decode-image/qr-url | featherqr-aot-default | 25.835 | 25.626 to 26.272 | 2.5 % | 770 |  |
| decode-image/qr-url | featherqr-aot-v3 | 20.232 | 20.198 to 20.511 | 1.5 % | 968 |  |
| decode-image/qr-url | rqrr-default | 4364.534 | 4292.973 to 4371.614 | 1.8 % | 4 |  |
| decode-image/qr-url | rqrr-v3 | 3626.995 | 3561.136 to 3631.850 | 1.9 % | 5 |  |
| decode-image/qr-url | zxingcpp-default | 83.446 | 83.160 to 84.061 | 1.1 % | 237 |  |
| decode-image/qr-url | zxingcpp-v3 | 88.860 | 88.681 to 89.540 | 1.0 % | 223 |  |
| decode-image/qr-url | zxingcpp-net | 64.788 | 64.683 to 65.160 | 0.7 % | 306 |  |
| decode-image/qr-url | zxingcpp-net-own | 88.011 | 87.851 to 88.675 | 0.9 % | 225 |  |
| decode-image/qr-url | boofcv | 599.981 | 587.964 to 616.599 | 4.8 % | 160 |  |
| decode-image/qr-url | zxing-java | 204.103 | 201.650 to 206.336 | 2.3 % | 491 |  |
| decode-image/qr-url | quirc-default | 823.064 | 817.656 to 827.959 | 1.3 % | 24 |  |
| decode-image/qr-url | quirc-v3 | 709.080 | 704.089 to 712.310 | 1.2 % | 28 |  |
| decode-image/qr-url | zbar | 1042.832 | 1037.003 to 1050.790 | 1.3 % | 19 |  |
| decode-image/qr-url | gozxing-default | 257.269 | 255.409 to 260.005 | 1.8 % | 77 |  |
| decode-image/qr-url | gozxing-v3 | 258.904 | 258.273 to 260.926 | 1.0 % | 75 |  |
| encode/qr-unicode | featherqr-jit | 1.606 | 1.594 to 1.688 | 5.9 % | 11797 |  |
| encode/qr-unicode | featherqr-jit-noavx | 2.891 | 2.856 to 2.904 | 1.7 % | 6834 |  |
| encode/qr-unicode | featherqr-aot-default | 3.635 | 3.598 to 3.665 | 1.8 % | 5410 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.069 | 2.039 to 2.079 | 1.9 % | 9235 |  |
| encode/qr-unicode | fast_qr-default | 57.450 | 57.369 to 58.171 | 1.4 % | 344 |  |
| encode/qr-unicode | fast_qr-v3 | 58.028 | 57.466 to 59.719 | 3.9 % | 333 |  |
| encode/qr-unicode | zxingcpp-default | 195.926 | 194.463 to 197.054 | 1.3 % | 101 |  |
| encode/qr-unicode | zxingcpp-v3 | 188.302 | 187.947 to 190.463 | 1.3 % | 104 |  |
| encode/qr-unicode | zint-default | 143.579 | 143.012 to 144.361 | 0.9 % | 137 |  |
| encode/qr-unicode | zint-v3 | 134.475 | 134.447 to 135.804 | 1.0 % | 147 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 224.200 | 223.339 to 225.343 | 0.9 % | 442 |  |
| encode/qr-unicode | libqrencode | 69.012 | 68.139 to 69.403 | 1.8 % | 287 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 344.086 | 342.099 to 344.513 | 0.7 % | 57 |  |
| encode/qr-unicode | gozxing-v3 | 344.037 | 340.499 to 344.953 | 1.3 % | 57 |  |
| encode/qr-unicode | go-qrcode-default | 435.706 | 429.057 to 438.170 | 2.1 % | 45 |  |
| encode/qr-unicode | go-qrcode-v3 | 435.713 | 433.525 to 436.884 | 0.8 % | 45 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.692 | 0.690 to 0.706 | 2.3 % | 27452 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.824 | 0.813 to 0.826 | 1.6 % | 23196 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.916 | 0.915 to 0.923 | 0.9 % | 20514 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 0.780 | 0.777 to 0.785 | 1.1 % | 24230 |  |
| decode-matrix/qr-unicode | rqrr-default | 301.305 | 300.187 to 303.844 | 1.2 % | 65 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 301.352 | 300.086 to 303.279 | 1.1 % | 65 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.026 | 9.982 to 10.050 | 0.7 % | 1986 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 10.360 | 10.300 to 10.376 | 0.7 % | 1925 |  |
| decode-matrix/qr-unicode | zxing-java | 15.836 | 15.714 to 15.910 | 1.2 % | 6182 |  |
| decode-matrix/qr-unicode | quirc-default | 7.863 | 7.828 to 7.905 | 1.0 % | 2520 |  |
| decode-matrix/qr-unicode | quirc-v3 | 8.118 | 8.096 to 8.180 | 1.0 % | 2437 |  |
| decode-matrix/qr-unicode | gozxing-default | 21.454 | 21.424 to 21.572 | 0.7 % | 926 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 21.698 | 21.677 to 21.823 | 0.7 % | 917 |  |
| decode-image/qr-unicode | featherqr-jit | 20.805 | 20.558 to 20.896 | 1.6 % | 960 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 23.312 | 23.097 to 23.355 | 1.1 % | 854 |  |
| decode-image/qr-unicode | featherqr-aot-default | 28.953 | 28.663 to 29.064 | 1.4 % | 689 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 22.188 | 21.978 to 22.244 | 1.2 % | 894 |  |
| decode-image/qr-unicode | rqrr-default | 4752.461 | 4630.862 to 4791.829 | 3.4 % | 4 |  |
| decode-image/qr-unicode | rqrr-v3 | 3974.787 | 3938.745 to 4017.840 | 2.0 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 99.355 | 98.706 to 99.869 | 1.2 % | 199 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 104.824 | 104.697 to 105.965 | 1.2 % | 188 |  |
| decode-image/qr-unicode | zxingcpp-net | 77.356 | 76.597 to 79.226 | 3.4 % | 252 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 104.933 | 104.633 to 105.837 | 1.1 % | 188 |  |
| decode-image/qr-unicode | boofcv | 650.241 | 634.504 to 666.038 | 4.8 % | 146 |  |
| decode-image/qr-unicode | zxing-java | 246.229 | 244.242 to 257.238 | 5.3 % | 383 |  |
| decode-image/qr-unicode | quirc-default | 882.509 | 874.085 to 884.953 | 1.2 % | 22 |  |
| decode-image/qr-unicode | quirc-v3 | 769.609 | 759.351 to 770.350 | 1.4 % | 25 |  |
| decode-image/qr-unicode | zbar | 1305.298 | 1289.923 to 1321.434 | 2.4 % | 15 |  |
| decode-image/qr-unicode | gozxing-default | 322.774 | 321.358 to 323.346 | 0.6 % | 61 |  |
| decode-image/qr-unicode | gozxing-v3 | 326.781 | 326.210 to 328.896 | 0.8 % | 60 |  |
| encode/qr-wifi | featherqr-jit | 1.509 | 1.483 to 1.533 | 3.3 % | 12825 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.559 | 2.467 to 2.626 | 6.2 % | 7555 |  |
| encode/qr-wifi | featherqr-aot-default | 3.026 | 2.996 to 3.042 | 1.5 % | 6505 |  |
| encode/qr-wifi | featherqr-aot-v3 | 1.879 | 1.813 to 2.351 | 28.6 % | 8425 |  |
| encode/qr-wifi | fast_qr-default | 45.675 | 45.558 to 46.312 | 1.7 % | 431 |  |
| encode/qr-wifi | fast_qr-v3 | 45.697 | 45.504 to 46.176 | 1.5 % | 432 |  |
| encode/qr-wifi | zxingcpp-default | 137.743 | 136.772 to 138.452 | 1.2 % | 144 |  |
| encode/qr-wifi | zxingcpp-v3 | 132.498 | 132.315 to 132.892 | 0.4 % | 150 |  |
| encode/qr-wifi | zint-default | 103.162 | 102.173 to 103.798 | 1.6 % | 192 |  |
| encode/qr-wifi | zint-v3 | 95.877 | 95.294 to 96.480 | 1.2 % | 206 |  |
| encode/qr-wifi | zxingcpp-net | 130.915 | 130.362 to 132.059 | 1.3 % | 151 |  |
| encode/qr-wifi | zxingcpp-net-own | 127.282 | 126.131 to 127.636 | 1.2 % | 155 |  |
| encode/qr-wifi | zxing-java | 148.094 | 146.954 to 149.438 | 1.7 % | 666 |  |
| encode/qr-wifi | libqrencode | 44.218 | 43.503 to 44.476 | 2.2 % | 451 |  |
| encode/qr-wifi | qrcode-default | 254.359 | 251.879 to 255.743 | 1.5 % | 77 |  |
| encode/qr-wifi | qrcode-v3 | 255.146 | 254.514 to 257.497 | 1.2 % | 77 |  |
| encode/qr-wifi | gozxing-default | 231.592 | 230.155 to 236.563 | 2.8 % | 85 |  |
| encode/qr-wifi | gozxing-v3 | 229.161 | 225.867 to 232.148 | 2.7 % | 85 |  |
| encode/qr-wifi | go-qrcode-default | 269.720 | 268.520 to 273.863 | 2.0 % | 73 |  |
| encode/qr-wifi | go-qrcode-v3 | 270.879 | 268.121 to 274.461 | 2.3 % | 73 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.564 | 0.559 to 0.573 | 2.4 % | 33528 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.612 | 0.610 to 0.620 | 1.7 % | 30435 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.693 | 0.687 to 0.697 | 1.4 % | 27744 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.636 | 0.634 to 0.638 | 0.8 % | 29940 |  |
| decode-matrix/qr-wifi | rqrr-default | 163.540 | 162.039 to 163.652 | 1.0 % | 122 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 162.995 | 162.027 to 163.300 | 0.8 % | 122 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.610 | 7.550 to 7.631 | 1.1 % | 2618 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 7.771 | 7.733 to 7.795 | 0.8 % | 2557 |  |
| decode-matrix/qr-wifi | zxing-java | 8.899 | 8.603 to 8.939 | 3.8 % | 10961 |  |
| decode-matrix/qr-wifi | quirc-default | 5.390 | 5.377 to 5.431 | 1.0 % | 3676 |  |
| decode-matrix/qr-wifi | quirc-v3 | 5.507 | 5.497 to 5.566 | 1.3 % | 3592 |  |
| decode-matrix/qr-wifi | gozxing-default | 12.976 | 12.949 to 13.027 | 0.6 % | 1535 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 13.100 | 13.062 to 13.154 | 0.7 % | 1521 |  |
| decode-image/qr-wifi | featherqr-jit | 18.146 | 18.109 to 18.471 | 2.0 % | 1093 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 19.741 | 19.666 to 19.791 | 0.6 % | 1010 |  |
| decode-image/qr-wifi | featherqr-aot-default | 24.545 | 24.433 to 24.617 | 0.7 % | 811 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 19.331 | 19.104 to 19.658 | 2.9 % | 1018 |  |
| decode-image/qr-wifi | rqrr-default | 4270.419 | 4214.885 to 4329.840 | 2.7 % | 4 |  |
| decode-image/qr-wifi | rqrr-v3 | 3552.625 | 3532.915 to 3612.466 | 2.2 % | 5 |  |
| decode-image/qr-wifi | zxingcpp-default | 85.898 | 84.928 to 86.468 | 1.8 % | 232 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 91.033 | 90.420 to 91.243 | 0.9 % | 218 |  |
| decode-image/qr-wifi | zxingcpp-net | 65.852 | 65.795 to 66.778 | 1.5 % | 299 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 90.305 | 89.891 to 90.434 | 0.6 % | 220 |  |
| decode-image/qr-wifi | boofcv | 604.984 | 599.644 to 609.980 | 1.7 % | 158 |  |
| decode-image/qr-wifi | zxing-java | 197.742 | 190.049 to 204.000 | 7.1 % | 500 |  |
| decode-image/qr-wifi | quirc-default | 806.750 | 805.538 to 814.963 | 1.2 % | 24 |  |
| decode-image/qr-wifi | quirc-v3 | 698.520 | 695.410 to 704.236 | 1.3 % | 28 |  |
| decode-image/qr-wifi | zbar | 1049.709 | 1044.159 to 1071.833 | 2.6 % | 18 |  |
| decode-image/qr-wifi | gozxing-default | 254.391 | 253.416 to 255.588 | 0.9 % | 78 |  |
| decode-image/qr-wifi | gozxing-v3 | 256.949 | 254.445 to 257.640 | 1.2 % | 77 |  |
| encode/microqr-numeric | featherqr-jit | 0.168 | 0.159 to 0.170 | 6.3 % | 99558 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.202 | 0.199 to 0.211 | 5.8 % | 85406 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.246 | 0.244 to 0.247 | 1.1 % | 73363 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.219 | 0.219 to 0.223 | 1.7 % | 78976 |  |
| encode/microqr-numeric | zxingcpp-default | 4.950 | 4.944 to 4.998 | 1.1 % | 3953 |  |
| encode/microqr-numeric | zxingcpp-v3 | 6.828 | 6.762 to 6.850 | 1.3 % | 2892 |  |
| encode/microqr-numeric | zint-default | 1.687 | 1.683 to 1.696 | 0.8 % | 11613 |  |
| encode/microqr-numeric | zint-v3 | 1.707 | 1.685 to 1.709 | 1.4 % | 11489 |  |
| encode/microqr-numeric | zxingcpp-net | 5.233 | 5.223 to 5.278 | 1.1 % | 3735 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.305 | 5.252 to 5.376 | 2.3 % | 3666 |  |
| encode/microqr-numeric | libqrencode | 1.142 | 1.125 to 1.154 | 2.6 % | 16915 |  |
| encode/microqr-numeric | qrcode-default | 2.248 | 2.237 to 2.259 | 1.0 % | 8692 |  |
| encode/microqr-numeric | qrcode-v3 | 2.107 | 2.102 to 2.120 | 0.8 % | 9359 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.231 | 0.227 to 0.234 | 2.9 % | 79628 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.246 | 0.244 to 0.247 | 1.4 % | 74437 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.266 | 0.264 to 0.267 | 1.1 % | 68362 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.247 | 0.245 to 0.248 | 1.2 % | 73953 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.820 | 1.814 to 1.824 | 0.5 % | 10878 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 1.797 | 1.795 to 1.816 | 1.2 % | 10939 |  |
| decode-image/microqr-numeric | featherqr-jit | 5.412 | 5.376 to 5.463 | 1.6 % | 3518 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 5.698 | 5.684 to 5.747 | 1.1 % | 3465 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 6.732 | 6.709 to 6.793 | 1.2 % | 2943 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 5.708 | 5.663 to 5.755 | 1.6 % | 3472 |  |
| decode-image/microqr-numeric | zxingcpp-default | 95.604 | 95.010 to 96.139 | 1.2 % | 207 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 92.270 | 91.451 to 92.501 | 1.1 % | 215 |  |
| decode-image/microqr-numeric | zxingcpp-net | 90.952 | 90.153 to 91.638 | 1.6 % | 218 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 97.426 | 96.537 to 98.326 | 1.8 % | 203 |  |
| decode-image/microqr-numeric | boofcv | 195.027 | 192.820 to 197.046 | 2.2 % | 498 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.203 | 0.199 to 0.204 | 2.6 % | 87859 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.253 | 0.251 to 0.257 | 2.0 % | 67587 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.312 | 0.309 to 0.314 | 1.6 % | 59208 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.261 | 0.261 to 0.264 | 1.1 % | 68925 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 5.807 | 5.744 to 5.835 | 1.6 % | 3398 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 7.981 | 7.918 to 8.010 | 1.2 % | 2484 |  |
| encode/microqr-alphanumeric | zint-default | 2.132 | 2.122 to 2.167 | 2.1 % | 9174 |  |
| encode/microqr-alphanumeric | zint-v3 | 2.153 | 2.142 to 2.183 | 1.9 % | 9049 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.193 | 6.152 to 6.284 | 2.1 % | 3173 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.250 | 6.194 to 6.281 | 1.4 % | 3168 |  |
| encode/microqr-alphanumeric | libqrencode | 1.546 | 1.534 to 1.561 | 1.8 % | 12669 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.300 | 0.299 to 0.304 | 1.6 % | 61034 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.328 | 0.325 to 0.331 | 1.7 % | 57160 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.344 | 0.341 to 0.346 | 1.4 % | 52938 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.324 | 0.323 to 0.326 | 1.1 % | 57290 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.746 | 2.735 to 2.771 | 1.3 % | 7224 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 2.780 | 2.759 to 2.795 | 1.3 % | 7034 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 7.110 | 7.016 to 7.291 | 3.9 % | 2769 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 7.341 | 7.257 to 7.422 | 2.2 % | 2687 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 8.526 | 8.516 to 8.647 | 1.5 % | 2307 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 7.660 | 7.620 to 7.741 | 1.6 % | 2576 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 102.534 | 101.829 to 103.263 | 1.4 % | 193 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 99.289 | 99.098 to 100.217 | 1.1 % | 199 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 97.881 | 97.458 to 98.743 | 1.3 % | 202 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 104.427 | 104.235 to 105.471 | 1.2 % | 189 |  |
| decode-image/microqr-alphanumeric | boofcv | 252.176 | 251.581 to 254.179 | 1.0 % | 385 |  |
| encode/microqr-byte | featherqr-jit | 0.202 | 0.198 to 0.207 | 4.6 % | 87344 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.309 | 0.305 to 0.330 | 8.2 % | 57770 |  |
| encode/microqr-byte | featherqr-aot-default | 0.378 | 0.372 to 0.381 | 2.4 % | 49808 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.269 | 0.266 to 0.271 | 1.8 % | 67320 |  |
| encode/microqr-byte | zxingcpp-default | 6.124 | 6.099 to 6.146 | 0.8 % | 3232 |  |
| encode/microqr-byte | zxingcpp-v3 | 8.443 | 8.363 to 8.451 | 1.0 % | 2355 |  |
| encode/microqr-byte | zint-default | 2.330 | 2.305 to 2.341 | 1.6 % | 8451 |  |
| encode/microqr-byte | zint-v3 | 2.418 | 2.406 to 2.433 | 1.1 % | 8185 |  |
| encode/microqr-byte | zxingcpp-net | 6.566 | 6.529 to 6.597 | 1.0 % | 2997 |  |
| encode/microqr-byte | zxingcpp-net-own | 6.532 | 6.490 to 6.558 | 1.0 % | 3026 |  |
| encode/microqr-byte | libqrencode | 2.059 | 2.052 to 2.083 | 1.5 % | 9509 |  |
| encode/microqr-byte | qrcode-default | 3.805 | 3.787 to 3.837 | 1.3 % | 5180 |  |
| encode/microqr-byte | qrcode-v3 | 3.405 | 3.398 to 3.421 | 0.7 % | 5822 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.380 | 0.378 to 0.383 | 1.4 % | 49505 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.407 | 0.407 to 0.412 | 1.2 % | 46600 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.441 | 0.436 to 0.441 | 1.1 % | 41628 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.414 | 0.413 to 0.416 | 0.8 % | 43400 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 2.973 | 2.956 to 2.989 | 1.1 % | 6633 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 3.056 | 3.044 to 3.063 | 0.6 % | 6504 |  |
| decode-image/microqr-byte | featherqr-jit | 6.475 | 6.418 to 6.555 | 2.1 % | 3056 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 6.968 | 6.926 to 7.026 | 1.4 % | 2840 |  |
| decode-image/microqr-byte | featherqr-aot-default | 8.391 | 8.382 to 8.439 | 0.7 % | 2357 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 6.937 | 6.820 to 6.951 | 1.9 % | 2872 |  |
| decode-image/microqr-byte | zxingcpp-default | 103.403 | 102.650 to 103.936 | 1.2 % | 192 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 100.054 | 99.977 to 100.670 | 0.7 % | 197 |  |
| decode-image/microqr-byte | zxingcpp-net | 97.234 | 96.819 to 97.808 | 1.0 % | 204 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 105.356 | 105.030 to 105.556 | 0.5 % | 189 |  |
| decode-image/microqr-byte | boofcv | 276.169 | 274.711 to 279.341 | 1.7 % | 352 |  |
| encode/rmqr-numeric | featherqr-jit | 0.210 | 0.208 to 0.233 | 12.1 % | 81247 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.236 | 0.232 to 0.243 | 4.7 % | 73617 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.274 | 0.273 to 0.279 | 2.3 % | 66352 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.263 | 0.260 to 0.266 | 2.2 % | 68353 |  |
| encode/rmqr-numeric | zxingcpp-default | 4.641 | 4.592 to 4.646 | 1.2 % | 4239 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 5.964 | 5.958 to 6.036 | 1.3 % | 3286 |  |
| encode/rmqr-numeric | zint-default | 1.466 | 1.449 to 1.483 | 2.3 % | 13371 |  |
| encode/rmqr-numeric | zint-v3 | 1.532 | 1.508 to 1.564 | 3.6 % | 12759 |  |
| encode/rmqr-numeric | zxingcpp-net | 4.930 | 4.865 to 4.950 | 1.7 % | 4008 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 4.940 | 4.899 to 4.958 | 1.2 % | 3974 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.164 | 0.162 to 0.168 | 4.1 % | 100544 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.188 | 0.188 to 0.190 | 1.3 % | 87707 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.218 | 0.217 to 0.220 | 1.3 % | 80198 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.186 | 0.182 to 0.188 | 3.3 % | 93343 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.512 | 2.506 to 2.542 | 1.4 % | 7856 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 2.478 | 2.470 to 2.492 | 0.9 % | 7984 |  |
| decode-image/rmqr-numeric | featherqr-jit | 6.276 | 6.251 to 6.293 | 0.7 % | 3129 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 6.813 | 6.794 to 6.898 | 1.5 % | 2883 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 8.558 | 8.542 to 8.588 | 0.5 % | 2318 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 6.791 | 6.778 to 6.810 | 0.5 % | 2917 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 118.579 | 118.074 to 119.467 | 1.2 % | 167 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 115.136 | 114.442 to 115.386 | 0.8 % | 172 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 110.366 | 109.700 to 111.127 | 1.3 % | 179 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 120.770 | 120.752 to 121.842 | 0.9 % | 164 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.354 | 0.343 to 0.368 | 7.3 % | 47093 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.458 | 0.449 to 0.460 | 2.4 % | 40956 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.474 | 0.472 to 0.477 | 1.1 % | 39690 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.424 | 0.421 to 0.430 | 2.0 % | 44319 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 9.275 | 9.248 to 9.420 | 1.9 % | 2114 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 11.283 | 11.226 to 11.330 | 0.9 % | 1756 |  |
| encode/rmqr-alphanumeric | zint-default | 4.049 | 4.034 to 4.076 | 1.0 % | 4882 |  |
| encode/rmqr-alphanumeric | zint-v3 | 4.160 | 4.127 to 4.169 | 1.0 % | 4767 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 9.763 | 9.694 to 9.832 | 1.4 % | 2021 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 9.543 | 9.481 to 9.676 | 2.0 % | 2039 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.306 | 0.301 to 0.314 | 4.4 % | 57089 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.361 | 0.349 to 0.372 | 6.4 % | 48342 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.442 | 0.438 to 0.444 | 1.3 % | 42663 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.344 | 0.343 to 0.350 | 2.1 % | 53454 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 5.762 | 5.723 to 6.059 | 5.8 % | 3416 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 5.899 | 5.882 to 5.951 | 1.2 % | 3346 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 10.071 | 10.005 to 10.120 | 1.1 % | 1982 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 11.336 | 11.196 to 11.375 | 1.6 % | 1756 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 14.535 | 14.397 to 14.561 | 1.1 % | 1380 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 10.859 | 10.804 to 10.949 | 1.3 % | 1820 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 239.189 | 237.327 to 242.461 | 2.1 % | 82 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 228.387 | 226.711 to 228.770 | 0.9 % | 87 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 220.722 | 220.012 to 224.100 | 1.9 % | 88 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 244.099 | 243.381 to 246.150 | 1.1 % | 80 |  |
| encode/rmqr-byte | featherqr-jit | 1.010 | 1.004 to 1.029 | 2.5 % | 18804 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.595 | 1.546 to 1.636 | 5.7 % | 12103 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.610 | 1.597 to 1.686 | 5.5 % | 11867 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.244 | 1.226 to 1.280 | 4.3 % | 15638 |  |
| encode/rmqr-byte | zxingcpp-default | 28.635 | 28.599 to 28.785 | 0.6 % | 693 |  |
| encode/rmqr-byte | zxingcpp-v3 | 32.204 | 32.114 to 32.327 | 0.7 % | 617 |  |
| encode/rmqr-byte | zint-default | 14.626 | 14.572 to 14.640 | 0.5 % | 1362 |  |
| encode/rmqr-byte | zint-v3 | 15.141 | 15.043 to 15.209 | 1.1 % | 1311 |  |
| encode/rmqr-byte | zxingcpp-net | 30.083 | 29.942 to 30.264 | 1.1 % | 658 |  |
| encode/rmqr-byte | zxingcpp-net-own | 28.605 | 28.342 to 28.739 | 1.4 % | 692 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 0.895 | 0.889 to 0.946 | 6.3 % | 19860 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.175 | 1.169 to 1.180 | 0.9 % | 15959 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.371 | 1.361 to 1.378 | 1.3 % | 14139 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 0.989 | 0.986 to 0.996 | 0.9 % | 19660 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 20.380 | 20.341 to 20.448 | 0.5 % | 977 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 21.780 | 21.734 to 21.881 | 0.7 % | 911 |  |
| decode-image/rmqr-byte | featherqr-jit | 26.406 | 26.171 to 26.644 | 1.8 % | 750 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 30.494 | 30.371 to 30.638 | 0.9 % | 651 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 39.936 | 39.708 to 40.297 | 1.5 % | 498 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 28.954 | 28.884 to 29.292 | 1.4 % | 680 |  |
| decode-image/rmqr-byte | zxingcpp-default | 535.724 | 534.296 to 539.995 | 1.1 % | 37 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 519.971 | 516.940 to 523.122 | 1.2 % | 38 |  |
| decode-image/rmqr-byte | zxingcpp-net | 484.338 | 483.810 to 486.563 | 0.6 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 553.494 | 553.124 to 557.213 | 0.7 % | 35 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 0.984 (1.00) | 1.548 (1.57) | 1.920 (1.95) | 1.249 (1.27) | 27.310 (27.75) | 27.364 (27.81) | 37.853 (38.47) | 44.965 (45.70) | 26.876 (27.31) | 24.431 (24.83) | 39.542 (40.19) | 41.417 (42.09) | 31.773 (32.29) | 17.019 (17.30) | 93.724 (95.25) | 89.922 (91.38) | 64.174 (65.22) | 66.410 (67.49) | 82.553 (83.90) | 81.863 (83.19) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.351 (1.00) | 0.382 (1.09) | 0.423 (1.21) | 0.403 (1.15) |  |  | 4.037 (11.51) | 3.922 (11.18) |  |  |  |  | 2.074 (5.91) |  |  |  | 3.893 (11.10) | 3.999 (11.40) |  |  | 34.603 (98.64) | 34.373 (97.98) | 1.854 (5.29) | 1.906 (5.43) |  |  |
| decode-image/qr-numeric | 13.156 (1.00) | 14.150 (1.08) | 17.322 (1.32) | 14.052 (1.07) |  |  | 85.966 (6.53) | 87.314 (6.64) |  |  | 71.933 (5.47) | 89.385 (6.79) | 114.616 (8.71) |  |  |  | 149.738 (11.38) | 151.023 (11.48) |  |  | 3123.103 (237.39) | 2599.964 (197.63) | 602.151 (45.77) | 512.394 (38.95) | 463.398 (35.22) | 629.526 (47.85) |
| encode/qr-alphanumeric | 1.233 (1.00) | 2.053 (1.66) | 2.598 (2.11) | 1.628 (1.32) | 35.280 (28.61) | 35.671 (28.92) | 80.558 (65.32) | 84.721 (68.70) | 61.661 (50.00) | 57.914 (46.96) | 79.697 (64.62) | 76.820 (62.29) | 86.482 (70.12) | 23.844 (19.33) | 165.919 (134.54) | 169.279 (137.26) | 136.538 (110.71) | 134.877 (109.37) | 156.613 (126.99) | 156.379 (126.80) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.467 (1.00) | 0.505 (1.08) | 0.557 (1.19) | 0.517 (1.11) |  |  | 5.582 (11.95) | 5.462 (11.69) |  |  |  |  | 3.822 (8.18) |  |  |  | 6.839 (14.64) | 6.886 (14.74) |  |  | 72.657 (155.55) | 72.364 (154.92) | 3.450 (7.39) | 3.544 (7.59) |  |  |
| decode-image/qr-alphanumeric | 16.034 (1.00) | 17.651 (1.10) | 21.835 (1.36) | 17.091 (1.07) |  |  | 70.867 (4.42) | 74.778 (4.66) |  |  | 53.658 (3.35) | 74.129 (4.62) | 158.858 (9.91) |  |  |  | 201.257 (12.55) | 202.798 (12.65) |  |  | 3855.258 (240.44) | 3204.300 (199.84) | 738.559 (46.06) | 633.409 (39.50) | 517.343 (32.26) | 825.774 (51.50) |
| encode/qr-url | 1.562 (1.00) | 2.620 (1.68) | 3.158 (2.02) | 1.984 (1.27) | 45.644 (29.22) | 45.580 (29.18) | 135.487 (86.74) | 129.513 (82.91) | 99.662 (63.80) | 95.453 (61.11) | 127.209 (81.44) | 124.519 (79.72) | 148.345 (94.97) | 45.233 (28.96) | 253.523 (162.30) | 254.689 (163.05) | 228.180 (146.08) | 229.120 (146.68) | 269.453 (172.50) | 269.378 (172.45) |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.543 (1.00) | 0.597 (1.10) | 0.670 (1.23) | 0.614 (1.13) |  |  | 7.636 (14.05) | 7.902 (14.54) |  |  |  |  | 8.811 (16.22) |  |  |  | 12.624 (23.23) | 12.798 (23.55) |  |  | 162.827 (299.66) | 162.286 (298.67) | 5.344 (9.83) | 5.390 (9.92) |  |  |
| decode-image/qr-url | 19.191 (1.00) | 20.805 (1.08) | 25.835 (1.35) | 20.232 (1.05) |  |  | 83.446 (4.35) | 88.860 (4.63) |  |  | 64.788 (3.38) | 88.011 (4.59) | 204.103 (10.64) |  |  |  | 257.269 (13.41) | 258.904 (13.49) |  |  | 4364.534 (227.43) | 3626.995 (188.99) | 823.064 (42.89) | 709.080 (36.95) | 599.981 (31.26) | 1042.832 (54.34) |
| encode/qr-unicode | 1.606 (1.00) | 2.891 (1.80) | 3.635 (2.26) | 2.069 (1.29) | 57.450 (35.76) | 58.028 (36.12) | 195.926 (121.97) | 188.302 (117.22) | 143.579 (89.38) | 134.475 (83.71) | rejected | rejected | 224.200 (139.57) | 69.012 (42.96) | rejected | rejected | 344.086 (214.20) | 344.037 (214.17) | 435.706 (271.23) | 435.713 (271.24) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.692 (1.00) | 0.824 (1.19) | 0.916 (1.32) | 0.780 (1.13) |  |  | 10.026 (14.49) | 10.360 (14.98) |  |  |  |  | 15.836 (22.89) |  |  |  | 21.454 (31.01) | 21.698 (31.37) |  |  | 301.305 (435.56) | 301.352 (435.63) | 7.863 (11.37) | 8.118 (11.74) |  |  |
| decode-image/qr-unicode | 20.805 (1.00) | 23.312 (1.12) | 28.953 (1.39) | 22.188 (1.07) |  |  | 99.355 (4.78) | 104.824 (5.04) |  |  | 77.356 (3.72) | 104.933 (5.04) | 246.229 (11.83) |  |  |  | 322.774 (15.51) | 326.781 (15.71) |  |  | 4752.461 (228.43) | 3974.787 (191.05) | 882.509 (42.42) | 769.609 (36.99) | 650.241 (31.25) | 1305.298 (62.74) |
| encode/qr-wifi | 1.509 (1.00) | 2.559 (1.70) | 3.026 (2.01) | 1.879 (1.25) | 45.675 (30.27) | 45.697 (30.29) | 137.743 (91.30) | 132.498 (87.82) | 103.162 (68.38) | 95.877 (63.55) | 130.915 (86.77) | 127.282 (84.37) | 148.094 (98.16) | 44.218 (29.31) | 254.359 (168.60) | 255.146 (169.12) | 231.592 (153.50) | 229.161 (151.89) | 269.720 (178.78) | 270.879 (179.55) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.564 (1.00) | 0.612 (1.09) | 0.693 (1.23) | 0.636 (1.13) |  |  | 7.610 (13.49) | 7.771 (13.77) |  |  |  |  | 8.899 (15.77) |  |  |  | 12.976 (23.00) | 13.100 (23.22) |  |  | 163.540 (289.85) | 162.995 (288.89) | 5.390 (9.55) | 5.507 (9.76) |  |  |
| decode-image/qr-wifi | 18.146 (1.00) | 19.741 (1.09) | 24.545 (1.35) | 19.331 (1.07) |  |  | 85.898 (4.73) | 91.033 (5.02) |  |  | 65.852 (3.63) | 90.305 (4.98) | 197.742 (10.90) |  |  |  | 254.391 (14.02) | 256.949 (14.16) |  |  | 4270.419 (235.34) | 3552.625 (195.78) | 806.750 (44.46) | 698.520 (38.50) | 604.984 (33.34) | 1049.709 (57.85) |
| encode/microqr-numeric | 0.168 (1.00) | 0.202 (1.21) | 0.246 (1.46) | 0.219 (1.31) |  |  | 4.950 (29.47) | 6.828 (40.65) | 1.687 (10.04) | 1.707 (10.16) | 5.233 (31.16) | 5.305 (31.58) |  | 1.142 (6.80) | 2.248 (13.38) | 2.107 (12.54) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.231 (1.00) | 0.246 (1.07) | 0.266 (1.15) | 0.247 (1.07) |  |  | 1.820 (7.89) | 1.797 (7.79) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 5.412 (1.00) | 5.698 (1.05) | 6.732 (1.24) | 5.708 (1.05) |  |  | 95.604 (17.66) | 92.270 (17.05) |  |  | 90.952 (16.81) | 97.426 (18.00) |  |  |  |  |  |  |  |  |  |  |  |  | 195.027 (36.03) |  |
| encode/microqr-alphanumeric | 0.203 (1.00) | 0.253 (1.25) | 0.312 (1.54) | 0.261 (1.29) |  |  | 5.807 (28.68) | 7.981 (39.41) | 2.132 (10.53) | 2.153 (10.63) | 6.193 (30.58) | 6.250 (30.86) |  | 1.546 (7.64) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.300 (1.00) | 0.328 (1.09) | 0.344 (1.15) | 0.324 (1.08) |  |  | 2.746 (9.15) | 2.780 (9.27) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 7.110 (1.00) | 7.341 (1.03) | 8.526 (1.20) | 7.660 (1.08) |  |  | 102.534 (14.42) | 99.289 (13.96) |  |  | 97.881 (13.77) | 104.427 (14.69) |  |  |  |  |  |  |  |  |  |  |  |  | 252.176 (35.47) |  |
| encode/microqr-byte | 0.202 (1.00) | 0.309 (1.53) | 0.378 (1.87) | 0.269 (1.33) |  |  | 6.124 (30.27) | 8.443 (41.74) | 2.330 (11.52) | 2.418 (11.95) | 6.566 (32.46) | 6.532 (32.29) |  | 2.059 (10.18) | 3.805 (18.81) | 3.405 (16.83) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.380 (1.00) | 0.407 (1.07) | 0.441 (1.16) | 0.414 (1.09) |  |  | 2.973 (7.83) | 3.056 (8.05) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 6.475 (1.00) | 6.968 (1.08) | 8.391 (1.30) | 6.937 (1.07) |  |  | 103.403 (15.97) | 100.054 (15.45) |  |  | 97.234 (15.02) | 105.356 (16.27) |  |  |  |  |  |  |  |  |  |  |  |  | 276.169 (42.65) |  |
| encode/rmqr-numeric | 0.210 (1.00) | 0.236 (1.12) | 0.274 (1.30) | 0.263 (1.25) |  |  | 4.641 (22.06) | 5.964 (28.35) | 1.466 (6.97) | 1.532 (7.28) | 4.930 (23.43) | 4.940 (23.48) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.164 (1.00) | 0.188 (1.15) | 0.218 (1.33) | 0.186 (1.13) |  |  | 2.512 (15.29) | 2.478 (15.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 6.276 (1.00) | 6.813 (1.09) | 8.558 (1.36) | 6.791 (1.08) |  |  | 118.579 (18.89) | 115.136 (18.35) |  |  | 110.366 (17.59) | 120.770 (19.24) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.354 (1.00) | 0.458 (1.29) | 0.474 (1.34) | 0.424 (1.20) |  |  | 9.275 (26.23) | 11.283 (31.91) | 4.049 (11.45) | 4.160 (11.77) | 9.763 (27.61) | 9.543 (26.99) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.306 (1.00) | 0.361 (1.18) | 0.442 (1.44) | 0.344 (1.12) |  |  | 5.762 (18.80) | 5.899 (19.25) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 10.071 (1.00) | 11.336 (1.13) | 14.535 (1.44) | 10.859 (1.08) |  |  | 239.189 (23.75) | 228.387 (22.68) |  |  | 220.722 (21.92) | 244.099 (24.24) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.010 (1.00) | 1.595 (1.58) | 1.610 (1.60) | 1.244 (1.23) |  |  | 28.635 (28.36) | 32.204 (31.90) | 14.626 (14.49) | 15.141 (15.00) | 30.083 (29.80) | 28.605 (28.33) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 0.895 (1.00) | 1.175 (1.31) | 1.371 (1.53) | 0.989 (1.11) |  |  | 20.380 (22.78) | 21.780 (24.34) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 26.406 (1.00) | 30.494 (1.15) | 39.936 (1.51) | 28.954 (1.10) |  |  | 535.724 (20.29) | 519.971 (19.69) |  |  | 484.338 (18.34) | 553.494 (20.96) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
