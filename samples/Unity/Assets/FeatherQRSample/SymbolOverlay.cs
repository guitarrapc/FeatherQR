using System.Collections.Generic;
using FeatherQR;
using UnityEngine;
using UnityEngine.UI;

namespace FeatherQRSample
{
    /// <summary>
    /// Frames each symbol a read found at the corners the decoder reported, in its symbology's color, and fades the frames until the next read.
    /// Put it on a canvas of its own: the screen reader turns that canvas off for the frame it captures, so the frames never become part of the picture.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class SymbolOverlay : MaskableGraphic
    {
        [SerializeField] private float thickness = 4f;
        [Tooltip("How far the frame stands off the symbol's corners, in canvas units.")]
        [SerializeField] private float margin = 10f;
        [SerializeField] private float fadeSeconds = 1.5f;
        [SerializeField, Range(0, 1)] private float restingAlpha = 0.35f;
        [Tooltip("Whether the frames show. The reads go on either way.")]
        [SerializeField] private bool visible;

        private readonly List<Vector2[]> _corners = new List<Vector2[]>();
        private readonly List<Color32> _colors = new List<Color32>();
        private CanvasGroup _group;
        // Its own reference: Graphic.canvas looks for an enabled canvas, so it turns null once the canvas is off.
        private Canvas _canvas;
        private float _shownAt = float.NegativeInfinity;

        public static Color ColorOf(Symbology symbology)
        {
            switch (symbology)
            {
                case Symbology.MicroQR: return new Color32(0xF2, 0xA5, 0x41, 0xFF);
                case Symbology.RmQR: return new Color32(0xB0, 0x7C, 0xF7, 0xFF);
                default: return new Color32(0x3D, 0xC9, 0x8C, 0xFF);
            }
        }

        public static string NameOf(Symbology symbology)
        {
            switch (symbology)
            {
                case Symbology.MicroQR: return "Micro QR";
                case Symbology.RmQR: return "rMQR";
                default: return "QR Code";
            }
        }

        /// <summary>Whether the frames show. Unlike <see cref="Hidden"/>, this is the viewer's choice, and lasts.</summary>
        public bool Visible
        {
            get => visible;
            set => visible = value;
        }

        /// <summary>Whether the overlay's canvas draws. A change shows in the frame being drawn.</summary>
        public bool Hidden
        {
            get => !_canvas.enabled;
            set => _canvas.enabled = !value;
        }

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
            _canvas = GetComponentInParent<Canvas>();
            _group = GetComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.interactable = false;
        }

        /// <summary>Frames the symbols of a capture <paramref name="imageHeight"/> pixels high, whose corners count rows from the top.</summary>
        public void Show(IReadOnlyList<SymbolDecodeResult> symbols, int imageHeight)
        {
            _corners.Clear();
            _colors.Clear();
            foreach (var symbol in symbols)
            {
                var corners = symbol.Corners;
                if (corners.IsEmpty)
                    continue;
                var points = new[] { ToLocal(corners.TopLeft, imageHeight), ToLocal(corners.TopRight, imageHeight), ToLocal(corners.BottomRight, imageHeight), ToLocal(corners.BottomLeft, imageHeight) };
                Expand(points, margin);
                _corners.Add(points);
                _colors.Add(ColorOf(symbol.Symbology));
            }
            _shownAt = Time.unscaledTime;
            SetVerticesDirty();
        }

        private void Update()
        {
            if (!Application.isPlaying)
                return;
            _group.alpha = visible ? Mathf.Lerp(1f, restingAlpha, (Time.unscaledTime - _shownAt) / fadeSeconds) : 0;
        }

        // Brackets at each corner, like a viewfinder, joined by a thin line.
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            for (var s = 0; s < _corners.Count; s++)
            {
                var points = _corners[s];
                var color = _colors[s];
                var faint = new Color32(color.r, color.g, color.b, 110);
                for (var i = 0; i < 4; i++)
                {
                    var a = points[i];
                    var b = points[(i + 1) % 4];
                    var length = Mathf.Min(32f, Vector2.Distance(a, b) * 0.3f);
                    var direction = (b - a).normalized;
                    AddLine(vh, a, b, 1.5f, faint);
                    AddLine(vh, a, a + direction * length, thickness, color);
                    AddLine(vh, b, b - direction * length, thickness, color);
                }
            }
        }

        internal static void AddLine(VertexHelper vh, Vector2 from, Vector2 to, float width, Color32 color)
        {
            var direction = (to - from).normalized;
            var side = new Vector2(-direction.y, direction.x) * (width / 2);
            // Each end reaches half a width past its point, so two lines meet in a square corner.
            from -= direction * (width / 2);
            to += direction * (width / 2);
            var first = vh.currentVertCount;
            vh.AddVert(from - side, color, Vector4.zero);
            vh.AddVert(from + side, color, Vector4.zero);
            vh.AddVert(to + side, color, Vector4.zero);
            vh.AddVert(to - side, color, Vector4.zero);
            vh.AddTriangle(first, first + 1, first + 2);
            vh.AddTriangle(first + 2, first + 3, first);
        }

        // Screen pixels count rows from the bottom, and the capture's rows from the top.
        private Vector2 ToLocal(ImagePoint point, int imageHeight)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, new Vector2(point.X, imageHeight - point.Y), null, out var local);
            return local;
        }

        private static void Expand(Vector2[] points, float distance)
        {
            var center = (points[0] + points[1] + points[2] + points[3]) / 4;
            for (var i = 0; i < points.Length; i++)
                points[i] += (points[i] - center).normalized * distance * 1.41f;
        }
    }
}
