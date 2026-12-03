using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace FeatherQRSample
{
    /// <summary>
    /// Builds the demo's uGUI elements in code from one rounded sprite and Unity's built-in font, so the scene needs no UI assets.
    /// Presentation only: nothing here calls FeatherQR.
    /// </summary>
    internal static class UiKit
    {
        public static readonly Color Background = new Color32(0x14, 0x19, 0x25, 0xFF);
        public static readonly Color Panel = new Color32(0x1E, 0x25, 0x34, 0xF0);
        public static readonly Color Field = new Color32(0x2A, 0x33, 0x46, 0xFF);
        public static readonly Color Foreground = new Color32(0xE8, 0xEC, 0xF4, 0xFF);
        public static readonly Color Muted = new Color32(0x8E, 0x99, 0xB0, 0xFF);
        public static readonly Color Accent = new Color32(0x4C, 0x8D, 0xF6, 0xFF);
        public static readonly Color Warning = new Color32(0xF2, 0x6D, 0x5B, 0xFF);

        private static Font _font;
        private static Sprite _rounded;

        public static Font Font => _font != null ? _font : _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        /// <summary>A white rounded rectangle, sliced so it stretches to any size.</summary>
        public static Sprite Rounded => _rounded != null ? _rounded : _rounded = CreateRounded(32, 10);

        public static RectTransform Node(string name, Transform parent)
        {
            var node = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)node.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        /// <summary>Pins the rectangle by its <paramref name="corner"/> (0 to 1 on each axis) at <paramref name="position"/> from the same corner of its parent.</summary>
        public static RectTransform Place(this RectTransform rect, Vector2 corner, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = corner;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static Image Box(string name, Transform parent, Color color)
        {
            var image = Node(name, parent).gameObject.AddComponent<Image>();
            image.sprite = Rounded;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static Text Label(string name, Transform parent, string text, int size, Color color, FontStyle style = FontStyle.Normal, TextAnchor alignment = TextAnchor.UpperLeft)
        {
            var label = Node(name, parent).gameObject.AddComponent<Text>();
            label.font = Font;
            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.color = color;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.raycastTarget = false;
            return label;
        }

        public static Button Button(Transform parent, string text, UnityAction onClick)
        {
            var background = Box(text, parent, Accent);
            background.raycastTarget = true;
            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.colors = ColorBlock.defaultColorBlock;
            button.onClick.AddListener(onClick);
            Fill(Label("Label", background.transform, text, 15, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter).rectTransform);
            return button;
        }

        /// <summary>A switch: a pill that turns the accent color while on, with its label beside it.</summary>
        public static Toggle Switch(Transform parent, string text, bool on, UnityAction<bool> changed)
        {
            var root = Node(text, parent);
            var track = Box("Track", root, Field);
            track.raycastTarget = true;
            track.rectTransform.Place(new Vector2(0, 0.5f), Vector2.zero, new Vector2(40, 22));
            var fill = Box("On", track.transform, Accent);
            Fill(fill.rectTransform);
            var knob = Box("Knob", track.transform, Color.white);
            knob.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(3, 0), new Vector2(16, 16));

            var toggle = root.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = track;
            toggle.graphic = fill;
            toggle.isOn = on;
            void Move(bool value) => knob.rectTransform.anchoredPosition = new Vector2(value ? 21 : 3, 0);
            Move(on);
            toggle.onValueChanged.AddListener(Move);
            toggle.onValueChanged.AddListener(changed);

            // The label takes clicks too.
            var label = Label("Label", root, text, 14, Foreground, alignment: TextAnchor.MiddleLeft);
            label.raycastTarget = true;
            label.rectTransform.anchorMin = new Vector2(0, 0);
            label.rectTransform.anchorMax = new Vector2(1, 1);
            label.rectTransform.offsetMin = new Vector2(48, 0);
            label.rectTransform.offsetMax = Vector2.zero;
            return toggle;
        }

        public static InputField Input(Transform parent, string text, string placeholder)
        {
            var background = Box("Input", parent, Field);
            background.raycastTarget = true;
            var field = background.gameObject.AddComponent<InputField>();
            var content = Label("Text", background.transform, "", 15, Foreground, alignment: TextAnchor.MiddleLeft);
            content.supportRichText = false;
            content.horizontalOverflow = HorizontalWrapMode.Overflow;
            Fill(content.rectTransform, 10);
            var hint = Label("Placeholder", background.transform, placeholder, 15, Muted, FontStyle.Italic, TextAnchor.MiddleLeft);
            Fill(hint.rectTransform, 10);
            field.targetGraphic = background;
            field.textComponent = content;
            field.placeholder = hint;
            field.lineType = InputField.LineType.SingleLine;
            field.characterLimit = 300;
            field.selectionColor = new Color(Accent.r, Accent.g, Accent.b, 0.4f);
            field.text = text;
            return field;
        }

        /// <summary>Stretches the rectangle over its parent, less <paramref name="inset"/> on the left and right.</summary>
        public static void Fill(RectTransform rect, float inset = 0)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, 0);
            rect.offsetMax = new Vector2(-inset, 0);
        }

        private static Sprite CreateRounded(int size, int radius)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, mipChain: false)
            {
                name = "Rounded",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    // Distance past the corner circle's edge, measured from pixel centers, gives a one-pixel antialiased rim.
                    var dx = Math.Max(Math.Max(radius - (x + 0.5f), x + 0.5f - (size - radius)), 0);
                    var dy = Math.Max(Math.Max(radius - (y + 0.5f), y + 0.5f - (size - radius)), 0);
                    var alpha = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
            var border = new Vector4(radius, radius, radius, radius);
            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, border);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }
    }
}
