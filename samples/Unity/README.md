# FeatherQR in Unity

FeatherQR generates and reads QR Code, Micro QR and rMQR symbols in Unity with no native plugin and no other library. This folder shows how, with code you can copy and a sample project.

It works in Unity 6.7 (6000.7.0b11) and Unity 7 (7000.0.0a23), on Mono, IL2CPP and CoreCLR.

In the same players, FeatherQR reads a QR Code from a camera frame in less than half of ZXing.Net's time, without its 1.1 MB of garbage a frame. [Compared with ZXing.Net](#compared-with-zxingnet) has the numbers.

![Build output](image-top.png)

![Decode sample](image-decode.png)

## Install

1. Add [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) to `Packages/manifest.json`:

   ```json
   "com.github-glitchenzo.nugetforunity": "https://github.com/GlitchEnzo/NuGetForUnity.git?path=/src/NuGetForUnity#v4.5.0"
   ```

2. In Unity, open **NuGet > Manage NuGet Packages**, search for FeatherQR and install it. To install a prerelease version, let the window show prereleases.
3. Copy [FeatherQRUnity.cs](Assets/FeatherQRSample/FeatherQRUnity.cs) into your project. It is not in the package. It puts symbols into textures and meshes and reads them from textures and cameras, and the rest of this README uses it. Change its namespace if you like.

On Unity 7, NuGetForUnity 4.5.0 cannot pick a target framework yet. Add `targetFramework="net10.0"` to FeatherQR's line in `Assets/packages.config`:

```xml
<package id="FeatherQR" version="2.0.0-rc.3" manuallyInstalled="true" targetFramework="net10.0" />
```

### Build and check

**FeatherQR > Build Windows Player** builds a player into `Builds/<Unity version>/<backend>`. A batch-mode run does the same:

```sh
Unity.exe -batchmode -quit -projectPath samples/Unity -executeMethod FeatherQRSample.Editor.SampleBuild.BuildIL2CPP
```

A Unity 7 (7000.0.0a23) IL2CPP player can crash at start after change editor version and a rebuild. Delete `Library/BurstCache` and build again.

## Quick start

With FeatherQRUnity.cs in your project, an async method of a MonoBehaviour shows a QR Code and reads one from a camera like this:

```csharp
using System;
using FeatherQR;
using FeatherQRSample;
using UnityEngine;

// Show a QR Code in a RawImage. Destroy the texture when the image no longer shows it.
image.texture = QRCodeGenerator.Create("Hello", QREccLevel.M).ToTexture2D(FeatherQRUnity.OneTexelPerModule);

// Read the camera until a frame holds a QR Code.
var camera = new WebCamTexture();
string text;
try
{
    camera.Play();
    text = await camera.ReadQRCodeAsync(destroyCancellationToken);
}
catch (OperationCanceledException)
{
    // The object was destroyed before a read.
    return;
}
finally
{
    camera.Stop();
    UnityEngine.Object.Destroy(camera);
}
```

`ReadQRCodeAsync` decodes on a worker thread, so the game's frame rate does not depend on how long a read takes. [Show a QR Code](#show-a-qr-code) and [Read symbols](#read-symbols) show more. [Without the helpers](#without-the-helpers) does the same work with FeatherQR's own calls.

### The helpers

[FeatherQRUnity.cs](Assets/FeatherQRSample/FeatherQRUnity.cs) has these helpers:

| Helper | What it does |
| --- | --- |
| `ToTexture2D`, `WriteTo` | Draws a symbol into a `Texture2D` |
| `ToMesh` | Makes a mesh of the dark modules, flat or as blocks |
| `GetLuminance` | Reads a `Texture2D` or `WebCamTexture` as luminance |
| `ToLuminance` | Converts copied pixels, on any thread |
| `DecodeSymbols` | Reads every symbol in a `Texture2D` |
| `ReadQRCodeAsync` | Reads a `WebCamTexture` on a worker thread until a frame holds a QR Code |
| `ReadSymbolsAsync` | The same for all three symbologies, or with the decoder you pass |
| `OneTexelPerModule` | Image options with one texel a module |
| `ToSymbolColor` | Turns a Unity `Color32` or `Color` into a `SymbolColor` |

## Show a QR Code

```csharp
using FeatherQR;
using FeatherQRSample;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShowQRCode : MonoBehaviour
{
    [SerializeField] private RawImage image;
    private Texture2D _texture;

    private void Start()
    {
        var symbol = QRCodeGenerator.Create("https://github.com/guitarrapc/FeatherQR", QREccLevel.M);
        _texture = symbol.ToTexture2D(FeatherQRUnity.OneTexelPerModule);
        image.texture = _texture;
    }

    // A texture made in code is not destroyed with the object that shows it.
    private void OnDestroy()
    {
        if (_texture != null)
            Destroy(_texture);
    }
}
```

The texture has one texel a module and point filtering, so the edges stay sharp at any size.

To show new text, write it into the same readable texture. `WriteTo` resizes the texture when the symbol size changes and regenerates its mipmaps if it has them. If the size or format differs, Unity must be able to reinitialize the texture as RGBA32. A sprite made from the texture keeps its old size, so make the sprite again after a resize.

```csharp
QRCodeGenerator.Create(text, QREccLevel.M).WriteTo(texture, FeatherQRUnity.OneTexelPerModule);
```

### Micro QR, rMQR and styles

Each symbology has its own generator. All three take the same image options.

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

Destroy the mesh when you no longer need it, as with the texture above. [QRCodeBlocks.cs](Assets/FeatherQRSample/QRCodeBlocks.cs) does so in `OnDestroy`, and adds the light plate behind the symbol.

## Read symbols

### From a texture

```csharp
// The texture must be readable: turn on Read/Write in its import settings.
foreach (var symbol in texture.DecodeSymbols())
    Debug.Log($"{symbol.Symbology}: {symbol.Text}");
```

`SymbolDecoder` finds every QR Code, Micro QR and rMQR symbol in the image. `Corners` tells where each one is.

Call `DecodeSymbols` on the main thread. It converts and decodes there. [ScreenReader.cs](Assets/FeatherQRSample/ScreenReader.cs) copies the pixels on the main thread and does both on a worker thread.

### From a camera

A game usually reads a QR Code in a scan mode:

1. The player enters scan mode, and the camera starts.
2. The game reads frame after frame until one holds a symbol.
3. The game leaves scan mode and frees the camera.
4. The game uses the text.

This component is that scan mode. Turn its GameObject on to start. After a read, it turns itself off and calls `onScanned` with the text. Turning it off at any time ends the scan and frees the camera.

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
    private WebCamTexture _camera;

    private async void OnEnable()
    {
        using var scan = new CancellationTokenSource();
        var camera = new WebCamTexture();
        _scan = scan;
        _camera = camera;
        preview.texture = camera;
        camera.Play();
        string text;
        try
        {
            text = await camera.ReadQRCodeAsync(scan.Token);
        }
        catch (OperationCanceledException)
        {
            // Scan mode ended before a read.
            return;
        }
        finally
        {
            if (_scan == scan)
            {
                _scan = null;
                _camera = null;
            }
            camera.Stop();
            Destroy(camera);
        }
        // The camera is off before onScanned, so a handler can start the next scan.
        gameObject.SetActive(false);
        onScanned.Invoke(text);
    }

    // The read can end after this method returns, and Android and iOS run one WebCamTexture at a time, so the camera stops first.
    private void OnDisable()
    {
        if (_camera != null)
            _camera.Stop();
        _scan?.Cancel();
    }
}
```

`ReadQRCodeAsync` looks for QR Code only and stops at the first one it reads.

To read Micro QR and rMQR too, call `ReadSymbolsAsync`. It returns every symbol in the frame. It looks for three symbologies, so a frame without a symbol takes longer:

```csharp
var symbols = await camera.ReadSymbolsAsync(scan.Token);
text = symbols[0].Text;
```

`ReadSymbolsAsync` also takes the decoder to run. This one returns every QR Code in the frame, each with its version and corners in `Info`:

```csharp
var codes = await camera.ReadSymbolsAsync(
    (luminance, width, height, token) => QRCodeDecoder.DecodeImageSymbols(luminance, width, height, cancellationToken: token), scan.Token);
```

To collect each symbol once, drop the ones you have in the delegate, and call it in a loop. Each call returns when a frame holds a new symbol:

```csharp
var seen = new HashSet<string>();
while (true)
{
    var added = await camera.ReadSymbolsAsync(
        (luminance, width, height, token) => QRCodeDecoder.DecodeImageSymbols(luminance, width, height, cancellationToken: token)
            .Where(s => seen.Add(s.Text)).ToArray(), scan.Token);
    // Show the new symbols here.
}
```

Both helpers wait for a new camera frame, copy it on the main thread, convert and decode it on a worker thread, and return on the main thread. They skip the camera frames that come during a read, so the game's frame rate does not depend on how long a read takes. Touch the `seen` set only in the delegate. The frame buffer is reused, so copy from it there too.

The sample's readers add more:

- [CameraReader.cs](Assets/FeatherQRSample/CameraReader.cs) adds camera permission, a camera picked by name, an upright picture, a report when the camera sends nothing, and collecting. A scan for one symbol gives the decoder room for one result, so the search stops at the first read. It copies the part of the frame around each symbol in the delegate. [ScanPanel.cs](Assets/FeatherQRSample/ScanPanel.cs) shows the result.
- [ScreenReader.cs](Assets/FeatherQRSample/ScreenReader.cs) reads the screen. It copies the pixels with `ReadPixels` on the main thread, and runs `ToLuminance` and the decoder on a worker.

### Things to know

- Anything drawn over a symbol's quiet zone can stop the read. `ScreenReader` hides its frames for the captured frame.
- A camera can send no picture and report no error. On a phone, check that the app has the camera permission. On Windows, check Settings > Privacy & security > Camera.
- `ReadQRCodeAsync` and `ReadSymbolsAsync` decode on a worker thread, which the Web platform does not support.
- `Corners` count rows from the top of the image, as FeatherQR does. Unity's texture coordinates count from the bottom, so flip the Y of each corner to use it there.

## Without the helpers

FeatherQR takes and gives plain bytes and rectangles. Each of them maps to a Unity object:

| To | FeatherQR gives or takes | Unity side |
| --- | --- | --- |
| Draw a symbol | RGBA pixels, written into a `Span<byte>` | The memory of a `Texture2D`, from `GetPixelData` |
| Build a 3D symbol | The dark modules as `ModuleRect` rectangles, in module units | The quads of a `Mesh` |
| Read a symbol | Luminance, one byte a pixel | The pixels of a readable `Texture2D` or a `WebCamTexture`, through `LuminanceConverter` |

The code below does each one without the helpers. Use it when the helpers do not fit.

FeatherQR counts rows from the top. Unity counts texture rows and the Y axis from the bottom. So each conversion flips the rows. Without the flip, the symbol shows mirrored, and `Corners` count rows from the bottom.

### Pixels into a Texture2D

`TryWritePixels` writes straight into the texture's memory. No copy is needed.

```csharp
var symbol = QRCodeGenerator.Create("Hello", QREccLevel.M);
var options = new SymbolImageOptions { ModulePixelSize = 4 };
var size = SymbolImageWriter.GetImageSize(symbol, options);

var texture = new Texture2D(size.Width, size.Height, TextureFormat.RGBA32, mipChain: false) { filterMode = FilterMode.Point };
var pixels = texture.GetPixelData<byte>(0).AsSpan();
SymbolImageWriter.TryWritePixels(symbol, pixels, PixelLayout.Rgba8888, premultipliedAlpha: false, out _, out _, options);

// FeatherQR wrote the top row first. Unity shows the first row at the bottom.
var rowBytes = size.Width * 4;
var row = new byte[rowBytes];
for (int top = 0, bottom = size.Height - 1; top < bottom; top++, bottom--)
{
    var upper = pixels.Slice(top * rowBytes, rowBytes);
    var lower = pixels.Slice(bottom * rowBytes, rowBytes);
    upper.CopyTo(row);
    lower.CopyTo(upper);
    row.CopyTo(lower);
}
texture.Apply(updateMipmaps: false);
```

Use the texture in a `RawImage`, a material, a UI Toolkit `Image`, or a sprite from `Sprite.Create`. For other texture formats, `PixelLayout` has `Bgra8888`, `Rgb24` and more.

### Rectangles into a Mesh

`GetModuleRectangles` returns rectangles that cover exactly the dark modules, with no overlap. One unit is one module. The origin is the top-left corner, quiet zone included. `Size` is the full width in modules. For rMQR, use `Width` and `Height`.

```csharp
var symbol = QRCodeGenerator.Create("Hello", QREccLevel.M);
var moduleSize = 0.05f;
var half = symbol.Size * moduleSize / 2f;
var vertices = new List<Vector3>();
var triangles = new List<int>();
foreach (var r in symbol.GetModuleRectangles())
{
    // Rows count down from the top. Unity's Y axis points up.
    var left = r.X * moduleSize - half;
    var right = left + r.Width * moduleSize;
    var top = half - r.Y * moduleSize;
    var bottom = top - r.Height * moduleSize;
    var first = vertices.Count;
    vertices.Add(new Vector3(left, bottom));
    vertices.Add(new Vector3(left, top));
    vertices.Add(new Vector3(right, top));
    vertices.Add(new Vector3(right, bottom));
    triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
}
var mesh = new Mesh();
mesh.SetVertices(vertices);
mesh.SetTriangles(triangles, 0);
mesh.RecalculateNormals();
```

The quads face -Z, toward a default camera. The mesh has only the dark modules, so put a light plate behind it for a camera or a phone to read it. How the modules split into rectangles can change between versions.

### Pixels into a decoder

The decoders take luminance: one byte a pixel, top row first. Convert one row a call, so each row lands in its flipped place.

```csharp
// The texture must be readable: turn on Read/Write in its import settings.
var width = texture.width;
var height = texture.height;
var pixels = texture.GetPixelData<byte>(0).AsReadOnlySpan(); // RGBA32
var rowBytes = width * 4;
var luminance = new byte[width * height];
for (var y = 0; y < height; y++)
{
    LuminanceConverter.Convert(pixels.Slice(y * rowBytes, rowBytes), width, 1, rowBytes, PixelLayout.Rgba8888, premultipliedAlpha: false,
        luminance.AsSpan((height - 1 - y) * width, width));
}
if (QRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _))
    Debug.Log(text);
```

`TryDecodeImage` reads one QR Code. `SymbolDecoder.DecodeImageSymbols` reads every symbol of all three symbologies, and takes longer.

For a compressed texture or a `WebCamTexture`, get the pixels with `GetPixels32` and pass `MemoryMarshal.AsBytes(colors.AsSpan())` as RGBA.

## Speed and backends

| Unity | Backend | FeatherQR build | Vector paths |
| --- | --- | --- | --- |
| 6.7 | Mono | netstandard2.1 | No |
| 6.7 | IL2CPP | netstandard2.1 | No |
| 7 | CoreCLR | net10.0 | Yes |
| 7 | IL2CPP | net10.0 | No |

Unity 7 with CoreCLR runs FeatherQR as fast as .NET 10. The other backends run the scalar paths. Against CoreCLR, decoding takes up to three times as long on IL2CPP and up to thirteen times as long on Mono. Converting a 1280x720 camera frame to luminance takes one to three milliseconds there, so `ReadQRCodeAsync` and `ReadSymbolsAsync` convert on the worker thread. Generating a symbol takes a small part of a frame on every backend.

On every backend, the call you pick sets how long a camera frame takes:

- `QRCodeDecoder.TryDecodeImage` looks for QR Code only and stops at the first one.
- `DecodeImageSymbols` goes on looking after a read, so a frame with one QR Code takes about as long as a frame without a symbol. Give it a `Span` with room for one result, and it stops at the first read too. `ReadQRCodeAsync` calls `QRCodeDecoder.DecodeImageSymbols` with room for one result.
- `SymbolDecoder` looks for all three symbologies. On a frame without a symbol, it takes two and a half to a little over three times as long as `QRCodeDecoder`.
- `MicroQRCodeDecoder` alone takes about as long as `QRCodeDecoder` on a frame without a symbol. On a frame with a QR Code, it takes longer than `SymbolDecoder` with room for one result, which stops at that QR Code.
- `ReadQRCodeAsync` and the scan scene decode at `ImageDecodeEffort.Fast`, which leaves out two `QRCodeDecoder` stages that read few symbols, so a frame without a symbol returns sooner. Only the QR Code target of the scan scene gains from it: `MicroQRCodeDecoder`, `RmQRCodeDecoder` and `SymbolDecoder` read the same at either effort, so the scene's other targets and `ReadSymbolsAsync` take as long as at `Standard`.

## Compared with ZXing.Net

FeatherQR 2.0.0-rc.3 and ZXing.Net 0.16.11 read and generated the same QR Codes in the same Unity players.

- With a QR Code in view, FeatherQR reads a camera frame in less than half of ZXing.Net's time, and about a tenth of it on Unity 7 CoreCLR.
- A FeatherQR read allocates only its result. ZXing.Net allocates about 1.1 MB a frame, so a game that reads every frame runs the GC on two of every three frames on Mono and IL2CPP.
- FeatherQR reads 125 of the 137 QR Code photographs in the [test fixtures](../../tests/FeatherQR.Tests/Fixtures/RealImages/zxing-cpp-samples). ZXing.Net reads 81, with or without `TryHarder`.
- FeatherQR reads 14 of the 16 Micro QR photographs and all 3 rMQR ones there, and generates both symbologies. ZXing.Net supports neither.
- Generating a QR Code into 296x296 RGBA pixels takes FeatherQR 0.02–0.05 ms. ZXing.Net takes 1.1–2.8 ms.

A frame with no symbol is where FeatherQR is not always ahead. Before it gives up, it also tries the inverted image, a local threshold for uneven light, and smaller scales. At `Standard` that takes 2.4 times as long as ZXing.Net on Mono, a little longer on Unity 6.7 IL2CPP, as long on Unity 7 IL2CPP, and about a third as long on CoreCLR. At `Fast`, which `ReadQRCodeAsync` uses, it takes 1.7 times as long on Mono, less time than ZXing.Net on IL2CPP, and a fifth as long on CoreCLR. `ReadQRCodeAsync` reads on a worker thread, so this time does not hold up the game's frames.

### Reading a camera frame

Each frame is 1280x720 RGBA from `GetPixels32`, with one version 3 QR Code at 4 pixels a module, or with no symbol. FeatherQR converts it to luminance and reads it with `QRCodeDecoder`, as `ReadQRCodeAsync` does on its worker thread. A frame with a QR Code takes the same time at `Standard` and `Fast`. ZXing.Net takes the RGBA bytes as they are. Measured on Windows players on an AMD Ryzen 9 7950X3D.

| Unity | Backend | QR Code, FeatherQR | QR Code, ZXing.Net | No symbol, FeatherQR Standard | No symbol, FeatherQR Fast | No symbol, ZXing.Net |
| --- | --- | --- | --- | --- | --- | --- |
| 6.7 | Mono | 3.8ms | 9.3ms | 20.8ms | 15.3ms | 8.8ms |
| 6.7 | IL2CPP | 2.4ms | 5.5ms | 6.0ms | 4.5ms | 5.1ms |
| 7 | CoreCLR | 0.41ms | 4.3ms | 1.4ms | 0.86ms | 4.0ms |
| 7 | IL2CPP | 1.8ms | 5.5ms | 5.0ms | 3.7ms | 5.1ms |

### Garbage and GCs

Garbage of one call:

| Call | FeatherQR | ZXing.Net |
| --- | --- | --- |
| Read a frame with a QR Code | About 0.1 KB, the result | About 1.1 MB |
| Read a frame with no symbol | 0 B | About 1.1 MB |
| Generate a QR Code into RGBA pixels | About 0.2 KB, the symbol | About 430 KB |

FeatherQR writes the pixels into a buffer you pass, such as a texture's memory. ZXing.Net makes a new buffer each time.

GCs in 300 frames. Each frame makes 64 KB of the game's own garbage and reads a camera frame with no symbol:

| Unity | Backend | Game alone | With FeatherQR | With ZXing.Net |
| --- | --- | --- | --- | --- |
| 6.7 | Mono | 15 | 15 | 200 |
| 6.7 | IL2CPP | 15 | 15 | 224 |
| 7 | CoreCLR | 0 | 0 | 10 |
| 7 | IL2CPP | 14 | 15 | 200 |

`ReadQRCodeAsync` adds the cost of Unity's `Awaitable`: about 1 KB a read on Unity 6.7 and under 100 B on Unity 7.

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
- **Frames** draws a frame around each symbol the last read found.
- **Motion** swings the quad and the blocks. Drag them to turn them, and double-click to turn them back. At a steep angle the read fails, and the card shows it.
- Type into the last card and press **Make** to encode new text.
- **Camera** enters scan mode. It looks for a **QR Code** until you pick **All**, **Micro QR** or **rMQR**. After the first read, the camera stops, and the panel shows the text beside the grey image the decoder read, with the symbol's corners, version and pixels per module.
- **Collect** keeps reading and adds each new symbol. **Finish** stops the camera and lists them.

`QRCodeView` and `QRCodeBlocks` regenerate the symbol when you change a field in the Inspector. **FeatherQR > Create Demo Scene** rebuilds the scene and its assets.
