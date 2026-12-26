using lunch.Models.Creating;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using lunch.ViewModels;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.ViewModels
{
    public sealed class MainWindowViewModelTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly EventLog log;

        public MainWindowViewModelTests()
        {
            log = new EventLog(Path.Combine(root, "events.jsonl"));
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Typed_username_is_there_after_a_restart()
        {
            await RunAsync(window =>
            {
                Assert.Equal("", window.Username);
                Assert.Null(window.UsernameProblem);
                Assert.Null(window.Blueprints.Username);

                foreach (var typed in new[] { "A", "Al", "Ale", "AleX" })
                    window.Username = typed;

                Assert.Null(window.UsernameProblem);
            });

            await RunAsync(window =>
            {
                Assert.Equal("AleX", window.Username);
                Assert.Equal("AleX", window.Blueprints.Username);
            });
        }

        [Fact]
        public async Task Refused_username_shows_why_and_keeps_the_saved_one()
        {
            await RunAsync(window => window.Username = "Alex");

            await RunAsync(window =>
            {
                window.Username = "Alex!";
                Assert.Contains("letters A to Z", window.UsernameProblem);
                Assert.Null(window.Blueprints.Username);
            });

            await RunAsync(window =>
            {
                Assert.Equal("Alex", window.Username);
                Assert.Null(window.UsernameProblem);
            });
        }

        private async Task RunAsync(Action<MainWindowViewModel> use)
        {
            using var settings = new Settings(Path.Combine(root, "settings.json"), log);
            var downloads = new Downloads([], log, root);
            var packs = new InstalledPacks(root, log, downloads, new GameFiles(root, downloads, log, []));
            var folders = new FolderSource(settings);
            var blueprints = new BlueprintListViewModel(folders, folders, packs, settings, log);
            using var network = new Network();
            var maker = new BlueprintMaker(new Modrinth(network), new OfficialVersions(network, []), settings, log);
            var window = new MainWindowViewModel(
                new EventLogViewModel(log, action => action()),
                blueprints,
                new NewBlueprintViewModel(maker, new NearbyFolders(root, root, settings), blueprints),
                settings);
            await window.LoadAsync();
            use(window);
        }
    }
}
