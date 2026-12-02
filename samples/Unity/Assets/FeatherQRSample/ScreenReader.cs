using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using FeatherQR;
using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// Reads the symbols on the screen once a second, decoding on a worker thread, and lists them in the corner.
    /// Started with <c>-featherqr-check &lt;directory&gt;</c>, the player checks that every symbol in the scene and every listed texture reads back,
    /// times the library, writes a report and a screenshot to the directory, and quits with exit code 0 when all passed.
    /// Adding <c>-featherqr-camera &lt;seconds&gt;</c> also turns the camera on and reads it until a symbol shows up or the seconds pass.
    /// </summary>
    public sealed class ScreenReader : MonoBehaviour
    {
        [SerializeField] private float interval = 1f;
        [Tooltip("Textures to read once at start, such as imported images. Each needs Read/Write in its import settings.")]
        [SerializeField] private Texture2D[] textures = Array.Empty<Texture2D>();
        [Tooltip("For the check: a camera reader that stays off until -featherqr-camera turns it on.")]
        [SerializeField] private CameraReader cameraReader;

        private Texture2D _screen;
        private Task<SymbolDecodeResult[]> _decoding;
        private string _status = "Reading the screen...";
        private string _textureStatus = "";

        private IEnumerator Start()
        {
            _textureStatus = string.Join("\n", textures.Select(t => $"{t.name}: {string.Join(", ", ReadTexture(t))}"));
            var reportDirectory = GetArgument("-featherqr-check");
            if (reportDirectory != null)
            {
                yield return Check(reportDirectory);
                yield break;
            }

            while (true)
            {
                yield return new WaitForSeconds(interval);
                yield return Read();
            }
        }

        private void OnDestroy()
        {
            if (_screen != null)
                Destroy(_screen);
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(Screen.width - 420, 10, 410, 200), $"{_status}\n{_textureStatus}");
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

        /// <summary>Captures the frame, then decodes it on a worker thread so the frame rate holds.</summary>
        private IEnumerator Read()
        {
            yield return new WaitForEndOfFrame();
            if (_screen == null || _screen.width != Screen.width || _screen.height != Screen.height)
            {
                if (_screen != null)
                    Destroy(_screen);
                _screen = new Texture2D(Screen.width, Screen.height, TextureFormat.RGBA32, mipChain: false);
            }
            _screen.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0, recalculateMipMaps: false);
            _screen.Apply(updateMipmaps: false);

            var luminance = _screen.GetLuminance();
            var width = _screen.width;
            var height = _screen.height;
            _decoding = Task.Run(() => SymbolDecoder.DecodeImageSymbols(luminance, width, height));
            while (!_decoding.IsCompleted)
                yield return null;

            if (_decoding.IsFaulted)
            {
                var error = _decoding.Exception.InnerException;
                _status = $"Decoding threw {error.GetType().Name}";
                Debug.LogException(error);
                yield break;
            }
            var found = _decoding.Result;
            _status = found.Length == 0
                ? "No symbol on the screen"
                : string.Join("\n", found.Select(s => $"{s.Symbology}: {s.Text}"));
        }

        private IEnumerator Check(string reportDirectory)
        {
            Directory.CreateDirectory(reportDirectory);
            var report = new StringBuilder();
            void Log(string line)
            {
                report.AppendLine(line);
                Debug.Log(line);
            }

            Log($"Unity {Application.unityVersion}, {Backend}, {RuntimeInformation.FrameworkDescription}, {RuntimeInformation.ProcessArchitecture}");
            Log($"CPU {SystemInfo.processorType}, GPU {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}), screen {Screen.width}x{Screen.height}");
            Log($"Render pipeline: {(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null ? UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.GetType().Name : "Built-in")}");
            var library = typeof(QRCodeGenerator).Assembly;
            Log($"FeatherQR {library.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}, {library.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName}");
#if UNITY_7000_0_OR_NEWER
            // The net10.0 build of FeatherQR takes its vector paths only where the runtime accelerates them.
            Log($"Vector128 accelerated: {System.Runtime.Intrinsics.Vector128.IsHardwareAccelerated}, Vector256: {System.Runtime.Intrinsics.Vector256.IsHardwareAccelerated}, AVX2: {System.Runtime.Intrinsics.X86.Avx2.IsSupported}");
#endif

            // The scene fades in after the splash screen, so wait for both.
            while (!UnityEngine.Rendering.SplashScreen.isFinished)
                yield return null;
            yield return new WaitForSeconds(1f);

            yield return Read();
            File.WriteAllBytes(Path.Combine(reportDirectory, "screen.png"), _screen.EncodeToPNG());

            var expected = new List<string>();
            expected.AddRange(FindObjectsByType<QRCodeView>().Select(v => $"{ToSymbology(v.Symbology)}: {v.Text}"));
            expected.AddRange(FindObjectsByType<QRCodeBlocks>().Select(b => $"{Symbology.StandardQR}: {b.Text}"));
            var failures = 0;
            var found = new List<string>();
            if (_decoding.IsFaulted)
            {
                var error = _decoding.Exception.InnerException;
                Log($"Reading the screen threw {error.GetType().Name} in {error.TargetSite?.DeclaringType?.Name}.{error.TargetSite?.Name}");
                failures++;
            }
            else
            {
                found.AddRange(_decoding.Result.Select(s => $"{s.Symbology}: {s.Text}"));
            }
            foreach (var symbol in expected.OrderBy(s => s))
            {
                var read = found.Contains(symbol);
                failures += read ? 0 : 1;
                Log($"{(read ? "READ    " : "NOT READ")} {symbol}");
            }

            // Each texture holds one symbol whose text is the texture's name.
            foreach (var texture in textures)
            {
                var read = ReadTexture(texture);
                var ok = read.Any(s => s.EndsWith(": " + texture.name, StringComparison.Ordinal));
                failures += ok ? 0 : 1;
                Log($"{(ok ? "READ    " : "NOT READ")} texture {texture.name} ({texture.format}, {texture.width}x{texture.height}): {string.Join(", ", read)}");
            }

            // The camera turns on only when asked, and after the screenshot, so no camera picture is saved.
            // It reads until a symbol shows up in front of it, or for the given number of seconds.
            // A camera that sends no picture in the first 10 seconds is taken as blocked.
            if (cameraReader != null && int.TryParse(GetArgument("-featherqr-camera"), out var cameraSeconds))
            {
                cameraReader.gameObject.SetActive(true);
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                while ((cameraReader.FramesRead < 5 || cameraReader.LastFound.Length == 0) && !cameraReader.Unavailable && !cameraReader.Faulted
                    && (cameraReader.HasPicture || stopwatch.Elapsed.TotalSeconds < 10) && stopwatch.Elapsed.TotalSeconds < cameraSeconds)
                    yield return null;
                Log($"Camera: {cameraReader.FramesRead} frames read in {stopwatch.Elapsed.TotalSeconds:F0} s; last frame {cameraReader.LastRead}");
                Log($"Camera found: {(cameraReader.LastFound.Length > 0 ? cameraReader.LastFound.Replace('\n', ' ') : cameraReader.Status)}");
                failures += cameraReader.Faulted ? 1 : 0;
                cameraReader.gameObject.SetActive(false);
            }

            Log("");
            Log("Benchmark (median time a call)");
            var results = FeatherQRBenchmark.Run(Log);
            failures += results.Count(r => !r.Verified);

            Log("");
            Log(failures == 0 ? "PASS" : $"FAIL ({failures})");
            File.WriteAllText(Path.Combine(reportDirectory, "report.txt"), report.ToString());
            Application.Quit(failures == 0 ? 0 : 1);
        }

        private static string Backend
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

        private static Symbology ToSymbology(QRCodeView.SymbolType type)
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
    }
}
