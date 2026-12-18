using System.Collections.Concurrent;
using System.Globalization;

namespace FeatherQR.Tests;

/// <summary>
/// The fuzz runner's own limits: a slow case is a finding, a hung case is reported while it runs, and both name the line that runs the case alone.
/// These runs take their settings from the test, not the environment, so a run by time or a replay does not change them.
/// </summary>
public class FuzzRunTest
{
    private const string Target = "runner-test";

    [Test]
    public async Task ASlowCase_IsAFinding_WithItsReplayLine_InAnyCulture()
    {
        var settings = new FuzzSettings(TimeSpan.FromMilliseconds(50), TimeSpan.FromMinutes(1), _ => { });

        var index = 0;
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
        InvalidOperationException thrown;
        try
        {
            thrown = Assert.Throws<InvalidOperationException>(() => FuzzRun.Run(Target, 5, fuzz =>
            {
                fuzz.Detail = "the slow one";
                if (index++ == 2)
                    Thread.Sleep(200);
            }, settings));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }

        await Assert.That(thrown.Message).Contains("a case runs past 0.05 s (1 cases)");
        await Assert.That(thrown.Message).Contains($"{FuzzRun.ReplayVariable}={Target}:2  the slow one");
    }

    [Test]
    public async Task AHungCase_IsReportedWhileItRuns_WithItsReplayLine()
    {
        var hangs = new ConcurrentQueue<string>();
        var report = Path.GetTempFileName();
        try
        {
            var settings = new FuzzSettings(TimeSpan.FromMinutes(1), TimeSpan.FromMilliseconds(200), hangs.Enqueue, report);
            var index = 0;

            FuzzRun.Run(Target, 3, fuzz =>
            {
                fuzz.Detail = "the hung one";
                // The case stays inside the limit's watch until the watchdog has spoken, as a real hang would.
                if (index++ == 1)
                    SpinWait.SpinUntil(() => !hangs.IsEmpty, TimeSpan.FromSeconds(10));
            }, settings);

            await Assert.That(hangs.Count).IsEqualTo(1);
            await Assert.That(hangs.Single()).Contains($"{FuzzRun.ReplayVariable}={Target}:1  the hung one");
            var written = await File.ReadAllTextAsync(report);
            await Assert.That(written).Contains("taken for a hang");
            await Assert.That(written).Contains($"### {Target}: 3 cases");
        }
        finally
        {
            File.Delete(report);
        }
    }

    [Test]
    public async Task TheReport_ListsTheSlowestCases_SlowestFirst_EachInOneCell()
    {
        var report = Path.GetTempFileName();
        try
        {
            var settings = new FuzzSettings(TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), _ => { }, report);
            var index = 0;

            FuzzRun.Run(Target, 8, fuzz =>
            {
                var i = index++;
                fuzz.Detail = $"case | {i} `x` *y*";
                Thread.Sleep(i == 6 ? 60 : i == 2 ? 30 : 0);
            }, settings);

            var rows = (await File.ReadAllLinesAsync(report)).Where(l => l.StartsWith("| ", StringComparison.Ordinal) && !l.StartsWith("| ms", StringComparison.Ordinal)).ToArray();
            await Assert.That(rows.Length).IsEqualTo(5);
            // A sleep can overrun by tens of ms on a busy runner, so the order is read from the times, not from the sleeps.
            var took = rows.Select(r => double.Parse(r.Split('|')[1], CultureInfo.InvariantCulture)).ToArray();
            await Assert.That(took.Zip(took.Skip(1)).All(p => p.First >= p.Second)).IsTrue();
            var slow = rows.SingleOrDefault(r => r.Contains($"{Target}:6", StringComparison.Ordinal));
            await Assert.That(slow).IsNotNull();
            await Assert.That(rows.Any(r => r.Contains($"{Target}:2", StringComparison.Ordinal))).IsTrue();
            // Two cells, so three bars once the escaped ones are left out.
            await Assert.That(rows.All(r => r.Replace("\\|", "", StringComparison.Ordinal).Count(c => c == '|') == 3)).IsTrue();
            await Assert.That(slow!).Contains("case \\| 6 \\`x\\` \\*y\\*");
        }
        finally
        {
            File.Delete(report);
        }
    }
}
