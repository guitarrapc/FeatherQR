3 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-jit-noavx | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-aot-default | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-arm64 | nativeaot default | vector128 vectorByteCount=16 advSimd dp |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| zxingcpp-default | zxing-cpp 3.1.0 | g++ 13.3.0 | default |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zxingcpp-net | ZXingCpp 0.5.2+885baaf0840335153c1a487fa65f9c1388702c81 | .NET 10.0.12 linux-arm64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.2+885baaf0840335153c1a487fa65f9c1388702c81 | .NET 10.0.12 linux-arm64 | jit |  |
| zxing-java | ZXing 3.5.4 | Java 25.0.4.1+1-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| boofcv | BoofCV 1.5.0 | Java 25.0.4.1+1-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 2.826 | 2.813 to 2.826 | 0.4 % | 6986 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.805 | 2.801 to 2.811 | 0.4 % | 7018 |  |
| encode/qr-numeric | featherqr-aot-default | 2.870 | 2.870 to 2.876 | 0.2 % | 6863 |  |
| encode/qr-numeric | fast_qr-default | 30.550 | 30.467 to 30.607 | 0.5 % | 652 |  |
| encode/qr-numeric | zxingcpp-default | 40.683 | 40.328 to 40.687 | 0.9 % | 490 |  |
| encode/qr-numeric | zint-default | 19.944 | 19.860 to 20.008 | 0.7 % | 992 |  |
| encode/qr-numeric | zxingcpp-net | 42.747 | 42.716 to 43.031 | 0.7 % | 463 |  |
| encode/qr-numeric | zxingcpp-net-own | 42.947 | 42.686 to 43.023 | 0.8 % | 462 |  |
| encode/qr-numeric | zxing-java | 37.162 | 36.636 to 38.284 | 4.4 % | 2607 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.458 | 0.454 to 0.460 | 1.3 % | 40221 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.455 | 0.454 to 0.457 | 0.8 % | 40676 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.483 | 0.483 to 0.484 | 0.1 % | 38963 |  |
| decode-matrix/qr-numeric | rqrr-default | 19.585 | 19.580 to 19.588 | 0.0 % | 1018 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.830 | 3.814 to 3.832 | 0.5 % | 5168 |  |
| decode-matrix/qr-numeric | zxing-java | 19.581 | 19.554 to 19.686 | 0.7 % | 5058 |  |
| decode-image/qr-numeric | featherqr-jit | 17.139 | 17.132 to 17.192 | 0.3 % | 1159 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.140 | 17.129 to 17.175 | 0.3 % | 1162 |  |
| decode-image/qr-numeric | featherqr-aot-default | 18.916 | 18.899 to 19.050 | 0.8 % | 1047 |  |
| decode-image/qr-numeric | rqrr-default | 2020.063 | 2018.702 to 2020.234 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 47.948 | 47.934 to 48.129 | 0.4 % | 414 |  |
| decode-image/qr-numeric | zxingcpp-net | 50.129 | 50.097 to 50.207 | 0.2 % | 397 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 50.145 | 50.021 to 50.188 | 0.3 % | 397 |  |
| decode-image/qr-numeric | boofcv | 413.284 | 410.529 to 414.717 | 1.0 % | 236 |  |
| decode-image/qr-numeric | zxing-java | 132.818 | 131.075 to 133.695 | 2.0 % | 759 |  |
| encode/qr-alphanumeric | featherqr-jit | 3.214 | 3.209 to 3.219 | 0.3 % | 6110 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 3.217 | 3.216 to 3.221 | 0.1 % | 6128 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.288 | 3.286 to 3.293 | 0.2 % | 5994 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.896 | 40.800 to 41.086 | 0.7 % | 486 |  |
| encode/qr-alphanumeric | zxingcpp-default | 67.061 | 67.034 to 67.161 | 0.2 % | 296 |  |
| encode/qr-alphanumeric | zint-default | 41.736 | 41.513 to 41.832 | 0.8 % | 477 |  |
| encode/qr-alphanumeric | zxingcpp-net | 70.262 | 70.201 to 70.284 | 0.1 % | 283 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 70.448 | 70.238 to 70.499 | 0.4 % | 282 |  |
| encode/qr-alphanumeric | zxing-java | 77.796 | 77.734 to 77.962 | 0.3 % | 1277 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.580 | 0.579 to 0.580 | 0.2 % | 32219 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.581 | 0.578 to 0.581 | 0.5 % | 32149 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.609 | 0.609 to 0.619 | 1.7 % | 31313 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 39.957 | 39.910 to 39.979 | 0.2 % | 500 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.483 | 5.482 to 5.528 | 0.8 % | 3617 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 28.155 | 28.126 to 28.271 | 0.5 % | 3530 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 21.727 | 21.453 to 21.887 | 2.0 % | 917 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 21.628 | 21.545 to 21.688 | 0.7 % | 912 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.107 | 24.074 to 24.216 | 0.6 % | 823 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2509.198 | 2507.961 to 2510.519 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.601 | 62.588 to 62.674 | 0.1 % | 318 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 64.749 | 64.639 to 65.003 | 0.6 % | 307 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 64.711 | 64.598 to 64.741 | 0.2 % | 308 |  |
| decode-image/qr-alphanumeric | boofcv | 499.529 | 491.615 to 499.775 | 1.6 % | 198 |  |
| decode-image/qr-alphanumeric | zxing-java | 172.726 | 172.411 to 189.128 | 9.7 % | 524 |  |
| encode/qr-url | featherqr-jit | 3.885 | 3.884 to 3.905 | 0.5 % | 5084 |  |
| encode/qr-url | featherqr-jit-noavx | 3.899 | 3.895 to 3.906 | 0.3 % | 5083 |  |
| encode/qr-url | featherqr-aot-default | 3.935 | 3.934 to 3.945 | 0.3 % | 5021 |  |
| encode/qr-url | fast_qr-default | 53.186 | 53.183 to 53.268 | 0.2 % | 375 |  |
| encode/qr-url | zxingcpp-default | 100.774 | 100.495 to 101.139 | 0.6 % | 197 |  |
| encode/qr-url | zint-default | 67.252 | 67.137 to 67.366 | 0.3 % | 296 |  |
| encode/qr-url | zxingcpp-net | 103.739 | 103.609 to 103.840 | 0.2 % | 192 |  |
| encode/qr-url | zxingcpp-net-own | 103.911 | 103.302 to 104.246 | 0.9 % | 191 |  |
| encode/qr-url | zxing-java | 121.820 | 121.020 to 122.709 | 1.4 % | 811 |  |
| decode-matrix/qr-url | featherqr-jit | 0.689 | 0.684 to 0.690 | 0.8 % | 27330 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.685 | 0.684 to 0.688 | 0.7 % | 27420 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.728 | 0.728 to 0.730 | 0.3 % | 26347 |  |
| decode-matrix/qr-url | rqrr-default | 87.609 | 87.583 to 87.732 | 0.2 % | 227 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.927 | 7.924 to 7.928 | 0.0 % | 2513 |  |
| decode-matrix/qr-url | zxing-java | 16.992 | 16.987 to 17.113 | 0.7 % | 5810 |  |
| decode-image/qr-url | featherqr-jit | 25.249 | 25.219 to 25.311 | 0.4 % | 787 |  |
| decode-image/qr-url | featherqr-jit-noavx | 25.188 | 25.175 to 25.299 | 0.5 % | 790 |  |
| decode-image/qr-url | featherqr-aot-default | 27.861 | 27.835 to 28.007 | 0.6 % | 712 |  |
| decode-image/qr-url | rqrr-default | 2848.676 | 2848.190 to 2849.503 | 0.0 % | 7 |  |
| decode-image/qr-url | zxingcpp-default | 74.745 | 74.602 to 74.790 | 0.3 % | 267 |  |
| decode-image/qr-url | zxingcpp-net | 77.308 | 77.171 to 77.463 | 0.4 % | 257 |  |
| decode-image/qr-url | zxingcpp-net-own | 77.376 | 77.119 to 77.832 | 0.9 % | 256 |  |
| decode-image/qr-url | boofcv | 568.006 | 562.257 to 571.370 | 1.6 % | 175 |  |
| decode-image/qr-url | zxing-java | 219.417 | 218.269 to 229.324 | 5.0 % | 440 |  |
| encode/qr-unicode | featherqr-jit | 4.375 | 4.360 to 4.376 | 0.4 % | 4528 |  |
| encode/qr-unicode | featherqr-jit-noavx | 4.386 | 4.386 to 4.393 | 0.2 % | 4509 |  |
| encode/qr-unicode | featherqr-aot-default | 4.546 | 4.530 to 4.549 | 0.4 % | 4359 |  |
| encode/qr-unicode | fast_qr-default | 67.676 | 67.603 to 67.792 | 0.3 % | 294 |  |
| encode/qr-unicode | zxingcpp-default | 143.120 | 143.019 to 143.639 | 0.4 % | 139 |  |
| encode/qr-unicode | zint-default | 99.282 | 98.928 to 99.618 | 0.7 % | 200 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 183.521 | 176.701 to 185.355 | 4.7 % | 536 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.930 | 0.929 to 0.933 | 0.4 % | 20477 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.930 | 0.930 to 0.935 | 0.5 % | 20437 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.982 | 0.982 to 0.984 | 0.2 % | 19698 |  |
| decode-matrix/qr-unicode | rqrr-default | 167.262 | 166.884 to 167.705 | 0.5 % | 119 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.918 | 10.915 to 10.922 | 0.1 % | 1826 |  |
| decode-matrix/qr-unicode | zxing-java | 48.330 | 47.410 to 51.782 | 9.0 % | 1927 |  |
| decode-image/qr-unicode | featherqr-jit | 28.675 | 28.601 to 28.738 | 0.5 % | 692 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 28.694 | 28.626 to 28.734 | 0.4 % | 696 |  |
| decode-image/qr-unicode | featherqr-aot-default | 32.012 | 31.881 to 32.123 | 0.8 % | 621 |  |
| decode-image/qr-unicode | rqrr-default | 3176.042 | 3175.030 to 3177.575 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 90.796 | 90.768 to 92.356 | 1.7 % | 216 |  |
| decode-image/qr-unicode | zxingcpp-net | 93.885 | 93.724 to 94.140 | 0.4 % | 210 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 93.653 | 93.435 to 93.872 | 0.5 % | 212 |  |
| decode-image/qr-unicode | boofcv | 663.538 | 663.417 to 669.473 | 0.9 % | 149 |  |
| decode-image/qr-unicode | zxing-java | 279.300 | 273.085 to 282.343 | 3.3 % | 351 |  |
| encode/qr-wifi | featherqr-jit | 3.891 | 3.888 to 3.893 | 0.1 % | 5098 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.885 | 3.878 to 3.905 | 0.7 % | 5085 |  |
| encode/qr-wifi | featherqr-aot-default | 3.949 | 3.948 to 3.951 | 0.1 % | 5013 |  |
| encode/qr-wifi | fast_qr-default | 53.022 | 52.989 to 53.075 | 0.2 % | 376 |  |
| encode/qr-wifi | zxingcpp-default | 100.917 | 100.825 to 101.068 | 0.2 % | 197 |  |
| encode/qr-wifi | zint-default | 68.545 | 68.516 to 68.788 | 0.4 % | 289 |  |
| encode/qr-wifi | zxingcpp-net | 103.793 | 103.632 to 104.112 | 0.5 % | 191 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.324 | 104.296 to 104.393 | 0.1 % | 191 |  |
| encode/qr-wifi | zxing-java | 120.773 | 119.592 to 122.142 | 2.1 % | 815 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.700 | 0.698 to 0.702 | 0.6 % | 26964 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.700 | 0.699 to 0.701 | 0.3 % | 26796 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.747 | 0.747 to 0.748 | 0.2 % | 25685 |  |
| decode-matrix/qr-wifi | rqrr-default | 87.191 | 87.103 to 87.406 | 0.3 % | 228 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.965 | 7.962 to 7.971 | 0.1 % | 2494 |  |
| decode-matrix/qr-wifi | zxing-java | 30.610 | 30.538 to 30.637 | 0.3 % | 3259 |  |
| decode-image/qr-wifi | featherqr-jit | 24.105 | 24.067 to 24.108 | 0.2 % | 825 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 24.143 | 23.969 to 24.329 | 1.5 % | 828 |  |
| decode-image/qr-wifi | featherqr-aot-default | 26.659 | 26.647 to 26.872 | 0.8 % | 742 |  |
| decode-image/qr-wifi | rqrr-default | 2828.995 | 2828.867 to 2829.772 | 0.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 76.554 | 76.536 to 76.630 | 0.1 % | 260 |  |
| decode-image/qr-wifi | zxingcpp-net | 79.748 | 79.747 to 79.969 | 0.3 % | 249 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 79.500 | 79.386 to 79.844 | 0.6 % | 250 |  |
| decode-image/qr-wifi | boofcv | 571.990 | 560.233 to 574.043 | 2.4 % | 175 |  |
| decode-image/qr-wifi | zxing-java | 222.595 | 219.294 to 226.458 | 3.2 % | 445 |  |
| encode/microqr-numeric | featherqr-jit | 0.290 | 0.288 to 0.291 | 1.0 % | 62655 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.289 | 0.288 to 0.292 | 1.3 % | 62494 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.302 | 0.302 to 0.302 | 0.0 % | 60550 |  |
| encode/microqr-numeric | zxingcpp-default | 5.242 | 5.238 to 5.248 | 0.2 % | 3777 |  |
| encode/microqr-numeric | zint-default | 1.812 | 1.808 to 1.813 | 0.3 % | 10843 |  |
| encode/microqr-numeric | zxingcpp-net | 5.390 | 5.375 to 5.395 | 0.4 % | 3670 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.385 | 5.372 to 5.391 | 0.4 % | 3635 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.284 | 0.284 to 0.285 | 0.5 % | 67509 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.284 | 0.283 to 0.284 | 0.4 % | 67510 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.284 | 0.283 to 0.284 | 0.3 % | 63542 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.894 | 1.894 to 1.899 | 0.3 % | 10341 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.843 | 6.820 to 6.886 | 1.0 % | 2893 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.841 | 6.828 to 6.851 | 0.3 % | 2897 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.694 | 7.672 to 7.696 | 0.3 % | 2585 |  |
| decode-image/microqr-numeric | zxingcpp-default | 24.388 | 24.351 to 24.402 | 0.2 % | 818 |  |
| decode-image/microqr-numeric | zxingcpp-net | 25.931 | 25.911 to 25.964 | 0.2 % | 767 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 26.082 | 26.007 to 26.093 | 0.3 % | 764 |  |
| decode-image/microqr-numeric | boofcv | 180.234 | 177.696 to 180.248 | 1.4 % | 542 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.360 | 0.360 to 0.361 | 0.2 % | 51511 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.359 | 0.358 to 0.361 | 0.8 % | 51005 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.374 | 0.374 to 0.374 | 0.1 % | 49601 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.102 | 6.086 to 6.110 | 0.4 % | 3253 |  |
| encode/microqr-alphanumeric | zint-default | 2.184 | 2.182 to 2.187 | 0.2 % | 9027 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.274 | 6.266 to 6.274 | 0.1 % | 3148 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.291 | 6.285 to 6.298 | 0.2 % | 3146 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.370 | 0.369 to 0.370 | 0.4 % | 52972 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.369 | 0.364 to 0.370 | 1.5 % | 52972 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.376 | 0.376 to 0.377 | 0.2 % | 49004 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.908 | 2.895 to 2.909 | 0.5 % | 6783 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.870 | 8.852 to 8.879 | 0.3 % | 2239 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.856 | 8.844 to 8.865 | 0.2 % | 2243 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.991 | 9.990 to 9.995 | 0.1 % | 1994 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 28.297 | 28.275 to 28.322 | 0.2 % | 705 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 30.068 | 29.990 to 30.183 | 0.6 % | 659 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 30.082 | 30.066 to 30.103 | 0.1 % | 661 |  |
| decode-image/microqr-alphanumeric | boofcv | 228.558 | 226.309 to 228.571 | 1.0 % | 431 |  |
| encode/microqr-byte | featherqr-jit | 0.393 | 0.392 to 0.394 | 0.5 % | 47329 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.392 | 0.392 to 0.397 | 1.3 % | 47034 |  |
| encode/microqr-byte | featherqr-aot-default | 0.406 | 0.406 to 0.407 | 0.1 % | 46009 |  |
| encode/microqr-byte | zxingcpp-default | 6.389 | 6.383 to 6.390 | 0.1 % | 3099 |  |
| encode/microqr-byte | zint-default | 2.356 | 2.351 to 2.357 | 0.2 % | 8382 |  |
| encode/microqr-byte | zxingcpp-net | 6.674 | 6.673 to 6.685 | 0.2 % | 2966 |  |
| encode/microqr-byte | zxingcpp-net-own | 6.684 | 6.662 to 6.704 | 0.6 % | 2950 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.447 | 0.447 to 0.448 | 0.4 % | 43585 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.448 | 0.448 to 0.449 | 0.3 % | 43530 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.455 | 0.455 to 0.456 | 0.1 % | 41179 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.164 | 3.159 to 3.166 | 0.2 % | 6254 |  |
| decode-image/microqr-byte | featherqr-jit | 8.519 | 8.509 to 8.537 | 0.3 % | 2331 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.497 | 8.481 to 8.524 | 0.5 % | 2339 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.657 | 9.640 to 9.703 | 0.6 % | 2058 |  |
| decode-image/microqr-byte | zxingcpp-default | 31.262 | 31.259 to 31.269 | 0.0 % | 638 |  |
| decode-image/microqr-byte | zxingcpp-net | 33.194 | 33.166 to 33.394 | 0.7 % | 596 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 33.138 | 33.083 to 33.189 | 0.3 % | 601 |  |
| decode-image/microqr-byte | boofcv | 238.475 | 234.724 to 239.678 | 2.1 % | 409 |  |
| encode/rmqr-numeric | featherqr-jit | 0.277 | 0.276 to 0.277 | 0.2 % | 66212 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.275 | 0.275 to 0.276 | 0.2 % | 64255 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.281 | 0.277 to 0.281 | 1.5 % | 64370 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.019 | 5.015 to 5.026 | 0.2 % | 3926 |  |
| encode/rmqr-numeric | zint-default | 1.607 | 1.599 to 1.617 | 1.1 % | 12137 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.337 | 5.321 to 5.338 | 0.3 % | 3705 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.342 | 5.332 to 5.346 | 0.3 % | 3700 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.255 | 0.254 to 0.255 | 0.5 % | 68375 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.255 | 0.255 to 0.260 | 2.1 % | 67764 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.281 | 0.281 to 0.281 | 0.2 % | 64313 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.629 | 2.626 to 2.629 | 0.1 % | 7512 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.494 | 8.393 to 8.541 | 1.7 % | 2339 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.490 | 8.366 to 8.548 | 2.1 % | 2313 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.581 | 9.536 to 9.631 | 1.0 % | 2069 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 38.165 | 38.142 to 38.194 | 0.1 % | 522 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 39.946 | 39.908 to 39.997 | 0.2 % | 498 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 39.882 | 39.873 to 39.894 | 0.1 % | 499 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.485 | 0.483 to 0.486 | 0.6 % | 38899 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.484 | 0.483 to 0.487 | 0.7 % | 38688 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.494 | 0.493 to 0.494 | 0.2 % | 38069 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.313 | 10.299 to 10.343 | 0.4 % | 1920 |  |
| encode/rmqr-alphanumeric | zint-default | 3.982 | 3.947 to 3.996 | 1.2 % | 4974 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 10.635 | 10.620 to 10.668 | 0.5 % | 1863 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.610 | 10.574 to 10.610 | 0.3 % | 1873 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.480 | 0.480 to 0.480 | 0.1 % | 38335 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.480 | 0.476 to 0.480 | 1.0 % | 38319 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.512 | 0.511 to 0.512 | 0.1 % | 36835 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.241 | 6.232 to 6.255 | 0.4 % | 3181 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 13.957 | 13.930 to 13.978 | 0.3 % | 1414 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 13.941 | 13.921 to 14.092 | 1.2 % | 1415 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.050 | 16.035 to 16.067 | 0.2 % | 1242 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 70.970 | 70.860 to 70.991 | 0.2 % | 281 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 73.233 | 73.232 to 73.328 | 0.1 % | 271 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 73.267 | 73.187 to 73.410 | 0.3 % | 271 |  |
| encode/rmqr-byte | featherqr-jit | 1.473 | 1.470 to 1.475 | 0.3 % | 13255 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.466 | 1.453 to 1.473 | 1.3 % | 13299 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.472 | 1.470 to 1.478 | 0.6 % | 13312 |  |
| encode/rmqr-byte | zxingcpp-default | 32.714 | 32.663 to 32.780 | 0.4 % | 607 |  |
| encode/rmqr-byte | zint-default | 13.570 | 13.557 to 13.669 | 0.8 % | 1459 |  |
| encode/rmqr-byte | zxingcpp-net | 33.861 | 33.757 to 33.978 | 0.7 % | 583 |  |
| encode/rmqr-byte | zxingcpp-net-own | 33.951 | 33.767 to 34.102 | 1.0 % | 579 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.335 | 1.334 to 1.337 | 0.2 % | 14504 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.334 | 1.326 to 1.338 | 0.9 % | 14480 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.383 | 1.383 to 1.386 | 0.2 % | 14127 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.883 | 23.858 to 23.888 | 0.1 % | 835 |  |
| decode-image/rmqr-byte | featherqr-jit | 38.427 | 38.231 to 39.040 | 2.1 % | 512 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 38.519 | 38.351 to 38.940 | 1.5 % | 518 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 44.532 | 44.501 to 44.999 | 1.1 % | 443 |  |
| decode-image/rmqr-byte | zxingcpp-default | 208.118 | 207.483 to 209.816 | 1.1 % | 95 |  |
| decode-image/rmqr-byte | zxingcpp-net | 216.713 | 213.954 to 217.842 | 1.8 % | 90 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 217.789 | 215.864 to 219.593 | 1.7 % | 90 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 2.826 (1.00) | 2.805 (0.99) | 2.870 (1.02) | 30.550 (10.81) | 40.683 (14.40) | 19.944 (7.06) | 42.747 (15.13) | 42.947 (15.20) | 37.162 (13.15) |  |  |
| decode-matrix/qr-numeric | 0.458 (1.00) | 0.455 (0.99) | 0.483 (1.06) |  | 3.830 (8.36) |  |  |  | 19.581 (42.76) | 19.585 (42.77) |  |
| decode-image/qr-numeric | 17.139 (1.00) | 17.140 (1.00) | 18.916 (1.10) |  | 47.948 (2.80) |  | 50.129 (2.92) | 50.145 (2.93) | 132.818 (7.75) | 2020.063 (117.87) | 413.284 (24.11) |
| encode/qr-alphanumeric | 3.214 (1.00) | 3.217 (1.00) | 3.288 (1.02) | 40.896 (12.72) | 67.061 (20.87) | 41.736 (12.99) | 70.262 (21.86) | 70.448 (21.92) | 77.796 (24.21) |  |  |
| decode-matrix/qr-alphanumeric | 0.580 (1.00) | 0.581 (1.00) | 0.609 (1.05) |  | 5.483 (9.46) |  |  |  | 28.155 (48.55) | 39.957 (68.90) |  |
| decode-image/qr-alphanumeric | 21.727 (1.00) | 21.628 (1.00) | 24.107 (1.11) |  | 62.601 (2.88) |  | 64.749 (2.98) | 64.711 (2.98) | 172.726 (7.95) | 2509.198 (115.49) | 499.529 (22.99) |
| encode/qr-url | 3.885 (1.00) | 3.899 (1.00) | 3.935 (1.01) | 53.186 (13.69) | 100.774 (25.94) | 67.252 (17.31) | 103.739 (26.71) | 103.911 (26.75) | 121.820 (31.36) |  |  |
| decode-matrix/qr-url | 0.689 (1.00) | 0.685 (0.99) | 0.728 (1.06) |  | 7.927 (11.51) |  |  |  | 16.992 (24.67) | 87.609 (127.19) |  |
| decode-image/qr-url | 25.249 (1.00) | 25.188 (1.00) | 27.861 (1.10) |  | 74.745 (2.96) |  | 77.308 (3.06) | 77.376 (3.06) | 219.417 (8.69) | 2848.676 (112.82) | 568.006 (22.50) |
| encode/qr-unicode | 4.375 (1.00) | 4.386 (1.00) | 4.546 (1.04) | 67.676 (15.47) | 143.120 (32.71) | 99.282 (22.69) | rejected | rejected | 183.521 (41.94) |  |  |
| decode-matrix/qr-unicode | 0.930 (1.00) | 0.930 (1.00) | 0.982 (1.06) |  | 10.918 (11.75) |  |  |  | 48.330 (51.99) | 167.262 (179.93) |  |
| decode-image/qr-unicode | 28.675 (1.00) | 28.694 (1.00) | 32.012 (1.12) |  | 90.796 (3.17) |  | 93.885 (3.27) | 93.653 (3.27) | 279.300 (9.74) | 3176.042 (110.76) | 663.538 (23.14) |
| encode/qr-wifi | 3.891 (1.00) | 3.885 (1.00) | 3.949 (1.01) | 53.022 (13.63) | 100.917 (25.94) | 68.545 (17.62) | 103.793 (26.67) | 104.324 (26.81) | 120.773 (31.04) |  |  |
| decode-matrix/qr-wifi | 0.700 (1.00) | 0.700 (1.00) | 0.747 (1.07) |  | 7.965 (11.39) |  |  |  | 30.610 (43.75) | 87.191 (124.63) |  |
| decode-image/qr-wifi | 24.105 (1.00) | 24.143 (1.00) | 26.659 (1.11) |  | 76.554 (3.18) |  | 79.748 (3.31) | 79.500 (3.30) | 222.595 (9.23) | 2828.995 (117.36) | 571.990 (23.73) |
| encode/microqr-numeric | 0.290 (1.00) | 0.289 (1.00) | 0.302 (1.04) |  | 5.242 (18.05) | 1.812 (6.24) | 5.390 (18.56) | 5.385 (18.54) |  |  |  |
| decode-matrix/microqr-numeric | 0.284 (1.00) | 0.284 (1.00) | 0.284 (1.00) |  | 1.894 (6.66) |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.843 (1.00) | 6.841 (1.00) | 7.694 (1.12) |  | 24.388 (3.56) |  | 25.931 (3.79) | 26.082 (3.81) |  |  | 180.234 (26.34) |
| encode/microqr-alphanumeric | 0.360 (1.00) | 0.359 (1.00) | 0.374 (1.04) |  | 6.102 (16.94) | 2.184 (6.06) | 6.274 (17.42) | 6.291 (17.47) |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.370 (1.00) | 0.369 (1.00) | 0.376 (1.02) |  | 2.908 (7.86) |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.870 (1.00) | 8.856 (1.00) | 9.991 (1.13) |  | 28.297 (3.19) |  | 30.068 (3.39) | 30.082 (3.39) |  |  | 228.558 (25.77) |
| encode/microqr-byte | 0.393 (1.00) | 0.392 (1.00) | 0.406 (1.03) |  | 6.389 (16.26) | 2.356 (5.99) | 6.674 (16.98) | 6.684 (17.01) |  |  |  |
| decode-matrix/microqr-byte | 0.447 (1.00) | 0.448 (1.00) | 0.455 (1.02) |  | 3.164 (7.07) |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.519 (1.00) | 8.497 (1.00) | 9.657 (1.13) |  | 31.262 (3.67) |  | 33.194 (3.90) | 33.138 (3.89) |  |  | 238.475 (27.99) |
| encode/rmqr-numeric | 0.277 (1.00) | 0.275 (1.00) | 0.281 (1.02) |  | 5.019 (18.14) | 1.607 (5.81) | 5.337 (19.29) | 5.342 (19.31) |  |  |  |
| decode-matrix/rmqr-numeric | 0.255 (1.00) | 0.255 (1.00) | 0.281 (1.10) |  | 2.629 (10.32) |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.494 (1.00) | 8.490 (1.00) | 9.581 (1.13) |  | 38.165 (4.49) |  | 39.946 (4.70) | 39.882 (4.70) |  |  |  |
| encode/rmqr-alphanumeric | 0.485 (1.00) | 0.484 (1.00) | 0.494 (1.02) |  | 10.313 (21.27) | 3.982 (8.21) | 10.635 (21.94) | 10.610 (21.88) |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.480 (1.00) | 0.480 (1.00) | 0.512 (1.07) |  | 6.241 (13.00) |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 13.957 (1.00) | 13.941 (1.00) | 16.050 (1.15) |  | 70.970 (5.08) |  | 73.233 (5.25) | 73.267 (5.25) |  |  |  |
| encode/rmqr-byte | 1.473 (1.00) | 1.466 (1.00) | 1.472 (1.00) |  | 32.714 (22.21) | 13.570 (9.21) | 33.861 (22.99) | 33.951 (23.05) |  |  |  |
| decode-matrix/rmqr-byte | 1.335 (1.00) | 1.334 (1.00) | 1.383 (1.04) |  | 23.883 (17.89) |  |  |  |  |  |  |
| decode-image/rmqr-byte | 38.427 (1.00) | 38.519 (1.00) | 44.532 (1.16) |  | 208.118 (5.42) |  | 216.713 (5.64) | 217.789 (5.67) |  |  |  |
