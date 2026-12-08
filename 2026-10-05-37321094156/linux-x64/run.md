3 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 |
| featherqr-jit-noavx | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | jit | vector128 vectorByteCount=16 |
| featherqr-aot-default | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | nativeaot default | vector128 vectorByteCount=16 |
| featherqr-aot-v3 | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| fast_qr-v3 | fast_qr 0.14.0 | rustc 1.99.0 (b940084d7 2026-09-28) | -C target-cpu=x86-64-v3 |  |
| zxingcpp-default | zxing-cpp 3.1.0 | g++ 13.3.0 | default |  |
| zxingcpp-v3 | zxing-cpp 3.1.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zint-v3 | libzint 2.16.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zxingcpp-net | ZXingCpp 0.5.2+885baaf0840335153c1a487fa65f9c1388702c81 | .NET 10.0.12 linux-x64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.2+885baaf0840335153c1a487fa65f9c1388702c81 | .NET 10.0.12 linux-x64 | jit |  |
| zxing-java | ZXing 3.5.4 | Java 25.0.4.1+1-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.99.0 (b940084d7 2026-09-28) | -C target-cpu=x86-64-v3 |  |
| boofcv | BoofCV 1.5.0 | Java 25.0.4.1+1-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.360 | 1.343 to 1.363 | 1.5 % | 13996 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.049 | 2.048 to 2.059 | 0.5 % | 9553 |  |
| encode/qr-numeric | featherqr-aot-default | 2.599 | 2.598 to 2.604 | 0.2 % | 7615 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.688 | 1.652 to 1.733 | 4.8 % | 11417 |  |
| encode/qr-numeric | fast_qr-default | 37.507 | 37.449 to 38.897 | 3.9 % | 509 |  |
| encode/qr-numeric | fast_qr-v3 | 37.857 | 37.851 to 38.901 | 2.8 % | 511 |  |
| encode/qr-numeric | zxingcpp-default | 48.967 | 48.880 to 49.095 | 0.4 % | 404 |  |
| encode/qr-numeric | zxingcpp-v3 | 47.844 | 47.771 to 47.971 | 0.4 % | 415 |  |
| encode/qr-numeric | zint-default | 23.173 | 23.159 to 23.185 | 0.1 % | 860 |  |
| encode/qr-numeric | zint-v3 | 25.004 | 24.937 to 25.008 | 0.3 % | 798 |  |
| encode/qr-numeric | zxingcpp-net | 44.714 | 44.650 to 44.719 | 0.2 % | 444 |  |
| encode/qr-numeric | zxingcpp-net-own | 45.410 | 44.597 to 45.451 | 1.9 % | 437 |  |
| encode/qr-numeric | zxing-java | 46.272 | 45.856 to 46.348 | 1.1 % | 2142 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.532 | 0.524 to 0.532 | 1.5 % | 35181 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.540 | 0.536 to 0.545 | 1.8 % | 33939 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.621 | 0.618 to 0.630 | 1.8 % | 30398 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.594 | 0.594 to 0.598 | 0.6 % | 31954 |  |
| decode-matrix/qr-numeric | rqrr-default | 37.876 | 37.653 to 38.194 | 1.4 % | 522 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 37.666 | 37.620 to 37.906 | 0.8 % | 527 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 5.600 | 5.598 to 5.604 | 0.1 % | 3561 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 4.702 | 4.698 to 4.702 | 0.1 % | 4180 |  |
| decode-matrix/qr-numeric | zxing-java | 22.139 | 21.900 to 22.224 | 1.5 % | 4488 |  |
| decode-image/qr-numeric | featherqr-jit | 19.085 | 18.998 to 19.183 | 1.0 % | 1039 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 22.120 | 22.059 to 22.239 | 0.8 % | 898 |  |
| decode-image/qr-numeric | featherqr-aot-default | 24.648 | 24.631 to 24.674 | 0.2 % | 807 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 19.429 | 19.406 to 19.464 | 0.3 % | 1017 |  |
| decode-image/qr-numeric | rqrr-default | 4001.847 | 3999.378 to 4011.883 | 0.3 % | 4 |  |
| decode-image/qr-numeric | rqrr-v3 | 2808.509 | 2806.670 to 2808.703 | 0.1 % | 6 |  |
| decode-image/qr-numeric | zxingcpp-default | 78.355 | 78.230 to 78.624 | 0.5 % | 253 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 79.906 | 79.855 to 79.913 | 0.1 % | 250 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.915 | 81.292 to 82.001 | 0.9 % | 243 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.306 | 80.880 to 81.369 | 0.6 % | 244 |  |
| decode-image/qr-numeric | boofcv | 531.401 | 525.858 to 532.073 | 1.2 % | 182 |  |
| decode-image/qr-numeric | zxing-java | 141.434 | 139.547 to 148.073 | 6.0 % | 696 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.721 | 1.702 to 1.760 | 3.4 % | 11270 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.690 | 2.687 to 2.694 | 0.3 % | 7339 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.372 | 3.362 to 3.372 | 0.3 % | 5823 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 2.161 | 2.148 to 2.578 | 19.9 % | 7657 |  |
| encode/qr-alphanumeric | fast_qr-default | 50.148 | 48.887 to 50.837 | 3.9 % | 391 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 50.868 | 47.054 to 51.407 | 8.6 % | 393 |  |
| encode/qr-alphanumeric | zxingcpp-default | 69.547 | 69.515 to 69.575 | 0.1 % | 284 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 67.199 | 66.980 to 68.074 | 1.6 % | 293 |  |
| encode/qr-alphanumeric | zint-default | 33.081 | 33.017 to 33.098 | 0.2 % | 602 |  |
| encode/qr-alphanumeric | zint-v3 | 35.595 | 35.583 to 35.665 | 0.2 % | 559 |  |
| encode/qr-alphanumeric | zxingcpp-net | 63.880 | 62.764 to 64.000 | 1.9 % | 312 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 63.969 | 63.056 to 64.165 | 1.7 % | 310 |  |
| encode/qr-alphanumeric | zxing-java | 66.609 | 66.022 to 68.025 | 3.0 % | 1479 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.674 | 0.663 to 0.679 | 2.5 % | 27514 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.715 | 0.704 to 0.717 | 1.8 % | 26897 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.800 | 0.798 to 0.803 | 0.6 % | 23924 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.755 | 0.747 to 0.756 | 1.3 % | 25576 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 79.035 | 78.956 to 79.642 | 0.9 % | 251 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 78.515 | 78.202 to 79.216 | 1.3 % | 252 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 7.656 | 7.635 to 7.658 | 0.3 % | 2602 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 6.684 | 6.683 to 6.687 | 0.1 % | 2977 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 29.066 | 28.974 to 29.274 | 1.0 % | 3410 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 23.048 | 22.733 to 23.099 | 1.6 % | 864 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 27.718 | 27.660 to 27.801 | 0.5 % | 712 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 31.215 | 31.121 to 31.251 | 0.4 % | 636 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 24.369 | 24.276 to 24.450 | 0.7 % | 807 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4938.806 | 4926.580 to 4948.277 | 0.4 % | 4 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3500.131 | 3498.374 to 3506.821 | 0.2 % | 5 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 100.534 | 99.971 to 100.868 | 0.9 % | 197 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 102.608 | 102.426 to 102.840 | 0.4 % | 194 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 104.683 | 104.115 to 104.988 | 0.8 % | 189 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 104.979 | 104.313 to 105.082 | 0.7 % | 189 |  |
| decode-image/qr-alphanumeric | boofcv | 620.573 | 618.984 to 622.729 | 0.6 % | 152 |  |
| decode-image/qr-alphanumeric | zxing-java | 196.640 | 190.174 to 196.964 | 3.5 % | 507 |  |
| encode/qr-url | featherqr-jit | 2.183 | 2.160 to 2.198 | 1.7 % | 8987 |  |
| encode/qr-url | featherqr-jit-noavx | 3.286 | 3.272 to 3.286 | 0.4 % | 6030 |  |
| encode/qr-url | featherqr-aot-default | 4.119 | 4.108 to 4.194 | 2.1 % | 4710 |  |
| encode/qr-url | featherqr-aot-v3 | 2.679 | 2.646 to 3.221 | 21.5 % | 6166 |  |
| encode/qr-url | fast_qr-default | 63.550 | 63.087 to 67.482 | 6.9 % | 294 |  |
| encode/qr-url | fast_qr-v3 | 61.792 | 61.774 to 63.245 | 2.4 % | 313 |  |
| encode/qr-url | zxingcpp-default | 94.121 | 94.038 to 96.508 | 2.6 % | 206 |  |
| encode/qr-url | zxingcpp-v3 | 91.925 | 91.788 to 94.366 | 2.8 % | 211 |  |
| encode/qr-url | zint-default | 46.014 | 45.977 to 46.064 | 0.2 % | 433 |  |
| encode/qr-url | zint-v3 | 49.482 | 49.468 to 49.512 | 0.1 % | 399 |  |
| encode/qr-url | zxingcpp-net | 86.610 | 86.499 to 89.077 | 3.0 % | 228 |  |
| encode/qr-url | zxingcpp-net-own | 88.781 | 88.704 to 88.942 | 0.3 % | 219 |  |
| encode/qr-url | zxing-java | 95.411 | 93.262 to 96.936 | 3.9 % | 1035 |  |
| decode-matrix/qr-url | featherqr-jit | 0.804 | 0.793 to 0.819 | 3.2 % | 23756 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.841 | 0.839 to 0.841 | 0.2 % | 22536 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.958 | 0.957 to 0.962 | 0.5 % | 19918 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.928 | 0.926 to 0.931 | 0.5 % | 20743 |  |
| decode-matrix/qr-url | rqrr-default | 175.309 | 175.177 to 175.357 | 0.1 % | 113 |  |
| decode-matrix/qr-url | rqrr-v3 | 174.909 | 174.511 to 174.940 | 0.2 % | 114 |  |
| decode-matrix/qr-url | zxingcpp-default | 10.307 | 10.301 to 10.356 | 0.5 % | 1920 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 9.595 | 9.588 to 9.611 | 0.2 % | 2054 |  |
| decode-matrix/qr-url | zxing-java | 19.109 | 18.868 to 19.223 | 1.9 % | 5170 |  |
| decode-image/qr-url | featherqr-jit | 26.425 | 26.326 to 26.711 | 1.5 % | 750 |  |
| decode-image/qr-url | featherqr-jit-noavx | 32.527 | 32.456 to 32.551 | 0.3 % | 610 |  |
| decode-image/qr-url | featherqr-aot-default | 36.103 | 36.052 to 36.286 | 0.6 % | 550 |  |
| decode-image/qr-url | featherqr-aot-v3 | 27.608 | 27.568 to 27.618 | 0.2 % | 721 |  |
| decode-image/qr-url | rqrr-default | 5456.531 | 5432.908 to 5460.130 | 0.5 % | 3 |  |
| decode-image/qr-url | rqrr-v3 | 3943.159 | 3938.963 to 3947.058 | 0.2 % | 5 |  |
| decode-image/qr-url | zxingcpp-default | 118.900 | 118.690 to 118.972 | 0.2 % | 166 |  |
| decode-image/qr-url | zxingcpp-v3 | 122.885 | 122.384 to 128.614 | 5.1 % | 155 |  |
| decode-image/qr-url | zxingcpp-net | 123.575 | 123.098 to 123.627 | 0.4 % | 160 |  |
| decode-image/qr-url | zxingcpp-net-own | 124.369 | 123.562 to 124.787 | 1.0 % | 160 |  |
| decode-image/qr-url | boofcv | 710.390 | 706.099 to 712.222 | 0.9 % | 133 |  |
| decode-image/qr-url | zxing-java | 238.039 | 236.981 to 251.415 | 6.1 % | 395 |  |
| encode/qr-unicode | featherqr-jit | 2.316 | 2.307 to 2.361 | 2.3 % | 8224 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.769 | 3.768 to 3.790 | 0.6 % | 5245 |  |
| encode/qr-unicode | featherqr-aot-default | 4.660 | 4.654 to 4.749 | 2.0 % | 4187 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.766 | 2.695 to 2.768 | 2.7 % | 7101 |  |
| encode/qr-unicode | fast_qr-default | 80.443 | 79.918 to 80.944 | 1.3 % | 247 |  |
| encode/qr-unicode | fast_qr-v3 | 77.933 | 77.908 to 78.004 | 0.1 % | 255 |  |
| encode/qr-unicode | zxingcpp-default | 187.168 | 185.199 to 189.055 | 2.1 % | 105 |  |
| encode/qr-unicode | zxingcpp-v3 | 184.885 | 183.696 to 187.198 | 1.9 % | 106 |  |
| encode/qr-unicode | zint-default | 63.791 | 63.686 to 63.835 | 0.2 % | 313 |  |
| encode/qr-unicode | zint-v3 | 99.458 | 99.330 to 100.111 | 0.8 % | 199 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 182.150 | 181.318 to 191.127 | 5.4 % | 524 |  |
| decode-matrix/qr-unicode | featherqr-jit | 1.135 | 1.131 to 1.162 | 2.7 % | 16654 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 1.171 | 1.170 to 1.205 | 3.0 % | 16260 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.363 | 1.361 to 1.373 | 0.9 % | 14272 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 1.253 | 1.250 to 1.259 | 0.7 % | 15533 |  |
| decode-matrix/qr-unicode | rqrr-default | 324.592 | 323.326 to 325.353 | 0.6 % | 61 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 323.147 | 323.008 to 324.303 | 0.4 % | 61 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 13.650 | 13.644 to 13.657 | 0.1 % | 1460 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 13.018 | 12.995 to 13.041 | 0.4 % | 1530 |  |
| decode-matrix/qr-unicode | zxing-java | 51.219 | 50.758 to 53.097 | 4.6 % | 1871 |  |
| decode-image/qr-unicode | featherqr-jit | 29.686 | 28.961 to 29.722 | 2.6 % | 672 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 37.248 | 36.987 to 37.633 | 1.7 % | 530 |  |
| decode-image/qr-unicode | featherqr-aot-default | 42.258 | 42.164 to 42.327 | 0.4 % | 471 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 30.765 | 30.714 to 30.818 | 0.3 % | 646 |  |
| decode-image/qr-unicode | rqrr-default | 5969.206 | 5967.254 to 5979.816 | 0.2 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 4410.399 | 4401.228 to 4414.662 | 0.3 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 143.271 | 142.426 to 143.481 | 0.7 % | 138 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 147.982 | 147.018 to 148.945 | 1.3 % | 133 |  |
| decode-image/qr-unicode | zxingcpp-net | 148.452 | 148.252 to 149.201 | 0.6 % | 132 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 148.097 | 147.492 to 148.918 | 1.0 % | 132 |  |
| decode-image/qr-unicode | boofcv | 823.383 | 822.953 to 829.546 | 0.8 % | 112 |  |
| decode-image/qr-unicode | zxing-java | 301.948 | 296.175 to 304.654 | 2.8 % | 327 |  |
| encode/qr-wifi | featherqr-jit | 2.057 | 2.044 to 2.066 | 1.1 % | 9436 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.202 | 3.199 to 3.254 | 1.7 % | 6082 |  |
| encode/qr-wifi | featherqr-aot-default | 3.967 | 3.962 to 4.020 | 1.5 % | 4907 |  |
| encode/qr-wifi | featherqr-aot-v3 | 2.533 | 2.430 to 2.537 | 4.3 % | 7736 |  |
| encode/qr-wifi | fast_qr-default | 65.039 | 63.723 to 65.469 | 2.7 % | 304 |  |
| encode/qr-wifi | fast_qr-v3 | 61.715 | 61.674 to 63.706 | 3.3 % | 313 |  |
| encode/qr-wifi | zxingcpp-default | 94.020 | 93.793 to 95.958 | 2.3 % | 208 |  |
| encode/qr-wifi | zxingcpp-v3 | 92.009 | 91.778 to 94.327 | 2.8 % | 210 |  |
| encode/qr-wifi | zint-default | 45.497 | 45.384 to 45.518 | 0.3 % | 438 |  |
| encode/qr-wifi | zint-v3 | 49.006 | 48.981 to 49.009 | 0.1 % | 403 |  |
| encode/qr-wifi | zxingcpp-net | 88.549 | 86.711 to 89.156 | 2.8 % | 224 |  |
| encode/qr-wifi | zxingcpp-net-own | 88.389 | 86.230 to 88.455 | 2.5 % | 223 |  |
| encode/qr-wifi | zxing-java | 96.525 | 96.305 to 97.191 | 0.9 % | 1017 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.848 | 0.838 to 0.850 | 1.5 % | 22431 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.850 | 0.837 to 0.862 | 3.0 % | 22462 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.985 | 0.983 to 0.986 | 0.3 % | 19584 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.930 | 0.930 to 1.142 | 22.9 % | 17168 |  |
| decode-matrix/qr-wifi | rqrr-default | 174.524 | 174.310 to 174.646 | 0.2 % | 114 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 173.963 | 173.393 to 174.133 | 0.4 % | 114 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 10.276 | 10.267 to 10.288 | 0.2 % | 1940 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 9.531 | 9.517 to 9.724 | 2.2 % | 2031 |  |
| decode-matrix/qr-wifi | zxing-java | 33.387 | 33.271 to 33.428 | 0.5 % | 2992 |  |
| decode-image/qr-wifi | featherqr-jit | 25.451 | 25.283 to 25.566 | 1.1 % | 778 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 31.473 | 31.041 to 31.536 | 1.6 % | 631 |  |
| decode-image/qr-wifi | featherqr-aot-default | 35.101 | 35.021 to 35.426 | 1.2 % | 559 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 26.506 | 26.470 to 26.560 | 0.3 % | 734 |  |
| decode-image/qr-wifi | rqrr-default | 5420.303 | 5409.048 to 5429.577 | 0.4 % | 3 |  |
| decode-image/qr-wifi | rqrr-v3 | 3914.762 | 3912.813 to 3924.622 | 0.3 % | 5 |  |
| decode-image/qr-wifi | zxingcpp-default | 121.538 | 121.079 to 121.834 | 0.6 % | 164 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 124.928 | 124.710 to 125.008 | 0.2 % | 159 |  |
| decode-image/qr-wifi | zxingcpp-net | 126.941 | 126.939 to 126.970 | 0.0 % | 156 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 126.557 | 125.455 to 129.595 | 3.3 % | 154 |  |
| decode-image/qr-wifi | boofcv | 712.940 | 712.816 to 713.099 | 0.0 % | 132 |  |
| decode-image/qr-wifi | zxing-java | 244.383 | 231.222 to 250.313 | 7.8 % | 399 |  |
| encode/microqr-numeric | featherqr-jit | 0.268 | 0.268 to 0.270 | 0.6 % | 67660 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.316 | 0.312 to 0.318 | 1.7 % | 57271 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.384 | 0.383 to 0.393 | 2.6 % | 46772 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.306 | 0.305 to 0.308 | 1.0 % | 60325 |  |
| encode/microqr-numeric | zxingcpp-default | 7.444 | 7.427 to 7.490 | 0.9 % | 2633 |  |
| encode/microqr-numeric | zxingcpp-v3 | 7.535 | 7.508 to 7.591 | 1.1 % | 2624 |  |
| encode/microqr-numeric | zint-default | 2.577 | 2.576 to 2.579 | 0.1 % | 7673 |  |
| encode/microqr-numeric | zint-v3 | 2.629 | 2.627 to 2.631 | 0.2 % | 7479 |  |
| encode/microqr-numeric | zxingcpp-net | 7.511 | 7.509 to 7.568 | 0.8 % | 2618 |  |
| encode/microqr-numeric | zxingcpp-net-own | 7.524 | 7.522 to 7.578 | 0.7 % | 2622 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.309 | 0.307 to 0.313 | 2.2 % | 61865 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.350 | 0.328 to 0.352 | 6.9 % | 56818 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.322 | 0.322 to 0.328 | 1.9 % | 56415 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.323 | 0.322 to 0.323 | 0.5 % | 56170 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 2.559 | 2.521 to 2.626 | 4.1 % | 7567 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 2.456 | 2.444 to 2.498 | 2.2 % | 7949 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.265 | 7.253 to 7.271 | 0.2 % | 2715 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 8.518 | 8.466 to 8.539 | 0.9 % | 2320 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 9.664 | 9.651 to 9.667 | 0.2 % | 2037 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 7.640 | 7.593 to 7.645 | 0.7 % | 2574 |  |
| decode-image/microqr-numeric | zxingcpp-default | 37.574 | 37.432 to 37.642 | 0.6 % | 528 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 37.871 | 37.858 to 38.070 | 0.6 % | 524 |  |
| decode-image/microqr-numeric | zxingcpp-net | 39.661 | 39.457 to 39.703 | 0.6 % | 499 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 39.620 | 39.501 to 39.718 | 0.5 % | 502 |  |
| decode-image/microqr-numeric | boofcv | 264.105 | 262.291 to 264.828 | 1.0 % | 373 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.335 | 0.331 to 0.339 | 2.2 % | 55293 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.398 | 0.390 to 0.400 | 2.5 % | 48421 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.455 | 0.447 to 0.459 | 2.7 % | 41211 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.356 | 0.354 to 0.359 | 1.3 % | 51032 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 8.624 | 8.589 to 8.631 | 0.5 % | 2282 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 8.739 | 8.733 to 8.805 | 0.8 % | 2267 |  |
| encode/microqr-alphanumeric | zint-default | 3.139 | 3.126 to 3.142 | 0.5 % | 6305 |  |
| encode/microqr-alphanumeric | zint-v3 | 3.176 | 3.171 to 3.178 | 0.2 % | 6246 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 8.800 | 8.738 to 8.818 | 0.9 % | 2247 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 8.682 | 8.671 to 8.759 | 1.0 % | 2266 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.420 | 0.420 to 0.426 | 1.5 % | 46780 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.440 | 0.438 to 0.448 | 2.3 % | 43486 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.453 | 0.453 to 0.457 | 0.9 % | 42053 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.443 | 0.443 to 0.445 | 0.3 % | 42372 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 3.864 | 3.859 to 3.870 | 0.3 % | 5133 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 3.667 | 3.648 to 3.677 | 0.8 % | 5385 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 10.075 | 10.012 to 10.119 | 1.1 % | 1980 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 11.050 | 10.946 to 11.052 | 1.0 % | 1802 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 12.341 | 12.283 to 12.379 | 0.8 % | 1609 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 10.682 | 10.674 to 10.690 | 0.1 % | 1848 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 43.581 | 43.567 to 43.662 | 0.2 % | 456 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 44.142 | 44.138 to 44.264 | 0.3 % | 451 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 45.621 | 45.513 to 45.653 | 0.3 % | 430 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 45.856 | 45.611 to 46.023 | 0.9 % | 433 |  |
| decode-image/microqr-alphanumeric | boofcv | 287.273 | 286.314 to 290.187 | 1.3 % | 335 |  |
| encode/microqr-byte | featherqr-jit | 0.319 | 0.316 to 0.320 | 1.3 % | 57360 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.452 | 0.452 to 0.453 | 0.3 % | 41495 |  |
| encode/microqr-byte | featherqr-aot-default | 0.529 | 0.523 to 0.532 | 1.7 % | 35799 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.375 | 0.371 to 0.376 | 1.2 % | 50589 |  |
| encode/microqr-byte | zxingcpp-default | 9.210 | 9.190 to 9.220 | 0.3 % | 2145 |  |
| encode/microqr-byte | zxingcpp-v3 | 9.419 | 9.417 to 9.442 | 0.3 % | 2111 |  |
| encode/microqr-byte | zint-default | 3.272 | 3.264 to 3.278 | 0.4 % | 6056 |  |
| encode/microqr-byte | zint-v3 | 3.378 | 3.373 to 3.394 | 0.6 % | 5861 |  |
| encode/microqr-byte | zxingcpp-net | 9.316 | 9.286 to 9.323 | 0.4 % | 2112 |  |
| encode/microqr-byte | zxingcpp-net-own | 9.327 | 9.295 to 9.361 | 0.7 % | 2124 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.510 | 0.507 to 0.517 | 1.8 % | 36627 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.562 | 0.557 to 0.562 | 0.9 % | 34567 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.565 | 0.565 to 0.565 | 0.0 % | 34036 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.556 | 0.555 to 0.557 | 0.3 % | 34405 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 4.079 | 4.055 to 4.084 | 0.7 % | 4875 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 3.875 | 3.859 to 3.916 | 1.5 % | 5064 |  |
| decode-image/microqr-byte | featherqr-jit | 8.952 | 8.948 to 9.037 | 1.0 % | 2195 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 10.715 | 10.607 to 10.740 | 1.2 % | 1855 |  |
| decode-image/microqr-byte | featherqr-aot-default | 11.918 | 11.896 to 11.952 | 0.5 % | 1669 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 9.271 | 9.244 to 9.272 | 0.3 % | 2097 |  |
| decode-image/microqr-byte | zxingcpp-default | 48.193 | 48.134 to 48.336 | 0.4 % | 412 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 48.949 | 48.897 to 49.044 | 0.3 % | 406 |  |
| decode-image/microqr-byte | zxingcpp-net | 50.358 | 50.267 to 50.444 | 0.4 % | 395 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 50.309 | 50.279 to 50.632 | 0.7 % | 394 |  |
| decode-image/microqr-byte | boofcv | 341.542 | 337.182 to 356.784 | 5.7 % | 287 |  |
| encode/rmqr-numeric | featherqr-jit | 0.282 | 0.277 to 0.289 | 4.1 % | 66507 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.290 | 0.284 to 0.299 | 5.1 % | 61966 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.323 | 0.323 to 0.324 | 0.2 % | 59175 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.318 | 0.318 to 0.319 | 0.4 % | 59533 |  |
| encode/rmqr-numeric | zxingcpp-default | 7.584 | 7.563 to 7.606 | 0.6 % | 2600 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 7.628 | 7.608 to 7.653 | 0.6 % | 2606 |  |
| encode/rmqr-numeric | zint-default | 2.263 | 2.260 to 2.269 | 0.4 % | 8726 |  |
| encode/rmqr-numeric | zint-v3 | 2.359 | 2.359 to 2.373 | 0.6 % | 8357 |  |
| encode/rmqr-numeric | zxingcpp-net | 7.758 | 7.725 to 8.055 | 4.3 % | 2443 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 7.740 | 7.732 to 7.755 | 0.3 % | 2550 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.231 | 0.229 to 0.236 | 3.3 % | 69445 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.293 | 0.292 to 0.300 | 2.8 % | 56623 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.336 | 0.335 to 0.340 | 1.5 % | 54306 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.326 | 0.326 to 0.327 | 0.1 % | 56344 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 3.586 | 3.579 to 3.591 | 0.3 % | 5463 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 3.446 | 3.439 to 3.451 | 0.4 % | 5764 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.949 | 8.892 to 9.099 | 2.3 % | 2192 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 10.977 | 10.885 to 11.112 | 2.1 % | 1788 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 12.540 | 12.503 to 12.553 | 0.4 % | 1589 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 9.620 | 9.605 to 9.641 | 0.4 % | 2067 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 58.085 | 57.836 to 58.213 | 0.6 % | 337 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 58.959 | 58.810 to 59.010 | 0.3 % | 338 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 60.177 | 60.098 to 60.330 | 0.4 % | 330 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 60.418 | 60.380 to 60.782 | 0.7 % | 328 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.527 | 0.524 to 0.544 | 3.7 % | 37348 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.549 | 0.545 to 0.564 | 3.6 % | 33549 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.601 | 0.600 to 0.602 | 0.4 % | 32373 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.519 | 0.519 to 0.522 | 0.7 % | 36282 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 14.697 | 14.687 to 14.729 | 0.3 % | 1354 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 14.442 | 14.436 to 14.501 | 0.4 % | 1375 |  |
| encode/rmqr-alphanumeric | zint-default | 5.641 | 5.628 to 5.707 | 1.4 % | 3492 |  |
| encode/rmqr-alphanumeric | zint-v3 | 5.893 | 5.892 to 5.925 | 0.6 % | 3340 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 14.695 | 14.680 to 14.722 | 0.3 % | 1352 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 14.686 | 14.668 to 14.765 | 0.7 % | 1352 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.464 | 0.432 to 0.465 | 7.1 % | 37810 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.509 | 0.507 to 0.513 | 1.2 % | 35200 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.623 | 0.621 to 0.638 | 2.8 % | 30181 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.591 | 0.589 to 0.594 | 1.0 % | 32449 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 7.838 | 7.836 to 10.397 | 32.7 % | 1913 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 7.814 | 7.808 to 7.830 | 0.3 % | 2543 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.427 | 14.379 to 14.700 | 2.2 % | 1354 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 18.217 | 18.162 to 18.488 | 1.8 % | 1082 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 20.901 | 20.883 to 21.147 | 1.3 % | 944 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 15.451 | 15.440 to 15.508 | 0.4 % | 1277 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 102.845 | 102.669 to 102.935 | 0.3 % | 194 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 105.290 | 105.222 to 105.383 | 0.2 % | 189 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 106.023 | 105.998 to 106.836 | 0.8 % | 184 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 105.680 | 105.626 to 106.333 | 0.7 % | 187 |  |
| encode/rmqr-byte | featherqr-jit | 1.757 | 1.725 to 1.784 | 3.3 % | 11038 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 2.048 | 2.014 to 2.079 | 3.2 % | 9488 |  |
| encode/rmqr-byte | featherqr-aot-default | 2.080 | 2.074 to 2.087 | 0.7 % | 9477 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.747 | 1.738 to 1.754 | 0.9 % | 11216 |  |
| encode/rmqr-byte | zxingcpp-default | 43.964 | 43.795 to 43.987 | 0.4 % | 452 |  |
| encode/rmqr-byte | zxingcpp-v3 | 42.625 | 42.568 to 42.625 | 0.1 % | 465 |  |
| encode/rmqr-byte | zint-default | 19.578 | 19.503 to 19.599 | 0.5 % | 1018 |  |
| encode/rmqr-byte | zint-v3 | 20.342 | 20.300 to 20.350 | 0.2 % | 980 |  |
| encode/rmqr-byte | zxingcpp-net | 43.815 | 43.777 to 43.961 | 0.4 % | 447 |  |
| encode/rmqr-byte | zxingcpp-net-own | 44.017 | 43.882 to 44.162 | 0.6 % | 435 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.434 | 1.413 to 1.468 | 3.9 % | 13323 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.651 | 1.611 to 1.654 | 2.6 % | 11746 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.787 | 1.785 to 1.799 | 0.8 % | 10881 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.596 | 1.590 to 1.597 | 0.4 % | 12315 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 27.834 | 27.814 to 27.852 | 0.1 % | 714 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 29.652 | 29.642 to 29.754 | 0.4 % | 671 |  |
| decode-image/rmqr-byte | featherqr-jit | 39.033 | 38.434 to 39.177 | 1.9 % | 507 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 51.600 | 50.653 to 51.960 | 2.5 % | 380 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 58.747 | 58.626 to 59.048 | 0.7 % | 335 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 40.796 | 40.753 to 41.357 | 1.5 % | 478 |  |
| decode-image/rmqr-byte | zxingcpp-default | 303.947 | 303.924 to 304.625 | 0.2 % | 64 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 317.251 | 317.155 to 317.848 | 0.2 % | 62 |  |
| decode-image/rmqr-byte | zxingcpp-net | 317.060 | 313.502 to 317.991 | 1.4 % | 62 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 315.932 | 314.255 to 319.254 | 1.6 % | 62 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | rqrr-v3 | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.360 (1.00) | 2.049 (1.51) | 2.599 (1.91) | 1.688 (1.24) | 37.507 (27.57) | 37.857 (27.83) | 48.967 (36.00) | 47.844 (35.17) | 23.173 (17.04) | 25.004 (18.38) | 44.714 (32.87) | 45.410 (33.38) | 46.272 (34.02) |  |  |  |
| decode-matrix/qr-numeric | 0.532 (1.00) | 0.540 (1.02) | 0.621 (1.17) | 0.594 (1.12) |  |  | 5.600 (10.53) | 4.702 (8.84) |  |  |  |  | 22.139 (41.64) | 37.876 (71.24) | 37.666 (70.85) |  |
| decode-image/qr-numeric | 19.085 (1.00) | 22.120 (1.16) | 24.648 (1.29) | 19.429 (1.02) |  |  | 78.355 (4.11) | 79.906 (4.19) |  |  | 81.915 (4.29) | 81.306 (4.26) | 141.434 (7.41) | 4001.847 (209.69) | 2808.509 (147.16) | 531.401 (27.84) |
| encode/qr-alphanumeric | 1.721 (1.00) | 2.690 (1.56) | 3.372 (1.96) | 2.161 (1.26) | 50.148 (29.13) | 50.868 (29.55) | 69.547 (40.40) | 67.199 (39.04) | 33.081 (19.22) | 35.595 (20.68) | 63.880 (37.11) | 63.969 (37.16) | 66.609 (38.70) |  |  |  |
| decode-matrix/qr-alphanumeric | 0.674 (1.00) | 0.715 (1.06) | 0.800 (1.19) | 0.755 (1.12) |  |  | 7.656 (11.37) | 6.684 (9.92) |  |  |  |  | 29.066 (43.15) | 79.035 (117.34) | 78.515 (116.57) |  |
| decode-image/qr-alphanumeric | 23.048 (1.00) | 27.718 (1.20) | 31.215 (1.35) | 24.369 (1.06) |  |  | 100.534 (4.36) | 102.608 (4.45) |  |  | 104.683 (4.54) | 104.979 (4.55) | 196.640 (8.53) | 4938.806 (214.28) | 3500.131 (151.86) | 620.573 (26.93) |
| encode/qr-url | 2.183 (1.00) | 3.286 (1.51) | 4.119 (1.89) | 2.679 (1.23) | 63.550 (29.11) | 61.792 (28.31) | 94.121 (43.12) | 91.925 (42.11) | 46.014 (21.08) | 49.482 (22.67) | 86.610 (39.68) | 88.781 (40.67) | 95.411 (43.71) |  |  |  |
| decode-matrix/qr-url | 0.804 (1.00) | 0.841 (1.05) | 0.958 (1.19) | 0.928 (1.15) |  |  | 10.307 (12.82) | 9.595 (11.93) |  |  |  |  | 19.109 (23.76) | 175.309 (218.01) | 174.909 (217.51) |  |
| decode-image/qr-url | 26.425 (1.00) | 32.527 (1.23) | 36.103 (1.37) | 27.608 (1.04) |  |  | 118.900 (4.50) | 122.885 (4.65) |  |  | 123.575 (4.68) | 124.369 (4.71) | 238.039 (9.01) | 5456.531 (206.49) | 3943.159 (149.22) | 710.390 (26.88) |
| encode/qr-unicode | 2.316 (1.00) | 3.769 (1.63) | 4.660 (2.01) | 2.766 (1.19) | 80.443 (34.74) | 77.933 (33.66) | 187.168 (80.83) | 184.885 (79.84) | 63.791 (27.55) | 99.458 (42.95) | rejected | rejected | 182.150 (78.66) |  |  |  |
| decode-matrix/qr-unicode | 1.135 (1.00) | 1.171 (1.03) | 1.363 (1.20) | 1.253 (1.10) |  |  | 13.650 (12.03) | 13.018 (11.47) |  |  |  |  | 51.219 (45.14) | 324.592 (286.10) | 323.147 (284.82) |  |
| decode-image/qr-unicode | 29.686 (1.00) | 37.248 (1.25) | 42.258 (1.42) | 30.765 (1.04) |  |  | 143.271 (4.83) | 147.982 (4.98) |  |  | 148.452 (5.00) | 148.097 (4.99) | 301.948 (10.17) | 5969.206 (201.08) | 4410.399 (148.57) | 823.383 (27.74) |
| encode/qr-wifi | 2.057 (1.00) | 3.202 (1.56) | 3.967 (1.93) | 2.533 (1.23) | 65.039 (31.62) | 61.715 (30.01) | 94.020 (45.72) | 92.009 (44.74) | 45.497 (22.12) | 49.006 (23.83) | 88.549 (43.06) | 88.389 (42.98) | 96.525 (46.93) |  |  |  |
| decode-matrix/qr-wifi | 0.848 (1.00) | 0.850 (1.00) | 0.985 (1.16) | 0.930 (1.10) |  |  | 10.276 (12.11) | 9.531 (11.24) |  |  |  |  | 33.387 (39.36) | 174.524 (205.73) | 173.963 (205.07) |  |
| decode-image/qr-wifi | 25.451 (1.00) | 31.473 (1.24) | 35.101 (1.38) | 26.506 (1.04) |  |  | 121.538 (4.78) | 124.928 (4.91) |  |  | 126.941 (4.99) | 126.557 (4.97) | 244.383 (9.60) | 5420.303 (212.97) | 3914.762 (153.82) | 712.940 (28.01) |
| encode/microqr-numeric | 0.268 (1.00) | 0.316 (1.18) | 0.384 (1.43) | 0.306 (1.14) |  |  | 7.444 (27.77) | 7.535 (28.11) | 2.577 (9.61) | 2.629 (9.81) | 7.511 (28.01) | 7.524 (28.06) |  |  |  |  |
| decode-matrix/microqr-numeric | 0.309 (1.00) | 0.350 (1.13) | 0.322 (1.04) | 0.323 (1.05) |  |  | 2.559 (8.27) | 2.456 (7.94) |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.265 (1.00) | 8.518 (1.17) | 9.664 (1.33) | 7.640 (1.05) |  |  | 37.574 (5.17) | 37.871 (5.21) |  |  | 39.661 (5.46) | 39.620 (5.45) |  |  |  | 264.105 (36.35) |
| encode/microqr-alphanumeric | 0.335 (1.00) | 0.398 (1.19) | 0.455 (1.36) | 0.356 (1.06) |  |  | 8.624 (25.77) | 8.739 (26.12) | 3.139 (9.38) | 3.176 (9.49) | 8.800 (26.30) | 8.682 (25.95) |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.420 (1.00) | 0.440 (1.05) | 0.453 (1.08) | 0.443 (1.06) |  |  | 3.864 (9.20) | 3.667 (8.73) |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 10.075 (1.00) | 11.050 (1.10) | 12.341 (1.22) | 10.682 (1.06) |  |  | 43.581 (4.33) | 44.142 (4.38) |  |  | 45.621 (4.53) | 45.856 (4.55) |  |  |  | 287.273 (28.51) |
| encode/microqr-byte | 0.319 (1.00) | 0.452 (1.41) | 0.529 (1.66) | 0.375 (1.17) |  |  | 9.210 (28.85) | 9.419 (29.50) | 3.272 (10.25) | 3.378 (10.58) | 9.316 (29.18) | 9.327 (29.21) |  |  |  |  |
| decode-matrix/microqr-byte | 0.510 (1.00) | 0.562 (1.10) | 0.565 (1.11) | 0.556 (1.09) |  |  | 4.079 (8.00) | 3.875 (7.60) |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.952 (1.00) | 10.715 (1.20) | 11.918 (1.33) | 9.271 (1.04) |  |  | 48.193 (5.38) | 48.949 (5.47) |  |  | 50.358 (5.63) | 50.309 (5.62) |  |  |  | 341.542 (38.15) |
| encode/rmqr-numeric | 0.282 (1.00) | 0.290 (1.03) | 0.323 (1.15) | 0.318 (1.13) |  |  | 7.584 (26.90) | 7.628 (27.05) | 2.263 (8.03) | 2.359 (8.37) | 7.758 (27.52) | 7.740 (27.45) |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.231 (1.00) | 0.293 (1.27) | 0.336 (1.45) | 0.326 (1.41) |  |  | 3.586 (15.54) | 3.446 (14.93) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.949 (1.00) | 10.977 (1.23) | 12.540 (1.40) | 9.620 (1.07) |  |  | 58.085 (6.49) | 58.959 (6.59) |  |  | 60.177 (6.72) | 60.418 (6.75) |  |  |  |  |
| encode/rmqr-alphanumeric | 0.527 (1.00) | 0.549 (1.04) | 0.601 (1.14) | 0.519 (0.99) |  |  | 14.697 (27.91) | 14.442 (27.42) | 5.641 (10.71) | 5.893 (11.19) | 14.695 (27.90) | 14.686 (27.89) |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.464 (1.00) | 0.509 (1.10) | 0.623 (1.34) | 0.591 (1.27) |  |  | 7.838 (16.90) | 7.814 (16.85) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.427 (1.00) | 18.217 (1.26) | 20.901 (1.45) | 15.451 (1.07) |  |  | 102.845 (7.13) | 105.290 (7.30) |  |  | 106.023 (7.35) | 105.680 (7.33) |  |  |  |  |
| encode/rmqr-byte | 1.757 (1.00) | 2.048 (1.17) | 2.080 (1.18) | 1.747 (0.99) |  |  | 43.964 (25.02) | 42.625 (24.26) | 19.578 (11.14) | 20.342 (11.58) | 43.815 (24.94) | 44.017 (25.05) |  |  |  |  |
| decode-matrix/rmqr-byte | 1.434 (1.00) | 1.651 (1.15) | 1.787 (1.25) | 1.596 (1.11) |  |  | 27.834 (19.42) | 29.652 (20.68) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 39.033 (1.00) | 51.600 (1.32) | 58.747 (1.51) | 40.796 (1.05) |  |  | 303.947 (7.79) | 317.251 (8.13) |  |  | 317.060 (8.12) | 315.932 (8.09) |  |  |  |  |
