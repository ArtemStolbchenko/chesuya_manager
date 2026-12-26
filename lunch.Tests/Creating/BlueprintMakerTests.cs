using lunch.Models.Blueprints;
using lunch.Models.Creating;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Players;
using lunch.Persistence;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Creating
{
    public sealed class BlueprintMakerTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string game;
        private readonly string source;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakeServers servers = new();
        private readonly Settings settings;

        public BlueprintMakerTests()
        {
            game = Path.Combine(root, "instances", "Chesuya");
            source = Path.Combine(root, "source");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            settings = new Settings(Path.Combine(root, "settings.json"), log);
            Write("instance.json", """
                {
                  "name": "Chesuya", "description": "Main pack", "assignMemory": true, "maxMemory": 6144,
                  "runtime": { "minecraft": "1.20.1", "neoForged": "1.20.1-47.1.106", "forge": "" }
                }
                """);
        }

        public void Dispose()
        {
            settings.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Folder_becomes_a_blueprint_that_lunch_can_read()
        {
            var address = servers.Publish(Write("mods/known.jar", "known"), "known.jar");
            var unknown = Convert.ToHexStringLower(SHA1.HashData(Write("mods/unknown.jar", "unknown")));
            Write("resourcepacks/Unpacked/pack.mcmeta", "{}");
            Write("resourcepacks/Мой пак.zip", "a pack");
            Write("config/deep/er/a.toml", "volume = 1");
            var icon = Write("config/icon.bin", [0, 255, 128, 13, 10, 200]);

            var made = await MakeAsync();

            var blueprint = BlueprintReader.Read(Path.Combine(source, "blueprints", "chesuya"));
            Assert.Equal(("Chesuya", "Main pack", 6144), (blueprint.Name, blueprint.Description, blueprint.MemoryMb));
            AssertLocked(blueprint.Minecraft, "1.20.1", FakeServers.MinecraftSha1, FakeServers.MinecraftAddress);
            AssertLocked(blueprint.Loader!, "47.1.106", FakeServers.InstallerSha1, FakeServers.InstallerAddress);
            Assert.Equal("neoforge", blueprint.Loader!.Type);
            var download = Assert.Single(blueprint.Downloads);
            Assert.Equal("mods/known.jar", download.Path);
            Assert.Equal(address, Assert.Single(download.File.From).Description);
            Assert.Equal(
                [
                    "config/deep/er/a.toml",
                    "config/icon.bin",
                    "mods/unknown.jar",
                    "resourcepacks/Unpacked/pack.mcmeta",
                    "resourcepacks/Мой пак.zip",
                ],
                Files());
            Assert.Equal(icon, File.ReadAllBytes(InFiles("config/icon.bin")));

            Assert.Equal(3, Section(made, "Not on Modrinth").Count);
            Assert.Contains($"mods/unknown.jar (sha1 {unknown})", Section(made, "Not on Modrinth"));
            Assert.Contains("resourcepacks/Unpacked/ (1 file)", Section(made, "Not on Modrinth"));
            Assert.Equal(["mods/known.jar"], Section(made, "Downloaded from Modrinth"));
            Assert.Contains("config/deep/ (1 file)", Section(made, "Copied into \"files\""));
            Assert.Contains("instance.json: belongs to the launcher", Section(made, "Left out"));
            Assert.Contains(reported, e => e.Level == EventLevel.Warning && e.Message.Contains("mods/unknown.jar"));
            Assert.Equal(["blueprints"], Directory.GetFileSystemEntries(source).Select(Path.GetFileName));
        }

        [Fact]
        public async Task Only_the_hashes_of_mods_and_packs_are_sent()
        {
            var mod = Write("mods/a.jar", "a");
            Write("config/a.toml", "secret");

            await MakeAsync();

            Assert.Equal([Convert.ToHexStringLower(SHA1.HashData(mod))], servers.AskedModrinth);
        }

        [Theory]
        [InlineData("saves/World/level.dat")]
        [InlineData("Saves/World/datapacks/a.zip")]
        [InlineData("backups/World.zip")]
        [InlineData("logs/latest.log")]
        [InlineData("config/mod/debug.log")]
        [InlineData("crash-reports/crash.txt")]
        [InlineData("screenshots/a.png")]
        [InlineData("versions/1.20.1/1.20.1.jar")]
        [InlineData("servers.dat")]
        [InlineData("usercache.json")]
        [InlineData("command_history.txt")]
        [InlineData("XaeroWaypoints/Multiplayer_1.2.3.4/a.txt")]
        [InlineData("journeymap/data/a.png")]
        [InlineData("mods/off.jar.disabled")]
        public async Task Files_of_the_player_and_the_game_are_left_out(string path)
        {
            servers.Publish(Write(path, "content"), "a");
            Write("config/kept.toml", "a = 1");

            var made = await MakeAsync();

            Assert.Equal(["config/kept.toml"], Files());
            Assert.Empty(made.Blueprint.Downloads);
            Assert.Contains(
                Section(made, "Left out"), line => path.StartsWith(line.Split(':')[0]));
        }

        [Theory]
        [InlineData("mods/client.jar")]
        [InlineData("config/renamed.dat")]
        public async Task Minecraft_itself_is_left_out_under_any_name(string path)
        {
            using var jar = new MemoryStream();
            using (var zip = new ZipArchive(jar, ZipArchiveMode.Create, leaveOpen: true))
                zip.CreateEntry("net/minecraft/client/main/Main.class");
            Write(path, jar.ToArray());

            var made = await MakeAsync();

            Assert.Empty(Files());
            Assert.Contains(made.ToCheck, s => s.Lines.Contains($"{path}: has Minecraft's own code"));
        }

        [Fact]
        public async Task Files_that_name_a_player_are_left_out()
        {
            await settings.ChangeAsync(s => s with { Username = "Notch" });
            Write("usercache.json", """[{ "name": "Friend_1", "uuid": "x" }]""");
            Write("config/a.json", """{ "owner": "Notch" }""");
            Write("config/b.json", "Friend_1=op");
            Write("config/c.json", OfflinePlayer.IdOf("Notch").ToString("N").ToUpperInvariant());
            Write("config/Notch.json", "{}");
            Write("config/fine.json", "Notches of Friend_12");

            var made = await MakeAsync();

            Assert.Equal(["config/fine.json"], Files());
            Assert.Equal(4, Section(made, "Left out because of a player's name").Count);
        }

        [Fact]
        public async Task Last_server_is_removed_from_the_settings_of_the_game()
        {
            Write("options.txt", "fov:0.5\r\nlastServer:play.example.com\r\nkey_key.jump:key.keyboard.space\r\n");

            await MakeAsync();

            Assert.Equal("fov:0.5\r\nkey_key.jump:key.keyboard.space\r\n", File.ReadAllText(InFiles("options.txt")));
        }

        [Theory]
        [InlineData("# a\napiToken = \"abcdef123456\"", "a password or key (line 2)")]
        [InlineData("ip: 93.184.216.34", "the address of a server (line 1)")]
        [InlineData("host=play.example.com:25565", "the address of a server (line 1)")]
        [InlineData("path=C:\\\\Users\\\\Artem\\\\Music", "a folder of a Windows user (line 1)")]
        [InlineData("token = \"\"\nkeepSecret = false\nbind = 127.0.0.1\nversion = 1.20.1", null)]
        public async Task Possibly_private_things_are_pointed_out(string text, string? found)
        {
            Write("config/a.toml", text);

            var made = await MakeAsync();

            Assert.Equal(["config/a.toml"], Files());
            Assert.Equal(
                found is null ? [] : [$"config/a.toml: {found}"],
                made.ToCheck.SelectMany(section => section.Lines));
        }

        [Fact]
        public async Task Files_that_GitHub_refuses_are_named()
        {
            SetLength("mods/fits.jar", BlueprintMaker.GitHubLimit);
            SetLength("mods/huge.jar", BlueprintMaker.GitHubLimit + 1);

            var made = await MakeAsync();

            Assert.Equal(["mods/huge.jar, 100 MB"], Section(made, "Larger than GitHub allows"));
            Assert.Contains(reported, e => e.Level == EventLevel.Warning && e.Message.Contains("mods/huge.jar, 100 MB"));
        }

        [Fact]
        public async Task Game_folder_is_not_changed()
        {
            Write("mods/a.jar", "a");
            Write("options.txt", "lastServer:a\n");
            Write("saves/World/level.dat", "world");
            var before = Snapshot();

            await MakeAsync();

            Assert.Equal(before, Snapshot());
        }

        [Fact]
        public async Task Linked_folders_are_copied_and_pointed_out()
        {
            var shared = Directory.CreateDirectory(Path.Combine(root, "shared")).FullName;
            File.WriteAllText(Path.Combine(shared, "pack.zip"), "pack");
            Directory.CreateSymbolicLink(Path.Combine(shared, "circle"), shared);
            Directory.CreateSymbolicLink(Path.Combine(game, "resourcepacks"), shared);
            File.CreateSymbolicLink(Path.Combine(game, "gone.txt"), Path.Combine(root, "nowhere"));

            var made = await MakeAsync();

            Assert.Equal(["resourcepacks/pack.zip"], Files());
            Assert.Equal([$"resourcepacks/ is really {shared}"], Section(made, "From a shared folder"));
            Assert.Null(new FileInfo(InFiles("resourcepacks/pack.zip")).LinkTarget);
        }

        [Fact]
        public async Task Nothing_is_made_if_Modrinth_does_not_answer()
        {
            Write("mods/a.jar", "a");
            servers.Modrinth = () => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            await AssertFailsAsync("Modrinth can't be asked");

            servers.Modrinth = () => new HttpResponseMessage { Content = new StringContent("<html>") };
            await AssertFailsAsync("doesn't understand");

            // It works again later.
            servers.Modrinth = null;
            await MakeAsync();
        }

        [Fact]
        public async Task Unknown_versions_are_refused()
        {
            await AssertFailsAsync("doesn't know a Minecraft 1.99", wish => wish with { Minecraft = "1.99" });
            await AssertFailsAsync("47.1.999 for Minecraft 1.20.1 can't be found", wish => wish with { NeoForge = "47.1.999" });
        }

        [Fact]
        public async Task Existing_blueprint_is_not_replaced()
        {
            await MakeAsync();
            File.WriteAllText(InFiles("../mine.txt"), "changed by hand");

            Assert.Null(await TryMakeAsync());

            Assert.Contains("already is something", reported.Last().Message);
            Assert.True(File.Exists(InFiles("../mine.txt")));
        }

        [Theory]
        [InlineData("")]
        [InlineData("inner")]
        public async Task Blueprint_is_not_saved_in_the_game_folder(string inside) =>
            await AssertFailsAsync(
                "can't be saved inside the game folder", wish => wish with { SaveIn = Path.Combine(game, inside) });

        [Fact]
        public async Task Folder_name_cannot_point_somewhere_else() =>
            await AssertFailsAsync("can't be the name of a folder", wish => wish with { Id = "../a" });

        [Fact]
        public void Other_loaders_are_refused()
        {
            Write("instance.json", """{ "runtime": { "minecraft": "1.20.1", "fabricLoader": "0.15.0" } }""");

            Assert.Contains("fabricLoader 0.15.0", GameFolder.Read(game).Problem);
        }

        [Fact]
        public void Folder_of_another_launcher_can_be_used_too()
        {
            File.Delete(Path.Combine(game, "instance.json"));
            Write("mods/a.jar", "a");

            Assert.Equal(new GameFolder(game, "Chesuya"), GameFolder.Read(game));
            Assert.Contains("doesn't look like a game folder", GameFolder.Read(Path.GetDirectoryName(game)!).Problem);
        }

        [Theory]
        [InlineData("server/world/level.dat")]
        [InlineData("server/ops.json")]
        [InlineData("server/mods/known.jar")]
        [InlineData("world-backup/level.dat")]
        [InlineData(".sl_password")]
        [InlineData("config/voicechat/username-cache.json")]
        [InlineData("config/voicechat/player-volumes.properties")]
        [InlineData(".gitignore")]
        [InlineData("mods/.gitignore")]
        public async Task Left_by_launchers_mods_and_git_stays_out(string path)
        {
            Write(path, "content");
            Write("config/kept.toml", "a = 1");

            await MakeAsync();

            Assert.Equal(["config/kept.toml"], Files());
        }

        [Fact]
        public async Task Names_that_the_voice_chat_remembers_are_looked_for()
        {
            Write("config/voicechat/username-cache.json", """{"069a79f4-44e9-4726-a5be-fca90e38aaf5":"Friend_1"}""");
            Write("config/a.toml", "owner = \"Friend_1\"");

            await MakeAsync();

            Assert.Empty(Files());
        }

        [Fact]
        public async Task Every_line_with_something_private_is_pointed_out()
        {
            Write("config/a.toml", "# Token: Required for the bot\nx = 1\nbotToken = \"MTAabcdefgh\"");
            Write("config/many.toml", string.Join('\n', Enumerable.Repeat("password = \"hunter22\"", 12)));

            var found = Section(await MakeAsync(), "May have something private in them");

            Assert.Contains(found, line => line.EndsWith("(lines 1, 3)"));
            Assert.Contains(found, line => line.EndsWith("(lines 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, +2)"));
        }

        [RealServersFact]
        public async Task Real_servers_know_the_versions_and_a_mod()
        {
            const string appleSkin =
                "https://cdn.modrinth.com/data/EsAfCjCV/versions/XdXDExVF/appleskin-forge-mc1.20.1-2.5.1.jar";
            using var network = new Network();
            using (var content = new MemoryStream())
            {
                await (await network.OpenAsync(new Uri(appleSkin))).Content.CopyToAsync(content);
                Write("mods/appleskin.jar", content.ToArray());
            }

            var made = await new BlueprintMaker(
                new Modrinth(network), new OfficialVersions(network, [new NeoForge()]), settings, log).MakeAsync(Wish());

            Assert.NotNull(made);
            Assert.Equal("0c6074dd66487388258e1bb5d2a962d52080a22c", made.Blueprint.Loader!.File.Sha1);
            Assert.Contains(made.Blueprint.Minecraft.File.Sha1, made.Blueprint.Minecraft.File.From[0].Description);
            Assert.Equal(appleSkin, Assert.Single(made.Blueprint.Downloads).File.From[0].Description);
        }

        private async Task<MadeBlueprint> MakeAsync()
        {
            var made = await TryMakeAsync();
            Assert.True(made is not null, reported.LastOrDefault()?.Message);
            return made;
        }

        private async Task<MadeBlueprint?> TryMakeAsync(Func<BlueprintWish, BlueprintWish>? change = null)
        {
            using var network = new Network(
                servers, () => Task.FromResult(true), textPauses: [TimeSpan.Zero, TimeSpan.Zero]);
            var maker = new BlueprintMaker(
                new Modrinth(network), new OfficialVersions(network, [new NeoForge()]), settings, log);
            return await maker.MakeAsync(change?.Invoke(Wish()) ?? Wish());
        }

        private BlueprintWish Wish()
        {
            var from = GameFolder.Read(game);
            return new BlueprintWish(from, "chesuya", from.Name, from.Minecraft!, from.NeoForge, source);
        }

        private async Task AssertFailsAsync(string reason, Func<BlueprintWish, BlueprintWish>? change = null)
        {
            var before = Snapshot();

            Assert.Null(await TryMakeAsync(change));

            Assert.Equal(EventLevel.Problem, reported.Last().Level);
            Assert.Contains(reason, reported.Last().Message);
            Assert.False(Directory.Exists(source) && Directory.EnumerateFileSystemEntries(source).Any());
            Assert.Equal(before, Snapshot());
        }

        private static IReadOnlyList<string> Section(MadeBlueprint made, string title) =>
            Assert.Single(made.ToCheck.Concat(made.Others), section => section.Title == title).Lines;

        private static void AssertLocked(LockedVersion locked, string version, string sha1, string address)
        {
            Assert.Equal((version, sha1), (locked.Version, locked.File.Sha1));
            Assert.Equal(address, Assert.Single(locked.File.From).Description);
        }

        private byte[] Write(string path, string text) => Write(path, Encoding.UTF8.GetBytes(text));

        private byte[] Write(string path, byte[] content)
        {
            var target = Path.Combine(game, path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.WriteAllBytes(target, content);
            return content;
        }

        private void SetLength(string path, long length)
        {
            Write(path, "");
            using var file = File.OpenWrite(Path.Combine(game, path));
            file.SetLength(length);
        }

        private string InFiles(string path) => Path.Combine(source, "blueprints", "chesuya", "files", path);

        /// <summary>What ended up under "files".</summary>
        private List<string> Files() => Directory.Exists(InFiles(""))
            ? Directory.EnumerateFiles(InFiles(""), "*", SearchOption.AllDirectories)
                .Select(path => Path.GetRelativePath(InFiles(""), path).Replace('\\', '/'))
                .Order(StringComparer.Ordinal)
                .ToList()
            : [];

        private List<(string, string, DateTime)> Snapshot() =>
            Directory.EnumerateFiles(game, "*", SearchOption.AllDirectories)
                .Order(StringComparer.Ordinal)
                .Select(path => (path, Convert.ToHexString(SHA1.HashData(File.ReadAllBytes(path))), File.GetLastWriteTimeUtc(path)))
                .ToList();
    }
}
