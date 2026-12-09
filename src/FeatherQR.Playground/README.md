# FeatherQR Playground

[Open the Playground](https://guitarrapc.github.io/FeatherQR/) to create and read QR codes in your browser.
It runs FeatherQR and SkiaSharp through WebAssembly. Text and images are processed locally, without uploading them to a server.

## Using the Playground

- **Create codes:** choose QR Code, Micro QR or rMQR, then adjust colors, shapes and error correction. Download the result as PNG or SVG.
- **Encode bytes:** switch Content to **Bytes (hex)** to write bytes exactly as given. Type hex, or use **Load file…** to fill the field with a file's bytes. For Standard QR and rMQR, an optional **ECI assignment** tells readers how to interpret the bytes, such as 899 for binary data. Kanji mode and the GS1 and AIM data formats apply to text only, so they are off in this mode.
- **Check readability:** each generated image is decoded back as a self-check, which compares the bytes and the assignment in Bytes mode. Use **Decode an image** to read an existing image. Its **Bytes** view shows the symbol's bytes as a hex dump with its ECI assignment, and a symbol that holds no text, such as binary data, shows its bytes only.
- **Simulate a photograph:** **Photograph the code** applies tilt, blur, noise, lighting and other camera effects. **Find the limit** increases one effect to explore when decoding fails.
- **Measure throughput:** **Performance benchmark** runs either encoding alone or the full encode, render and PNG pipeline. Results measure the WebAssembly runtime in your browser, not native .NET performance. For native .NET, see the [benchmarks](https://github.com/guitarrapc/FeatherQR#benchmarks) and the Benchmarks page.
- **Browse the API:** the [API reference](https://guitarrapc.github.io/FeatherQR/api/index.html) lists public types and members with their documentation.
- **Compare with other libraries:** the [Benchmarks page](https://guitarrapc.github.io/FeatherQR/benchmarks.html) shows the newest cross-language run on main, which times FeatherQR against QR code libraries in C, C++, Rust, Go, Java and .NET as native builds on Linux. It reads the charts from the [benchmark-results branch](https://github.com/guitarrapc/FeatherQR/tree/benchmark-results) when it opens, and the branch has every run.

If a preset requests an error-correction level unavailable for the selected symbology, the current supported level is retained.
For Micro QR, a fixed version also limits ECC: M1 uses EDO, M2/M3 allow L or M, and M4 allows L, M or Q. Auto offers all four levels. Changing version keeps a compatible ECC; otherwise it selects EDO for M1 or M for the other versions. Shared links follow the same rule.

Gradients, shapes and logos can reduce readability. Check the result with the scanners you intend to use, especially before printing.

### Sharing a design

**Share link** stores the content and settings in the URL. Anyone with the link can restore them.
Uploaded logo images are not included; shared designs use the built-in logo in their place.

Very long content may exceed the share-link limit. An invalid or unsupported link shows a message and opens the Playground with defaults.

## Local development

Run the following from the repository root with the .NET 10 SDK and Python 3 installed:

```bash
dotnet workload install wasm-tools
dotnet publish src/FeatherQR.Playground/FeatherQR.Playground.csproj -c Debug -p:PlaygroundSoftFingerprint=true -o publish/playground
python3 -m http.server 8000 --bind 127.0.0.1 --directory publish/playground/wwwroot
```

Open `http://localhost:8000`. Rendering requires **publish**: `dotnet build` and `dotnet run` do not link the native SkiaSharp library.

- Publish to a **clean output directory** each time to avoid stale fingerprinted assets.
- Keep `PlaygroundSoftFingerprint=true` when serving from a plain static server or GitHub Pages.
- Do not add `-r browser-wasm`; the WebAssembly SDK supplies it. Passing it globally also affects the multi-targeted library projects.

For a production build with AOT and trimming, use a separate clean directory:

```bash
dotnet publish src/FeatherQR.Playground/FeatherQR.Playground.csproj -c Release -p:PlaygroundSoftFingerprint=true -o publish/playground-release
```

If a first publish after clearing `obj/` fails at runtime with `DllNotFoundException: libSkiaSharp`, check for duplicate `dotnet.native.*.wasm` files in the output. Clear the publish directory and publish again while retaining `obj/`.

### Verification

Run the JavaScript tests with Node.js 22 or later:

```bash
node --experimental-default-type=module --test tests/FeatherQR.Playground.Tests/*.test.mjs
```

The tests cover preset and symbology combinations, control edits, share-link restoration, hex parsing, the Bytes mode control rules and the preview column while the content gives no code.
Also verify generation, decode preview, the benchmark panel, a share-link round trip and the Benchmarks page in both themes in the published app.
The `build-playground` job in [build.yaml](../../.github/workflows/build.yaml) runs the JavaScript tests and publishes Release without AOT.

### Updating the API reference

The generated `wwwroot/api/index.html` is committed. It embeds `site.css`, `theme.js` and the footer of `index.html`, because it cannot link the fingerprinted files. Regenerate it after public API changes and after a change to one of those three. The JavaScript tests fail while the committed page holds an older copy:

```bash
dotnet run tools/public_api.cs -- --html -o src/FeatherQR.Playground/wwwroot/api/index.html
```

Use `api/index.html` for links; some development servers do not resolve `api/` to the index page.
The release workflow regenerates the page with `--source-links` to link declarations to the published commit. Omit that option locally to avoid links to unpublished commits.

### State and share-link format

- [state-controls.js](wwwroot/state-controls.js) collects and applies control state, synchronizes visibility and converts presets.
- [share-state.js](wwwroot/share-state.js) validates the shared state before it reaches the controls.
- [share-payload.js](wwwroot/share-payload.js) encodes and decodes URL payloads.
- [binary-content.js](wwwroot/binary-content.js) parses hex content and formats the decoded hex dump.
- [generated-output.js](wwwroot/generated-output.js) shows the generated image, the lines that describe it and the buttons that export it.
- [main.js](wwwroot/main.js) connects events, rendering hooks and WebAssembly.

Links use `#1.<base64url>` for deflate-raw UTF-8 JSON or `#0.<base64url>` for uncompressed UTF-8 JSON.
The JSON schema version is `v: 1`; versionless links remain supported. Missing fields retain initial defaults, unknown fields are ignored, and invalid known fields or unsupported versions are rejected.
The limits are 8,192 characters for generated URLs, 16,384 characters for incoming hashes and 256 KiB for decoded JSON.

## Deployment

The [release workflow](../../.github/workflows/release.yaml) publishes to GitHub Pages on release tag pushes.
Configure Pages with **Source: GitHub Actions**. To redeploy a tag, rerun its release workflow.
