using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Sources;
using lunch.Persistence;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace lunch.Tests.WeeklyCheck
{
    /// <summary>What .github/workflows/weekly-check.yml runs.</summary>
    public sealed class WeeklyCheckTests(ITestOutputHelper output) : IDisposable
    {
        // Longer pauses than for players, so that a server that is down for a moment isn't reported.
        private static readonly DownloadLimits Patient = DownloadLimits.Default with
        {
            Pauses = [TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(60)],
        };

        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;

        public void Dispose()
        {
            // Git makes its files read-only, and Windows doesn't delete those.
            foreach (var file in new DirectoryInfo(root).EnumerateFiles("*", SearchOption.AllDirectories))
                file.IsReadOnly = false;

            Directory.Delete(root, recursive: true);
        }

        [RealServersFact]
        public async Task Every_blueprint_works()
        {
            using var log = new EventLog(Path.Combine(root, "source.jsonl"));
            using var settings = new Settings(Path.Combine(root, "settings.json"), log);
            using var network = new Network();
            var source = new GitSource(Path.Combine(root, "sources"), settings, network, log);

            // The game's files are for Windows. Another system needs its own Java for the loader.
            var neoForge = OperatingSystem.IsWindows()
                ? new NeoForge()
                : new NeoForge(step => (step with { Program = "java" }).RunHiddenAsync());
            var check = new BlueprintCheck(
                root,
                new WebHandler(network),
                Patient,
                (folder, downloads, events) => new GameFiles(folder, downloads, events, [neoForge]));

            var (works, summary) = await check.RunAsync(source);

            output.WriteLine(summary);

            // GitHub shows what is in this file on the page of the run.
            if (Environment.GetEnvironmentVariable("GITHUB_STEP_SUMMARY") is { Length: > 0 } summaryPath)
                await File.AppendAllTextAsync(summaryPath, summary);

            Assert.True(works, summary);
        }
    }
}
