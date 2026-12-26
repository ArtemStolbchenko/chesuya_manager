using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Tests.Downloading;
using lunch.Tests.Games;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Packs
{
    public sealed class PlayPackTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string lunchFolder;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();
        private readonly FakeMinecraft minecraft;
        private readonly RefusingHandler internet = new();
        private readonly List<StartCommand> started = [];
        private Func<Task<int>> game = () => Task.FromResult(0);

        public PlayPackTests()
        {
            lunchFolder = Path.Combine(root, "lunch");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            minecraft = new FakeMinecraft(places);
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Installed_pack_starts_from_its_own_files_without_internet()
        {
            var pack = await InstallAsync(memoryMb: 6144);

            // A newer lunch may use another Java, and packs keep the one they were installed with.
            var java = minecraft.JavaSha1;
            minecraft.JavaLists.Clear();

            await PlayAsync(pack);

            var command = Assert.Single(started);
            var shared = Path.Combine(lunchFolder, "shared");
            var libraries = Path.Combine(shared, "libraries", "org", "test");
            Assert.Equal(Path.Combine(shared, "java", java, "bin", "javaw.exe"), command.Program);
            Assert.Equal(pack.GameFolder, command.Folder);
            Assert.Equal(
                [
                    "-Xmx6144M",
                    "-Donly.windows=yes",
                    "-Djava.library.path=" + Path.Combine(pack.VersionsFolder, "natives"),
                    "-cp",
                    string.Join(
                        ';',
                        Path.Combine(libraries, "everywhere.jar"),
                        Path.Combine(libraries, "windows.jar"),
                        Path.Combine(libraries, "not-osx.jar"),
                        Path.Combine(pack.VersionsFolder, "1.20.1", "1.20.1.jar")),
                    "net.minecraft.client.main.Main",
                    "--username",
                    "Notch",
                    "--gameDir",
                    pack.GameFolder,
                ],
                command.Arguments);
            Assert.True(Directory.Exists(Path.Combine(pack.VersionsFolder, "natives")));
            Assert.Equal(0, internet.Asked);
            Assert.All(reported, e => Assert.Equal(EventLevel.Info, e.Level));
        }

        [Fact]
        public async Task Arguments_for_other_systems_and_for_extras_are_left_out()
        {
            JsonObject Feature(string name) => new()
            {
                ["action"] = "allow",
                ["features"] = new JsonObject { [name] = true },
            };
            var windows10 = FakeMinecraft.Rule("allow", "windows");
            windows10["os"]!["version"] = "^10\\.";
            minecraft.JavaArguments.Clear();
            minecraft.JavaArguments.Add((JsonNode)FakeMinecraft.Argument("-Dold", FakeMinecraft.Rule("allow", "windows", "x86")));
            minecraft.JavaArguments.Add((JsonNode)FakeMinecraft.Argument(new JsonArray("-Done", "-Dtwo"), windows10));
            minecraft.GameArguments.Clear();
            minecraft.GameArguments.Add((JsonNode)FakeMinecraft.Argument("--demo", Feature("is_demo_user")));
            minecraft.GameArguments.Add((JsonNode)FakeMinecraft.Argument(
                new JsonArray("--width", "${resolution_width}"), Feature("has_custom_resolution")));

            await PlayAsync(await InstallAsync(memoryMb: 1024));

            Assert.Equal(
                ["-Xmx1024M", "-Done", "-Dtwo", "net.minecraft.client.main.Main"], Assert.Single(started).Arguments);
        }

        [Theory]
        [InlineData("lunch/packs/chesuya/versions/1.20.1/1.20.1.jar")]
        [InlineData("lunch/packs/chesuya/versions/1.20.1/1.20.1.json")]
        [InlineData("lunch/packs/chesuya/versions/java.json")]
        [InlineData("lunch/shared/libraries/org/test/windows.jar")]
        public async Task Missing_file_is_named_and_not_downloaded(string file)
        {
            var pack = await InstallAsync();
            var path = Path.Combine([root, .. file.Split('/')]);
            File.Delete(path);

            await PlayAsync(pack);

            AssertNotStarted(path);
        }

        [Fact]
        public async Task Changed_version_file_is_refused()
        {
            var pack = await InstallAsync();
            var path = Path.Combine(pack.VersionsFolder, "1.20.1", "1.20.1.json");
            File.AppendAllText(path, " ");

            await PlayAsync(pack);

            AssertNotStarted(path);
        }

        [Fact]
        public async Task Pack_with_a_loader_is_not_started_without_it()
        {
            var loader = new LoaderVersion("neoforge", "47.1.106", new LockedFile(new string('a', 40), []));

            await PlayAsync(await InstallAsync(loader: loader));

            AssertNotStarted("neoforge");
        }

        [Fact]
        public async Task Pack_can_not_be_started_or_updated_while_it_is_played()
        {
            var pack = await InstallAsync();
            var closed = new TaskCompletionSource<int>();
            var running = new TaskCompletionSource();
            game = () =>
            {
                running.SetResult();
                return closed.Task;
            };
            var playing = PlayAsync(pack);
            await running.Task;
            reported.Clear();

            await PlayAsync(pack);
            await Packs().UpdateAsync(Listed(null, null));

            Assert.Single(started);
            var problems = reported.Where(e => e.Level == EventLevel.Problem).ToList();
            Assert.Equal(2, problems.Count);
            Assert.All(problems, e => Assert.Contains("another lunch window", e.Message));

            closed.SetResult(0);
            await playing;
            game = () => Task.FromResult(0);
            await PlayAsync(pack);
            Assert.Equal(2, started.Count);
        }

        [Fact]
        public async Task Game_that_kept_running_after_lunch_was_closed_is_noticed()
        {
            var pack = await InstallAsync();
            var gameLog = Path.Combine(pack.GameFolder, "logs", "latest.log");
            Directory.CreateDirectory(Path.GetDirectoryName(gameLog)!);
            File.WriteAllText(gameLog, "Still playing.");
            reported.Clear();

            using (new FileStream(gameLog, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await PlayAsync(pack);
                await Packs().UpdateAsync(Listed(null, null));
            }

            Assert.Empty(started);
            var problems = reported.Where(e => e.Level == EventLevel.Problem).ToList();
            Assert.Equal(2, problems.Count);
            Assert.All(problems, e => Assert.Contains("still running", e.Message));

            await PlayAsync(pack);
            Assert.Single(started);
        }

        [Fact]
        public async Task Crash_leads_to_the_log_of_the_game()
        {
            var pack = await InstallAsync();
            var gameLog = Path.Combine(pack.GameFolder, "logs", "latest.log");
            game = () =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(gameLog)!);
                File.WriteAllText(gameLog, "Out of cheese.");
                return Task.FromResult(-1);
            };

            await PlayAsync(pack);

            var problem = Assert.Single(reported, e => e.Level == EventLevel.Problem);
            Assert.Equal(("chesuya", gameLog), (problem.Pack, problem.File));
            Assert.Contains("code -1", problem.Message);
        }

        [Fact]
        public async Task Crash_does_not_lead_to_the_log_of_an_earlier_game()
        {
            var pack = await InstallAsync();
            var gameLog = Path.Combine(pack.GameFolder, "logs", "latest.log");
            Directory.CreateDirectory(Path.GetDirectoryName(gameLog)!);
            File.WriteAllText(gameLog, "All fine.");
            File.SetLastWriteTimeUtc(gameLog, DateTime.UtcNow.AddMinutes(-5));
            game = () => Task.FromResult(1);

            await PlayAsync(pack);

            var problem = Assert.Single(reported, e => e.Level == EventLevel.Problem);
            Assert.Equal(pack.GameFolder, problem.File);
            Assert.Contains("before it wrote its own log", problem.Message);
        }

        [Fact]
        public async Task Java_that_can_not_be_started_is_reported()
        {
            var pack = await InstallAsync();
            game = () => throw new Win32Exception("Access denied.");

            await PlayAsync(pack);

            var problem = Assert.Single(reported, e => e.Level == EventLevel.Problem);
            Assert.Contains("Access denied.", problem.Message);
            Assert.EndsWith("javaw.exe", problem.File);
        }

        private void AssertNotStarted(string reason)
        {
            Assert.Empty(started);
            Assert.Equal(0, internet.Asked);
            var problem = Assert.Single(reported, e => e.Level == EventLevel.Problem);
            Assert.Contains(reason, problem.Message);
        }

        private async Task<Pack> InstallAsync(int? memoryMb = null, LoaderVersion? loader = null)
        {
            var downloads = new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick);
            var packs = new InstalledPacks(lunchFolder, log, downloads, minecraft.Files(lunchFolder, downloads, log));
            return (await packs.InstallAsync(Listed(memoryMb, loader)))!;
        }

        private UsableBlueprint Listed(int? memoryMb, LoaderVersion? loader) => new(
            Path.Combine(root, "source", "chesuya"),
            new Blueprint("chesuya", "Chesuya", "", minecraft.Publish(), loader, [], memoryMb));

        /// <summary>Lunch as it is after a restart without internet.</summary>
        private InstalledPacks Packs()
        {
            var network = new Network(internet, () => Task.FromResult(false));
            var downloads = new Downloads([new WebHandler(network)], log, Path.Combine(root, "kept"), FakePlaces.Quick);
            return new InstalledPacks(
                lunchFolder, log, downloads, minecraft.Files(lunchFolder, downloads, log), run: command =>
                {
                    started.Add(command);
                    return game();
                });
        }

        private async Task PlayAsync(Pack pack)
        {
            // Listing is part of it, because the window does that before anyone can press Play.
            var packs = Packs();
            Assert.Contains(await packs.ListAsync(), p => p.Id == pack.Id);
            await packs.PlayAsync(pack, "Notch");
        }

        private sealed class RefusingHandler : HttpMessageHandler
        {
            public int Asked { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellation)
            {
                Asked++;
                throw new HttpRequestException("No internet in this test.");
            }
        }
    }
}
