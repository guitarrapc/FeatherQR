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

## The demo scene

| Object | Shows |
| --- | --- |
| QR Code (RawImage), rMQR (RawImage) | 2D: a texture in a uGUI `RawImage` |
| Micro QR (SpriteRenderer) | 2D: a sprite in the world |
| QR Code (Quad) | 3D: a texture on a quad, with circle modules |
| QR Code (Blocks) | 3D: the module rectangles as lit blocks in front of a plate |
| Screen Reader | Reads the screen once a second on a worker thread, and the imported texture once at start |
| Camera (RawImage) | Off at start. Turn it on to show a camera and read what is in front of it |

`QRCodeView` and `QRCodeBlocks` regenerate the symbol when a field changes in the Inspector. **FeatherQR > Create Demo Scene** rebuilds the scene and its assets.

## The code

[FeatherQRUnity.cs](Assets/FeatherQRSample/FeatherQRUnity.cs) holds the extension methods the components use:

- `ToTexture2D` and `WriteTo` write a symbol's pixels straight into a `Texture2D`'s pixel data with `SymbolImageWriter.TryWritePixels`. One texel a module with point filtering keeps the edges sharp at any size.
- `ToMesh` turns `GetModuleRectangles()` into a mesh, flat or as blocks.
- `GetLuminance` and `DecodeSymbols` read a `Texture2D` or a `WebCamTexture` with `LuminanceConverter` and `SymbolDecoder`.

Things to know when you read pixels:

- Unity keeps texture rows bottom first, and FeatherQR writes and reads them top first. The helpers flip the rows; the decoders read a mirrored symbol too, so a missed flip still reads.
- A texture must be readable: turn on Read/Write in its import settings. Compressed formats such as DXT1 go through `GetPixels32`, which Unity decodes on the CPU.
- Decode on a worker thread, as `ScreenReader` and `CameraReader` do, so the frame rate holds.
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

Started with `-featherqr-check <directory>`, the player checks that every symbol in the scene and the imported texture read back, times the library, writes `report.txt` and `screen.png` to the directory, and quits with exit code 0 when everything passed. Add `-featherqr-camera <seconds>` to also read the camera until a symbol shows up; the camera starts after the screenshot, so no camera picture is saved.

```sh
samples/Unity/Builds/6000.7.0b11/IL2CPP/FeatherQRSample.exe -featherqr-check check -featherqr-camera 60
```
