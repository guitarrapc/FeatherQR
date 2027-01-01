#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

// Draws the README's benchmark charts, assets/benchmark_*.svg, from FeatherQR.Benchmark's reports. Run from the repository root:
//
//   cd src/FeatherQR.Benchmark
//   dotnet run -c Release -- --filter "SimpleCorpus*" "SimpleEncode*" "SimpleDecode*" "*EncodeEndToEnd*" "*DecodeEndToEnd*" "ImageOutputByPackage*"
//   cd ../..
//   dotnet run tools/benchmark_charts.cs -- src/FeatherQR.Benchmark/BenchmarkDotNet.Artifacts/results assets "2027-01-01, FeatherQR 2.0.0 at 54d6c82"
//
// The last argument is what was measured. The CPU and the runtime come from the reports, and the compared libraries' versions from
// Directory.Packages.props.
// A row without a label below stops the tool, so a renamed or added benchmark is not left out of its chart.

if (args.Length != 3)
{
    Console.Error.WriteLine("usage: benchmark_charts.cs <results-folder> <output-folder> <what-was-measured>");
    return 2;
}
var (results, output, measured) = (args[0], args[1], args[2]);

const string Libraries = "CodeGlyphX;Net.Codecrete.QrCodeGenerator;QRCoder;ZXing.Net";
var props = File.ReadAllText("Directory.Packages.props");
var versions = Libraries.Split(';').ToDictionary(x => x, x => Regex.Match(props, $"Include=\"{Regex.Escape(x)}\" Version=\"([^\"]+)\"").Groups[1].Value);
string Compared(params string[] names) => "Compared with " + string.Join(", ", names.Select(n => $"{n} {versions[n]}")) + ".";

const string Axis = "The axes are linear from 0, and each panel has its own.";
const string Ratio = "Bars show the mean time and the allocated memory, with ratios to FeatherQR in parentheses. ";

(string Key, string Title)[] ranges =
[
    ("V1To4", "Versions 1–4"), ("V5To11", "Versions 5–11"), ("V12To27", "Versions 12–27"), ("V28To40", "Versions 28–40"), ("All", "All versions"),
];
(string Key, string Title)[] payloads =
[
    ("Number", "Numeric, 40 digits, version 1-L"), ("Alphanumeric", "Alphanumeric, 34 characters, version 2-L"), ("Url", "URL, 48 characters, version 3-L"),
    ("Unicode", "Text in several scripts, version 4-L"), ("Wifi", "Wi-Fi settings, 44 characters, version 3-L"),
];

// Comparisons with other libraries

Write("SimpleCorpusEncode", "simplecorpus_encode", "Time and memory to encode one Standard QR code, averaged over a corpus",
    [Compared("Net.Codecrete.QrCodeGenerator", "QRCoder", "CodeGlyphX", "ZXing.Net"), "The corpus is everyday text at every error correction level, grouped by the version FeatherQR selects.", "Single mode encodes each text in one mode instead of mixing modes.", Ratio + Axis],
    r => ranges.Select(g => Panel(g.Title, r.Where(x => x["Range"] == g.Key), x => Library(x, "_Encode"), "Mean/code", "Alloc/code")));

Write("SimpleCorpusDecode", "simplecorpus_decode", "Time and memory to decode one Standard QR code, averaged over a corpus",
    [Compared("CodeGlyphX", "ZXing.Net"), "The corpus is everyday text at every error correction level, grouped by the version FeatherQR selects.", Ratio + Axis],
    r => new[] { ("_ImageDecode", "Decode an image"), ("_MatrixDecode", "Decode a module matrix") }.SelectMany(o => ranges.Select(g =>
        Panel($"{o.Item2}, {Lower(g.Title)}", r.Where(x => x["Range"] == g.Key && x.Method.Contains(o.Item1)), x => Library(x, o.Item1), "Mean/code", "Alloc/code"))));

// The top of the README shows only the whole corpus.
Write("SimpleCorpusEncode", "overview_encode", "Time and memory to encode one Standard QR code",
    [Compared("Net.Codecrete.QrCodeGenerator", "QRCoder", "CodeGlyphX", "ZXing.Net"), "Averaged over a corpus of everyday text at every error correction level.", Ratio.Trim()],
    r => [Panel("Encode a text", r, x => Library(x, "_Encode"), "Mean/code", "Alloc/code")], x => x["Range"] == "All" && x.Method != "FeatherQR_Single_Encode");

Write("SimpleCorpusDecode", "overview_decode", "Time and memory to decode one Standard QR code",
    [Compared("CodeGlyphX", "ZXing.Net"), "Averaged over a corpus of everyday text at every error correction level.", Ratio.Trim()],
    r => new[] { ("_ImageDecode", "Decode an image"), ("_MatrixDecode", "Decode a module matrix") }.Select(o =>
        Panel(o.Item2, r.Where(x => x.Method.Contains(o.Item1)), x => Library(x, o.Item1), "Mean/code", "Alloc/code")), x => x["Range"] == "All");

Write("SimpleEncode", "simpleencode", "Time and memory to encode one Standard QR code, by payload",
    [Compared("Net.Codecrete.QrCodeGenerator", "QRCoder", "CodeGlyphX", "ZXing.Net"), Ratio + Axis],
    r => payloads.Select(p => Panel(p.Title, r.Where(x => x.Method.Contains($"_{p.Key}_")), x => Library(x, $"_{p.Key}_Encode"))));

Write("SimpleDecode", "simpledecode", "Time and memory to decode one Standard QR code, by payload",
    [Compared("CodeGlyphX", "ZXing.Net"), Ratio + Axis],
    r => new[] { ("ImageDecode", "Decode an image"), ("MatrixDecode", "Decode a module matrix") }.SelectMany(o => payloads.Select(p =>
        Panel($"{o.Item2}: {Lower(p.Title)}", r.Where(x => x.Method.EndsWith($"_{p.Key}_{o.Item1}")), x => Library(x, $"_{p.Key}_{o.Item1}")))));

// FeatherQR by symbology

Dictionary<string, string> standard = new()
{
    ["QR_Numeric_V1_L"] = "Numeric, 10 digits, 1-L",
    ["QR_Numeric_V40_L"] = "Numeric, 7,089 digits, 40-L",
    ["QR_Alphanumeric_V1_M"] = "Alphanumeric, 16 chars, 1-M",
    ["QR_Alphanumeric_V10_M"] = "Alphanumeric, 300 chars, 10-M",
    ["QR_Alphanumeric_V40_L"] = "Alphanumeric, 4,296 chars, 40-L",
    ["QR_Byte_Url_V6_M"] = "Byte, 87-char URL, 6-M",
    // The benchmark's names keep versions 20 and 40, but the texts fit one version lower.
    ["QR_Byte_V20_M"] = "Byte, 620 chars, 19-M",
    ["QR_Byte_V40_L"] = "Byte, 2,900 chars, 40-L",
    ["QR_Byte_V40_H"] = "Byte, 1,200 chars, 39-H",
    ["QR_Kanji_V6_M"] = "Kanji, 65 chars, 6-M",
    ["QR_Kanji_Long_V15_L"] = "Kanji, 320 chars, 15-L",
    ["QR_Numeric_V1_L_Corrected"] = "Numeric, 10 digits, 1-L, damaged",
    ["QR_Byte_V40_H_Corrected"] = "Byte, 1,200 chars, 39-H, damaged",
    ["Image_Byte_Url_V6_M"] = "Image, 87-char URL, 6-M",
};
Dictionary<string, string> micro = new()
{
    ["MicroQR_Numeric_M2"] = "Numeric, 10 digits, M2-L",
    ["MicroQR_Alphanumeric_M3"] = "Alphanumeric, 14 chars, M3-L",
    ["MicroQR_Byte_M4"] = "Byte, 13 chars, M4-M",
    ["MicroQR_Kanji_M4"] = "Kanji, 8 chars, M4-M",
    ["MicroQR_Numeric_M2_Corrected"] = "Numeric, 10 digits, M2-L, damaged",
    ["MicroQR_Byte_M4_Corrected"] = "Byte, 13 chars, M4-M, damaged",
};
Dictionary<string, string> rectangular = new()
{
    ["RmQR_Numeric_R11x27"] = "Numeric, 12 digits, R11x27-M",
    ["RmQR_Alphanumeric_R15x43"] = "Alphanumeric, 43 chars, R15x43-M",
    ["RmQR_Byte_R17x139"] = "Byte, 150 chars, R17x139-M",
    ["RmQR_Latin1Eci_R15x139"] = "ISO-8859-1, 112 chars, R15x139-M",
    ["RmQR_Utf8Eci_R13x139"] = "UTF-8, 40 chars, R13x139-M",
    ["RmQR_Kanji_R17x139"] = "Kanji, 92 chars, R17x139-M",
    ["RmQR_Numeric_R11x27_Corrected"] = "Numeric, R11x27-M, damaged",
    ["RmQR_Byte_R17x139_Corrected"] = "Byte, R17x139-M, damaged",
};
WriteSymbology("QRCode", "standardqr", "Standard QR", "QRCodeData", standard);
WriteSymbology("MicroQR", "microqr", "Micro QR", "MicroQRCodeData", micro);
WriteSymbology("RmQR", "rmqr", "rMQR", "RmQRCodeData", rectangular);

// FeatherQR's packages

Write("ImageOutputByPackage", "image_output_by_package", "Time and memory to write the same 512 × 512 image from each package",
    ["The symbol is made beforehand. Styled images have circle modules and circle finder patterns.",
        "Allocated counts managed memory only, so SkiaSharp's native memory is not in it.", Ratio + Axis],
    r => new[] { ("Png", "PNG"), ("PngStyled", "Styled PNG"), ("Svg", "SVG"), ("SvgStyled", "Styled SVG"), ("Pixels", "Pixels of an SKBitmap") }
        .SelectMany(k => new[] { "V2", "V40" }.Select(v => Panel($"{k.Item2}, version {v[1..]}",
            r.Where(x => Regex.IsMatch(x.Method, k.Item1 == "Pixels" ? $"_(Pixels|PixelsViaBuffer|Bitmap)_{v}$" : $"_{k.Item1}_{v}$")),
            x => x.Method.StartsWith("FeatherQR.SkiaSharp_") ? "FeatherQR.SkiaSharp" : x.Method.Contains("ViaBuffer") ? "FeatherQR, copied from a buffer" : "FeatherQR"))));
return 0;

void WriteSymbology(string prefix, string file, string symbology, string type, Dictionary<string, string> labels)
{
    foreach (var (operation, title, first, lines) in new[]
    {
        ("Encode", $"Time and memory to encode one {symbology} code with FeatherQR", $"Create returns {type}", new[] { "Each label ends with the version and the error correction level.", Axis }),
        ("Decode", $"Time and memory to decode one {symbology} code with FeatherQR", "TryDecode returns a string", new[] { (symbology == "Standard QR" ? "Module matrices without a quiet zone, except the image. " : "Module matrices without a quiet zone. ") + "A damaged symbol has flipped modules that error correction restores.", Axis }),
    })
    {
        var groups = new[] { ("", first), ("Span", "Into the caller's buffer"), ("Boost", "BoostEccLevel, which raises the level when it fits"), ("Pinned", "Version named by the caller") };
        Write($"{prefix}{operation}EndToEnd", $"{file}_{operation.ToLowerInvariant()}", title, lines, r => groups
            .Select(g => Panel(g.Item2, r.Where(x => Variant(x) == g.Item1), x => labels[Regex.Replace(x.Method, @"_?(Encode|Decode)( \(\w+\))?$", "")], ratio: false))
            .Where(p => p.Bars.Length > 0));
    }
}

static string Variant(Row row) => Regex.Match(row.Method, @"\((\w+)\)$").Groups[1].Value;

static string Lower(string title) => title.StartsWith("URL") || title.StartsWith("Wi-Fi") ? title : char.ToLowerInvariant(title[0]) + title[1..];

static string Library(Row row, string suffix) => row.Method.Replace(suffix, "|") switch
{
    "FeatherQR|" => "FeatherQR",
    "FeatherQR|Span" => "FeatherQR, caller's buffer",
    "FeatherQR_Single|" => "FeatherQR, single mode",
    "NetCodecreteQrCodeGenerator|" => "Net.Codecrete.QrCodeGenerator",
    "QRCoder|" => "QRCoder",
    "CodeGlyphX|" => "CodeGlyphX",
    "ZXing|" => "ZXing.Net",
    _ => throw new InvalidOperationException($"No label for {row.Method}."),
};

// FeatherQR's bars come first in the report's order, then the others from the fastest.
static Panel Panel(string title, IEnumerable<Row> rows, Func<Row, string> label, string time = "Mean", string allocated = "Allocated", bool ratio = true)
{
    var bars = rows.Select(r => new Bar(label(r), Nanoseconds(r[time]), Bytes(r[allocated]), r.Method)).ToArray();
    var baseline = ratio ? bars.Single(b => b.Label == "FeatherQR") : null;
    return new Panel(title, baseline, [.. bars.Where(b => b.IsOwn(ratio)).OrderBy(b => b.Label == "FeatherQR" ? 0 : 1), .. bars.Where(b => !b.IsOwn(ratio)).OrderBy(b => b.Time)]);
}

static long Bytes(string text) => text is "-" ? 0 : long.Parse(text.Split(' ')[0].Replace(",", ""), CultureInfo.InvariantCulture);

static double Nanoseconds(string text)
{
    var parts = text.Split(' ');
    return double.Parse(parts[0], CultureInfo.InvariantCulture) * parts[1] switch
    {
        "ns" => 1,
        "us" or "μs" => 1_000,
        "ms" => 1_000_000,
        _ => throw new InvalidOperationException($"Unknown unit in {text}."),
    };
}

void Write(string benchmark, string file, string title, string[] lines, Func<Row[], IEnumerable<Panel>> draw, Func<Row, bool>? only = null)
{
    var report = File.ReadAllLines(Path.Combine(results, benchmark + "-report-default.md"));
    var cpu = Regex.Match(report.First(x => x.Contains("logical and")), @"^(.+?) \d+\.\d+GHz").Groups[1].Value;
    var runtime = Regex.Match(report.First(x => x.TrimStart().StartsWith("ShortRun")), @"\.NET [\d.]+").Value;
    var table = report.Where(x => x.Contains(" | ") || x.TrimEnd().EndsWith('|')).Select(x => x.Split('|').Select(c => c.Trim().Trim('*', '\'')).ToArray()).ToArray();
    var rows = table.Skip(2).Where(c => c[0].Length > 0).Select(c => new Row(table[0], c)).Where(only ?? (_ => true)).ToArray();
    var panels = draw(rows).ToArray();

    var drawn = panels.SelectMany(p => p.Bars).Count();
    if (drawn != rows.Length)
    {
        throw new InvalidOperationException($"{benchmark} has {rows.Length} rows, and its chart {drawn} bars.");
    }
    var path = Path.Combine(output, $"benchmark_{file}.svg");
    File.WriteAllText(path, Svg.Draw(title, [$"{measured}, {cpu}, {runtime}", .. lines], panels));
    Console.WriteLine($"{path}: {panels.Length} panels, {drawn} bars");
}

sealed class Row(string[] header, string[] cells)
{
    public string Method => cells[0];

    public string this[string column] => cells[Array.IndexOf(header, column)];
}

// Baseline is the bar the ratios are against, and null draws none.
sealed record Panel(string Title, Bar? Baseline, Bar[] Bars);

sealed record Bar(string Label, double Time, long Allocated, string Method)
{
    public bool IsOwn(bool compared) => !compared || (Label.StartsWith("FeatherQR") && Label != "FeatherQR.SkiaSharp");
}

// The look follows tools/CrossLanguageBenchmark/charts.cs, whose charts the README shows too.
static class Svg
{
    const int Width = 820;
    const int Margin = 16;
    const int RowHeight = 22;
    const int TimeX = 216;
    const int TimeWidth = 200;
    const int AllocatedX = 536;
    const int AllocatedWidth = 170;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    const string Style = """
        <style>
        text{font-family:-apple-system,BlinkMacSystemFont,"Segoe UI","Noto Sans",Helvetica,Arial,sans-serif;font-size:12px;fill:#1f2328}
        .bg{fill:#ffffff}.mu{fill:#59636e}.h1{font-size:15px;font-weight:600}.h2{font-size:13px;font-weight:600}.b{font-weight:600}.s{font-size:11px}
        .gr{stroke:#d1d9e0;stroke-width:1}.base{fill:#257de0}.oth{fill:#8c959f}
        @media (prefers-color-scheme:dark){
        text{fill:#f0f6fc}.bg{fill:#0d1117}.mu{fill:#9198a1}.gr{stroke:#3d444d}.base{fill:#338ced}
        }
        </style>
        """;

    public static string Draw(string title, string[] lines, Panel[] panels)
    {
        var body = new StringBuilder();
        var y = 30;
        Text(body, Margin, y, title, "h1");
        y += 4;
        foreach (var line in lines)
        {
            y += 16;
            Text(body, Margin, y, line, "mu s");
        }
        y += 12;
        foreach (var panel in panels)
        {
            y = Draw(body, y, panel);
        }
        var height = y + Margin;
        return $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="{Width}" height="{height}" viewBox="0 0 {Width} {height}">
            {Style}
            <rect class="bg" width="{Width}" height="{height}"/>
            {body.ToString().TrimEnd('\n')}
            </svg>

            """.ReplaceLineEndings("\n");
    }

    static int Draw(StringBuilder body, int y, Panel panel)
    {
        y += 30;
        Text(body, Margin, y, panel.Title, "h2");
        y += 16;
        Text(body, TimeX, y, "Time", "mu s");
        Text(body, AllocatedX, y, "Allocated", "mu s");
        y += 6;
        var longest = panel.Bars.Max(b => b.Time);
        var (timeUnit, ns) = longest >= 1_000_000 ? ("ms", 1_000_000d) : longest >= 1_000 ? ("µs", 1_000d) : ("ns", 1d);
        var largest = panel.Bars.Max(b => b.Allocated);
        var (sizeUnit, bytes) = largest >= 1024 * 1024 ? ("MB", 1024d * 1024) : largest >= 1024 ? ("KB", 1024d) : ("B", 1d);
        DrawColumn(body, y, panel, TimeX, TimeWidth, b => b.Time, ns, timeUnit, Duration);
        DrawColumn(body, y, panel, AllocatedX, AllocatedWidth, b => b.Allocated, bytes, sizeUnit, Size);
        foreach (var bar in panel.Bars)
        {
            Text(body, Margin, y + RowHeight / 2 + 6, bar.Label, panel.Baseline is not null && bar.IsOwn(true) ? "b" : null);
            y += RowHeight;
        }
        return y + 18;
    }

    static void DrawColumn(StringBuilder body, int y, Panel panel, int left, int columnWidth, Func<Bar, double> value, double scale, string unit, Func<double, string> format)
    {
        var bottom = y + panel.Bars.Length * RowHeight + 4;
        var largest = panel.Bars.Max(value) / scale;
        // A column of zeros has no scale to show.
        var step = largest > 0 ? NiceStep(largest / 4) : 1;
        var axisMax = largest > 0 ? Math.Ceiling(largest / step) * step : 0;
        for (var tick = 0d; tick <= axisMax + step / 2; tick += step)
        {
            var x = left + (axisMax > 0 ? tick / axisMax * columnWidth : 0);
            body.Append(Inv, $"""<line class="gr" x1="{x:0.#}" y1="{y}" x2="{x:0.#}" y2="{bottom}"/>""").Append('\n');
            Text(body, x, bottom + 14, $"{tick.ToString("0.##", Inv)} {unit}", "mu s", "middle");
            if (axisMax is 0)
            {
                break;
            }
        }
        foreach (var bar in panel.Bars)
        {
            var middle = y + RowHeight / 2 + 2;
            var own = bar.IsOwn(panel.Baseline is not null);
            var width = 0d;
            if (value(bar) > 0)
            {
                width = Math.Max(1, value(bar) / scale / axisMax * columnWidth);
                body.Append(Inv, $"""<rect class="{(own ? "base" : "oth")}" x="{left}" y="{middle - 7}" width="{width:0.#}" height="14" rx="2"/>""").Append('\n');
            }
            var note = own ? "" : $"""<tspan class="mu s"> ({Times(value(bar) / value(panel.Baseline!))})</tspan>""";
            body.Append(Inv, $"""<text x="{left + width + 6:0.#}" y="{middle + 4}">{format(value(bar))}{note}</text>""").Append('\n');
            y += RowHeight;
        }
    }

    static void Text(StringBuilder body, double x, double y, string text, string? cls, string? anchor = null)
    {
        body.Append(Inv, $"<text x=\"{x:0.#}\" y=\"{y:0.#}\"");
        if (cls is not null)
        {
            body.Append(Inv, $" class=\"{cls}\"");
        }
        if (anchor is not null)
        {
            body.Append(Inv, $" text-anchor=\"{anchor}\"");
        }
        body.Append('>').Append(text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")).Append("</text>\n");
    }

    // 1, 2, 2.5 or 5 times a power of ten.
    static double NiceStep(double raw)
    {
        var power = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        foreach (var m in (ReadOnlySpan<double>)[1, 2, 2.5, 5])
        {
            if (m * power >= raw)
            {
                return m * power;
            }
        }
        return 10 * power;
    }

    static string Times(double ratio) => ratio.ToString(ratio < 10 ? "0.00" : ratio < 100 ? "0.0" : "0", Inv) + "×";

    static string Duration(double ns)
    {
        var us = ns / 1_000;
        return ns < 1_000 ? ns.ToString("0", Inv) + " ns"
            : us < 10 ? us.ToString("0.00", Inv) + " µs"
            : us < 100 ? us.ToString("0.0", Inv) + " µs"
            : us < 1_000 ? us.ToString("0", Inv) + " µs"
            : us < 10_000 ? (us / 1_000).ToString("0.00", Inv) + " ms"
            : (us / 1_000).ToString("0.0", Inv) + " ms";
    }

    static string Size(double bytes)
    {
        var kb = bytes / 1024;
        return bytes < 1024 ? bytes.ToString("0", Inv) + " B" : kb < 1024 ? Digits(kb) + " KB" : Digits(kb / 1024) + " MB";

        static string Digits(double value) => value.ToString(value < 10 ? "0.00" : value < 100 ? "0.0" : "0", Inv);
    }
}
