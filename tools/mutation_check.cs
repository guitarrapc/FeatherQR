#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0

using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

// Plants faults in the library one at a time and records which tests catch each: how much data a
// heavy test needs, and whether a test catches anything the rest of the suite misses.
//
//   dotnet run tools/mutation_check.cs -- validate <mutants.tsv>
//   dotnet run tools/mutation_check.cs -- run <mutants.tsv> <out-dir> [--filter <treenode-filter>]... [--tfm net10.0] [--only <id>] [--timeout <minutes>] [--project <csproj>] [--allow-dirty]
//   dotnet run tools/mutation_check.cs -- report <out-dir>
//   dotnet run tools/mutation_check.cs -- evaluate <out-dir> --keep <[Class.]Method>=<regex>...
//   dotnet run tools/mutation_check.cs -- compare <before-dir> <after-dir>
//   dotnet run tools/mutation_check.cs -- helper <path-in-the-test-project>
//
// A mutants file is tab-separated, one edit a line: id, path from the repository root, the text to
// find and the text to put in its place, both literal. The text must occur exactly once in the file.
// A '␤' in either stands for a line break, written as the file writes its own, so a line repeated
// elsewhere in the file is found with the line beside it that is not.
// Lines sharing an id are one fault, applied together. '#' starts a comment. An id names the files of its
// run, so it is letters, digits, '-' and '_', with a '.' only before a digit (so that none ends like .result),
// and no two ids of a file, BASE included, differ only in case, which Windows and macOS take for one name.
// A fault is small and of the kind the test exists to catch: a bound one step too tight, `<` for `<=`, a constant off by one.
//
//   A5	src/FeatherQR/Internals/ImageDecoders/FinderPatternFinder.RunWalk.cs	Math.Min(3 * totalLow / 14 + 1,	Math.Min((3 * totalLow + 1) / 14 + 1,
//
// `run` builds the test project in Release (a Debug.Assert would take the test host down instead of
// failing a test) and runs the suite once unchanged, which must catch nothing, then once a fault: the
// fault written into src, built, run, and the file put back from memory. The files a fault touches must
// be clean in git, so that `git checkout -- <file>` is a way back should the run be killed. `--allow-dirty`
// runs on files with changes of their own, which a killed run leaves faulted, so copy them aside first. Each run
// leaves <id>.result.json (the failed test cases and the logged sub-cases), the TRX and the logs in <out-dir>,
// where TUnit writes a JSON report of its own. `report`, `evaluate` and `compare` read the .result.json files
// alone, and stop on one they cannot read. They also stop on an <id>.json without an <id>.result.json beside it, a
// result of the tool from when it used that name: rename it, or run its fault again. A result whose name is not its
// id's stops them too, and `run` does not write over one: the old name of an id A.result is the new name of A.
// tools/mutation_check_test.cs checks what the commands read and refuse.
//
// A fault can take the test host down instead of failing a test: a read past a protected page is an
// access violation, which no test can catch. The run then ends with the system's code for the crash
// (negative on Windows, 128 and up on Unix, 7 from a host run out of process) and writes no TRX (the
// testing platform writes one for a crashed host only under --crashdump, which the tool does not pass),
// so none of its results are read, those of the tests that failed before the crash included. The fault
// counts as caught by the test the host was running: in the last stack the runtime wrote to stderr, the
// outermost method in the namespace named like the test assembly, out to the test framework's own frames
// (an async method by its state machine, so a test that crashed after an await is still found), or `?.?`
// when the stack names none. An exception the framework threw and did not catch (a filter it cannot
// parse) stops the tool, as does an exit code that is none of these and not 0 (passed), 2 (a test failed)
// or 8 (no test matched the filter). An access violation in the framework's own code, on an object a
// fault overwrote, is a crash like any other. A fault that writes zeros over such an object can instead
// end in an exception the framework catches and logs, and the test it was running then reports nothing
// while the run exits as usual: a fault run whose tests total fewer than BASE's records a catch that
// names no test (`?.?`, its source "missing"). Under --only there is no BASE to count against.
// `report` and `compare` mark what only a crash or a missing result caught, and `evaluate` keeps such a
// catch whatever sub-cases it keeps, as it names none. To see what else catches such a fault, rerun it
// with --only, a --filter that leaves the crashing test out, and a fresh <out-dir>.
//
// A test that walks many sub-cases (seeds, versions, budgets) stops at its first failure, which says
// nothing about the others. To see each, write the helper into the test project with `helper` and wrap
// each sub-case of the test for the time of the experiment:
//
//   await MutationLog.Try($"v{version} seed {seed}", async () => { ...the sub-case's asserts... });
//
// Outside `run` the wrapper only awaits the check. Under `run` a failure is logged under the class, the
// method and the key instead of failing the test, and the walk goes on. Delete the helper and the
// wrappers afterwards.
//
// `report` lists what caught each fault, the faults no test caught, and those only one method caught.
// `evaluate` asks what a smaller data set would still catch: a --keep keeps only the sub-cases or test
// cases of that method whose key or arguments match the regex, and the answer is the faults the method,
// its class and the suite would stop catching, and the fewest catches any fault is left with. After
// reducing a test for real, remove the wrappers, `run` the same faults into a second directory and
// `compare` the two: a fault a method, a class or the suite caught before and no longer does is lost.
//
// What this does not do: it knows only the faults it is given, so an axis that carries meaning (a count
// indicator band, a surrogate edge) is worth keeping even where no planted fault needs it, and it runs
// one target framework on one machine, so code that only another architecture runs is not measured.
// Nor is code only the netstandard builds compile: it builds the test project alone, which leaves those
// builds older than the faulted file, so the tests that read them (NetStandardBuildParityTest and the
// two dependency tests that call SkipIfStale) skip, and a fault there comes out not caught. With CI=true
// those tests fail instead, for the builds' age and not the fault, and a run whose results are read
// counts those failures as catches. The builds stay stale after the run until the core is built in the
// configuration the tests run in, as the skip message says.
//
// The tests run with CI set (to mutation_check, unless the caller set it), so a test that rewrites the
// file it checks when run outside CI only asserts. Otherwise SimdTiersDocTest would rewrite
// qrcode-simd-tiers.md from a faulted SimdTiers.cs, a file the tool does not put back: the next fault would
// fail it and count as its catch, and a run that ended on the SimdTiers.cs fault would leave the file
// changed. A SimdTiers.cs fault that changes a rendered table still counts as caught by SimdTiersDocTest,
// which checks the document, not the kernels. The value is not "true", which SkipIfStale takes for CI, so
// the tests above still skip.

const string LogVariable = "MUTATION_LOG";
const string Baseline = "BASE";
const string Crash = "crash";
const string Missing = "missing";
const string ResultSuffix = ".result.json";
const string TUnitReportSuffix = ".tunit-report.json";

if (args.Length == 0)
    return Usage();

try
{
    return args[0] switch
    {
        "validate" when args.Length == 2 => Validate(args[1]),
        "run" when args.Length >= 3 => Run(args[1], args[2], args[3..]),
        "report" when args.Length == 2 => Report(args[1]),
        "evaluate" when args.Length >= 4 => Evaluate(args[1], args[2..]),
        "compare" when args.Length == 3 => Compare(args[1], args[2]),
        "helper" when args.Length == 2 => Helper(args[1]),
        _ => Usage(),
    };
}
catch (ToolException e)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

static int Usage()
{
    Console.Error.WriteLine("""
        usage: mutation_check validate <mutants.tsv>
               mutation_check run <mutants.tsv> <out-dir> [--filter <treenode-filter>]... [--tfm net10.0] [--only <id>] [--timeout <minutes>] [--project <csproj>] [--allow-dirty]
               mutation_check report <out-dir>
               mutation_check evaluate <out-dir> --keep <[Class.]Method>=<regex>...
               mutation_check compare <before-dir> <after-dir>
               mutation_check helper <path-in-the-test-project>
        """);
    return 2;
}

// ---- validate -----------------------------------------------------------------------------------

static int Validate(string mutantsPath)
{
    var failed = false;
    foreach (var mutant in LoadMutants(mutantsPath))
    {
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        var problems = new List<string>();
        foreach (var edit in mutant.Edits)
        {
            if (!File.Exists(edit.Path))
            {
                problems.Add($"line {edit.Line}: no file {edit.Path}");
                continue;
            }
            var text = texts.TryGetValue(edit.Path, out var edited) ? edited : TextFile.Decode(File.ReadAllBytes(edit.Path)).Text;
            var count = TextFile.Occurrences(text, edit.Find);
            if (count != 1)
            {
                problems.Add($"line {edit.Line}: found {count} times in {edit.Path}");
                continue;
            }
            texts[edit.Path] = TextFile.Replace(text, edit.Find, edit.Replace);
        }
        failed |= problems.Count > 0;
        Console.WriteLine(problems.Count == 0 ? $"{mutant.Id,-10} ok ({mutant.Edits.Count} edit{(mutant.Edits.Count == 1 ? "" : "s")})" : $"{mutant.Id,-10} {string.Join("; ", problems)}");
    }
    return failed ? 1 : 0;
}

// ---- run ----------------------------------------------------------------------------------------

static int Run(string mutantsPath, string outDir, string[] options)
{
    var filters = new List<string>();
    var tfm = "net10.0";
    var project = "tests/FeatherQR.Tests/FeatherQR.Tests.csproj";
    string? only = null;
    var timeout = TimeSpan.FromMinutes(15);
    var allowDirty = false;
    for (var i = 0; i < options.Length; i++)
    {
        switch (options[i])
        {
            case "--filter" when i + 1 < options.Length: filters.Add(options[++i]); break;
            case "--tfm" when i + 1 < options.Length: tfm = options[++i]; break;
            case "--project" when i + 1 < options.Length: project = options[++i]; break;
            case "--only" when i + 1 < options.Length: only = options[++i]; break;
            case "--timeout" when i + 1 < options.Length: timeout = TimeSpan.FromMinutes(double.Parse(options[++i])); break;
            case "--allow-dirty": allowDirty = true; break;
            default: throw new ToolException($"unknown option {options[i]}");
        }
    }
    if (!File.Exists(project))
        throw new ToolException($"no test project at {project}; run from the repository root");

    var mutants = LoadMutants(mutantsPath);
    if (only is not null)
        mutants = mutants.Where(m => m.Id == only).ToList();
    if (mutants.Count == 0)
        throw new ToolException("no fault to run");
    if (Validate(mutantsPath) != 0)
        throw new ToolException("fix the mutants file first");

    var sequence = only is null ? mutants.Prepend(new Mutant(Baseline, [])).ToList() : mutants;
    foreach (var mutant in sequence)
        RefuseOtherResult(outDir, mutant.Id);

    var targets = mutants.SelectMany(m => m.Edits).Select(e => e.Path).Distinct().ToArray();
    var dirty = Git(["status", "--porcelain", "--", .. targets]);
    if (dirty.Length > 0 && !allowDirty)
        throw new ToolException($"files a fault touches have changes of their own, so git checkout would not restore them (--allow-dirty to go on):\n{dirty}");

    outDir = Path.GetFullPath(outDir);
    Directory.CreateDirectory(outDir);
    var projectDir = Path.GetDirectoryName(Path.GetFullPath(project))!;
    var dll = Path.Combine(projectDir, "bin", "Release", tfm, Path.GetFileNameWithoutExtension(project) + ".dll");

    Console.CancelKeyPress += (_, _) => Pending.Restore();
    var index = 0;
    int? baseTotal = null;
    foreach (var mutant in sequence)
    {
        var result = RunOne(mutant, index++, project, tfm, dll, filters, outDir, timeout);
        if (mutant.Id == Baseline)
            baseTotal = result.Total;
        // a test whose result went missing without a crash (the framework caught what the fault broke) counts against BASE's total
        else if (baseTotal is { } expected && result.Built && !result.TimedOut && result.Total < expected && !result.Catches.Any(c => c.Source == Crash))
            result = result with { Catches = [.. result.Catches, new Catch("?", "?", $"{expected - result.Total} of BASE's {expected} tests reported no result", Missing)] };
        SaveResult(outDir, result);
        var methods = result.Catches.Select(c => $"{c.Class}.{c.Method}").Distinct().Count();
        var status = !result.Built ? "BUILD FAILED" : result.TimedOut ? "TIMED OUT" : result.Catches.Count == 0 ? "not caught" : $"caught by {methods} method{(methods == 1 ? "" : "s")}";
        var crashed = result.Catches.Count(c => c.Source == Crash);
        var missing = result.Catches.Any(c => c.Source == Missing) ? $", missing {baseTotal - result.Total}" : "";
        Console.WriteLine($"{mutant.Id,-10} {status,-24} tests {result.Total}, failed {result.Failed}, logged {result.Catches.Count(c => c.Source == "log")}{(crashed > 0 ? $", crashed {crashed}" : "")}{missing}");
        if (mutant.Id == Baseline && (!result.Built || result.Catches.Count > 0))
            throw new ToolException("the unchanged suite must build and catch nothing; see the logs in " + outDir);
    }
    return 0;
}

// Moved into place once written, so that a run killed here leaves the result there was, whole. A file written over in place would also
// keep the case of the name it had where file names ignore case, and the result would not be under its id's.
static void SaveResult(string outDir, Result result)
{
    var path = Path.Combine(outDir, result.Id + ResultSuffix);
    var temporary = Path.Combine(outDir, Path.GetRandomFileName());
    try
    {
        File.WriteAllText(temporary, JsonSerializer.Serialize(result, ResultJson.Default.Result));
        File.Move(temporary, path, overwrite: true);
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
    {
        throw new ToolException($"cannot save {path}: {e.Message}");
    }
    finally
    {
        File.Delete(temporary);
    }
}

static Result RunOne(Mutant mutant, int index, string project, string tfm, string dll, List<string> filters, string outDir, TimeSpan timeout)
{
    try
    {
        Pending.Apply(mutant);
        var built = Exec("dotnet", ["build", project, "-c", "Release", "-f", tfm, "--nologo"], ".", Path.Combine(outDir, mutant.Id + ".build.log"), null, timeout, out _) == 0;
        if (!built)
            return new Result(mutant.Id, index, false, false, 0, 0, []);

        var log = Path.Combine(outDir, mutant.Id + ".kills.txt");
        File.Delete(log);
        var catches = new List<Catch>();
        int total = 0, failed = 0;
        var timedOut = false;
        List<string?> runs = filters.Count == 0 ? [null] : [.. filters];
        for (var i = 0; i < runs.Count; i++)
        {
            var trx = $"{mutant.Id}.{i}.trx";
            List<string> arguments = [dll, "--no-progress", "--report-trx", "--report-trx-filename", trx, "--results-directory", outDir];
            if (runs[i] is { } filter)
                arguments.AddRange(["--treenode-filter", filter]);
            var runLog = Path.Combine(outDir, $"{mutant.Id}.{i}.log");
            var trxPath = Path.Combine(outDir, trx);
            File.Delete(trxPath); // a crashed run writes none, and an earlier run's file must not stand in for it
            var errors = new List<string>();
            var exitCode = Exec("dotnet", arguments, Path.GetDirectoryName(dll)!, runLog, TestEnvironment(log), timeout, out var over, errors);
            timedOut |= over;
            if (!over && exitCode is not (0 or 2 or 8))
            {
                if (exitCode is not (< 0 or >= 128 or 7))
                    throw new ToolException($"{mutant.Id}: the test run exited with code {exitCode}, which the testing platform gives a run it could not complete, not a crash; see {runLog}");
                catches.Add(CrashCatch(errors, Path.GetFileNameWithoutExtension(project), exitCode, runLog));
            }
            if (File.Exists(trxPath))
            {
                var (t, f, c) = ReadTrx(trxPath);
                total += t;
                failed += f;
                catches.AddRange(c);
            }
        }
        if (File.Exists(log))
        {
            foreach (var line in File.ReadAllLines(log))
            {
                var parts = line.Split(' ', 4);
                if (parts.Length >= 3 && parts[0] == "KILL")
                    catches.Add(new Catch(parts[1], parts[2], parts.Length == 4 ? parts[3] : "", "log"));
            }
        }
        return new Result(mutant.Id, index, true, timedOut, total, failed, catches);
    }
    finally
    {
        Pending.Restore();
    }
}

// The test host's variables: the sub-case log, and CI set but not to "true" (see the header). A CI the caller set is kept.
static Dictionary<string, string> TestEnvironment(string log)
{
    Dictionary<string, string> environment = new() { [LogVariable] = log };
    if (Environment.GetEnvironmentVariable("CI") is null)
        environment["CI"] = "mutation_check";
    return environment;
}

static (int Total, int Failed, List<Catch> Catches) ReadTrx(string path)
{
    XNamespace t = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";
    var doc = XDocument.Load(path);
    var classOf = new Dictionary<string, string>(StringComparer.Ordinal);
    foreach (var test in doc.Descendants(t + "UnitTest"))
    {
        var className = (string?)test.Element(t + "TestMethod")?.Attribute("className") ?? "?";
        classOf.TryAdd((string)test.Attribute("id")!, className[(className.LastIndexOf('.') + 1)..]);
    }
    var catches = new List<Catch>();
    foreach (var result in doc.Descendants(t + "UnitTestResult"))
    {
        if ((string?)result.Attribute("outcome") != "Failed")
            continue;
        var name = (string)result.Attribute("testName")!;
        var open = name.IndexOf('(');
        var method = open < 0 ? name : name[..open];
        var arguments = open < 0 ? "" : name[(open + 1)..].TrimEnd(')');
        catches.Add(new Catch(classOf.GetValueOrDefault((string)result.Attribute("testId")!, "?"), method, arguments, "test"));
    }
    var counters = doc.Descendants(t + "Counters").FirstOrDefault();
    return ((int?)counters?.Attribute("total") ?? 0, (int?)counters?.Attribute("failed") ?? 0, catches);
}

// The test a crashed host was running, from what it wrote to stderr, where the runtime writes the crash and no test result goes: in
// the last stack after "Fatal error", "Unhandled exception", "Stack overflow" or "Process terminated" (a fail-fast), the outermost
// method in the test assembly's namespace before the frames of TUnit's engine and of the testing platform. Lines that are not frames
// (the message, an inner exception's end, a repeat count) and the frames of an assertion are passed over. An async method stands for
// its state machine's MoveNext, and a lambda's frame for the method that calls it. An unhandled exception whose first frame is the
// framework's is the framework failing, not a test. An access violation there is a fault's crash that names no test.
static Catch CrashCatch(IReadOnlyList<string> errors, string testAssembly, int exitCode, string runLog)
{
    var testNamespace = Regex.Escape(testAssembly);
    var method = new Regex($@"^at {testNamespace}\.(?:\w+\.)*(?<class>[\w+]+)\.(?<method>\w+)\(");
    var stateMachine = new Regex($@"^at {testNamespace}\.(?:\w+\.)*(?<class>[\w+]+)\+<(?<method>\w+)>d__\d+\.MoveNext\(");
    string[] markers = ["Fatal error", "Unhandled exception", "Stack overflow", "Process terminated"];
    string[] framework = ["at TUnit.Core.", "at TUnit.Engine.", "at TUnit.Generated.", "at Microsoft.Testing."];
    var start = -1;
    for (var i = 0; i < errors.Count; i++)
    {
        if (markers.Any(m => errors[i].StartsWith(m, StringComparison.Ordinal)))
            start = i;
    }
    string cls = "?", name = "?";
    var firstFrame = true;
    for (var i = start + 1; start >= 0 && i < errors.Count; i++)
    {
        var line = errors[i].TrimStart();
        if (!line.StartsWith("at ", StringComparison.Ordinal))
            continue;
        if (framework.Any(f => line.StartsWith(f, StringComparison.Ordinal)))
        {
            if (firstFrame && errors[start].StartsWith("Unhandled exception", StringComparison.Ordinal))
                throw new ToolException($"the test framework failed, not a test ({errors[start]}); see {runLog}");
            break;
        }
        firstFrame = false;
        if ((method.Match(line) is { Success: true } m ? m : stateMachine.Match(line)) is { Success: true } frame)
            (cls, name) = (frame.Groups["class"].Value, frame.Groups["method"].Value);
    }
    return new Catch(cls, name, $"test host crashed, exit code {exitCode}", Crash);
}

// ---- report, evaluate, compare --------------------------------------------------------------------

static int Report(string dir)
{
    var results = LoadResults(dir).Where(r => r.Id != Baseline).ToList();
    var caughtBy = results.ToDictionary(r => r.Id, r => r.Catches.GroupBy(MethodOf).ToDictionary(g => g.Key, g => g.Count()));
    foreach (var r in results)
    {
        var methods = caughtBy[r.Id];
        var what = !r.Built ? "build failed" : methods.Count == 0 ? "not caught" : string.Join(", ", methods.OrderByDescending(m => m.Value).Select(m => $"{m.Key} ({m.Value})"));
        var crashed = r.Catches.Count(c => c.Source == Crash);
        var missing = r.Catches.FirstOrDefault(c => c.Source == Missing)?.Detail;
        Console.WriteLine($"{r.Id,-10} {what}{(crashed > 0 ? $"; the test host crashed in {crashed} run{(crashed == 1 ? "" : "s")}" : "")}{(missing is null ? "" : $"; {missing}")}");
    }
    // a crashed run reads no results, and a missing result names no test, so a fault only they caught may be caught by more methods than these
    bool ByUnnamedOnly(Result r) => r.Catches.Count > 0 && r.Catches.All(NamesNoTest);
    Console.WriteLine();
    Console.WriteLine($"Not caught: {Join(results.Where(r => r.Built && caughtBy[r.Id].Count == 0).Select(r => r.Id))}");
    Console.WriteLine($"Caught by one method only: {Join(results.Where(r => caughtBy[r.Id].Count == 1).Select(r => $"{r.Id} ({caughtBy[r.Id].Keys.Single()}{(ByUnnamedOnly(r) ? ", by a crash or a missing result" : "")})"))}");
    Console.WriteLine();
    Console.WriteLine("Per method: faults caught, and caught by no other method");
    foreach (var method in caughtBy.Values.SelectMany(m => m.Keys).Distinct().Order())
    {
        var catching = results.Where(r => caughtBy[r.Id].ContainsKey(method)).ToList();
        var alone = catching.Where(r => caughtBy[r.Id].Count == 1).ToList();
        var crashes = alone.Count(ByUnnamedOnly);
        Console.WriteLine($"  {method}: {catching.Count}, alone {alone.Count}{(crashes > 0 ? $" ({crashes} by a crash or a missing result)" : "")}");
    }
    if (results.Any(ByUnnamedOnly))
        Console.WriteLine("A crashed run reads no results and a missing result names no test: a fault caught by them alone may be caught by more methods; see `run` in the header.");
    return 0;
}

static int Evaluate(string dir, string[] options)
{
    var keeps = new List<(string Method, Regex Pattern)>();
    for (var i = 0; i < options.Length; i++)
    {
        if (options[i] != "--keep" || i + 1 >= options.Length)
            throw new ToolException("expected --keep <[Class.]Method>=<regex>");
        var spec = options[++i];
        var eq = spec.IndexOf('=');
        if (eq <= 0)
            throw new ToolException($"expected <[Class.]Method>=<regex>, not {spec}");
        keeps.Add((spec[..eq], new Regex(spec[(eq + 1)..])));
    }
    var results = LoadResults(dir).Where(r => r.Id != Baseline).ToList();
    // a crash or a missing result names no sub-case, so which kept ones would still catch the fault is unknown: its catch is kept, and listed
    bool Kept(Catch c) => NamesNoTest(c) || keeps.Where(k => Matches(c, k.Method)).All(k => k.Pattern.IsMatch(c.Detail));
    var crashKept = results.Where(r => r.Catches.Any(c => NamesNoTest(c) && keeps.Any(k => Matches(c, k.Method)))).Select(r => r.Id).ToList();
    if (crashKept.Count > 0)
        Console.WriteLine($"kept whatever the sub-cases, as a crash or a missing result names none: {Join(crashKept)}");

    foreach (var (method, pattern) in keeps)
    {
        var before = results.Where(r => r.Catches.Any(c => Matches(c, method))).ToList();
        var left = before.Select(r => (r.Id, Count: r.Catches.Count(c => Matches(c, method) && Kept(c)))).ToList();
        var lost = left.Where(l => l.Count == 0).Select(l => l.Id);
        var fewest = left.Where(l => l.Count > 0).OrderBy(l => l.Count).FirstOrDefault();
        Console.WriteLine($"{method} keeping /{pattern}/: {before.Count} -> {before.Count - lost.Count()} faults, lost: {Join(lost)}{(fewest.Id is null ? "" : $", fewest catches left: {fewest.Count} ({fewest.Id})")}");
    }
    foreach (var cls in results.SelectMany(r => r.Catches).Where(c => keeps.Any(k => Matches(c, k.Method))).Select(c => c.Class).Distinct().Order())
    {
        var before = results.Where(r => r.Catches.Any(c => c.Class == cls)).Select(r => r.Id).ToList();
        var after = results.Where(r => r.Catches.Any(c => c.Class == cls && Kept(c))).Select(r => r.Id).ToHashSet();
        Console.WriteLine($"class {cls}: {before.Count} -> {after.Count} faults, lost: {Join(before.Where(id => !after.Contains(id)))}");
    }
    var suiteBefore = results.Where(r => r.Catches.Count > 0).Select(r => r.Id).ToList();
    var suiteAfter = results.Where(r => r.Catches.Any(Kept)).Select(r => r.Id).ToHashSet();
    Console.WriteLine($"suite: {suiteBefore.Count} -> {suiteAfter.Count} faults, lost: {Join(suiteBefore.Where(id => !suiteAfter.Contains(id)))}");
    return 0;
}

static int Compare(string beforeDir, string afterDir)
{
    var before = LoadResults(beforeDir).Where(r => r.Id != Baseline).ToDictionary(r => r.Id);
    var after = LoadResults(afterDir).Where(r => r.Id != Baseline).ToDictionary(r => r.Id);
    var ids = before.Keys.Where(after.ContainsKey).Order().ToList();
    var missing = before.Keys.Except(after.Keys).Concat(after.Keys.Except(before.Keys)).ToList();
    if (missing.Count > 0)
        Console.WriteLine($"Run in only one of the two: {Join(missing)}");

    var anyLost = false;
    void Level(string title, Func<Catch, string> key)
    {
        Console.WriteLine(title);
        var keys = ids.SelectMany(id => before[id].Catches.Concat(after[id].Catches)).Select(key).Distinct().Order();
        foreach (var k in keys)
        {
            var b = ids.Where(id => before[id].Catches.Any(c => key(c) == k)).ToList();
            var a = ids.Where(id => after[id].Catches.Any(c => key(c) == k)).ToHashSet();
            var lost = b.Where(id => !a.Contains(id)).ToList();
            // a crash is credited to the crashing test the scheduler reached first, which can change between runs, and a missing result
            // names no test: a loss only they caught is marked and does not fail the comparison (the suite level below still does)
            var crashOnly = lost.Where(id => before[id].Catches.Where(c => key(c) == k).All(NamesNoTest)).ToHashSet();
            anyLost |= lost.Any(id => !crashOnly.Contains(id));
            Console.WriteLine($"  {k}: {b.Count} -> {a.Count}{(lost.Count > 0 ? $", lost: {Join(lost.Select(id => crashOnly.Contains(id) ? id + " (by a crash or a missing result)" : id))}" : "")}");
        }
    }
    Level("Per method:", MethodOf);
    Level("Per class:", c => c.Class);
    var suiteLost = ids.Where(id => before[id].Catches.Count > 0 && after[id].Catches.Count == 0).ToList();
    anyLost |= suiteLost.Count > 0;
    Console.WriteLine($"Suite: {ids.Count(id => before[id].Catches.Count > 0)} -> {ids.Count(id => after[id].Catches.Count > 0)}, lost: {Join(suiteLost)}");
    return anyLost ? 1 : 0;
}

// ---- helper -------------------------------------------------------------------------------------

static int Helper(string path)
{
    if (File.Exists(path))
        throw new ToolException($"{path} exists already");
    File.WriteAllText(path, $$"""
        using System.Runtime.CompilerServices;

        namespace FeatherQR.Tests;

        // TEMPORARY, written by tools/mutation_check.cs for the time of an experiment: delete it and its wrappers afterwards.
        internal static class MutationLog
        {
            private static readonly object Gate = new();
            private static readonly string? LogPath = Environment.GetEnvironmentVariable("{{LogVariable}}");

            /// <summary>Awaits the check; under mutation_check a failure is logged under the key instead of failing the test, so every sub-case reports.</summary>
            public static async Task Try(string key, Func<Task> check, [CallerFilePath] string file = "", [CallerMemberName] string method = "")
            {
                if (LogPath is null)
                {
                    await check();
                    return;
                }
                try
                {
                    await check();
                }
                catch (Exception)
                {
                    Caught(key, file, method);
                }
            }

            /// <summary>Logs a sub-case as caught, for a check that counts instead of throwing (the first trial that finds a violation, say).</summary>
            public static void Caught(string key, [CallerFilePath] string file = "", [CallerMemberName] string method = "")
            {
                if (LogPath is null)
                    return;
                lock (Gate)
                    File.AppendAllText(LogPath, $"KILL {Path.GetFileNameWithoutExtension(file)} {method} {key.Replace('\n', ' ')}{Environment.NewLine}");
            }
        }

        """);
    Console.WriteLine($"Wrote {path}. Wrap each sub-case in MutationLog.Try(key, ...), and delete the file and the wrappers after the experiment.");
    return 0;
}

// ---- shared -------------------------------------------------------------------------------------

static List<Mutant> LoadMutants(string path)
{
    var edits = new List<(string Id, Edit Edit)>();
    var ids = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    var lineNumber = 0;
    foreach (var line in File.ReadLines(path))
    {
        lineNumber++;
        if (line.Length == 0 || line.StartsWith('#'))
            continue;
        var parts = line.Split('\t');
        if (parts.Length != 4 || parts[0].Length == 0 || parts[2].Length == 0)
            throw new ToolException($"{path}:{lineNumber}: expected id, path, find and replace, separated by tabs");
        var id = parts[0];
        if (!Regex.IsMatch(id, @"^[A-Za-z0-9_-]+(\.[0-9][A-Za-z0-9_-]*)*\z"))
            throw new ToolException($"{path}:{lineNumber}: the id {id} names files, so it takes letters, digits, '-' and '_', and a '.' only before a digit");
        if (id.Length + ResultSuffix.Length > 255)
            throw new ToolException($"{path}:{lineNumber}: the id is {id.Length} characters long, and with {ResultSuffix} would pass the 255 a file name may have");
        if (id.Equals(Baseline, StringComparison.OrdinalIgnoreCase))
            throw new ToolException($"{path}:{lineNumber}: {Baseline} is the unchanged run's id");
        if (!ids.TryAdd(id, id) && ids[id] != id)
            throw new ToolException($"{path}:{lineNumber}: the ids {ids[id]} and {id} differ only in case, and would name the same files on Windows and macOS");
        edits.Add((parts[0], new Edit(parts[1].Replace('\\', '/'), parts[2], parts[3], lineNumber)));
    }
    return edits.GroupBy(e => e.Id).Select(g => new Mutant(g.Key, g.Select(e => e.Edit).ToList())).ToList();
}

// The test framework writes JSON of its own into the directory, so a result is told by its suffix. One that does not read, or that has
// the name results had before the suffix, stops the tool: left out, its fault would be missing from the answer without a word.
static List<Result> LoadResults(string dir)
{
    if (!Directory.Exists(dir))
        throw new ToolException($"no directory {dir}");
    var results = Directory.GetFiles(dir, "*" + ResultSuffix).Select(LoadResult).OrderBy(r => r.Index).ToList();
    var ids = results.Select(r => r.Id).ToHashSet(StringComparer.Ordinal);
    var old = Directory.GetFiles(dir, "*.json").Where(f => !f.EndsWith(ResultSuffix, StringComparison.Ordinal) && !ids.Contains(Path.GetFileNameWithoutExtension(f)) && IsOldResult(f))
        .Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal).ToList();
    if (old.Count > 0)
        throw new ToolException($"{dir} holds results named as before {ResultSuffix}: {Join(old)}; rename each <id>.json to <id>{ResultSuffix}, or, where that name is too long, shorten the id and run the fault again into a fresh directory");
    if (results.Count == 0)
        throw new ToolException($"no *{ResultSuffix} in {dir}; is it the <out-dir> of a `run`?");
    return results;
}

// An <id>.json is told from other JSON by the build log `run` leaves for each fault, which a result cut short has too, or by what it
// holds, which a result copied without its logs still has. One that cannot be opened may be a result, so it stops the tool. Without a
// build log, the name of TUnit's report, which every run leaves, is taken to be TUnit's.
static bool IsOldResult(string path)
{
    var id = Path.GetFileNameWithoutExtension(path);
    if (File.Exists(Path.Combine(Path.GetDirectoryName(path)!, id + ".build.log")))
        return true;
    if (path.EndsWith(TUnitReportSuffix, StringComparison.Ordinal))
        return false;
    try
    {
        return ReadResult(path).Id == id;
    }
    catch (JsonException)
    {
        return false;
    }
}

static Result LoadResult(string path)
{
    Result result;
    try
    {
        result = ReadResult(path);
    }
    catch (JsonException e)
    {
        throw new ToolException($"{path} is not a result of `run`: {e.Message}");
    }
    if (result.Id + ResultSuffix != Path.GetFileName(path))
        throw new ToolException($"{path} holds the result of {result.Id}, which belongs in {result.Id}{ResultSuffix}; rename it, or run its fault again into a fresh directory");
    return result;
}

// Stops a run that would write a result over that of another id. One that does not read is what a rerun is for.
static void RefuseOtherResult(string outDir, string id)
{
    var path = Path.Combine(outDir, id + ResultSuffix);
    if (!File.Exists(path))
        return;
    try
    {
        if (ReadResult(path).Id is var other && other != id)
            throw new ToolException($"{path} holds the result of {other}, which the result of {id} would replace; rename it to {other}{ResultSuffix}, or use a fresh <out-dir>");
    }
    catch (JsonException)
    {
    }
}

// Throws a JsonException for a file that is no result, and a ToolException for one that cannot be read, which says nothing of what it is.
static Result ReadResult(string path)
{
    string text;
    try
    {
        text = File.ReadAllText(path);
    }
    catch (Exception e) when (e is IOException or UnauthorizedAccessException)
    {
        throw new ToolException($"cannot read {path}: {e.Message}");
    }
    var result = JsonSerializer.Deserialize(text, ResultJson.Default.Result);
    // the serializer's null checks do not reach a list's elements
    if (result is null || result.Catches.Any(c => c is null))
        throw new JsonException("it holds a null");
    return result;
}

static string MethodOf(Catch c) => $"{c.Class}.{c.Method}";

// a catch that no test's own result gives: a crashed host's, or a test that reported nothing
static bool NamesNoTest(Catch c) => c.Source is Crash or Missing;

static bool Matches(Catch c, string method) => method.Contains('.') ? MethodOf(c) == method : c.Method == method;

static string Join(IEnumerable<string> items) => items.Any() ? string.Join(", ", items) : "-";

static string Git(string[] arguments)
{
    var psi = new ProcessStartInfo("git") { RedirectStandardOutput = true, UseShellExecute = false };
    foreach (var a in arguments)
        psi.ArgumentList.Add(a);
    using var process = Process.Start(psi)!;
    var output = process.StandardOutput.ReadToEnd().Trim();
    process.WaitForExit();
    return output;
}

// Runs a process with its stdout and stderr in one log, line by line as they come, and stderr's lines also go to errors, in their order.
static int Exec(string file, IEnumerable<string> arguments, string workingDirectory, string logPath, Dictionary<string, string>? environment, TimeSpan timeout, out bool timedOut, List<string>? errors = null)
{
    var psi = new ProcessStartInfo(file) { WorkingDirectory = workingDirectory, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    foreach (var a in arguments)
        psi.ArgumentList.Add(a);
    if (environment is not null)
    {
        foreach (var (name, value) in environment)
            psi.Environment[name] = value;
    }
    using var log = new StreamWriter(logPath);
    using var process = new Process { StartInfo = psi };
    process.OutputDataReceived += (_, e) => { if (e.Data is not null) lock (log) log.WriteLine(e.Data); };
    process.ErrorDataReceived += (_, e) =>
    {
        if (e.Data is null)
            return;
        lock (log)
        {
            log.WriteLine(e.Data);
            errors?.Add(e.Data);
        }
    };
    process.Start();
    process.BeginOutputReadLine();
    process.BeginErrorReadLine();
    timedOut = !process.WaitForExit(timeout);
    if (timedOut)
        process.Kill(entireProcessTree: true);
    process.WaitForExit();
    return timedOut ? -1 : process.ExitCode;
}

sealed record Edit(string Path, string Find, string Replace, int Line);

sealed record Mutant(string Id, List<Edit> Edits);

sealed record Catch(string Class, string Method, string Detail, string Source);

sealed record Result(string Id, int Index, bool Built, bool TimedOut, int Total, int Failed, List<Catch> Catches);

sealed class ToolException(string message) : Exception(message);

[JsonSourceGenerationOptions(WriteIndented = true, RespectRequiredConstructorParameters = true, RespectNullableAnnotations = true)]
[JsonSerializable(typeof(Result))]
partial class ResultJson : JsonSerializerContext;

/// <summary>The files of the fault being run, as they were: written back after the run, and on Ctrl+C.</summary>
static class Pending
{
    private static readonly Lock Gate = new();
    private static Dictionary<string, byte[]> originals = [];

    public static void Apply(Mutant mutant)
    {
        lock (Gate)
        {
            foreach (var group in mutant.Edits.GroupBy(e => e.Path))
            {
                var bytes = File.ReadAllBytes(group.Key);
                originals[group.Key] = bytes;
                var (text, bom) = TextFile.Decode(bytes);
                foreach (var edit in group)
                    text = TextFile.Replace(text, edit.Find, edit.Replace);
                File.WriteAllBytes(group.Key, TextFile.Encode(text, bom));
            }
        }
    }

    public static void Restore()
    {
        lock (Gate)
        {
            foreach (var (path, bytes) in originals)
                File.WriteAllBytes(path, bytes);
            originals = [];
        }
    }
}

/// <summary>Source files as UTF-8 text, their byte order mark and line endings kept as they were.</summary>
static class TextFile
{
    public static (string Text, bool Bom) Decode(byte[] bytes)
    {
        var bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        return (new UTF8Encoding(false).GetString(bytes, bom ? 3 : 0, bytes.Length - (bom ? 3 : 0)), bom);
    }

    public static byte[] Encode(string text, bool bom)
    {
        var encoded = new UTF8Encoding(false).GetBytes(text);
        return bom ? [0xEF, 0xBB, 0xBF, .. encoded] : encoded;
    }

    public static int Occurrences(string text, string find)
    {
        find = WithLineBreaks(find, text);
        var count = 0;
        for (var at = text.IndexOf(find, StringComparison.Ordinal); at >= 0; at = text.IndexOf(find, at + find.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    public static string Replace(string text, string find, string replace)
    {
        find = WithLineBreaks(find, text);
        var at = text.IndexOf(find, StringComparison.Ordinal);
        return string.Concat(text.AsSpan(0, at), WithLineBreaks(replace, text), text.AsSpan(at + find.Length));
    }

    // A '␤' is a line break in the file's own line ending
    private static string WithLineBreaks(string value, string text)
        => value.Contains('␤') ? value.Replace("␤", text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n", StringComparison.Ordinal) : value;
}
