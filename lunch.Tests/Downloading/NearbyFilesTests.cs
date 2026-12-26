using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using lunch.Tests.Games;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Downloading
{
    /// <summary>Asks <see cref="Downloads"/> for files, with test folders in place of the real ones.</summary>
    public sealed class NearbyFilesTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string lunch;
        private readonly string appData;
        private readonly string xmcl;
        private readonly EventLog log;
        private readonly Settings settings;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly ConcurrentQueue<string> opened = [];
        private readonly FakePlaces places = new();
        private int targets;

        public NearbyFilesTests()
        {
            lunch = Path.Combine(root, "lunch");
            appData = Path.Combine(root, "appdata");
            xmcl = Path.Combine(root, "xmcl data");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            settings = new Settings(Path.Combine(root, "settings.json"), log);
        }

        public void Dispose()
        {
            settings.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Theory]
        [InlineData("lunch/packs/other/game/mods/renamed.jar.disabled")]
        [InlineData("lunch/packs/other/game/gunpacks/guns.zip")]
        [InlineData("lunch/packs/other/versions/1.20.1/1.20.1.jar")]
        [InlineData("lunch/shared/libraries/org/a/1/a-1.jar")]
        [InlineData("lunch/shared/java/bin/java.dll")]
        [InlineData("lunch/sources/1a2b/3c4d/repo/blueprints/chesuya/files/mods/a.jar")]
        [InlineData("appdata/.minecraft/mods/a.jar")]
        [InlineData("appdata/.minecraft/libraries/org/a/1/a-1.jar")]
        [InlineData("appdata/.minecraft/runtime/java-runtime-gamma/windows-x64/java-runtime-gamma/bin/java.exe")]
        [InlineData("xmcl data/versions/1.20.1/1.20.1.jar")]
        [InlineData("xmcl data/mods/a.jar")]
        [InlineData("xmcl data/instances/Chesuya/shaderpacks/a.zip")]
        [InlineData("elsewhere/my instance/mods/a.jar")]
        [InlineData("flash drive/blueprints/chesuya/mods/a.jar")]
        public async Task File_is_found_whatever_its_name_and_folder(string path)
        {
            SetUpXmcl(Path.Combine(root, "elsewhere", "my instance"));
            await settings.ChangeAsync(s => s with { BlueprintFolder = Path.Combine(root, "flash drive") });
            Create(path, "wanted");

            await AssertFoundAsync(Downloads(), "wanted");
        }

        [Fact]
        public async Task Assets_are_found_by_name_without_hashing_them()
        {
            var sha1 = Sha1("sound");
            Create($"appdata/.minecraft/assets/objects/{sha1[..2]}/{sha1}", "sound");
            Create("appdata/.minecraft/assets/objects/ff/ffffffffffffffffffffffffffffffffffffffff", "other");

            await AssertFoundAsync(Downloads(), "sound");

            Assert.Single(opened);
        }

        [Fact]
        public async Task Pack_installs_without_internet_if_every_file_is_nearby()
        {
            SetUpXmcl();
            Create("xmcl data/instances/Chesuya/mods/one.jar", "1");
            Create("xmcl data/instances/Chesuya/mods/two.jar", "2");
            var minecraft = new FakeMinecraft(places);
            var version = minecraft.Publish();
            var downloads = Downloads();
            var packs = new InstalledPacks(lunch, log, downloads, minecraft.Files(lunch, downloads, log));

            // Another pack already has this Minecraft.
            Assert.NotNull(await packs.InstallAsync(Blueprint("other")));
            places.Files.Clear();
            places.Asked.Clear();
            reported.Clear();

            var pack = await packs.InstallAsync(Blueprint(
                "chesuya", new Download("mods/a.jar", Locked("1")), new Download("mods/b.jar", Locked("2"))));

            Assert.Equal("1", File.ReadAllText(Path.Combine(pack!.GameFolder, "mods", "a.jar")));
            Assert.Equal("2", File.ReadAllText(Path.Combine(pack.GameFolder, "mods", "b.jar")));
            Assert.Empty(places.Asked);
            Assert.Equal(EventLevel.Info, Assert.Single(reported).Level);

            UsableBlueprint Blueprint(string id, params Download[] wanted) => new(
                FakeBlueprint.Folder(root, "blueprints", id), new Blueprint(id, id, "", version, null, wanted, null));
        }

        [Fact]
        public async Task Links_are_followed_even_in_a_circle()
        {
            SetUpXmcl();
            Create("elsewhere/packs/a.any", "in a linked folder");
            Create("elsewhere/b.any", "a linked file");
            var instance = Directory.CreateDirectory(Path.Combine(xmcl, "instances", "Chesuya")).FullName;
            Directory.CreateSymbolicLink(
                Path.Combine(instance, "resourcepacks"), Path.Combine(root, "elsewhere", "packs"));
            Directory.CreateSymbolicLink(Path.Combine(root, "elsewhere", "packs", "again"), instance);
            Directory.CreateSymbolicLink(Path.Combine(instance, "shaderpacks"), Path.Combine(root, "gone"));
            var mods = Directory.CreateDirectory(Path.Combine(instance, "mods")).FullName;
            File.CreateSymbolicLink(Path.Combine(mods, "b.jar"), Path.Combine(root, "elsewhere", "b.any"));
            File.CreateSymbolicLink(Path.Combine(mods, "c.jar"), Path.Combine(root, "gone.jar"));
            var downloads = Downloads();

            await AssertFoundAsync(downloads, "in a linked folder");
            await AssertFoundAsync(downloads, "a linked file");
        }

        [Fact]
        public async Task Worlds_and_other_files_that_no_pack_needs_are_not_read()
        {
            Create("lunch/sources/1a2b/git/objects/pack/a.pack", "d");
            Create("appdata/.minecraft/saves/World/datapacks/a.zip", "a");
            Create("appdata/.minecraft/logs/old.zip", "b");
            Create("appdata/.minecraft/launcher_accounts.json", "c");
            Create("appdata/.minecraft/mods/a.jar", "wanted");

            await AssertFoundAsync(Downloads(), "wanted");

            Assert.All(opened, path => Assert.EndsWith("a.jar", path));
        }

        [Fact]
        public async Task Unchanged_file_is_hashed_only_once_even_after_a_restart()
        {
            var mod = Create("appdata/.minecraft/mods/a.jar", "old");
            Create("appdata/.minecraft/mods/b.jar", "same");
            var downloads = Downloads();
            await AssertNotFoundAsync(downloads, "new!");
            Assert.Equal(2, opened.Count);

            await AssertNotFoundAsync(downloads, "new!");
            await AssertNotFoundAsync(Downloads(), "new!");
            Assert.Equal(2, opened.Count);

            places.Asked.Clear();
            File.WriteAllText(mod, "new!");
            await AssertFoundAsync(Downloads(), "new!");

            // Once to hash it and once to copy it.
            Assert.Equal([mod, mod], opened.Skip(2));
        }

        [Fact]
        public async Task Damaged_list_of_hashes_is_made_again()
        {
            Create("lunch/nearby.json", "{ \"/a\": null, ");
            Create("appdata/.minecraft/mods/a.jar", "wanted");

            await AssertFoundAsync(Downloads(), "wanted");
        }

        [Fact]
        public async Task Damaged_copy_is_not_used_and_named_in_the_warning()
        {
            var sha1 = Sha1("wanted");
            var damaged = Create($"appdata/.minecraft/assets/objects/{sha1[..2]}/{sha1}", "wrong and longer");
            places.Files["file"] = "wanted";

            Assert.Equal("wanted", File.ReadAllText(await FetchAsync(Downloads(), "wanted")));

            var warning = Assert.Single(reported);
            Assert.Equal(EventLevel.Warning, warning.Level);
            Assert.Contains($"{damaged}: This copy is damaged", warning.Message);
        }

        [Fact]
        public async Task Pc_without_other_launchers_is_normal()
        {
            places.Files["file"] = "wanted";

            await FetchAsync(Downloads(), "wanted");

            Assert.Empty(reported);
        }

        [Theory]
        [InlineData("{ not json")]
        [InlineData("{ \"instances\": 5 }")]
        public async Task Unreadable_xmcl_settings_are_reported_once(string text)
        {
            Create("appdata/xmcl/instances.json", text);
            Create("appdata/.minecraft/mods/a.jar", "wanted");
            var downloads = Downloads();

            Assert.Equal("wanted", File.ReadAllText(await FetchAsync(downloads, "wanted")));
            Assert.Equal("wanted", File.ReadAllText(await FetchAsync(downloads, "wanted")));

            var warning = Assert.Single(reported);
            Assert.Equal(EventLevel.Warning, warning.Level);
            Assert.Contains("instances.json", warning.Message);
        }

        [Fact]
        public async Task Other_launchers_are_left_exactly_as_they_were()
        {
            SetUpXmcl();
            Create("xmcl data/instances/Chesuya/mods/a.jar", "wanted");
            Create("appdata/.minecraft/mods/a.jar", "wanted");
            var before = State();

            await AssertFoundAsync(Downloads(), "wanted");

            Assert.Equal(before, State());

            List<(string, DateTime, string)> State() =>
            [
                .. from folder in new[] { appData, xmcl }
                   from file in Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Order()
                   select (file, File.GetLastWriteTimeUtc(file), File.ReadAllText(file)),
            ];
        }

        [Fact]
        public async Task Thousands_of_files_share_one_search()
        {
            const int Count = 4000;

            for (var i = 0; i < Count; i++)
                Create($"appdata/.minecraft/libraries/{i % 50}/{i}.jar", $"file {i}");

            var downloads = Downloads();
            var saved = await Task.WhenAll(
                Enumerable.Range(0, Count).Select(i => FetchAsync(downloads, $"file {i}")));

            Assert.Equal("file 3999", File.ReadAllText(saved[3999]));
            Assert.Equal(2 * Count, opened.Count);
            Assert.Empty(places.Asked);
        }

        private Downloads Downloads() => new(
            [places],
            log,
            Path.Combine(lunch, "downloads"),
            FakePlaces.Quick,
            nearby: new NearbyFiles(
                new NearbyFolders(lunch, appData, settings),
                Path.Combine(lunch, "nearby.json"),
                log,
                path =>
                {
                    opened.Enqueue(path);
                    return new FileStream(path, FileMode.Open, FileAccess.Read);
                }));

        private void SetUpXmcl(params string[] instancesElsewhere)
        {
            Create("appdata/xmcl/root", xmcl);
            Create(
                "appdata/xmcl/instances.json",
                JsonSerializer.Serialize(new { selectedInstance = "", instances = instancesElsewhere }));
        }

        private async Task AssertFoundAsync(Downloads downloads, string text)
        {
            Assert.Equal(text, File.ReadAllText(await FetchAsync(downloads, text)));
            Assert.Empty(places.Asked);
            Assert.Empty(reported);
        }

        private Task AssertNotFoundAsync(Downloads downloads, string text) =>
            Assert.ThrowsAsync<DownloadFailedException>(() => FetchAsync(downloads, text));

        private async Task<string> FetchAsync(Downloads downloads, string text)
        {
            var target = Path.Combine(root, "targets", $"{System.Threading.Interlocked.Increment(ref targets)}");
            await downloads.FetchAsync(Locked(text), target, "mods/a.jar", "chesuya");
            return target;
        }

        private static LockedFile Locked(string text) => new(Sha1(text), [FakePlaces.At("file")]);

        private static string Sha1(string text) =>
            Convert.ToHexStringLower(SHA1.HashData(Encoding.UTF8.GetBytes(text)));

        private string Create(string path, string text)
        {
            var full = Path.Combine([root, .. path.Split('/')]);
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            File.WriteAllText(full, text);
            return full;
        }
    }
}
