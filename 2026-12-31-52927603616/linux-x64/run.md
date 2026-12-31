5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=16 |
| featherqr-aot-default | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | nativeaot default | vector128 vectorByteCount=16 |
| featherqr-aot-v3 | FeatherQR 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 |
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
| featherqr-jit-fast | FeatherQR Fast 2.0.0-rc.3 | .NET 10.0.16 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.321 | 1.314 to 1.337 | 1.8 % | 14254 |  |
| encode/qr-numeric | featherqr-jit-noavx | 2.010 | 2.002 to 2.021 | 1.0 % | 9690 |  |
| encode/qr-numeric | featherqr-aot-default | 2.604 | 2.596 to 2.623 | 1.0 % | 7607 |  |
| encode/qr-numeric | featherqr-aot-v3 | 1.722 | 1.673 to 1.736 | 3.6 % | 11372 |  |
| encode/qr-numeric | fast_qr-default | 35.417 | 33.544 to 36.970 | 9.7 % | 539 |  |
| encode/qr-numeric | fast_qr-v3 | 33.947 | 32.259 to 34.288 | 6.0 % | 580 |  |
| encode/qr-numeric | zxingcpp-default | 47.753 | 47.660 to 47.838 | 0.4 % | 414 |  |
| encode/qr-numeric | zxingcpp-v3 | 47.857 | 47.711 to 48.036 | 0.7 % | 415 |  |
| encode/qr-numeric | zint-default | 23.787 | 23.640 to 23.822 | 0.8 % | 835 |  |
| encode/qr-numeric | zint-v3 | 23.474 | 23.435 to 23.580 | 0.6 % | 843 |  |
| encode/qr-numeric | zxingcpp-net | 45.974 | 45.910 to 46.678 | 1.7 % | 426 |  |
| encode/qr-numeric | zxingcpp-net-own | 45.629 | 45.273 to 46.805 | 3.4 % | 423 |  |
| encode/qr-numeric | zxing-net | 52.594 | 50.434 to 52.771 | 4.4 % | 374 |  |
| encode/qr-numeric | qrcoder | 21.670 | 21.261 to 22.176 | 4.2 % | 899 |  |
| encode/qr-numeric | qrcodegenerator | 4.250 | 4.147 to 4.265 | 2.8 % | 4625 |  |
| encode/qr-numeric | codeglyphx | 76.099 | 75.313 to 76.416 | 1.5 % | 260 |  |
| encode/qr-numeric | zxing-java | 44.910 | 44.627 to 45.543 | 2.0 % | 2210 |  |
| encode/qr-numeric | libqrencode | 22.536 | 22.426 to 22.557 | 0.6 % | 883 |  |
| encode/qr-numeric | qrcode-default | 139.443 | 136.765 to 142.753 | 4.3 % | 140 |  |
| encode/qr-numeric | qrcode-v3 | 139.512 | 138.674 to 142.735 | 2.9 % | 141 |  |
| encode/qr-numeric | gozxing-default | 67.820 | 67.583 to 68.569 | 1.5 % | 289 |  |
| encode/qr-numeric | gozxing-v3 | 72.660 | 71.967 to 73.307 | 1.8 % | 270 |  |
| encode/qr-numeric | go-qrcode-default | 98.256 | 97.880 to 99.801 | 2.0 % | 199 |  |
| encode/qr-numeric | go-qrcode-v3 | 96.572 | 96.135 to 98.966 | 2.9 % | 200 |  |
| encode/qr-numeric | go-qr-default | 16.158 | 16.089 to 16.358 | 1.7 % | 1209 |  |
| encode/qr-numeric | go-qr-v3 | 15.421 | 15.162 to 15.852 | 4.5 % | 1279 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.519 | 0.516 to 0.530 | 2.8 % | 35994 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.560 | 0.551 to 0.570 | 3.4 % | 32745 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.636 | 0.634 to 0.638 | 0.7 % | 30389 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.595 | 0.592 to 0.600 | 1.3 % | 32422 |  |
| decode-matrix/qr-numeric | rqrr-default | 37.375 | 37.303 to 37.662 | 1.0 % | 529 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 37.458 | 37.388 to 37.566 | 0.5 % | 531 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 6.048 | 6.029 to 6.064 | 0.6 % | 3268 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 4.982 | 4.958 to 4.994 | 0.7 % | 3991 |  |
| decode-matrix/qr-numeric | zxing-net | 3.097 | 2.993 to 3.143 | 4.8 % | 6290 |  |
| decode-matrix/qr-numeric | codeglyphx | 4.083 | 4.029 to 4.143 | 2.8 % | 4826 |  |
| decode-matrix/qr-numeric | zxing-java | 2.011 | 1.982 to 2.244 | 13.0 % | 44048 |  |
| decode-matrix/qr-numeric | quirc-default | 3.008 | 3.002 to 3.046 | 1.5 % | 6461 |  |
| decode-matrix/qr-numeric | quirc-v3 | 3.109 | 3.098 to 3.142 | 1.4 % | 6310 |  |
| decode-matrix/qr-numeric | gozxing-default | 4.917 | 4.875 to 4.986 | 2.3 % | 3965 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 4.994 | 4.966 to 5.056 | 1.8 % | 3893 |  |
| decode-image/qr-numeric | featherqr-jit | 20.219 | 20.010 to 20.415 | 2.0 % | 976 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 23.026 | 22.214 to 23.065 | 3.7 % | 864 |  |
| decode-image/qr-numeric | featherqr-aot-default | 25.610 | 25.458 to 25.965 | 2.0 % | 766 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 20.465 | 20.437 to 20.503 | 0.3 % | 969 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 20.128 | 19.940 to 20.423 | 2.4 % | 979 |  |
| decode-image/qr-numeric | rqrr-default | 4015.569 | 4014.434 to 4019.249 | 0.1 % | 4 |  |
| decode-image/qr-numeric | rqrr-v3 | 2856.364 | 2851.741 to 2859.937 | 0.3 % | 6 |  |
| decode-image/qr-numeric | zxingcpp-default | 100.251 | 99.917 to 100.462 | 0.5 % | 198 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 105.141 | 104.827 to 105.427 | 0.6 % | 188 |  |
| decode-image/qr-numeric | zxingcpp-net | 95.633 | 94.933 to 96.276 | 1.4 % | 207 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 105.006 | 104.724 to 105.283 | 0.5 % | 188 |  |
| decode-image/qr-numeric | zxing-net | 221.835 | 213.693 to 233.426 | 8.9 % | 87 |  |
| decode-image/qr-numeric | codeglyphx | 412.960 | 410.793 to 421.854 | 2.7 % | 47 |  |
| decode-image/qr-numeric | boofcv | 501.556 | 500.127 to 512.583 | 2.5 % | 184 |  |
| decode-image/qr-numeric | zxing-java | 100.481 | 99.581 to 101.242 | 1.7 % | 940 |  |
| decode-image/qr-numeric | quirc-default | 668.798 | 668.372 to 670.478 | 0.3 % | 29 |  |
| decode-image/qr-numeric | quirc-v3 | 501.169 | 501.006 to 502.713 | 0.3 % | 39 |  |
| decode-image/qr-numeric | zbar | 856.776 | 855.660 to 858.340 | 0.3 % | 23 |  |
| decode-image/qr-numeric | gozxing-default | 178.648 | 177.864 to 180.562 | 1.5 % | 110 |  |
| decode-image/qr-numeric | gozxing-v3 | 177.937 | 177.798 to 181.252 | 1.9 % | 111 |  |
| decode-image/qr-numeric | go-qr-default | 69.319 | 69.089 to 69.642 | 0.8 % | 284 |  |
| decode-image/qr-numeric | go-qr-v3 | 64.971 | 64.896 to 65.336 | 0.7 % | 303 |  |
| encode/qr-alphanumeric | featherqr-jit | 1.700 | 1.676 to 1.744 | 4.0 % | 11618 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.678 | 2.664 to 2.680 | 0.6 % | 7364 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 3.445 | 3.425 to 3.448 | 0.6 % | 5729 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 2.019 | 1.981 to 2.735 | 37.3 % | 7244 |  |
| encode/qr-alphanumeric | fast_qr-default | 43.516 | 43.385 to 46.468 | 7.1 % | 429 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 41.848 | 41.790 to 43.784 | 4.8 % | 451 |  |
| encode/qr-alphanumeric | zxingcpp-default | 68.076 | 68.037 to 68.848 | 1.2 % | 291 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 68.181 | 67.038 to 70.353 | 4.9 % | 283 |  |
| encode/qr-alphanumeric | zint-default | 33.634 | 33.568 to 33.681 | 0.3 % | 582 |  |
| encode/qr-alphanumeric | zint-v3 | 33.385 | 33.327 to 33.850 | 1.6 % | 591 |  |
| encode/qr-alphanumeric | zxingcpp-net | 65.553 | 64.676 to 65.751 | 1.6 % | 303 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 65.093 | 64.133 to 65.517 | 2.1 % | 304 |  |
| encode/qr-alphanumeric | zxing-net | 79.466 | 78.291 to 81.242 | 3.7 % | 244 |  |
| encode/qr-alphanumeric | qrcoder | 31.934 | 30.799 to 33.322 | 7.9 % | 606 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.018 | 5.001 to 5.052 | 1.0 % | 3907 |  |
| encode/qr-alphanumeric | codeglyphx | 95.842 | 94.886 to 108.691 | 14.4 % | 184 |  |
| encode/qr-alphanumeric | zxing-java | 66.041 | 65.869 to 66.810 | 1.4 % | 1496 |  |
| encode/qr-alphanumeric | libqrencode | 31.968 | 31.904 to 32.037 | 0.4 % | 615 |  |
| encode/qr-alphanumeric | qrcode-default | 230.967 | 227.931 to 234.649 | 2.9 % | 85 |  |
| encode/qr-alphanumeric | qrcode-v3 | 230.909 | 230.581 to 231.617 | 0.4 % | 85 |  |
| encode/qr-alphanumeric | gozxing-default | 132.376 | 127.701 to 134.073 | 4.8 % | 148 |  |
| encode/qr-alphanumeric | gozxing-v3 | 140.282 | 138.906 to 149.409 | 7.5 % | 139 |  |
| encode/qr-alphanumeric | go-qrcode-default | 161.250 | 160.342 to 165.487 | 3.2 % | 121 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 154.950 | 154.179 to 158.868 | 3.0 % | 125 |  |
| encode/qr-alphanumeric | go-qr-default | 19.893 | 19.794 to 20.264 | 2.4 % | 988 |  |
| encode/qr-alphanumeric | go-qr-v3 | 18.874 | 18.742 to 19.410 | 3.5 % | 1041 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.669 | 0.656 to 0.680 | 3.5 % | 27884 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.716 | 0.714 to 0.724 | 1.4 % | 26407 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.785 | 0.785 to 0.795 | 1.3 % | 24910 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.769 | 0.768 to 0.775 | 0.8 % | 24901 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 77.935 | 77.726 to 77.999 | 0.3 % | 255 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 78.231 | 78.055 to 78.867 | 1.0 % | 254 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 8.278 | 8.266 to 8.295 | 0.3 % | 2396 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 7.032 | 6.997 to 7.086 | 1.3 % | 2810 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 5.374 | 5.245 to 5.482 | 4.4 % | 3664 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 6.111 | 6.094 to 6.219 | 2.0 % | 3184 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 3.457 | 3.443 to 3.500 | 1.6 % | 28131 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 5.557 | 5.107 to 5.561 | 8.2 % | 3546 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 5.392 | 5.351 to 5.487 | 2.5 % | 3657 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 7.926 | 7.818 to 7.973 | 2.0 % | 2487 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 7.999 | 7.880 to 8.027 | 1.8 % | 2474 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 24.732 | 24.221 to 24.932 | 2.9 % | 803 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 29.009 | 28.451 to 29.583 | 3.9 % | 676 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 32.154 | 31.982 to 32.299 | 1.0 % | 617 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 25.557 | 25.448 to 25.821 | 1.5 % | 772 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 24.551 | 24.369 to 25.196 | 3.4 % | 790 |  |
| decode-image/qr-alphanumeric | rqrr-default | 4960.368 | 4956.097 to 4966.413 | 0.2 % | 4 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 3557.359 | 3553.504 to 3559.107 | 0.2 % | 5 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 80.428 | 80.336 to 80.628 | 0.4 % | 247 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 88.843 | 88.776 to 89.505 | 0.8 % | 222 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 73.665 | 72.916 to 73.780 | 1.2 % | 270 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 85.068 | 84.535 to 85.828 | 1.5 % | 230 |  |
| decode-image/qr-alphanumeric | zxing-net | 294.903 | 280.504 to 306.094 | 8.7 % | 66 |  |
| decode-image/qr-alphanumeric | codeglyphx | 537.689 | 535.631 to 542.015 | 1.2 % | 36 |  |
| decode-image/qr-alphanumeric | boofcv | 610.812 | 600.468 to 615.203 | 2.4 % | 154 |  |
| decode-image/qr-alphanumeric | zxing-java | 131.319 | 131.077 to 134.312 | 2.5 % | 718 |  |
| decode-image/qr-alphanumeric | quirc-default | 831.428 | 830.752 to 832.406 | 0.2 % | 23 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 628.625 | 628.134 to 630.145 | 0.3 % | 31 |  |
| decode-image/qr-alphanumeric | zbar | 1119.008 | 1118.401 to 1121.657 | 0.3 % | 17 |  |
| decode-image/qr-alphanumeric | gozxing-default | 242.824 | 241.603 to 245.770 | 1.7 % | 81 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 243.677 | 240.260 to 245.733 | 2.2 % | 82 |  |
| decode-image/qr-alphanumeric | go-qr-default | 86.974 | 86.822 to 87.254 | 0.5 % | 227 |  |
| decode-image/qr-alphanumeric | go-qr-v3 | 82.259 | 81.771 to 82.442 | 0.8 % | 240 |  |
| encode/qr-url | featherqr-jit | 2.121 | 2.104 to 2.127 | 1.1 % | 9050 |  |
| encode/qr-url | featherqr-jit-noavx | 3.249 | 3.223 to 3.268 | 1.4 % | 6084 |  |
| encode/qr-url | featherqr-aot-default | 4.148 | 4.124 to 4.154 | 0.7 % | 4779 |  |
| encode/qr-url | featherqr-aot-v3 | 2.625 | 2.500 to 2.692 | 7.3 % | 7376 |  |
| encode/qr-url | fast_qr-default | 55.017 | 54.104 to 58.015 | 7.1 % | 342 |  |
| encode/qr-url | fast_qr-v3 | 53.685 | 51.875 to 54.193 | 4.3 % | 366 |  |
| encode/qr-url | zxingcpp-default | 94.662 | 94.411 to 94.834 | 0.4 % | 209 |  |
| encode/qr-url | zxingcpp-v3 | 94.305 | 94.190 to 96.631 | 2.6 % | 206 |  |
| encode/qr-url | zint-default | 46.854 | 46.656 to 47.053 | 0.8 % | 423 |  |
| encode/qr-url | zint-v3 | 46.226 | 46.054 to 46.324 | 0.6 % | 430 |  |
| encode/qr-url | zxingcpp-net | 88.432 | 88.372 to 90.534 | 2.4 % | 220 |  |
| encode/qr-url | zxingcpp-net-own | 88.191 | 87.940 to 93.062 | 5.8 % | 214 |  |
| encode/qr-url | zxing-net | 172.909 | 171.188 to 178.919 | 4.5 % | 110 |  |
| encode/qr-url | qrcoder | 45.256 | 42.966 to 46.558 | 7.9 % | 429 |  |
| encode/qr-url | qrcodegenerator | 5.396 | 5.336 to 5.523 | 3.5 % | 3603 |  |
| encode/qr-url | codeglyphx | 176.667 | 169.470 to 180.788 | 6.4 % | 108 |  |
| encode/qr-url | zxing-java | 92.782 | 87.918 to 97.500 | 10.3 % | 1014 |  |
| encode/qr-url | libqrencode | 43.521 | 43.439 to 43.621 | 0.4 % | 456 |  |
| encode/qr-url | qrcode-default | 334.408 | 332.691 to 339.200 | 1.9 % | 58 |  |
| encode/qr-url | qrcode-v3 | 336.338 | 334.113 to 362.536 | 8.5 % | 55 |  |
| encode/qr-url | gozxing-default | 239.465 | 238.402 to 245.382 | 2.9 % | 82 |  |
| encode/qr-url | gozxing-v3 | 249.536 | 247.067 to 251.011 | 1.6 % | 79 |  |
| encode/qr-url | go-qrcode-default | 284.910 | 283.066 to 287.714 | 1.6 % | 69 |  |
| encode/qr-url | go-qrcode-v3 | 273.064 | 268.893 to 276.304 | 2.7 % | 72 |  |
| encode/qr-url | go-qr-default | 23.964 | 23.538 to 24.147 | 2.5 % | 827 |  |
| encode/qr-url | go-qr-v3 | 23.014 | 22.617 to 23.109 | 2.1 % | 863 |  |
| decode-matrix/qr-url | featherqr-jit | 0.793 | 0.778 to 0.810 | 4.0 % | 24010 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.852 | 0.843 to 0.860 | 2.0 % | 22450 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.960 | 0.953 to 0.962 | 1.0 % | 20384 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.907 | 0.906 to 0.913 | 0.9 % | 21297 |  |
| decode-matrix/qr-url | rqrr-default | 173.179 | 172.949 to 174.086 | 0.7 % | 115 |  |
| decode-matrix/qr-url | rqrr-v3 | 173.121 | 172.951 to 173.879 | 0.5 % | 114 |  |
| decode-matrix/qr-url | zxingcpp-default | 10.940 | 10.914 to 10.964 | 0.5 % | 1814 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 9.762 | 9.751 to 9.805 | 0.6 % | 2024 |  |
| decode-matrix/qr-url | zxing-net | 10.314 | 10.121 to 10.317 | 1.9 % | 1927 |  |
| decode-matrix/qr-url | codeglyphx | 11.042 | 11.019 to 11.080 | 0.6 % | 1789 |  |
| decode-matrix/qr-url | zxing-java | 7.023 | 6.437 to 7.053 | 8.8 % | 13882 |  |
| decode-matrix/qr-url | quirc-default | 7.847 | 7.828 to 7.884 | 0.7 % | 2524 |  |
| decode-matrix/qr-url | quirc-v3 | 7.693 | 7.692 to 7.703 | 0.1 % | 2565 |  |
| decode-matrix/qr-url | gozxing-default | 14.083 | 14.035 to 14.194 | 1.1 % | 1406 |  |
| decode-matrix/qr-url | gozxing-v3 | 14.033 | 14.005 to 14.173 | 1.2 % | 1408 |  |
| decode-image/qr-url | featherqr-jit | 28.948 | 28.570 to 29.578 | 3.5 % | 680 |  |
| decode-image/qr-url | featherqr-jit-noavx | 34.032 | 33.859 to 34.883 | 3.0 % | 572 |  |
| decode-image/qr-url | featherqr-aot-default | 38.614 | 38.439 to 45.911 | 19.4 % | 450 |  |
| decode-image/qr-url | featherqr-aot-v3 | 30.238 | 30.208 to 30.384 | 0.6 % | 658 |  |
| decode-image/qr-url | featherqr-jit-fast | 28.830 | 28.693 to 29.502 | 2.8 % | 676 |  |
| decode-image/qr-url | rqrr-default | 5467.435 | 5452.767 to 5484.425 | 0.6 % | 3 |  |
| decode-image/qr-url | rqrr-v3 | 4023.782 | 4004.746 to 4040.596 | 0.9 % | 4 |  |
| decode-image/qr-url | zxingcpp-default | 96.905 | 96.830 to 97.517 | 0.7 % | 203 |  |
| decode-image/qr-url | zxingcpp-v3 | 107.447 | 107.129 to 107.843 | 0.7 % | 183 |  |
| decode-image/qr-url | zxingcpp-net | 88.206 | 87.001 to 92.627 | 6.4 % | 214 |  |
| decode-image/qr-url | zxingcpp-net-own | 103.390 | 102.924 to 103.790 | 0.8 % | 192 |  |
| decode-image/qr-url | zxing-net | 364.614 | 354.111 to 396.572 | 11.6 % | 50 |  |
| decode-image/qr-url | codeglyphx | 684.493 | 681.046 to 700.032 | 2.8 % | 28 |  |
| decode-image/qr-url | boofcv | 689.025 | 678.263 to 693.619 | 2.2 % | 135 |  |
| decode-image/qr-url | zxing-java | 166.980 | 165.052 to 168.646 | 2.2 % | 575 |  |
| decode-image/qr-url | quirc-default | 918.645 | 918.274 to 919.414 | 0.1 % | 21 |  |
| decode-image/qr-url | quirc-v3 | 710.430 | 708.510 to 711.300 | 0.4 % | 28 |  |
| decode-image/qr-url | zbar | 1408.634 | 1407.981 to 1411.723 | 0.3 % | 14 |  |
| decode-image/qr-url | gozxing-default | 309.239 | 308.075 to 311.954 | 1.3 % | 64 |  |
| decode-image/qr-url | gozxing-v3 | 310.138 | 308.482 to 311.719 | 1.0 % | 63 |  |
| decode-image/qr-url | go-qr-default | 107.877 | 107.248 to 108.505 | 1.2 % | 183 |  |
| decode-image/qr-url | go-qr-v3 | 101.908 | 101.896 to 102.252 | 0.3 % | 194 |  |
| encode/qr-unicode | featherqr-jit | 2.216 | 2.192 to 2.290 | 4.4 % | 8818 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.735 | 3.720 to 3.742 | 0.6 % | 5218 |  |
| encode/qr-unicode | featherqr-aot-default | 4.650 | 4.642 to 4.724 | 1.8 % | 4193 |  |
| encode/qr-unicode | featherqr-aot-v3 | 2.726 | 2.600 to 2.761 | 5.9 % | 7191 |  |
| encode/qr-unicode | fast_qr-default | 67.920 | 67.512 to 68.920 | 2.1 % | 289 |  |
| encode/qr-unicode | fast_qr-v3 | 66.796 | 65.855 to 67.798 | 2.9 % | 293 |  |
| encode/qr-unicode | zxingcpp-default | 185.146 | 184.483 to 187.269 | 1.5 % | 106 |  |
| encode/qr-unicode | zxingcpp-v3 | 184.854 | 184.577 to 185.495 | 0.5 % | 107 |  |
| encode/qr-unicode | zint-default | 67.575 | 66.350 to 68.674 | 3.4 % | 278 |  |
| encode/qr-unicode | zint-v3 | 64.986 | 63.932 to 67.945 | 6.2 % | 278 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 271.556 | 268.397 to 275.093 | 2.5 % | 72 |  |
| encode/qr-unicode | qrcoder | 61.109 | 60.466 to 62.896 | 4.0 % | 317 |  |
| encode/qr-unicode | qrcodegenerator | 6.525 | 6.430 to 6.907 | 7.3 % | 2877 |  |
| encode/qr-unicode | codeglyphx | 243.479 | 242.475 to 254.881 | 5.1 % | 74 |  |
| encode/qr-unicode | zxing-java | 184.027 | 183.505 to 193.378 | 5.4 % | 517 |  |
| encode/qr-unicode | libqrencode | 58.418 | 58.211 to 58.445 | 0.4 % | 339 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 367.238 | 362.941 to 369.707 | 1.8 % | 53 |  |
| encode/qr-unicode | gozxing-v3 | 374.221 | 367.440 to 376.986 | 2.6 % | 53 |  |
| encode/qr-unicode | go-qrcode-default | 539.486 | 535.644 to 546.907 | 2.1 % | 36 |  |
| encode/qr-unicode | go-qrcode-v3 | 497.077 | 496.175 to 502.884 | 1.3 % | 39 |  |
| encode/qr-unicode | go-qr-default | 28.585 | 28.373 to 28.986 | 2.1 % | 687 |  |
| encode/qr-unicode | go-qr-v3 | 27.614 | 27.398 to 28.054 | 2.4 % | 713 |  |
| decode-matrix/qr-unicode | featherqr-jit | 1.135 | 1.122 to 1.143 | 1.8 % | 17075 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 1.186 | 1.157 to 1.206 | 4.1 % | 16037 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 1.337 | 1.327 to 1.340 | 1.0 % | 14582 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 1.241 | 1.237 to 1.246 | 0.7 % | 15654 |  |
| decode-matrix/qr-unicode | rqrr-default | 320.759 | 320.445 to 321.662 | 0.4 % | 61 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 320.918 | 320.265 to 321.255 | 0.3 % | 62 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 14.603 | 14.593 to 14.653 | 0.4 % | 1360 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 13.441 | 13.428 to 14.231 | 6.0 % | 1397 |  |
| decode-matrix/qr-unicode | zxing-net | 17.773 | 17.730 to 17.880 | 0.8 % | 1112 |  |
| decode-matrix/qr-unicode | codeglyphx | 16.234 | 16.205 to 16.269 | 0.4 % | 1224 |  |
| decode-matrix/qr-unicode | zxing-java | 10.946 | 10.703 to 11.196 | 4.5 % | 8744 |  |
| decode-matrix/qr-unicode | quirc-default | 12.837 | 11.827 to 12.936 | 8.6 % | 1536 |  |
| decode-matrix/qr-unicode | quirc-v3 | 12.461 | 12.379 to 12.807 | 3.4 % | 1556 |  |
| decode-matrix/qr-unicode | gozxing-default | 24.034 | 23.775 to 24.139 | 1.5 % | 832 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 22.554 | 22.308 to 22.686 | 1.7 % | 882 |  |
| decode-image/qr-unicode | featherqr-jit | 32.053 | 31.343 to 32.332 | 3.1 % | 617 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 38.399 | 37.968 to 38.675 | 1.8 % | 515 |  |
| decode-image/qr-unicode | featherqr-aot-default | 43.347 | 43.263 to 43.541 | 0.6 % | 457 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 33.130 | 33.083 to 33.450 | 1.1 % | 595 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 32.117 | 31.646 to 32.293 | 2.0 % | 618 |  |
| decode-image/qr-unicode | rqrr-default | 6000.355 | 5989.372 to 6011.111 | 0.4 % | 3 |  |
| decode-image/qr-unicode | rqrr-v3 | 4497.256 | 4493.995 to 4511.903 | 0.4 % | 4 |  |
| decode-image/qr-unicode | zxingcpp-default | 118.570 | 118.378 to 118.795 | 0.4 % | 167 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 131.706 | 131.452 to 132.425 | 0.7 % | 150 |  |
| decode-image/qr-unicode | zxingcpp-net | 106.571 | 105.632 to 106.931 | 1.2 % | 185 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 126.733 | 125.679 to 127.392 | 1.4 % | 156 |  |
| decode-image/qr-unicode | zxing-net | 469.582 | 449.616 to 473.832 | 5.2 % | 42 |  |
| decode-image/qr-unicode | codeglyphx | 864.210 | 841.573 to 867.040 | 2.9 % | 22 |  |
| decode-image/qr-unicode | boofcv | 807.165 | 805.755 to 828.258 | 2.8 % | 113 |  |
| decode-image/qr-unicode | zxing-java | 207.364 | 205.118 to 216.142 | 5.3 % | 452 |  |
| decode-image/qr-unicode | quirc-default | 981.494 | 979.078 to 983.719 | 0.5 % | 20 |  |
| decode-image/qr-unicode | quirc-v3 | 763.306 | 762.986 to 765.633 | 0.3 % | 25 |  |
| decode-image/qr-unicode | zbar | 1764.754 | 1762.354 to 1781.239 | 1.1 % | 11 |  |
| decode-image/qr-unicode | gozxing-default | 390.106 | 388.019 to 395.550 | 1.9 % | 50 |  |
| decode-image/qr-unicode | gozxing-v3 | 385.196 | 384.261 to 390.521 | 1.6 % | 50 |  |
| decode-image/qr-unicode | go-qr-default | 128.748 | 128.389 to 129.673 | 1.0 % | 153 |  |
| decode-image/qr-unicode | go-qr-v3 | 123.013 | 122.263 to 123.306 | 0.8 % | 160 |  |
| encode/qr-wifi | featherqr-jit | 2.022 | 1.997 to 2.066 | 3.4 % | 9662 |  |
| encode/qr-wifi | featherqr-jit-noavx | 3.148 | 3.141 to 3.201 | 1.9 % | 6257 |  |
| encode/qr-wifi | featherqr-aot-default | 3.985 | 3.962 to 4.004 | 1.1 % | 4957 |  |
| encode/qr-wifi | featherqr-aot-v3 | 2.377 | 2.367 to 2.427 | 2.5 % | 8174 |  |
| encode/qr-wifi | fast_qr-default | 54.329 | 54.140 to 56.103 | 3.6 % | 354 |  |
| encode/qr-wifi | fast_qr-v3 | 52.279 | 52.004 to 54.119 | 4.0 % | 367 |  |
| encode/qr-wifi | zxingcpp-default | 94.116 | 91.616 to 94.961 | 3.6 % | 207 |  |
| encode/qr-wifi | zxingcpp-v3 | 94.094 | 94.055 to 94.447 | 0.4 % | 211 |  |
| encode/qr-wifi | zint-default | 46.165 | 46.042 to 46.430 | 0.8 % | 429 |  |
| encode/qr-wifi | zint-v3 | 45.576 | 45.409 to 45.834 | 0.9 % | 433 |  |
| encode/qr-wifi | zxingcpp-net | 90.202 | 88.062 to 90.837 | 3.1 % | 219 |  |
| encode/qr-wifi | zxingcpp-net-own | 89.927 | 87.640 to 90.066 | 2.7 % | 220 |  |
| encode/qr-wifi | zxing-net | 174.057 | 163.221 to 178.567 | 8.8 % | 110 |  |
| encode/qr-wifi | qrcoder | 45.047 | 43.514 to 45.173 | 3.7 % | 440 |  |
| encode/qr-wifi | qrcodegenerator | 5.530 | 5.460 to 5.680 | 4.0 % | 3497 |  |
| encode/qr-wifi | codeglyphx | 178.116 | 168.163 to 183.119 | 8.4 % | 107 |  |
| encode/qr-wifi | zxing-java | 97.541 | 92.725 to 98.099 | 5.5 % | 1008 |  |
| encode/qr-wifi | libqrencode | 43.555 | 43.467 to 43.643 | 0.4 % | 455 |  |
| encode/qr-wifi | qrcode-default | 335.719 | 334.662 to 337.165 | 0.7 % | 59 |  |
| encode/qr-wifi | qrcode-v3 | 334.288 | 330.274 to 336.305 | 1.8 % | 59 |  |
| encode/qr-wifi | gozxing-default | 240.009 | 238.181 to 246.712 | 3.6 % | 81 |  |
| encode/qr-wifi | gozxing-v3 | 248.866 | 246.866 to 253.553 | 2.7 % | 79 |  |
| encode/qr-wifi | go-qrcode-default | 288.694 | 285.006 to 289.522 | 1.6 % | 68 |  |
| encode/qr-wifi | go-qrcode-v3 | 274.365 | 272.312 to 276.722 | 1.6 % | 72 |  |
| encode/qr-wifi | go-qr-default | 23.252 | 23.189 to 23.737 | 2.4 % | 845 |  |
| encode/qr-wifi | go-qr-v3 | 22.542 | 22.304 to 22.556 | 1.1 % | 883 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.821 | 0.818 to 0.833 | 1.9 % | 23422 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.879 | 0.874 to 0.918 | 5.0 % | 21982 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.972 | 0.965 to 0.974 | 1.0 % | 20071 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.937 | 0.934 to 0.937 | 0.3 % | 20671 |  |
| decode-matrix/qr-wifi | rqrr-default | 172.465 | 171.908 to 173.467 | 0.9 % | 115 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 172.677 | 172.296 to 176.321 | 2.3 % | 113 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 10.869 | 10.859 to 10.891 | 0.3 % | 1828 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 9.738 | 9.705 to 9.772 | 0.7 % | 2033 |  |
| decode-matrix/qr-wifi | zxing-net | 10.489 | 10.301 to 10.560 | 2.5 % | 1892 |  |
| decode-matrix/qr-wifi | codeglyphx | 10.024 | 9.998 to 10.064 | 0.7 % | 1980 |  |
| decode-matrix/qr-wifi | zxing-java | 6.968 | 6.483 to 6.992 | 7.3 % | 13975 |  |
| decode-matrix/qr-wifi | quirc-default | 8.721 | 8.652 to 8.975 | 3.7 % | 2236 |  |
| decode-matrix/qr-wifi | quirc-v3 | 8.385 | 7.692 to 8.422 | 8.7 % | 2360 |  |
| decode-matrix/qr-wifi | gozxing-default | 15.100 | 15.043 to 15.299 | 1.7 % | 1276 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 14.132 | 14.044 to 14.215 | 1.2 % | 1406 |  |
| decode-image/qr-wifi | featherqr-jit | 27.077 | 26.809 to 27.328 | 1.9 % | 733 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 32.125 | 31.896 to 33.039 | 3.6 % | 604 |  |
| decode-image/qr-wifi | featherqr-aot-default | 36.246 | 36.102 to 36.450 | 1.0 % | 545 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 28.167 | 28.119 to 28.355 | 0.8 % | 701 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 27.297 | 26.872 to 27.530 | 2.4 % | 724 |  |
| decode-image/qr-wifi | rqrr-default | 5456.024 | 5436.357 to 5477.276 | 0.7 % | 3 |  |
| decode-image/qr-wifi | rqrr-v3 | 4004.815 | 3991.347 to 4017.562 | 0.7 % | 4 |  |
| decode-image/qr-wifi | zxingcpp-default | 99.424 | 99.196 to 100.926 | 1.7 % | 197 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 110.363 | 109.841 to 110.594 | 0.7 % | 178 |  |
| decode-image/qr-wifi | zxingcpp-net | 90.629 | 89.500 to 91.224 | 1.9 % | 219 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 106.329 | 105.273 to 107.260 | 1.9 % | 183 |  |
| decode-image/qr-wifi | zxing-net | 359.224 | 356.297 to 372.711 | 4.6 % | 51 |  |
| decode-image/qr-wifi | codeglyphx | 685.238 | 682.366 to 710.467 | 4.1 % | 28 |  |
| decode-image/qr-wifi | boofcv | 700.466 | 695.208 to 708.737 | 1.9 % | 133 |  |
| decode-image/qr-wifi | zxing-java | 164.134 | 163.380 to 166.041 | 1.6 % | 587 |  |
| decode-image/qr-wifi | quirc-default | 904.546 | 903.989 to 905.801 | 0.2 % | 21 |  |
| decode-image/qr-wifi | quirc-v3 | 695.352 | 692.670 to 697.030 | 0.6 % | 28 |  |
| decode-image/qr-wifi | zbar | 1450.388 | 1437.127 to 1457.916 | 1.4 % | 13 |  |
| decode-image/qr-wifi | gozxing-default | 309.129 | 306.238 to 309.720 | 1.1 % | 64 |  |
| decode-image/qr-wifi | gozxing-v3 | 305.485 | 304.837 to 307.839 | 1.0 % | 65 |  |
| decode-image/qr-wifi | go-qr-default | 107.912 | 107.436 to 108.036 | 0.6 % | 183 |  |
| decode-image/qr-wifi | go-qr-v3 | 102.331 | 101.816 to 102.631 | 0.8 % | 191 |  |
| encode/microqr-numeric | featherqr-jit | 0.246 | 0.244 to 0.250 | 2.5 % | 70077 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.334 | 0.317 to 0.344 | 8.0 % | 55301 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.370 | 0.366 to 0.371 | 1.4 % | 51462 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.315 | 0.314 to 0.317 | 1.0 % | 59751 |  |
| encode/microqr-numeric | zxingcpp-default | 7.300 | 7.221 to 7.374 | 2.1 % | 2699 |  |
| encode/microqr-numeric | zxingcpp-v3 | 7.518 | 7.447 to 7.678 | 3.1 % | 2633 |  |
| encode/microqr-numeric | zint-default | 2.546 | 2.544 to 2.566 | 0.9 % | 7730 |  |
| encode/microqr-numeric | zint-v3 | 2.536 | 2.526 to 2.547 | 0.8 % | 7757 |  |
| encode/microqr-numeric | zxingcpp-net | 8.394 | 8.394 to 8.490 | 1.2 % | 2330 |  |
| encode/microqr-numeric | zxingcpp-net-own | 7.611 | 7.557 to 7.679 | 1.6 % | 2565 |  |
| encode/microqr-numeric | qrcoder | 2.299 | 2.285 to 2.415 | 5.6 % | 8210 |  |
| encode/microqr-numeric | codeglyphx | 4.151 | 4.048 to 4.461 | 9.9 % | 4741 |  |
| encode/microqr-numeric | libqrencode | 1.643 | 1.637 to 1.788 | 9.2 % | 11001 |  |
| encode/microqr-numeric | qrcode-default | 3.691 | 3.666 to 3.753 | 2.4 % | 5336 |  |
| encode/microqr-numeric | qrcode-v3 | 3.499 | 3.477 to 3.631 | 4.4 % | 5419 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.340 | 0.332 to 0.353 | 6.3 % | 56839 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.365 | 0.352 to 0.373 | 5.8 % | 53743 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.386 | 0.385 to 0.389 | 0.9 % | 48579 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.372 | 0.371 to 0.373 | 0.6 % | 48639 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 2.750 | 2.731 to 2.836 | 3.8 % | 6982 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 2.655 | 2.618 to 2.750 | 5.0 % | 7221 |  |
| decode-matrix/microqr-numeric | codeglyphx | 2.086 | 2.081 to 2.132 | 2.5 % | 9281 |  |
| decode-image/microqr-numeric | featherqr-jit | 7.550 | 7.484 to 7.654 | 2.3 % | 2630 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 8.396 | 8.368 to 8.501 | 1.6 % | 2361 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 9.915 | 9.822 to 10.000 | 1.8 % | 1989 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 8.063 | 8.034 to 8.082 | 0.6 % | 2440 |  |
| decode-image/microqr-numeric | zxingcpp-default | 123.984 | 123.773 to 125.617 | 1.5 % | 158 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 120.956 | 120.006 to 122.047 | 1.7 % | 163 |  |
| decode-image/microqr-numeric | zxingcpp-net | 121.491 | 120.622 to 122.444 | 1.5 % | 162 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 127.820 | 127.549 to 128.696 | 0.9 % | 154 |  |
| decode-image/microqr-numeric | codeglyphx | 151.568 | 149.761 to 152.415 | 1.8 % | 122 |  |
| decode-image/microqr-numeric | boofcv | 233.073 | 230.905 to 241.789 | 4.7 % | 410 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.321 | 0.306 to 0.332 | 7.8 % | 56585 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.405 | 0.402 to 0.415 | 3.1 % | 44607 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.457 | 0.456 to 0.459 | 0.6 % | 42503 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.375 | 0.374 to 0.398 | 6.2 % | 47147 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 8.495 | 8.420 to 8.555 | 1.6 % | 2324 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 8.806 | 8.779 to 8.832 | 0.6 % | 2244 |  |
| encode/microqr-alphanumeric | zint-default | 3.052 | 3.043 to 3.115 | 2.3 % | 6371 |  |
| encode/microqr-alphanumeric | zint-v3 | 3.039 | 3.034 to 3.041 | 0.3 % | 6491 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 9.550 | 9.515 to 10.088 | 6.0 % | 1962 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 8.857 | 8.816 to 8.895 | 0.9 % | 2209 |  |
| encode/microqr-alphanumeric | qrcoder | 3.213 | 3.191 to 3.230 | 1.2 % | 6082 |  |
| encode/microqr-alphanumeric | codeglyphx | 5.984 | 5.927 to 6.151 | 3.8 % | 3363 |  |
| encode/microqr-alphanumeric | libqrencode | 2.262 | 2.250 to 2.284 | 1.5 % | 8635 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.460 | 0.450 to 0.463 | 2.8 % | 41745 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.524 | 0.506 to 0.526 | 3.8 % | 40287 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.501 | 0.500 to 0.502 | 0.5 % | 37861 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.501 | 0.500 to 0.503 | 0.5 % | 37060 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 4.145 | 4.110 to 4.185 | 1.8 % | 4751 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 3.880 | 3.840 to 3.924 | 2.2 % | 5081 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.588 | 2.545 to 2.718 | 6.7 % | 7311 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 9.938 | 9.826 to 9.959 | 1.3 % | 1998 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 10.758 | 10.612 to 10.775 | 1.5 % | 1846 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 12.563 | 12.430 to 12.609 | 1.4 % | 1573 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 10.879 | 10.834 to 10.907 | 0.7 % | 1823 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 134.612 | 134.400 to 135.387 | 0.7 % | 146 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 131.762 | 131.063 to 133.759 | 2.0 % | 150 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 129.782 | 129.654 to 129.995 | 0.3 % | 151 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 139.119 | 138.111 to 142.190 | 2.9 % | 142 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 200.073 | 199.556 to 202.898 | 1.7 % | 94 |  |
| decode-image/microqr-alphanumeric | boofcv | 288.420 | 286.313 to 289.396 | 1.1 % | 333 |  |
| encode/microqr-byte | featherqr-jit | 0.322 | 0.321 to 0.323 | 0.7 % | 56905 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.483 | 0.467 to 0.491 | 5.1 % | 39330 |  |
| encode/microqr-byte | featherqr-aot-default | 0.533 | 0.530 to 0.535 | 1.0 % | 36230 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.379 | 0.378 to 0.408 | 7.8 % | 46228 |  |
| encode/microqr-byte | zxingcpp-default | 9.070 | 9.044 to 9.096 | 0.6 % | 2175 |  |
| encode/microqr-byte | zxingcpp-v3 | 9.442 | 9.397 to 9.525 | 1.4 % | 2084 |  |
| encode/microqr-byte | zint-default | 3.236 | 3.234 to 3.250 | 0.5 % | 6095 |  |
| encode/microqr-byte | zint-v3 | 3.242 | 3.224 to 3.251 | 0.8 % | 6078 |  |
| encode/microqr-byte | zxingcpp-net | 10.152 | 10.115 to 10.285 | 1.7 % | 1925 |  |
| encode/microqr-byte | zxingcpp-net-own | 9.430 | 9.402 to 9.505 | 1.1 % | 2088 |  |
| encode/microqr-byte | qrcoder | 4.130 | 4.083 to 4.193 | 2.7 % | 4728 |  |
| encode/microqr-byte | codeglyphx | 7.640 | 7.509 to 8.176 | 8.7 % | 2458 |  |
| encode/microqr-byte | libqrencode | 2.976 | 2.963 to 2.985 | 0.8 % | 6641 |  |
| encode/microqr-byte | qrcode-default | 6.186 | 6.125 to 6.361 | 3.8 % | 3119 |  |
| encode/microqr-byte | qrcode-v3 | 5.816 | 5.732 to 6.064 | 5.7 % | 3272 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.564 | 0.557 to 0.572 | 2.8 % | 34950 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.592 | 0.586 to 0.594 | 1.3 % | 32751 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.624 | 0.623 to 0.626 | 0.4 % | 31107 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.619 | 0.618 to 0.628 | 1.5 % | 30779 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 4.188 | 4.176 to 4.213 | 0.9 % | 4708 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 3.930 | 3.900 to 3.945 | 1.1 % | 5015 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.768 | 3.725 to 3.808 | 2.2 % | 5210 |  |
| decode-image/microqr-byte | featherqr-jit | 9.301 | 9.268 to 9.385 | 1.3 % | 2129 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 10.491 | 10.359 to 10.596 | 2.3 % | 1855 |  |
| decode-image/microqr-byte | featherqr-aot-default | 12.310 | 12.249 to 12.331 | 0.7 % | 1617 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 9.772 | 9.758 to 9.839 | 0.8 % | 2017 |  |
| decode-image/microqr-byte | zxingcpp-default | 135.593 | 135.483 to 135.765 | 0.2 % | 146 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 132.501 | 132.399 to 133.756 | 1.0 % | 149 |  |
| decode-image/microqr-byte | zxingcpp-net | 130.027 | 129.724 to 130.308 | 0.4 % | 152 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 139.189 | 138.716 to 139.488 | 0.6 % | 141 |  |
| decode-image/microqr-byte | codeglyphx | 252.705 | 251.510 to 328.165 | 30.3 % | 60 |  |
| decode-image/microqr-byte | boofcv | 305.632 | 303.748 to 310.141 | 2.1 % | 312 |  |
| encode/rmqr-numeric | featherqr-jit | 0.313 | 0.298 to 0.321 | 7.2 % | 58334 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.308 | 0.306 to 0.318 | 4.1 % | 56227 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.361 | 0.358 to 0.362 | 1.3 % | 52224 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.324 | 0.322 to 0.337 | 4.4 % | 53645 |  |
| encode/rmqr-numeric | zxingcpp-default | 7.438 | 7.374 to 7.460 | 1.2 % | 2647 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 7.609 | 7.562 to 7.657 | 1.2 % | 2612 |  |
| encode/rmqr-numeric | zint-default | 2.304 | 2.278 to 2.312 | 1.5 % | 8491 |  |
| encode/rmqr-numeric | zint-v3 | 2.303 | 2.280 to 2.312 | 1.4 % | 8565 |  |
| encode/rmqr-numeric | zxingcpp-net | 8.537 | 8.494 to 9.148 | 7.7 % | 2170 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 7.753 | 7.687 to 7.853 | 2.1 % | 2515 |  |
| encode/rmqr-numeric | codeglyphx | 2.286 | 2.276 to 2.325 | 2.1 % | 8435 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.253 | 0.245 to 0.266 | 8.2 % | 64222 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.314 | 0.294 to 0.324 | 9.6 % | 58814 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.343 | 0.343 to 0.344 | 0.5 % | 52852 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.312 | 0.310 to 0.318 | 2.5 % | 59788 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 3.824 | 3.820 to 3.894 | 1.9 % | 5092 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 3.551 | 3.517 to 3.676 | 4.5 % | 5422 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.330 | 3.283 to 3.339 | 1.7 % | 5915 |  |
| decode-image/rmqr-numeric | featherqr-jit | 9.065 | 8.918 to 9.118 | 2.2 % | 2159 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 10.772 | 10.653 to 10.851 | 1.8 % | 1839 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 12.815 | 12.806 to 12.830 | 0.2 % | 1551 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 9.920 | 9.871 to 10.083 | 2.1 % | 1999 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 151.000 | 150.621 to 152.199 | 1.0 % | 131 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 146.748 | 146.499 to 147.755 | 0.9 % | 134 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 145.305 | 144.161 to 145.689 | 1.1 % | 136 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 155.400 | 154.876 to 155.566 | 0.4 % | 126 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.536 | 0.517 to 0.548 | 5.9 % | 34097 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.569 | 0.561 to 0.571 | 1.8 % | 33475 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.605 | 0.604 to 0.605 | 0.3 % | 31153 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.539 | 0.535 to 0.548 | 2.5 % | 34341 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 14.405 | 14.348 to 14.414 | 0.5 % | 1380 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 14.493 | 14.454 to 14.522 | 0.5 % | 1372 |  |
| encode/rmqr-alphanumeric | zint-default | 5.867 | 5.845 to 5.918 | 1.2 % | 3363 |  |
| encode/rmqr-alphanumeric | zint-v3 | 5.721 | 5.695 to 5.770 | 1.3 % | 3451 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 15.360 | 15.320 to 15.544 | 1.5 % | 1276 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 14.739 | 14.713 to 14.828 | 0.8 % | 1342 |  |
| encode/rmqr-alphanumeric | codeglyphx | 5.765 | 5.743 to 5.840 | 1.7 % | 3417 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.479 | 0.462 to 0.482 | 4.1 % | 36623 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.520 | 0.506 to 0.537 | 6.0 % | 32924 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.605 | 0.602 to 0.608 | 1.0 % | 31722 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.534 | 0.532 to 0.548 | 3.0 % | 35216 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 8.224 | 8.197 to 8.263 | 0.8 % | 2411 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 7.950 | 7.946 to 7.969 | 0.3 % | 2481 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 9.191 | 9.132 to 9.224 | 1.0 % | 2157 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.793 | 14.714 to 15.651 | 6.3 % | 1273 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 18.156 | 17.944 to 18.705 | 4.2 % | 1067 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 21.646 | 21.586 to 21.785 | 0.9 % | 911 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 16.556 | 16.524 to 16.706 | 1.1 % | 1183 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 299.835 | 299.578 to 300.820 | 0.4 % | 66 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 293.778 | 291.734 to 294.574 | 1.0 % | 67 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 284.739 | 282.292 to 286.281 | 1.4 % | 69 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 307.730 | 307.296 to 308.974 | 0.5 % | 64 |  |
| encode/rmqr-byte | featherqr-jit | 1.750 | 1.742 to 1.892 | 8.6 % | 10368 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 2.088 | 1.992 to 2.108 | 5.6 % | 9301 |  |
| encode/rmqr-byte | featherqr-aot-default | 2.166 | 2.157 to 2.170 | 0.6 % | 9072 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 1.853 | 1.827 to 1.882 | 2.9 % | 10492 |  |
| encode/rmqr-byte | zxingcpp-default | 42.646 | 42.557 to 42.816 | 0.6 % | 465 |  |
| encode/rmqr-byte | zxingcpp-v3 | 42.600 | 42.591 to 42.697 | 0.2 % | 464 |  |
| encode/rmqr-byte | zint-default | 20.557 | 20.518 to 20.566 | 0.2 % | 964 |  |
| encode/rmqr-byte | zint-v3 | 19.881 | 19.698 to 19.987 | 1.5 % | 998 |  |
| encode/rmqr-byte | zxingcpp-net | 44.402 | 44.207 to 44.483 | 0.6 % | 438 |  |
| encode/rmqr-byte | zxingcpp-net-own | 43.129 | 43.060 to 47.120 | 9.4 % | 443 |  |
| encode/rmqr-byte | codeglyphx | 21.742 | 21.385 to 21.857 | 2.2 % | 907 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.390 | 1.381 to 1.464 | 6.0 % | 13358 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.601 | 1.592 to 1.635 | 2.6 % | 11570 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.761 | 1.759 to 1.763 | 0.3 % | 11185 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 1.544 | 1.535 to 1.553 | 1.2 % | 12545 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 28.793 | 28.750 to 28.954 | 0.7 % | 689 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 29.559 | 29.533 to 29.622 | 0.3 % | 670 |  |
| decode-matrix/rmqr-byte | codeglyphx | 38.258 | 38.083 to 38.429 | 0.9 % | 522 |  |
| decode-image/rmqr-byte | featherqr-jit | 41.025 | 40.681 to 41.843 | 2.8 % | 475 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 51.303 | 50.717 to 51.686 | 1.9 % | 386 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 60.951 | 60.274 to 61.058 | 1.3 % | 324 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 44.969 | 44.731 to 45.531 | 1.8 % | 434 |  |
| decode-image/rmqr-byte | zxingcpp-default | 651.522 | 650.025 to 657.794 | 1.2 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 649.365 | 647.072 to 651.980 | 0.8 % | 30 |  |
| decode-image/rmqr-byte | zxingcpp-net | 597.080 | 593.155 to 600.607 | 1.2 % | 33 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 672.709 | 669.556 to 678.161 | 1.3 % | 29 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.321 (1.00) | 2.010 (1.52) | 2.604 (1.97) | 1.722 (1.30) | 35.417 (26.81) | 33.947 (25.70) | 47.753 (36.15) | 47.857 (36.23) | 23.787 (18.01) | 23.474 (17.77) | 45.974 (34.80) | 45.629 (34.54) | 52.594 (39.81) | 21.670 (16.40) | 4.250 (3.22) | 76.099 (57.60) | 44.910 (34.00) | 22.536 (17.06) | 139.443 (105.55) | 139.512 (105.61) | 67.820 (51.34) | 72.660 (55.00) | 98.256 (74.38) | 96.572 (73.10) | 16.158 (12.23) | 15.421 (11.67) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.519 (1.00) | 0.560 (1.08) | 0.636 (1.23) | 0.595 (1.15) |  |  | 6.048 (11.65) | 4.982 (9.60) |  |  |  |  | 3.097 (5.97) |  |  | 4.083 (7.87) | 2.011 (3.87) |  |  |  | 4.917 (9.47) | 4.994 (9.62) |  |  |  |  | 37.375 (72.01) | 37.458 (72.17) | 3.008 (5.80) | 3.109 (5.99) |  |  |  |
| decode-image/qr-numeric | 20.219 (1.00) | 23.026 (1.14) | 25.610 (1.27) | 20.465 (1.01) |  |  | 100.251 (4.96) | 105.141 (5.20) |  |  | 95.633 (4.73) | 105.006 (5.19) | 221.835 (10.97) |  |  | 412.960 (20.42) | 100.481 (4.97) |  |  |  | 178.648 (8.84) | 177.937 (8.80) |  |  | 69.319 (3.43) | 64.971 (3.21) | 4015.569 (198.60) | 2856.364 (141.27) | 668.798 (33.08) | 501.169 (24.79) | 20.128 (1.00) | 501.556 (24.81) | 856.776 (42.37) |
| encode/qr-alphanumeric | 1.700 (1.00) | 2.678 (1.57) | 3.445 (2.03) | 2.019 (1.19) | 43.516 (25.60) | 41.848 (24.61) | 68.076 (40.04) | 68.181 (40.10) | 33.634 (19.78) | 33.385 (19.64) | 65.553 (38.56) | 65.093 (38.29) | 79.466 (46.74) | 31.934 (18.78) | 5.018 (2.95) | 95.842 (56.37) | 66.041 (38.84) | 31.968 (18.80) | 230.967 (135.85) | 230.909 (135.82) | 132.376 (77.86) | 140.282 (82.51) | 161.250 (94.84) | 154.950 (91.14) | 19.893 (11.70) | 18.874 (11.10) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.669 (1.00) | 0.716 (1.07) | 0.785 (1.17) | 0.769 (1.15) |  |  | 8.278 (12.38) | 7.032 (10.51) |  |  |  |  | 5.374 (8.04) |  |  | 6.111 (9.14) | 3.457 (5.17) |  |  |  | 7.926 (11.85) | 7.999 (11.96) |  |  |  |  | 77.935 (116.54) | 78.231 (116.98) | 5.557 (8.31) | 5.392 (8.06) |  |  |  |
| decode-image/qr-alphanumeric | 24.732 (1.00) | 29.009 (1.17) | 32.154 (1.30) | 25.557 (1.03) |  |  | 80.428 (3.25) | 88.843 (3.59) |  |  | 73.665 (2.98) | 85.068 (3.44) | 294.903 (11.92) |  |  | 537.689 (21.74) | 131.319 (5.31) |  |  |  | 242.824 (9.82) | 243.677 (9.85) |  |  | 86.974 (3.52) | 82.259 (3.33) | 4960.368 (200.57) | 3557.359 (143.84) | 831.428 (33.62) | 628.625 (25.42) | 24.551 (0.99) | 610.812 (24.70) | 1119.008 (45.25) |
| encode/qr-url | 2.121 (1.00) | 3.249 (1.53) | 4.148 (1.96) | 2.625 (1.24) | 55.017 (25.94) | 53.685 (25.32) | 94.662 (44.64) | 94.305 (44.47) | 46.854 (22.09) | 46.226 (21.80) | 88.432 (41.70) | 88.191 (41.59) | 172.909 (81.54) | 45.256 (21.34) | 5.396 (2.54) | 176.667 (83.31) | 92.782 (43.75) | 43.521 (20.52) | 334.408 (157.69) | 336.338 (158.60) | 239.465 (112.92) | 249.536 (117.67) | 284.910 (134.35) | 273.064 (128.76) | 23.964 (11.30) | 23.014 (10.85) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.793 (1.00) | 0.852 (1.07) | 0.960 (1.21) | 0.907 (1.14) |  |  | 10.940 (13.79) | 9.762 (12.31) |  |  |  |  | 10.314 (13.00) |  |  | 11.042 (13.92) | 7.023 (8.85) |  |  |  | 14.083 (17.75) | 14.033 (17.69) |  |  |  |  | 173.179 (218.32) | 173.121 (218.25) | 7.847 (9.89) | 7.693 (9.70) |  |  |  |
| decode-image/qr-url | 28.948 (1.00) | 34.032 (1.18) | 38.614 (1.33) | 30.238 (1.04) |  |  | 96.905 (3.35) | 107.447 (3.71) |  |  | 88.206 (3.05) | 103.390 (3.57) | 364.614 (12.60) |  |  | 684.493 (23.65) | 166.980 (5.77) |  |  |  | 309.239 (10.68) | 310.138 (10.71) |  |  | 107.877 (3.73) | 101.908 (3.52) | 5467.435 (188.87) | 4023.782 (139.00) | 918.645 (31.73) | 710.430 (24.54) | 28.830 (1.00) | 689.025 (23.80) | 1408.634 (48.66) |
| encode/qr-unicode | 2.216 (1.00) | 3.735 (1.69) | 4.650 (2.10) | 2.726 (1.23) | 67.920 (30.65) | 66.796 (30.14) | 185.146 (83.54) | 184.854 (83.41) | 67.575 (30.49) | 64.986 (29.32) | rejected | rejected | 271.556 (122.53) | 61.109 (27.57) | 6.525 (2.94) | 243.479 (109.86) | 184.027 (83.03) | 58.418 (26.36) | rejected | rejected | 367.238 (165.70) | 374.221 (168.85) | 539.486 (243.42) | 497.077 (224.28) | 28.585 (12.90) | 27.614 (12.46) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 1.135 (1.00) | 1.186 (1.04) | 1.337 (1.18) | 1.241 (1.09) |  |  | 14.603 (12.87) | 13.441 (11.84) |  |  |  |  | 17.773 (15.66) |  |  | 16.234 (14.30) | 10.946 (9.64) |  |  |  | 24.034 (21.18) | 22.554 (19.87) |  |  |  |  | 320.759 (282.62) | 320.918 (282.76) | 12.837 (11.31) | 12.461 (10.98) |  |  |  |
| decode-image/qr-unicode | 32.053 (1.00) | 38.399 (1.20) | 43.347 (1.35) | 33.130 (1.03) |  |  | 118.570 (3.70) | 131.706 (4.11) |  |  | 106.571 (3.32) | 126.733 (3.95) | 469.582 (14.65) |  |  | 864.210 (26.96) | 207.364 (6.47) |  |  |  | 390.106 (12.17) | 385.196 (12.02) |  |  | 128.748 (4.02) | 123.013 (3.84) | 6000.355 (187.20) | 4497.256 (140.31) | 981.494 (30.62) | 763.306 (23.81) | 32.117 (1.00) | 807.165 (25.18) | 1764.754 (55.06) |
| encode/qr-wifi | 2.022 (1.00) | 3.148 (1.56) | 3.985 (1.97) | 2.377 (1.18) | 54.329 (26.87) | 52.279 (25.86) | 94.116 (46.55) | 94.094 (46.54) | 46.165 (22.84) | 45.576 (22.54) | 90.202 (44.62) | 89.927 (44.48) | 174.057 (86.10) | 45.047 (22.28) | 5.530 (2.74) | 178.116 (88.10) | 97.541 (48.25) | 43.555 (21.54) | 335.719 (166.06) | 334.288 (165.36) | 240.009 (118.72) | 248.866 (123.10) | 288.694 (142.80) | 274.365 (135.71) | 23.252 (11.50) | 22.542 (11.15) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.821 (1.00) | 0.879 (1.07) | 0.972 (1.18) | 0.937 (1.14) |  |  | 10.869 (13.24) | 9.738 (11.86) |  |  |  |  | 10.489 (12.77) |  |  | 10.024 (12.21) | 6.968 (8.49) |  |  |  | 15.100 (18.39) | 14.132 (17.21) |  |  |  |  | 172.465 (210.02) | 172.677 (210.28) | 8.721 (10.62) | 8.385 (10.21) |  |  |  |
| decode-image/qr-wifi | 27.077 (1.00) | 32.125 (1.19) | 36.246 (1.34) | 28.167 (1.04) |  |  | 99.424 (3.67) | 110.363 (4.08) |  |  | 90.629 (3.35) | 106.329 (3.93) | 359.224 (13.27) |  |  | 685.238 (25.31) | 164.134 (6.06) |  |  |  | 309.129 (11.42) | 305.485 (11.28) |  |  | 107.912 (3.99) | 102.331 (3.78) | 5456.024 (201.50) | 4004.815 (147.91) | 904.546 (33.41) | 695.352 (25.68) | 27.297 (1.01) | 700.466 (25.87) | 1450.388 (53.57) |
| encode/microqr-numeric | 0.246 (1.00) | 0.334 (1.36) | 0.370 (1.50) | 0.315 (1.28) |  |  | 7.300 (29.62) | 7.518 (30.50) | 2.546 (10.33) | 2.536 (10.29) | 8.394 (34.06) | 7.611 (30.88) |  | 2.299 (9.33) |  | 4.151 (16.84) |  | 1.643 (6.67) | 3.691 (14.97) | 3.499 (14.20) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.340 (1.00) | 0.365 (1.07) | 0.386 (1.13) | 0.372 (1.09) |  |  | 2.750 (8.08) | 2.655 (7.80) |  |  |  |  |  |  |  | 2.086 (6.13) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 7.550 (1.00) | 8.396 (1.11) | 9.915 (1.31) | 8.063 (1.07) |  |  | 123.984 (16.42) | 120.956 (16.02) |  |  | 121.491 (16.09) | 127.820 (16.93) |  |  |  | 151.568 (20.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 233.073 (30.87) |  |
| encode/microqr-alphanumeric | 0.321 (1.00) | 0.405 (1.26) | 0.457 (1.42) | 0.375 (1.17) |  |  | 8.495 (26.48) | 8.806 (27.45) | 3.052 (9.51) | 3.039 (9.47) | 9.550 (29.76) | 8.857 (27.61) |  | 3.213 (10.02) |  | 5.984 (18.65) |  | 2.262 (7.05) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.460 (1.00) | 0.524 (1.14) | 0.501 (1.09) | 0.501 (1.09) |  |  | 4.145 (9.02) | 3.880 (8.44) |  |  |  |  |  |  |  | 2.588 (5.63) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 9.938 (1.00) | 10.758 (1.08) | 12.563 (1.26) | 10.879 (1.09) |  |  | 134.612 (13.55) | 131.762 (13.26) |  |  | 129.782 (13.06) | 139.119 (14.00) |  |  |  | 200.073 (20.13) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 288.420 (29.02) |  |
| encode/microqr-byte | 0.322 (1.00) | 0.483 (1.50) | 0.533 (1.66) | 0.379 (1.18) |  |  | 9.070 (28.20) | 9.442 (29.36) | 3.236 (10.06) | 3.242 (10.08) | 10.152 (31.56) | 9.430 (29.32) |  | 4.130 (12.84) |  | 7.640 (23.75) |  | 2.976 (9.25) | 6.186 (19.23) | 5.816 (18.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.564 (1.00) | 0.592 (1.05) | 0.624 (1.11) | 0.619 (1.10) |  |  | 4.188 (7.43) | 3.930 (6.97) |  |  |  |  |  |  |  | 3.768 (6.68) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 9.301 (1.00) | 10.491 (1.13) | 12.310 (1.32) | 9.772 (1.05) |  |  | 135.593 (14.58) | 132.501 (14.25) |  |  | 130.027 (13.98) | 139.189 (14.96) |  |  |  | 252.705 (27.17) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 305.632 (32.86) |  |
| encode/rmqr-numeric | 0.313 (1.00) | 0.308 (0.98) | 0.361 (1.16) | 0.324 (1.04) |  |  | 7.438 (23.79) | 7.609 (24.34) | 2.304 (7.37) | 2.303 (7.37) | 8.537 (27.31) | 7.753 (24.80) |  |  |  | 2.286 (7.31) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.253 (1.00) | 0.314 (1.24) | 0.343 (1.36) | 0.312 (1.23) |  |  | 3.824 (15.10) | 3.551 (14.02) |  |  |  |  |  |  |  | 3.330 (13.15) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 9.065 (1.00) | 10.772 (1.19) | 12.815 (1.41) | 9.920 (1.09) |  |  | 151.000 (16.66) | 146.748 (16.19) |  |  | 145.305 (16.03) | 155.400 (17.14) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.536 (1.00) | 0.569 (1.06) | 0.605 (1.13) | 0.539 (1.01) |  |  | 14.405 (26.85) | 14.493 (27.02) | 5.867 (10.94) | 5.721 (10.67) | 15.360 (28.63) | 14.739 (27.48) |  |  |  | 5.765 (10.75) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.479 (1.00) | 0.520 (1.09) | 0.605 (1.26) | 0.534 (1.11) |  |  | 8.224 (17.16) | 7.950 (16.59) |  |  |  |  |  |  |  | 9.191 (19.18) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.793 (1.00) | 18.156 (1.23) | 21.646 (1.46) | 16.556 (1.12) |  |  | 299.835 (20.27) | 293.778 (19.86) |  |  | 284.739 (19.25) | 307.730 (20.80) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.750 (1.00) | 2.088 (1.19) | 2.166 (1.24) | 1.853 (1.06) |  |  | 42.646 (24.36) | 42.600 (24.34) | 20.557 (11.74) | 19.881 (11.36) | 44.402 (25.37) | 43.129 (24.64) |  |  |  | 21.742 (12.42) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.390 (1.00) | 1.601 (1.15) | 1.761 (1.27) | 1.544 (1.11) |  |  | 28.793 (20.72) | 29.559 (21.27) |  |  |  |  |  |  |  | 38.258 (27.53) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 41.025 (1.00) | 51.303 (1.25) | 60.951 (1.49) | 44.969 (1.10) |  |  | 651.522 (15.88) | 649.365 (15.83) |  |  | 597.080 (14.55) | 672.709 (16.40) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
