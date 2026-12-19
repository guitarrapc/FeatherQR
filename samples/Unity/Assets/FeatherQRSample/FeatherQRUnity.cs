using System;
using System.Runtime.InteropServices;
using System.Threading;
using FeatherQR;
using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// Puts FeatherQR symbols into Unity textures and meshes, and reads symbols from textures.
    /// Unity keeps texture rows bottom first, and FeatherQR writes and reads them top first, so the helpers reorder the rows on the way.
    /// Decode results are not flipped back, so their <c>Corners</c> count rows from the top of the image.
    /// A camera frame is read as its texture holds it, without <see cref="WebCamTexture.videoRotationAngle"/> or <see cref="WebCamTexture.videoVerticallyMirrored"/> applied.
    /// </summary>
    public static class FeatherQRUnity
    {
        /// <summary>One texel a module. Show the texture with <see cref="FilterMode.Point"/> and the modules stay sharp at any size.</summary>
        public static SymbolImageOptions OneTexelPerModule => new SymbolImageOptions { ModulePixelSize = 1 };

        // A camera tries again on the next frame, so the reads trade a few symbols for speed.
        private static readonly ImageDecodeOptions Fast = new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast };

        /// <summary>
        /// A new readable texture with the symbol.
        /// The caller destroys it when done, or writes the next symbol into it with <c>WriteTo</c>.
        /// </summary>
        public static Texture2D ToTexture2D(this QRCodeData symbol, in SymbolImageOptions options = default)
        {
            var texture = NewTexture(SymbolImageWriter.GetImageSize(symbol, options));
            symbol.WriteTo(texture, options);
            return texture;
        }

        public static Texture2D ToTexture2D(this MicroQRCodeData symbol, in SymbolImageOptions options = default)
        {
            var texture = NewTexture(SymbolImageWriter.GetImageSize(symbol, options));
            symbol.WriteTo(texture, options);
            return texture;
        }

        public static Texture2D ToTexture2D(this RmQRCodeData symbol, in SymbolImageOptions options = default)
        {
            var texture = NewTexture(SymbolImageWriter.GetImageSize(symbol, options));
            symbol.WriteTo(texture, options);
            return texture;
        }

        /// <summary>
        /// Writes the symbol into a readable <paramref name="texture"/>, resizes it if needed, and uploads it with its mipmaps.
        /// A sprite made from the texture keeps its old size, so make the sprite again after a resize.
        /// </summary>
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
        /// The dark modules as a new mesh, facing -Z, the side a default camera sees, with the symbol's center at the origin.
        /// With <paramref name="depth"/> above zero, every rectangle becomes a block from z = 0 to z = -depth, open at the back.
        /// The caller destroys the mesh when done.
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
        /// Unity returns the missing channels of some float formats, such as RHalf and RFloat, at full, so those read with less contrast.
        /// </summary>
        public static byte[] GetLuminance(this Texture2D texture)
        {
            var luminance = new byte[texture.width * texture.height];
            texture.GetLuminance(luminance);
            return luminance;
        }

        public static void GetLuminance(this Texture2D texture, Span<byte> luminance)
        {
            ThrowIfNotReadable(texture);
            if (TryGetPixelLayout(texture.format, out var layout))
            {
                // The converter reads these formats as stored, so no Color32 copy is needed.
                var pixels = texture.GetPixelData<byte>(0).AsReadOnlySpan();
                ConvertBottomUp(pixels, texture.width, texture.height, pixels.Length / texture.height, layout, luminance);
                return;
            }

            // Unity decodes compressed and other formats to RGBA on the CPU.
            var colors = texture.GetPixels32();
            ConvertBottomUp(MemoryMarshal.AsBytes(colors.AsSpan()), texture.width, texture.height, texture.width * 4, PixelLayout.Rgba8888, luminance);
        }

        /// <summary>
        /// The camera's current frame as luminance, top row first.
        /// Call it on the main thread while the camera plays. Size <paramref name="luminance"/> from the camera's width and height in the same frame. A camera reports 16x16 until its first frame.
        /// <paramref name="frame"/> keeps the frame's pixels between calls, so reading every frame allocates nothing once the size settles.
        /// It copies and converts on the main thread. <c>ReadQRCodeAsync</c> and <c>ReadSymbolsAsync</c> convert on a worker thread instead.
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
        /// It looks for QR Code only and stops at the first one, at <see cref="ImageDecodeEffort.Fast"/>.
        /// Copies updated camera frames on the main thread, and converts and decodes them on a worker thread.
        /// The Web platform does not support that worker thread.
        /// Call it on the main thread. It returns, and throws, on the main thread.
        /// It keeps waiting while the camera is stopped.
        /// Cancel it before you destroy the camera.
        /// </summary>
        public static async Awaitable<string> ReadQRCodeAsync(this WebCamTexture camera, CancellationToken cancellationToken = default)
        {
            // TryDecodeImage takes no token. With room for one result, this call also stops at the first read.
            var first = new QRCodeDecodeResult[1];
            var texts = await camera.ReadSymbolsAsync(
                (luminance, width, height, token) => QRCodeDecoder.DecodeImageSymbols(luminance, width, height, first, Fast, token) > 0 ? new[] { first[0].Text } : Array.Empty<string>(),
                cancellationToken);
            return texts[0];
        }

        /// <summary>
        /// Reads the camera's frames until one holds a QR Code, Micro QR or rMQR symbol, and returns every symbol in that frame.
        /// It looks for three symbologies, so a frame without a symbol takes longer than with <see cref="ReadQRCodeAsync"/>.
        /// It decodes at <see cref="ImageDecodeEffort.Standard"/>, because it stops at that frame and a symbol the fast effort misses there is not tried again.
        /// It runs as <see cref="ReadQRCodeAsync"/> does.
        /// </summary>
        public static Awaitable<SymbolDecodeResult[]> ReadSymbolsAsync(this WebCamTexture camera, CancellationToken cancellationToken = default)
            => camera.ReadSymbolsAsync((luminance, width, height, token) => SymbolDecoder.DecodeImageSymbols(luminance, width, height, cancellationToken: token), cancellationToken);

        /// <summary>
        /// Reads the camera with <paramref name="decode"/> until a frame gives a result. It runs as <see cref="ReadQRCodeAsync"/> does, and passes the cancellation token on to <paramref name="decode"/>.
        /// A null or empty array from <paramref name="decode"/> means no result.
        /// Each call allocates its own frame buffers, five bytes a pixel.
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
                await Awaitable.BackgroundThreadAsync();
                ConvertBottomUp(MemoryMarshal.AsBytes(frame.AsSpan()), width, height, width * 4, PixelLayout.Rgba8888, luminance);
                var found = decode(luminance, width, height, cancellationToken);
                // A decoder that throws needs no return here. Unity resumes the caller on the main thread, where this method started.
                await Awaitable.MainThreadAsync();
                // A cancel that comes while the worker decodes still wins over the result.
                cancellationToken.ThrowIfCancellationRequested();
                if (found != null && found.Length > 0)
                    return found;
            }
        }

        /// <summary>
        /// Converts pixels copied out of a texture, bottom row first as Unity keeps them, to luminance, top row first.
        /// The rows must follow each other with no padding. Bytes after the last row are ignored, so a pooled buffer works.
        /// It touches no Unity object, so a worker thread can run it while the main thread draws the next frame.
        /// </summary>
        public static void ToLuminance(ReadOnlySpan<byte> pixels, int width, int height, PixelLayout layout, Span<byte> luminance)
            => ConvertBottomUp(pixels, width, height, (long)width * BytesPerPixel(layout), layout, luminance);

        /// <summary>
        /// Reads every QR Code, Micro QR, and rMQR symbol in the texture.
        /// Call it on the main thread. It converts and decodes there too.
        /// </summary>
        public static SymbolDecodeResult[] DecodeSymbols(this Texture2D texture)
            => SymbolDecoder.DecodeImageSymbols(texture.GetLuminance(), texture.width, texture.height);

        public static SymbolColor ToSymbolColor(this Color32 color) => new SymbolColor(color.r, color.g, color.b, color.a);

        public static SymbolColor ToSymbolColor(this Color color) => ((Color32)color).ToSymbolColor();

        // One row a call, so the bottom row of a Unity image lands at the bottom of the luminance.
        // The row length is a long, so a row past the int range still reaches the size checks.
        private static void ConvertBottomUp(ReadOnlySpan<byte> pixels, int width, int height, long rowBytes, PixelLayout layout, Span<byte> luminance)
        {
            // The length checks below multiply the sizes, which works only for sizes of zero or more.
            if (width < 0)
                throw new ArgumentOutOfRangeException(nameof(width), width, "The width must not be negative.");
            if (height < 0)
                throw new ArgumentOutOfRangeException(nameof(height), height, "The height must not be negative.");
            // The row slices below would fail first, with no word on the size.
            if (luminance.Length < (long)width * height)
                throw new ArgumentException($"The luminance has {luminance.Length} bytes, and a {width}x{height} image needs {(long)width * height}.", nameof(luminance));
            if (pixels.Length < rowBytes * height)
                throw new ArgumentException($"The pixels have {pixels.Length} bytes, and {height} rows of {rowBytes} bytes need {rowBytes * height}.", nameof(pixels));

            // Past the pixel check, every row lies inside the pixels, so the casts to int are exact.
            for (var y = 0; y < height; y++)
                LuminanceConverter.Convert(pixels.Slice((int)(y * rowBytes), (int)rowBytes), width, 1, (int)rowBytes, layout, premultipliedAlpha: false, luminance.Slice((height - 1 - y) * width, width));
        }

        private static int BytesPerPixel(PixelLayout layout)
        {
            switch (layout)
            {
                case PixelLayout.Gray8: return 1;
                case PixelLayout.Rgb24:
                case PixelLayout.Bgr24: return 3;
                default: return 4;
            }
        }

        // The size comes from GetImageSize, which throws for rejected options before a texture exists to leak.
        private static Texture2D NewTexture(ImageSize size)
            => new Texture2D(size.Width, size.Height, TextureFormat.RGBA32, mipChain: false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };

        private static Span<byte> Prepare(Texture2D texture, ImageSize size)
        {
            ThrowIfNotReadable(texture);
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

        private static void ThrowIfNotReadable(Texture2D texture)
        {
            if (!texture.isReadable)
                throw new InvalidOperationException($"Texture {texture.name} is not readable. Turn on Read/Write in its import settings.");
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
            if (!float.IsFinite(moduleSize) || moduleSize <= 0f)
                throw new ArgumentOutOfRangeException(nameof(moduleSize), moduleSize, "The module size must be a finite number above zero.");
            if (!float.IsFinite(depth) || depth < 0f)
                throw new ArgumentOutOfRangeException(nameof(depth), depth, "The depth must be a finite number, zero or above.");

            var solid = depth > 0f;
            // A block has a front and four sides.
            var quadsPerRectangle = solid ? 5 : 1;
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
