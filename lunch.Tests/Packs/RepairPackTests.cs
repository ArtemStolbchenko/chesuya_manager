using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Xunit;
using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using lunch.Tests.Downloading;
using lunch.Tests.Games;
using lunch.Tests.Sources;

namespace lunch.Tests.Packs
{
    /// <summary>Repairing a pack, and updates that change its Minecraft or loader.</summary>
    public sealed class RepairPackTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string lunchFolder;
        private readonly string packFolder;
        private readonly string blueprintFolder;
        private readonly EventLog log;
        private readonly Settings settings;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();
        private readonly FakeMinecraft minecraft;
        private readonly LockedVersion version;
        private readonly LoaderVersion loader;
        private readonly List<StartCommand> started = [];

        public RepairPackTests()
        {
            lunchFolder = Path.Combine(root, "lunch");
            packFolder = Path.Combine(lunchFolder, "packs", "chesuya");
            blueprintFolder = FakeBlueprint.Folder(root, "source", "blueprints", "chesuya");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            settings = new Settings(Path.Combine(root, "settings.json"), log);
            minecraft = new FakeMinecraft(places);
            version = minecraft.Publish();
            loader = minecraft.Loader.Publish();
        }

        public void Dispose()
        {
            settings.Dispose();
            log.Dispose();

            // Git makes its own files read-only.
            GitSourceTests.Delete(root);
        }

        public static TheoryData<string> GameFilePaths =>
        [
            "packs/chesuya/versions/1.20.1/1.20.1.json",
            "packs/chesuya/versions/1.20.1/1.20.1.jar",
            "packs/chesuya/versions/java.json",
            "packs/chesuya/versions/loader/installer.jar",
            "packs/chesuya/versions/loader/made.json",
            "packs/chesuya/versions/libraries/org/loader/boot/2/boot-2.jar",
            "packs/chesuya/versions/libraries/net/neoforged/forge/1.20.1-1.2.3/forge-1.20.1-1.2.3-universal.jar",
            "packs/chesuya/versions/libraries/net/neoforged/forge/1.20.1-1.2.3/forge-1.20.1-1.2.3-client.jar",
            "packs/chesuya/versions/libraries/net/minecraft/client/1.20.1-42/client-1.20.1-42-srg.jar",
            "shared/libraries/org/test/windows.jar",
            "shared/java/*/bin/javaw.exe",
            "shared/java/*/lib/modules",
            "shared/assets/indexes/*.json",
            "shared/assets/objects/86/86f7e437faa5a7fce15d1ddcb9eaeaea377667b8",
        ];

        [Theory]
        [MemberData(nameof(GameFilePaths))]
        public async Task Damaged_or_missing_game_file_is_noticed_and_repaired(string file)
        {
            var pack = await InstallAsync();
            Write("saves/world/level.dat", "mine");
            Write("config/a", "mine");
            var before = Everything();
            var path = Find(file);

            foreach (var damage in new Action[] { () => File.Delete(path), () => DamageSilently(path) })
            {
                damage();

                var found = await PlayAsync(pack);

                Assert.Equal([path], found!.Game);
                Assert.False(found.CanPlayAnyway);
                Assert.Empty(started);
                Assert.Contains(path, Assert.Single(reported, e => e.Level == EventLevel.Problem).Message);

                // Also not if the player asks for it.
                Assert.NotNull(await PlayAsync(pack, evenIfDamaged: true));
                Assert.Empty(started);

                Assert.True((await RepairAsync(pack)).IsWhole);

                Assert.Equal(before, Everything());
                Assert.Null(await PlayAsync(pack));
                Assert.Single(started);
                started.Clear();
                Directory.Delete(Path.Combine(pack.VersionsFolder, "natives"));
                reported.Clear();
            }
        }

        [Fact]
        public async Task Versions_folder_that_is_gone_is_repaired()
        {
            var pack = await InstallAsync();
            var before = Everything();
            Directory.Delete(pack.VersionsFolder, recursive: true);
            Assert.NotNull(await PlayAsync(pack));

            Assert.True((await RepairAsync(pack)).IsWhole);

            Assert.Equal(before, Everything());
        }

        [Fact]
        public async Task Repair_keeps_the_versions_when_the_blueprint_and_lunch_have_moved_on()
        {
            var pack = await InstallAsync(downloaded: "1");
            var before = Everything();
            File.Delete(Path.Combine(pack.VersionsFolder, "java.json"));
            File.Delete(InGame("mods/web.jar"));

            // This lunch would install another Java now, and the blueprint has another mod.
            var old = minecraft.JavaLists["java-test"];
            minecraft.JavaLists["java-test"] = new LockedFile(FakeMinecraft.Sha1("newer"), [FakePlaces.At("newer")]);
            var changed = Blueprint(version, null, downloaded: "2");

            Assert.True((await RepairAsync(pack, changed)).IsWhole);

            Assert.Equal(before, Everything());
            Assert.Equal(old.Sha1, Assert.Single(await Packs().ListAsync()).Record.Java);
            Assert.DoesNotContain("newer", places.Asked);
        }

        [Fact]
        public async Task Repair_can_use_better_places_from_the_blueprint()
        {
            var pack = await InstallAsync(downloaded: "1");
            File.Delete(InGame("mods/web.jar"));
            places.Answers["moved.jar"] = places.Answers["web-1.jar"];
            places.Answers.Remove("web-1.jar");
            Assert.False((await RepairAsync(pack)).IsWhole);
            var blueprint = Blueprint(version, loader, downloaded: "1");
            var download = blueprint.Blueprint.Downloads[0];
            blueprint = blueprint with
            {
                Blueprint = blueprint.Blueprint with
                {
                    Downloads = [download with { File = download.File with { From = [FakePlaces.At("moved.jar")] } }],
                },
            };

            Assert.True((await RepairAsync(pack, blueprint)).IsWhole);

            Assert.True(File.Exists(InGame("mods/web.jar")));
        }

        [Fact]
        public async Task Only_lunchs_own_broken_mods_are_repaired()
        {
            WriteBundled("mods/broken.jar", Jar("a"));
            WriteBundled("mods/cut-off.jar", Jar("b"));
            WriteBundled("mods/replaced.jar", Jar("c"));
            WriteBundled("mods/missing.jar", Jar("d"));
            WriteBundled("shaderpacks/a.txt", "1"u8.ToArray());
            WriteBundled("config/changed", "1"u8.ToArray());
            WriteBundled("config/deleted", "1"u8.ToArray());
            WriteBundled("options.txt", "1"u8.ToArray());
            var pack = await InstallAsync();
            DamageSilently(InGame("mods/broken.jar"));
            File.WriteAllBytes(InGame("mods/cut-off.jar"), Jar("b")[..20]);
            File.WriteAllBytes(InGame("mods/replaced.jar"), Jar("mine"));
            File.Delete(InGame("mods/missing.jar"));
            Write("mods/own.jar", "not even a mod");
            Write("shaderpacks/a.txt", "mine");
            Write("config/changed", "mine");
            Write("options.txt", "mine");
            File.Delete(InGame("config/deleted"));

            var damage = await PlayAsync(pack);

            Assert.Equal(
                ["mods/broken.jar", "mods/cut-off.jar", "mods/missing.jar"], damage!.Mods.Select(m => m.Path).Order());
            Assert.True((await RepairAsync(pack)).IsWhole);
            Assert.Equal(Jar("a"), File.ReadAllBytes(InGame("mods/broken.jar")));
            Assert.Equal(Jar("b"), File.ReadAllBytes(InGame("mods/cut-off.jar")));
            Assert.Equal(Jar("mine"), File.ReadAllBytes(InGame("mods/replaced.jar")));
            Assert.Equal(Jar("d"), File.ReadAllBytes(InGame("mods/missing.jar")));
            Assert.Equal("not even a mod", File.ReadAllText(InGame("mods/own.jar")));
            Assert.All(
                new[] { "shaderpacks/a.txt", "config/changed", "options.txt" },
                path => Assert.Equal("mine", File.ReadAllText(InGame(path))));
            Assert.False(File.Exists(InGame("config/deleted")));
            Assert.Null(await PlayAsync(pack));
        }

        [Fact]
        public async Task Mod_with_damage_in_the_middle_is_noticed()
        {
            // Stored without compression, so that only its checksum shows the damage.
            var jar = Jar("a long text in the middle", CompressionLevel.NoCompression);
            WriteBundled("mods/a.jar", jar);
            var pack = await InstallAsync();
            var damaged = jar.ToArray();
            damaged[jar.AsSpan().IndexOf("middle"u8)] = (byte)'M';
            File.WriteAllBytes(InGame("mods/a.jar"), damaged);

            Assert.Equal("mods/a.jar", Assert.Single((await PlayAsync(pack))!.Mods).Path);
        }

        [Fact]
        public async Task Mod_that_was_removed_on_purpose_does_not_lock_the_player_out()
        {
            WriteBundled("mods/a.jar", Jar("a"));
            var pack = await InstallAsync();
            File.Delete(InGame("mods/a.jar"));

            var damage = await PlayAsync(pack);

            Assert.True(damage!.CanPlayAnyway);
            Assert.Empty(started);
            Assert.Null(await PlayAsync(pack, evenIfDamaged: true));
            Assert.Single(started);
            Assert.False(File.Exists(InGame("mods/a.jar")));
        }

        [Fact]
        public async Task Failed_repair_changes_nothing_and_can_be_tried_again()
        {
            WriteBundled("mods/a.jar", Jar("a"));
            var pack = await InstallAsync(downloaded: "1");
            File.Delete(InGame("mods/a.jar"));
            File.Delete(InGame("mods/web.jar"));
            File.Delete(Find("packs/chesuya/versions/1.20.1/1.20.1.jar"));
            var before = Everything();
            var bundled = Path.Combine(blueprintFolder, "files", "mods", "a.jar");
            File.Move(bundled, Path.Combine(root, "away.jar"));

            var (now, isWhole) = await RepairAsync(pack);

            Assert.False(isWhole);
            Assert.NotNull(now);
            Assert.Equal(before, Everything());
            var problem = Assert.Single(reported, e => e.Level == EventLevel.Problem);
            Assert.Equal("mods/a.jar", problem.File);
            Assert.Contains("still as it was", problem.Message);
            Assert.Contains("came with the blueprint", problem.Message);

            File.Move(Path.Combine(root, "away.jar"), bundled);
            Assert.True((await RepairAsync(pack)).IsWhole);
            Assert.Null(await PlayAsync(pack));
        }

        [Fact]
        public async Task Pack_that_is_fine_has_nothing_to_repair()
        {
            var pack = await InstallAsync(downloaded: "1");
            var before = Everything();
            places.Asked.Clear();

            Assert.True((await RepairAsync(pack)).IsWhole);

            Assert.Equal(before, Everything());
            Assert.Empty(places.Asked);
            Assert.Contains("nothing to repair", Assert.Single(reported).Message);
        }

        [Fact]
        public async Task Missing_game_folder_is_not_replaced_by_an_empty_one()
        {
            var pack = await InstallAsync(downloaded: "1");
            Directory.Move(pack.GameFolder, Path.Combine(root, "moved"));

            Assert.Null(await PlayAsync(pack));
            Assert.False((await RepairAsync(pack)).IsWhole);

            Assert.False(Directory.Exists(pack.GameFolder));
            Assert.All(reported, e => Assert.Contains("game folder is missing", e.Message));
        }

        [Theory]
        [InlineData("minecraft", "from Minecraft 1.20.1 with neoforge 1.2.3 to Minecraft 1.20.2 without a loader")]
        [InlineData("loader", "from Minecraft 1.20.1 with neoforge 1.2.3 to Minecraft 1.20.1 with neoforge 1.2.4")]
        [InlineData("file", "from one edition of Minecraft 1.20.1 with neoforge 1.2.3 to another")]
        public async Task Update_follows_the_blueprint_to_other_versions_after_copying_the_worlds(
            string what, string change)
        {
            var pack = await InstallAsync(downloaded: "1");
            Write("saves/world/level.dat", "mine");
            Write("saves/world/region/r.0.0.mca", "blocks");
            Write("saves/other/level.dat", "mine too");
            Write("mods/own.jar", "own");
            var blueprint = Changed(what);
            Assert.True(await Packs().HasUpdateAsync(blueprint, pack));
            Assert.Equal(change, InstalledPacks.DescribeVersionChange(pack.Record, blueprint.Blueprint));
            reported.Clear();

            var updated = await Packs().UpdateAsync(blueprint);

            var info = Assert.Single(reported);
            Assert.Equal(EventLevel.Info, info.Level);
            Assert.Contains(change, info.Message);
            var backup = Assert.Single(Directory.GetDirectories(pack.BackupsFolder));
            Assert.Equal(backup, info.File);
            Assert.Contains("Minecraft 1.20.1", Path.GetFileName(backup));
            Assert.Equal(Contents(Path.Combine(pack.GameFolder, "saves")), Contents(Path.Combine(backup, "saves")));
            Assert.Equal("mine", File.ReadAllText(InGame("saves/world/level.dat")));
            Assert.Equal("own", File.ReadAllText(InGame("mods/own.jar")));
            Assert.Equal(Jar("2"), File.ReadAllBytes(InGame("mods/web.jar")));

            var listed = Assert.Single(await Packs().ListAsync());
            Assert.Equal(blueprint.Blueprint.Minecraft.Version, listed.Record.Minecraft.Version);
            Assert.False(await Packs().HasUpdateAsync(blueprint, listed));
            Assert.Null(await PlayAsync(updated!));
            var arguments = Assert.Single(started).Arguments;
            Assert.Equal(blueprint.Blueprint.Loader is not null, arguments.Contains("forgeclient"));
            Assert.Contains(
                arguments,
                a => a.EndsWith($"{blueprint.Blueprint.Minecraft.Version}.jar", StringComparison.Ordinal));

            // The new versions can be repaired too.
            File.Delete(Path.Combine(pack.VersionsFolder, "java.json"));
            Assert.True((await RepairAsync(updated!)).IsWhole);
        }

        [Fact]
        public async Task Update_of_only_the_loader_keeps_the_java()
        {
            await InstallAsync();
            var java = minecraft.JavaSha1;
            minecraft.JavaLists["java-test"] = new LockedFile(FakeMinecraft.Sha1("newer"), [FakePlaces.At("newer")]);

            var pack = await Packs().UpdateAsync(Changed("loader"));

            Assert.Equal("1.2.4", pack!.Record.Loader!.Version);
            Assert.Equal(java, pack.Record.Java);
        }

        [Fact]
        public async Task Update_without_other_versions_makes_no_copy_of_the_worlds()
        {
            var pack = await InstallAsync(downloaded: "1");
            Write("saves/world/level.dat", "mine");

            Assert.NotNull(await Packs().UpdateAsync(Blueprint(version, loader, downloaded: "2")));

            Assert.False(Directory.Exists(pack.BackupsFolder));
        }

        [Fact]
        public async Task Nothing_happens_if_the_worlds_cannot_be_copied()
        {
            await InstallAsync(downloaded: "1");
            Write("saves/a/level.dat", "mine");
            Write("saves/world/level.dat", "mine");
            var before = Contents(packFolder);
            var blueprint = Changed("loader");
            places.Asked.Clear();

            // The disk is full.
            var full = Packs(createFile: path => path.Contains("world")
                ? throw new IOException("Disk full.")
                : new FileStream(path, FileMode.CreateNew));
            Assert.NotNull(await full.UpdateAsync(blueprint));
            AssertRefused("Disk full.");

            // Another program is using a world.
            using (new FileStream(InGame("saves/world/level.dat"), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.NotNull(await Packs().UpdateAsync(blueprint));
            AssertRefused("level.dat");

            Assert.NotNull(await Packs().UpdateAsync(blueprint));
            Assert.NotEqual(before, Contents(packFolder));

            void AssertRefused(string reason)
            {
                var problem = Assert.Single(reported);
                Assert.Contains("copy of the worlds", problem.Message);
                Assert.Contains(reason, problem.Message);
                Assert.Empty(places.Asked);
                Directory.Delete(Path.Combine(packFolder, "backups"));
                Assert.Equal(before, Contents(packFolder));
                reported.Clear();
            }
        }

        [Fact]
        public async Task Linked_worlds_are_copied_too_and_a_dead_link_stops_the_update()
        {
            var pack = await InstallAsync();
            var elsewhere = Path.Combine(root, "elsewhere");
            Directory.CreateDirectory(Path.Combine(elsewhere, "world"));
            File.WriteAllText(Path.Combine(elsewhere, "world", "level.dat"), "mine");

            try
            {
                Directory.CreateSymbolicLink(InGame("saves"), elsewhere);
            }
            catch (Exception e) when (OperatingSystem.IsWindows() && e is (IOException or UnauthorizedAccessException))
            {
                // Windows only allows this with extra rights. CI runs on Linux.
                return;
            }

            Directory.Move(elsewhere, elsewhere + "-unplugged");
            var blueprint = Changed("loader");
            Assert.Equal("1.2.3", (await Packs().UpdateAsync(blueprint))!.Record.Loader!.Version);
            Assert.Contains("copy of the worlds", Assert.Single(reported).Message);

            Directory.Move(elsewhere + "-unplugged", elsewhere);
            Assert.Equal("1.2.4", (await Packs().UpdateAsync(blueprint))!.Record.Loader!.Version);
            var backup = Assert.Single(Directory.GetDirectories(pack.BackupsFolder));
            Assert.Equal("mine", File.ReadAllText(Path.Combine(backup, "saves", "world", "level.dat")));
        }

        [Fact]
        public async Task Version_change_that_fails_leaves_the_old_version_and_no_pile_of_copies()
        {
            var pack = await InstallAsync();
            Write("saves/world/level.dat", "mine");
            var before = Contents(packFolder);
            var blueprint = Changed("minecraft");
            places.Files.Remove("client.jar");

            var now = await Packs().UpdateAsync(blueprint);

            Assert.Equal("1.20.1", now!.Record.Minecraft.Version);
            Assert.Contains("still as it was", Assert.Single(reported, e => e.Level == EventLevel.Problem).Message);
            Directory.Delete(pack.BackupsFolder);
            Assert.Equal(before, Contents(packFolder));
            Assert.Null(await PlayAsync(pack));
            Assert.Single(started);
        }

        /// <summary>
        /// Copies the disk before and after every single move, which is what closing lunch at that moment
        /// leaves behind.
        /// </summary>
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Closing_at_any_moment_leaves_the_old_versions_or_the_new_ones(bool isUpdate)
        {
            var pack = await InstallAsync(downloaded: "1");
            Write("saves/world/level.dat", "mine");
            var blueprint = isUpdate ? Changed("loader") : null;

            if (!isUpdate)
            {
                File.Delete(InGame("mods/web.jar"));
                File.Delete(Find("packs/chesuya/versions/1.20.1/1.20.1.jar"));
            }

            var before = WithoutBackups();
            var moments = new List<string>();
            var closing = Packs(move: (from, to, replace) =>
            {
                moments.Add(Copy());
                FileSwap.Move(from, to, replace);
                moments.Add(Copy());
            });

            if (isUpdate)
                await closing.UpdateAsync(blueprint!);
            else
                await closing.RepairAsync(pack, null);

            var after = WithoutBackups();
            Assert.NotEqual(before, after);
            Assert.True(moments.Count >= 8, $"{moments.Count} moments");

            for (var i = 0; i < moments.Count; i++)
            {
                // Everything has the full path of lunch's folder in it, so go back to that moment there.
                Directory.Delete(lunchFolder, recursive: true);
                Directory.Move(moments[i], lunchFolder);
                var restarted = Assert.Single(await Packs().ListAsync());

                var isDone = i == moments.Count - 1;
                Assert.Equal(isDone ? after : before, WithoutBackups());
                Assert.Equal("mine", File.ReadAllText(InGame("saves/world/level.dat")));

                if (isUpdate)
                {
                    Assert.Single(Directory.GetDirectories(pack.BackupsFolder));
                    started.Clear();
                    Assert.Null(await PlayAsync(restarted));
                    Assert.Single(started);
                }
            }

            string[] WithoutBackups() =>
                [.. Contents(packFolder).Where(f => !f.StartsWith("backups", StringComparison.Ordinal))];
        }

        [Fact]
        public async Task Versions_that_are_in_use_are_all_put_back()
        {
            var pack = await InstallAsync(downloaded: "1");
            Write("saves/world/level.dat", "mine");
            var before = Contents(packFolder);
            var busy = Packs(move: (from, to, replace) =>
            {
                if (to == pack.VersionsFolder && Path.GetFileName(from) == "versions")
                    throw new IOException("In use.");
                FileSwap.Move(from, to, replace);
            });

            var now = await busy.UpdateAsync(Changed("loader"));

            Assert.Equal("1.2.3", now!.Record.Loader!.Version);
            Assert.Contains("In use.", Assert.Single(reported).Message);
            Directory.Delete(pack.BackupsFolder, recursive: true);
            Assert.Equal(before, Contents(packFolder));
        }

        [Fact]
        public async Task Loader_that_lunch_cannot_install_is_refused_before_anything_happens()
        {
            await InstallAsync();
            Write("saves/world/level.dat", "mine");
            var before = Contents(packFolder);
            var blueprint = Blueprint(version, loader with { Type = "fabric" });

            Assert.NotNull(await Packs().UpdateAsync(blueprint));

            Assert.Contains("fabric", Assert.Single(reported).Message);
            Assert.Equal(before, Contents(packFolder));
        }

        /// <summary>Otherwise it would count as the player's own from then on, and never be repaired.</summary>
        [Theory]
        [InlineData("2")]
        [InlineData(null)]
        public async Task Update_does_not_take_a_damaged_mod_for_the_players_own(string? next)
        {
            await InstallAsync(downloaded: "1");
            File.WriteAllBytes(InGame("mods/web.jar"), Jar("1")[..20]);

            var pack = await Packs().UpdateAsync(Blueprint(version, loader, downloaded: next));

            if (next is null)
                Assert.False(File.Exists(InGame("mods/web.jar")));
            else
                Assert.Equal(Jar(next), File.ReadAllBytes(InGame("mods/web.jar")));

            Assert.DoesNotContain(pack!.Record.Files, f => f.IsPlayers);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Update_does_not_replace_a_missing_game_folder_by_an_empty_one(bool isVersionChange)
        {
            var pack = await InstallAsync(downloaded: "1");
            Directory.Move(pack.GameFolder, Path.Combine(root, "moved"));

            await Packs().UpdateAsync(
                isVersionChange ? Changed("loader") : Blueprint(version, loader, downloaded: "2"));

            Assert.False(Directory.Exists(pack.GameFolder));
            Assert.Contains("game folder is missing", Assert.Single(reported).Message);
        }

        [Fact]
        public async Task Mod_that_came_with_a_blueprint_from_GitHub_is_found_again()
        {
            WriteBundled("mods/own.jar", Jar("own"));
            File.WriteAllText(
                Path.Combine(blueprintFolder, "blueprint.json"),
                $$"""
                {
                  "formatVersion": 1,
                  "name": "Chesuya",
                  "minecraft": { "version": "1.20.1", "sha1": "{{version.File.Sha1}}", "from": [{ "url": "https://example.com" }] }
                }
                """);
            var origin = Path.Combine(root, "source");
            LibGit2Sharp.Repository.Init(origin);

            using (var repo = new LibGit2Sharp.Repository(origin))
            {
                var author = new LibGit2Sharp.Signature("a", "a@example.com", DateTimeOffset.UnixEpoch);
                LibGit2Sharp.Commands.Stage(repo, "*");
                repo.Commit("First", author, author, new LibGit2Sharp.CommitOptions());
            }

            using var network = new Network(isOnline: () => Task.FromResult(true));
            await settings.ChangeAsync(s => s with { BlueprintRepo = origin });
            var source = new GitSource(Path.Combine(lunchFolder, "sources"), settings, network, log);
            var listed = Assert.IsType<UsableBlueprint>(Assert.Single((await source.ListAsync()).Blueprints));
            var blueprint = Blueprint(version, loader) with { Folder = listed.Folder };
            var pack = await Packs().InstallAsync(blueprint);
            File.Delete(InGame("mods/own.jar"));

            Assert.True((await RepairAsync(pack!, blueprint)).IsWhole);

            Assert.Equal(Jar("own"), File.ReadAllBytes(InGame("mods/own.jar")));
        }

        /// <summary>A blueprint with a newer mod, and something else that is new.</summary>
        private UsableBlueprint Changed(string what)
        {
            switch (what)
            {
                case "minecraft":
                    minecraft.Version["id"] = "1.20.2";
                    minecraft.Version["downloads"]!["client"]!["sha1"] = FakeMinecraft.Sha1("newer game");
                    places.Files["client.jar"] = "newer game";
                    return Blueprint(minecraft.Publish() with { Version = "1.20.2" }, null, downloaded: "2");

                case "loader":
                    minecraft.Loader.Profile["data"]!["PATCHED"]!["client"] = "[net.neoforged:forge:1.20.1-1.2.4:client]";
                    return Blueprint(version, minecraft.Loader.Publish("1.2.4"), downloaded: "2");

                default:
                    minecraft.Version["type"] = "changed by Mojang";
                    return Blueprint(minecraft.Publish(), loader, downloaded: "2");
            }
        }

        private UsableBlueprint Blueprint(LockedVersion game, LoaderVersion? with, string? downloaded = null)
        {
            var downloads = new List<Download>();

            if (downloaded is not null)
            {
                var jar = Jar(downloaded);
                places.Answers[$"web-{downloaded}.jar"] = () => new MemoryStream(jar);
                downloads.Add(new Download(
                    "mods/web.jar",
                    new LockedFile(
                        Convert.ToHexStringLower(SHA1.HashData(jar)), [FakePlaces.At($"web-{downloaded}.jar")])));
            }

            return new UsableBlueprint(
                blueprintFolder, new Blueprint("chesuya", "Chesuya", "", game, with, downloads, null));
        }

        private async Task<Pack> InstallAsync(string? downloaded = null)
        {
            await settings.ChangeAsync(s => s with { BlueprintFolder = Path.Combine(root, "source") });
            var pack = await Packs().InstallAsync(Blueprint(version, loader, downloaded));
            Assert.NotNull(pack);
            reported.Clear();
            return pack;
        }

        /// <summary>Lunch as it is after a restart.</summary>
        private InstalledPacks Packs(
            Func<string, Stream>? createFile = null, Action<string, string, bool>? move = null)
        {
            var nearby = new NearbyFiles(
                new NearbyFolders(lunchFolder, Path.Combine(root, "appdata"), settings),
                Path.Combine(root, "nearby.json"),
                log);
            var downloads = new Downloads(
                [places], log, Path.Combine(root, "kept"), FakePlaces.Quick, nearby: nearby);
            return new InstalledPacks(
                lunchFolder, log, downloads, minecraft.Files(lunchFolder, downloads, log), createFile, move, command =>
                {
                    started.Add(command);
                    return Task.FromResult(0);
                });
        }

        private Task<PackDamage?> PlayAsync(Pack pack, bool evenIfDamaged = false) =>
            Packs().PlayAsync(pack, "Notch", evenIfDamaged);

        private Task<(Pack? Pack, bool IsWhole)> RepairAsync(Pack pack, UsableBlueprint? blueprint = null)
        {
            reported.Clear();
            return Packs().RepairAsync(pack, blueprint);
        }

        /// <summary>Changes a file without changing its size or time, like a failing disk does.</summary>
        private static void DamageSilently(string path)
        {
            var time = File.GetLastWriteTimeUtc(path);
            File.WriteAllBytes(path, new byte[new FileInfo(path).Length]);
            File.SetLastWriteTimeUtc(path, time);
        }

        /// <param name="path">Inside lunch's folder. A * stands for the only item there.</param>
        private string Find(string path) =>
            path.Split('/').Aggregate(lunchFolder, (folder, name) => name.Contains('*')
                ? Assert.Single(Directory.GetFileSystemEntries(folder, name))
                : Path.Combine(folder, name));

        private static byte[] Jar(string text, CompressionLevel level = CompressionLevel.Optimal)
        {
            using var memory = new MemoryStream();

            using (var zip = new ZipArchive(memory, ZipArchiveMode.Create))
            {
                var entry = zip.CreateEntry("mod.txt", level);
                entry.LastWriteTime = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
                using var stream = entry.Open();
                stream.Write(System.Text.Encoding.UTF8.GetBytes(text));
            }

            return memory.ToArray();
        }

        private void WriteBundled(string path, byte[] content)
        {
            var file = Path.Combine(blueprintFolder, "files", path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file, content);
        }

        private string InGame(string path) => Path.Combine(packFolder, "game", path);

        private void Write(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(InGame(path))!);
            File.WriteAllText(InGame(path), text);
        }

        private string Copy()
        {
            var copy = Path.Combine(root, "copies", Guid.NewGuid().ToString("N"));

            foreach (var item in Directory.EnumerateDirectories(lunchFolder, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(copy, Path.GetRelativePath(lunchFolder, item)));

            foreach (var item in Directory.EnumerateFiles(lunchFolder, "*", SearchOption.AllDirectories))
            {
                if (Path.GetExtension(item) != ".lock")
                    File.Copy(item, Path.Combine(copy, Path.GetRelativePath(lunchFolder, item)));
            }

            return copy;
        }

        /// <summary>All that is installed, also what packs share.</summary>
        private string[] Everything() =>
            [.. Contents(Path.Combine(lunchFolder, "packs")), .. Contents(Path.Combine(lunchFolder, "shared"))];

        /// <summary>Every folder and file, with its hash.</summary>
        private static string[] Contents(string folder) =>
            Directory.EnumerateFileSystemEntries(folder, "*", SearchOption.AllDirectories)
                .Where(f => Path.GetFileName(f) != "natives")
                .Select(f => Path.GetRelativePath(folder, f) + (File.Exists(f) ? $": {UpdatePlan.Hash(f)}" : "/"))
                .Order(StringComparer.Ordinal)
                .ToArray();
    }
}
