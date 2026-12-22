5 rounds, 3000 ms warmup, 30 batches of 20 ms. Times per call; the range is that of the process medians.

| CLI | Library | Runtime | Build | Instruction sets the code sees |
|---|---|---|---|---|
| featherqr-jit | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| featherqr-jit-noavx | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=16 gfni |
| featherqr-aot-default | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-x64 | nativeaot default | vector128 vectorByteCount=16 gfni |
| featherqr-aot-v3 | FeatherQR 2.0.0-rc.3 | .NET 10.0.15 linux-x64 | nativeaot x86-64-v3 | vector128 vectorByteCount=32 avx2 bmi2X64 gfni |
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
| go-qr-default | go-qr 2.7.0 | go1.27.4 | default |  |
| go-qr-v3 | go-qr 2.7.0 | go1.27.4 | GOAMD64=v3 |  |
| rqrr-default | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | default |  |
| rqrr-v3 | rqrr 0.11.0 | rustc 1.100.1 (20ddd0171 2026-11-25) | -C target-cpu=x86-64-v3 |  |
| quirc-default | quirc 1.2 | g++ 13.3.0 | default |  |
| quirc-v3 | quirc 1.2 | g++ 13.3.0 | -march=x86-64-v3 |  |
| featherqr-jit-fast | FeatherQR Fast 2.0.0-rc.3 | .NET 10.0.15 linux-x64 | jit | vector128 vectorByteCount=32 avx2 bmi2X64 gfni avx512f |
| boofcv | BoofCV 1.6.0 | Java 25.0.5.1+2-LTS OpenJDK 64-Bit Server VM | hotspot -XX:+UseG1GC -Xms1g -Xmx1g -Dxlang.minWarmupMs=10000 -Dxlang.minBatchMs=100 |  |
| zbar | zbar 0.23.93 | g++ 13.3.0 | Ubuntu libzbar0t64 0.23.93-4build3 |  |

| Entry | CLI | Median µs | Process medians µs | Spread | Calls per batch | Rejected |
|---|---|---:|---:|---:|---:|---|
| encode/qr-numeric | featherqr-jit | 0.744 | 0.733 to 0.766 | 4.6 % | 25557 |  |
| encode/qr-numeric | featherqr-jit-noavx | 1.222 | 1.210 to 1.236 | 2.1 % | 15983 |  |
| encode/qr-numeric | featherqr-aot-default | 1.538 | 1.530 to 1.541 | 0.7 % | 12784 |  |
| encode/qr-numeric | featherqr-aot-v3 | 0.921 | 0.920 to 0.927 | 0.8 % | 21158 |  |
| encode/qr-numeric | fast_qr-default | 18.500 | 18.329 to 18.771 | 2.4 % | 1062 |  |
| encode/qr-numeric | fast_qr-v3 | 18.296 | 18.149 to 18.523 | 2.0 % | 1075 |  |
| encode/qr-numeric | zxingcpp-default | 20.187 | 20.118 to 20.316 | 1.0 % | 982 |  |
| encode/qr-numeric | zxingcpp-v3 | 19.608 | 19.551 to 19.866 | 1.6 % | 998 |  |
| encode/qr-numeric | zint-default | 10.246 | 10.239 to 10.307 | 0.7 % | 1935 |  |
| encode/qr-numeric | zint-v3 | 9.891 | 9.876 to 10.008 | 1.3 % | 1994 |  |
| encode/qr-numeric | zxingcpp-net | 20.513 | 20.493 to 20.626 | 0.6 % | 966 |  |
| encode/qr-numeric | zxingcpp-net-own | 19.448 | 19.356 to 19.470 | 0.6 % | 1018 |  |
| encode/qr-numeric | zxing-net | 22.230 | 20.630 to 22.995 | 10.6 % | 871 |  |
| encode/qr-numeric | qrcoder | 16.778 | 16.692 to 17.293 | 3.6 % | 1147 |  |
| encode/qr-numeric | qrcodegenerator | 2.392 | 2.385 to 2.436 | 2.1 % | 8168 |  |
| encode/qr-numeric | codeglyphx | 40.415 | 40.338 to 50.962 | 26.3 % | 390 |  |
| encode/qr-numeric | zxing-java | 19.163 | 17.928 to 20.602 | 14.0 % | 5135 |  |
| encode/qr-numeric | libqrencode | 11.549 | 11.407 to 11.641 | 2.0 % | 1700 |  |
| encode/qr-numeric | qrcode-default | 70.776 | 70.686 to 77.196 | 9.2 % | 270 |  |
| encode/qr-numeric | qrcode-v3 | 71.351 | 70.825 to 77.061 | 8.7 % | 262 |  |
| encode/qr-numeric | gozxing-default | 27.822 | 27.697 to 29.118 | 5.1 % | 657 |  |
| encode/qr-numeric | gozxing-v3 | 28.041 | 27.915 to 29.640 | 6.2 % | 659 |  |
| encode/qr-numeric | go-qrcode-default | 47.653 | 47.570 to 47.715 | 0.3 % | 416 |  |
| encode/qr-numeric | go-qrcode-v3 | 46.498 | 46.266 to 46.890 | 1.3 % | 424 |  |
| encode/qr-numeric | go-qr-default | 8.656 | 8.626 to 8.684 | 0.7 % | 2234 |  |
| encode/qr-numeric | go-qr-v3 | 8.305 | 8.248 to 8.361 | 1.4 % | 2374 |  |
| decode-matrix/qr-numeric | featherqr-jit | 0.266 | 0.263 to 0.283 | 7.3 % | 66667 |  |
| decode-matrix/qr-numeric | featherqr-jit-noavx | 0.295 | 0.292 to 0.302 | 3.5 % | 61175 |  |
| decode-matrix/qr-numeric | featherqr-aot-default | 0.316 | 0.312 to 0.318 | 1.9 % | 59967 |  |
| decode-matrix/qr-numeric | featherqr-aot-v3 | 0.279 | 0.277 to 0.291 | 5.0 % | 65511 |  |
| decode-matrix/qr-numeric | rqrr-default | 25.887 | 25.869 to 25.918 | 0.2 % | 770 |  |
| decode-matrix/qr-numeric | rqrr-v3 | 25.952 | 25.943 to 26.005 | 0.2 % | 768 |  |
| decode-matrix/qr-numeric | zxingcpp-default | 3.025 | 2.979 to 3.035 | 1.9 % | 6562 |  |
| decode-matrix/qr-numeric | zxingcpp-v3 | 2.665 | 2.659 to 2.694 | 1.3 % | 7410 |  |
| decode-matrix/qr-numeric | zxing-net | 1.614 | 1.575 to 1.762 | 11.6 % | 11494 |  |
| decode-matrix/qr-numeric | codeglyphx | 2.309 | 2.272 to 2.328 | 2.4 % | 8654 |  |
| decode-matrix/qr-numeric | zxing-java | 1.481 | 1.448 to 1.512 | 4.3 % | 66057 |  |
| decode-matrix/qr-numeric | quirc-default | 1.595 | 1.524 to 1.665 | 8.8 % | 12558 |  |
| decode-matrix/qr-numeric | quirc-v3 | 1.548 | 1.500 to 1.735 | 15.2 % | 11360 |  |
| decode-matrix/qr-numeric | gozxing-default | 2.852 | 2.802 to 3.057 | 8.9 % | 6421 |  |
| decode-matrix/qr-numeric | gozxing-v3 | 2.669 | 2.643 to 2.690 | 1.8 % | 7329 |  |
| decode-image/qr-numeric | featherqr-jit | 10.462 | 10.411 to 10.491 | 0.8 % | 1849 |  |
| decode-image/qr-numeric | featherqr-jit-noavx | 11.645 | 11.573 to 11.763 | 1.6 % | 1700 |  |
| decode-image/qr-numeric | featherqr-aot-default | 13.667 | 13.630 to 13.829 | 1.5 % | 1367 |  |
| decode-image/qr-numeric | featherqr-aot-v3 | 11.050 | 11.017 to 11.126 | 1.0 % | 1785 |  |
| decode-image/qr-numeric | featherqr-jit-fast | 10.479 | 10.454 to 10.682 | 2.2 % | 1876 |  |
| decode-image/qr-numeric | rqrr-default | 2781.670 | 2774.840 to 2789.154 | 0.5 % | 7 |  |
| decode-image/qr-numeric | rqrr-v3 | 1797.868 | 1793.300 to 1799.994 | 0.4 % | 11 |  |
| decode-image/qr-numeric | zxingcpp-default | 65.142 | 65.089 to 65.173 | 0.1 % | 306 |  |
| decode-image/qr-numeric | zxingcpp-v3 | 67.946 | 67.867 to 68.021 | 0.2 % | 292 |  |
| decode-image/qr-numeric | zxingcpp-net | 52.734 | 52.654 to 52.965 | 0.6 % | 376 |  |
| decode-image/qr-numeric | zxingcpp-net-own | 67.706 | 67.691 to 67.897 | 0.3 % | 293 |  |
| decode-image/qr-numeric | zxing-net | 117.232 | 115.864 to 117.788 | 1.6 % | 167 |  |
| decode-image/qr-numeric | codeglyphx | 227.530 | 220.464 to 230.534 | 4.4 % | 86 |  |
| decode-image/qr-numeric | boofcv | 268.198 | 265.458 to 292.070 | 9.9 % | 353 |  |
| decode-image/qr-numeric | zxing-java | 75.574 | 72.439 to 78.487 | 8.0 % | 1191 |  |
| decode-image/qr-numeric | quirc-default | 376.548 | 376.296 to 376.852 | 0.1 % | 45 |  |
| decode-image/qr-numeric | quirc-v3 | 294.227 | 293.888 to 295.085 | 0.4 % | 67 |  |
| decode-image/qr-numeric | zbar | 460.471 | 458.653 to 461.772 | 0.7 % | 43 |  |
| decode-image/qr-numeric | gozxing-default | 111.341 | 111.231 to 111.679 | 0.4 % | 177 |  |
| decode-image/qr-numeric | gozxing-v3 | 106.156 | 105.800 to 113.577 | 7.3 % | 187 |  |
| decode-image/qr-numeric | go-qr-default | 40.739 | 40.315 to 43.277 | 7.3 % | 463 |  |
| decode-image/qr-numeric | go-qr-v3 | 42.456 | 41.260 to 44.484 | 7.6 % | 449 |  |
| encode/qr-alphanumeric | featherqr-jit | 0.928 | 0.906 to 0.976 | 7.5 % | 20496 |  |
| encode/qr-alphanumeric | featherqr-jit-noavx | 1.601 | 1.579 to 1.631 | 3.2 % | 12148 |  |
| encode/qr-alphanumeric | featherqr-aot-default | 2.054 | 2.042 to 2.179 | 6.6 % | 9117 |  |
| encode/qr-alphanumeric | featherqr-aot-v3 | 1.184 | 1.175 to 1.244 | 5.7 % | 15626 |  |
| encode/qr-alphanumeric | fast_qr-default | 24.375 | 24.297 to 25.740 | 5.9 % | 772 |  |
| encode/qr-alphanumeric | fast_qr-v3 | 23.966 | 23.731 to 25.903 | 9.1 % | 730 |  |
| encode/qr-alphanumeric | zxingcpp-default | 28.555 | 28.390 to 30.300 | 6.7 % | 663 |  |
| encode/qr-alphanumeric | zxingcpp-v3 | 27.985 | 27.927 to 28.951 | 3.7 % | 680 |  |
| encode/qr-alphanumeric | zint-default | 14.441 | 14.412 to 15.171 | 5.3 % | 1316 |  |
| encode/qr-alphanumeric | zint-v3 | 14.031 | 13.917 to 14.729 | 5.8 % | 1351 |  |
| encode/qr-alphanumeric | zxingcpp-net | 28.938 | 28.713 to 30.601 | 6.5 % | 652 |  |
| encode/qr-alphanumeric | zxingcpp-net-own | 27.248 | 27.179 to 28.854 | 6.1 % | 693 |  |
| encode/qr-alphanumeric | zxing-net | 31.425 | 31.297 to 34.369 | 9.8 % | 582 |  |
| encode/qr-alphanumeric | qrcoder | 25.622 | 25.379 to 27.913 | 9.9 % | 715 |  |
| encode/qr-alphanumeric | qrcodegenerator | 2.927 | 2.863 to 3.067 | 7.0 % | 6457 |  |
| encode/qr-alphanumeric | codeglyphx | 49.238 | 48.715 to 51.753 | 6.2 % | 386 |  |
| encode/qr-alphanumeric | zxing-java | 27.377 | 27.192 to 28.909 | 6.3 % | 3447 |  |
| encode/qr-alphanumeric | libqrencode | 16.500 | 16.334 to 17.222 | 5.4 % | 1167 |  |
| encode/qr-alphanumeric | qrcode-default | 108.836 | 108.614 to 115.380 | 6.2 % | 173 |  |
| encode/qr-alphanumeric | qrcode-v3 | 108.849 | 107.867 to 114.500 | 6.1 % | 174 |  |
| encode/qr-alphanumeric | gozxing-default | 43.489 | 43.431 to 46.881 | 7.9 % | 436 |  |
| encode/qr-alphanumeric | gozxing-v3 | 44.255 | 43.740 to 45.807 | 4.7 % | 431 |  |
| encode/qr-alphanumeric | go-qrcode-default | 77.219 | 76.656 to 80.939 | 5.5 % | 244 |  |
| encode/qr-alphanumeric | go-qrcode-v3 | 76.144 | 75.935 to 82.070 | 8.1 % | 246 |  |
| encode/qr-alphanumeric | go-qr-default | 10.733 | 10.561 to 11.311 | 7.0 % | 1787 |  |
| encode/qr-alphanumeric | go-qr-v3 | 10.368 | 10.086 to 10.847 | 7.3 % | 1863 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit | 0.335 | 0.334 to 0.359 | 7.5 % | 52757 |  |
| decode-matrix/qr-alphanumeric | featherqr-jit-noavx | 0.373 | 0.370 to 0.437 | 18.1 % | 45382 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-default | 0.414 | 0.412 to 0.435 | 5.6 % | 36993 |  |
| decode-matrix/qr-alphanumeric | featherqr-aot-v3 | 0.404 | 0.388 to 0.417 | 7.2 % | 45970 |  |
| decode-matrix/qr-alphanumeric | rqrr-default | 54.145 | 54.098 to 57.066 | 5.5 % | 350 |  |
| decode-matrix/qr-alphanumeric | rqrr-v3 | 54.234 | 54.194 to 56.965 | 5.1 % | 349 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-default | 4.126 | 4.120 to 4.376 | 6.2 % | 4565 |  |
| decode-matrix/qr-alphanumeric | zxingcpp-v3 | 3.739 | 3.728 to 3.951 | 6.0 % | 5013 |  |
| decode-matrix/qr-alphanumeric | zxing-net | 3.041 | 2.950 to 3.214 | 8.7 % | 6238 |  |
| decode-matrix/qr-alphanumeric | codeglyphx | 3.630 | 3.538 to 3.822 | 7.8 % | 5163 |  |
| decode-matrix/qr-alphanumeric | zxing-java | 2.804 | 2.727 to 2.973 | 8.8 % | 33327 |  |
| decode-matrix/qr-alphanumeric | quirc-default | 2.995 | 2.857 to 3.120 | 8.8 % | 6313 |  |
| decode-matrix/qr-alphanumeric | quirc-v3 | 2.831 | 2.674 to 3.019 | 12.2 % | 6398 |  |
| decode-matrix/qr-alphanumeric | gozxing-default | 4.567 | 4.474 to 4.836 | 7.9 % | 4181 |  |
| decode-matrix/qr-alphanumeric | gozxing-v3 | 4.334 | 4.303 to 4.785 | 11.1 % | 4298 |  |
| decode-image/qr-alphanumeric | featherqr-jit | 13.024 | 12.940 to 13.479 | 4.1 % | 1470 |  |
| decode-image/qr-alphanumeric | featherqr-jit-noavx | 14.512 | 14.434 to 15.326 | 6.1 % | 1301 |  |
| decode-image/qr-alphanumeric | featherqr-aot-default | 17.357 | 17.291 to 18.223 | 5.4 % | 1093 |  |
| decode-image/qr-alphanumeric | featherqr-aot-v3 | 13.677 | 13.646 to 14.482 | 6.1 % | 1380 |  |
| decode-image/qr-alphanumeric | featherqr-jit-fast | 12.926 | 12.882 to 13.601 | 5.6 % | 1468 |  |
| decode-image/qr-alphanumeric | rqrr-default | 3423.428 | 3412.765 to 3605.228 | 5.6 % | 5 |  |
| decode-image/qr-alphanumeric | rqrr-v3 | 2238.549 | 2227.177 to 2354.637 | 5.7 % | 8 |  |
| decode-image/qr-alphanumeric | zxingcpp-default | 55.739 | 55.694 to 58.638 | 5.3 % | 340 |  |
| decode-image/qr-alphanumeric | zxingcpp-v3 | 60.552 | 60.462 to 63.637 | 5.2 % | 313 |  |
| decode-image/qr-alphanumeric | zxingcpp-net | 39.773 | 39.517 to 41.979 | 6.2 % | 475 |  |
| decode-image/qr-alphanumeric | zxingcpp-net-own | 58.687 | 58.609 to 62.148 | 6.0 % | 322 |  |
| decode-image/qr-alphanumeric | zxing-net | 151.838 | 151.197 to 160.802 | 6.3 % | 123 |  |
| decode-image/qr-alphanumeric | codeglyphx | 289.328 | 288.284 to 311.376 | 8.0 % | 64 |  |
| decode-image/qr-alphanumeric | boofcv | 317.706 | 312.093 to 333.274 | 6.7 % | 294 |  |
| decode-image/qr-alphanumeric | zxing-java | 98.532 | 96.310 to 106.813 | 10.7 % | 920 |  |
| decode-image/qr-alphanumeric | quirc-default | 464.090 | 463.263 to 488.456 | 5.4 % | 40 |  |
| decode-image/qr-alphanumeric | quirc-v3 | 366.039 | 365.718 to 385.783 | 5.5 % | 51 |  |
| decode-image/qr-alphanumeric | zbar | 605.150 | 602.212 to 634.240 | 5.3 % | 31 |  |
| decode-image/qr-alphanumeric | gozxing-default | 149.910 | 149.033 to 156.734 | 5.1 % | 126 |  |
| decode-image/qr-alphanumeric | gozxing-v3 | 141.443 | 141.407 to 148.364 | 4.9 % | 133 |  |
| decode-image/qr-alphanumeric | go-qr-default | 50.544 | 50.194 to 52.879 | 5.3 % | 378 |  |
| decode-image/qr-alphanumeric | go-qr-v3 | 52.392 | 50.722 to 53.456 | 5.2 % | 368 |  |
| encode/qr-url | featherqr-jit | 1.146 | 1.108 to 1.180 | 6.3 % | 16922 |  |
| encode/qr-url | featherqr-jit-noavx | 1.968 | 1.927 to 2.091 | 8.4 % | 8649 |  |
| encode/qr-url | featherqr-aot-default | 2.466 | 2.460 to 2.585 | 5.0 % | 7663 |  |
| encode/qr-url | featherqr-aot-v3 | 1.450 | 1.417 to 1.484 | 4.6 % | 13302 |  |
| encode/qr-url | fast_qr-default | 31.992 | 31.471 to 33.090 | 5.1 % | 601 |  |
| encode/qr-url | fast_qr-v3 | 31.076 | 30.918 to 32.610 | 5.4 % | 612 |  |
| encode/qr-url | zxingcpp-default | 39.153 | 39.030 to 41.131 | 5.4 % | 486 |  |
| encode/qr-url | zxingcpp-v3 | 38.882 | 38.382 to 41.181 | 7.2 % | 485 |  |
| encode/qr-url | zint-default | 19.901 | 19.841 to 20.815 | 4.9 % | 954 |  |
| encode/qr-url | zint-v3 | 19.348 | 19.213 to 20.350 | 5.9 % | 976 |  |
| encode/qr-url | zxingcpp-net | 40.640 | 39.922 to 42.456 | 6.2 % | 465 |  |
| encode/qr-url | zxingcpp-net-own | 38.298 | 38.075 to 40.052 | 5.2 % | 492 |  |
| encode/qr-url | zxing-net | 48.371 | 47.634 to 50.797 | 6.5 % | 390 |  |
| encode/qr-url | qrcoder | 38.185 | 36.991 to 39.189 | 5.8 % | 509 |  |
| encode/qr-url | qrcodegenerator | 3.220 | 3.109 to 3.269 | 4.9 % | 6054 |  |
| encode/qr-url | codeglyphx | 58.855 | 58.700 to 62.017 | 5.6 % | 321 |  |
| encode/qr-url | zxing-java | 42.906 | 38.943 to 45.528 | 15.3 % | 2212 |  |
| encode/qr-url | libqrencode | 22.138 | 21.953 to 23.524 | 7.1 % | 847 |  |
| encode/qr-url | qrcode-default | 154.598 | 153.567 to 165.398 | 7.7 % | 120 |  |
| encode/qr-url | qrcode-v3 | 154.469 | 153.380 to 163.940 | 6.8 % | 122 |  |
| encode/qr-url | gozxing-default | 66.844 | 66.656 to 71.871 | 7.8 % | 276 |  |
| encode/qr-url | gozxing-v3 | 68.514 | 68.286 to 71.623 | 4.9 % | 272 |  |
| encode/qr-url | go-qrcode-default | 135.531 | 135.018 to 142.255 | 5.3 % | 140 |  |
| encode/qr-url | go-qrcode-v3 | 138.762 | 138.272 to 139.417 | 0.8 % | 138 |  |
| encode/qr-url | go-qr-default | 12.715 | 12.634 to 13.370 | 5.8 % | 1479 |  |
| encode/qr-url | go-qr-v3 | 12.583 | 12.456 to 13.279 | 6.5 % | 1506 |  |
| decode-matrix/qr-url | featherqr-jit | 0.418 | 0.414 to 0.452 | 9.3 % | 42171 |  |
| decode-matrix/qr-url | featherqr-jit-noavx | 0.502 | 0.478 to 0.540 | 12.3 % | 37650 |  |
| decode-matrix/qr-url | featherqr-aot-default | 0.523 | 0.522 to 0.547 | 4.9 % | 35260 |  |
| decode-matrix/qr-url | featherqr-aot-v3 | 0.484 | 0.479 to 0.509 | 6.2 % | 37471 |  |
| decode-matrix/qr-url | rqrr-default | 121.013 | 120.771 to 127.718 | 5.7 % | 156 |  |
| decode-matrix/qr-url | rqrr-v3 | 120.993 | 120.917 to 127.890 | 5.8 % | 156 |  |
| decode-matrix/qr-url | zxingcpp-default | 5.826 | 5.799 to 6.078 | 4.8 % | 3262 |  |
| decode-matrix/qr-url | zxingcpp-v3 | 5.307 | 5.276 to 5.567 | 5.5 % | 3570 |  |
| decode-matrix/qr-url | zxing-net | 6.983 | 6.913 to 7.281 | 5.3 % | 2776 |  |
| decode-matrix/qr-url | codeglyphx | 6.247 | 6.239 to 6.551 | 5.0 % | 3031 |  |
| decode-matrix/qr-url | zxing-java | 6.210 | 6.134 to 6.617 | 7.8 % | 14921 |  |
| decode-matrix/qr-url | quirc-default | 4.785 | 4.676 to 5.030 | 7.4 % | 3983 |  |
| decode-matrix/qr-url | quirc-v3 | 4.782 | 4.745 to 5.005 | 5.4 % | 4138 |  |
| decode-matrix/qr-url | gozxing-default | 8.517 | 8.481 to 8.984 | 5.9 % | 2228 |  |
| decode-matrix/qr-url | gozxing-v3 | 8.428 | 8.363 to 8.889 | 6.3 % | 2245 |  |
| decode-image/qr-url | featherqr-jit | 15.248 | 15.130 to 15.945 | 5.3 % | 1252 |  |
| decode-image/qr-url | featherqr-jit-noavx | 17.121 | 16.992 to 17.992 | 5.8 % | 1104 |  |
| decode-image/qr-url | featherqr-aot-default | 20.522 | 20.495 to 21.673 | 5.7 % | 912 |  |
| decode-image/qr-url | featherqr-aot-v3 | 16.061 | 16.000 to 16.929 | 5.8 % | 1175 |  |
| decode-image/qr-url | featherqr-jit-fast | 15.172 | 15.069 to 16.074 | 6.6 % | 1247 |  |
| decode-image/qr-url | rqrr-default | 3762.637 | 3752.951 to 3964.040 | 5.6 % | 5 |  |
| decode-image/qr-url | rqrr-v3 | 2518.708 | 2512.605 to 2644.441 | 5.2 % | 7 |  |
| decode-image/qr-url | zxingcpp-default | 65.411 | 65.230 to 68.711 | 5.3 % | 290 |  |
| decode-image/qr-url | zxingcpp-v3 | 70.460 | 70.455 to 74.432 | 5.6 % | 267 |  |
| decode-image/qr-url | zxingcpp-net | 47.087 | 46.884 to 49.574 | 5.7 % | 402 |  |
| decode-image/qr-url | zxingcpp-net-own | 69.162 | 69.053 to 73.075 | 5.8 % | 273 |  |
| decode-image/qr-url | zxing-net | 207.108 | 204.378 to 221.113 | 8.1 % | 90 |  |
| decode-image/qr-url | codeglyphx | 374.462 | 366.155 to 400.092 | 9.1 % | 50 |  |
| decode-image/qr-url | boofcv | 356.137 | 352.901 to 375.069 | 6.2 % | 260 |  |
| decode-image/qr-url | zxing-java | 127.704 | 123.124 to 135.048 | 9.3 % | 723 |  |
| decode-image/qr-url | quirc-default | 512.903 | 511.710 to 540.653 | 5.6 % | 36 |  |
| decode-image/qr-url | quirc-v3 | 411.088 | 410.177 to 429.271 | 4.6 % | 45 |  |
| decode-image/qr-url | zbar | 761.757 | 757.959 to 809.192 | 6.7 % | 24 |  |
| decode-image/qr-url | gozxing-default | 198.754 | 191.587 to 203.641 | 6.1 % | 98 |  |
| decode-image/qr-url | gozxing-v3 | 182.088 | 181.691 to 192.177 | 5.8 % | 104 |  |
| decode-image/qr-url | go-qr-default | 63.371 | 63.196 to 66.781 | 5.7 % | 299 |  |
| decode-image/qr-url | go-qr-v3 | 63.934 | 63.495 to 68.730 | 8.2 % | 296 |  |
| encode/qr-unicode | featherqr-jit | 1.200 | 1.185 to 1.270 | 7.1 % | 15328 |  |
| encode/qr-unicode | featherqr-jit-noavx | 2.342 | 2.310 to 2.464 | 6.6 % | 8123 |  |
| encode/qr-unicode | featherqr-aot-default | 2.899 | 2.831 to 3.047 | 7.5 % | 6530 |  |
| encode/qr-unicode | featherqr-aot-v3 | 1.521 | 1.489 to 1.563 | 4.8 % | 12585 |  |
| encode/qr-unicode | fast_qr-default | 39.910 | 39.718 to 41.982 | 5.7 % | 475 |  |
| encode/qr-unicode | fast_qr-v3 | 39.217 | 38.901 to 41.106 | 5.6 % | 487 |  |
| encode/qr-unicode | zxingcpp-default | 56.538 | 54.402 to 58.071 | 6.5 % | 341 |  |
| encode/qr-unicode | zxingcpp-v3 | 58.544 | 56.431 to 61.637 | 8.9 % | 321 |  |
| encode/qr-unicode | zint-default | 27.366 | 27.126 to 29.194 | 7.6 % | 682 |  |
| encode/qr-unicode | zint-v3 | 26.521 | 26.376 to 28.080 | 6.4 % | 701 |  |
| encode/qr-unicode | zxingcpp-net | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxingcpp-net-own | NaN | NaN to NaN | NaN | 0 | round 0: matrix decodes to "FooBar你好世界こんにちはПр"; round 1: matrix decodes to "FooBar你好世界こんにちはПр"; round 2: matrix decodes to "FooBar你好世界こんにちはПр"; round 3: matrix decodes to "FooBar你好世界こんにちはПр"; round 4: matrix decodes to "FooBar你好世界こんにちはПр" |
| encode/qr-unicode | zxing-net | 108.759 | 80.586 to 114.880 | 31.5 % | 152 |  |
| encode/qr-unicode | qrcoder | 54.109 | 53.467 to 56.621 | 5.8 % | 352 |  |
| encode/qr-unicode | qrcodegenerator | 3.736 | 3.687 to 3.925 | 6.4 % | 5069 |  |
| encode/qr-unicode | codeglyphx | 78.947 | 78.577 to 84.412 | 7.4 % | 235 |  |
| encode/qr-unicode | zxing-java | 55.335 | 54.984 to 58.835 | 7.0 % | 1692 |  |
| encode/qr-unicode | libqrencode | 29.239 | 28.960 to 30.701 | 6.0 % | 650 |  |
| encode/qr-unicode | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 33x33 matrix does not decode; round 1: 33x33 matrix does not decode; round 2: 33x33 matrix does not decode; round 3: 33x33 matrix does not decode; round 4: 33x33 matrix does not decode |
| encode/qr-unicode | gozxing-default | 118.109 | 115.056 to 144.385 | 24.8 % | 154 |  |
| encode/qr-unicode | gozxing-v3 | 152.116 | 150.372 to 157.486 | 4.7 % | 122 |  |
| encode/qr-unicode | go-qrcode-default | 233.537 | 232.420 to 249.922 | 7.5 % | 79 |  |
| encode/qr-unicode | go-qrcode-v3 | 250.763 | 229.480 to 267.874 | 15.3 % | 77 |  |
| encode/qr-unicode | go-qr-default | 15.535 | 15.429 to 16.918 | 9.6 % | 1179 |  |
| encode/qr-unicode | go-qr-v3 | 15.259 | 14.975 to 16.624 | 10.8 % | 1205 |  |
| decode-matrix/qr-unicode | featherqr-jit | 0.535 | 0.518 to 0.539 | 4.0 % | 35007 |  |
| decode-matrix/qr-unicode | featherqr-jit-noavx | 0.685 | 0.679 to 0.706 | 3.8 % | 27997 |  |
| decode-matrix/qr-unicode | featherqr-aot-default | 0.712 | 0.700 to 0.749 | 6.9 % | 26174 |  |
| decode-matrix/qr-unicode | featherqr-aot-v3 | 0.649 | 0.634 to 0.699 | 10.0 % | 27874 |  |
| decode-matrix/qr-unicode | rqrr-default | 224.312 | 224.164 to 236.300 | 5.4 % | 84 |  |
| decode-matrix/qr-unicode | rqrr-v3 | 223.882 | 223.822 to 225.078 | 0.6 % | 86 |  |
| decode-matrix/qr-unicode | zxingcpp-default | 7.829 | 7.813 to 7.858 | 0.6 % | 2473 |  |
| decode-matrix/qr-unicode | zxingcpp-v3 | 7.108 | 7.099 to 7.164 | 0.9 % | 2715 |  |
| decode-matrix/qr-unicode | zxing-net | 11.525 | 11.194 to 11.691 | 4.3 % | 1702 |  |
| decode-matrix/qr-unicode | codeglyphx | 9.528 | 9.434 to 9.612 | 1.9 % | 2065 |  |
| decode-matrix/qr-unicode | zxing-java | 11.038 | 10.892 to 11.469 | 5.2 % | 8804 |  |
| decode-matrix/qr-unicode | quirc-default | 7.211 | 7.102 to 7.258 | 2.2 % | 2803 |  |
| decode-matrix/qr-unicode | quirc-v3 | 6.980 | 6.925 to 7.163 | 3.4 % | 2867 |  |
| decode-matrix/qr-unicode | gozxing-default | 14.504 | 14.417 to 14.961 | 3.8 % | 1312 |  |
| decode-matrix/qr-unicode | gozxing-v3 | 13.979 | 13.920 to 14.353 | 3.1 % | 1379 |  |
| decode-image/qr-unicode | featherqr-jit | 16.557 | 16.480 to 16.780 | 1.8 % | 1185 |  |
| decode-image/qr-unicode | featherqr-jit-noavx | 18.985 | 18.968 to 19.578 | 3.2 % | 1020 |  |
| decode-image/qr-unicode | featherqr-aot-default | 23.278 | 23.153 to 24.593 | 6.2 % | 809 |  |
| decode-image/qr-unicode | featherqr-aot-v3 | 17.731 | 17.715 to 18.748 | 5.8 % | 1067 |  |
| decode-image/qr-unicode | featherqr-jit-fast | 16.699 | 16.617 to 17.573 | 5.7 % | 1157 |  |
| decode-image/qr-unicode | rqrr-default | 4118.922 | 4108.963 to 4292.252 | 4.4 % | 4 |  |
| decode-image/qr-unicode | rqrr-v3 | 2831.426 | 2824.892 to 2832.861 | 0.3 % | 7 |  |
| decode-image/qr-unicode | zxingcpp-default | 77.424 | 77.112 to 80.923 | 4.9 % | 248 |  |
| decode-image/qr-unicode | zxingcpp-v3 | 83.532 | 83.219 to 88.098 | 5.8 % | 234 |  |
| decode-image/qr-unicode | zxingcpp-net | 56.400 | 56.375 to 58.581 | 3.9 % | 338 |  |
| decode-image/qr-unicode | zxingcpp-net-own | 81.908 | 81.330 to 82.451 | 1.4 % | 236 |  |
| decode-image/qr-unicode | zxing-net | 255.094 | 248.262 to 276.732 | 11.2 % | 73 |  |
| decode-image/qr-unicode | codeglyphx | 470.537 | 464.622 to 478.626 | 3.0 % | 41 |  |
| decode-image/qr-unicode | boofcv | 430.228 | 422.844 to 454.636 | 7.4 % | 223 |  |
| decode-image/qr-unicode | zxing-java | 159.161 | 156.628 to 170.485 | 8.7 % | 578 |  |
| decode-image/qr-unicode | quirc-default | 551.387 | 550.871 to 552.998 | 0.4 % | 35 |  |
| decode-image/qr-unicode | quirc-v3 | 444.432 | 443.837 to 449.014 | 1.2 % | 43 |  |
| decode-image/qr-unicode | zbar | 964.168 | 958.021 to 967.776 | 1.0 % | 20 |  |
| decode-image/qr-unicode | gozxing-default | 243.794 | 242.285 to 247.328 | 2.1 % | 81 |  |
| decode-image/qr-unicode | gozxing-v3 | 228.693 | 228.075 to 247.603 | 8.5 % | 82 |  |
| decode-image/qr-unicode | go-qr-default | 77.211 | 76.805 to 77.580 | 1.0 % | 255 |  |
| decode-image/qr-unicode | go-qr-v3 | 77.516 | 76.937 to 78.822 | 2.4 % | 252 |  |
| encode/qr-wifi | featherqr-jit | 1.092 | 1.084 to 1.141 | 5.2 % | 17226 |  |
| encode/qr-wifi | featherqr-jit-noavx | 1.881 | 1.869 to 1.964 | 5.0 % | 10188 |  |
| encode/qr-wifi | featherqr-aot-default | 2.377 | 2.376 to 2.509 | 5.6 % | 7897 |  |
| encode/qr-wifi | featherqr-aot-v3 | 1.372 | 1.344 to 1.384 | 2.9 % | 14198 |  |
| encode/qr-wifi | fast_qr-default | 31.519 | 31.458 to 32.888 | 4.5 % | 591 |  |
| encode/qr-wifi | fast_qr-v3 | 30.920 | 30.679 to 32.896 | 7.2 % | 612 |  |
| encode/qr-wifi | zxingcpp-default | 39.014 | 38.974 to 39.795 | 2.1 % | 500 |  |
| encode/qr-wifi | zxingcpp-v3 | 38.869 | 38.616 to 39.048 | 1.1 % | 500 |  |
| encode/qr-wifi | zint-default | 19.778 | 19.765 to 20.746 | 5.0 % | 979 |  |
| encode/qr-wifi | zint-v3 | 19.342 | 19.243 to 19.688 | 2.3 % | 1009 |  |
| encode/qr-wifi | zxingcpp-net | 40.113 | 39.694 to 42.636 | 7.3 % | 470 |  |
| encode/qr-wifi | zxingcpp-net-own | 38.283 | 38.154 to 40.002 | 4.8 % | 493 |  |
| encode/qr-wifi | zxing-net | 48.154 | 47.308 to 52.334 | 10.4 % | 385 |  |
| encode/qr-wifi | qrcoder | 37.334 | 37.193 to 39.065 | 5.0 % | 515 |  |
| encode/qr-wifi | qrcodegenerator | 3.168 | 3.090 to 3.226 | 4.3 % | 6109 |  |
| encode/qr-wifi | codeglyphx | 60.463 | 59.787 to 63.648 | 6.4 % | 312 |  |
| encode/qr-wifi | zxing-java | 39.527 | 38.244 to 43.710 | 13.8 % | 2284 |  |
| encode/qr-wifi | libqrencode | 21.965 | 21.687 to 23.262 | 7.2 % | 861 |  |
| encode/qr-wifi | qrcode-default | 154.872 | 154.425 to 160.894 | 4.2 % | 121 |  |
| encode/qr-wifi | qrcode-v3 | 154.059 | 153.480 to 163.609 | 6.6 % | 123 |  |
| encode/qr-wifi | gozxing-default | 66.839 | 66.314 to 74.010 | 11.5 % | 274 |  |
| encode/qr-wifi | gozxing-v3 | 68.070 | 67.626 to 75.705 | 11.9 % | 257 |  |
| encode/qr-wifi | go-qrcode-default | 135.101 | 134.594 to 149.200 | 10.8 % | 134 |  |
| encode/qr-wifi | go-qrcode-v3 | 141.408 | 132.219 to 191.561 | 42.0 % | 105 |  |
| encode/qr-wifi | go-qr-default | 12.639 | 12.501 to 13.931 | 11.3 % | 1436 |  |
| encode/qr-wifi | go-qr-v3 | 12.212 | 12.117 to 13.522 | 11.5 % | 1472 |  |
| decode-matrix/qr-wifi | featherqr-jit | 0.441 | 0.418 to 0.497 | 18.0 % | 40869 |  |
| decode-matrix/qr-wifi | featherqr-jit-noavx | 0.505 | 0.490 to 0.525 | 6.9 % | 38311 |  |
| decode-matrix/qr-wifi | featherqr-aot-default | 0.538 | 0.528 to 0.562 | 6.2 % | 34182 |  |
| decode-matrix/qr-wifi | featherqr-aot-v3 | 0.502 | 0.499 to 0.525 | 5.2 % | 36242 |  |
| decode-matrix/qr-wifi | rqrr-default | 120.279 | 120.256 to 126.481 | 5.2 % | 157 |  |
| decode-matrix/qr-wifi | rqrr-v3 | 120.314 | 120.282 to 126.628 | 5.3 % | 159 |  |
| decode-matrix/qr-wifi | zxingcpp-default | 5.779 | 5.746 to 6.071 | 5.6 % | 3276 |  |
| decode-matrix/qr-wifi | zxingcpp-v3 | 5.267 | 5.239 to 5.574 | 6.4 % | 3566 |  |
| decode-matrix/qr-wifi | zxing-net | 6.844 | 6.749 to 6.903 | 2.2 % | 2867 |  |
| decode-matrix/qr-wifi | codeglyphx | 5.631 | 5.550 to 5.839 | 5.1 % | 3384 |  |
| decode-matrix/qr-wifi | zxing-java | 6.192 | 6.051 to 6.356 | 4.9 % | 15594 |  |
| decode-matrix/qr-wifi | quirc-default | 4.948 | 4.905 to 5.171 | 5.4 % | 3908 |  |
| decode-matrix/qr-wifi | quirc-v3 | 4.765 | 4.752 to 5.131 | 7.9 % | 3966 |  |
| decode-matrix/qr-wifi | gozxing-default | 8.786 | 8.612 to 9.401 | 9.0 % | 2137 |  |
| decode-matrix/qr-wifi | gozxing-v3 | 8.338 | 8.320 to 9.014 | 8.3 % | 2212 |  |
| decode-image/qr-wifi | featherqr-jit | 14.281 | 14.172 to 14.972 | 5.6 % | 1330 |  |
| decode-image/qr-wifi | featherqr-jit-noavx | 16.135 | 16.070 to 16.991 | 5.7 % | 1175 |  |
| decode-image/qr-wifi | featherqr-aot-default | 19.509 | 19.505 to 20.732 | 6.3 % | 960 |  |
| decode-image/qr-wifi | featherqr-aot-v3 | 15.348 | 15.264 to 16.183 | 6.0 % | 1235 |  |
| decode-image/qr-wifi | featherqr-jit-fast | 14.360 | 14.264 to 15.085 | 5.7 % | 1313 |  |
| decode-image/qr-wifi | rqrr-default | 3746.959 | 3739.370 to 3924.883 | 5.0 % | 5 |  |
| decode-image/qr-wifi | rqrr-v3 | 2509.401 | 2504.557 to 2655.645 | 6.0 % | 7 |  |
| decode-image/qr-wifi | zxingcpp-default | 66.576 | 66.487 to 69.495 | 4.5 % | 286 |  |
| decode-image/qr-wifi | zxingcpp-v3 | 71.936 | 71.832 to 75.962 | 5.7 % | 263 |  |
| decode-image/qr-wifi | zxingcpp-net | 48.337 | 48.021 to 51.052 | 6.3 % | 391 |  |
| decode-image/qr-wifi | zxingcpp-net-own | 70.247 | 70.099 to 73.990 | 5.5 % | 268 |  |
| decode-image/qr-wifi | zxing-net | 207.670 | 200.853 to 220.301 | 9.4 % | 90 |  |
| decode-image/qr-wifi | codeglyphx | 375.117 | 372.419 to 397.636 | 6.7 % | 50 |  |
| decode-image/qr-wifi | boofcv | 359.821 | 356.705 to 382.604 | 7.2 % | 256 |  |
| decode-image/qr-wifi | zxing-java | 127.817 | 120.557 to 128.738 | 6.4 % | 773 |  |
| decode-image/qr-wifi | quirc-default | 505.944 | 505.365 to 521.561 | 3.2 % | 38 |  |
| decode-image/qr-wifi | quirc-v3 | 403.896 | 403.201 to 405.672 | 0.6 % | 47 |  |
| decode-image/qr-wifi | zbar | 778.836 | 777.716 to 792.737 | 1.9 % | 25 |  |
| decode-image/qr-wifi | gozxing-default | 190.906 | 190.407 to 200.648 | 5.4 % | 98 |  |
| decode-image/qr-wifi | gozxing-v3 | 179.854 | 179.601 to 194.060 | 8.0 % | 105 |  |
| decode-image/qr-wifi | go-qr-default | 62.855 | 62.347 to 66.629 | 6.8 % | 257 |  |
| decode-image/qr-wifi | go-qr-v3 | 63.383 | 62.882 to 65.679 | 4.4 % | 298 |  |
| encode/microqr-numeric | featherqr-jit | 0.123 | 0.121 to 0.131 | 8.1 % | 128265 |  |
| encode/microqr-numeric | featherqr-jit-noavx | 0.151 | 0.148 to 0.162 | 9.1 % | 91476 |  |
| encode/microqr-numeric | featherqr-aot-default | 0.182 | 0.177 to 0.191 | 7.8 % | 94115 |  |
| encode/microqr-numeric | featherqr-aot-v3 | 0.156 | 0.155 to 0.167 | 7.3 % | 107066 |  |
| encode/microqr-numeric | zxingcpp-default | 3.844 | 3.764 to 4.013 | 6.5 % | 4956 |  |
| encode/microqr-numeric | zxingcpp-v3 | 3.602 | 3.575 to 3.853 | 7.7 % | 5217 |  |
| encode/microqr-numeric | zint-default | 1.250 | 1.237 to 1.313 | 6.0 % | 14537 |  |
| encode/microqr-numeric | zint-v3 | 1.303 | 1.279 to 1.360 | 6.2 % | 14484 |  |
| encode/microqr-numeric | zxingcpp-net | 3.978 | 3.927 to 4.155 | 5.7 % | 4752 |  |
| encode/microqr-numeric | zxingcpp-net-own | 3.870 | 3.796 to 4.037 | 6.2 % | 4995 |  |
| encode/microqr-numeric | qrcoder | 2.949 | 2.888 to 3.162 | 9.3 % | 6440 |  |
| encode/microqr-numeric | codeglyphx | 2.105 | 2.066 to 2.189 | 5.8 % | 8909 |  |
| encode/microqr-numeric | libqrencode | 0.874 | 0.867 to 0.895 | 3.2 % | 20857 |  |
| encode/microqr-numeric | qrcode-default | 2.096 | 2.073 to 2.174 | 4.8 % | 8966 |  |
| encode/microqr-numeric | qrcode-v3 | 2.033 | 1.994 to 2.115 | 6.0 % | 9362 |  |
| decode-matrix/microqr-numeric | featherqr-jit | 0.176 | 0.175 to 0.187 | 7.2 % | 100757 |  |
| decode-matrix/microqr-numeric | featherqr-jit-noavx | 0.206 | 0.193 to 0.215 | 10.3 % | 91910 |  |
| decode-matrix/microqr-numeric | featherqr-aot-default | 0.204 | 0.204 to 0.216 | 5.6 % | 87017 |  |
| decode-matrix/microqr-numeric | featherqr-aot-v3 | 0.191 | 0.186 to 0.201 | 8.0 % | 89285 |  |
| decode-matrix/microqr-numeric | zxingcpp-default | 1.357 | 1.353 to 1.448 | 7.0 % | 13608 |  |
| decode-matrix/microqr-numeric | zxingcpp-v3 | 1.343 | 1.336 to 1.432 | 7.2 % | 13773 |  |
| decode-matrix/microqr-numeric | codeglyphx | 1.095 | 1.079 to 1.212 | 12.1 % | 16152 |  |
| decode-image/microqr-numeric | featherqr-jit | 3.953 | 3.914 to 4.127 | 5.4 % | 4818 |  |
| decode-image/microqr-numeric | featherqr-jit-noavx | 4.406 | 4.357 to 4.723 | 8.3 % | 4236 |  |
| decode-image/microqr-numeric | featherqr-aot-default | 5.287 | 5.264 to 5.600 | 6.4 % | 3543 |  |
| decode-image/microqr-numeric | featherqr-aot-v3 | 4.322 | 4.296 to 4.574 | 6.4 % | 4368 |  |
| decode-image/microqr-numeric | zxingcpp-default | 69.867 | 69.627 to 73.710 | 5.8 % | 270 |  |
| decode-image/microqr-numeric | zxingcpp-v3 | 67.909 | 67.755 to 72.027 | 6.3 % | 277 |  |
| decode-image/microqr-numeric | zxingcpp-net | 66.257 | 66.151 to 70.167 | 6.1 % | 282 |  |
| decode-image/microqr-numeric | zxingcpp-net-own | 71.373 | 71.184 to 77.721 | 9.2 % | 257 |  |
| decode-image/microqr-numeric | codeglyphx | 86.282 | 85.575 to 89.340 | 4.4 % | 222 |  |
| decode-image/microqr-numeric | boofcv | 129.128 | 127.615 to 135.970 | 6.5 % | 739 |  |
| encode/microqr-alphanumeric | featherqr-jit | 0.149 | 0.143 to 0.154 | 7.2 % | 117547 |  |
| encode/microqr-alphanumeric | featherqr-jit-noavx | 0.188 | 0.186 to 0.203 | 8.9 % | 89959 |  |
| encode/microqr-alphanumeric | featherqr-aot-default | 0.238 | 0.237 to 0.256 | 8.2 % | 73138 |  |
| encode/microqr-alphanumeric | featherqr-aot-v3 | 0.179 | 0.178 to 0.192 | 7.7 % | 93536 |  |
| encode/microqr-alphanumeric | zxingcpp-default | 4.417 | 4.365 to 4.664 | 6.8 % | 4254 |  |
| encode/microqr-alphanumeric | zxingcpp-v3 | 4.272 | 4.197 to 4.423 | 5.3 % | 4451 |  |
| encode/microqr-alphanumeric | zint-default | 1.537 | 1.523 to 1.608 | 5.6 % | 12152 |  |
| encode/microqr-alphanumeric | zint-v3 | 1.603 | 1.579 to 1.674 | 5.9 % | 11832 |  |
| encode/microqr-alphanumeric | zxingcpp-net | 4.668 | 4.576 to 4.949 | 8.0 % | 4001 |  |
| encode/microqr-alphanumeric | zxingcpp-net-own | 4.462 | 4.414 to 4.687 | 6.1 % | 4222 |  |
| encode/microqr-alphanumeric | qrcoder | 4.112 | 4.031 to 4.350 | 7.8 % | 4070 |  |
| encode/microqr-alphanumeric | codeglyphx | 3.052 | 3.030 to 3.244 | 7.0 % | 6141 |  |
| encode/microqr-alphanumeric | libqrencode | 1.201 | 1.192 to 1.260 | 5.6 % | 15523 |  |
| encode/microqr-alphanumeric | qrcode-default | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| encode/microqr-alphanumeric | qrcode-v3 | NaN | NaN to NaN | NaN | 0 | round 0: 15x15 matrix does not decode; round 1: 15x15 matrix does not decode; round 2: 15x15 matrix does not decode; round 3: 15x15 matrix does not decode; round 4: 15x15 matrix does not decode |
| decode-matrix/microqr-alphanumeric | featherqr-jit | 0.238 | 0.233 to 0.269 | 15.3 % | 76546 |  |
| decode-matrix/microqr-alphanumeric | featherqr-jit-noavx | 0.269 | 0.260 to 0.281 | 7.9 % | 70950 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-default | 0.271 | 0.269 to 0.283 | 5.1 % | 67848 |  |
| decode-matrix/microqr-alphanumeric | featherqr-aot-v3 | 0.268 | 0.264 to 0.273 | 3.3 % | 68345 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-default | 2.098 | 2.083 to 2.219 | 6.5 % | 9109 |  |
| decode-matrix/microqr-alphanumeric | zxingcpp-v3 | 2.120 | 2.107 to 2.223 | 5.5 % | 8973 |  |
| decode-matrix/microqr-alphanumeric | codeglyphx | 1.436 | 1.411 to 1.634 | 15.5 % | 12396 |  |
| decode-image/microqr-alphanumeric | featherqr-jit | 5.254 | 5.226 to 5.388 | 3.1 % | 3632 |  |
| decode-image/microqr-alphanumeric | featherqr-jit-noavx | 5.594 | 5.542 to 5.750 | 3.7 % | 3455 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-default | 6.736 | 6.712 to 7.131 | 6.2 % | 2790 |  |
| decode-image/microqr-alphanumeric | featherqr-aot-v3 | 5.832 | 5.737 to 6.104 | 6.3 % | 3270 |  |
| decode-image/microqr-alphanumeric | zxingcpp-default | 74.571 | 74.431 to 79.235 | 6.4 % | 252 |  |
| decode-image/microqr-alphanumeric | zxingcpp-v3 | 73.466 | 73.203 to 77.844 | 6.3 % | 256 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net | 70.841 | 70.781 to 75.036 | 6.0 % | 266 |  |
| decode-image/microqr-alphanumeric | zxingcpp-net-own | 76.829 | 76.196 to 81.599 | 7.0 % | 243 |  |
| decode-image/microqr-alphanumeric | codeglyphx | 116.031 | 113.974 to 121.259 | 6.3 % | 168 |  |
| decode-image/microqr-alphanumeric | boofcv | 153.987 | 152.036 to 164.403 | 8.0 % | 642 |  |
| encode/microqr-byte | featherqr-jit | 0.145 | 0.144 to 0.153 | 6.1 % | 116279 |  |
| encode/microqr-byte | featherqr-jit-noavx | 0.238 | 0.229 to 0.244 | 6.3 % | 76067 |  |
| encode/microqr-byte | featherqr-aot-default | 0.264 | 0.258 to 0.268 | 3.6 % | 71712 |  |
| encode/microqr-byte | featherqr-aot-v3 | 0.197 | 0.186 to 0.203 | 8.7 % | 88137 |  |
| encode/microqr-byte | zxingcpp-default | 4.719 | 4.671 to 4.980 | 6.5 % | 4080 |  |
| encode/microqr-byte | zxingcpp-v3 | 4.585 | 4.554 to 4.848 | 6.4 % | 4099 |  |
| encode/microqr-byte | zint-default | 1.607 | 1.604 to 1.710 | 6.6 % | 11597 |  |
| encode/microqr-byte | zint-v3 | 1.706 | 1.695 to 1.790 | 5.6 % | 11098 |  |
| encode/microqr-byte | zxingcpp-net | 4.973 | 4.950 to 5.225 | 5.5 % | 3795 |  |
| encode/microqr-byte | zxingcpp-net-own | 4.781 | 4.770 to 5.069 | 6.3 % | 3945 |  |
| encode/microqr-byte | qrcoder | 5.212 | 5.177 to 5.608 | 8.3 % | 3594 |  |
| encode/microqr-byte | codeglyphx | 3.832 | 3.795 to 3.917 | 3.2 % | 5164 |  |
| encode/microqr-byte | libqrencode | 1.630 | 1.608 to 1.722 | 7.0 % | 11388 |  |
| encode/microqr-byte | qrcode-default | 3.668 | 3.596 to 3.702 | 2.9 % | 5255 |  |
| encode/microqr-byte | qrcode-v3 | 3.430 | 3.420 to 3.534 | 3.3 % | 5548 |  |
| decode-matrix/microqr-byte | featherqr-jit | 0.294 | 0.287 to 0.306 | 6.6 % | 62516 |  |
| decode-matrix/microqr-byte | featherqr-jit-noavx | 0.315 | 0.312 to 0.315 | 1.0 % | 61114 |  |
| decode-matrix/microqr-byte | featherqr-aot-default | 0.342 | 0.337 to 0.343 | 1.7 % | 54841 |  |
| decode-matrix/microqr-byte | featherqr-aot-v3 | 0.331 | 0.327 to 0.351 | 7.2 % | 54294 |  |
| decode-matrix/microqr-byte | zxingcpp-default | 2.170 | 2.159 to 2.181 | 1.0 % | 8660 |  |
| decode-matrix/microqr-byte | zxingcpp-v3 | 2.176 | 2.168 to 2.301 | 6.1 % | 8638 |  |
| decode-matrix/microqr-byte | codeglyphx | 2.158 | 2.126 to 2.292 | 7.7 % | 8925 |  |
| decode-image/microqr-byte | featherqr-jit | 4.885 | 4.812 to 5.080 | 5.5 % | 4024 |  |
| decode-image/microqr-byte | featherqr-jit-noavx | 5.402 | 5.372 to 5.485 | 2.1 % | 3626 |  |
| decode-image/microqr-byte | featherqr-aot-default | 6.669 | 6.655 to 6.691 | 0.5 % | 2963 |  |
| decode-image/microqr-byte | featherqr-aot-v3 | 5.301 | 5.285 to 5.315 | 0.6 % | 3717 |  |
| decode-image/microqr-byte | zxingcpp-default | 74.846 | 74.697 to 74.934 | 0.3 % | 266 |  |
| decode-image/microqr-byte | zxingcpp-v3 | 74.168 | 73.919 to 74.326 | 0.5 % | 268 |  |
| decode-image/microqr-byte | zxingcpp-net | 70.455 | 70.373 to 70.813 | 0.6 % | 281 |  |
| decode-image/microqr-byte | zxingcpp-net-own | 76.944 | 76.528 to 77.225 | 0.9 % | 257 |  |
| decode-image/microqr-byte | codeglyphx | 143.581 | 142.308 to 148.328 | 4.2 % | 135 |  |
| decode-image/microqr-byte | boofcv | 168.644 | 168.621 to 172.632 | 2.4 % | 581 |  |
| encode/rmqr-numeric | featherqr-jit | 0.148 | 0.147 to 0.148 | 1.1 % | 113431 |  |
| encode/rmqr-numeric | featherqr-jit-noavx | 0.153 | 0.152 to 0.155 | 1.8 % | 115645 |  |
| encode/rmqr-numeric | featherqr-aot-default | 0.171 | 0.169 to 0.172 | 2.1 % | 100781 |  |
| encode/rmqr-numeric | featherqr-aot-v3 | 0.158 | 0.158 to 0.161 | 1.6 % | 108271 |  |
| encode/rmqr-numeric | zxingcpp-default | 3.773 | 3.711 to 3.830 | 3.2 % | 5186 |  |
| encode/rmqr-numeric | zxingcpp-v3 | 3.690 | 3.665 to 3.706 | 1.1 % | 5350 |  |
| encode/rmqr-numeric | zint-default | 1.173 | 1.156 to 1.229 | 6.3 % | 16048 |  |
| encode/rmqr-numeric | zint-v3 | 1.155 | 1.143 to 1.291 | 12.7 % | 15410 |  |
| encode/rmqr-numeric | zxingcpp-net | 3.763 | 3.747 to 3.791 | 1.2 % | 5214 |  |
| encode/rmqr-numeric | zxingcpp-net-own | 3.840 | 3.782 to 3.848 | 1.7 % | 5148 |  |
| encode/rmqr-numeric | codeglyphx | 1.433 | 1.375 to 1.522 | 10.2 % | 12975 |  |
| decode-matrix/rmqr-numeric | featherqr-jit | 0.121 | 0.120 to 0.122 | 2.1 % | 130318 |  |
| decode-matrix/rmqr-numeric | featherqr-jit-noavx | 0.158 | 0.151 to 0.161 | 6.2 % | 104497 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-default | 0.175 | 0.174 to 0.176 | 0.8 % | 97577 |  |
| decode-matrix/rmqr-numeric | featherqr-aot-v3 | 0.141 | 0.140 to 0.142 | 1.4 % | 126609 |  |
| decode-matrix/rmqr-numeric | zxingcpp-default | 1.940 | 1.925 to 1.945 | 1.0 % | 10167 |  |
| decode-matrix/rmqr-numeric | zxingcpp-v3 | 1.845 | 1.841 to 1.859 | 1.0 % | 10635 |  |
| decode-matrix/rmqr-numeric | codeglyphx | 1.919 | 1.882 to 2.013 | 6.8 % | 9803 |  |
| decode-image/rmqr-numeric | featherqr-jit | 4.847 | 4.817 to 4.866 | 1.0 % | 4097 |  |
| decode-image/rmqr-numeric | featherqr-jit-noavx | 5.494 | 5.477 to 5.573 | 1.7 % | 3590 |  |
| decode-image/rmqr-numeric | featherqr-aot-default | 7.031 | 7.002 to 7.069 | 1.0 % | 2797 |  |
| decode-image/rmqr-numeric | featherqr-aot-v3 | 5.319 | 5.303 to 5.382 | 1.5 % | 3698 |  |
| decode-image/rmqr-numeric | zxingcpp-default | 86.189 | 86.020 to 86.452 | 0.5 % | 231 |  |
| decode-image/rmqr-numeric | zxingcpp-v3 | 84.479 | 84.371 to 84.927 | 0.7 % | 234 |  |
| decode-image/rmqr-numeric | zxingcpp-net | 79.997 | 79.985 to 80.137 | 0.2 % | 247 |  |
| decode-image/rmqr-numeric | zxingcpp-net-own | 88.257 | 88.082 to 88.708 | 0.7 % | 224 |  |
| encode/rmqr-alphanumeric | featherqr-jit | 0.265 | 0.258 to 0.286 | 10.8 % | 66788 |  |
| encode/rmqr-alphanumeric | featherqr-jit-noavx | 0.299 | 0.288 to 0.304 | 5.3 % | 63550 |  |
| encode/rmqr-alphanumeric | featherqr-aot-default | 0.337 | 0.331 to 0.350 | 5.6 % | 56055 |  |
| encode/rmqr-alphanumeric | featherqr-aot-v3 | 0.257 | 0.253 to 0.264 | 4.2 % | 71805 |  |
| encode/rmqr-alphanumeric | zxingcpp-default | 7.235 | 7.206 to 7.291 | 1.2 % | 2717 |  |
| encode/rmqr-alphanumeric | zxingcpp-v3 | 7.000 | 6.980 to 7.034 | 0.8 % | 2835 |  |
| encode/rmqr-alphanumeric | zint-default | 2.906 | 2.886 to 2.935 | 1.7 % | 6770 |  |
| encode/rmqr-alphanumeric | zint-v3 | 2.860 | 2.852 to 2.906 | 1.9 % | 6837 |  |
| encode/rmqr-alphanumeric | zxingcpp-net | 7.195 | 7.122 to 7.233 | 1.5 % | 2731 |  |
| encode/rmqr-alphanumeric | zxingcpp-net-own | 7.219 | 7.162 to 14.044 | 95.3 % | 2091 |  |
| encode/rmqr-alphanumeric | codeglyphx | 3.269 | 3.218 to 3.284 | 2.0 % | 6017 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit | 0.225 | 0.212 to 0.248 | 15.9 % | 72089 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-jit-noavx | 0.300 | 0.274 to 0.314 | 13.2 % | 56763 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-default | 0.317 | 0.315 to 0.320 | 1.6 % | 58748 |  |
| decode-matrix/rmqr-alphanumeric | featherqr-aot-v3 | 0.236 | 0.235 to 0.248 | 5.6 % | 76524 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-default | 4.439 | 4.187 to 4.556 | 8.3 % | 4354 |  |
| decode-matrix/rmqr-alphanumeric | zxingcpp-v3 | 4.251 | 4.222 to 4.288 | 1.6 % | 4640 |  |
| decode-matrix/rmqr-alphanumeric | codeglyphx | 5.421 | 5.407 to 5.469 | 1.1 % | 3628 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit | 7.857 | 7.607 to 8.032 | 5.4 % | 2464 |  |
| decode-image/rmqr-alphanumeric | featherqr-jit-noavx | 8.861 | 8.809 to 9.232 | 4.8 % | 2142 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-default | 11.671 | 11.656 to 11.687 | 0.3 % | 1703 |  |
| decode-image/rmqr-alphanumeric | featherqr-aot-v3 | 8.647 | 8.643 to 8.668 | 0.3 % | 2289 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-default | 165.083 | 164.860 to 165.354 | 0.3 % | 120 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-v3 | 162.014 | 161.629 to 163.390 | 1.1 % | 121 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net | 154.343 | 154.054 to 154.427 | 0.2 % | 128 |  |
| decode-image/rmqr-alphanumeric | zxingcpp-net-own | 168.816 | 168.382 to 169.257 | 0.5 % | 117 |  |
| encode/rmqr-byte | featherqr-jit | 0.740 | 0.716 to 0.749 | 4.5 % | 25509 |  |
| encode/rmqr-byte | featherqr-jit-noavx | 1.142 | 1.124 to 1.175 | 4.5 % | 16793 |  |
| encode/rmqr-byte | featherqr-aot-default | 1.149 | 1.145 to 1.164 | 1.6 % | 17027 |  |
| encode/rmqr-byte | featherqr-aot-v3 | 0.810 | 0.802 to 0.817 | 1.8 % | 24041 |  |
| encode/rmqr-byte | zxingcpp-default | 21.459 | 21.407 to 21.553 | 0.7 % | 918 |  |
| encode/rmqr-byte | zxingcpp-v3 | 21.309 | 21.178 to 21.465 | 1.3 % | 934 |  |
| encode/rmqr-byte | zint-default | 9.865 | 9.845 to 9.903 | 0.6 % | 2015 |  |
| encode/rmqr-byte | zint-v3 | 9.624 | 9.605 to 9.690 | 0.9 % | 2048 |  |
| encode/rmqr-byte | zxingcpp-net | 21.550 | 21.450 to 32.054 | 49.2 % | 732 |  |
| encode/rmqr-byte | zxingcpp-net-own | 21.482 | 21.448 to 21.558 | 0.5 % | 922 |  |
| encode/rmqr-byte | codeglyphx | 12.529 | 12.376 to 12.707 | 2.6 % | 1568 |  |
| decode-matrix/rmqr-byte | featherqr-jit | 0.631 | 0.623 to 0.636 | 2.1 % | 30131 |  |
| decode-matrix/rmqr-byte | featherqr-jit-noavx | 0.917 | 0.898 to 0.933 | 3.9 % | 20927 |  |
| decode-matrix/rmqr-byte | featherqr-aot-default | 1.043 | 1.037 to 1.046 | 0.8 % | 18774 |  |
| decode-matrix/rmqr-byte | featherqr-aot-v3 | 0.687 | 0.682 to 0.689 | 1.0 % | 28247 |  |
| decode-matrix/rmqr-byte | zxingcpp-default | 16.399 | 14.936 to 16.578 | 10.0 % | 1198 |  |
| decode-matrix/rmqr-byte | zxingcpp-v3 | 15.644 | 15.579 to 15.702 | 0.8 % | 1268 |  |
| decode-matrix/rmqr-byte | codeglyphx | 24.213 | 23.903 to 24.303 | 1.7 % | 821 |  |
| decode-image/rmqr-byte | featherqr-jit | 20.422 | 19.984 to 20.778 | 3.9 % | 964 |  |
| decode-image/rmqr-byte | featherqr-jit-noavx | 24.216 | 24.039 to 24.740 | 2.9 % | 794 |  |
| decode-image/rmqr-byte | featherqr-aot-default | 32.854 | 32.806 to 32.996 | 0.6 % | 605 |  |
| decode-image/rmqr-byte | featherqr-aot-v3 | 23.121 | 23.035 to 23.328 | 1.3 % | 857 |  |
| decode-image/rmqr-byte | zxingcpp-default | 346.418 | 345.560 to 347.537 | 0.6 % | 57 |  |
| decode-image/rmqr-byte | zxingcpp-v3 | 345.006 | 344.202 to 345.921 | 0.5 % | 57 |  |
| decode-image/rmqr-byte | zxingcpp-net | 311.079 | 310.130 to 312.027 | 0.6 % | 63 |  |
| decode-image/rmqr-byte | zxingcpp-net-own | 355.570 | 355.261 to 355.852 | 0.2 % | 55 |  |

Median µs, and in brackets the median over featherqr-jit's (above 1 is slower). An empty cell is an operation the library does not offer.

| Entry | featherqr-jit | featherqr-jit-noavx | featherqr-aot-default | featherqr-aot-v3 | fast_qr-default | fast_qr-v3 | zxingcpp-default | zxingcpp-v3 | zint-default | zint-v3 | zxingcpp-net | zxingcpp-net-own | zxing-net | qrcoder | qrcodegenerator | codeglyphx | zxing-java | libqrencode | qrcode-default | qrcode-v3 | gozxing-default | gozxing-v3 | go-qrcode-default | go-qrcode-v3 | go-qr-default | go-qr-v3 | rqrr-default | rqrr-v3 | quirc-default | quirc-v3 | featherqr-jit-fast | boofcv | zbar |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| encode/qr-numeric | 0.744 (1.00) | 1.222 (1.64) | 1.538 (2.07) | 0.921 (1.24) | 18.500 (24.86) | 18.296 (24.59) | 20.187 (27.13) | 19.608 (26.35) | 10.246 (13.77) | 9.891 (13.29) | 20.513 (27.57) | 19.448 (26.13) | 22.230 (29.87) | 16.778 (22.55) | 2.392 (3.21) | 40.415 (54.31) | 19.163 (25.75) | 11.549 (15.52) | 70.776 (95.11) | 71.351 (95.88) | 27.822 (37.39) | 28.041 (37.68) | 47.653 (64.04) | 46.498 (62.48) | 8.656 (11.63) | 8.305 (11.16) |  |  |  |  |  |  |  |
| decode-matrix/qr-numeric | 0.266 (1.00) | 0.295 (1.11) | 0.316 (1.18) | 0.279 (1.05) |  |  | 3.025 (11.36) | 2.665 (10.01) |  |  |  |  | 1.614 (6.06) |  |  | 2.309 (8.67) | 1.481 (5.56) |  |  |  | 2.852 (10.71) | 2.669 (10.02) |  |  |  |  | 25.887 (97.20) | 25.952 (97.45) | 1.595 (5.99) | 1.548 (5.81) |  |  |  |
| decode-image/qr-numeric | 10.462 (1.00) | 11.645 (1.11) | 13.667 (1.31) | 11.050 (1.06) |  |  | 65.142 (6.23) | 67.946 (6.49) |  |  | 52.734 (5.04) | 67.706 (6.47) | 117.232 (11.21) |  |  | 227.530 (21.75) | 75.574 (7.22) |  |  |  | 111.341 (10.64) | 106.156 (10.15) |  |  | 40.739 (3.89) | 42.456 (4.06) | 2781.670 (265.88) | 1797.868 (171.84) | 376.548 (35.99) | 294.227 (28.12) | 10.479 (1.00) | 268.198 (25.63) | 460.471 (44.01) |
| encode/qr-alphanumeric | 0.928 (1.00) | 1.601 (1.72) | 2.054 (2.21) | 1.184 (1.28) | 24.375 (26.26) | 23.966 (25.82) | 28.555 (30.77) | 27.985 (30.15) | 14.441 (15.56) | 14.031 (15.12) | 28.938 (31.18) | 27.248 (29.36) | 31.425 (33.86) | 25.622 (27.61) | 2.927 (3.15) | 49.238 (53.05) | 27.377 (29.50) | 16.500 (17.78) | 108.836 (117.27) | 108.849 (117.28) | 43.489 (46.86) | 44.255 (47.68) | 77.219 (83.20) | 76.144 (82.04) | 10.733 (11.56) | 10.368 (11.17) |  |  |  |  |  |  |  |
| decode-matrix/qr-alphanumeric | 0.335 (1.00) | 0.373 (1.11) | 0.414 (1.24) | 0.404 (1.20) |  |  | 4.126 (12.31) | 3.739 (11.16) |  |  |  |  | 3.041 (9.08) |  |  | 3.630 (10.84) | 2.804 (8.37) |  |  |  | 4.567 (13.63) | 4.334 (12.93) |  |  |  |  | 54.145 (161.60) | 54.234 (161.86) | 2.995 (8.94) | 2.831 (8.45) |  |  |  |
| decode-image/qr-alphanumeric | 13.024 (1.00) | 14.512 (1.11) | 17.357 (1.33) | 13.677 (1.05) |  |  | 55.739 (4.28) | 60.552 (4.65) |  |  | 39.773 (3.05) | 58.687 (4.51) | 151.838 (11.66) |  |  | 289.328 (22.21) | 98.532 (7.57) |  |  |  | 149.910 (11.51) | 141.443 (10.86) |  |  | 50.544 (3.88) | 52.392 (4.02) | 3423.428 (262.85) | 2238.549 (171.88) | 464.090 (35.63) | 366.039 (28.10) | 12.926 (0.99) | 317.706 (24.39) | 605.150 (46.46) |
| encode/qr-url | 1.146 (1.00) | 1.968 (1.72) | 2.466 (2.15) | 1.450 (1.27) | 31.992 (27.92) | 31.076 (27.12) | 39.153 (34.17) | 38.882 (33.93) | 19.901 (17.37) | 19.348 (16.89) | 40.640 (35.47) | 38.298 (33.42) | 48.371 (42.22) | 38.185 (33.33) | 3.220 (2.81) | 58.855 (51.37) | 42.906 (37.45) | 22.138 (19.32) | 154.598 (134.93) | 154.469 (134.81) | 66.844 (58.34) | 68.514 (59.80) | 135.531 (118.29) | 138.762 (121.11) | 12.715 (11.10) | 12.583 (10.98) |  |  |  |  |  |  |  |
| decode-matrix/qr-url | 0.418 (1.00) | 0.502 (1.20) | 0.523 (1.25) | 0.484 (1.16) |  |  | 5.826 (13.95) | 5.307 (12.71) |  |  |  |  | 6.983 (16.72) |  |  | 6.247 (14.96) | 6.210 (14.87) |  |  |  | 8.517 (20.39) | 8.428 (20.18) |  |  |  |  | 121.013 (289.73) | 120.993 (289.68) | 4.785 (11.46) | 4.782 (11.45) |  |  |  |
| decode-image/qr-url | 15.248 (1.00) | 17.121 (1.12) | 20.522 (1.35) | 16.061 (1.05) |  |  | 65.411 (4.29) | 70.460 (4.62) |  |  | 47.087 (3.09) | 69.162 (4.54) | 207.108 (13.58) |  |  | 374.462 (24.56) | 127.704 (8.38) |  |  |  | 198.754 (13.03) | 182.088 (11.94) |  |  | 63.371 (4.16) | 63.934 (4.19) | 3762.637 (246.77) | 2518.708 (165.19) | 512.903 (33.64) | 411.088 (26.96) | 15.172 (1.00) | 356.137 (23.36) | 761.757 (49.96) |
| encode/qr-unicode | 1.200 (1.00) | 2.342 (1.95) | 2.899 (2.42) | 1.521 (1.27) | 39.910 (33.27) | 39.217 (32.69) | 56.538 (47.13) | 58.544 (48.81) | 27.366 (22.81) | 26.521 (22.11) | rejected | rejected | 108.759 (90.67) | 54.109 (45.11) | 3.736 (3.11) | 78.947 (65.82) | 55.335 (46.13) | 29.239 (24.38) | rejected | rejected | 118.109 (98.46) | 152.116 (126.82) | 233.537 (194.69) | 250.763 (209.06) | 15.535 (12.95) | 15.259 (12.72) |  |  |  |  |  |  |  |
| decode-matrix/qr-unicode | 0.535 (1.00) | 0.685 (1.28) | 0.712 (1.33) | 0.649 (1.21) |  |  | 7.829 (14.65) | 7.108 (13.30) |  |  |  |  | 11.525 (21.56) |  |  | 9.528 (17.82) | 11.038 (20.65) |  |  |  | 14.504 (27.13) | 13.979 (26.15) |  |  |  |  | 224.312 (419.61) | 223.882 (418.81) | 7.211 (13.49) | 6.980 (13.06) |  |  |  |
| decode-image/qr-unicode | 16.557 (1.00) | 18.985 (1.15) | 23.278 (1.41) | 17.731 (1.07) |  |  | 77.424 (4.68) | 83.532 (5.05) |  |  | 56.400 (3.41) | 81.908 (4.95) | 255.094 (15.41) |  |  | 470.537 (28.42) | 159.161 (9.61) |  |  |  | 243.794 (14.72) | 228.693 (13.81) |  |  | 77.211 (4.66) | 77.516 (4.68) | 4118.922 (248.77) | 2831.426 (171.01) | 551.387 (33.30) | 444.432 (26.84) | 16.699 (1.01) | 430.228 (25.98) | 964.168 (58.23) |
| encode/qr-wifi | 1.092 (1.00) | 1.881 (1.72) | 2.377 (2.18) | 1.372 (1.26) | 31.519 (28.87) | 30.920 (28.32) | 39.014 (35.73) | 38.869 (35.60) | 19.778 (18.11) | 19.342 (17.72) | 40.113 (36.74) | 38.283 (35.06) | 48.154 (44.11) | 37.334 (34.20) | 3.168 (2.90) | 60.463 (55.38) | 39.527 (36.20) | 21.965 (20.12) | 154.872 (141.85) | 154.059 (141.11) | 66.839 (61.22) | 68.070 (62.35) | 135.101 (123.74) | 141.408 (129.52) | 12.639 (11.58) | 12.212 (11.18) |  |  |  |  |  |  |  |
| decode-matrix/qr-wifi | 0.441 (1.00) | 0.505 (1.15) | 0.538 (1.22) | 0.502 (1.14) |  |  | 5.779 (13.12) | 5.267 (11.96) |  |  |  |  | 6.844 (15.53) |  |  | 5.631 (12.78) | 6.192 (14.06) |  |  |  | 8.786 (19.94) | 8.338 (18.93) |  |  |  |  | 120.279 (273.02) | 120.314 (273.09) | 4.948 (11.23) | 4.765 (10.82) |  |  |  |
| decode-image/qr-wifi | 14.281 (1.00) | 16.135 (1.13) | 19.509 (1.37) | 15.348 (1.07) |  |  | 66.576 (4.66) | 71.936 (5.04) |  |  | 48.337 (3.38) | 70.247 (4.92) | 207.670 (14.54) |  |  | 375.117 (26.27) | 127.817 (8.95) |  |  |  | 190.906 (13.37) | 179.854 (12.59) |  |  | 62.855 (4.40) | 63.383 (4.44) | 3746.959 (262.38) | 2509.401 (175.72) | 505.944 (35.43) | 403.896 (28.28) | 14.360 (1.01) | 359.821 (25.20) | 778.836 (54.54) |
| encode/microqr-numeric | 0.123 (1.00) | 0.151 (1.23) | 0.182 (1.48) | 0.156 (1.27) |  |  | 3.844 (31.18) | 3.602 (29.22) | 1.250 (10.14) | 1.303 (10.57) | 3.978 (32.27) | 3.870 (31.40) |  | 2.949 (23.92) |  | 2.105 (17.08) |  | 0.874 (7.09) | 2.096 (17.00) | 2.033 (16.49) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-numeric | 0.176 (1.00) | 0.206 (1.17) | 0.204 (1.16) | 0.191 (1.09) |  |  | 1.357 (7.72) | 1.343 (7.64) |  |  |  |  |  |  |  | 1.095 (6.23) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-numeric | 3.953 (1.00) | 4.406 (1.11) | 5.287 (1.34) | 4.322 (1.09) |  |  | 69.867 (17.68) | 67.909 (17.18) |  |  | 66.257 (16.76) | 71.373 (18.06) |  |  |  | 86.282 (21.83) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 129.128 (32.67) |  |
| encode/microqr-alphanumeric | 0.149 (1.00) | 0.188 (1.26) | 0.238 (1.60) | 0.179 (1.20) |  |  | 4.417 (29.64) | 4.272 (28.66) | 1.537 (10.31) | 1.603 (10.76) | 4.668 (31.32) | 4.462 (29.93) |  | 4.112 (27.59) |  | 3.052 (20.48) |  | 1.201 (8.05) | rejected | rejected |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-alphanumeric | 0.238 (1.00) | 0.269 (1.13) | 0.271 (1.14) | 0.268 (1.12) |  |  | 2.098 (8.81) | 2.120 (8.90) |  |  |  |  |  |  |  | 1.436 (6.03) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-alphanumeric | 5.254 (1.00) | 5.594 (1.06) | 6.736 (1.28) | 5.832 (1.11) |  |  | 74.571 (14.19) | 73.466 (13.98) |  |  | 70.841 (13.48) | 76.829 (14.62) |  |  |  | 116.031 (22.08) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 153.987 (29.31) |  |
| encode/microqr-byte | 0.145 (1.00) | 0.238 (1.64) | 0.264 (1.81) | 0.197 (1.36) |  |  | 4.719 (32.47) | 4.585 (31.55) | 1.607 (11.06) | 1.706 (11.74) | 4.973 (34.22) | 4.781 (32.90) |  | 5.212 (35.86) |  | 3.832 (26.36) |  | 1.630 (11.21) | 3.668 (25.24) | 3.430 (23.60) |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/microqr-byte | 0.294 (1.00) | 0.315 (1.07) | 0.342 (1.16) | 0.331 (1.13) |  |  | 2.170 (7.39) | 2.176 (7.41) |  |  |  |  |  |  |  | 2.158 (7.35) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/microqr-byte | 4.885 (1.00) | 5.402 (1.11) | 6.669 (1.37) | 5.301 (1.09) |  |  | 74.846 (15.32) | 74.168 (15.18) |  |  | 70.455 (14.42) | 76.944 (15.75) |  |  |  | 143.581 (29.40) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  | 168.644 (34.53) |  |
| encode/rmqr-numeric | 0.148 (1.00) | 0.153 (1.03) | 0.171 (1.16) | 0.158 (1.07) |  |  | 3.773 (25.55) | 3.690 (24.99) | 1.173 (7.94) | 1.155 (7.82) | 3.763 (25.49) | 3.840 (26.00) |  |  |  | 1.433 (9.70) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-numeric | 0.121 (1.00) | 0.158 (1.31) | 0.175 (1.45) | 0.141 (1.17) |  |  | 1.940 (16.05) | 1.845 (15.27) |  |  |  |  |  |  |  | 1.919 (15.88) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-numeric | 4.847 (1.00) | 5.494 (1.13) | 7.031 (1.45) | 5.319 (1.10) |  |  | 86.189 (17.78) | 84.479 (17.43) |  |  | 79.997 (16.50) | 88.257 (18.21) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-alphanumeric | 0.265 (1.00) | 0.299 (1.13) | 0.337 (1.27) | 0.257 (0.97) |  |  | 7.235 (27.30) | 7.000 (26.41) | 2.906 (10.96) | 2.860 (10.79) | 7.195 (27.15) | 7.219 (27.24) |  |  |  | 3.269 (12.34) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-alphanumeric | 0.225 (1.00) | 0.300 (1.33) | 0.317 (1.41) | 0.236 (1.05) |  |  | 4.439 (19.71) | 4.251 (18.87) |  |  |  |  |  |  |  | 5.421 (24.07) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-alphanumeric | 7.857 (1.00) | 8.861 (1.13) | 11.671 (1.49) | 8.647 (1.10) |  |  | 165.083 (21.01) | 162.014 (20.62) |  |  | 154.343 (19.64) | 168.816 (21.49) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| encode/rmqr-byte | 0.740 (1.00) | 1.142 (1.54) | 1.149 (1.55) | 0.810 (1.10) |  |  | 21.459 (29.01) | 21.309 (28.81) | 9.865 (13.34) | 9.624 (13.01) | 21.550 (29.14) | 21.482 (29.05) |  |  |  | 12.529 (16.94) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-matrix/rmqr-byte | 0.631 (1.00) | 0.917 (1.45) | 1.043 (1.65) | 0.687 (1.09) |  |  | 16.399 (26.00) | 15.644 (24.80) |  |  |  |  |  |  |  | 24.213 (38.39) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
| decode-image/rmqr-byte | 20.422 (1.00) | 24.216 (1.19) | 32.854 (1.61) | 23.121 (1.13) |  |  | 346.418 (16.96) | 345.006 (16.89) |  |  | 311.079 (15.23) | 355.570 (17.41) |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |  |
