#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0

using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

// Draws a Cross-language benchmark run's charts as SVG, from the run.json.gz and accuracy.json.gz files publish-results.sh keeps in a
// run folder.
//
//   dotnet run tools/CrossLanguageBenchmark/charts.cs -- <run-folder>...
//
// Per architecture it writes charts/summary.svg, one bar per library for each operation and symbology, charts/time.svg, each
// library's time on one entry, and charts/<operation>.svg, one cell per entry.
// A ratio is a library's median per call over the baseline's on the same entry. The baseline is the run's first CLI, and a library
// is drawn by its first CLI in the run, which clis.tsv makes its default build.
// From the accuracy pass it writes charts/accuracy.svg, one bar per library for each image set, and charts/accuracy-boofcv.svg, each
// library's reads by category of BoofCV's photographs.

if (args.Length == 0)
{
    Console.Error.WriteLine("usage: charts.cs <run-folder>...");
    return 2;
}
foreach (var folder in args)
{
    foreach (var arch in Directory.GetDirectories(folder).Order(StringComparer.Ordinal))
    {
        var data = Path.Combine(arch, "run.json.gz");
        var accuracyData = Path.Combine(arch, "accuracy.json.gz");
        if (!File.Exists(data) && !File.Exists(accuracyData))
        {
            continue;
        }
        var meta = Path.Combine(folder, "meta.json");
        var output = Path.Combine(arch, "charts");
        if (Directory.Exists(output))
        {
            Directory.Delete(output, recursive: true);
        }
        Directory.CreateDirectory(output);
        if (File.Exists(data))
        {
            var run = BenchmarkRun.Load(data, meta, Path.GetFileName(arch));
            File.WriteAllText(Path.Combine(output, "summary.svg"), Svg.Summary(run));
            if (Svg.Time(run) is { } time)
            {
                File.WriteAllText(Path.Combine(output, "time.svg"), time);
            }
            foreach (var operation in run.Operations)
            {
                File.WriteAllText(Path.Combine(output, operation.Name + ".svg"), Svg.Entries(run, operation));
            }
        }
        if (File.Exists(accuracyData))
        {
            var accuracy = AccuracyRun.Load(accuracyData, meta, Path.GetFileName(arch));
            File.WriteAllText(Path.Combine(output, "accuracy.svg"), Svg.Accuracy(accuracy));
            if (accuracy.Sets.FirstOrDefault(s => s.Source == "boofcv") is { } boofcv)
            {
                File.WriteAllText(Path.Combine(output, "accuracy-boofcv.svg"), Svg.Categories(accuracy, boofcv));
            }
        }
        Console.Error.WriteLine($"wrote {output}");
    }
}
return 0;

sealed record Result(string Key, string Cli, string Library, string Runtime, double MedianNs, bool Passed);

sealed record Library(string Name, string Language, string Cli);

enum CellKind { None, Rejected, Ratio, Baseline }

// Value is the ratio, 1 for the baseline. MedianNs is the library's own median per call, 0 for None and Rejected.
readonly record struct Cell(CellKind Kind, double Value, double MedianNs);

// Mean is the geometric mean of the Ratio cells, NaN when there is none, and orders the rows.
sealed record Row(Library Library, Cell[] Cells, double Mean)
{
    // The geometric mean of the given cells' ratios and how many it covers. The baseline's is 1 over its own passed cells.
    public static (double Mean, int Count) MeanOf(IEnumerable<Cell> cells, bool isBaseline)
    {
        if (isBaseline)
        {
            return (1, cells.Count(c => c.Kind == CellKind.Baseline));
        }
        var ratios = cells.Where(c => c.Kind == CellKind.Ratio).Select(c => c.Value).ToArray();
        return (ratios.Length > 0 ? Math.Exp(ratios.Average(Math.Log)) : double.NaN, ratios.Length);
    }
}

// A corpus case as collector/Corpus.cs writes it. Width and Height are in modules, without the quiet zone.
sealed record Case(string Version, string Ecc, int Width, int Height, int QuietZone, string Payload)
{
    static bool IsStandard(string version) => char.IsAsciiDigit(version[0]);

    // v3, M2 or R7x43.
    public string ShortVersion => IsStandard(Version) ? "v" + Version : Version;

    public string LongVersion => IsStandard(Version) ? "version " + Version : Version;
}

static class Corpus
{
    // An image decode reads its symbol drawn at this many pixels a module.
    public const int PixelsPerModule = 8;

    // A case's ID names its content, so the table holds for every run on the branch.
    static readonly Dictionary<string, Case> Cases = new()
    {
        ["qr-numeric"] = new("1", "L", 21, 21, 4, "40 digits"),
        ["qr-alphanumeric"] = new("2", "L", 25, 25, 4, "34 alphanumeric characters"),
        ["qr-url"] = new("3", "L", 29, 29, 4, "a 48-character URL"),
        ["qr-unicode"] = new("4", "L", 33, 33, 4, "34 characters of mixed scripts in 71 UTF-8 bytes"),
        ["qr-wifi"] = new("3", "L", 29, 29, 4, "a 44-character Wi-Fi string"),
        ["microqr-numeric"] = new("M2", "L", 13, 13, 2, "10 digits"),
        ["microqr-alphanumeric"] = new("M3", "L", 15, 15, 2, "14 alphanumeric characters"),
        ["microqr-byte"] = new("M4", "M", 17, 17, 2, "13 bytes"),
        ["rmqr-numeric"] = new("R7x43", "M", 43, 7, 2, "12 digits"),
        ["rmqr-alphanumeric"] = new("R11x59", "M", 59, 11, 2, "43 alphanumeric characters"),
        ["rmqr-byte"] = new("R17x139", "M", 139, 17, 2, "150 bytes"),
    };

    // The case of an entry such as encode/qr-url, or null for one the table does not hold.
    public static Case? Find(string entry) => Cases.GetValueOrDefault(entry[(entry.IndexOf('/') + 1)..]);
}

// Rows start with the baseline, then go from the fastest library to the slowest.
sealed record Operation(string Name, string Title, string[] Entries, Row[] Rows);

sealed record BenchmarkRun(string Arch, string Machine, string Caption, string Baseline, Operation[] Operations)
{
    // g++ builds C and C++ alike, so the C++ libraries are named.
    static readonly HashSet<string> CppLibraries = ["zxing-cpp"];

    public static BenchmarkRun Load(string data, string meta, string arch)
    {
        using var stream = new GZipStream(File.OpenRead(data), CompressionMode.Decompress);
        using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        var results = root.GetProperty("Results").EnumerateArray().Select(r =>
        {
            var median = r.GetProperty("MedianNs") is { ValueKind: JsonValueKind.Number } m ? m.GetDouble() : double.NaN;
            return new Result(
                r.GetProperty("Key").GetString() ?? "",
                r.GetProperty("Cli").GetString() ?? "",
                r.GetProperty("Library").GetString() ?? "",
                r.GetProperty("Runtime").GetString() ?? "",
                median,
                r.GetProperty("Verified").GetInt32() > 0 && double.IsFinite(median) && median > 0);
        }).ToArray();
        var byCli = results.ToDictionary(r => (r.Cli, r.Key));
        var baseline = results[0].Cli;

        var libraries = new List<Library>();
        var seen = new HashSet<string>();
        foreach (var r in results)
        {
            if (seen.Add(r.Library))
            {
                libraries.Add(new Library(r.Library, Language(r.Library, r.Runtime), r.Cli));
            }
        }

        var operations = results.Select(r => r.Key).Distinct().GroupBy(k => k[..k.IndexOf('/')]).Select(g =>
        {
            var entries = g.ToArray();
            var rows = new List<Row>();
            foreach (var library in libraries)
            {
                var cells = entries.Select(entry =>
                {
                    byCli.TryGetValue((baseline, entry), out var b);
                    if (!byCli.TryGetValue((library.Cli, entry), out var r))
                    {
                        return new Cell(CellKind.None, 0, 0);
                    }
                    if (library.Cli == baseline)
                    {
                        return r.Passed ? new Cell(CellKind.Baseline, 1, r.MedianNs) : new Cell(CellKind.Rejected, 0, 0);
                    }
                    if (!r.Passed)
                    {
                        return new Cell(CellKind.Rejected, 0, 0);
                    }
                    return b is { Passed: true } ? new Cell(CellKind.Ratio, r.MedianNs / b.MedianNs, r.MedianNs) : new Cell(CellKind.None, 0, 0);
                }).ToArray();
                if (cells.All(c => c.Kind == CellKind.None))
                {
                    continue;
                }
                rows.Add(new Row(library, cells, Row.MeanOf(cells, library.Cli == baseline).Mean));
            }
            var ordered = rows.OrderBy(r => r.Library.Cli == baseline ? 0 : 1).ThenBy(r => double.IsNaN(r.Mean) ? double.MaxValue : r.Mean).ToArray();
            return new Operation(g.Key, Title(g.Key), entries, ordered);
        }).ToArray();

        var machine = root.GetProperty("Machine");
        return new BenchmarkRun(arch, MachineName(arch, machine), RunCaption(meta, machine), libraries[0].Name, operations);
    }

    // The architecture and the CPU's model name.
    internal static string MachineName(string arch, JsonElement machine)
    {
        var cpu = Regex.Match(machine.GetProperty("Lscpu").GetString() ?? "", @"Model name:\s*(?<v>[^\n]+)") is { Success: true } c ? c.Groups["v"].Value.Trim() : "";
        return cpu.Length > 0 ? $"{arch}, {cpu}" : arch;
    }

    internal static string Language(string library, string runtime) => runtime switch
    {
        _ when runtime.StartsWith(".NET", StringComparison.Ordinal) => ".NET",
        _ when runtime.StartsWith("Java", StringComparison.Ordinal) => "Java",
        _ when runtime.StartsWith("rustc", StringComparison.Ordinal) => "Rust",
        _ when runtime.StartsWith("go", StringComparison.Ordinal) => "Go",
        _ when runtime.StartsWith("g++", StringComparison.Ordinal) => CppLibraries.Contains(library) ? "C++" : "C",
        _ => "",
    };

    static string Title(string operation) => operation switch
    {
        "encode" => "Encode",
        "decode-matrix" => "Decode a module matrix",
        "decode-image" => "Decode an image",
        _ => operation,
    };

    internal static string RunCaption(string meta, JsonElement machine)
    {
        if (!File.Exists(meta))
        {
            var started = machine.GetProperty("Started").GetString() ?? "";
            var commit = machine.GetProperty("Commit").GetString() ?? "";
            return $"{started[..Math.Min(10, started.Length)]}, commit {commit[..Math.Min(7, commit.Length)]}";
        }
        using var json = JsonDocument.Parse(File.ReadAllBytes(meta));
        var m = json.RootElement;
        var sha = m.GetProperty("commit").GetString() ?? "";
        return $"{m.GetProperty("date").GetString()}, FeatherQR {m.GetProperty("featherqr").GetString()} at {sha[..Math.Min(7, sha.Length)]} on {m.GetProperty("branch").GetString()}, run {m.GetProperty("runId").GetInt64()}";
    }
}

// A set of the accuracy pass: per image, its sample set or category (Groups) and its file (Names). A sample set's image appears once
// at each right angle, so Names repeats.
sealed record AccuracySet(string Key, string Source, string Symbology, bool KnownTexts, string[] Groups, string[] Names)
{
    public int Count => Groups.Length;
}

// A library's outcome on each image of the sets it reads: R read, W another text, U unconfirmed, - nothing, E the call threw,
// T timed out, C crashed, S skipped.
sealed record AccuracyReader(Library Library, Dictionary<string, string> Outcomes)
{
    public int Count(string set, char outcome) => Outcomes.TryGetValue(set, out var o) ? o.Count(c => c == outcome) : 0;
}

// The baseline is the first reader, the first CLI in clis.tsv.
sealed record AccuracyRun(string Machine, string Caption, string Baseline, AccuracySet[] Sets, AccuracyReader[] Readers)
{
    public static AccuracyRun Load(string data, string meta, string arch)
    {
        using var stream = new GZipStream(File.OpenRead(data), CompressionMode.Decompress);
        using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        var sets = root.GetProperty("Sets").EnumerateArray().Select(s =>
        {
            var images = s.GetProperty("Images").EnumerateArray().ToArray();
            return new AccuracySet(
                s.GetProperty("Key").GetString() ?? "",
                s.GetProperty("Source").GetString() ?? "",
                s.GetProperty("Symbology").GetString() ?? "",
                s.GetProperty("KnownTexts").GetBoolean(),
                [.. images.Select(i => i.GetProperty("Group").GetString() ?? "")],
                [.. images.Select(i => i.GetProperty("Name").GetString() ?? "")]);
        }).ToArray();
        var readers = root.GetProperty("Readers").EnumerateArray().Select(r =>
        {
            var cli = r.GetProperty("Cli").GetString() ?? "";
            var name = r.GetProperty("Library").GetString() ?? cli;
            var library = new Library(name, BenchmarkRun.Language(name, r.GetProperty("Runtime").GetString() ?? ""), cli);
            return new AccuracyReader(library, r.GetProperty("Outcomes").EnumerateObject().ToDictionary(o => o.Name, o => o.Value.GetString() ?? ""));
        }).ToArray();
        var machine = root.GetProperty("Machine");
        return new AccuracyRun(BenchmarkRun.MachineName(arch, machine), BenchmarkRun.RunCaption(meta, machine), readers.Length > 0 ? readers[0].Library.Name : "", sets, readers);
    }
}

static class Svg
{
    const int Margin = 16;
    const int RowHeight = 22;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    // Light and dark follow the viewer's colour scheme. The cells' blue steps grow darker with the ratio in light mode and lighter in dark.
    const string Style = """
        <style>
        text{font-family:-apple-system,BlinkMacSystemFont,"Segoe UI","Noto Sans",Helvetica,Arial,sans-serif;font-size:12px;fill:#1f2328}
        .bg{fill:#ffffff}.mu{fill:#59636e}.h1{font-size:15px;font-weight:600}.h2{font-size:13px;font-weight:600}.s{font-size:11px}
        .gr{stroke:#d1d9e0;stroke-width:1}.base{fill:#257de0}.oth{fill:#8c959f}.rej{fill:#d1242f}.nb{fill:#f6f8fa}
        .b0{fill:#e6f1fb}.b1{fill:#b5d4f4}.b2{fill:#85b7eb}.b3{fill:#378add}.b4{fill:#185fa5}.b5{fill:#0c447c}.b6{fill:#042c53}
        .k0,.k1,.k2{fill:#1f2328}.k3,.k4,.k5,.k6{fill:#ffffff}
        @media (prefers-color-scheme:dark){
        text{fill:#f0f6fc}.bg{fill:#0d1117}.mu{fill:#9198a1}.gr{stroke:#3d444d}.base{fill:#338ced}.rej{fill:#f85149}.nb{fill:#151b23}
        .b0{fill:#0c2340}.b1{fill:#0c447c}.b2{fill:#185fa5}.b3{fill:#378add}.b4{fill:#85b7eb}.b5{fill:#b5d4f4}.b6{fill:#e6f1fb}
        .k0,.k1,.k2,.k3{fill:#ffffff}.k4,.k5,.k6{fill:#0d1117}
        }
        </style>
        """;

    static readonly double[] Steps = [2, 5, 10, 20, 50, 100];
    static readonly string[] StepLabels = ["under 2×", "2–5×", "5–10×", "10–20×", "20–50×", "50–100×", "100× and over"];

    // The time chart's entry: a URL in a Standard QR code, which every library reads and writes.
    const string TimeEntry = "qr-url";

    // The name featherqr-cli gives itself with --effort fast.
    const string FastLibrary = "FeatherQR Fast";

    public static string Summary(BenchmarkRun run)
    {
        var body = new StringBuilder();
        var y = Header(body, $"Time against {run.Baseline}, {run.Machine}", run.Caption,
            $"Each bar is a library's median per call over {run.Baseline}'s on the same entry, as a geometric mean over the entries both pass (n).",
            "A panel holds one operation on one symbology. The axis is linear from 0, so the baseline's bar is 1×.",
            "The operation charts beside this one show every entry, with its version and error correction level.");
        foreach (var operation in run.Operations)
        {
            foreach (var group in Groups(operation))
            {
                var bars = operation.Rows
                    .Select(r => (Row: r, Cells: group.Indices.Select(i => r.Cells[i]).ToArray()))
                    .Where(t => t.Cells.Any(c => c.Kind != CellKind.None))
                    .Select(t =>
                    {
                        var isBaseline = t.Row.Library.Name == run.Baseline;
                        var (mean, count) = Row.MeanOf(t.Cells, isBaseline);
                        return isBaseline ? new Bar(t.Row.Library, 1, "1× (baseline)", $" ({count})")
                            : double.IsNaN(mean) ? new Bar(t.Row.Library, double.NaN, "every entry rejected", "")
                            : new Bar(t.Row.Library, mean, Times(mean), $" ({count})");
                    })
                    .OrderBy(b => b.Library.Name == run.Baseline ? 0 : 1)
                    .ThenBy(b => double.IsNaN(b.Value) ? double.MaxValue : b.Value)
                    .ToArray();
                y = BarPanel(body, y, $"{operation.Title}, {group.Symbology} {group.Versions}".TrimEnd(), run.Baseline, bars, "×");
            }
        }
        return Document(BarChartWidth, y + Margin, body);
    }

    // Null when no operation has the entry.
    public static string? Time(BenchmarkRun run)
    {
        var panels = run.Operations
            .Select(o => (Operation: o, Index: Array.FindIndex(o.Entries, e => e.EndsWith("/" + TimeEntry, StringComparison.Ordinal))))
            .Where(p => p.Index >= 0)
            .ToArray();
        if (panels.Length == 0)
        {
            return null;
        }
        var entry = panels[0].Operation.Entries[panels[0].Index];
        var symbology = Symbology(entry);
        var c = Corpus.Find(entry);
        var body = new StringBuilder();
        var y = Header(body, $"Time per call on one {symbology} code, {run.Machine}", run.Caption,
            c is null ? $"The entry is {TimeEntry}." : $"The entry is {TimeEntry}: {symbology} {c.LongVersion}, {c.Width} × {c.Height} modules, error correction level {c.Ecc}, {c.Payload}.",
            $"Each bar is a library's median per call, with its time against {run.Baseline}'s. The axis is linear from 0.",
            "A time holds for this CPU only, so compare runs by their ratios. The summary beside this chart covers every entry.");
        foreach (var (operation, index) in panels)
        {
            // An image decode reads the symbol drawn with its quiet zone.
            var title = c is not null && operation.Name == "decode-image"
                ? $"{operation.Title}, {Corpus.PixelsPerModule * (c.Width + 2 * c.QuietZone)} × {Corpus.PixelsPerModule * (c.Height + 2 * c.QuietZone)} grey pixels"
                : operation.Title;
            var bars = operation.Rows
                .Select(r => (Row: r, Cell: r.Cells[index]))
                .Where(t => t.Cell.Kind != CellKind.None)
                .OrderBy(t => t.Cell.Kind == CellKind.Rejected ? double.MaxValue : t.Cell.MedianNs)
                .Select(t => t.Cell.Kind switch
                {
                    CellKind.Rejected => new Bar(t.Row.Library, double.NaN, "rejected", ""),
                    CellKind.Baseline => new Bar(t.Row.Library, t.Cell.MedianNs, Duration(t.Cell.MedianNs), " (baseline)"),
                    _ => new Bar(t.Row.Library, t.Cell.MedianNs, Duration(t.Cell.MedianNs), $" ({Times(t.Cell.Value)})"),
                })
                .ToArray();
            var max = bars.Where(b => !double.IsNaN(b.Value)).Select(b => b.Value).DefaultIfEmpty(1000).Max();
            var (unit, ns) = max >= 1_000_000 ? ("ms", 1_000_000d) : ("µs", 1000d);
            bars = bars.Select(b => b with { Value = b.Value / ns }).ToArray();
            y = BarPanel(body, y, title, run.Baseline, bars, " " + unit);
        }
        return Document(BarChartWidth, y + Margin, body);
    }

    // BoofCV's set first: it is the larger, and no sample set's image is in it.
    public static string Accuracy(AccuracyRun run)
    {
        var body = new StringBuilder();
        List<string> lines =
        [
            "Each bar is the share of a set's images a library read, with their count. The axis is linear from 0 to 100 %.",
            "Every library is handed the same grey pixels, told the symbology, and makes the call the time charts time.",
            "A sample set's image is read upright and at the three other right angles. Its text file names one text, and a read with",
            "another text was the symbol in another character set or text format, or another symbol in the image.",
            "BoofCV's photographs are labelled with corners, not texts, so a text counts only when another read in the set gives it too.",
            "zxing-cpp tests against its sample sets, BoofCV against its photographs, and go-qr tuned its decoder on BoofCV's photographs.",
            $"{run.Baseline}'s tests read the sample sets, and its development measured both.",
        ];
        if (run.Readers.Any(r => r.Library.Name == FastLibrary))
        {
            lines.Add($"{FastLibrary} is {run.Baseline} at ImageDecodeEffort.Fast, which gives up sooner on a frame it cannot read.");
        }
        var y = Header(body, $"Images read, {run.Machine}", run.Caption, [.. lines]);
        foreach (var set in run.Sets.OrderBy(s => s.Source == "boofcv" ? 0 : 1))
        {
            var bars = run.Readers
                .Where(r => r.Outcomes.ContainsKey(set.Key))
                .Select(r =>
                {
                    var read = r.Count(set.Key, 'R');
                    return new Bar(r.Library, 100.0 * read / set.Count, $"{read.ToString("N0", Inv)} ({Percent(read, set.Count)})", Note(r, set));
                })
                .OrderBy(b => b.Library.Name == run.Baseline ? 0 : 1)
                .ThenByDescending(b => b.Value)
                .ToArray();
            y = BarPanel(body, y, SetTitle(set), run.Baseline, bars, " %", fixedMax: 100, barWidth: 360);
        }
        return Document(BarChartWidth, y + Margin, body);
    }

    // Each library's reads in each category of BoofCV's photographs: a column a library, a row a category.
    public static string Categories(AccuracyRun run, AccuracySet set)
    {
        const int NameWidth = 150;
        const int Column = 76;
        const int CellHeight = 22;
        var readers = run.Readers
            .Where(r => r.Outcomes.ContainsKey(set.Key))
            .OrderBy(r => r.Library.Name == run.Baseline ? 0 : 1)
            .ThenByDescending(r => r.Count(set.Key, 'R'))
            .ToArray();
        var groups = set.Groups.Distinct().ToArray();

        var body = new StringBuilder();
        var y = Header(body, $"BoofCV's photographs by category, {run.Machine}", run.Caption,
            "Each cell is how many of a category's photographs a library read, shaded by their share.",
            "A text counts only when another read in the set gives it too. Every library is handed the same grey pixels.");
        y += 22;
        var x0 = Margin + NameWidth;
        for (var i = 0; i < readers.Length; i++)
        {
            var centre = x0 + i * Column + Column / 2.0;
            Text(body, centre, y, readers[i].Library.Name, readers[i].Library.Name == run.Baseline ? "h2" : null, "middle");
            Text(body, centre, y + 14, readers[i].Library.Language, "mu s", "middle");
        }
        y += 24;

        foreach (var group in groups.Append(null))
        {
            var indices = Enumerable.Range(0, set.Count).Where(i => group is null || set.Groups[i] == group).ToArray();
            var label = $"{(group ?? "all").Replace('_', ' ')} ({indices.Length.ToString(Inv)})";
            Text(body, Margin, y + CellHeight / 2 + 4, label, group is null ? "h2" : null);
            for (var i = 0; i < readers.Length; i++)
            {
                var outcomes = readers[i].Outcomes[set.Key];
                var read = indices.Count(k => outcomes[k] == 'R');
                var step = ShareStep((double)read / indices.Length);
                var cx = x0 + i * Column + 1;
                Rect(body, cx, y, Column - 2, CellHeight, $"b{step}");
                Text(body, cx + (Column - 2) / 2.0, y + CellHeight / 2 + 4, read.ToString(Inv), $"k{step} s", "middle");
            }
            y += CellHeight + 2;
        }

        y += 18;
        var end = Legend(body, y, "Share read:", ShareLabels);
        y += 14;
        return Document(Math.Max(x0 + readers.Length * Column + Margin, end + Margin), y + Margin, body);
    }

    static string SetTitle(AccuracySet set)
    {
        var symbology = SymbologyName(set.Symbology);
        var images = set.Names.Distinct().Count();
        return set.Source switch
        {
            "boofcv" => $"BoofCV's photographs, {symbology}: {set.Count.ToString("N0", Inv)} photographs",
            "surfaces" => $"Held-out photographs of codes on surfaces, {symbology}: {set.Count.ToString("N0", Inv)} photographs",
            "zxing-cpp-samples" when images < set.Count => $"zxing-cpp's sample sets, {symbology}: {images.ToString("N0", Inv)} images, each at four right angles ({set.Count.ToString("N0", Inv)})",
            "zxing-cpp-samples" => $"zxing-cpp's sample sets, {symbology}: {images.ToString("N0", Inv)} images",
            _ => $"{set.Source}, {symbology}: {set.Count.ToString("N0", Inv)} images",
        };
    }

    // The reads that are not counted, when there are any.
    static string Note(AccuracyReader reader, AccuracySet set)
    {
        var parts = ((char Outcome, string Name)[])[(set.KnownTexts ? 'W' : 'U', set.KnownTexts ? "another text" : "unconfirmed"), ('E', "error"), ('T', "timed out"), ('C', "crashed"), ('S', "skipped")];
        var counted = parts.Select(p => (p.Name, Count: reader.Count(set.Key, p.Outcome))).Where(p => p.Count > 0).Select(p => $"{p.Count.ToString(Inv)} {p.Name}").ToArray();
        return counted.Length == 0 ? "" : $" ({string.Join(", ", counted)})";
    }

    static string Percent(int count, int total) => $"{(100.0 * count / total).ToString("0.0", Inv)} %";

    // A share read: b0 for all, darker as less is read, as the ratio cells grow darker with the time.
    static readonly double[] ShareSteps = [1, 0.9, 0.8, 0.6, 0.4, 0.2];
    static readonly string[] ShareLabels = ["all", "90 % and over", "80–90 %", "60–80 %", "40–60 %", "20–40 %", "under 20 %"];

    static int ShareStep(double share)
    {
        var i = 0;
        while (i < ShareSteps.Length && share < ShareSteps[i])
        {
            i++;
        }
        return i;
    }

    const int BarChartWidth = 820;

    // A bar's Value is in the axis's unit. A NaN Value draws no bar, and its Label in red.
    readonly record struct Bar(Library Library, double Value, string Label, string Note);

    static int Header(StringBuilder body, string title, string caption, params string[] lines)
    {
        var y = 30;
        Text(body, Margin, y, title, "h1");
        y += 20;
        Text(body, Margin, y, caption, "mu");
        y += 2;
        foreach (var line in lines)
        {
            y += 16;
            Text(body, Margin, y, line, "mu s");
        }
        return y + 12;
    }

    // One panel's bars on a linear axis from 0, with a tick labelled by its value and the unit. The axis ends at fixedMax when given,
    // and otherwise past the longest bar. A panel whose bars carry long notes takes a shorter axis, so a note beside a full bar fits.
    static int BarPanel(StringBuilder body, int y, string title, string baseline, Bar[] bars, string unit, double? fixedMax = null, int barWidth = 460)
    {
        const int LanguageX = 214;
        const int BarX = 262;

        y += 30;
        Text(body, Margin, y, title, "h2");
        y += 10;
        var max = fixedMax ?? bars.Where(b => !double.IsNaN(b.Value)).Select(b => b.Value).DefaultIfEmpty(1).Max();
        var step = NiceStep(max / 5);
        var axisMax = Math.Ceiling(max / step) * step;
        var top = y;
        var bottom = y + bars.Length * RowHeight + 4;
        for (var tick = 0d; tick <= axisMax + step / 2; tick += step)
        {
            var x = BarX + tick / axisMax * barWidth;
            body.Append(Inv, $"""<line class="gr" x1="{x:0.#}" y1="{top}" x2="{x:0.#}" y2="{bottom}"/>""").Append('\n');
            Text(body, x, bottom + 14, Number(tick) + unit, "mu s", "middle");
        }
        foreach (var bar in bars)
        {
            var middle = y + RowHeight / 2 + 2;
            var isBaseline = bar.Library.Name == baseline;
            Text(body, Margin, middle + 4, bar.Library.Name, isBaseline ? "h2" : null);
            Text(body, LanguageX, middle + 4, bar.Library.Language, "mu s");
            if (double.IsNaN(bar.Value))
            {
                Text(body, BarX + 6, middle + 4, bar.Label, "rej s");
            }
            else
            {
                var width = Math.Max(1, bar.Value / axisMax * barWidth);
                body.Append(Inv, $"""<rect class="{(isBaseline ? "base" : "oth")}" x="{BarX}" y="{middle - 7}" width="{width:0.#}" height="14" rx="2"/>""").Append('\n');
                body.Append(Inv, $"""<text x="{BarX + width + 6:0.#}" y="{middle + 4}">{Escape(bar.Label)}<tspan class="mu s">{Escape(bar.Note)}</tspan></text>""").Append('\n');
            }
            y += RowHeight;
        }
        return bottom + 14;
    }

    public static string Entries(BenchmarkRun run, Operation operation)
    {
        const int NameWidth = 190;
        const int Column = 66;
        const int CellHeight = 22;
        var width = Margin + NameWidth + operation.Entries.Length * Column + Margin;

        var body = new StringBuilder();
        var y = 30;
        Text(body, Margin, y, $"{operation.Title}, {run.Machine}", "h1");
        y += 20;
        Text(body, Margin, y, run.Caption, "mu");
        y += 18;
        Text(body, Margin, y, $"{run.Baseline}'s median per call, and every other library's time against it on the same entry. A blank cell is an entry the library does not do.", "mu s");
        y += 16;
        Text(body, Margin, y, operation.Name == "decode-image"
            ? $"Under each payload: the symbol's version and error correction level. An image draws the symbol and its quiet zone at {Corpus.PixelsPerModule} pixels a module."
            : "Under each payload: the symbol's version and error correction level.", "mu s");
        y += 30;

        // The symbology over its columns, then the payload, then the version and error correction level.
        var x0 = Margin + NameWidth;
        foreach (var group in Groups(operation))
        {
            var left = x0 + group.Indices[0] * Column + 2;
            var right = x0 + (group.Indices[^1] + 1) * Column - 2;
            Text(body, (left + right) / 2.0, y, group.Symbology, "h2", "middle");
            body.Append(Inv, $"""<line class="gr" x1="{left}" y1="{y + 6}" x2="{right}" y2="{y + 6}"/>""").Append('\n');
        }
        y += 22;
        for (var i = 0; i < operation.Entries.Length; i++)
        {
            Text(body, x0 + i * Column + Column / 2.0, y, Payload(operation.Entries[i]), "mu s", "middle");
        }
        y += 14;
        for (var i = 0; i < operation.Entries.Length; i++)
        {
            if (Corpus.Find(operation.Entries[i]) is { } c)
            {
                Text(body, x0 + i * Column + Column / 2.0, y, $"{c.ShortVersion} {c.Ecc}", "mu s", "middle");
            }
        }
        y += 8;

        foreach (var row in operation.Rows)
        {
            var isBaseline = row.Library.Name == run.Baseline;
            Text(body, Margin, y + CellHeight / 2 + 4, row.Library.Name, isBaseline ? "h2" : null);
            for (var i = 0; i < row.Cells.Length; i++)
            {
                var cell = row.Cells[i];
                var cx = x0 + i * Column + 1;
                var centre = cx + (Column - 2) / 2.0;
                var baseline = y + CellHeight / 2 + 4;
                switch (cell.Kind)
                {
                    case CellKind.Baseline:
                        Rect(body, cx, y, Column - 2, CellHeight, "nb");
                        Text(body, centre, baseline, Duration(cell.MedianNs), "s", "middle");
                        break;
                    case CellKind.Rejected:
                        Rect(body, cx, y, Column - 2, CellHeight, "nb");
                        Text(body, centre, baseline, "rejected", "rej s", "middle");
                        break;
                    case CellKind.Ratio:
                        var step = Step(cell.Value);
                        Rect(body, cx, y, Column - 2, CellHeight, $"b{step}");
                        Text(body, centre, baseline, Times(cell.Value), $"k{step} s", "middle");
                        break;
                }
            }
            y += CellHeight + 2;
        }

        y += 18;
        var end = Legend(body, y, $"Times {run.Baseline}:", StepLabels);
        y += 14;
        return Document(Math.Max(width, end + Margin), y + Margin, body);
    }

    // One swatch per step after the title, and the x where the legend ends.
    static int Legend(StringBuilder body, int y, string title, string[] labels)
    {
        Text(body, Margin, y + 11, title, "mu s");
        var lx = Margin + title.Length * 6 + 8;
        for (var i = 0; i < labels.Length; i++)
        {
            Rect(body, lx, y, 14, 14, $"b{i}");
            Text(body, lx + 19, y + 11, labels[i], "mu s");
            lx += 19 + (labels[i].Length * 6) + 14;
        }
        return lx;
    }

    static string Document(int width, int height, StringBuilder body) =>
        $"""
        <svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="0 0 {width} {height}">
        {Style}
        <rect class="bg" width="{width}" height="{height}"/>
        {body.ToString().TrimEnd('\n')}
        </svg>

        """.ReplaceLineEndings("\n");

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
        body.Append('>').Append(Escape(text)).Append("</text>\n");
    }

    static void Rect(StringBuilder body, double x, double y, double width, double height, string cls) =>
        body.Append(Inv, $"""<rect class="{cls}" x="{x:0.#}" y="{y:0.#}" width="{width:0.#}" height="{height:0.#}" rx="3"/>""").Append('\n');

    static int Step(double ratio)
    {
        var i = 0;
        while (i < Steps.Length && ratio >= Steps[i])
        {
            i++;
        }
        return i;
    }

    // 1, 2, 2.5 or 5 times a power of ten.
    static double NiceStep(double raw)
    {
        var power = Math.Pow(10, Math.Floor(Math.Log10(Math.Max(raw, 1e-9))));
        foreach (var m in (ReadOnlySpan<double>)[1, 2, 2.5, 5, 10])
        {
            if (m * power >= raw)
            {
                return m * power;
            }
        }
        return 10 * power;
    }

    static string Symbology(string entry)
    {
        var name = entry[(entry.IndexOf('/') + 1)..];
        return SymbologyName(name[..name.IndexOf('-')]);
    }

    static string SymbologyName(string symbology) => symbology switch
    {
        "qr" => "Standard QR",
        "microqr" => "Micro QR",
        "rmqr" => "rMQR",
        var other => other,
    };

    // An operation's entries by symbology, in the run's order. Versions runs from the smallest symbol to the largest, as
    // v1–v4, and is empty when the corpus table misses an entry.
    static (string Symbology, string Versions, int[] Indices)[] Groups(Operation operation) =>
        operation.Entries.Select((entry, index) => (Symbology: Symbology(entry), Index: index))
            .GroupBy(t => t.Symbology)
            .Select(g =>
            {
                var indices = g.Select(t => t.Index).ToArray();
                var cases = indices.Select(i => Corpus.Find(operation.Entries[i])).ToArray();
                if (cases.Any(c => c is null))
                {
                    return (g.Key, "", indices);
                }
                var bySize = cases.Select(c => c!).OrderBy(c => c.Width * c.Height).ToArray();
                var (smallest, largest) = (bySize[0].ShortVersion, bySize[^1].ShortVersion);
                return (g.Key, smallest == largest ? smallest : $"{smallest}–{largest}", indices);
            })
            .ToArray();

    static string Payload(string entry) => entry[(entry.IndexOf('-', entry.IndexOf('/')) + 1)..];

    static string Number(double value) => value.ToString("0.##", Inv);

    static string Times(double ratio) => ratio.ToString(ratio < 10 ? "0.00" : ratio < 100 ? "0.0" : "0", Inv) + "×";

    static string Duration(double ns)
    {
        var us = ns / 1000;
        return ns < 1000 ? ns.ToString("0", Inv) + " ns"
            : us < 10 ? us.ToString("0.00", Inv) + " µs"
            : us < 100 ? us.ToString("0.0", Inv) + " µs"
            : us < 1000 ? us.ToString("0", Inv) + " µs"
            : (us / 1000).ToString("0.00", Inv) + " ms";
    }

    static string Escape(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
