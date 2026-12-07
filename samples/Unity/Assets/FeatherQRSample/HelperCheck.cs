using System;
using System.Collections.Generic;
using System.Threading;
using FeatherQR;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FeatherQRSample
{
    /// <summary>
    /// Checks the helpers of <see cref="FeatherQRUnity"/> for the player check.
    /// The decoders read mirrored symbols, so a symbol that reads back does not prove that its rows are in order.
    /// </summary>
    internal static class HelperCheck
    {
        private delegate bool WritePixels(Span<byte> destination);

        /// <summary>Runs the checks that end within the call, logs a line for each, and returns how many failed.</summary>
        public static int Run(Action<string> log)
        {
            var failures = 0;
            var made = new List<Object>();
            void Check(string name, Func<string> check)
            {
                string error;
                try
                {
                    error = check();
                }
                catch (Exception e)
                {
                    error = $"{e.GetType().Name}: {e.Message}";
                }
                failures += error == null ? 0 : 1;
                log(error == null ? $"OK       {name}" : $"FAILED   {name}: {error}");
            }

            try
            {
                RunChecks(Check, made);
            }
            catch (Exception e)
            {
                // An exception would end the player check's coroutine before it writes the report or quits.
                failures++;
                log($"FAILED   The helper checks stopped: {e.GetType().Name}: {e.Message}");
            }
            finally
            {
                foreach (var item in made)
                    Object.Destroy(item);
            }
            return failures;
        }

        /// <summary>
        /// Reads a camera that never plays, so no camera turns on, and cancels the read. Logs a line, and returns 1 when the check failed.
        /// It waits on frames, so the player check runs it apart from <see cref="Run"/>.
        /// </summary>
        public static async Awaitable<int> CheckCameraReadCancel(Action<string> log)
        {
            const string name = "ReadQRCodeAsync waits on a camera that has not started, and a cancel ends it";
            var camera = new WebCamTexture();
            var cancel = new CancellationTokenSource();
            string error;
            try
            {
                var read = camera.ReadQRCodeAsync(cancel.Token).GetAwaiter();
                for (var i = 0; i < 10 && !read.IsCompleted; i++)
                    await Awaitable.NextFrameAsync();
                var endedEarly = read.IsCompleted;
                cancel.Cancel();
                for (var i = 0; i < 10 && !read.IsCompleted; i++)
                    await Awaitable.NextFrameAsync();
                if (endedEarly)
                    error = "it ended before the camera started";
                else if (!read.IsCompleted)
                    error = "it went on for 10 frames after the cancel";
                else
                {
                    try
                    {
                        read.GetResult();
                        error = "it returned a text";
                    }
                    catch (OperationCanceledException)
                    {
                        error = null;
                    }
                }
            }
            catch (Exception e)
            {
                error = $"{e.GetType().Name}: {e.Message}";
            }
            finally
            {
                cancel.Dispose();
                Object.Destroy(camera);
            }
            log(error == null ? $"OK       {name}" : $"FAILED   {name}: {error}");
            return error == null ? 0 : 1;
        }

        // Each check returns null when it passes, or what went wrong. Every Unity object a check makes goes into made.
        private static void RunChecks(Action<string, Func<string>> check, List<Object> made)
        {
            T Keep<T>(T item) where T : Object
            {
                made.Add(item);
                return item;
            }

            var qr = QRCodeGenerator.Create("https://github.com/guitarrapc/FeatherQR", QREccLevel.M);
            // The same length in the same mode, so the same version with other modules.
            var other = QRCodeGenerator.Create("https://github.com/guitarrapc/featherqr", QREccLevel.M);
            var micro = MicroQRCodeGenerator.Create("SKU-0042-B", MicroQREccLevel.M);
            var rmqr = RmQRCodeGenerator.Create("LOT 2026-12 / CABLE A17", RmQREccLevel.M);
            var one = FeatherQRUnity.OneTexelPerModule;
            var wide = new SymbolImageOptions { ModulePixelSize = 40 };

            check("ToTexture2D puts the symbol's bottom row first, QR Code", () => SameRows(Keep(qr.ToTexture2D(one)), SymbolImageWriter.GetImageSize(qr, one),
                d => SymbolImageWriter.TryWritePixels(qr, d, PixelLayout.Rgba8888, false, out _, out _, one)));
            check("ToTexture2D puts the symbol's bottom row first, Micro QR", () => SameRows(Keep(micro.ToTexture2D(one)), SymbolImageWriter.GetImageSize(micro, one),
                d => SymbolImageWriter.TryWritePixels(micro, d, PixelLayout.Rgba8888, false, out _, out _, one)));
            check("ToTexture2D puts the symbol's bottom row first, rMQR", () => SameRows(Keep(rmqr.ToTexture2D(one)), SymbolImageWriter.GetImageSize(rmqr, one),
                d => SymbolImageWriter.TryWritePixels(rmqr, d, PixelLayout.Rgba8888, false, out _, out _, one)));
            check("ToTexture2D puts the symbol's bottom row first, rows over 4096 bytes", () =>
            {
                var size = SymbolImageWriter.GetImageSize(qr, wide);
                // Upload swaps narrower rows through the stack, so this case needs a row past that.
                if (size.Width * 4 <= 4096)
                    return $"a row is {size.Width * 4} bytes";
                return SameRows(Keep(qr.ToTexture2D(wide)), size, d => SymbolImageWriter.TryWritePixels(qr, d, PixelLayout.Rgba8888, false, out _, out _, wide));
            });
            check("ToTexture2D makes a point-filtered, clamped texture with no mipmaps", () =>
            {
                var texture = Keep(qr.ToTexture2D(one));
                return texture.filterMode == FilterMode.Point && texture.wrapMode == TextureWrapMode.Clamp && texture.mipmapCount == 1
                    ? null
                    : $"{texture.filterMode}, {texture.wrapMode}, {texture.mipmapCount} mipmap levels";
            });
            check("WriteTo resizes a texture when only the height or only the width changes", () =>
            {
                // rMQR has sizes that share a width or a height, so one side of the texture keeps its size.
                RmQRCodeData Sized(RmQRVersion version) => RmQRCodeGenerator.Create("A", RmQREccLevel.M, new RmQRCodeGeneratorOptions { Version = version });
                foreach (var (from, to) in new[] { (RmQRVersion.R13x43, RmQRVersion.R7x43), (RmQRVersion.R13x43, RmQRVersion.R13x27) })
                {
                    var texture = Keep(Sized(from).ToTexture2D(one));
                    var symbol = Sized(to);
                    symbol.WriteTo(texture, one);
                    var error = SameRows(texture, SymbolImageWriter.GetImageSize(symbol, one), d => SymbolImageWriter.TryWritePixels(symbol, d, PixelLayout.Rgba8888, false, out _, out _, one));
                    if (error != null)
                        return $"{from} to {to}: {error}";
                }
                return null;
            });
            check("WriteTo regenerates a texture's mipmaps", () =>
            {
                var size = SymbolImageWriter.GetImageSize(other, one);
                if (!size.Equals(SymbolImageWriter.GetImageSize(qr, one)))
                    return "the two symbols differ in size";
                var texture = Keep(new Texture2D(8, 8, TextureFormat.RGBA32, mipChain: true));
                qr.WriteTo(texture, one);
                if (texture.mipmapCount <= 1)
                    return $"{texture.mipmapCount} mipmap level";
                var before = texture.GetPixelData<byte>(1).ToArray();
                // The second write keeps the size, so only the mipmap update can change level 1.
                other.WriteTo(texture, one);
                if (texture.GetPixelData<byte>(1).AsReadOnlySpan().SequenceEqual(before))
                    return "mipmap level 1 did not change";
                return SameRows(texture, size, d => SymbolImageWriter.TryWritePixels(other, d, PixelLayout.Rgba8888, false, out _, out _, one));
            });
            check("WriteTo turns a texture of the right size in another format into RGBA32, with no mipmaps added", () =>
            {
                var size = SymbolImageWriter.GetImageSize(qr, one);
                var texture = Keep(new Texture2D(size.Width, size.Height, TextureFormat.RGB24, mipChain: false));
                qr.WriteTo(texture, one);
                if (texture.format != TextureFormat.RGBA32)
                    return $"the texture is {texture.format}";
                if (texture.mipmapCount != 1)
                    return $"{texture.mipmapCount} mipmap levels";
                return SameRows(texture, size, d => SymbolImageWriter.TryWritePixels(qr, d, PixelLayout.Rgba8888, false, out _, out _, one));
            });
            check("OneTexelPerModule gives one pixel a module", () =>
            {
                // The other checks take their expected size from the same options, so only the symbol's own size pins it.
                foreach (var (name, size, columns, rows) in new[]
                {
                    ("QR Code", SymbolImageWriter.GetImageSize(qr, one), qr.Size, qr.Size),
                    ("Micro QR", SymbolImageWriter.GetImageSize(micro, one), micro.Size, micro.Size),
                    ("rMQR", SymbolImageWriter.GetImageSize(rmqr, one), rmqr.Width, rmqr.Height),
                })
                {
                    if (size.Width != columns || size.Height != rows)
                        return $"{name} is {size.Width}x{size.Height} pixels for {columns}x{rows} modules";
                }
                return null;
            });
            check("ToTexture2D leaves no texture behind when the options are rejected", () =>
            {
                // 10 pixels is narrower than every symbol with its quiet zone.
                var narrow = new SymbolImageOptions { Width = 10 };
                var before = Resources.FindObjectsOfTypeAll<Texture2D>().Length;
                foreach (var (name, make) in new (string, Func<Texture2D>)[] { ("QR Code", () => qr.ToTexture2D(narrow)), ("Micro QR", () => micro.ToTexture2D(narrow)), ("rMQR", () => rmqr.ToTexture2D(narrow)) })
                {
                    try
                    {
                        Keep(make());
                        return $"{name} at 10 pixels wide was accepted";
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                    }
                }
                var after = Resources.FindObjectsOfTypeAll<Texture2D>().Length;
                return after == before ? null : $"{after - before} more textures";
            });

            // Red, green and blue differ in both colors, so reading the channels in the wrong order changes the luminance.
            // rMQR is wider than it is tall, so swapping the width and the height changes it too.
            var colored = new SymbolImageOptions { ModulePixelSize = 1, DarkColor = new SymbolColor(150, 20, 60), LightColor = new SymbolColor(250, 210, 90) };
            var source = Keep(rmqr.ToTexture2D(colored));
            var width = source.width;
            var height = source.height;
            var pixels = new byte[width * height * 4];
            SymbolImageWriter.TryWritePixels(rmqr, pixels, PixelLayout.Rgba8888, false, out _, out _, colored);
            var expected = new byte[width * height];
            LuminanceConverter.Convert(pixels, width, height, width * 4, PixelLayout.Rgba8888, premultipliedAlpha: false, expected);
            // R8 keeps only the red channel, which the converter takes as the luminance.
            var red = new byte[width * height];
            for (var i = 0; i < red.Length; i++)
                red[i] = pixels[i * 4];
            var colors = source.GetPixels();
            Texture2D Make(TextureFormat format)
            {
                var texture = Keep(new Texture2D(width, height, format, mipChain: false));
                texture.SetPixels(colors);
                texture.Apply(updateMipmaps: false);
                return texture;
            }

            // The first four take the converter's layouts. ARGB32 has none, so it goes through GetPixels32.
            foreach (var format in new[] { TextureFormat.RGBA32, TextureFormat.BGRA32, TextureFormat.RGB24, TextureFormat.R8, TextureFormat.ARGB32 })
                check($"GetLuminance reads {format} top row first", () => SameLuminance(Make(format).GetLuminance(), format == TextureFormat.R8 ? red : expected, width));
            check("GetLuminance reads the full-size level of a texture with mipmaps", () =>
            {
                var texture = Keep(new Texture2D(width, height, TextureFormat.RGBA32, mipChain: true));
                texture.SetPixels(colors);
                texture.Apply(updateMipmaps: true);
                // The smaller levels follow the full-size one in the texture's raw data, so the raw data is longer than the image.
                if (texture.mipmapCount <= 1)
                    return $"{texture.mipmapCount} mipmap level";
                return SameLuminance(texture.GetLuminance(), expected, width);
            });
            check("GetLuminance reads RGBA32, BGRA32, RGB24 and R8 without copying the pixels", () =>
            {
                // GetPixels32 gives the same luminance for RGBA32, BGRA32 and RGB24, so only the allocation shows one of them sent through it.
                // Its copy takes 4 bytes a pixel. Not every scripting backend counts bytes per thread, so the heap size is read too.
                const int side = 512;
                var luminance = new byte[side * side];
                foreach (var format in new[] { TextureFormat.RGBA32, TextureFormat.BGRA32, TextureFormat.RGB24, TextureFormat.R8 })
                {
                    var texture = Keep(new Texture2D(side, side, format, mipChain: false));
                    texture.GetLuminance(luminance);
                    var thread = GC.GetAllocatedBytesForCurrentThread();
                    var heap = GC.GetTotalMemory(false);
                    texture.GetLuminance(luminance);
                    var grown = Math.Max(GC.GetAllocatedBytesForCurrentThread() - thread, GC.GetTotalMemory(false) - heap);
                    if (grown >= side * side * 2)
                        return $"{format} allocated {grown} bytes";
                }
                return null;
            });
            check("DecodeSymbols reads a texture that is wider than it is tall", () =>
            {
                // With the width and the height swapped, every row of the luminance is cut at the wrong place, so nothing is found.
                var found = Keep(rmqr.ToTexture2D(new SymbolImageOptions { ModulePixelSize = 4 })).DecodeSymbols();
                return found.Length == 1 && found[0].Symbology == Symbology.RmQR && found[0].Text == "LOT 2026-12 / CABLE A17" ? null : $"{found.Length} symbols";
            });
            check("ToLuminance reads 4, 3 and 1 byte pixels and ignores bytes after the last row", () =>
            {
                // The layouts with x ignore the fourth byte, and the source texture is opaque, so they give the same luminance as RGBA32 and BGRA32.
                foreach (var (format, layout) in new[] { (TextureFormat.RGBA32, PixelLayout.Rgba8888), (TextureFormat.BGRA32, PixelLayout.Bgra8888), (TextureFormat.RGBA32, PixelLayout.Rgb888x), (TextureFormat.BGRA32, PixelLayout.Bgr888x), (TextureFormat.RGB24, PixelLayout.Rgb24), (TextureFormat.RGB24, PixelLayout.Bgr24), (TextureFormat.R8, PixelLayout.Gray8) })
                {
                    var stored = Make(format).GetPixelData<byte>(0).ToArray();
                    // Unity has no BGR24 format, so the blue and red of RGB24 trade places.
                    if (layout == PixelLayout.Bgr24)
                    {
                        for (var i = 0; i < stored.Length; i += 3)
                            (stored[i], stored[i + 2]) = (stored[i + 2], stored[i]);
                    }
                    // A pooled buffer is longer than the image, so the row length must come from the layout.
                    var pooled = new byte[stored.Length + 4096];
                    stored.CopyTo(pooled, 0);
                    var luminance = new byte[width * height];
                    FeatherQRUnity.ToLuminance(pooled, width, height, layout, luminance);
                    var error = SameLuminance(luminance, format == TextureFormat.R8 ? red : expected, width);
                    if (error != null)
                        return $"{layout}: {error}";
                }
                return null;
            });
            check("GetLuminance asks for Read/Write on a texture that is not readable", () =>
            {
                // ARGB32 goes through GetPixels32, whose own error does not name the import setting.
                var locked = Keep(new Texture2D(8, 8, TextureFormat.ARGB32, mipChain: false));
                locked.Apply(updateMipmaps: false, makeNoLongerReadable: true);
                try
                {
                    locked.GetLuminance();
                    return "it was read";
                }
                catch (InvalidOperationException e) when (e.Message.Contains("Read/Write"))
                {
                    return null;
                }
            });
            check("WriteTo asks for Read/Write on a texture that is not readable", () =>
            {
                // 8x8 is not the symbol's size, so WriteTo must resize the texture first.
                var locked = Keep(new Texture2D(8, 8, TextureFormat.RGBA32, mipChain: false));
                locked.Apply(updateMipmaps: false, makeNoLongerReadable: true);
                try
                {
                    qr.WriteTo(locked, one);
                    return "it was written";
                }
                catch (InvalidOperationException e) when (e.Message.Contains("Read/Write"))
                {
                    return null;
                }
            });
            check("GetLuminance names a luminance buffer that is too small", () =>
            {
                try
                {
                    source.GetLuminance(new byte[16]);
                    return "16 bytes were accepted";
                }
                catch (ArgumentException e) when (e.ParamName == "luminance")
                {
                    return null;
                }
            });
            check("ToLuminance names a pixel buffer that is too small", () =>
            {
                try
                {
                    FeatherQRUnity.ToLuminance(new byte[16], width, height, PixelLayout.Rgba8888, new byte[width * height]);
                    return "16 bytes were accepted";
                }
                catch (ArgumentException e) when (e.ParamName == "pixels")
                {
                    return null;
                }
            });
            check("ToLuminance names a buffer that is too small for a size past the int range", () =>
            {
                // 65536 x 65536 is 2^32, which wraps to 0 in int, so a size check in int would pass 16 bytes.
                try
                {
                    FeatherQRUnity.ToLuminance(new byte[16], 65536, 65536, PixelLayout.Gray8, new byte[16]);
                    return "16 bytes were accepted";
                }
                catch (ArgumentException e) when (e.ParamName == "luminance")
                {
                    return null;
                }
            });
            check("ToLuminance rejects a negative width or height", () =>
            {
                foreach (var (w, h, name) in new[] { (-1, 10, "width"), (10, -1, "height") })
                {
                    try
                    {
                        FeatherQRUnity.ToLuminance(new byte[400], w, h, PixelLayout.Rgba8888, new byte[100]);
                        return $"{w}x{h} was accepted";
                    }
                    catch (ArgumentOutOfRangeException e) when (e.ParamName == name)
                    {
                    }
                }
                return null;
            });

            check("ToMesh covers the dark modules, QR Code, flat", () => CheckMesh(Keep(qr.ToMesh(0.1f)), qr.Size, qr.Size, 0.1f, 0f, (row, col) => qr[row, col]));
            check("ToMesh covers the dark modules, QR Code, blocks", () => CheckMesh(Keep(qr.ToMesh(0.1f, 0.05f)), qr.Size, qr.Size, 0.1f, 0.05f, (row, col) => qr[row, col]));
            check("ToMesh covers the dark modules, Micro QR, blocks", () => CheckMesh(Keep(micro.ToMesh(0.1f, 0.05f)), micro.Size, micro.Size, 0.1f, 0.05f, (row, col) => micro[row, col]));
            check("ToMesh covers the dark modules, rMQR, blocks", () => CheckMesh(Keep(rmqr.ToMesh(0.1f, 0.05f)), rmqr.Width, rmqr.Height, 0.1f, 0.05f, (row, col) => rmqr[row, col]));
            check("ToMesh covers the dark modules, QR Code version 40, blocks", () =>
            {
                var large = QRCodeGenerator.Create("https://github.com/guitarrapc/FeatherQR", QREccLevel.M, new QRCodeGeneratorOptions { Version = new QRVersionRange(40, 40) });
                var mesh = Keep(large.ToMesh(0.1f, 0.05f));
                // Only a mesh past 65,535 vertices needs 32-bit indices.
                if (mesh.vertexCount <= ushort.MaxValue)
                    return $"{mesh.vertexCount} vertices fit 16-bit indices";
                return CheckMesh(mesh, large.Size, large.Size, 0.1f, 0.05f, (row, col) => large[row, col]);
            });
            check("ToMesh rejects a module size of zero or less, a negative depth, NaN and infinity", () =>
            {
                foreach (var (moduleSize, depth) in new[] { (0f, 0f), (-1f, 0f), (float.NaN, 0f), (float.PositiveInfinity, 0f), (1f, -1f), (1f, float.NaN), (1f, float.PositiveInfinity) })
                {
                    try
                    {
                        Keep(qr.ToMesh(moduleSize, depth));
                        return $"module size {moduleSize} and depth {depth} were accepted";
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                    }
                }
                return null;
            });
            check("ToSymbolColor keeps each channel of a Color32 and a Color", () =>
            {
                // Four different channels, none 255, so a swap or a dropped alpha shows.
                var source = new Color32(10, 20, 30, 40);
                var expected = new SymbolColor(10, 20, 30, 40);
                var fromColor32 = source.ToSymbolColor();
                var fromColor = ((Color)source).ToSymbolColor();
                if (!fromColor32.Equals(expected))
                    return $"Color32 gave {fromColor32.R}, {fromColor32.G}, {fromColor32.B}, {fromColor32.A}";
                return fromColor.Equals(expected) ? null : $"Color gave {fromColor.R}, {fromColor.G}, {fromColor.B}, {fromColor.A}";
            });
        }

        // Unity keeps the bottom row first, so Unity's row y must be the symbol's row height - 1 - y from the top.
        private static string SameRows(Texture2D texture, ImageSize size, WritePixels write)
        {
            if (texture.width != size.Width || texture.height != size.Height)
                return $"{texture.width}x{texture.height}, {size.Width}x{size.Height} expected";
            var expected = new byte[size.Width * size.Height * 4];
            if (!write(expected))
                return "the writer did not fit its own size";
            var stored = texture.GetPixelData<byte>(0).AsReadOnlySpan();
            var rowBytes = size.Width * 4;
            for (var y = 0; y < size.Height; y++)
            {
                if (!stored.Slice(y * rowBytes, rowBytes).SequenceEqual(expected.AsSpan((size.Height - 1 - y) * rowBytes, rowBytes)))
                    return $"Unity row {y} is not row {size.Height - 1 - y} from the top";
            }
            return null;
        }

        private static string SameLuminance(byte[] actual, byte[] expected, int width)
        {
            if (actual.Length != expected.Length)
                return $"{actual.Length} bytes, {expected.Length} expected";
            for (var i = 0; i < actual.Length; i++)
            {
                if (actual[i] != expected[i])
                    return $"row {i / width} from the top differs at column {i % width}";
            }
            return null;
        }

        // Each front face must cover dark modules only, and every dark module once, with row 0 at the top.
        // Columns and rows told apart catch a swapped rMQR, whose width and height differ.
        private static string CheckMesh(Mesh mesh, int columns, int rows, float moduleSize, float depth, Func<int, int, bool> isDark)
        {
            const float tolerance = 1e-4f;
            var bounds = mesh.bounds;
            if (Mathf.Abs(bounds.min.z + depth) > tolerance || Mathf.Abs(bounds.max.z) > tolerance)
                return $"z runs from {bounds.min.z} to {bounds.max.z}, -{depth} to 0 expected";

            var vertices = mesh.vertices;
            var normals = mesh.normals;
            var triangles = mesh.triangles;
            if (triangles.Length != vertices.Length / 4 * 6)
                return $"{triangles.Length} indices for {vertices.Length / 4} quads";
            // The coverage below reads each quad's vertices, so the quad's two triangles must draw that whole quad.
            // They do when they use only its corners, all four, and meet on a diagonal.
            for (var q = 0; q < triangles.Length / 6; q++)
            {
                var first = 0;
                var second = 0;
                for (var k = 0; k < 6; k++)
                {
                    var index = triangles[q * 6 + k];
                    // A 16-bit index wraps to the same corner of another quad, which the winding test passes.
                    if (index / 4 != q)
                        return $"quad {q} draws vertex {index} of another quad";
                    if (k < 3)
                        first |= 1 << (index % 4);
                    else
                        second |= 1 << (index % 4);
                }
                if ((first | second) != 15)
                    return $"quad {q} leaves a corner out";
                int shared0 = -1, shared1 = -1, onlyFirst = -1, onlySecond = -1;
                for (var c = 0; c < 4; c++)
                {
                    var inFirst = (first >> c & 1) != 0;
                    var inSecond = (second >> c & 1) != 0;
                    if (inFirst && inSecond)
                    {
                        if (shared0 < 0)
                            shared0 = c;
                        else
                            shared1 = c;
                    }
                    else if (inFirst)
                        onlyFirst = c;
                    else
                        onlySecond = c;
                }
                if (shared1 < 0 || onlyFirst < 0 || onlySecond < 0)
                    return $"quad {q}'s triangles share no edge";
                // A diagonal has the other two corners on opposite sides. An outer edge has both on one side, and the triangles overlap.
                var o = q * 4;
                var edge = vertices[o + shared1] - vertices[o + shared0];
                var sideFirst = Vector3.Cross(edge, vertices[o + onlyFirst] - vertices[o + shared0]);
                var sideSecond = Vector3.Cross(edge, vertices[o + onlySecond] - vertices[o + shared0]);
                if (Vector3.Dot(sideFirst, sideSecond) >= 0f)
                    return $"quad {q}'s triangles overlap";
            }
            for (var t = 0; t < triangles.Length; t += 3)
            {
                var a = vertices[triangles[t]];
                var facing = Vector3.Cross(vertices[triangles[t + 1]] - a, vertices[triangles[t + 2]] - a);
                if (Vector3.Dot(facing, normals[triangles[t]]) <= 0f)
                    return $"triangle {t / 3} faces away from its normal";
            }

            var covered = new bool[rows, columns];
            var halfWidth = columns * moduleSize / 2f;
            var halfHeight = rows * moduleSize / 2f;
            // Every quad has four vertices of its own. A block is its front quad, then its four sides.
            var quadsPerBlock = depth > 0f ? 5 : 1;
            for (var v = 0; v < vertices.Length; v += 4 * quadsPerBlock)
            {
                if (normals[v] != Vector3.back)
                    return $"quad {v / 4} should be a front face";
                float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
                for (var i = v; i < v + 4; i++)
                {
                    if (Mathf.Abs(vertices[i].z + depth) > tolerance)
                        return $"a front face sits at z = {vertices[i].z}";
                    minX = Mathf.Min(minX, vertices[i].x);
                    maxX = Mathf.Max(maxX, vertices[i].x);
                    minY = Mathf.Min(minY, vertices[i].y);
                    maxY = Mathf.Max(maxY, vertices[i].y);
                }
                var error = CheckSides(vertices, normals, v + 4, quadsPerBlock - 1, minX, maxX, minY, maxY, depth);
                if (error != null)
                    return error;

                var left = Mathf.RoundToInt((minX + halfWidth) / moduleSize);
                var right = Mathf.RoundToInt((maxX + halfWidth) / moduleSize);
                var top = Mathf.RoundToInt((halfHeight - maxY) / moduleSize);
                var bottom = Mathf.RoundToInt((halfHeight - minY) / moduleSize);
                if (left < 0 || top < 0 || right > columns || bottom > rows)
                    return $"a front face reaches past the symbol: columns {left}-{right}, rows {top}-{bottom}";
                for (var row = top; row < bottom; row++)
                {
                    for (var col = left; col < right; col++)
                    {
                        if (covered[row, col])
                            return $"module row {row}, column {col} is covered twice";
                        if (!isDark(row, col))
                            return $"module row {row}, column {col} is light but covered";
                        covered[row, col] = true;
                    }
                }
            }
            for (var row = 0; row < rows; row++)
            {
                for (var col = 0; col < columns; col++)
                {
                    if (isDark(row, col) && !covered[row, col])
                        return $"module row {row}, column {col} is dark but not covered";
                }
            }
            return null;
        }

        // Each side must face its own direction, stand on the front's edge on that side, run along the whole edge, and reach from z = -depth to 0.
        private static string CheckSides(Vector3[] vertices, Vector3[] normals, int first, int count, float minX, float maxX, float minY, float maxY, float depth)
        {
            const float tolerance = 1e-4f;
            var directions = new List<Vector3> { Vector3.left, Vector3.right, Vector3.up, Vector3.down };
            for (var s = first; s < first + 4 * count; s += 4)
            {
                var normal = normals[s];
                if (!directions.Remove(normal))
                    return $"quad {s / 4} faces {normal}, which its block has already or never has";
                var edge = normal == Vector3.left ? -minX : normal == Vector3.right ? maxX : normal == Vector3.up ? maxY : -minY;
                var runsAlongY = normal.x != 0f;
                float from = float.MaxValue, to = float.MinValue, near = float.MaxValue, far = float.MinValue;
                for (var i = s; i < s + 4; i++)
                {
                    if (Mathf.Abs(Vector3.Dot(vertices[i], normal) - edge) > tolerance)
                        return $"quad {s / 4} stands off its block's edge";
                    var along = runsAlongY ? vertices[i].y : vertices[i].x;
                    from = Mathf.Min(from, along);
                    to = Mathf.Max(to, along);
                    near = Mathf.Min(near, vertices[i].z);
                    far = Mathf.Max(far, vertices[i].z);
                }
                var (start, end) = runsAlongY ? (minY, maxY) : (minX, maxX);
                if (Mathf.Abs(from - start) > tolerance || Mathf.Abs(to - end) > tolerance || Mathf.Abs(near + depth) > tolerance || Mathf.Abs(far) > tolerance)
                    return $"quad {s / 4} does not cover its block's side";
            }
            return null;
        }
    }
}
