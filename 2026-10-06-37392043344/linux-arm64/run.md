5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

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
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.14.1 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| gozxing-default | gozxing 0.1.1 | go1.27.1 | default |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.1 | default |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| boofcv | BoofCV 1.5.0 | Java 25.0.4.1+1-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 2.789 | 2.779 to 2.805 | 0.9 % | 7039 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.789 | 2.782 to 2.816 | 1.2 % | 7004 |  |
| encode/qr-numeric | featherqr-aot-default | 2.873 | 2.869 to 2.879 | 0.4 % | 6849 |  |
| encode/qr-numeric | fast_qr-default | 30.593 | 30.528 to 30.617 | 0.3 % | 652 |  |
| encode/qr-numeric | zxingcpp-default | 40.226 | 39.829 to 40.401 | 1.4 % | 493 |  |
| encode/qr-numeric | zint-default | 18.969 | 18.689 to 19.093 | 2.1 % | 1041 |  |
| encode/qr-numeric | zxingcpp-net | 42.921 | 42.686 to 43.014 | 0.8 % | 463 |  |
| encode/qr-numeric | zxingcpp-net-own | 42.979 | 42.728 to 43.337 | 1.4 % | 460 |  |
| encode/qr-numeric | zxing-java | 37.138 | 36.258 to 39.498 | 8.7 % | 2502 |  |
| encode/qr-numeric | libqrencode | 17.470 | 17.397 to 17.480 | 0.5 % | 1138 |  |
| encode/qr-numeric | qrcode-default | 151.308 | 150.722 to 151.427 | 0.5 % | 131 |  |
| encode/qr-numeric | gozxing-default | 72.853 | 72.617 to 74.161 | 2.1 % | 269 |  |
| encode/qr-numeric | go-qrcode-default | 90.925 | 90.110 to 95.531 | 6.0 % | 210 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.452 | 0.451 to 0.458 | 1.5 % | 39933 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.453 | 0.450 to 0.464 | 3.0 % | 39598 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.485 | 0.484 to 0.485 | 0.3 % | 38755 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.423 | 22.398 to 22.439 | 0.2 % | 889 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.772 | 3.767 to 3.776 | 0.2 % | 5262 |  |
| decode-matrix/qr-numeric | zxing-java | 2.166 | 2.160 to 2.183 | 1.0 % | 45109 |  |
| decode-matrix/qr-numeric | quirc-default | 1.651 | 1.645 to 1.658 | 0.8 % | 11859 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.902 | 3.770 to 3.946 | 4.5 % | 5028 |  |
| decode-image/qr-numeric | featherqr-jit | 17.160 | 17.021 to 17.203 | 1.1 % | 1156 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.212 | 17.155 to 17.228 | 0.4 % | 1152 |  |
| decode-image/qr-numeric | featherqr-aot-default | 18.967 | 18.862 to 18.992 | 0.7 % | 1049 |  |
| decode-image/qr-numeric | rqrr-default | 2020.147 | 2019.431 to 2020.192 | 0.0 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 47.853 | 47.847 to 47.896 | 0.1 % | 416 |  |
| decode-image/qr-numeric | zxingcpp-net | 50.172 | 50.114 to 50.274 | 0.3 % | 396 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 50.160 | 50.131 to 50.362 | 0.5 % | 395 |  |
| decode-image/qr-numeric | boofcv | 419.175 | 413.553 to 426.508 | 3.1 % | 231 |  |
| decode-image/qr-numeric | zxing-java | 132.110 | 130.077 to 137.178 | 5.4 % | 738 |  |
| decode-image/qr-numeric | quirc-default | 475.507 | 475.429 to 475.582 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 699.031 | 697.741 to 702.934 | 0.7 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 167.149 | 166.757 to 167.207 | 0.3 % | 119 |  |
| encode/qr-alphanumeric | featherqr-jit | 3.207 | 3.199 to 3.213 | 0.4 % | 6138 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 3.204 | 3.203 to 3.209 | 0.2 % | 6146 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.289 | 3.287 to 3.295 | 0.2 % | 5991 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.980 | 40.825 to 41.044 | 0.5 % | 486 |  |
| encode/qr-alphanumeric | zxingcpp-default | 69.101 | 68.969 to 69.304 | 0.5 % | 287 |  |
| encode/qr-alphanumeric | zint-default | 40.165 | 39.833 to 40.306 | 1.2 % | 492 |  |
| encode/qr-alphanumeric | zxingcpp-net | 70.292 | 70.195 to 70.800 | 0.9 % | 281 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 70.360 | 70.230 to 70.589 | 0.5 % | 282 |  |
| encode/qr-alphanumeric | zxing-java | 77.876 | 77.336 to 78.578 | 1.6 % | 1272 |  |
| encode/qr-alphanumeric | libqrencode | 25.769 | 25.671 to 25.876 | 0.8 % | 769 |  |
| encode/qr-alphanumeric | qrcode-default | 234.321 | 234.203 to 234.732 | 0.2 % | 85 |  |
| encode/qr-alphanumeric | gozxing-default | 136.148 | 134.529 to 139.000 | 3.3 % | 144 |  |
| encode/qr-alphanumeric | go-qrcode-default | 161.188 | 159.471 to 172.818 | 8.3 % | 117 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.579 | 0.574 to 0.582 | 1.4 % | 32264 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.581 | 0.577 to 0.582 | 0.8 % | 32105 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.610 | 0.609 to 0.611 | 0.4 % | 31218 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 46.948 | 46.944 to 46.982 | 0.1 % | 425 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.459 | 5.456 to 5.474 | 0.3 % | 3636 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.044 | 4.021 to 4.097 | 1.9 % | 24215 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.680 | 3.662 to 3.690 | 0.8 % | 5381 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.129 | 6.112 to 6.168 | 0.9 % | 3212 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 21.782 | 21.681 to 21.884 | 0.9 % | 911 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 21.727 | 21.584 to 21.791 | 1.0 % | 908 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.210 | 24.162 to 24.338 | 0.7 % | 820 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2509.570 | 2508.445 to 2511.502 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.402 | 62.327 to 62.499 | 0.3 % | 319 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 64.894 | 64.803 to 64.973 | 0.3 % | 307 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 64.603 | 64.523 to 64.939 | 0.6 % | 307 |  |
| decode-image/qr-alphanumeric | boofcv | 501.287 | 497.282 to 502.675 | 1.1 % | 190 |  |
| decode-image/qr-alphanumeric | zxing-java | 176.924 | 175.508 to 185.690 | 5.8 % | 545 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.209 | 590.168 to 590.277 | 0.0 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 917.480 | 916.666 to 921.025 | 0.5 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 221.288 | 220.722 to 221.659 | 0.4 % | 90 |  |
| encode/qr-url | featherqr-jit | 3.895 | 3.881 to 3.906 | 0.6 % | 5071 |  |
| encode/qr-url | featherqr-jit-noavx | 3.891 | 3.881 to 3.894 | 0.3 % | 5085 |  |
| encode/qr-url | featherqr-aot-default | 3.938 | 3.931 to 3.943 | 0.3 % | 5023 |  |
| encode/qr-url | fast_qr-default | 53.463 | 53.400 to 53.633 | 0.4 % | 372 |  |
| encode/qr-url | zxingcpp-default | 102.683 | 102.506 to 103.131 | 0.6 % | 193 |  |
| encode/qr-url | zint-default | 65.857 | 65.408 to 66.003 | 0.9 % | 303 |  |
| encode/qr-url | zxingcpp-net | 103.865 | 103.420 to 104.078 | 0.6 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 103.514 | 103.231 to 103.961 | 0.7 % | 191 |  |
| encode/qr-url | zxing-java | 122.573 | 121.843 to 123.536 | 1.4 % | 805 |  |
| encode/qr-url | libqrencode | 38.608 | 38.259 to 38.654 | 1.0 % | 514 |  |
| encode/qr-url | qrcode-default | 331.757 | 331.052 to 332.064 | 0.3 % | 60 |  |
| encode/qr-url | gozxing-default | 220.363 | 217.743 to 222.014 | 1.9 % | 90 |  |
| encode/qr-url | go-qrcode-default | 297.564 | 277.337 to 309.558 | 10.8 % | 66 |  |
| decode-matrix/qr-url | featherqr-jit | 0.693 | 0.687 to 0.694 | 1.0 % | 27201 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.689 | 0.686 to 0.692 | 0.8 % | 27231 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.731 | 0.729 to 0.732 | 0.4 % | 26252 |  |
| decode-matrix/qr-url | rqrr-default | 103.377 | 103.364 to 103.418 | 0.1 % | 193 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.884 | 7.869 to 7.923 | 0.7 % | 2523 |  |
| decode-matrix/qr-url | zxing-java | 8.175 | 8.134 to 8.190 | 0.7 % | 11948 |  |
| decode-matrix/qr-url | quirc-default | 6.107 | 6.098 to 6.140 | 0.7 % | 3237 |  |
| decode-matrix/qr-url | gozxing-default | 10.498 | 10.476 to 10.621 | 1.4 % | 1877 |  |
| decode-image/qr-url | featherqr-jit | 25.151 | 25.037 to 25.255 | 0.9 % | 792 |  |
| decode-image/qr-url | featherqr-jit-noavx | 25.171 | 25.006 to 25.365 | 1.4 % | 788 |  |
| decode-image/qr-url | featherqr-aot-default | 27.982 | 27.852 to 28.070 | 0.8 % | 711 |  |
| decode-image/qr-url | rqrr-default | 2855.548 | 2854.730 to 2856.146 | 0.0 % | 7 |  |
| decode-image/qr-url | zxingcpp-default | 74.404 | 74.281 to 75.614 | 1.8 % | 264 |  |
| decode-image/qr-url | zxingcpp-net | 77.384 | 77.355 to 77.512 | 0.2 % | 255 |  |
| decode-image/qr-url | zxingcpp-net-own | 77.685 | 77.571 to 77.754 | 0.2 % | 256 |  |
| decode-image/qr-url | boofcv | 578.114 | 573.599 to 583.694 | 1.7 % | 172 |  |
| decode-image/qr-url | zxing-java | 220.058 | 219.280 to 223.867 | 2.1 % | 451 |  |
| decode-image/qr-url | quirc-default | 662.332 | 662.178 to 663.964 | 0.3 % | 30 |  |
| decode-image/qr-url | zbar | 1157.692 | 1155.023 to 1163.549 | 0.7 % | 17 |  |
| decode-image/qr-url | gozxing-default | 280.203 | 279.799 to 280.527 | 0.3 % | 71 |  |
| encode/qr-unicode | featherqr-jit | 4.393 | 4.377 to 4.406 | 0.6 % | 4488 |  |
| encode/qr-unicode | featherqr-jit-noavx | 4.385 | 4.375 to 4.395 | 0.4 % | 4512 |  |
| encode/qr-unicode | featherqr-aot-default | 4.541 | 4.538 to 4.549 | 0.3 % | 4352 |  |
| encode/qr-unicode | fast_qr-default | 67.915 | 67.802 to 68.133 | 0.5 % | 293 |  |
| encode/qr-unicode | zxingcpp-default | 145.091 | 144.850 to 145.419 | 0.4 % | 137 |  |
| encode/qr-unicode | zint-default | 97.530 | 97.025 to 98.147 | 1.2 % | 203 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 179.704 | 177.740 to 186.573 | 4.9 % | 534 |  |
| encode/qr-unicode | libqrencode | 56.131 | 55.979 to 56.351 | 0.7 % | 352 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 322.859 | 321.311 to 323.963 | 0.8 % | 61 |  |
| encode/qr-unicode | go-qrcode-default | 521.558 | 469.347 to 528.783 | 11.4 % | 38 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.931 | 0.929 to 0.936 | 0.8 % | 20419 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.933 | 0.927 to 0.938 | 1.1 % | 20472 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.983 | 0.982 to 0.983 | 0.1 % | 19672 |  |
| decode-matrix/qr-unicode | rqrr-default | 190.746 | 190.665 to 190.791 | 0.1 % | 104 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.925 | 10.923 to 10.931 | 0.1 % | 1823 |  |
| decode-matrix/qr-unicode | zxing-java | 14.371 | 14.297 to 14.446 | 1.0 % | 6812 |  |
| decode-matrix/qr-unicode | quirc-default | 9.128 | 9.112 to 9.185 | 0.8 % | 2173 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.830 | 16.789 to 17.022 | 1.4 % | 1176 |  |
| decode-image/qr-unicode | featherqr-jit | 28.716 | 28.595 to 29.009 | 1.4 % | 689 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 28.648 | 28.569 to 28.832 | 0.9 % | 692 |  |
| decode-image/qr-unicode | featherqr-aot-default | 32.050 | 31.971 to 32.136 | 0.5 % | 621 |  |
| decode-image/qr-unicode | rqrr-default | 3187.754 | 3186.389 to 3190.785 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 90.615 | 90.581 to 91.370 | 0.9 % | 218 |  |
| decode-image/qr-unicode | zxingcpp-net | 94.208 | 93.729 to 94.582 | 0.9 % | 209 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 94.198 | 93.965 to 94.317 | 0.4 % | 211 |  |
| decode-image/qr-unicode | boofcv | 677.115 | 671.246 to 688.744 | 2.6 % | 144 |  |
| decode-image/qr-unicode | zxing-java | 274.879 | 268.597 to 279.279 | 3.9 % | 352 |  |
| decode-image/qr-unicode | quirc-default | 714.493 | 714.080 to 714.876 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1449.701 | 1443.066 to 1456.034 | 0.9 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 348.205 | 346.874 to 348.337 | 0.4 % | 57 |  |
| encode/qr-wifi | featherqr-jit | 3.891 | 3.881 to 3.910 | 0.8 % | 5077 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.889 | 3.885 to 3.907 | 0.6 % | 5077 |  |
| encode/qr-wifi | featherqr-aot-default | 3.954 | 3.951 to 3.960 | 0.2 % | 4998 |  |
| encode/qr-wifi | fast_qr-default | 53.277 | 53.247 to 53.340 | 0.2 % | 374 |  |
| encode/qr-wifi | zxingcpp-default | 102.919 | 102.798 to 103.472 | 0.7 % | 193 |  |
| encode/qr-wifi | zint-default | 66.786 | 66.485 to 66.947 | 0.7 % | 298 |  |
| encode/qr-wifi | zxingcpp-net | 104.048 | 103.777 to 104.433 | 0.6 % | 191 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.298 | 103.852 to 104.497 | 0.6 % | 190 |  |
| encode/qr-wifi | zxing-java | 121.415 | 121.230 to 122.212 | 0.8 % | 813 |  |
| encode/qr-wifi | libqrencode | 38.106 | 38.004 to 38.719 | 1.9 % | 517 |  |
| encode/qr-wifi | qrcode-default | 331.161 | 331.002 to 331.716 | 0.2 % | 60 |  |
| encode/qr-wifi | gozxing-default | 221.322 | 217.176 to 223.315 | 2.8 % | 90 |  |
| encode/qr-wifi | go-qrcode-default | 302.370 | 282.242 to 312.060 | 9.9 % | 65 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.700 | 0.697 to 0.716 | 2.7 % | 26119 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.700 | 0.696 to 0.702 | 0.8 % | 26734 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.748 | 0.747 to 0.748 | 0.1 % | 25669 |  |
| decode-matrix/qr-wifi | rqrr-default | 103.030 | 102.957 to 103.106 | 0.1 % | 193 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.961 | 7.955 to 7.966 | 0.1 % | 2501 |  |
| decode-matrix/qr-wifi | zxing-java | 8.348 | 8.338 to 8.359 | 0.3 % | 11733 |  |
| decode-matrix/qr-wifi | quirc-default | 6.065 | 6.055 to 6.070 | 0.2 % | 3273 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.588 | 10.574 to 10.698 | 1.2 % | 1864 |  |
| decode-image/qr-wifi | featherqr-jit | 24.316 | 24.214 to 24.438 | 0.9 % | 825 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 24.235 | 24.149 to 24.369 | 0.9 % | 819 |  |
| decode-image/qr-wifi | featherqr-aot-default | 26.685 | 26.628 to 26.779 | 0.6 % | 745 |  |
| decode-image/qr-wifi | rqrr-default | 2835.561 | 2834.808 to 2835.751 | 0.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 76.503 | 76.415 to 77.989 | 2.1 % | 256 |  |
| decode-image/qr-wifi | zxingcpp-net | 79.684 | 79.496 to 79.910 | 0.5 % | 249 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 79.966 | 79.591 to 80.244 | 0.8 % | 247 |  |
| decode-image/qr-wifi | boofcv | 582.204 | 576.743 to 585.770 | 1.6 % | 172 |  |
| decode-image/qr-wifi | zxing-java | 222.892 | 219.446 to 227.755 | 3.7 % | 444 |  |
| decode-image/qr-wifi | quirc-default | 652.606 | 652.461 to 654.062 | 0.2 % | 30 |  |
| decode-image/qr-wifi | zbar | 1172.765 | 1169.712 to 1185.424 | 1.3 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 277.871 | 277.296 to 277.906 | 0.2 % | 71 |  |
| encode/microqr-numeric | featherqr-jit | 0.289 | 0.288 to 0.290 | 0.8 % | 62358 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.290 | 0.289 to 0.291 | 0.6 % | 62423 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.303 | 0.302 to 0.303 | 0.2 % | 60061 |  |
| encode/microqr-numeric | zxingcpp-default | 5.192 | 5.178 to 5.208 | 0.6 % | 3798 |  |
| encode/microqr-numeric | zint-default | 1.797 | 1.794 to 1.803 | 0.5 % | 10907 |  |
| encode/microqr-numeric | zxingcpp-net | 5.393 | 5.373 to 5.420 | 0.9 % | 3644 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.401 | 5.398 to 5.402 | 0.1 % | 3653 |  |
| encode/microqr-numeric | libqrencode | 1.334 | 1.333 to 1.335 | 0.2 % | 14677 |  |
| encode/microqr-numeric | qrcode-default | 3.161 | 3.157 to 3.171 | 0.4 % | 6227 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.284 | 0.283 to 0.285 | 0.7 % | 66938 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.284 | 0.283 to 0.285 | 0.7 % | 66409 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.285 | 0.284 to 0.288 | 1.5 % | 62912 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.856 | 1.855 to 1.859 | 0.2 % | 10596 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.878 | 6.841 to 6.947 | 1.5 % | 2872 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.880 | 6.863 to 6.899 | 0.5 % | 2887 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.676 | 7.662 to 7.707 | 0.6 % | 2583 |  |
| decode-image/microqr-numeric | zxingcpp-default | 24.415 | 24.406 to 24.478 | 0.3 % | 815 |  |
| decode-image/microqr-numeric | zxingcpp-net | 26.116 | 25.948 to 26.349 | 1.5 % | 755 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 25.991 | 25.921 to 26.269 | 1.3 % | 760 |  |
| decode-image/microqr-numeric | boofcv | 182.929 | 179.749 to 184.123 | 2.4 % | 525 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.362 | 0.361 to 0.362 | 0.3 % | 50944 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.362 | 0.361 to 0.362 | 0.3 % | 51053 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.374 | 0.374 to 0.375 | 0.3 % | 49478 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.071 | 6.058 to 6.088 | 0.5 % | 3255 |  |
| encode/microqr-alphanumeric | zint-default | 2.212 | 2.208 to 2.224 | 0.7 % | 8869 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.280 | 6.265 to 6.302 | 0.6 % | 3138 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.285 | 6.265 to 6.299 | 0.5 % | 3137 |  |
| encode/microqr-alphanumeric | libqrencode | 1.810 | 1.810 to 1.811 | 0.1 % | 10872 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.369 | 0.369 to 0.372 | 0.9 % | 52992 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.369 | 0.366 to 0.371 | 1.3 % | 52933 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.377 | 0.377 to 0.378 | 0.1 % | 48968 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.861 | 2.858 to 2.862 | 0.1 % | 6897 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.879 | 8.849 to 8.955 | 1.2 % | 2218 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.926 | 8.887 to 8.971 | 0.9 % | 2220 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.974 | 9.951 to 10.029 | 0.8 % | 1988 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 28.297 | 28.242 to 28.323 | 0.3 % | 704 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 30.191 | 29.953 to 30.379 | 1.4 % | 657 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 30.030 | 29.928 to 30.159 | 0.8 % | 659 |  |
| decode-image/microqr-alphanumeric | boofcv | 235.432 | 231.786 to 240.115 | 3.5 % | 407 |  |
| encode/microqr-byte | featherqr-jit | 0.394 | 0.393 to 0.395 | 0.5 % | 47036 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.394 | 0.393 to 0.399 | 1.6 % | 46837 |  |
| encode/microqr-byte | featherqr-aot-default | 0.407 | 0.407 to 0.412 | 1.2 % | 45434 |  |
| encode/microqr-byte | zxingcpp-default | 6.404 | 6.386 to 6.423 | 0.6 % | 3088 |  |
| encode/microqr-byte | zint-default | 2.349 | 2.343 to 2.354 | 0.5 % | 8387 |  |
| encode/microqr-byte | zxingcpp-net | 6.695 | 6.675 to 6.718 | 0.6 % | 2949 |  |
| encode/microqr-byte | zxingcpp-net-own | 6.689 | 6.660 to 6.692 | 0.5 % | 2953 |  |
| encode/microqr-byte | libqrencode | 2.394 | 2.393 to 2.396 | 0.1 % | 8244 |  |
| encode/microqr-byte | qrcode-default | 5.165 | 5.158 to 5.166 | 0.2 % | 3832 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.447 | 0.447 to 0.449 | 0.5 % | 43445 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.447 | 0.446 to 0.449 | 0.6 % | 43353 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.456 | 0.456 to 0.457 | 0.1 % | 40952 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.116 | 3.111 to 3.129 | 0.6 % | 6335 |  |
| decode-image/microqr-byte | featherqr-jit | 8.518 | 8.486 to 8.572 | 1.0 % | 2326 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.496 | 8.449 to 8.520 | 0.8 % | 2338 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.593 | 9.558 to 9.642 | 0.9 % | 2069 |  |
| decode-image/microqr-byte | zxingcpp-default | 31.225 | 31.169 to 31.285 | 0.4 % | 638 |  |
| decode-image/microqr-byte | zxingcpp-net | 33.121 | 32.987 to 33.222 | 0.7 % | 598 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 33.202 | 32.955 to 33.243 | 0.9 % | 599 |  |
| decode-image/microqr-byte | boofcv | 240.294 | 235.724 to 247.784 | 5.0 % | 406 |  |
| encode/rmqr-numeric | featherqr-jit | 0.276 | 0.275 to 0.277 | 0.9 % | 65635 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.276 | 0.275 to 0.277 | 0.8 % | 65604 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.282 | 0.277 to 0.282 | 1.9 % | 64190 |  |
| encode/rmqr-numeric | zxingcpp-default | 4.980 | 4.967 to 4.987 | 0.4 % | 3956 |  |
| encode/rmqr-numeric | zint-default | 1.578 | 1.571 to 1.592 | 1.3 % | 12316 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.344 | 5.329 to 5.367 | 0.7 % | 3684 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.332 | 5.317 to 5.358 | 0.8 % | 3679 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.255 | 0.254 to 0.256 | 0.9 % | 67718 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.255 | 0.254 to 0.255 | 0.3 % | 68088 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.282 | 0.282 to 0.282 | 0.2 % | 64079 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.546 | 2.542 to 2.550 | 0.3 % | 7753 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.539 | 8.425 to 8.554 | 1.5 % | 2318 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.550 | 8.414 to 8.609 | 2.3 % | 2307 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.606 | 9.573 to 9.622 | 0.5 % | 2071 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 38.179 | 38.106 to 38.209 | 0.3 % | 522 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 39.799 | 39.779 to 39.848 | 0.2 % | 500 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 39.825 | 39.772 to 39.908 | 0.3 % | 499 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.487 | 0.484 to 0.488 | 0.8 % | 38699 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.486 | 0.485 to 0.487 | 0.3 % | 38462 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.495 | 0.492 to 0.496 | 0.9 % | 37938 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.349 | 10.330 to 10.371 | 0.4 % | 1917 |  |
| encode/rmqr-alphanumeric | zint-default | 3.897 | 3.889 to 3.929 | 1.0 % | 5044 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 10.669 | 10.656 to 10.688 | 0.3 % | 1858 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.664 | 10.618 to 10.689 | 0.7 % | 1856 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.482 | 0.481 to 0.482 | 0.3 % | 38065 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.480 | 0.476 to 0.481 | 0.9 % | 38152 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.514 | 0.513 to 0.514 | 0.1 % | 36720 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.123 | 6.113 to 6.136 | 0.4 % | 3244 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 13.972 | 13.952 to 14.075 | 0.9 % | 1424 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 13.945 | 13.912 to 13.963 | 0.4 % | 1414 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.134 | 16.074 to 16.245 | 1.1 % | 1226 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 70.786 | 70.706 to 70.881 | 0.2 % | 282 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 73.291 | 73.082 to 73.347 | 0.4 % | 271 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 73.378 | 73.257 to 73.523 | 0.4 % | 271 |  |
| encode/rmqr-byte | featherqr-jit | 1.448 | 1.442 to 1.454 | 0.8 % | 13404 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.449 | 1.443 to 1.452 | 0.6 % | 13426 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.470 | 1.469 to 1.473 | 0.3 % | 13329 |  |
| encode/rmqr-byte | zxingcpp-default | 33.103 | 33.041 to 33.174 | 0.4 % | 599 |  |
| encode/rmqr-byte | zint-default | 13.793 | 13.519 to 13.801 | 2.0 % | 1446 |  |
| encode/rmqr-byte | zxingcpp-net | 33.994 | 33.724 to 34.029 | 0.9 % | 580 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.032 | 33.855 to 34.128 | 0.8 % | 581 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.340 | 1.336 to 1.341 | 0.4 % | 14402 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.338 | 1.336 to 1.339 | 0.2 % | 14433 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.386 | 1.385 to 1.390 | 0.4 % | 14078 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.795 | 23.779 to 23.847 | 0.3 % | 838 |  |
| decode-image/rmqr-byte | featherqr-jit | 38.463 | 38.391 to 38.495 | 0.3 % | 510 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 38.302 | 38.274 to 38.540 | 0.7 % | 511 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 44.574 | 44.521 to 44.932 | 0.9 % | 444 |  |
| decode-image/rmqr-byte | zxingcpp-default | 209.064 | 207.619 to 209.900 | 1.1 % | 95 |  |
| decode-image/rmqr-byte | zxingcpp-net | 216.180 | 215.018 to 220.445 | 2.5 % | 90 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 218.233 | 215.937 to 219.478 | 1.6 % | 90 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | rqrr-default | quirc-default | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 2.789 (1.00) | 2.789 (1.00) | 2.873 (1.03) | 30.593 (10.97) | 40.226 (14.42) | 18.969 (6.80) | 42.921 (15.39) | 42.979 (15.41) | 37.138 (13.31) | 17.470 (6.26) | 151.308 (54.25) | 72.853 (26.12) | 90.925 (32.60) |  |  |  |  |
| decode-matrix/qr-numeric | 0.452 (1.00) | 0.453 (1.00) | 0.485 (1.07) |  | 3.772 (8.34) |  |  |  | 2.166 (4.79) |  |  | 3.902 (8.62) |  | 22.423 (49.56) | 1.651 (3.65) |  |  |
| decode-image/qr-numeric | 17.160 (1.00) | 17.212 (1.00) | 18.967 (1.11) |  | 47.853 (2.79) |  | 50.172 (2.92) | 50.160 (2.92) | 132.110 (7.70) |  |  | 167.149 (9.74) |  | 2020.147 (117.73) | 475.507 (27.71) | 419.175 (24.43) | 699.031 (40.74) |
| encode/qr-alphanumeric | 3.207 (1.00) | 3.204 (1.00) | 3.289 (1.03) | 40.980 (12.78) | 69.101 (21.54) | 40.165 (12.52) | 70.292 (21.92) | 70.360 (21.94) | 77.876 (24.28) | 25.769 (8.03) | 234.321 (73.06) | 136.148 (42.45) | 161.188 (50.25) |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.579 (1.00) | 0.581 (1.00) | 0.610 (1.05) |  | 5.459 (9.44) |  |  |  | 4.044 (6.99) |  |  | 6.129 (10.59) |  | 46.948 (81.15) | 3.680 (6.36) |  |  |
| decode-image/qr-alphanumeric | 21.782 (1.00) | 21.727 (1.00) | 24.210 (1.11) |  | 62.402 (2.86) |  | 64.894 (2.98) | 64.603 (2.97) | 176.924 (8.12) |  |  | 221.288 (10.16) |  | 2509.570 (115.22) | 590.209 (27.10) | 501.287 (23.01) | 917.480 (42.12) |
| encode/qr-url | 3.895 (1.00) | 3.891 (1.00) | 3.938 (1.01) | 53.463 (13.73) | 102.683 (26.36) | 65.857 (16.91) | 103.865 (26.67) | 103.514 (26.58) | 122.573 (31.47) | 38.608 (9.91) | 331.757 (85.18) | 220.363 (56.58) | 297.564 (76.40) |  |  |  |  |
| decode-matrix/qr-url | 0.693 (1.00) | 0.689 (0.99) | 0.731 (1.05) |  | 7.884 (11.38) |  |  |  | 8.175 (11.80) |  |  | 10.498 (15.16) |  | 103.377 (149.27) | 6.107 (8.82) |  |  |
| decode-image/qr-url | 25.151 (1.00) | 25.171 (1.00) | 27.982 (1.11) |  | 74.404 (2.96) |  | 77.384 (3.08) | 77.685 (3.09) | 220.058 (8.75) |  |  | 280.203 (11.14) |  | 2855.548 (113.54) | 662.332 (26.33) | 578.114 (22.99) | 1157.692 (46.03) |
| encode/qr-unicode | 4.393 (1.00) | 4.385 (1.00) | 4.541 (1.03) | 67.915 (15.46) | 145.091 (33.03) | 97.530 (22.20) | rejected | rejected | 179.704 (40.91) | 56.131 (12.78) | rejected | 322.859 (73.49) | 521.558 (118.72) |  |  |  |  |
| decode-matrix/qr-unicode | 0.931 (1.00) | 0.933 (1.00) | 0.983 (1.06) |  | 10.925 (11.74) |  |  |  | 14.371 (15.44) |  |  | 16.830 (18.08) |  | 190.746 (204.92) | 9.128 (9.81) |  |  |
| decode-image/qr-unicode | 28.716 (1.00) | 28.648 (1.00) | 32.050 (1.12) |  | 90.615 (3.16) |  | 94.208 (3.28) | 94.198 (3.28) | 274.879 (9.57) |  |  | 348.205 (12.13) |  | 3187.754 (111.01) | 714.493 (24.88) | 677.115 (23.58) | 1449.701 (50.48) |
| encode/qr-wifi | 3.891 (1.00) | 3.889 (1.00) | 3.954 (1.02) | 53.277 (13.69) | 102.919 (26.45) | 66.786 (17.16) | 104.048 (26.74) | 104.298 (26.80) | 121.415 (31.20) | 38.106 (9.79) | 331.161 (85.10) | 221.322 (56.88) | 302.370 (77.70) |  |  |  |  |
| decode-matrix/qr-wifi | 0.700 (1.00) | 0.700 (1.00) | 0.748 (1.07) |  | 7.961 (11.37) |  |  |  | 8.348 (11.92) |  |  | 10.588 (15.12) |  | 103.030 (147.11) | 6.065 (8.66) |  |  |
| decode-image/qr-wifi | 24.316 (1.00) | 24.235 (1.00) | 26.685 (1.10) |  | 76.503 (3.15) |  | 79.684 (3.28) | 79.966 (3.29) | 222.892 (9.17) |  |  | 277.871 (11.43) |  | 2835.561 (116.61) | 652.606 (26.84) | 582.204 (23.94) | 1172.765 (48.23) |
| encode/microqr-numeric | 0.289 (1.00) | 0.290 (1.00) | 0.303 (1.05) |  | 5.192 (17.94) | 1.797 (6.21) | 5.393 (18.64) | 5.401 (18.66) |  | 1.334 (4.61) | 3.161 (10.92) |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.284 (1.00) | 0.284 (1.00) | 0.285 (1.00) |  | 1.856 (6.55) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.878 (1.00) | 6.880 (1.00) | 7.676 (1.12) |  | 24.415 (3.55) |  | 26.116 (3.80) | 25.991 (3.78) |  |  |  |  |  |  |  | 182.929 (26.60) |  |
| encode/microqr-alphanumeric | 0.362 (1.00) | 0.362 (1.00) | 0.374 (1.03) |  | 6.071 (16.78) | 2.212 (6.11) | 6.280 (17.35) | 6.285 (17.37) |  | 1.810 (5.00) | rejected |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.369 (1.00) | 0.369 (1.00) | 0.377 (1.02) |  | 2.861 (7.75) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.879 (1.00) | 8.926 (1.01) | 9.974 (1.12) |  | 28.297 (3.19) |  | 30.191 (3.40) | 30.030 (3.38) |  |  |  |  |  |  |  | 235.432 (26.52) |  |
| encode/microqr-byte | 0.394 (1.00) | 0.394 (1.00) | 0.407 (1.03) |  | 6.404 (16.26) | 2.349 (5.97) | 6.695 (17.00) | 6.689 (16.99) |  | 2.394 (6.08) | 5.165 (13.12) |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.447 (1.00) | 0.447 (1.00) | 0.456 (1.02) |  | 3.116 (6.97) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.518 (1.00) | 8.496 (1.00) | 9.593 (1.13) |  | 31.225 (3.67) |  | 33.121 (3.89) | 33.202 (3.90) |  |  |  |  |  |  |  | 240.294 (28.21) |  |
| encode/rmqr-numeric | 0.276 (1.00) | 0.276 (1.00) | 0.282 (1.02) |  | 4.980 (18.07) | 1.578 (5.73) | 5.344 (19.39) | 5.332 (19.35) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.255 (1.00) | 0.255 (1.00) | 0.282 (1.11) |  | 2.546 (9.99) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.539 (1.00) | 8.550 (1.00) | 9.606 (1.12) |  | 38.179 (4.47) |  | 39.799 (4.66) | 39.825 (4.66) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.487 (1.00) | 0.486 (1.00) | 0.495 (1.02) |  | 10.349 (21.27) | 3.897 (8.01) | 10.669 (21.92) | 10.664 (21.91) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.482 (1.00) | 0.480 (1.00) | 0.514 (1.07) |  | 6.123 (12.71) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 13.972 (1.00) | 13.945 (1.00) | 16.134 (1.15) |  | 70.786 (5.07) |  | 73.291 (5.25) | 73.378 (5.25) |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.448 (1.00) | 1.449 (1.00) | 1.470 (1.02) |  | 33.103 (22.86) | 13.793 (9.53) | 33.994 (23.48) | 34.032 (23.50) |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.340 (1.00) | 1.338 (1.00) | 1.386 (1.03) |  | 23.795 (17.76) |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 38.463 (1.00) | 38.302 (1.00) | 44.574 (1.16) |  | 209.064 (5.44) |  | 216.180 (5.62) | 218.233 (5.67) |  |  |  |  |  |  |  |  |  |
