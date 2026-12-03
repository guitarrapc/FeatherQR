# Unity sample

A Unity project that installs FeatherQR with [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity), shows QR Code, Micro QR and rMQR symbols in 2D and 3D, and reads them back from the screen, from an imported texture and from a camera. It uses only the `FeatherQR` package: generating, drawing and reading need no other library.

The project was made with Unity 6.7 (6000.7.0b11) and the Universal Render Pipeline, and also opens in Unity 7 (7000.0.0a23) after one change to `Assets/packages.config` (see [Unity 7](#unity-7)).

## Open the project

`Packages/manifest.json` installs NuGetForUnity from its Git URL, and NuGetForUnity restores the packages in `Assets/packages.config` from nuget.org into `Assets/Packages`, which Git ignores.

The sample scripts do not compile until FeatherQR is restored, and Unity stops on those compile errors before NuGetForUnity runs. With compile errors ignored, Unity 6 still loads NuGetForUnity, which restores FeatherQR, so open the project once like this, then open or build it as usual:

```sh
Unity.exe -batchmode -quit -ignorecompilererrors -projectPath samples/Unity
```

Run the commands in this README from a POSIX shell such as Git Bash. PowerShell does not wait for Unity or a player to exit, and shows no exit code.

Open `Assets/FeatherQRSample/Demo.unity` and press Play.

## Unity 7

NuGetForUnity 4.5.0 does not map Unity 7's .NET API level to a target framework yet, so name it in `Assets/packages.config` before the first open:

```xml
<package id="FeatherQR" version="2.0.0-rc.1" manuallyInstalled="true" targetFramework="net10.0" />
```

Unity 7 loads no script assembly while any script fails to compile, NuGetForUnity's included, so a fresh clone cannot restore FeatherQR by opening it. Move `Assets/FeatherQRSample` (and its `.meta`) out of the project, open the project once so NuGetForUnity restores FeatherQR, then move the folder back. NuGetForUnity's command-line restore, described in its README, is another way. A project that adds FeatherQR through **NuGet > Manage NuGet Packages** before writing code does not meet this.

Unity 7 compiles with the latest C# version, so `with` works on FeatherQR's option structs. Unity 6 compiles C# 9, where `with` on a record struct fails with CS8773: use an object initializer instead.

## The gallery

`Demo.unity` is a gallery of eight cards. Each card shows a symbol drawn one way, its symbology, the text it holds, a line about it, and whether the last screen read found it.

| Card | Symbology | Drawn with |
| --- | --- | --- |
| uGUI RawImage | QR Code | A `Texture2D` in a `RawImage` |
| SpriteRenderer | Micro QR | A sprite in the world |
| uGUI RawImage | rMQR | A `Texture2D` in a `RawImage` |
| Styled modules | QR Code | Circle modules in two colors |
| 3D textured quad | QR Code | A texture on a quad, at an angle |
| 3D block mesh | QR Code | `GetModuleRectangles()` as lit blocks in front of a plate |
| UI Toolkit Image | QR Code | A `Texture2D` in a UI Toolkit `Image` |
| Your text | QR Code | A `RawImage` that encodes what you type |

Each card's symbol is an object with an `Exhibit` next to its `QRCodeView` or `QRCodeBlocks`. The `Gallery` moves a `RawImage` into its card, places the UI Toolkit `Image` over its card, and films each world object with a camera of its own into a `RenderTexture` that the card shows. `QRCodeView` and `QRCodeBlocks` regenerate the symbol when a field changes in the Inspector. **FeatherQR > Create Demo Scene** rebuilds the scene and its assets.

The header shows the screen reader at work: how many reads so far, how many cards the last read found, and the worker's time. A frame marks each symbol the last read found, in its symbology's color. The controls:

- **Read now** reads the screen at once, and **Auto read** turns the read once a second on or off.
- **Motion** swings the quad and the blocks, so each read sees a slightly different picture.
- The last card's text field and **Make** encode new text into its QR Code, and read the screen again.
- **Camera** opens a panel that shows a camera and reads what is in front of it.

## The code

[FeatherQRUnity.cs](Assets/FeatherQRSample/FeatherQRUnity.cs) holds the extension methods the components use:

- `ToTexture2D` and `WriteTo` write a symbol's pixels straight into a `Texture2D`'s pixel data with `SymbolImageWriter.TryWritePixels`. One texel a module with point filtering keeps the edges sharp at any size.
- `ToMesh` turns `GetModuleRectangles()` into a mesh, flat or as blocks.
- `GetLuminance` and `DecodeSymbols` read a `Texture2D` or a `WebCamTexture` with `LuminanceConverter` and `SymbolDecoder`.
- `ToLuminance` converts pixels already copied out of a texture, so a worker thread can run it.

Things to know when you read pixels:

- Unity keeps texture rows bottom first, and FeatherQR writes and reads them top first. The helpers flip the rows; the decoders read a mirrored symbol too, so a missed flip still reads.
- A texture must be readable: turn on Read/Write in its import settings. Compressed formats such as DXT1 go through `GetPixels32`, which Unity decodes on the CPU.
- Decode on a worker thread, as `ScreenReader` and `CameraReader` do, so the frame rate holds. `ScreenReader` copies the frame's pixels on the main thread, and converts and decodes them on the worker.
- Anything drawn over a symbol's quiet zone can stop it from reading. `ScreenReader` turns the frames' canvas off for the frame it captures.
- A camera can send nothing without an error, for example while Windows keeps desktop apps from the camera (Settings > Privacy & security > Camera). `CameraReader` says so after five seconds.

## Scripting backends

| Unity | Backend | FeatherQR build | Vector paths |
| --- | --- | --- | --- |
| 6.7 | Mono | netstandard2.1 | No |
| 6.7 | IL2CPP | netstandard2.1 | No |
| 7 | CoreCLR | net10.0 | Yes |
| 7 | IL2CPP | net10.0 | No |

Unity 7 with CoreCLR runs FeatherQR as fast as .NET 10 does. The other backends run its scalar paths: generating and decoding run several times slower, and converting a camera frame to luminance tens of times slower. Generating a symbol still takes a small part of a frame.

On Mono, FeatherQR 2.0.0-rc.1 throws `NullReferenceException` when it reads a QR Code, so `SymbolDecoder` throws for any image that holds one. Generating works, and so do the Micro QR and rMQR decoders. The release after 2.0.0-rc.1 fixes this.

## Build and check

**FeatherQR > Build Windows Player** builds a Windows player into `Builds/<Unity version>/<backend>`, and so does a batch-mode run:

```sh
Unity.exe -batchmode -quit -projectPath samples/Unity -executeMethod FeatherQRSample.Editor.SampleBuild.BuildIL2CPP
```

`BuildMono` builds with Mono before Unity 7, and `BuildCoreCLR` with CoreCLR from Unity 7.

A Unity 7 (7000.0.0a23) IL2CPP player can crash at start, before the scene loads, after a rebuild. Delete `Library/BurstCache` and build again.

Started with `-featherqr-check <directory>`, the player holds the symbols still, checks that every symbol in the scene and the imported texture read back, types text into the last card's field and reads the new QR Code, and times the library. It writes `report.txt`, `screen.png` (the picture it read) and `screen-framed.png` (the screen with the frames) to the directory, and quits with exit code 0 when everything passed. An exception logged during the check fails it. Add `-featherqr-camera <seconds>` to also read the camera until a symbol shows up; the camera starts after the screenshots, so no camera picture is saved.

```sh
samples/Unity/Builds/6000.7.0b11/IL2CPP/FeatherQRSample.exe -featherqr-check check -featherqr-camera 60
```
