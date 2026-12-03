using FeatherQR;
using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// A symbol on show in the gallery: what draws it, and a line about it.
    /// Put it next to a <see cref="QRCodeView"/> or <see cref="QRCodeBlocks"/>, which hold the symbol's text.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Exhibit : MonoBehaviour
    {
        public enum Stage
        {
            /// <summary>A RawImage, moved into the card.</summary>
            Canvas,
            /// <summary>An object in the scene, filmed by a camera of its own into a RenderTexture that the card shows.</summary>
            World,
            /// <summary>A UI Toolkit element, placed over the card.</summary>
            Toolkit,
        }

        [SerializeField] private int order;
        [SerializeField] private Stage stage;
        [Tooltip("How the symbol is drawn, such as uGUI RawImage.")]
        [SerializeField] private string technique = "";
        [SerializeField, TextArea] private string description = "";
        [Tooltip("For the World stage: an orthographic camera, for a flat 2D object.")]
        [SerializeField] private bool orthographic;
        [Tooltip("The card takes text from the viewer and writes it into the symbol.")]
        [SerializeField] private bool editable;

        public int Order => order;
        public Stage Placement => stage;
        public string Technique => technique;
        public string Description => description;
        public bool Orthographic => orthographic;
        public bool Editable => editable;

        public QRCodeView View => GetComponent<QRCodeView>();

        public Symbology Symbology => TryGetComponent<QRCodeView>(out var view) ? ScreenReader.ToSymbology(view.Symbology) : Symbology.StandardQR;

        public string Text => TryGetComponent<QRCodeView>(out var view) ? view.Text : TryGetComponent<QRCodeBlocks>(out var blocks) ? blocks.Text : "";
    }
}
