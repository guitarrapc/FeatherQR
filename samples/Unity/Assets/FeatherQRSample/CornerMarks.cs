using UnityEngine;
using UnityEngine.UI;

namespace FeatherQRSample
{
    /// <summary>Outlines four points over a picture, such as the corners a decoder reported, with a dot at the top left one.</summary>
    public sealed class CornerMarks : MaskableGraphic
    {
        private Vector2[] _corners = System.Array.Empty<Vector2>();

        /// <summary>Points from 0 to 1 across the rectangle, from its bottom left, in the order top left, top right, bottom right, bottom left.</summary>
        public void Show(Vector2[] corners, Color outline)
        {
            _corners = corners;
            color = outline;
            raycastTarget = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (_corners.Length != 4)
                return;
            var rect = rectTransform.rect;
            var points = new Vector2[4];
            for (var i = 0; i < 4; i++)
                points[i] = new Vector2(rect.xMin + _corners[i].x * rect.width, rect.yMin + _corners[i].y * rect.height);
            for (var i = 0; i < 4; i++)
                SymbolOverlay.AddLine(vh, points[i], points[(i + 1) % 4], 2, color);
            // The top left corner tells which way the symbol was turned in the frame.
            var dot = Mathf.Clamp(rect.width * 0.04f, 3, 8);
            SymbolOverlay.AddLine(vh, points[0] - new Vector2(dot / 2, 0), points[0] + new Vector2(dot / 2, 0), dot, color);
        }
    }
}
