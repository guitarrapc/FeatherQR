# Releasing

The four packages (`FeatherQR`, `FeatherQR.SkiaSharp`, `FeatherQR.Gs1`, `SkiaSharp.QrCode`) share a version. The release workflow packs and publishes them together, and redeploys the Playground from the same tag.

## Version

Change the version by hand in `Directory.Build.props`, in the `PackageReference` example of the root `README.md` and in the two of `src/SkiaSharp.QrCode/README.md`, then regenerate the API page:

```sh
dotnet run tools/public_api.cs -- --html -o src/FeatherQR.Playground/wwwroot/api/index.html
```

Commit the page as generated. An editor that reformats it fails the Playground tests. `tools/bump_version.cs` does not compile (CS0106) and knows neither prerelease versions nor the second README.

The Unity sample restores FeatherQR from nuget.org, so its version moves after the packages are published: in `samples/Unity/Assets/packages.config` and in the `packages.config` example of `samples/Unity/README.md`.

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

Run the [Unity sample](../../samples/Unity/README.md)'s player check with Unity 6 on Mono and on IL2CPP. They run the netstandard2.1 build, which no test host runs, and Mono's JIT once made every Standard QR read throw while the test suite passed ([lessons learned](specs/qrcode-symbologies.md#lessons-learned)). Open the sample once as its README says, so that NuGetForUnity restores the published version, copy the Release build of `src/FeatherQR` over `samples/Unity/Assets/Packages/FeatherQR.<version>/lib/netstandard2.1/FeatherQR.dll`, then build each player and run it. A passing check exits with code 0. Run these from a POSIX shell such as Git Bash, which waits for Unity and its players to exit, where PowerShell returns at once:

```sh
Unity.exe -batchmode -quit -projectPath samples/Unity -executeMethod FeatherQRSample.Editor.SampleBuild.BuildMono
samples/Unity/Builds/6000.7.0b11/Mono/FeatherQRSample.exe -featherqr-check check
Unity.exe -batchmode -quit -projectPath samples/Unity -executeMethod FeatherQRSample.Editor.SampleBuild.BuildIL2CPP
samples/Unity/Builds/6000.7.0b11/IL2CPP/FeatherQRSample.exe -featherqr-check check
```

The player exits with code 1 when it reports a failed check or cannot write a report file.

The check leaves the camera off, so no camera frame reaches the camera helpers in the sample's `FeatherQRUnity.cs`. On a machine with a camera, also run one player with `-featherqr-camera` and the number of seconds each read may take, and hold a printed QR Code upright in front of the camera. The player reads it with the sample's camera reader and with each camera helper, runs the camera checks that `ScreenReader.cs` lists, and exits with code 1 when a read finds nothing or a check fails:

```sh
samples/Unity/Builds/6000.7.0b11/Mono/FeatherQRSample.exe -featherqr-check check -featherqr-camera 60
```

## After a release

Once the packages are on nuget.org, set `PackageValidationBaselineVersion` to the published version in `FeatherQR`, `FeatherQR.SkiaSharp` and `FeatherQR.Gs1`, and move the [Unity sample's version](#version). The `SkiaSharp.QrCode` metapackage runs no package validation.
