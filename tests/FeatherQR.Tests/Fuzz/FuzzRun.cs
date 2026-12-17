using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace FeatherQR.Tests;

/// <summary>Which exceptions a call may throw.</summary>
internal enum FuzzThrows
{
    /// <summary>None: the arguments are ones the call takes.</summary>
    Nothing,

    /// <summary>An <see cref="ArgumentException"/>.</summary>
    Argument,

    /// <summary>What a restore documents for bytes that are not a symbol: <see cref="InvalidDataException"/> and <see cref="InvalidOperationException"/>.</summary>
    Restore,

    /// <summary><see cref="Restore"/>, and an <see cref="ArgumentException"/> for an argument beside the bytes.</summary>
    RestoreOrArgument,

    /// <summary>What a restore documents for bytes that hold every module their header names: <see cref="InvalidDataException"/>.</summary>
    RestoreWhole,
}

/// <summary>
/// Runs one fuzz target: random cases from a seed, each replayable alone.
/// </summary>
/// <remarks>
/// <para>
/// A case draws only from its own <see cref="FuzzRandom"/>, seeded by the run's seed, the target's name and the case's index, so <c>FEATHERQR_FUZZ_REPLAY=target:index</c> runs that case again with nothing before it.
/// </para>
/// <para>
/// The seed is new in every process, so every run tries cases no run has tried. <c>FEATHERQR_FUZZ_SEED</c> names the seed of a run to see again.
/// <c>FEATHERQR_FUZZ_SECONDS</c> runs each target for that long instead of its case count.
/// <c>FEATHERQR_FUZZ_REPORT</c> names a Markdown file each target appends its case count and slowest cases to.
/// </para>
/// <para>
/// A case that runs past <see cref="FuzzSettings.Slow"/> is a finding. One past <see cref="FuzzSettings.Hung"/> is taken for a hang and stops the process with its replay line, since nothing can end the case and the test host's own timeout names no case.
/// </para>
/// </remarks>
internal sealed class FuzzRun
{
    public const string SeedVariable = "FEATHERQR_FUZZ_SEED";
    public const string SecondsVariable = "FEATHERQR_FUZZ_SECONDS";
    public const string ReplayVariable = "FEATHERQR_FUZZ_REPLAY";
    public const string ReportVariable = "FEATHERQR_FUZZ_REPORT";

    /// <summary>Every target's name, so a replay line that names none of them fails instead of running nothing.</summary>
    public static readonly string[] Targets = ["standardqr-stream", "microqr-stream", "rmqr-stream", "roundtrip", "serialized-form", "image-writer", "damaged-image", "luminance", "gs1-mutated", "gs1-random"];

    // One seed for every target in the process, so one line replays any of them.
    // A seed that does not parse is null, so a mistyped replay fails instead of running a new seed.
    private static readonly long? ProcessSeed = Environment.GetEnvironmentVariable(SeedVariable) is { Length: > 0 } given
        ? long.TryParse(given, out var seed) ? seed : null
        : Random.Shared.NextInt64();
    private const int ReportedFindings = 10;
    private const int ReportedSlowest = 5;
    private static readonly object ReportLock = new();

    private readonly string _target;
    private readonly long _seed;
    private readonly Dictionary<string, (int Count, string First)> _findings = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _reached = new(StringComparer.Ordinal);
    private readonly List<(TimeSpan Took, string Line)> _slowest = [];
    private readonly FuzzSettings _settings;
    private long _index;

    // The running case, null between cases, published whole so the watchdog never pairs one case's start with another's line.
    private FuzzCase? _running;
    private bool _hangReported;

    private FuzzRun(string target, long seed, FuzzSettings settings)
    {
        _target = target;
        _seed = seed;
        _settings = settings;
    }

    /// <summary>The line that runs the current case alone.</summary>
    private string Line(long index, string detail) => $"{SeedVariable}={_seed} {ReplayVariable}={_target}:{index}  {detail}";

    /// <summary>
    /// Runs <paramref name="body"/> over <paramref name="cases"/> cases, or for the time the environment asks, and throws when a case broke a property or the run never reached one of <paramref name="mustReach"/>.
    /// </summary>
    public static void Run(string target, int cases, Action<FuzzCase> body, params string[] mustReach)
    {
        if (Array.IndexOf(Targets, target) < 0)
            throw new InvalidOperationException($"{target} is not in {nameof(FuzzRun)}.{nameof(Targets)}.");
        Run(target, cases, body, FuzzSettings.FromEnvironment, mustReach);
    }

    /// <summary><see cref="Run(string, int, Action{FuzzCase}, string[])"/> under other settings than the environment's, for the runner's own tests.</summary>
    internal static void Run(string target, int cases, Action<FuzzCase> body, FuzzSettings settings, params string[] mustReach)
    {
        if (ProcessSeed is not { } processSeed)
            throw new InvalidOperationException($"{SeedVariable} is not a 64-bit integer.");
        var run = new FuzzRun(target, processSeed, settings);

        if (settings.Replay is { } replay)
        {
            // A case replayed under a seed drawn now is another case, and would pass for the wrong reason.
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(SeedVariable)))
                throw new InvalidOperationException($"{ReplayVariable} needs the {SeedVariable} of the run it came from.");
            var at = replay.LastIndexOf(':');
            if (at < 0 || Array.IndexOf(Targets, replay[..at]) < 0 || !long.TryParse(replay.AsSpan(at + 1), out var index))
                throw new InvalidOperationException($"{ReplayVariable} is not target:index with one of the targets {string.Join(", ", Targets)}.");
            // Another target's case: this target has nothing to run.
            if (replay[..at] != target)
                return;
            run.Watched(() => run.One(index, body));
            run.ThrowIfAny(1);
            return;
        }

        var ran = 0L;
        var clock = Stopwatch.StartNew();
        run.Watched(() =>
        {
            if (settings.Seconds is { } seconds)
            {
                while (clock.Elapsed.TotalSeconds < seconds)
                    run.One(ran++, body);
            }
            else
            {
                for (; ran < cases; ran++)
                    run.One(ran, body);
            }
        });
        run.Report(ran, clock.Elapsed);

        foreach (var name in mustReach)
        {
            if (!run._reached.ContainsKey(name))
                run._findings[$"no case reached \"{name}\""] = (1, $"{SeedVariable}={run._seed}, {ran} cases");
        }
        run.ThrowIfAny(ran);
    }

    private void Watched(Action cases)
    {
        FuzzWatchdog.Watch(this);
        try
        {
            cases();
        }
        finally
        {
            FuzzWatchdog.Unwatch(this);
        }
    }

    private void One(long index, Action<FuzzCase> body)
    {
        _index = index;
        var started = Stopwatch.GetTimestamp();
        var fuzz = new FuzzCase(this, new FuzzRandom(_seed, _target, index), index, started);
        Volatile.Write(ref _running, fuzz);
        try
        {
            body(fuzz);
        }
        catch (Exception e)
        {
            fuzz.Fail("the case itself threw", e);
        }
        Volatile.Write(ref _running, null);

        var took = Stopwatch.GetElapsedTime(started);
        if (took > _settings.Slow)
            fuzz.Fail(Invariant($"a case runs past {_settings.Slow.TotalSeconds:0.###} s"), Invariant($"{took.TotalMilliseconds:F0} ms"));
        if (_slowest.Count < ReportedSlowest || took > _slowest[^1].Took)
        {
            if (_slowest.Count == ReportedSlowest)
                _slowest.RemoveAt(ReportedSlowest - 1);
            var at = 0;
            while (at < _slowest.Count && _slowest[at].Took >= took)
                at++;
            _slowest.Insert(at, (took, Line(index, fuzz.Detail)));
        }
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

    /// <summary>Called by the watchdog: whether the current case has run past the hang limit, and its line the first time it has.</summary>
    internal string? HungCase()
    {
        var running = Volatile.Read(ref _running);
        if (running is null || _hangReported || Stopwatch.GetElapsedTime(running.Started) <= _settings.Hung)
            return null;
        // Still the same case after the time was read, so that case itself has run past the limit.
        if (!ReferenceEquals(Volatile.Read(ref _running), running))
            return null;
        _hangReported = true;
        return Invariant($"{_target}: a case runs past {_settings.Hung.TotalSeconds:0.###} s, taken for a hang: {Line(running.Index, running.Detail)}");
    }

    internal void Hang(string line)
    {
        try
        {
            AppendReport($"- **{Escape(line)}**{Environment.NewLine}");
        }
        finally
        {
            _settings.OnHang(line);
        }
    }

    /// <summary>The case count and the slowest cases, appended to the report file when the environment names one.</summary>
    private void Report(long ran, TimeSpan took)
    {
        if (_settings.ReportPath is null)
            return;
        var report = new StringBuilder();
        report.AppendLine(Invariant($"### {_target}: {ran:N0} cases in {took.TotalSeconds:F0} s")).AppendLine();
        report.AppendLine("| ms | Case |").AppendLine("|---:|---|");
        foreach (var (slow, line) in _slowest)
            report.AppendLine(Invariant($"| {slow.TotalMilliseconds:F1} | {Escape(line)} |"));
        AppendReport(report.AppendLine().ToString());
    }

    private void AppendReport(string text)
    {
        if (_settings.ReportPath is not { } path)
            return;
        lock (ReportLock)
            File.AppendAllText(path, text);
    }

    // A case's detail holds generated text: it stays one table cell and one line.
    private static string Escape(string line)
    {
        var cell = line.Length > 240 ? line[..240] + "..." : line;
        var escaped = new StringBuilder(cell.Length);
        foreach (var c in cell)
        {
            if (c is '|' or '\\' or '`' or '*' or '_' or '<' or '>' or '[' or ']')
                escaped.Append('\\').Append(c);
            else
                escaped.Append(char.IsControl(c) || char.IsSurrogate(c) ? '?' : c);
        }
        return escaped.ToString();
    }

    internal void Reached(string name) => _reached[name] = _reached.GetValueOrDefault(name) + 1;

    internal void Add(string what, string detail)
    {
        if (_findings.TryGetValue(what, out var seen))
            _findings[what] = (seen.Count + 1, seen.First);
        else
            _findings[what] = (1, Line(_index, detail));
    }

    private void ThrowIfAny(long ran)
    {
        if (_findings.Count == 0)
            return;

        var message = new StringBuilder();
        message.Append(_target).Append(": ").Append(_findings.Count).Append(" broken properties in ").Append(ran).AppendLine(" cases");
        foreach (var (what, (count, first)) in _findings.OrderBy(f => f.Key, StringComparer.Ordinal).Take(ReportedFindings))
            message.Append("- ").Append(what).Append(" (").Append(count).AppendLine(" cases)").Append("  ").AppendLine(first);
        throw new InvalidOperationException(message.ToString());
    }
}

/// <summary>One case of a <see cref="FuzzRun"/>: its random source and where it reports.</summary>
internal sealed class FuzzCase(FuzzRun run, FuzzRandom random, long index, long started)
{
    /// <summary>The case's index in its run.</summary>
    public long Index { get; } = index;

    /// <summary>When the case started, as a <see cref="Stopwatch"/> timestamp.</summary>
    public long Started { get; } = started;

    /// <summary>The case's only source of randomness.</summary>
    public FuzzRandom Random { get; } = random;

    /// <summary>What the case was given, for the report.</summary>
    public string Detail { get; set; } = "";

    /// <summary>Records that the run got as far as <paramref name="name"/>, for the run's premise.</summary>
    public void Reached(string name) => run.Reached(name);

    /// <summary>Records a broken property, with what this case observed kept out of its name so one defect is one finding.</summary>
    public void Fail(string what, string observed) => run.Add(what, $"{Detail}: {observed}");

    /// <summary>Records a broken property.</summary>
    public void Fail(string what, Exception? exception = null)
    {
        if (exception is not null)
        {
            // The first frame inside the library names the place, so one defect is one finding.
            var frame = new StackTrace(exception).GetFrames().Select(f => f.GetMethod()).FirstOrDefault(m => IsLibrary(m?.DeclaringType?.Assembly));
            what = $"{what}: {exception.GetType().Name} at {frame?.DeclaringType?.Name}.{frame?.Name}";
        }
        run.Add(what, Detail);
    }

    private static bool IsLibrary(System.Reflection.Assembly? assembly)
        => assembly is not null && assembly != typeof(FuzzRun).Assembly && assembly.GetName().Name is { } name && name.StartsWith("FeatherQR", StringComparison.Ordinal);

    private static bool IsRestoreRefusal(Exception e) => e is InvalidDataException || e.GetType() == typeof(InvalidOperationException);

    /// <summary>
    /// Runs a library call whose arguments the case knows to be taken or refused: an argument exception exactly when <paramref name="refused"/>.
    /// An internal range check that surfaces as an argument exception is then a broken property, not a refusal.
    /// </summary>
    public bool Expect(string name, bool refused, Action call)
    {
        if (!refused)
            return Call(name, FuzzThrows.Nothing, call);
        if (Call(name, FuzzThrows.Argument, call))
            Fail($"{name} takes arguments it documents as refused");
        return false;
    }

    /// <summary>
    /// Runs a library call. An exception the call may throw makes this return <c>false</c>, and any other is a broken property.
    /// </summary>
    public bool Call(string name, FuzzThrows throws, Action call)
    {
        try
        {
            call();
            return true;
        }
        catch (Exception e)
        {
            var allowed = throws switch
            {
                FuzzThrows.Argument => e is ArgumentException,
                FuzzThrows.Restore => IsRestoreRefusal(e),
                FuzzThrows.RestoreOrArgument => IsRestoreRefusal(e) || e is ArgumentException,
                FuzzThrows.RestoreWhole => e is InvalidDataException,
                _ => false,
            };
            if (!allowed)
                Fail($"{name} throws", e);
            return false;
        }
    }
}

/// <summary>
/// How a run goes: past <see cref="Slow"/> a case is a finding and past <see cref="Hung"/> a hang, which <see cref="OnHang"/> is given.
/// <see cref="ReportPath"/> is the report file, <see cref="Seconds"/> the time to run instead of the case count, and <see cref="Replay"/> the one case to run.
/// </summary>
internal sealed record FuzzSettings(TimeSpan Slow, TimeSpan Hung, Action<string> OnHang, string? ReportPath = null, double? Seconds = null, string? Replay = null)
{
    /// <summary>
    /// The environment's settings.
    /// Ten seconds is far above any case's usual time, so only an input much slower than the rest reaches it.
    /// A hang stops the process, which ends every other target's run with it, so it is a minute.
    /// </summary>
    public static FuzzSettings FromEnvironment { get; } = new(TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), line => Environment.FailFast(line),
        Environment.GetEnvironmentVariable(FuzzRun.ReportVariable) is { Length: > 0 } path ? path : null,
        double.TryParse(Environment.GetEnvironmentVariable(FuzzRun.SecondsVariable), NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) && seconds > 0 ? seconds : null,
        Environment.GetEnvironmentVariable(FuzzRun.ReplayVariable) is { Length: > 0 } replay ? replay : null);
}

/// <summary>One thread for every run in the process, looking for a case that has run past its hang limit.</summary>
internal static class FuzzWatchdog
{
    private static readonly List<FuzzRun> Runs = [];
    private static Thread? _thread;

    public static void Watch(FuzzRun run)
    {
        lock (Runs)
        {
            Runs.Add(run);
            if (_thread is null)
            {
                _thread = new Thread(Loop) { IsBackground = true, Name = "fuzz watchdog" };
                _thread.Start();
            }
        }
    }

    public static void Unwatch(FuzzRun run)
    {
        lock (Runs)
            Runs.Remove(run);
    }

    private static void Loop()
    {
        while (true)
        {
            Thread.Sleep(100);
            FuzzRun[] runs;
            lock (Runs)
                runs = [.. Runs];
            foreach (var run in runs)
            {
                if (run.HungCase() is { } line)
                    run.Hang(line);
            }
        }
    }
}
