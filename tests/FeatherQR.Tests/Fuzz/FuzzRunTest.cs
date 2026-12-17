using System.Collections.Concurrent;

namespace FeatherQR.Tests;

/// <summary>The fuzz runner's own limits: a slow case is a finding, a hung case is reported while it runs, and both name the line that runs the case alone.</summary>
public class FuzzRunTest
{
    private const string Target = "runner-test";

    // A replay names one case of a real target, and these runs have none to replay.
    private static bool Replaying => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(FuzzRun.ReplayVariable));

    [Test]
    public async Task ASlowCase_IsAFinding_WithItsReplayLine()
    {
        if (Replaying)
            return;

        var limits = new FuzzLimits(TimeSpan.FromMilliseconds(50), TimeSpan.FromMinutes(1), _ => { }, null);

        var index = 0;
        var thrown = Assert.Throws<InvalidOperationException>(() => FuzzRun.Run(Target, 5, fuzz =>
        {
            fuzz.Detail = "the slow one";
            if (index++ == 2)
                Thread.Sleep(200);
        }, limits));

        await Assert.That(thrown.Message).Contains("a case runs past 0.05 s (1 cases)");
        await Assert.That(thrown.Message).Contains($"{FuzzRun.ReplayVariable}={Target}:2  the slow one");
    }

    [Test]
    public async Task AHungCase_IsReportedWhileItRuns_WithItsReplayLine()
    {
        if (Replaying)
            return;

        var hangs = new ConcurrentQueue<string>();
        var report = Path.GetTempFileName();
        try
        {
            var limits = new FuzzLimits(TimeSpan.FromMinutes(1), TimeSpan.FromMilliseconds(200), hangs.Enqueue, report);
            var index = 0;

            FuzzRun.Run(Target, 3, fuzz =>
            {
                fuzz.Detail = "the hung one";
                // The case stays inside the limit's watch until the watchdog has spoken, as a real hang would.
                if (index++ == 1)
                    SpinWait.SpinUntil(() => !hangs.IsEmpty, TimeSpan.FromSeconds(10));
            }, limits);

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
        if (Replaying)
            return;

        var report = Path.GetTempFileName();
        try
        {
            var limits = new FuzzLimits(TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), _ => { }, report);
            var index = 0;

            FuzzRun.Run(Target, 8, fuzz =>
            {
                var i = index++;
                fuzz.Detail = $"case | {i} `x` *y*";
                Thread.Sleep(i == 6 ? 60 : i == 2 ? 30 : 0);
            }, limits);

            var rows = (await File.ReadAllLinesAsync(report)).Where(l => l.StartsWith("| ", StringComparison.Ordinal) && !l.StartsWith("| ms", StringComparison.Ordinal)).ToArray();
            await Assert.That(rows.Length).IsEqualTo(5);
            await Assert.That(rows[0]).Contains($"{Target}:6");
            await Assert.That(rows[1]).Contains($"{Target}:2");
            // Three cells: the empty one before the first bar, the time, and the case.
            await Assert.That(rows.All(r => r.Replace("\\|", "", StringComparison.Ordinal).Count(c => c == '|') == 3)).IsTrue();
            await Assert.That(rows[0]).Contains("case \\| 6 \\`x\\` \\*y\\*");
        }
        finally
        {
            File.Delete(report);
        }
    }
}
