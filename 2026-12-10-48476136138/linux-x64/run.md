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
| encode/qr-numeric | featherqr-jit | 0.990 | 0.955 to 1.006 | 5.1 % | 19917 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.522 | 1.491 to 1.528 | 2.4 % | 12827 |  |
| encode/qr-numeric | featherqr-aot-default | 1.883 | 1.865 to 1.891 | 1.4 % | 10404 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.217 | 1.193 to 1.238 | 3.7 % | 15419 |  |
| encode/qr-numeric | fast_qr-default | 27.278 | 27.199 to 27.493 | 1.1 % | 727 |  |
| encode/qr-numeric | fast_qr-v3 | 27.353 | 27.315 to 29.377 | 7.5 % | 679 |  |
| encode/qr-numeric | zxingcpp-default | 38.628 | 38.406 to 38.729 | 0.8 % | 515 |  |
| encode/qr-numeric | zxingcpp-v3 | 46.391 | 46.112 to 46.510 | 0.9 % | 428 |  |
| encode/qr-numeric | zint-default | 16.578 | 16.428 to 16.750 | 1.9 % | 1179 |  |
| encode/qr-numeric | zint-v3 | 16.083 | 16.036 to 16.170 | 0.8 % | 1233 |  |
| encode/qr-numeric | zxingcpp-net | 39.466 | 39.264 to 39.916 | 1.7 % | 498 |  |
| encode/qr-numeric | zxingcpp-net-own | 41.537 | 41.396 to 41.687 | 0.7 % | 476 |  |
| encode/qr-numeric | zxing-net | 55.966 | 43.904 to 59.166 | 27.3 % | 337 |  |
| encode/qr-numeric | qrcoder | 25.510 | 25.013 to 26.509 | 5.9 % | 751 |  |
| encode/qr-numeric | qrcodegenerator | 3.019 | 2.991 to 3.084 | 3.1 % | 6487 |  |
| encode/qr-numeric | codeglyphx | 62.910 | 52.989 to 71.471 | 29.4 % | 279 |  |
| encode/qr-numeric | zxing-java | 31.612 | 31.449 to 32.065 | 1.9 % | 3108 |  |
| encode/qr-numeric | libqrencode | 17.069 | 17.008 to 17.482 | 2.8 % | 1142 |  |
| encode/qr-numeric | qrcode-default | 107.654 | 106.939 to 108.241 | 1.2 % | 184 |  |
| encode/qr-numeric | qrcode-v3 | 90.521 | 89.785 to 91.214 | 1.6 % | 219 |  |
| encode/qr-numeric | gozxing-default | 63.426 | 63.168 to 65.424 | 3.6 % | 308 |  |
| encode/qr-numeric | gozxing-v3 | 66.764 | 66.253 to 67.445 | 1.8 % | 297 |  |
| encode/qr-numeric | go-qrcode-default | 82.094 | 81.573 to 83.271 | 2.1 % | 231 |  |
| encode/qr-numeric | go-qrcode-v3 | 81.656 | 80.176 to 82.489 | 2.8 % | 233 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.336 | 0.334 to 0.340 | 1.9 % | 53272 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.377 | 0.371 to 0.382 | 2.8 % | 47645 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.421 | 0.419 to 0.423 | 1.0 % | 43944 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.382 | 0.381 to 0.389 | 2.2 % | 48624 |  |
| decode-matrix/qr-numeric | rqrr-default | 34.505 | 34.417 to 34.681 | 0.8 % | 576 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 34.553 | 34.498 to 34.837 | 1.0 % | 574 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.901 | 3.897 to 3.933 | 0.9 % | 5057 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 3.695 | 3.679 to 3.703 | 0.6 % | 5397 |  |
| decode-matrix/qr-numeric | zxing-net | 2.343 | 2.135 to 2.398 | 11.2 % | 8345 |  |
| decode-matrix/qr-numeric | codeglyphx | 2.732 | 2.689 to 2.787 | 3.6 % | 7062 |  |
| decode-matrix/qr-numeric | zxing-java | 2.073 | 1.872 to 2.087 | 10.4 % | 47172 |  |
| decode-matrix/qr-numeric | quirc-default | 1.918 | 1.915 to 1.928 | 0.7 % | 10206 |  |
| decode-matrix/qr-numeric | quirc-v3 | 1.962 | 1.958 to 1.971 | 0.6 % | 10008 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.881 | 3.865 to 3.884 | 0.5 % | 5120 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 3.988 | 3.983 to 4.006 | 0.6 % | 4962 |  |
| decode-image/qr-numeric | featherqr-jit | 13.801 | 13.715 to 14.248 | 3.9 % | 1389 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 14.500 | 14.360 to 14.570 | 1.4 % | 1344 |  |
| decode-image/qr-numeric | featherqr-aot-default | 16.984 | 16.922 to 17.040 | 0.7 % | 1169 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 14.044 | 14.024 to 14.186 | 1.2 % | 1402 |  |
| decode-image/qr-numeric | rqrr-default | 3111.806 | 3102.464 to 3125.587 | 0.7 % | 6 |  |
| decode-image/qr-numeric | rqrr-v3 | 2561.911 | 2560.031 to 2606.333 | 1.8 % | 7 |  |
| decode-image/qr-numeric | zxingcpp-default | 86.043 | 85.811 to 86.330 | 0.6 % | 231 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 87.255 | 87.135 to 87.702 | 0.7 % | 228 |  |
| decode-image/qr-numeric | zxingcpp-net | 72.436 | 72.089 to 72.697 | 0.8 % | 274 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 89.281 | 88.903 to 90.099 | 1.3 % | 222 |  |
| decode-image/qr-numeric | zxing-net | 160.295 | 158.356 to 166.025 | 4.8 % | 119 |  |
| decode-image/qr-numeric | codeglyphx | 286.174 | 284.555 to 290.237 | 2.0 % | 68 |  |
| decode-image/qr-numeric | boofcv | 459.242 | 452.813 to 463.834 | 2.4 % | 213 |  |
| decode-image/qr-numeric | zxing-java | 110.135 | 107.650 to 123.574 | 14.5 % | 825 |  |
| decode-image/qr-numeric | quirc-default | 599.615 | 599.136 to 605.489 | 1.1 % | 33 |  |
| decode-image/qr-numeric | quirc-v3 | 505.471 | 502.732 to 507.568 | 1.0 % | 39 |  |
| decode-image/qr-numeric | zbar | 627.784 | 621.405 to 631.022 | 1.5 % | 31 |  |
| decode-image/qr-numeric | gozxing-default | 148.769 | 148.470 to 148.989 | 0.3 % | 133 |  |
| decode-image/qr-numeric | gozxing-v3 | 150.590 | 150.258 to 151.226 | 0.6 % | 132 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.268 | 1.240 to 1.281 | 3.2 % | 15445 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.019 | 2.006 to 2.057 | 2.5 % | 9572 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.515 | 2.511 to 2.563 | 2.0 % | 7719 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 1.573 | 1.556 to 1.625 | 4.3 % | 11819 |  |
| encode/qr-alphanumeric | fast_qr-default | 35.252 | 35.177 to 35.477 | 0.9 % | 563 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 35.765 | 35.723 to 36.046 | 0.9 % | 556 |  |
| encode/qr-alphanumeric | zxingcpp-default | 79.956 | 79.525 to 80.547 | 1.3 % | 248 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 84.809 | 84.263 to 85.503 | 1.5 % | 233 |  |
| encode/qr-alphanumeric | zint-default | 50.171 | 49.421 to 50.518 | 2.2 % | 396 |  |
| encode/qr-alphanumeric | zint-v3 | 41.741 | 41.649 to 41.902 | 0.6 % | 477 |  |
| encode/qr-alphanumeric | zxingcpp-net | 80.000 | 79.814 to 80.251 | 0.5 % | 249 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 77.372 | 76.727 to 78.265 | 2.0 % | 255 |  |
| encode/qr-alphanumeric | zxing-net | 115.120 | 112.303 to 117.291 | 4.3 % | 169 |  |
| encode/qr-alphanumeric | qrcoder | 55.907 | 49.692 to 78.204 | 51.0 % | 254 |  |
| encode/qr-alphanumeric | qrcodegenerator | 3.739 | 3.607 to 3.859 | 6.7 % | 5166 |  |
| encode/qr-alphanumeric | codeglyphx | 104.012 | 99.239 to 108.421 | 8.8 % | 182 |  |
| encode/qr-alphanumeric | zxing-java | 85.991 | 85.344 to 86.925 | 1.8 % | 1145 |  |
| encode/qr-alphanumeric | libqrencode | 24.196 | 23.949 to 24.352 | 1.7 % | 821 |  |
| encode/qr-alphanumeric | qrcode-default | 181.704 | 181.291 to 183.427 | 1.2 % | 108 |  |
| encode/qr-alphanumeric | qrcode-v3 | 166.585 | 166.349 to 168.115 | 1.1 % | 119 |  |
| encode/qr-alphanumeric | gozxing-default | 136.031 | 135.517 to 136.746 | 0.9 % | 145 |  |
| encode/qr-alphanumeric | gozxing-v3 | 134.578 | 133.798 to 135.303 | 1.1 % | 147 |  |
| encode/qr-alphanumeric | go-qrcode-default | 155.098 | 154.814 to 159.463 | 3.0 % | 126 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 156.002 | 154.899 to 161.072 | 4.0 % | 126 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.440 | 0.432 to 0.442 | 2.3 % | 42293 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.490 | 0.484 to 0.497 | 2.7 % | 38764 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.555 | 0.547 to 0.559 | 2.2 % | 34328 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.514 | 0.512 to 0.515 | 0.6 % | 37120 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 72.938 | 72.883 to 73.545 | 0.9 % | 272 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 72.585 | 72.554 to 73.104 | 0.8 % | 273 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.400 | 5.386 to 5.490 | 1.9 % | 3638 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 5.088 | 5.079 to 5.115 | 0.7 % | 3925 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.470 | 4.299 to 4.524 | 5.0 % | 4393 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.106 | 4.043 to 4.189 | 3.6 % | 4713 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.800 | 3.777 to 4.057 | 7.4 % | 24467 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.601 | 3.593 to 3.606 | 0.4 % | 5497 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 3.424 | 3.419 to 3.452 | 1.0 % | 5764 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.805 | 6.797 to 6.866 | 1.0 % | 2901 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 6.887 | 6.864 to 6.940 | 1.1 % | 2870 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 16.486 | 16.427 to 16.595 | 1.0 % | 1200 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 18.409 | 18.086 to 18.626 | 2.9 % | 1073 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 21.354 | 21.232 to 21.403 | 0.8 % | 932 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 17.471 | 17.399 to 17.613 | 1.2 % | 1137 |  |
| decode-image/qr-alphanumeric | rqrr-default | 3830.524 | 3825.150 to 3870.113 | 1.2 % | 5 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3170.481 | 3169.328 to 3239.974 | 2.2 % | 6 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 70.825 | 70.657 to 71.032 | 0.5 % | 281 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 74.376 | 74.246 to 74.601 | 0.5 % | 267 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 54.138 | 53.749 to 54.952 | 2.2 % | 363 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 74.307 | 74.055 to 74.873 | 1.1 % | 266 |  |
| decode-image/qr-alphanumeric | zxing-net | 213.675 | 210.355 to 216.469 | 2.9 % | 91 |  |
| decode-image/qr-alphanumeric | codeglyphx | 381.137 | 376.699 to 384.992 | 2.2 % | 51 |  |
| decode-image/qr-alphanumeric | boofcv | 510.626 | 495.319 to 514.851 | 3.8 % | 192 |  |
| decode-image/qr-alphanumeric | zxing-java | 157.023 | 146.138 to 167.134 | 13.4 % | 608 |  |
| decode-image/qr-alphanumeric | quirc-default | 735.413 | 734.788 to 742.757 | 1.1 % | 26 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 621.191 | 620.560 to 630.387 | 1.6 % | 31 |  |
| decode-image/qr-alphanumeric | zbar | 821.834 | 802.120 to 828.816 | 3.2 % | 24 |  |
| decode-image/qr-alphanumeric | gozxing-default | 199.542 | 198.894 to 200.977 | 1.0 % | 100 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 201.259 | 200.767 to 202.445 | 0.8 % | 98 |  |
| encode/qr-url | featherqr-jit | 1.599 | 1.591 to 1.610 | 1.2 % | 12134 |  |
| encode/qr-url | featherqr-jit-noavx | 2.552 | 2.527 to 2.570 | 1.7 % | 7696 |  |
| encode/qr-url | featherqr-aot-default | 3.063 | 3.040 to 3.100 | 2.0 % | 6384 |  |
| encode/qr-url | featherqr-aot-v3 | 1.946 | 1.926 to 1.974 | 2.5 % | 9705 |  |
| encode/qr-url | fast_qr-default | 45.776 | 45.684 to 46.111 | 0.9 % | 431 |  |
| encode/qr-url | fast_qr-v3 | 45.988 | 45.722 to 47.760 | 4.4 % | 418 |  |
| encode/qr-url | zxingcpp-default | 131.003 | 130.188 to 131.190 | 0.8 % | 151 |  |
| encode/qr-url | zxingcpp-v3 | 131.276 | 130.431 to 132.329 | 1.4 % | 152 |  |
| encode/qr-url | zint-default | 84.433 | 84.046 to 84.906 | 1.0 % | 235 |  |
| encode/qr-url | zint-v3 | 80.161 | 79.996 to 80.779 | 1.0 % | 246 |  |
| encode/qr-url | zxingcpp-net | 127.807 | 127.104 to 128.108 | 0.8 % | 155 |  |
| encode/qr-url | zxingcpp-net-own | 124.053 | 123.370 to 125.206 | 1.5 % | 159 |  |
| encode/qr-url | zxing-net | 192.592 | 192.262 to 199.032 | 3.5 % | 99 |  |
| encode/qr-url | qrcoder | 136.378 | 120.643 to 142.005 | 15.7 % | 138 |  |
| encode/qr-url | qrcodegenerator | 4.067 | 3.950 to 4.132 | 4.5 % | 4789 |  |
| encode/qr-url | codeglyphx | 164.003 | 159.939 to 169.950 | 6.1 % | 116 |  |
| encode/qr-url | zxing-java | 147.570 | 146.058 to 148.689 | 1.8 % | 667 |  |
| encode/qr-url | libqrencode | 44.880 | 44.715 to 45.071 | 0.8 % | 442 |  |
| encode/qr-url | qrcode-default | 266.083 | 265.018 to 267.743 | 1.0 % | 74 |  |
| encode/qr-url | qrcode-v3 | 252.409 | 251.689 to 253.618 | 0.8 % | 78 |  |
| encode/qr-url | gozxing-default | 230.003 | 227.550 to 230.903 | 1.5 % | 86 |  |
| encode/qr-url | gozxing-v3 | 226.741 | 225.058 to 230.521 | 2.4 % | 87 |  |
| encode/qr-url | go-qrcode-default | 267.630 | 266.270 to 270.952 | 1.7 % | 73 |  |
| encode/qr-url | go-qrcode-v3 | 266.397 | 266.030 to 269.255 | 1.2 % | 73 |  |
| decode-matrix/qr-url | featherqr-jit | 0.523 | 0.515 to 0.527 | 2.4 % | 35958 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.579 | 0.572 to 0.584 | 2.1 % | 32548 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.652 | 0.647 to 0.658 | 1.6 % | 29416 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.599 | 0.595 to 0.601 | 1.0 % | 32092 |  |
| decode-matrix/qr-url | rqrr-default | 164.007 | 163.868 to 165.150 | 0.8 % | 121 |  |
| decode-matrix/qr-url | rqrr-v3 | 162.710 | 162.647 to 163.799 | 0.7 % | 122 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.600 | 7.547 to 7.631 | 1.1 % | 2621 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 7.327 | 7.312 to 7.360 | 0.7 % | 2737 |  |
| decode-matrix/qr-url | zxing-net | 9.243 | 9.131 to 9.359 | 2.5 % | 2130 |  |
| decode-matrix/qr-url | codeglyphx | 7.769 | 7.685 to 7.873 | 2.4 % | 2517 |  |
| decode-matrix/qr-url | zxing-java | 8.589 | 8.546 to 8.898 | 4.1 % | 11015 |  |
| decode-matrix/qr-url | quirc-default | 5.572 | 5.550 to 5.618 | 1.2 % | 3540 |  |
| decode-matrix/qr-url | quirc-v3 | 5.398 | 5.350 to 5.403 | 1.0 % | 3682 |  |
| decode-matrix/qr-url | gozxing-default | 12.655 | 12.598 to 12.746 | 1.2 % | 1571 |  |
| decode-matrix/qr-url | gozxing-v3 | 12.779 | 12.736 to 12.843 | 0.8 % | 1551 |  |
| decode-image/qr-url | featherqr-jit | 19.817 | 19.741 to 20.508 | 3.9 % | 979 |  |
| decode-image/qr-url | featherqr-jit-noavx | 21.146 | 21.080 to 21.253 | 0.8 % | 939 |  |
| decode-image/qr-url | featherqr-aot-default | 25.140 | 25.093 to 25.268 | 0.7 % | 790 |  |
| decode-image/qr-url | featherqr-aot-v3 | 20.488 | 20.419 to 21.204 | 3.8 % | 941 |  |
| decode-image/qr-url | rqrr-default | 4245.798 | 4231.495 to 4379.064 | 3.5 % | 4 |  |
| decode-image/qr-url | rqrr-v3 | 3559.485 | 3544.915 to 3645.381 | 2.8 % | 5 |  |
| decode-image/qr-url | zxingcpp-default | 83.046 | 82.852 to 83.382 | 0.6 % | 239 |  |
| decode-image/qr-url | zxingcpp-v3 | 88.435 | 87.969 to 88.522 | 0.6 % | 225 |  |
| decode-image/qr-url | zxingcpp-net | 64.964 | 64.096 to 65.317 | 1.9 % | 305 |  |
| decode-image/qr-url | zxingcpp-net-own | 88.283 | 88.066 to 88.443 | 0.4 % | 225 |  |
| decode-image/qr-url | zxing-net | 274.639 | 272.056 to 277.549 | 2.0 % | 71 |  |
| decode-image/qr-url | codeglyphx | 481.280 | 472.270 to 490.579 | 3.8 % | 40 |  |
| decode-image/qr-url | boofcv | 609.031 | 570.576 to 614.537 | 7.2 % | 161 |  |
| decode-image/qr-url | zxing-java | 201.244 | 193.849 to 207.225 | 6.6 % | 491 |  |
| decode-image/qr-url | quirc-default | 811.817 | 811.517 to 816.134 | 0.6 % | 24 |  |
| decode-image/qr-url | quirc-v3 | 691.168 | 689.211 to 695.705 | 0.9 % | 28 |  |
| decode-image/qr-url | zbar | 1040.966 | 1032.901 to 1049.424 | 1.6 % | 19 |  |
| decode-image/qr-url | gozxing-default | 256.221 | 255.470 to 256.709 | 0.5 % | 77 |  |
| decode-image/qr-url | gozxing-v3 | 258.039 | 257.775 to 259.020 | 0.5 % | 77 |  |
| encode/qr-unicode | featherqr-jit | 1.631 | 1.604 to 1.689 | 5.2 % | 11605 |  |
| encode/qr-unicode | featherqr-jit-noavx | 2.844 | 2.820 to 2.947 | 4.5 % | 6710 |  |
| encode/qr-unicode | featherqr-aot-default | 3.506 | 3.495 to 3.566 | 2.0 % | 5569 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.003 | 1.988 to 2.059 | 3.5 % | 9341 |  |
| encode/qr-unicode | fast_qr-default | 57.399 | 57.308 to 57.968 | 1.1 % | 344 |  |
| encode/qr-unicode | fast_qr-v3 | 58.146 | 57.740 to 60.373 | 4.5 % | 331 |  |
| encode/qr-unicode | zxingcpp-default | 192.037 | 191.605 to 192.443 | 0.4 % | 103 |  |
| encode/qr-unicode | zxingcpp-v3 | 190.698 | 190.126 to 191.606 | 0.8 % | 103 |  |
| encode/qr-unicode | zint-default | 125.426 | 125.147 to 127.543 | 1.9 % | 156 |  |
| encode/qr-unicode | zint-v3 | 124.652 | 123.475 to 124.869 | 1.1 % | 159 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 277.940 | 274.462 to 281.779 | 2.6 % | 70 |  |
| encode/qr-unicode | qrcoder | 193.724 | 191.230 to 194.125 | 1.5 % | 100 |  |
| encode/qr-unicode | qrcodegenerator | 4.845 | 4.717 to 5.039 | 6.7 % | 3936 |  |
| encode/qr-unicode | codeglyphx | 237.494 | 234.363 to 245.471 | 4.7 % | 80 |  |
| encode/qr-unicode | zxing-java | 222.915 | 220.733 to 224.106 | 1.5 % | 445 |  |
| encode/qr-unicode | libqrencode | 68.637 | 68.479 to 69.348 | 1.3 % | 288 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 341.744 | 340.603 to 344.580 | 1.2 % | 58 |  |
| encode/qr-unicode | gozxing-v3 | 342.655 | 339.643 to 344.425 | 1.4 % | 58 |  |
| encode/qr-unicode | go-qrcode-default | 430.941 | 429.313 to 438.597 | 2.2 % | 45 |  |
| encode/qr-unicode | go-qrcode-v3 | 435.004 | 432.948 to 438.024 | 1.2 % | 45 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.658 | 0.649 to 0.666 | 2.6 % | 28861 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.794 | 0.792 to 0.813 | 2.6 % | 23676 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.894 | 0.891 to 0.904 | 1.4 % | 21250 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 0.757 | 0.752 to 0.761 | 1.2 % | 25072 |  |
| decode-matrix/qr-unicode | rqrr-default | 302.505 | 302.288 to 304.917 | 0.9 % | 65 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 300.718 | 300.593 to 303.257 | 0.9 % | 65 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 9.747 | 9.715 to 9.780 | 0.7 % | 2042 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 9.621 | 9.489 to 9.630 | 1.5 % | 2105 |  |
| decode-matrix/qr-unicode | zxing-net | 16.518 | 16.449 to 16.701 | 1.5 % | 1194 |  |
| decode-matrix/qr-unicode | codeglyphx | 11.460 | 11.404 to 11.634 | 2.0 % | 1703 |  |
| decode-matrix/qr-unicode | zxing-java | 15.737 | 15.489 to 15.886 | 2.5 % | 6213 |  |
| decode-matrix/qr-unicode | quirc-default | 8.198 | 8.170 to 8.222 | 0.6 % | 2417 |  |
| decode-matrix/qr-unicode | quirc-v3 | 7.918 | 7.863 to 7.994 | 1.7 % | 2488 |  |
| decode-matrix/qr-unicode | gozxing-default | 21.373 | 21.347 to 21.512 | 0.8 % | 928 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 21.554 | 21.539 to 21.694 | 0.7 % | 923 |  |
| decode-image/qr-unicode | featherqr-jit | 21.109 | 21.045 to 21.243 | 0.9 % | 934 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 23.892 | 23.793 to 24.294 | 2.1 % | 832 |  |
| decode-image/qr-unicode | featherqr-aot-default | 28.092 | 28.075 to 28.192 | 0.4 % | 705 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 22.142 | 22.014 to 22.306 | 1.3 % | 894 |  |
| decode-image/qr-unicode | rqrr-default | 4673.837 | 4667.472 to 4736.461 | 1.5 % | 4 |  |
| decode-image/qr-unicode | rqrr-v3 | 3953.032 | 3951.157 to 4018.560 | 1.7 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 98.191 | 97.979 to 98.483 | 0.5 % | 202 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 104.259 | 104.038 to 104.612 | 0.6 % | 191 |  |
| decode-image/qr-unicode | zxingcpp-net | 77.332 | 77.153 to 77.899 | 1.0 % | 256 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 105.000 | 104.844 to 105.548 | 0.7 % | 190 |  |
| decode-image/qr-unicode | zxing-net | 340.379 | 337.247 to 343.241 | 1.8 % | 58 |  |
| decode-image/qr-unicode | codeglyphx | 598.285 | 590.813 to 611.856 | 3.5 % | 32 |  |
| decode-image/qr-unicode | boofcv | 642.793 | 627.399 to 668.213 | 6.3 % | 146 |  |
| decode-image/qr-unicode | zxing-java | 251.160 | 242.287 to 263.905 | 8.6 % | 373 |  |
| decode-image/qr-unicode | quirc-default | 870.373 | 867.970 to 875.660 | 0.9 % | 22 |  |
| decode-image/qr-unicode | quirc-v3 | 740.048 | 739.537 to 748.766 | 1.2 % | 26 |  |
| decode-image/qr-unicode | zbar | 1307.995 | 1296.460 to 1315.410 | 1.4 % | 15 |  |
| decode-image/qr-unicode | gozxing-default | 319.368 | 319.172 to 321.222 | 0.6 % | 62 |  |
| decode-image/qr-unicode | gozxing-v3 | 322.996 | 322.872 to 325.455 | 0.8 % | 61 |  |
| encode/qr-wifi | featherqr-jit | 1.438 | 1.432 to 1.465 | 2.2 % | 11647 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.421 | 2.389 to 2.469 | 3.3 % | 7990 |  |
| encode/qr-wifi | featherqr-aot-default | 2.936 | 2.932 to 2.982 | 1.7 % | 6652 |  |
| encode/qr-wifi | featherqr-aot-v3 | 1.810 | 1.805 to 1.854 | 2.7 % | 10341 |  |
| encode/qr-wifi | fast_qr-default | 45.711 | 45.587 to 46.031 | 1.0 % | 433 |  |
| encode/qr-wifi | fast_qr-v3 | 45.824 | 45.724 to 46.054 | 0.7 % | 434 |  |
| encode/qr-wifi | zxingcpp-default | 131.222 | 131.077 to 131.600 | 0.4 % | 151 |  |
| encode/qr-wifi | zxingcpp-v3 | 132.502 | 132.213 to 133.542 | 1.0 % | 149 |  |
| encode/qr-wifi | zint-default | 84.661 | 84.317 to 85.884 | 1.9 % | 232 |  |
| encode/qr-wifi | zint-v3 | 82.235 | 81.708 to 82.821 | 1.4 % | 240 |  |
| encode/qr-wifi | zxingcpp-net | 130.468 | 129.962 to 131.016 | 0.8 % | 151 |  |
| encode/qr-wifi | zxingcpp-net-own | 126.743 | 126.125 to 127.381 | 1.0 % | 156 |  |
| encode/qr-wifi | zxing-net | 194.328 | 189.989 to 199.290 | 4.8 % | 99 |  |
| encode/qr-wifi | qrcoder | 120.187 | 117.371 to 129.873 | 10.4 % | 152 |  |
| encode/qr-wifi | qrcodegenerator | 3.992 | 3.948 to 4.084 | 3.4 % | 4885 |  |
| encode/qr-wifi | codeglyphx | 166.278 | 159.287 to 167.984 | 5.2 % | 117 |  |
| encode/qr-wifi | zxing-java | 148.202 | 145.745 to 150.224 | 3.0 % | 664 |  |
| encode/qr-wifi | libqrencode | 43.784 | 43.504 to 44.276 | 1.8 % | 453 |  |
| encode/qr-wifi | qrcode-default | 267.023 | 264.889 to 268.683 | 1.4 % | 74 |  |
| encode/qr-wifi | qrcode-v3 | 252.923 | 252.428 to 254.922 | 1.0 % | 78 |  |
| encode/qr-wifi | gozxing-default | 230.631 | 230.228 to 232.858 | 1.1 % | 86 |  |
| encode/qr-wifi | gozxing-v3 | 230.635 | 226.547 to 230.744 | 1.8 % | 86 |  |
| encode/qr-wifi | go-qrcode-default | 269.388 | 265.273 to 271.899 | 2.5 % | 73 |  |
| encode/qr-wifi | go-qrcode-v3 | 269.061 | 267.327 to 271.345 | 1.5 % | 73 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.536 | 0.527 to 0.541 | 2.6 % | 35087 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.592 | 0.584 to 0.602 | 3.1 % | 31653 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.670 | 0.663 to 0.677 | 2.1 % | 28526 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.613 | 0.610 to 0.617 | 1.2 % | 31402 |  |
| decode-matrix/qr-wifi | rqrr-default | 162.936 | 162.762 to 163.665 | 0.6 % | 122 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 161.786 | 161.691 to 162.154 | 0.3 % | 123 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.383 | 7.364 to 7.403 | 0.5 % | 2694 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 7.190 | 7.141 to 7.248 | 1.5 % | 2777 |  |
| decode-matrix/qr-wifi | zxing-net | 9.266 | 9.206 to 9.495 | 3.1 % | 2099 |  |
| decode-matrix/qr-wifi | codeglyphx | 6.898 | 6.803 to 7.026 | 3.2 % | 2846 |  |
| decode-matrix/qr-wifi | zxing-java | 8.558 | 8.523 to 8.854 | 3.9 % | 11023 |  |
| decode-matrix/qr-wifi | quirc-default | 5.576 | 5.572 to 5.599 | 0.5 % | 3551 |  |
| decode-matrix/qr-wifi | quirc-v3 | 5.352 | 5.318 to 5.384 | 1.2 % | 3694 |  |
| decode-matrix/qr-wifi | gozxing-default | 12.870 | 12.856 to 12.914 | 0.4 % | 1543 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 12.978 | 12.961 to 12.992 | 0.2 % | 1536 |  |
| decode-image/qr-wifi | featherqr-jit | 18.703 | 18.547 to 18.811 | 1.4 % | 1071 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 19.979 | 19.895 to 20.076 | 0.9 % | 989 |  |
| decode-image/qr-wifi | featherqr-aot-default | 23.858 | 23.797 to 23.936 | 0.6 % | 832 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 19.286 | 19.225 to 19.473 | 1.3 % | 1025 |  |
| decode-image/qr-wifi | rqrr-default | 4222.583 | 4217.925 to 4348.673 | 3.1 % | 4 |  |
| decode-image/qr-wifi | rqrr-v3 | 3533.875 | 3530.566 to 3605.404 | 2.1 % | 5 |  |
| decode-image/qr-wifi | zxingcpp-default | 84.136 | 83.961 to 84.208 | 0.3 % | 237 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 89.952 | 89.821 to 90.108 | 0.3 % | 221 |  |
| decode-image/qr-wifi | zxingcpp-net | 65.883 | 65.311 to 66.227 | 1.4 % | 300 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 89.660 | 89.605 to 90.270 | 0.7 % | 221 |  |
| decode-image/qr-wifi | zxing-net | 271.411 | 265.871 to 275.981 | 3.7 % | 72 |  |
| decode-image/qr-wifi | codeglyphx | 475.209 | 471.510 to 487.986 | 3.5 % | 40 |  |
| decode-image/qr-wifi | boofcv | 613.923 | 604.304 to 621.876 | 2.9 % | 158 |  |
| decode-image/qr-wifi | zxing-java | 191.414 | 185.264 to 203.976 | 9.8 % | 498 |  |
| decode-image/qr-wifi | quirc-default | 805.222 | 804.756 to 807.637 | 0.4 % | 24 |  |
| decode-image/qr-wifi | quirc-v3 | 683.219 | 682.020 to 683.907 | 0.3 % | 29 |  |
| decode-image/qr-wifi | zbar | 1049.810 | 1044.379 to 1060.183 | 1.5 % | 18 |  |
| decode-image/qr-wifi | gozxing-default | 252.582 | 251.973 to 254.157 | 0.9 % | 78 |  |
| decode-image/qr-wifi | gozxing-v3 | 255.658 | 254.192 to 255.876 | 0.7 % | 78 |  |
| encode/microqr-numeric | featherqr-jit | 0.160 | 0.157 to 0.160 | 2.4 % | 106506 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.196 | 0.194 to 0.199 | 2.3 % | 89182 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.237 | 0.236 to 0.238 | 0.8 % | 75307 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.216 | 0.215 to 0.217 | 1.0 % | 81337 |  |
| encode/microqr-numeric | zxingcpp-default | 5.197 | 5.168 to 5.204 | 0.7 % | 3789 |  |
| encode/microqr-numeric | zxingcpp-v3 | 6.733 | 6.707 to 6.742 | 0.5 % | 2946 |  |
| encode/microqr-numeric | zint-default | 1.681 | 1.672 to 1.684 | 0.7 % | 11715 |  |
| encode/microqr-numeric | zint-v3 | 1.659 | 1.657 to 1.666 | 0.6 % | 11848 |  |
| encode/microqr-numeric | zxingcpp-net | 5.241 | 5.229 to 5.284 | 1.0 % | 3729 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.296 | 5.276 to 5.368 | 1.7 % | 3682 |  |
| encode/microqr-numeric | qrcoder | 3.902 | 3.859 to 3.964 | 2.7 % | 5068 |  |
| encode/microqr-numeric | codeglyphx | 2.706 | 2.631 to 2.748 | 4.3 % | 7329 |  |
| encode/microqr-numeric | libqrencode | 1.136 | 1.128 to 1.141 | 1.2 % | 17199 |  |
| encode/microqr-numeric | qrcode-default | 2.299 | 2.286 to 2.308 | 0.9 % | 8567 |  |
| encode/microqr-numeric | qrcode-v3 | 2.231 | 2.219 to 2.238 | 0.9 % | 8804 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.227 | 0.226 to 0.229 | 1.3 % | 79633 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.243 | 0.240 to 0.244 | 1.6 % | 75100 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.261 | 0.259 to 0.262 | 1.2 % | 68823 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.244 | 0.244 to 0.255 | 4.7 % | 71140 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.758 | 1.756 to 1.762 | 0.3 % | 11251 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 1.744 | 1.738 to 1.749 | 0.6 % | 11417 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.362 | 1.353 to 1.415 | 4.5 % | 13965 |  |
| decode-image/microqr-numeric | featherqr-jit | 5.523 | 5.520 to 5.549 | 0.5 % | 3511 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 5.821 | 5.779 to 5.845 | 1.1 % | 3398 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 6.705 | 6.687 to 6.725 | 0.6 % | 2961 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 5.649 | 5.642 to 5.662 | 0.4 % | 3517 |  |
| decode-image/microqr-numeric | zxingcpp-default | 95.516 | 95.312 to 95.880 | 0.6 % | 208 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 92.844 | 92.660 to 93.206 | 0.6 % | 214 |  |
| decode-image/microqr-numeric | zxingcpp-net | 90.615 | 90.195 to 91.219 | 1.1 % | 218 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 97.138 | 96.641 to 97.268 | 0.6 % | 205 |  |
| decode-image/microqr-numeric | codeglyphx | 105.737 | 104.392 to 106.221 | 1.7 % | 178 |  |
| decode-image/microqr-numeric | boofcv | 189.232 | 185.628 to 199.443 | 7.3 % | 501 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.197 | 0.193 to 0.206 | 6.6 % | 87700 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.250 | 0.246 to 0.255 | 3.7 % | 70558 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.297 | 0.294 to 0.300 | 2.2 % | 61780 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.261 | 0.259 to 0.276 | 6.5 % | 66137 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.080 | 6.038 to 6.084 | 0.8 % | 3243 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 7.825 | 7.813 to 7.843 | 0.4 % | 2531 |  |
| encode/microqr-alphanumeric | zint-default | 2.211 | 2.210 to 2.218 | 0.4 % | 8905 |  |
| encode/microqr-alphanumeric | zint-v3 | 2.167 | 2.158 to 2.179 | 1.0 % | 9109 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.188 | 6.172 to 6.223 | 0.8 % | 3180 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.141 | 6.123 to 6.236 | 1.8 % | 3166 |  |
| encode/microqr-alphanumeric | qrcoder | 5.350 | 5.311 to 5.435 | 2.3 % | 3716 |  |
| encode/microqr-alphanumeric | codeglyphx | 3.873 | 3.757 to 4.081 | 8.4 % | 5034 |  |
| encode/microqr-alphanumeric | libqrencode | 1.561 | 1.531 to 1.574 | 2.8 % | 12462 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.299 | 0.298 to 0.305 | 2.4 % | 62203 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.326 | 0.325 to 0.328 | 1.0 % | 57642 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.346 | 0.345 to 0.350 | 1.5 % | 52512 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.325 | 0.321 to 0.326 | 1.6 % | 57313 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.674 | 2.664 to 2.688 | 0.9 % | 7394 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 2.717 | 2.705 to 2.735 | 1.1 % | 7302 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 1.751 | 1.726 to 1.806 | 4.6 % | 10946 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 7.133 | 7.092 to 7.155 | 0.9 % | 2686 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 7.331 | 7.314 to 7.419 | 1.4 % | 2674 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 8.510 | 8.497 to 8.568 | 0.8 % | 2322 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 7.699 | 7.663 to 7.884 | 2.9 % | 2523 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 102.716 | 102.403 to 103.286 | 0.9 % | 193 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 100.862 | 100.405 to 101.312 | 0.9 % | 197 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 98.136 | 97.630 to 98.964 | 1.4 % | 201 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 104.731 | 104.496 to 105.376 | 0.8 % | 189 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 142.997 | 142.177 to 145.591 | 2.4 % | 130 |  |
| decode-image/microqr-alphanumeric | boofcv | 245.540 | 243.163 to 250.445 | 3.0 % | 386 |  |
| encode/microqr-byte | featherqr-jit | 0.195 | 0.193 to 0.199 | 2.7 % | 88041 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.304 | 0.303 to 0.305 | 0.8 % | 59178 |  |
| encode/microqr-byte | featherqr-aot-default | 0.361 | 0.357 to 0.364 | 1.9 % | 51063 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.269 | 0.266 to 0.271 | 1.8 % | 67147 |  |
| encode/microqr-byte | zxingcpp-default | 6.258 | 6.228 to 6.312 | 1.3 % | 3139 |  |
| encode/microqr-byte | zxingcpp-v3 | 8.370 | 8.345 to 8.440 | 1.1 % | 2352 |  |
| encode/microqr-byte | zint-default | 2.317 | 2.313 to 2.334 | 0.9 % | 8499 |  |
| encode/microqr-byte | zint-v3 | 2.321 | 2.314 to 2.337 | 1.0 % | 8502 |  |
| encode/microqr-byte | zxingcpp-net | 6.553 | 6.533 to 6.615 | 1.3 % | 2998 |  |
| encode/microqr-byte | zxingcpp-net-own | 6.506 | 6.462 to 6.570 | 1.7 % | 3015 |  |
| encode/microqr-byte | qrcoder | 6.986 | 6.964 to 7.210 | 3.5 % | 2211 |  |
| encode/microqr-byte | codeglyphx | 4.989 | 4.795 to 5.195 | 8.0 % | 3807 |  |
| encode/microqr-byte | libqrencode | 2.055 | 2.046 to 2.079 | 1.6 % | 9553 |  |
| encode/microqr-byte | qrcode-default | 3.864 | 3.852 to 3.881 | 0.7 % | 5137 |  |
| encode/microqr-byte | qrcode-v3 | 3.708 | 3.695 to 3.731 | 1.0 % | 5335 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.378 | 0.377 to 0.381 | 1.2 % | 50732 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.403 | 0.401 to 0.405 | 0.9 % | 46639 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.436 | 0.434 to 0.441 | 1.5 % | 42132 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.412 | 0.410 to 0.413 | 0.8 % | 44778 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 2.817 | 2.808 to 2.846 | 1.4 % | 7000 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 2.883 | 2.878 to 3.011 | 4.6 % | 6676 |  |
| decode-matrix/microqr-byte | codeglyphx | 2.595 | 2.543 to 2.610 | 2.6 % | 7612 |  |
| decode-image/microqr-byte | featherqr-jit | 6.584 | 6.504 to 6.604 | 1.5 % | 3023 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 7.059 | 6.997 to 7.100 | 1.5 % | 2799 |  |
| decode-image/microqr-byte | featherqr-aot-default | 8.287 | 8.275 to 8.335 | 0.7 % | 2387 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 6.953 | 6.881 to 7.185 | 4.4 % | 2781 |  |
| decode-image/microqr-byte | zxingcpp-default | 102.814 | 102.756 to 103.403 | 0.6 % | 192 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 101.170 | 100.989 to 102.001 | 1.0 % | 195 |  |
| decode-image/microqr-byte | zxingcpp-net | 96.780 | 96.491 to 97.860 | 1.4 % | 204 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 104.908 | 104.642 to 106.144 | 1.4 % | 188 |  |
| decode-image/microqr-byte | codeglyphx | 182.582 | 180.582 to 182.762 | 1.2 % | 105 |  |
| decode-image/microqr-byte | boofcv | 271.290 | 270.146 to 276.068 | 2.2 % | 359 |  |
| encode/rmqr-numeric | featherqr-jit | 0.184 | 0.177 to 0.196 | 10.5 % | 93686 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.207 | 0.206 to 0.217 | 5.6 % | 83237 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.236 | 0.235 to 0.238 | 1.1 % | 75978 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.237 | 0.237 to 0.243 | 2.6 % | 74642 |  |
| encode/rmqr-numeric | zxingcpp-default | 4.793 | 4.763 to 4.829 | 1.4 % | 4109 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 5.799 | 5.781 to 5.840 | 1.0 % | 3406 |  |
| encode/rmqr-numeric | zint-default | 1.504 | 1.504 to 1.510 | 0.4 % | 13032 |  |
| encode/rmqr-numeric | zint-v3 | 1.482 | 1.475 to 1.491 | 1.1 % | 13213 |  |
| encode/rmqr-numeric | zxingcpp-net | 4.899 | 4.875 to 4.939 | 1.3 % | 3996 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 4.882 | 4.857 to 4.901 | 0.9 % | 4024 |  |
| encode/rmqr-numeric | codeglyphx | 1.699 | 1.656 to 1.729 | 4.3 % | 11441 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.163 | 0.161 to 0.170 | 5.4 % | 101118 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.187 | 0.185 to 0.188 | 1.4 % | 84902 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.220 | 0.219 to 0.222 | 1.0 % | 80764 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.190 | 0.186 to 0.191 | 2.9 % | 93199 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.521 | 2.519 to 2.527 | 0.3 % | 7877 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 2.423 | 2.421 to 2.458 | 1.5 % | 8097 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 2.482 | 2.445 to 2.499 | 2.2 % | 7948 |  |
| decode-image/rmqr-numeric | featherqr-jit | 6.531 | 6.460 to 6.681 | 3.4 % | 3018 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 6.973 | 6.911 to 7.009 | 1.4 % | 2829 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 8.378 | 8.368 to 8.408 | 0.5 % | 2363 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 6.894 | 6.873 to 6.996 | 1.8 % | 2845 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 118.648 | 118.423 to 118.897 | 0.4 % | 167 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 116.096 | 116.052 to 116.963 | 0.8 % | 171 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 109.958 | 109.914 to 110.394 | 0.4 % | 180 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 121.217 | 121.003 to 121.410 | 0.3 % | 164 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.320 | 0.318 to 0.338 | 6.1 % | 55024 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.409 | 0.401 to 0.416 | 3.6 % | 44993 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.444 | 0.438 to 0.595 | 35.2 % | 32561 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.394 | 0.392 to 0.398 | 1.4 % | 47290 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 9.836 | 9.797 to 9.891 | 1.0 % | 2017 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 11.003 | 10.989 to 11.060 | 0.6 % | 1808 |  |
| encode/rmqr-alphanumeric | zint-default | 4.189 | 4.174 to 4.274 | 2.4 % | 4640 |  |
| encode/rmqr-alphanumeric | zint-v3 | 4.094 | 4.070 to 4.130 | 1.5 % | 4844 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 9.752 | 9.723 to 9.833 | 1.1 % | 2025 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 9.488 | 9.462 to 9.577 | 1.2 % | 2071 |  |
| encode/rmqr-alphanumeric | codeglyphx | 4.391 | 4.373 to 4.445 | 1.7 % | 4470 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.305 | 0.303 to 0.306 | 1.1 % | 57610 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.355 | 0.348 to 0.361 | 3.7 % | 51156 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.424 | 0.421 to 0.437 | 3.8 % | 43334 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.359 | 0.353 to 0.369 | 4.5 % | 51256 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 5.754 | 5.749 to 5.801 | 0.9 % | 3431 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 5.579 | 5.571 to 5.680 | 2.0 % | 3538 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 6.985 | 6.961 to 7.761 | 11.5 % | 2844 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 10.540 | 10.188 to 10.652 | 4.4 % | 1876 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 11.294 | 11.278 to 11.673 | 3.5 % | 1707 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 13.965 | 13.952 to 14.100 | 1.1 % | 1415 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 11.255 | 11.224 to 11.302 | 0.7 % | 1759 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 238.574 | 238.353 to 239.291 | 0.4 % | 83 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 230.683 | 230.391 to 232.340 | 0.8 % | 85 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 222.319 | 222.023 to 222.720 | 0.3 % | 89 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 244.958 | 243.878 to 247.655 | 1.5 % | 80 |  |
| encode/rmqr-byte | featherqr-jit | 0.982 | 0.962 to 0.986 | 2.4 % | 19560 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.519 | 1.479 to 1.674 | 12.9 % | 11973 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.541 | 1.532 to 1.561 | 1.9 % | 12548 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.206 | 1.194 to 1.222 | 2.3 % | 16108 |  |
| encode/rmqr-byte | zxingcpp-default | 29.576 | 29.438 to 29.672 | 0.8 % | 672 |  |
| encode/rmqr-byte | zxingcpp-v3 | 31.563 | 31.430 to 31.829 | 1.3 % | 626 |  |
| encode/rmqr-byte | zint-default | 15.098 | 15.068 to 15.332 | 1.7 % | 1297 |  |
| encode/rmqr-byte | zint-v3 | 14.752 | 14.682 to 14.806 | 0.8 % | 1345 |  |
| encode/rmqr-byte | zxingcpp-net | 30.161 | 30.118 to 30.326 | 0.7 % | 655 |  |
| encode/rmqr-byte | zxingcpp-net-own | 28.742 | 28.569 to 29.014 | 1.6 % | 687 |  |
| encode/rmqr-byte | codeglyphx | 16.223 | 15.542 to 16.434 | 5.5 % | 1215 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 0.891 | 0.882 to 0.922 | 4.6 % | 20315 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.181 | 1.160 to 1.217 | 4.8 % | 15709 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.366 | 1.363 to 1.374 | 0.8 % | 14334 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.006 | 1.002 to 1.012 | 0.9 % | 19356 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 20.112 | 20.090 to 20.208 | 0.6 % | 989 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 20.503 | 20.489 to 21.028 | 2.6 % | 954 |  |
| decode-matrix/rmqr-byte | codeglyphx | 30.707 | 30.302 to 31.061 | 2.5 % | 644 |  |
| decode-image/rmqr-byte | featherqr-jit | 26.424 | 26.276 to 26.464 | 0.7 % | 750 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 30.509 | 30.424 to 30.638 | 0.7 % | 652 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 38.874 | 38.778 to 38.992 | 0.5 % | 512 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 29.673 | 29.600 to 29.916 | 1.1 % | 667 |  |
| decode-image/rmqr-byte | zxingcpp-default | 532.124 | 529.831 to 534.690 | 0.9 % | 37 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 525.562 | 523.572 to 527.103 | 0.7 % | 37 |  |
| decode-image/rmqr-byte | zxingcpp-net | 485.868 | 483.506 to 493.923 | 2.1 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 556.767 | 555.764 to 559.706 | 0.7 % | 35 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 0.990 (1.00) | 1.522 (1.54) | 1.883 (1.90) | 1.217 (1.23) | 27.278 (27.56) | 27.353 (27.64) | 38.628 (39.03) | 46.391 (46.88) | 16.578 (16.75) | 16.083 (16.25) | 39.466 (39.88) | 41.537 (41.97) | 55.966 (56.55) | 25.510 (25.78) | 3.019 (3.05) | 62.910 (63.57) | 31.612 (31.94) | 17.069 (17.25) | 107.654 (108.78) | 90.521 (91.46) | 63.426 (64.09) | 66.764 (67.46) | 82.094 (82.95) | 81.656 (82.51) |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.336 (1.00) | 0.377 (1.12) | 0.421 (1.25) | 0.382 (1.14) |  |  | 3.901 (11.61) | 3.695 (10.99) |  |  |  |  | 2.343 (6.97) |  |  | 2.732 (8.13) | 2.073 (6.17) |  |  |  | 3.881 (11.55) | 3.988 (11.87) |  |  | 34.505 (102.67) | 34.553 (102.81) | 1.918 (5.71) | 1.962 (5.84) |  |  |
| decode-image/qr-numeric | 13.801 (1.00) | 14.500 (1.05) | 16.984 (1.23) | 14.044 (1.02) |  |  | 86.043 (6.23) | 87.255 (6.32) |  |  | 72.436 (5.25) | 89.281 (6.47) | 160.295 (11.61) |  |  | 286.174 (20.74) | 110.135 (7.98) |  |  |  | 148.769 (10.78) | 150.590 (10.91) |  |  | 3111.806 (225.48) | 2561.911 (185.64) | 599.615 (43.45) | 505.471 (36.63) | 459.242 (33.28) | 627.784 (45.49) |
| encode/qr-alphanumeric | 1.268 (1.00) | 2.019 (1.59) | 2.515 (1.98) | 1.573 (1.24) | 35.252 (27.81) | 35.765 (28.21) | 79.956 (63.07) | 84.809 (66.90) | 50.171 (39.57) | 41.741 (32.92) | 80.000 (63.10) | 77.372 (61.03) | 115.120 (90.80) | 55.907 (44.10) | 3.739 (2.95) | 104.012 (82.04) | 85.991 (67.83) | 24.196 (19.09) | 181.704 (143.32) | 166.585 (131.40) | 136.031 (107.30) | 134.578 (106.15) | 155.098 (122.34) | 156.002 (123.05) |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.440 (1.00) | 0.490 (1.11) | 0.555 (1.26) | 0.514 (1.17) |  |  | 5.400 (12.27) | 5.088 (11.56) |  |  |  |  | 4.470 (10.16) |  |  | 4.106 (9.33) | 3.800 (8.63) |  |  |  | 6.805 (15.47) | 6.887 (15.65) |  |  | 72.938 (165.75) | 72.585 (164.95) | 3.601 (8.18) | 3.424 (7.78) |  |  |
| decode-image/qr-alphanumeric | 16.486 (1.00) | 18.409 (1.12) | 21.354 (1.30) | 17.471 (1.06) |  |  | 70.825 (4.30) | 74.376 (4.51) |  |  | 54.138 (3.28) | 74.307 (4.51) | 213.675 (12.96) |  |  | 381.137 (23.12) | 157.023 (9.52) |  |  |  | 199.542 (12.10) | 201.259 (12.21) |  |  | 3830.524 (232.35) | 3170.481 (192.32) | 735.413 (44.61) | 621.191 (37.68) | 510.626 (30.97) | 821.834 (49.85) |
| encode/qr-url | 1.599 (1.00) | 2.552 (1.60) | 3.063 (1.92) | 1.946 (1.22) | 45.776 (28.62) | 45.988 (28.75) | 131.003 (81.91) | 131.276 (82.08) | 84.433 (52.79) | 80.161 (50.12) | 127.807 (79.91) | 124.053 (77.56) | 192.592 (120.42) | 136.378 (85.27) | 4.067 (2.54) | 164.003 (102.54) | 147.570 (92.27) | 44.880 (28.06) | 266.083 (166.37) | 252.409 (157.82) | 230.003 (143.81) | 226.741 (141.77) | 267.630 (167.34) | 266.397 (166.57) |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.523 (1.00) | 0.579 (1.11) | 0.652 (1.25) | 0.599 (1.14) |  |  | 7.600 (14.52) | 7.327 (14.00) |  |  |  |  | 9.243 (17.66) |  |  | 7.769 (14.85) | 8.589 (16.41) |  |  |  | 12.655 (24.18) | 12.779 (24.42) |  |  | 164.007 (313.42) | 162.710 (310.94) | 5.572 (10.65) | 5.398 (10.32) |  |  |
| decode-image/qr-url | 19.817 (1.00) | 21.146 (1.07) | 25.140 (1.27) | 20.488 (1.03) |  |  | 83.046 (4.19) | 88.435 (4.46) |  |  | 64.964 (3.28) | 88.283 (4.45) | 274.639 (13.86) |  |  | 481.280 (24.29) | 201.244 (10.16) |  |  |  | 256.221 (12.93) | 258.039 (13.02) |  |  | 4245.798 (214.25) | 3559.485 (179.62) | 811.817 (40.97) | 691.168 (34.88) | 609.031 (30.73) | 1040.966 (52.53) |
| encode/qr-unicode | 1.631 (1.00) | 2.844 (1.74) | 3.506 (2.15) | 2.003 (1.23) | 57.399 (35.19) | 58.146 (35.65) | 192.037 (117.74) | 190.698 (116.92) | 125.426 (76.90) | 124.652 (76.43) | rejected | rejected | 277.940 (170.41) | 193.724 (118.78) | 4.845 (2.97) | 237.494 (145.61) | 222.915 (136.68) | 68.637 (42.08) | rejected | rejected | 341.744 (209.53) | 342.655 (210.09) | 430.941 (264.22) | 435.004 (266.71) |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.658 (1.00) | 0.794 (1.21) | 0.894 (1.36) | 0.757 (1.15) |  |  | 9.747 (14.81) | 9.621 (14.62) |  |  |  |  | 16.518 (25.10) |  |  | 11.460 (17.42) | 15.737 (23.92) |  |  |  | 21.373 (32.48) | 21.554 (32.76) |  |  | 302.505 (459.74) | 300.718 (457.02) | 8.198 (12.46) | 7.918 (12.03) |  |  |
| decode-image/qr-unicode | 21.109 (1.00) | 23.892 (1.13) | 28.092 (1.33) | 22.142 (1.05) |  |  | 98.191 (4.65) | 104.259 (4.94) |  |  | 77.332 (3.66) | 105.000 (4.97) | 340.379 (16.12) |  |  | 598.285 (28.34) | 251.160 (11.90) |  |  |  | 319.368 (15.13) | 322.996 (15.30) |  |  | 4673.837 (221.42) | 3953.032 (187.27) | 870.373 (41.23) | 740.048 (35.06) | 642.793 (30.45) | 1307.995 (61.96) |
| encode/qr-wifi | 1.438 (1.00) | 2.421 (1.68) | 2.936 (2.04) | 1.810 (1.26) | 45.711 (31.79) | 45.824 (31.87) | 131.222 (91.26) | 132.502 (92.15) | 84.661 (58.88) | 82.235 (57.19) | 130.468 (90.74) | 126.743 (88.15) | 194.328 (135.15) | 120.187 (83.59) | 3.992 (2.78) | 166.278 (115.64) | 148.202 (103.07) | 43.784 (30.45) | 267.023 (185.71) | 252.923 (175.90) | 230.631 (160.40) | 230.635 (160.40) | 269.388 (187.35) | 269.061 (187.13) |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.536 (1.00) | 0.592 (1.10) | 0.670 (1.25) | 0.613 (1.14) |  |  | 7.383 (13.78) | 7.190 (13.42) |  |  |  |  | 9.266 (17.29) |  |  | 6.898 (12.87) | 8.558 (15.97) |  |  |  | 12.870 (24.02) | 12.978 (24.22) |  |  | 162.936 (304.10) | 161.786 (301.96) | 5.576 (10.41) | 5.352 (9.99) |  |  |
| decode-image/qr-wifi | 18.703 (1.00) | 19.979 (1.07) | 23.858 (1.28) | 19.286 (1.03) |  |  | 84.136 (4.50) | 89.952 (4.81) |  |  | 65.883 (3.52) | 89.660 (4.79) | 271.411 (14.51) |  |  | 475.209 (25.41) | 191.414 (10.23) |  |  |  | 252.582 (13.51) | 255.658 (13.67) |  |  | 4222.583 (225.77) | 3533.875 (188.95) | 805.222 (43.05) | 683.219 (36.53) | 613.923 (32.83) | 1049.810 (56.13) |
| encode/microqr-numeric | 0.160 (1.00) | 0.196 (1.23) | 0.237 (1.48) | 0.216 (1.35) |  |  | 5.197 (32.57) | 6.733 (42.19) | 1.681 (10.53) | 1.659 (10.39) | 5.241 (32.84) | 5.296 (33.19) |  | 3.902 (24.45) |  | 2.706 (16.96) |  | 1.136 (7.12) | 2.299 (14.41) | 2.231 (13.98) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.227 (1.00) | 0.243 (1.07) | 0.261 (1.15) | 0.244 (1.08) |  |  | 1.758 (7.76) | 1.744 (7.70) |  |  |  |  |  |  |  | 1.362 (6.01) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 5.523 (1.00) | 5.821 (1.05) | 6.705 (1.21) | 5.649 (1.02) |  |  | 95.516 (17.29) | 92.844 (16.81) |  |  | 90.615 (16.41) | 97.138 (17.59) |  |  |  | 105.737 (19.14) |  |  |  |  |  |  |  |  |  |  |  |  | 189.232 (34.26) |  |
| encode/microqr-alphanumeric | 0.197 (1.00) | 0.250 (1.27) | 0.297 (1.51) | 0.261 (1.32) |  |  | 6.080 (30.82) | 7.825 (39.67) | 2.211 (11.21) | 2.167 (10.99) | 6.188 (31.37) | 6.141 (31.13) |  | 5.350 (27.12) |  | 3.873 (19.63) |  | 1.561 (7.91) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.299 (1.00) | 0.326 (1.09) | 0.346 (1.16) | 0.325 (1.08) |  |  | 2.674 (8.93) | 2.717 (9.07) |  |  |  |  |  |  |  | 1.751 (5.85) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 7.133 (1.00) | 7.331 (1.03) | 8.510 (1.19) | 7.699 (1.08) |  |  | 102.716 (14.40) | 100.862 (14.14) |  |  | 98.136 (13.76) | 104.731 (14.68) |  |  |  | 142.997 (20.05) |  |  |  |  |  |  |  |  |  |  |  |  | 245.540 (34.43) |  |
| encode/microqr-byte | 0.195 (1.00) | 0.304 (1.56) | 0.361 (1.85) | 0.269 (1.38) |  |  | 6.258 (32.07) | 8.370 (42.89) | 2.317 (11.87) | 2.321 (11.89) | 6.553 (33.58) | 6.506 (33.34) |  | 6.986 (35.80) |  | 4.989 (25.57) |  | 2.055 (10.53) | 3.864 (19.80) | 3.708 (19.00) |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.378 (1.00) | 0.403 (1.07) | 0.436 (1.16) | 0.412 (1.09) |  |  | 2.817 (7.46) | 2.883 (7.64) |  |  |  |  |  |  |  | 2.595 (6.87) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 6.584 (1.00) | 7.059 (1.07) | 8.287 (1.26) | 6.953 (1.06) |  |  | 102.814 (15.62) | 101.170 (15.37) |  |  | 96.780 (14.70) | 104.908 (15.93) |  |  |  | 182.582 (27.73) |  |  |  |  |  |  |  |  |  |  |  |  | 271.290 (41.20) |  |
| encode/rmqr-numeric | 0.184 (1.00) | 0.207 (1.12) | 0.236 (1.28) | 0.237 (1.29) |  |  | 4.793 (26.05) | 5.799 (31.52) | 1.504 (8.17) | 1.482 (8.06) | 4.899 (26.63) | 4.882 (26.54) |  |  |  | 1.699 (9.23) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.163 (1.00) | 0.187 (1.15) | 0.220 (1.35) | 0.190 (1.17) |  |  | 2.521 (15.50) | 2.423 (14.90) |  |  |  |  |  |  |  | 2.482 (15.27) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 6.531 (1.00) | 6.973 (1.07) | 8.378 (1.28) | 6.894 (1.06) |  |  | 118.648 (18.17) | 116.096 (17.78) |  |  | 109.958 (16.84) | 121.217 (18.56) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.320 (1.00) | 0.409 (1.28) | 0.444 (1.39) | 0.394 (1.23) |  |  | 9.836 (30.77) | 11.003 (34.42) | 4.189 (13.10) | 4.094 (12.81) | 9.752 (30.50) | 9.488 (29.68) |  |  |  | 4.391 (13.74) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.305 (1.00) | 0.355 (1.16) | 0.424 (1.39) | 0.359 (1.18) |  |  | 5.754 (18.86) | 5.579 (18.29) |  |  |  |  |  |  |  | 6.985 (22.90) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 10.540 (1.00) | 11.294 (1.07) | 13.965 (1.32) | 11.255 (1.07) |  |  | 238.574 (22.63) | 230.683 (21.89) |  |  | 222.319 (21.09) | 244.958 (23.24) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 0.982 (1.00) | 1.519 (1.55) | 1.541 (1.57) | 1.206 (1.23) |  |  | 29.576 (30.11) | 31.563 (32.14) | 15.098 (15.37) | 14.752 (15.02) | 30.161 (30.71) | 28.742 (29.26) |  |  |  | 16.223 (16.52) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 0.891 (1.00) | 1.181 (1.33) | 1.366 (1.53) | 1.006 (1.13) |  |  | 20.112 (22.58) | 20.503 (23.01) |  |  |  |  |  |  |  | 30.707 (34.47) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 26.424 (1.00) | 30.509 (1.15) | 38.874 (1.47) | 29.673 (1.12) |  |  | 532.124 (20.14) | 525.562 (19.89) |  |  | 485.868 (18.39) | 556.767 (21.07) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
