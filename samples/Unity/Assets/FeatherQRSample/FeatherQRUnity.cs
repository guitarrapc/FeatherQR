using System;
using System.Runtime.InteropServices;
using System.Threading;
using FeatherQR;
using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// Puts FeatherQR symbols into Unity textures and meshes, and reads symbols from textures.
    /// Unity keeps texture rows bottom first, and FeatherQR writes and reads them top first, so every crossing flips the rows.
    /// </summary>
    public static class FeatherQRUnity
    {
        /// <summary>One texel a module. Show the texture with <see cref="FilterMode.Point"/> and the modules stay sharp at any size.</summary>
        public static SymbolImageOptions OneTexelPerModule => new SymbolImageOptions { ModulePixelSize = 1 };

        public static Texture2D ToTexture2D(this QRCodeData symbol, in SymbolImageOptions options = default)
        {
            var texture = NewTexture();
            symbol.WriteTo(texture, options);
            return texture;
        }

        public static Texture2D ToTexture2D(this MicroQRCodeData symbol, in SymbolImageOptions options = default)
        {
            var texture = NewTexture();
            symbol.WriteTo(texture, options);
            return texture;
        }

        public static Texture2D ToTexture2D(this RmQRCodeData symbol, in SymbolImageOptions options = default)
        {
            var texture = NewTexture();
            symbol.WriteTo(texture, options);
            return texture;
        }

        /// <summary>Writes the symbol into a readable <paramref name="texture"/>, resizes it if needed, and uploads it with its mipmaps.</summary>
        public static void WriteTo(this QRCodeData symbol, Texture2D texture, in SymbolImageOptions options = default)
        {
            var pixels = Prepare(texture, SymbolImageWriter.GetImageSize(symbol, options));
            if (!SymbolImageWriter.TryWritePixels(symbol, pixels, PixelLayout.Rgba8888, premultipliedAlpha: false, out _, out var height, options))
                throw new InvalidOperationException("The texture does not have enough space for the symbol.");
            Upload(texture, pixels, height);
        }

        public static void WriteTo(this MicroQRCodeData symbol, Texture2D texture, in SymbolImageOptions options = default)
        {
            var pixels = Prepare(texture, SymbolImageWriter.GetImageSize(symbol, options));
            if (!SymbolImageWriter.TryWritePixels(symbol, pixels, PixelLayout.Rgba8888, premultipliedAlpha: false, out _, out var height, options))
                throw new InvalidOperationException("The texture does not have enough space for the symbol.");
            Upload(texture, pixels, height);
        }

        public static void WriteTo(this RmQRCodeData symbol, Texture2D texture, in SymbolImageOptions options = default)
        {
            var pixels = Prepare(texture, SymbolImageWriter.GetImageSize(symbol, options));
            if (!SymbolImageWriter.TryWritePixels(symbol, pixels, PixelLayout.Rgba8888, premultipliedAlpha: false, out _, out var height, options))
                throw new InvalidOperationException("The texture does not have enough space for the symbol.");
            Upload(texture, pixels, height);
        }

        /// <summary>
        /// The dark modules as a mesh, centered on the origin and facing -Z, the side a default camera sees.
        /// With <paramref name="depth"/> above zero, every rectangle becomes a block that stands out toward the camera.
        /// </summary>
        public static Mesh ToMesh(this QRCodeData symbol, float moduleSize = 1f, float depth = 0f)
            => BuildMesh(symbol.GetModuleRectangles(), symbol.Size, symbol.Size, moduleSize, depth);

        public static Mesh ToMesh(this MicroQRCodeData symbol, float moduleSize = 1f, float depth = 0f)
            => BuildMesh(symbol.GetModuleRectangles(), symbol.Size, symbol.Size, moduleSize, depth);

        public static Mesh ToMesh(this RmQRCodeData symbol, float moduleSize = 1f, float depth = 0f)
            => BuildMesh(symbol.GetModuleRectangles(), symbol.Width, symbol.Height, moduleSize, depth);

        /// <summary>
        /// The texture's pixels as luminance, top row first, as the decoders take them.
        /// The texture must be readable: an imported one needs Read/Write in its import settings.
        /// </summary>
        public static byte[] GetLuminance(this Texture2D texture)
        {
            var luminance = new byte[texture.width * texture.height];
            texture.GetLuminance(luminance);
            return luminance;
        }

        public static void GetLuminance(this Texture2D texture, Span<byte> luminance)
        {
            if (!texture.isReadable)
                throw new InvalidOperationException($"Texture {texture.name} is not readable. Turn on Read/Write in its import settings.");

            if (TryGetPixelLayout(texture.format, out var layout))
            {
                // The pixels as stored, with no copy.
                var pixels = texture.GetPixelData<byte>(0).AsReadOnlySpan();
                ConvertBottomUp(pixels, texture.width, texture.height, pixels.Length / texture.height, layout, luminance);
                return;
            }

            // Compressed and other formats: Unity decodes them to RGBA on the CPU.
            var colors = texture.GetPixels32();
            ConvertBottomUp(MemoryMarshal.AsBytes(colors.AsSpan()), texture.width, texture.height, texture.width * 4, PixelLayout.Rgba8888, luminance);
        }

        /// <summary>
        /// The camera's current frame as luminance, top row first.
        /// <paramref name="frame"/> keeps the frame's pixels between calls, so reading every frame allocates nothing once the size settles.
        /// It copies and converts on the calling thread. <c>ReadQRCodeAsync</c> and <c>ReadSymbolsAsync</c> convert on a worker thread instead.
        /// </summary>
        public static void GetLuminance(this WebCamTexture camera, ref Color32[] frame, Span<byte> luminance)
        {
            var width = camera.width;
            var height = camera.height;
            if (frame == null || frame.Length != width * height)
                frame = new Color32[width * height];
            camera.GetPixels32(frame);
            ConvertBottomUp(MemoryMarshal.AsBytes(frame.AsSpan()), width, height, width * 4, PixelLayout.Rgba8888, luminance);
        }

        /// <summary>
        /// Reads the camera's frames until one holds a QR Code, and returns its text.
        /// It looks for QR Code only and stops at the first one, so no other read does less work a frame.
        /// Copies updated camera frames on the main thread, and converts and decodes them on a worker thread.
        /// Call it on the main thread. It returns, and throws, on the main thread.
        /// </summary>
        public static async Awaitable<string> ReadQRCodeAsync(this WebCamTexture camera, CancellationToken cancellationToken = default)
        {
            var texts = await camera.ReadSymbolsAsync(
                (luminance, width, height, token) => QRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _) ? new[] { text } : Array.Empty<string>(),
                cancellationToken);
            return texts[0];
        }

        /// <summary>
        /// Reads the camera's frames until one holds a QR Code, Micro QR or rMQR symbol, and returns every symbol in that frame.
        /// A frame without a symbol takes two to three times as long as with <see cref="ReadQRCodeAsync"/>.
        /// </summary>
        public static Awaitable<SymbolDecodeResult[]> ReadSymbolsAsync(this WebCamTexture camera, CancellationToken cancellationToken = default)
            => camera.ReadSymbolsAsync((luminance, width, height, token) => SymbolDecoder.DecodeImageSymbols(luminance, width, height, token), cancellationToken);

        /// <summary>
        /// Reads the camera with <paramref name="decode"/> until a frame gives a result.
        /// <see cref="QRCodeDecoder"/> alone takes less than half as long a frame as <see cref="SymbolDecoder"/>, and finds no other kind.
        /// </summary>
        public static async Awaitable<T[]> ReadSymbolsAsync<T>(this WebCamTexture camera, Func<byte[], int, int, CancellationToken, T[]> decode, CancellationToken cancellationToken = default)
        {
            Color32[] frame = null;
            byte[] luminance = null;
            while (true)
            {
                await Awaitable.NextFrameAsync(cancellationToken);
                // A camera reports 16x16 until its first frame.
                if (!camera.isPlaying || !camera.didUpdateThisFrame || camera.width <= 16)
                    continue;
                var width = camera.width;
                var height = camera.height;
                if (luminance == null || luminance.Length != width * height)
                {
                    frame = new Color32[width * height];
                    luminance = new byte[width * height];
                }
                // Only the copy needs the main thread. The worker converts the copy to luminance.
                camera.GetPixels32(frame);

                // The buffers are locals, and this method waits for the worker, so no two threads use them at once.
                T[] found;
                await Awaitable.BackgroundThreadAsync();
                try
                {
                    ToLuminance(MemoryMarshal.AsBytes(frame.AsSpan()), width, height, PixelLayout.Rgba8888, luminance);
                    found = decode(luminance, width, height, cancellationToken);
                }
                finally
                {
                    // Back on the main thread also when the decoder throws, so the caller can use Unity objects.
                    await Awaitable.MainThreadAsync();
                }
                // A cancel that comes while the worker decodes still wins over the result.
                cancellationToken.ThrowIfCancellationRequested();
                if (found.Length > 0)
                    return found;
            }
        }

        /// <summary>
        /// Converts pixels copied out of a texture, bottom row first as Unity keeps them, to luminance, top row first.
        /// It touches no Unity object, so a worker thread can run it while the main thread draws the next frame.
        /// </summary>
        public static void ToLuminance(ReadOnlySpan<byte> pixels, int width, int height, PixelLayout layout, Span<byte> luminance)
            => ConvertBottomUp(pixels, width, height, pixels.Length / height, layout, luminance);

        /// <summary>Reads every QR Code, Micro QR, and rMQR symbol in the texture.</summary>
        public static SymbolDecodeResult[] DecodeSymbols(this Texture2D texture)
            => SymbolDecoder.DecodeImageSymbols(texture.GetLuminance(), texture.width, texture.height);

        // One row a call, so the bottom row of a Unity image lands at the bottom of the luminance.
        private static void ConvertBottomUp(ReadOnlySpan<byte> pixels, int width, int height, int rowBytes, PixelLayout layout, Span<byte> luminance)
        {
            for (var y = 0; y < height; y++)
                LuminanceConverter.Convert(pixels.Slice(y * rowBytes, rowBytes), width, 1, rowBytes, layout, premultipliedAlpha: false, luminance.Slice((height - 1 - y) * width, width));
        }

        public static SymbolColor ToSymbolColor(this Color32 color) => new SymbolColor(color.r, color.g, color.b, color.a);

        private static Texture2D NewTexture()
            => new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };

        private static Span<byte> Prepare(Texture2D texture, ImageSize size)
        {
            if (texture.width != size.Width || texture.height != size.Height || texture.format != TextureFormat.RGBA32)
            {
                if (!texture.Reinitialize(size.Width, size.Height, TextureFormat.RGBA32, texture.mipmapCount > 1))
                    throw new InvalidOperationException($"Texture {texture.name} could not be resized to {size.Width}x{size.Height} RGBA32.");
            }
            return texture.GetPixelData<byte>(0).AsSpan();
        }

        private static void Upload(Texture2D texture, Span<byte> pixels, int height)
        {
            var rowBytes = pixels.Length / height;
            Span<byte> row = rowBytes <= 4096 ? stackalloc byte[rowBytes] : new byte[rowBytes];
            for (int top = 0, bottom = height - 1; top < bottom; top++, bottom--)
            {
                var upper = pixels.Slice(top * rowBytes, rowBytes);
                var lower = pixels.Slice(bottom * rowBytes, rowBytes);
                upper.CopyTo(row);
                lower.CopyTo(upper);
                row.CopyTo(lower);
            }
            texture.Apply(updateMipmaps: texture.mipmapCount > 1);
        }

        private static bool TryGetPixelLayout(TextureFormat format, out PixelLayout layout)
        {
            switch (format)
            {
                case TextureFormat.RGBA32: layout = PixelLayout.Rgba8888; return true;
                case TextureFormat.BGRA32: layout = PixelLayout.Bgra8888; return true;
                case TextureFormat.RGB24: layout = PixelLayout.Rgb24; return true;
                case TextureFormat.R8: layout = PixelLayout.Gray8; return true;
                default: layout = default; return false;
            }
        }

        private static Mesh BuildMesh(ModuleRect[] rectangles, int columns, int rows, float moduleSize, float depth)
        {
            var solid = depth > 0f;
            var quadsPerRectangle = solid ? 5 : 1; // the front, and four sides for a block
            var vertices = new Vector3[rectangles.Length * quadsPerRectangle * 4];
            var normals = new Vector3[vertices.Length];
            var triangles = new int[rectangles.Length * quadsPerRectangle * 6];
            var count = 0;

            var halfWidth = columns * moduleSize / 2f;
            var halfHeight = rows * moduleSize / 2f;
            var front = -depth;
            foreach (var r in rectangles)
            {
                // Module rows count down from the top, and Unity's Y axis points up.
                var left = r.X * moduleSize - halfWidth;
                var right = left + r.Width * moduleSize;
                var top = halfHeight - r.Y * moduleSize;
                var bottom = top - r.Height * moduleSize;

                // Each quad goes clockwise as seen from outside, the front face winding in Unity.
                AddQuad(new Vector3(left, bottom, front), new Vector3(left, top, front), new Vector3(right, top, front), new Vector3(right, bottom, front), Vector3.back);
                if (!solid)
                    continue;
                AddQuad(new Vector3(left, bottom, 0), new Vector3(left, top, 0), new Vector3(left, top, front), new Vector3(left, bottom, front), Vector3.left);
                AddQuad(new Vector3(right, bottom, front), new Vector3(right, top, front), new Vector3(right, top, 0), new Vector3(right, bottom, 0), Vector3.right);
                AddQuad(new Vector3(left, top, front), new Vector3(left, top, 0), new Vector3(right, top, 0), new Vector3(right, top, front), Vector3.up);
                AddQuad(new Vector3(left, bottom, 0), new Vector3(left, bottom, front), new Vector3(right, bottom, front), new Vector3(right, bottom, 0), Vector3.down);
            }

            var mesh = new Mesh { name = "Symbol modules" };
            if (vertices.Length > ushort.MaxValue)
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;

            void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                var v = count * 4;
                var t = count * 6;
                vertices[v] = a;
                vertices[v + 1] = b;
                vertices[v + 2] = c;
                vertices[v + 3] = d;
                normals[v] = normals[v + 1] = normals[v + 2] = normals[v + 3] = normal;
                triangles[t] = v;
                triangles[t + 1] = v + 1;
                triangles[t + 2] = v + 2;
                triangles[t + 3] = v;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
                count++;
            }
        }
    }
}
