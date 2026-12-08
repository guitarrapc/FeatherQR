5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=16 |
| featherqr-aot-default | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | nativeaot default | vector128 vectorByteCount=16 |
| featherqr-aot-v3 | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| fast_qr-v3 | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | -C target-cpu=x86-64-v3 |  |
| zxingcpp-default | zxing-cpp 3.2.0 | g++ 13.3.0 | default |  |
| zxingcpp-v3 | zxing-cpp 3.2.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zint-v3 | libzint 2.16.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zxingcpp-net | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-x64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-x64 | jit |  |
| zxing-net | ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | .NET 10.0.15 linux-x64 | jit |  |
| qrcoder | QRCoder 1.9.0+9bfb5c881abce1ea64145ac14195929468c7fbdd | .NET 10.0.15 linux-x64 | jit |  |
| qrcodegenerator | Net.Codecrete.QrCodeGenerator 3.2.1+6d9546ee4c8fd514e9aa4a5a65ea7133ab9c19e4 | .NET 10.0.15 linux-x64 | jit |  |
| codeglyphx | CodeGlyphX 3.1.0+fdfaacde2c0f30d2b62351fe739a3163e0995671 | .NET 10.0.15 linux-x64 | jit |  |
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
| encode/qr-numeric | featherqr-jit | 1.338 | 1.315 to 1.386 | 5.4 % | 14286 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.006 | 1.996 to 2.031 | 1.8 % | 9719 |  |
| encode/qr-numeric | featherqr-aot-default | 2.619 | 2.600 to 2.997 | 15.2 % | 6891 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.706 | 1.658 to 1.763 | 6.2 % | 11235 |  |
| encode/qr-numeric | fast_qr-default | 36.652 | 36.521 to 40.275 | 10.2 % | 472 |  |
| encode/qr-numeric | fast_qr-v3 | 37.805 | 36.109 to 39.658 | 9.4 % | 526 |  |
| encode/qr-numeric | zxingcpp-default | 46.305 | 45.347 to 47.321 | 4.3 % | 419 |  |
| encode/qr-numeric | zxingcpp-v3 | 48.884 | 48.006 to 48.993 | 2.0 % | 404 |  |
| encode/qr-numeric | zint-default | 22.454 | 22.354 to 22.515 | 0.7 % | 885 |  |
| encode/qr-numeric | zint-v3 | 22.609 | 22.603 to 22.858 | 1.1 % | 877 |  |
| encode/qr-numeric | zxingcpp-net | 45.113 | 44.880 to 46.030 | 2.5 % | 431 |  |
| encode/qr-numeric | zxingcpp-net-own | 44.192 | 44.055 to 46.700 | 6.0 % | 427 |  |
| encode/qr-numeric | zxing-net | 52.263 | 51.023 to 52.569 | 3.0 % | 380 |  |
| encode/qr-numeric | qrcoder | 33.530 | 33.343 to 34.649 | 3.9 % | 574 |  |
| encode/qr-numeric | qrcodegenerator | 4.186 | 4.146 to 4.256 | 2.6 % | 4655 |  |
| encode/qr-numeric | codeglyphx | 75.227 | 74.777 to 76.882 | 2.8 % | 258 |  |
| encode/qr-numeric | zxing-java | 45.861 | 45.637 to 46.029 | 0.9 % | 2161 |  |
| encode/qr-numeric | libqrencode | 22.530 | 22.442 to 22.558 | 0.5 % | 878 |  |
| encode/qr-numeric | qrcode-default | 139.993 | 137.016 to 140.689 | 2.6 % | 139 |  |
| encode/qr-numeric | qrcode-v3 | 137.799 | 136.354 to 144.241 | 5.7 % | 140 |  |
| encode/qr-numeric | gozxing-default | 70.414 | 69.620 to 71.331 | 2.4 % | 278 |  |
| encode/qr-numeric | gozxing-v3 | 69.573 | 68.676 to 71.910 | 4.6 % | 278 |  |
| encode/qr-numeric | go-qrcode-default | 98.917 | 97.425 to 99.412 | 2.0 % | 201 |  |
| encode/qr-numeric | go-qrcode-v3 | 99.924 | 98.539 to 100.758 | 2.2 % | 198 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.522 | 0.512 to 0.526 | 2.5 % | 36954 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.567 | 0.545 to 0.575 | 5.3 % | 32697 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.623 | 0.620 to 0.628 | 1.3 % | 30966 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.597 | 0.592 to 0.600 | 1.3 % | 31600 |  |
| decode-matrix/qr-numeric | rqrr-default | 37.875 | 37.394 to 38.715 | 3.5 % | 515 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 37.588 | 37.179 to 38.012 | 2.2 % | 525 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 6.047 | 6.022 to 6.070 | 0.8 % | 3240 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 5.181 | 5.178 to 5.203 | 0.5 % | 3820 |  |
| decode-matrix/qr-numeric | zxing-net | 3.034 | 3.003 to 3.205 | 6.7 % | 6243 |  |
| decode-matrix/qr-numeric | codeglyphx | 4.105 | 4.042 to 4.176 | 3.3 % | 4733 |  |
| decode-matrix/qr-numeric | zxing-java | 2.553 | 2.281 to 2.557 | 10.8 % | 38691 |  |
| decode-matrix/qr-numeric | quirc-default | 3.071 | 3.060 to 3.081 | 0.7 % | 6440 |  |
| decode-matrix/qr-numeric | quirc-v3 | 3.083 | 2.797 to 3.128 | 10.7 % | 6322 |  |
| decode-matrix/qr-numeric | gozxing-default | 5.084 | 5.056 to 5.117 | 1.2 % | 3861 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 5.001 | 4.968 to 5.075 | 2.1 % | 3921 |  |
| decode-image/qr-numeric | featherqr-jit | 19.092 | 18.975 to 19.364 | 2.0 % | 1032 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 22.250 | 22.095 to 22.507 | 1.9 % | 889 |  |
| decode-image/qr-numeric | featherqr-aot-default | 24.884 | 24.848 to 24.962 | 0.5 % | 796 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 21.094 | 20.948 to 21.340 | 1.9 % | 932 |  |
| decode-image/qr-numeric | rqrr-default | 3957.720 | 3949.957 to 3972.425 | 0.6 % | 5 |  |
| decode-image/qr-numeric | rqrr-v3 | 2809.283 | 2804.215 to 2816.809 | 0.4 % | 7 |  |
| decode-image/qr-numeric | zxingcpp-default | 113.077 | 112.483 to 113.722 | 1.1 % | 174 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 117.752 | 117.583 to 118.190 | 0.5 % | 168 |  |
| decode-image/qr-numeric | zxingcpp-net | 93.387 | 92.946 to 93.442 | 0.5 % | 213 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 117.023 | 116.964 to 117.770 | 0.7 % | 169 |  |
| decode-image/qr-numeric | zxing-net | 208.701 | 207.429 to 240.159 | 15.7 % | 84 |  |
| decode-image/qr-numeric | codeglyphx | 432.555 | 420.385 to 433.512 | 3.0 % | 45 |  |
| decode-image/qr-numeric | boofcv | 500.023 | 498.679 to 515.341 | 3.3 % | 186 |  |
| decode-image/qr-numeric | zxing-java | 153.897 | 146.920 to 154.729 | 5.1 % | 660 |  |
| decode-image/qr-numeric | quirc-default | 696.085 | 695.674 to 696.816 | 0.2 % | 28 |  |
| decode-image/qr-numeric | quirc-v3 | 512.269 | 511.006 to 512.514 | 0.3 % | 38 |  |
| decode-image/qr-numeric | zbar | 857.154 | 856.506 to 859.232 | 0.3 % | 23 |  |
| decode-image/qr-numeric | gozxing-default | 191.233 | 190.109 to 191.847 | 0.9 % | 104 |  |
| decode-image/qr-numeric | gozxing-v3 | 185.402 | 184.111 to 185.615 | 0.8 % | 107 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.687 | 1.659 to 1.726 | 4.0 % | 10800 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.665 | 2.649 to 2.676 | 1.0 % | 7409 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.423 | 3.398 to 3.453 | 1.6 % | 5741 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 2.050 | 2.040 to 2.163 | 6.0 % | 9106 |  |
| encode/qr-alphanumeric | fast_qr-default | 50.021 | 48.334 to 51.025 | 5.4 % | 394 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 49.546 | 46.756 to 51.268 | 9.1 % | 386 |  |
| encode/qr-alphanumeric | zxingcpp-default | 65.824 | 64.333 to 66.165 | 2.8 % | 299 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 69.347 | 69.163 to 69.592 | 0.6 % | 286 |  |
| encode/qr-alphanumeric | zint-default | 31.924 | 31.915 to 32.016 | 0.3 % | 623 |  |
| encode/qr-alphanumeric | zint-v3 | 32.249 | 32.156 to 34.576 | 7.5 % | 581 |  |
| encode/qr-alphanumeric | zxingcpp-net | 63.724 | 63.558 to 64.699 | 1.8 % | 309 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 63.635 | 62.291 to 64.948 | 4.2 % | 307 |  |
| encode/qr-alphanumeric | zxing-net | 81.634 | 80.085 to 83.401 | 4.1 % | 238 |  |
| encode/qr-alphanumeric | qrcoder | 51.870 | 50.724 to 54.205 | 6.7 % | 372 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.038 | 5.009 to 5.114 | 2.1 % | 3871 |  |
| encode/qr-alphanumeric | codeglyphx | 103.901 | 97.328 to 109.622 | 11.8 % | 170 |  |
| encode/qr-alphanumeric | zxing-java | 66.800 | 66.124 to 66.871 | 1.1 % | 1481 |  |
| encode/qr-alphanumeric | libqrencode | 32.013 | 31.943 to 32.032 | 0.3 % | 620 |  |
| encode/qr-alphanumeric | qrcode-default | 228.962 | 226.006 to 231.320 | 2.3 % | 86 |  |
| encode/qr-alphanumeric | qrcode-v3 | 227.121 | 226.687 to 229.857 | 1.4 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 139.647 | 135.849 to 141.306 | 3.9 % | 141 |  |
| encode/qr-alphanumeric | gozxing-v3 | 137.054 | 136.454 to 139.837 | 2.5 % | 144 |  |
| encode/qr-alphanumeric | go-qrcode-default | 158.718 | 156.153 to 160.723 | 2.9 % | 124 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 159.525 | 158.826 to 163.914 | 3.2 % | 122 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.654 | 0.649 to 0.661 | 1.9 % | 28253 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.694 | 0.687 to 0.713 | 3.8 % | 26974 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.766 | 0.763 to 0.783 | 2.7 % | 24893 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.770 | 0.767 to 0.773 | 0.8 % | 25180 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 79.364 | 78.345 to 80.375 | 2.6 % | 248 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 78.744 | 77.999 to 81.296 | 4.2 % | 248 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 8.254 | 8.244 to 8.954 | 8.6 % | 2223 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 7.431 | 7.423 to 7.444 | 0.3 % | 2662 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 5.496 | 5.418 to 5.590 | 3.1 % | 3605 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 6.258 | 6.127 to 6.396 | 4.3 % | 3111 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.365 | 4.305 to 4.403 | 2.2 % | 22336 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 5.511 | 5.063 to 5.569 | 9.2 % | 3529 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 5.454 | 5.009 to 5.743 | 13.5 % | 3627 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 8.296 | 8.246 to 8.326 | 1.0 % | 2388 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 8.137 | 8.096 to 8.193 | 1.2 % | 2446 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 24.725 | 24.457 to 24.747 | 1.2 % | 803 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 28.563 | 27.854 to 28.869 | 3.6 % | 690 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 31.207 | 31.153 to 31.314 | 0.5 % | 635 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 25.124 | 25.097 to 25.928 | 3.3 % | 771 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4894.006 | 4879.571 to 4919.757 | 0.8 % | 4 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3506.536 | 3491.357 to 3520.890 | 0.8 % | 5 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 96.951 | 95.976 to 98.001 | 2.1 % | 204 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 104.459 | 103.725 to 104.845 | 1.1 % | 189 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 71.703 | 71.546 to 71.888 | 0.5 % | 277 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 100.212 | 99.988 to 101.092 | 1.1 % | 196 |  |
| decode-image/qr-alphanumeric | zxing-net | 288.555 | 272.581 to 299.922 | 9.5 % | 66 |  |
| decode-image/qr-alphanumeric | codeglyphx | 546.923 | 545.160 to 549.672 | 0.8 % | 35 |  |
| decode-image/qr-alphanumeric | boofcv | 607.842 | 603.695 to 612.475 | 1.4 % | 154 |  |
| decode-image/qr-alphanumeric | zxing-java | 206.952 | 193.922 to 229.296 | 17.1 % | 456 |  |
| decode-image/qr-alphanumeric | quirc-default | 865.344 | 864.657 to 865.690 | 0.1 % | 22 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 642.578 | 641.568 to 644.636 | 0.5 % | 31 |  |
| decode-image/qr-alphanumeric | zbar | 1119.503 | 1117.565 to 1120.775 | 0.3 % | 17 |  |
| decode-image/qr-alphanumeric | gozxing-default | 256.606 | 255.391 to 259.429 | 1.6 % | 77 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 249.618 | 248.367 to 251.585 | 1.3 % | 79 |  |
| encode/qr-url | featherqr-jit | 2.141 | 2.107 to 2.182 | 3.5 % | 7186 |  |
| encode/qr-url | featherqr-jit-noavx | 3.227 | 3.202 to 3.236 | 1.0 % | 6112 |  |
| encode/qr-url | featherqr-aot-default | 4.146 | 4.135 to 4.193 | 1.4 % | 4723 |  |
| encode/qr-url | featherqr-aot-v3 | 2.680 | 2.561 to 2.710 | 5.6 % | 7296 |  |
| encode/qr-url | fast_qr-default | 62.831 | 62.814 to 64.778 | 3.1 % | 307 |  |
| encode/qr-url | fast_qr-v3 | 61.081 | 60.533 to 62.622 | 3.4 % | 317 |  |
| encode/qr-url | zxingcpp-default | 89.420 | 88.645 to 89.722 | 1.2 % | 221 |  |
| encode/qr-url | zxingcpp-v3 | 95.915 | 93.554 to 97.391 | 4.0 % | 204 |  |
| encode/qr-url | zint-default | 44.373 | 44.234 to 44.572 | 0.8 % | 442 |  |
| encode/qr-url | zint-v3 | 45.177 | 44.866 to 45.326 | 1.0 % | 438 |  |
| encode/qr-url | zxingcpp-net | 89.759 | 87.723 to 91.524 | 4.2 % | 216 |  |
| encode/qr-url | zxingcpp-net-own | 86.719 | 85.174 to 88.153 | 3.4 % | 226 |  |
| encode/qr-url | zxing-net | 179.848 | 171.735 to 184.827 | 7.3 % | 108 |  |
| encode/qr-url | qrcoder | 73.310 | 72.070 to 75.438 | 4.6 % | 263 |  |
| encode/qr-url | qrcodegenerator | 5.409 | 5.349 to 5.498 | 2.8 % | 3614 |  |
| encode/qr-url | codeglyphx | 174.955 | 168.895 to 186.598 | 10.1 % | 107 |  |
| encode/qr-url | zxing-java | 93.142 | 90.610 to 95.723 | 5.5 % | 1041 |  |
| encode/qr-url | libqrencode | 43.642 | 43.553 to 43.713 | 0.4 % | 444 |  |
| encode/qr-url | qrcode-default | 333.479 | 331.296 to 336.960 | 1.7 % | 59 |  |
| encode/qr-url | qrcode-v3 | 332.631 | 331.348 to 334.225 | 0.9 % | 59 |  |
| encode/qr-url | gozxing-default | 243.569 | 242.011 to 246.619 | 1.9 % | 80 |  |
| encode/qr-url | gozxing-v3 | 243.644 | 239.819 to 249.540 | 4.0 % | 80 |  |
| encode/qr-url | go-qrcode-default | 269.484 | 269.058 to 277.487 | 3.1 % | 72 |  |
| encode/qr-url | go-qrcode-v3 | 283.503 | 281.202 to 290.422 | 3.3 % | 69 |  |
| decode-matrix/qr-url | featherqr-jit | 0.788 | 0.785 to 0.795 | 1.2 % | 24303 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.852 | 0.841 to 0.862 | 2.5 % | 22555 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.963 | 0.954 to 0.964 | 1.0 % | 20175 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.922 | 0.918 to 0.941 | 2.4 % | 20867 |  |
| decode-matrix/qr-url | rqrr-default | 176.826 | 174.990 to 177.787 | 1.6 % | 112 |  |
| decode-matrix/qr-url | rqrr-v3 | 175.568 | 174.825 to 176.349 | 0.9 % | 113 |  |
| decode-matrix/qr-url | zxingcpp-default | 11.008 | 10.990 to 11.016 | 0.2 % | 1802 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 10.611 | 10.584 to 10.947 | 3.4 % | 1813 |  |
| decode-matrix/qr-url | zxing-net | 10.605 | 10.247 to 10.701 | 4.3 % | 1854 |  |
| decode-matrix/qr-url | codeglyphx | 11.329 | 11.160 to 11.666 | 4.5 % | 1736 |  |
| decode-matrix/qr-url | zxing-java | 9.468 | 9.401 to 9.715 | 3.3 % | 9926 |  |
| decode-matrix/qr-url | quirc-default | 7.892 | 7.813 to 8.007 | 2.5 % | 2508 |  |
| decode-matrix/qr-url | quirc-v3 | 7.723 | 7.657 to 7.736 | 1.0 % | 2573 |  |
| decode-matrix/qr-url | gozxing-default | 14.158 | 14.117 to 14.424 | 2.2 % | 1383 |  |
| decode-matrix/qr-url | gozxing-v3 | 14.250 | 14.150 to 14.490 | 2.4 % | 1373 |  |
| decode-image/qr-url | featherqr-jit | 28.118 | 27.717 to 28.650 | 3.3 % | 706 |  |
| decode-image/qr-url | featherqr-jit-noavx | 32.751 | 32.257 to 33.337 | 3.3 % | 598 |  |
| decode-image/qr-url | featherqr-aot-default | 37.325 | 37.252 to 37.568 | 0.8 % | 529 |  |
| decode-image/qr-url | featherqr-aot-v3 | 30.614 | 30.460 to 30.734 | 0.9 % | 645 |  |
| decode-image/qr-url | rqrr-default | 5386.808 | 5376.688 to 5406.215 | 0.5 % | 3 |  |
| decode-image/qr-url | rqrr-v3 | 3942.028 | 3933.458 to 3968.133 | 0.9 % | 5 |  |
| decode-image/qr-url | zxingcpp-default | 113.677 | 113.083 to 115.515 | 2.1 % | 172 |  |
| decode-image/qr-url | zxingcpp-v3 | 124.318 | 123.603 to 125.138 | 1.2 % | 158 |  |
| decode-image/qr-url | zxingcpp-net | 85.719 | 85.645 to 86.319 | 0.8 % | 230 |  |
| decode-image/qr-url | zxingcpp-net-own | 118.860 | 118.340 to 120.225 | 1.6 % | 164 |  |
| decode-image/qr-url | zxing-net | 368.994 | 362.458 to 385.970 | 6.4 % | 51 |  |
| decode-image/qr-url | codeglyphx | 705.129 | 692.419 to 714.742 | 3.2 % | 28 |  |
| decode-image/qr-url | boofcv | 690.953 | 684.891 to 691.344 | 0.9 % | 136 |  |
| decode-image/qr-url | zxing-java | 249.256 | 245.154 to 251.865 | 2.7 % | 389 |  |
| decode-image/qr-url | quirc-default | 962.967 | 962.002 to 963.986 | 0.2 % | 20 |  |
| decode-image/qr-url | quirc-v3 | 731.131 | 730.255 to 734.209 | 0.5 % | 27 |  |
| decode-image/qr-url | zbar | 1409.749 | 1408.043 to 1410.186 | 0.2 % | 14 |  |
| decode-image/qr-url | gozxing-default | 328.888 | 328.425 to 330.993 | 0.8 % | 60 |  |
| decode-image/qr-url | gozxing-v3 | 317.686 | 315.289 to 319.589 | 1.4 % | 62 |  |
| encode/qr-unicode | featherqr-jit | 2.208 | 2.182 to 2.438 | 11.6 % | 8677 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.814 | 3.750 to 3.864 | 3.0 % | 5150 |  |
| encode/qr-unicode | featherqr-aot-default | 4.652 | 4.647 to 4.716 | 1.5 % | 4209 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.705 | 2.616 to 2.769 | 5.7 % | 7145 |  |
| encode/qr-unicode | fast_qr-default | 79.414 | 79.223 to 82.709 | 4.4 % | 241 |  |
| encode/qr-unicode | fast_qr-v3 | 76.847 | 76.717 to 78.836 | 2.8 % | 254 |  |
| encode/qr-unicode | zxingcpp-default | 182.643 | 179.417 to 184.859 | 3.0 % | 107 |  |
| encode/qr-unicode | zxingcpp-v3 | 189.382 | 186.240 to 192.680 | 3.4 % | 104 |  |
| encode/qr-unicode | zint-default | 62.069 | 61.463 to 62.094 | 1.0 % | 317 |  |
| encode/qr-unicode | zint-v3 | 63.503 | 63.065 to 63.796 | 1.2 % | 308 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 274.789 | 273.824 to 282.290 | 3.1 % | 70 |  |
| encode/qr-unicode | qrcoder | 105.696 | 105.091 to 108.325 | 3.1 % | 167 |  |
| encode/qr-unicode | qrcodegenerator | 6.539 | 6.449 to 6.688 | 3.7 % | 2961 |  |
| encode/qr-unicode | codeglyphx | 256.595 | 241.001 to 257.319 | 6.4 % | 74 |  |
| encode/qr-unicode | zxing-java | 188.711 | 185.019 to 196.296 | 6.0 % | 509 |  |
| encode/qr-unicode | libqrencode | 58.586 | 58.510 to 59.796 | 2.2 % | 337 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 371.672 | 365.417 to 373.111 | 2.1 % | 53 |  |
| encode/qr-unicode | gozxing-v3 | 363.957 | 362.945 to 373.413 | 2.9 % | 53 |  |
| encode/qr-unicode | go-qrcode-default | 504.412 | 500.819 to 517.858 | 3.4 % | 38 |  |
| encode/qr-unicode | go-qrcode-v3 | 535.007 | 532.741 to 542.699 | 1.9 % | 37 |  |
| decode-matrix/qr-unicode | featherqr-jit | 1.122 | 1.104 to 1.153 | 4.4 % | 16903 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 1.186 | 1.136 to 1.193 | 4.8 % | 16590 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.326 | 1.322 to 1.332 | 0.7 % | 14764 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 1.271 | 1.255 to 1.282 | 2.2 % | 15314 |  |
| decode-matrix/qr-unicode | rqrr-default | 326.186 | 321.441 to 327.290 | 1.8 % | 61 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 325.676 | 321.554 to 326.610 | 1.6 % | 61 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 14.549 | 14.543 to 14.572 | 0.2 % | 1367 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 14.443 | 14.409 to 14.502 | 0.6 % | 1373 |  |
| decode-matrix/qr-unicode | zxing-net | 18.430 | 17.896 to 18.609 | 3.9 % | 1068 |  |
| decode-matrix/qr-unicode | codeglyphx | 16.758 | 16.314 to 16.863 | 3.3 % | 1185 |  |
| decode-matrix/qr-unicode | zxing-java | 16.941 | 16.429 to 16.965 | 3.2 % | 5648 |  |
| decode-matrix/qr-unicode | quirc-default | 12.546 | 12.520 to 12.584 | 0.5 % | 1578 |  |
| decode-matrix/qr-unicode | quirc-v3 | 12.642 | 12.635 to 12.702 | 0.5 % | 1568 |  |
| decode-matrix/qr-unicode | gozxing-default | 23.332 | 22.837 to 23.354 | 2.2 % | 849 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 23.366 | 22.957 to 23.672 | 3.1 % | 834 |  |
| decode-image/qr-unicode | featherqr-jit | 32.071 | 31.824 to 32.313 | 1.5 % | 617 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 38.251 | 37.751 to 38.285 | 1.4 % | 520 |  |
| decode-image/qr-unicode | featherqr-aot-default | 42.084 | 41.992 to 42.401 | 1.0 % | 471 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 33.631 | 33.495 to 33.741 | 0.7 % | 588 |  |
| decode-image/qr-unicode | rqrr-default | 5917.289 | 5911.021 to 5949.967 | 0.7 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 4412.901 | 4404.128 to 4415.511 | 0.3 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 135.081 | 134.193 to 136.293 | 1.6 % | 145 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 147.277 | 146.773 to 148.816 | 1.4 % | 134 |  |
| decode-image/qr-unicode | zxingcpp-net | 103.261 | 102.872 to 104.227 | 1.3 % | 190 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 140.921 | 140.221 to 142.799 | 1.8 % | 139 |  |
| decode-image/qr-unicode | zxing-net | 460.812 | 444.741 to 496.602 | 11.3 % | 40 |  |
| decode-image/qr-unicode | codeglyphx | 861.900 | 858.789 to 893.009 | 4.0 % | 22 |  |
| decode-image/qr-unicode | boofcv | 820.907 | 818.668 to 840.673 | 2.7 % | 113 |  |
| decode-image/qr-unicode | zxing-java | 311.947 | 296.908 to 326.840 | 9.6 % | 311 |  |
| decode-image/qr-unicode | quirc-default | 1033.916 | 1032.897 to 1038.020 | 0.5 % | 19 |  |
| decode-image/qr-unicode | quirc-v3 | 789.289 | 786.828 to 789.535 | 0.3 % | 25 |  |
| decode-image/qr-unicode | zbar | 1770.800 | 1763.789 to 1786.148 | 1.3 % | 11 |  |
| decode-image/qr-unicode | gozxing-default | 410.144 | 408.635 to 411.078 | 0.6 % | 48 |  |
| decode-image/qr-unicode | gozxing-v3 | 399.376 | 397.249 to 401.045 | 1.0 % | 50 |  |
| encode/qr-wifi | featherqr-jit | 2.004 | 1.994 to 2.050 | 2.8 % | 9569 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.130 | 3.103 to 3.156 | 1.7 % | 6295 |  |
| encode/qr-wifi | featherqr-aot-default | 4.008 | 3.962 to 4.029 | 1.7 % | 4919 |  |
| encode/qr-wifi | featherqr-aot-v3 | 2.439 | 2.401 to 2.823 | 17.3 % | 7018 |  |
| encode/qr-wifi | fast_qr-default | 63.026 | 62.926 to 64.420 | 2.4 % | 309 |  |
| encode/qr-wifi | fast_qr-v3 | 60.505 | 60.362 to 62.142 | 2.9 % | 320 |  |
| encode/qr-wifi | zxingcpp-default | 90.620 | 87.993 to 91.659 | 4.0 % | 217 |  |
| encode/qr-wifi | zxingcpp-v3 | 95.729 | 93.473 to 96.148 | 2.8 % | 207 |  |
| encode/qr-wifi | zint-default | 43.834 | 43.791 to 44.048 | 0.6 % | 454 |  |
| encode/qr-wifi | zint-v3 | 44.786 | 44.607 to 44.977 | 0.8 % | 446 |  |
| encode/qr-wifi | zxingcpp-net | 89.228 | 87.107 to 89.645 | 2.8 % | 219 |  |
| encode/qr-wifi | zxingcpp-net-own | 86.566 | 85.394 to 87.630 | 2.6 % | 227 |  |
| encode/qr-wifi | zxing-net | 172.796 | 166.726 to 175.902 | 5.3 % | 111 |  |
| encode/qr-wifi | qrcoder | 74.620 | 73.262 to 75.558 | 3.1 % | 264 |  |
| encode/qr-wifi | qrcodegenerator | 5.522 | 5.457 to 5.655 | 3.6 % | 3515 |  |
| encode/qr-wifi | codeglyphx | 179.785 | 167.056 to 182.533 | 8.6 % | 109 |  |
| encode/qr-wifi | zxing-java | 95.246 | 90.087 to 95.598 | 5.8 % | 1038 |  |
| encode/qr-wifi | libqrencode | 43.533 | 43.490 to 43.654 | 0.4 % | 456 |  |
| encode/qr-wifi | qrcode-default | 332.329 | 331.449 to 334.823 | 1.0 % | 59 |  |
| encode/qr-wifi | qrcode-v3 | 331.906 | 330.006 to 332.647 | 0.8 % | 59 |  |
| encode/qr-wifi | gozxing-default | 244.323 | 240.253 to 246.300 | 2.5 % | 80 |  |
| encode/qr-wifi | gozxing-v3 | 239.729 | 238.723 to 243.474 | 2.0 % | 82 |  |
| encode/qr-wifi | go-qrcode-default | 272.730 | 271.674 to 281.595 | 3.6 % | 71 |  |
| encode/qr-wifi | go-qrcode-v3 | 284.821 | 282.163 to 289.644 | 2.6 % | 69 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.812 | 0.800 to 0.828 | 3.5 % | 23383 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.881 | 0.878 to 0.911 | 3.7 % | 21451 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.981 | 0.975 to 0.983 | 0.8 % | 19766 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.956 | 0.951 to 0.961 | 1.1 % | 20445 |  |
| decode-matrix/qr-wifi | rqrr-default | 175.086 | 173.717 to 176.616 | 1.7 % | 113 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 174.285 | 173.136 to 177.316 | 2.4 % | 113 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 10.989 | 10.978 to 11.022 | 0.4 % | 1793 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 10.598 | 10.543 to 10.704 | 1.5 % | 1857 |  |
| decode-matrix/qr-wifi | zxing-net | 10.532 | 10.266 to 10.948 | 6.5 % | 1819 |  |
| decode-matrix/qr-wifi | codeglyphx | 10.070 | 9.904 to 10.267 | 3.6 % | 1925 |  |
| decode-matrix/qr-wifi | zxing-java | 9.481 | 9.373 to 9.605 | 2.4 % | 9991 |  |
| decode-matrix/qr-wifi | quirc-default | 8.490 | 8.477 to 8.520 | 0.5 % | 2309 |  |
| decode-matrix/qr-wifi | quirc-v3 | 8.562 | 8.520 to 8.683 | 1.9 % | 2291 |  |
| decode-matrix/qr-wifi | gozxing-default | 14.376 | 14.355 to 14.565 | 1.5 % | 1368 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 14.622 | 14.595 to 14.713 | 0.8 % | 1348 |  |
| decode-image/qr-wifi | featherqr-jit | 26.617 | 26.072 to 26.710 | 2.4 % | 732 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 30.887 | 30.833 to 31.093 | 0.8 % | 638 |  |
| decode-image/qr-wifi | featherqr-aot-default | 35.438 | 35.254 to 35.634 | 1.1 % | 558 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 28.904 | 28.757 to 29.475 | 2.5 % | 676 |  |
| decode-image/qr-wifi | rqrr-default | 5358.894 | 5354.827 to 5370.934 | 0.3 % | 3 |  |
| decode-image/qr-wifi | rqrr-v3 | 3919.274 | 3910.489 to 3921.811 | 0.3 % | 5 |  |
| decode-image/qr-wifi | zxingcpp-default | 115.545 | 114.942 to 116.459 | 1.3 % | 170 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 126.470 | 126.057 to 127.028 | 0.8 % | 156 |  |
| decode-image/qr-wifi | zxingcpp-net | 88.235 | 87.551 to 89.145 | 1.8 % | 223 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 121.108 | 120.013 to 121.997 | 1.6 % | 164 |  |
| decode-image/qr-wifi | zxing-net | 364.173 | 351.803 to 379.413 | 7.6 % | 53 |  |
| decode-image/qr-wifi | codeglyphx | 699.097 | 692.506 to 1093.313 | 57.3 % | 19 |  |
| decode-image/qr-wifi | boofcv | 679.487 | 670.829 to 698.914 | 4.1 % | 134 |  |
| decode-image/qr-wifi | zxing-java | 250.675 | 241.055 to 260.628 | 7.8 % | 393 |  |
| decode-image/qr-wifi | quirc-default | 948.811 | 946.907 to 949.646 | 0.3 % | 21 |  |
| decode-image/qr-wifi | quirc-v3 | 714.168 | 713.429 to 715.572 | 0.3 % | 27 |  |
| decode-image/qr-wifi | zbar | 1445.143 | 1434.039 to 1448.948 | 1.0 % | 13 |  |
| decode-image/qr-wifi | gozxing-default | 327.036 | 324.020 to 327.575 | 1.1 % | 61 |  |
| decode-image/qr-wifi | gozxing-v3 | 315.353 | 313.016 to 315.903 | 0.9 % | 63 |  |
| encode/microqr-numeric | featherqr-jit | 0.246 | 0.244 to 0.251 | 2.9 % | 73728 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.328 | 0.319 to 0.333 | 4.4 % | 52574 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.377 | 0.376 to 0.386 | 2.6 % | 50799 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.312 | 0.311 to 0.314 | 1.2 % | 60582 |  |
| encode/microqr-numeric | zxingcpp-default | 7.433 | 7.341 to 7.487 | 2.0 % | 2657 |  |
| encode/microqr-numeric | zxingcpp-v3 | 7.537 | 7.507 to 7.568 | 0.8 % | 2604 |  |
| encode/microqr-numeric | zint-default | 2.540 | 2.532 to 2.560 | 1.1 % | 7693 |  |
| encode/microqr-numeric | zint-v3 | 2.592 | 2.586 to 2.600 | 0.5 % | 7589 |  |
| encode/microqr-numeric | zxingcpp-net | 7.570 | 7.546 to 7.609 | 0.8 % | 2591 |  |
| encode/microqr-numeric | zxingcpp-net-own | 7.583 | 7.524 to 7.634 | 1.5 % | 2586 |  |
| encode/microqr-numeric | qrcoder | 5.246 | 5.179 to 5.257 | 1.5 % | 3741 |  |
| encode/microqr-numeric | codeglyphx | 4.061 | 3.921 to 4.247 | 8.0 % | 4820 |  |
| encode/microqr-numeric | libqrencode | 1.647 | 1.636 to 1.661 | 1.5 % | 11810 |  |
| encode/microqr-numeric | qrcode-default | 3.653 | 3.599 to 3.672 | 2.0 % | 5304 |  |
| encode/microqr-numeric | qrcode-v3 | 3.475 | 3.386 to 3.676 | 8.4 % | 5596 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.341 | 0.332 to 0.350 | 5.3 % | 55754 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.359 | 0.358 to 0.365 | 2.1 % | 52235 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.387 | 0.386 to 0.389 | 0.7 % | 50127 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.377 | 0.373 to 0.381 | 2.0 % | 48705 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 2.718 | 2.622 to 2.730 | 4.0 % | 7268 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 2.513 | 2.489 to 2.601 | 4.5 % | 7571 |  |
| decode-matrix/microqr-numeric | codeglyphx | 2.045 | 2.034 to 2.066 | 1.5 % | 9551 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.755 | 7.706 to 7.802 | 1.2 % | 2551 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 8.602 | 8.555 to 8.668 | 1.3 % | 2303 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 9.655 | 9.631 to 9.742 | 1.1 % | 2049 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 8.297 | 8.255 to 8.551 | 3.6 % | 2318 |  |
| decode-image/microqr-numeric | zxingcpp-default | 127.938 | 127.406 to 128.314 | 0.7 % | 154 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 124.360 | 123.756 to 124.549 | 0.6 % | 159 |  |
| decode-image/microqr-numeric | zxingcpp-net | 118.799 | 118.658 to 119.068 | 0.3 % | 166 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 130.585 | 130.302 to 130.690 | 0.3 % | 152 |  |
| decode-image/microqr-numeric | codeglyphx | 150.067 | 149.530 to 152.732 | 2.1 % | 123 |  |
| decode-image/microqr-numeric | boofcv | 232.655 | 230.649 to 234.801 | 1.8 % | 411 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.331 | 0.324 to 0.331 | 2.1 % | 57472 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.390 | 0.381 to 0.411 | 7.7 % | 46177 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.450 | 0.449 to 0.452 | 0.8 % | 42499 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.388 | 0.387 to 0.414 | 6.9 % | 45233 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 8.660 | 8.597 to 8.677 | 0.9 % | 2290 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 8.671 | 8.648 to 8.746 | 1.1 % | 2273 |  |
| encode/microqr-alphanumeric | zint-default | 3.083 | 3.077 to 3.086 | 0.3 % | 6367 |  |
| encode/microqr-alphanumeric | zint-v3 | 3.150 | 3.137 to 3.168 | 1.0 % | 6272 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 8.693 | 8.679 to 8.730 | 0.6 % | 2267 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 8.831 | 8.818 to 9.019 | 2.3 % | 2210 |  |
| encode/microqr-alphanumeric | qrcoder | 7.450 | 7.372 to 7.570 | 2.7 % | 2657 |  |
| encode/microqr-alphanumeric | codeglyphx | 5.984 | 5.765 to 6.015 | 4.2 % | 3375 |  |
| encode/microqr-alphanumeric | libqrencode | 2.268 | 2.253 to 2.274 | 0.9 % | 8699 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.462 | 0.460 to 0.465 | 1.0 % | 42491 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.509 | 0.508 to 0.524 | 3.2 % | 40671 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.497 | 0.496 to 0.501 | 1.1 % | 38393 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.498 | 0.495 to 0.504 | 1.8 % | 37541 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 4.032 | 3.992 to 4.072 | 2.0 % | 4857 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 3.895 | 3.879 to 3.923 | 1.1 % | 5068 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.575 | 2.561 to 2.602 | 1.6 % | 7580 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 10.113 | 10.031 to 10.171 | 1.4 % | 1933 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 10.811 | 10.778 to 10.936 | 1.5 % | 1818 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 12.214 | 12.204 to 12.314 | 0.9 % | 1624 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 10.898 | 10.839 to 10.919 | 0.7 % | 1819 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 138.253 | 137.898 to 141.166 | 2.4 % | 141 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 135.301 | 135.061 to 136.403 | 1.0 % | 145 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 127.481 | 126.683 to 133.402 | 5.3 % | 149 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 141.057 | 140.558 to 141.435 | 0.6 % | 140 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 199.581 | 198.749 to 201.697 | 1.5 % | 96 |  |
| decode-image/microqr-alphanumeric | boofcv | 284.798 | 284.012 to 286.124 | 0.7 % | 340 |  |
| encode/microqr-byte | featherqr-jit | 0.327 | 0.327 to 0.328 | 0.4 % | 58735 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.472 | 0.470 to 0.484 | 3.0 % | 39304 |  |
| encode/microqr-byte | featherqr-aot-default | 0.522 | 0.519 to 0.525 | 1.0 % | 37213 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.392 | 0.392 to 0.397 | 1.4 % | 47083 |  |
| encode/microqr-byte | zxingcpp-default | 9.320 | 9.272 to 9.359 | 0.9 % | 2123 |  |
| encode/microqr-byte | zxingcpp-v3 | 9.243 | 9.210 to 9.303 | 1.0 % | 2135 |  |
| encode/microqr-byte | zint-default | 3.264 | 3.241 to 3.281 | 1.2 % | 6046 |  |
| encode/microqr-byte | zint-v3 | 3.353 | 3.348 to 3.372 | 0.7 % | 5861 |  |
| encode/microqr-byte | zxingcpp-net | 9.339 | 9.320 to 9.409 | 1.0 % | 2097 |  |
| encode/microqr-byte | zxingcpp-net-own | 9.462 | 9.450 to 9.516 | 0.7 % | 2086 |  |
| encode/microqr-byte | qrcoder | 9.428 | 9.360 to 9.949 | 6.3 % | 2015 |  |
| encode/microqr-byte | codeglyphx | 7.646 | 7.499 to 7.856 | 4.7 % | 2537 |  |
| encode/microqr-byte | libqrencode | 2.975 | 2.949 to 3.024 | 2.5 % | 6586 |  |
| encode/microqr-byte | qrcode-default | 6.132 | 5.987 to 6.297 | 5.1 % | 3154 |  |
| encode/microqr-byte | qrcode-v3 | 5.650 | 5.604 to 5.931 | 5.8 % | 3260 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.557 | 0.556 to 0.566 | 1.9 % | 33017 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.587 | 0.577 to 0.600 | 4.1 % | 32902 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.633 | 0.632 to 0.634 | 0.3 % | 30332 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.630 | 0.628 to 0.632 | 0.6 % | 30315 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 4.228 | 4.224 to 4.235 | 0.3 % | 4679 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 4.201 | 4.191 to 4.210 | 0.5 % | 4695 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.721 | 3.703 to 3.745 | 1.1 % | 5300 |  |
| decode-image/microqr-byte | featherqr-jit | 9.567 | 9.537 to 9.926 | 4.1 % | 2048 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 10.896 | 10.665 to 10.969 | 2.8 % | 1818 |  |
| decode-image/microqr-byte | featherqr-aot-default | 12.122 | 12.085 to 12.217 | 1.1 % | 1625 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 10.235 | 10.208 to 10.267 | 0.6 % | 1934 |  |
| decode-image/microqr-byte | zxingcpp-default | 139.256 | 139.014 to 139.816 | 0.6 % | 142 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 137.032 | 136.491 to 138.285 | 1.3 % | 144 |  |
| decode-image/microqr-byte | zxingcpp-net | 127.244 | 127.021 to 127.518 | 0.4 % | 155 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 142.321 | 142.222 to 142.511 | 0.2 % | 139 |  |
| decode-image/microqr-byte | codeglyphx | 253.690 | 251.408 to 255.318 | 1.5 % | 76 |  |
| decode-image/microqr-byte | boofcv | 302.318 | 301.737 to 304.884 | 1.0 % | 317 |  |
| encode/rmqr-numeric | featherqr-jit | 0.301 | 0.296 to 0.303 | 2.5 % | 60853 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.322 | 0.318 to 0.326 | 2.6 % | 57038 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.389 | 0.387 to 0.390 | 0.8 % | 49540 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.338 | 0.336 to 0.342 | 1.7 % | 54579 |  |
| encode/rmqr-numeric | zxingcpp-default | 7.533 | 7.511 to 7.557 | 0.6 % | 2627 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 7.750 | 7.659 to 8.125 | 6.0 % | 2553 |  |
| encode/rmqr-numeric | zint-default | 2.264 | 2.257 to 2.287 | 1.4 % | 8654 |  |
| encode/rmqr-numeric | zint-v3 | 2.323 | 2.312 to 2.334 | 0.9 % | 8437 |  |
| encode/rmqr-numeric | zxingcpp-net | 7.587 | 7.533 to 7.711 | 2.3 % | 2565 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 7.631 | 7.620 to 7.656 | 0.5 % | 2583 |  |
| encode/rmqr-numeric | codeglyphx | 2.294 | 2.281 to 2.375 | 4.1 % | 8323 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.248 | 0.238 to 0.259 | 8.7 % | 66484 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.306 | 0.302 to 0.310 | 2.7 % | 59565 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.349 | 0.348 to 0.354 | 1.5 % | 52473 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.298 | 0.297 to 0.299 | 0.9 % | 61030 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 3.713 | 3.705 to 3.792 | 2.3 % | 5228 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 3.568 | 3.533 to 3.654 | 3.4 % | 5459 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.291 | 3.261 to 3.329 | 2.1 % | 5973 |  |
| decode-image/rmqr-numeric | featherqr-jit | 9.223 | 9.143 to 9.397 | 2.8 % | 2109 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 10.904 | 10.777 to 11.012 | 2.2 % | 1804 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 12.611 | 12.574 to 12.658 | 0.7 % | 1566 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 10.174 | 10.159 to 10.236 | 0.8 % | 1939 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 157.434 | 157.173 to 157.661 | 0.3 % | 126 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 153.538 | 153.063 to 154.562 | 1.0 % | 128 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 142.147 | 141.847 to 142.240 | 0.3 % | 140 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 160.686 | 160.347 to 161.061 | 0.4 % | 122 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.518 | 0.510 to 0.522 | 2.3 % | 36500 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.567 | 0.563 to 0.584 | 3.6 % | 32902 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.624 | 0.623 to 0.627 | 0.8 % | 30362 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.540 | 0.539 to 0.546 | 1.4 % | 35215 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 14.473 | 14.424 to 14.531 | 0.7 % | 1365 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 14.597 | 14.538 to 14.680 | 1.0 % | 1356 |  |
| encode/rmqr-alphanumeric | zint-default | 5.658 | 5.649 to 5.694 | 0.8 % | 3470 |  |
| encode/rmqr-alphanumeric | zint-v3 | 5.861 | 5.849 to 5.883 | 0.6 % | 3327 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 14.339 | 14.295 to 14.358 | 0.4 % | 1382 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 14.536 | 14.496 to 14.550 | 0.4 % | 1355 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.785 | 5.745 to 5.830 | 1.5 % | 3403 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.459 | 0.448 to 0.475 | 5.9 % | 37615 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.504 | 0.500 to 0.516 | 3.3 % | 34884 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.603 | 0.601 to 0.603 | 0.4 % | 31833 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.549 | 0.545 to 0.560 | 2.7 % | 34474 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 8.141 | 8.106 to 8.209 | 1.3 % | 2400 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 8.137 | 8.103 to 8.152 | 0.6 % | 2185 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 9.419 | 9.369 to 9.464 | 1.0 % | 2099 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 15.642 | 14.875 to 15.745 | 5.6 % | 1265 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 18.198 | 18.120 to 18.761 | 3.5 % | 1053 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 21.209 | 21.185 to 21.413 | 1.1 % | 923 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 16.575 | 16.547 to 16.652 | 0.6 % | 1190 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 303.798 | 303.283 to 305.666 | 0.8 % | 65 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 297.463 | 296.120 to 298.883 | 0.9 % | 66 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 276.193 | 274.602 to 277.162 | 0.9 % | 71 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 309.968 | 309.127 to 311.143 | 0.7 % | 64 |  |
| encode/rmqr-byte | featherqr-jit | 1.778 | 1.764 to 1.787 | 1.3 % | 10956 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 2.074 | 2.058 to 2.115 | 2.8 % | 9312 |  |
| encode/rmqr-byte | featherqr-aot-default | 2.174 | 2.147 to 2.194 | 2.2 % | 9015 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.830 | 1.819 to 1.836 | 1.0 % | 10719 |  |
| encode/rmqr-byte | zxingcpp-default | 42.947 | 42.878 to 43.159 | 0.7 % | 462 |  |
| encode/rmqr-byte | zxingcpp-v3 | 43.109 | 42.965 to 43.278 | 0.7 % | 460 |  |
| encode/rmqr-byte | zint-default | 19.529 | 19.511 to 19.614 | 0.5 % | 1002 |  |
| encode/rmqr-byte | zint-v3 | 20.463 | 20.447 to 20.742 | 1.4 % | 960 |  |
| encode/rmqr-byte | zxingcpp-net | 43.487 | 42.999 to 43.647 | 1.5 % | 447 |  |
| encode/rmqr-byte | zxingcpp-net-own | 43.024 | 42.949 to 43.718 | 1.8 % | 453 |  |
| encode/rmqr-byte | codeglyphx | 21.675 | 21.164 to 21.890 | 3.4 % | 910 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.384 | 1.363 to 1.413 | 3.6 % | 13485 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.560 | 1.549 to 1.647 | 6.3 % | 11969 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.731 | 1.723 to 1.756 | 1.9 % | 11250 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.504 | 1.503 to 1.518 | 1.0 % | 12831 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 28.680 | 28.662 to 28.730 | 0.2 % | 693 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 31.098 | 31.046 to 31.254 | 0.7 % | 634 |  |
| decode-matrix/rmqr-byte | codeglyphx | 39.639 | 39.357 to 40.808 | 3.7 % | 492 |  |
| decode-image/rmqr-byte | featherqr-jit | 41.138 | 40.452 to 41.324 | 2.1 % | 464 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 51.715 | 51.509 to 52.238 | 1.4 % | 383 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 59.464 | 59.412 to 60.057 | 1.1 % | 330 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 44.937 | 44.626 to 45.232 | 1.3 % | 440 |  |
| decode-image/rmqr-byte | zxingcpp-default | 651.013 | 647.213 to 657.319 | 1.6 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 642.861 | 641.321 to 644.714 | 0.5 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-net | 571.700 | 569.543 to 573.735 | 0.7 % | 34 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 667.134 | 664.051 to 672.416 | 1.3 % | 29 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.338 (1.00) | 2.006 (1.50) | 2.619 (1.96) | 1.706 (1.28) | 36.652 (27.40) | 37.805 (28.26) | 46.305 (34.61) | 48.884 (36.54) | 22.454 (16.79) | 22.609 (16.90) | 45.113 (33.72) | 44.192 (33.03) | 52.263 (39.07) | 33.530 (25.07) | 4.186 (3.13) | 75.227 (56.23) | 45.861 (34.28) | 22.530 (16.84) | 139.993 (104.65) | 137.799 (103.01) | 70.414 (52.64) | 69.573 (52.01) | 98.917 (73.94) | 99.924 (74.70) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.522 (1.00) | 0.567 (1.09) | 0.623 (1.19) | 0.597 (1.14) |  |  | 6.047 (11.58) | 5.181 (9.93) |  |  |  |  | 3.034 (5.81) |  |  | 4.105 (7.86) | 2.553 (4.89) |  |  |  | 5.084 (9.74) | 5.001 (9.58) |  |  | 37.875 (72.56) | 37.588 (72.01) | 3.071 (5.88) | 3.083 (5.91) |  |  |
| decode-image/qr-numeric | 19.092 (1.00) | 22.250 (1.17) | 24.884 (1.30) | 21.094 (1.10) |  |  | 113.077 (5.92) | 117.752 (6.17) |  |  | 93.387 (4.89) | 117.023 (6.13) | 208.701 (10.93) |  |  | 432.555 (22.66) | 153.897 (8.06) |  |  |  | 191.233 (10.02) | 185.402 (9.71) |  |  | 3957.720 (207.30) | 2809.283 (147.15) | 696.085 (36.46) | 512.269 (26.83) | 500.023 (26.19) | 857.154 (44.90) |
| encode/qr-alphanumeric | 1.687 (1.00) | 2.665 (1.58) | 3.423 (2.03) | 2.050 (1.22) | 50.021 (29.65) | 49.546 (29.37) | 65.824 (39.02) | 69.347 (41.11) | 31.924 (18.93) | 32.249 (19.12) | 63.724 (37.78) | 63.635 (37.73) | 81.634 (48.40) | 51.870 (30.75) | 5.038 (2.99) | 103.901 (61.60) | 66.800 (39.60) | 32.013 (18.98) | 228.962 (135.74) | 227.121 (134.65) | 139.647 (82.79) | 137.054 (81.25) | 158.718 (94.10) | 159.525 (94.57) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.654 (1.00) | 0.694 (1.06) | 0.766 (1.17) | 0.770 (1.18) |  |  | 8.254 (12.62) | 7.431 (11.37) |  |  |  |  | 5.496 (8.41) |  |  | 6.258 (9.57) | 4.365 (6.68) |  |  |  | 8.296 (12.69) | 8.137 (12.44) |  |  | 79.364 (121.37) | 78.744 (120.43) | 5.511 (8.43) | 5.454 (8.34) |  |  |
| decode-image/qr-alphanumeric | 24.725 (1.00) | 28.563 (1.16) | 31.207 (1.26) | 25.124 (1.02) |  |  | 96.951 (3.92) | 104.459 (4.22) |  |  | 71.703 (2.90) | 100.212 (4.05) | 288.555 (11.67) |  |  | 546.923 (22.12) | 206.952 (8.37) |  |  |  | 256.606 (10.38) | 249.618 (10.10) |  |  | 4894.006 (197.93) | 3506.536 (141.82) | 865.344 (35.00) | 642.578 (25.99) | 607.842 (24.58) | 1119.503 (45.28) |
| encode/qr-url | 2.141 (1.00) | 3.227 (1.51) | 4.146 (1.94) | 2.680 (1.25) | 62.831 (29.34) | 61.081 (28.53) | 89.420 (41.76) | 95.915 (44.79) | 44.373 (20.72) | 45.177 (21.10) | 89.759 (41.92) | 86.719 (40.50) | 179.848 (83.99) | 73.310 (34.24) | 5.409 (2.53) | 174.955 (81.70) | 93.142 (43.50) | 43.642 (20.38) | 333.479 (155.74) | 332.631 (155.34) | 243.569 (113.75) | 243.644 (113.78) | 269.484 (125.85) | 283.503 (132.40) |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.788 (1.00) | 0.852 (1.08) | 0.963 (1.22) | 0.922 (1.17) |  |  | 11.008 (13.97) | 10.611 (13.46) |  |  |  |  | 10.605 (13.46) |  |  | 11.329 (14.38) | 9.468 (12.01) |  |  |  | 14.158 (17.96) | 14.250 (18.08) |  |  | 176.826 (224.37) | 175.568 (222.77) | 7.892 (10.01) | 7.723 (9.80) |  |  |
| decode-image/qr-url | 28.118 (1.00) | 32.751 (1.16) | 37.325 (1.33) | 30.614 (1.09) |  |  | 113.677 (4.04) | 124.318 (4.42) |  |  | 85.719 (3.05) | 118.860 (4.23) | 368.994 (13.12) |  |  | 705.129 (25.08) | 249.256 (8.86) |  |  |  | 328.888 (11.70) | 317.686 (11.30) |  |  | 5386.808 (191.58) | 3942.028 (140.20) | 962.967 (34.25) | 731.131 (26.00) | 690.953 (24.57) | 1409.749 (50.14) |
| encode/qr-unicode | 2.208 (1.00) | 3.814 (1.73) | 4.652 (2.11) | 2.705 (1.23) | 79.414 (35.97) | 76.847 (34.81) | 182.643 (82.73) | 189.382 (85.78) | 62.069 (28.11) | 63.503 (28.76) | rejected | rejected | 274.789 (124.47) | 105.696 (47.88) | 6.539 (2.96) | 256.595 (116.23) | 188.711 (85.48) | 58.586 (26.54) | rejected | rejected | 371.672 (168.35) | 363.957 (164.86) | 504.412 (228.48) | 535.007 (242.34) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 1.122 (1.00) | 1.186 (1.06) | 1.326 (1.18) | 1.271 (1.13) |  |  | 14.549 (12.97) | 14.443 (12.87) |  |  |  |  | 18.430 (16.43) |  |  | 16.758 (14.93) | 16.941 (15.10) |  |  |  | 23.332 (20.79) | 23.366 (20.82) |  |  | 326.186 (290.70) | 325.676 (290.24) | 12.546 (11.18) | 12.642 (11.27) |  |  |
| decode-image/qr-unicode | 32.071 (1.00) | 38.251 (1.19) | 42.084 (1.31) | 33.631 (1.05) |  |  | 135.081 (4.21) | 147.277 (4.59) |  |  | 103.261 (3.22) | 140.921 (4.39) | 460.812 (14.37) |  |  | 861.900 (26.87) | 311.947 (9.73) |  |  |  | 410.144 (12.79) | 399.376 (12.45) |  |  | 5917.289 (184.51) | 4412.901 (137.60) | 1033.916 (32.24) | 789.289 (24.61) | 820.907 (25.60) | 1770.800 (55.21) |
| encode/qr-wifi | 2.004 (1.00) | 3.130 (1.56) | 4.008 (2.00) | 2.439 (1.22) | 63.026 (31.45) | 60.505 (30.19) | 90.620 (45.22) | 95.729 (47.77) | 43.834 (21.87) | 44.786 (22.35) | 89.228 (44.52) | 86.566 (43.19) | 172.796 (86.22) | 74.620 (37.23) | 5.522 (2.76) | 179.785 (89.71) | 95.246 (47.53) | 43.533 (21.72) | 332.329 (165.82) | 331.906 (165.61) | 244.323 (121.91) | 239.729 (119.62) | 272.730 (136.08) | 284.821 (142.12) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.812 (1.00) | 0.881 (1.08) | 0.981 (1.21) | 0.956 (1.18) |  |  | 10.989 (13.53) | 10.598 (13.04) |  |  |  |  | 10.532 (12.96) |  |  | 10.070 (12.40) | 9.481 (11.67) |  |  |  | 14.376 (17.70) | 14.622 (18.00) |  |  | 175.086 (215.52) | 174.285 (214.53) | 8.490 (10.45) | 8.562 (10.54) |  |  |
| decode-image/qr-wifi | 26.617 (1.00) | 30.887 (1.16) | 35.438 (1.33) | 28.904 (1.09) |  |  | 115.545 (4.34) | 126.470 (4.75) |  |  | 88.235 (3.32) | 121.108 (4.55) | 364.173 (13.68) |  |  | 699.097 (26.27) | 250.675 (9.42) |  |  |  | 327.036 (12.29) | 315.353 (11.85) |  |  | 5358.894 (201.34) | 3919.274 (147.25) | 948.811 (35.65) | 714.168 (26.83) | 679.487 (25.53) | 1445.143 (54.29) |
| encode/microqr-numeric | 0.246 (1.00) | 0.328 (1.33) | 0.377 (1.53) | 0.312 (1.27) |  |  | 7.433 (30.16) | 7.537 (30.58) | 2.540 (10.31) | 2.592 (10.52) | 7.570 (30.71) | 7.583 (30.76) |  | 5.246 (21.28) |  | 4.061 (16.48) |  | 1.647 (6.68) | 3.653 (14.82) | 3.475 (14.10) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.341 (1.00) | 0.359 (1.05) | 0.387 (1.14) | 0.377 (1.10) |  |  | 2.718 (7.97) | 2.513 (7.37) |  |  |  |  |  |  |  | 2.045 (6.00) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.755 (1.00) | 8.602 (1.11) | 9.655 (1.24) | 8.297 (1.07) |  |  | 127.938 (16.50) | 124.360 (16.04) |  |  | 118.799 (15.32) | 130.585 (16.84) |  |  |  | 150.067 (19.35) |  |  |  |  |  |  |  |  |  |  |  |  | 232.655 (30.00) |  |
| encode/microqr-alphanumeric | 0.331 (1.00) | 0.390 (1.18) | 0.450 (1.36) | 0.388 (1.17) |  |  | 8.660 (26.20) | 8.671 (26.23) | 3.083 (9.33) | 3.150 (9.53) | 8.693 (26.30) | 8.831 (26.71) |  | 7.450 (22.54) |  | 5.984 (18.10) |  | 2.268 (6.86) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.462 (1.00) | 0.509 (1.10) | 0.497 (1.08) | 0.498 (1.08) |  |  | 4.032 (8.73) | 3.895 (8.43) |  |  |  |  |  |  |  | 2.575 (5.58) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 10.113 (1.00) | 10.811 (1.07) | 12.214 (1.21) | 10.898 (1.08) |  |  | 138.253 (13.67) | 135.301 (13.38) |  |  | 127.481 (12.61) | 141.057 (13.95) |  |  |  | 199.581 (19.74) |  |  |  |  |  |  |  |  |  |  |  |  | 284.798 (28.16) |  |
| encode/microqr-byte | 0.327 (1.00) | 0.472 (1.44) | 0.522 (1.59) | 0.392 (1.20) |  |  | 9.320 (28.47) | 9.243 (28.23) | 3.264 (9.97) | 3.353 (10.24) | 9.339 (28.52) | 9.462 (28.90) |  | 9.428 (28.80) |  | 7.646 (23.35) |  | 2.975 (9.09) | 6.132 (18.73) | 5.650 (17.26) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.557 (1.00) | 0.587 (1.05) | 0.633 (1.14) | 0.630 (1.13) |  |  | 4.228 (7.59) | 4.201 (7.54) |  |  |  |  |  |  |  | 3.721 (6.68) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 9.567 (1.00) | 10.896 (1.14) | 12.122 (1.27) | 10.235 (1.07) |  |  | 139.256 (14.56) | 137.032 (14.32) |  |  | 127.244 (13.30) | 142.321 (14.88) |  |  |  | 253.690 (26.52) |  |  |  |  |  |  |  |  |  |  |  |  | 302.318 (31.60) |  |
| encode/rmqr-numeric | 0.301 (1.00) | 0.322 (1.07) | 0.389 (1.29) | 0.338 (1.12) |  |  | 7.533 (25.02) | 7.750 (25.74) | 2.264 (7.52) | 2.323 (7.71) | 7.587 (25.20) | 7.631 (25.34) |  |  |  | 2.294 (7.62) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.248 (1.00) | 0.306 (1.23) | 0.349 (1.41) | 0.298 (1.20) |  |  | 3.713 (14.97) | 3.568 (14.38) |  |  |  |  |  |  |  | 3.291 (13.27) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 9.223 (1.00) | 10.904 (1.18) | 12.611 (1.37) | 10.174 (1.10) |  |  | 157.434 (17.07) | 153.538 (16.65) |  |  | 142.147 (15.41) | 160.686 (17.42) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.518 (1.00) | 0.567 (1.09) | 0.624 (1.20) | 0.540 (1.04) |  |  | 14.473 (27.93) | 14.597 (28.17) | 5.658 (10.92) | 5.861 (11.31) | 14.339 (27.67) | 14.536 (28.05) |  |  |  | 5.785 (11.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.459 (1.00) | 0.504 (1.10) | 0.603 (1.31) | 0.549 (1.20) |  |  | 8.141 (17.74) | 8.137 (17.73) |  |  |  |  |  |  |  | 9.419 (20.52) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 15.642 (1.00) | 18.198 (1.16) | 21.209 (1.36) | 16.575 (1.06) |  |  | 303.798 (19.42) | 297.463 (19.02) |  |  | 276.193 (17.66) | 309.968 (19.82) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.778 (1.00) | 2.074 (1.17) | 2.174 (1.22) | 1.830 (1.03) |  |  | 42.947 (24.15) | 43.109 (24.25) | 19.529 (10.98) | 20.463 (11.51) | 43.487 (24.46) | 43.024 (24.20) |  |  |  | 21.675 (12.19) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.384 (1.00) | 1.560 (1.13) | 1.731 (1.25) | 1.504 (1.09) |  |  | 28.680 (20.72) | 31.098 (22.47) |  |  |  |  |  |  |  | 39.639 (28.64) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 41.138 (1.00) | 51.715 (1.26) | 59.464 (1.45) | 44.937 (1.09) |  |  | 651.013 (15.83) | 642.861 (15.63) |  |  | 571.700 (13.90) | 667.134 (16.22) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
