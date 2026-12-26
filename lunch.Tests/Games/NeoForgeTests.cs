using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Persistence;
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
    public sealed class NeoForgeTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string shared;
        private readonly string folder;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();
        private readonly FakeMinecraft minecraft;
        private readonly Downloads downloads;

        public NeoForgeTests()
        {
            shared = Path.Combine(root, "shared");
            folder = Path.Combine(root, "unfinished", "versions");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            minecraft = new FakeMinecraft(places);
            downloads = new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick);
        }

        private FakeNeoForge Loader => minecraft.Loader;

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Steps_change_the_game_with_checked_files_only()
        {
            var progress = new ConcurrentQueue<(int Done, int Total)>();

            await PrepareAsync(progress: (done, total) => progress.Enqueue((done, total)));

            var made = Path.Combine(folder, "libraries", "net", "neoforged", "forge", "1.20.1-1.2.3");
            Assert.Equal(FakeNeoForge.Patched, File.ReadAllText(Path.Combine(made, "forge-1.20.1-1.2.3-client.jar")));
            Assert.Equal("the loader", File.ReadAllText(Path.Combine(made, "forge-1.20.1-1.2.3-universal.jar")));
            Assert.False(Directory.Exists(Path.Combine(folder, "loader", "work")));
            Assert.False(Directory.Exists(Path.Combine(folder, "arriving")));

            // The tools aren't needed to play, so packs share them.
            Assert.True(File.Exists(Path.Combine(shared, "libraries", "org", "tools", "tools", "1", "tools-1.jar")));

            // Mojang's names are fetched by lunch, instead of by the step that would do it unchecked.
            var names = Path.Combine(shared, "mappings", FakeMinecraft.Sha1("the names") + ".txt");
            Assert.True(File.Exists(names));
            Assert.Equal(2, Loader.Ran.Count);
            Assert.All(Loader.Ran, step => Assert.DoesNotContain("DOWNLOAD_MOJMAPS", step.Arguments));

            var first = Loader.Ran[0];
            Assert.Equal(Path.Combine(shared, "java", minecraft.JavaSha1, "bin", "javaw.exe"), first.Program);
            var tools = Path.Combine(shared, "libraries", "org", "tools");
            Assert.Equal(
                [
                    "-cp",
                    string.Join(
                        Path.PathSeparator,
                        Path.Combine(tools, "tools", "1", "tools-1.jar"),
                        Path.Combine(tools, "helper", "1", "helper-1.jar")),
                    "org.tools.Main",
                    "--task",
                    "RENAME",
                    "--left",
                    Path.Combine(folder, "1.20.1", "1.20.1.jar"),
                    "--right",
                    names,
                    "--output",
                    Path.Combine(
                        folder, "libraries", "net", "minecraft", "client", "1.20.1-42", "client-1.20.1-42-srg.jar"),
                ],
                first.Arguments.SkipWhile(a => a != "-cp"));

            var (finished, all) = progress.Last();
            Assert.Equal(all, finished);
            Assert.Empty(reported);
        }

        [Theory]
        [InlineData("installer.jar")]
        [InlineData("tools-1.jar")]
        [InlineData("boot-2.jar")]
        [InlineData("mappings.txt")]
        public async Task File_that_can_not_be_downloaded_is_named(string name)
        {
            var version = minecraft.Publish();
            var loader = Loader.Publish();
            places.Answers.Remove(name);
            places.Files.Remove(name);

            var e = await Assert.ThrowsAsync<DownloadFailedException>(
                () => minecraft.Files(root, downloads, log).PrepareAsync(version, folder, loader));

            Assert.Contains($"https://test/{name}", e.Message);
            Assert.False(Directory.Exists(folder));
            Assert.Empty(Loader.Ran);
        }

        [Fact]
        public async Task Second_pack_needs_no_internet()
        {
            var version = minecraft.Publish();
            var loader = Loader.Publish();
            var settings = new Settings(Path.Combine(root, "settings.json"), log);
            var nearby = new NearbyFiles(
                new NearbyFolders(root, Path.Combine(root, "appdata"), settings), Path.Combine(root, "nearby.json"), log);
            var both = new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick, nearby: nearby);
            var gameFiles = minecraft.Files(root, both, log);
            await gameFiles.PrepareAsync(version, Path.Combine(root, "packs", "first", "versions"), loader);
            places.Asked.Clear();

            await gameFiles.PrepareAsync(version, folder, loader);

            Assert.Empty(places.Asked);
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Failed_step_says_why_and_nothing_is_downloaded_again()
        {
            Loader.Result = new ToolResult(1, "Out of cheese.");

            var e = await Assert.ThrowsAsync<GameFilesException>(() => PrepareAsync());

            Assert.Contains("\"RENAME\" failed (code 1)", e.Message);
            Assert.Contains("Out of cheese.", e.Message);
            Assert.False(Directory.Exists(folder));

            Loader.Result = new ToolResult(0, "");
            places.Asked.Clear();
            await PrepareAsync();
            Assert.Equal(["java.json", "version.json"], places.Asked.Order());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Wrong_result_of_a_step_is_refused(bool stepHasHash)
        {
            // The real one gives this hash a name, but doesn't use it in the step.
            if (stepHasHash)
            {
                Loader.Profile["data"]!["HASH"] = Loader.Profile["data"]!["PATCHED_SHA"]!.DeepClone();
                Loader.Profile["data"]!.AsObject().Remove("PATCHED_SHA");
                Loader.Steps.Last()!["outputs"] = new JsonObject { ["{PATCHED}"] = "{HASH}" };
            }

            Loader.Tool = (_, _) => "something else";

            var e = await Assert.ThrowsAsync<GameFilesException>(() => PrepareAsync());

            Assert.Contains("didn't make the right \"forge-1.20.1-1.2.3-client.jar\"", e.Message);
            Assert.False(Directory.Exists(folder));
        }

        [Fact]
        public Task Step_that_downloads_in_an_unknown_way_is_refused()
        {
            Loader.Steps.Add((JsonNode)FakeNeoForge.Step("tools", ["--task", "DOWNLOAD_MORE"]));
            return AssertRefusedAsync("\"DOWNLOAD_MORE\" downloads something");
        }

        [Fact]
        public Task Step_with_an_unknown_name_is_refused()
        {
            Loader.Steps.Add((JsonNode)FakeNeoForge.Step("tools", ["{NEW}"]));
            return AssertRefusedAsync("asks for \"{NEW}\"");
        }

        [Fact]
        public Task Newer_kind_of_installer_is_refused()
        {
            Loader.Profile["spec"] = 2;
            return AssertRefusedAsync("newer kind");
        }

        [Fact]
        public Task Installer_for_another_Minecraft_is_refused()
        {
            Loader.Profile["minecraft"] = "1.20.2";
            return AssertRefusedAsync("it is for Minecraft 1.20.2");
        }

        [Theory]
        [InlineData("[org.test:..:1]")]
        [InlineData("[org.test:a:1:../../../../outside]")]
        public Task File_outside_the_pack_is_refused(string name)
        {
            Loader.Profile["data"]!["MC_SRG"]!["client"] = name;
            return AssertRefusedAsync("can't be used as a file name");
        }

        [Fact]
        public Task Installer_of_another_version_is_refused() =>
            AssertRefusedAsync("says NeoForge 1.2.4", loaderVersion: "1.2.4");

        [Fact]
        public Task NeoForge_for_another_Minecraft_is_refused()
        {
            minecraft.Version["id"] = "1.21.1";
            return AssertRefusedAsync("only install NeoForge for Minecraft 1.20.1", minecraftVersion: "1.21.1");
        }

        [Fact]
        public async Task File_that_is_not_an_installer_is_refused()
        {
            var version = minecraft.Publish();
            places.Files["page.html"] = "Not found.";
            var loader = new LoaderVersion(
                "neoforge", "1.2.3", new LockedFile(FakeMinecraft.Sha1("Not found."), [FakePlaces.At("page.html")]));

            var e = await Assert.ThrowsAsync<GameFilesException>(
                () => minecraft.Files(root, downloads, log).PrepareAsync(version, folder, loader));

            Assert.Contains("NeoForge's installer is damaged", e.Message);
        }

        [Theory]
        [InlineData("a.b:c:1", "a/b/c/1/c-1.jar", "a/b/c/.jar")]
        [InlineData("a.b:c:1:natives-windows", "a/b/c/1/c-1-natives-windows.jar", "a/b/c/-natives-windows.jar")]
        [InlineData("a.b:c:1:d@txt", "a/b/c/1/c-1-d.txt", "a/b/c/-d.txt")]
        [InlineData("a:c:1@zip", "a/c/1/c-1.zip", "a/c/.zip")]
        public void Names_of_libraries_become_paths(string name, string path, string withoutVersion)
        {
            Assert.Equal(path, MavenPath.Of(name));
            Assert.Equal(withoutVersion, MavenPath.WithoutVersion(path));
        }

        [Fact]
        public async Task Tool_without_a_window_tells_its_code_and_last_lines()
        {
            // Not Java, because that isn't on every PC. dotnet is, or this test wouldn't run.
            var result = await new StartCommand("dotnet", ["no-such-command-of-dotnet"], root).RunHiddenAsync();

            Assert.NotEqual(0, result.ExitCode);
            Assert.Contains("no-such-command-of-dotnet", result.LastLines);
        }

        private async Task AssertRefusedAsync(
            string reason, string loaderVersion = FakeNeoForge.Version, string minecraftVersion = FakeMinecraft.Id)
        {
            var version = minecraft.Publish() with { Version = minecraftVersion };
            var loader = Loader.Publish(loaderVersion);

            var e = await Assert.ThrowsAsync<GameFilesException>(
                () => minecraft.Files(root, downloads, log).PrepareAsync(version, folder, loader));

            Assert.Contains(reason, e.Message);
            Assert.False(Directory.Exists(folder));
            Assert.Empty(Loader.Ran);
            Assert.DoesNotContain("client.jar", places.Asked);
        }

        private Task PrepareAsync(Action<int, int>? progress = null) =>
            minecraft.Files(root, downloads, log).PrepareAsync(
                minecraft.Publish(), folder, Loader.Publish(), "chesuya", progress);
    }
}
