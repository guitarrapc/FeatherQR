using FeatherQR;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using ToolkitImage = UnityEngine.UIElements.Image;

namespace FeatherQRSample
{
    /// <summary>
    /// Shows a symbol as a texture on the RawImage, SpriteRenderer, Renderer, or UIDocument of this GameObject.
    /// A RawImage puts it in a uGUI canvas, a SpriteRenderer in a 2D scene, a Renderer such as a Quad's on a 3D surface,
    /// and a UIDocument in the first UI Toolkit Image of its tree, or in a new one when the tree has none.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class QRCodeView : MonoBehaviour
    {
        public enum SymbolType
        {
            StandardQR,
            MicroQR,
            RmQR,
        }

        [SerializeField, TextArea] private string text = "https://github.com/guitarrapc/FeatherQR";
        [SerializeField] private SymbolType symbology = SymbolType.StandardQR;
        [Tooltip("Micro QR takes L, M, and Q, and rMQR takes M and H. Other levels move to the nearest one.")]
        [SerializeField] private QREccLevel eccLevel = QREccLevel.M;
        [SerializeField] private Color32 darkColor = new Color32(0, 0, 0, 255);
        [SerializeField] private Color32 lightColor = new Color32(255, 255, 255, 255);
        [Tooltip("1 is enough for square modules with point filtering. Circles and rounded modules need more pixels.")]
        [SerializeField, Range(1, 32)] private int pixelsPerModule = 1;
        [SerializeField] private ModuleStyle moduleStyle = ModuleStyle.Square;
        [Tooltip("For a SpriteRenderer: the width of the sprite in world units.")]
        [SerializeField] private float spriteWidth = 3f;

        private Texture2D _texture;
        private Sprite _sprite;
        private MaterialPropertyBlock _properties;
        private bool _dirty = true;

        public string Text
        {
            get => text;
            set
            {
                text = value;
                Refresh();
            }
        }

        public SymbolType Symbology => symbology;

        public Texture2D Texture => _texture;

        private void OnEnable() => Refresh();

        // The editor calls OnValidate where textures and sprites cannot change, so the next Update does it.
        private void OnValidate() => _dirty = true;

        private void Update()
        {
            if (_dirty)
                Refresh();
        }

        private void OnDestroy()
        {
            Release(_sprite);
            Release(_texture);
        }

        public void Refresh()
        {
            _dirty = false;
            if (_texture == null)
                _texture = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false) { name = "QR code", hideFlags = HideFlags.DontSave };
            _texture.filterMode = pixelsPerModule == 1 ? FilterMode.Point : FilterMode.Bilinear;
            _texture.wrapMode = TextureWrapMode.Clamp;

            var options = new SymbolImageOptions
            {
                ModulePixelSize = pixelsPerModule,
                ModuleStyle = moduleStyle,
                DarkColor = darkColor.ToSymbolColor(),
                LightColor = lightColor.ToSymbolColor(),
            };
            switch (symbology)
            {
                case SymbolType.MicroQR:
                    MicroQRCodeGenerator.Create(text, ToMicroQR(eccLevel)).WriteTo(_texture, options);
                    break;
                case SymbolType.RmQR:
                    RmQRCodeGenerator.Create(text, eccLevel <= QREccLevel.M ? RmQREccLevel.M : RmQREccLevel.H).WriteTo(_texture, options);
                    break;
                default:
                    QRCodeGenerator.Create(text, eccLevel).WriteTo(_texture, options);
                    break;
            }
            Show();
        }

        private void Show()
        {
            if (TryGetComponent<RawImage>(out var rawImage))
            {
                rawImage.texture = _texture;
                return;
            }

            if (TryGetComponent<SpriteRenderer>(out var spriteRenderer))
            {
                Release(_sprite);
                var rect = new Rect(0, 0, _texture.width, _texture.height);
                _sprite = Sprite.Create(_texture, rect, new Vector2(0.5f, 0.5f), _texture.width / spriteWidth, 0, SpriteMeshType.FullRect);
                _sprite.hideFlags = HideFlags.DontSave;
                spriteRenderer.sprite = _sprite;
                return;
            }

            if (TryGetComponent<UIDocument>(out var document))
            {
                // The document builds its tree when it is enabled, which can come after this component.
                var root = document.rootVisualElement;
                if (root == null)
                {
                    _dirty = true;
                    return;
                }
                var image = root.Q<ToolkitImage>();
                if (image == null)
                {
                    image = new ToolkitImage { scaleMode = ScaleMode.ScaleToFit };
                    image.style.position = Position.Absolute;
                    image.style.left = image.style.top = image.style.right = image.style.bottom = 0;
                    root.Add(image);
                }
                image.image = _texture;
                // Repaint, since the texture object stays the same when only its pixels change.
                image.MarkDirtyRepaint();
                return;
            }

            // A property block leaves the shared material alone, and works in edit mode without copying the material.
            if (TryGetComponent<Renderer>(out var meshRenderer) && meshRenderer.sharedMaterial != null)
            {
                _properties ??= new MaterialPropertyBlock();
                meshRenderer.GetPropertyBlock(_properties);
                var name = meshRenderer.sharedMaterial.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";
                _properties.SetTexture(name, _texture);
                meshRenderer.SetPropertyBlock(_properties);
            }
        }

        private static MicroQREccLevel ToMicroQR(QREccLevel level)
        {
            switch (level)
            {
                case QREccLevel.L: return MicroQREccLevel.L;
                case QREccLevel.M: return MicroQREccLevel.M;
                default: return MicroQREccLevel.Q;
            }
        }

        private static void Release(Object target)
        {
            if (target == null)
                return;
            if (Application.isPlaying)
                Destroy(target);
            else
                DestroyImmediate(target);
        }
    }
}
