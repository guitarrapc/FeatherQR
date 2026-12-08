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
| encode/qr-numeric | featherqr-jit | 2.818 | 2.799 to 2.825 | 0.9 % | 6990 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.807 | 2.803 to 2.826 | 0.8 % | 6967 |  |
| encode/qr-numeric | featherqr-aot-default | 2.872 | 2.869 to 2.878 | 0.3 % | 6843 |  |
| encode/qr-numeric | fast_qr-default | 30.549 | 30.504 to 30.751 | 0.8 % | 650 |  |
| encode/qr-numeric | zxingcpp-default | 40.478 | 40.448 to 40.706 | 0.6 % | 490 |  |
| encode/qr-numeric | zint-default | 19.829 | 19.738 to 19.852 | 0.6 % | 998 |  |
| encode/qr-numeric | zxingcpp-net | 43.100 | 42.952 to 43.335 | 0.9 % | 457 |  |
| encode/qr-numeric | zxingcpp-net-own | 42.981 | 42.925 to 43.015 | 0.2 % | 463 |  |
| encode/qr-numeric | zxing-java | 38.101 | 36.815 to 38.338 | 4.0 % | 2608 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.460 | 0.449 to 0.463 | 3.0 % | 40106 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.457 | 0.457 to 0.461 | 0.9 % | 40131 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.484 | 0.484 to 0.485 | 0.2 % | 38894 |  |
| decode-matrix/qr-numeric | rqrr-default | 19.579 | 19.551 to 19.611 | 0.3 % | 1017 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.819 | 3.811 to 3.829 | 0.5 % | 5170 |  |
| decode-matrix/qr-numeric | zxing-java | 19.733 | 19.622 to 19.809 | 0.9 % | 5039 |  |
| decode-image/qr-numeric | featherqr-jit | 17.157 | 17.004 to 17.191 | 1.1 % | 1160 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.218 | 17.214 to 17.246 | 0.2 % | 1156 |  |
| decode-image/qr-numeric | featherqr-aot-default | 18.997 | 18.916 to 19.050 | 0.7 % | 1046 |  |
| decode-image/qr-numeric | rqrr-default | 2020.390 | 2018.985 to 2021.177 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 47.932 | 47.869 to 48.002 | 0.3 % | 416 |  |
| decode-image/qr-numeric | zxingcpp-net | 50.231 | 50.213 to 50.308 | 0.2 % | 396 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 50.200 | 50.136 to 50.984 | 1.7 % | 391 |  |
| decode-image/qr-numeric | boofcv | 410.321 | 407.099 to 415.559 | 2.1 % | 238 |  |
| decode-image/qr-numeric | zxing-java | 131.257 | 125.856 to 133.233 | 5.6 % | 762 |  |
| encode/qr-alphanumeric | featherqr-jit | 3.212 | 3.211 to 3.225 | 0.4 % | 6129 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 3.226 | 3.214 to 3.231 | 0.5 % | 6133 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.289 | 3.285 to 3.296 | 0.3 % | 5996 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.879 | 40.837 to 40.888 | 0.1 % | 488 |  |
| encode/qr-alphanumeric | zxingcpp-default | 67.265 | 67.067 to 67.503 | 0.6 % | 296 |  |
| encode/qr-alphanumeric | zint-default | 41.612 | 41.365 to 41.705 | 0.8 % | 479 |  |
| encode/qr-alphanumeric | zxingcpp-net | 70.544 | 70.522 to 70.656 | 0.2 % | 282 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 70.570 | 70.457 to 70.755 | 0.4 % | 281 |  |
| encode/qr-alphanumeric | zxing-java | 77.486 | 77.352 to 78.325 | 1.3 % | 1275 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.578 | 0.578 to 0.578 | 0.1 % | 32251 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.578 | 0.577 to 0.585 | 1.3 % | 32245 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.609 | 0.609 to 0.610 | 0.1 % | 31290 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 39.948 | 39.894 to 39.996 | 0.3 % | 500 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.486 | 5.484 to 5.508 | 0.4 % | 3615 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 28.212 | 28.200 to 28.273 | 0.3 % | 3534 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 21.780 | 21.778 to 21.818 | 0.2 % | 910 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 21.606 | 21.494 to 21.783 | 1.3 % | 911 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.314 | 24.200 to 24.318 | 0.5 % | 820 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2509.160 | 2509.032 to 2509.767 | 0.0 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.651 | 62.493 to 62.812 | 0.5 % | 317 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 64.811 | 64.803 to 64.872 | 0.1 % | 307 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 65.006 | 64.944 to 65.049 | 0.2 % | 306 |  |
| decode-image/qr-alphanumeric | boofcv | 497.376 | 490.678 to 499.387 | 1.8 % | 194 |  |
| decode-image/qr-alphanumeric | zxing-java | 176.507 | 171.725 to 177.335 | 3.2 % | 574 |  |
| encode/qr-url | featherqr-jit | 3.896 | 3.888 to 3.908 | 0.5 % | 5080 |  |
| encode/qr-url | featherqr-jit-noavx | 3.890 | 3.881 to 3.896 | 0.4 % | 5089 |  |
| encode/qr-url | featherqr-aot-default | 3.933 | 3.932 to 3.935 | 0.1 % | 5031 |  |
| encode/qr-url | fast_qr-default | 53.268 | 53.167 to 53.275 | 0.2 % | 375 |  |
| encode/qr-url | zxingcpp-default | 100.924 | 100.900 to 101.004 | 0.1 % | 197 |  |
| encode/qr-url | zint-default | 67.221 | 67.168 to 67.487 | 0.5 % | 296 |  |
| encode/qr-url | zxingcpp-net | 103.804 | 103.596 to 103.951 | 0.3 % | 191 |  |
| encode/qr-url | zxingcpp-net-own | 103.880 | 103.759 to 103.882 | 0.1 % | 192 |  |
| encode/qr-url | zxing-java | 120.751 | 120.268 to 121.765 | 1.2 % | 816 |  |
| decode-matrix/qr-url | featherqr-jit | 0.687 | 0.687 to 0.691 | 0.7 % | 27292 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.689 | 0.686 to 0.691 | 0.8 % | 27235 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.729 | 0.728 to 0.730 | 0.2 % | 26333 |  |
| decode-matrix/qr-url | rqrr-default | 87.705 | 87.665 to 87.836 | 0.2 % | 227 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.929 | 7.924 to 7.930 | 0.1 % | 2513 |  |
| decode-matrix/qr-url | zxing-java | 17.094 | 17.090 to 17.106 | 0.1 % | 5816 |  |
| decode-image/qr-url | featherqr-jit | 25.151 | 25.129 to 25.212 | 0.3 % | 789 |  |
| decode-image/qr-url | featherqr-jit-noavx | 25.224 | 25.201 to 25.333 | 0.5 % | 790 |  |
| decode-image/qr-url | featherqr-aot-default | 28.048 | 28.040 to 28.084 | 0.2 % | 710 |  |
| decode-image/qr-url | rqrr-default | 2848.916 | 2847.338 to 2850.403 | 0.1 % | 7 |  |
| decode-image/qr-url | zxingcpp-default | 74.695 | 74.693 to 74.745 | 0.1 % | 267 |  |
| decode-image/qr-url | zxingcpp-net | 77.337 | 77.310 to 77.423 | 0.1 % | 257 |  |
| decode-image/qr-url | zxingcpp-net-own | 77.601 | 77.519 to 77.906 | 0.5 % | 256 |  |
| decode-image/qr-url | boofcv | 572.480 | 551.984 to 573.703 | 3.8 % | 178 |  |
| decode-image/qr-url | zxing-java | 225.011 | 219.889 to 225.398 | 2.4 % | 438 |  |
| encode/qr-unicode | featherqr-jit | 4.394 | 4.380 to 4.408 | 0.6 % | 4496 |  |
| encode/qr-unicode | featherqr-jit-noavx | 4.378 | 4.359 to 4.389 | 0.7 % | 4518 |  |
| encode/qr-unicode | featherqr-aot-default | 4.532 | 4.528 to 4.538 | 0.2 % | 4371 |  |
| encode/qr-unicode | fast_qr-default | 67.517 | 67.427 to 67.731 | 0.4 % | 295 |  |
| encode/qr-unicode | zxingcpp-default | 143.095 | 142.869 to 143.273 | 0.3 % | 139 |  |
| encode/qr-unicode | zint-default | 99.179 | 98.854 to 99.312 | 0.5 % | 201 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 178.201 | 177.090 to 186.333 | 5.2 % | 535 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.929 | 0.929 to 0.932 | 0.3 % | 20496 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.934 | 0.930 to 0.937 | 0.7 % | 20398 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.985 | 0.981 to 0.986 | 0.5 % | 19667 |  |
| decode-matrix/qr-unicode | rqrr-default | 167.089 | 166.735 to 167.904 | 0.7 % | 119 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.909 | 10.906 to 10.909 | 0.0 % | 1827 |  |
| decode-matrix/qr-unicode | zxing-java | 48.251 | 47.453 to 48.431 | 2.0 % | 2066 |  |
| decode-image/qr-unicode | featherqr-jit | 28.809 | 28.701 to 28.864 | 0.6 % | 689 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 28.717 | 28.656 to 28.940 | 1.0 % | 695 |  |
| decode-image/qr-unicode | featherqr-aot-default | 31.943 | 31.861 to 32.141 | 0.9 % | 621 |  |
| decode-image/qr-unicode | rqrr-default | 3175.928 | 3174.749 to 3177.273 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 90.635 | 90.560 to 91.231 | 0.7 % | 219 |  |
| decode-image/qr-unicode | zxingcpp-net | 94.300 | 93.968 to 94.811 | 0.9 % | 210 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 93.909 | 93.884 to 94.056 | 0.2 % | 211 |  |
| decode-image/qr-unicode | boofcv | 671.449 | 670.544 to 671.693 | 0.2 % | 148 |  |
| decode-image/qr-unicode | zxing-java | 276.374 | 275.958 to 286.599 | 3.9 % | 354 |  |
| encode/qr-wifi | featherqr-jit | 3.892 | 3.882 to 3.893 | 0.3 % | 5099 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.881 | 3.880 to 3.882 | 0.0 % | 5102 |  |
| encode/qr-wifi | featherqr-aot-default | 3.955 | 3.948 to 3.959 | 0.3 % | 5001 |  |
| encode/qr-wifi | fast_qr-default | 53.059 | 53.056 to 53.081 | 0.0 % | 375 |  |
| encode/qr-wifi | zxingcpp-default | 101.023 | 100.840 to 101.210 | 0.4 % | 197 |  |
| encode/qr-wifi | zint-default | 68.702 | 68.466 to 68.920 | 0.7 % | 290 |  |
| encode/qr-wifi | zxingcpp-net | 104.269 | 104.191 to 104.647 | 0.4 % | 190 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.083 | 104.076 to 104.467 | 0.4 % | 190 |  |
| encode/qr-wifi | zxing-java | 121.249 | 119.577 to 122.159 | 2.1 % | 817 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.700 | 0.698 to 0.701 | 0.4 % | 26776 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.702 | 0.700 to 0.707 | 1.0 % | 26759 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.750 | 0.745 to 0.750 | 0.7 % | 25571 |  |
| decode-matrix/qr-wifi | rqrr-default | 87.154 | 87.054 to 87.271 | 0.2 % | 229 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.970 | 7.963 to 7.989 | 0.3 % | 2499 |  |
| decode-matrix/qr-wifi | zxing-java | 30.590 | 30.569 to 30.631 | 0.2 % | 3262 |  |
| decode-image/qr-wifi | featherqr-jit | 24.205 | 24.163 to 24.336 | 0.7 % | 819 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 24.195 | 24.139 to 24.214 | 0.3 % | 826 |  |
| decode-image/qr-wifi | featherqr-aot-default | 26.824 | 26.681 to 26.850 | 0.6 % | 743 |  |
| decode-image/qr-wifi | rqrr-default | 2828.916 | 2828.690 to 2829.409 | 0.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 76.565 | 76.560 to 76.624 | 0.1 % | 260 |  |
| decode-image/qr-wifi | zxingcpp-net | 79.556 | 79.530 to 79.810 | 0.4 % | 250 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 80.082 | 79.806 to 80.354 | 0.7 % | 248 |  |
| decode-image/qr-wifi | boofcv | 574.158 | 569.388 to 574.821 | 0.9 % | 174 |  |
| decode-image/qr-wifi | zxing-java | 221.889 | 217.422 to 228.029 | 4.8 % | 445 |  |
| encode/microqr-numeric | featherqr-jit | 0.289 | 0.288 to 0.291 | 0.9 % | 62769 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.289 | 0.288 to 0.291 | 1.1 % | 62590 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.303 | 0.303 to 0.303 | 0.1 % | 60370 |  |
| encode/microqr-numeric | zxingcpp-default | 5.233 | 5.232 to 5.242 | 0.2 % | 3764 |  |
| encode/microqr-numeric | zint-default | 1.805 | 1.802 to 1.818 | 0.9 % | 10831 |  |
| encode/microqr-numeric | zxingcpp-net | 5.389 | 5.386 to 5.405 | 0.4 % | 3657 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.398 | 5.387 to 5.426 | 0.7 % | 3651 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.285 | 0.284 to 0.286 | 0.4 % | 67559 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.284 | 0.283 to 0.284 | 0.6 % | 67707 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.283 | 0.283 to 0.284 | 0.4 % | 63636 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.899 | 1.893 to 1.906 | 0.7 % | 10322 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.894 | 6.876 to 6.941 | 0.9 % | 2868 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.875 | 6.872 to 6.907 | 0.5 % | 2873 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.719 | 7.709 to 7.725 | 0.2 % | 2579 |  |
| decode-image/microqr-numeric | zxingcpp-default | 24.362 | 24.356 to 24.381 | 0.1 % | 818 |  |
| decode-image/microqr-numeric | zxingcpp-net | 26.091 | 25.973 to 26.107 | 0.5 % | 763 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 26.050 | 25.968 to 26.060 | 0.4 % | 764 |  |
| decode-image/microqr-numeric | boofcv | 181.453 | 180.178 to 182.738 | 1.4 % | 538 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.360 | 0.360 to 0.361 | 0.4 % | 51299 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.361 | 0.361 to 0.362 | 0.2 % | 51357 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.374 | 0.373 to 0.374 | 0.2 % | 49690 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.095 | 6.077 to 6.113 | 0.6 % | 3245 |  |
| encode/microqr-alphanumeric | zint-default | 2.175 | 2.172 to 2.184 | 0.5 % | 9036 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.295 | 6.292 to 6.328 | 0.6 % | 3139 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.323 | 6.318 to 6.327 | 0.1 % | 3131 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.370 | 0.370 to 0.371 | 0.2 % | 52819 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.369 | 0.368 to 0.370 | 0.5 % | 52879 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.377 | 0.376 to 0.379 | 0.6 % | 48975 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.904 | 2.903 to 2.906 | 0.1 % | 6802 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.872 | 8.865 to 8.879 | 0.2 % | 2241 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.922 | 8.896 to 8.999 | 1.2 % | 2208 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.984 | 9.967 to 10.007 | 0.4 % | 1988 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 28.309 | 28.278 to 28.347 | 0.2 % | 704 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 30.139 | 30.028 to 30.169 | 0.5 % | 659 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 30.081 | 30.056 to 30.209 | 0.5 % | 659 |  |
| decode-image/microqr-alphanumeric | boofcv | 233.503 | 230.307 to 233.863 | 1.5 % | 421 |  |
| encode/microqr-byte | featherqr-jit | 0.393 | 0.393 to 0.395 | 0.4 % | 47162 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.394 | 0.393 to 0.396 | 0.5 % | 47230 |  |
| encode/microqr-byte | featherqr-aot-default | 0.406 | 0.406 to 0.406 | 0.1 % | 46003 |  |
| encode/microqr-byte | zxingcpp-default | 6.385 | 6.375 to 6.391 | 0.3 % | 3100 |  |
| encode/microqr-byte | zint-default | 2.354 | 2.349 to 2.373 | 1.0 % | 8296 |  |
| encode/microqr-byte | zxingcpp-net | 6.700 | 6.696 to 6.724 | 0.4 % | 2953 |  |
| encode/microqr-byte | zxingcpp-net-own | 6.679 | 6.671 to 6.700 | 0.4 % | 2956 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.448 | 0.447 to 0.448 | 0.3 % | 43561 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.449 | 0.448 to 0.455 | 1.5 % | 43562 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.456 | 0.455 to 0.456 | 0.1 % | 41164 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.160 | 3.156 to 3.164 | 0.2 % | 6256 |  |
| decode-image/microqr-byte | featherqr-jit | 8.565 | 8.532 to 8.600 | 0.8 % | 2319 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.523 | 8.515 to 8.542 | 0.3 % | 2335 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.642 | 9.634 to 9.643 | 0.1 % | 2066 |  |
| decode-image/microqr-byte | zxingcpp-default | 31.246 | 31.218 to 31.290 | 0.2 % | 637 |  |
| decode-image/microqr-byte | zxingcpp-net | 33.214 | 33.112 to 33.229 | 0.4 % | 600 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 33.157 | 33.117 to 33.184 | 0.2 % | 600 |  |
| decode-image/microqr-byte | boofcv | 234.967 | 233.069 to 243.969 | 4.6 % | 412 |  |
| encode/rmqr-numeric | featherqr-jit | 0.277 | 0.275 to 0.277 | 1.0 % | 66277 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.277 | 0.275 to 0.277 | 0.7 % | 66238 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.281 | 0.277 to 0.281 | 1.6 % | 64381 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.023 | 5.023 to 5.046 | 0.5 % | 3929 |  |
| encode/rmqr-numeric | zint-default | 1.594 | 1.593 to 1.612 | 1.2 % | 12182 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.339 | 5.317 to 5.359 | 0.8 % | 3680 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.346 | 5.332 to 5.393 | 1.1 % | 3676 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.256 | 0.255 to 0.258 | 1.2 % | 67821 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.256 | 0.255 to 0.258 | 1.2 % | 68081 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.281 | 0.281 to 0.281 | 0.1 % | 64275 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.627 | 2.625 to 2.627 | 0.1 % | 7507 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.520 | 8.513 to 8.535 | 0.3 % | 2325 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.529 | 8.409 to 8.568 | 1.9 % | 2328 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.560 | 9.556 to 9.574 | 0.2 % | 2083 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 38.160 | 38.111 to 38.178 | 0.2 % | 523 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 39.978 | 39.931 to 40.009 | 0.2 % | 498 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 39.952 | 39.840 to 39.991 | 0.4 % | 498 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.483 | 0.483 to 0.487 | 0.9 % | 38963 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.486 | 0.484 to 0.486 | 0.4 % | 38910 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.494 | 0.494 to 0.498 | 0.9 % | 37805 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.293 | 10.284 to 10.351 | 0.7 % | 1923 |  |
| encode/rmqr-alphanumeric | zint-default | 3.953 | 3.939 to 3.993 | 1.4 % | 4970 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 10.634 | 10.612 to 10.655 | 0.4 % | 1867 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.660 | 10.628 to 10.668 | 0.4 % | 1863 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.481 | 0.479 to 0.491 | 2.4 % | 38290 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.480 | 0.476 to 0.480 | 0.8 % | 38296 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.512 | 0.511 to 0.513 | 0.2 % | 36806 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.235 | 6.220 to 6.242 | 0.3 % | 3183 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.078 | 13.957 to 14.114 | 1.1 % | 1429 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 13.948 | 13.919 to 13.968 | 0.4 % | 1411 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.101 | 16.087 to 16.167 | 0.5 % | 1232 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 70.874 | 70.864 to 70.951 | 0.1 % | 281 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 73.396 | 73.306 to 73.431 | 0.2 % | 271 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 73.361 | 73.204 to 73.516 | 0.4 % | 271 |  |
| encode/rmqr-byte | featherqr-jit | 1.472 | 1.441 to 1.472 | 2.2 % | 13277 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.470 | 1.454 to 1.476 | 1.5 % | 13236 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.466 | 1.464 to 1.472 | 0.5 % | 13348 |  |
| encode/rmqr-byte | zxingcpp-default | 32.703 | 32.579 to 32.734 | 0.5 % | 608 |  |
| encode/rmqr-byte | zint-default | 13.711 | 13.532 to 13.900 | 2.7 % | 1439 |  |
| encode/rmqr-byte | zxingcpp-net | 33.889 | 33.750 to 34.068 | 0.9 % | 581 |  |
| encode/rmqr-byte | zxingcpp-net-own | 33.829 | 33.786 to 33.975 | 0.6 % | 584 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.342 | 1.337 to 1.342 | 0.3 % | 14447 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.337 | 1.326 to 1.345 | 1.4 % | 14465 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.384 | 1.384 to 1.385 | 0.1 % | 14135 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.855 | 23.793 to 23.873 | 0.3 % | 836 |  |
| decode-image/rmqr-byte | featherqr-jit | 38.964 | 38.427 to 39.093 | 1.7 % | 518 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 39.044 | 38.526 to 39.075 | 1.4 % | 516 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 44.778 | 44.469 to 44.791 | 0.7 % | 446 |  |
| decode-image/rmqr-byte | zxingcpp-default | 208.683 | 208.419 to 209.921 | 0.7 % | 95 |  |
| decode-image/rmqr-byte | zxingcpp-net | 217.171 | 215.540 to 217.738 | 1.0 % | 91 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 217.149 | 215.103 to 217.802 | 1.2 % | 91 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 2.818 (1.00) | 2.807 (1.00) | 2.872 (1.02) | 30.549 (10.84) | 40.478 (14.36) | 19.829 (7.04) | 43.100 (15.29) | 42.981 (15.25) | 38.101 (13.52) |  |  |
| decode-matrix/qr-numeric | 0.460 (1.00) | 0.457 (0.99) | 0.484 (1.05) |  | 3.819 (8.31) |  |  |  | 19.733 (42.94) | 19.579 (42.61) |  |
| decode-image/qr-numeric | 17.157 (1.00) | 17.218 (1.00) | 18.997 (1.11) |  | 47.932 (2.79) |  | 50.231 (2.93) | 50.200 (2.93) | 131.257 (7.65) | 2020.390 (117.76) | 410.321 (23.92) |
| encode/qr-alphanumeric | 3.212 (1.00) | 3.226 (1.00) | 3.289 (1.02) | 40.879 (12.73) | 67.265 (20.94) | 41.612 (12.96) | 70.544 (21.97) | 70.570 (21.97) | 77.486 (24.13) |  |  |
| decode-matrix/qr-alphanumeric | 0.578 (1.00) | 0.578 (1.00) | 0.609 (1.05) |  | 5.486 (9.49) |  |  |  | 28.212 (48.80) | 39.948 (69.11) |  |
| decode-image/qr-alphanumeric | 21.780 (1.00) | 21.606 (0.99) | 24.314 (1.12) |  | 62.651 (2.88) |  | 64.811 (2.98) | 65.006 (2.98) | 176.507 (8.10) | 2509.160 (115.21) | 497.376 (22.84) |
| encode/qr-url | 3.896 (1.00) | 3.890 (1.00) | 3.933 (1.01) | 53.268 (13.67) | 100.924 (25.91) | 67.221 (17.25) | 103.804 (26.65) | 103.880 (26.66) | 120.751 (31.00) |  |  |
| decode-matrix/qr-url | 0.687 (1.00) | 0.689 (1.00) | 0.729 (1.06) |  | 7.929 (11.55) |  |  |  | 17.094 (24.89) | 87.705 (127.72) |  |
| decode-image/qr-url | 25.151 (1.00) | 25.224 (1.00) | 28.048 (1.12) |  | 74.695 (2.97) |  | 77.337 (3.07) | 77.601 (3.09) | 225.011 (8.95) | 2848.916 (113.27) | 572.480 (22.76) |
| encode/qr-unicode | 4.394 (1.00) | 4.378 (1.00) | 4.532 (1.03) | 67.517 (15.37) | 143.095 (32.57) | 99.179 (22.57) | rejected | rejected | 178.201 (40.56) |  |  |
| decode-matrix/qr-unicode | 0.929 (1.00) | 0.934 (1.01) | 0.985 (1.06) |  | 10.909 (11.74) |  |  |  | 48.251 (51.93) | 167.089 (179.82) |  |
| decode-image/qr-unicode | 28.809 (1.00) | 28.717 (1.00) | 31.943 (1.11) |  | 90.635 (3.15) |  | 94.300 (3.27) | 93.909 (3.26) | 276.374 (9.59) | 3175.928 (110.24) | 671.449 (23.31) |
| encode/qr-wifi | 3.892 (1.00) | 3.881 (1.00) | 3.955 (1.02) | 53.059 (13.63) | 101.023 (25.95) | 68.702 (17.65) | 104.269 (26.79) | 104.083 (26.74) | 121.249 (31.15) |  |  |
| decode-matrix/qr-wifi | 0.700 (1.00) | 0.702 (1.00) | 0.750 (1.07) |  | 7.970 (11.39) |  |  |  | 30.590 (43.71) | 87.154 (124.53) |  |
| decode-image/qr-wifi | 24.205 (1.00) | 24.195 (1.00) | 26.824 (1.11) |  | 76.565 (3.16) |  | 79.556 (3.29) | 80.082 (3.31) | 221.889 (9.17) | 2828.916 (116.88) | 574.158 (23.72) |
| encode/microqr-numeric | 0.289 (1.00) | 0.289 (1.00) | 0.303 (1.05) |  | 5.233 (18.12) | 1.805 (6.25) | 5.389 (18.66) | 5.398 (18.69) |  |  |  |
| decode-matrix/microqr-numeric | 0.285 (1.00) | 0.284 (1.00) | 0.283 (1.00) |  | 1.899 (6.67) |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.894 (1.00) | 6.875 (1.00) | 7.719 (1.12) |  | 24.362 (3.53) |  | 26.091 (3.78) | 26.050 (3.78) |  |  | 181.453 (26.32) |
| encode/microqr-alphanumeric | 0.360 (1.00) | 0.361 (1.00) | 0.374 (1.04) |  | 6.095 (16.92) | 2.175 (6.04) | 6.295 (17.47) | 6.323 (17.55) |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.370 (1.00) | 0.369 (1.00) | 0.377 (1.02) |  | 2.904 (7.85) |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.872 (1.00) | 8.922 (1.01) | 9.984 (1.13) |  | 28.309 (3.19) |  | 30.139 (3.40) | 30.081 (3.39) |  |  | 233.503 (26.32) |
| encode/microqr-byte | 0.393 (1.00) | 0.394 (1.00) | 0.406 (1.03) |  | 6.385 (16.23) | 2.354 (5.98) | 6.700 (17.03) | 6.679 (16.97) |  |  |  |
| decode-matrix/microqr-byte | 0.448 (1.00) | 0.449 (1.00) | 0.456 (1.02) |  | 3.160 (7.05) |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.565 (1.00) | 8.523 (1.00) | 9.642 (1.13) |  | 31.246 (3.65) |  | 33.214 (3.88) | 33.157 (3.87) |  |  | 234.967 (27.43) |
| encode/rmqr-numeric | 0.277 (1.00) | 0.277 (1.00) | 0.281 (1.02) |  | 5.023 (18.16) | 1.594 (5.76) | 5.339 (19.31) | 5.346 (19.33) |  |  |  |
| decode-matrix/rmqr-numeric | 0.256 (1.00) | 0.256 (1.00) | 0.281 (1.10) |  | 2.627 (10.26) |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.520 (1.00) | 8.529 (1.00) | 9.560 (1.12) |  | 38.160 (4.48) |  | 39.978 (4.69) | 39.952 (4.69) |  |  |  |
| encode/rmqr-alphanumeric | 0.483 (1.00) | 0.486 (1.01) | 0.494 (1.02) |  | 10.293 (21.30) | 3.953 (8.18) | 10.634 (22.01) | 10.660 (22.06) |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.481 (1.00) | 0.480 (1.00) | 0.512 (1.06) |  | 6.235 (12.98) |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.078 (1.00) | 13.948 (0.99) | 16.101 (1.14) |  | 70.874 (5.03) |  | 73.396 (5.21) | 73.361 (5.21) |  |  |  |
| encode/rmqr-byte | 1.472 (1.00) | 1.470 (1.00) | 1.466 (1.00) |  | 32.703 (22.21) | 13.711 (9.31) | 33.889 (23.02) | 33.829 (22.98) |  |  |  |
| decode-matrix/rmqr-byte | 1.342 (1.00) | 1.337 (1.00) | 1.384 (1.03) |  | 23.855 (17.78) |  |  |  |  |  |  |
| decode-image/rmqr-byte | 38.964 (1.00) | 39.044 (1.00) | 44.778 (1.15) |  | 208.683 (5.36) |  | 217.171 (5.57) | 217.149 (5.57) |  |  |  |
