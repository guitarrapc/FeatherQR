using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using FeatherQR;

namespace FeatherQRSample
{
    /// <summary>
    /// Times the FeatherQR calls an app makes most, and checks each result once.
    /// Plain C# with no Unity types, so a .NET console app can run the same cases for comparison.
    /// </summary>
    public static class FeatherQRBenchmark
    {
        public readonly struct Result
        {
            public Result(string name, double microseconds, bool verified)
            {
                Name = name;
                Microseconds = microseconds;
                Verified = verified;
            }

            public string Name { get; }

            /// <summary>The median time of one call, in microseconds.</summary>
            public double Microseconds { get; }

            /// <summary>Whether the verification passed.</summary>
            public bool Verified { get; }
        }

        public const string Url = "https://github.com/guitarrapc/FeatherQR";

        public static List<Result> Run(Action<string> log, double warmupSeconds = 0.5, double measureSeconds = 0.5)
        {
            var results = new List<Result>();
            // A case that throws is reported and the run goes on, so one broken call does not hide the others.
            void Add(string name, Func<bool> verify, Action body)
            {
                try
                {
                    var verified = verify();
                    var microseconds = Measure(body, warmupSeconds, measureSeconds);
                    results.Add(new Result(name, microseconds, verified));
                    log($"{name,-44} {microseconds,12:F2} us {(verified ? "ok" : "MISMATCH")}");
                }
                catch (Exception e)
                {
                    results.Add(new Result(name, double.NaN, false));
                    log($"{name,-44} {"threw",12}    {e.GetType().Name} in {e.TargetSite?.DeclaringType?.Name}.{e.TargetSite?.Name}");
                }
            }

            var text500 = Repeat("FeatherQR generates and decodes QR Code, Micro QR, and rMQR symbols. ", 500);
            var text1800 = Repeat("The quick brown fox jumps over the lazy dog 0123456789. ", 1800);
            var chars = new char[4096];

            // Generate: the span overload writes one byte a module and allocates nothing.
            foreach (var (label, payload, level) in new[] { ("URL 40 chars M", Url, QREccLevel.M), ("500 chars M", text500, QREccLevel.M), ("1800 chars L", text1800, QREccLevel.L) })
            {
                QRCodeGenerator.TryGetRequiredBufferSize(payload, level, out var size);
                var modules = new byte[size.BufferSize];
                var written = QRCodeGenerator.Create(payload, level, modules);
                bool Verify() => QRCodeDecoder.TryDecode(modules.AsSpan(0, written), size.Size, chars, out var charsWritten, out _)
                    && chars.AsSpan(0, charsWritten).SequenceEqual(payload.AsSpan());
                Add($"Generate QR v{size.Version} {label} (span)", Verify, () => QRCodeGenerator.Create(payload, level, modules));
                Add($"Decode matrix QR v{size.Version} {label}", Verify, () => QRCodeDecoder.TryDecode(modules.AsSpan(0, written), size.Size, chars, out _, out _));
            }

            var url = QRCodeGenerator.Create(Url, QREccLevel.M);
            Add($"Generate QR v{url.Version} URL (QRCodeData)", () => QRCodeDecoder.TryDecode(url, out var urlText) && urlText == Url, () => QRCodeGenerator.Create(Url, QREccLevel.M));

            var large = QRCodeGenerator.Create(text1800, QREccLevel.L);
            var rectangles = new ModuleRect[large.GetModuleRectanglesMaxCount()];
            large.TryGetModuleRectangles(rectangles, out var rectangleCount);
            Add($"Module rectangles QR v{large.Version} ({rectangleCount} rects)", () => rectangleCount > 0,() => large.TryGetModuleRectangles(rectangles, out _));

            // Pixels for a texture: one texel a module, and 8 pixels a module.
            var oneTexel = new SymbolImageOptions { ModulePixelSize = 1 };
            var rgba1 = new byte[SymbolImageWriter.GetPixelBufferSize(url, PixelLayout.Rgba8888, oneTexel)];
            Add($"Pixels RGBA QR v{url.Version} 1 px/module", () => SymbolImageWriter.TryWritePixels(url, rgba1, PixelLayout.Rgba8888, false, out _, out _, oneTexel), () => SymbolImageWriter.TryWritePixels(url, rgba1, PixelLayout.Rgba8888, false, out _, out _, oneTexel));
            var rgba8 = new byte[SymbolImageWriter.GetPixelBufferSize(url, PixelLayout.Rgba8888)];
            Add($"Pixels RGBA QR v{url.Version} 8 px/module", () => SymbolImageWriter.TryWritePixels(url, rgba8, PixelLayout.Rgba8888, false, out _, out _), () => SymbolImageWriter.TryWritePixels(url, rgba8, PixelLayout.Rgba8888, false, out _, out _));
            var png = SymbolImageWriter.GetPngBytes(url);
            Add($"PNG QR v{url.Version} 8 px/module ({png.Length} bytes)", () => png.Length > 0,() => SymbolImageWriter.GetPngBytes(url));

            // Read images: clean renders at 4 pixels a module, then a rotated and scaled one.
            var four = new SymbolImageOptions { ModulePixelSize = 4 };
            foreach (var (label, payload, level) in new[] { ("URL", Url, QREccLevel.M), ("500 chars", text500, QREccLevel.M) })
            {
                var symbol = QRCodeGenerator.Create(payload, level);
                var gray = Render(symbol, four, out var width, out var height);
                Add($"Decode image QR v{symbol.Version} {label} {width}x{height}", () => QRCodeDecoder.TryDecodeImage(gray, width, height, out var read, out _) && read == payload,() => QRCodeDecoder.TryDecodeImage(gray, width, height, chars, out _, out _));
            }

            {
                var symbol = QRCodeGenerator.Create(text500, QREccLevel.M);
                var gray = Render(symbol, four, out var width, out var height);
                var rotated = Rotate(gray, width, height, 800, 800, 17, 1.1);
                Add($"Decode image QR v{symbol.Version} rotated 17deg 800x800", () => QRCodeDecoder.TryDecodeImage(rotated, 800, 800, out var read, out _) && read == text500,() => QRCodeDecoder.TryDecodeImage(rotated, 800, 800, chars, out _, out _));
            }

            var luminance = new byte[1280 * 720];
            var screen = new byte[1280 * 720 * 4];
            bool VerifyLuminance()
            {
                luminance.AsSpan().Fill(127);
                LuminanceConverter.Convert(screen, 1280, 720, 1280 * 4, PixelLayout.Rgba8888, false, luminance);
                return Array.TrueForAll(luminance, value => value == 255);
            }
            Add("Luminance RGBA 1280x720", VerifyLuminance, () => LuminanceConverter.Convert(screen, 1280, 720, 1280 * 4, PixelLayout.Rgba8888, false, luminance));

            // Micro QR and rMQR.
            {
                const string payload = "FeatherQR";
                MicroQRCodeGenerator.TryGetRequiredBufferSize(payload, MicroQREccLevel.M, out var size);
                var modules = new byte[size.BufferSize];
                MicroQRCodeGenerator.Create(payload, MicroQREccLevel.M, modules);
                bool Verify() => MicroQRCodeDecoder.TryDecode(modules, size.Size, out var read, out _) && read == payload;
                Add($"Generate Micro QR {size.Version}", Verify, () => MicroQRCodeGenerator.Create(payload, MicroQREccLevel.M, modules));
                Add($"Decode matrix Micro QR {size.Version}",
                    () => MicroQRCodeDecoder.TryDecode(modules, size.Size, chars, out var count, out _) && chars.AsSpan(0, count).SequenceEqual(payload.AsSpan()),
                    () => MicroQRCodeDecoder.TryDecode(modules, size.Size, chars, out _, out _));
            }

            {
                RmQRCodeGenerator.TryGetRequiredBufferSize(Url, RmQREccLevel.M, out var size);
                var modules = new byte[size.BufferSize];
                var options = new RmQRCodeGeneratorOptions { Version = size.Version };
                RmQRCodeGenerator.Create(Url, RmQREccLevel.M, modules, options);
                bool Verify() => RmQRCodeDecoder.TryDecode(modules, size.Width, size.Height, out var read, out _) && read == Url;
                Add($"Generate rMQR {size.Version}", Verify, () => RmQRCodeGenerator.Create(Url, RmQREccLevel.M, modules, options));
                Add($"Decode matrix rMQR {size.Version}",
                    () => RmQRCodeDecoder.TryDecode(modules, size.Width, size.Height, chars, out var count, out _) && chars.AsSpan(0, count).SequenceEqual(Url.AsSpan()),
                    () => RmQRCodeDecoder.TryDecode(modules, size.Width, size.Height, chars, out _, out _));
            }

            // Every symbology in one image.
            {
                var sheet = Sheet(out var width, out var height);
                var destination = new SymbolDecodeResult[4];
                int Decode() => SymbolDecoder.DecodeImageSymbols(sheet, width, height, destination);
                bool Verify()
                {
                    var count = Decode();
                    var found = 0;
                    for (var i = 0; i < count; i++)
                    {
                        var symbol = destination[i];
                        found |= (symbol.Symbology, symbol.Text) switch
                        {
                            (Symbology.StandardQR, "QR Code") => 1,
                            (Symbology.MicroQR, "Micro QR") => 2,
                            (Symbology.RmQR, "rMQR") => 4,
                            _ => 0,
                        };
                    }
                    return count == 3 && found == 7;
                }
                Add($"SymbolDecoder 3 symbols {width}x{height}", Verify, () => Decode());
            }

            return results;
        }

        /// <summary>Runs the body for the warm-up time, then returns the median of seven timed batches.</summary>
        private static double Measure(Action body, double warmupSeconds, double measureSeconds)
        {
            var stopwatch = Stopwatch.StartNew();
            var calls = 0;
            do
            {
                body();
                calls++;
            }
            while (stopwatch.Elapsed.TotalSeconds < warmupSeconds);

            var batch = Math.Max(1, (int)(measureSeconds / 7 / (stopwatch.Elapsed.TotalSeconds / calls)));
            var samples = new double[7];
            for (var s = 0; s < samples.Length; s++)
            {
                stopwatch.Restart();
                for (var i = 0; i < batch; i++)
                    body();
                samples[s] = stopwatch.Elapsed.TotalMilliseconds * 1000 / batch;
            }
            Array.Sort(samples);
            return samples[samples.Length / 2];
        }

        private static string Repeat(string sentence, int length)
        {
            var builder = new StringBuilder(length + sentence.Length);
            while (builder.Length < length)
                builder.Append(sentence);
            return builder.ToString(0, length);
        }

        private static byte[] Render(QRCodeData symbol, in SymbolImageOptions options, out int width, out int height)
        {
            var gray = new byte[SymbolImageWriter.GetPixelBufferSize(symbol, PixelLayout.Gray8, options)];
            SymbolImageWriter.TryWritePixels(symbol, gray, PixelLayout.Gray8, false, out width, out height, options);
            return gray;
        }

        /// <summary>Rotates and scales a gray image about its center into a white canvas, with bilinear sampling.</summary>
        private static byte[] Rotate(byte[] source, int sourceWidth, int sourceHeight, int width, int height, double degrees, double scale)
        {
            var target = new byte[width * height];
            var radians = degrees * Math.PI / 180;
            var cos = Math.Cos(radians) / scale;
            var sin = Math.Sin(radians) / scale;
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var dx = x - width / 2.0;
                    var dy = y - height / 2.0;
                    var sx = cos * dx + sin * dy + sourceWidth / 2.0;
                    var sy = -sin * dx + cos * dy + sourceHeight / 2.0;
                    var x0 = (int)Math.Floor(sx);
                    var y0 = (int)Math.Floor(sy);
                    if (x0 < 0 || y0 < 0 || x0 + 1 >= sourceWidth || y0 + 1 >= sourceHeight)
                    {
                        target[y * width + x] = 255;
                        continue;
                    }
                    var fx = sx - x0;
                    var fy = sy - y0;
                    var top = source[y0 * sourceWidth + x0] * (1 - fx) + source[y0 * sourceWidth + x0 + 1] * fx;
                    var bottom = source[(y0 + 1) * sourceWidth + x0] * (1 - fx) + source[(y0 + 1) * sourceWidth + x0 + 1] * fx;
                    target[y * width + x] = (byte)(top * (1 - fy) + bottom * fy + 0.5);
                }
            }
            return target;
        }

        /// <summary>A QR Code, a Micro QR symbol, and an rMQR symbol side by side on white.</summary>
        private static byte[] Sheet(out int width, out int height)
        {
            var four = new SymbolImageOptions { ModulePixelSize = 4 };
            var qr = QRCodeGenerator.Create("QR Code", QREccLevel.M);
            var micro = MicroQRCodeGenerator.Create("Micro QR", MicroQREccLevel.L);
            var rmqr = RmQRCodeGenerator.Create("rMQR", RmQREccLevel.M);
            var qrSize = SymbolImageWriter.GetImageSize(qr, four);
            var microSize = SymbolImageWriter.GetImageSize(micro, four);
            var rmqrSize = SymbolImageWriter.GetImageSize(rmqr, four);

            width = qrSize.Width + microSize.Width + rmqrSize.Width + 80;
            height = Math.Max(qrSize.Height, Math.Max(microSize.Height, rmqrSize.Height)) + 40;
            var sheet = new byte[width * height];
            sheet.AsSpan().Fill(255);
            var left = 20;
            SymbolImageWriter.TryWritePixels(qr, sheet.AsSpan(20 * width + left), width, PixelLayout.Gray8, false, out _, out _, four);
            left += qrSize.Width + 20;
            SymbolImageWriter.TryWritePixels(micro, sheet.AsSpan(20 * width + left), width, PixelLayout.Gray8, false, out _, out _, four);
            left += microSize.Width + 20;
            SymbolImageWriter.TryWritePixels(rmqr, sheet.AsSpan(20 * width + left), width, PixelLayout.Gray8, false, out _, out _, four);
            return sheet;
        }
    }
}
