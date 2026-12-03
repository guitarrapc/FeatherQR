using System;
using System.Linq;
using FeatherQR;
using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// One symbol a camera scan read: its text, what the decoder reported about it, and the part of the frame it was read from.
    /// The picture is the frame's luminance, the grey image the decoder saw, before any turn for display.
    /// </summary>
    public sealed class ScannedSymbol
    {
        private byte[] _crop;
        private int _cropWidth;
        private int _cropHeight;

        private ScannedSymbol(Symbology symbology, string text, string version, int columns, string ecc, int errorsCorrected, SymbolCorners corners)
        {
            Symbology = symbology;
            Text = text;
            Version = version;
            Columns = columns;
            Ecc = ecc;
            ErrorsCorrected = errorsCorrected;
            Corners = corners;
        }

        public Symbology Symbology { get; }
        public string Text { get; }

        /// <summary>The version, such as "Version 3", "M2" or "R7x43".</summary>
        public string Version { get; }

        /// <summary>Modules across the symbol, without the quiet zone.</summary>
        public int Columns { get; }

        public string Ecc { get; }
        public int ErrorsCorrected { get; }

        /// <summary>The symbol's corners in the frame, in pixels, rows from the top.</summary>
        public SymbolCorners Corners { get; }

        public int FrameWidth { get; private set; }
        public int FrameHeight { get; private set; }

        /// <summary>The symbol's width in the frame, in pixels: the mean of its top and bottom edges.</summary>
        public float Width => Corners.IsEmpty ? 0 : (Distance(Corners.TopLeft, Corners.TopRight) + Distance(Corners.BottomLeft, Corners.BottomRight)) / 2;

        public float PixelsPerModule => Columns == 0 ? 0 : Width / Columns;

        /// <summary>The part of the frame around the symbol, grey. Null before <see cref="MakePicture"/> and after <see cref="Release"/>.</summary>
        public Texture2D Picture { get; private set; }

        /// <summary>The corners in <see cref="Picture"/>, 0 to 1 from its bottom left: top left, top right, bottom right, bottom left.</summary>
        public Vector2[] PictureCorners { get; private set; } = Array.Empty<Vector2>();

        public static ScannedSymbol From(QRCodeDecodeResult result)
            => new ScannedSymbol(Symbology.StandardQR, result.Text, $"Version {result.Info.Version}", 17 + 4 * result.Info.Version, $"ECC {result.Info.EccLevel}", result.Info.ErrorsCorrected, result.Info.Corners);

        public static ScannedSymbol From(MicroQRCodeDecodeResult result)
        {
            var ecc = result.Info.EccLevel == MicroQREccLevel.ErrorDetectionOnly ? "error detection only" : $"ECC {result.Info.EccLevel}";
            return new ScannedSymbol(Symbology.MicroQR, result.Text, result.Info.Version.ToString(), 9 + 2 * (int)result.Info.Version, ecc, result.Info.ErrorsCorrected, result.Info.Corners);
        }

        public static ScannedSymbol From(RmQRCodeDecodeResult result)
        {
            // The name holds the size in modules, such as R7x43: 7 rows, 43 columns.
            var name = result.Info.Version.ToString();
            var columns = int.Parse(name.Substring(name.IndexOf('x') + 1));
            return new ScannedSymbol(Symbology.RmQR, result.Text, name, columns, $"ECC {result.Info.EccLevel}", result.Info.ErrorsCorrected, result.Info.Corners);
        }

        public static ScannedSymbol From(SymbolDecodeResult result)
            => result.Symbology switch
            {
                Symbology.MicroQR => From(result.MicroQR),
                Symbology.RmQR => From(result.RmQR),
                _ => From(result.StandardQR),
            };

        /// <summary>Copies the symbol and a margin around it out of the frame. It touches no Unity object, so a worker thread can run it.</summary>
        public void CopyCrop(byte[] luminance, int width, int height)
        {
            FrameWidth = width;
            FrameHeight = height;
            var c = Corners;
            float left = 0, top = 0, right = width, bottom = height;
            if (!c.IsEmpty)
            {
                left = Mathf.Min(Mathf.Min(c.TopLeft.X, c.TopRight.X), Mathf.Min(c.BottomLeft.X, c.BottomRight.X));
                right = Mathf.Max(Mathf.Max(c.TopLeft.X, c.TopRight.X), Mathf.Max(c.BottomLeft.X, c.BottomRight.X));
                top = Mathf.Min(Mathf.Min(c.TopLeft.Y, c.TopRight.Y), Mathf.Min(c.BottomLeft.Y, c.BottomRight.Y));
                bottom = Mathf.Max(Mathf.Max(c.TopLeft.Y, c.TopRight.Y), Mathf.Max(c.BottomLeft.Y, c.BottomRight.Y));
                // A margin shows the quiet zone and what stood around the symbol.
                var margin = Mathf.Max(right - left, bottom - top) * 0.25f + 4;
                left -= margin;
                top -= margin;
                right += margin;
                bottom += margin;
            }
            var x0 = Mathf.Clamp(Mathf.FloorToInt(left), 0, width - 1);
            var y0 = Mathf.Clamp(Mathf.FloorToInt(top), 0, height - 1);
            _cropWidth = Mathf.Clamp(Mathf.CeilToInt(right), x0 + 1, width) - x0;
            _cropHeight = Mathf.Clamp(Mathf.CeilToInt(bottom), y0 + 1, height) - y0;

            // Grey RGB, bottom row first as a texture keeps it.
            _crop = new byte[_cropWidth * _cropHeight * 3];
            for (var y = 0; y < _cropHeight; y++)
            {
                var source = (y0 + y) * width + x0;
                var target = (_cropHeight - 1 - y) * _cropWidth * 3;
                for (var x = 0; x < _cropWidth; x++)
                {
                    var value = luminance[source + x];
                    _crop[target++] = value;
                    _crop[target++] = value;
                    _crop[target++] = value;
                }
            }
            if (!c.IsEmpty)
                PictureCorners = new[] { c.TopLeft, c.TopRight, c.BottomRight, c.BottomLeft }
                    .Select(p => new Vector2((p.X - x0) / _cropWidth, 1 - (p.Y - y0) / _cropHeight)).ToArray();
        }

        /// <summary>Turns the copied crop into <see cref="Picture"/>. Call it on the main thread.</summary>
        public void MakePicture()
        {
            if (_crop == null)
                return;
            Picture = new Texture2D(_cropWidth, _cropHeight, TextureFormat.RGB24, mipChain: false)
            {
                name = $"Scanned {Symbology}",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            Picture.LoadRawTextureData(_crop);
            Picture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
            _crop = null;
        }

        public void Release()
        {
            if (Picture != null)
                UnityEngine.Object.Destroy(Picture);
            Picture = null;
        }

        private static float Distance(ImagePoint a, ImagePoint b) => Vector2.Distance(new Vector2(a.X, a.Y), new Vector2(b.X, b.Y));
    }
}
