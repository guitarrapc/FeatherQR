using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using FeatherQR;
using UnityEngine;
using UnityEngine.UI;

namespace FeatherQRSample
{
    /// <summary>
    /// A scan mode: while this GameObject is on, it shows a camera on its RawImage and reads frame after frame until it reads a symbol.
    /// Then it stops the camera and keeps the symbol until <see cref="Scan"/> starts again. Turning the GameObject off ends the scan and frees the camera.
    /// With <see cref="Collect"/> on, it keeps reading, adds each symbol it has not read yet, and stops at <see cref="Finish"/>.
    /// </summary>
    [RequireComponent(typeof(RawImage))]
    public sealed class CameraReader : MonoBehaviour
    {
        public enum ScanState
        {
            Starting,
            Scanning,
            Found,
            Stopped,
            Unavailable,
            Failed,
        }

        /// <summary>Which symbols a scan looks for.</summary>
        public enum ScanTarget
        {
            /// <summary>QR Code, Micro QR and rMQR, with <see cref="SymbolDecoder"/>.</summary>
            All,
            /// <summary>QR Code only.</summary>
            StandardQR,
            MicroQR,
            RmQR,
        }

        [Tooltip("Part of the camera's name. Empty takes the first camera.")]
        [SerializeField] private string deviceName = "";
        [SerializeField] private int requestedWidth = 1280;
        [SerializeField] private int requestedHeight = 720;
        [Tooltip("Which symbols a scan looks for.")]
        [SerializeField] private ScanTarget target = ScanTarget.StandardQR;
        [Tooltip("Keep reading after the first symbol, and add each symbol not read yet.")]
        [SerializeField] private bool collect;

        private CancellationTokenSource _scan;
        private bool _finishing;
        private WebCamTexture _camera;
        private float _startedAt;
        private bool _toldNoPicture;

        public ScanState State { get; private set; }
        internal RectTransform PreviewBounds { private get; set; }

        /// <summary>A line about the scan: what it waits for, or why it stopped.</summary>
        public string Status { get; private set; } = "";

        /// <summary>The symbols the scan read, in the order it read them. Their pictures last until the next scan.</summary>
        public ScannedSymbol[] Symbols { get; private set; } = Array.Empty<ScannedSymbol>();

        /// <summary>Which symbols the next scan looks for. Setting it does not change a scan under way.</summary>
        public ScanTarget Target
        {
            get => target;
            set => target = value;
        }

        /// <summary>Whether the next scan keeps reading after the first symbol. Setting it does not change a scan under way.</summary>
        public bool Collect
        {
            get => collect;
            set => collect = value;
        }

        /// <summary>Whether the scan under way collects.</summary>
        public bool Collecting { get; private set; }

        /// <summary>Seconds from the camera's start to the last read.</summary>
        public float Seconds { get; private set; }

        /// <summary>Whether the camera has sent a picture in this scan.</summary>
        public bool HasPicture { get; private set; }

        /// <summary>Goes up on every change of <see cref="State"/>, <see cref="Status"/> or <see cref="Symbols"/>, so a view redraws only then.</summary>
        public int Version { get; private set; }

        private void OnEnable() => Scan();

        private void OnDisable() => CancelScan();

        private void OnDestroy() => Release(Symbols);

        /// <summary>Starts a new scan, ending one under way.</summary>
        public void Scan()
        {
            CancelScan();
            ScanAsync();
        }

        private void CancelScan()
        {
            // A decoder can still be running when another scan opens the same device.
            if (_camera != null && _camera.isPlaying)
                _camera.Stop();
            _scan?.Cancel();
        }

        /// <summary>Ends a collecting scan and keeps what it read.</summary>
        public void Finish()
        {
            if (!Collecting || _scan == null)
                return;
            _finishing = true;
            _scan.Cancel();
        }

        private async void ScanAsync()
        {
            using var scan = new CancellationTokenSource();
            _scan = scan;
            _finishing = false;
            var token = scan.Token;
            var scanTarget = Target;
            var image = GetComponent<RawImage>();
            WebCamTexture camera = null;
            Release(Symbols);
            Symbols = Array.Empty<ScannedSymbol>();
            Collecting = collect;
            HasPicture = false;
            _toldNoPicture = false;
            Set(ScanState.Starting, "Starting the camera...");
            try
            {
                // Phones ask the user first. Desktop players are allowed already.
                await Awaitable.FromAsyncOperation(Application.RequestUserAuthorization(UserAuthorization.WebCam), token);
                if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
                {
                    Set(ScanState.Unavailable, "No permission to use the camera.");
                    return;
                }
                var devices = WebCamTexture.devices;
                var device = devices.FirstOrDefault(d => d.name.IndexOf(deviceName, StringComparison.OrdinalIgnoreCase) >= 0);
                if (devices.Length == 0 || device.name == null)
                {
                    Set(ScanState.Unavailable, devices.Length == 0 ? "No camera." : $"No camera named {deviceName}.");
                    return;
                }

                camera = new WebCamTexture(device.name, requestedWidth, requestedHeight);
                _camera = camera;
                image.texture = camera;
                camera.Play();
                _startedAt = Time.unscaledTime;
                Set(ScanState.Scanning, $"Looking for {NameOf(scanTarget)} in front of {device.name}...");

                if (!Collecting)
                {
                    Symbols = Picture(await ReadAsync(camera, scanTarget, null, token));
                    Seconds = Time.unscaledTime - _startedAt;
                    Set(ScanState.Found, $"Read in {Seconds:F1} s. The camera is off.");
                    return;
                }

                // Only the worker touches the set, and never while the main thread reads the list.
                var seen = new HashSet<(Symbology, string)>();
                var read = new List<ScannedSymbol>();
                while (true)
                {
                    read.AddRange(Picture(await ReadAsync(camera, scanTarget, seen, token)));
                    Symbols = read.ToArray();
                    Seconds = Time.unscaledTime - _startedAt;
                    Set(ScanState.Scanning, $"{Count(read.Count)} so far. Hold up the next one, or press Finish.");
                }
            }
            catch (OperationCanceledException)
            {
                // Only the current scan publishes its finished state.
            }
            catch (Exception e)
            {
                if (_scan == scan && !token.IsCancellationRequested)
                {
                    Debug.LogException(e);
                    Set(ScanState.Failed, $"Reading threw {e.GetType().Name}. See the Console.");
                }
            }
            finally
            {
                var finished = _scan == scan && _finishing;
                if (_scan == scan)
                {
                    _scan = null;
                    Collecting = false;
                }
                if (camera != null)
                {
                    if (camera.isPlaying)
                        camera.Stop();
                    if (_camera == camera)
                    {
                        _camera = null;
                        image.texture = null;
                    }
                    Destroy(camera);
                }
                if (finished)
                {
                    if (Symbols.Length > 0)
                        Set(ScanState.Found, $"{Count(Symbols.Length)} in {Seconds:F1} s. The camera is off.");
                    else
                        Set(ScanState.Stopped, "Finished before a read. The camera is off.");
                }
            }
        }

        private static string Count(int count) => count == 1 ? "1 symbol" : $"{count} symbols";

        // The decoder runs on a worker thread. Each decoder for one symbology has a result type of its own.
        // With a seen set, the read goes on until a frame holds a symbol that is not in the set yet.
        private static Awaitable<ScannedSymbol[]> ReadAsync(WebCamTexture camera, ScanTarget target, HashSet<(Symbology, string)> seen, CancellationToken token)
            => camera.ReadSymbolsAsync((luminance, width, height, t) =>
            {
                var found = seen == null
                    ? DecodeFirst(target, luminance, width, height, t)
                    : DecodeEvery(target, luminance, width, height, t).Where(s => seen.Add((s.Symbology, s.Text))).ToArray();
                // The helper reuses its frame buffer, so each symbol copies its part now.
                foreach (var symbol in found)
                    symbol.CopyCrop(luminance, width, height);
                return found;
            }, token);

        // A camera tries again on the next frame, so the scans trade a few symbols for speed. Only QRCodeDecoder reads faster at it.
        private static readonly ImageDecodeOptions Fast = new ImageDecodeOptions { Effort = ImageDecodeEffort.Fast };

        // A scan for one symbol gives the decoder room for one result, so the search stops at the first read.
        private static ScannedSymbol[] DecodeFirst(ScanTarget target, byte[] luminance, int width, int height, CancellationToken token)
            => target switch
            {
                ScanTarget.StandardQR => First<QRCodeDecodeResult>(QRCodeDecoder.DecodeImageSymbols, ScannedSymbol.From, luminance, width, height, token),
                ScanTarget.MicroQR => First<MicroQRCodeDecodeResult>(MicroQRCodeDecoder.DecodeImageSymbols, ScannedSymbol.From, luminance, width, height, token),
                ScanTarget.RmQR => First<RmQRCodeDecodeResult>(RmQRCodeDecoder.DecodeImageSymbols, ScannedSymbol.From, luminance, width, height, token),
                _ => First<SymbolDecodeResult>(SymbolDecoder.DecodeImageSymbols, ScannedSymbol.From, luminance, width, height, token),
            };

        private delegate int DecodeInto<T>(ReadOnlySpan<byte> luminance, int width, int height, Span<T> destination, in ImageDecodeOptions options, CancellationToken token);

        private static ScannedSymbol[] First<T>(DecodeInto<T> decode, Func<T, ScannedSymbol> from, byte[] luminance, int width, int height, CancellationToken token)
        {
            var room = new T[1];
            return decode(luminance, width, height, room, Fast, token) == 0 ? Array.Empty<ScannedSymbol>() : new[] { from(room[0]) };
        }

        // Collecting takes every symbol in the frame, so two symbols held up together are both added.
        private static ScannedSymbol[] DecodeEvery(ScanTarget target, byte[] luminance, int width, int height, CancellationToken token)
            => target switch
            {
                ScanTarget.StandardQR => QRCodeDecoder.DecodeImageSymbols(luminance, width, height, Fast, token).Select(ScannedSymbol.From).ToArray(),
                ScanTarget.MicroQR => MicroQRCodeDecoder.DecodeImageSymbols(luminance, width, height, Fast, token).Select(ScannedSymbol.From).ToArray(),
                ScanTarget.RmQR => RmQRCodeDecoder.DecodeImageSymbols(luminance, width, height, Fast, token).Select(ScannedSymbol.From).ToArray(),
                _ => SymbolDecoder.DecodeImageSymbols(luminance, width, height, Fast, token).Select(ScannedSymbol.From).ToArray(),
            };

        // Textures can only be made on the main thread.
        private static ScannedSymbol[] Picture(ScannedSymbol[] symbols)
        {
            foreach (var symbol in symbols)
                symbol.MakePicture();
            return symbols;
        }

        private static void Release(ScannedSymbol[] symbols)
        {
            foreach (var symbol in symbols)
                symbol.Release();
        }

        public static string NameOf(ScanTarget target)
            => target switch
            {
                ScanTarget.StandardQR => "a QR Code",
                ScanTarget.MicroQR => "a Micro QR",
                ScanTarget.RmQR => "an rMQR",
                _ => "a QR Code, Micro QR or rMQR",
            };

        private void Set(ScanState state, string status)
        {
            State = state;
            Status = status;
            Version++;
        }

        private void Update()
        {
            var image = GetComponent<RawImage>();
            image.enabled = _camera != null;
            if (_camera == null)
                return;
            // A camera reports a 16x16 placeholder until its first frame arrives.
            if (_camera.width > 16)
            {
                ShowUpright(image);
                HasPicture = true;
                return;
            }
            // Unity reports no error when the camera sends nothing, as while Windows keeps desktop apps from the camera.
            if (!_toldNoPicture && Time.unscaledTime - _startedAt > 5f)
            {
                _toldNoPicture = true;
                Set(State, $"No picture from {_camera.deviceName}. Check that no other app holds it, and that Windows lets desktop apps use the camera (Settings > Privacy & security > Camera).");
            }
        }

        // Cameras can deliver frames rotated or upside down. The decoders read any orientation, so only the picture is turned.
        private void ShowUpright(RawImage image)
        {
            var rect = image.rectTransform;
            var angle = _camera.videoRotationAngle;
            rect.localEulerAngles = new Vector3(0, 0, -angle);
            if (PreviewBounds != null)
            {
                var size = new Vector2(_camera.width, _camera.height);
                var turned = angle % 180 != 0 ? new Vector2(size.y, size.x) : size;
                var room = PreviewBounds.rect.size;
                var fit = Mathf.Min(room.x / turned.x, room.y / turned.y);
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x * fit);
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y * fit);
            }
            image.uvRect = _camera.videoVerticallyMirrored ? new Rect(0, 1, 1, -1) : new Rect(0, 0, 1, 1);
        }
    }
}
