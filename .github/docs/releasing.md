# Releasing

The four packages (`FeatherQR`, `FeatherQR.SkiaSharp`, `FeatherQR.Gs1`, `SkiaSharp.QrCode`) share a version. The release workflow packs and publishes them together, and redeploys the Playground from the same tag.

## Version

Change the version by hand in `Directory.Build.props`, in the `PackageReference` example of the root `README.md` and in the two of `src/SkiaSharp.QrCode/README.md`, then regenerate the API page:

```sh
dotnet run tools/public_api.cs -- --html -o src/FeatherQR.Playground/wwwroot/api/index.html
```

Commit the page as generated. An editor that reformats it fails the Playground tests. `tools/bump_version.cs` does not compile (CS0106) and knows neither prerelease versions nor the second README.

## Checks before a release

The spot-checks run by hand. Compare each with its last result in the [oracle matrix](specs/qrcode-test-fixtures.md#oracle-capability-matrix), and explain a different result before the release. The Kanji and Structured Append results predate the reader update of 2026-10-26, so check a difference there against that update first.

```sh
dotnet run --project tools/QRInteropFixtures -c Release -- spot-check-microqr
dotnet run --project tools/QRInteropFixtures -c Release -- spot-check-rmqr
dotnet run --project tools/QRInteropFixtures -c Release -- spot-check-kanji
dotnet run --project tools/QRInteropFixtures -c Release -- spot-check-structured-append
dotnet run --project tools/QRInteropFixtures -c Release -- spot-check-fnc1
dotnet run --project tools/QRInteropFixtures -c Release -- spot-check-gs1
```

Scan printed or displayed symbols with phones, above all Kanji mode and Structured Append, which no committed fixture can prove a phone accepts. Standard QR is read with the phone's own scanner and Google Lens, on iPhone and Android. Micro QR and rMQR are read with Denso Wave's 「クルクル - QRコードリーダー」, because neither phone's own scanner reads them.

| Symbol | Content |
|---|---|
| Standard QR, `AllowKanji` | 「こんにちは世界」 (one Kanji segment, 1-M) |
| Standard QR, `AllowKanji` | 700 characters of Japanese at M (version 27 or above, a 12-bit count) |
| Standard QR, `AllowKanji`, `Optimal` | 「価格は\100~200円です、日本語のテキスト」 (`\` and `~` in Byte runs) |
| Micro QR, `AllowKanji` | 「日本語」 (M3), and 「日本語日本\」 under `Optimal` |
| rMQR, `AllowKanji`, `Optimal` | 「日本語のテキストです、ようこそ」 and 「~/設定/日本語のテキスト」 |
| Structured Append, `AllowKanji`, `Optimal` | 「こんにちは世界、QRコードの分割テストです。」 three times, at versions up to 3-M (a Kanji set, parity 176) |
| Structured Append, `EciMode.Utf8` | The same text (a UTF-8 set, parity 6) |
| Standard QR, ECI 26 UTF-8 | 「日本語～」 |
| Standard QR, Kanji with no ECI | 「日本語」 |

On 2026-10-01 (iOS 26.5 and Android 17) the iPhone apps read both of the last two rows and Android read only ECI 26 UTF-8, which is why Standard QR writes UTF-8 by default and Kanji only on request. Google ML Kit documents that it does not recognize QR codes in the ECI mode. If Android stops reading ECI 26 UTF-8, that is a finding about the default output.

## After 2.0.0 ships

Set `PackageValidationBaselineVersion` to `2.0.0` in `FeatherQR`, `FeatherQR.SkiaSharp` and `FeatherQR.Gs1`. The `SkiaSharp.QrCode` metapackage runs no package validation.
