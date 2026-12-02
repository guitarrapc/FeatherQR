using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FeatherQR;
using UnityEngine;
using UnityEngine.UI;

namespace FeatherQRSample
{
    /// <summary>
    /// Shows a camera on the RawImage of this GameObject and reads the symbols in front of it.
    /// Decoding runs on a worker thread, so the frame rate holds while a frame is read.
    /// </summary>
    [RequireComponent(typeof(RawImage))]
    public sealed class CameraReader : MonoBehaviour
    {
        [Tooltip("Part of the camera's name. Empty takes the first camera.")]
        [SerializeField] private string deviceName = "";
        [SerializeField] private int requestedWidth = 1280;
        [SerializeField] private int requestedHeight = 720;
        [Tooltip("Seconds between reads.")]
        [SerializeField] private float interval = 0.2f;

        private WebCamTexture _camera;
        private string _cameraName;
        private float _startedAt;
        private Color32[] _frame;
        private byte[] _luminance;
        private Task<SymbolDecodeResult[]> _decoding;
        private float _nextRead;
        private long _luminanceTicks;
        private Stopwatch _decodeTime;

        /// <summary>What the last read found, or why there is nothing to read.</summary>
        public string Status { get; private set; } = "Starting the camera...";

        /// <summary>The number of frames read so far.</summary>
        public int FramesRead { get; private set; }

        /// <summary>Whether the camera cannot start: no permission, or no camera.</summary>
        public bool Unavailable { get; private set; }

        /// <summary>Whether the camera has sent a picture yet.</summary>
        public bool HasPicture { get; private set; }

        /// <summary>Whether a read threw instead of returning symbols.</summary>
        public bool Faulted { get; private set; }

        /// <summary>The symbols of the last frame that had any, as "Symbology: text" lines.</summary>
        public string LastFound { get; private set; } = "";

        /// <summary>The size, the timings, and the symbols of the last frame read.</summary>
        public string LastRead { get; private set; } = "";

        private IEnumerator Start()
        {
            // Phones ask the user first. Desktop players are allowed already.
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                Status = "No permission to use the camera";
                Unavailable = true;
                yield break;
            }

            var devices = WebCamTexture.devices;
            var device = devices.FirstOrDefault(d => d.name.IndexOf(deviceName, StringComparison.OrdinalIgnoreCase) >= 0);
            if (devices.Length == 0 || device.name == null)
            {
                Status = devices.Length == 0 ? "No camera" : $"No camera named {deviceName}";
                Unavailable = true;
                yield break;
            }

            _camera = new WebCamTexture(device.name, requestedWidth, requestedHeight);
            _camera.Play();
            _cameraName = device.name;
            _startedAt = Time.unscaledTime;
            GetComponent<RawImage>().texture = _camera;
            Status = $"Waiting for {device.name}";
        }

        private void OnDisable()
        {
            if (_camera != null)
                _camera.Stop();
        }

        private void OnEnable()
        {
            if (_camera != null)
                _camera.Play();
        }

        private void OnDestroy()
        {
            if (_camera != null)
                Destroy(_camera);
        }

        private void Update()
        {
            if (_camera == null)
                return;
            // Unity reports no error when the camera sends nothing, as while Windows keeps desktop apps from the camera.
            if (!HasPicture && _cameraName != null && Time.unscaledTime - _startedAt > 5f)
            {
                Status = $"No picture from {_cameraName}. Check that no other app holds it, and that Windows lets desktop apps use the camera (Settings > Privacy & security > Camera).";
                _cameraName = null;
            }
            if (!_camera.isPlaying)
                return;
            ShowUpright();

            if (_decoding != null)
            {
                if (!_decoding.IsCompleted)
                    return;
                Finish();
            }

            // A camera reports a 16x16 placeholder until its first frame arrives.
            if (!_camera.didUpdateThisFrame || _camera.width <= 16)
                return;
            HasPicture = true;
            if (Time.unscaledTime < _nextRead)
                return;
            _nextRead = Time.unscaledTime + interval;

            var width = _camera.width;
            var height = _camera.height;
            if (_luminance == null || _luminance.Length != width * height)
                _luminance = new byte[width * height];
            var luminanceTime = Stopwatch.StartNew();
            _camera.GetLuminance(ref _frame, _luminance);
            _luminanceTicks = luminanceTime.ElapsedTicks;

            // The worker owns the luminance until it finishes, and no new frame is read before then.
            var luminance = _luminance;
            _decodeTime = Stopwatch.StartNew();
            _decoding = Task.Run(() => SymbolDecoder.DecodeImageSymbols(luminance, width, height));
        }

        private void Finish()
        {
            var decodeMilliseconds = _decodeTime.Elapsed.TotalMilliseconds;
            var luminanceMilliseconds = _luminanceTicks * 1000.0 / Stopwatch.Frequency;
            if (_decoding.IsFaulted)
            {
                var error = _decoding.Exception.InnerException;
                Status = $"Decoding threw {error.GetType().Name}";
                Faulted = true;
                UnityEngine.Debug.LogException(error);
            }
            else
            {
                var found = _decoding.Result;
                FramesRead++;
                Status = found.Length == 0 ? "No symbol in front of the camera" : string.Join("\n", found.Select(s => $"{s.Symbology}: {s.Text}"));
                if (found.Length > 0)
                    LastFound = Status;
                LastRead = $"{_camera.width}x{_camera.height}, luminance {luminanceMilliseconds:F1} ms, decode {decodeMilliseconds:F1} ms, {found.Length} symbols";
            }
            _decoding = null;
        }

        // Cameras can deliver frames rotated or upside down. The decoders read any orientation, so only the picture is turned.
        private void ShowUpright()
        {
            var image = GetComponent<RawImage>();
            image.rectTransform.localEulerAngles = new Vector3(0, 0, -_camera.videoRotationAngle);
            image.uvRect = _camera.videoVerticallyMirrored ? new Rect(0, 1, 1, -1) : new Rect(0, 0, 1, 1);
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 410, 200), $"Camera: {Status}\n{LastRead}");
        }
    }
}
