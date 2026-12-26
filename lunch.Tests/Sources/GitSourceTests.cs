using LibGit2Sharp;
using lunch.Models.Events;
using lunch.Models.Internet;
using lunch.Models.Sources;
using lunch.Persistence;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Xunit;
using Network = lunch.Models.Internet.Network;

namespace lunch.Tests.Sources
{
    /// <summary>Uses a git repo on disk in place of GitHub.</summary>
    public sealed class GitSourceTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string origin;
        private readonly string sources;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly Settings settings;
        private readonly Network network;
        private DateTimeOffset now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        private bool isOnline = true;

        public GitSourceTests()
        {
            origin = Path.Combine(root, "origin");
            sources = Path.Combine(root, "sources");
            Repository.Init(origin);
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            settings = new Settings(Path.Combine(root, "settings.json"), log);
            settings.ChangeAsync(s => s with { BlueprintRepo = origin }).Wait();
            network = new Network(isOnline: () => Task.FromResult(isOnline), gitSilenceLimit: TimeSpan.FromSeconds(20));
        }

        public void Dispose()
        {
            settings.Dispose();
            network.Dispose();
            log.Dispose();
            Delete(root);
        }

        [Fact]
        public void Address_starts_as_the_usual_repo() =>
            Assert.Equal("https://github.com/ArtemStolbchenko/chesuya", GitSource.AddressIn(new SettingsValues()));

        [Fact]
        public async Task Blueprints_of_the_repo_are_listed_and_remembered()
        {
            Commit("alpha", "Alpha");
            Assert.Null(await Start().ListKnownAsync());

            var found = await Start().ListAsync();

            var alpha = Assert.IsType<UsableBlueprint>(Assert.Single(found.Blueprints));
            Assert.Equal(("alpha", "Alpha"), (alpha.Id, alpha.Blueprint.Name));
            Assert.Null(found.Note);
            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);
            Assert.Equal(found.Blueprints, (await Start().ListKnownAsync())!.Blueprints.Select(b => alpha with { Folder = b.Folder }));
        }

        [Fact]
        public async Task Files_are_the_same_on_every_PC()
        {
            WriteOrigin(".gitattributes", "* text=auto\n");
            WriteOrigin("blueprints/alpha/files/config/a.txt", "one\ntwo\n");
            Commit("alpha", "Alpha");

            var folder = Assert.Single((await Start().ListAsync()).Blueprints).Folder;

            Assert.Equal("one\ntwo\n", File.ReadAllText(Path.Combine(folder, "files", "config", "a.txt")));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Repo_without_blueprints_gives_an_empty_list(bool hasFiles)
        {
            if (hasFiles)
            {
                WriteOrigin("readme.txt", "Hi");
                CommitAll();
            }

            var source = Start();
            Assert.Empty((await source.ListAsync()).Blueprints);

            Commit("alpha", "Alpha");
            Assert.Single((await source.ListAsync()).Blueprints);
        }

        [Fact]
        public async Task Change_is_noticed_and_leaves_the_files_of_the_older_version_alone()
        {
            Commit("alpha", "Old");
            var source = Start();
            var before = Assert.Single((await source.ListAsync()).Blueprints);

            Commit("alpha", "New");
            var after = Assert.IsType<UsableBlueprint>(Assert.Single((await source.ListAsync()).Blueprints));

            Assert.Equal("New", after.Blueprint.Name);
            Assert.NotEqual(before.Folder, after.Folder);
            Assert.Contains("Old", File.ReadAllText(Path.Combine(before.Folder, "blueprint.json")));

            // The next start doesn't need them anymore.
            await Start().ListAsync();
            Assert.False(Directory.Exists(before.Folder));
            Assert.True(Directory.Exists(after.Folder));
        }

        [Fact]
        public async Task Second_check_keeps_what_is_already_there()
        {
            Commit("alpha", "Alpha");
            var first = Assert.Single((await Start().ListAsync()).Blueprints);
            var marker = Path.Combine(CopyFolder, "marker");
            File.WriteAllText(marker, "");
            reported.Clear();

            var second = Assert.Single((await Start().ListAsync()).Blueprints);
            Assert.Equal(first.Folder, second.Folder);
            Assert.Empty(reported);

            Commit("alpha", "New");
            await Start().ListAsync();
            Assert.True(File.Exists(marker));
        }

        [Theory]
        [InlineData(0.5, "less than an hour ago")]
        [InlineData(5, "5 hours ago")]
        [InlineData(80, "3 days ago")]
        public async Task Without_internet_the_last_blueprints_are_shown_with_their_age(double hours, string age)
        {
            Commit("alpha", "Alpha");
            await Start().ListAsync();
            GoOffline();
            now += TimeSpan.FromHours(hours);
            reported.Clear();

            var found = await Start().ListAsync();

            Assert.IsType<UsableBlueprint>(Assert.Single(found.Blueprints));
            Assert.Contains("no internet", found.Note);
            Assert.Contains(age, found.Note);
            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);
        }

        [Fact]
        public async Task Without_internet_the_first_start_says_what_to_do()
        {
            GoOffline();

            var refusal = await Assert.ThrowsAsync<SourceUnavailableException>(() => Start().ListAsync());

            Assert.Contains("no internet", refusal.Message);
            Assert.Contains(origin, refusal.Message);
        }

        [Fact]
        public async Task Repo_that_is_gone_is_a_warning()
        {
            Commit("alpha", "Alpha");
            await Start().ListAsync();
            Delete(origin);
            reported.Clear();

            var found = await Start().ListAsync();

            Assert.Single(found.Blueprints);
            Assert.Contains("can't be reached", found.Note);

            // Without it, the next check would have to fetch everything again.
            Assert.NotNull(new GitCopy(CopyFolder).Latest());
            Assert.Equal(EventLevel.Warning, Assert.Single(reported).Level);
        }

        [Theory]
        [InlineData("objects")]
        [InlineData("head")]
        [InlineData("everything")]
        [InlineData("files")]
        [InlineData("index")]
        [InlineData("latest")]
        public async Task Damaged_copy_is_replaced_with_a_warning(string damaged)
        {
            Commit("alpha", "Alpha");
            var folder = Assert.Single((await Start().ListAsync()).Blueprints).Folder;
            Damage(damaged, folder);
            reported.Clear();

            var found = await Start().ListAsync();

            Assert.Equal("Alpha", Assert.IsType<UsableBlueprint>(Assert.Single(found.Blueprints)).Blueprint.Name);
            Assert.Null(found.Note);
            Assert.Contains("damaged", Assert.Single(reported, e => e.Level == EventLevel.Warning).Message);

            // It is really fixed, so the next check has nothing to say.
            reported.Clear();
            await Start().ListAsync();
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Damaged_files_are_repaired_without_internet()
        {
            Commit("alpha", "Alpha");
            Damage("files", Assert.Single((await Start().ListAsync()).Blueprints).Folder);
            GoOffline();

            var found = await Start().ListAsync();

            Assert.IsType<UsableBlueprint>(Assert.Single(found.Blueprints));
            Assert.Contains("no internet", found.Note);
        }

        [Theory]
        [InlineData(true, "didn't answer in time")]
        [InlineData(false, "no internet")]
        public async Task Silent_server_is_given_up_on(bool online, string reason)
        {
            isOnline = online;
            using var server = new TcpListener(IPAddress.Loopback, 0);
            server.Start();
            await UseAsync($"http://127.0.0.1:{((IPEndPoint)server.LocalEndpoint).Port}/repo");

            using var impatient = new Network(
                isOnline: () => Task.FromResult(isOnline), gitSilenceLimit: TimeSpan.FromSeconds(1));

            var listing = new GitSource(sources, settings, impatient, log, () => now).ListAsync();

            var refusal = await Assert.ThrowsAsync<SourceUnavailableException>(
                () => listing.WaitAsync(TimeSpan.FromSeconds(20)));
            Assert.Contains(reason, refusal.Message);
        }

        [Fact]
        public async Task Login_is_never_asked_for()
        {
            using var server = new TcpListener(IPAddress.Loopback, 0);
            server.Start();
            await UseAsync($"http://127.0.0.1:{((IPEndPoint)server.LocalEndpoint).Port}/repo");
            var answering = AskForLoginAsync(server);

            var refusal = await Assert.ThrowsAsync<SourceUnavailableException>(() => Start().ListAsync());

            Assert.Contains("doesn't exist, or not everyone may read it", refusal.Message);
            await answering;
        }

        [Fact]
        public async Task Another_address_does_not_show_the_blueprints_of_the_first()
        {
            Commit("alpha", "Alpha");
            await Start().ListAsync();

            await UseAsync(Path.Combine(root, "other"));

            Assert.Null(await Start().ListKnownAsync());
            await Assert.ThrowsAsync<SourceUnavailableException>(() => Start().ListAsync());
        }

        private string CopyFolder => Path.Combine(Directory.GetDirectories(sources).Single(), "git");

        /// <summary>A new source each time, like after a restart.</summary>
        private GitSource Start() => new(sources, settings, network, log, () => now);

        private Task UseAsync(string address) => settings.ChangeAsync(s => s with { BlueprintRepo = address });

        private void GoOffline()
        {
            isOnline = false;
            Delete(origin);
        }

        private void Damage(string what, string blueprintFolder)
        {
            var version = Path.GetFullPath(Path.Combine(blueprintFolder, "..", "..", ".."));

            switch (what)
            {
                case "objects":
                    foreach (var file in new DirectoryInfo(Path.Combine(CopyFolder, "objects"))
                        .EnumerateFiles("*", SearchOption.AllDirectories))
                    {
                        file.IsReadOnly = false;
                        File.WriteAllText(file.FullName, "damaged");
                    }

                    break;
                case "head":
                    File.Delete(Path.Combine(CopyFolder, "HEAD"));
                    break;
                case "everything":
                    Delete(CopyFolder);
                    break;
                case "files":
                    File.WriteAllText(Path.Combine(blueprintFolder, "blueprint.json"), "{");
                    break;
                case "index":
                    File.WriteAllText(Path.Combine(version, "index"), "damaged");
                    break;
                case "latest":
                    File.WriteAllText(Path.Combine(version, "..", "latest.json"), "{");
                    break;
            }
        }

        private void Commit(string id, string name)
        {
            WriteOrigin($"blueprints/{id}/blueprint.json", $$"""
                {
                  "formatVersion": 1,
                  "name": "{{name}}",
                  "minecraft": {
                    "version": "1.20.1",
                    "sha1": "0123456789abcdef0123456789abcdef01234567",
                    "from": [{ "url": "https://example.com/1.20.1.json" }]
                  }
                }
                """);
            CommitAll();
        }

        private void WriteOrigin(string path, string text)
        {
            var file = Path.Combine(origin, path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text);
        }

        private void CommitAll()
        {
            using var repo = new Repository(origin);
            Commands.Stage(repo, "*");
            var author = new Signature("Test", "test@example.com", DateTimeOffset.UnixEpoch);
            repo.Commit("Change", author, author);
        }

        private static async Task AskForLoginAsync(TcpListener server)
        {
            using var client = await server.AcceptTcpClientAsync();
            await using var stream = client.GetStream();
            _ = await stream.ReadAsync(new byte[4096]);
            await stream.WriteAsync(
                "HTTP/1.1 401 Unauthorized\r\nWWW-Authenticate: Basic realm=\"x\"\r\nContent-Length: 0\r\n\r\n"u8.ToArray());
        }

        // Git makes its files read-only, and Windows doesn't delete those.
        internal static void Delete(string folder)
        {
            foreach (var file in new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories))
                file.IsReadOnly = false;

            Directory.Delete(folder, recursive: true);
        }
    }
}
