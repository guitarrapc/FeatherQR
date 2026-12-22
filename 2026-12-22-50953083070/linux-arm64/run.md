5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| featherqr-aot-default | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-arm64 | nativeaot default | vector128 vectorByteCount=16 advSimd dp |
| fast_qr-default | fast_qr 0.14.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| zxingcpp-default | zxing-cpp 3.2.0 | g++ 13.3.0 | default |  |
| zint-default | libzint 2.16.0 | g++ 13.3.0 | default |  |
| zxingcpp-net | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-arm64 | jit |  |
| zxingcpp-net-own | ZXingCpp 0.5.4+f66b8ab4909e2ce33a1dc68add372e8d2ef99007 | .NET 10.0.15 linux-arm64 | jit |  |
| zxing-net | ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | .NET 10.0.15 linux-arm64 | jit |  |
| qrcoder | QRCoder 1.9.0+9bfb5c881abce1ea64145ac14195929468c7fbdd | .NET 10.0.15 linux-arm64 | jit |  |
| qrcodegenerator | Net.Codecrete.QrCodeGenerator 3.2.1+6d9546ee4c8fd514e9aa4a5a65ea7133ab9c19e4 | .NET 10.0.15 linux-arm64 | jit |  |
| codeglyphx | CodeGlyphX 3.1.0+fdfaacde2c0f30d2b62351fe739a3163e0995671 | .NET 10.0.15 linux-arm64 | jit |  |
| zxing-java | ZXing 3.5.4 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| libqrencode | libqrencode 4.1.1 | g++ 13.3.0 | Ubuntu libqrencode4 4.1.1-1build2 |  |
| qrcode-default | qrcode 0.15.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| gozxing-default | gozxing 0.1.1 | go1.27.4 | default |  |
| go-qrcode-default | go-qrcode 0.0.0-20200617195104-da1b6568686e | go1.27.4 | default |  |
| go-qr-default | go-qr 2.7.0 | go1.27.4 | default |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| featherqr-jit-fast | FeatherQR Fast 2.0.0-rc.3 | .NET 10.0.15 linux-arm64 | jit | vector128 vectorByteCount=16 advSimd dp |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 1.706 | 1.704 to 1.712 | 0.4 % | 11406 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.711 | 1.705 to 1.714 | 0.5 % | 11440 |  |
| encode/qr-numeric | featherqr-aot-default | 1.784 | 1.780 to 1.789 | 0.5 % | 10980 |  |
| encode/qr-numeric | fast_qr-default | 30.603 | 30.455 to 30.691 | 0.8 % | 651 |  |
| encode/qr-numeric | zxingcpp-default | 40.682 | 40.410 to 40.825 | 1.0 % | 487 |  |
| encode/qr-numeric | zint-default | 18.993 | 18.738 to 19.041 | 1.6 % | 1035 |  |
| encode/qr-numeric | zxingcpp-net | 39.581 | 39.401 to 39.826 | 1.1 % | 499 |  |
| encode/qr-numeric | zxingcpp-net-own | 39.657 | 39.540 to 39.828 | 0.7 % | 498 |  |
| encode/qr-numeric | zxing-net | 55.450 | 54.211 to 55.826 | 2.9 % | 357 |  |
| encode/qr-numeric | qrcoder | 30.879 | 30.609 to 31.188 | 1.9 % | 629 |  |
| encode/qr-numeric | qrcodegenerator | 4.494 | 4.486 to 4.500 | 0.3 % | 4395 |  |
| encode/qr-numeric | codeglyphx | 70.411 | 69.562 to 71.374 | 2.6 % | 279 |  |
| encode/qr-numeric | zxing-java | 37.949 | 36.954 to 38.863 | 5.0 % | 2569 |  |
| encode/qr-numeric | libqrencode | 17.435 | 17.413 to 17.526 | 0.6 % | 1138 |  |
| encode/qr-numeric | qrcode-default | 149.935 | 149.482 to 150.145 | 0.4 % | 133 |  |
| encode/qr-numeric | gozxing-default | 73.527 | 72.862 to 75.189 | 3.2 % | 264 |  |
| encode/qr-numeric | go-qrcode-default | 95.274 | 92.201 to 98.533 | 6.6 % | 206 |  |
| encode/qr-numeric | go-qr-default | 12.636 | 12.488 to 12.726 | 1.9 % | 1568 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.455 | 0.448 to 0.456 | 1.7 % | 40729 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.449 | 0.448 to 0.450 | 0.3 % | 41146 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.472 | 0.471 to 0.472 | 0.3 % | 39152 |  |
| decode-matrix/qr-numeric | rqrr-default | 22.594 | 22.580 to 22.604 | 0.1 % | 883 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.848 | 3.843 to 3.862 | 0.5 % | 5137 |  |
| decode-matrix/qr-numeric | zxing-net | 2.322 | 2.315 to 2.366 | 2.2 % | 8285 |  |
| decode-matrix/qr-numeric | codeglyphx | 3.374 | 3.363 to 3.394 | 0.9 % | 5754 |  |
| decode-matrix/qr-numeric | zxing-java | 2.160 | 2.152 to 2.171 | 0.9 % | 45377 |  |
| decode-matrix/qr-numeric | quirc-default | 1.645 | 1.643 to 1.663 | 1.2 % | 11786 |  |
| decode-matrix/qr-numeric | gozxing-default | 3.935 | 3.761 to 3.978 | 5.5 % | 5054 |  |
| decode-image/qr-numeric | featherqr-jit | 18.169 | 18.004 to 18.216 | 1.2 % | 1096 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 18.070 | 17.897 to 18.493 | 3.3 % | 1095 |  |
| decode-image/qr-numeric | featherqr-aot-default | 19.486 | 19.437 to 19.505 | 0.3 % | 1023 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 18.219 | 18.010 to 18.265 | 1.4 % | 1092 |  |
| decode-image/qr-numeric | rqrr-default | 2027.449 | 2026.814 to 2028.055 | 0.1 % | 9 |  |
| decode-image/qr-numeric | zxingcpp-default | 77.566 | 77.414 to 77.834 | 0.5 % | 256 |  |
| decode-image/qr-numeric | zxingcpp-net | 81.254 | 80.805 to 81.511 | 0.9 % | 244 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 81.068 | 80.785 to 81.591 | 1.0 % | 244 |  |
| decode-image/qr-numeric | zxing-net | 177.044 | 174.001 to 185.616 | 6.6 % | 106 |  |
| decode-image/qr-numeric | codeglyphx | 341.033 | 340.200 to 365.369 | 7.4 % | 54 |  |
| decode-image/qr-numeric | boofcv | 422.022 | 415.775 to 425.058 | 2.2 % | 230 |  |
| decode-image/qr-numeric | zxing-java | 133.733 | 130.767 to 135.514 | 3.6 % | 752 |  |
| decode-image/qr-numeric | quirc-default | 475.601 | 475.540 to 475.682 | 0.0 % | 42 |  |
| decode-image/qr-numeric | zbar | 698.733 | 696.731 to 702.555 | 0.8 % | 28 |  |
| decode-image/qr-numeric | gozxing-default | 171.481 | 171.264 to 171.800 | 0.3 % | 116 |  |
| decode-image/qr-numeric | go-qr-default | 69.823 | 69.797 to 69.880 | 0.1 % | 285 |  |
| encode/qr-alphanumeric | featherqr-jit | 2.266 | 2.261 to 2.271 | 0.4 % | 8675 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 2.258 | 2.254 to 2.262 | 0.4 % | 8647 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.340 | 2.338 to 2.354 | 0.7 % | 8374 |  |
| encode/qr-alphanumeric | fast_qr-default | 40.980 | 40.909 to 41.029 | 0.3 % | 486 |  |
| encode/qr-alphanumeric | zxingcpp-default | 67.220 | 66.927 to 67.574 | 1.0 % | 294 |  |
| encode/qr-alphanumeric | zint-default | 40.049 | 39.451 to 40.395 | 2.4 % | 492 |  |
| encode/qr-alphanumeric | zxingcpp-net | 69.119 | 68.802 to 69.541 | 1.1 % | 286 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 69.334 | 68.822 to 69.588 | 1.1 % | 285 |  |
| encode/qr-alphanumeric | zxing-net | 106.420 | 106.245 to 107.763 | 1.4 % | 183 |  |
| encode/qr-alphanumeric | qrcoder | 62.439 | 62.110 to 64.118 | 3.2 % | 310 |  |
| encode/qr-alphanumeric | qrcodegenerator | 5.684 | 5.677 to 5.691 | 0.3 % | 3483 |  |
| encode/qr-alphanumeric | codeglyphx | 111.204 | 109.316 to 111.372 | 1.8 % | 175 |  |
| encode/qr-alphanumeric | zxing-java | 78.738 | 77.688 to 78.746 | 1.3 % | 1265 |  |
| encode/qr-alphanumeric | libqrencode | 25.807 | 25.699 to 25.884 | 0.7 % | 768 |  |
| encode/qr-alphanumeric | qrcode-default | 231.812 | 231.455 to 232.207 | 0.3 % | 86 |  |
| encode/qr-alphanumeric | gozxing-default | 139.046 | 134.858 to 139.581 | 3.4 % | 143 |  |
| encode/qr-alphanumeric | go-qrcode-default | 175.286 | 164.443 to 176.867 | 7.1 % | 114 |  |
| encode/qr-alphanumeric | go-qr-default | 15.302 | 15.261 to 15.565 | 2.0 % | 1263 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.574 | 0.572 to 0.576 | 0.7 % | 32777 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.572 | 0.569 to 0.575 | 1.1 % | 32808 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.602 | 0.602 to 0.604 | 0.4 % | 31135 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 47.825 | 47.792 to 47.896 | 0.2 % | 417 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 5.555 | 5.547 to 5.572 | 0.5 % | 3569 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 4.026 | 4.010 to 4.074 | 1.6 % | 4812 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 5.005 | 4.997 to 5.009 | 0.2 % | 3917 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 4.070 | 4.022 to 4.087 | 1.6 % | 24250 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 3.665 | 3.642 to 3.684 | 1.1 % | 5375 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 6.271 | 6.108 to 6.293 | 3.0 % | 3154 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 22.638 | 22.544 to 22.791 | 1.1 % | 881 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 22.492 | 22.466 to 22.751 | 1.3 % | 882 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 24.846 | 24.815 to 24.916 | 0.4 % | 801 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 22.603 | 22.440 to 22.744 | 1.3 % | 880 |  |
| decode-image/qr-alphanumeric | rqrr-default | 2519.687 | 2519.123 to 2520.961 | 0.1 % | 7 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 63.159 | 62.988 to 63.642 | 1.0 % | 313 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 67.182 | 66.852 to 67.758 | 1.3 % | 293 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 67.267 | 67.089 to 67.601 | 0.8 % | 295 |  |
| decode-image/qr-alphanumeric | zxing-net | 233.626 | 229.553 to 235.009 | 2.3 % | 84 |  |
| decode-image/qr-alphanumeric | codeglyphx | 447.328 | 445.342 to 486.823 | 9.3 % | 41 |  |
| decode-image/qr-alphanumeric | boofcv | 507.637 | 495.179 to 527.562 | 6.4 % | 191 |  |
| decode-image/qr-alphanumeric | zxing-java | 174.662 | 172.953 to 190.500 | 10.0 % | 532 |  |
| decode-image/qr-alphanumeric | quirc-default | 590.146 | 590.105 to 590.410 | 0.1 % | 33 |  |
| decode-image/qr-alphanumeric | zbar | 920.567 | 917.020 to 920.936 | 0.4 % | 21 |  |
| decode-image/qr-alphanumeric | gozxing-default | 226.416 | 225.850 to 226.672 | 0.4 % | 88 |  |
| decode-image/qr-alphanumeric | go-qr-default | 84.519 | 84.475 to 84.644 | 0.2 % | 235 |  |
| encode/qr-url | featherqr-jit | 2.821 | 2.814 to 2.822 | 0.3 % | 6999 |  |
| encode/qr-url | featherqr-jit-noavx | 2.816 | 2.813 to 2.825 | 0.4 % | 7003 |  |
| encode/qr-url | featherqr-aot-default | 2.868 | 2.862 to 2.877 | 0.5 % | 6868 |  |
| encode/qr-url | fast_qr-default | 53.423 | 53.398 to 53.475 | 0.1 % | 373 |  |
| encode/qr-url | zxingcpp-default | 100.741 | 100.542 to 101.384 | 0.8 % | 197 |  |
| encode/qr-url | zint-default | 65.423 | 65.318 to 65.750 | 0.7 % | 304 |  |
| encode/qr-url | zxingcpp-net | 103.409 | 103.152 to 103.686 | 0.5 % | 192 |  |
| encode/qr-url | zxingcpp-net-own | 103.525 | 103.375 to 104.133 | 0.7 % | 191 |  |
| encode/qr-url | zxing-net | 168.986 | 165.107 to 169.341 | 2.5 % | 116 |  |
| encode/qr-url | qrcoder | 103.158 | 101.747 to 104.900 | 3.1 % | 188 |  |
| encode/qr-url | qrcodegenerator | 5.944 | 5.926 to 5.952 | 0.4 % | 3330 |  |
| encode/qr-url | codeglyphx | 155.408 | 154.498 to 159.562 | 3.3 % | 122 |  |
| encode/qr-url | zxing-java | 122.772 | 122.262 to 124.008 | 1.4 % | 806 |  |
| encode/qr-url | libqrencode | 38.623 | 38.434 to 38.835 | 1.0 % | 512 |  |
| encode/qr-url | qrcode-default | 328.469 | 327.969 to 329.162 | 0.4 % | 60 |  |
| encode/qr-url | gozxing-default | 219.209 | 218.387 to 220.572 | 1.0 % | 90 |  |
| encode/qr-url | go-qrcode-default | 297.183 | 270.181 to 312.463 | 14.2 % | 65 |  |
| encode/qr-url | go-qr-default | 19.395 | 19.352 to 19.596 | 1.3 % | 1010 |  |
| decode-matrix/qr-url | featherqr-jit | 0.685 | 0.679 to 0.688 | 1.3 % | 27543 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.686 | 0.683 to 0.695 | 1.7 % | 27317 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.742 | 0.739 to 0.743 | 0.6 % | 25649 |  |
| decode-matrix/qr-url | rqrr-default | 104.898 | 104.852 to 104.957 | 0.1 % | 190 |  |
| decode-matrix/qr-url | zxingcpp-default | 7.941 | 7.935 to 7.942 | 0.1 % | 2507 |  |
| decode-matrix/qr-url | zxing-net | 7.620 | 7.615 to 7.710 | 1.3 % | 2557 |  |
| decode-matrix/qr-url | codeglyphx | 9.006 | 9.002 to 9.020 | 0.2 % | 2194 |  |
| decode-matrix/qr-url | zxing-java | 8.168 | 8.149 to 8.178 | 0.4 % | 11917 |  |
| decode-matrix/qr-url | quirc-default | 6.127 | 6.112 to 6.136 | 0.4 % | 3237 |  |
| decode-matrix/qr-url | gozxing-default | 10.503 | 10.461 to 10.686 | 2.1 % | 1880 |  |
| decode-image/qr-url | featherqr-jit | 27.368 | 27.317 to 27.451 | 0.5 % | 728 |  |
| decode-image/qr-url | featherqr-jit-noavx | 27.301 | 27.229 to 27.400 | 0.6 % | 729 |  |
| decode-image/qr-url | featherqr-aot-default | 30.014 | 29.965 to 30.032 | 0.2 % | 665 |  |
| decode-image/qr-url | featherqr-jit-fast | 27.364 | 27.297 to 27.502 | 0.7 % | 725 |  |
| decode-image/qr-url | rqrr-default | 2867.506 | 2866.764 to 2868.499 | 0.1 % | 6 |  |
| decode-image/qr-url | zxingcpp-default | 76.853 | 76.591 to 77.239 | 0.8 % | 258 |  |
| decode-image/qr-url | zxingcpp-net | 81.051 | 80.627 to 81.661 | 1.3 % | 244 |  |
| decode-image/qr-url | zxingcpp-net-own | 81.142 | 80.636 to 81.828 | 1.5 % | 243 |  |
| decode-image/qr-url | zxing-net | 308.545 | 301.605 to 318.954 | 5.6 % | 62 |  |
| decode-image/qr-url | codeglyphx | 571.524 | 570.700 to 618.238 | 8.3 % | 32 |  |
| decode-image/qr-url | boofcv | 581.402 | 563.887 to 587.412 | 4.0 % | 171 |  |
| decode-image/qr-url | zxing-java | 222.112 | 221.109 to 230.939 | 4.4 % | 440 |  |
| decode-image/qr-url | quirc-default | 662.507 | 662.398 to 664.151 | 0.3 % | 30 |  |
| decode-image/qr-url | zbar | 1157.842 | 1156.578 to 1159.261 | 0.2 % | 17 |  |
| decode-image/qr-url | gozxing-default | 286.390 | 285.897 to 286.834 | 0.3 % | 69 |  |
| decode-image/qr-url | go-qr-default | 102.428 | 102.225 to 102.450 | 0.2 % | 194 |  |
| encode/qr-unicode | featherqr-jit | 3.167 | 3.162 to 3.175 | 0.4 % | 6223 |  |
| encode/qr-unicode | featherqr-jit-noavx | 3.166 | 3.159 to 3.174 | 0.5 % | 6208 |  |
| encode/qr-unicode | featherqr-aot-default | 3.304 | 3.300 to 3.316 | 0.5 % | 5970 |  |
| encode/qr-unicode | fast_qr-default | 67.929 | 67.628 to 68.041 | 0.6 % | 293 |  |
| encode/qr-unicode | zxingcpp-default | 142.726 | 142.544 to 143.105 | 0.4 % | 139 |  |
| encode/qr-unicode | zint-default | 97.242 | 97.083 to 97.680 | 0.6 % | 204 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 237.975 | 233.049 to 241.723 | 3.6 % | 81 |  |
| encode/qr-unicode | qrcoder | 160.817 | 160.207 to 161.175 | 0.6 % | 121 |  |
| encode/qr-unicode | qrcodegenerator | 6.744 | 6.702 to 6.771 | 1.0 % | 2930 |  |
| encode/qr-unicode | codeglyphx | 222.452 | 220.739 to 224.020 | 1.5 % | 87 |  |
| encode/qr-unicode | zxing-java | 178.183 | 176.241 to 187.090 | 6.1 % | 532 |  |
| encode/qr-unicode | libqrencode | 56.330 | 56.077 to 56.618 | 1.0 % | 350 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 319.902 | 319.567 to 321.203 | 0.5 % | 62 |  |
| encode/qr-unicode | go-qrcode-default | 528.834 | 474.559 to 533.173 | 11.1 % | 38 |  |
| encode/qr-unicode | go-qr-default | 24.028 | 23.746 to 24.348 | 2.5 % | 826 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.925 | 0.923 to 0.928 | 0.6 % | 20806 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.921 | 0.919 to 0.926 | 0.8 % | 20842 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.993 | 0.990 to 0.998 | 0.8 % | 19400 |  |
| decode-matrix/qr-unicode | rqrr-default | 193.861 | 193.809 to 193.953 | 0.1 % | 103 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 11.032 | 11.017 to 11.054 | 0.3 % | 1803 |  |
| decode-matrix/qr-unicode | zxing-net | 13.099 | 13.073 to 13.121 | 0.4 % | 1508 |  |
| decode-matrix/qr-unicode | codeglyphx | 12.848 | 12.683 to 12.858 | 1.4 % | 1547 |  |
| decode-matrix/qr-unicode | zxing-java | 14.425 | 14.327 to 14.447 | 0.8 % | 6782 |  |
| decode-matrix/qr-unicode | quirc-default | 9.148 | 9.132 to 9.205 | 0.8 % | 2159 |  |
| decode-matrix/qr-unicode | gozxing-default | 16.869 | 16.767 to 16.938 | 1.0 % | 1176 |  |
| decode-image/qr-unicode | featherqr-jit | 30.261 | 30.212 to 30.344 | 0.4 % | 660 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 30.268 | 30.200 to 30.412 | 0.7 % | 656 |  |
| decode-image/qr-unicode | featherqr-aot-default | 33.162 | 33.130 to 33.185 | 0.2 % | 601 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 30.214 | 30.053 to 30.280 | 0.8 % | 658 |  |
| decode-image/qr-unicode | rqrr-default | 3205.418 | 3202.713 to 3206.302 | 0.1 % | 6 |  |
| decode-image/qr-unicode | zxingcpp-default | 93.241 | 93.053 to 93.885 | 0.9 % | 212 |  |
| decode-image/qr-unicode | zxingcpp-net | 98.742 | 98.252 to 99.247 | 1.0 % | 200 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 98.540 | 98.326 to 100.707 | 2.4 % | 197 |  |
| decode-image/qr-unicode | zxing-net | 374.644 | 370.943 to 392.817 | 5.8 % | 51 |  |
| decode-image/qr-unicode | codeglyphx | 709.104 | 708.019 to 711.965 | 0.6 % | 28 |  |
| decode-image/qr-unicode | boofcv | 685.701 | 671.039 to 697.926 | 3.9 % | 144 |  |
| decode-image/qr-unicode | zxing-java | 274.913 | 274.104 to 286.324 | 4.4 % | 351 |  |
| decode-image/qr-unicode | quirc-default | 714.438 | 713.957 to 714.616 | 0.1 % | 27 |  |
| decode-image/qr-unicode | zbar | 1455.296 | 1448.413 to 1460.611 | 0.8 % | 13 |  |
| decode-image/qr-unicode | gozxing-default | 354.931 | 354.687 to 355.836 | 0.3 % | 56 |  |
| decode-image/qr-unicode | go-qr-default | 122.882 | 122.800 to 123.259 | 0.4 % | 161 |  |
| encode/qr-wifi | featherqr-jit | 2.709 | 2.705 to 2.715 | 0.4 % | 7266 |  |
| encode/qr-wifi | featherqr-jit-noavx | 2.711 | 2.710 to 2.720 | 0.3 % | 7294 |  |
| encode/qr-wifi | featherqr-aot-default | 2.764 | 2.762 to 2.779 | 0.6 % | 7114 |  |
| encode/qr-wifi | fast_qr-default | 53.206 | 53.169 to 53.270 | 0.2 % | 375 |  |
| encode/qr-wifi | zxingcpp-default | 100.692 | 100.336 to 100.866 | 0.5 % | 197 |  |
| encode/qr-wifi | zint-default | 66.810 | 66.550 to 67.178 | 0.9 % | 298 |  |
| encode/qr-wifi | zxingcpp-net | 103.894 | 103.825 to 104.055 | 0.2 % | 191 |  |
| encode/qr-wifi | zxingcpp-net-own | 104.147 | 103.828 to 104.445 | 0.6 % | 191 |  |
| encode/qr-wifi | zxing-net | 166.837 | 164.946 to 169.741 | 2.9 % | 116 |  |
| encode/qr-wifi | qrcoder | 105.981 | 104.342 to 107.508 | 3.0 % | 181 |  |
| encode/qr-wifi | qrcodegenerator | 6.064 | 6.026 to 6.082 | 0.9 % | 3260 |  |
| encode/qr-wifi | codeglyphx | 159.195 | 155.927 to 161.219 | 3.3 % | 121 |  |
| encode/qr-wifi | zxing-java | 121.126 | 119.844 to 121.675 | 1.5 % | 819 |  |
| encode/qr-wifi | libqrencode | 38.061 | 37.851 to 38.607 | 2.0 % | 514 |  |
| encode/qr-wifi | qrcode-default | 328.353 | 327.988 to 328.399 | 0.1 % | 60 |  |
| encode/qr-wifi | gozxing-default | 220.309 | 216.573 to 220.914 | 2.0 % | 90 |  |
| encode/qr-wifi | go-qrcode-default | 314.198 | 265.176 to 316.114 | 16.2 % | 64 |  |
| encode/qr-wifi | go-qr-default | 18.781 | 18.715 to 19.347 | 3.4 % | 1031 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.697 | 0.692 to 0.700 | 1.2 % | 27280 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.697 | 0.694 to 0.702 | 1.1 % | 27276 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.755 | 0.755 to 0.755 | 0.1 % | 25243 |  |
| decode-matrix/qr-wifi | rqrr-default | 104.673 | 104.610 to 104.715 | 0.1 % | 190 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 8.019 | 7.989 to 8.026 | 0.5 % | 2482 |  |
| decode-matrix/qr-wifi | zxing-net | 7.815 | 7.785 to 7.853 | 0.9 % | 2513 |  |
| decode-matrix/qr-wifi | codeglyphx | 7.972 | 7.969 to 7.975 | 0.1 % | 2482 |  |
| decode-matrix/qr-wifi | zxing-java | 8.352 | 8.347 to 8.359 | 0.1 % | 11659 |  |
| decode-matrix/qr-wifi | quirc-default | 6.064 | 6.045 to 6.083 | 0.6 % | 3268 |  |
| decode-matrix/qr-wifi | gozxing-default | 10.695 | 10.587 to 10.704 | 1.1 % | 1850 |  |
| decode-image/qr-wifi | featherqr-jit | 25.555 | 25.510 to 25.605 | 0.4 % | 783 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 25.433 | 25.406 to 25.606 | 0.8 % | 779 |  |
| decode-image/qr-wifi | featherqr-aot-default | 27.849 | 27.845 to 27.863 | 0.1 % | 716 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 25.616 | 25.432 to 25.787 | 1.4 % | 778 |  |
| decode-image/qr-wifi | rqrr-default | 2849.499 | 2848.644 to 2849.871 | 0.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 78.451 | 78.321 to 78.618 | 0.4 % | 254 |  |
| decode-image/qr-wifi | zxingcpp-net | 83.006 | 82.923 to 84.724 | 2.2 % | 239 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 82.976 | 82.546 to 83.374 | 1.0 % | 239 |  |
| decode-image/qr-wifi | zxing-net | 300.419 | 298.933 to 316.621 | 5.9 % | 63 |  |
| decode-image/qr-wifi | codeglyphx | 568.085 | 566.857 to 615.426 | 8.5 % | 32 |  |
| decode-image/qr-wifi | boofcv | 581.341 | 574.792 to 588.258 | 2.3 % | 170 |  |
| decode-image/qr-wifi | zxing-java | 225.119 | 220.721 to 227.627 | 3.1 % | 446 |  |
| decode-image/qr-wifi | quirc-default | 652.484 | 652.316 to 657.147 | 0.7 % | 30 |  |
| decode-image/qr-wifi | zbar | 1182.663 | 1175.259 to 1186.384 | 0.9 % | 16 |  |
| decode-image/qr-wifi | gozxing-default | 284.135 | 283.786 to 284.437 | 0.2 % | 70 |  |
| decode-image/qr-wifi | go-qr-default | 103.933 | 103.741 to 104.121 | 0.4 % | 191 |  |
| encode/microqr-numeric | featherqr-jit | 0.293 | 0.292 to 0.293 | 0.6 % | 61583 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.293 | 0.292 to 0.294 | 0.7 % | 60887 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.308 | 0.306 to 0.308 | 0.5 % | 58885 |  |
| encode/microqr-numeric | zxingcpp-default | 5.236 | 5.224 to 5.248 | 0.5 % | 3768 |  |
| encode/microqr-numeric | zint-default | 1.812 | 1.803 to 1.822 | 1.1 % | 10743 |  |
| encode/microqr-numeric | zxingcpp-net | 5.832 | 5.813 to 5.859 | 0.8 % | 3378 |  |
| encode/microqr-numeric | zxingcpp-net-own | 5.844 | 5.799 to 5.867 | 1.2 % | 3372 |  |
| encode/microqr-numeric | qrcoder | 5.025 | 5.000 to 5.073 | 1.5 % | 3910 |  |
| encode/microqr-numeric | codeglyphx | 3.599 | 3.561 to 3.616 | 1.5 % | 5597 |  |
| encode/microqr-numeric | libqrencode | 1.333 | 1.331 to 1.335 | 0.3 % | 14684 |  |
| encode/microqr-numeric | qrcode-default | 3.156 | 3.151 to 3.164 | 0.4 % | 6258 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.302 | 0.300 to 0.308 | 2.7 % | 61415 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.298 | 0.294 to 0.300 | 2.3 % | 61666 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.317 | 0.317 to 0.318 | 0.3 % | 57188 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.906 | 1.901 to 1.932 | 1.6 % | 10258 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.777 | 1.756 to 1.810 | 3.0 % | 10810 |  |
| decode-image/microqr-numeric | featherqr-jit | 6.535 | 6.495 to 6.591 | 1.5 % | 3023 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 6.554 | 6.507 to 6.592 | 1.3 % | 3010 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 7.364 | 7.351 to 7.377 | 0.4 % | 2698 |  |
| decode-image/microqr-numeric | zxingcpp-default | 92.416 | 92.242 to 92.455 | 0.2 % | 216 |  |
| decode-image/microqr-numeric | zxingcpp-net | 94.532 | 94.380 to 94.696 | 0.3 % | 210 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 94.533 | 94.171 to 94.717 | 0.6 % | 210 |  |
| decode-image/microqr-numeric | codeglyphx | 118.864 | 118.511 to 119.493 | 0.8 % | 165 |  |
| decode-image/microqr-numeric | boofcv | 188.644 | 178.246 to 194.761 | 8.8 % | 505 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.369 | 0.367 to 0.372 | 1.5 % | 49697 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.370 | 0.368 to 0.371 | 0.8 % | 49631 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.378 | 0.376 to 0.379 | 0.9 % | 48507 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 6.079 | 6.076 to 6.097 | 0.3 % | 3253 |  |
| encode/microqr-alphanumeric | zint-default | 2.184 | 2.176 to 2.189 | 0.6 % | 8985 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 6.814 | 6.772 to 6.921 | 2.2 % | 2868 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 6.813 | 6.761 to 6.929 | 2.5 % | 2866 |  |
| encode/microqr-alphanumeric | qrcoder | 6.998 | 6.960 to 7.036 | 1.1 % | 2829 |  |
| encode/microqr-alphanumeric | codeglyphx | 4.853 | 4.819 to 4.872 | 1.1 % | 4037 |  |
| encode/microqr-alphanumeric | libqrencode | 1.808 | 1.808 to 1.814 | 0.4 % | 10841 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.380 | 0.379 to 0.384 | 1.3 % | 48200 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.379 | 0.377 to 0.387 | 2.7 % | 46605 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.419 | 0.418 to 0.419 | 0.2 % | 44347 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.900 | 2.898 to 2.905 | 0.2 % | 6802 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 2.335 | 2.323 to 2.337 | 0.6 % | 8408 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 8.549 | 8.504 to 8.581 | 0.9 % | 2321 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 8.539 | 8.495 to 8.556 | 0.7 % | 2325 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 9.552 | 9.534 to 9.562 | 0.3 % | 2080 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 100.042 | 99.829 to 100.292 | 0.5 % | 199 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 103.111 | 102.719 to 103.552 | 0.8 % | 192 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 103.003 | 102.968 to 103.248 | 0.3 % | 193 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 157.439 | 157.279 to 157.907 | 0.4 % | 125 |  |
| decode-image/microqr-alphanumeric | boofcv | 238.121 | 230.862 to 239.553 | 3.6 % | 404 |  |
| encode/microqr-byte | featherqr-jit | 0.399 | 0.397 to 0.405 | 2.0 % | 46483 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.396 | 0.396 to 0.401 | 1.1 % | 46265 |  |
| encode/microqr-byte | featherqr-aot-default | 0.409 | 0.409 to 0.412 | 0.8 % | 44809 |  |
| encode/microqr-byte | zxingcpp-default | 6.399 | 6.370 to 6.412 | 0.6 % | 3093 |  |
| encode/microqr-byte | zint-default | 2.328 | 2.320 to 2.344 | 1.0 % | 8396 |  |
| encode/microqr-byte | zxingcpp-net | 7.152 | 7.051 to 7.346 | 4.1 % | 2696 |  |
| encode/microqr-byte | zxingcpp-net-own | 7.160 | 7.145 to 7.180 | 0.5 % | 2743 |  |
| encode/microqr-byte | qrcoder | 8.763 | 8.737 to 8.788 | 0.6 % | 2258 |  |
| encode/microqr-byte | codeglyphx | 6.465 | 6.428 to 6.562 | 2.1 % | 3046 |  |
| encode/microqr-byte | libqrencode | 2.390 | 2.387 to 2.395 | 0.3 % | 8245 |  |
| encode/microqr-byte | qrcode-default | 5.149 | 5.138 to 5.155 | 0.3 % | 3849 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.471 | 0.468 to 0.477 | 2.1 % | 40319 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.474 | 0.471 to 0.477 | 1.3 % | 40423 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.502 | 0.501 to 0.502 | 0.3 % | 37300 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 3.146 | 3.138 to 3.157 | 0.6 % | 6255 |  |
| decode-matrix/microqr-byte | codeglyphx | 3.354 | 3.350 to 3.360 | 0.3 % | 5881 |  |
| decode-image/microqr-byte | featherqr-jit | 8.544 | 8.515 to 8.553 | 0.4 % | 2326 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 8.536 | 8.473 to 8.564 | 1.1 % | 2306 |  |
| decode-image/microqr-byte | featherqr-aot-default | 9.475 | 9.469 to 9.518 | 0.5 % | 2093 |  |
| decode-image/microqr-byte | zxingcpp-default | 100.623 | 100.555 to 100.865 | 0.3 % | 198 |  |
| decode-image/microqr-byte | zxingcpp-net | 103.100 | 102.803 to 103.167 | 0.4 % | 193 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 103.142 | 102.918 to 103.503 | 0.6 % | 192 |  |
| decode-image/microqr-byte | codeglyphx | 198.113 | 196.808 to 199.377 | 1.3 % | 99 |  |
| decode-image/microqr-byte | boofcv | 245.291 | 242.104 to 258.093 | 6.5 % | 404 |  |
| encode/rmqr-numeric | featherqr-jit | 0.312 | 0.306 to 0.317 | 3.4 % | 57061 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.312 | 0.307 to 0.315 | 2.5 % | 57007 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.314 | 0.309 to 0.317 | 2.3 % | 57306 |  |
| encode/rmqr-numeric | zxingcpp-default | 5.068 | 5.062 to 5.071 | 0.2 % | 3899 |  |
| encode/rmqr-numeric | zint-default | 1.620 | 1.613 to 1.631 | 1.1 % | 12030 |  |
| encode/rmqr-numeric | zxingcpp-net | 5.762 | 5.721 to 5.781 | 1.1 % | 3427 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 5.722 | 5.718 to 5.761 | 0.7 % | 3440 |  |
| encode/rmqr-numeric | codeglyphx | 1.968 | 1.961 to 1.977 | 0.8 % | 9921 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.264 | 0.262 to 0.265 | 0.9 % | 65040 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.264 | 0.263 to 0.265 | 0.7 % | 65105 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.285 | 0.284 to 0.285 | 0.5 % | 62678 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 2.610 | 2.608 to 2.622 | 0.5 % | 7500 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 3.071 | 3.066 to 3.077 | 0.4 % | 6399 |  |
| decode-image/rmqr-numeric | featherqr-jit | 8.363 | 8.335 to 8.394 | 0.7 % | 2374 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 8.358 | 8.320 to 8.372 | 0.6 % | 2373 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 9.449 | 9.446 to 9.482 | 0.4 % | 2100 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 114.426 | 114.081 to 114.615 | 0.5 % | 174 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 116.872 | 116.624 to 117.571 | 0.8 % | 169 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 117.042 | 116.715 to 117.086 | 0.3 % | 170 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.517 | 0.513 to 0.520 | 1.4 % | 36370 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.513 | 0.510 to 0.518 | 1.6 % | 36222 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.518 | 0.514 to 0.523 | 1.8 % | 35901 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 10.379 | 10.332 to 10.701 | 3.6 % | 1863 |  |
| encode/rmqr-alphanumeric | zint-default | 4.018 | 3.984 to 4.020 | 0.9 % | 4941 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 11.333 | 11.279 to 11.399 | 1.1 % | 1744 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 11.325 | 11.283 to 11.384 | 0.9 % | 1746 |  |
| encode/rmqr-alphanumeric | codeglyphx | 4.995 | 4.990 to 5.030 | 0.8 % | 3946 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.478 | 0.475 to 0.479 | 0.9 % | 38164 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.479 | 0.478 to 0.480 | 0.4 % | 38202 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.498 | 0.497 to 0.499 | 0.3 % | 37555 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 6.280 | 6.263 to 6.351 | 1.4 % | 3137 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 8.500 | 8.485 to 8.510 | 0.3 % | 2333 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 14.325 | 14.225 to 14.476 | 1.8 % | 1376 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 14.384 | 14.322 to 14.511 | 1.3 % | 1386 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 16.668 | 16.649 to 16.709 | 0.4 % | 1194 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 225.529 | 224.913 to 226.404 | 0.7 % | 88 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 230.027 | 229.497 to 230.825 | 0.6 % | 86 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 229.226 | 229.140 to 229.648 | 0.2 % | 86 |  |
| encode/rmqr-byte | featherqr-jit | 1.495 | 1.481 to 1.500 | 1.3 % | 13010 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.494 | 1.483 to 1.500 | 1.1 % | 12974 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.544 | 1.533 to 1.550 | 1.1 % | 12614 |  |
| encode/rmqr-byte | zxingcpp-default | 32.945 | 32.872 to 33.057 | 0.6 % | 602 |  |
| encode/rmqr-byte | zint-default | 13.766 | 13.711 to 14.005 | 2.1 % | 1426 |  |
| encode/rmqr-byte | zxingcpp-net | 34.907 | 34.619 to 35.056 | 1.3 % | 566 |  |
| encode/rmqr-byte | zxingcpp-net-own | 34.996 | 34.982 to 35.066 | 0.2 % | 565 |  |
| encode/rmqr-byte | codeglyphx | 18.663 | 18.647 to 18.812 | 0.9 % | 1059 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 1.312 | 1.311 to 1.328 | 1.3 % | 14555 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 1.315 | 1.312 to 1.319 | 0.6 % | 14665 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.325 | 1.322 to 1.334 | 0.9 % | 14607 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 23.827 | 23.812 to 23.971 | 0.7 % | 834 |  |
| decode-matrix/rmqr-byte | codeglyphx | 35.617 | 35.578 to 35.636 | 0.2 % | 559 |  |
| decode-image/rmqr-byte | featherqr-jit | 40.870 | 40.630 to 41.019 | 1.0 % | 484 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 40.810 | 40.510 to 41.058 | 1.3 % | 485 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 47.716 | 47.666 to 47.877 | 0.4 % | 416 |  |
| decode-image/rmqr-byte | zxingcpp-default | 489.503 | 488.133 to 492.024 | 0.8 % | 40 |  |
| decode-image/rmqr-byte | zxingcpp-net | 503.093 | 500.560 to 503.837 | 0.7 % | 39 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 501.743 | 500.237 to 503.484 | 0.6 % | 39 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | fast_qr-default | zxingcpp-default | zint-default | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | gozxing-default | go-qrcode-default | go-qr-default | rqrr-default | quirc-default | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 1.706 (1.00) | 1.711 (1.00) | 1.784 (1.05) | 30.603 (17.94) | 40.682 (23.85) | 18.993 (11.13) | 39.581 (23.21) | 39.657 (23.25) | 55.450 (32.51) | 30.879 (18.10) | 4.494 (2.63) | 70.411 (41.28) | 37.949 (22.25) | 17.435 (10.22) | 149.935 (87.90) | 73.527 (43.11) | 95.274 (55.86) | 12.636 (7.41) |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.455 (1.00) | 0.449 (0.99) | 0.472 (1.04) |  | 3.848 (8.46) |  |  |  | 2.322 (5.11) |  |  | 3.374 (7.42) | 2.160 (4.75) |  |  | 3.935 (8.65) |  |  | 22.594 (49.69) | 1.645 (3.62) |  |  |  |
| decode-image/qr-numeric | 18.169 (1.00) | 18.070 (0.99) | 19.486 (1.07) |  | 77.566 (4.27) |  | 81.254 (4.47) | 81.068 (4.46) | 177.044 (9.74) |  |  | 341.033 (18.77) | 133.733 (7.36) |  |  | 171.481 (9.44) |  | 69.823 (3.84) | 2027.449 (111.59) | 475.601 (26.18) | 18.219 (1.00) | 422.022 (23.23) | 698.733 (38.46) |
| encode/qr-alphanumeric | 2.266 (1.00) | 2.258 (1.00) | 2.340 (1.03) | 40.980 (18.08) | 67.220 (29.66) | 40.049 (17.67) | 69.119 (30.50) | 69.334 (30.59) | 106.420 (46.95) | 62.439 (27.55) | 5.684 (2.51) | 111.204 (49.06) | 78.738 (34.74) | 25.807 (11.39) | 231.812 (102.28) | 139.046 (61.35) | 175.286 (77.34) | 15.302 (6.75) |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.574 (1.00) | 0.572 (1.00) | 0.602 (1.05) |  | 5.555 (9.68) |  |  |  | 4.026 (7.01) |  |  | 5.005 (8.72) | 4.070 (7.09) |  |  | 6.271 (10.92) |  |  | 47.825 (83.32) | 3.665 (6.39) |  |  |  |
| decode-image/qr-alphanumeric | 22.638 (1.00) | 22.492 (0.99) | 24.846 (1.10) |  | 63.159 (2.79) |  | 67.182 (2.97) | 67.267 (2.97) | 233.626 (10.32) |  |  | 447.328 (19.76) | 174.662 (7.72) |  |  | 226.416 (10.00) |  | 84.519 (3.73) | 2519.687 (111.31) | 590.146 (26.07) | 22.603 (1.00) | 507.637 (22.42) | 920.567 (40.67) |
| encode/qr-url | 2.821 (1.00) | 2.816 (1.00) | 2.868 (1.02) | 53.423 (18.94) | 100.741 (35.71) | 65.423 (23.19) | 103.409 (36.66) | 103.525 (36.70) | 168.986 (59.91) | 103.158 (36.57) | 5.944 (2.11) | 155.408 (55.09) | 122.772 (43.52) | 38.623 (13.69) | 328.469 (116.45) | 219.209 (77.71) | 297.183 (105.35) | 19.395 (6.88) |  |  |  |  |  |
| decode-matrix/qr-url | 0.685 (1.00) | 0.686 (1.00) | 0.742 (1.08) |  | 7.941 (11.59) |  |  |  | 7.620 (11.12) |  |  | 9.006 (13.15) | 8.168 (11.92) |  |  | 10.503 (15.33) |  |  | 104.898 (153.11) | 6.127 (8.94) |  |  |  |
| decode-image/qr-url | 27.368 (1.00) | 27.301 (1.00) | 30.014 (1.10) |  | 76.853 (2.81) |  | 81.051 (2.96) | 81.142 (2.96) | 308.545 (11.27) |  |  | 571.524 (20.88) | 222.112 (8.12) |  |  | 286.390 (10.46) |  | 102.428 (3.74) | 2867.506 (104.78) | 662.507 (24.21) | 27.364 (1.00) | 581.402 (21.24) | 1157.842 (42.31) |
| encode/qr-unicode | 3.167 (1.00) | 3.166 (1.00) | 3.304 (1.04) | 67.929 (21.45) | 142.726 (45.06) | 97.242 (30.70) | rejected | rejected | 237.975 (75.13) | 160.817 (50.77) | 6.744 (2.13) | 222.452 (70.23) | 178.183 (56.26) | 56.330 (17.78) | rejected | 319.902 (101.00) | 528.834 (166.96) | 24.028 (7.59) |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.925 (1.00) | 0.921 (1.00) | 0.993 (1.07) |  | 11.032 (11.92) |  |  |  | 13.099 (14.16) |  |  | 12.848 (13.89) | 14.425 (15.59) |  |  | 16.869 (18.23) |  |  | 193.861 (209.52) | 9.148 (9.89) |  |  |  |
| decode-image/qr-unicode | 30.261 (1.00) | 30.268 (1.00) | 33.162 (1.10) |  | 93.241 (3.08) |  | 98.742 (3.26) | 98.540 (3.26) | 374.644 (12.38) |  |  | 709.104 (23.43) | 274.913 (9.08) |  |  | 354.931 (11.73) |  | 122.882 (4.06) | 3205.418 (105.93) | 714.438 (23.61) | 30.214 (1.00) | 685.701 (22.66) | 1455.296 (48.09) |
| encode/qr-wifi | 2.709 (1.00) | 2.711 (1.00) | 2.764 (1.02) | 53.206 (19.64) | 100.692 (37.17) | 66.810 (24.66) | 103.894 (38.35) | 104.147 (38.45) | 166.837 (61.59) | 105.981 (39.12) | 6.064 (2.24) | 159.195 (58.77) | 121.126 (44.72) | 38.061 (14.05) | 328.353 (121.22) | 220.309 (81.33) | 314.198 (115.99) | 18.781 (6.93) |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.697 (1.00) | 0.697 (1.00) | 0.755 (1.08) |  | 8.019 (11.50) |  |  |  | 7.815 (11.21) |  |  | 7.972 (11.43) | 8.352 (11.98) |  |  | 10.695 (15.34) |  |  | 104.673 (150.12) | 6.064 (8.70) |  |  |  |
| decode-image/qr-wifi | 25.555 (1.00) | 25.433 (1.00) | 27.849 (1.09) |  | 78.451 (3.07) |  | 83.006 (3.25) | 82.976 (3.25) | 300.419 (11.76) |  |  | 568.085 (22.23) | 225.119 (8.81) |  |  | 284.135 (11.12) |  | 103.933 (4.07) | 2849.499 (111.50) | 652.484 (25.53) | 25.616 (1.00) | 581.341 (22.75) | 1182.663 (46.28) |
| encode/microqr-numeric | 0.293 (1.00) | 0.293 (1.00) | 0.308 (1.05) |  | 5.236 (17.89) | 1.812 (6.19) | 5.832 (19.93) | 5.844 (19.97) |  | 5.025 (17.17) |  | 3.599 (12.30) |  | 1.333 (4.55) | 3.156 (10.79) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.302 (1.00) | 0.298 (0.99) | 0.317 (1.05) |  | 1.906 (6.31) |  |  |  |  |  |  | 1.777 (5.88) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 6.535 (1.00) | 6.554 (1.00) | 7.364 (1.13) |  | 92.416 (14.14) |  | 94.532 (14.47) | 94.533 (14.47) |  |  |  | 118.864 (18.19) |  |  |  |  |  |  |  |  |  | 188.644 (28.87) |  |
| encode/microqr-alphanumeric | 0.369 (1.00) | 0.370 (1.00) | 0.378 (1.03) |  | 6.079 (16.48) | 2.184 (5.92) | 6.814 (18.48) | 6.813 (18.47) |  | 6.998 (18.98) |  | 4.853 (13.16) |  | 1.808 (4.90) | rejected |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.380 (1.00) | 0.379 (1.00) | 0.419 (1.10) |  | 2.900 (7.62) |  |  |  |  |  |  | 2.335 (6.14) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 8.549 (1.00) | 8.539 (1.00) | 9.552 (1.12) |  | 100.042 (11.70) |  | 103.111 (12.06) | 103.003 (12.05) |  |  |  | 157.439 (18.42) |  |  |  |  |  |  |  |  |  | 238.121 (27.85) |  |
| encode/microqr-byte | 0.399 (1.00) | 0.396 (0.99) | 0.409 (1.03) |  | 6.399 (16.06) | 2.328 (5.84) | 7.152 (17.95) | 7.160 (17.97) |  | 8.763 (21.99) |  | 6.465 (16.22) |  | 2.390 (6.00) | 5.149 (12.92) |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.471 (1.00) | 0.474 (1.01) | 0.502 (1.07) |  | 3.146 (6.69) |  |  |  |  |  |  | 3.354 (7.13) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 8.544 (1.00) | 8.536 (1.00) | 9.475 (1.11) |  | 100.623 (11.78) |  | 103.100 (12.07) | 103.142 (12.07) |  |  |  | 198.113 (23.19) |  |  |  |  |  |  |  |  |  | 245.291 (28.71) |  |
| encode/rmqr-numeric | 0.312 (1.00) | 0.312 (1.00) | 0.314 (1.01) |  | 5.068 (16.26) | 1.620 (5.20) | 5.762 (18.49) | 5.722 (18.36) |  |  |  | 1.968 (6.31) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.264 (1.00) | 0.264 (1.00) | 0.285 (1.08) |  | 2.610 (9.89) |  |  |  |  |  |  | 3.071 (11.64) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 8.363 (1.00) | 8.358 (1.00) | 9.449 (1.13) |  | 114.426 (13.68) |  | 116.872 (13.97) | 117.042 (13.99) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.517 (1.00) | 0.513 (0.99) | 0.518 (1.00) |  | 10.379 (20.09) | 4.018 (7.78) | 11.333 (21.93) | 11.325 (21.92) |  |  |  | 4.995 (9.67) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.478 (1.00) | 0.479 (1.00) | 0.498 (1.04) |  | 6.280 (13.13) |  |  |  |  |  |  | 8.500 (17.78) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 14.325 (1.00) | 14.384 (1.00) | 16.668 (1.16) |  | 225.529 (15.74) |  | 230.027 (16.06) | 229.226 (16.00) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 1.495 (1.00) | 1.494 (1.00) | 1.544 (1.03) |  | 32.945 (22.04) | 13.766 (9.21) | 34.907 (23.35) | 34.996 (23.41) |  |  |  | 18.663 (12.49) |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 1.312 (1.00) | 1.315 (1.00) | 1.325 (1.01) |  | 23.827 (18.16) |  |  |  |  |  |  | 35.617 (27.15) |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 40.870 (1.00) | 40.810 (1.00) | 47.716 (1.17) |  | 489.503 (11.98) |  | 503.093 (12.31) | 501.743 (12.28) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
