using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace FeatherQRSample
{
    /// <summary>
    /// The camera's panel: the picture with a viewfinder while <see cref="CameraReader"/> scans, then what it read with the part of the frame each symbol came from.
    /// Presentation only: the reader does the scan.
    /// </summary>
    public sealed class ScanPanel : MonoBehaviour
    {
        private const float Width = 720;
        private const float Height = 516;
        private const float ScreenWidth = 680;
        private const float ScreenHeight = 383;
        private const float Finder = 220;
        private const float RowHeight = 84;
        private const float RowGap = 8;

        private static readonly Color ScreenColor = new Color32(0x13, 0x18, 0x23, 0xFF);
        private static readonly Color Found = new Color32(0x3D, 0xC9, 0x8C, 0xFF);
        private static readonly Color Backdrop = new Color(0, 0, 0, 0.35f);

        private CameraReader _reader;
        private Text _heading;
        private Text _hint;
        private Text _status;
        private GameObject _viewfinder;
        private RectTransform _scanLine;
        private GameObject _strip;
        private Shot _stripShot;
        private Text _stripText;
        private GameObject _detail;
        private Shot _detailShot;
        private Image _chip;
        private Text _chipLabel;
        private Text _length;
        private Text _text;
        private Text _details;
        private GameObject _list;
        private Text _listTitle;
        private RectTransform _rows;
        private ScrollRect _scroll;
        private GameObject _problem;
        private Text _problemText;
        private Button _copy;
        private Text _copyLabel;
        private Button _again;
        private Text _againLabel;
        private Button _finish;
        private int _shown = -1;
        private readonly List<(CameraReader.ScanTarget Target, Button Button)> _modes = new List<(CameraReader.ScanTarget, Button)>();
        private float _copiedAt = float.NegativeInfinity;

        /// <summary>Builds the panel in the middle of <paramref name="parent"/>, around the reader's RawImage. <paramref name="done"/> closes it.</summary>
        public static ScanPanel Build(RectTransform parent, CameraReader reader, UnityAction done)
        {
            // A dark veil over the whole screen marks the scan mode, and takes the clicks meant for the gallery behind it.
            var veil = UiKit.Node("Camera panel", parent).Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4000, 4000)).gameObject.AddComponent<Image>();
            veil.color = new Color(0, 0, 0, 0.6f);
            var panel = veil.gameObject.AddComponent<ScanPanel>();
            var box = UiKit.Box("Card", veil.transform, new Color32(0x1E, 0x25, 0x34, 0xFF));
            panel._reader = reader;
            var rect = box.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(Width, Height));

            panel._heading = UiKit.Label("Heading", rect, "", 18, UiKit.Foreground, FontStyle.Bold);
            panel._heading.rectTransform.Place(new Vector2(0, 1), new Vector2(20, -16), new Vector2(200, 26));
            panel._hint = UiKit.Label("Hint", rect, "", 12, UiKit.Muted);
            panel._hint.rectTransform.Place(new Vector2(0, 1), new Vector2(20, -42), new Vector2(ScreenWidth, 18));
            var collect = UiKit.Switch(rect, "Collect", reader.Collect, on =>
            {
                reader.Collect = on;
                reader.Scan();
            });
            ((RectTransform)collect.transform).Place(new Vector2(0, 1), new Vector2(236, -14), new Vector2(120, 26));

            var screen = UiKit.Box("Screen", rect, ScreenColor).rectTransform.Place(new Vector2(0, 1), new Vector2(20, -68), new Vector2(ScreenWidth, ScreenHeight));
            reader.PreviewBounds = screen;
            var picture = (RectTransform)reader.transform;
            picture.SetParent(screen, false);
            picture.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(ScreenWidth, ScreenHeight));
            panel.BuildModes(rect);
            panel.BuildViewfinder(screen);
            panel.BuildStrip(screen);
            panel.BuildDetail(screen);
            panel.BuildList(screen);
            panel.BuildProblem(screen);

            panel._status = UiKit.Label("Status", rect, "", 12, UiKit.Muted, alignment: TextAnchor.MiddleLeft);
            panel._status.rectTransform.Place(new Vector2(0, 0), new Vector2(20, 14), new Vector2(ScreenWidth, 32));

            // From the right: Done, then Scan again or Finish, then Copy.
            var doneButton = UiKit.Button(rect, "Done", done);
            ((RectTransform)doneButton.transform).Place(new Vector2(1, 0), new Vector2(-20, 14), new Vector2(96, 32));
            panel._again = UiKit.Button(rect, "Scan again", reader.Scan);
            panel._againLabel = panel._again.GetComponentInChildren<Text>();
            Secondary(panel._again);
            ((RectTransform)panel._again.transform).Place(new Vector2(1, 0), new Vector2(-124, 14), new Vector2(116, 32));
            panel._finish = UiKit.Button(rect, "Finish", reader.Finish);
            Secondary(panel._finish);
            ((RectTransform)panel._finish.transform).Place(new Vector2(1, 0), new Vector2(-124, 14), new Vector2(116, 32));
            panel._copy = UiKit.Button(rect, "Copy", panel.Copy);
            panel._copyLabel = panel._copy.GetComponentInChildren<Text>();
            Secondary(panel._copy);
            ((RectTransform)panel._copy.transform).Place(new Vector2(1, 0), new Vector2(-248, 14), new Vector2(96, 32));
            return panel;
        }

        private static void Secondary(Button button) => ((Image)button.targetGraphic).color = UiKit.Field;

        // What to scan for, at the top right. Picking one starts a new scan.
        private void BuildModes(RectTransform panel)
        {
            var x = -20f;
            foreach (var (target, label, width) in new[]
            {
                (CameraReader.ScanTarget.RmQR, "rMQR", 64f),
                (CameraReader.ScanTarget.MicroQR, "Micro QR", 84f),
                (CameraReader.ScanTarget.StandardQR, "QR Code", 84f),
                (CameraReader.ScanTarget.All, "All", 52f),
            })
            {
                var button = UiKit.Button(panel, label, () =>
                {
                    _reader.Target = target;
                    _reader.Scan();
                    ShowModes();
                });
                button.GetComponentInChildren<Text>().fontSize = 13;
                ((RectTransform)button.transform).Place(new Vector2(1, 1), new Vector2(x, -14), new Vector2(width, 26));
                x -= width + 4;
                _modes.Add((target, button));
            }
            ShowModes();
        }

        private void ShowModes()
        {
            foreach (var (target, button) in _modes)
                ((Image)button.targetGraphic).color = target == _reader.Target ? UiKit.Accent : UiKit.Field;
        }

        // Four corners around the middle of the picture, and a line that sweeps between them while the reader looks.
        private void BuildViewfinder(RectTransform screen)
        {
            var finder = UiKit.Node("Viewfinder", screen).Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Finder, Finder));
            _viewfinder = finder.gameObject;
            const float arm = 34;
            const float thickness = 4;
            foreach (var corner in new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) })
            {
                UiKit.Box("Corner", finder, Color.white).rectTransform.Place(corner, Vector2.zero, new Vector2(arm, thickness));
                UiKit.Box("Corner", finder, Color.white).rectTransform.Place(corner, Vector2.zero, new Vector2(thickness, arm));
            }
            var line = UiKit.Box("Scan line", finder, new Color(Found.r, Found.g, Found.b, 0.8f));
            _scanLine = line.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Finder - 24, 3));
        }

        // While collecting: the count and the latest symbol, over the bottom of the picture.
        private void BuildStrip(RectTransform screen)
        {
            var strip = UiKit.Box("Collected", screen, new Color(0, 0, 0, 0.75f));
            strip.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(ScreenWidth - 20, 64));
            _strip = strip.gameObject;
            _stripShot = Shot.Build(strip.rectTransform, new Vector2(0, 0.5f), new Vector2(8, 0), 52);
            _stripText = UiKit.Label("Text", strip.rectTransform, "", 13, UiKit.Foreground, alignment: TextAnchor.MiddleLeft);
            _stripText.supportRichText = false;
            _stripText.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(70, 0), new Vector2(ScreenWidth - 110, 56));
        }

        // One symbol: the part of the frame it came from, and its text beside it.
        private void BuildDetail(RectTransform screen)
        {
            var detail = UiKit.Node("Result", screen);
            UiKit.Fill(detail);
            _detail = detail.gameObject;

            var mark = UiKit.Box("Mark", detail, Found);
            mark.rectTransform.Place(new Vector2(0, 1), new Vector2(20, -22), new Vector2(14, 14));
            UiKit.Label("Title", detail, "Read", 16, UiKit.Foreground, FontStyle.Bold, TextAnchor.MiddleLeft).rectTransform
                .Place(new Vector2(0, 1), new Vector2(42, -18), new Vector2(60, 22));
            _chip = UiKit.Box("Symbology", detail, Color.gray);
            _chipLabel = UiKit.Label("Label", _chip.transform, "", 12, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiKit.Fill(_chipLabel.rectTransform);
            _length = UiKit.Label("Length", detail, "", 12, UiKit.Muted, alignment: TextAnchor.MiddleRight);
            _length.rectTransform.Place(new Vector2(1, 1), new Vector2(-20, -18), new Vector2(200, 22));

            _detailShot = Shot.Build(detail, new Vector2(0, 1), new Vector2(20, -54), 250);
            UiKit.Label("Caption", detail, "What the decoder read: the frame in grey, around the symbol. The dot marks the symbol's top left.", 11, UiKit.Muted).rectTransform
                .Place(new Vector2(0, 1), new Vector2(20, -310), new Vector2(250, 40));

            var field = UiKit.Box("Text box", detail, UiKit.Field).rectTransform.Place(new Vector2(0, 1), new Vector2(290, -54), new Vector2(ScreenWidth - 310, 170));
            _text = UiKit.Label("Text", field, "", 20, UiKit.Foreground);
            _text.supportRichText = false;
            UiKit.Fill(_text.rectTransform);
            _text.rectTransform.offsetMin = new Vector2(16, 12);
            _text.rectTransform.offsetMax = new Vector2(-16, -12);
            _details = UiKit.Label("Details", detail, "", 13, UiKit.Muted);
            _details.rectTransform.Place(new Vector2(0, 1), new Vector2(290, -236), new Vector2(ScreenWidth - 310, 110));
        }

        // Two or more symbols: one row each, in a list that scrolls.
        private void BuildList(RectTransform screen)
        {
            var list = UiKit.Node("List", screen);
            UiKit.Fill(list);
            _list = list.gameObject;
            _listTitle = UiKit.Label("Title", list, "", 16, UiKit.Foreground, FontStyle.Bold, TextAnchor.MiddleLeft);
            _listTitle.rectTransform.Place(new Vector2(0, 1), new Vector2(20, -12), new Vector2(ScreenWidth - 40, 24));

            var view = UiKit.Node("View", list).Place(new Vector2(0, 1), new Vector2(12, -44), new Vector2(ScreenWidth - 24, ScreenHeight - 56));
            view.gameObject.AddComponent<RectMask2D>();
            // A clear image, so the wheel and drags over the gaps reach the scroll view.
            view.gameObject.AddComponent<Image>().color = Color.clear;
            _rows = UiKit.Node("Rows", view);
            _rows.anchorMin = new Vector2(0, 1);
            _rows.anchorMax = new Vector2(1, 1);
            _rows.pivot = new Vector2(0.5f, 1);
            _rows.sizeDelta = Vector2.zero;
            _scroll = view.gameObject.AddComponent<ScrollRect>();
            _scroll.viewport = view;
            _scroll.content = _rows;
            _scroll.horizontal = false;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _scroll.scrollSensitivity = 30;
        }

        private void BuildProblem(RectTransform screen)
        {
            var problem = UiKit.Node("Problem", screen);
            UiKit.Fill(problem);
            _problem = problem.gameObject;
            _problemText = UiKit.Label("Text", problem, "", 15, UiKit.Warning, alignment: TextAnchor.MiddleCenter);
            UiKit.Fill(_problemText.rectTransform, 40);
        }

        private void OnEnable() => _shown = -1;

        private void LateUpdate()
        {
            var state = _reader.State;
            var looking = state == CameraReader.ScanState.Starting || state == CameraReader.ScanState.Scanning;
            if (looking)
            {
                // The line sweeps down and up the viewfinder.
                var travel = (Finder - 20) / 2;
                _scanLine.anchoredPosition = new Vector2(0, travel - Mathf.PingPong(Time.unscaledTime * 120, 2 * travel));
            }
            if (_copiedAt > 0 && Time.unscaledTime - _copiedAt > 1.5f)
            {
                _copiedAt = float.NegativeInfinity;
                _copyLabel.text = _reader.Symbols.Length > 1 ? "Copy all" : "Copy";
            }
            if (_reader.Version == _shown)
                return;
            _shown = _reader.Version;

            var symbols = _reader.Symbols;
            var found = state == CameraReader.ScanState.Found;
            var collecting = looking && _reader.Collecting;
            _viewfinder.SetActive(looking);
            _strip.SetActive(collecting && symbols.Length > 0);
            _detail.SetActive(found && symbols.Length == 1);
            _list.SetActive(found && symbols.Length > 1);
            _problem.SetActive(!looking && !found);
            _copy.gameObject.SetActive(found);
            _copyLabel.text = symbols.Length > 1 ? "Copy all" : "Copy";
            _again.gameObject.SetActive(!looking);
            _againLabel.text = found ? "Scan again" : "Try again";
            _finish.gameObject.SetActive(collecting);
            _status.text = _reader.Status;
            // The status line stops short of the buttons on its right.
            _status.rectTransform.sizeDelta = new Vector2(found ? ScreenWidth - 360 : collecting ? ScreenWidth - 250 : looking ? ScreenWidth - 120 : ScreenWidth - 250, 32);

            if (looking)
            {
                _heading.text = collecting ? "Collect codes" : "Scan a code";
                _hint.text = collecting
                    ? $"Hold up {Plural(_reader.Target)} one after another. Each new one is added, and repeats are skipped."
                    : $"Hold {CameraReader.NameOf(_reader.Target)} up to the camera. Each frame is decoded on a worker thread.";
                if (collecting && symbols.Length > 0)
                    ShowStrip(symbols);
            }
            else if (found)
            {
                _heading.text = "Scanned";
                _hint.text = symbols.Length == 1 ? "Check the text, then scan again or finish with Done." : "Check the list, then scan again or finish with Done.";
                if (symbols.Length == 1)
                    ShowDetail(symbols[0]);
                else
                    ShowList(symbols);
            }
            else
            {
                _heading.text = "Camera";
                _hint.text = "The scan stopped.";
                _problemText.text = _reader.Status;
                _problemText.color = state == CameraReader.ScanState.Stopped ? UiKit.Muted : UiKit.Warning;
                _status.text = "";
            }
        }

        private static string Plural(CameraReader.ScanTarget target)
            => target switch
            {
                CameraReader.ScanTarget.StandardQR => "QR Codes",
                CameraReader.ScanTarget.MicroQR => "Micro QRs",
                CameraReader.ScanTarget.RmQR => "rMQRs",
                _ => "QR Codes, Micro QRs and rMQRs",
            };

        private void ShowStrip(ScannedSymbol[] symbols)
        {
            var latest = symbols[symbols.Length - 1];
            _stripShot.Show(latest);
            var count = symbols.Length == 1 ? "1 symbol" : $"{symbols.Length} symbols";
            _stripText.text = $"{count} so far. Latest, {SymbolOverlay.NameOf(latest.Symbology)}:\n{FirstLine(latest.Text)}";
        }

        private void ShowDetail(ScannedSymbol symbol)
        {
            _chip.color = SymbolOverlay.ColorOf(symbol.Symbology);
            _chipLabel.text = SymbolOverlay.NameOf(symbol.Symbology);
            _chip.rectTransform.Place(new Vector2(0, 1), new Vector2(106, -19), new Vector2(_chipLabel.preferredWidth + 16, 20));
            _length.text = symbol.Text.Length == 1 ? "1 character" : $"{symbol.Text.Length} characters";
            _text.text = symbol.Text;
            _detailShot.Show(symbol);
            _details.text = $"{symbol.Version}, {symbol.Columns} modules across, {symbol.Ecc}\n"
                + $"{symbol.Width:F0} px wide in a {symbol.FrameWidth}x{symbol.FrameHeight} frame\n"
                + $"{symbol.PixelsPerModule:F1} px per module\n"
                + Errors(symbol.ErrorsCorrected);
        }

        private void ShowList(ScannedSymbol[] symbols)
        {
            _listTitle.text = $"Read {symbols.Length} symbols";
            foreach (Transform row in _rows)
                Destroy(row.gameObject);
            for (var i = 0; i < symbols.Length; i++)
                BuildRow(symbols[i], i);
            _rows.sizeDelta = new Vector2(0, symbols.Length * (RowHeight + RowGap) - RowGap);
            _scroll.verticalNormalizedPosition = 1;
        }

        private void BuildRow(ScannedSymbol symbol, int index)
        {
            var row = UiKit.Box("Row", _rows, UiKit.Field).rectTransform;
            row.anchorMin = new Vector2(0, 1);
            row.anchorMax = new Vector2(1, 1);
            row.pivot = new Vector2(0.5f, 1);
            row.anchoredPosition = new Vector2(0, -index * (RowHeight + RowGap));
            row.sizeDelta = new Vector2(0, RowHeight);

            Shot.Build(row, new Vector2(0, 0.5f), new Vector2(6, 0), RowHeight - 12).Show(symbol);
            var chip = UiKit.Box("Symbology", row, SymbolOverlay.ColorOf(symbol.Symbology));
            var chipLabel = UiKit.Label("Label", chip.transform, SymbolOverlay.NameOf(symbol.Symbology), 12, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            UiKit.Fill(chipLabel.rectTransform);
            chip.rectTransform.Place(new Vector2(0, 1), new Vector2(RowHeight + 6, -8), new Vector2(chipLabel.preferredWidth + 16, 20));
            var text = UiKit.Label("Text", row, FirstLine(symbol.Text), 15, UiKit.Foreground, alignment: TextAnchor.MiddleLeft);
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.rectTransform.Place(new Vector2(0, 1), new Vector2(RowHeight + 6, -30), new Vector2(ScreenWidth - 24 - RowHeight - 20, 22));
            UiKit.Label("Details", row, $"{symbol.Version} · {symbol.Ecc} · {symbol.Width:F0} px wide · {symbol.PixelsPerModule:F1} px per module · {Errors(symbol.ErrorsCorrected)}", 11, UiKit.Muted, alignment: TextAnchor.MiddleLeft)
                .rectTransform.Place(new Vector2(0, 1), new Vector2(RowHeight + 6, -56), new Vector2(ScreenWidth - 24 - RowHeight - 20, 18));
        }

        private static string Errors(int count)
            => count == 0 ? "no errors corrected" : count == 1 ? "1 error corrected" : $"{count} errors corrected";

        private static string FirstLine(string text)
        {
            var end = text.IndexOfAny(new[] { '\r', '\n' });
            return end < 0 ? text : text.Substring(0, end) + " ...";
        }

        private void Copy()
        {
            var symbols = _reader.Symbols;
            if (symbols.Length == 0)
                return;
            var texts = new string[symbols.Length];
            for (var i = 0; i < symbols.Length; i++)
                texts[i] = symbols[i].Text;
            GUIUtility.systemCopyBuffer = string.Join("\n", texts);
            _copyLabel.text = "Copied";
            _copiedAt = Time.unscaledTime;
        }

        // The part of the frame a symbol came from, fitted in a square box, with its corners outlined.
        private sealed class Shot
        {
            private RawImage _image;
            private CornerMarks _marks;
            private float _size;

            public static Shot Build(RectTransform parent, Vector2 corner, Vector2 position, float size)
            {
                var box = UiKit.Box("Picture", parent, Backdrop).rectTransform.Place(corner, position, new Vector2(size, size));
                var image = UiKit.Node("Frame", box).Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size)).gameObject.AddComponent<RawImage>();
                image.raycastTarget = false;
                var marks = UiKit.Node("Corners", image.transform).gameObject.AddComponent<CornerMarks>();
                UiKit.Fill(marks.rectTransform);
                return new Shot { _image = image, _marks = marks, _size = size };
            }

            public void Show(ScannedSymbol symbol)
            {
                var picture = symbol.Picture;
                _image.enabled = picture != null;
                _marks.enabled = picture != null;
                if (picture == null)
                    return;
                var scale = _size / Mathf.Max(picture.width, picture.height);
                _image.texture = picture;
                _image.rectTransform.sizeDelta = new Vector2(picture.width * scale, picture.height * scale);
                _marks.Show(symbol.PictureCorners, SymbolOverlay.ColorOf(symbol.Symbology));
            }
        }
    }
}
