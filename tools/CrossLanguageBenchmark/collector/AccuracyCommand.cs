using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using FeatherQR.Tests;
using SkiaSharp;

internal sealed record AccuracySettings(TimeSpan ImageTimeout, TimeSpan SetBudget, int Parallel, string Scratch);

/// <summary>An image of a set as the readers are handed it. Name is its path under the source, and Group its sample set or category.</summary>
internal sealed record AccuracyImage(string Name, string Group, int Turn, int Width, int Height);

/// <summary>
/// The images of one symbology from one source. A set with known texts holds each image's text beside it. A held-out set is kept out of
/// this library's development, so the report gives its counts and no image.
/// </summary>
internal sealed record AccuracySet(string Key, string Source, string Symbology, bool KnownTexts, bool HeldOut, AccuracyImage[] Images);

/// <summary>One library's reads: per set, one outcome an image, in the set's order. A set the library does not read is left out.</summary>
internal sealed record AccuracyReader(string Cli, string? Library, string? LibraryVersion, string? Runtime, string? Build, Dictionary<string, string> Outcomes);

internal sealed record AccuracyReport(Machine Machine, AccuracySettings Settings, AccuracySet[] Sets, AccuracyReader[] Readers);

/// <summary>An image's outcome, one character in <see cref="AccuracyReader.Outcomes"/>.</summary>
internal static class Outcome
{
    /// <summary>The image's text, or, in a set without known texts, a text another read confirms.</summary>
    public const char Read = 'R';
    /// <summary>A text other than the image's.</summary>
    public const char Another = 'W';
    /// <summary>In a set without known texts, a text no other read confirms.</summary>
    public const char Unconfirmed = 'U';
    public const char Nothing = '-';
    /// <summary>The call threw.</summary>
    public const char Error = 'E';
    public const char TimedOut = 'T';
    /// <summary>The process ended without a result for the image.</summary>
    public const char Crashed = 'C';
    /// <summary>Not read: the reader gave up on the set first.</summary>
    public const char Skipped = 'S';

    // A text read and not yet scored.
    internal const char Text = 'O';
}

/// <summary>
/// The accuracy pass: every library reads every image of the photograph sets once, untimed, and each read is scored against the image's text.
/// Every reader is handed the same grey pixels, told the symbology, and makes the call the run times.
/// </summary>
internal static class AccuracyCommand
{
    private static readonly string[] imageExtensions = [".png", ".jpg", ".jpeg", ".webp"];

    // A reader gives up on a set after this many processes in a row that ended before printing any result.
    private const int EmptyStarts = 5;

    public static int Execute(string corpus, string setsDir, Cli[] clis, bool everyCli, AccuracySettings settings, string outDir)
    {
        var machine = Machine.Capture();
        if (Directory.Exists(settings.Scratch))
            Directory.Delete(settings.Scratch, recursive: true);
        Directory.CreateDirectory(settings.Scratch);
        Directory.CreateDirectory(outDir);

        var started = Stopwatch.StartNew();
        var (sets, inputs, expected) = Prepare(setsDir, settings.Scratch);
        Console.Error.WriteLine($"wrote {sets.Sum(s => s.Images.Length):N0} grey images in {started.Elapsed.TotalSeconds:F0} s");

        var readers = Readers(corpus, clis, everyCli);
        var texts = new ConcurrentDictionary<(string Cli, string Set), (char[] Status, string?[] Text)>();
        // The largest sets go first and each worker takes one set at a time, so no worker is left with the long ones at the end.
        var work = sets.OrderByDescending(s => s.Images.Sum(i => (long)i.Width * i.Height)).SelectMany(s => readers.Select(r => (Reader: r, Set: s))).ToArray();
        Parallel.ForEach(Partitioner.Create(work, EnumerablePartitionerOptions.NoBuffering), new ParallelOptions { MaxDegreeOfParallelism = settings.Parallel }, item =>
        {
            var watch = Stopwatch.StartNew();
            if (ReadSet(item.Reader.Cli, item.Set, inputs[item.Set.Key], settings) is { } read)
            {
                texts[(item.Reader.Cli.Name, item.Set.Key)] = read;
                Console.Error.WriteLine($"{item.Reader.Cli.Name} {item.Set.Key}: {read.Status.Count(c => c == Outcome.Text)} of {read.Status.Length} with a text in {watch.Elapsed.TotalSeconds:F0} s");
            }
        });

        var engines = readers.ToDictionary(r => r.Cli.Name, r => Engine(RunCommand.Text(r.Identity, "library") ?? r.Cli.Name));
        var report = new AccuracyReport(machine, settings, sets, [.. readers.Select(r => Score(r, sets, expected, texts, engines))]);
        File.WriteAllText(Path.Combine(outDir, "accuracy.json"), JsonSerializer.Serialize(report, RunCommand.Json));
        File.WriteAllText(Path.Combine(outDir, "accuracy.md"), Markdown(report));
        Directory.Delete(settings.Scratch, recursive: true);
        Console.Error.WriteLine($"wrote {Path.Combine(outDir, "accuracy.json")} in {started.Elapsed.TotalMinutes:F0} min");
        return 0;
    }

    /// <summary>
    /// Writes every image as the grey PGM the readers are handed. The sample sets hold each image beside its text, and each is read upright
    /// and at the three other right angles, as the sets' own test runner reads them. BoofCV's photographs are labelled with corners, not
    /// texts, and are read as they are. The held-out photographs of codes on surfaces hold each photograph beside its text and are read as
    /// they are. Only a local build has them.
    /// </summary>
    private static (AccuracySet[] Sets, Dictionary<string, string[]> Inputs, Dictionary<string, string[]?> Expected) Prepare(string setsDir, string scratch)
    {
        var sets = new List<AccuracySet>();
        var inputs = new Dictionary<string, string[]>();
        var expected = new Dictionary<string, string[]?>();

        var samples = Path.Combine(setsDir, "zxing-cpp-samples");
        var sampleImages = Directory.Exists(samples)
            ? Directory.EnumerateDirectories(samples).Order(StringComparer.Ordinal)
                .SelectMany(set => Images(set).Where(p => File.Exists(Path.ChangeExtension(p, ".txt"))).Select(p => (Symbology: SymbologyOf(Path.GetFileName(set)), Path: p)))
                .Where(i => i.Symbology is not null)
                .ToArray()
            : [];
        foreach (var group in sampleImages.GroupBy(i => i.Symbology!).OrderBy(g => SymbologyOrder(g.Key)))
        {
            var images = group.SelectMany(i => Enumerable.Range(0, 4).Select(turn => (i.Path, Turn: turn))).ToArray();
            Add("zxing-cpp-samples", samples, group.Key, images, [.. images.Select(i => File.ReadAllText(Path.ChangeExtension(i.Path, ".txt"), Encoding.UTF8))]);
        }

        var boofcv = Path.Combine(setsDir, "boofcv");
        if (Directory.Exists(boofcv))
        {
            var images = Directory.EnumerateDirectories(boofcv).Order(StringComparer.Ordinal).SelectMany(Images).Select(p => (Path: p, Turn: 0)).ToArray();
            Add("boofcv", boofcv, "qr", images, null);
        }

        var surfaces = Path.Combine(setsDir, SurfacesSource);
        if (Directory.Exists(surfaces))
        {
            var images = Directory.EnumerateDirectories(surfaces).Order(StringComparer.Ordinal).SelectMany(Images)
                .Where(p => File.Exists(Path.ChangeExtension(p, ".txt"))).Select(p => (Path: p, Turn: 0)).ToArray();
            Add(SurfacesSource, surfaces, "qr", images, [.. images.Select(i => File.ReadAllText(Path.ChangeExtension(i.Path, ".txt"), Encoding.UTF8))], heldOut: true);
        }
        return ([.. sets], inputs, expected);

        void Add(string source, string root, string symbology, (string Path, int Turn)[] images, string[]? texts, bool heldOut = false)
        {
            var key = $"{source}/{symbology}";
            var written = new AccuracyImage[images.Length];
            var paths = new string[images.Length];
            Parallel.For(0, images.Length, i =>
            {
                var (path, turn) = images[i];
                var name = Path.GetRelativePath(root, path).Replace('\\', '/');
                var (luminance, width, height) = Grey(path);
                (luminance, width, height) = NearestNeighbourRenderer.Turn(luminance, width, height, turn, mirror: false);
                paths[i] = Path.Combine(scratch, source, $"{name}.{turn * 90}.pgm");
                Directory.CreateDirectory(Path.GetDirectoryName(paths[i])!);
                Pgm.Write(paths[i], luminance, width, height);
                written[i] = new AccuracyImage(name, name[..name.IndexOf('/')], turn * 90, width, height);
            });
            sets.Add(new AccuracySet(key, source, symbology, texts is not null, heldOut, written));
            inputs[key] = paths;
            expected[key] = texts;
        }
    }

    private static IEnumerable<string> Images(string dir) => Directory.EnumerateFiles(dir)
        .Where(p => imageExtensions.Contains(Path.GetExtension(p).ToLowerInvariant()))
        .Order(StringComparer.Ordinal);

    private static string? SymbologyOf(string set) => set switch
    {
        _ when set.StartsWith("qrcode-", StringComparison.Ordinal) => "qr",
        _ when set.StartsWith("microqrcode-", StringComparison.Ordinal) => "microqr",
        _ when set.StartsWith("rmqrcode-", StringComparison.Ordinal) => "rmqr",
        _ => null,
    };

    private static int SymbologyOrder(string symbology) => symbology switch { "qr" => 0, "microqr" => 1, _ => 2 };

    /// <summary>
    /// An image as 8-bit grey, the conversion the image decode sweep hands its readers: drawn onto a grey canvas cleared to white, so a
    /// transparent pixel reads as paper.
    /// </summary>
    private static (byte[] Luminance, int Width, int Height) Grey(string path)
    {
        using var source = SKBitmap.Decode(path) ?? throw new InvalidDataException($"cannot decode {path}");
        using var gray = new SKBitmap(new SKImageInfo(source.Width, source.Height, SKColorType.Gray8, SKAlphaType.Opaque));
        using (var canvas = new SKCanvas(gray))
        {
            canvas.Clear(SKColors.White);
            using var image = SKImage.FromBitmap(source);
            canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest));
        }
        var luminance = new byte[gray.Width * gray.Height];
        var span = gray.GetPixelSpan();
        for (var y = 0; y < gray.Height; y++)
            span.Slice(y * gray.RowBytes, gray.Width).CopyTo(luminance.AsSpan(y * gray.Width, gray.Width));
        return (luminance, gray.Width, gray.Height);
    }

    /// <summary>
    /// The CLIs that decode images, each with the identity its noop prints. Unless every CLI is asked for, a library is read through its
    /// first CLI in clis.tsv, its default build, as the charts draw it.
    /// </summary>
    private static (Cli Cli, JsonElement Identity)[] Readers(string corpus, Cli[] clis, bool everyCli)
    {
        var probe = ManifestEntry.Read(corpus).First(e => e.Op == "decode-image" && e.Symbology == "qr");
        var readers = new List<(Cli, JsonElement)>();
        var libraries = new HashSet<string>();
        foreach (var cli in clis)
        {
            var (code, stdout, stderr) = Processes.Run(cli, ["noop", .. probe.Arguments(corpus)], TimeSpan.FromMinutes(2));
            JsonElement identity;
            try
            {
                identity = JsonDocument.Parse(stdout).RootElement.Clone();
            }
            catch (JsonException)
            {
                Console.Error.WriteLine($"skipping {cli.Name}: its noop exited {code} without JSON. {stderr.Trim()}");
                continue;
            }
            if (RunCommand.Text(identity, "status") != "ok")
                continue;
            if (!everyCli && !libraries.Add(RunCommand.Text(identity, "library") ?? cli.Name))
                continue;
            readers.Add((cli, identity));
        }
        return [.. readers];
    }

    /// <summary>
    /// Reads a set through one CLI's read mode and returns each image's status and text, or null when the CLI does not read the symbology.
    /// A process that hangs on an image is stopped after the image timeout, and a new one starts after any image the last one stopped on.
    /// </summary>
    private static (char[] Status, string?[] Text)? ReadSet(Cli cli, AccuracySet set, string[] inputs, AccuracySettings settings)
    {
        var status = new char[inputs.Length];
        var texts = new string?[inputs.Length];
        Array.Fill(status, Outcome.Skipped);
        var budget = Stopwatch.StartNew();
        var emptyStarts = 0;
        var start = 0;
        while (start < inputs.Length)
        {
            if (budget.Elapsed > settings.SetBudget || emptyStarts >= EmptyStarts)
            {
                Console.Error.WriteLine($"{cli.Name} {set.Key}: gave up at image {start} of {inputs.Length}");
                break;
            }
            var list = Path.Combine(settings.Scratch, $"{Guid.NewGuid():N}.list");
            File.WriteAllText(list, string.Concat(inputs.Skip(start).Select(p => p + "\n")));
            var startInfo = new ProcessStartInfo(cli.Command[0]) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            foreach (var argument in (string[])[.. cli.Command[1..], "read", "decode-image", set.Symbology, list])
                startInfo.ArgumentList.Add(argument);
            using var process = Process.Start(startInfo) ?? throw new InvalidOperationException($"{cli.Name} did not start.");
            var stderr = process.StandardError.ReadToEndAsync();
            var next = 0;
            char? stopped = null;
            var threw = false;
            while (true)
            {
                var line = process.StandardOutput.ReadLineAsync();
                if (!line.Wait(settings.ImageTimeout))
                {
                    process.Kill(entireProcessTree: true);
                    stopped = Outcome.TimedOut;
                    break;
                }
                if (line.Result is not { } json)
                {
                    process.WaitForExit();
                    if (start + next < inputs.Length)
                        stopped = Outcome.Crashed;
                    break;
                }
                using var document = JsonDocument.Parse(json);
                var result = document.RootElement;
                var state = RunCommand.Text(result, "status");
                if (state == "unsupported")
                {
                    process.WaitForExit();
                    File.Delete(list);
                    return null;
                }
                var index = start + result.GetProperty("index").GetInt32();
                if (index != start + next)
                    throw new InvalidDataException($"{cli.Name} printed image {index} where {start + next} was due.");
                (status[index], texts[index]) = state switch
                {
                    "ok" => (Outcome.Text, Encoding.UTF8.GetString(Convert.FromHexString(RunCommand.Text(result, "text") ?? ""))),
                    "failed" => (Outcome.Nothing, null),
                    _ => (Outcome.Error, null),
                };
                next++;
                // A call that threw can leave the process failing the images after it, as one out of memory did, so the next image
                // starts in a new process.
                if (status[index] == Outcome.Error && start + next < inputs.Length)
                {
                    process.Kill(entireProcessTree: true);
                    threw = true;
                    break;
                }
            }
            File.Delete(list);
            if (threw)
            {
                emptyStarts = 0;
                start += next;
                continue;
            }
            if (stopped is not { } outcome)
                break;
            var stopIndex = start + next;
            status[stopIndex] = outcome;
            var message = stderr.Wait(TimeSpan.FromSeconds(10)) ? stderr.Result.Trim() : "";
            Console.Error.WriteLine($"{cli.Name} {set.Key}: {(outcome == Outcome.TimedOut ? "timed out" : $"exited {process.ExitCode}")} on {set.Images[stopIndex].Name} at {set.Images[stopIndex].Turn}. {Last(message)}");
            emptyStarts = next == 0 ? emptyStarts + 1 : 0;
            start = stopIndex + 1;
        }
        return (status, texts);
    }

    private static string Last(string text) => text.Length <= 300 ? text : "…" + text[^300..];

    /// <summary>
    /// Unpacks BoofCV's QR photographs from the set's zip: the images of the detection directory, by category. Their labels hold corners,
    /// which nothing here reads.
    /// </summary>
    public static int Unpack(string zip, string outDir)
    {
        const string prefix = "qrcodes/detection/";
        using var archive = ZipFile.OpenRead(zip);
        var count = 0;
        foreach (var entry in archive.Entries)
        {
            var relative = entry.FullName.StartsWith(prefix, StringComparison.Ordinal) ? entry.FullName[prefix.Length..] : "";
            if (relative.Count(c => c == '/') != 1 || !imageExtensions.Contains(Path.GetExtension(relative).ToLowerInvariant()))
                continue;
            var target = Path.Combine(outDir, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite: true);
            count++;
        }
        Console.Error.WriteLine($"wrote {count} photographs to {outDir}");
        return count > 0 ? 0 : 2;
    }

    /// <summary>The held-out set's source: photographs of QR codes on flat and bent surfaces.</summary>
    public const string SurfacesSource = "surfaces";

    /// <summary>
    /// Unpacks the photographs of QR codes on surfaces from the set's zip: each photograph of its flat and random directories that an
    /// annotation names, in a directory for the annotation's deformation, beside the text of the symbol the annotation names. The set's
    /// synthetic images and the photographs no annotation names are left out.
    /// </summary>
    public static int UnpackSurfaces(string zip, string outDir)
    {
        using var archive = ZipFile.OpenRead(zip);
        var count = 0;
        foreach (var dir in (string[])["flat", "random"])
        {
            var texts = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var entry in Entries($"{dir}/bitmaps/"))
            {
                var symbol = Json(entry);
                texts[Field(symbol, "id")] = Field(symbol, "data");
            }
            foreach (var entry in Entries($"{dir}/annotations/"))
            {
                var annotation = Json(entry);
                var (id, deformation) = (FileName(Field(annotation, "id")), FileName(Field(annotation, "deformation")));
                var text = texts.GetValueOrDefault(Field(annotation, "id_original")) ?? throw new InvalidDataException($"{entry.FullName} names no symbol of {dir}/bitmaps.");
                var photograph = archive.GetEntry($"{dir}/images/{id}.jpg") ?? throw new InvalidDataException($"{entry.FullName} names no photograph.");
                var target = Path.Combine(outDir, deformation, $"{id}.jpg");
                if (File.Exists(target))
                    throw new InvalidDataException($"{dir}/images/{id}.jpg is already in {deformation}.");
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                photograph.ExtractToFile(target);
                File.WriteAllText(Path.ChangeExtension(target, ".txt"), text, new UTF8Encoding(false));
                count++;
            }
        }
        Console.Error.WriteLine($"wrote {count} photographs to {outDir}");
        return count > 0 ? 0 : 2;

        IEnumerable<ZipArchiveEntry> Entries(string prefix) => archive.Entries
            .Where(e => e.FullName.StartsWith(prefix, StringComparison.Ordinal) && e.FullName.EndsWith(".json", StringComparison.Ordinal))
            .OrderBy(e => e.FullName, StringComparer.Ordinal);

        static JsonElement Json(ZipArchiveEntry entry)
        {
            using var stream = entry.Open();
            return JsonDocument.Parse(stream).RootElement.Clone();
        }

        static string Field(JsonElement element, string name) => element.GetProperty(name).GetString() ?? throw new InvalidDataException($"{name} is null.");

        // A name from the set becomes a path here, so it must be a plain file name.
        static string FileName(string name) => name.Length > 0 && name == Path.GetFileName(name) && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && name is not ("." or "..")
            ? name
            : throw new InvalidDataException($"'{name}' is not a plain file name.");
    }

    // A wrapper reads through the library it wraps, and an effort through the same decoder, so the two of a pair are one engine and neither confirms the other's read.
    private static readonly Dictionary<string, string> wrapped = new(StringComparer.Ordinal) { ["ZXingCpp"] = "zxing-cpp", ["FeatherQR Fast"] = "FeatherQR" };

    private static string Engine(string library) => wrapped.GetValueOrDefault(library, library);

    /// <summary>
    /// Scores each read. In a set with known texts a read is the image's text or another. BoofCV's set labels corners and not texts, so a
    /// text counts only when the set holds it twice: another engine read it from the same photograph, or any reader from another one.
    /// The count is a floor.
    /// </summary>
    private static AccuracyReader Score((Cli Cli, JsonElement Identity) reader, AccuracySet[] sets, Dictionary<string, string[]?> expected,
        ConcurrentDictionary<(string Cli, string Set), (char[] Status, string?[] Text)> texts, Dictionary<string, string> engines)
    {
        var engine = engines[reader.Cli.Name];
        var outcomes = new Dictionary<string, string>();
        foreach (var set in sets)
        {
            if (!texts.TryGetValue((reader.Cli.Name, set.Key), out var read))
                continue;
            var known = expected[set.Key];
            // Each text with every engine and image it was read by.
            var readers = known is null
                ? texts.Where(t => t.Key.Set == set.Key)
                    .SelectMany(t => t.Value.Text.Select((text, image) => (Text: text, Engine: engines[t.Key.Cli], Image: image)))
                    .Where(r => r.Text is not null)
                    .GroupBy(r => r.Text!, StringComparer.Ordinal)
                    .ToDictionary(g => g.Key, g => g.Select(r => (r.Engine, r.Image)).ToArray(), StringComparer.Ordinal)
                : null;
            var outcome = new char[read.Status.Length];
            for (var i = 0; i < outcome.Length; i++)
            {
                outcome[i] = read.Status[i] != Outcome.Text ? read.Status[i]
                    : known is not null ? (read.Text[i] == known[i] ? Outcome.Read : Outcome.Another)
                    : readers![read.Text[i]!].Any(r => r.Image != i || r.Engine != engine) ? Outcome.Read : Outcome.Unconfirmed;
            }
            outcomes[set.Key] = new string(outcome);
        }
        var id = reader.Identity;
        return new AccuracyReader(reader.Cli.Name, RunCommand.Text(id, "library"), RunCommand.Text(id, "libraryVersion"), RunCommand.Text(id, "runtime"), RunCommand.Text(id, "build"), outcomes);
    }

    private static string Markdown(AccuracyReport report)
    {
        var md = new StringBuilder();
        md.AppendLine("# Accuracy");
        md.AppendLine();
        md.AppendLine("Every library reads every image once, untimed, through its default build. Each is handed the same grey pixels, told the symbology, and makes the call the run times.");
        md.AppendLine("A sample set's image is read upright and at the three other right angles. Its text file names one text, and another text is the symbol in another character set or text format, or another symbol in the image. BoofCV's photographs are labelled with corners, not texts, so a text counts only when the set holds it twice: another library read it from the same photograph, or any library from another one. The ZXingCpp package wraps zxing-cpp, and FeatherQR Fast is FeatherQR at ImageDecodeEffort.Fast, so neither of a pair confirms the other's read.");
        if (report.Sets.Any(s => s.HeldOut))
            md.AppendLine("The photographs of QR codes on surfaces (Benito-Altamirano and Martínez-Carpena, Universitat de Barcelona, CC BY 4.0, doi:10.17632/m6mfwc52vk.1) are read as they are, each against its symbol's text. The set is held out from FeatherQR's development, so only its counts are given.");
        var baseline = report.Readers.FirstOrDefault();
        foreach (var set in report.Sets)
        {
            var readers = report.Readers.Where(r => r.Outcomes.ContainsKey(set.Key)).OrderByDescending(r => r.Outcomes[set.Key].Count(c => c == Outcome.Read)).ToArray();
            md.AppendLine();
            md.AppendLine(CultureInfo.InvariantCulture, $"## {set.Key}, {set.Images.Length:N0} images");
            md.AppendLine();
            md.AppendLine($"| Library | CLI | Read | {(set.KnownTexts ? "Another text" : "Unconfirmed")} | Nothing | Error | Timed out | Crashed | Skipped |");
            md.AppendLine("|---|---|---:|---:|---:|---:|---:|---:|---:|");
            foreach (var r in readers)
            {
                var o = r.Outcomes[set.Key];
                int N(char c) => o.Count(x => x == c);
                md.AppendLine(CultureInfo.InvariantCulture, $"| {r.Library} {r.LibraryVersion} | {r.Cli} | {N(Outcome.Read):N0} | {N(set.KnownTexts ? Outcome.Another : Outcome.Unconfirmed):N0} | {N(Outcome.Nothing):N0} | {N(Outcome.Error):N0} | {N(Outcome.TimedOut):N0} | {N(Outcome.Crashed):N0} | {N(Outcome.Skipped):N0} |");
            }

            var groups = set.Images.Select(i => i.Group).Distinct().ToArray();
            if (groups.Length > 1)
            {
                md.AppendLine();
                md.AppendLine("| Library | " + string.Join(" | ", groups.Select(g => $"{g} ({set.Images.Count(i => i.Group == g)})")) + " |");
                md.AppendLine("|---|" + string.Concat(groups.Select(_ => "---:|")));
                foreach (var r in readers)
                {
                    var o = r.Outcomes[set.Key];
                    md.AppendLine($"| {r.Library} | " + string.Join(" | ", groups.Select(g => Enumerable.Range(0, o.Length).Count(i => set.Images[i].Group == g && o[i] == Outcome.Read).ToString(CultureInfo.InvariantCulture))) + " |");
                }
            }

            // What the baseline leaves to another library is where its next reads are. A held-out set names none of its photographs.
            if (!set.HeldOut && baseline is not null && baseline.Outcomes.TryGetValue(set.Key, out var own))
            {
                var gap = Enumerable.Range(0, own.Length)
                    .Where(i => own[i] != Outcome.Read && readers.Any(r => r.Outcomes[set.Key][i] == Outcome.Read))
                    .Select(i => $"- {set.Images[i].Name} at {set.Images[i].Turn}: {string.Join(", ", readers.Where(r => r.Outcomes[set.Key][i] == Outcome.Read).Select(r => r.Library))}")
                    .ToArray();
                md.AppendLine();
                md.AppendLine(CultureInfo.InvariantCulture, $"Read by another library and not by {baseline.Library}: {gap.Length:N0}.");
                if (gap.Length > 0)
                {
                    md.AppendLine();
                    foreach (var line in gap)
                        md.AppendLine(line);
                }
            }
        }
        return md.ToString();
    }
}
