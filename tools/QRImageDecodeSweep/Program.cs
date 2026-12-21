using System.Text;
using QRImageDecodeSweep;

// Measures this library's image decoders against other readers, image for image.
// See .github/docs/specs/qrcode-test-fixtures.md ("Image decode sweep") for what it measures and why.
//
// Usage: dotnet run -c Release --project tools/QRImageDecodeSweep -- <command>
//   sweep [qr|micro|rmqr|all] [cases] [outDir] [--dump <dir>] [--lines <file>]   synthetic renders of every encoder's symbols
//     --dump: every Standard QR render as a grey PNG, <dir>/<kind>/<case>-<encoder>.png, for a reader run in its own harness
//     --lines: that reader's results on those files, scored by kind as one more reader
//   corpus [outDir]                              the committed real-image sets
//   photos <root> [outDir] [--time] [--lines <file>]           sample sets under root that are not committed (a checkout's black-box sets)
//   boofcv <detection-dir> [outDir] [--time] [--lines <file>]  BoofCV's QR photographs, by category, scored without known texts
//     --lines: results of readers run in their own harness, one JSON object a line (ReaderLines), each scored as one more reader
//   grey <root> <outDir>                         every image of root's directories as the grey image the readers here are handed, as PNG
//   compare <before.csv> <after.csv>             two result files of the same run, image for image
//   destination [micro|rmqr|all] [count] [outDir]  what a destination too short costs, render for render
//   compare-destination <before.csv> <after.csv>  two destination files of the same set, render for render
//   sheets [micro|rmqr|mixed|all] [perCell] [outDir] [--time]  sheets of several Micro QR or rMQR symbols, read by the call for every symbol and again with the one-symbol call
//     mixed: sheets of two and three symbologies, read by the call for every symbology and by the three calls for every symbol
//   again [micro|rmqr|all] [cases] [outDir] [--time]     one-symbol renders and real images, each read painted over and read again
//   import-corpus <zxing-cpp-root> <commit>      copies the sample sets in, with provenance
//   --effort standard|fast                       with any command, every read of this library at that effort (standard when left out), for compare against a run at the other

if (Libzint.IsWorker(args))
    return Libzint.RunAsWorker(args);

if (!Effort.TryTake(ref args, out var effortError))
{
    Console.Error.WriteLine(effortError);
    return 1;
}
if (Effort.Options.Effort != FeatherQR.ImageDecodeEffort.Standard)
    Console.WriteLine($"This library reads at {Effort.Options.Effort}");

var command = args.Length == 0 ? "sweep" : args[0];
var repoRoot = FindRepoRoot();
var defaultOut = Path.Combine(repoRoot, "tools", "QRImageDecodeSweep", "bin", "results");

switch (command)
{
    case "sweep":
        {
            var rest = args.Skip(1).ToList();
            var lines = ReaderLines.FromArguments(rest);
            var dump = Sweep.DumpFromArguments(rest);
            var which = rest.Count > 0 ? rest[0] : "all";
            var outDir = rest.Count > 2 ? rest[2] : defaultOut;

            // A typo must not pass for a run that measured nothing
            var caseCount = 0;
            if ((which != "all" && !Symbologies.All.Contains(which)) || (rest.Count > 1 && (!int.TryParse(rest[1], out caseCount) || caseCount < 1)))
            {
                Console.Error.WriteLine($"sweep takes one of all, {string.Join(", ", Symbologies.All)}, then a positive case count; got '{string.Join(' ', rest.Take(2))}'");
                return 1;
            }
            Qrtool.Locate(repoRoot);

            var markdown = new StringBuilder();
            var incomplete = false;
            foreach (var symbology in Symbologies.All)
            {
                if (which != "all" && which != symbology)
                    continue;
                var cases = rest.Count > 1 ? caseCount : Symbologies.DefaultCases(symbology);
                var rows = Sweep.Run(symbology, cases, dump);
                incomplete |= rows.Any(static r => r.Status.EndsWith(Libzint.DiedStatus, StringComparison.Ordinal));
                var csv = Path.Combine(outDir, $"sweep-{symbology}.csv");
                Csv.Write(csv, Sweep.KeyColumns, rows);
                Console.WriteLine($"wrote {csv}");
                markdown.Append(Report.Table($"{symbology}, {cases} cases", rows, rowColumn: 3, splitColumn: 2, withZXingNet: symbology == Symbologies.StandardQr));
                if (symbology == Symbologies.StandardQr)
                    markdown.Append(Sweep.LinesMarkdown(symbology, rows, lines));
            }
            Finish(Path.Combine(outDir, $"sweep-{which}.md"), markdown.ToString());
            if (!incomplete)
                return 0;
            Console.Error.WriteLine("A case was given up, so this run's images are not the set other runs have. Run it again before comparing.");
            return 2;
        }
    case "corpus":
        {
            var outDir = args.Length > 1 ? args[1] : defaultOut;
            var rows = Corpus.Run(repoRoot);
            var csv = Path.Combine(outDir, "corpus.csv");
            Csv.Write(csv, Corpus.KeyColumns, rows);
            Console.WriteLine($"wrote {csv}");
            return Finish(Path.Combine(outDir, "corpus.md"), CorpusMarkdown(rows));
        }
    case "photos" when args.Length >= 2:
        {
            // Sets that are not committed, read from where they are: another reader's checkout, or a download
            var root = Path.GetFullPath(args[1]);
            var timed = args.Contains("--time");
            var rest = args.Skip(2).Where(static a => a != "--time").ToList();
            var lines = ReaderLines.FromArguments(rest);
            var outDir = rest.Count > 0 ? rest[0] : defaultOut;
            var lineage = new[] { (Path.GetFileName(root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)), root) };
            var rows = Corpus.Run(lineage);
            if (rows.Count == 0)
            {
                Console.Error.WriteLine($"no sample set (qrcode-*, microqrcode-*, rmqrcode-*) with images beside .txt files under {root}");
                return 1;
            }
            var csv = Path.Combine(outDir, "photos.csv");
            Csv.Write(csv, Corpus.KeyColumns, rows);
            Console.WriteLine($"wrote {csv}");
            var markdown = CorpusMarkdown(rows) + Corpus.LinesMarkdown(rows, Corpus.Images(lineage), lines);
            if (timed)
                markdown += Corpus.Timing(Corpus.Images(lineage), rounds: 5);
            return Finish(Path.Combine(outDir, "photos.md"), markdown);
        }
    case "boofcv" when args.Length >= 2:
        {
            var timed = args.Contains("--time");
            var rest = args.Skip(2).Where(static a => a != "--time").ToList();
            var lines = ReaderLines.FromArguments(rest);
            var outDir = rest.Count > 0 ? rest[0] : defaultOut;
            return BoofCv.Run(Path.GetFullPath(args[1]), outDir, timed, lines, Finish);
        }
    case "grey" when args.Length == 3:
        return Pixels.WriteGrey(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]));
    case "compare" when args.Length == 3:
        return Compare.Run(args[1], args[2]);
    case "destination":
        {
            var which = args.Length > 1 ? args[1] : "all";
            var outDir = args.Length > 3 ? args[3] : defaultOut;
            var count = Destination.DefaultCount;
            if ((which != "all" && which != Symbologies.MicroQr && which != Symbologies.RmQr) || (args.Length > 2 && (!int.TryParse(args[2], out count) || count < 1)))
            {
                Console.Error.WriteLine($"destination takes one of all, {Symbologies.MicroQr}, {Symbologies.RmQr}, then a positive render count; got '{string.Join(' ', args.Skip(1).Take(2))}'");
                return 1;
            }

            var markdown = new StringBuilder();
            foreach (var symbology in new[] { Symbologies.MicroQr, Symbologies.RmQr })
            {
                if (which != "all" && which != symbology)
                    continue;
                var rows = Destination.Run(symbology, count);
                var csv = Path.Combine(outDir, $"destination-{symbology}.csv");
                Destination.Write(csv, rows);
                Console.WriteLine($"wrote {csv}");
                markdown.Append(Destination.Summary(symbology, rows));
            }
            return Finish(Path.Combine(outDir, $"destination-{which}.md"), markdown.ToString());
        }
    case "sheets" or "again":
        {
            var timed = args.Contains("--time");
            var rest = args.Skip(1).Where(static a => a != "--time").ToList();
            var which = rest.Count > 0 ? rest[0] : "all";
            var outDir = rest.Count > 2 ? rest[2] : defaultOut;
            var count = command == "sheets" ? 3 : 100;
            string[] choices = command == "sheets" ? ["all", Symbologies.MicroQr, Symbologies.RmQr, "mixed"] : ["all", Symbologies.MicroQr, Symbologies.RmQr];
            if (!choices.Contains(which) || (rest.Count > 1 && (!int.TryParse(rest[1], out count) || count < 1)))
            {
                Console.Error.WriteLine($"{command} takes one of {string.Join(", ", choices)}, then a positive count; got '{string.Join(' ', rest.Take(2))}'");
                return 1;
            }
            var markdown = command == "sheets"
                ? Sheets.Run(which, count, timed, Sheets.Every) + (which is "all" or "mixed" ? MixedSheets.Run(count, timed) : "")
                : Sheets.Again(repoRoot, which, count, timed, Sheets.Every);
            return Finish(Path.Combine(outDir, $"{command}-{which}.md"), markdown);
        }
    case "compare-destination" when args.Length == 3:
        return Destination.Compare(args[1], args[2]);
    case "import-corpus" when args.Length == 3:
        return CorpusImporter.Run(repoRoot, args[1], args[2]);
    default:
        Console.Error.WriteLine("Usage: sweep [qr|micro|rmqr|all] [cases] [outDir] [--dump <dir>] [--lines <file>] | corpus [outDir] | photos <root> [outDir] [--time] [--lines <file>] | boofcv <detection-dir> [outDir] [--time] [--lines <file>] | grey <root> <outDir> | compare <before.csv> <after.csv> | destination [micro|rmqr|all] [count] [outDir] | compare-destination <before.csv> <after.csv> | sheets [micro|rmqr|mixed|all] [perCell] [outDir] [--time] | again [micro|rmqr|all] [cases] [outDir] [--time] | import-corpus <zxing-cpp-root> <commit>, each with [--effort standard|fast]");
        return 1;
}

static string CorpusMarkdown(List<ResultRow> rows)
{
    var markdown = new StringBuilder();
    foreach (var symbology in Symbologies.All)
    {
        var part = rows.Where(r => r.Key[0] == symbology).ToList();
        if (part.Count > 0)
            markdown.Append(Report.Table($"{symbology}, real images by rotation", part, rowColumn: 2, splitColumn: 4, withZXingNet: symbology == Symbologies.StandardQr));
    }
    markdown.Append(Report.ImageLists(rows, static r => $"{r.Key[1]}/{r.Key[2]}/{r.Key[3]} at {r.Key[4]}"));
    var notes = rows.Where(static r => r.Note is not null).ToList();
    if (notes.Count > 0)
    {
        markdown.AppendLine("## Decoded, with another text");
        markdown.AppendLine();
        foreach (var row in notes)
            markdown.AppendLine($"- {row.Key[2]}/{row.Key[3]} at {row.Key[4]}: {row.Note}");
        markdown.AppendLine();
    }
    return markdown.ToString();
}

static int Finish(string path, string markdown)
{
    File.WriteAllText(path, markdown.ReplaceLineEndings("\n"), new UTF8Encoding(false));
    Console.WriteLine();
    Console.WriteLine(markdown);
    Console.WriteLine($"wrote {path}");
    return 0;
}

static string FindRepoRoot()
{
    // Above the tool's output, or above the working directory for a build whose artifacts live outside the tree
    foreach (var start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
    {
        var dir = new DirectoryInfo(start);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "FeatherQR.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }
    }

    throw new InvalidOperationException("Repository root (FeatherQR.slnx) not found above the tool output directory or the working directory.");
}
