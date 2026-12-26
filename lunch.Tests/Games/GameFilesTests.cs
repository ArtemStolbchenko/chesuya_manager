using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Tests.Downloading;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Games
{
    public sealed class GameFilesTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string shared;
        private readonly string folder;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();
        private readonly FakeMinecraft minecraft;
        private readonly Downloads downloads;

        public GameFilesTests()
        {
            shared = Path.Combine(root, "shared");
            folder = Path.Combine(root, "unfinished", "versions");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            minecraft = new FakeMinecraft(places);
            downloads = new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick);
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Pack_gets_its_own_game_and_shares_the_rest()
        {
            var progress = new ConcurrentQueue<(int, int)>();

            await PrepareAsync(minecraft.Publish(), progress: (done, total) => progress.Enqueue((done, total)));

            Assert.Equal(["1.20.1/1.20.1.jar", "1.20.1/1.20.1.json", "java.json"], FilesIn(folder));
            Assert.Equal("the game", File.ReadAllText(Path.Combine(folder, "1.20.1", "1.20.1.jar")));
            Assert.False(Directory.Exists(Path.Combine(folder, "arriving")));

            string a = FakeMinecraft.Sha1("a"), b = FakeMinecraft.Sha1("b");
            Assert.Equal(
                new[]
                {
                    $"assets/indexes/{minecraft.AssetIndexSha1}.json",
                    $"assets/objects/{a[..2]}/{a}",
                    $"assets/objects/{b[..2]}/{b}",
                    $"java/{minecraft.JavaSha1}/bin/javaw.exe",
                    $"java/{minecraft.JavaSha1}/lib/modules",
                    "libraries/org/test/everywhere.jar",
                    "libraries/org/test/not-osx.jar",
                    "libraries/org/test/windows.jar",
                }.Order(StringComparer.Ordinal),
                FilesIn(shared));

            // The jar, 3 libraries, 2 assets and 2 files of Java.
            Assert.Equal(Enumerable.Range(0, 9).Select(done => (done, 8)), progress);
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Second_pack_only_downloads_its_own_files()
        {
            var version = minecraft.Publish();
            await PrepareAsync(version);
            places.Asked.Clear();

            await PrepareAsync(version, Path.Combine(root, "unfinished", "second"));

            Assert.Equal(["client.jar", "java.json", "version.json"], places.Asked.Order());
        }

        [Fact]
        public async Task Damaged_shared_file_is_replaced_and_reported()
        {
            var version = minecraft.Publish();
            await PrepareAsync(version);
            var library = Path.Combine(shared, "libraries", "org", "test", "windows.jar");
            File.WriteAllText(library, "damaged");

            await PrepareAsync(version, Path.Combine(root, "unfinished", "second"));

            Assert.Equal("library windows.jar", File.ReadAllText(library));
            var warning = Assert.Single(reported);
            Assert.Equal((EventLevel.Warning, "chesuya", library), (warning.Level, warning.Pack, warning.File));
        }

        [Theory]
        [InlineData("version.json")]
        [InlineData("java.json")]
        [InlineData("index.json")]
        [InlineData("client.jar")]
        [InlineData("windows.jar")]
        [InlineData("modules")]
        public async Task Missing_or_wrong_file_leaves_nothing_half_prepared(string name)
        {
            var version = minecraft.Publish();
            var right = places.Files[name];

            foreach (var wrong in new[] { null, "wrong" })
            {
                if (wrong is null)
                    places.Files.Remove(name);
                else
                    places.Files[name] = wrong;

                var e = await Assert.ThrowsAsync<DownloadFailedException>(() => PrepareAsync(version));

                Assert.Contains($"https://test/{name}", e.Message);
                Assert.False(Directory.Exists(folder));
                Assert.DoesNotContain(FilesIn(shared), f => File.ReadAllText(Path.Combine(shared, f)) == "wrong");
            }

            places.Files[name] = right;
            await PrepareAsync(version);
            Assert.Equal(3, FilesIn(folder).Length);
        }

        [Fact]
        public async Task Full_disk_leaves_nothing_half_prepared()
        {
            var version = minecraft.Publish();
            var full = new Downloads(
                [places],
                log,
                Path.Combine(root, "kept"),
                FakePlaces.Quick,
                path => Path.GetFileName(path) == FakeMinecraft.Sha1("the game")
                    ? new FullDisk(path)
                    : File.Create(path));

            await Assert.ThrowsAsync<IOException>(() => minecraft.Files(root, full, log).PrepareAsync(version, folder));

            Assert.False(Directory.Exists(folder));
        }

        [Fact]
        public async Task Trying_again_does_not_download_the_game_again()
        {
            var version = minecraft.Publish();
            places.Files.Remove("modules");
            await Assert.ThrowsAsync<DownloadFailedException>(() => PrepareAsync(version));
            places.Files["modules"] = "java modules";
            places.Asked.Clear();

            await PrepareAsync(version);

            Assert.DoesNotContain("client.jar", places.Asked);
            Assert.Contains("modules", places.Asked);
        }

        [Fact]
        public Task Version_file_of_another_version_is_refused()
        {
            minecraft.Version["id"] = "1.20.4";
            return AssertRefusedAsync("its version file is for 1.20.4");
        }

        [Fact]
        public Task Unknown_Java_is_refused()
        {
            minecraft.Version["javaVersion"]!["component"] = "java-new";
            return AssertRefusedAsync("\"java-new\". Get a newer lunch");
        }

        [Fact]
        public Task Minecraft_with_natives_to_unpack_is_refused()
        {
            var library = minecraft.Library("old.jar");
            library["natives"] = new JsonObject { ["windows"] = "natives-windows" };
            minecraft.Libraries.Add((JsonNode)library);
            return AssertRefusedAsync("older than 1.19");
        }

        [Fact]
        public Task Rule_that_lunch_does_not_know_is_refused()
        {
            var rule = FakeMinecraft.Rule("allow", "windows");
            rule["features"] = new JsonObject();
            minecraft.Libraries.Add((JsonNode)minecraft.Library("new.jar", rule));
            return AssertRefusedAsync("features\" is not a known field");
        }

        [Theory]
        [InlineData("../../outside.jar")]
        [InlineData("C:/outside.jar")]
        [InlineData("/outside.jar")]
        [InlineData("org\\..\\..\\..\\outside.jar")]
        public async Task Library_outside_the_shared_folder_is_refused(string path)
        {
            minecraft.Libraries[0]!["downloads"]!["artifact"]!["path"] = path;
            await AssertRefusedAsync("must be a place inside");
        }

        [Fact]
        public Task Java_outside_its_folder_is_refused()
        {
            minecraft.Java["../outside.exe"] = minecraft.JavaFile("outside.exe");
            return AssertRefusedAsync("\"../outside.exe\" can't be used");
        }

        [Fact]
        public Task Two_different_files_for_one_path_are_refused()
        {
            var library = minecraft.Library("other.jar");
            library["downloads"]!["artifact"]!["path"] = "org/test/WINDOWS.jar";
            minecraft.Libraries.Add((JsonNode)library);
            return AssertRefusedAsync("two different files");
        }

        [Fact]
        public Task Unprotected_address_is_refused()
        {
            minecraft.Version["downloads"]!["client"]!["url"] = "http://test/client.jar";
            return AssertRefusedAsync("must be an https address");
        }

        private async Task AssertRefusedAsync(string reason)
        {
            var version = minecraft.Publish();

            var e = await Assert.ThrowsAsync<GameFilesException>(() => PrepareAsync(version));

            Assert.Contains(reason, e.Message);
            Assert.False(Directory.Exists(folder));
            Assert.DoesNotContain("client.jar", places.Asked);
        }

        private Task PrepareAsync(LockedVersion version, string? to = null, Action<int, int>? progress = null) =>
            minecraft.Files(root, downloads, log).PrepareAsync(version, to ?? folder, null, "chesuya", progress);

        private static string[] FilesIn(string folder) => Directory.Exists(folder)
            ? Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/'))
                .Order(StringComparer.Ordinal)
                .ToArray()
            : [];

        private sealed class FullDisk(string path) : FileStream(path, FileMode.Create)
        {
            public override void Write(ReadOnlySpan<byte> buffer) => throw new IOException("Disk full.");
        }
    }
}
