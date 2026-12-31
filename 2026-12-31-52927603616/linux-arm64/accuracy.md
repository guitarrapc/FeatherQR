# Accuracy

Every library reads every image once, untimed, through its default build. Each is handed the same grey pixels, told the symbology, and makes the call the run times.
A sample set's image is read upright and at the three other right angles. Its text file names one text, and another text is the symbol in another character set or text format, or another symbol in the image. BoofCV's photographs are labelled with corners, not texts, so a text counts only when the set holds it twice: another library read it from the same photograph, or any library from another one. The ZXingCpp package wraps zxing-cpp, and FeatherQR Fast is FeatherQR at ImageDecodeEffort.Fast, so neither of a pair confirms the other's read.

## zxing-cpp-samples/qr, 548 images

| Library | CLI | Read | Another text | Nothing | Error | Timed out | Crashed | Skipped |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| FeatherQR 2.0.0-rc.3 | featherqr-jit | 499 | 4 | 45 | 0 | 0 | 0 | 0 |
| FeatherQR Fast 2.0.0-rc.3 | featherqr-jit-fast | 498 | 4 | 46 | 0 | 0 | 0 | 0 |
| zxing-cpp 3.2.3 | zxingcpp-default | 482 | 8 | 58 | 0 | 0 | 0 | 0 |
| ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | zxingcpp-net | 482 | 8 | 58 | 0 | 0 | 0 | 0 |
| go-qr 2.7.0 | go-qr-default | 476 | 4 | 68 | 0 | 0 | 0 | 0 |
| CodeGlyphX 3.2.0+fa41cdcb99e64c1ca531359e01bce7c998a53864 | codeglyphx | 416 | 48 | 84 | 0 | 0 | 0 | 0 |
| gozxing 0.1.1 | gozxing-default | 380 | 4 | 164 | 0 | 0 | 0 | 0 |
| ZXing 3.6.0 | zxing-java | 376 | 4 | 168 | 0 | 0 | 0 | 0 |
| zbar 0.23.93 | zbar | 371 | 37 | 140 | 0 | 0 | 0 | 0 |
| BoofCV 1.6.0 | boofcv | 345 | 40 | 163 | 0 | 0 | 0 | 0 |
| ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | zxing-net | 332 | 50 | 166 | 0 | 0 | 0 | 0 |
| rqrr 0.11.0 | rqrr-default | 217 | 0 | 329 | 2 | 0 | 0 | 0 |
| quirc 1.2 | quirc-default | 208 | 44 | 296 | 0 | 0 | 0 | 0 |

| Library | qrcode-1 (32) | qrcode-2 (224) | qrcode-3 (72) | qrcode-4 (96) | qrcode-5 (64) | qrcode-6 (60) |
|---|---:|---:|---:|---:|---:|---:|
| FeatherQR | 32 | 204 | 68 | 71 | 64 | 60 |
| FeatherQR Fast | 32 | 204 | 67 | 71 | 64 | 60 |
| zxing-cpp | 32 | 194 | 72 | 60 | 64 | 60 |
| ZXingCpp | 32 | 194 | 72 | 60 | 64 | 60 |
| go-qr | 32 | 179 | 69 | 72 | 64 | 60 |
| CodeGlyphX | 32 | 140 | 48 | 72 | 64 | 60 |
| gozxing | 21 | 138 | 48 | 53 | 64 | 56 |
| ZXing | 21 | 135 | 48 | 52 | 64 | 56 |
| zbar | 32 | 116 | 65 | 54 | 48 | 56 |
| BoofCV | 31 | 107 | 48 | 63 | 36 | 60 |
| ZXing.Net | 21 | 92 | 46 | 53 | 64 | 56 |
| rqrr | 13 | 82 | 29 | 28 | 35 | 30 |
| quirc | 14 | 74 | 26 | 43 | 16 | 35 |

Read by another library and not by FeatherQR: 28.

- qrcode-2/#258.webp at 0: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX
- qrcode-2/#258.webp at 90: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX
- qrcode-2/#258.webp at 180: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX
- qrcode-2/#258.webp at 270: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX
- qrcode-2/16.webp at 0: zxing-cpp, ZXingCpp
- qrcode-2/16.webp at 90: zxing-cpp, ZXingCpp, zbar
- qrcode-2/16.webp at 180: zxing-cpp, ZXingCpp, zbar
- qrcode-2/16.webp at 270: zxing-cpp, ZXingCpp, zbar
- qrcode-2/33.png at 0: gozxing, ZXing
- qrcode-2/33.png at 90: gozxing, ZXing
- qrcode-2/33.png at 180: gozxing, ZXing
- qrcode-2/33.png at 270: gozxing, ZXing
- qrcode-3/03.webp at 0: zxing-cpp, ZXingCpp, go-qr
- qrcode-3/03.webp at 90: zxing-cpp, ZXingCpp, go-qr, gozxing, ZXing, ZXing.Net
- qrcode-3/03.webp at 180: zxing-cpp, ZXingCpp, go-qr
- qrcode-3/03.webp at 270: zxing-cpp, ZXingCpp, go-qr, gozxing, ZXing, ZXing.Net
- qrcode-4/08.webp at 0: CodeGlyphX, zbar, BoofCV
- qrcode-4/08.webp at 90: CodeGlyphX, BoofCV
- qrcode-4/08.webp at 180: CodeGlyphX, BoofCV, rqrr
- qrcode-4/08.webp at 270: CodeGlyphX, BoofCV
- qrcode-4/29.webp at 0: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX, gozxing, ZXing, zbar, BoofCV, ZXing.Net
- qrcode-4/29.webp at 90: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX, gozxing, ZXing, zbar, BoofCV, ZXing.Net
- qrcode-4/29.webp at 180: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX, gozxing, ZXing, zbar, ZXing.Net
- qrcode-4/29.webp at 270: zxing-cpp, ZXingCpp, go-qr, CodeGlyphX, gozxing, ZXing, BoofCV, ZXing.Net
- qrcode-4/30.webp at 0: go-qr
- qrcode-4/30.webp at 90: go-qr
- qrcode-4/30.webp at 180: go-qr
- qrcode-4/30.webp at 270: go-qr

## zxing-cpp-samples/microqr, 64 images

| Library | CLI | Read | Another text | Nothing | Error | Timed out | Crashed | Skipped |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| FeatherQR 2.0.0-rc.3 | featherqr-jit | 64 | 0 | 0 | 0 | 0 | 0 | 0 |
| zxing-cpp 3.2.3 | zxingcpp-default | 64 | 0 | 0 | 0 | 0 | 0 | 0 |
| ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | zxingcpp-net | 64 | 0 | 0 | 0 | 0 | 0 | 0 |
| BoofCV 1.6.0 | boofcv | 59 | 0 | 5 | 0 | 0 | 0 | 0 |
| CodeGlyphX 3.2.0+fa41cdcb99e64c1ca531359e01bce7c998a53864 | codeglyphx | 43 | 8 | 13 | 0 | 0 | 0 | 0 |

Read by another library and not by FeatherQR: 0.

## zxing-cpp-samples/rmqr, 12 images

| Library | CLI | Read | Another text | Nothing | Error | Timed out | Crashed | Skipped |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| FeatherQR 2.0.0-rc.3 | featherqr-jit | 12 | 0 | 0 | 0 | 0 | 0 | 0 |
| zxing-cpp 3.2.3 | zxingcpp-default | 12 | 0 | 0 | 0 | 0 | 0 | 0 |
| ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | zxingcpp-net | 12 | 0 | 0 | 0 | 0 | 0 | 0 |

Read by another library and not by FeatherQR: 0.

## boofcv/qr, 536 images

| Library | CLI | Read | Unconfirmed | Nothing | Error | Timed out | Crashed | Skipped |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| FeatherQR 2.0.0-rc.3 | featherqr-jit | 459 | 0 | 77 | 0 | 0 | 0 | 0 |
| FeatherQR Fast 2.0.0-rc.3 | featherqr-jit-fast | 443 | 0 | 93 | 0 | 0 | 0 | 0 |
| go-qr 2.7.0 | go-qr-default | 430 | 0 | 106 | 0 | 0 | 0 | 0 |
| zxing-cpp 3.2.3 | zxingcpp-default | 398 | 0 | 138 | 0 | 0 | 0 | 0 |
| ZXingCpp 0.5.7+ec4fed3acc534e1c53b83f2c172dfc5d2b07fb82 | zxingcpp-net | 398 | 0 | 138 | 0 | 0 | 0 | 0 |
| CodeGlyphX 3.2.0+fa41cdcb99e64c1ca531359e01bce7c998a53864 | codeglyphx | 382 | 0 | 95 | 58 | 1 | 0 | 0 |
| BoofCV 1.6.0 | boofcv | 350 | 0 | 186 | 0 | 0 | 0 | 0 |
| quirc 1.2 | quirc-default | 262 | 0 | 274 | 0 | 0 | 0 | 0 |
| rqrr 0.11.0 | rqrr-default | 246 | 0 | 290 | 0 | 0 | 0 | 0 |
| zbar 0.23.93 | zbar | 243 | 0 | 293 | 0 | 0 | 0 | 0 |
| ZXing 3.6.0 | zxing-java | 174 | 0 | 362 | 0 | 0 | 0 | 0 |
| ZXing.Net 0.16.11+a334de0239ee1cbd2aadef3396929fa031d2292b | zxing-net | 153 | 0 | 383 | 0 | 0 | 0 | 0 |
| gozxing 0.1.1 | gozxing-default | 152 | 0 | 384 | 0 | 0 | 0 | 0 |

| Library | blurred (45) | bright_spots (32) | brightness (28) | close (40) | curved (50) | damaged (37) | glare (50) | high_version (33) | lots (7) | monitor (17) | nominal (65) | noncompliant (16) | pathological (23) | perspective (35) | rotations (44) | shadows (14) |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| FeatherQR | 34 | 27 | 27 | 40 | 38 | 22 | 33 | 32 | 7 | 17 | 62 | 16 | 18 | 28 | 44 | 14 |
| FeatherQR Fast | 34 | 23 | 21 | 40 | 38 | 21 | 32 | 31 | 5 | 17 | 61 | 16 | 18 | 28 | 44 | 14 |
| go-qr | 37 | 18 | 23 | 40 | 37 | 16 | 33 | 27 | 7 | 17 | 59 | 15 | 19 | 25 | 44 | 13 |
| zxing-cpp | 32 | 13 | 27 | 40 | 35 | 9 | 21 | 32 | 7 | 17 | 62 | 14 | 10 | 22 | 44 | 13 |
| ZXingCpp | 32 | 13 | 27 | 40 | 35 | 9 | 21 | 32 | 7 | 17 | 62 | 14 | 10 | 22 | 44 | 13 |
| CodeGlyphX | 35 | 26 | 22 | 20 | 35 | 19 | 36 | 6 | 7 | 12 | 54 | 16 | 22 | 15 | 44 | 13 |
| BoofCV | 22 | 17 | 25 | 40 | 34 | 7 | 14 | 15 | 7 | 13 | 60 | 3 | 10 | 28 | 44 | 11 |
| quirc | 16 | 0 | 10 | 38 | 14 | 11 | 11 | 3 | 7 | 12 | 46 | 5 | 12 | 24 | 44 | 9 |
| rqrr | 13 | 11 | 13 | 27 | 17 | 9 | 12 | 2 | 7 | 3 | 43 | 2 | 10 | 22 | 44 | 11 |
| zbar | 20 | 11 | 18 | 5 | 21 | 8 | 18 | 8 | 7 | 0 | 47 | 10 | 15 | 14 | 28 | 13 |
| ZXing | 11 | 8 | 17 | 2 | 18 | 3 | 11 | 2 | 3 | 0 | 42 | 5 | 7 | 13 | 24 | 8 |
| ZXing.Net | 12 | 6 | 8 | 2 | 18 | 3 | 11 | 2 | 2 | 0 | 41 | 2 | 7 | 13 | 19 | 7 |
| gozxing | 12 | 6 | 9 | 2 | 17 | 4 | 11 | 2 | 2 | 0 | 39 | 2 | 7 | 13 | 19 | 7 |

Read by another library and not by FeatherQR: 21.

- blurred/image008.jpg at 0: go-qr, CodeGlyphX
- blurred/image016.jpg at 0: go-qr
- blurred/image021.jpg at 0: go-qr
- blurred/image040.jpg at 0: CodeGlyphX
- bright_spots/image016.jpg at 0: go-qr
- brightness/image012.jpg at 0: zxing-cpp, ZXingCpp, CodeGlyphX, rqrr
- curved/image016.jpg at 0: zxing-cpp, ZXingCpp
- curved/image039.jpg at 0: CodeGlyphX
- glare/image002.jpg at 0: CodeGlyphX
- glare/image004.jpg at 0: CodeGlyphX
- glare/image005.jpg at 0: go-qr
- glare/image026.jpg at 0: CodeGlyphX, zbar
- glare/image033.jpg at 0: go-qr, CodeGlyphX
- glare/image034.jpg at 0: CodeGlyphX
- glare/image037.jpg at 0: go-qr, zxing-cpp, ZXingCpp, CodeGlyphX, BoofCV
- high_version/image030.jpg at 0: go-qr, zxing-cpp, ZXingCpp, zbar
- nominal/image003.jpg at 0: go-qr, zxing-cpp, ZXingCpp, CodeGlyphX, BoofCV
- pathological/image003.png at 0: CodeGlyphX, rqrr
- pathological/image004.png at 0: CodeGlyphX
- pathological/image010.png at 0: go-qr, CodeGlyphX
- pathological/image017.png at 0: zxing-cpp, ZXingCpp, CodeGlyphX, BoofCV, quirc
