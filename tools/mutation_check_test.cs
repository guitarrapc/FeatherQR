#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net10.0

using System.Diagnostics;

// Checks which files `report`, `evaluate` and `compare` of tools/mutation_check.cs take for results, and that they stop, naming the
// file, on a result they cannot read. Each case writes a results directory by hand and runs the tool on it; no fault is planted.
//
//   dotnet run tools/mutation_check_test.cs
//
// Run from the repository root. Exits with 1 when a case fails.

const string Tool = "tools/mutation_check.cs";
const string Caught = """[{"Class":"T","Method":"M","Detail":"","Source":"test"}]""";
const string TUnitName = "FeatherQR.Tests-linux-net10.0.tunit-report.json";
const string TUnitReport = """{"assemblyName":"FeatherQR.Tests","summary":{"total":1},"groups":[]}""";

if (!File.Exists(Tool))
{
    Console.Error.WriteLine($"no {Tool}; run from the repository root");
    return 2;
}

var root = Directory.CreateTempSubdirectory("mutation_check_test").FullName;
var failures = 0;
var cases = 0;
try
{
    if (RunDotnet("build", Tool, "--nologo") is (not 0, var buildOutput))
    {
        Console.Error.WriteLine(buildOutput);
        return 1;
    }

    // Other JSON in the directory is not a result
    Each("TUnit's report beside the results", 0, "A", ("A.result.json", Result("A", Caught)), (TUnitName, TUnitReport));
    Each("broken JSON of another's beside the results", 0, "A", ("A.result.json", Result("A", Caught)), ("other.json", "{"));
    Each("TUnit's report alone", 1, "no *.result.json", (TUnitName, TUnitReport));
    Each("an empty directory", 1, "no *.result.json");

    // A result that does not read stops the tool
    Each("a result cut short", 1, "B.result.json", ("A.result.json", Result("A", Caught)), ("B.result.json", Result("B", Caught)[..30]));
    Each("a result without its properties", 1, "B.result.json", ("A.result.json", Result("A", Caught)), ("B.result.json", "{}"));
    Each("a result that is null", 1, "B.result.json", ("A.result.json", Result("A", Caught)), ("B.result.json", "null"));
    Each("a result whose catches are null", 1, "B.result.json", ("A.result.json", Result("A", Caught)), ("B.result.json", Result("B", "null")));
    Each("a result with a null catch", 1, "B.result.json", ("A.result.json", Result("A", Caught)), ("B.result.json", Result("B", "[null]")));
    var locked = Write(("A.result.json", Result("A", Caught)), ("B.result.json", Result("B", Caught)));
    using (new FileStream(Path.Combine(locked, "B.result.json"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        Commands("a result another process holds", 1, "B.result.json", locked);

    // A result under the name it had before the suffix stops the tool, unless a later run replaced it
    Each("old results alone", 1, "A.json", ("A.json", Result("A", Caught)));
    Each("an old result beside a new one", 1, "B.json", ("A.json", Result("A", Caught)), ("A.result.json", Result("A", Caught)), ("B.json", Result("B", Caught)));
    Each("an old result cut short", 1, "B.json", ("A.result.json", Result("A", Caught)), ("B.json", "{"), ("B.build.log", ""));
    Each("an old result a later run replaced", 0, "A", ("A.json", Result("A", Caught)), ("A.result.json", Result("A", Caught)));

    // The comparison itself: a fault only the first directory catches is lost
    var before = Write(("A.result.json", Result("A", "[]")), ("B.result.json", Result("B", Caught)));
    var after = Write(("A.result.json", Result("A", "[]")), ("B.result.json", Result("B", "[]")));
    Check("compare: a lost fault", 1, "Suite: 1 -> 0, lost: B", "compare", before, after);
    Check("compare: nothing lost", 0, "Suite: 1 -> 1, lost: -", "compare", before, before);
}
finally
{
    Directory.Delete(root, recursive: true);
}
Console.WriteLine(failures == 0 ? $"{cases} cases passed" : $"{failures} of {cases} cases failed");
return failures == 0 ? 0 : 1;

static string Result(string id, string catches)
    => $$"""{"Id":"{{id}}","Index":1,"Built":true,"TimedOut":false,"Total":1,"Failed":1,"Catches":{{catches}}}""";

string Write(params (string Name, string Text)[] files)
{
    var dir = Directory.CreateDirectory(Path.Combine(root, Guid.NewGuid().ToString("N"))).FullName;
    foreach (var (name, text) in files)
        File.WriteAllText(Path.Combine(dir, name), text);
    return dir;
}

void Each(string name, int exitCode, string says, params (string Name, string Text)[] files) => Commands(name, exitCode, says, Write(files));

// The three commands load their results the same way, and each has to
void Commands(string name, int exitCode, string says, string dir)
{
    Check($"report: {name}", exitCode, says, "report", dir);
    Check($"evaluate: {name}", exitCode, exitCode == 0 ? "suite: 1 -> 1" : says, "evaluate", dir, "--keep", "T.M=.*");
    Check($"compare: {name}", exitCode, exitCode == 0 ? "Suite: 1 -> 1" : says, "compare", dir, dir);
}

// An unhandled exception fails a case whatever its exit code, as the tool reports what it refuses in a line of its own
void Check(string name, int exitCode, string says, params string[] arguments)
{
    cases++;
    var (code, output) = RunDotnet(["run", "--no-build", Tool, "--", .. arguments]);
    var passed = code == exitCode && output.Contains(says, StringComparison.Ordinal) && !output.Contains("Unhandled exception", StringComparison.Ordinal);
    if (passed)
        return;
    failures++;
    Console.Error.WriteLine($"FAILED {name}: expected exit code {exitCode} and \"{says}\", got {code} and:\n{output}");
}

static (int ExitCode, string Output) RunDotnet(params string[] arguments)
{
    var psi = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    foreach (var a in arguments)
        psi.ArgumentList.Add(a);
    using var process = Process.Start(psi)!;
    var errors = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return (process.ExitCode, output + errors.Result);
}
