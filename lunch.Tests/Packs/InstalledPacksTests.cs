using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Tests.Downloading;
using lunch.Tests.Games;

namespace lunch.Tests.Packs
{
    public sealed class InstalledPacksTests : IDisposable
    {
        private const string Abc = "a9993e364706816aba3e25717850c26c9cd0d89d";
        private const string Empty = "da39a3ee5e6b4b0d3255bfef95601890afd80709";

        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string lunchFolder;
        private readonly string blueprintFolder;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();
        private readonly Downloads downloads;
        private readonly FakeMinecraft minecraft;
        private readonly LockedVersion version;
        private readonly LoaderVersion loader;
        private readonly GameFiles gameFiles;

        public InstalledPacksTests()
        {
            lunchFolder = Path.Combine(root, "lunch");
            blueprintFolder = FakeBlueprint.Folder(root, "source", "chesuya");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            downloads = new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick);
            minecraft = new FakeMinecraft(places);
            version = minecraft.Publish();
            loader = minecraft.Loader.Publish();
            gameFiles = minecraft.Files(lunchFolder, downloads, log);

            Bundle("mods/a.jar", "abc");
            Bundle("config/deep/b.toml", "");
            Bundle("options.txt", "fov:90");
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Pack_has_the_bundled_files_and_a_record_of_them()
        {
            Directory.CreateDirectory(Path.Combine(blueprintFolder, "files", "resourcepacks"));

            var pack = await new InstalledPacks(lunchFolder, log, downloads, gameFiles).InstallAsync(Blueprint());

            Assert.Equal(Path.Combine(lunchFolder, "packs", "chesuya"), pack!.Folder);
            Assert.Equal(
                [
                    "game/config/deep/b.toml",
                    "game/mods/a.jar",
                    "game/options.txt",
                    "pack.json",
                    "versions/1.20.1/1.20.1.jar",
                    "versions/1.20.1/1.20.1.json",
                    "versions/java.json",
                    "versions/libraries/net/minecraft/client/1.20.1-42/client-1.20.1-42-srg.jar",
                    "versions/libraries/net/neoforged/forge/1.20.1-1.2.3/forge-1.20.1-1.2.3-client.jar",
                    "versions/libraries/net/neoforged/forge/1.20.1-1.2.3/forge-1.20.1-1.2.3-universal.jar",
                    "versions/libraries/org/loader/boot/2/boot-2.jar",
                    "versions/loader/installer.jar", "versions/loader/made.json",
                ],
                FilesIn(pack.Folder));
            Assert.Equal("abc", File.ReadAllText(Path.Combine(pack.GameFolder, "mods", "a.jar")));
            Assert.True(Directory.Exists(Path.Combine(pack.GameFolder, "resourcepacks")));

            var record = JsonNode.Parse(File.ReadAllText(Path.Combine(pack.Folder, "pack.json")))!;
            Assert.Equal(
                [
                    ("config/deep/b.toml", "da39a3ee5e6b4b0d3255bfef95601890afd80709"),
                    ("mods/a.jar", "a9993e364706816aba3e25717850c26c9cd0d89d"),
                ],
                record["files"]!.AsArray()
                    .Select(f => ((string)f!["path"]!, (string)f["sha1"]!))
                    .Where(f => f.Item1 != "options.txt")
                    .Order());
            Assert.Equal("1.20.1", (string)record["minecraft"]!["version"]!);
            Assert.Equal(version.File.Sha1, (string)record["minecraft"]!["sha1"]!);
            Assert.Equal("neoforge", (string)record["loader"]!["type"]!);

            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);
            AssertNothingUnfinished();
        }

        [Fact]
        public async Task Blueprint_without_bundled_files_can_be_installed()
        {
            Directory.Delete(Path.Combine(blueprintFolder, "files"), recursive: true);

            var pack = await new InstalledPacks(lunchFolder, log, downloads, gameFiles).InstallAsync(Blueprint());

            Assert.Empty(pack!.Record.Files);
            Assert.True(Directory.Exists(pack.GameFolder));
        }

        [Fact]
        public async Task Installed_pack_is_recognised_after_a_restart_without_its_source()
        {
            var installed = await new InstalledPacks(lunchFolder, log, downloads, gameFiles).InstallAsync(Blueprint());
            Directory.Delete(Path.Combine(root, "source"), recursive: true);

            var found = Assert.Single(await new InstalledPacks(lunchFolder, log, downloads, gameFiles).ListAsync());

            Assert.Equal(("chesuya", installed!.Folder), (found.Id, found.Folder));
            Assert.Equal("Chesuya", found.Record.Name);
            Assert.Equal(installed.Record.Loader, found.Record.Loader);
            Assert.Equal(6144, found.Record.MemoryMb);
            Assert.Equal(installed.Record.Files, found.Record.Files);
        }

        [Fact]
        public async Task First_start_has_no_packs_and_nothing_to_report()
        {
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);
            await packs.CleanUpAsync();

            Assert.Empty(await packs.ListAsync());
            Assert.Empty(reported);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("null")]
        [InlineData("{ \"name\": \"Chesuya\" }")]
        public async Task Damaged_pack_is_reported_and_does_not_hide_the_others(string? record)
        {
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);
            await packs.InstallAsync(Blueprint());
            var damaged = Directory.CreateDirectory(Path.Combine(lunchFolder, "packs", "broken")).FullName;
            if (record is not null)
                File.WriteAllText(Path.Combine(damaged, "pack.json"), record);

            Assert.Equal("chesuya", Assert.Single(await packs.ListAsync()).Id);

            var warning = Assert.Single(reported, e => e.Level == EventLevel.Warning);
            Assert.Equal("broken", warning.Pack);
            Assert.True(Directory.Exists(damaged));
        }

        [Fact]
        public async Task Downloads_are_part_of_the_pack_and_its_record()
        {
            places.Files["c"] = "abc";
            places.Files["d"] = "";
            var progress = new Reports();

            var pack = await new InstalledPacks(lunchFolder, log, downloads, gameFiles).InstallAsync(
                WithDownloads(new("mods/c.jar", From("c", Abc)), new("shaderpacks/deep/d.zip", From("d", Empty))),
                progress);

            Assert.Equal("abc", File.ReadAllText(Path.Combine(pack!.GameFolder, "mods", "c.jar")));
            Assert.Equal(
                [new("mods/c.jar", Abc), new("shaderpacks/deep/d.zip", Empty)],
                pack.Record.Files.TakeLast(2));
            Assert.Equal((new(0, 2), new(15, 15, true)), (progress.All.First(), progress.All.Last()));
            Assert.Contains(new InstallProgress(2, 2), progress.All);
            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);
            AssertNothingUnfinished();
        }

        [Fact]
        public async Task Pack_is_installed_with_a_warning_if_a_place_was_skipped()
        {
            places.Files["c"] = "abc";
            var file = new LockedFile(Abc, [new UnknownPlace("google-drive"), FakePlaces.At("c")]);

            Assert.NotNull(await new InstalledPacks(lunchFolder, log, downloads, gameFiles).InstallAsync(
                WithDownloads(new Download("mods/c.jar", file))));

            Assert.Equal([EventLevel.Warning, EventLevel.Info], reported.Select(e => e.Level));
            var warning = reported.First();
            Assert.Equal(("chesuya", "mods/c.jar"), (warning.Pack, warning.File));
            Assert.Contains("google-drive", warning.Message);
        }

        [Fact]
        public async Task One_download_that_fails_stops_the_whole_install()
        {
            places.Files["c"] = "abc";
            places.Files["d"] = "wrong";

            await AssertFailsAsync(
                new InstalledPacks(lunchFolder, log, downloads, gameFiles),
                WithDownloads(new("mods/c.jar", From("c", Abc)), new("mods/d.jar", From("d", Empty))),
                "https://test/d: It gave a different file",
                "mods/d.jar");
        }

        [Theory]
        [InlineData("client.jar", "Minecraft 1.20.1 can't be downloaded")]
        [InlineData("version.json", "Mojang's version file for Minecraft 1.20.1 can't be downloaded")]
        public async Task Minecraft_that_cannot_be_downloaded_stops_the_whole_install(string name, string reason)
        {
            places.Files.Remove(name);

            await AssertFailsAsync(new InstalledPacks(lunchFolder, log, downloads, gameFiles), Blueprint(), reason);
        }

        [Fact]
        public async Task Minecraft_that_lunch_cannot_use_stops_the_whole_install()
        {
            minecraft.JavaLists.Clear();

            await AssertFailsAsync(
                new InstalledPacks(lunchFolder, log, downloads, gameFiles), Blueprint(), "Get a newer lunch");
        }

        [Fact]
        public async Task Pack_from_before_lunch_installed_Minecraft_is_kept_and_explained()
        {
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);
            var installed = await packs.InstallAsync(Blueprint());
            Assert.Null(Assert.Single(await packs.ListAsync()).Problem);
            var path = Path.Combine(installed!.Folder, "pack.json");
            var record = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
            Assert.True(record.Remove("hasMinecraft"));
            File.WriteAllText(path, record.ToJsonString());
            reported.Clear();

            var old = Assert.Single(await packs.ListAsync());

            Assert.Contains("without Minecraft", old.Problem);
            var warning = Assert.Single(reported);
            Assert.Equal((EventLevel.Warning, old.Problem, "chesuya"), (warning.Level, warning.Message, warning.Pack));
        }

        [Fact]
        public async Task Pack_from_before_lunch_installed_loaders_is_kept_and_explained()
        {
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);
            var installed = await packs.InstallAsync(Blueprint());
            var path = Path.Combine(installed!.Folder, "pack.json");
            var record = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
            Assert.True(record.Remove("hasLoader"));
            File.WriteAllText(path, record.ToJsonString());

            var old = Assert.Single(await packs.ListAsync());

            Assert.Contains("without its loader, neoforge", old.Problem);
            Assert.Contains("install it again", old.Problem);

            await packs.PlayAsync(old, "Notch");
            Assert.DoesNotContain(reported, e => e.Message.Contains("was started"));
        }

        [Fact]
        public async Task Unknown_loader_is_refused_before_anything_is_downloaded()
        {
            places.Files["c"] = "abc";
            var blueprint = WithDownloads(new Download("mods/c.jar", From("c", Abc)));
            blueprint = blueprint with
            {
                Blueprint = blueprint.Blueprint with { Loader = loader with { Type = "fabric" } },
            };

            await AssertFailsAsync(
                new InstalledPacks(lunchFolder, log, downloads, gameFiles),
                blueprint,
                "doesn't know, called \"fabric\". Get a newer lunch");

            Assert.Empty(places.Asked);
        }

        [Fact]
        public async Task Trying_again_only_fetches_what_was_missing()
        {
            places.Files["c"] = "abc";
            places.Answers["d"] = () =>
            {
                // Fails only after the other file is done.
                SpinWait.SpinUntil(
                    () => Directory.EnumerateFiles(lunchFolder, "c.jar", SearchOption.AllDirectories).Any(),
                    TimeSpan.FromSeconds(10));
                throw new IOException("Server down.");
            };
            var blueprint = WithDownloads(new("mods/c.jar", From("c", Abc)), new("mods/d.jar", From("d", Empty)));
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);
            Assert.Null(await packs.InstallAsync(blueprint));

            places.Answers.Remove("d");
            places.Files["d"] = "";
            places.Asked.Clear();
            var pack = await packs.InstallAsync(blueprint);

            Assert.Contains("d", places.Asked);
            Assert.DoesNotContain("c", places.Asked);
            Assert.Equal("abc", File.ReadAllText(Path.Combine(pack!.GameFolder, "mods", "c.jar")));
            Assert.False(File.Exists(Path.Combine(pack.Folder, "downloads.json")));
            Assert.Empty(FilesIn(Path.Combine(root, "kept")));
        }

        [Fact]
        public async Task Downloads_are_kept_if_the_install_fails_after_them()
        {
            places.Files["c"] = "abc";
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles, path => Path.GetFileName(path) == "pack.json"
                ? new FullDisk(path)
                : File.Create(path));

            Assert.Null(await packs.InstallAsync(WithDownloads(new Download("mods/c.jar", From("c", Abc)))));

            Assert.Equal([Abc], FilesIn(Path.Combine(root, "kept")));
        }

        [Fact]
        public async Task Downloads_of_an_install_that_was_cut_off_are_used_by_the_next_one()
        {
            var game = Path.Combine(lunchFolder, "unfinished", "crashed", "game", "mods");
            Directory.CreateDirectory(game);
            File.WriteAllText(Path.Combine(game, "c.jar"), "abc");
            File.WriteAllText(
                Path.Combine(lunchFolder, "unfinished", "crashed", "downloads.json"),
                $$"""[{ "path": "mods/c.jar", "sha1": "{{Abc}}" }, { "path": "mods/d.jar", "sha1": "{{Empty}}" }]""");
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);

            await packs.CleanUpAsync();

            AssertNothingUnfinished();
            Assert.NotNull(await packs.InstallAsync(WithDownloads(new Download("mods/e.jar", From("e", Abc)))));
            Assert.DoesNotContain("e", places.Asked);
        }

        [Fact]
        public async Task Full_disk_while_downloading_stops_the_install()
        {
            places.Files["c"] = "abc";
            var full = new Downloads(
                [places], log, Path.Combine(root, "kept"), FakePlaces.Quick, path => new FullDisk(path));

            await AssertFailsAsync(
                new InstalledPacks(lunchFolder, log, full, gameFiles),
                WithDownloads(new Download("mods/c.jar", From("c", Abc))),
                "disk isn't full",
                "mods/c.jar");
        }

        [Theory]
        [InlineData("saves", "saves/c.jar", "saves")]
        [InlineData("Saves/deep/c.jar", "saves", "Saves")]
        [InlineData("mods/a.jar/c.jar", "d.jar", "mods/a.jar")]
        [InlineData("config", "d.jar", "config")]
        public async Task File_that_is_also_needed_as_a_folder_stops_the_install(
            string first, string second, string file)
        {
            await AssertFailsAsync(
                new InstalledPacks(lunchFolder, log, downloads, gameFiles),
                WithDownloads(new(first, From("c", Abc)), new(second, From("d", Abc))),
                "also needs a folder",
                file);
            Assert.Empty(places.Asked);
        }

        [Fact]
        public async Task Installing_twice_leaves_the_first_pack_alone()
        {
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles);
            var pack = await packs.InstallAsync(Blueprint());
            var options = Path.Combine(pack!.GameFolder, "options.txt");
            File.WriteAllText(options, "changed");

            Assert.Null(await packs.InstallAsync(Blueprint()));

            Assert.Contains("already installed", reported.Last().Message);
            Assert.Equal("changed", File.ReadAllText(options));
            AssertNothingUnfinished();
        }

        [Fact]
        public async Task File_that_cannot_be_read_stops_the_install()
        {
            var file = Path.Combine(blueprintFolder, "files", "mods", "a.jar");
            using var openElsewhere = new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

            await AssertFailsAsync(new InstalledPacks(lunchFolder, log, downloads, gameFiles), Blueprint(), "can't be read", "files/mods/a.jar");
        }

        [Theory]
        [InlineData("a.jar", "mods/a.jar")]
        [InlineData("pack.json", null)]
        public async Task Full_disk_stops_the_install(string fullAt, string? file)
        {
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles, path => Path.GetFileName(path) == fullAt
                ? new FullDisk(path)
                : File.Create(path));

            await AssertFailsAsync(packs, Blueprint(), "disk isn't full", file);
            Assert.NotNull(await new InstalledPacks(lunchFolder, log, downloads, gameFiles).InstallAsync(Blueprint()));
        }

        [Theory]
        [InlineData("files")]
        [InlineData("files/linked")]
        [InlineData("files/mods/linked.jar")]
        public async Task Link_that_appears_after_reading_is_refused(string link)
        {
            var blueprint = Blueprint();
            var outside = Directory.CreateDirectory(Path.Combine(root, "outside")).FullName;
            File.WriteAllText(Path.Combine(outside, "secret.txt"), "secret");
            var path = Path.Combine(blueprintFolder, link);
            if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);

            try
            {
                if (link.EndsWith(".jar"))
                    File.CreateSymbolicLink(path, Path.Combine(outside, "secret.txt"));
                else
                    Directory.CreateSymbolicLink(path, outside);
            }
            catch (Exception e) when (OperatingSystem.IsWindows() && e is (IOException or UnauthorizedAccessException))
            {
                // Windows only allows this with extra rights. CI runs on Linux.
                return;
            }

            await AssertFailsAsync(new InstalledPacks(lunchFolder, log, downloads, gameFiles), blueprint, "is a link");
            Assert.True(File.Exists(Path.Combine(outside, "secret.txt")));
        }

        [Theory]
        [InlineData("a.jar")]
        [InlineData("pack.json")]
        public async Task Closing_halfway_leaves_no_pack_and_is_cleaned_up_at_the_next_start(string closedAt)
        {
            using var reached = new SemaphoreSlim(0);
            using var goOn = new ManualResetEventSlim();
            var packs = new InstalledPacks(lunchFolder, log, downloads, gameFiles, path =>
            {
                var file = File.Create(path);
                if (Path.GetFileName(path) == closedAt)
                {
                    file.WriteByte(1);
                    file.Flush();
                    reached.Release();
                    goOn.Wait();
                    file.Position = 0;
                }

                return file;
            });

            var installing = packs.InstallAsync(Blueprint());
            var afterClosing = Path.Combine(root, "after-closing");

            try
            {
                Assert.True(await reached.WaitAsync(TimeSpan.FromSeconds(10)));

                // What is on the disk now is what a crash would leave behind.
                CopyFolder(lunchFolder, afterClosing);

                // A second lunch window doesn't touch an install that is still running.
                await new InstalledPacks(lunchFolder, log, downloads, gameFiles).CleanUpAsync();
                Assert.Empty(reported);
            }
            finally
            {
                goOn.Set();
            }

            Assert.NotNull(await installing);
            reported.Clear();

            var restarted = new InstalledPacks(afterClosing, log, downloads, gameFiles);
            Assert.Contains(FilesIn(afterClosing), f => f.StartsWith("unfinished/"));
            Assert.Empty(await restarted.ListAsync());
            await restarted.CleanUpAsync();

            Assert.DoesNotContain(FilesIn(afterClosing), f => !f.StartsWith("shared/"));
            Assert.Empty(Directory.GetFileSystemEntries(Path.Combine(afterClosing, "unfinished")));
            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);
            Assert.NotNull(await restarted.InstallAsync(Blueprint()));
        }

        private async Task AssertFailsAsync(
            InstalledPacks packs, UsableBlueprint blueprint, string reason, string? file = null)
        {
            Assert.Null(await packs.InstallAsync(blueprint));

            var problem = Assert.Single(reported);
            Assert.Equal((EventLevel.Problem, "chesuya"), (problem.Level, problem.Pack));
            Assert.Contains(reason, problem.Message);
            if (file is not null)
                Assert.Equal(file, problem.File);

            Assert.Empty(await packs.ListAsync());

            // Checked files of Minecraft are kept for the next try.
            Assert.DoesNotContain(FilesIn(lunchFolder), f => !f.StartsWith("shared/"));
            AssertNothingUnfinished();
        }

        private void AssertNothingUnfinished()
        {
            var unfinished = Path.Combine(lunchFolder, "unfinished");
            Assert.True(!Directory.Exists(unfinished) || Directory.GetFileSystemEntries(unfinished).Length == 0);
        }

        private UsableBlueprint Blueprint() => new(
            blueprintFolder,
            new Blueprint(
                "chesuya",
                "Chesuya",
                "Main pack",
                version,
                loader,
                [],
                6144));

        private UsableBlueprint WithDownloads(params Download[] wanted)
        {
            var blueprint = Blueprint();
            return blueprint with { Blueprint = blueprint.Blueprint with { Downloads = wanted } };
        }

        private static LockedFile From(string name, string sha1) => new(sha1, [FakePlaces.At(name)]);

        private void Bundle(string path, string text)
        {
            var file = Path.Combine(blueprintFolder, "files", path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text);
        }

        private static string[] FilesIn(string folder) => Directory.Exists(folder)
            ? Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/'))
                .Order(StringComparer.Ordinal)
                .ToArray()
            : [];

        /// <summary>The first failure stops the other downloads, and one of those can fail right then.</summary>
        [Fact]
        public async Task Two_downloads_that_fail_at_once_are_one_problem()
        {
            var handler = new FailsWhenStopped();
            var some = new Downloads([handler], log, Path.Combine(root, "kept"), FakePlaces.Quick);
            var blueprint = Blueprint();
            blueprint = blueprint with
            {
                Blueprint = blueprint.Blueprint with
                {
                    Downloads =
                    [
                        new Download("mods/first.jar", new LockedFile(new string('1', 40), [FakePlaces.At("first")])),
                        new Download("mods/late.jar", new LockedFile(new string('2', 40), [FakePlaces.At("late")])),
                    ],
                },
            };

            Assert.Null(await new InstalledPacks(lunchFolder, log, some, gameFiles).InstallAsync(blueprint));

            Assert.Contains("wasn't installed", Assert.Single(reported).Message);
        }

        /// <summary>"late" fails only once "first" has failed and stopped it.</summary>
        private sealed class FailsWhenStopped : IPlaceHandler
        {
            private readonly TaskCompletionSource waiting = new();

            public bool NeedsInternet => true;

            public bool Handles(Place place) => true;

            public async Task<(Stream Content, bool Continues)> OpenAsync(
                Place place, long start, CancellationToken cancellation)
            {
                if (((WebPlace)place).Url.AbsolutePath == "/late")
                {
                    waiting.TrySetResult();
                    cancellation.WaitHandle.WaitOne(TimeSpan.FromSeconds(10));
                }
                else
                {
                    await waiting.Task;
                }

                throw new NoInternetException();
            }
        }

        private static void CopyFolder(string from, string to)
        {
            foreach (var folder in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, folder)));

            // The files that are open now can't be read, and what is in them doesn't matter here.
            foreach (var file in FilesIn(from))
                File.WriteAllText(Path.Combine(to, file), "");
        }

        private sealed class Reports : IProgress<InstallProgress>
        {
            public ConcurrentQueue<InstallProgress> All { get; } = [];

            public void Report(InstallProgress value) => All.Enqueue(value);
        }

        private sealed class FullDisk(string path) : FileStream(path, FileMode.CreateNew)
        {
            public override void Write(byte[] buffer, int offset, int count) => throw new IOException("Disk full.");

            public override void Write(ReadOnlySpan<byte> buffer) => throw new IOException("Disk full.");
        }
    }
}
