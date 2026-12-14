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
| go-qr-default | go-qr 2.7.0 | go1.27.4 | default |  |
| go-qr-v3 | go-qr 2.7.0 | go1.27.4 | GOAMD64=v3 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | -C target-cpu=x86-64-v3 |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| quirc-v3 | quirc 1.2 | g++ 13.3.0 | -march=x86-64-v3 |  |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.325 | 1.314 to 1.350 | 2.7 % | 14629 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.013 | 2.005 to 2.034 | 1.4 % | 9734 |  |
| encode/qr-numeric | featherqr-aot-default | 2.606 | 2.600 to 2.611 | 0.4 % | 7174 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.690 | 1.644 to 2.180 | 31.7 % | 9078 |  |
| encode/qr-numeric | fast_qr-default | 36.754 | 36.631 to 38.780 | 5.8 % | 515 |  |
| encode/qr-numeric | fast_qr-v3 | 35.937 | 35.864 to 37.733 | 5.2 % | 526 |  |
| encode/qr-numeric | zxingcpp-default | 49.921 | 49.280 to 50.094 | 1.6 % | 398 |  |
| encode/qr-numeric | zxingcpp-v3 | 49.096 | 48.304 to 49.169 | 1.8 % | 399 |  |
| encode/qr-numeric | zint-default | 23.716 | 23.646 to 23.810 | 0.7 % | 836 |  |
| encode/qr-numeric | zint-v3 | 23.484 | 23.369 to 23.520 | 0.6 % | 847 |  |
| encode/qr-numeric | zxingcpp-net | 45.744 | 45.031 to 45.910 | 1.9 % | 433 |  |
| encode/qr-numeric | zxingcpp-net-own | 44.137 | 44.083 to 44.799 | 1.6 % | 444 |  |
| encode/qr-numeric | zxing-net | 51.916 | 50.936 to 52.289 | 2.6 % | 380 |  |
| encode/qr-numeric | qrcoder | 34.112 | 33.365 to 34.875 | 4.4 % | 572 |  |
| encode/qr-numeric | qrcodegenerator | 4.165 | 4.128 to 4.268 | 3.4 % | 4651 |  |
| encode/qr-numeric | codeglyphx | 76.037 | 73.614 to 76.467 | 3.8 % | 260 |  |
| encode/qr-numeric | zxing-java | 46.013 | 45.970 to 46.269 | 0.6 % | 2158 |  |
| encode/qr-numeric | libqrencode | 22.532 | 22.522 to 22.620 | 0.4 % | 881 |  |
| encode/qr-numeric | qrcode-default | 141.268 | 138.669 to 145.724 | 5.0 % | 138 |  |
| encode/qr-numeric | qrcode-v3 | 142.162 | 141.669 to 143.460 | 1.3 % | 138 |  |
| encode/qr-numeric | gozxing-default | 70.203 | 69.952 to 70.952 | 1.4 % | 282 |  |
| encode/qr-numeric | gozxing-v3 | 67.876 | 67.413 to 70.261 | 4.2 % | 284 |  |
| encode/qr-numeric | go-qrcode-default | 98.002 | 97.658 to 98.289 | 0.6 % | 202 |  |
| encode/qr-numeric | go-qrcode-v3 | 98.795 | 98.576 to 100.584 | 2.0 % | 199 |  |
| encode/qr-numeric | go-qr-default | 16.283 | 16.119 to 16.380 | 1.6 % | 1220 |  |
| encode/qr-numeric | go-qr-v3 | 15.588 | 15.416 to 15.865 | 2.9 % | 1250 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.532 | 0.526 to 0.546 | 3.8 % | 35725 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.564 | 0.562 to 0.569 | 1.3 % | 33240 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.617 | 0.616 to 0.619 | 0.6 % | 30845 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.594 | 0.592 to 0.598 | 1.0 % | 32090 |  |
| decode-matrix/qr-numeric | rqrr-default | 37.356 | 37.315 to 37.494 | 0.5 % | 527 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 37.472 | 37.440 to 37.484 | 0.1 % | 532 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 5.708 | 5.677 to 5.728 | 0.9 % | 3461 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 4.809 | 4.780 to 4.836 | 1.2 % | 4108 |  |
| decode-matrix/qr-numeric | zxing-net | 3.116 | 3.077 to 3.141 | 2.0 % | 6381 |  |
| decode-matrix/qr-numeric | codeglyphx | 4.090 | 4.022 to 4.107 | 2.1 % | 4836 |  |
| decode-matrix/qr-numeric | zxing-java | 2.561 | 2.279 to 3.007 | 28.4 % | 32565 |  |
| decode-matrix/qr-numeric | quirc-default | 3.006 | 3.001 to 3.019 | 0.6 % | 6555 |  |
| decode-matrix/qr-numeric | quirc-v3 | 3.086 | 3.064 to 3.147 | 2.7 % | 6344 |  |
| decode-matrix/qr-numeric | gozxing-default | 5.069 | 5.059 to 5.113 | 1.1 % | 3854 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 4.983 | 4.962 to 5.009 | 0.9 % | 3919 |  |
| decode-image/qr-numeric | featherqr-jit | 18.801 | 18.582 to 18.904 | 1.7 % | 1057 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 21.915 | 21.618 to 22.168 | 2.5 % | 900 |  |
| decode-image/qr-numeric | featherqr-aot-default | 25.260 | 25.117 to 26.925 | 7.2 % | 739 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 20.097 | 20.066 to 20.797 | 3.6 % | 948 |  |
| decode-image/qr-numeric | rqrr-default | 3988.608 | 3980.981 to 3992.381 | 0.3 % | 4 |  |
| decode-image/qr-numeric | rqrr-v3 | 2837.449 | 2835.862 to 2842.056 | 0.2 % | 7 |  |
| decode-image/qr-numeric | zxingcpp-default | 111.426 | 111.203 to 111.662 | 0.4 % | 178 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 117.143 | 116.925 to 117.345 | 0.4 % | 169 |  |
| decode-image/qr-numeric | zxingcpp-net | 93.294 | 93.216 to 94.289 | 1.2 % | 211 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 116.967 | 116.468 to 117.095 | 0.5 % | 169 |  |
| decode-image/qr-numeric | zxing-net | 216.079 | 207.548 to 234.821 | 12.6 % | 86 |  |
| decode-image/qr-numeric | codeglyphx | 412.924 | 410.848 to 423.305 | 3.0 % | 47 |  |
| decode-image/qr-numeric | boofcv | 502.227 | 501.983 to 502.763 | 0.2 % | 184 |  |
| decode-image/qr-numeric | zxing-java | 154.127 | 144.936 to 154.349 | 6.1 % | 660 |  |
| decode-image/qr-numeric | quirc-default | 668.378 | 668.360 to 670.298 | 0.3 % | 29 |  |
| decode-image/qr-numeric | quirc-v3 | 501.473 | 500.945 to 505.023 | 0.8 % | 39 |  |
| decode-image/qr-numeric | zbar | 858.218 | 857.129 to 859.276 | 0.3 % | 22 |  |
| decode-image/qr-numeric | gozxing-default | 190.248 | 189.630 to 190.892 | 0.7 % | 104 |  |
| decode-image/qr-numeric | gozxing-v3 | 183.608 | 183.019 to 184.592 | 0.9 % | 108 |  |
| decode-image/qr-numeric | go-qr-default | 64.942 | 64.808 to 65.022 | 0.3 % | 304 |  |
| decode-image/qr-numeric | go-qr-v3 | 69.788 | 69.698 to 70.046 | 0.5 % | 283 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.728 | 1.661 to 1.750 | 5.2 % | 8713 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.686 | 2.678 to 2.796 | 4.4 % | 7082 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.442 | 3.431 to 3.454 | 0.7 % | 5755 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 2.131 | 2.032 to 2.140 | 5.0 % | 9190 |  |
| encode/qr-alphanumeric | fast_qr-default | 49.970 | 48.086 to 50.061 | 4.0 % | 390 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 46.995 | 46.846 to 50.404 | 7.6 % | 395 |  |
| encode/qr-alphanumeric | zxingcpp-default | 69.827 | 69.801 to 70.961 | 1.7 % | 280 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 69.842 | 68.504 to 69.977 | 2.1 % | 284 |  |
| encode/qr-alphanumeric | zint-default | 33.668 | 33.646 to 33.693 | 0.1 % | 585 |  |
| encode/qr-alphanumeric | zint-v3 | 33.441 | 33.243 to 33.539 | 0.9 % | 594 |  |
| encode/qr-alphanumeric | zxingcpp-net | 64.815 | 64.528 to 64.869 | 0.5 % | 307 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 63.436 | 62.282 to 63.507 | 1.9 % | 313 |  |
| encode/qr-alphanumeric | zxing-net | 81.852 | 78.231 to 83.144 | 6.0 % | 239 |  |
| encode/qr-alphanumeric | qrcoder | 51.113 | 50.946 to 52.310 | 2.7 % | 377 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.035 | 5.020 to 5.084 | 1.3 % | 3883 |  |
| encode/qr-alphanumeric | codeglyphx | 97.087 | 93.401 to 114.361 | 21.6 % | 177 |  |
| encode/qr-alphanumeric | zxing-java | 67.056 | 66.024 to 67.595 | 2.3 % | 1455 |  |
| encode/qr-alphanumeric | libqrencode | 32.032 | 31.970 to 32.050 | 0.2 % | 613 |  |
| encode/qr-alphanumeric | qrcode-default | 231.975 | 229.068 to 233.582 | 1.9 % | 85 |  |
| encode/qr-alphanumeric | qrcode-v3 | 229.998 | 227.241 to 231.858 | 2.0 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 137.035 | 134.606 to 137.305 | 2.0 % | 145 |  |
| encode/qr-alphanumeric | gozxing-v3 | 134.318 | 133.631 to 137.733 | 3.1 % | 135 |  |
| encode/qr-alphanumeric | go-qrcode-default | 157.608 | 156.280 to 159.322 | 1.9 % | 124 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 160.170 | 159.701 to 160.771 | 0.7 % | 124 |  |
| encode/qr-alphanumeric | go-qr-default | 20.049 | 19.772 to 20.467 | 3.5 % | 972 |  |
| encode/qr-alphanumeric | go-qr-v3 | 18.929 | 18.814 to 19.258 | 2.3 % | 1026 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.660 | 0.642 to 0.672 | 4.5 % | 28343 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.701 | 0.697 to 0.710 | 1.9 % | 26811 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.763 | 0.760 to 0.765 | 0.7 % | 25366 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.756 | 0.742 to 0.767 | 3.4 % | 25396 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 78.036 | 77.849 to 78.094 | 0.3 % | 255 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 78.166 | 78.111 to 78.383 | 0.3 % | 254 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 7.808 | 7.804 to 7.839 | 0.4 % | 2464 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 6.882 | 6.854 to 6.886 | 0.5 % | 2884 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 5.383 | 5.319 to 5.459 | 2.6 % | 3645 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 6.118 | 6.077 to 6.138 | 1.0 % | 3231 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.335 | 4.317 to 4.345 | 0.6 % | 22683 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 5.546 | 5.541 to 5.556 | 0.3 % | 3573 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 5.353 | 4.924 to 5.419 | 9.2 % | 3721 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 8.251 | 8.244 to 8.261 | 0.2 % | 2396 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 8.093 | 8.067 to 8.221 | 1.9 % | 2428 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 24.309 | 24.228 to 24.506 | 1.1 % | 815 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 28.649 | 28.152 to 28.846 | 2.4 % | 694 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 31.792 | 31.700 to 31.887 | 0.6 % | 624 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 24.925 | 24.845 to 25.334 | 2.0 % | 787 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4925.921 | 4923.861 to 4930.940 | 0.1 % | 4 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3534.585 | 3530.265 to 3562.915 | 0.9 % | 5 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 94.035 | 93.744 to 94.261 | 0.5 % | 211 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 103.608 | 103.384 to 103.860 | 0.5 % | 191 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 71.489 | 71.251 to 71.914 | 0.9 % | 276 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 99.687 | 99.521 to 99.794 | 0.3 % | 198 |  |
| decode-image/qr-alphanumeric | zxing-net | 291.649 | 283.412 to 309.921 | 9.1 % | 63 |  |
| decode-image/qr-alphanumeric | codeglyphx | 549.793 | 538.537 to 554.376 | 2.9 % | 35 |  |
| decode-image/qr-alphanumeric | boofcv | 614.971 | 603.796 to 616.010 | 2.0 % | 155 |  |
| decode-image/qr-alphanumeric | zxing-java | 204.525 | 203.394 to 205.233 | 0.9 % | 500 |  |
| decode-image/qr-alphanumeric | quirc-default | 831.716 | 830.993 to 832.084 | 0.1 % | 23 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 628.520 | 628.150 to 629.221 | 0.2 % | 31 |  |
| decode-image/qr-alphanumeric | zbar | 1119.833 | 1119.288 to 1121.603 | 0.2 % | 17 |  |
| decode-image/qr-alphanumeric | gozxing-default | 256.238 | 255.935 to 256.843 | 0.4 % | 77 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 249.312 | 248.438 to 250.381 | 0.8 % | 80 |  |
| decode-image/qr-alphanumeric | go-qr-default | 81.835 | 81.728 to 82.143 | 0.5 % | 241 |  |
| decode-image/qr-alphanumeric | go-qr-v3 | 87.097 | 86.973 to 87.386 | 0.5 % | 227 |  |
| encode/qr-url | featherqr-jit | 2.123 | 2.076 to 2.197 | 5.7 % | 8749 |  |
| encode/qr-url | featherqr-jit-noavx | 3.258 | 3.257 to 3.271 | 0.4 % | 6056 |  |
| encode/qr-url | featherqr-aot-default | 4.162 | 4.123 to 4.179 | 1.4 % | 4720 |  |
| encode/qr-url | featherqr-aot-v3 | 2.641 | 2.529 to 2.672 | 5.4 % | 7415 |  |
| encode/qr-url | fast_qr-default | 63.033 | 62.892 to 64.762 | 3.0 % | 307 |  |
| encode/qr-url | fast_qr-v3 | 63.058 | 60.715 to 66.516 | 9.2 % | 300 |  |
| encode/qr-url | zxingcpp-default | 98.470 | 98.278 to 98.619 | 0.3 % | 201 |  |
| encode/qr-url | zxingcpp-v3 | 97.118 | 96.737 to 97.455 | 0.7 % | 204 |  |
| encode/qr-url | zint-default | 46.718 | 46.617 to 46.780 | 0.3 % | 426 |  |
| encode/qr-url | zint-v3 | 46.228 | 46.167 to 46.536 | 0.8 % | 428 |  |
| encode/qr-url | zxingcpp-net | 87.560 | 87.204 to 89.540 | 2.7 % | 222 |  |
| encode/qr-url | zxingcpp-net-own | 85.597 | 85.317 to 87.901 | 3.0 % | 226 |  |
| encode/qr-url | zxing-net | 175.368 | 172.835 to 177.941 | 2.9 % | 111 |  |
| encode/qr-url | qrcoder | 73.084 | 72.830 to 73.182 | 0.5 % | 271 |  |
| encode/qr-url | qrcodegenerator | 5.423 | 5.342 to 5.519 | 3.3 % | 3592 |  |
| encode/qr-url | codeglyphx | 170.447 | 164.717 to 181.550 | 9.9 % | 109 |  |
| encode/qr-url | zxing-java | 95.109 | 91.574 to 95.727 | 4.4 % | 1028 |  |
| encode/qr-url | libqrencode | 43.633 | 43.553 to 43.697 | 0.3 % | 453 |  |
| encode/qr-url | qrcode-default | 334.990 | 331.958 to 338.748 | 2.0 % | 59 |  |
| encode/qr-url | qrcode-v3 | 335.413 | 333.074 to 341.577 | 2.5 % | 58 |  |
| encode/qr-url | gozxing-default | 240.996 | 239.620 to 244.040 | 1.8 % | 82 |  |
| encode/qr-url | gozxing-v3 | 239.420 | 238.719 to 250.128 | 4.8 % | 79 |  |
| encode/qr-url | go-qrcode-default | 270.249 | 267.347 to 271.686 | 1.6 % | 73 |  |
| encode/qr-url | go-qrcode-v3 | 282.819 | 281.708 to 288.464 | 2.4 % | 65 |  |
| encode/qr-url | go-qr-default | 24.042 | 23.927 to 24.151 | 0.9 % | 827 |  |
| encode/qr-url | go-qr-v3 | 22.835 | 22.705 to 23.033 | 1.4 % | 862 |  |
| decode-matrix/qr-url | featherqr-jit | 0.795 | 0.785 to 0.814 | 3.6 % | 23564 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.855 | 0.840 to 0.861 | 2.4 % | 22169 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.940 | 0.940 to 0.953 | 1.4 % | 20521 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.935 | 0.929 to 0.938 | 0.9 % | 20974 |  |
| decode-matrix/qr-url | rqrr-default | 173.203 | 172.873 to 173.297 | 0.2 % | 115 |  |
| decode-matrix/qr-url | rqrr-v3 | 173.573 | 173.233 to 174.140 | 0.5 % | 113 |  |
| decode-matrix/qr-url | zxingcpp-default | 10.456 | 10.433 to 10.474 | 0.4 % | 1903 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 9.751 | 9.736 to 9.778 | 0.4 % | 2025 |  |
| decode-matrix/qr-url | zxing-net | 10.245 | 10.129 to 10.306 | 1.7 % | 1920 |  |
| decode-matrix/qr-url | codeglyphx | 11.090 | 11.057 to 11.106 | 0.4 % | 1790 |  |
| decode-matrix/qr-url | zxing-java | 9.455 | 9.063 to 9.534 | 5.0 % | 10076 |  |
| decode-matrix/qr-url | quirc-default | 7.881 | 7.837 to 7.933 | 1.2 % | 2502 |  |
| decode-matrix/qr-url | quirc-v3 | 7.700 | 7.698 to 7.707 | 0.1 % | 2577 |  |
| decode-matrix/qr-url | gozxing-default | 14.141 | 14.133 to 14.202 | 0.5 % | 1403 |  |
| decode-matrix/qr-url | gozxing-v3 | 14.167 | 14.144 to 14.226 | 0.6 % | 1401 |  |
| decode-image/qr-url | featherqr-jit | 27.747 | 27.345 to 27.952 | 2.2 % | 712 |  |
| decode-image/qr-url | featherqr-jit-noavx | 32.910 | 32.708 to 33.507 | 2.4 % | 594 |  |
| decode-image/qr-url | featherqr-aot-default | 38.050 | 38.038 to 38.378 | 0.9 % | 519 |  |
| decode-image/qr-url | featherqr-aot-v3 | 29.780 | 29.682 to 29.840 | 0.5 % | 668 |  |
| decode-image/qr-url | rqrr-default | 5439.304 | 5432.526 to 5447.688 | 0.3 % | 3 |  |
| decode-image/qr-url | rqrr-v3 | 3983.628 | 3979.785 to 3985.792 | 0.2 % | 5 |  |
| decode-image/qr-url | zxingcpp-default | 110.143 | 109.879 to 110.313 | 0.4 % | 180 |  |
| decode-image/qr-url | zxingcpp-v3 | 122.786 | 122.232 to 122.979 | 0.6 % | 162 |  |
| decode-image/qr-url | zxingcpp-net | 85.729 | 85.479 to 86.183 | 0.8 % | 231 |  |
| decode-image/qr-url | zxingcpp-net-own | 118.191 | 117.716 to 118.962 | 1.1 % | 167 |  |
| decode-image/qr-url | zxing-net | 365.199 | 359.222 to 368.074 | 2.4 % | 54 |  |
| decode-image/qr-url | codeglyphx | 687.716 | 683.690 to 700.184 | 2.4 % | 28 |  |
| decode-image/qr-url | boofcv | 693.090 | 691.959 to 695.454 | 0.5 % | 137 |  |
| decode-image/qr-url | zxing-java | 248.884 | 246.612 to 249.952 | 1.3 % | 408 |  |
| decode-image/qr-url | quirc-default | 920.226 | 919.272 to 921.093 | 0.2 % | 21 |  |
| decode-image/qr-url | quirc-v3 | 710.482 | 708.694 to 716.013 | 1.0 % | 27 |  |
| decode-image/qr-url | zbar | 1410.173 | 1409.144 to 2063.404 | 46.4 % | 9 |  |
| decode-image/qr-url | gozxing-default | 328.379 | 327.218 to 329.803 | 0.8 % | 60 |  |
| decode-image/qr-url | gozxing-v3 | 316.415 | 315.856 to 318.302 | 0.8 % | 63 |  |
| decode-image/qr-url | go-qr-default | 101.873 | 101.790 to 102.288 | 0.5 % | 194 |  |
| decode-image/qr-url | go-qr-v3 | 107.960 | 107.924 to 108.405 | 0.4 % | 183 |  |
| encode/qr-unicode | featherqr-jit | 2.299 | 2.236 to 2.396 | 7.0 % | 6533 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.783 | 3.730 to 3.816 | 2.3 % | 5208 |  |
| encode/qr-unicode | featherqr-aot-default | 4.644 | 4.641 to 4.683 | 0.9 % | 4209 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.643 | 2.628 to 3.636 | 38.1 % | 5463 |  |
| encode/qr-unicode | fast_qr-default | 80.447 | 79.109 to 81.376 | 2.8 % | 245 |  |
| encode/qr-unicode | fast_qr-v3 | 76.679 | 76.644 to 78.734 | 2.7 % | 252 |  |
| encode/qr-unicode | zxingcpp-default | 190.490 | 190.066 to 192.236 | 1.1 % | 103 |  |
| encode/qr-unicode | zxingcpp-v3 | 191.331 | 190.686 to 191.872 | 0.6 % | 104 |  |
| encode/qr-unicode | zint-default | 67.826 | 66.800 to 68.004 | 1.8 % | 284 |  |
| encode/qr-unicode | zint-v3 | 65.400 | 65.091 to 65.648 | 0.9 % | 285 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 276.714 | 273.657 to 279.506 | 2.1 % | 71 |  |
| encode/qr-unicode | qrcoder | 105.360 | 103.656 to 108.088 | 4.2 % | 153 |  |
| encode/qr-unicode | qrcodegenerator | 6.520 | 6.449 to 6.571 | 1.9 % | 2997 |  |
| encode/qr-unicode | codeglyphx | 255.174 | 240.015 to 261.853 | 8.6 % | 73 |  |
| encode/qr-unicode | zxing-java | 189.527 | 184.238 to 193.593 | 4.9 % | 515 |  |
| encode/qr-unicode | libqrencode | 58.462 | 58.393 to 58.693 | 0.5 % | 339 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 367.573 | 365.319 to 367.713 | 0.7 % | 54 |  |
| encode/qr-unicode | gozxing-v3 | 369.701 | 364.802 to 373.471 | 2.3 % | 53 |  |
| encode/qr-unicode | go-qrcode-default | 501.715 | 499.945 to 505.676 | 1.1 % | 39 |  |
| encode/qr-unicode | go-qrcode-v3 | 533.951 | 532.467 to 537.553 | 1.0 % | 37 |  |
| encode/qr-unicode | go-qr-default | 29.348 | 29.154 to 29.524 | 1.3 % | 676 |  |
| encode/qr-unicode | go-qr-v3 | 27.983 | 27.800 to 28.209 | 1.5 % | 704 |  |
| decode-matrix/qr-unicode | featherqr-jit | 1.141 | 1.124 to 1.159 | 3.1 % | 16977 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 1.188 | 1.173 to 1.200 | 2.2 % | 16350 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.315 | 1.310 to 1.318 | 0.6 % | 14825 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 1.266 | 1.261 to 1.349 | 7.0 % | 14618 |  |
| decode-matrix/qr-unicode | rqrr-default | 320.522 | 320.362 to 320.795 | 0.1 % | 62 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 320.705 | 320.457 to 320.885 | 0.1 % | 62 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 13.801 | 13.788 to 13.853 | 0.5 % | 1437 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 13.315 | 13.282 to 13.338 | 0.4 % | 1493 |  |
| decode-matrix/qr-unicode | zxing-net | 17.743 | 17.632 to 17.837 | 1.2 % | 1119 |  |
| decode-matrix/qr-unicode | codeglyphx | 16.239 | 16.179 to 16.289 | 0.7 % | 1225 |  |
| decode-matrix/qr-unicode | zxing-java | 16.436 | 16.224 to 16.658 | 2.6 % | 5789 |  |
| decode-matrix/qr-unicode | quirc-default | 12.847 | 12.824 to 12.889 | 0.5 % | 1532 |  |
| decode-matrix/qr-unicode | quirc-v3 | 12.382 | 11.416 to 12.448 | 8.3 % | 1591 |  |
| decode-matrix/qr-unicode | gozxing-default | 22.872 | 22.840 to 23.010 | 0.7 % | 871 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 23.016 | 22.923 to 23.080 | 0.7 % | 852 |  |
| decode-image/qr-unicode | featherqr-jit | 31.703 | 31.612 to 32.189 | 1.8 % | 620 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 38.110 | 37.538 to 38.474 | 2.5 % | 518 |  |
| decode-image/qr-unicode | featherqr-aot-default | 42.857 | 42.776 to 43.076 | 0.7 % | 462 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 32.570 | 32.382 to 33.356 | 3.0 % | 597 |  |
| decode-image/qr-unicode | rqrr-default | 5969.077 | 5958.967 to 5978.923 | 0.3 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 4463.695 | 4461.403 to 4507.481 | 1.0 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 131.002 | 130.788 to 131.854 | 0.8 % | 151 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 145.806 | 145.626 to 146.386 | 0.5 % | 136 |  |
| decode-image/qr-unicode | zxingcpp-net | 103.762 | 103.165 to 104.514 | 1.3 % | 189 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 140.455 | 140.397 to 141.297 | 0.6 % | 141 |  |
| decode-image/qr-unicode | zxing-net | 451.145 | 442.700 to 457.221 | 3.2 % | 43 |  |
| decode-image/qr-unicode | codeglyphx | 863.569 | 839.509 to 879.529 | 4.6 % | 22 |  |
| decode-image/qr-unicode | boofcv | 823.868 | 804.185 to 826.383 | 2.7 % | 112 |  |
| decode-image/qr-unicode | zxing-java | 310.062 | 299.107 to 327.834 | 9.3 % | 308 |  |
| decode-image/qr-unicode | quirc-default | 981.095 | 980.960 to 981.298 | 0.0 % | 20 |  |
| decode-image/qr-unicode | quirc-v3 | 763.820 | 763.459 to 764.934 | 0.2 % | 26 |  |
| decode-image/qr-unicode | zbar | 1774.270 | 1765.165 to 1784.450 | 1.1 % | 11 |  |
| decode-image/qr-unicode | gozxing-default | 408.775 | 407.707 to 409.172 | 0.4 % | 48 |  |
| decode-image/qr-unicode | gozxing-v3 | 398.256 | 396.763 to 399.146 | 0.6 % | 50 |  |
| decode-image/qr-unicode | go-qr-default | 122.718 | 122.254 to 123.321 | 0.9 % | 160 |  |
| decode-image/qr-unicode | go-qr-v3 | 129.684 | 129.279 to 130.115 | 0.6 % | 153 |  |
| encode/qr-wifi | featherqr-jit | 2.005 | 1.993 to 2.233 | 11.9 % | 9614 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.124 | 3.114 to 3.162 | 1.5 % | 6297 |  |
| encode/qr-wifi | featherqr-aot-default | 4.003 | 3.989 to 4.022 | 0.8 % | 4918 |  |
| encode/qr-wifi | featherqr-aot-v3 | 2.550 | 2.425 to 2.568 | 5.6 % | 7717 |  |
| encode/qr-wifi | fast_qr-default | 65.276 | 63.425 to 66.222 | 4.3 % | 302 |  |
| encode/qr-wifi | fast_qr-v3 | 60.380 | 60.096 to 62.481 | 3.9 % | 314 |  |
| encode/qr-wifi | zxingcpp-default | 98.205 | 97.919 to 99.853 | 2.0 % | 199 |  |
| encode/qr-wifi | zxingcpp-v3 | 97.009 | 96.837 to 97.272 | 0.4 % | 204 |  |
| encode/qr-wifi | zint-default | 46.121 | 46.086 to 46.167 | 0.2 % | 428 |  |
| encode/qr-wifi | zint-v3 | 45.733 | 45.524 to 45.793 | 0.6 % | 435 |  |
| encode/qr-wifi | zxingcpp-net | 87.124 | 86.989 to 89.603 | 3.0 % | 223 |  |
| encode/qr-wifi | zxingcpp-net-own | 85.399 | 85.268 to 88.168 | 3.4 % | 227 |  |
| encode/qr-wifi | zxing-net | 172.024 | 163.986 to 174.620 | 6.2 % | 113 |  |
| encode/qr-wifi | qrcoder | 74.771 | 73.304 to 77.112 | 5.1 % | 256 |  |
| encode/qr-wifi | qrcodegenerator | 5.530 | 5.464 to 5.677 | 3.9 % | 3502 |  |
| encode/qr-wifi | codeglyphx | 183.662 | 178.579 to 184.301 | 3.1 % | 106 |  |
| encode/qr-wifi | zxing-java | 94.261 | 90.430 to 98.247 | 8.3 % | 1014 |  |
| encode/qr-wifi | libqrencode | 43.630 | 43.475 to 43.822 | 0.8 % | 455 |  |
| encode/qr-wifi | qrcode-default | 336.300 | 334.634 to 336.387 | 0.5 % | 58 |  |
| encode/qr-wifi | qrcode-v3 | 334.868 | 333.645 to 341.136 | 2.2 % | 58 |  |
| encode/qr-wifi | gozxing-default | 240.924 | 239.577 to 242.101 | 1.0 % | 82 |  |
| encode/qr-wifi | gozxing-v3 | 239.402 | 239.157 to 242.500 | 1.4 % | 82 |  |
| encode/qr-wifi | go-qrcode-default | 270.886 | 268.971 to 275.695 | 2.5 % | 73 |  |
| encode/qr-wifi | go-qrcode-v3 | 283.995 | 282.928 to 284.434 | 0.5 % | 69 |  |
| encode/qr-wifi | go-qr-default | 23.521 | 23.462 to 23.629 | 0.7 % | 842 |  |
| encode/qr-wifi | go-qr-v3 | 22.298 | 22.265 to 22.404 | 0.6 % | 878 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.804 | 0.799 to 0.812 | 1.5 % | 24041 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.882 | 0.877 to 0.891 | 1.5 % | 21723 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.963 | 0.960 to 0.970 | 1.0 % | 20137 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.936 | 0.933 to 0.940 | 0.7 % | 20976 |  |
| decode-matrix/qr-wifi | rqrr-default | 172.516 | 172.080 to 172.756 | 0.4 % | 115 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 172.461 | 172.290 to 172.919 | 0.4 % | 115 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 10.386 | 10.365 to 10.402 | 0.4 % | 1914 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 9.716 | 9.694 to 9.743 | 0.5 % | 2045 |  |
| decode-matrix/qr-wifi | zxing-net | 10.505 | 10.412 to 10.529 | 1.1 % | 1897 |  |
| decode-matrix/qr-wifi | codeglyphx | 9.971 | 9.952 to 10.032 | 0.8 % | 1987 |  |
| decode-matrix/qr-wifi | zxing-java | 9.529 | 9.156 to 9.550 | 4.1 % | 10019 |  |
| decode-matrix/qr-wifi | quirc-default | 8.656 | 8.024 to 8.696 | 7.8 % | 2277 |  |
| decode-matrix/qr-wifi | quirc-v3 | 8.344 | 7.686 to 8.462 | 9.3 % | 2374 |  |
| decode-matrix/qr-wifi | gozxing-default | 14.410 | 14.362 to 14.470 | 0.7 % | 1381 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 14.605 | 14.585 to 14.657 | 0.5 % | 1364 |  |
| decode-image/qr-wifi | featherqr-jit | 26.320 | 25.727 to 26.609 | 3.4 % | 749 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 30.923 | 30.682 to 31.752 | 3.5 % | 628 |  |
| decode-image/qr-wifi | featherqr-aot-default | 36.003 | 35.953 to 36.186 | 0.6 % | 549 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 28.190 | 27.839 to 28.479 | 2.3 % | 699 |  |
| decode-image/qr-wifi | rqrr-default | 5416.132 | 5408.559 to 5424.521 | 0.3 % | 3 |  |
| decode-image/qr-wifi | rqrr-v3 | 3960.841 | 3956.746 to 3964.998 | 0.2 % | 5 |  |
| decode-image/qr-wifi | zxingcpp-default | 112.160 | 111.968 to 112.590 | 0.6 % | 176 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 125.242 | 124.854 to 125.735 | 0.7 % | 158 |  |
| decode-image/qr-wifi | zxingcpp-net | 88.400 | 88.002 to 88.837 | 0.9 % | 224 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 120.407 | 119.971 to 120.529 | 0.5 % | 165 |  |
| decode-image/qr-wifi | zxing-net | 365.698 | 354.284 to 375.419 | 5.8 % | 53 |  |
| decode-image/qr-wifi | codeglyphx | 682.428 | 680.009 to 696.366 | 2.4 % | 29 |  |
| decode-image/qr-wifi | boofcv | 693.920 | 682.487 to 699.399 | 2.4 % | 135 |  |
| decode-image/qr-wifi | zxing-java | 246.376 | 241.699 to 247.837 | 2.5 % | 412 |  |
| decode-image/qr-wifi | quirc-default | 904.019 | 903.832 to 905.927 | 0.2 % | 22 |  |
| decode-image/qr-wifi | quirc-v3 | 694.520 | 693.293 to 696.349 | 0.4 % | 28 |  |
| decode-image/qr-wifi | zbar | 1437.214 | 1433.441 to 1437.328 | 0.3 % | 13 |  |
| decode-image/qr-wifi | gozxing-default | 324.633 | 324.023 to 325.871 | 0.6 % | 61 |  |
| decode-image/qr-wifi | gozxing-v3 | 314.500 | 312.487 to 315.103 | 0.8 % | 63 |  |
| decode-image/qr-wifi | go-qr-default | 101.766 | 101.728 to 102.239 | 0.5 % | 194 |  |
| decode-image/qr-wifi | go-qr-v3 | 107.941 | 107.666 to 108.317 | 0.6 % | 183 |  |
| encode/microqr-numeric | featherqr-jit | 0.252 | 0.250 to 0.268 | 7.4 % | 72287 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.330 | 0.316 to 0.337 | 6.5 % | 54017 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.360 | 0.358 to 0.361 | 1.0 % | 51407 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.301 | 0.298 to 0.308 | 3.1 % | 60413 |  |
| encode/microqr-numeric | zxingcpp-default | 7.730 | 7.708 to 7.773 | 0.8 % | 2545 |  |
| encode/microqr-numeric | zxingcpp-v3 | 7.536 | 7.480 to 7.685 | 2.7 % | 2628 |  |
| encode/microqr-numeric | zint-default | 2.553 | 2.549 to 2.556 | 0.3 % | 7721 |  |
| encode/microqr-numeric | zint-v3 | 2.535 | 2.529 to 2.549 | 0.8 % | 7763 |  |
| encode/microqr-numeric | zxingcpp-net | 7.530 | 7.513 to 7.561 | 0.6 % | 2618 |  |
| encode/microqr-numeric | zxingcpp-net-own | 7.651 | 7.501 to 7.740 | 3.1 % | 2555 |  |
| encode/microqr-numeric | qrcoder | 5.248 | 5.215 to 5.268 | 1.0 % | 3686 |  |
| encode/microqr-numeric | codeglyphx | 4.054 | 3.993 to 4.143 | 3.7 % | 4799 |  |
| encode/microqr-numeric | libqrencode | 1.650 | 1.645 to 1.667 | 1.3 % | 11802 |  |
| encode/microqr-numeric | qrcode-default | 3.723 | 3.649 to 3.915 | 7.2 % | 5085 |  |
| encode/microqr-numeric | qrcode-v3 | 3.523 | 3.447 to 3.534 | 2.5 % | 5550 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.335 | 0.334 to 0.336 | 0.6 % | 56052 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.362 | 0.358 to 0.367 | 2.5 % | 52999 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.394 | 0.393 to 0.403 | 2.5 % | 47168 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.386 | 0.384 to 0.387 | 0.9 % | 47936 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 2.659 | 2.558 to 2.668 | 4.1 % | 7438 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 2.532 | 2.470 to 2.583 | 4.5 % | 7722 |  |
| decode-matrix/microqr-numeric | codeglyphx | 2.026 | 2.018 to 2.072 | 2.7 % | 9558 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.314 | 7.303 to 7.405 | 1.4 % | 2693 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 8.226 | 8.189 to 8.289 | 1.2 % | 2401 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 9.561 | 9.499 to 9.633 | 1.4 % | 2061 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 7.633 | 7.519 to 7.770 | 3.3 % | 2547 |  |
| decode-image/microqr-numeric | zxingcpp-default | 127.814 | 127.771 to 128.066 | 0.2 % | 155 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 124.830 | 124.502 to 126.575 | 1.7 % | 157 |  |
| decode-image/microqr-numeric | zxingcpp-net | 118.481 | 118.031 to 119.385 | 1.1 % | 167 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 130.458 | 130.004 to 130.643 | 0.5 % | 152 |  |
| decode-image/microqr-numeric | codeglyphx | 149.871 | 149.569 to 150.953 | 0.9 % | 122 |  |
| decode-image/microqr-numeric | boofcv | 236.435 | 235.520 to 238.733 | 1.4 % | 406 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.326 | 0.314 to 0.334 | 6.4 % | 56313 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.409 | 0.396 to 0.421 | 6.2 % | 45109 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.456 | 0.454 to 0.459 | 1.2 % | 41811 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.374 | 0.370 to 0.387 | 4.4 % | 49575 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 8.914 | 8.884 to 8.983 | 1.1 % | 2214 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 8.812 | 8.791 to 8.876 | 1.0 % | 2242 |  |
| encode/microqr-alphanumeric | zint-default | 3.050 | 3.041 to 3.063 | 0.7 % | 6478 |  |
| encode/microqr-alphanumeric | zint-v3 | 3.041 | 3.036 to 3.067 | 1.0 % | 6461 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 8.795 | 8.678 to 8.855 | 2.0 % | 2236 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 8.857 | 8.815 to 8.910 | 1.1 % | 2233 |  |
| encode/microqr-alphanumeric | qrcoder | 7.385 | 7.308 to 7.457 | 2.0 % | 2664 |  |
| encode/microqr-alphanumeric | codeglyphx | 5.852 | 5.738 to 6.066 | 5.6 % | 3345 |  |
| encode/microqr-alphanumeric | libqrencode | 2.287 | 2.264 to 2.293 | 1.3 % | 8561 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.462 | 0.452 to 0.464 | 2.7 % | 42973 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.512 | 0.506 to 0.519 | 2.5 % | 39841 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.510 | 0.508 to 0.514 | 1.2 % | 37215 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.522 | 0.522 to 0.524 | 0.4 % | 36388 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 3.928 | 3.869 to 3.975 | 2.7 % | 5002 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 3.741 | 3.717 to 3.877 | 4.3 % | 5115 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.604 | 2.558 to 2.626 | 2.6 % | 7513 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 9.608 | 9.509 to 9.624 | 1.2 % | 2067 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 10.461 | 10.444 to 10.492 | 0.5 % | 1899 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 12.098 | 12.020 to 12.101 | 0.7 % | 1638 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 10.195 | 10.169 to 10.447 | 2.7 % | 1897 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 137.940 | 137.752 to 138.206 | 0.3 % | 144 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 135.986 | 135.828 to 136.214 | 0.3 % | 146 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 126.965 | 126.608 to 128.800 | 1.7 % | 154 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 141.030 | 140.399 to 141.419 | 0.7 % | 140 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 199.083 | 199.057 to 199.301 | 0.1 % | 96 |  |
| decode-image/microqr-alphanumeric | boofcv | 289.513 | 288.702 to 290.180 | 0.5 % | 331 |  |
| encode/microqr-byte | featherqr-jit | 0.325 | 0.317 to 0.326 | 2.6 % | 57266 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.480 | 0.474 to 0.487 | 2.7 % | 39265 |  |
| encode/microqr-byte | featherqr-aot-default | 0.543 | 0.541 to 0.560 | 3.5 % | 34298 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.376 | 0.373 to 0.384 | 3.0 % | 48825 |  |
| encode/microqr-byte | zxingcpp-default | 9.495 | 9.444 to 9.521 | 0.8 % | 2089 |  |
| encode/microqr-byte | zxingcpp-v3 | 9.487 | 9.459 to 9.528 | 0.7 % | 2092 |  |
| encode/microqr-byte | zint-default | 3.268 | 3.250 to 3.279 | 0.9 % | 6038 |  |
| encode/microqr-byte | zint-v3 | 3.255 | 3.242 to 3.268 | 0.8 % | 6059 |  |
| encode/microqr-byte | zxingcpp-net | 9.389 | 9.364 to 9.443 | 0.8 % | 2102 |  |
| encode/microqr-byte | zxingcpp-net-own | 9.457 | 9.450 to 9.521 | 0.7 % | 2076 |  |
| encode/microqr-byte | qrcoder | 9.383 | 9.314 to 9.575 | 2.8 % | 2065 |  |
| encode/microqr-byte | codeglyphx | 7.639 | 7.399 to 8.019 | 8.1 % | 2455 |  |
| encode/microqr-byte | libqrencode | 2.984 | 2.973 to 3.009 | 1.2 % | 6611 |  |
| encode/microqr-byte | qrcode-default | 6.176 | 6.145 to 6.366 | 3.6 % | 3123 |  |
| encode/microqr-byte | qrcode-v3 | 6.056 | 5.959 to 6.168 | 3.5 % | 3229 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.562 | 0.559 to 0.565 | 1.1 % | 33855 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.598 | 0.585 to 0.604 | 3.2 % | 32830 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.640 | 0.638 to 0.641 | 0.4 % | 29800 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.642 | 0.640 to 0.659 | 2.9 % | 29165 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 4.113 | 4.073 to 4.165 | 2.3 % | 4782 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 3.967 | 3.943 to 4.009 | 1.7 % | 4986 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.789 | 3.738 to 3.833 | 2.5 % | 5165 |  |
| decode-image/microqr-byte | featherqr-jit | 9.202 | 9.122 to 9.295 | 1.9 % | 2145 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 10.350 | 10.166 to 10.466 | 2.9 % | 1912 |  |
| decode-image/microqr-byte | featherqr-aot-default | 11.977 | 11.944 to 12.143 | 1.7 % | 1636 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 9.531 | 9.480 to 9.698 | 2.3 % | 2051 |  |
| decode-image/microqr-byte | zxingcpp-default | 139.063 | 138.787 to 139.820 | 0.7 % | 142 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 137.149 | 136.822 to 137.335 | 0.4 % | 145 |  |
| decode-image/microqr-byte | zxingcpp-net | 127.483 | 127.243 to 128.923 | 1.3 % | 153 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 141.701 | 140.912 to 141.982 | 0.8 % | 140 |  |
| decode-image/microqr-byte | codeglyphx | 251.181 | 250.815 to 251.489 | 0.3 % | 77 |  |
| decode-image/microqr-byte | boofcv | 305.982 | 305.681 to 306.023 | 0.1 % | 316 |  |
| encode/rmqr-numeric | featherqr-jit | 0.295 | 0.290 to 0.298 | 2.9 % | 61533 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.318 | 0.315 to 0.318 | 1.1 % | 57024 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.368 | 0.366 to 0.373 | 1.7 % | 50025 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.327 | 0.324 to 0.339 | 4.5 % | 55600 |  |
| encode/rmqr-numeric | zxingcpp-default | 7.620 | 7.602 to 7.716 | 1.5 % | 2574 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 7.708 | 7.690 to 7.761 | 0.9 % | 2571 |  |
| encode/rmqr-numeric | zint-default | 2.306 | 2.291 to 2.315 | 1.0 % | 8534 |  |
| encode/rmqr-numeric | zint-v3 | 2.324 | 2.316 to 2.336 | 0.9 % | 8472 |  |
| encode/rmqr-numeric | zxingcpp-net | 7.585 | 7.525 to 7.595 | 0.9 % | 2592 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 7.632 | 7.583 to 7.792 | 2.7 % | 2544 |  |
| encode/rmqr-numeric | codeglyphx | 2.284 | 2.271 to 2.320 | 2.1 % | 8483 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.245 | 0.241 to 0.247 | 2.7 % | 68330 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.301 | 0.286 to 0.311 | 8.3 % | 58902 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.345 | 0.343 to 0.345 | 0.6 % | 54762 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.338 | 0.336 to 0.365 | 8.6 % | 51227 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 3.759 | 3.753 to 3.773 | 0.5 % | 5268 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 3.421 | 3.403 to 3.475 | 2.1 % | 5692 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.295 | 3.284 to 3.304 | 0.6 % | 5991 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.897 | 8.741 to 9.094 | 4.0 % | 2034 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 10.672 | 10.481 to 10.728 | 2.3 % | 1860 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 12.744 | 12.684 to 12.852 | 1.3 % | 1550 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 9.751 | 9.467 to 9.824 | 3.7 % | 2033 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 157.018 | 156.676 to 157.150 | 0.3 % | 124 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 154.380 | 154.083 to 154.905 | 0.5 % | 128 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 142.308 | 141.005 to 143.107 | 1.5 % | 139 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 160.626 | 160.220 to 161.404 | 0.7 % | 122 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.518 | 0.507 to 0.545 | 7.4 % | 34560 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.569 | 0.559 to 0.580 | 3.8 % | 33047 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.617 | 0.616 to 0.619 | 0.6 % | 30983 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.559 | 0.556 to 0.582 | 4.6 % | 33267 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 14.799 | 14.721 to 14.839 | 0.8 % | 1345 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 14.745 | 14.693 to 14.790 | 0.7 % | 1349 |  |
| encode/rmqr-alphanumeric | zint-default | 5.860 | 5.845 to 5.893 | 0.8 % | 3372 |  |
| encode/rmqr-alphanumeric | zint-v3 | 5.768 | 5.741 to 5.784 | 0.8 % | 3430 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 14.339 | 14.301 to 14.405 | 0.7 % | 1375 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 14.552 | 14.464 to 14.620 | 1.1 % | 1359 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.767 | 5.735 to 5.828 | 1.6 % | 3420 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.466 | 0.453 to 0.478 | 5.3 % | 37699 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.509 | 0.496 to 0.511 | 2.8 % | 34725 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.604 | 0.602 to 0.605 | 0.6 % | 31876 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.538 | 0.534 to 0.545 | 2.0 % | 35236 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 8.261 | 8.235 to 8.274 | 0.5 % | 2406 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 7.836 | 7.791 to 7.881 | 1.2 % | 2528 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 9.178 | 9.140 to 9.348 | 2.3 % | 2141 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 15.386 | 14.587 to 15.499 | 5.9 % | 1282 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 17.737 | 17.565 to 19.066 | 8.5 % | 1055 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 21.450 | 21.365 to 21.496 | 0.6 % | 923 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 16.085 | 16.008 to 16.504 | 3.1 % | 1199 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 304.729 | 303.630 to 305.958 | 0.8 % | 64 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 298.757 | 297.211 to 299.484 | 0.8 % | 66 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 276.363 | 274.846 to 276.971 | 0.8 % | 71 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 310.136 | 308.943 to 312.326 | 1.1 % | 63 |  |
| encode/rmqr-byte | featherqr-jit | 1.804 | 1.773 to 1.839 | 3.6 % | 10709 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 2.061 | 2.003 to 2.117 | 5.5 % | 9297 |  |
| encode/rmqr-byte | featherqr-aot-default | 2.123 | 2.113 to 2.126 | 0.6 % | 9159 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.783 | 1.778 to 1.786 | 0.5 % | 10842 |  |
| encode/rmqr-byte | zxingcpp-default | 43.887 | 43.593 to 44.060 | 1.1 % | 453 |  |
| encode/rmqr-byte | zxingcpp-v3 | 44.023 | 43.953 to 45.131 | 2.7 % | 449 |  |
| encode/rmqr-byte | zint-default | 20.404 | 20.321 to 20.489 | 0.8 % | 972 |  |
| encode/rmqr-byte | zint-v3 | 19.862 | 19.799 to 19.979 | 0.9 % | 996 |  |
| encode/rmqr-byte | zxingcpp-net | 43.176 | 43.093 to 43.553 | 1.1 % | 453 |  |
| encode/rmqr-byte | zxingcpp-net-own | 42.988 | 42.805 to 43.450 | 1.5 % | 454 |  |
| encode/rmqr-byte | codeglyphx | 21.616 | 21.268 to 22.073 | 3.7 % | 906 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.381 | 1.352 to 1.394 | 3.1 % | 13866 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.610 | 1.554 to 1.623 | 4.3 % | 11932 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.748 | 1.743 to 1.753 | 0.6 % | 11244 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.537 | 1.522 to 1.545 | 1.5 % | 12766 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 29.214 | 29.212 to 29.269 | 0.2 % | 680 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 29.597 | 29.557 to 29.636 | 0.3 % | 670 |  |
| decode-matrix/rmqr-byte | codeglyphx | 37.932 | 37.896 to 38.399 | 1.3 % | 521 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.875 | 40.745 to 41.217 | 1.2 % | 485 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 51.932 | 51.238 to 52.127 | 1.7 % | 382 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 60.507 | 60.426 to 60.723 | 0.5 % | 327 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 44.450 | 44.018 to 45.208 | 2.7 % | 439 |  |
| decode-image/rmqr-byte | zxingcpp-default | 649.321 | 648.679 to 653.932 | 0.8 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 640.647 | 640.101 to 651.653 | 1.8 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-net | 573.160 | 569.281 to 575.999 | 1.2 % | 34 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 668.179 | 665.854 to 674.006 | 1.2 % | 29 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.325 (1.00) | 2.013 (1.52) | 2.606 (1.97) | 1.690 (1.28) | 36.754 (27.74) | 35.937 (27.12) | 49.921 (37.67) | 49.096 (37.05) | 23.716 (17.90) | 23.484 (17.72) | 45.744 (34.52) | 44.137 (33.31) | 51.916 (39.18) | 34.112 (25.74) | 4.165 (3.14) | 76.037 (57.38) | 46.013 (34.72) | 22.532 (17.00) | 141.268 (106.61) | 142.162 (107.29) | 70.203 (52.98) | 67.876 (51.22) | 98.002 (73.96) | 98.795 (74.56) | 16.283 (12.29) | 15.588 (11.76) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.532 (1.00) | 0.564 (1.06) | 0.617 (1.16) | 0.594 (1.12) |  |  | 5.708 (10.73) | 4.809 (9.04) |  |  |  |  | 3.116 (5.86) |  |  | 4.090 (7.69) | 2.561 (4.82) |  |  |  | 5.069 (9.53) | 4.983 (9.37) |  |  |  |  | 37.356 (70.25) | 37.472 (70.47) | 3.006 (5.65) | 3.086 (5.80) |  |  |
| decode-image/qr-numeric | 18.801 (1.00) | 21.915 (1.17) | 25.260 (1.34) | 20.097 (1.07) |  |  | 111.426 (5.93) | 117.143 (6.23) |  |  | 93.294 (4.96) | 116.967 (6.22) | 216.079 (11.49) |  |  | 412.924 (21.96) | 154.127 (8.20) |  |  |  | 190.248 (10.12) | 183.608 (9.77) |  |  | 64.942 (3.45) | 69.788 (3.71) | 3988.608 (212.15) | 2837.449 (150.92) | 668.378 (35.55) | 501.473 (26.67) | 502.227 (26.71) | 858.218 (45.65) |
| encode/qr-alphanumeric | 1.728 (1.00) | 2.686 (1.55) | 3.442 (1.99) | 2.131 (1.23) | 49.970 (28.92) | 46.995 (27.20) | 69.827 (40.41) | 69.842 (40.42) | 33.668 (19.48) | 33.441 (19.35) | 64.815 (37.51) | 63.436 (36.71) | 81.852 (47.37) | 51.113 (29.58) | 5.035 (2.91) | 97.087 (56.19) | 67.056 (38.81) | 32.032 (18.54) | 231.975 (134.25) | 229.998 (133.11) | 137.035 (79.31) | 134.318 (77.73) | 157.608 (91.21) | 160.170 (92.70) | 20.049 (11.60) | 18.929 (10.95) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.660 (1.00) | 0.701 (1.06) | 0.763 (1.16) | 0.756 (1.15) |  |  | 7.808 (11.84) | 6.882 (10.43) |  |  |  |  | 5.383 (8.16) |  |  | 6.118 (9.28) | 4.335 (6.57) |  |  |  | 8.251 (12.51) | 8.093 (12.27) |  |  |  |  | 78.036 (118.33) | 78.166 (118.52) | 5.546 (8.41) | 5.353 (8.12) |  |  |
| decode-image/qr-alphanumeric | 24.309 (1.00) | 28.649 (1.18) | 31.792 (1.31) | 24.925 (1.03) |  |  | 94.035 (3.87) | 103.608 (4.26) |  |  | 71.489 (2.94) | 99.687 (4.10) | 291.649 (12.00) |  |  | 549.793 (22.62) | 204.525 (8.41) |  |  |  | 256.238 (10.54) | 249.312 (10.26) |  |  | 81.835 (3.37) | 87.097 (3.58) | 4925.921 (202.64) | 3534.585 (145.40) | 831.716 (34.21) | 628.520 (25.86) | 614.971 (25.30) | 1119.833 (46.07) |
| encode/qr-url | 2.123 (1.00) | 3.258 (1.53) | 4.162 (1.96) | 2.641 (1.24) | 63.033 (29.69) | 63.058 (29.70) | 98.470 (46.38) | 97.118 (45.75) | 46.718 (22.01) | 46.228 (21.78) | 87.560 (41.25) | 85.597 (40.32) | 175.368 (82.61) | 73.084 (34.43) | 5.423 (2.55) | 170.447 (80.29) | 95.109 (44.80) | 43.633 (20.55) | 334.990 (157.80) | 335.413 (158.00) | 240.996 (113.52) | 239.420 (112.78) | 270.249 (127.30) | 282.819 (133.22) | 24.042 (11.33) | 22.835 (10.76) |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.795 (1.00) | 0.855 (1.07) | 0.940 (1.18) | 0.935 (1.18) |  |  | 10.456 (13.15) | 9.751 (12.26) |  |  |  |  | 10.245 (12.88) |  |  | 11.090 (13.94) | 9.455 (11.89) |  |  |  | 14.141 (17.78) | 14.167 (17.81) |  |  |  |  | 173.203 (217.76) | 173.573 (218.22) | 7.881 (9.91) | 7.700 (9.68) |  |  |
| decode-image/qr-url | 27.747 (1.00) | 32.910 (1.19) | 38.050 (1.37) | 29.780 (1.07) |  |  | 110.143 (3.97) | 122.786 (4.43) |  |  | 85.729 (3.09) | 118.191 (4.26) | 365.199 (13.16) |  |  | 687.716 (24.78) | 248.884 (8.97) |  |  |  | 328.379 (11.83) | 316.415 (11.40) |  |  | 101.873 (3.67) | 107.960 (3.89) | 5439.304 (196.03) | 3983.628 (143.57) | 920.226 (33.16) | 710.482 (25.61) | 693.090 (24.98) | 1410.173 (50.82) |
| encode/qr-unicode | 2.299 (1.00) | 3.783 (1.65) | 4.644 (2.02) | 2.643 (1.15) | 80.447 (34.98) | 76.679 (33.35) | 190.490 (82.84) | 191.331 (83.21) | 67.826 (29.50) | 65.400 (28.44) | rejected | rejected | 276.714 (120.34) | 105.360 (45.82) | 6.520 (2.84) | 255.174 (110.97) | 189.527 (82.42) | 58.462 (25.42) | rejected | rejected | 367.573 (159.85) | 369.701 (160.78) | 501.715 (218.19) | 533.951 (232.21) | 29.348 (12.76) | 27.983 (12.17) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 1.141 (1.00) | 1.188 (1.04) | 1.315 (1.15) | 1.266 (1.11) |  |  | 13.801 (12.09) | 13.315 (11.67) |  |  |  |  | 17.743 (15.55) |  |  | 16.239 (14.23) | 16.436 (14.40) |  |  |  | 22.872 (20.04) | 23.016 (20.17) |  |  |  |  | 320.522 (280.82) | 320.705 (280.98) | 12.847 (11.26) | 12.382 (10.85) |  |  |
| decode-image/qr-unicode | 31.703 (1.00) | 38.110 (1.20) | 42.857 (1.35) | 32.570 (1.03) |  |  | 131.002 (4.13) | 145.806 (4.60) |  |  | 103.762 (3.27) | 140.455 (4.43) | 451.145 (14.23) |  |  | 863.569 (27.24) | 310.062 (9.78) |  |  |  | 408.775 (12.89) | 398.256 (12.56) |  |  | 122.718 (3.87) | 129.684 (4.09) | 5969.077 (188.28) | 4463.695 (140.80) | 981.095 (30.95) | 763.820 (24.09) | 823.868 (25.99) | 1774.270 (55.97) |
| encode/qr-wifi | 2.005 (1.00) | 3.124 (1.56) | 4.003 (2.00) | 2.550 (1.27) | 65.276 (32.55) | 60.380 (30.11) | 98.205 (48.98) | 97.009 (48.38) | 46.121 (23.00) | 45.733 (22.81) | 87.124 (43.45) | 85.399 (42.59) | 172.024 (85.79) | 74.771 (37.29) | 5.530 (2.76) | 183.662 (91.60) | 94.261 (47.01) | 43.630 (21.76) | 336.300 (167.72) | 334.868 (167.00) | 240.924 (120.15) | 239.402 (119.39) | 270.886 (135.10) | 283.995 (141.63) | 23.521 (11.73) | 22.298 (11.12) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.804 (1.00) | 0.882 (1.10) | 0.963 (1.20) | 0.936 (1.16) |  |  | 10.386 (12.91) | 9.716 (12.08) |  |  |  |  | 10.505 (13.06) |  |  | 9.971 (12.40) | 9.529 (11.85) |  |  |  | 14.410 (17.92) | 14.605 (18.16) |  |  |  |  | 172.516 (214.48) | 172.461 (214.41) | 8.656 (10.76) | 8.344 (10.37) |  |  |
| decode-image/qr-wifi | 26.320 (1.00) | 30.923 (1.17) | 36.003 (1.37) | 28.190 (1.07) |  |  | 112.160 (4.26) | 125.242 (4.76) |  |  | 88.400 (3.36) | 120.407 (4.57) | 365.698 (13.89) |  |  | 682.428 (25.93) | 246.376 (9.36) |  |  |  | 324.633 (12.33) | 314.500 (11.95) |  |  | 101.766 (3.87) | 107.941 (4.10) | 5416.132 (205.78) | 3960.841 (150.49) | 904.019 (34.35) | 694.520 (26.39) | 693.920 (26.37) | 1437.214 (54.61) |
| encode/microqr-numeric | 0.252 (1.00) | 0.330 (1.31) | 0.360 (1.43) | 0.301 (1.20) |  |  | 7.730 (30.71) | 7.536 (29.94) | 2.553 (10.14) | 2.535 (10.07) | 7.530 (29.92) | 7.651 (30.40) |  | 5.248 (20.85) |  | 4.054 (16.11) |  | 1.650 (6.56) | 3.723 (14.79) | 3.523 (14.00) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.335 (1.00) | 0.362 (1.08) | 0.394 (1.17) | 0.386 (1.15) |  |  | 2.659 (7.93) | 2.532 (7.55) |  |  |  |  |  |  |  | 2.026 (6.04) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.314 (1.00) | 8.226 (1.12) | 9.561 (1.31) | 7.633 (1.04) |  |  | 127.814 (17.48) | 124.830 (17.07) |  |  | 118.481 (16.20) | 130.458 (17.84) |  |  |  | 149.871 (20.49) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 236.435 (32.33) |  |
| encode/microqr-alphanumeric | 0.326 (1.00) | 0.409 (1.25) | 0.456 (1.40) | 0.374 (1.15) |  |  | 8.914 (27.34) | 8.812 (27.03) | 3.050 (9.36) | 3.041 (9.33) | 8.795 (26.98) | 8.857 (27.17) |  | 7.385 (22.65) |  | 5.852 (17.95) |  | 2.287 (7.02) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.462 (1.00) | 0.512 (1.11) | 0.510 (1.10) | 0.522 (1.13) |  |  | 3.928 (8.50) | 3.741 (8.09) |  |  |  |  |  |  |  | 2.604 (5.63) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 9.608 (1.00) | 10.461 (1.09) | 12.098 (1.26) | 10.195 (1.06) |  |  | 137.940 (14.36) | 135.986 (14.15) |  |  | 126.965 (13.22) | 141.030 (14.68) |  |  |  | 199.083 (20.72) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 289.513 (30.13) |  |
| encode/microqr-byte | 0.325 (1.00) | 0.480 (1.48) | 0.543 (1.67) | 0.376 (1.16) |  |  | 9.495 (29.24) | 9.487 (29.21) | 3.268 (10.06) | 3.255 (10.02) | 9.389 (28.91) | 9.457 (29.12) |  | 9.383 (28.89) |  | 7.639 (23.52) |  | 2.984 (9.19) | 6.176 (19.02) | 6.056 (18.65) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.562 (1.00) | 0.598 (1.06) | 0.640 (1.14) | 0.642 (1.14) |  |  | 4.113 (7.31) | 3.967 (7.05) |  |  |  |  |  |  |  | 3.789 (6.74) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 9.202 (1.00) | 10.350 (1.12) | 11.977 (1.30) | 9.531 (1.04) |  |  | 139.063 (15.11) | 137.149 (14.90) |  |  | 127.483 (13.85) | 141.701 (15.40) |  |  |  | 251.181 (27.30) |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 305.982 (33.25) |  |
| encode/rmqr-numeric | 0.295 (1.00) | 0.318 (1.08) | 0.368 (1.24) | 0.327 (1.11) |  |  | 7.620 (25.81) | 7.708 (26.10) | 2.306 (7.81) | 2.324 (7.87) | 7.585 (25.69) | 7.632 (25.85) |  |  |  | 2.284 (7.74) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.245 (1.00) | 0.301 (1.23) | 0.345 (1.41) | 0.338 (1.38) |  |  | 3.759 (15.32) | 3.421 (13.94) |  |  |  |  |  |  |  | 3.295 (13.43) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.897 (1.00) | 10.672 (1.20) | 12.744 (1.43) | 9.751 (1.10) |  |  | 157.018 (17.65) | 154.380 (17.35) |  |  | 142.308 (16.00) | 160.626 (18.05) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.518 (1.00) | 0.569 (1.10) | 0.617 (1.19) | 0.559 (1.08) |  |  | 14.799 (28.57) | 14.745 (28.47) | 5.860 (11.32) | 5.768 (11.14) | 14.339 (27.69) | 14.552 (28.10) |  |  |  | 5.767 (11.13) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.466 (1.00) | 0.509 (1.09) | 0.604 (1.30) | 0.538 (1.15) |  |  | 8.261 (17.74) | 7.836 (16.83) |  |  |  |  |  |  |  | 9.178 (19.71) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 15.386 (1.00) | 17.737 (1.15) | 21.450 (1.39) | 16.085 (1.05) |  |  | 304.729 (19.81) | 298.757 (19.42) |  |  | 276.363 (17.96) | 310.136 (20.16) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.804 (1.00) | 2.061 (1.14) | 2.123 (1.18) | 1.783 (0.99) |  |  | 43.887 (24.33) | 44.023 (24.41) | 20.404 (11.31) | 19.862 (11.01) | 43.176 (23.94) | 42.988 (23.83) |  |  |  | 21.616 (11.98) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.381 (1.00) | 1.610 (1.17) | 1.748 (1.27) | 1.537 (1.11) |  |  | 29.214 (21.16) | 29.597 (21.44) |  |  |  |  |  |  |  | 37.932 (27.48) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.875 (1.00) | 51.932 (1.27) | 60.507 (1.48) | 44.450 (1.09) |  |  | 649.321 (15.89) | 640.647 (15.67) |  |  | 573.160 (14.02) | 668.179 (16.35) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
