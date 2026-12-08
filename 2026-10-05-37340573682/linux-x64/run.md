3 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| featherqr-jit-noavx | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | jit | vector128 vectorByteCount=16 gfni |
| featherqr-aot-default | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | nativeaot default | vector128 vectorByteCount=16 gfni |
| featherqr-aot-v3 | FeatherQR 2.0.0-preview.4 | .NET 10.0.12 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 gfni |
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
| encode/qr-numeric | featherqr-jit | 0.722 | 0.717 to 0.741 | 3.4 % | 25371 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.299 | 1.209 to 1.315 | 8.2 % | 14973 |  |
| encode/qr-numeric | featherqr-aot-default | 1.583 | 1.581 to 1.596 | 0.9 % | 12505 |  |
| encode/qr-numeric | featherqr-aot-v3 | 0.987 | 0.967 to 0.993 | 2.6 % | 19073 |  |
| encode/qr-numeric | fast_qr-default | 19.568 | 19.240 to 19.767 | 2.7 % | 994 |  |
| encode/qr-numeric | fast_qr-v3 | 18.814 | 18.701 to 19.422 | 3.8 % | 1021 |  |
| encode/qr-numeric | zxingcpp-default | 20.252 | 19.705 to 20.439 | 3.6 % | 963 |  |
| encode/qr-numeric | zxingcpp-v3 | 20.744 | 20.629 to 20.839 | 1.0 % | 932 |  |
| encode/qr-numeric | zint-default | 10.508 | 10.358 to 10.531 | 1.7 % | 1867 |  |
| encode/qr-numeric | zint-v3 | 11.154 | 10.920 to 11.166 | 2.2 % | 1754 |  |
| encode/qr-numeric | zxingcpp-net | 20.318 | 19.454 to 20.409 | 4.7 % | 934 |  |
| encode/qr-numeric | zxingcpp-net-own | 20.410 | 20.149 to 20.514 | 1.8 % | 965 |  |
| encode/qr-numeric | zxing-java | 20.147 | 20.101 to 20.352 | 1.2 % | 4698 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.288 | 0.285 to 0.297 | 4.3 % | 65865 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.315 | 0.306 to 0.320 | 4.3 % | 58384 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.341 | 0.341 to 0.351 | 3.1 % | 52668 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.296 | 0.293 to 0.299 | 2.0 % | 62375 |  |
| decode-matrix/qr-numeric | rqrr-default | 27.214 | 25.933 to 27.545 | 5.9 % | 726 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 27.230 | 27.034 to 27.411 | 1.4 % | 724 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.078 | 3.064 to 3.089 | 0.8 % | 6416 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 2.648 | 2.634 to 2.683 | 1.9 % | 7402 |  |
| decode-matrix/qr-numeric | zxing-java | 13.620 | 13.113 to 13.644 | 3.9 % | 7246 |  |
| decode-image/qr-numeric | featherqr-jit | 10.385 | 9.989 to 10.772 | 7.5 % | 1829 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 11.597 | 11.489 to 11.848 | 3.1 % | 1659 |  |
| decode-image/qr-numeric | featherqr-aot-default | 13.887 | 13.218 to 13.949 | 5.3 % | 1397 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 11.078 | 10.800 to 11.220 | 3.8 % | 1781 |  |
| decode-image/qr-numeric | rqrr-default | 2936.696 | 2917.086 to 2954.613 | 1.3 % | 6 |  |
| decode-image/qr-numeric | rqrr-v3 | 1901.608 | 1882.016 to 1905.014 | 1.2 % | 10 |  |
| decode-image/qr-numeric | zxingcpp-default | 48.251 | 48.089 to 48.289 | 0.4 % | 410 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 47.975 | 47.337 to 48.349 | 2.1 % | 407 |  |
| decode-image/qr-numeric | zxingcpp-net | 48.094 | 47.655 to 49.884 | 4.6 % | 398 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 49.418 | 49.352 to 51.003 | 3.3 % | 394 |  |
| decode-image/qr-numeric | boofcv | 292.626 | 286.775 to 293.753 | 2.4 % | 336 |  |
| decode-image/qr-numeric | zxing-java | 79.738 | 79.392 to 81.550 | 2.7 % | 1214 |  |
| encode/qr-alphanumeric | featherqr-jit | 0.972 | 0.935 to 0.986 | 5.3 % | 19865 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 1.734 | 1.688 to 1.785 | 5.6 % | 11438 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.130 | 2.045 to 2.198 | 7.2 % | 9065 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 1.266 | 1.255 to 1.295 | 3.1 % | 15257 |  |
| encode/qr-alphanumeric | fast_qr-default | 25.854 | 24.896 to 26.222 | 5.1 % | 739 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 24.986 | 24.285 to 25.561 | 5.1 % | 780 |  |
| encode/qr-alphanumeric | zxingcpp-default | 28.741 | 28.595 to 29.233 | 2.2 % | 681 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 28.857 | 28.626 to 30.185 | 5.4 % | 656 |  |
| encode/qr-alphanumeric | zint-default | 14.696 | 14.299 to 15.282 | 6.7 % | 1312 |  |
| encode/qr-alphanumeric | zint-v3 | 15.300 | 15.293 to 16.482 | 7.8 % | 1202 |  |
| encode/qr-alphanumeric | zxingcpp-net | 28.136 | 28.078 to 29.267 | 4.2 % | 681 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 28.159 | 27.530 to 29.194 | 5.9 % | 674 |  |
| encode/qr-alphanumeric | zxing-java | 28.584 | 27.172 to 29.141 | 6.9 % | 3365 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.358 | 0.347 to 0.358 | 3.1 % | 43938 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.415 | 0.385 to 0.416 | 7.6 % | 45428 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.445 | 0.423 to 0.452 | 6.6 % | 42501 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.427 | 0.398 to 0.460 | 14.4 % | 42240 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 56.586 | 55.612 to 57.081 | 2.6 % | 344 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 56.094 | 54.821 to 57.386 | 4.6 % | 347 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 4.102 | 4.050 to 4.143 | 2.3 % | 4762 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 3.775 | 3.768 to 3.795 | 0.7 % | 5244 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 19.634 | 19.604 to 19.739 | 0.7 % | 5008 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 12.869 | 12.709 to 12.985 | 2.1 % | 1545 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 14.594 | 14.237 to 14.882 | 4.4 % | 1313 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 16.749 | 16.698 to 17.469 | 4.6 % | 1113 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 13.611 | 13.153 to 13.798 | 4.7 % | 1412 |  |
| decode-image/qr-alphanumeric | rqrr-default | 3608.725 | 3491.630 to 3640.692 | 4.1 % | 5 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 2338.072 | 2335.750 to 2370.851 | 1.5 % | 8 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 62.237 | 61.160 to 62.275 | 1.8 % | 319 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 61.472 | 60.656 to 62.633 | 3.2 % | 317 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 63.176 | 62.403 to 64.186 | 2.8 % | 309 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 62.975 | 62.912 to 63.862 | 1.5 % | 313 |  |
| decode-image/qr-alphanumeric | boofcv | 342.966 | 332.023 to 354.535 | 6.6 % | 282 |  |
| decode-image/qr-alphanumeric | zxing-java | 106.518 | 100.063 to 106.537 | 6.1 % | 918 |  |
| encode/qr-url | featherqr-jit | 1.197 | 1.148 to 1.222 | 6.2 % | 15878 |  |
| encode/qr-url | featherqr-jit-noavx | 2.081 | 2.019 to 2.100 | 3.9 % | 9400 |  |
| encode/qr-url | featherqr-aot-default | 2.477 | 2.455 to 2.537 | 3.3 % | 7563 |  |
| encode/qr-url | featherqr-aot-v3 | 1.583 | 1.519 to 2.057 | 34.0 % | 9570 |  |
| encode/qr-url | fast_qr-default | 33.296 | 32.353 to 33.502 | 3.5 % | 595 |  |
| encode/qr-url | fast_qr-v3 | 32.987 | 31.359 to 33.169 | 5.5 % | 598 |  |
| encode/qr-url | zxingcpp-default | 39.875 | 39.002 to 40.074 | 2.7 % | 474 |  |
| encode/qr-url | zxingcpp-v3 | 40.300 | 39.636 to 40.324 | 1.7 % | 483 |  |
| encode/qr-url | zint-default | 20.665 | 20.049 to 20.872 | 4.0 % | 943 |  |
| encode/qr-url | zint-v3 | 21.278 | 20.580 to 21.311 | 3.4 % | 929 |  |
| encode/qr-url | zxingcpp-net | 40.097 | 38.695 to 40.763 | 5.2 % | 464 |  |
| encode/qr-url | zxingcpp-net-own | 40.607 | 39.611 to 41.685 | 5.1 % | 481 |  |
| encode/qr-url | zxing-java | 40.617 | 39.988 to 42.077 | 5.1 % | 2371 |  |
| decode-matrix/qr-url | featherqr-jit | 0.439 | 0.426 to 0.447 | 4.9 % | 42916 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.499 | 0.495 to 0.530 | 7.0 % | 36645 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.573 | 0.568 to 0.578 | 1.7 % | 32701 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.523 | 0.523 to 0.532 | 1.7 % | 35697 |  |
| decode-matrix/qr-url | rqrr-default | 127.425 | 127.148 to 127.762 | 0.5 % | 154 |  |
| decode-matrix/qr-url | rqrr-v3 | 128.956 | 126.934 to 131.250 | 3.3 % | 153 |  |
| decode-matrix/qr-url | zxingcpp-default | 5.762 | 5.600 to 5.773 | 3.0 % | 3455 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 5.398 | 5.351 to 5.461 | 2.0 % | 3630 |  |
| decode-matrix/qr-url | zxing-java | 12.870 | 12.841 to 13.069 | 1.8 % | 7573 |  |
| decode-image/qr-url | featherqr-jit | 15.242 | 14.942 to 15.401 | 3.0 % | 1240 |  |
| decode-image/qr-url | featherqr-jit-noavx | 16.819 | 16.739 to 17.369 | 3.7 % | 1109 |  |
| decode-image/qr-url | featherqr-aot-default | 20.050 | 20.048 to 20.159 | 0.6 % | 974 |  |
| decode-image/qr-url | featherqr-aot-v3 | 15.706 | 15.625 to 15.847 | 1.4 % | 1220 |  |
| decode-image/qr-url | rqrr-default | 3968.254 | 3952.236 to 3981.035 | 0.7 % | 4 |  |
| decode-image/qr-url | rqrr-v3 | 2664.372 | 2632.497 to 2750.901 | 4.4 % | 7 |  |
| decode-image/qr-url | zxingcpp-default | 72.833 | 72.649 to 75.128 | 3.4 % | 262 |  |
| decode-image/qr-url | zxingcpp-v3 | 72.327 | 72.256 to 72.567 | 0.4 % | 267 |  |
| decode-image/qr-url | zxingcpp-net | 75.520 | 74.888 to 75.790 | 1.2 % | 260 |  |
| decode-image/qr-url | zxingcpp-net-own | 74.738 | 74.371 to 76.824 | 3.3 % | 260 |  |
| decode-image/qr-url | boofcv | 392.452 | 389.509 to 399.702 | 2.6 % | 248 |  |
| decode-image/qr-url | zxing-java | 133.800 | 130.757 to 142.627 | 8.9 % | 707 |  |
| encode/qr-unicode | featherqr-jit | 1.312 | 1.297 to 1.387 | 6.9 % | 14408 |  |
| encode/qr-unicode | featherqr-jit-noavx | 2.493 | 2.445 to 2.542 | 3.9 % | 7631 |  |
| encode/qr-unicode | featherqr-aot-default | 2.991 | 2.944 to 3.036 | 3.1 % | 6585 |  |
| encode/qr-unicode | featherqr-aot-v3 | 1.678 | 1.645 to 1.699 | 3.2 % | 11885 |  |
| encode/qr-unicode | fast_qr-default | 43.016 | 42.618 to 43.617 | 2.3 % | 465 |  |
| encode/qr-unicode | fast_qr-v3 | 41.911 | 41.832 to 42.784 | 2.3 % | 458 |  |
| encode/qr-unicode | zxingcpp-default | 59.315 | 58.127 to 59.524 | 2.4 % | 305 |  |
| encode/qr-unicode | zxingcpp-v3 | 60.397 | 59.234 to 60.407 | 1.9 % | 322 |  |
| encode/qr-unicode | zint-default | 28.666 | 28.564 to 29.887 | 4.6 % | 679 |  |
| encode/qr-unicode | zint-v3 | 30.785 | 30.414 to 31.071 | 2.1 % | 630 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-java | 59.560 | 58.872 to 63.084 | 7.1 % | 1552 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.576 | 0.571 to 0.598 | 4.7 % | 30829 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.682 | 0.666 to 0.696 | 4.5 % | 26592 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.803 | 0.775 to 0.804 | 3.6 % | 24144 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 0.686 | 0.670 to 0.702 | 4.7 % | 27403 |  |
| decode-matrix/qr-unicode | rqrr-default | 234.814 | 228.017 to 238.335 | 4.4 % | 83 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 235.127 | 232.619 to 238.819 | 2.6 % | 83 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 7.363 | 7.246 to 7.388 | 1.9 % | 2706 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 7.041 | 6.997 to 7.206 | 3.0 % | 2749 |  |
| decode-matrix/qr-unicode | zxing-java | 34.504 | 33.868 to 34.917 | 3.0 % | 2834 |  |
| decode-image/qr-unicode | featherqr-jit | 16.670 | 16.542 to 16.765 | 1.3 % | 1173 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 19.190 | 19.170 to 19.465 | 1.5 % | 1022 |  |
| decode-image/qr-unicode | featherqr-aot-default | 24.039 | 23.712 to 24.407 | 2.9 % | 812 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 18.313 | 17.723 to 18.488 | 4.2 % | 1082 |  |
| decode-image/qr-unicode | rqrr-default | 4487.803 | 4353.189 to 4548.565 | 4.4 % | 4 |  |
| decode-image/qr-unicode | rqrr-v3 | 3016.244 | 3014.754 to 3096.085 | 2.7 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 88.369 | 88.067 to 89.100 | 1.2 % | 224 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 89.138 | 86.899 to 91.308 | 4.9 % | 222 |  |
| decode-image/qr-unicode | zxingcpp-net | 89.134 | 88.874 to 89.708 | 0.9 % | 219 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 88.169 | 86.490 to 88.411 | 2.2 % | 223 |  |
| decode-image/qr-unicode | boofcv | 466.898 | 463.905 to 469.821 | 1.3 % | 208 |  |
| decode-image/qr-unicode | zxing-java | 171.929 | 167.702 to 177.504 | 5.7 % | 580 |  |
| encode/qr-wifi | featherqr-jit | 1.203 | 1.196 to 1.204 | 0.7 % | 15993 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.080 | 2.000 to 2.150 | 7.2 % | 9344 |  |
| encode/qr-wifi | featherqr-aot-default | 2.444 | 2.443 to 2.479 | 1.5 % | 7900 |  |
| encode/qr-wifi | featherqr-aot-v3 | 1.508 | 1.455 to 1.513 | 3.9 % | 12783 |  |
| encode/qr-wifi | fast_qr-default | 33.562 | 33.283 to 33.878 | 1.8 % | 590 |  |
| encode/qr-wifi | fast_qr-v3 | 33.252 | 32.572 to 33.317 | 2.2 % | 581 |  |
| encode/qr-wifi | zxingcpp-default | 39.949 | 39.944 to 43.189 | 8.1 % | 463 |  |
| encode/qr-wifi | zxingcpp-v3 | 41.043 | 40.827 to 41.115 | 0.7 % | 474 |  |
| encode/qr-wifi | zint-default | 20.480 | 19.940 to 21.081 | 5.6 % | 957 |  |
| encode/qr-wifi | zint-v3 | 22.327 | 22.199 to 22.354 | 0.7 % | 888 |  |
| encode/qr-wifi | zxingcpp-net | 40.510 | 39.601 to 41.032 | 3.5 % | 489 |  |
| encode/qr-wifi | zxingcpp-net-own | 40.898 | 39.620 to 41.130 | 3.7 % | 488 |  |
| encode/qr-wifi | zxing-java | 41.161 | 40.548 to 41.770 | 3.0 % | 2359 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.435 | 0.429 to 0.452 | 5.3 % | 41493 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.530 | 0.517 to 0.535 | 3.3 % | 35565 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.582 | 0.579 to 0.590 | 1.8 % | 31979 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.535 | 0.535 to 0.554 | 3.6 % | 34737 |  |
| decode-matrix/qr-wifi | rqrr-default | 127.657 | 126.200 to 130.145 | 3.1 % | 154 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 125.271 | 125.076 to 129.480 | 3.5 % | 153 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 5.599 | 5.585 to 5.763 | 3.2 % | 3466 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 5.340 | 5.171 to 5.600 | 8.0 % | 3600 |  |
| decode-matrix/qr-wifi | zxing-java | 23.086 | 22.783 to 23.628 | 3.7 % | 4232 |  |
| decode-image/qr-wifi | featherqr-jit | 14.621 | 14.546 to 14.893 | 2.4 % | 1342 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 16.404 | 16.328 to 16.687 | 2.2 % | 1197 |  |
| decode-image/qr-wifi | featherqr-aot-default | 19.990 | 19.679 to 20.315 | 3.2 % | 973 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 15.362 | 15.274 to 15.841 | 3.7 % | 1247 |  |
| decode-image/qr-wifi | rqrr-default | 3947.800 | 3934.744 to 4042.922 | 2.7 % | 4 |  |
| decode-image/qr-wifi | rqrr-v3 | 2631.197 | 2580.431 to 2687.520 | 4.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 74.239 | 73.942 to 76.428 | 3.3 % | 264 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 73.361 | 71.941 to 75.248 | 4.5 % | 263 |  |
| decode-image/qr-wifi | zxingcpp-net | 75.289 | 75.249 to 77.670 | 3.2 % | 257 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 75.152 | 72.744 to 77.250 | 6.0 % | 253 |  |
| decode-image/qr-wifi | boofcv | 389.800 | 388.754 to 399.395 | 2.7 % | 246 |  |
| decode-image/qr-wifi | zxing-java | 132.905 | 131.727 to 138.844 | 5.4 % | 704 |  |
| encode/microqr-numeric | featherqr-jit | 0.141 | 0.134 to 0.147 | 9.9 % | 118682 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.157 | 0.153 to 0.161 | 5.5 % | 112104 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.216 | 0.210 to 0.217 | 3.4 % | 84826 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.167 | 0.165 to 0.177 | 7.1 % | 103854 |  |
| encode/microqr-numeric | zxingcpp-default | 3.819 | 3.581 to 3.834 | 6.6 % | 4922 |  |
| encode/microqr-numeric | zxingcpp-v3 | 3.850 | 3.638 to 3.855 | 5.6 % | 5019 |  |
| encode/microqr-numeric | zint-default | 1.270 | 1.246 to 1.290 | 3.5 % | 15074 |  |
| encode/microqr-numeric | zint-v3 | 1.340 | 1.331 to 1.346 | 1.1 % | 14406 |  |
| encode/microqr-numeric | zxingcpp-net | 3.848 | 3.843 to 3.998 | 4.0 % | 4929 |  |
| encode/microqr-numeric | zxingcpp-net-own | 3.892 | 3.847 to 3.985 | 3.6 % | 4930 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.176 | 0.174 to 0.177 | 1.3 % | 103827 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.200 | 0.192 to 0.212 | 10.4 % | 92968 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.205 | 0.187 to 0.211 | 11.8 % | 87834 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.180 | 0.176 to 0.195 | 10.5 % | 94442 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.424 | 1.364 to 1.450 | 6.0 % | 13580 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 1.302 | 1.250 to 1.340 | 6.9 % | 14694 |  |
| decode-image/microqr-numeric | featherqr-jit | 4.341 | 4.318 to 4.440 | 2.8 % | 4376 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 4.801 | 4.655 to 4.878 | 4.6 % | 4111 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 5.587 | 5.394 to 5.730 | 6.0 % | 3453 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 4.573 | 4.527 to 4.649 | 2.7 % | 4205 |  |
| decode-image/microqr-numeric | zxingcpp-default | 23.040 | 23.027 to 23.559 | 2.3 % | 845 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 22.869 | 22.136 to 23.520 | 6.0 % | 846 |  |
| decode-image/microqr-numeric | zxingcpp-net | 23.988 | 23.721 to 24.635 | 3.8 % | 793 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 24.041 | 23.229 to 24.580 | 5.6 % | 802 |  |
| decode-image/microqr-numeric | boofcv | 140.991 | 139.773 to 144.422 | 3.3 % | 682 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.158 | 0.156 to 0.160 | 2.9 % | 109314 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.215 | 0.202 to 0.236 | 15.9 % | 79337 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.275 | 0.270 to 0.278 | 2.9 % | 65947 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.198 | 0.188 to 0.208 | 10.0 % | 85738 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 4.453 | 4.383 to 4.471 | 2.0 % | 4300 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 4.536 | 4.433 to 4.546 | 2.5 % | 4348 |  |
| encode/microqr-alphanumeric | zint-default | 1.696 | 1.693 to 1.709 | 0.9 % | 11480 |  |
| encode/microqr-alphanumeric | zint-v3 | 1.726 | 1.667 to 1.748 | 4.7 % | 11029 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 4.703 | 4.665 to 4.764 | 2.1 % | 4182 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 4.692 | 4.607 to 4.773 | 3.5 % | 4210 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.242 | 0.236 to 0.245 | 3.8 % | 76028 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.259 | 0.258 to 0.262 | 1.5 % | 72017 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.271 | 0.266 to 0.278 | 4.4 % | 68545 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.251 | 0.246 to 0.254 | 3.1 % | 72786 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.295 | 2.240 to 2.311 | 3.1 % | 8527 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 2.232 | 2.205 to 2.328 | 5.5 % | 8571 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 5.877 | 5.869 to 6.494 | 10.6 % | 3260 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 6.244 | 6.105 to 6.441 | 5.4 % | 3042 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 7.316 | 7.299 to 7.367 | 0.9 % | 2688 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 6.191 | 6.075 to 6.231 | 2.5 % | 3157 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 26.903 | 26.165 to 27.015 | 3.2 % | 742 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 26.373 | 26.117 to 26.826 | 2.7 % | 730 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 27.665 | 27.636 to 28.555 | 3.3 % | 702 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 27.121 | 27.057 to 28.099 | 3.8 % | 690 |  |
| decode-image/microqr-alphanumeric | boofcv | 154.604 | 152.325 to 167.369 | 9.7 % | 605 |  |
| encode/microqr-byte | featherqr-jit | 0.166 | 0.158 to 0.185 | 16.2 % | 100739 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.257 | 0.252 to 0.262 | 3.9 % | 64043 |  |
| encode/microqr-byte | featherqr-aot-default | 0.313 | 0.309 to 0.319 | 3.2 % | 58135 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.206 | 0.202 to 0.215 | 6.6 % | 85490 |  |
| encode/microqr-byte | zxingcpp-default | 4.878 | 4.831 to 4.894 | 1.3 % | 3922 |  |
| encode/microqr-byte | zxingcpp-v3 | 4.881 | 4.827 to 4.901 | 1.5 % | 4003 |  |
| encode/microqr-byte | zint-default | 1.692 | 1.690 to 1.815 | 7.4 % | 10918 |  |
| encode/microqr-byte | zint-v3 | 1.808 | 1.794 to 1.822 | 1.6 % | 10559 |  |
| encode/microqr-byte | zxingcpp-net | 5.013 | 4.919 to 5.176 | 5.1 % | 3948 |  |
| encode/microqr-byte | zxingcpp-net-own | 5.051 | 4.951 to 5.117 | 3.3 % | 3700 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.303 | 0.296 to 0.304 | 2.6 % | 60112 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.325 | 0.305 to 0.338 | 10.0 % | 58512 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.339 | 0.334 to 0.344 | 2.9 % | 54946 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.320 | 0.316 to 0.328 | 3.7 % | 56602 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 2.317 | 2.256 to 2.388 | 5.7 % | 8292 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 2.174 | 2.133 to 2.285 | 7.0 % | 8611 |  |
| decode-image/microqr-byte | featherqr-jit | 5.195 | 4.970 to 5.229 | 5.0 % | 3798 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 5.775 | 5.585 to 5.893 | 5.3 % | 3384 |  |
| decode-image/microqr-byte | featherqr-aot-default | 7.004 | 6.865 to 7.040 | 2.5 % | 2780 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 5.452 | 5.436 to 5.524 | 1.6 % | 3492 |  |
| decode-image/microqr-byte | zxingcpp-default | 29.528 | 29.229 to 29.705 | 1.6 % | 669 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 29.054 | 28.802 to 29.424 | 2.1 % | 676 |  |
| decode-image/microqr-byte | zxingcpp-net | 30.850 | 30.118 to 31.218 | 3.6 % | 635 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 30.390 | 29.939 to 30.878 | 3.1 % | 636 |  |
| decode-image/microqr-byte | boofcv | 186.634 | 182.565 to 186.909 | 2.3 % | 530 |  |
| encode/rmqr-numeric | featherqr-jit | 0.151 | 0.148 to 0.158 | 6.6 % | 116569 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.161 | 0.161 to 0.163 | 1.2 % | 109897 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.168 | 0.168 to 0.169 | 0.5 % | 106583 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.153 | 0.151 to 0.158 | 4.1 % | 110225 |  |
| encode/rmqr-numeric | zxingcpp-default | 3.782 | 3.605 to 3.867 | 6.9 % | 5207 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 3.909 | 3.820 to 3.919 | 2.5 % | 5142 |  |
| encode/rmqr-numeric | zint-default | 1.155 | 1.152 to 1.207 | 4.8 % | 16293 |  |
| encode/rmqr-numeric | zint-v3 | 1.218 | 1.132 to 1.227 | 7.8 % | 16125 |  |
| encode/rmqr-numeric | zxingcpp-net | 3.917 | 3.890 to 3.987 | 2.5 % | 4971 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 4.036 | 3.741 to 4.039 | 7.4 % | 5008 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.124 | 0.122 to 0.125 | 2.5 % | 124712 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.162 | 0.161 to 0.168 | 4.5 % | 104734 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.189 | 0.178 to 0.195 | 8.9 % | 89889 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.150 | 0.147 to 0.155 | 5.6 % | 117560 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 1.956 | 1.955 to 2.046 | 4.6 % | 9656 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 1.911 | 1.904 to 1.928 | 1.2 % | 9999 |  |
| decode-image/rmqr-numeric | featherqr-jit | 5.406 | 5.319 to 5.418 | 1.8 % | 3574 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 6.051 | 5.956 to 6.079 | 2.0 % | 3178 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 7.201 | 7.114 to 7.346 | 3.2 % | 2708 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 5.658 | 5.651 to 5.750 | 1.7 % | 3472 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 36.743 | 35.740 to 36.795 | 2.9 % | 535 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 36.700 | 35.760 to 36.890 | 3.1 % | 538 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 37.806 | 37.059 to 38.005 | 2.5 % | 516 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 37.851 | 36.969 to 38.162 | 3.2 % | 525 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.255 | 0.252 to 0.258 | 2.7 % | 72105 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.302 | 0.296 to 0.304 | 2.7 % | 59051 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.320 | 0.319 to 0.327 | 2.6 % | 58231 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.277 | 0.268 to 0.278 | 3.7 % | 63288 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 7.438 | 7.407 to 7.494 | 1.2 % | 2640 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 7.320 | 7.266 to 7.374 | 1.5 % | 2637 |  |
| encode/rmqr-alphanumeric | zint-default | 2.991 | 2.952 to 3.014 | 2.1 % | 6518 |  |
| encode/rmqr-alphanumeric | zint-v3 | 3.196 | 3.117 to 3.300 | 5.7 % | 6072 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 7.635 | 7.624 to 7.854 | 3.0 % | 2548 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 7.662 | 7.639 to 7.698 | 0.8 % | 2514 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.238 | 0.237 to 0.241 | 1.6 % | 75108 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.312 | 0.310 to 0.314 | 1.3 % | 57027 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.351 | 0.351 to 0.364 | 3.7 % | 51510 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.275 | 0.268 to 0.278 | 3.3 % | 68016 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 4.298 | 4.275 to 4.330 | 1.3 % | 4504 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 4.357 | 4.323 to 4.366 | 1.0 % | 4512 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 7.971 | 7.970 to 7.983 | 0.2 % | 2470 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 9.210 | 9.086 to 9.441 | 3.8 % | 2067 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 11.772 | 11.610 to 11.774 | 1.4 % | 1597 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 8.854 | 8.823 to 8.954 | 1.5 % | 2224 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 63.101 | 62.708 to 63.940 | 2.0 % | 315 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 62.902 | 62.866 to 63.026 | 0.3 % | 311 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 64.677 | 64.373 to 64.706 | 0.5 % | 293 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 63.795 | 63.241 to 63.976 | 1.2 % | 299 |  |
| encode/rmqr-byte | featherqr-jit | 0.887 | 0.885 to 0.894 | 1.0 % | 21359 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.209 | 1.181 to 1.241 | 4.9 % | 15502 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.226 | 1.206 to 1.228 | 1.8 % | 15842 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 0.892 | 0.884 to 0.923 | 4.3 % | 20820 |  |
| encode/rmqr-byte | zxingcpp-default | 22.391 | 21.837 to 22.766 | 4.1 % | 858 |  |
| encode/rmqr-byte | zxingcpp-v3 | 22.098 | 22.013 to 22.390 | 1.7 % | 881 |  |
| encode/rmqr-byte | zint-default | 9.972 | 9.911 to 10.004 | 0.9 % | 2000 |  |
| encode/rmqr-byte | zint-v3 | 10.689 | 10.658 to 10.823 | 1.5 % | 1839 |  |
| encode/rmqr-byte | zxingcpp-net | 22.788 | 22.557 to 23.033 | 2.1 % | 853 |  |
| encode/rmqr-byte | zxingcpp-net-own | 22.609 | 22.568 to 22.781 | 0.9 % | 857 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 0.707 | 0.683 to 0.711 | 4.0 % | 26556 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 0.991 | 0.943 to 0.998 | 5.6 % | 19083 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.074 | 1.028 to 1.088 | 5.6 % | 17851 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 0.756 | 0.737 to 0.756 | 2.6 % | 24282 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 15.308 | 15.159 to 15.316 | 1.0 % | 1267 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 16.079 | 15.512 to 16.171 | 4.1 % | 1217 |  |
| decode-image/rmqr-byte | featherqr-jit | 20.730 | 20.289 to 20.865 | 2.8 % | 954 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 24.306 | 23.721 to 24.528 | 3.3 % | 812 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 32.412 | 32.345 to 32.462 | 0.4 % | 610 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 22.442 | 22.348 to 22.466 | 0.5 % | 876 |  |
| decode-image/rmqr-byte | zxingcpp-default | 181.300 | 180.828 to 181.408 | 0.3 % | 109 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 185.032 | 182.906 to 197.133 | 7.7 % | 107 |  |
| decode-image/rmqr-byte | zxingcpp-net | 183.086 | 182.738 to 183.521 | 0.4 % | 106 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 185.183 | 176.804 to 186.577 | 5.3 % | 107 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-java | rqrr-default | rqrr-v3 | boofcv |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 0.722 (1.00) | 1.299 (1.80) | 1.583 (2.19) | 0.987 (1.37) | 19.568 (27.09) | 18.814 (26.05) | 20.252 (28.04) | 20.744 (28.72) | 10.508 (14.55) | 11.154 (15.44) | 20.318 (28.13) | 20.410 (28.26) | 20.147 (27.90) |  |  |  |
| decode-matrix/qr-numeric | 0.288 (1.00) | 0.315 (1.09) | 0.341 (1.19) | 0.296 (1.03) |  |  | 3.078 (10.70) | 2.648 (9.20) |  |  |  |  | 13.620 (47.34) | 27.214 (94.59) | 27.230 (94.64) |  |
| decode-image/qr-numeric | 10.385 (1.00) | 11.597 (1.12) | 13.887 (1.34) | 11.078 (1.07) |  |  | 48.251 (4.65) | 47.975 (4.62) |  |  | 48.094 (4.63) | 49.418 (4.76) | 79.738 (7.68) | 2936.696 (282.79) | 1901.608 (183.12) | 292.626 (28.18) |
| encode/qr-alphanumeric | 0.972 (1.00) | 1.734 (1.78) | 2.130 (2.19) | 1.266 (1.30) | 25.854 (26.61) | 24.986 (25.72) | 28.741 (29.58) | 28.857 (29.70) | 14.696 (15.13) | 15.300 (15.75) | 28.136 (28.96) | 28.159 (28.98) | 28.584 (29.42) |  |  |  |
| decode-matrix/qr-alphanumeric | 0.358 (1.00) | 0.415 (1.16) | 0.445 (1.24) | 0.427 (1.19) |  |  | 4.102 (11.46) | 3.775 (10.55) |  |  |  |  | 19.634 (54.85) | 56.586 (158.09) | 56.094 (156.72) |  |
| decode-image/qr-alphanumeric | 12.869 (1.00) | 14.594 (1.13) | 16.749 (1.30) | 13.611 (1.06) |  |  | 62.237 (4.84) | 61.472 (4.78) |  |  | 63.176 (4.91) | 62.975 (4.89) | 106.518 (8.28) | 3608.725 (280.41) | 2338.072 (181.68) | 342.966 (26.65) |
| encode/qr-url | 1.197 (1.00) | 2.081 (1.74) | 2.477 (2.07) | 1.583 (1.32) | 33.296 (27.81) | 32.987 (27.55) | 39.875 (33.30) | 40.300 (33.66) | 20.665 (17.26) | 21.278 (17.77) | 40.097 (33.49) | 40.607 (33.91) | 40.617 (33.92) |  |  |  |
| decode-matrix/qr-url | 0.439 (1.00) | 0.499 (1.14) | 0.573 (1.31) | 0.523 (1.19) |  |  | 5.762 (13.13) | 5.398 (12.30) |  |  |  |  | 12.870 (29.33) | 127.425 (290.40) | 128.956 (293.88) |  |
| decode-image/qr-url | 15.242 (1.00) | 16.819 (1.10) | 20.050 (1.32) | 15.706 (1.03) |  |  | 72.833 (4.78) | 72.327 (4.75) |  |  | 75.520 (4.95) | 74.738 (4.90) | 133.800 (8.78) | 3968.254 (260.35) | 2664.372 (174.80) | 392.452 (25.75) |
| encode/qr-unicode | 1.312 (1.00) | 2.493 (1.90) | 2.991 (2.28) | 1.678 (1.28) | 43.016 (32.79) | 41.911 (31.95) | 59.315 (45.22) | 60.397 (46.04) | 28.666 (21.85) | 30.785 (23.47) | rejected | rejected | 59.560 (45.40) |  |  |  |
| decode-matrix/qr-unicode | 0.576 (1.00) | 0.682 (1.18) | 0.803 (1.39) | 0.686 (1.19) |  |  | 7.363 (12.78) | 7.041 (12.22) |  |  |  |  | 34.504 (59.90) | 234.814 (407.62) | 235.127 (408.16) |  |
| decode-image/qr-unicode | 16.670 (1.00) | 19.190 (1.15) | 24.039 (1.44) | 18.313 (1.10) |  |  | 88.369 (5.30) | 89.138 (5.35) |  |  | 89.134 (5.35) | 88.169 (5.29) | 171.929 (10.31) | 4487.803 (269.22) | 3016.244 (180.94) | 466.898 (28.01) |
| encode/qr-wifi | 1.203 (1.00) | 2.080 (1.73) | 2.444 (2.03) | 1.508 (1.25) | 33.562 (27.89) | 33.252 (27.64) | 39.949 (33.20) | 41.043 (34.11) | 20.480 (17.02) | 22.327 (18.56) | 40.510 (33.67) | 40.898 (33.99) | 41.161 (34.21) |  |  |  |
| decode-matrix/qr-wifi | 0.435 (1.00) | 0.530 (1.22) | 0.582 (1.34) | 0.535 (1.23) |  |  | 5.599 (12.86) | 5.340 (12.26) |  |  |  |  | 23.086 (53.01) | 127.657 (293.13) | 125.271 (287.65) |  |
| decode-image/qr-wifi | 14.621 (1.00) | 16.404 (1.12) | 19.990 (1.37) | 15.362 (1.05) |  |  | 74.239 (5.08) | 73.361 (5.02) |  |  | 75.289 (5.15) | 75.152 (5.14) | 132.905 (9.09) | 3947.800 (270.01) | 2631.197 (179.96) | 389.800 (26.66) |
| encode/microqr-numeric | 0.141 (1.00) | 0.157 (1.11) | 0.216 (1.53) | 0.167 (1.18) |  |  | 3.819 (27.04) | 3.850 (27.25) | 1.270 (8.99) | 1.340 (9.49) | 3.848 (27.24) | 3.892 (27.56) |  |  |  |  |
| decode-matrix/microqr-numeric | 0.176 (1.00) | 0.200 (1.14) | 0.205 (1.16) | 0.180 (1.02) |  |  | 1.424 (8.11) | 1.302 (7.42) |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 4.341 (1.00) | 4.801 (1.11) | 5.587 (1.29) | 4.573 (1.05) |  |  | 23.040 (5.31) | 22.869 (5.27) |  |  | 23.988 (5.53) | 24.041 (5.54) |  |  |  | 140.991 (32.48) |
| encode/microqr-alphanumeric | 0.158 (1.00) | 0.215 (1.37) | 0.275 (1.74) | 0.198 (1.26) |  |  | 4.453 (28.24) | 4.536 (28.77) | 1.696 (10.75) | 1.726 (10.94) | 4.703 (29.82) | 4.692 (29.75) |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.242 (1.00) | 0.259 (1.07) | 0.271 (1.12) | 0.251 (1.04) |  |  | 2.295 (9.49) | 2.232 (9.23) |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 5.877 (1.00) | 6.244 (1.06) | 7.316 (1.24) | 6.191 (1.05) |  |  | 26.903 (4.58) | 26.373 (4.49) |  |  | 27.665 (4.71) | 27.121 (4.62) |  |  |  | 154.604 (26.31) |
| encode/microqr-byte | 0.166 (1.00) | 0.257 (1.55) | 0.313 (1.89) | 0.206 (1.24) |  |  | 4.878 (29.42) | 4.881 (29.43) | 1.692 (10.20) | 1.808 (10.90) | 5.013 (30.23) | 5.051 (30.46) |  |  |  |  |
| decode-matrix/microqr-byte | 0.303 (1.00) | 0.325 (1.07) | 0.339 (1.12) | 0.320 (1.05) |  |  | 2.317 (7.64) | 2.174 (7.17) |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 5.195 (1.00) | 5.775 (1.11) | 7.004 (1.35) | 5.452 (1.05) |  |  | 29.528 (5.68) | 29.054 (5.59) |  |  | 30.850 (5.94) | 30.390 (5.85) |  |  |  | 186.634 (35.93) |
| encode/rmqr-numeric | 0.151 (1.00) | 0.161 (1.07) | 0.168 (1.12) | 0.153 (1.01) |  |  | 3.782 (25.08) | 3.909 (25.92) | 1.155 (7.66) | 1.218 (8.08) | 3.917 (25.97) | 4.036 (26.76) |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.124 (1.00) | 0.162 (1.31) | 0.189 (1.52) | 0.150 (1.20) |  |  | 1.956 (15.71) | 1.911 (15.35) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 5.406 (1.00) | 6.051 (1.12) | 7.201 (1.33) | 5.658 (1.05) |  |  | 36.743 (6.80) | 36.700 (6.79) |  |  | 37.806 (6.99) | 37.851 (7.00) |  |  |  |  |
| encode/rmqr-alphanumeric | 0.255 (1.00) | 0.302 (1.18) | 0.320 (1.25) | 0.277 (1.08) |  |  | 7.438 (29.12) | 7.320 (28.65) | 2.991 (11.71) | 3.196 (12.51) | 7.635 (29.89) | 7.662 (29.99) |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.238 (1.00) | 0.312 (1.31) | 0.351 (1.47) | 0.275 (1.15) |  |  | 4.298 (18.03) | 4.357 (18.27) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 7.971 (1.00) | 9.210 (1.16) | 11.772 (1.48) | 8.854 (1.11) |  |  | 63.101 (7.92) | 62.902 (7.89) |  |  | 64.677 (8.11) | 63.795 (8.00) |  |  |  |  |
| encode/rmqr-byte | 0.887 (1.00) | 1.209 (1.36) | 1.226 (1.38) | 0.892 (1.00) |  |  | 22.391 (25.24) | 22.098 (24.91) | 9.972 (11.24) | 10.689 (12.05) | 22.788 (25.69) | 22.609 (25.49) |  |  |  |  |
| decode-matrix/rmqr-byte | 0.707 (1.00) | 0.991 (1.40) | 1.074 (1.52) | 0.756 (1.07) |  |  | 15.308 (21.65) | 16.079 (22.74) |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 20.730 (1.00) | 24.306 (1.17) | 32.412 (1.56) | 22.442 (1.08) |  |  | 181.300 (8.75) | 185.032 (8.93) |  |  | 183.086 (8.83) | 185.183 (8.93) |  |  |  |  |
