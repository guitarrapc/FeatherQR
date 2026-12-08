5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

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
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.14.1 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| qrcode-v3 | qrcode 0.14.1 | rustc 1.99.0 (b940084d7 2026-09-28) | -C target-cpu=x86-64-v3 |  |
| gozxing-default | gozxing 0.1.1 | go1.27.1 | default |  |
| gozxing-v3 | gozxing 0.1.1 | go1.27.1 | GOAMD64=v3 |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.1 | default |  |
| go-qrcode-v3 | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.1 | GOAMD64=v3 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.99.0 (b940084d7 2026-09-28) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.99.0 (b940084d7 2026-09-28) | -C target-cpu=x86-64-v3 |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| quirc-v3 | quirc 1.2 | g++ 13.3.0 | -march=x86-64-v3 |  |
| boofcv | BoofCV 1.5.0 | Java 25.0.4.1+1-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.361 | 1.348 to 1.397 | 3.6 % | 13776 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.062 | 2.051 to 2.066 | 0.7 % | 9479 |  |
| encode/qr-numeric | featherqr-aot-default | 2.621 | 2.608 to 2.630 | 0.8 % | 7556 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.687 | 1.655 to 1.746 | 5.4 % | 11367 |  |
| encode/qr-numeric | fast_qr-default | 37.610 | 36.528 to 39.290 | 7.3 % | 507 |  |
| encode/qr-numeric | fast_qr-v3 | 36.720 | 36.666 to 40.443 | 10.3 % | 492 |  |
| encode/qr-numeric | zxingcpp-default | 47.064 | 46.914 to 47.880 | 2.1 % | 415 |  |
| encode/qr-numeric | zxingcpp-v3 | 49.189 | 48.342 to 49.398 | 2.1 % | 405 |  |
| encode/qr-numeric | zint-default | 22.509 | 22.408 to 22.551 | 0.6 % | 876 |  |
| encode/qr-numeric | zint-v3 | 22.847 | 22.597 to 22.880 | 1.2 % | 873 |  |
| encode/qr-numeric | zxingcpp-net | 45.236 | 44.630 to 45.446 | 1.8 % | 438 |  |
| encode/qr-numeric | zxingcpp-net-own | 44.634 | 44.625 to 45.222 | 1.3 % | 440 |  |
| encode/qr-numeric | zxing-java | 46.067 | 45.834 to 46.736 | 2.0 % | 2159 |  |
| encode/qr-numeric | libqrencode | 22.551 | 22.450 to 22.576 | 0.6 % | 880 |  |
| encode/qr-numeric | qrcode-default | 136.735 | 132.246 to 140.599 | 6.1 % | 144 |  |
| encode/qr-numeric | qrcode-v3 | 136.526 | 134.278 to 139.154 | 3.6 % | 144 |  |
| encode/qr-numeric | gozxing-default | 68.614 | 67.795 to 69.801 | 2.9 % | 288 |  |
| encode/qr-numeric | gozxing-v3 | 72.541 | 71.959 to 72.833 | 1.2 % | 273 |  |
| encode/qr-numeric | go-qrcode-default | 99.073 | 98.992 to 99.262 | 0.3 % | 200 |  |
| encode/qr-numeric | go-qrcode-v3 | 97.213 | 96.993 to 97.750 | 0.8 % | 204 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.538 | 0.522 to 0.544 | 4.0 % | 34585 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.562 | 0.556 to 0.577 | 3.8 % | 33604 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.618 | 0.615 to 0.623 | 1.4 % | 30880 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.607 | 0.604 to 0.610 | 1.0 % | 31575 |  |
| decode-matrix/qr-numeric | rqrr-default | 37.539 | 37.515 to 37.751 | 0.6 % | 527 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 37.263 | 37.212 to 37.660 | 1.2 % | 531 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 5.857 | 5.844 to 5.866 | 0.4 % | 3391 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 5.232 | 5.221 to 5.266 | 0.9 % | 3765 |  |
| decode-matrix/qr-numeric | zxing-java | 2.285 | 2.272 to 2.299 | 1.2 % | 42932 |  |
| decode-matrix/qr-numeric | quirc-default | 3.082 | 3.078 to 3.082 | 0.1 % | 6429 |  |
| decode-matrix/qr-numeric | quirc-v3 | 3.051 | 2.790 to 3.069 | 9.2 % | 6509 |  |
| decode-matrix/qr-numeric | gozxing-default | 4.927 | 4.920 to 4.964 | 0.9 % | 4003 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 4.969 | 4.961 to 5.009 | 1.0 % | 3940 |  |
| decode-image/qr-numeric | featherqr-jit | 19.026 | 18.705 to 19.088 | 2.0 % | 1046 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 22.108 | 21.878 to 22.477 | 2.7 % | 894 |  |
| decode-image/qr-numeric | featherqr-aot-default | 24.500 | 24.424 to 24.612 | 0.8 % | 811 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 19.459 | 19.364 to 19.506 | 0.7 % | 1001 |  |
| decode-image/qr-numeric | rqrr-default | 3943.296 | 3940.557 to 3952.089 | 0.3 % | 5 |  |
| decode-image/qr-numeric | rqrr-v3 | 2838.780 | 2837.240 to 2848.572 | 0.4 % | 7 |  |
| decode-image/qr-numeric | zxingcpp-default | 78.316 | 78.128 to 78.405 | 0.4 % | 254 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 79.539 | 79.221 to 79.827 | 0.8 % | 250 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.090 | 80.590 to 81.677 | 1.3 % | 244 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 80.810 | 80.731 to 81.251 | 0.6 % | 243 |  |
| decode-image/qr-numeric | boofcv | 529.475 | 528.182 to 534.977 | 1.3 % | 181 |  |
| decode-image/qr-numeric | zxing-java | 147.858 | 140.885 to 148.078 | 4.9 % | 671 |  |
| decode-image/qr-numeric | quirc-default | 696.301 | 696.100 to 697.344 | 0.2 % | 28 |  |
| decode-image/qr-numeric | quirc-v3 | 512.571 | 512.315 to 512.861 | 0.1 % | 38 |  |
| decode-image/qr-numeric | zbar | 859.944 | 858.890 to 861.032 | 0.2 % | 23 |  |
| decode-image/qr-numeric | gozxing-default | 179.825 | 178.660 to 180.265 | 0.9 % | 111 |  |
| decode-image/qr-numeric | gozxing-v3 | 178.045 | 177.764 to 178.814 | 0.6 % | 111 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.716 | 1.702 to 1.815 | 6.6 % | 11176 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.699 | 2.682 to 2.713 | 1.2 % | 7312 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.363 | 3.356 to 3.466 | 3.3 % | 5726 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 2.147 | 2.044 to 2.150 | 4.9 % | 9163 |  |
| encode/qr-alphanumeric | fast_qr-default | 49.990 | 49.493 to 51.939 | 4.9 % | 384 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 48.346 | 47.997 to 51.844 | 8.0 % | 383 |  |
| encode/qr-alphanumeric | zxingcpp-default | 67.021 | 66.884 to 68.134 | 1.9 % | 293 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 69.691 | 68.598 to 70.003 | 2.0 % | 285 |  |
| encode/qr-alphanumeric | zint-default | 32.025 | 31.974 to 32.196 | 0.7 % | 617 |  |
| encode/qr-alphanumeric | zint-v3 | 32.283 | 32.195 to 32.292 | 0.3 % | 616 |  |
| encode/qr-alphanumeric | zxingcpp-net | 62.897 | 62.796 to 64.090 | 2.1 % | 311 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 63.773 | 63.730 to 64.126 | 0.6 % | 310 |  |
| encode/qr-alphanumeric | zxing-java | 66.719 | 66.075 to 67.096 | 1.5 % | 1491 |  |
| encode/qr-alphanumeric | libqrencode | 32.043 | 31.977 to 32.062 | 0.3 % | 619 |  |
| encode/qr-alphanumeric | qrcode-default | 226.473 | 224.891 to 229.940 | 2.2 % | 87 |  |
| encode/qr-alphanumeric | qrcode-v3 | 225.769 | 223.199 to 233.925 | 4.8 % | 85 |  |
| encode/qr-alphanumeric | gozxing-default | 130.643 | 130.104 to 131.878 | 1.4 % | 152 |  |
| encode/qr-alphanumeric | gozxing-v3 | 140.494 | 139.755 to 142.490 | 1.9 % | 141 |  |
| encode/qr-alphanumeric | go-qrcode-default | 160.949 | 160.730 to 161.452 | 0.4 % | 123 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 156.489 | 154.824 to 157.086 | 1.4 % | 127 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.670 | 0.666 to 0.683 | 2.6 % | 27203 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.709 | 0.706 to 0.713 | 0.9 % | 26950 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.787 | 0.787 to 0.790 | 0.4 % | 24432 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.756 | 0.754 to 0.771 | 2.3 % | 25084 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 78.318 | 77.874 to 78.846 | 1.2 % | 253 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 78.089 | 77.963 to 78.257 | 0.4 % | 255 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 8.056 | 8.032 to 8.074 | 0.5 % | 2470 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 7.343 | 7.305 to 7.593 | 3.9 % | 2623 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.354 | 4.327 to 4.656 | 7.6 % | 21267 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 5.539 | 5.514 to 5.614 | 1.8 % | 3538 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 5.465 | 5.005 to 5.705 | 12.8 % | 3480 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 7.896 | 7.869 to 7.986 | 1.5 % | 2488 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 7.940 | 7.883 to 7.943 | 0.8 % | 2500 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 23.099 | 22.725 to 23.289 | 2.4 % | 855 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 27.728 | 27.536 to 27.916 | 1.4 % | 713 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 31.197 | 31.088 to 31.245 | 0.5 % | 634 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 24.363 | 24.233 to 24.533 | 1.2 % | 815 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4876.436 | 4866.219 to 4879.701 | 0.3 % | 4 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3539.320 | 3537.828 to 3549.486 | 0.3 % | 5 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 100.338 | 100.218 to 102.257 | 2.0 % | 195 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 102.252 | 101.905 to 102.308 | 0.4 % | 195 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 103.728 | 103.316 to 104.030 | 0.7 % | 192 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 103.543 | 103.408 to 104.745 | 1.3 % | 190 |  |
| decode-image/qr-alphanumeric | boofcv | 618.683 | 616.698 to 620.399 | 0.6 % | 153 |  |
| decode-image/qr-alphanumeric | zxing-java | 196.878 | 185.731 to 198.755 | 6.6 % | 501 |  |
| decode-image/qr-alphanumeric | quirc-default | 866.115 | 865.912 to 866.367 | 0.1 % | 22 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 643.115 | 642.154 to 643.742 | 0.2 % | 30 |  |
| decode-image/qr-alphanumeric | zbar | 1121.065 | 1120.226 to 3149.870 | 181.0 % | 6 |  |
| decode-image/qr-alphanumeric | gozxing-default | 244.091 | 242.508 to 245.758 | 1.3 % | 81 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 241.443 | 240.126 to 241.890 | 0.7 % | 82 |  |
| encode/qr-url | featherqr-jit | 2.183 | 2.148 to 2.267 | 5.4 % | 8382 |  |
| encode/qr-url | featherqr-jit-noavx | 3.269 | 3.257 to 3.330 | 2.2 % | 5966 |  |
| encode/qr-url | featherqr-aot-default | 4.126 | 4.109 to 4.140 | 0.7 % | 4752 |  |
| encode/qr-url | featherqr-aot-v3 | 2.700 | 2.570 to 2.710 | 5.2 % | 7294 |  |
| encode/qr-url | fast_qr-default | 61.616 | 61.547 to 65.199 | 5.9 % | 305 |  |
| encode/qr-url | fast_qr-v3 | 63.220 | 62.959 to 65.151 | 3.5 % | 305 |  |
| encode/qr-url | zxingcpp-default | 94.327 | 91.991 to 94.478 | 2.6 % | 210 |  |
| encode/qr-url | zxingcpp-v3 | 96.630 | 94.388 to 96.954 | 2.7 % | 205 |  |
| encode/qr-url | zint-default | 44.420 | 44.333 to 44.534 | 0.5 % | 448 |  |
| encode/qr-url | zint-v3 | 45.352 | 45.080 to 45.428 | 0.8 % | 440 |  |
| encode/qr-url | zxingcpp-net | 88.741 | 86.616 to 89.614 | 3.4 % | 221 |  |
| encode/qr-url | zxingcpp-net-own | 88.592 | 86.416 to 88.890 | 2.8 % | 224 |  |
| encode/qr-url | zxing-java | 93.346 | 92.103 to 93.830 | 1.8 % | 1030 |  |
| encode/qr-url | libqrencode | 43.631 | 43.567 to 43.679 | 0.3 % | 456 |  |
| encode/qr-url | qrcode-default | 332.593 | 330.808 to 333.471 | 0.8 % | 59 |  |
| encode/qr-url | qrcode-v3 | 330.439 | 329.952 to 331.239 | 0.4 % | 60 |  |
| encode/qr-url | gozxing-default | 243.913 | 238.187 to 244.583 | 2.6 % | 81 |  |
| encode/qr-url | gozxing-v3 | 250.303 | 248.144 to 253.623 | 2.2 % | 78 |  |
| encode/qr-url | go-qrcode-default | 286.146 | 283.869 to 287.959 | 1.4 % | 68 |  |
| encode/qr-url | go-qrcode-v3 | 270.526 | 268.816 to 271.590 | 1.0 % | 73 |  |
| decode-matrix/qr-url | featherqr-jit | 0.808 | 0.799 to 0.834 | 4.3 % | 23492 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.850 | 0.838 to 0.972 | 15.7 % | 19685 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.980 | 0.978 to 0.987 | 0.9 % | 19823 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.926 | 0.923 to 0.935 | 1.3 % | 20784 |  |
| decode-matrix/qr-url | rqrr-default | 173.803 | 173.216 to 174.722 | 0.9 % | 114 |  |
| decode-matrix/qr-url | rqrr-v3 | 173.495 | 173.119 to 173.864 | 0.4 % | 114 |  |
| decode-matrix/qr-url | zxingcpp-default | 10.868 | 10.851 to 10.915 | 0.6 % | 1827 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 10.350 | 10.326 to 10.387 | 0.6 % | 1920 |  |
| decode-matrix/qr-url | zxing-java | 9.554 | 9.422 to 9.566 | 1.5 % | 10372 |  |
| decode-matrix/qr-url | quirc-default | 7.827 | 7.822 to 7.831 | 0.1 % | 2538 |  |
| decode-matrix/qr-url | quirc-v3 | 7.729 | 7.656 to 7.799 | 1.9 % | 2550 |  |
| decode-matrix/qr-url | gozxing-default | 14.196 | 14.075 to 14.295 | 1.6 % | 1404 |  |
| decode-matrix/qr-url | gozxing-v3 | 14.082 | 14.026 to 14.183 | 1.1 % | 1412 |  |
| decode-image/qr-url | featherqr-jit | 26.458 | 26.217 to 26.698 | 1.8 % | 749 |  |
| decode-image/qr-url | featherqr-jit-noavx | 32.385 | 32.153 to 32.801 | 2.0 % | 609 |  |
| decode-image/qr-url | featherqr-aot-default | 36.052 | 36.029 to 36.229 | 0.6 % | 552 |  |
| decode-image/qr-url | featherqr-aot-v3 | 27.595 | 27.517 to 27.657 | 0.5 % | 714 |  |
| decode-image/qr-url | rqrr-default | 5380.077 | 5371.492 to 5413.439 | 0.8 % | 3 |  |
| decode-image/qr-url | rqrr-v3 | 3995.611 | 3991.678 to 4017.923 | 0.7 % | 4 |  |
| decode-image/qr-url | zxingcpp-default | 118.960 | 118.430 to 119.793 | 1.1 % | 167 |  |
| decode-image/qr-url | zxingcpp-v3 | 121.295 | 120.948 to 121.896 | 0.8 % | 163 |  |
| decode-image/qr-url | zxingcpp-net | 122.806 | 122.334 to 124.262 | 1.6 % | 160 |  |
| decode-image/qr-url | zxingcpp-net-own | 123.783 | 122.837 to 124.527 | 1.4 % | 159 |  |
| decode-image/qr-url | boofcv | 711.105 | 707.803 to 718.599 | 1.5 % | 132 |  |
| decode-image/qr-url | zxing-java | 239.902 | 236.359 to 251.704 | 6.4 % | 395 |  |
| decode-image/qr-url | quirc-default | 963.919 | 963.060 to 964.158 | 0.1 % | 20 |  |
| decode-image/qr-url | quirc-v3 | 732.453 | 732.110 to 733.378 | 0.2 % | 27 |  |
| decode-image/qr-url | zbar | 1410.527 | 1409.403 to 1411.905 | 0.2 % | 14 |  |
| decode-image/qr-url | gozxing-default | 313.329 | 310.564 to 315.293 | 1.5 % | 63 |  |
| decode-image/qr-url | gozxing-v3 | 310.051 | 307.700 to 312.061 | 1.4 % | 64 |  |
| encode/qr-unicode | featherqr-jit | 2.311 | 2.286 to 2.503 | 9.4 % | 8461 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.860 | 3.787 to 3.928 | 3.7 % | 5120 |  |
| encode/qr-unicode | featherqr-aot-default | 4.663 | 4.650 to 4.668 | 0.4 % | 4247 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.767 | 2.689 to 2.780 | 3.3 % | 7094 |  |
| encode/qr-unicode | fast_qr-default | 78.979 | 78.929 to 80.978 | 2.6 % | 246 |  |
| encode/qr-unicode | fast_qr-v3 | 78.979 | 78.709 to 82.239 | 4.5 % | 242 |  |
| encode/qr-unicode | zxingcpp-default | 184.373 | 183.966 to 186.691 | 1.5 % | 107 |  |
| encode/qr-unicode | zxingcpp-v3 | 188.535 | 187.980 to 190.864 | 1.5 % | 104 |  |
| encode/qr-unicode | zint-default | 61.658 | 61.242 to 61.898 | 1.1 % | 319 |  |
| encode/qr-unicode | zint-v3 | 63.340 | 62.903 to 64.622 | 2.7 % | 308 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 189.575 | 182.846 to 194.908 | 6.4 % | 512 |  |
| encode/qr-unicode | libqrencode | 58.540 | 58.484 to 58.583 | 0.2 % | 340 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 365.684 | 361.433 to 371.759 | 2.8 % | 54 |  |
| encode/qr-unicode | gozxing-v3 | 376.223 | 373.231 to 377.389 | 1.1 % | 52 |  |
| encode/qr-unicode | go-qrcode-default | 536.668 | 535.619 to 538.761 | 0.6 % | 36 |  |
| encode/qr-unicode | go-qrcode-v3 | 498.536 | 496.868 to 503.789 | 1.4 % | 39 |  |
| decode-matrix/qr-unicode | featherqr-jit | 1.138 | 1.114 to 1.183 | 6.1 % | 16747 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 1.214 | 1.193 to 1.214 | 1.8 % | 15774 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.366 | 1.365 to 1.380 | 1.1 % | 14311 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 1.253 | 1.249 to 1.255 | 0.5 % | 15629 |  |
| decode-matrix/qr-unicode | rqrr-default | 321.461 | 320.652 to 322.612 | 0.6 % | 62 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 321.740 | 321.058 to 322.256 | 0.4 % | 62 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 14.314 | 14.289 to 14.339 | 0.4 % | 1380 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 14.162 | 14.127 to 14.179 | 0.4 % | 1407 |  |
| decode-matrix/qr-unicode | zxing-java | 16.672 | 16.644 to 16.688 | 0.3 % | 5966 |  |
| decode-matrix/qr-unicode | quirc-default | 12.539 | 12.518 to 12.600 | 0.7 % | 1573 |  |
| decode-matrix/qr-unicode | quirc-v3 | 12.654 | 12.636 to 13.212 | 4.5 % | 1508 |  |
| decode-matrix/qr-unicode | gozxing-default | 23.584 | 23.487 to 23.642 | 0.7 % | 842 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 22.417 | 22.358 to 22.741 | 1.7 % | 890 |  |
| decode-image/qr-unicode | featherqr-jit | 29.441 | 28.884 to 29.993 | 3.8 % | 665 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 37.437 | 37.314 to 37.767 | 1.2 % | 528 |  |
| decode-image/qr-unicode | featherqr-aot-default | 42.146 | 42.075 to 42.367 | 0.7 % | 468 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 30.963 | 30.893 to 30.969 | 0.2 % | 639 |  |
| decode-image/qr-unicode | rqrr-default | 5900.384 | 5886.574 to 5909.227 | 0.4 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 4480.852 | 4470.698 to 4485.739 | 0.3 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 142.211 | 141.815 to 142.989 | 0.8 % | 139 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 146.083 | 145.506 to 146.440 | 0.6 % | 135 |  |
| decode-image/qr-unicode | zxingcpp-net | 147.326 | 146.805 to 147.817 | 0.7 % | 133 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 147.949 | 147.169 to 148.814 | 1.1 % | 133 |  |
| decode-image/qr-unicode | boofcv | 821.809 | 819.709 to 833.096 | 1.6 % | 112 |  |
| decode-image/qr-unicode | zxing-java | 298.991 | 295.295 to 314.265 | 6.3 % | 316 |  |
| decode-image/qr-unicode | quirc-default | 1035.454 | 1034.872 to 1037.488 | 0.3 % | 19 |  |
| decode-image/qr-unicode | quirc-v3 | 788.476 | 787.789 to 791.701 | 0.5 % | 25 |  |
| decode-image/qr-unicode | zbar | 1768.183 | 1766.162 to 1780.736 | 0.8 % | 11 |  |
| decode-image/qr-unicode | gozxing-default | 392.762 | 390.847 to 393.372 | 0.6 % | 50 |  |
| decode-image/qr-unicode | gozxing-v3 | 386.236 | 383.791 to 388.323 | 1.2 % | 51 |  |
| encode/qr-wifi | featherqr-jit | 2.100 | 2.035 to 2.754 | 34.2 % | 7347 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.170 | 3.162 to 3.195 | 1.0 % | 6204 |  |
| encode/qr-wifi | featherqr-aot-default | 3.992 | 3.965 to 4.060 | 2.4 % | 4872 |  |
| encode/qr-wifi | featherqr-aot-v3 | 2.509 | 2.463 to 2.573 | 4.4 % | 7650 |  |
| encode/qr-wifi | fast_qr-default | 64.279 | 62.473 to 68.306 | 9.1 % | 292 |  |
| encode/qr-wifi | fast_qr-v3 | 63.059 | 62.938 to 64.877 | 3.1 % | 307 |  |
| encode/qr-wifi | zxingcpp-default | 91.818 | 91.629 to 94.102 | 2.7 % | 209 |  |
| encode/qr-wifi | zxingcpp-v3 | 94.601 | 94.369 to 96.780 | 2.5 % | 206 |  |
| encode/qr-wifi | zint-default | 43.972 | 43.822 to 44.094 | 0.6 % | 452 |  |
| encode/qr-wifi | zint-v3 | 44.665 | 44.543 to 44.937 | 0.9 % | 443 |  |
| encode/qr-wifi | zxingcpp-net | 88.466 | 86.266 to 95.902 | 10.9 % | 207 |  |
| encode/qr-wifi | zxingcpp-net-own | 88.393 | 86.511 to 88.932 | 2.7 % | 223 |  |
| encode/qr-wifi | zxing-java | 97.064 | 95.179 to 97.688 | 2.6 % | 1022 |  |
| encode/qr-wifi | libqrencode | 43.730 | 43.511 to 43.871 | 0.8 % | 454 |  |
| encode/qr-wifi | qrcode-default | 333.120 | 330.804 to 334.735 | 1.2 % | 59 |  |
| encode/qr-wifi | qrcode-v3 | 328.840 | 326.917 to 332.010 | 1.5 % | 60 |  |
| encode/qr-wifi | gozxing-default | 240.583 | 239.106 to 243.506 | 1.8 % | 82 |  |
| encode/qr-wifi | gozxing-v3 | 249.076 | 246.941 to 249.983 | 1.2 % | 79 |  |
| encode/qr-wifi | go-qrcode-default | 285.795 | 285.004 to 289.094 | 1.4 % | 69 |  |
| encode/qr-wifi | go-qrcode-v3 | 272.533 | 270.440 to 274.879 | 1.6 % | 72 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.817 | 0.813 to 0.828 | 1.9 % | 23008 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.872 | 0.860 to 0.888 | 3.2 % | 21419 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.991 | 0.989 to 0.996 | 0.8 % | 19360 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.938 | 0.931 to 0.948 | 1.8 % | 20564 |  |
| decode-matrix/qr-wifi | rqrr-default | 173.015 | 172.478 to 173.597 | 0.6 % | 114 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 172.757 | 172.149 to 173.304 | 0.7 % | 115 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 10.857 | 10.809 to 10.932 | 1.1 % | 1824 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 10.474 | 10.453 to 10.527 | 0.7 % | 1894 |  |
| decode-matrix/qr-wifi | zxing-java | 9.534 | 9.514 to 9.546 | 0.3 % | 10359 |  |
| decode-matrix/qr-wifi | quirc-default | 8.514 | 8.504 to 8.664 | 1.9 % | 2293 |  |
| decode-matrix/qr-wifi | quirc-v3 | 8.515 | 7.813 to 8.629 | 9.6 % | 2308 |  |
| decode-matrix/qr-wifi | gozxing-default | 14.988 | 14.913 to 15.095 | 1.2 % | 1353 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 14.056 | 13.961 to 14.104 | 1.0 % | 1417 |  |
| decode-image/qr-wifi | featherqr-jit | 25.617 | 25.251 to 25.850 | 2.3 % | 773 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 31.530 | 31.123 to 31.736 | 1.9 % | 629 |  |
| decode-image/qr-wifi | featherqr-aot-default | 35.004 | 34.884 to 35.092 | 0.6 % | 568 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 26.565 | 26.501 to 26.958 | 1.7 % | 740 |  |
| decode-image/qr-wifi | rqrr-default | 5346.941 | 5340.618 to 5364.057 | 0.4 % | 3 |  |
| decode-image/qr-wifi | rqrr-v3 | 3974.260 | 3968.633 to 3980.315 | 0.3 % | 5 |  |
| decode-image/qr-wifi | zxingcpp-default | 121.569 | 121.227 to 122.635 | 1.2 % | 163 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 123.794 | 123.398 to 123.833 | 0.4 % | 160 |  |
| decode-image/qr-wifi | zxingcpp-net | 125.768 | 125.086 to 126.086 | 0.8 % | 158 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 125.538 | 125.137 to 126.308 | 0.9 % | 157 |  |
| decode-image/qr-wifi | boofcv | 712.911 | 712.413 to 715.474 | 0.4 % | 132 |  |
| decode-image/qr-wifi | zxing-java | 232.375 | 231.849 to 244.648 | 5.5 % | 405 |  |
| decode-image/qr-wifi | quirc-default | 948.830 | 948.532 to 949.744 | 0.1 % | 21 |  |
| decode-image/qr-wifi | quirc-v3 | 715.105 | 714.006 to 715.554 | 0.2 % | 27 |  |
| decode-image/qr-wifi | zbar | 1440.628 | 1438.301 to 1447.808 | 0.7 % | 13 |  |
| decode-image/qr-wifi | gozxing-default | 309.497 | 307.931 to 310.395 | 0.8 % | 64 |  |
| decode-image/qr-wifi | gozxing-v3 | 306.132 | 304.328 to 307.323 | 1.0 % | 65 |  |
| encode/microqr-numeric | featherqr-jit | 0.277 | 0.275 to 0.279 | 1.3 % | 68161 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.296 | 0.288 to 0.304 | 5.5 % | 60001 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.383 | 0.381 to 0.386 | 1.4 % | 49188 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.306 | 0.301 to 0.307 | 1.9 % | 61911 |  |
| encode/microqr-numeric | zxingcpp-default | 7.147 | 7.137 to 7.306 | 2.4 % | 2714 |  |
| encode/microqr-numeric | zxingcpp-v3 | 7.564 | 7.489 to 7.599 | 1.5 % | 2628 |  |
| encode/microqr-numeric | zint-default | 2.552 | 2.540 to 2.557 | 0.6 % | 7757 |  |
| encode/microqr-numeric | zint-v3 | 2.605 | 2.593 to 2.628 | 1.4 % | 7523 |  |
| encode/microqr-numeric | zxingcpp-net | 7.584 | 7.519 to 7.598 | 1.0 % | 2610 |  |
| encode/microqr-numeric | zxingcpp-net-own | 7.575 | 7.501 to 7.612 | 1.5 % | 2608 |  |
| encode/microqr-numeric | libqrencode | 1.642 | 1.624 to 1.652 | 1.7 % | 11928 |  |
| encode/microqr-numeric | qrcode-default | 3.789 | 3.683 to 3.962 | 7.4 % | 5018 |  |
| encode/microqr-numeric | qrcode-v3 | 3.677 | 3.653 to 3.918 | 7.2 % | 5097 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.317 | 0.316 to 0.317 | 0.6 % | 61284 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.343 | 0.340 to 0.354 | 4.2 % | 56408 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.330 | 0.329 to 0.333 | 1.1 % | 57552 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.335 | 0.334 to 0.336 | 0.8 % | 55396 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 2.584 | 2.555 to 2.688 | 5.1 % | 7393 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 2.517 | 2.503 to 2.531 | 1.1 % | 7808 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.292 | 7.282 to 7.364 | 1.1 % | 2712 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 8.564 | 8.452 to 8.646 | 2.3 % | 2263 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 9.643 | 9.609 to 9.682 | 0.8 % | 2051 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 7.645 | 7.632 to 7.662 | 0.4 % | 2575 |  |
| decode-image/microqr-numeric | zxingcpp-default | 37.528 | 37.416 to 37.587 | 0.5 % | 531 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 37.916 | 37.746 to 38.035 | 0.8 % | 524 |  |
| decode-image/microqr-numeric | zxingcpp-net | 39.502 | 39.152 to 39.602 | 1.1 % | 503 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 39.540 | 39.167 to 39.666 | 1.3 % | 497 |  |
| decode-image/microqr-numeric | boofcv | 263.682 | 259.987 to 265.285 | 2.0 % | 372 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.327 | 0.318 to 0.335 | 5.0 % | 56526 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.401 | 0.394 to 0.406 | 2.8 % | 46863 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.466 | 0.452 to 0.466 | 3.0 % | 40252 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.357 | 0.355 to 0.365 | 2.7 % | 50695 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 8.455 | 8.439 to 8.473 | 0.4 % | 2332 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 8.668 | 8.650 to 8.718 | 0.8 % | 2288 |  |
| encode/microqr-alphanumeric | zint-default | 3.081 | 3.078 to 3.092 | 0.5 % | 6442 |  |
| encode/microqr-alphanumeric | zint-v3 | 3.157 | 3.142 to 3.161 | 0.6 % | 6280 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 8.730 | 8.700 to 8.770 | 0.8 % | 2255 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 8.767 | 8.716 to 8.832 | 1.3 % | 2248 |  |
| encode/microqr-alphanumeric | libqrencode | 2.283 | 2.270 to 2.300 | 1.3 % | 8622 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.433 | 0.431 to 0.447 | 3.8 % | 45717 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.440 | 0.438 to 0.445 | 1.5 % | 42487 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.441 | 0.440 to 0.443 | 0.6 % | 42348 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.456 | 0.454 to 0.458 | 0.9 % | 41663 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 3.929 | 3.884 to 3.955 | 1.8 % | 5024 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 3.914 | 3.899 to 3.998 | 2.5 % | 4970 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 10.081 | 10.021 to 10.158 | 1.4 % | 1968 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 11.102 | 11.017 to 11.200 | 1.7 % | 1779 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 12.351 | 12.295 to 12.614 | 2.6 % | 1580 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 10.734 | 10.717 to 10.779 | 0.6 % | 1843 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 43.521 | 43.440 to 43.749 | 0.7 % | 454 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 44.268 | 44.238 to 44.339 | 0.2 % | 449 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 45.466 | 45.417 to 45.699 | 0.6 % | 435 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 45.674 | 45.418 to 46.101 | 1.5 % | 433 |  |
| decode-image/microqr-alphanumeric | boofcv | 288.673 | 287.270 to 301.358 | 4.9 % | 328 |  |
| encode/microqr-byte | featherqr-jit | 0.325 | 0.322 to 0.331 | 2.5 % | 56256 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.465 | 0.460 to 0.481 | 4.6 % | 39591 |  |
| encode/microqr-byte | featherqr-aot-default | 0.532 | 0.527 to 0.532 | 1.0 % | 35734 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.376 | 0.374 to 0.377 | 0.8 % | 50312 |  |
| encode/microqr-byte | zxingcpp-default | 9.079 | 9.050 to 9.109 | 0.6 % | 2186 |  |
| encode/microqr-byte | zxingcpp-v3 | 9.269 | 9.231 to 9.330 | 1.1 % | 2136 |  |
| encode/microqr-byte | zint-default | 3.268 | 3.262 to 3.285 | 0.7 % | 6035 |  |
| encode/microqr-byte | zint-v3 | 3.375 | 3.352 to 3.378 | 0.8 % | 5853 |  |
| encode/microqr-byte | zxingcpp-net | 9.348 | 9.328 to 9.429 | 1.1 % | 2077 |  |
| encode/microqr-byte | zxingcpp-net-own | 9.325 | 9.320 to 9.360 | 0.4 % | 2098 |  |
| encode/microqr-byte | libqrencode | 2.923 | 2.913 to 2.947 | 1.2 % | 6693 |  |
| encode/microqr-byte | qrcode-default | 6.261 | 6.092 to 7.133 | 16.6 % | 2795 |  |
| encode/microqr-byte | qrcode-v3 | 6.117 | 6.004 to 6.304 | 4.9 % | 3149 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.509 | 0.504 to 0.533 | 5.7 % | 37082 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.550 | 0.531 to 0.552 | 3.7 % | 35112 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.537 | 0.537 to 0.538 | 0.1 % | 35267 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.571 | 0.570 to 0.575 | 0.9 % | 33683 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 4.114 | 4.106 to 4.132 | 0.6 % | 4771 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 4.183 | 4.162 to 4.231 | 1.6 % | 4683 |  |
| decode-image/microqr-byte | featherqr-jit | 9.057 | 9.021 to 9.116 | 1.0 % | 2189 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 10.614 | 10.507 to 10.736 | 2.2 % | 1850 |  |
| decode-image/microqr-byte | featherqr-aot-default | 11.894 | 11.851 to 11.958 | 0.9 % | 1670 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 9.252 | 9.237 to 9.438 | 2.2 % | 2093 |  |
| decode-image/microqr-byte | zxingcpp-default | 48.169 | 48.135 to 48.241 | 0.2 % | 413 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 48.954 | 48.862 to 49.181 | 0.7 % | 406 |  |
| decode-image/microqr-byte | zxingcpp-net | 50.433 | 50.099 to 50.617 | 1.0 % | 394 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 50.253 | 50.005 to 50.847 | 1.7 % | 391 |  |
| decode-image/microqr-byte | boofcv | 340.740 | 339.006 to 342.404 | 1.0 % | 286 |  |
| encode/rmqr-numeric | featherqr-jit | 0.297 | 0.295 to 0.297 | 0.8 % | 63134 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.295 | 0.287 to 0.300 | 4.1 % | 62459 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.323 | 0.321 to 0.324 | 0.9 % | 59152 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.319 | 0.318 to 0.321 | 0.8 % | 58834 |  |
| encode/rmqr-numeric | zxingcpp-default | 7.372 | 7.353 to 7.451 | 1.3 % | 2668 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 7.612 | 7.564 to 7.675 | 1.5 % | 2559 |  |
| encode/rmqr-numeric | zint-default | 2.269 | 2.259 to 2.275 | 0.7 % | 8686 |  |
| encode/rmqr-numeric | zint-v3 | 2.326 | 2.306 to 2.331 | 1.1 % | 8480 |  |
| encode/rmqr-numeric | zxingcpp-net | 7.744 | 7.687 to 7.790 | 1.3 % | 2547 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 7.722 | 7.692 to 7.866 | 2.3 % | 2522 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.235 | 0.229 to 0.239 | 4.4 % | 67693 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.305 | 0.291 to 0.318 | 8.8 % | 54010 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.344 | 0.343 to 0.346 | 1.0 % | 53137 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.319 | 0.319 to 0.324 | 1.8 % | 57176 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 3.933 | 3.862 to 3.966 | 2.6 % | 5008 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 3.420 | 3.399 to 3.533 | 3.9 % | 5620 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.946 | 8.848 to 9.048 | 2.2 % | 2197 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 10.960 | 10.895 to 11.152 | 2.3 % | 1807 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 12.588 | 12.564 to 12.762 | 1.6 % | 1564 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 9.628 | 9.601 to 9.663 | 0.7 % | 2060 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 58.144 | 58.047 to 58.228 | 0.3 % | 342 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 58.825 | 58.786 to 58.925 | 0.2 % | 339 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 60.271 | 59.910 to 60.444 | 0.9 % | 327 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 60.244 | 59.714 to 60.833 | 1.9 % | 327 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.519 | 0.472 to 0.522 | 9.7 % | 38412 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.553 | 0.552 to 0.574 | 4.1 % | 33712 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.608 | 0.600 to 0.619 | 3.1 % | 31744 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.520 | 0.519 to 0.537 | 3.4 % | 35406 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 14.359 | 14.277 to 14.375 | 0.7 % | 1387 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 14.480 | 14.433 to 14.573 | 1.0 % | 1373 |  |
| encode/rmqr-alphanumeric | zint-default | 5.662 | 5.637 to 5.672 | 0.6 % | 3482 |  |
| encode/rmqr-alphanumeric | zint-v3 | 5.894 | 5.857 to 5.922 | 1.1 % | 3384 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 14.729 | 14.674 to 14.785 | 0.8 % | 1345 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 14.745 | 14.677 to 14.867 | 1.3 % | 1339 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.469 | 0.449 to 0.479 | 6.4 % | 37715 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.524 | 0.512 to 0.534 | 4.2 % | 34487 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.616 | 0.615 to 0.638 | 3.8 % | 29709 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.578 | 0.575 to 0.580 | 0.9 % | 32666 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 8.545 | 8.537 to 8.585 | 0.6 % | 2321 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 7.764 | 7.681 to 7.811 | 1.7 % | 2550 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.511 | 14.485 to 14.685 | 1.4 % | 1357 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 18.358 | 18.316 to 18.564 | 1.4 % | 1081 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 20.975 | 20.942 to 21.011 | 0.3 % | 941 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 15.591 | 15.501 to 15.620 | 0.8 % | 1268 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 102.944 | 102.645 to 103.252 | 0.6 % | 193 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 104.665 | 104.241 to 104.957 | 0.7 % | 190 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 105.795 | 105.465 to 106.870 | 1.3 % | 186 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 105.612 | 105.432 to 106.013 | 0.5 % | 188 |  |
| encode/rmqr-byte | featherqr-jit | 1.766 | 1.731 to 1.778 | 2.7 % | 11007 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 2.041 | 2.013 to 2.116 | 5.0 % | 9329 |  |
| encode/rmqr-byte | featherqr-aot-default | 2.078 | 2.072 to 2.080 | 0.4 % | 9422 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.758 | 1.750 to 1.799 | 2.8 % | 10942 |  |
| encode/rmqr-byte | zxingcpp-default | 42.591 | 42.500 to 42.724 | 0.5 % | 467 |  |
| encode/rmqr-byte | zxingcpp-v3 | 42.892 | 42.819 to 43.254 | 1.0 % | 453 |  |
| encode/rmqr-byte | zint-default | 19.530 | 19.456 to 19.602 | 0.7 % | 1017 |  |
| encode/rmqr-byte | zint-v3 | 20.488 | 20.478 to 20.495 | 0.1 % | 970 |  |
| encode/rmqr-byte | zxingcpp-net | 43.766 | 43.667 to 43.943 | 0.6 % | 445 |  |
| encode/rmqr-byte | zxingcpp-net-own | 43.847 | 43.767 to 43.881 | 0.3 % | 439 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.420 | 1.416 to 1.436 | 1.4 % | 13070 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.644 | 1.625 to 1.685 | 3.6 % | 11435 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.805 | 1.802 to 1.814 | 0.7 % | 10868 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.585 | 1.581 to 1.594 | 0.8 % | 12239 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 30.801 | 30.773 to 30.845 | 0.2 % | 645 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 29.699 | 29.677 to 29.741 | 0.2 % | 666 |  |
| decode-image/rmqr-byte | featherqr-jit | 38.956 | 38.476 to 39.652 | 3.0 % | 505 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 51.937 | 50.935 to 52.373 | 2.8 % | 382 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 58.881 | 58.827 to 59.460 | 1.1 % | 329 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 40.815 | 40.722 to 41.213 | 1.2 % | 479 |  |
| decode-image/rmqr-byte | zxingcpp-default | 306.361 | 305.543 to 307.123 | 0.5 % | 65 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 313.910 | 313.598 to 314.011 | 0.1 % | 63 |  |
| decode-image/rmqr-byte | zxingcpp-net | 314.268 | 313.399 to 316.846 | 1.1 % | 63 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 314.318 | 312.654 to 317.388 | 1.5 % | 63 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.361 (1.00) | 2.062 (1.51) | 2.621 (1.93) | 1.687 (1.24) | 37.610 (27.62) | 36.720 (26.97) | 47.064 (34.57) | 49.189 (36.13) | 22.509 (16.53) | 22.847 (16.78) | 45.236 (33.23) | 44.634 (32.78) | 46.067 (33.84) | 22.551 (16.56) | 136.735 (100.43) | 136.526 (100.28) | 68.614 (50.40) | 72.541 (53.28) | 99.073 (72.77) | 97.213 (71.40) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.538 (1.00) | 0.562 (1.04) | 0.618 (1.15) | 0.607 (1.13) |  |  | 5.857 (10.89) | 5.232 (9.73) |  |  |  |  | 2.285 (4.25) |  |  |  | 4.927 (9.16) | 4.969 (9.24) |  |  | 37.539 (69.79) | 37.263 (69.28) | 3.082 (5.73) | 3.051 (5.67) |  |  |
| decode-image/qr-numeric | 19.026 (1.00) | 22.108 (1.16) | 24.500 (1.29) | 19.459 (1.02) |  |  | 78.316 (4.12) | 79.539 (4.18) |  |  | 81.090 (4.26) | 80.810 (4.25) | 147.858 (7.77) |  |  |  | 179.825 (9.45) | 178.045 (9.36) |  |  | 3943.296 (207.26) | 2838.780 (149.20) | 696.301 (36.60) | 512.571 (26.94) | 529.475 (27.83) | 859.944 (45.20) |
| encode/qr-alphanumeric | 1.716 (1.00) | 2.699 (1.57) | 3.363 (1.96) | 2.147 (1.25) | 49.990 (29.14) | 48.346 (28.18) | 67.021 (39.06) | 69.691 (40.62) | 32.025 (18.67) | 32.283 (18.82) | 62.897 (36.66) | 63.773 (37.17) | 66.719 (38.89) | 32.043 (18.68) | 226.473 (131.99) | 225.769 (131.58) | 130.643 (76.14) | 140.494 (81.88) | 160.949 (93.81) | 156.489 (91.21) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.670 (1.00) | 0.709 (1.06) | 0.787 (1.18) | 0.756 (1.13) |  |  | 8.056 (12.02) | 7.343 (10.96) |  |  |  |  | 4.354 (6.50) |  |  |  | 7.896 (11.79) | 7.940 (11.85) |  |  | 78.318 (116.90) | 78.089 (116.56) | 5.539 (8.27) | 5.465 (8.16) |  |  |
| decode-image/qr-alphanumeric | 23.099 (1.00) | 27.728 (1.20) | 31.197 (1.35) | 24.363 (1.05) |  |  | 100.338 (4.34) | 102.252 (4.43) |  |  | 103.728 (4.49) | 103.543 (4.48) | 196.878 (8.52) |  |  |  | 244.091 (10.57) | 241.443 (10.45) |  |  | 4876.436 (211.11) | 3539.320 (153.22) | 866.115 (37.50) | 643.115 (27.84) | 618.683 (26.78) | 1121.065 (48.53) |
| encode/qr-url | 2.183 (1.00) | 3.269 (1.50) | 4.126 (1.89) | 2.700 (1.24) | 61.616 (28.23) | 63.220 (28.96) | 94.327 (43.22) | 96.630 (44.27) | 44.420 (20.35) | 45.352 (20.78) | 88.741 (40.66) | 88.592 (40.59) | 93.346 (42.77) | 43.631 (19.99) | 332.593 (152.38) | 330.439 (151.39) | 243.913 (111.75) | 250.303 (114.68) | 286.146 (131.10) | 270.526 (123.94) |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.808 (1.00) | 0.850 (1.05) | 0.980 (1.21) | 0.926 (1.14) |  |  | 10.868 (13.44) | 10.350 (12.80) |  |  |  |  | 9.554 (11.82) |  |  |  | 14.196 (17.56) | 14.082 (17.42) |  |  | 173.803 (214.98) | 173.495 (214.60) | 7.827 (9.68) | 7.729 (9.56) |  |  |
| decode-image/qr-url | 26.458 (1.00) | 32.385 (1.22) | 36.052 (1.36) | 27.595 (1.04) |  |  | 118.960 (4.50) | 121.295 (4.58) |  |  | 122.806 (4.64) | 123.783 (4.68) | 239.902 (9.07) |  |  |  | 313.329 (11.84) | 310.051 (11.72) |  |  | 5380.077 (203.34) | 3995.611 (151.02) | 963.919 (36.43) | 732.453 (27.68) | 711.105 (26.88) | 1410.527 (53.31) |
| encode/qr-unicode | 2.311 (1.00) | 3.860 (1.67) | 4.663 (2.02) | 2.767 (1.20) | 78.979 (34.17) | 78.979 (34.17) | 184.373 (79.77) | 188.535 (81.57) | 61.658 (26.68) | 63.340 (27.40) | rejected | rejected | 189.575 (82.02) | 58.540 (25.33) | rejected | rejected | 365.684 (158.21) | 376.223 (162.77) | 536.668 (232.18) | 498.536 (215.69) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 1.138 (1.00) | 1.214 (1.07) | 1.366 (1.20) | 1.253 (1.10) |  |  | 14.314 (12.58) | 14.162 (12.45) |  |  |  |  | 16.672 (14.65) |  |  |  | 23.584 (20.73) | 22.417 (19.70) |  |  | 321.461 (282.53) | 321.740 (282.77) | 12.539 (11.02) | 12.654 (11.12) |  |  |
| decode-image/qr-unicode | 29.441 (1.00) | 37.437 (1.27) | 42.146 (1.43) | 30.963 (1.05) |  |  | 142.211 (4.83) | 146.083 (4.96) |  |  | 147.326 (5.00) | 147.949 (5.03) | 298.991 (10.16) |  |  |  | 392.762 (13.34) | 386.236 (13.12) |  |  | 5900.384 (200.42) | 4480.852 (152.20) | 1035.454 (35.17) | 788.476 (26.78) | 821.809 (27.91) | 1768.183 (60.06) |
| encode/qr-wifi | 2.100 (1.00) | 3.170 (1.51) | 3.992 (1.90) | 2.509 (1.19) | 64.279 (30.61) | 63.059 (30.03) | 91.818 (43.73) | 94.601 (45.05) | 43.972 (20.94) | 44.665 (21.27) | 88.466 (42.13) | 88.393 (42.09) | 97.064 (46.22) | 43.730 (20.83) | 333.120 (158.64) | 328.840 (156.60) | 240.583 (114.57) | 249.076 (118.62) | 285.795 (136.10) | 272.533 (129.79) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.817 (1.00) | 0.872 (1.07) | 0.991 (1.21) | 0.938 (1.15) |  |  | 10.857 (13.29) | 10.474 (12.82) |  |  |  |  | 9.534 (11.67) |  |  |  | 14.988 (18.35) | 14.056 (17.21) |  |  | 173.015 (211.82) | 172.757 (211.50) | 8.514 (10.42) | 8.515 (10.42) |  |  |
| decode-image/qr-wifi | 25.617 (1.00) | 31.530 (1.23) | 35.004 (1.37) | 26.565 (1.04) |  |  | 121.569 (4.75) | 123.794 (4.83) |  |  | 125.768 (4.91) | 125.538 (4.90) | 232.375 (9.07) |  |  |  | 309.497 (12.08) | 306.132 (11.95) |  |  | 5346.941 (208.72) | 3974.260 (155.14) | 948.830 (37.04) | 715.105 (27.91) | 712.911 (27.83) | 1440.628 (56.24) |
| encode/microqr-numeric | 0.277 (1.00) | 0.296 (1.07) | 0.383 (1.38) | 0.306 (1.10) |  |  | 7.147 (25.76) | 7.564 (27.27) | 2.552 (9.20) | 2.605 (9.39) | 7.584 (27.34) | 7.575 (27.30) |  | 1.642 (5.92) | 3.789 (13.66) | 3.677 (13.25) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.317 (1.00) | 0.343 (1.08) | 0.330 (1.04) | 0.335 (1.06) |  |  | 2.584 (8.16) | 2.517 (7.94) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.292 (1.00) | 8.564 (1.17) | 9.643 (1.32) | 7.645 (1.05) |  |  | 37.528 (5.15) | 37.916 (5.20) |  |  | 39.502 (5.42) | 39.540 (5.42) |  |  |  |  |  |  |  |  |  |  |  |  | 263.682 (36.16) |  |
| encode/microqr-alphanumeric | 0.327 (1.00) | 0.401 (1.23) | 0.466 (1.42) | 0.357 (1.09) |  |  | 8.455 (25.82) | 8.668 (26.47) | 3.081 (9.41) | 3.157 (9.64) | 8.730 (26.66) | 8.767 (26.77) |  | 2.283 (6.97) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.433 (1.00) | 0.440 (1.02) | 0.441 (1.02) | 0.456 (1.05) |  |  | 3.929 (9.08) | 3.914 (9.04) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 10.081 (1.00) | 11.102 (1.10) | 12.351 (1.23) | 10.734 (1.06) |  |  | 43.521 (4.32) | 44.268 (4.39) |  |  | 45.466 (4.51) | 45.674 (4.53) |  |  |  |  |  |  |  |  |  |  |  |  | 288.673 (28.63) |  |
| encode/microqr-byte | 0.325 (1.00) | 0.465 (1.43) | 0.532 (1.64) | 0.376 (1.16) |  |  | 9.079 (27.95) | 9.269 (28.53) | 3.268 (10.06) | 3.375 (10.39) | 9.348 (28.78) | 9.325 (28.71) |  | 2.923 (9.00) | 6.261 (19.28) | 6.117 (18.83) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.509 (1.00) | 0.550 (1.08) | 0.537 (1.06) | 0.571 (1.12) |  |  | 4.114 (8.09) | 4.183 (8.23) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 9.057 (1.00) | 10.614 (1.17) | 11.894 (1.31) | 9.252 (1.02) |  |  | 48.169 (5.32) | 48.954 (5.41) |  |  | 50.433 (5.57) | 50.253 (5.55) |  |  |  |  |  |  |  |  |  |  |  |  | 340.740 (37.62) |  |
| encode/rmqr-numeric | 0.297 (1.00) | 0.295 (1.00) | 0.323 (1.09) | 0.319 (1.08) |  |  | 7.372 (24.86) | 7.612 (25.67) | 2.269 (7.65) | 2.326 (7.84) | 7.744 (26.12) | 7.722 (26.04) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.235 (1.00) | 0.305 (1.30) | 0.344 (1.46) | 0.319 (1.35) |  |  | 3.933 (16.71) | 3.420 (14.53) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.946 (1.00) | 10.960 (1.23) | 12.588 (1.41) | 9.628 (1.08) |  |  | 58.144 (6.50) | 58.825 (6.58) |  |  | 60.271 (6.74) | 60.244 (6.73) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.519 (1.00) | 0.553 (1.07) | 0.608 (1.17) | 0.520 (1.00) |  |  | 14.359 (27.67) | 14.480 (27.90) | 5.662 (10.91) | 5.894 (11.36) | 14.729 (28.38) | 14.745 (28.41) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.469 (1.00) | 0.524 (1.12) | 0.616 (1.31) | 0.578 (1.23) |  |  | 8.545 (18.21) | 7.764 (16.55) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.511 (1.00) | 18.358 (1.27) | 20.975 (1.45) | 15.591 (1.07) |  |  | 102.944 (7.09) | 104.665 (7.21) |  |  | 105.795 (7.29) | 105.612 (7.28) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.766 (1.00) | 2.041 (1.16) | 2.078 (1.18) | 1.758 (1.00) |  |  | 42.591 (24.12) | 42.892 (24.29) | 19.530 (11.06) | 20.488 (11.60) | 43.766 (24.78) | 43.847 (24.83) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.420 (1.00) | 1.644 (1.16) | 1.805 (1.27) | 1.585 (1.12) |  |  | 30.801 (21.69) | 29.699 (20.92) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 38.956 (1.00) | 51.937 (1.33) | 58.881 (1.51) | 40.815 (1.05) |  |  | 306.361 (7.86) | 313.910 (8.06) |  |  | 314.268 (8.07) | 314.318 (8.07) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
