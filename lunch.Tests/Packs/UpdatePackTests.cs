using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Tests.Downloading;
using lunch.Tests.Games;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Packs
{
    public sealed class UpdatePackTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string lunchFolder;
        private readonly string blueprintFolder;
        private readonly string game;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();
        private readonly Downloads downloads;
        private readonly FakeMinecraft minecraft;
        private readonly LockedVersion version;
        private readonly LoaderVersion loader;
        private readonly InstalledPacks packs;

        public UpdatePackTests()
        {
            lunchFolder = Path.Combine(root, "lunch");
            blueprintFolder = Path.Combine(root, "source", "chesuya");
            game = Path.Combine(lunchFolder, "packs", "chesuya", "game");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            downloads = new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick);
            minecraft = new FakeMinecraft(places);
            version = minecraft.Publish();
            loader = minecraft.Loader.Publish();
            packs = Packs();
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Theory]
        [InlineData("mods")]
        [InlineData("resourcepacks")]
        [InlineData("shaderpacks")]
        public async Task Mods_and_packs_follow_the_blueprint_and_the_players_own_stay(string folder)
        {
            await InstallAsync(
                [($"{folder}/same", "same"), ($"{folder}/replaced", "1"), ($"{folder}/removed", "x")],
                ($"{folder}/web-same", "same"), ($"{folder}/web-1", "web 1"));
            Write($"{folder}/players", "mine");
            places.Asked.Clear();

            var pack = await UpdateAsync(
                [($"{folder}/same", "same"), ($"{folder}/replaced", "2"), ($"{folder}/added", "new")],
                ($"{folder}/web-same", "same"), ($"{folder}/web-2", "web 2"));

            AssertGame(
                ($"{folder}/added", "new"),
                ($"{folder}/players", "mine"),
                ($"{folder}/replaced", "2"),
                ($"{folder}/same", "same"),
                ($"{folder}/web-2", "web 2"),
                ($"{folder}/web-same", "same"));
            Assert.Equal([$"{folder}/web-2"], places.Asked);
            Assert.DoesNotContain(pack!.Record.Files, f => f.Path.EndsWith("players"));
            Assert.Contains(
                "added: 2, replaced: 1, removed: 2", Assert.Single(reported, e => e.Level == EventLevel.Info).Message);
            Assert.Single(reported);
            await AssertUpToDateAsync();
        }

        [Fact]
        public async Task Settings_are_replaced_only_if_the_player_did_not_change_them()
        {
            await InstallAsync(
                [("config/a", "1"), ("config/b", "1"), ("config/deleted", "1"), ("config/gone", "1"),
                    ("config/gone-changed", "1"), ("kubejs/c.js", "1")]);
            Write("config/b", "mine");
            Write("config/gone-changed", "mine");
            Write("config/made-by-a-mod", "x");
            File.Delete(InGame("config/deleted"));

            await UpdateAsync([("config/a", "2"), ("config/b", "2"), ("config/deleted", "2"), ("kubejs/c.js", "2")]);

            (string, string)[] expected =
            [
                ("config/a", "2"), ("config/b", "mine"), ("config/gone-changed", "mine"),
                ("config/made-by-a-mod", "x"), ("kubejs/c.js", "2"),
            ];
            AssertGame(expected);
            Assert.Contains("2 settings files", Assert.Single(reported).Message);
            await AssertUpToDateAsync();

            // Still the player's at the update after that.
            await UpdateAsync([("config/a", "2"), ("config/b", "3"), ("config/deleted", "3"), ("kubejs/c.js", "2")]);
            AssertGame(expected);
        }

        [Fact]
        public async Task Options_worlds_and_screenshots_are_never_touched()
        {
            await InstallAsync(
                [("options.txt", "1"), ("saves/shipped/level.dat", "1"), ("saves/shipped/region", "1"), ("mods/a", "1")]);
            Write("saves/mine/level.dat", "mine");
            Write("screenshots/a.png", "mine");

            // Even a file that is still exactly as lunch wrote it stays.
            BlueprintIs([("options.txt", "2"), ("saves/shipped/region", "2"), ("saves/new/level.dat", "2"),
                ("screenshots/a.png", "2"), ("mods/a", "1")]);
            await AssertUpToDateAsync();
            await UpdateAsync([("options.txt", "2"), ("saves/shipped/region", "2"), ("saves/new/level.dat", "2"),
                ("screenshots/a.png", "2"), ("mods/a", "2")]);

            AssertGame(
                ("mods/a", "2"),
                ("options.txt", "1"),
                ("saves/mine/level.dat", "mine"),
                ("saves/shipped/level.dat", "1"),
                ("saves/shipped/region", "1"),
                ("screenshots/a.png", "mine"));
        }

        [Fact]
        public async Task Options_are_not_added_by_an_update()
        {
            await InstallAsync([("mods/a", "1")]);

            await UpdateAsync([("mods/a", "2"), ("options.txt", "1")]);

            AssertGame(("mods/a", "2"));
        }

        [Theory]
        [InlineData("mods/x.jar")]
        [InlineData("config/x.toml")]
        public async Task File_of_the_player_in_the_place_of_a_new_one_stays_with_a_warning(string path)
        {
            await InstallAsync([]);
            Write(path, "mine");

            await UpdateAsync([(path, "2")]);

            AssertGame((path, "mine"));
            var warning = Assert.Single(reported, e => e.Level == EventLevel.Warning);
            Assert.Equal((path, "chesuya"), (warning.File, warning.Pack));
            Assert.Contains(path, warning.Message);
            await AssertUpToDateAsync();

            // It never becomes lunch's.
            await UpdateAsync([(path, "3")]);
            AssertGame((path, "mine"));
            await UpdateAsync([]);
            AssertGame((path, "mine"));
        }

        [Fact]
        public async Task Players_file_stays_even_if_the_blueprint_had_the_same_one_for_a_while()
        {
            await InstallAsync([]);
            Write("mods/x.jar", "same");

            await UpdateAsync([("mods/x.jar", "same")]);
            Assert.DoesNotContain(reported, e => e.Level != EventLevel.Info);
            await UpdateAsync([]);

            AssertGame(("mods/x.jar", "same"));
        }

        [Fact]
        public async Task Folder_or_file_of_the_player_where_the_other_is_needed_stays()
        {
            await InstallAsync([]);
            Write("config/a/mine", "mine");
            Write("config/b", "mine");

            await UpdateAsync([("config/a", "2"), ("config/b/deep/c", "2"), ("mods/d", "2")]);

            AssertGame(("config/a/mine", "mine"), ("config/b", "mine"), ("mods/d", "2"));
            Assert.Equal(2, reported.Count(e => e.Level == EventLevel.Warning));
        }

        [Fact]
        public async Task Mod_that_the_player_changed_stays_with_a_warning()
        {
            await InstallAsync([("mods/a", "1"), ("mods/b", "1"), ("mods/deleted", "1")]);
            Write("mods/a", "mine");
            Write("mods/b", "mine");
            File.Delete(InGame("mods/deleted"));

            await UpdateAsync([("mods/a", "2"), ("mods/deleted", "1")]);

            AssertGame(("mods/a", "mine"), ("mods/b", "mine"), ("mods/deleted", "1"));
            Assert.Equal(
                ["mods/a", "mods/b"],
                reported.Where(e => e.Level == EventLevel.Warning).Select(e => e.File).Order());
        }

        [Fact]
        public async Task Name_and_memory_are_updated_too()
        {
            await InstallAsync([]);
            var changed = BlueprintIs([]);
            changed = changed with { Blueprint = changed.Blueprint with { Name = "New name", MemoryMb = 1 } };
            Assert.True(await packs.HasUpdateAsync(changed, Assert.Single(await packs.ListAsync())));

            await packs.UpdateAsync(changed);

            var pack = Assert.Single(await packs.ListAsync());
            Assert.Equal(("New name", 1), (pack.Record.Name, pack.Record.MemoryMb));
            Assert.False(await packs.HasUpdateAsync(changed, pack));
        }

        [Fact]
        public async Task Download_that_fails_leaves_the_pack_as_it_was_and_the_rest_is_kept()
        {
            await InstallAsync([("mods/a", "1")], ("mods/b", "1"));
            var before = Everything(lunchFolder);
            var blueprint = BlueprintIs([("mods/a", "2")], ("mods/c", "3"));
            places.Files.Clear();

            var pack = await packs.UpdateAsync(blueprint);

            Assert.NotNull(pack);
            Assert.Equal(before, Everything(lunchFolder));
            Assert.Contains("still as it was", Assert.Single(reported).Message);
            Assert.Equal("mods/c", reported.Single().File);
        }

        [Fact]
        public async Task File_in_use_leaves_the_pack_as_it_was()
        {
            await InstallAsync([("mods/a", "1"), ("mods/b", "1")]);
            var before = Everything(lunchFolder);
            BlueprintIs([("mods/a", "2")]);

            using (new FileStream(InGame("mods/b"), FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.NotNull(await packs.UpdateAsync(blueprint!));

            Assert.Equal(before, Everything(lunchFolder));
            var problem = Assert.Single(reported);
            Assert.Equal((EventLevel.Problem, "mods/b"), (problem.Level, problem.File));
            Assert.Contains("Close Minecraft", problem.Message);
        }

        [Fact]
        public async Task File_changed_while_downloading_counts_as_changed()
        {
            await InstallAsync([("config/a", "1")]);
            BlueprintIs([("config/a", "2")], ("mods/b", "1"));
            places.Before = () =>
            {
                Write("config/a", "mine");
                return Task.CompletedTask;
            };

            await packs.UpdateAsync(blueprint!);

            AssertGame(("config/a", "mine"), ("mods/b", "1"));
        }

        [Fact]
        public async Task File_changed_at_the_last_moment_is_not_lost()
        {
            await InstallAsync([("config/a", "1"), ("mods/b", "1")]);
            BlueprintIs([("config/a", "2"), ("mods/b", "2")]);
            var changing = Packs((from, to, replace) =>
            {
                if (from == InGame("config/a"))
                    File.WriteAllText(from, "mine");
                File.Move(from, to, replace);
            });

            await changing.UpdateAsync(blueprint!);

            AssertGame(("config/a", "mine"), ("mods/b", "1"));
            Assert.Equal(EventLevel.Problem, Assert.Single(reported).Level);
        }

        [Fact]
        public async Task Linked_folder_is_refused()
        {
            await InstallAsync([("mods/a", "1")]);
            var elsewhere = Path.Combine(root, "elsewhere");
            Directory.Move(InGame("mods"), elsewhere);

            try
            {
                Directory.CreateSymbolicLink(InGame("mods"), elsewhere);
            }
            catch (Exception e) when (OperatingSystem.IsWindows() && e is (IOException or UnauthorizedAccessException))
            {
                // Windows only allows this with extra rights. CI runs on Linux.
                return;
            }

            await UpdateAsync([("mods/a", "2")]);

            Assert.Contains("is a link", Assert.Single(reported).Message);
            Assert.Equal("1", File.ReadAllText(Path.Combine(elsewhere, "a")));
        }

        /// <summary>
        /// Copies the disk before and after every single move, which is what closing lunch at that
        /// moment leaves behind. Each copy must become the old pack, or the new one after the last move.
        /// </summary>
        [Fact]
        public async Task Closing_at_any_moment_leaves_the_old_pack_or_the_new_one()
        {
            var (before, after) = await PrepareBigUpdateAsync();
            var moments = new List<string>();

            await Packs(Snapshotting(moments)).UpdateAsync(blueprint!);

            Assert.Equal(after, Contents(lunchFolder));
            Assert.True(moments.Count > 10);

            for (var i = 0; i < moments.Count; i++)
            {
                reported.Clear();
                var restarted = Packs(folder: moments[i]);
                var pack = Assert.Single(await restarted.ListAsync());

                // Only the last copy was made after pack.json had been replaced.
                var isDone = i == moments.Count - 1;
                Assert.Equal(isDone ? after : before, Contents(moments[i]));
                Assert.Equal(isDone ? 0 : 1, reported.Count(e => e.Level == EventLevel.Warning));
                Assert.False(Directory.Exists(Path.Combine(pack.Folder, "update")));

                Assert.NotNull(await restarted.UpdateAsync(blueprint!));
                Assert.Equal(after, Contents(moments[i]));
            }
        }

        [Fact]
        public async Task Closing_while_putting_files_back_loses_nothing_either()
        {
            var (before, _) = await PrepareBigUpdateAsync();
            var moments = new List<string>();
            await Packs(Snapshotting(moments)).UpdateAsync(blueprint!);

            // Just before pack.json is replaced, so that there is as much as possible to put back.
            var moments2 = new List<string>();
            var halfway = moments[^2];
            await Packs(Snapshotting(moments2, halfway), halfway).ListAsync();

            Assert.Equal(before, Contents(halfway));
            Assert.True(moments2.Count > 10);

            foreach (var moment in moments2)
            {
                Assert.Single(await Packs(folder: moment).ListAsync());
                Assert.Equal(before, Contents(moment));
            }
        }

        [Fact]
        public async Task Move_that_fails_at_any_moment_puts_everything_back()
        {
            var (before, after) = await PrepareBigUpdateAsync();
            var moves = new List<(string From, string To)>();
            var copy = Copy(lunchFolder);
            await Packs((from, to, replace) =>
            {
                moves.Add((Path.GetRelativePath(copy, from), Path.GetRelativePath(copy, to)));
                File.Move(from, to, replace);
            }, copy).UpdateAsync(blueprint!);
            Assert.Equal(after, Contents(copy));

            // Each of them waits for two seconds before giving up.
            var results = await Task.WhenAll(moves.Select(async move =>
            {
                var folder = Copy(lunchFolder);
                var failing = Packs((from, to, replace) =>
                {
                    if (Path.GetRelativePath(folder, from) == move.From && Path.GetRelativePath(folder, to) == move.To)
                        throw new IOException("In use.");
                    File.Move(from, to, replace);
                }, folder);
                return (Pack: await failing.UpdateAsync(blueprint!), Contents: Contents(folder));
            }));

            Assert.All(results, result =>
            {
                Assert.NotNull(result.Pack);
                Assert.Equal(before, result.Contents);
            });
            Assert.Equal(moves.Count, reported.Count(e => e.Level == EventLevel.Problem));
        }

        [Fact]
        public async Task Pack_that_cannot_be_put_back_yet_is_not_offered_until_it_is()
        {
            var (before, _) = await PrepareBigUpdateAsync();
            var moments = new List<string>();
            await Packs(Snapshotting(moments)).UpdateAsync(blueprint!);
            var halfway = moments[^2];
            reported.Clear();

            Assert.Empty(await Packs((_, _, _) => throw new IOException("In use."), halfway).ListAsync());

            var problem = Assert.Single(reported);
            Assert.Equal(EventLevel.Problem, problem.Level);
            Assert.Contains("don't delete", problem.Message);

            Assert.Single(await Packs(folder: halfway).ListAsync());
            Assert.Equal(before, Contents(halfway));
        }

        [Fact]
        public async Task Running_update_is_left_alone_by_other_windows()
        {
            var (_, after) = await PrepareBigUpdateAsync();
            var looked = 0;
            var updating = Packs((from, to, replace) =>
            {
                var other = Packs();
                Assert.Single(other.ListAsync().GetAwaiter().GetResult());
                other.CleanUpAsync().GetAwaiter().GetResult();
                looked++;
                File.Move(from, to, replace);
            });

            await updating.UpdateAsync(blueprint!);

            Assert.True(looked > 5);
            Assert.Equal(after, Contents(lunchFolder));
            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);
        }

        [Fact]
        public async Task Blueprint_that_is_gone_removes_nothing_from_the_pack()
        {
            await InstallAsync([("mods/a.jar", "1"), ("config/a", "1")]);
            var before = Contents(lunchFolder);
            BlueprintIs([("mods/a.jar", "2"), ("config/a", "2")]);
            Directory.Delete(blueprintFolder, recursive: true);

            await packs.UpdateAsync(blueprint!);

            Assert.Equal(before, Contents(lunchFolder));
            Assert.Contains("The blueprint isn't there anymore", Assert.Single(reported).Message);
        }

        [Fact]
        public async Task Blueprint_that_is_gone_is_not_an_update()
        {
            await InstallAsync([("mods/a.jar", "1")]);
            Directory.Delete(blueprintFolder, recursive: true);

            await AssertUpToDateAsync();

            Assert.Equal(EventLevel.Warning, Assert.Single(reported).Level);
        }

        [Fact]
        public async Task Blueprint_that_is_gone_is_not_installed_without_its_files()
        {
            BlueprintIs([("mods/a.jar", "1")]);
            Directory.Delete(blueprintFolder, recursive: true);

            Assert.Null(await packs.InstallAsync(blueprint!));

            Assert.Contains("The blueprint isn't there anymore", Assert.Single(reported).Message);
        }

        [Fact]
        public async Task Settings_that_were_kept_are_named()
        {
            await InstallAsync([("config/a.toml", "1"), ("config/b.toml", "1")]);
            Write("config/a.toml", "mine");
            Write("config/b.toml", "mine");

            await UpdateAsync([("config/a.toml", "2")]);

            Assert.Contains("config/b.toml, config/a.toml", Assert.Single(reported).Message);
        }

        private UsableBlueprint? blueprint;

        private InstalledPacks Packs(Action<string, string, bool>? moveFile = null, string? folder = null) =>
            new(
                folder ?? lunchFolder,
                log,
                downloads,
                minecraft.Files(folder ?? lunchFolder, downloads, log),
                moveFile: moveFile);

        /// <summary>Adds, replaces and removes files, also in folders that are new or need to go.</summary>
        private async Task<(string[] Before, string[] After)> PrepareBigUpdateAsync()
        {
            await InstallAsync(
                [("mods/replaced", "1"), ("mods/removed", "1"), ("config/a", "1"), ("config/changed", "1"),
                    ("config/file-to-folder", "1"), ("options.txt", "1")],
                ("mods/web-1", "web 1"));
            Write("config/changed", "mine");
            Write("mods/players", "mine");
            Write("saves/world/level.dat", "mine");
            var before = Contents(lunchFolder);

            BlueprintIs(
                [("mods/replaced", "2"), ("config/a", "2"), ("config/changed", "2"),
                    ("config/file-to-folder/deep/b", "2"), ("new/folder/c", "2"), ("options.txt", "2")],
                ("mods/web-2", "web 2"));

            var copy = Copy(lunchFolder);
            await Packs(folder: copy).UpdateAsync(blueprint!);
            reported.Clear();
            return (before, Contents(copy));
        }

        private Action<string, string, bool> Snapshotting(List<string> moments, string? folder = null) =>
            (from, to, replace) =>
            {
                moments.Add(Copy(folder ?? lunchFolder));
                File.Move(from, to, replace);
                moments.Add(Copy(folder ?? lunchFolder));
            };

        private string Copy(string folder)
        {
            var copy = Path.Combine(root, "copies", Guid.NewGuid().ToString("N"));

            foreach (var item in Directory.EnumerateDirectories(folder, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(copy, Path.GetRelativePath(folder, item)));

            foreach (var item in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories))
            {
                if (Path.GetExtension(item) != ".lock")
                    File.Copy(item, Path.Combine(copy, Path.GetRelativePath(folder, item)));
            }

            return copy;
        }

        private async Task InstallAsync(
            (string Path, string Text)[] bundled, params (string Path, string Text)[] downloaded)
        {
            Assert.NotNull(await packs.InstallAsync(BlueprintIs(bundled, downloaded)));
            reported.Clear();
        }

        private async Task<Pack?> UpdateAsync(
            (string Path, string Text)[] bundled, params (string Path, string Text)[] downloaded)
        {
            reported.Clear();
            BlueprintIs(bundled, downloaded);
            Assert.True(await packs.HasUpdateAsync(blueprint!, Assert.Single(await packs.ListAsync())));
            var pack = await packs.UpdateAsync(blueprint!);

            Assert.Equal(pack!.Record.Files, Assert.Single(await packs.ListAsync()).Record.Files);
            Assert.False(Directory.Exists(Path.Combine(pack.Folder, "update")));
            return pack;
        }

        private async Task AssertUpToDateAsync() =>
            Assert.False(await packs.HasUpdateAsync(blueprint!, Assert.Single(await packs.ListAsync())));

        private UsableBlueprint BlueprintIs(
            (string Path, string Text)[] bundled, params (string Path, string Text)[] downloaded)
        {
            if (Directory.Exists(blueprintFolder))
                Directory.Delete(blueprintFolder, recursive: true);

            FakeBlueprint.Folder(blueprintFolder);

            foreach (var (path, text) in bundled)
                WriteTo(Path.Combine(blueprintFolder, "files", path), text);

            foreach (var (path, text) in downloaded)
                places.Files[path] = text;

            return blueprint = new UsableBlueprint(
                blueprintFolder,
                new Blueprint(
                    "chesuya",
                    "Chesuya",
                    "",
                    version,
                    loader,
                    downloaded.Select(d => new Download(
                        d.Path,
                        new LockedFile(
                            Convert.ToHexStringLower(SHA1.HashData(Encoding.UTF8.GetBytes(d.Text))),
                            [FakePlaces.At(d.Path)]))).ToList(),
                    6144));
        }

        private string InGame(string path) => Path.Combine(game, path);

        private void Write(string path, string text) => WriteTo(InGame(path), text);

        private static void WriteTo(string file, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, text);
        }

        private void AssertGame(params (string Path, string Text)[] files) =>
            Assert.Equal(
                files.Order(),
                Directory.EnumerateFiles(game, "*", SearchOption.AllDirectories)
                    .Select(f => (Path.GetRelativePath(game, f).Replace('\\', '/'), File.ReadAllText(f)))
                    .Order());

        /// <summary>Every folder and file of the packs, with its text.</summary>
        private static string[] Contents(string lunchFolder) => Everything(Path.Combine(lunchFolder, "packs"));

        private static string[] Everything(string folder) =>
            Directory.EnumerateFileSystemEntries(folder, "*", SearchOption.AllDirectories)
                .Select(f => Path.GetRelativePath(folder, f)
                    + (File.Exists(f) ? $": {File.ReadAllText(f)}" : "/"))
                .Order(StringComparer.Ordinal)
                .ToArray();
    }
}
