using System.Diagnostics;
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
/// </para>
/// </remarks>
internal sealed class FuzzRun
{
    public const string SeedVariable = "FEATHERQR_FUZZ_SEED";
    public const string SecondsVariable = "FEATHERQR_FUZZ_SECONDS";
    public const string ReplayVariable = "FEATHERQR_FUZZ_REPLAY";

    /// <summary>Every target's name, so a replay line that names none of them fails instead of running nothing.</summary>
    public static readonly string[] Targets = ["standardqr-stream", "microqr-stream", "rmqr-stream", "roundtrip", "serialized-form", "image-writer", "damaged-image", "luminance"];

    // One seed for every target in the process, so one line replays any of them.
    // A seed that does not parse is null, so a mistyped replay fails instead of running a new seed.
    private static readonly long? ProcessSeed = Environment.GetEnvironmentVariable(SeedVariable) is { Length: > 0 } given
        ? long.TryParse(given, out var seed) ? seed : null
        : Random.Shared.NextInt64();
    private const int ReportedFindings = 10;

    private readonly string _target;
    private readonly long _seed;
    private readonly Dictionary<string, (int Count, string First)> _findings = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _reached = new(StringComparer.Ordinal);
    private long _index;

    private FuzzRun(string target, long seed)
    {
        _target = target;
        _seed = seed;
    }

    /// <summary>
    /// Runs <paramref name="body"/> over <paramref name="cases"/> cases, or for the time the environment asks, and throws when a case broke a property or the run never reached one of <paramref name="mustReach"/>.
    /// </summary>
    public static void Run(string target, int cases, Action<FuzzCase> body, params string[] mustReach)
    {
        if (Array.IndexOf(Targets, target) < 0)
            throw new InvalidOperationException($"{target} is not in {nameof(FuzzRun)}.{nameof(Targets)}.");
        if (ProcessSeed is not { } processSeed)
            throw new InvalidOperationException($"{SeedVariable} is not a 64-bit integer.");
        var run = new FuzzRun(target, processSeed);

        var replay = Environment.GetEnvironmentVariable(ReplayVariable);
        if (!string.IsNullOrEmpty(replay))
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
            run.One(index, body);
            run.ThrowIfAny(1);
            return;
        }

        var ran = 0L;
        if (double.TryParse(Environment.GetEnvironmentVariable(SecondsVariable), out var seconds) && seconds > 0)
        {
            var clock = Stopwatch.StartNew();
            while (clock.Elapsed.TotalSeconds < seconds)
                run.One(ran++, body);
        }
        else
        {
            for (; ran < cases; ran++)
                run.One(ran, body);
        }

        foreach (var name in mustReach)
        {
            if (!run._reached.ContainsKey(name))
                run._findings[$"no case reached \"{name}\""] = (1, $"{SeedVariable}={run._seed}, {ran} cases");
        }
        run.ThrowIfAny(ran);
    }

    private void One(long index, Action<FuzzCase> body)
    {
        _index = index;
        var fuzz = new FuzzCase(this, new FuzzRandom(_seed, _target, index));
        try
        {
            body(fuzz);
        }
        catch (Exception e)
        {
            fuzz.Fail("the case itself threw", e);
        }
    }

    internal void Reached(string name) => _reached[name] = _reached.GetValueOrDefault(name) + 1;

    internal void Add(string what, string detail)
    {
        if (_findings.TryGetValue(what, out var seen))
            _findings[what] = (seen.Count + 1, seen.First);
        else
            _findings[what] = (1, $"{SeedVariable}={_seed} {ReplayVariable}={_target}:{_index}  {detail}");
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
internal sealed class FuzzCase(FuzzRun run, FuzzRandom random)
{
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
            var frame = new StackTrace(exception).GetFrames().Select(f => f.GetMethod()).FirstOrDefault(m => m?.DeclaringType?.Assembly == typeof(DecodeStatus).Assembly);
            what = $"{what}: {exception.GetType().Name} at {frame?.DeclaringType?.Name}.{frame?.Name}";
        }
        run.Add(what, Detail);
    }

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
