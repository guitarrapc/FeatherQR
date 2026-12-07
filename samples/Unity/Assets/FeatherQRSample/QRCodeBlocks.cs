using FeatherQR;
using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// Builds the dark modules of a QR code as 3D blocks, one box for each rectangle of <see cref="QRCodeData.GetModuleRectangles"/>.
    /// The light modules are whatever lies behind, such as the optional back plate.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class QRCodeBlocks : MonoBehaviour
    {
        [SerializeField, TextArea] private string text = "https://github.com/guitarrapc/FeatherQR";
        [SerializeField] private QREccLevel eccLevel = QREccLevel.M;
        [Tooltip("The side of the symbol with its quiet zone, in world units.")]
        [SerializeField, Min(0.01f)] private float size = 3f;
        [Tooltip("How far the blocks stand out, in modules. 0 makes flat squares. Deep blocks seen at an angle hide the light modules beside them.")]
        [SerializeField, Range(0f, 4f)] private float depthInModules = 0.5f;
        [Tooltip("Scaled to the symbol with its quiet zone, and placed just behind the blocks.")]
        [SerializeField] private Transform backPlate;

        private Mesh _mesh;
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

        private void OnEnable() => Refresh();

        private void OnValidate() => _dirty = true;

        private void Update()
        {
            if (_dirty)
                Refresh();
        }

        private void OnDestroy()
        {
            if (_mesh == null)
                return;
            if (Application.isPlaying)
                Destroy(_mesh);
            else
                DestroyImmediate(_mesh);
        }

        public void Refresh()
        {
            _dirty = false;
            var symbol = QRCodeGenerator.Create(text, eccLevel);
            var moduleSize = size / symbol.Size;
            var mesh = symbol.ToMesh(moduleSize, depthInModules * moduleSize);
            mesh.hideFlags = HideFlags.DontSave;

            if (_mesh != null)
            {
                if (Application.isPlaying)
                    Destroy(_mesh);
                else
                    DestroyImmediate(_mesh);
            }
            _mesh = mesh;
            GetComponent<MeshFilter>().sharedMesh = mesh;

            if (backPlate != null)
            {
                backPlate.localPosition = new Vector3(0, 0, moduleSize * 0.05f);
                backPlate.localRotation = Quaternion.identity;
                backPlate.localScale = new Vector3(size, size, 1);
            }
        }
    }
}
