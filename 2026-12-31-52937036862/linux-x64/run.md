5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=16 gfni |
| featherqr-aot-default | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | nativeaot default | vector128 vectorByteCount=16 gfni |
| featherqr-aot-v3 | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 gfni |
| fast_qr-default | fast_qr 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| fast_qr-v3 | fast_qr 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | -C target-cpu=x86-64-v3 |  |
| zxingcpp-default | zxing-cpp 3.2.3 | g++ 13.3.0 | default |  |
| zxingcpp-v3 | zxing-cpp 3.2.3 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zint-v3 | libzint 2.16.0 | g++ 13.3.0 | -march=x86-64-v3 |  |
| zxingcpp-net | ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | .NET 10.0.16 linux-x64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | .NET 10.0.16 linux-x64 | jit |  |
| zxing-net | ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | .NET 10.0.16 linux-x64 | jit |  |
| qrcoder | QRCoder 1.10.0+5b9e5213b89adacf5354a7297b1c32ffb6507676 | .NET 10.0.16 linux-x64 | jit |  |
| qrcodegenerator | Net.Codecrete.QrCodeGenerator 3.2.1+6d9546ee4c8fd514e9aa4a5a65ea7133ab9c19e4 | .NET 10.0.16 linux-x64 | jit |  |
| codeglyphx | CodeGlyphX 3.2.0+fa41cdcb99e64c1ca531359e01bce7c998a53864 | .NET 10.0.16 linux-x64 | jit |  |
| zxing-java | ZXing 3.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| qrcode-v3 | qrcode 0.15.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | -C target-cpu=x86-64-v3 |  |
| gozxing-default | gozxing 0.1.1 | go1.27.5 | default |  |
| gozxing-v3 | gozxing 0.1.1 | go1.27.5 | GOAMD64=v3 |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.5 | default |  |
| go-qrcode-v3 | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.5 | GOAMD64=v3 |  |
| go-qr-default | go-qr 2.7.0 | go1.27.5 | default |  |
| go-qr-v3 | go-qr 2.7.0 | go1.27.5 | GOAMD64=v3 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.101.0 (4fe83d837 2026-12-22) | -C target-cpu=x86-64-v3 |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| quirc-v3 | quirc 1.2 | g++ 13.3.0 | -march=x86-64-v3 |  |
| featherqr-jit-fast | FeatherQR Fast 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 0.977 | 0.964 to 0.990 | 2.7 % | 19511 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.615 | 1.606 to 1.635 | 1.8 % | 12073 |  |
| encode/qr-numeric | featherqr-aot-default | 2.059 | 2.044 to 2.062 | 0.9 % | 9338 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.286 | 1.284 to 1.996 | 55.4 % | 9892 |  |
| encode/qr-numeric | fast_qr-default | 28.192 | 28.054 to 29.510 | 5.2 % | 673 |  |
| encode/qr-numeric | fast_qr-v3 | 27.543 | 26.761 to 30.145 | 12.3 % | 654 |  |
| encode/qr-numeric | zxingcpp-default | 36.737 | 36.659 to 36.890 | 0.6 % | 541 |  |
| encode/qr-numeric | zxingcpp-v3 | 36.772 | 36.632 to 37.668 | 2.8 % | 530 |  |
| encode/qr-numeric | zint-default | 19.119 | 19.065 to 19.125 | 0.3 % | 1041 |  |
| encode/qr-numeric | zint-v3 | 18.814 | 18.786 to 18.865 | 0.4 % | 1058 |  |
| encode/qr-numeric | zxingcpp-net | 35.314 | 35.162 to 35.337 | 0.5 % | 562 |  |
| encode/qr-numeric | zxingcpp-net-own | 35.434 | 35.354 to 35.517 | 0.5 % | 557 |  |
| encode/qr-numeric | zxing-net | 41.610 | 40.310 to 42.432 | 5.1 % | 471 |  |
| encode/qr-numeric | qrcoder | 16.380 | 15.142 to 16.419 | 7.8 % | 1214 |  |
| encode/qr-numeric | qrcodegenerator | 3.344 | 3.332 to 3.380 | 1.4 % | 5757 |  |
| encode/qr-numeric | codeglyphx | 61.167 | 59.960 to 62.817 | 4.7 % | 307 |  |
| encode/qr-numeric | zxing-java | 36.625 | 36.003 to 37.150 | 3.1 % | 2687 |  |
| encode/qr-numeric | libqrencode | 17.831 | 17.796 to 17.855 | 0.3 % | 1116 |  |
| encode/qr-numeric | qrcode-default | 96.364 | 96.308 to 109.312 | 13.5 % | 205 |  |
| encode/qr-numeric | qrcode-v3 | 94.214 | 94.028 to 111.094 | 18.1 % | 184 |  |
| encode/qr-numeric | gozxing-default | 52.595 | 52.424 to 54.480 | 3.9 % | 369 |  |
| encode/qr-numeric | gozxing-v3 | 54.715 | 54.051 to 55.299 | 2.3 % | 360 |  |
| encode/qr-numeric | go-qrcode-default | 76.076 | 75.678 to 77.260 | 2.1 % | 254 |  |
| encode/qr-numeric | go-qrcode-v3 | 77.005 | 74.132 to 77.935 | 4.9 % | 253 |  |
| encode/qr-numeric | go-qr-default | 12.557 | 12.394 to 12.574 | 1.4 % | 1587 |  |
| encode/qr-numeric | go-qr-v3 | 11.856 | 11.833 to 12.065 | 2.0 % | 1649 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.399 | 0.398 to 0.407 | 2.2 % | 47255 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.431 | 0.430 to 0.441 | 2.6 % | 42337 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.493 | 0.493 to 0.505 | 2.5 % | 37002 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.435 | 0.434 to 0.437 | 0.6 % | 43873 |  |
| decode-matrix/qr-numeric | rqrr-default | 32.298 | 32.238 to 32.388 | 0.5 % | 616 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 32.468 | 32.448 to 32.485 | 0.1 % | 615 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 4.432 | 4.420 to 4.437 | 0.4 % | 4479 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 3.645 | 3.638 to 3.655 | 0.5 % | 5448 |  |
| decode-matrix/qr-numeric | zxing-net | 2.395 | 2.376 to 2.405 | 1.2 % | 8056 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.153 | 3.142 to 3.155 | 0.4 % | 6182 |  |
| decode-matrix/qr-numeric | zxing-java | 1.625 | 1.600 to 1.872 | 16.7 % | 52245 |  |
| decode-matrix/qr-numeric | quirc-default | 2.168 | 2.161 to 2.173 | 0.6 % | 9097 |  |
| decode-matrix/qr-numeric | quirc-v3 | 2.201 | 2.200 to 2.228 | 1.3 % | 8853 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.646 | 3.628 to 3.684 | 1.5 % | 5359 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 3.789 | 3.758 to 3.853 | 2.5 % | 5097 |  |
| decode-image/qr-numeric | featherqr-jit | 15.199 | 15.176 to 15.416 | 1.6 % | 1283 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 17.035 | 16.990 to 17.296 | 1.8 % | 1116 |  |
| decode-image/qr-numeric | featherqr-aot-default | 18.563 | 18.563 to 18.714 | 0.8 % | 1059 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 15.469 | 15.449 to 15.496 | 0.3 % | 1283 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 15.163 | 15.154 to 15.479 | 2.1 % | 1271 |  |
| decode-image/qr-numeric | rqrr-default | 3418.337 | 3417.881 to 3436.370 | 0.5 % | 5 |  |
| decode-image/qr-numeric | rqrr-v3 | 2346.304 | 2345.086 to 2359.105 | 0.6 % | 8 |  |
| decode-image/qr-numeric | zxingcpp-default | 79.974 | 79.794 to 80.081 | 0.4 % | 249 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 83.749 | 83.620 to 83.984 | 0.4 % | 238 |  |
| decode-image/qr-numeric | zxingcpp-net | 75.064 | 74.612 to 75.581 | 1.3 % | 260 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.901 | 81.643 to 82.481 | 1.0 % | 241 |  |
| decode-image/qr-numeric | zxing-net | 177.018 | 169.111 to 183.259 | 8.0 % | 107 |  |
| decode-image/qr-numeric | codeglyphx | 340.363 | 339.551 to 341.551 | 0.6 % | 58 |  |
| decode-image/qr-numeric | boofcv | 395.539 | 394.417 to 398.883 | 1.1 % | 243 |  |
| decode-image/qr-numeric | zxing-java | 87.033 | 85.527 to 90.968 | 6.3 % | 1114 |  |
| decode-image/qr-numeric | quirc-default | 534.102 | 532.628 to 536.199 | 0.7 % | 37 |  |
| decode-image/qr-numeric | quirc-v3 | 442.146 | 442.037 to 444.826 | 0.6 % | 44 |  |
| decode-image/qr-numeric | zbar | 639.718 | 637.964 to 660.025 | 3.4 % | 30 |  |
| decode-image/qr-numeric | gozxing-default | 141.193 | 140.138 to 144.495 | 3.1 % | 139 |  |
| decode-image/qr-numeric | gozxing-v3 | 139.223 | 138.486 to 142.417 | 2.8 % | 140 |  |
| decode-image/qr-numeric | go-qr-default | 57.168 | 57.108 to 57.311 | 0.4 % | 346 |  |
| decode-image/qr-numeric | go-qr-v3 | 52.566 | 52.352 to 52.663 | 0.6 % | 378 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.281 | 1.263 to 1.301 | 3.0 % | 15017 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.156 | 2.153 to 2.198 | 2.1 % | 9034 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.747 | 2.741 to 2.752 | 0.4 % | 7196 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 1.645 | 1.626 to 2.319 | 42.1 % | 8556 |  |
| encode/qr-alphanumeric | fast_qr-default | 36.500 | 36.132 to 37.659 | 4.2 % | 525 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 36.460 | 34.959 to 37.950 | 8.2 % | 525 |  |
| encode/qr-alphanumeric | zxingcpp-default | 52.826 | 52.681 to 53.490 | 1.5 % | 373 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 52.456 | 52.242 to 53.474 | 2.3 % | 372 |  |
| encode/qr-alphanumeric | zint-default | 27.425 | 27.406 to 27.509 | 0.4 % | 726 |  |
| encode/qr-alphanumeric | zint-v3 | 26.951 | 26.780 to 27.018 | 0.9 % | 739 |  |
| encode/qr-alphanumeric | zxingcpp-net | 50.056 | 49.857 to 50.371 | 1.0 % | 394 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 50.339 | 50.232 to 50.813 | 1.2 % | 391 |  |
| encode/qr-alphanumeric | zxing-net | 63.363 | 61.763 to 64.493 | 4.3 % | 307 |  |
| encode/qr-alphanumeric | qrcoder | 22.411 | 22.220 to 22.903 | 3.0 % | 870 |  |
| encode/qr-alphanumeric | qrcodegenerator | 4.053 | 4.041 to 4.143 | 2.5 % | 4790 |  |
| encode/qr-alphanumeric | codeglyphx | 75.091 | 73.986 to 78.680 | 6.3 % | 248 |  |
| encode/qr-alphanumeric | zxing-java | 47.621 | 47.601 to 52.625 | 10.5 % | 1877 |  |
| encode/qr-alphanumeric | libqrencode | 25.808 | 25.767 to 25.917 | 0.6 % | 768 |  |
| encode/qr-alphanumeric | qrcode-default | 141.966 | 141.700 to 171.320 | 20.9 % | 115 |  |
| encode/qr-alphanumeric | qrcode-v3 | 142.540 | 138.771 to 167.491 | 20.1 % | 119 |  |
| encode/qr-alphanumeric | gozxing-default | 83.292 | 82.887 to 87.934 | 6.1 % | 230 |  |
| encode/qr-alphanumeric | gozxing-v3 | 84.216 | 83.780 to 87.586 | 4.5 % | 223 |  |
| encode/qr-alphanumeric | go-qrcode-default | 124.040 | 123.528 to 129.041 | 4.4 % | 155 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 120.971 | 120.303 to 124.734 | 3.7 % | 159 |  |
| encode/qr-alphanumeric | go-qr-default | 15.024 | 14.990 to 15.187 | 1.3 % | 1294 |  |
| encode/qr-alphanumeric | go-qr-v3 | 14.628 | 14.421 to 14.743 | 2.2 % | 1344 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.505 | 0.496 to 0.511 | 3.1 % | 36920 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.544 | 0.533 to 0.554 | 4.0 % | 33296 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.628 | 0.626 to 0.633 | 1.1 % | 30029 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.553 | 0.550 to 0.568 | 3.3 % | 33990 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 67.597 | 67.467 to 67.661 | 0.3 % | 295 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 67.863 | 67.780 to 67.938 | 0.2 % | 294 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.948 | 5.877 to 6.076 | 3.3 % | 3330 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 5.136 | 5.134 to 5.151 | 0.3 % | 3825 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.324 | 4.268 to 4.468 | 4.6 % | 4451 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 4.713 | 4.695 to 5.231 | 11.4 % | 3755 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 2.856 | 2.835 to 2.864 | 1.0 % | 34445 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 4.040 | 4.039 to 4.141 | 2.5 % | 4787 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 3.826 | 3.795 to 3.877 | 2.1 % | 5121 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.038 | 6.029 to 6.160 | 2.2 % | 3204 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 6.228 | 6.216 to 6.280 | 1.0 % | 3149 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 18.872 | 18.841 to 19.025 | 1.0 % | 1048 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 21.695 | 21.598 to 22.287 | 3.2 % | 895 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 23.658 | 23.580 to 23.773 | 0.8 % | 839 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 19.311 | 19.274 to 19.351 | 0.4 % | 1031 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 19.157 | 18.860 to 19.404 | 2.8 % | 1030 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4208.897 | 4206.151 to 4227.431 | 0.5 % | 4 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 2922.559 | 2918.573 to 2940.913 | 0.8 % | 6 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 64.203 | 64.162 to 64.648 | 0.8 % | 309 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 70.841 | 70.540 to 71.500 | 1.4 % | 279 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 58.106 | 58.052 to 58.543 | 0.8 % | 339 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.319 | 67.118 to 68.103 | 1.5 % | 288 |  |
| decode-image/qr-alphanumeric | zxing-net | 224.342 | 218.870 to 239.269 | 9.1 % | 83 |  |
| decode-image/qr-alphanumeric | codeglyphx | 443.937 | 442.441 to 457.324 | 3.4 % | 43 |  |
| decode-image/qr-alphanumeric | boofcv | 477.250 | 475.037 to 478.386 | 0.7 % | 203 |  |
| decode-image/qr-alphanumeric | zxing-java | 112.574 | 112.026 to 112.786 | 0.7 % | 857 |  |
| decode-image/qr-alphanumeric | quirc-default | 659.502 | 659.078 to 666.573 | 1.1 % | 29 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 551.897 | 551.673 to 559.058 | 1.3 % | 35 |  |
| decode-image/qr-alphanumeric | zbar | 835.156 | 834.346 to 868.090 | 4.0 % | 23 |  |
| decode-image/qr-alphanumeric | gozxing-default | 190.610 | 188.601 to 194.390 | 3.0 % | 103 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 187.556 | 185.398 to 189.914 | 2.4 % | 105 |  |
| decode-image/qr-alphanumeric | go-qr-default | 70.904 | 70.728 to 71.176 | 0.6 % | 279 |  |
| decode-image/qr-alphanumeric | go-qr-v3 | 65.835 | 65.729 to 66.034 | 0.5 % | 302 |  |
| encode/qr-url | featherqr-jit | 1.571 | 1.547 to 1.586 | 2.5 % | 12260 |  |
| encode/qr-url | featherqr-jit-noavx | 2.644 | 2.643 to 2.651 | 0.3 % | 7492 |  |
| encode/qr-url | featherqr-aot-default | 3.303 | 3.300 to 3.320 | 0.6 % | 5964 |  |
| encode/qr-url | featherqr-aot-v3 | 1.977 | 1.961 to 2.830 | 43.9 % | 6993 |  |
| encode/qr-url | fast_qr-default | 45.639 | 45.021 to 46.158 | 2.5 % | 433 |  |
| encode/qr-url | fast_qr-v3 | 43.620 | 43.512 to 45.053 | 3.5 % | 442 |  |
| encode/qr-url | zxingcpp-default | 72.272 | 71.670 to 74.067 | 3.3 % | 268 |  |
| encode/qr-url | zxingcpp-v3 | 72.059 | 71.869 to 73.664 | 2.5 % | 271 |  |
| encode/qr-url | zint-default | 38.392 | 38.141 to 38.453 | 0.8 % | 518 |  |
| encode/qr-url | zint-v3 | 37.471 | 37.278 to 37.677 | 1.1 % | 528 |  |
| encode/qr-url | zxingcpp-net | 68.488 | 68.330 to 69.327 | 1.5 % | 288 |  |
| encode/qr-url | zxingcpp-net-own | 68.795 | 68.707 to 70.450 | 2.5 % | 282 |  |
| encode/qr-url | zxing-net | 96.214 | 92.366 to 99.688 | 7.6 % | 200 |  |
| encode/qr-url | qrcoder | 31.152 | 30.182 to 31.544 | 4.4 % | 627 |  |
| encode/qr-url | qrcodegenerator | 4.277 | 4.255 to 4.359 | 2.4 % | 4551 |  |
| encode/qr-url | codeglyphx | 97.821 | 91.173 to 105.654 | 14.8 % | 195 |  |
| encode/qr-url | zxing-java | 67.338 | 66.918 to 71.067 | 6.2 % | 1399 |  |
| encode/qr-url | libqrencode | 35.391 | 35.355 to 35.445 | 0.3 % | 563 |  |
| encode/qr-url | qrcode-default | 195.375 | 195.283 to 253.845 | 30.0 % | 78 |  |
| encode/qr-url | qrcode-v3 | 191.005 | 190.953 to 192.169 | 0.6 % | 103 |  |
| encode/qr-url | gozxing-default | 130.761 | 126.780 to 132.622 | 4.5 % | 149 |  |
| encode/qr-url | gozxing-v3 | 132.187 | 126.416 to 133.561 | 5.4 % | 150 |  |
| encode/qr-url | go-qrcode-default | 224.654 | 223.966 to 233.261 | 4.1 % | 83 |  |
| encode/qr-url | go-qrcode-v3 | 211.832 | 202.781 to 213.610 | 5.1 % | 94 |  |
| encode/qr-url | go-qr-default | 18.498 | 18.198 to 18.723 | 2.8 % | 1064 |  |
| encode/qr-url | go-qr-v3 | 17.915 | 17.562 to 18.097 | 3.0 % | 1093 |  |
| decode-matrix/qr-url | featherqr-jit | 0.605 | 0.590 to 0.617 | 4.3 % | 31088 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.660 | 0.658 to 0.676 | 2.7 % | 29188 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.755 | 0.753 to 0.762 | 1.2 % | 25351 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.662 | 0.659 to 0.691 | 4.8 % | 28101 |  |
| decode-matrix/qr-url | rqrr-default | 150.780 | 150.702 to 151.049 | 0.2 % | 131 |  |
| decode-matrix/qr-url | rqrr-v3 | 151.074 | 150.975 to 151.364 | 0.3 % | 131 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.720 | 7.710 to 7.738 | 0.4 % | 2569 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 7.014 | 6.991 to 7.016 | 0.3 % | 2814 |  |
| decode-matrix/qr-url | zxing-net | 8.873 | 8.745 to 9.099 | 4.0 % | 2233 |  |
| decode-matrix/qr-url | codeglyphx | 8.725 | 8.680 to 8.747 | 0.8 % | 2272 |  |
| decode-matrix/qr-url | zxing-java | 5.401 | 5.331 to 5.937 | 11.2 % | 16762 |  |
| decode-matrix/qr-url | quirc-default | 6.198 | 6.172 to 6.202 | 0.5 % | 3196 |  |
| decode-matrix/qr-url | quirc-v3 | 6.031 | 6.004 to 6.060 | 0.9 % | 3283 |  |
| decode-matrix/qr-url | gozxing-default | 11.304 | 11.235 to 11.343 | 1.0 % | 1759 |  |
| decode-matrix/qr-url | gozxing-v3 | 11.463 | 11.349 to 11.498 | 1.3 % | 1732 |  |
| decode-image/qr-url | featherqr-jit | 22.394 | 22.277 to 23.189 | 4.1 % | 882 |  |
| decode-image/qr-url | featherqr-jit-noavx | 25.727 | 25.471 to 25.930 | 1.8 % | 760 |  |
| decode-image/qr-url | featherqr-aot-default | 28.089 | 27.997 to 28.198 | 0.7 % | 708 |  |
| decode-image/qr-url | featherqr-aot-v3 | 22.752 | 22.641 to 22.773 | 0.6 % | 872 |  |
| decode-image/qr-url | featherqr-jit-fast | 22.374 | 22.213 to 22.447 | 1.0 % | 886 |  |
| decode-image/qr-url | rqrr-default | 4630.957 | 4609.038 to 4656.032 | 1.0 % | 4 |  |
| decode-image/qr-url | rqrr-v3 | 3294.276 | 3290.407 to 3321.282 | 0.9 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 77.590 | 77.416 to 77.870 | 0.6 % | 253 |  |
| decode-image/qr-url | zxingcpp-v3 | 85.680 | 85.560 to 86.416 | 1.0 % | 231 |  |
| decode-image/qr-url | zxingcpp-net | 68.439 | 68.150 to 68.733 | 0.9 % | 289 |  |
| decode-image/qr-url | zxingcpp-net-own | 81.934 | 81.603 to 82.515 | 1.1 % | 242 |  |
| decode-image/qr-url | zxing-net | 294.693 | 289.242 to 306.726 | 5.9 % | 65 |  |
| decode-image/qr-url | codeglyphx | 567.954 | 564.312 to 582.486 | 3.2 % | 34 |  |
| decode-image/qr-url | boofcv | 535.677 | 531.068 to 543.216 | 2.3 % | 180 |  |
| decode-image/qr-url | zxing-java | 141.965 | 141.328 to 143.619 | 1.6 % | 677 |  |
| decode-image/qr-url | quirc-default | 727.799 | 725.894 to 738.770 | 1.8 % | 26 |  |
| decode-image/qr-url | quirc-v3 | 618.931 | 617.774 to 630.217 | 2.0 % | 31 |  |
| decode-image/qr-url | zbar | 1090.158 | 1049.787 to 1197.076 | 13.5 % | 16 |  |
| decode-image/qr-url | gozxing-default | 245.624 | 242.408 to 249.361 | 2.8 % | 79 |  |
| decode-image/qr-url | gozxing-v3 | 240.655 | 237.776 to 244.685 | 2.9 % | 82 |  |
| decode-image/qr-url | go-qr-default | 88.151 | 87.892 to 88.630 | 0.8 % | 223 |  |
| decode-image/qr-url | go-qr-v3 | 82.249 | 82.061 to 83.235 | 1.4 % | 241 |  |
| encode/qr-unicode | featherqr-jit | 1.665 | 1.641 to 1.723 | 4.9 % | 11457 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.107 | 3.080 to 3.215 | 4.3 % | 6172 |  |
| encode/qr-unicode | featherqr-aot-default | 3.816 | 3.791 to 3.819 | 0.7 % | 5140 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.120 | 2.086 to 2.166 | 3.8 % | 8987 |  |
| encode/qr-unicode | fast_qr-default | 56.360 | 56.259 to 56.654 | 0.7 % | 353 |  |
| encode/qr-unicode | fast_qr-v3 | 54.626 | 54.309 to 55.799 | 2.7 % | 357 |  |
| encode/qr-unicode | zxingcpp-default | 97.591 | 97.563 to 97.882 | 0.3 % | 202 |  |
| encode/qr-unicode | zxingcpp-v3 | 96.997 | 96.889 to 101.128 | 4.4 % | 197 |  |
| encode/qr-unicode | zint-default | 51.880 | 51.798 to 53.093 | 2.5 % | 373 |  |
| encode/qr-unicode | zint-v3 | 50.551 | 50.472 to 50.910 | 0.9 % | 390 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 128.193 | 124.583 to 141.144 | 12.9 % | 138 |  |
| encode/qr-unicode | qrcoder | 39.554 | 39.060 to 40.676 | 4.1 % | 486 |  |
| encode/qr-unicode | qrcodegenerator | 5.359 | 5.304 to 5.407 | 1.9 % | 3681 |  |
| encode/qr-unicode | codeglyphx | 132.655 | 122.700 to 150.722 | 21.1 % | 130 |  |
| encode/qr-unicode | zxing-java | 96.325 | 93.785 to 112.107 | 19.0 % | 865 |  |
| encode/qr-unicode | libqrencode | 46.897 | 46.770 to 47.054 | 0.6 % | 424 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 221.659 | 216.885 to 231.126 | 6.4 % | 85 |  |
| encode/qr-unicode | gozxing-v3 | 223.116 | 217.005 to 229.860 | 5.8 % | 87 |  |
| encode/qr-unicode | go-qrcode-default | 425.173 | 413.574 to 435.534 | 5.2 % | 45 |  |
| encode/qr-unicode | go-qrcode-v3 | 373.136 | 368.892 to 380.910 | 3.2 % | 52 |  |
| encode/qr-unicode | go-qr-default | 22.187 | 21.961 to 22.552 | 2.7 % | 884 |  |
| encode/qr-unicode | go-qr-v3 | 22.063 | 21.582 to 22.223 | 2.9 % | 901 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.777 | 0.766 to 0.790 | 3.1 % | 23585 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.930 | 0.917 to 0.940 | 2.5 % | 20181 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.017 | 1.008 to 1.019 | 1.2 % | 19201 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 0.856 | 0.855 to 0.857 | 0.2 % | 22883 |  |
| decode-matrix/qr-unicode | rqrr-default | 279.709 | 279.453 to 280.113 | 0.2 % | 71 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 280.066 | 279.703 to 280.714 | 0.4 % | 71 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 10.294 | 10.287 to 10.300 | 0.1 % | 1930 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 9.642 | 9.634 to 9.646 | 0.1 % | 2062 |  |
| decode-matrix/qr-unicode | zxing-net | 14.867 | 14.688 to 15.064 | 2.5 % | 1333 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.573 | 12.500 to 12.578 | 0.6 % | 1572 |  |
| decode-matrix/qr-unicode | zxing-java | 9.051 | 8.767 to 9.078 | 3.4 % | 10980 |  |
| decode-matrix/qr-unicode | quirc-default | 9.348 | 9.313 to 9.391 | 0.8 % | 2120 |  |
| decode-matrix/qr-unicode | quirc-v3 | 8.861 | 8.856 to 9.501 | 7.3 % | 2100 |  |
| decode-matrix/qr-unicode | gozxing-default | 19.346 | 19.259 to 19.408 | 0.8 % | 1052 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 18.150 | 18.107 to 18.339 | 1.3 % | 1085 |  |
| decode-image/qr-unicode | featherqr-jit | 24.181 | 24.022 to 24.372 | 1.4 % | 818 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 28.861 | 28.496 to 28.947 | 1.6 % | 686 |  |
| decode-image/qr-unicode | featherqr-aot-default | 31.486 | 31.409 to 31.678 | 0.9 % | 629 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 24.840 | 24.798 to 25.290 | 2.0 % | 790 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 24.158 | 24.087 to 24.506 | 1.7 % | 810 |  |
| decode-image/qr-unicode | rqrr-default | 5077.467 | 5073.987 to 5097.559 | 0.5 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 3699.832 | 3690.408 to 3728.328 | 1.0 % | 5 |  |
| decode-image/qr-unicode | zxingcpp-default | 94.325 | 94.166 to 95.344 | 1.2 % | 207 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 105.008 | 104.676 to 106.253 | 1.5 % | 188 |  |
| decode-image/qr-unicode | zxingcpp-net | 83.104 | 82.268 to 83.863 | 1.9 % | 237 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 99.977 | 99.375 to 100.733 | 1.4 % | 197 |  |
| decode-image/qr-unicode | zxing-net | 385.807 | 356.306 to 397.884 | 10.8 % | 50 |  |
| decode-image/qr-unicode | codeglyphx | 699.202 | 697.516 to 725.801 | 4.0 % | 27 |  |
| decode-image/qr-unicode | boofcv | 651.552 | 646.891 to 659.403 | 1.9 % | 148 |  |
| decode-image/qr-unicode | zxing-java | 174.623 | 173.869 to 176.115 | 1.3 % | 551 |  |
| decode-image/qr-unicode | quirc-default | 778.692 | 778.028 to 793.100 | 1.9 % | 25 |  |
| decode-image/qr-unicode | quirc-v3 | 667.820 | 666.952 to 683.467 | 2.5 % | 28 |  |
| decode-image/qr-unicode | zbar | 1328.497 | 1316.648 to 1378.213 | 4.6 % | 14 |  |
| decode-image/qr-unicode | gozxing-default | 308.598 | 300.799 to 313.020 | 4.0 % | 63 |  |
| decode-image/qr-unicode | gozxing-v3 | 301.397 | 295.852 to 302.489 | 2.2 % | 66 |  |
| decode-image/qr-unicode | go-qr-default | 105.607 | 105.115 to 105.673 | 0.5 % | 188 |  |
| decode-image/qr-unicode | go-qr-v3 | 98.745 | 98.530 to 99.399 | 0.9 % | 200 |  |
| encode/qr-wifi | featherqr-jit | 1.487 | 1.476 to 1.518 | 2.8 % | 12904 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.563 | 2.541 to 2.567 | 1.0 % | 7677 |  |
| encode/qr-wifi | featherqr-aot-default | 3.196 | 3.188 to 3.199 | 0.4 % | 6138 |  |
| encode/qr-wifi | featherqr-aot-v3 | 1.883 | 1.864 to 1.912 | 2.5 % | 10328 |  |
| encode/qr-wifi | fast_qr-default | 45.653 | 44.938 to 47.014 | 4.5 % | 423 |  |
| encode/qr-wifi | fast_qr-v3 | 43.593 | 43.573 to 43.629 | 0.1 % | 457 |  |
| encode/qr-wifi | zxingcpp-default | 72.394 | 72.021 to 74.126 | 2.9 % | 269 |  |
| encode/qr-wifi | zxingcpp-v3 | 71.905 | 71.622 to 73.273 | 2.3 % | 273 |  |
| encode/qr-wifi | zint-default | 37.927 | 37.704 to 38.185 | 1.3 % | 523 |  |
| encode/qr-wifi | zint-v3 | 36.966 | 36.882 to 37.076 | 0.5 % | 536 |  |
| encode/qr-wifi | zxingcpp-net | 68.830 | 68.134 to 68.982 | 1.2 % | 285 |  |
| encode/qr-wifi | zxingcpp-net-own | 68.610 | 67.885 to 70.990 | 4.5 % | 281 |  |
| encode/qr-wifi | zxing-net | 90.796 | 89.812 to 98.196 | 9.2 % | 199 |  |
| encode/qr-wifi | qrcoder | 30.146 | 29.069 to 30.506 | 4.8 % | 653 |  |
| encode/qr-wifi | qrcodegenerator | 4.359 | 4.333 to 4.397 | 1.5 % | 4486 |  |
| encode/qr-wifi | codeglyphx | 92.786 | 91.786 to 101.458 | 10.4 % | 203 |  |
| encode/qr-wifi | zxing-java | 69.306 | 69.038 to 78.964 | 14.3 % | 1271 |  |
| encode/qr-wifi | libqrencode | 35.515 | 35.233 to 35.736 | 1.4 % | 558 |  |
| encode/qr-wifi | qrcode-default | 195.741 | 195.214 to 196.506 | 0.7 % | 101 |  |
| encode/qr-wifi | qrcode-v3 | 191.317 | 190.983 to 259.419 | 35.8 % | 76 |  |
| encode/qr-wifi | gozxing-default | 129.680 | 126.336 to 133.433 | 5.5 % | 147 |  |
| encode/qr-wifi | gozxing-v3 | 131.223 | 126.162 to 133.531 | 5.6 % | 150 |  |
| encode/qr-wifi | go-qrcode-default | 226.201 | 224.044 to 228.998 | 2.2 % | 85 |  |
| encode/qr-wifi | go-qrcode-v3 | 208.326 | 204.390 to 211.276 | 3.3 % | 92 |  |
| encode/qr-wifi | go-qr-default | 18.132 | 17.941 to 18.425 | 2.7 % | 1084 |  |
| encode/qr-wifi | go-qr-v3 | 17.623 | 17.412 to 17.717 | 1.7 % | 1121 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.635 | 0.630 to 0.648 | 2.9 % | 29829 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.689 | 0.684 to 0.702 | 2.7 % | 28020 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.768 | 0.767 to 0.771 | 0.5 % | 25370 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.673 | 0.672 to 0.675 | 0.4 % | 28453 |  |
| decode-matrix/qr-wifi | rqrr-default | 150.060 | 149.948 to 150.397 | 0.3 % | 132 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 150.402 | 150.283 to 150.716 | 0.3 % | 132 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 7.693 | 7.684 to 7.699 | 0.2 % | 2580 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 6.994 | 6.967 to 7.196 | 3.3 % | 2767 |  |
| decode-matrix/qr-wifi | zxing-net | 9.013 | 8.617 to 9.235 | 6.9 % | 2183 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.795 | 7.754 to 7.833 | 1.0 % | 2546 |  |
| decode-matrix/qr-wifi | zxing-java | 5.433 | 5.423 to 5.927 | 9.3 % | 16729 |  |
| decode-matrix/qr-wifi | quirc-default | 6.355 | 6.346 to 6.509 | 2.6 % | 3111 |  |
| decode-matrix/qr-wifi | quirc-v3 | 5.974 | 5.969 to 6.117 | 2.5 % | 3251 |  |
| decode-matrix/qr-wifi | gozxing-default | 11.840 | 11.748 to 11.904 | 1.3 % | 1553 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 11.447 | 11.345 to 11.481 | 1.2 % | 1734 |  |
| decode-image/qr-wifi | featherqr-jit | 20.900 | 20.810 to 20.955 | 0.7 % | 952 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 24.637 | 24.167 to 24.762 | 2.4 % | 808 |  |
| decode-image/qr-wifi | featherqr-aot-default | 26.603 | 26.567 to 27.161 | 2.2 % | 732 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 21.351 | 21.307 to 21.558 | 1.2 % | 929 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 20.827 | 20.737 to 21.152 | 2.0 % | 938 |  |
| decode-image/qr-wifi | rqrr-default | 4608.139 | 4605.234 to 4637.743 | 0.7 % | 4 |  |
| decode-image/qr-wifi | rqrr-v3 | 3274.354 | 3270.231 to 3295.241 | 0.8 % | 6 |  |
| decode-image/qr-wifi | zxingcpp-default | 79.281 | 79.203 to 79.626 | 0.5 % | 250 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 88.149 | 87.369 to 88.687 | 1.5 % | 224 |  |
| decode-image/qr-wifi | zxingcpp-net | 70.479 | 69.732 to 70.967 | 1.8 % | 280 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 83.979 | 83.650 to 84.676 | 1.2 % | 235 |  |
| decode-image/qr-wifi | zxing-net | 300.505 | 287.124 to 312.811 | 8.5 % | 64 |  |
| decode-image/qr-wifi | codeglyphx | 562.355 | 559.420 to 562.786 | 0.6 % | 35 |  |
| decode-image/qr-wifi | boofcv | 546.632 | 540.768 to 555.018 | 2.6 % | 175 |  |
| decode-image/qr-wifi | zxing-java | 140.545 | 139.972 to 153.715 | 9.8 % | 679 |  |
| decode-image/qr-wifi | quirc-default | 716.475 | 716.222 to 727.187 | 1.5 % | 27 |  |
| decode-image/qr-wifi | quirc-v3 | 616.016 | 605.822 to 617.065 | 1.8 % | 32 |  |
| decode-image/qr-wifi | zbar | 1110.762 | 1072.695 to 1118.423 | 4.1 % | 17 |  |
| decode-image/qr-wifi | gozxing-default | 241.676 | 238.888 to 244.118 | 2.2 % | 81 |  |
| decode-image/qr-wifi | gozxing-v3 | 237.645 | 234.132 to 238.894 | 2.0 % | 83 |  |
| decode-image/qr-wifi | go-qr-default | 87.996 | 87.811 to 88.469 | 0.7 % | 225 |  |
| decode-image/qr-wifi | go-qr-v3 | 82.079 | 81.878 to 82.333 | 0.6 % | 241 |  |
| encode/microqr-numeric | featherqr-jit | 0.194 | 0.193 to 0.204 | 5.8 % | 85457 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.227 | 0.225 to 0.242 | 7.7 % | 74209 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.278 | 0.274 to 0.279 | 1.6 % | 66416 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.269 | 0.249 to 0.277 | 10.2 % | 69257 |  |
| encode/microqr-numeric | zxingcpp-default | 5.271 | 5.254 to 5.290 | 0.7 % | 3755 |  |
| encode/microqr-numeric | zxingcpp-v3 | 5.341 | 5.293 to 5.372 | 1.5 % | 3687 |  |
| encode/microqr-numeric | zint-default | 1.846 | 1.837 to 1.868 | 1.7 % | 10556 |  |
| encode/microqr-numeric | zint-v3 | 1.839 | 1.834 to 1.841 | 0.4 % | 10651 |  |
| encode/microqr-numeric | zxingcpp-net | 6.041 | 5.988 to 6.069 | 1.3 % | 3249 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.540 | 5.499 to 5.591 | 1.7 % | 3540 |  |
| encode/microqr-numeric | qrcoder | 1.843 | 1.813 to 1.858 | 2.4 % | 10557 |  |
| encode/microqr-numeric | codeglyphx | 3.394 | 3.349 to 3.676 | 9.6 % | 5854 |  |
| encode/microqr-numeric | libqrencode | 1.158 | 1.151 to 1.163 | 1.0 % | 16765 |  |
| encode/microqr-numeric | qrcode-default | 3.027 | 3.014 to 3.046 | 1.0 % | 6506 |  |
| encode/microqr-numeric | qrcode-v3 | 2.840 | 2.803 to 2.868 | 2.3 % | 6911 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.264 | 0.264 to 0.283 | 7.1 % | 71099 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.283 | 0.282 to 0.283 | 0.3 % | 68047 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.294 | 0.292 to 0.295 | 1.0 % | 63655 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.281 | 0.280 to 0.282 | 0.7 % | 67324 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.978 | 1.946 to 2.220 | 13.8 % | 8927 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 1.877 | 1.874 to 1.889 | 0.8 % | 10507 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.574 | 1.528 to 1.626 | 6.2 % | 12204 |  |
| decode-image/microqr-numeric | featherqr-jit | 5.936 | 5.890 to 5.963 | 1.2 % | 3322 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.585 | 6.561 to 6.610 | 0.7 % | 2995 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.535 | 7.516 to 7.566 | 0.7 % | 2612 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 6.232 | 6.230 to 6.307 | 1.2 % | 3143 |  |
| decode-image/microqr-numeric | zxingcpp-default | 89.306 | 89.189 to 95.438 | 7.0 % | 209 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 97.330 | 90.237 to 98.012 | 8.0 % | 204 |  |
| decode-image/microqr-numeric | zxingcpp-net | 87.968 | 87.898 to 95.107 | 8.2 % | 208 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 90.919 | 90.804 to 97.602 | 7.5 % | 203 |  |
| decode-image/microqr-numeric | codeglyphx | 118.104 | 117.835 to 120.470 | 2.2 % | 164 |  |
| decode-image/microqr-numeric | boofcv | 180.450 | 177.340 to 182.415 | 2.8 % | 545 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.237 | 0.235 to 0.244 | 3.9 % | 75306 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.286 | 0.282 to 0.290 | 2.5 % | 64283 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.335 | 0.334 to 0.340 | 1.8 % | 55920 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.303 | 0.297 to 0.313 | 5.2 % | 60246 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.226 | 6.209 to 6.280 | 1.1 % | 3176 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 6.234 | 6.227 to 6.320 | 1.5 % | 3126 |  |
| encode/microqr-alphanumeric | zint-default | 2.218 | 2.214 to 2.231 | 0.7 % | 8810 |  |
| encode/microqr-alphanumeric | zint-v3 | 2.237 | 2.229 to 2.249 | 0.9 % | 8768 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.925 | 6.881 to 6.987 | 1.5 % | 2855 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.498 | 6.453 to 6.535 | 1.3 % | 3027 |  |
| encode/microqr-alphanumeric | qrcoder | 2.471 | 2.422 to 2.511 | 3.6 % | 7907 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.512 | 4.475 to 4.603 | 2.8 % | 4374 |  |
| encode/microqr-alphanumeric | libqrencode | 1.644 | 1.642 to 1.662 | 1.3 % | 11833 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.352 | 0.352 to 0.353 | 0.5 % | 54297 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.404 | 0.393 to 0.414 | 5.2 % | 50047 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.388 | 0.387 to 0.393 | 1.4 % | 48065 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.375 | 0.372 to 0.382 | 2.5 % | 50147 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 3.049 | 3.013 to 3.229 | 7.1 % | 6136 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 2.892 | 2.858 to 2.915 | 2.0 % | 6757 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.046 | 2.017 to 2.067 | 2.4 % | 9536 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 7.690 | 7.563 to 8.036 | 6.2 % | 2499 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.347 | 8.300 to 8.380 | 1.0 % | 2379 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.507 | 9.481 to 9.560 | 0.8 % | 2082 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 8.237 | 8.226 to 8.279 | 0.6 % | 2369 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 96.832 | 96.753 to 103.839 | 7.3 % | 190 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 98.343 | 98.284 to 98.637 | 0.4 % | 200 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 94.248 | 93.999 to 101.875 | 8.4 % | 195 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 98.081 | 97.861 to 104.683 | 7.0 % | 190 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 156.070 | 155.273 to 161.177 | 3.8 % | 122 |  |
| decode-image/microqr-alphanumeric | boofcv | 220.716 | 219.259 to 224.128 | 2.2 % | 444 |  |
| encode/microqr-byte | featherqr-jit | 0.246 | 0.241 to 0.255 | 5.8 % | 73573 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.339 | 0.335 to 0.358 | 6.7 % | 54081 |  |
| encode/microqr-byte | featherqr-aot-default | 0.387 | 0.383 to 0.392 | 2.3 % | 47883 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.302 | 0.298 to 0.308 | 3.3 % | 62591 |  |
| encode/microqr-byte | zxingcpp-default | 6.592 | 6.584 to 6.655 | 1.1 % | 2938 |  |
| encode/microqr-byte | zxingcpp-v3 | 6.677 | 6.656 to 6.698 | 0.6 % | 2944 |  |
| encode/microqr-byte | zint-default | 2.419 | 2.411 to 2.428 | 0.7 % | 8121 |  |
| encode/microqr-byte | zint-v3 | 2.425 | 2.415 to 2.447 | 1.3 % | 8067 |  |
| encode/microqr-byte | zxingcpp-net | 7.374 | 7.362 to 7.468 | 1.4 % | 2649 |  |
| encode/microqr-byte | zxingcpp-net-own | 6.872 | 6.835 to 6.922 | 1.3 % | 2871 |  |
| encode/microqr-byte | qrcoder | 3.258 | 3.218 to 3.320 | 3.1 % | 6067 |  |
| encode/microqr-byte | codeglyphx | 5.968 | 5.662 to 6.282 | 10.4 % | 3141 |  |
| encode/microqr-byte | libqrencode | 2.182 | 2.177 to 2.194 | 0.8 % | 8922 |  |
| encode/microqr-byte | qrcode-default | 5.031 | 5.011 to 5.040 | 0.6 % | 3939 |  |
| encode/microqr-byte | qrcode-v3 | 4.780 | 4.747 to 4.834 | 1.8 % | 4113 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.443 | 0.442 to 0.443 | 0.2 % | 43354 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.478 | 0.477 to 0.484 | 1.5 % | 40630 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.490 | 0.489 to 0.490 | 0.2 % | 38890 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.481 | 0.480 to 0.482 | 0.4 % | 39366 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 2.963 | 2.960 to 2.979 | 0.6 % | 6510 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 2.842 | 2.837 to 2.852 | 0.6 % | 6955 |  |
| decode-matrix/microqr-byte | codeglyphx | 2.874 | 2.843 to 2.879 | 1.2 % | 6871 |  |
| decode-image/microqr-byte | featherqr-jit | 7.167 | 7.117 to 7.294 | 2.5 % | 2732 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.133 | 8.091 to 8.181 | 1.1 % | 2422 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.308 | 9.262 to 9.522 | 2.8 % | 2129 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 7.511 | 7.482 to 7.592 | 1.5 % | 2637 |  |
| decode-image/microqr-byte | zxingcpp-default | 97.694 | 97.653 to 104.295 | 6.8 % | 191 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 99.849 | 99.805 to 107.777 | 8.0 % | 184 |  |
| decode-image/microqr-byte | zxingcpp-net | 95.556 | 94.862 to 102.776 | 8.3 % | 193 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 100.061 | 99.480 to 106.002 | 6.5 % | 188 |  |
| decode-image/microqr-byte | codeglyphx | 197.586 | 196.981 to 205.746 | 4.4 % | 96 |  |
| decode-image/microqr-byte | boofcv | 244.229 | 240.893 to 246.877 | 2.4 % | 404 |  |
| encode/rmqr-numeric | featherqr-jit | 0.236 | 0.231 to 0.249 | 7.4 % | 72407 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.235 | 0.233 to 0.238 | 2.3 % | 77644 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.259 | 0.257 to 0.265 | 3.1 % | 68913 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.259 | 0.251 to 0.280 | 11.2 % | 65863 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.195 | 5.148 to 5.284 | 2.6 % | 3754 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 5.223 | 5.171 to 5.226 | 1.1 % | 3785 |  |
| encode/rmqr-numeric | zint-default | 1.695 | 1.687 to 1.704 | 1.0 % | 11540 |  |
| encode/rmqr-numeric | zint-v3 | 1.744 | 1.739 to 1.745 | 0.3 % | 11197 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.957 | 5.924 to 5.990 | 1.1 % | 3300 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.431 | 5.413 to 5.473 | 1.1 % | 3624 |  |
| encode/rmqr-numeric | codeglyphx | 1.786 | 1.779 to 1.814 | 2.0 % | 10780 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.185 | 0.185 to 0.188 | 1.5 % | 86727 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.212 | 0.210 to 0.216 | 3.1 % | 80599 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.242 | 0.240 to 0.242 | 1.0 % | 75086 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.236 | 0.235 to 0.241 | 2.6 % | 74465 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.839 | 2.829 to 2.855 | 0.9 % | 6925 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 2.587 | 2.571 to 2.598 | 1.1 % | 7581 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 2.561 | 2.539 to 2.591 | 2.0 % | 7575 |  |
| decode-image/rmqr-numeric | featherqr-jit | 7.276 | 7.231 to 7.527 | 4.1 % | 2721 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.531 | 8.460 to 8.576 | 1.4 % | 2326 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.776 | 9.766 to 9.823 | 0.6 % | 2010 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 7.665 | 7.648 to 7.683 | 0.5 % | 2574 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 118.459 | 109.504 to 118.664 | 7.7 % | 168 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 111.230 | 111.087 to 119.781 | 7.8 % | 166 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 106.244 | 106.073 to 115.782 | 9.1 % | 172 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 111.383 | 111.209 to 118.849 | 6.9 % | 167 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.377 | 0.374 to 0.383 | 2.4 % | 49208 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.425 | 0.424 to 0.431 | 1.5 % | 44547 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.457 | 0.449 to 0.461 | 2.7 % | 39737 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.410 | 0.409 to 0.413 | 0.9 % | 45692 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.239 | 10.164 to 10.287 | 1.2 % | 1940 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 10.192 | 10.164 to 10.260 | 0.9 % | 1946 |  |
| encode/rmqr-alphanumeric | zint-default | 4.314 | 4.304 to 4.332 | 0.7 % | 4588 |  |
| encode/rmqr-alphanumeric | zint-v3 | 4.311 | 4.298 to 4.558 | 6.0 % | 4361 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.048 | 10.927 to 11.169 | 2.2 % | 1780 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 10.482 | 10.409 to 10.563 | 1.5 % | 1877 |  |
| encode/rmqr-alphanumeric | codeglyphx | 4.612 | 4.583 to 4.629 | 1.0 % | 4273 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.330 | 0.328 to 0.342 | 4.2 % | 52485 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.387 | 0.384 to 0.394 | 2.6 % | 44938 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.434 | 0.433 to 0.444 | 2.4 % | 43557 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.419 | 0.416 to 0.420 | 1.0 % | 44992 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 5.890 | 5.843 to 5.906 | 1.1 % | 3365 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 5.795 | 5.781 to 5.801 | 0.4 % | 3431 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 7.250 | 7.233 to 7.290 | 0.8 % | 2734 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 11.161 | 11.082 to 11.925 | 7.5 % | 1663 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 13.579 | 13.412 to 14.093 | 5.0 % | 1410 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.288 | 16.229 to 16.523 | 1.8 % | 1215 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 12.520 | 12.483 to 12.580 | 0.8 % | 1581 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 240.675 | 213.224 to 243.259 | 12.5 % | 81 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 217.977 | 217.833 to 247.853 | 13.8 % | 80 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 198.891 | 197.885 to 227.821 | 15.1 % | 87 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 216.492 | 215.950 to 244.667 | 13.3 % | 80 |  |
| encode/rmqr-byte | featherqr-jit | 1.094 | 1.085 to 1.117 | 2.9 % | 17219 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.573 | 1.561 to 1.648 | 5.5 % | 11928 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.646 | 1.641 to 1.656 | 0.9 % | 11869 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.256 | 1.253 to 1.271 | 1.4 % | 15301 |  |
| encode/rmqr-byte | zxingcpp-default | 30.632 | 30.478 to 30.829 | 1.1 % | 647 |  |
| encode/rmqr-byte | zxingcpp-v3 | 30.924 | 30.830 to 31.227 | 1.3 % | 639 |  |
| encode/rmqr-byte | zint-default | 15.437 | 15.409 to 15.446 | 0.2 % | 1288 |  |
| encode/rmqr-byte | zint-v3 | 14.800 | 14.747 to 14.912 | 1.1 % | 1333 |  |
| encode/rmqr-byte | zxingcpp-net | 32.602 | 32.078 to 32.794 | 2.2 % | 600 |  |
| encode/rmqr-byte | zxingcpp-net-own | 31.350 | 31.221 to 32.128 | 2.9 % | 616 |  |
| encode/rmqr-byte | codeglyphx | 17.872 | 17.567 to 17.975 | 2.3 % | 1107 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 0.894 | 0.881 to 0.901 | 2.2 % | 21068 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.277 | 1.274 to 1.291 | 1.4 % | 14876 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.374 | 1.368 to 1.381 | 0.9 % | 14132 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.026 | 1.020 to 1.032 | 1.2 % | 18922 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 20.462 | 20.410 to 20.710 | 1.5 % | 965 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 21.166 | 21.107 to 21.363 | 1.2 % | 934 |  |
| decode-matrix/rmqr-byte | codeglyphx | 31.581 | 31.481 to 31.723 | 0.8 % | 627 |  |
| decode-image/rmqr-byte | featherqr-jit | 29.750 | 29.603 to 30.911 | 4.4 % | 638 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 37.585 | 37.554 to 37.645 | 0.2 % | 525 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 45.761 | 45.731 to 45.871 | 0.3 % | 431 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 33.038 | 32.941 to 33.395 | 1.4 % | 600 |  |
| decode-image/rmqr-byte | zxingcpp-default | 463.133 | 460.356 to 516.753 | 12.2 % | 38 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 486.908 | 481.955 to 537.358 | 11.4 % | 37 |  |
| decode-image/rmqr-byte | zxingcpp-net | 413.047 | 410.293 to 471.219 | 14.8 % | 42 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 468.767 | 465.774 to 529.107 | 13.5 % | 37 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 0.977 (1.00) | 1.615 (1.65) | 2.059 (2.11) | 1.286 (1.32) | 28.192 (28.85) | 27.543 (28.18) | 36.737 (37.59) | 36.772 (37.63) | 19.119 (19.56) | 18.814 (19.25) | 35.314 (36.13) | 35.434 (36.26) | 41.610 (42.58) | 16.380 (16.76) | 3.344 (3.42) | 61.167 (62.59) | 36.625 (37.47) | 17.831 (18.25) | 96.364 (98.60) | 94.214 (96.40) | 52.595 (53.82) | 54.715 (55.98) | 76.076 (77.84) | 77.005 (78.79) | 12.557 (12.85) | 11.856 (12.13) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.399 (1.00) | 0.431 (1.08) | 0.493 (1.24) | 0.435 (1.09) |  |  | 4.432 (11.09) | 3.645 (9.12) |  |  |  |  | 2.395 (5.99) |  |  | 3.153 (7.89) | 1.625 (4.07) |  |  |  | 3.646 (9.13) | 3.789 (9.49) |  |  |  |  | 32.298 (80.85) | 32.468 (81.27) | 2.168 (5.43) | 2.201 (5.51) |  |  |  |
| decode-image/qr-numeric | 15.199 (1.00) | 17.035 (1.12) | 18.563 (1.22) | 15.469 (1.02) |  |  | 79.974 (5.26) | 83.749 (5.51) |  |  | 75.064 (4.94) | 81.901 (5.39) | 177.018 (11.65) |  |  | 340.363 (22.39) | 87.033 (5.73) |  |  |  | 141.193 (9.29) | 139.223 (9.16) |  |  | 57.168 (3.76) | 52.566 (3.46) | 3418.337 (224.91) | 2346.304 (154.37) | 534.102 (35.14) | 442.146 (29.09) | 15.163 (1.00) | 395.539 (26.02) | 639.718 (42.09) |
| encode/qr-alphanumeric | 1.281 (1.00) | 2.156 (1.68) | 2.747 (2.14) | 1.645 (1.28) | 36.500 (28.49) | 36.460 (28.46) | 52.826 (41.24) | 52.456 (40.95) | 27.425 (21.41) | 26.951 (21.04) | 50.056 (39.08) | 50.339 (39.30) | 63.363 (49.46) | 22.411 (17.50) | 4.053 (3.16) | 75.091 (58.62) | 47.621 (37.18) | 25.808 (20.15) | 141.966 (110.83) | 142.540 (111.27) | 83.292 (65.02) | 84.216 (65.74) | 124.040 (96.83) | 120.971 (94.44) | 15.024 (11.73) | 14.628 (11.42) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.505 (1.00) | 0.544 (1.08) | 0.628 (1.24) | 0.553 (1.10) |  |  | 5.948 (11.78) | 5.136 (10.18) |  |  |  |  | 4.324 (8.57) |  |  | 4.713 (9.34) | 2.856 (5.66) |  |  |  | 6.038 (11.96) | 6.228 (12.34) |  |  |  |  | 67.597 (133.93) | 67.863 (134.45) | 4.040 (8.00) | 3.826 (7.58) |  |  |  |
| decode-image/qr-alphanumeric | 18.872 (1.00) | 21.695 (1.15) | 23.658 (1.25) | 19.311 (1.02) |  |  | 64.203 (3.40) | 70.841 (3.75) |  |  | 58.106 (3.08) | 67.319 (3.57) | 224.342 (11.89) |  |  | 443.937 (23.52) | 112.574 (5.97) |  |  |  | 190.610 (10.10) | 187.556 (9.94) |  |  | 70.904 (3.76) | 65.835 (3.49) | 4208.897 (223.03) | 2922.559 (154.87) | 659.502 (34.95) | 551.897 (29.24) | 19.157 (1.02) | 477.250 (25.29) | 835.156 (44.25) |
| encode/qr-url | 1.571 (1.00) | 2.644 (1.68) | 3.303 (2.10) | 1.977 (1.26) | 45.639 (29.06) | 43.620 (27.77) | 72.272 (46.02) | 72.059 (45.88) | 38.392 (24.44) | 37.471 (23.86) | 68.488 (43.61) | 68.795 (43.80) | 96.214 (61.26) | 31.152 (19.83) | 4.277 (2.72) | 97.821 (62.28) | 67.338 (42.87) | 35.391 (22.53) | 195.375 (124.40) | 191.005 (121.62) | 130.761 (83.26) | 132.187 (84.17) | 224.654 (143.04) | 211.832 (134.88) | 18.498 (11.78) | 17.915 (11.41) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.605 (1.00) | 0.660 (1.09) | 0.755 (1.25) | 0.662 (1.09) |  |  | 7.720 (12.76) | 7.014 (11.60) |  |  |  |  | 8.873 (14.67) |  |  | 8.725 (14.42) | 5.401 (8.93) |  |  |  | 11.304 (18.69) | 11.463 (18.95) |  |  |  |  | 150.780 (249.29) | 151.074 (249.77) | 6.198 (10.25) | 6.031 (9.97) |  |  |  |
| decode-image/qr-url | 22.394 (1.00) | 25.727 (1.15) | 28.089 (1.25) | 22.752 (1.02) |  |  | 77.590 (3.46) | 85.680 (3.83) |  |  | 68.439 (3.06) | 81.934 (3.66) | 294.693 (13.16) |  |  | 567.954 (25.36) | 141.965 (6.34) |  |  |  | 245.624 (10.97) | 240.655 (10.75) |  |  | 88.151 (3.94) | 82.249 (3.67) | 4630.957 (206.79) | 3294.276 (147.10) | 727.799 (32.50) | 618.931 (27.64) | 22.374 (1.00) | 535.677 (23.92) | 1090.158 (48.68) |
| encode/qr-unicode | 1.665 (1.00) | 3.107 (1.87) | 3.816 (2.29) | 2.120 (1.27) | 56.360 (33.85) | 54.626 (32.80) | 97.591 (58.61) | 96.997 (58.25) | 51.880 (31.15) | 50.551 (30.36) | rejected | rejected | 128.193 (76.98) | 39.554 (23.75) | 5.359 (3.22) | 132.655 (79.66) | 96.325 (57.84) | 46.897 (28.16) | rejected | rejected | 221.659 (133.11) | 223.116 (133.99) | 425.173 (255.32) | 373.136 (224.07) | 22.187 (13.32) | 22.063 (13.25) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.777 (1.00) | 0.930 (1.20) | 1.017 (1.31) | 0.856 (1.10) |  |  | 10.294 (13.24) | 9.642 (12.40) |  |  |  |  | 14.867 (19.12) |  |  | 12.573 (16.17) | 9.051 (11.64) |  |  |  | 19.346 (24.88) | 18.150 (23.34) |  |  |  |  | 279.709 (359.77) | 280.066 (360.23) | 9.348 (12.02) | 8.861 (11.40) |  |  |  |
| decode-image/qr-unicode | 24.181 (1.00) | 28.861 (1.19) | 31.486 (1.30) | 24.840 (1.03) |  |  | 94.325 (3.90) | 105.008 (4.34) |  |  | 83.104 (3.44) | 99.977 (4.13) | 385.807 (15.95) |  |  | 699.202 (28.92) | 174.623 (7.22) |  |  |  | 308.598 (12.76) | 301.397 (12.46) |  |  | 105.607 (4.37) | 98.745 (4.08) | 5077.467 (209.98) | 3699.832 (153.01) | 778.692 (32.20) | 667.820 (27.62) | 24.158 (1.00) | 651.552 (26.94) | 1328.497 (54.94) |
| encode/qr-wifi | 1.487 (1.00) | 2.563 (1.72) | 3.196 (2.15) | 1.883 (1.27) | 45.653 (30.71) | 43.593 (29.32) | 72.394 (48.70) | 71.905 (48.37) | 37.927 (25.51) | 36.966 (24.87) | 68.830 (46.30) | 68.610 (46.15) | 90.796 (61.07) | 30.146 (20.28) | 4.359 (2.93) | 92.786 (62.41) | 69.306 (46.62) | 35.515 (23.89) | 195.741 (131.67) | 191.317 (128.69) | 129.680 (87.23) | 131.223 (88.27) | 226.201 (152.16) | 208.326 (140.13) | 18.132 (12.20) | 17.623 (11.85) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.635 (1.00) | 0.689 (1.09) | 0.768 (1.21) | 0.673 (1.06) |  |  | 7.693 (12.11) | 6.994 (11.01) |  |  |  |  | 9.013 (14.19) |  |  | 7.795 (12.27) | 5.433 (8.55) |  |  |  | 11.840 (18.64) | 11.447 (18.02) |  |  |  |  | 150.060 (236.23) | 150.402 (236.77) | 6.355 (10.00) | 5.974 (9.40) |  |  |  |
| decode-image/qr-wifi | 20.900 (1.00) | 24.637 (1.18) | 26.603 (1.27) | 21.351 (1.02) |  |  | 79.281 (3.79) | 88.149 (4.22) |  |  | 70.479 (3.37) | 83.979 (4.02) | 300.505 (14.38) |  |  | 562.355 (26.91) | 140.545 (6.72) |  |  |  | 241.676 (11.56) | 237.645 (11.37) |  |  | 87.996 (4.21) | 82.079 (3.93) | 4608.139 (220.48) | 3274.354 (156.67) | 716.475 (34.28) | 616.016 (29.47) | 20.827 (1.00) | 546.632 (26.15) | 1110.762 (53.15) |
| encode/microqr-numeric | 0.194 (1.00) | 0.227 (1.17) | 0.278 (1.43) | 0.269 (1.39) |  |  | 5.271 (27.13) | 5.341 (27.49) | 1.846 (9.50) | 1.839 (9.47) | 6.041 (31.09) | 5.540 (28.51) |  | 1.843 (9.48) |  | 3.394 (17.47) |  | 1.158 (5.96) | 3.027 (15.58) | 2.840 (14.62) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.264 (1.00) | 0.283 (1.07) | 0.294 (1.11) | 0.281 (1.06) |  |  | 1.978 (7.48) | 1.877 (7.10) |  |  |  |  |  |  |  | 1.574 (5.95) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 5.936 (1.00) | 6.585 (1.11) | 7.535 (1.27) | 6.232 (1.05) |  |  | 89.306 (15.05) | 97.330 (16.40) |  |  | 87.968 (14.82) | 90.919 (15.32) |  |  |  | 118.104 (19.90) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 180.450 (30.40) |  |
| encode/microqr-alphanumeric | 0.237 (1.00) | 0.286 (1.21) | 0.335 (1.42) | 0.303 (1.28) |  |  | 6.226 (26.29) | 6.234 (26.32) | 2.218 (9.37) | 2.237 (9.44) | 6.925 (29.24) | 6.498 (27.44) |  | 2.471 (10.43) |  | 4.512 (19.05) |  | 1.644 (6.94) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.352 (1.00) | 0.404 (1.15) | 0.388 (1.10) | 0.375 (1.06) |  |  | 3.049 (8.66) | 2.892 (8.22) |  |  |  |  |  |  |  | 2.046 (5.81) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 7.690 (1.00) | 8.347 (1.09) | 9.507 (1.24) | 8.237 (1.07) |  |  | 96.832 (12.59) | 98.343 (12.79) |  |  | 94.248 (12.26) | 98.081 (12.75) |  |  |  | 156.070 (20.29) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 220.716 (28.70) |  |
| encode/microqr-byte | 0.246 (1.00) | 0.339 (1.38) | 0.387 (1.58) | 0.302 (1.23) |  |  | 6.592 (26.84) | 6.677 (27.19) | 2.419 (9.85) | 2.425 (9.87) | 7.374 (30.03) | 6.872 (27.98) |  | 3.258 (13.26) |  | 5.968 (24.30) |  | 2.182 (8.89) | 5.031 (20.48) | 4.780 (19.46) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.443 (1.00) | 0.478 (1.08) | 0.490 (1.10) | 0.481 (1.08) |  |  | 2.963 (6.68) | 2.842 (6.41) |  |  |  |  |  |  |  | 2.874 (6.48) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 7.167 (1.00) | 8.133 (1.13) | 9.308 (1.30) | 7.511 (1.05) |  |  | 97.694 (13.63) | 99.849 (13.93) |  |  | 95.556 (13.33) | 100.061 (13.96) |  |  |  | 197.586 (27.57) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 244.229 (34.08) |  |
| encode/rmqr-numeric | 0.236 (1.00) | 0.235 (1.00) | 0.259 (1.10) | 0.259 (1.10) |  |  | 5.195 (22.03) | 5.223 (22.15) | 1.695 (7.18) | 1.744 (7.39) | 5.957 (25.25) | 5.431 (23.02) |  |  |  | 1.786 (7.57) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.185 (1.00) | 0.212 (1.14) | 0.242 (1.30) | 0.236 (1.27) |  |  | 2.839 (15.31) | 2.587 (13.95) |  |  |  |  |  |  |  | 2.561 (13.81) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 7.276 (1.00) | 8.531 (1.17) | 9.776 (1.34) | 7.665 (1.05) |  |  | 118.459 (16.28) | 111.230 (15.29) |  |  | 106.244 (14.60) | 111.383 (15.31) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.377 (1.00) | 0.425 (1.12) | 0.457 (1.21) | 0.410 (1.09) |  |  | 10.239 (27.13) | 10.192 (27.01) | 4.314 (11.43) | 4.311 (11.42) | 11.048 (29.28) | 10.482 (27.78) |  |  |  | 4.612 (12.22) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.330 (1.00) | 0.387 (1.17) | 0.434 (1.32) | 0.419 (1.27) |  |  | 5.890 (17.84) | 5.795 (17.55) |  |  |  |  |  |  |  | 7.250 (21.95) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 11.161 (1.00) | 13.579 (1.22) | 16.288 (1.46) | 12.520 (1.12) |  |  | 240.675 (21.56) | 217.977 (19.53) |  |  | 198.891 (17.82) | 216.492 (19.40) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.094 (1.00) | 1.573 (1.44) | 1.646 (1.50) | 1.256 (1.15) |  |  | 30.632 (27.99) | 30.924 (28.26) | 15.437 (14.11) | 14.800 (13.52) | 32.602 (29.79) | 31.350 (28.65) |  |  |  | 17.872 (16.33) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 0.894 (1.00) | 1.277 (1.43) | 1.374 (1.54) | 1.026 (1.15) |  |  | 20.462 (22.89) | 21.166 (23.68) |  |  |  |  |  |  |  | 31.581 (35.32) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 29.750 (1.00) | 37.585 (1.26) | 45.761 (1.54) | 33.038 (1.11) |  |  | 463.133 (15.57) | 486.908 (16.37) |  |  | 413.047 (13.88) | 468.767 (15.76) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
