using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FeatherQR;
using UnityEngine;
using UnityEngine.UI;
using UIDocument = UnityEngine.UIElements.UIDocument;
using ToolkitImage = UnityEngine.UIElements.Image;

namespace FeatherQRSample
{
    /// <summary>
    /// Lays the exhibits out as cards: each card shows its symbol, the symbology, how Unity draws it, the text it holds,
    /// and whether the screen reader found it in its last read. The header has the reader's controls, and the last card takes text to encode.
    /// Presentation only: <see cref="QRCodeView"/>, <see cref="QRCodeBlocks"/>, <see cref="ScreenReader"/>, and <see cref="CameraReader"/> do the FeatherQR work.
    /// </summary>
    public sealed class Gallery : MonoBehaviour
    {
        // The layout, in canvas units of the 1280x720 reference resolution.
        private const float Margin = 24;
        private const float HeaderHeight = 76;
        private const float CardWidth = 296;
        private const float CardHeight = 306;
        private const float Gap = 16;
        private const float RowGap = 12;
        private const int Columns = 4;
        private const float Padding = 12;
        private const float SlotHeight = 176;
        private const float SymbolInset = 12;

        private static readonly Color SlotColor = new Color32(0x13, 0x18, 0x23, 0xFF);
        private static readonly Color Found = new Color32(0x3D, 0xC9, 0x8C, 0xFF);

        [SerializeField] private Canvas canvas;
        [SerializeField] private ScreenReader reader;
        [SerializeField] private CameraReader cameraReader;

        private readonly List<Card> _cards = new List<Card>();
        private Text _status;
        private Image _pulse;
        private Toggle _auto;
        private Toggle _motion;
        private Toggle _camera;
        private GameObject _cameraPanel;
        private Text _cameraStatus;
        private InputField _input;
        private Text _madeIn;
        private Exhibit _editable;
        private Sway[] _sways;
        private int _shownRead = -1;
        private (int Count, bool Reading, bool Auto, string Progress) _shownStatus = (-1, false, false, null);
        private float _readAt = float.NegativeInfinity;

        private sealed class Card
        {
            public Exhibit Exhibit;
            public RectTransform Slot;
            public Text Content;
            public Text Status;
            public RawImage Film;
            public Camera FilmCamera;
            public Vector2Int Fitted;
        }

        private void Awake()
        {
            _sways = FindObjectsByType<Sway>();
            // The gallery is laid out on a 1280x720 stage in the middle of the screen. The canvas scaler makes the stage fit any aspect.
            var root = new GameObject("Stage", typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(canvas.transform, false);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(1280, 720);
            BuildHeader(root);
            var exhibits = FindObjectsByType<Exhibit>().OrderBy(e => e.Order).ToArray();
            for (var i = 0; i < exhibits.Length; i++)
                _cards.Add(BuildCard(root, exhibits[i], i));
            BuildCameraPanel(root);
            UiKit.Label("Footer", root, $"Unity {Application.unityVersion}  ·  {ScreenReader.Backend}  ·  FeatherQR {ScreenReader.Library}  ·  Each frame marks a symbol that SymbolDecoder found in the last screen read", 11, UiKit.Muted).rectTransform
                .Place(Vector2.zero, new Vector2(Margin + 1, 3), new Vector2(1200, 16));
        }

        private void Start()
        {
            // The cameras film the objects at rest, before anything sways.
            foreach (var card in _cards)
            {
                if (card.Exhibit.Placement == Exhibit.Stage.World)
                    Film(card);
            }
        }

        private void OnDestroy()
        {
            foreach (var card in _cards)
            {
                if (card.FilmCamera != null && card.FilmCamera.targetTexture != null)
                    card.FilmCamera.targetTexture.Release();
            }
        }

        private void LateUpdate()
        {
            foreach (var card in _cards)
                Fit(card);
            ShowReads();
            ShowCamera();

            // The switches follow the state they control, which the check also changes.
            Follow(_auto, reader.AutoRead);
            Follow(_motion, AnySway());
            if (cameraReader != null)
                Follow(_camera, cameraReader.gameObject.activeSelf);
        }

        /// <summary>For the check: types into the text field as a person would, then generates.</summary>
        public IEnumerator TypeAndGenerate(string text)
        {
            _input.Select();
            _input.ActivateInputField();
            // Two frames with the field focused, so its per-frame text input code runs.
            yield return null;
            yield return null;
            _input.text = text;
            _input.DeactivateInputField();
            Generate();
            yield return null;
        }

        private void Generate()
        {
            var view = _editable != null ? _editable.View : null;
            if (view == null || string.IsNullOrEmpty(_input.text) || _input.text == view.Text)
                return;
            var stopwatch = Stopwatch.StartNew();
            view.Text = _input.text;
            _madeIn.text = $"Encoded and uploaded to the GPU in {stopwatch.Elapsed.TotalMilliseconds:F2} ms. Press Enter or Make to encode new text.";
            reader.ReadNow();
        }

        private void BuildHeader(RectTransform root)
        {
            UiKit.Label("Title", root, "FeatherQR for Unity", 26, UiKit.Foreground, FontStyle.Bold).rectTransform
                .Place(new Vector2(0, 1), new Vector2(Margin, -14), new Vector2(520, 34));
            UiKit.Label("Subtitle", root, "QR Code, Micro QR, and rMQR in pure C#: generate, draw, and read back. No native plugin.", 13, UiKit.Muted).rectTransform
                .Place(new Vector2(0, 1), new Vector2(Margin + 1, -48), new Vector2(620, 20));

            _status = UiKit.Label("Reader status", root, "", 12, UiKit.Muted, alignment: TextAnchor.MiddleRight);
            _status.rectTransform.Place(new Vector2(1, 1), new Vector2(-Margin, -10), new Vector2(560, 20));
            _pulse = UiKit.Box("Pulse", root, UiKit.Accent);
            _pulse.rectTransform.Place(new Vector2(1, 1), new Vector2(-Margin - 200, -16), new Vector2(8, 8));

            // From the right: Camera, Motion, Auto, then Read now.
            _camera = UiKit.Switch(root, "Camera", false, SetCamera);
            ((RectTransform)_camera.transform).Place(new Vector2(1, 1), new Vector2(-Margin, -40), new Vector2(102, 22));
            _motion = UiKit.Switch(root, "Motion", AnySway(), SetSway);
            ((RectTransform)_motion.transform).Place(new Vector2(1, 1), new Vector2(-Margin - 114, -40), new Vector2(98, 22));
            _auto = UiKit.Switch(root, "Auto read", reader.AutoRead, on => reader.AutoRead = on);
            ((RectTransform)_auto.transform).Place(new Vector2(1, 1), new Vector2(-Margin - 224, -40), new Vector2(118, 22));
            UiKit.Button(root, "Read now", reader.ReadNow).GetComponent<RectTransform>()
                .Place(new Vector2(1, 1), new Vector2(-Margin - 356, -36), new Vector2(96, 30));
        }

        private Card BuildCard(RectTransform root, Exhibit exhibit, int index)
        {
            var x = Margin + index % Columns * (CardWidth + Gap);
            var y = -HeaderHeight - index / Columns * (CardHeight + RowGap);
            var card = UiKit.Box($"Card {exhibit.Order}", root, UiKit.Panel).rectTransform
                .Place(new Vector2(0, 1), new Vector2(x, y), new Vector2(CardWidth, CardHeight));
            var slot = UiKit.Box("Slot", card, SlotColor).rectTransform
                .Place(new Vector2(0, 1), new Vector2(Padding, -Padding), new Vector2(CardWidth - 2 * Padding, SlotHeight));

            // The symbology on a chip in its color, then how Unity draws it, then whether the last read found it.
            var symbology = exhibit.Symbology;
            var chip = UiKit.Box("Symbology", card, SymbolOverlay.ColorOf(symbology));
            var chipLabel = UiKit.Label("Label", chip.transform, SymbolOverlay.NameOf(symbology), 12, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiKit.Fill(chipLabel.rectTransform);
            var chipWidth = chipLabel.preferredWidth + 16;
            chip.rectTransform.Place(new Vector2(0, 1), new Vector2(Padding, -Padding - SlotHeight - 10), new Vector2(chipWidth, 20));
            UiKit.Label("Technique", card, exhibit.Technique, 14, UiKit.Foreground, FontStyle.Bold, TextAnchor.MiddleLeft).rectTransform
                .Place(new Vector2(0, 1), new Vector2(Padding + chipWidth + 8, -Padding - SlotHeight - 10), new Vector2(160, 20));
            var status = UiKit.Label("Status", card, "", 12, UiKit.Muted, alignment: TextAnchor.MiddleRight);
            status.rectTransform.Place(new Vector2(1, 1), new Vector2(-Padding, -Padding - SlotHeight - 10), new Vector2(80, 20));

            var content = UiKit.Label("Content", card, "", 14, UiKit.Foreground);
            content.rectTransform.Place(new Vector2(0, 1), new Vector2(Padding, -Padding - SlotHeight - 38), new Vector2(CardWidth - 2 * Padding, 36));
            var description = UiKit.Label("Description", card, exhibit.Description, 12, UiKit.Muted);
            description.rectTransform.Place(new Vector2(0, 1), new Vector2(Padding, -Padding - SlotHeight - 78), new Vector2(CardWidth - 2 * Padding, 32));

            var result = new Card { Exhibit = exhibit, Slot = slot, Content = content, Status = status };
            switch (exhibit.Placement)
            {
                case Exhibit.Stage.Canvas:
                    var symbol = (RectTransform)exhibit.transform;
                    symbol.SetParent(slot, false);
                    symbol.anchorMin = symbol.anchorMax = symbol.pivot = new Vector2(0.5f, 0.5f);
                    symbol.anchoredPosition = Vector2.zero;
                    break;
                case Exhibit.Stage.World:
                    result.Film = new GameObject("Film", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                    result.Film.rectTransform.SetParent(slot, false);
                    UiKit.Fill(result.Film.rectTransform);
                    result.Film.rectTransform.offsetMin = new Vector2(6, 6);
                    result.Film.rectTransform.offsetMax = new Vector2(-6, -6);
                    result.Film.raycastTarget = false;
                    if (!exhibit.Orthographic)
                    {
                        // A 3D object turns when its picture is dragged.
                        result.Film.raycastTarget = true;
                        result.Film.gameObject.AddComponent<DragTurn>();
                        UiKit.Label("Hint", slot, "Drag to turn, double-click to reset", 11, UiKit.Muted, alignment: TextAnchor.LowerRight).rectTransform
                            .Place(new Vector2(1, 0), new Vector2(-8, 6), new Vector2(240, 16));
                    }
                    break;
            }

            if (exhibit.Editable)
            {
                // The text field takes the place of the quoted text.
                _editable = exhibit;
                content.gameObject.SetActive(false);
                _input = UiKit.Input(card, exhibit.Text, "Type something to encode");
                _input.GetComponent<RectTransform>().Place(new Vector2(0, 1), new Vector2(Padding, -Padding - SlotHeight - 38), new Vector2(200, 32));
                _input.onEndEdit.AddListener(_ => Generate());
                UiKit.Button(card, "Make", Generate).GetComponent<RectTransform>()
                    .Place(new Vector2(0, 1), new Vector2(Padding + 208, -Padding - SlotHeight - 38), new Vector2(CardWidth - 2 * Padding - 208, 32));
                _madeIn = description;
            }
            return result;
        }

        private void BuildCameraPanel(RectTransform root)
        {
            if (cameraReader == null)
                return;
            var panel = UiKit.Box("Camera panel", root, new Color32(0x1E, 0x25, 0x34, 0xFF)).rectTransform
                .Place(new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(600, 430));
            UiKit.Label("Heading", panel, "Camera", 18, UiKit.Foreground, FontStyle.Bold).rectTransform
                .Place(new Vector2(0, 1), new Vector2(20, -16), new Vector2(300, 26));
            UiKit.Label("Hint", panel, "Hold a symbol up to the camera. Frames are read on a worker thread.", 12, UiKit.Muted).rectTransform
                .Place(new Vector2(0, 1), new Vector2(20, -42), new Vector2(560, 18));
            var screen = UiKit.Box("Screen", panel, SlotColor).rectTransform
                .Place(new Vector2(0, 1), new Vector2(20, -68), new Vector2(560, 315));
            var picture = (RectTransform)cameraReader.transform;
            picture.SetParent(screen, false);
            picture.anchorMin = picture.anchorMax = picture.pivot = new Vector2(0.5f, 0.5f);
            picture.anchoredPosition = Vector2.zero;
            picture.sizeDelta = new Vector2(560, 315);
            _cameraStatus = UiKit.Label("Status", panel, "", 12, UiKit.Foreground);
            _cameraStatus.rectTransform.Place(new Vector2(0, 1), new Vector2(20, -390), new Vector2(560, 34));
            // A canvas of its own puts the panel over the UI Toolkit panel and the frames, which draw over the gallery's canvas.
            _cameraPanel = panel.gameObject;
            var layer = _cameraPanel.AddComponent<Canvas>();
            layer.overrideSorting = true;
            layer.sortingOrder = 20;
            _cameraPanel.AddComponent<GraphicRaycaster>();
            _cameraPanel.SetActive(false);
        }

        // A symbol drawn one texel a module grows by whole pixels a module, so every module is the same size on screen.
        private void Fit(Card card)
        {
            var exhibit = card.Exhibit;
            if (exhibit.Placement == Exhibit.Stage.World)
                return;
            var view = exhibit.View;
            var texture = view != null ? view.Texture : null;
            if (texture == null)
                return;

            var scale = canvas.scaleFactor;
            var room = new Vector2(card.Slot.rect.width - 2 * SymbolInset, card.Slot.rect.height - 2 * SymbolInset) * scale;
            var whole = Mathf.Floor(Mathf.Min(room.x / texture.width, room.y / texture.height));
            var fit = Mathf.Min(room.x / texture.width, room.y / texture.height);
            var factor = texture.filterMode == FilterMode.Point && whole >= 1 ? whole : fit;
            var pixels = new Vector2Int(Mathf.RoundToInt(texture.width * factor), Mathf.RoundToInt(texture.height * factor));

            if (exhibit.Placement == Exhibit.Stage.Canvas)
            {
                if (pixels == card.Fitted)
                    return;
                card.Fitted = pixels;
                ((RectTransform)exhibit.transform).sizeDelta = (Vector2)pixels / scale;
                return;
            }

            // A UI Toolkit element: over the middle of the slot, in the panel's coordinates.
            var document = exhibit.GetComponent<UIDocument>();
            var image = document != null && document.rootVisualElement != null ? UnityEngine.UIElements.UQueryExtensions.Q<ToolkitImage>(document.rootVisualElement) : null;
            if (image == null || image.panel == null)
                return;
            var center = RectTransformUtility.WorldToScreenPoint(null, card.Slot.TransformPoint(card.Slot.rect.center));
            var topLeft = new Vector2(Mathf.Round(center.x - pixels.x / 2f), Mathf.Round(center.y + pixels.y / 2f));
            // The panel's Y axis points down from the top of the screen.
            var from = UnityEngine.UIElements.RuntimePanelUtils.ScreenToPanel(image.panel, new Vector2(topLeft.x, Screen.height - topLeft.y));
            var to = UnityEngine.UIElements.RuntimePanelUtils.ScreenToPanel(image.panel, new Vector2(topLeft.x + pixels.x, Screen.height - topLeft.y + pixels.y));
            image.style.left = from.x;
            image.style.top = from.y;
            image.style.width = to.x - from.x;
            image.style.height = to.y - from.y;
            image.style.right = image.style.bottom = new UnityEngine.UIElements.StyleLength(UnityEngine.UIElements.StyleKeyword.Auto);
        }

        // A camera of the exhibit's own films it into a texture twice the slot's size, which the card shows smoothed down.
        private void Film(Card card)
        {
            var renderers = card.Exhibit.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return;
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
                bounds.Encapsulate(renderer.bounds);

            var size = card.Film.rectTransform.rect.size * canvas.scaleFactor * 2;
            var texture = new RenderTexture(Mathf.CeilToInt(size.x), Mathf.CeilToInt(size.y), 24) { antiAliasing = 4, name = $"{card.Exhibit.name} film" };
            var camera = new GameObject($"{card.Exhibit.name} camera").AddComponent<Camera>();
            camera.transform.SetParent(transform, false);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = SlotColor;
            camera.targetTexture = texture;
            card.Film.texture = texture;
            card.FilmCamera = camera;
            var turn = card.Film.GetComponent<DragTurn>();
            if (turn != null)
                turn.Attach(card.Exhibit.transform);

            // The object fills most of the height, or of the width when it is wider than the picture.
            var aspect = size.x / size.y;
            var halfHeight = Mathf.Max(bounds.extents.y, bounds.extents.x / aspect) / 0.9f;
            if (card.Exhibit.Orthographic)
            {
                camera.orthographic = true;
                camera.orthographicSize = halfHeight;
                camera.transform.position = bounds.center - Vector3.forward * 10;
            }
            else
            {
                camera.fieldOfView = 30;
                camera.transform.position = bounds.center - Vector3.forward * (halfHeight / Mathf.Tan(15 * Mathf.Deg2Rad) + bounds.extents.z);
            }
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 40;
        }

        private void ShowReads()
        {
            _pulse.color = Color.Lerp(Found, UiKit.Field, (Time.unscaledTime - _readAt) / 0.8f);
            var key = (reader.ReadCount, reader.IsReading, reader.AutoRead, reader.Progress);
            if (key != _shownStatus)
            {
                _shownStatus = key;
                var found = 0;
                foreach (var card in _cards)
                    found += IsFound(card.Exhibit) ? 1 : 0;
                var timing = reader.ReadCount == 0 ? ""
                    : reader.Error.Length > 0 ? $"  ·  {reader.Error}, see the Console"
                    : $"  ·  {found} of {_cards.Count} found in {reader.DecodeMilliseconds:F0} ms on a worker thread";
                var state = reader.Progress ?? (reader.IsReading ? "reading" : reader.AutoRead ? $"every {reader.Interval:0.#} s" : "auto read off");
                _status.text = $"Screen read {reader.ReadCount}{timing}  ·  {state}";
                _pulse.rectTransform.anchoredPosition = new Vector2(-Margin - _status.preferredWidth - 14, -16);
            }
            if (reader.ReadCount == _shownRead)
                return;
            _shownRead = reader.ReadCount;
            _readAt = Time.unscaledTime;

            foreach (var card in _cards)
            {
                card.Content.text = $"“{card.Exhibit.Text}”";
                var read = IsFound(card.Exhibit);
                card.Status.text = reader.ReadCount == 0 ? "○ Waiting" : read ? "● Read back" : reader.Error.Length > 0 ? "○ Read failed" : "○ Not found";
                card.Status.color = read ? Found : reader.Error.Length > 0 ? UiKit.Warning : UiKit.Muted;
            }
        }

        private bool IsFound(Exhibit exhibit)
        {
            foreach (var symbol in reader.Symbols)
            {
                if (symbol.Symbology == exhibit.Symbology && symbol.Text == exhibit.Text)
                    return true;
            }
            return false;
        }

        private void ShowCamera()
        {
            if (_cameraPanel == null)
                return;
            var on = cameraReader.gameObject.activeSelf;
            if (_cameraPanel.activeSelf != on)
                _cameraPanel.SetActive(on);
            if (!on)
                return;
            _cameraStatus.text = cameraReader.LastRead.Length > 0 ? $"{FirstLine(cameraReader.Status)}\n{cameraReader.LastRead}" : cameraReader.Status;
            _cameraStatus.color = cameraReader.Unavailable || cameraReader.Faulted ? UiKit.Warning : UiKit.Foreground;
        }

        private void SetCamera(bool on)
        {
            if (cameraReader != null)
                cameraReader.gameObject.SetActive(on);
        }

        private bool AnySway()
        {
            foreach (var sway in _sways)
            {
                if (sway.enabled)
                    return true;
            }
            return false;
        }

        private void SetSway(bool on)
        {
            foreach (var sway in _sways)
                sway.enabled = on;
        }

        // Through isOn, so the switch's knob moves too. The handler then sets the state it already has.
        private static void Follow(Toggle toggle, bool on)
        {
            if (toggle.isOn != on)
                toggle.isOn = on;
        }

        private static string FirstLine(string text)
        {
            var end = text.IndexOf('\n');
            return end < 0 ? text : text.Substring(0, end);
        }
    }
}
