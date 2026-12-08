5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=16 gfni |
| featherqr-aot-default | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | nativeaot default | vector128 vectorByteCount=16 gfni |
| featherqr-aot-v3 | FeatherQR 2.0.0-rc.2 | .NET 10.0.15 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 gfni |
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
| encode/qr-numeric | featherqr-jit | 0.772 | 0.736 to 0.827 | 11.9 % | 23946 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.292 | 1.272 to 1.324 | 4.0 % | 14863 |  |
| encode/qr-numeric | featherqr-aot-default | 1.551 | 1.529 to 1.589 | 3.9 % | 12304 |  |
| encode/qr-numeric | featherqr-aot-v3 | 0.942 | 0.903 to 0.962 | 6.2 % | 20429 |  |
| encode/qr-numeric | fast_qr-default | 19.190 | 18.839 to 19.911 | 5.6 % | 994 |  |
| encode/qr-numeric | fast_qr-v3 | 18.815 | 18.454 to 19.214 | 4.0 % | 1031 |  |
| encode/qr-numeric | zxingcpp-default | 19.909 | 19.407 to 20.537 | 5.7 % | 953 |  |
| encode/qr-numeric | zxingcpp-v3 | 20.617 | 20.070 to 21.375 | 6.3 % | 937 |  |
| encode/qr-numeric | zint-default | 10.360 | 9.954 to 10.543 | 5.7 % | 1822 |  |
| encode/qr-numeric | zint-v3 | 10.274 | 9.966 to 10.656 | 6.7 % | 1867 |  |
| encode/qr-numeric | zxingcpp-net | 21.563 | 20.646 to 21.957 | 6.1 % | 906 |  |
| encode/qr-numeric | zxingcpp-net-own | 20.507 | 19.688 to 20.917 | 6.0 % | 956 |  |
| encode/qr-numeric | zxing-net | 22.554 | 21.622 to 22.734 | 4.9 % | 876 |  |
| encode/qr-numeric | qrcoder | 17.696 | 17.509 to 17.921 | 2.3 % | 1110 |  |
| encode/qr-numeric | qrcodegenerator | 2.472 | 2.464 to 2.557 | 3.8 % | 7692 |  |
| encode/qr-numeric | codeglyphx | 42.534 | 40.626 to 43.460 | 6.7 % | 460 |  |
| encode/qr-numeric | zxing-java | 20.110 | 19.346 to 20.285 | 4.7 % | 4830 |  |
| encode/qr-numeric | libqrencode | 11.994 | 11.902 to 12.551 | 5.4 % | 1591 |  |
| encode/qr-numeric | qrcode-default | 75.264 | 71.229 to 76.276 | 6.7 % | 262 |  |
| encode/qr-numeric | qrcode-v3 | 71.422 | 70.415 to 73.742 | 4.7 % | 266 |  |
| encode/qr-numeric | gozxing-default | 30.133 | 28.118 to 30.518 | 8.0 % | 649 |  |
| encode/qr-numeric | gozxing-v3 | 29.579 | 28.984 to 31.025 | 6.9 % | 647 |  |
| encode/qr-numeric | go-qrcode-default | 50.240 | 48.436 to 51.531 | 6.2 % | 384 |  |
| encode/qr-numeric | go-qrcode-v3 | 49.412 | 47.420 to 54.148 | 13.6 % | 367 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.276 | 0.274 to 0.293 | 6.8 % | 63484 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.318 | 0.302 to 0.322 | 6.1 % | 54088 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.335 | 0.317 to 0.340 | 7.0 % | 54376 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.308 | 0.303 to 0.318 | 4.6 % | 57244 |  |
| decode-matrix/qr-numeric | rqrr-default | 26.909 | 26.134 to 28.120 | 7.4 % | 708 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 26.947 | 26.098 to 28.376 | 8.5 % | 696 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.205 | 3.124 to 3.367 | 7.6 % | 6029 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 2.768 | 2.696 to 2.871 | 6.3 % | 6916 |  |
| decode-matrix/qr-numeric | zxing-net | 1.732 | 1.697 to 1.783 | 4.9 % | 10921 |  |
| decode-matrix/qr-numeric | codeglyphx | 2.451 | 2.406 to 2.489 | 3.4 % | 8113 |  |
| decode-matrix/qr-numeric | zxing-java | 1.525 | 1.402 to 1.620 | 14.3 % | 61008 |  |
| decode-matrix/qr-numeric | quirc-default | 1.618 | 1.557 to 1.682 | 7.7 % | 11761 |  |
| decode-matrix/qr-numeric | quirc-v3 | 1.674 | 1.554 to 1.685 | 7.9 % | 11314 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.129 | 3.016 to 3.258 | 7.7 % | 6105 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 2.777 | 2.704 to 3.115 | 14.8 % | 6236 |  |
| decode-image/qr-numeric | featherqr-jit | 11.243 | 10.558 to 11.668 | 9.9 % | 1756 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 12.388 | 12.239 to 12.838 | 4.8 % | 1563 |  |
| decode-image/qr-numeric | featherqr-aot-default | 14.478 | 13.661 to 14.803 | 7.9 % | 1334 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 11.511 | 10.943 to 11.831 | 7.7 % | 1655 |  |
| decode-image/qr-numeric | rqrr-default | 2850.411 | 2790.891 to 3056.390 | 9.3 % | 6 |  |
| decode-image/qr-numeric | rqrr-v3 | 1904.419 | 1820.812 to 1947.665 | 6.7 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 68.552 | 65.694 to 70.898 | 7.6 % | 282 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 72.451 | 68.259 to 74.203 | 8.2 % | 266 |  |
| decode-image/qr-numeric | zxingcpp-net | 54.940 | 53.012 to 58.155 | 9.4 % | 341 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 73.063 | 68.054 to 74.712 | 9.1 % | 268 |  |
| decode-image/qr-numeric | zxing-net | 125.656 | 122.570 to 131.415 | 7.0 % | 152 |  |
| decode-image/qr-numeric | codeglyphx | 242.656 | 230.090 to 250.365 | 8.4 % | 77 |  |
| decode-image/qr-numeric | boofcv | 290.193 | 282.123 to 296.544 | 5.0 % | 332 |  |
| decode-image/qr-numeric | zxing-java | 79.990 | 74.242 to 83.717 | 11.8 % | 1146 |  |
| decode-image/qr-numeric | quirc-default | 400.382 | 382.164 to 416.243 | 8.5 % | 48 |  |
| decode-image/qr-numeric | quirc-v3 | 316.978 | 300.937 to 331.656 | 9.7 % | 60 |  |
| decode-image/qr-numeric | zbar | 488.754 | 464.514 to 504.232 | 8.1 % | 39 |  |
| decode-image/qr-numeric | gozxing-default | 119.735 | 114.199 to 126.843 | 10.6 % | 161 |  |
| decode-image/qr-numeric | gozxing-v3 | 114.094 | 108.767 to 118.148 | 8.2 % | 170 |  |
| encode/qr-alphanumeric | featherqr-jit | 0.955 | 0.936 to 0.964 | 2.9 % | 19776 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 1.678 | 1.612 to 1.778 | 9.9 % | 11184 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.111 | 2.012 to 2.158 | 6.9 % | 9051 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 1.230 | 1.195 to 1.274 | 6.5 % | 15222 |  |
| encode/qr-alphanumeric | fast_qr-default | 25.997 | 24.674 to 26.492 | 7.0 % | 746 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 25.241 | 24.038 to 26.223 | 8.7 % | 751 |  |
| encode/qr-alphanumeric | zxingcpp-default | 28.418 | 27.114 to 28.809 | 6.0 % | 678 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 29.463 | 28.133 to 30.037 | 6.5 % | 654 |  |
| encode/qr-alphanumeric | zint-default | 14.940 | 14.229 to 15.112 | 5.9 % | 1288 |  |
| encode/qr-alphanumeric | zint-v3 | 14.707 | 14.144 to 15.091 | 6.4 % | 1316 |  |
| encode/qr-alphanumeric | zxingcpp-net | 30.681 | 29.692 to 32.363 | 8.7 % | 624 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 28.791 | 27.852 to 29.765 | 6.6 % | 661 |  |
| encode/qr-alphanumeric | zxing-net | 34.099 | 33.595 to 36.260 | 7.8 % | 550 |  |
| encode/qr-alphanumeric | qrcoder | 26.357 | 26.117 to 27.673 | 5.9 % | 723 |  |
| encode/qr-alphanumeric | qrcodegenerator | 3.075 | 3.000 to 3.155 | 5.0 % | 6285 |  |
| encode/qr-alphanumeric | codeglyphx | 51.207 | 49.881 to 53.525 | 7.1 % | 371 |  |
| encode/qr-alphanumeric | zxing-java | 28.771 | 28.440 to 29.343 | 3.1 % | 3367 |  |
| encode/qr-alphanumeric | libqrencode | 17.385 | 17.343 to 18.194 | 4.9 % | 1101 |  |
| encode/qr-alphanumeric | qrcode-default | 114.805 | 114.072 to 117.207 | 2.7 % | 168 |  |
| encode/qr-alphanumeric | qrcode-v3 | 111.917 | 109.769 to 116.062 | 5.6 % | 173 |  |
| encode/qr-alphanumeric | gozxing-default | 46.896 | 46.440 to 48.871 | 5.2 % | 410 |  |
| encode/qr-alphanumeric | gozxing-v3 | 47.142 | 46.538 to 49.142 | 5.5 % | 405 |  |
| encode/qr-alphanumeric | go-qrcode-default | 82.113 | 80.813 to 83.165 | 2.9 % | 233 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 82.847 | 79.468 to 84.359 | 5.9 % | 238 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.357 | 0.353 to 0.379 | 7.2 % | 50942 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.398 | 0.383 to 0.416 | 8.5 % | 45868 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.426 | 0.416 to 0.435 | 4.4 % | 42802 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.412 | 0.400 to 0.434 | 8.3 % | 45894 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 57.600 | 56.392 to 58.938 | 4.4 % | 333 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 57.276 | 55.517 to 58.250 | 4.8 % | 345 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 4.312 | 4.252 to 4.789 | 12.5 % | 4117 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 3.970 | 3.943 to 4.056 | 2.8 % | 4822 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 3.328 | 3.210 to 3.348 | 4.2 % | 5853 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 3.843 | 3.789 to 3.969 | 4.7 % | 4996 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 2.967 | 2.888 to 3.007 | 4.0 % | 33034 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.055 | 2.888 to 3.305 | 13.6 % | 6107 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 3.020 | 2.807 to 3.202 | 13.1 % | 6056 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 4.861 | 4.614 to 5.114 | 10.3 % | 3937 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 4.472 | 4.431 to 4.962 | 11.9 % | 3983 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 13.524 | 12.972 to 13.997 | 7.6 % | 1403 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 15.447 | 14.689 to 15.846 | 7.5 % | 1258 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 18.198 | 17.869 to 18.619 | 4.1 % | 1066 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 14.420 | 14.116 to 14.539 | 2.9 % | 1337 |  |
| decode-image/qr-alphanumeric | rqrr-default | 3618.491 | 3440.615 to 3759.387 | 8.8 % | 5 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 2354.916 | 2256.103 to 2410.511 | 6.6 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 59.906 | 56.329 to 60.930 | 7.7 % | 333 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 64.098 | 61.002 to 64.639 | 5.7 % | 308 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 41.693 | 40.153 to 42.164 | 4.8 % | 467 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 61.779 | 59.904 to 63.174 | 5.3 % | 302 |  |
| decode-image/qr-alphanumeric | zxing-net | 165.253 | 157.215 to 171.037 | 8.4 % | 115 |  |
| decode-image/qr-alphanumeric | codeglyphx | 308.804 | 299.742 to 316.979 | 5.6 % | 63 |  |
| decode-image/qr-alphanumeric | boofcv | 333.512 | 322.118 to 337.555 | 4.6 % | 289 |  |
| decode-image/qr-alphanumeric | zxing-java | 103.931 | 99.049 to 108.102 | 8.7 % | 907 |  |
| decode-image/qr-alphanumeric | quirc-default | 479.344 | 469.232 to 495.555 | 5.5 % | 40 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 387.575 | 373.328 to 393.175 | 5.1 % | 50 |  |
| decode-image/qr-alphanumeric | zbar | 617.749 | 607.709 to 639.137 | 5.1 % | 31 |  |
| decode-image/qr-alphanumeric | gozxing-default | 158.441 | 151.995 to 161.851 | 6.2 % | 124 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 149.051 | 143.489 to 151.228 | 5.2 % | 129 |  |
| encode/qr-url | featherqr-jit | 1.187 | 1.108 to 1.238 | 11.0 % | 15572 |  |
| encode/qr-url | featherqr-jit-noavx | 2.088 | 1.966 to 2.130 | 7.8 % | 9353 |  |
| encode/qr-url | featherqr-aot-default | 2.564 | 2.427 to 2.642 | 8.4 % | 7471 |  |
| encode/qr-url | featherqr-aot-v3 | 1.538 | 1.472 to 1.575 | 6.7 % | 12567 |  |
| encode/qr-url | fast_qr-default | 33.501 | 31.849 to 33.580 | 5.2 % | 594 |  |
| encode/qr-url | fast_qr-v3 | 32.750 | 31.183 to 33.107 | 5.9 % | 604 |  |
| encode/qr-url | zxingcpp-default | 39.756 | 38.050 to 40.550 | 6.3 % | 495 |  |
| encode/qr-url | zxingcpp-v3 | 40.245 | 39.163 to 41.312 | 5.3 % | 476 |  |
| encode/qr-url | zint-default | 20.295 | 19.456 to 20.512 | 5.2 % | 967 |  |
| encode/qr-url | zint-v3 | 19.818 | 19.559 to 21.127 | 7.9 % | 948 |  |
| encode/qr-url | zxingcpp-net | 42.392 | 40.772 to 44.078 | 7.8 % | 454 |  |
| encode/qr-url | zxingcpp-net-own | 39.398 | 39.032 to 41.044 | 5.1 % | 485 |  |
| encode/qr-url | zxing-net | 51.225 | 48.707 to 53.045 | 8.5 % | 376 |  |
| encode/qr-url | qrcoder | 39.019 | 36.957 to 39.656 | 6.9 % | 502 |  |
| encode/qr-url | qrcodegenerator | 3.230 | 3.115 to 3.355 | 7.4 % | 5881 |  |
| encode/qr-url | codeglyphx | 63.048 | 58.860 to 63.506 | 7.4 % | 305 |  |
| encode/qr-url | zxing-java | 43.113 | 39.407 to 46.359 | 16.1 % | 2145 |  |
| encode/qr-url | libqrencode | 22.671 | 21.898 to 23.651 | 7.7 % | 834 |  |
| encode/qr-url | qrcode-default | 163.645 | 155.830 to 167.130 | 6.9 % | 118 |  |
| encode/qr-url | qrcode-v3 | 159.556 | 149.985 to 161.059 | 6.9 % | 123 |  |
| encode/qr-url | gozxing-default | 72.902 | 67.316 to 74.652 | 10.1 % | 264 |  |
| encode/qr-url | gozxing-v3 | 74.534 | 69.818 to 77.802 | 10.7 % | 262 |  |
| encode/qr-url | go-qrcode-default | 145.661 | 135.842 to 148.254 | 8.5 % | 130 |  |
| encode/qr-url | go-qrcode-v3 | 146.146 | 139.777 to 151.541 | 8.0 % | 128 |  |
| decode-matrix/qr-url | featherqr-jit | 0.452 | 0.439 to 0.456 | 3.8 % | 42413 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.547 | 0.492 to 0.558 | 12.0 % | 37810 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.547 | 0.518 to 0.565 | 8.5 % | 33899 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.512 | 0.475 to 0.523 | 9.4 % | 36791 |  |
| decode-matrix/qr-url | rqrr-default | 128.181 | 121.284 to 130.439 | 7.1 % | 149 |  |
| decode-matrix/qr-url | rqrr-v3 | 128.092 | 121.636 to 130.547 | 7.0 % | 152 |  |
| decode-matrix/qr-url | zxingcpp-default | 5.884 | 5.708 to 6.261 | 9.4 % | 3183 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 5.559 | 5.288 to 5.707 | 7.5 % | 3429 |  |
| decode-matrix/qr-url | zxing-net | 7.498 | 6.905 to 7.631 | 9.7 % | 2628 |  |
| decode-matrix/qr-url | codeglyphx | 6.656 | 6.367 to 6.770 | 6.1 % | 2870 |  |
| decode-matrix/qr-url | zxing-java | 6.330 | 6.140 to 6.618 | 7.5 % | 14774 |  |
| decode-matrix/qr-url | quirc-default | 4.783 | 4.678 to 5.108 | 9.0 % | 3978 |  |
| decode-matrix/qr-url | quirc-v3 | 5.016 | 4.803 to 5.146 | 6.8 % | 3901 |  |
| decode-matrix/qr-url | gozxing-default | 9.071 | 8.561 to 9.330 | 8.5 % | 2068 |  |
| decode-matrix/qr-url | gozxing-v3 | 9.021 | 8.434 to 9.237 | 8.9 % | 2158 |  |
| decode-image/qr-url | featherqr-jit | 15.749 | 15.018 to 15.932 | 5.8 % | 1250 |  |
| decode-image/qr-url | featherqr-jit-noavx | 17.732 | 16.984 to 18.157 | 6.6 % | 1111 |  |
| decode-image/qr-url | featherqr-aot-default | 21.393 | 20.798 to 22.046 | 5.8 % | 905 |  |
| decode-image/qr-url | featherqr-aot-v3 | 16.493 | 15.813 to 16.769 | 5.8 % | 1175 |  |
| decode-image/qr-url | rqrr-default | 3974.946 | 3817.009 to 4005.349 | 4.7 % | 4 |  |
| decode-image/qr-url | rqrr-v3 | 2643.683 | 2515.433 to 2742.925 | 8.6 % | 7 |  |
| decode-image/qr-url | zxingcpp-default | 68.868 | 65.757 to 70.651 | 7.1 % | 278 |  |
| decode-image/qr-url | zxingcpp-v3 | 72.963 | 71.009 to 76.567 | 7.6 % | 261 |  |
| decode-image/qr-url | zxingcpp-net | 49.878 | 47.150 to 51.203 | 8.1 % | 385 |  |
| decode-image/qr-url | zxingcpp-net-own | 73.048 | 69.267 to 74.934 | 7.8 % | 263 |  |
| decode-image/qr-url | zxing-net | 216.339 | 204.613 to 229.022 | 11.3 % | 85 |  |
| decode-image/qr-url | codeglyphx | 390.365 | 383.984 to 418.498 | 8.8 % | 48 |  |
| decode-image/qr-url | boofcv | 379.098 | 357.764 to 385.271 | 7.3 % | 252 |  |
| decode-image/qr-url | zxing-java | 131.550 | 124.270 to 140.101 | 12.0 % | 698 |  |
| decode-image/qr-url | quirc-default | 551.364 | 526.051 to 554.821 | 5.2 % | 35 |  |
| decode-image/qr-url | quirc-v3 | 445.327 | 424.328 to 449.944 | 5.8 % | 44 |  |
| decode-image/qr-url | zbar | 806.737 | 762.615 to 822.217 | 7.4 % | 24 |  |
| decode-image/qr-url | gozxing-default | 202.366 | 193.739 to 216.816 | 11.4 % | 94 |  |
| decode-image/qr-url | gozxing-v3 | 196.052 | 184.090 to 197.549 | 6.9 % | 101 |  |
| encode/qr-unicode | featherqr-jit | 1.253 | 1.229 to 1.291 | 4.9 % | 15288 |  |
| encode/qr-unicode | featherqr-jit-noavx | 2.349 | 2.305 to 2.389 | 3.6 % | 8214 |  |
| encode/qr-unicode | featherqr-aot-default | 2.928 | 2.833 to 2.970 | 4.7 % | 6624 |  |
| encode/qr-unicode | featherqr-aot-v3 | 1.658 | 1.569 to 1.662 | 5.6 % | 11920 |  |
| encode/qr-unicode | fast_qr-default | 40.994 | 39.925 to 42.062 | 5.2 % | 473 |  |
| encode/qr-unicode | fast_qr-v3 | 40.922 | 40.130 to 41.238 | 2.7 % | 486 |  |
| encode/qr-unicode | zxingcpp-default | 58.583 | 58.084 to 62.157 | 7.0 % | 324 |  |
| encode/qr-unicode | zxingcpp-v3 | 59.575 | 58.116 to 62.865 | 8.0 % | 319 |  |
| encode/qr-unicode | zint-default | 27.811 | 27.098 to 28.432 | 4.8 % | 695 |  |
| encode/qr-unicode | zint-v3 | 28.427 | 27.059 to 29.293 | 7.9 % | 678 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 104.604 | 76.584 to 126.627 | 47.8 % | 141 |  |
| encode/qr-unicode | qrcoder | 56.765 | 55.494 to 59.648 | 7.3 % | 330 |  |
| encode/qr-unicode | qrcodegenerator | 3.966 | 3.915 to 4.038 | 3.1 % | 4838 |  |
| encode/qr-unicode | codeglyphx | 83.651 | 82.656 to 84.503 | 2.2 % | 234 |  |
| encode/qr-unicode | zxing-java | 62.103 | 57.667 to 64.145 | 10.4 % | 1536 |  |
| encode/qr-unicode | libqrencode | 30.563 | 29.319 to 31.598 | 7.5 % | 634 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 126.313 | 116.878 to 144.214 | 21.6 % | 140 |  |
| encode/qr-unicode | gozxing-v3 | 164.035 | 158.915 to 172.333 | 8.2 % | 113 |  |
| encode/qr-unicode | go-qrcode-default | 248.719 | 246.966 to 256.636 | 3.9 % | 76 |  |
| encode/qr-unicode | go-qrcode-v3 | 261.244 | 240.133 to 275.058 | 13.4 % | 72 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.556 | 0.542 to 0.589 | 8.4 % | 32533 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.696 | 0.658 to 0.715 | 8.1 % | 25485 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.729 | 0.725 to 0.767 | 5.7 % | 23264 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 0.650 | 0.642 to 0.668 | 4.1 % | 28187 |  |
| decode-matrix/qr-unicode | rqrr-default | 234.454 | 225.084 to 238.059 | 5.5 % | 83 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 235.050 | 224.840 to 237.967 | 5.6 % | 81 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 7.565 | 7.193 to 7.693 | 6.6 % | 2477 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 7.269 | 6.994 to 7.475 | 6.6 % | 2680 |  |
| decode-matrix/qr-unicode | zxing-net | 12.070 | 11.503 to 12.317 | 6.7 % | 1614 |  |
| decode-matrix/qr-unicode | codeglyphx | 9.892 | 9.584 to 10.148 | 5.7 % | 1965 |  |
| decode-matrix/qr-unicode | zxing-java | 11.614 | 11.187 to 11.857 | 5.8 % | 8233 |  |
| decode-matrix/qr-unicode | quirc-default | 7.241 | 6.944 to 7.396 | 6.2 % | 2558 |  |
| decode-matrix/qr-unicode | quirc-v3 | 7.316 | 7.092 to 7.523 | 5.9 % | 2668 |  |
| decode-matrix/qr-unicode | gozxing-default | 15.478 | 14.625 to 15.904 | 8.3 % | 1255 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 14.736 | 14.156 to 15.212 | 7.2 % | 1303 |  |
| decode-image/qr-unicode | featherqr-jit | 17.620 | 17.057 to 17.840 | 4.4 % | 1114 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 20.232 | 19.546 to 20.351 | 4.0 % | 952 |  |
| decode-image/qr-unicode | featherqr-aot-default | 24.127 | 23.082 to 24.358 | 5.3 % | 811 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 18.476 | 17.539 to 18.668 | 6.1 % | 1040 |  |
| decode-image/qr-unicode | rqrr-default | 4298.729 | 4130.953 to 4359.745 | 5.3 % | 4 |  |
| decode-image/qr-unicode | rqrr-v3 | 2976.422 | 2832.317 to 2990.080 | 5.3 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 77.738 | 77.243 to 81.995 | 6.1 % | 244 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 87.014 | 83.808 to 87.856 | 4.7 % | 228 |  |
| decode-image/qr-unicode | zxingcpp-net | 59.149 | 56.863 to 60.012 | 5.3 % | 331 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 86.183 | 82.177 to 86.805 | 5.4 % | 230 |  |
| decode-image/qr-unicode | zxing-net | 266.184 | 255.601 to 275.106 | 7.3 % | 72 |  |
| decode-image/qr-unicode | codeglyphx | 480.805 | 468.584 to 496.901 | 5.9 % | 39 |  |
| decode-image/qr-unicode | boofcv | 453.003 | 428.477 to 456.355 | 6.2 % | 215 |  |
| decode-image/qr-unicode | zxing-java | 164.233 | 162.312 to 166.262 | 2.4 % | 578 |  |
| decode-image/qr-unicode | quirc-default | 578.625 | 554.629 to 592.119 | 6.5 % | 33 |  |
| decode-image/qr-unicode | quirc-v3 | 472.990 | 461.865 to 481.499 | 4.2 % | 41 |  |
| decode-image/qr-unicode | zbar | 1023.393 | 969.442 to 1035.722 | 6.5 % | 18 |  |
| decode-image/qr-unicode | gozxing-default | 257.974 | 242.657 to 265.441 | 8.8 % | 76 |  |
| decode-image/qr-unicode | gozxing-v3 | 242.179 | 229.321 to 247.583 | 7.5 % | 81 |  |
| encode/qr-wifi | featherqr-jit | 1.170 | 1.120 to 1.202 | 7.1 % | 16431 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.007 | 1.928 to 2.055 | 6.3 % | 9585 |  |
| encode/qr-wifi | featherqr-aot-default | 2.468 | 2.342 to 2.516 | 7.1 % | 7942 |  |
| encode/qr-wifi | featherqr-aot-v3 | 1.486 | 1.413 to 1.526 | 7.6 % | 12940 |  |
| encode/qr-wifi | fast_qr-default | 31.742 | 31.648 to 33.291 | 5.2 % | 599 |  |
| encode/qr-wifi | fast_qr-v3 | 32.195 | 30.981 to 32.666 | 5.2 % | 617 |  |
| encode/qr-wifi | zxingcpp-default | 39.771 | 37.566 to 40.153 | 6.5 % | 499 |  |
| encode/qr-wifi | zxingcpp-v3 | 40.133 | 39.247 to 41.263 | 5.0 % | 487 |  |
| encode/qr-wifi | zint-default | 19.743 | 19.438 to 20.370 | 4.7 % | 964 |  |
| encode/qr-wifi | zint-v3 | 20.293 | 19.437 to 20.393 | 4.7 % | 978 |  |
| encode/qr-wifi | zxingcpp-net | 41.705 | 40.117 to 43.058 | 7.1 % | 452 |  |
| encode/qr-wifi | zxingcpp-net-own | 39.281 | 38.864 to 48.015 | 23.3 % | 427 |  |
| encode/qr-wifi | zxing-net | 51.236 | 49.643 to 52.479 | 5.5 % | 374 |  |
| encode/qr-wifi | qrcoder | 38.720 | 37.610 to 40.094 | 6.4 % | 491 |  |
| encode/qr-wifi | qrcodegenerator | 3.320 | 3.254 to 3.392 | 4.1 % | 5889 |  |
| encode/qr-wifi | codeglyphx | 62.717 | 60.045 to 64.295 | 6.8 % | 311 |  |
| encode/qr-wifi | zxing-java | 41.499 | 39.924 to 42.112 | 5.3 % | 2345 |  |
| encode/qr-wifi | libqrencode | 23.155 | 22.189 to 23.391 | 5.2 % | 859 |  |
| encode/qr-wifi | qrcode-default | 163.375 | 155.917 to 164.586 | 5.3 % | 120 |  |
| encode/qr-wifi | qrcode-v3 | 158.248 | 150.582 to 160.499 | 6.3 % | 121 |  |
| encode/qr-wifi | gozxing-default | 71.530 | 67.545 to 72.747 | 7.3 % | 268 |  |
| encode/qr-wifi | gozxing-v3 | 72.448 | 69.383 to 77.096 | 10.6 % | 259 |  |
| encode/qr-wifi | go-qrcode-default | 143.514 | 137.576 to 148.220 | 7.4 % | 133 |  |
| encode/qr-wifi | go-qrcode-v3 | 145.321 | 141.857 to 155.591 | 9.5 % | 131 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.442 | 0.431 to 0.468 | 8.4 % | 40039 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.508 | 0.488 to 0.530 | 8.3 % | 36329 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.565 | 0.536 to 0.576 | 7.2 % | 33361 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.529 | 0.515 to 0.554 | 7.4 % | 34605 |  |
| decode-matrix/qr-wifi | rqrr-default | 126.523 | 121.044 to 130.992 | 7.9 % | 151 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 125.529 | 120.852 to 130.794 | 7.9 % | 149 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 5.705 | 5.492 to 6.197 | 12.4 % | 3186 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 5.433 | 5.232 to 5.647 | 7.6 % | 3558 |  |
| decode-matrix/qr-wifi | zxing-net | 7.186 | 6.826 to 7.582 | 10.5 % | 2642 |  |
| decode-matrix/qr-wifi | codeglyphx | 5.901 | 5.631 to 6.134 | 8.5 % | 3245 |  |
| decode-matrix/qr-wifi | zxing-java | 6.472 | 6.077 to 6.702 | 9.7 % | 14541 |  |
| decode-matrix/qr-wifi | quirc-default | 4.987 | 4.930 to 5.190 | 5.2 % | 3911 |  |
| decode-matrix/qr-wifi | quirc-v3 | 5.130 | 4.944 to 5.329 | 7.5 % | 3700 |  |
| decode-matrix/qr-wifi | gozxing-default | 9.442 | 9.037 to 9.595 | 5.9 % | 2104 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 8.696 | 8.437 to 9.079 | 7.4 % | 2160 |  |
| decode-image/qr-wifi | featherqr-jit | 15.102 | 14.245 to 15.690 | 9.6 % | 1305 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 16.536 | 16.249 to 17.428 | 7.1 % | 1121 |  |
| decode-image/qr-wifi | featherqr-aot-default | 19.593 | 19.393 to 20.481 | 5.6 % | 975 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 15.336 | 15.098 to 15.916 | 5.3 % | 1251 |  |
| decode-image/qr-wifi | rqrr-default | 3855.290 | 3787.397 to 4076.766 | 7.5 % | 4 |  |
| decode-image/qr-wifi | rqrr-v3 | 2638.683 | 2530.594 to 2718.767 | 7.1 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 69.813 | 67.412 to 71.194 | 5.4 % | 260 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 73.082 | 71.673 to 76.045 | 6.0 % | 266 |  |
| decode-image/qr-wifi | zxingcpp-net | 49.555 | 48.232 to 51.525 | 6.6 % | 391 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 71.144 | 70.421 to 74.696 | 6.0 % | 267 |  |
| decode-image/qr-wifi | zxing-net | 208.249 | 201.638 to 222.519 | 10.0 % | 89 |  |
| decode-image/qr-wifi | codeglyphx | 392.743 | 379.833 to 407.850 | 7.1 % | 50 |  |
| decode-image/qr-wifi | boofcv | 369.491 | 359.620 to 375.747 | 4.4 % | 257 |  |
| decode-image/qr-wifi | zxing-java | 130.733 | 123.420 to 133.012 | 7.3 % | 723 |  |
| decode-image/qr-wifi | quirc-default | 524.089 | 509.981 to 546.984 | 7.1 % | 36 |  |
| decode-image/qr-wifi | quirc-v3 | 423.467 | 412.959 to 439.162 | 6.2 % | 44 |  |
| decode-image/qr-wifi | zbar | 822.448 | 788.986 to 856.024 | 8.2 % | 23 |  |
| decode-image/qr-wifi | gozxing-default | 199.014 | 191.391 to 207.961 | 8.3 % | 92 |  |
| decode-image/qr-wifi | gozxing-v3 | 185.878 | 181.433 to 197.049 | 8.4 % | 101 |  |
| encode/microqr-numeric | featherqr-jit | 0.129 | 0.127 to 0.136 | 6.4 % | 129889 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.155 | 0.150 to 0.166 | 10.0 % | 106052 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.188 | 0.179 to 0.204 | 13.6 % | 86211 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.153 | 0.149 to 0.171 | 14.6 % | 104918 |  |
| encode/microqr-numeric | zxingcpp-default | 3.645 | 3.583 to 3.748 | 4.5 % | 5246 |  |
| encode/microqr-numeric | zxingcpp-v3 | 3.609 | 3.567 to 3.805 | 6.6 % | 5209 |  |
| encode/microqr-numeric | zint-default | 1.230 | 1.172 to 1.262 | 7.4 % | 15585 |  |
| encode/microqr-numeric | zint-v3 | 1.285 | 1.245 to 1.353 | 8.4 % | 14808 |  |
| encode/microqr-numeric | zxingcpp-net | 4.018 | 3.964 to 4.231 | 6.6 % | 4701 |  |
| encode/microqr-numeric | zxingcpp-net-own | 3.945 | 3.853 to 4.117 | 6.7 % | 4819 |  |
| encode/microqr-numeric | qrcoder | 3.101 | 2.931 to 3.189 | 8.3 % | 6401 |  |
| encode/microqr-numeric | codeglyphx | 2.175 | 2.081 to 2.223 | 6.5 % | 8744 |  |
| encode/microqr-numeric | libqrencode | 0.905 | 0.871 to 0.938 | 7.4 % | 19064 |  |
| encode/microqr-numeric | qrcode-default | 2.150 | 2.095 to 2.162 | 3.1 % | 8746 |  |
| encode/microqr-numeric | qrcode-v3 | 1.998 | 1.947 to 2.011 | 3.2 % | 9598 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.185 | 0.180 to 0.191 | 5.9 % | 95750 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.207 | 0.196 to 0.209 | 6.1 % | 90934 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.207 | 0.202 to 0.218 | 7.9 % | 86280 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.192 | 0.188 to 0.203 | 7.8 % | 92091 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.434 | 1.392 to 1.446 | 3.8 % | 13641 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 1.327 | 1.312 to 1.377 | 4.9 % | 14211 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.147 | 1.111 to 1.194 | 7.2 % | 16101 |  |
| decode-image/microqr-numeric | featherqr-jit | 4.330 | 4.269 to 4.660 | 9.0 % | 4249 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 4.783 | 4.632 to 4.995 | 7.6 % | 4018 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 5.635 | 5.513 to 5.794 | 5.0 % | 3327 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 4.556 | 4.498 to 4.692 | 4.3 % | 4224 |  |
| decode-image/microqr-numeric | zxingcpp-default | 70.258 | 69.952 to 73.442 | 5.0 % | 269 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 71.711 | 68.230 to 72.891 | 6.5 % | 270 |  |
| decode-image/microqr-numeric | zxingcpp-net | 67.787 | 66.712 to 70.914 | 6.2 % | 281 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 72.766 | 71.818 to 76.751 | 6.8 % | 260 |  |
| decode-image/microqr-numeric | codeglyphx | 90.341 | 86.136 to 91.662 | 6.1 % | 218 |  |
| decode-image/microqr-numeric | boofcv | 134.687 | 130.208 to 137.609 | 5.5 % | 724 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.150 | 0.149 to 0.153 | 2.7 % | 107947 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.191 | 0.189 to 0.205 | 8.8 % | 90866 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.224 | 0.220 to 0.227 | 2.9 % | 75875 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.193 | 0.186 to 0.210 | 12.2 % | 93378 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 4.222 | 4.197 to 4.398 | 4.8 % | 4455 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 4.280 | 4.259 to 4.445 | 4.4 % | 4405 |  |
| encode/microqr-alphanumeric | zint-default | 1.548 | 1.503 to 1.573 | 4.5 % | 12614 |  |
| encode/microqr-alphanumeric | zint-v3 | 1.630 | 1.619 to 1.654 | 2.2 % | 11448 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 4.710 | 4.680 to 5.025 | 7.3 % | 4108 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 4.557 | 4.463 to 4.667 | 4.5 % | 4164 |  |
| encode/microqr-alphanumeric | qrcoder | 4.223 | 4.127 to 4.447 | 7.6 % | 4439 |  |
| encode/microqr-alphanumeric | codeglyphx | 3.137 | 3.095 to 3.216 | 3.9 % | 6136 |  |
| encode/microqr-alphanumeric | libqrencode | 1.239 | 1.232 to 1.268 | 2.9 % | 14923 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.241 | 0.237 to 0.252 | 6.1 % | 74762 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.273 | 0.260 to 0.295 | 12.7 % | 72533 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.275 | 0.273 to 0.278 | 2.0 % | 62744 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.258 | 0.257 to 0.272 | 5.9 % | 71766 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.158 | 2.131 to 2.183 | 2.4 % | 8960 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 2.074 | 2.059 to 2.144 | 4.1 % | 9344 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 1.505 | 1.458 to 1.573 | 7.7 % | 12761 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 5.660 | 5.526 to 5.750 | 4.0 % | 3435 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 5.870 | 5.814 to 6.129 | 5.4 % | 3285 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 7.012 | 6.936 to 7.298 | 5.2 % | 2710 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 5.983 | 5.873 to 6.088 | 3.6 % | 3209 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 75.546 | 75.138 to 77.712 | 3.4 % | 252 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 73.592 | 73.215 to 77.400 | 5.7 % | 256 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 72.488 | 71.053 to 74.939 | 5.4 % | 263 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 79.228 | 77.276 to 80.166 | 3.6 % | 240 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 119.127 | 116.234 to 119.734 | 2.9 % | 164 |  |
| decode-image/microqr-alphanumeric | boofcv | 161.998 | 155.032 to 163.681 | 5.3 % | 635 |  |
| encode/microqr-byte | featherqr-jit | 0.149 | 0.147 to 0.154 | 4.5 % | 113047 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.239 | 0.235 to 0.242 | 3.0 % | 74800 |  |
| encode/microqr-byte | featherqr-aot-default | 0.268 | 0.265 to 0.274 | 3.1 % | 66239 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.187 | 0.185 to 0.202 | 9.1 % | 87018 |  |
| encode/microqr-byte | zxingcpp-default | 4.684 | 4.484 to 4.744 | 5.5 % | 4222 |  |
| encode/microqr-byte | zxingcpp-v3 | 4.614 | 4.536 to 4.751 | 4.7 % | 4119 |  |
| encode/microqr-byte | zint-default | 1.663 | 1.634 to 1.729 | 5.7 % | 11410 |  |
| encode/microqr-byte | zint-v3 | 1.752 | 1.723 to 1.837 | 6.5 % | 10629 |  |
| encode/microqr-byte | zxingcpp-net | 5.133 | 4.978 to 5.215 | 4.6 % | 3830 |  |
| encode/microqr-byte | zxingcpp-net-own | 4.848 | 4.819 to 5.061 | 5.0 % | 3836 |  |
| encode/microqr-byte | qrcoder | 5.267 | 5.248 to 5.544 | 5.6 % | 3602 |  |
| encode/microqr-byte | codeglyphx | 3.994 | 3.846 to 4.063 | 5.4 % | 4958 |  |
| encode/microqr-byte | libqrencode | 1.641 | 1.598 to 1.708 | 6.7 % | 11540 |  |
| encode/microqr-byte | qrcode-default | 3.638 | 3.552 to 3.808 | 7.0 % | 5083 |  |
| encode/microqr-byte | qrcode-v3 | 3.207 | 3.193 to 3.344 | 4.7 % | 5935 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.298 | 0.292 to 0.319 | 9.3 % | 59959 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.321 | 0.313 to 0.338 | 7.7 % | 57655 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.343 | 0.342 to 0.357 | 4.4 % | 51314 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.332 | 0.327 to 0.350 | 6.8 % | 54493 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 2.232 | 2.215 to 2.278 | 2.8 % | 8652 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 2.176 | 2.122 to 2.226 | 4.8 % | 9004 |  |
| decode-matrix/microqr-byte | codeglyphx | 2.317 | 2.274 to 2.352 | 3.4 % | 8280 |  |
| decode-image/microqr-byte | featherqr-jit | 5.356 | 5.167 to 5.445 | 5.2 % | 3757 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 5.765 | 5.677 to 5.938 | 4.5 % | 3374 |  |
| decode-image/microqr-byte | featherqr-aot-default | 6.916 | 6.870 to 7.194 | 4.7 % | 2736 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 5.489 | 5.454 to 5.562 | 2.0 % | 3423 |  |
| decode-image/microqr-byte | zxingcpp-default | 75.171 | 75.069 to 78.860 | 5.0 % | 262 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 74.266 | 73.735 to 74.493 | 1.0 % | 262 |  |
| decode-image/microqr-byte | zxingcpp-net | 71.184 | 70.930 to 73.891 | 4.2 % | 266 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 78.156 | 77.306 to 80.493 | 4.1 % | 249 |  |
| decode-image/microqr-byte | codeglyphx | 148.201 | 145.648 to 150.124 | 3.0 % | 131 |  |
| decode-image/microqr-byte | boofcv | 175.116 | 171.885 to 177.910 | 3.4 % | 569 |  |
| encode/rmqr-numeric | featherqr-jit | 0.149 | 0.145 to 0.166 | 14.2 % | 105272 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.162 | 0.156 to 0.165 | 5.7 % | 109154 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.174 | 0.168 to 0.181 | 7.7 % | 98010 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.153 | 0.148 to 0.162 | 9.5 % | 108539 |  |
| encode/rmqr-numeric | zxingcpp-default | 3.570 | 3.551 to 3.669 | 3.3 % | 5411 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 3.596 | 3.579 to 3.721 | 4.0 % | 5282 |  |
| encode/rmqr-numeric | zint-default | 1.174 | 1.109 to 1.191 | 7.0 % | 16375 |  |
| encode/rmqr-numeric | zint-v3 | 1.186 | 1.147 to 1.204 | 4.8 % | 16210 |  |
| encode/rmqr-numeric | zxingcpp-net | 3.794 | 3.770 to 3.978 | 5.5 % | 4893 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 3.904 | 3.794 to 3.981 | 4.8 % | 4944 |  |
| encode/rmqr-numeric | codeglyphx | 1.514 | 1.370 to 1.561 | 12.6 % | 12675 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.122 | 0.120 to 0.123 | 2.4 % | 121072 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.158 | 0.153 to 0.160 | 4.4 % | 102820 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.182 | 0.174 to 0.186 | 6.7 % | 96058 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.151 | 0.145 to 0.153 | 4.7 % | 113756 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 1.943 | 1.914 to 1.992 | 4.0 % | 9777 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 1.784 | 1.771 to 1.872 | 5.7 % | 10628 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 2.011 | 1.986 to 2.069 | 4.1 % | 9524 |  |
| decode-image/rmqr-numeric | featherqr-jit | 5.277 | 5.128 to 5.430 | 5.7 % | 3665 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 5.770 | 5.690 to 6.047 | 6.2 % | 3360 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 7.269 | 7.041 to 7.683 | 8.8 % | 2550 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 5.464 | 5.385 to 5.655 | 4.9 % | 3540 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 87.324 | 86.393 to 91.196 | 5.5 % | 219 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 85.924 | 84.588 to 90.869 | 7.3 % | 229 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 84.068 | 80.646 to 85.977 | 6.3 % | 231 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 91.340 | 88.489 to 94.124 | 6.2 % | 212 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.281 | 0.264 to 0.294 | 10.5 % | 67233 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.307 | 0.303 to 0.310 | 2.4 % | 61660 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.320 | 0.316 to 0.337 | 6.7 % | 55933 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.265 | 0.261 to 0.278 | 6.3 % | 69378 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 7.203 | 7.054 to 7.355 | 4.2 % | 2623 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 7.050 | 6.934 to 7.331 | 5.6 % | 2668 |  |
| encode/rmqr-alphanumeric | zint-default | 2.958 | 2.936 to 3.083 | 5.0 % | 6375 |  |
| encode/rmqr-alphanumeric | zint-v3 | 3.093 | 2.959 to 3.132 | 5.6 % | 5754 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 7.308 | 7.187 to 7.555 | 5.0 % | 2609 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 7.343 | 7.264 to 7.717 | 6.2 % | 2596 |  |
| encode/rmqr-alphanumeric | codeglyphx | 3.313 | 3.286 to 3.505 | 6.6 % | 5623 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.212 | 0.208 to 0.225 | 7.9 % | 78995 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.310 | 0.286 to 0.325 | 12.6 % | 56155 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.308 | 0.306 to 0.324 | 5.8 % | 51985 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.267 | 0.266 to 0.281 | 5.3 % | 65004 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 4.197 | 4.156 to 4.310 | 3.7 % | 4631 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 4.179 | 4.161 to 4.307 | 3.5 % | 4579 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 5.694 | 5.484 to 5.767 | 5.0 % | 3375 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 7.908 | 7.885 to 8.702 | 10.3 % | 2310 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 9.172 | 9.034 to 9.529 | 5.4 % | 2076 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 11.844 | 11.726 to 12.718 | 8.4 % | 1548 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 8.769 | 8.645 to 9.300 | 7.5 % | 2127 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 168.094 | 165.453 to 175.316 | 5.9 % | 113 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 166.434 | 162.143 to 172.198 | 6.0 % | 114 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 157.062 | 154.550 to 165.011 | 6.7 % | 119 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 172.005 | 169.307 to 181.312 | 7.0 % | 109 |  |
| encode/rmqr-byte | featherqr-jit | 0.749 | 0.739 to 0.798 | 7.8 % | 25015 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.191 | 1.173 to 1.233 | 5.0 % | 15764 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.205 | 1.170 to 1.230 | 5.0 % | 15570 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 0.821 | 0.816 to 0.846 | 3.7 % | 23053 |  |
| encode/rmqr-byte | zxingcpp-default | 21.739 | 21.441 to 22.738 | 6.0 % | 880 |  |
| encode/rmqr-byte | zxingcpp-v3 | 22.309 | 21.948 to 22.848 | 4.0 % | 874 |  |
| encode/rmqr-byte | zint-default | 10.102 | 9.993 to 10.734 | 7.3 % | 1820 |  |
| encode/rmqr-byte | zint-v3 | 10.316 | 10.233 to 11.152 | 8.9 % | 1796 |  |
| encode/rmqr-byte | zxingcpp-net | 22.552 | 21.896 to 23.081 | 5.3 % | 869 |  |
| encode/rmqr-byte | zxingcpp-net-own | 22.621 | 21.646 to 23.394 | 7.7 % | 843 |  |
| encode/rmqr-byte | codeglyphx | 13.470 | 12.559 to 13.816 | 9.3 % | 1465 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 0.649 | 0.631 to 0.667 | 5.4 % | 27532 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 0.918 | 0.905 to 0.969 | 7.1 % | 19082 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.033 | 1.003 to 1.070 | 6.5 % | 18191 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 0.721 | 0.720 to 0.754 | 4.7 % | 25835 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 14.893 | 14.697 to 15.500 | 5.4 % | 1291 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 15.669 | 15.535 to 16.244 | 4.5 % | 1210 |  |
| decode-matrix/rmqr-byte | codeglyphx | 25.503 | 24.254 to 25.671 | 5.6 % | 781 |  |
| decode-image/rmqr-byte | featherqr-jit | 20.364 | 20.303 to 21.414 | 5.5 % | 924 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 25.112 | 24.618 to 25.864 | 5.0 % | 760 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 32.721 | 32.173 to 34.315 | 6.5 % | 582 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 23.176 | 22.811 to 24.327 | 6.5 % | 825 |  |
| decode-image/rmqr-byte | zxingcpp-default | 353.171 | 345.759 to 370.199 | 6.9 % | 53 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 353.338 | 344.884 to 363.265 | 5.2 % | 54 |  |
| decode-image/rmqr-byte | zxingcpp-net | 326.245 | 314.014 to 328.326 | 4.4 % | 60 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 362.309 | 359.713 to 376.415 | 4.6 % | 53 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 0.772 (1.00) | 1.292 (1.67) | 1.551 (2.01) | 0.942 (1.22) | 19.190 (24.86) | 18.815 (24.37) | 19.909 (25.79) | 20.617 (26.71) | 10.360 (13.42) | 10.274 (13.31) | 21.563 (27.93) | 20.507 (26.57) | 22.554 (29.22) | 17.696 (22.92) | 2.472 (3.20) | 42.534 (55.10) | 20.110 (26.05) | 11.994 (15.54) | 75.264 (97.50) | 71.422 (92.53) | 30.133 (39.04) | 29.579 (38.32) | 50.240 (65.08) | 49.412 (64.01) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.276 (1.00) | 0.318 (1.15) | 0.335 (1.21) | 0.308 (1.12) |  |  | 3.205 (11.62) | 2.768 (10.03) |  |  |  |  | 1.732 (6.28) |  |  | 2.451 (8.89) | 1.525 (5.53) |  |  |  | 3.129 (11.34) | 2.777 (10.07) |  |  | 26.909 (97.54) | 26.947 (97.68) | 1.618 (5.86) | 1.674 (6.07) |  |  |
| decode-image/qr-numeric | 11.243 (1.00) | 12.388 (1.10) | 14.478 (1.29) | 11.511 (1.02) |  |  | 68.552 (6.10) | 72.451 (6.44) |  |  | 54.940 (4.89) | 73.063 (6.50) | 125.656 (11.18) |  |  | 242.656 (21.58) | 79.990 (7.11) |  |  |  | 119.735 (10.65) | 114.094 (10.15) |  |  | 2850.411 (253.53) | 1904.419 (169.39) | 400.382 (35.61) | 316.978 (28.19) | 290.193 (25.81) | 488.754 (43.47) |
| encode/qr-alphanumeric | 0.955 (1.00) | 1.678 (1.76) | 2.111 (2.21) | 1.230 (1.29) | 25.997 (27.23) | 25.241 (26.44) | 28.418 (29.77) | 29.463 (30.87) | 14.940 (15.65) | 14.707 (15.41) | 30.681 (32.14) | 28.791 (30.16) | 34.099 (35.72) | 26.357 (27.61) | 3.075 (3.22) | 51.207 (53.64) | 28.771 (30.14) | 17.385 (18.21) | 114.805 (120.27) | 111.917 (117.24) | 46.896 (49.13) | 47.142 (49.39) | 82.113 (86.02) | 82.847 (86.79) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.357 (1.00) | 0.398 (1.12) | 0.426 (1.19) | 0.412 (1.15) |  |  | 4.312 (12.09) | 3.970 (11.13) |  |  |  |  | 3.328 (9.33) |  |  | 3.843 (10.77) | 2.967 (8.32) |  |  |  | 4.861 (13.63) | 4.472 (12.53) |  |  | 57.600 (161.46) | 57.276 (160.55) | 3.055 (8.56) | 3.020 (8.47) |  |  |
| decode-image/qr-alphanumeric | 13.524 (1.00) | 15.447 (1.14) | 18.198 (1.35) | 14.420 (1.07) |  |  | 59.906 (4.43) | 64.098 (4.74) |  |  | 41.693 (3.08) | 61.779 (4.57) | 165.253 (12.22) |  |  | 308.804 (22.83) | 103.931 (7.69) |  |  |  | 158.441 (11.72) | 149.051 (11.02) |  |  | 3618.491 (267.57) | 2354.916 (174.13) | 479.344 (35.45) | 387.575 (28.66) | 333.512 (24.66) | 617.749 (45.68) |
| encode/qr-url | 1.187 (1.00) | 2.088 (1.76) | 2.564 (2.16) | 1.538 (1.30) | 33.501 (28.22) | 32.750 (27.58) | 39.756 (33.48) | 40.245 (33.90) | 20.295 (17.09) | 19.818 (16.69) | 42.392 (35.70) | 39.398 (33.18) | 51.225 (43.14) | 39.019 (32.86) | 3.230 (2.72) | 63.048 (53.10) | 43.113 (36.31) | 22.671 (19.09) | 163.645 (137.83) | 159.556 (134.38) | 72.902 (61.40) | 74.534 (62.78) | 145.661 (122.68) | 146.146 (123.09) |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.452 (1.00) | 0.547 (1.21) | 0.547 (1.21) | 0.512 (1.13) |  |  | 5.884 (13.03) | 5.559 (12.31) |  |  |  |  | 7.498 (16.60) |  |  | 6.656 (14.74) | 6.330 (14.01) |  |  |  | 9.071 (20.08) | 9.021 (19.97) |  |  | 128.181 (283.77) | 128.092 (283.58) | 4.783 (10.59) | 5.016 (11.10) |  |  |
| decode-image/qr-url | 15.749 (1.00) | 17.732 (1.13) | 21.393 (1.36) | 16.493 (1.05) |  |  | 68.868 (4.37) | 72.963 (4.63) |  |  | 49.878 (3.17) | 73.048 (4.64) | 216.339 (13.74) |  |  | 390.365 (24.79) | 131.550 (8.35) |  |  |  | 202.366 (12.85) | 196.052 (12.45) |  |  | 3974.946 (252.39) | 2643.683 (167.86) | 551.364 (35.01) | 445.327 (28.28) | 379.098 (24.07) | 806.737 (51.22) |
| encode/qr-unicode | 1.253 (1.00) | 2.349 (1.87) | 2.928 (2.34) | 1.658 (1.32) | 40.994 (32.73) | 40.922 (32.67) | 58.583 (46.77) | 59.575 (47.56) | 27.811 (22.20) | 28.427 (22.69) | rejected | rejected | 104.604 (83.51) | 56.765 (45.32) | 3.966 (3.17) | 83.651 (66.78) | 62.103 (49.58) | 30.563 (24.40) | rejected | rejected | 126.313 (100.84) | 164.035 (130.95) | 248.719 (198.56) | 261.244 (208.56) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.556 (1.00) | 0.696 (1.25) | 0.729 (1.31) | 0.650 (1.17) |  |  | 7.565 (13.61) | 7.269 (13.08) |  |  |  |  | 12.070 (21.72) |  |  | 9.892 (17.80) | 11.614 (20.90) |  |  |  | 15.478 (27.85) | 14.736 (26.52) |  |  | 234.454 (421.87) | 235.050 (422.94) | 7.241 (13.03) | 7.316 (13.16) |  |  |
| decode-image/qr-unicode | 17.620 (1.00) | 20.232 (1.15) | 24.127 (1.37) | 18.476 (1.05) |  |  | 77.738 (4.41) | 87.014 (4.94) |  |  | 59.149 (3.36) | 86.183 (4.89) | 266.184 (15.11) |  |  | 480.805 (27.29) | 164.233 (9.32) |  |  |  | 257.974 (14.64) | 242.179 (13.74) |  |  | 4298.729 (243.97) | 2976.422 (168.92) | 578.625 (32.84) | 472.990 (26.84) | 453.003 (25.71) | 1023.393 (58.08) |
| encode/qr-wifi | 1.170 (1.00) | 2.007 (1.72) | 2.468 (2.11) | 1.486 (1.27) | 31.742 (27.14) | 32.195 (27.52) | 39.771 (34.00) | 40.133 (34.31) | 19.743 (16.88) | 20.293 (17.35) | 41.705 (35.65) | 39.281 (33.58) | 51.236 (43.80) | 38.720 (33.10) | 3.320 (2.84) | 62.717 (53.62) | 41.499 (35.48) | 23.155 (19.79) | 163.375 (139.67) | 158.248 (135.28) | 71.530 (61.15) | 72.448 (61.93) | 143.514 (122.69) | 145.321 (124.23) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.442 (1.00) | 0.508 (1.15) | 0.565 (1.28) | 0.529 (1.20) |  |  | 5.705 (12.90) | 5.433 (12.29) |  |  |  |  | 7.186 (16.25) |  |  | 5.901 (13.34) | 6.472 (14.63) |  |  |  | 9.442 (21.35) | 8.696 (19.66) |  |  | 126.523 (286.11) | 125.529 (283.86) | 4.987 (11.28) | 5.130 (11.60) |  |  |
| decode-image/qr-wifi | 15.102 (1.00) | 16.536 (1.09) | 19.593 (1.30) | 15.336 (1.02) |  |  | 69.813 (4.62) | 73.082 (4.84) |  |  | 49.555 (3.28) | 71.144 (4.71) | 208.249 (13.79) |  |  | 392.743 (26.01) | 130.733 (8.66) |  |  |  | 199.014 (13.18) | 185.878 (12.31) |  |  | 3855.290 (255.29) | 2638.683 (174.73) | 524.089 (34.70) | 423.467 (28.04) | 369.491 (24.47) | 822.448 (54.46) |
| encode/microqr-numeric | 0.129 (1.00) | 0.155 (1.20) | 0.188 (1.46) | 0.153 (1.19) |  |  | 3.645 (28.20) | 3.609 (27.93) | 1.230 (9.52) | 1.285 (9.95) | 4.018 (31.09) | 3.945 (30.53) |  | 3.101 (24.00) |  | 2.175 (16.83) |  | 0.905 (7.00) | 2.150 (16.64) | 1.998 (15.46) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.185 (1.00) | 0.207 (1.12) | 0.207 (1.12) | 0.192 (1.03) |  |  | 1.434 (7.73) | 1.327 (7.16) |  |  |  |  |  |  |  | 1.147 (6.18) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 4.330 (1.00) | 4.783 (1.10) | 5.635 (1.30) | 4.556 (1.05) |  |  | 70.258 (16.23) | 71.711 (16.56) |  |  | 67.787 (15.66) | 72.766 (16.81) |  |  |  | 90.341 (20.86) |  |  |  |  |  |  |  |  |  |  |  |  | 134.687 (31.11) |  |
| encode/microqr-alphanumeric | 0.150 (1.00) | 0.191 (1.27) | 0.224 (1.49) | 0.193 (1.29) |  |  | 4.222 (28.06) | 4.280 (28.45) | 1.548 (10.29) | 1.630 (10.83) | 4.710 (31.30) | 4.557 (30.28) |  | 4.223 (28.06) |  | 3.137 (20.85) |  | 1.239 (8.23) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.241 (1.00) | 0.273 (1.13) | 0.275 (1.14) | 0.258 (1.07) |  |  | 2.158 (8.95) | 2.074 (8.60) |  |  |  |  |  |  |  | 1.505 (6.24) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 5.660 (1.00) | 5.870 (1.04) | 7.012 (1.24) | 5.983 (1.06) |  |  | 75.546 (13.35) | 73.592 (13.00) |  |  | 72.488 (12.81) | 79.228 (14.00) |  |  |  | 119.127 (21.05) |  |  |  |  |  |  |  |  |  |  |  |  | 161.998 (28.62) |  |
| encode/microqr-byte | 0.149 (1.00) | 0.239 (1.61) | 0.268 (1.80) | 0.187 (1.26) |  |  | 4.684 (31.51) | 4.614 (31.04) | 1.663 (11.19) | 1.752 (11.79) | 5.133 (34.53) | 4.848 (32.61) |  | 5.267 (35.43) |  | 3.994 (26.87) |  | 1.641 (11.04) | 3.638 (24.48) | 3.207 (21.58) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.298 (1.00) | 0.321 (1.08) | 0.343 (1.15) | 0.332 (1.11) |  |  | 2.232 (7.50) | 2.176 (7.31) |  |  |  |  |  |  |  | 2.317 (7.78) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 5.356 (1.00) | 5.765 (1.08) | 6.916 (1.29) | 5.489 (1.02) |  |  | 75.171 (14.04) | 74.266 (13.87) |  |  | 71.184 (13.29) | 78.156 (14.59) |  |  |  | 148.201 (27.67) |  |  |  |  |  |  |  |  |  |  |  |  | 175.116 (32.70) |  |
| encode/rmqr-numeric | 0.149 (1.00) | 0.162 (1.08) | 0.174 (1.16) | 0.153 (1.03) |  |  | 3.570 (23.90) | 3.596 (24.07) | 1.174 (7.86) | 1.186 (7.94) | 3.794 (25.40) | 3.904 (26.14) |  |  |  | 1.514 (10.14) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.122 (1.00) | 0.158 (1.30) | 0.182 (1.49) | 0.151 (1.24) |  |  | 1.943 (15.98) | 1.784 (14.67) |  |  |  |  |  |  |  | 2.011 (16.54) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 5.277 (1.00) | 5.770 (1.09) | 7.269 (1.38) | 5.464 (1.04) |  |  | 87.324 (16.55) | 85.924 (16.28) |  |  | 84.068 (15.93) | 91.340 (17.31) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.281 (1.00) | 0.307 (1.09) | 0.320 (1.14) | 0.265 (0.94) |  |  | 7.203 (25.61) | 7.050 (25.07) | 2.958 (10.52) | 3.093 (11.00) | 7.308 (25.99) | 7.343 (26.11) |  |  |  | 3.313 (11.78) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.212 (1.00) | 0.310 (1.46) | 0.308 (1.46) | 0.267 (1.26) |  |  | 4.197 (19.82) | 4.179 (19.73) |  |  |  |  |  |  |  | 5.694 (26.89) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 7.908 (1.00) | 9.172 (1.16) | 11.844 (1.50) | 8.769 (1.11) |  |  | 168.094 (21.26) | 166.434 (21.05) |  |  | 157.062 (19.86) | 172.005 (21.75) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 0.749 (1.00) | 1.191 (1.59) | 1.205 (1.61) | 0.821 (1.10) |  |  | 21.739 (29.03) | 22.309 (29.79) | 10.102 (13.49) | 10.316 (13.78) | 22.552 (30.11) | 22.621 (30.21) |  |  |  | 13.470 (17.99) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 0.649 (1.00) | 0.918 (1.41) | 1.033 (1.59) | 0.721 (1.11) |  |  | 14.893 (22.95) | 15.669 (24.15) |  |  |  |  |  |  |  | 25.503 (39.30) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 20.364 (1.00) | 25.112 (1.23) | 32.721 (1.61) | 23.176 (1.14) |  |  | 353.171 (17.34) | 353.338 (17.35) |  |  | 326.245 (16.02) | 362.309 (17.79) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
