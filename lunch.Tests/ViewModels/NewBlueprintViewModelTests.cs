using lunch.Models.Creating;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using lunch.Tests.Creating;
using lunch.ViewModels;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.ViewModels
{
    public sealed class NewBlueprintViewModelTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly EventLog log;
        private readonly Settings settings;
        private readonly Network network = new(new FakeServers());
        private readonly BlueprintListViewModel blueprints;
        private readonly NewBlueprintViewModel window;

        public NewBlueprintViewModelTests()
        {
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            settings = new Settings(Path.Combine(root, "settings.json"), log);
            var downloads = new Downloads([], log, root);
            var packs = new InstalledPacks(root, log, downloads, new GameFiles(root, downloads, log, []));
            var folders = new FolderSource(settings);
            blueprints = new BlueprintListViewModel(folders, folders, packs, settings, log);
            window = new NewBlueprintViewModel(
                new BlueprintMaker(
                    new Modrinth(network), new OfficialVersions(network, [new NeoForge()]), settings, log),
                new NearbyFolders(root, Path.Combine(root, "appdata"), settings),
                blueprints);
        }

        public void Dispose()
        {
            network.Dispose();
            settings.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Made_blueprint_shows_up_in_the_list()
        {
            var game = MakeGameFolder();
            window.OpenCommand.Execute(null);
            Assert.False(window.MakeCommand.CanExecute(null));

            await window.ChooseGameFolderAsync(game);
            Assert.Equal(
                ("My Pack 2!", "my-pack-2", "1.20.1", "47.1.106"),
                (window.Name, window.Id, window.Minecraft, window.NeoForge));
            Assert.Contains("where to save", window.Problem);

            // The folder one too deep is chosen easily.
            window.ChooseSaveIn(Path.Combine(root, "repo", "blueprints"));
            Assert.Null(window.Problem);
            await window.MakeCommand.ExecuteAsync(null);

            Assert.False(window.IsAsking);
            Assert.NotNull(window.Made);
            var row = Assert.Single(blueprints.Blueprints);
            Assert.Equal(("my-pack-2", true), (row.Id, row.CanInstall));
        }

        [Fact]
        public async Task Failure_keeps_what_was_typed()
        {
            await window.ChooseGameFolderAsync(MakeGameFolder());
            window.ChooseSaveIn(Path.Combine(root, "repo"));
            window.Minecraft = "1.99";

            await window.MakeCommand.ExecuteAsync(null);

            Assert.True(window.HasFailed);
            Assert.True(window.IsAsking);
            Assert.Equal("1.99", window.Minecraft);
            Assert.True(window.MakeCommand.CanExecute(null));
        }

        [Fact]
        public async Task Looking_for_game_folders_starts_at_XMCL()
        {
            Assert.Null(await window.FindGameFoldersAsync());

            var instances = Directory.CreateDirectory(Path.Combine(root, "data", "instances")).FullName;
            Directory.CreateDirectory(Path.Combine(root, "appdata", "xmcl"));
            File.WriteAllText(Path.Combine(root, "appdata", "xmcl", "root"), Path.Combine(root, "data"));

            Assert.Equal(instances, await window.FindGameFoldersAsync());
        }

        private string MakeGameFolder()
        {
            var game = Directory.CreateDirectory(Path.Combine(root, "game")).FullName;
            File.WriteAllText(
                Path.Combine(game, "instance.json"),
                """{ "name": "My Pack 2!", "runtime": { "minecraft": "1.20.1", "neoForged": "47.1.106" } }""");
            return game;
        }
    }
}
