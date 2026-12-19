using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FeatherQR;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace FeatherQRSample
{
    /// <summary>
    /// Reads the symbols on the screen, every <c>interval</c> seconds while auto read is on and whenever <see cref="ReadNow"/> is called.
    /// The main thread only copies the frame's pixels. A worker thread converts them to luminance and decodes, so the frame rate holds.
    /// Started with <c>-featherqr-check &lt;directory&gt;</c>, the player checks that every symbol in the scene and every listed texture reads back,
    /// checks the helpers with <see cref="HelperCheck"/>, times the library, writes a report and screenshots to the directory, and quits with exit code 0 when all passed.
    /// Adding <c>-featherqr-camera &lt;seconds&gt;</c> also reads the camera with the camera reader and with each camera helper of <see cref="FeatherQRUnity"/>, and fails when one of them reads nothing within the seconds.
    /// On the camera's frames it also checks that <c>GetLuminance</c> gives the rows top first, in the right channel order, into a reused frame.
    /// It checks that <c>ReadSymbolsAsync&lt;T&gt;</c> gives the rows top first, decodes on a worker thread with the caller's token, takes a null answer as nothing, throws a decoder's exception on the main thread, and lets a cancel win over a found symbol.
    /// </summary>
    public sealed class ScreenReader : MonoBehaviour
    {
        [SerializeField] private float interval = 1f;
        [SerializeField] private bool autoRead = true;
        [Tooltip("Textures to read once at start, such as imported images. Each needs Read/Write in its import settings.")]
        [SerializeField] private Texture2D[] textures = Array.Empty<Texture2D>();
        [Tooltip("For the check: a camera reader that stays off until -featherqr-camera turns it on.")]
        [SerializeField] private CameraReader cameraReader;
        [Tooltip("Frames the symbols found. Its canvas is turned off while the screen is captured.")]
        [SerializeField] private SymbolOverlay overlay;

        private Texture2D _screen;
        private byte[] _pixels;
        private byte[] _luminance;
        private Task<SymbolDecodeResult[]> _decoding;
        private bool _checking;
        private float _nextRead;

        /// <summary>Whether the screen is read every <see cref="Interval"/> seconds.</summary>
        public bool AutoRead
        {
            get => autoRead;
            set => autoRead = value;
        }

        /// <summary>Whether the frames around found symbols show. The reads go on either way.</summary>
        public bool ShowFrames
        {
            get => overlay != null && overlay.Visible;
            set
            {
                if (overlay != null)
                    overlay.Visible = value;
            }
        }

        public float Interval => interval;

        /// <summary>Whether a read is between its capture and its result.</summary>
        public bool IsReading { get; private set; }

        public int ReadCount { get; private set; }

        /// <summary>The symbols the last read found.</summary>
        public IReadOnlyList<SymbolDecodeResult> Symbols { get; private set; } = Array.Empty<SymbolDecodeResult>();
        internal event Action<int> Captured;

        /// <summary>The worker's time for the last read: luminance and decoding.</summary>
        public double DecodeMilliseconds { get; private set; }

        /// <summary>Why the last read found nothing to list, or an empty string.</summary>
        public string Error { get; private set; } = "";

        /// <summary>The symbols of each texture read at start, as "name: Symbology: text" lines.</summary>
        public string TextureStatus { get; private set; } = "";

        /// <summary>What the check is doing, or null outside the check.</summary>
        public string Progress { get; private set; }

        internal static string Backend
        {
            get
            {
#if ENABLE_IL2CPP
                return "IL2CPP";
#elif ENABLE_CORECLR
                return "CoreCLR";
#else
                return "Mono";
#endif
            }
        }

        /// <summary>FeatherQR's version without the commit, and the target framework of the build Unity loaded.</summary>
        internal static string Library
        {
            get
            {
                var assembly = typeof(QRCodeGenerator).Assembly;
                var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
                var plus = version.IndexOf('+');
                var framework = assembly.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName ?? "";
                return $"{(plus >= 0 ? version.Substring(0, plus) : version)} ({framework.Replace(".NETStandard,Version=v", "netstandard").Replace(".NETCoreApp,Version=v", "net")})";
            }
        }

        private void Start()
        {
            TextureStatus = string.Join("\n", textures.Select(t => $"{t.name}: {string.Join(", ", ReadTexture(t))}"));
            var reportDirectory = GetArgument("-featherqr-check");
            if (reportDirectory != null)
            {
                _checking = true;
                StartCoroutine(Check(reportDirectory));
            }
        }

        private void Update()
        {
            if (!_checking && autoRead && !IsReading && Time.unscaledTime >= _nextRead)
                ReadNow();
        }

        private void OnDestroy()
        {
            if (_screen != null)
                Destroy(_screen);
        }

        private void OnDisable()
        {
            // Deactivating the GameObject stops the coroutine even if its decoder is still running.
            if (gameObject.activeInHierarchy || !IsReading)
                return;
            if (overlay != null)
                overlay.Hidden = false;
            IsReading = false;
        }

        /// <summary>Starts a read now, unless one is under way.</summary>
        public void ReadNow()
        {
            if (isActiveAndEnabled && !IsReading && !_checking && _decoding?.IsCompleted != false)
                StartCoroutine(Read());
        }

        private static string[] ReadTexture(Texture2D texture)
        {
            try
            {
                return texture.DecodeSymbols().Select(s => $"{s.Symbology}: {s.Text}").ToArray();
            }
            catch (Exception e)
            {
                return new[] { $"{e.GetType().Name}: {e.Message}" };
            }
        }

        private IEnumerator Read()
        {
            IsReading = true;

            // The overlay's canvas is off for the frame captured, and back on for the next.
            if (overlay != null)
                overlay.Hidden = true;
            yield return new WaitForEndOfFrame();
            var width = Screen.width;
            var height = Screen.height;
            if (_screen == null || _screen.width != width || _screen.height != height)
            {
                if (_screen != null)
                    Destroy(_screen);
                _screen = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
                _pixels = new byte[width * height * 4];
                _luminance = new byte[width * height];
            }
            // ReadPixels fills the texture's CPU copy, which is all a read needs: no Apply, so nothing goes back to the GPU.
            _screen.ReadPixels(new Rect(0, 0, width, height), 0, 0, recalculateMipMaps: false);
            _screen.GetPixelData<byte>(0).CopyTo(_pixels);
            if (overlay != null)
                overlay.Hidden = false;
            Captured?.Invoke(height);

            // The worker owns the buffers until it finishes, and no read starts before then.
            var pixels = _pixels;
            var luminance = _luminance;
            var milliseconds = 0.0;
            _decoding = Task.Run(() =>
            {
                var stopwatch = Stopwatch.StartNew();
                FeatherQRUnity.ToLuminance(pixels, width, height, PixelLayout.Rgba8888, luminance);
                var found = SymbolDecoder.DecodeImageSymbols(luminance, width, height);
                milliseconds = stopwatch.Elapsed.TotalMilliseconds;
                return found;
            });
            while (!_decoding.IsCompleted)
                yield return null;

            ReadCount++;
            DecodeMilliseconds = milliseconds;
            if (_decoding.IsFaulted)
            {
                var error = _decoding.Exception.InnerException;
                Symbols = Array.Empty<SymbolDecodeResult>();
                Error = $"Decoding threw {error.GetType().Name}";
                Debug.LogException(error);
            }
            else
            {
                Symbols = _decoding.Result;
                Error = "";
            }
            if (overlay != null)
                overlay.Show(Symbols, height);
            _nextRead = Time.unscaledTime + interval;
            IsReading = false;
        }

        private IEnumerator Check(string reportDirectory)
        {
            var report = new StringBuilder();
            void Log(string line)
            {
                report.AppendLine(line);
                Debug.Log(line);
            }

            // Anything that throws while the check runs fails it, even where the sample catches the exception.
            var exceptions = new List<string>();
            void Collect(string message, string stackTrace, LogType type)
            {
                if (type == LogType.Exception)
                {
                    lock (exceptions)
                        exceptions.Add(message);
                }
            }
            bool Save(Action write)
            {
                try
                {
                    write();
                    return true;
                }
                catch (Exception error)
                {
                    Application.logMessageReceivedThreaded -= Collect;
                    Debug.LogError($"Could not write the check report in '{reportDirectory}': {error.Message}");
                    Progress = "Check failed";
                    Application.Quit(1);
                    return false;
                }
            }

            if (!Save(() => Directory.CreateDirectory(reportDirectory)))
                yield break;
            Application.logMessageReceivedThreaded += Collect;

            Progress = "Checking";
            Log($"Unity {Application.unityVersion}, {Backend}, {RuntimeInformation.FrameworkDescription}, {RuntimeInformation.ProcessArchitecture}");
            Log($"CPU {SystemInfo.processorType}, GPU {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}), screen {Screen.width}x{Screen.height}");
            Log($"Render pipeline: {(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null ? UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.GetType().Name : "Built-in")}");
            Log($"FeatherQR {Library}");
#if UNITY_7000_0_OR_NEWER
            // The net10.0 build of FeatherQR takes its vector paths only where the runtime accelerates them.
            Log($"Vector128 accelerated: {System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated}, Vector256: {System.Runtime.Intrinsics.Vector256.IsHardwareAccelerated}, AVX2: {System.Runtime.Intrinsics.X86.Avx2.IsSupported}");
#endif

            // The symbols hold still, so every run reads the same picture.
            foreach (var sway in FindObjectsByType<Sway>())
                sway.enabled = false;

            // The scene fades in after the splash screen, so wait for both.
            while (!UnityEngine.Rendering.SplashScreen.isFinished)
                yield return null;
            yield return new WaitForSeconds(1f);

            Progress = "Reading the screen";
            yield return Read();
            if (!Save(() => File.WriteAllBytes(Path.Combine(reportDirectory, "screen.png"), _screen.EncodeToPNG())))
                yield break;

            var expected = new List<string>();
            expected.AddRange(FindObjectsByType<QRCodeView>().Select(v => $"{ToSymbology(v.Symbology)}: {v.Text}"));
            expected.AddRange(FindObjectsByType<QRCodeBlocks>().Select(b => $"{Symbology.StandardQR}: {b.Text}"));
            var failures = 0;
            var found = Symbols.Select(s => $"{s.Symbology}: {s.Text}").ToList();
            if (_decoding.IsFaulted)
            {
                var error = _decoding.Exception.InnerException;
                Log($"Reading the screen threw {error.GetType().Name} in {error.TargetSite?.DeclaringType?.Name}.{error.TargetSite?.Name}");
                failures++;
            }
            foreach (var symbol in expected.OrderBy(s => s))
            {
                var read = found.Contains(symbol);
                failures += read ? 0 : 1;
                Log($"{(read ? "READ    " : "NOT READ")} {symbol}");
            }
            Log($"Screen read in {DecodeMilliseconds:F1} ms on a worker thread");

            // The screen as a person sees it, frames included.
            yield return new WaitForSeconds(0.3f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            var saved = Save(() => File.WriteAllBytes(Path.Combine(reportDirectory, "screen-framed.png"), shot.EncodeToPNG()));
            Destroy(shot);
            if (!saved)
                yield break;

            // Each texture holds one symbol whose text is the texture's name.
            foreach (var texture in textures)
            {
                var read = ReadTexture(texture);
                var ok = read.Any(s => s.EndsWith(": " + texture.name, StringComparison.Ordinal));
                failures += ok ? 0 : 1;
                Log($"{(ok ? "READ    " : "NOT READ")} texture {texture.name} ({texture.format}, {texture.width}x{texture.height}): {string.Join(", ", read)}");
            }

            Progress = "Checking the helpers";
            failures += HelperCheck.Run(Log);
            var cameraRead = HelperCheck.CheckCameraReadCancel(Log).GetAwaiter();
            while (!cameraRead.IsCompleted)
                yield return null;
            failures += cameraRead.GetResult();

            // New text from the gallery's text field: generate, then read the screen again.
            var gallery = FindAnyObjectByType<Gallery>();
            if (gallery != null)
            {
                Progress = "Generating from the text field";
                const string typed = "Typed into the gallery, 日本語も";
                yield return gallery.TypeAndGenerate(typed);
                yield return Read();
                var ok = Symbols.Any(s => s.Symbology == Symbology.StandardQR && s.Text == typed);
                failures += ok ? 0 : 1;
                Log($"{(ok ? "READ    " : "NOT READ")} {Symbology.StandardQR}: {typed} (generated from the text field, read #{ReadCount})");
            }

            // The camera turns on only when asked, and after the screenshots, so no camera picture is saved.
            // Each read goes on until a symbol shows up in front of the camera, or for the given number of seconds, and a read that finds nothing fails.
            // A camera that sends no picture in the first 10 seconds is taken as blocked.
            // Hold the code upright, because one read checks that the code's top comes out on top.
            if (cameraReader != null && int.TryParse(GetArgument("-featherqr-camera"), out var cameraSeconds))
            {
                Progress = "Reading the camera";
                cameraReader.gameObject.SetActive(true);
                var stopwatch = Stopwatch.StartNew();
                while ((cameraReader.State == CameraReader.ScanState.Starting || cameraReader.State == CameraReader.ScanState.Scanning)
                    && (cameraReader.HasPicture || stopwatch.Elapsed.TotalSeconds < 10) && stopwatch.Elapsed.TotalSeconds < cameraSeconds)
                    yield return null;
                Log($"Camera: {cameraReader.State} after {stopwatch.Elapsed.TotalSeconds:F1} s. {cameraReader.Status}");
                foreach (var symbol in cameraReader.Symbols)
                    Log($"Camera found {symbol.Symbology} {symbol.Version}, {symbol.Width:F0} px wide, {symbol.PixelsPerModule:F1} px per module: {symbol.Text}");
                var readerFound = cameraReader.State != CameraReader.ScanState.Failed && cameraReader.Symbols.Length > 0;
                failures += readerFound ? 0 : 1;
                cameraReader.gameObject.SetActive(false);

                // The camera reader passes a decoder of its own, so the helpers' own camera reads run here too.
                // Without a read above, each of them would wait out the seconds for nothing.
                if (readerFound)
                {
                    yield return ReadCamera<string>("ReadQRCodeAsync", (camera, token) => camera.ReadQRCodeAsync(token), text => text);
                    yield return ReadCamera<SymbolDecodeResult[]>("ReadSymbolsAsync", (camera, token) => camera.ReadSymbolsAsync(token), found => string.Join(", ", found.Select(s => s.Text)));
                    yield return ReadCamera<string>("ReadSymbolsAsync with a decoder", ReadWithDecoder, text => text);
                    yield return ReadCamera<string>("GetLuminance", ReadWithGetLuminance, text => text);
                }
                else
                {
                    Log("The camera reader read nothing, so the camera helpers did not run.");
                }
            }

            IEnumerator ReadCamera<T>(string name, Func<WebCamTexture, CancellationToken, Awaitable<T>> read, Func<T, string> describe)
            {
                Progress = $"Reading the camera with {name}";
                var camera = new WebCamTexture();
                using var stop = new CancellationTokenSource();
                var stopwatch = Stopwatch.StartNew();
                camera.Play();
                var reading = read(camera, stop.Token).GetAwaiter();
                while (!reading.IsCompleted)
                {
                    if (stopwatch.Elapsed.TotalSeconds >= cameraSeconds)
                        stop.Cancel();
                    yield return null;
                }
                // The camera's default size may differ from the camera reader's, and a small one can be why a read finds nothing.
                var size = $"{camera.width}x{camera.height}";
                camera.Stop();
                Destroy(camera);
                string text;
                try
                {
                    text = describe(reading.GetResult());
                }
                catch (OperationCanceledException)
                {
                    text = null;
                }
                catch (Exception e)
                {
                    // An exception would end the check before it writes the report.
                    text = null;
                    Log($"{name} threw {e.GetType().Name}: {e.Message}");
                }
                failures += string.IsNullOrEmpty(text) ? 1 : 0;
                Log(string.IsNullOrEmpty(text) ? $"NOT READ by {name} in {cameraSeconds} s at {size}" : $"Camera found by {name} at {size}: {text}");
            }

            // On a worker thread, so the window keeps drawing and shows the progress.
            Log("");
            Log("Benchmark (median time a call)");
            var cases = 0;
            var benchmark = Task.Run(() => FeatherQRBenchmark.Run(line =>
            {
                Log(line);
                Interlocked.Increment(ref cases);
            }));
            while (!benchmark.IsCompleted)
            {
                Progress = $"Timing the library: {Volatile.Read(ref cases)} cases done";
                yield return null;
            }
            if (benchmark.IsFaulted)
            {
                Log($"The benchmark threw {benchmark.Exception.InnerException}");
                failures++;
            }
            else
            {
                failures += benchmark.Result.Count(r => !r.Verified);
            }

            Application.logMessageReceivedThreaded -= Collect;
            Log("");
            lock (exceptions)
            {
                foreach (var message in exceptions)
                    Log($"EXCEPTION {message}");
                failures += exceptions.Count;
            }
            Log(failures == 0 ? "PASS" : $"FAIL ({failures})");
            Progress = failures == 0 ? "Check passed" : $"Check failed ({failures})";
            if (Save(() => File.WriteAllText(Path.Combine(reportDirectory, "report.txt"), report.ToString())))
                Application.Quit(failures == 0 ? 0 : 1);
        }

        internal static Symbology ToSymbology(QRCodeView.SymbolType type)
        {
            switch (type)
            {
                case QRCodeView.SymbolType.MicroQR: return Symbology.MicroQR;
                case QRCodeView.SymbolType.RmQR: return Symbology.RmQR;
                default: return Symbology.StandardQR;
            }
        }

        private static string GetArgument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }

        // GetLuminance runs on the main thread, so this read decodes there too, one camera frame at a time.
        private static async Awaitable<string> ReadWithGetLuminance(WebCamTexture camera, CancellationToken token)
        {
            Color32[] frame = null;
            byte[] luminance = null;
            byte[] topRowFirst = null;
            byte[] expected = null;
            while (true)
            {
                await Awaitable.NextFrameAsync(token);
                if (!camera.didUpdateThisFrame || camera.width <= 16)
                    continue;
                var width = camera.width;
                var height = camera.height;
                if (luminance == null || luminance.Length != width * height)
                {
                    luminance = new byte[width * height];
                    topRowFirst = new byte[width * height * 4];
                    expected = new byte[width * height];
                }
                var before = frame;
                camera.GetLuminance(ref frame, luminance);
                var sameSize = before != null && before.Length == frame.Length;
                if (sameSize && !ReferenceEquals(before, frame))
                    throw new InvalidOperationException("GetLuminance made a new frame at the same size.");

                // A black and white code still reads mirrored top to bottom or with red and blue swapped, so only this comparison sees either mistake.
                // A camera picture has colors and differs from its mirror image, so either mistake changes the luminance.
                if (!MatchesTopRowFirst(frame, width, height, topRowFirst, expected, luminance))
                    throw new InvalidOperationException("GetLuminance differs from the camera picture turned top row first.");

                // The reuse check above needs a second frame of the same size, so a read ends only after one.
                if (sameSize && QRCodeDecoder.TryDecodeImage(luminance, width, height, out string text, out _))
                    return text;
            }
        }

        // Out of the async method, because C# 9 has no span locals there.
        private static bool MatchesTopRowFirst(Color32[] frame, int width, int height, byte[] topRowFirst, byte[] expected, byte[] luminance)
        {
            var pixels = MemoryMarshal.AsBytes(frame.AsSpan());
            for (var y = 0; y < height; y++)
                pixels.Slice(y * width * 4, width * 4).CopyTo(topRowFirst.AsSpan((height - 1 - y) * width * 4));
            LuminanceConverter.Convert(topRowFirst, width, height, width * 4, PixelLayout.Rgba8888, premultipliedAlpha: false, expected);
            return expected.AsSpan().SequenceEqual(luminance);
        }

        // Checks what ReadSymbolsAsync<T> promises its decoder on camera frames, then reads twice more to check a decoder's exception and a cancel that wins over a found symbol.
        private static async Awaitable<string> ReadWithDecoder(WebCamTexture camera, CancellationToken token)
        {
            var mainThread = Thread.CurrentThread.ManagedThreadId;
            var calls = 0;
            var found = await camera.ReadSymbolsAsync((luminance, width, height, decodeToken) =>
            {
                if (Thread.CurrentThread.ManagedThreadId == mainThread)
                    throw new InvalidOperationException("A frame was decoded on the main thread.");
                if (decodeToken != token)
                    throw new InvalidOperationException("The decoder got another token than the read.");
                // A null answer means nothing found, so the read must go on to the next frame.
                return calls++ == 0 ? null : SymbolDecoder.DecodeImageSymbols(luminance, width, height, cancellationToken: decodeToken);
            }, token);

            // The decoders read a mirrored code too, so only the corners show a missed row flip.
            // Held upright in front of the camera, the code's top lies above its bottom unless the camera stores its picture mirrored.
            // A code turned half round hides a missed row flip, so the message points at the helper first.
            var corners = found[0].Corners;
            if ((corners.TopLeft.Y > corners.BottomLeft.Y) != camera.videoVerticallyMirrored)
                throw new InvalidOperationException($"The code's top left corner is at y {corners.TopLeft.Y:F0} and its bottom left at y {corners.BottomLeft.Y:F0}. Check that ReadSymbolsAsync<T> turns the camera rows top row first, then that the code is upright.");

            // A decoder's exception must reach the read on the main thread.
            var thrown = new InvalidOperationException("Thrown by the decoder.");
            try
            {
                await camera.ReadSymbolsAsync<SymbolDecodeResult>((luminance, width, height, decodeToken) => throw thrown, token);
            }
            catch (InvalidOperationException e) when (e == thrown)
            {
                if (Thread.CurrentThread.ManagedThreadId != mainThread)
                    throw new InvalidOperationException("The decoder's exception reached the read on a worker thread.");
            }

            using var cancel = CancellationTokenSource.CreateLinkedTokenSource(token);
            var cancelledOnFind = false;
            try
            {
                await camera.ReadSymbolsAsync((luminance, width, height, decodeToken) =>
                {
                    var symbols = SymbolDecoder.DecodeImageSymbols(luminance, width, height, cancellationToken: decodeToken);
                    if (symbols.Length > 0)
                    {
                        cancelledOnFind = true;
                        cancel.Cancel();
                    }
                    return symbols;
                }, cancel.Token);
                throw new InvalidOperationException("The read returned a symbol after its token was cancelled.");
            }
            catch (OperationCanceledException) when (cancelledOnFind)
            {
            }
            return string.Join(", ", found.Select(s => s.Text));
        }
    }
}
