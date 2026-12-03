# FeatherQR in Unity

FeatherQR generates and reads QR Code, Micro QR and rMQR symbols in Unity with no native plugin and no other library. This folder shows how, with code you can copy and a sample project.

It works in Unity 6.7 (6000.7.0b11) and Unity 7 (7000.0.0a23), on Mono, IL2CPP and CoreCLR.

## Install

1. Add [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) to `Packages/manifest.json`:

   ```json
   "com.github-glitchenzo.nugetforunity": "https://github.com/GlitchEnzo/NuGetForUnity.git?path=/src/NuGetForUnity#v4.5.0"
   ```

2. In Unity, open **NuGet > Manage NuGet Packages**, search for FeatherQR and install it. FeatherQR 2.0.0-rc.1 is a prerelease, so let the window show prereleases.
3. Copy [FeatherQRUnity.cs](Assets/FeatherQRSample/FeatherQRUnity.cs) into your project. Change its namespace if you like.

On Unity 7, NuGetForUnity 4.5.0 cannot pick a target framework yet. Add `targetFramework="net10.0"` to FeatherQR's line in `Assets/packages.config`:

```xml
<package id="FeatherQR" version="2.0.0-rc.1" manuallyInstalled="true" targetFramework="net10.0" />
```

FeatherQR knows nothing of Unity. It writes pixels into a byte span and reads luminance from one. `FeatherQRUnity.cs` connects it to Unity's textures and meshes:

| Helper | What it does | FeatherQR API it calls |
| --- | --- | --- |
| `ToTexture2D`, `WriteTo` | Draws a symbol into a `Texture2D` | `SymbolImageWriter.TryWritePixels` |
| `ToMesh` | Makes a mesh of the dark modules, flat or as blocks | `GetModuleRectangles()` |
| `GetLuminance` | Reads a `Texture2D` or `WebCamTexture` as luminance | `LuminanceConverter.Convert` |
| `ToLuminance` | Converts copied pixels, on any thread | `LuminanceConverter.Convert` |
| `DecodeSymbols` | Reads every symbol in a `Texture2D` | `SymbolDecoder.DecodeImageSymbols` |
| `ReadSymbolsAsync` | Reads a `WebCamTexture` until a frame holds a symbol, on a worker thread, with every decoder or one | `SymbolDecoder.DecodeImageSymbols`, or one symbology's decoder |

## Show a QR Code

```csharp
using FeatherQR;
using FeatherQRSample;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShowQRCode : MonoBehaviour
{
    [SerializeField] private RawImage image;

    private void Start()
    {
        var symbol = QRCodeGenerator.Create("https://github.com/guitarrapc/FeatherQR", QREccLevel.M);
        image.texture = symbol.ToTexture2D(FeatherQRUnity.OneTexelPerModule);
    }
}
```

The texture has one texel a module and point filtering, so the edges stay sharp at any size.

To show new text, write it into the same texture. `WriteTo` resizes the texture when the symbol size changes:

```csharp
QRCodeGenerator.Create(text, QREccLevel.M).WriteTo(texture, FeatherQRUnity.OneTexelPerModule);
```

### Micro QR, rMQR and styles

Each symbology has its own generator. All three take the same image options. The finder patterns stay square in every module style.

```csharp
var micro = MicroQRCodeGenerator.Create("SKU-0042-B", MicroQREccLevel.M).ToTexture2D(FeatherQRUnity.OneTexelPerModule);
var rmqr = RmQRCodeGenerator.Create("LOT 2026-12 / CABLE A17", RmQREccLevel.M).ToTexture2D(FeatherQRUnity.OneTexelPerModule);

// Round modules need more than one pixel a module, and bilinear filtering to look smooth when scaled.
var styled = QRCodeGenerator.Create("Hello", QREccLevel.M).ToTexture2D(new SymbolImageOptions
{
    ModulePixelSize = 8,
    ModuleStyle = ModuleStyle.Circle,
    DarkColor = new SymbolColor(0x1F, 0x3A, 0x8A),
    LightColor = new SymbolColor(0xF3, 0xF6, 0xFC),
});
styled.filterMode = FilterMode.Bilinear;
```

Unity 6 compiles C# 9, where `with` on FeatherQR's option structs fails with CS8773. Use an object initializer, as above. Unity 7 accepts `with`.

### A 3D symbol

`ToMesh` puts the symbol's center at the origin, facing -Z. A depth above zero turns each dark rectangle into a block.

```csharp
var symbol = QRCodeGenerator.Create("Hello", QREccLevel.M);
var moduleSize = 2f / symbol.Size; // two units across
GetComponent<MeshFilter>().sharedMesh = symbol.ToMesh(moduleSize, depth: moduleSize);
```

The mesh has only the dark modules. Put a light plate behind it, as [QRCodeBlocks.cs](Assets/FeatherQRSample/QRCodeBlocks.cs) does, so that a camera or a phone can read it.

## Read symbols

### From a texture

```csharp
// The texture must be readable: turn on Read/Write in its import settings.
foreach (var symbol in texture.DecodeSymbols())
    Debug.Log($"{symbol.Symbology}: {symbol.Text}");
```

`SymbolDecoder` finds every QR Code, Micro QR and rMQR symbol in the image. `Corners` gives each symbol's four corners, with rows counted from the top.

### From a camera

A game usually reads a QR Code in a scan mode:

1. The player enters scan mode, and the camera starts.
2. The game reads frame after frame until one holds a symbol.
3. The game leaves scan mode and frees the camera.
4. The game uses the text.

The component below is that scan mode. Turn its GameObject on to start a scan. When it reads a symbol, it turns itself off and calls `onScanned` with the text. Turning it off, or destroying it, ends the scan at any time and frees the camera.

```csharp
using System;
using System.Threading;
using FeatherQRSample;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed class QRScanMode : MonoBehaviour
{
    [SerializeField] private RawImage preview;
    [SerializeField] private UnityEvent<string> onScanned;

    private CancellationTokenSource _scan;

    private async void OnEnable()
    {
        using var scan = new CancellationTokenSource();
        _scan = scan;
        var camera = new WebCamTexture();
        preview.texture = camera;
        camera.Play();
        try
        {
            var symbols = await camera.ReadSymbolsAsync(scan.Token);
            gameObject.SetActive(false);
            onScanned.Invoke(symbols[0].Text);
        }
        catch (OperationCanceledException)
        {
            // Scan mode ended before a read.
        }
        finally
        {
            if (_scan == scan)
                _scan = null;
            camera.Stop();
            Destroy(camera);
        }
    }

    private void OnDisable() => _scan?.Cancel();
}
```

To look for one symbology only, pass its decoder. It runs faster than `SymbolDecoder`, and finds no other kind:

```csharp
var codes = await camera.ReadSymbolsAsync(
    (luminance, width, height, token) => QRCodeDecoder.DecodeImageSymbols(luminance, width, height, token), scan.Token);
```

To keep reading and collect each symbol once, drop the ones you have in the decoder delegate, and call `ReadSymbolsAsync` in a loop. Each call returns when a frame holds a new symbol:

```csharp
var seen = new HashSet<string>();
while (true)
{
    var added = await camera.ReadSymbolsAsync(
        (luminance, width, height, token) => SymbolDecoder.DecodeImageSymbols(luminance, width, height, token)
            .Where(s => seen.Add(s.Text)).ToArray(), scan.Token);
    // Show the new symbols here.
}
```

`ReadSymbolsAsync` copies each frame on the main thread, because Unity objects work only there. It decodes the frame on a worker thread, so the frame rate holds, and returns on the main thread. The buffers stay inside the method, so no two threads use them at once. The delegate runs on the worker. Touch the `seen` set only there.

The sample's readers add more:

- [CameraReader.cs](Assets/FeatherQRSample/CameraReader.cs) is the same scan mode with more: it asks for camera permission, picks a camera by name, turns the picture upright, and reports a camera that sends nothing. It also collects. For each symbol, it copies the part of the frame inside the symbol's `Corners`, in the delegate, because the helper reuses its frame buffer. [ScannedSymbol.cs](Assets/FeatherQRSample/ScannedSymbol.cs) keeps that picture with the version and the pixels per module. [ScanPanel.cs](Assets/FeatherQRSample/ScanPanel.cs) shows them.
- [ScreenReader.cs](Assets/FeatherQRSample/ScreenReader.cs) reads the screen. It copies the pixels with `ReadPixels` on the main thread, and runs `ToLuminance` and the decoder on a worker.

### Things to know

- Unity stores texture rows bottom first. FeatherQR writes and reads them top first. The helpers flip the rows. If you skip the flip, the decoders still read the mirrored symbol.
- Unity decodes compressed textures, such as DXT1, on the CPU through `GetPixels32`.
- Anything drawn over a symbol's quiet zone can stop the read. `ScreenReader` hides its frames for the captured frame, and shows them only when **Frames** is on.
- A camera can send no picture and report no error. On Windows, check Settings > Privacy & security > Camera. `CameraReader` reports this after five seconds.

## Speed and backends

| Unity | Backend | FeatherQR build | Vector paths |
| --- | --- | --- | --- |
| 6.7 | Mono | netstandard2.1 | No |
| 6.7 | IL2CPP | netstandard2.1 | No |
| 7 | CoreCLR | net10.0 | Yes |
| 7 | IL2CPP | net10.0 | No |

Unity 7 with CoreCLR runs FeatherQR as fast as .NET 10. The other backends run the scalar paths. On them, generating and decoding run several times slower, and converting a camera frame to luminance runs tens of times slower. Generating a symbol still takes a small part of a frame.

On Mono, FeatherQR 2.0.0-rc.1 throws `NullReferenceException` when it reads a QR Code. `SymbolDecoder` then throws for any image that holds one. Generating works, and so do the Micro QR and rMQR decoders. The next release fixes this.

## The sample project

Open `Assets/FeatherQRSample/Demo.unity` and press Play.

### What it shows

Eight cards, each with one symbol, its symbology, the text it holds, and the result of the last screen read.

| Card | Symbology | Drawn with |
| --- | --- | --- |
| uGUI RawImage | QR Code | A `Texture2D` in a `RawImage` |
| SpriteRenderer | Micro QR | A sprite in the world |
| uGUI RawImage | rMQR | A `Texture2D` in a `RawImage` |
| Styled modules | QR Code | Circle modules in two colors |
| 3D textured quad | QR Code | A texture on a quad, at an angle |
| 3D block mesh | QR Code | `ToMesh` blocks in front of a plate |
| UI Toolkit Image | QR Code | A `Texture2D` in a UI Toolkit `Image` |
| Your text | QR Code | A `RawImage` that encodes what you type |

The screen reader reads the whole screen once a second. Each card shows whether the last read found its symbol. The controls:

- **Read now** reads the screen at once. **Auto read** turns the read every second on or off.
- **Frames** marks each symbol the last read found with a frame in its symbology's color. It is off at first. The reads go on either way.
- **Motion** swings the quad and the blocks.
- Drag the quad or the blocks to turn them, up to 60 degrees left or right and 45 degrees up or down. Double-click to turn them back. At a steep angle the symbol stops reading, and its card shows it.
- Type into the last card and press **Make** to encode new text.
- **Camera** enters scan mode. Pick **All**, **QR Code**, **Micro QR** or **rMQR** to choose what it looks for. When the camera reads a symbol, it stops, and the panel shows the text with **Copy**, **Scan again** and **Done**. Beside the text, it shows the part of the frame the decoder read, in grey, with the symbol's corners, version and pixels per module.
- Turn on **Collect** to keep reading. Each new symbol is added, and repeats are skipped. **Finish** stops the camera and lists what it read.

`QRCodeView` and `QRCodeBlocks` regenerate the symbol when you change a field in the Inspector. **FeatherQR > Create Demo Scene** rebuilds the scene and its assets.

### Build and check

**FeatherQR > Build Windows Player** builds a player into `Builds/<Unity version>/<backend>`. A batch-mode run does the same:

```sh
Unity.exe -batchmode -quit -projectPath samples/Unity -executeMethod FeatherQRSample.Editor.SampleBuild.BuildIL2CPP
```

`BuildMono` builds with Mono, on Unity 6 only. `BuildCoreCLR` builds with CoreCLR, on Unity 7 only.

A Unity 7 (7000.0.0a23) IL2CPP player can crash at start after a rebuild. Delete `Library/BurstCache` and build again.

With `-featherqr-check <directory>`, the player checks itself and quits:

1. It stops the motion.
2. It reads every symbol in the scene and in the imported texture.
3. It types text into the last card and reads the new QR Code.
4. It times the library.

It writes `report.txt`, `screen.png` (the image it read) and `screen-framed.png` (the screen with frames) to the directory. The exit code is 0 when every step passes. Any exception logged during the check fails it.

Add `-featherqr-camera <seconds>` to also read the camera until a symbol shows up. The camera starts after the screenshots, so the check saves no camera picture.

```sh
samples/Unity/Builds/6000.7.0b11/IL2CPP/FeatherQRSample.exe -featherqr-check check -featherqr-camera 60
```
