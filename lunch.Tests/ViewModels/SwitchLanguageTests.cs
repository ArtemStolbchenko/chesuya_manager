using lunch.Languages;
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
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.ViewModels
{
    /// <summary>Runs alone, because there is one language for all of lunch and the other tests expect English.</summary>
    [CollectionDefinition(nameof(SwitchLanguageTests), DisableParallelization = true)]
    [Collection(nameof(SwitchLanguageTests))]
    public sealed class SwitchLanguageTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly EventLog log;

        public SwitchLanguageTests()
        {
            log = new EventLog(Path.Combine(root, "events.jsonl"));
        }

        public void Dispose()
        {
            InEnglish.Use();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Chosen_language_is_there_after_a_restart()
        {
            await RunAsync(window =>
            {
                Assert.Same(Language.Usual, window.SelectedLanguage);
                window.SelectedLanguage = Find("nl");
                return Task.CompletedTask;
            });

            InEnglish.Use();

            await RunAsync(window =>
            {
                Assert.Equal("nl", window.SelectedLanguage.Code);
                Assert.Equal("Spelen", Texts.Now.Play);
                return Task.CompletedTask;
            });
        }

        [Fact]
        public async Task Language_of_a_newer_lunch_is_kept_in_the_settings()
        {
            var path = Path.Combine(root, "settings.json");
            await File.WriteAllTextAsync(path, """{ "Language": "eo" }""");

            await RunAsync(window =>
            {
                Assert.Same(Language.Usual, window.SelectedLanguage);
                window.Username = "Alex";
                return Task.CompletedTask;
            });

            Assert.Contains("\"eo\"", await File.ReadAllTextAsync(path));
        }

        [Fact]
        public async Task Everything_on_screen_changes_at_once_except_what_was_logged()
        {
            Directory.CreateDirectory(Path.Combine(root, "source", "blueprints", "broken"));

            await RunAsync(async window =>
            {
                window.SelectedLanguage = Find("en");
                await window.Blueprints.ChooseAsync(Path.Combine(root, "source"));
                window.Username = "A";
                Assert.Contains("is missing", window.Blueprints.Blueprints.Single().Problem);
                var logged = window.EventLog.Notice!;
                Assert.Equal("Warning", logged.LevelText);

                window.SelectedLanguage = Find("de");

                Assert.Contains("mindestens 3 Zeichen", window.UsernameProblem);
                Assert.Equal("Alles kopieren", window.EventLog.CopyLabel);
                Assert.Equal("Wähle zuerst den Spielordner.", window.NewBlueprint.Problem);
                Assert.Same(logged, window.EventLog.Notice);
                Assert.Equal("Warnung", logged.LevelText);
                Assert.Contains("is missing", logged.Message);

                await window.Blueprints.ListAsync();
                Assert.Contains("fehlt", window.Blueprints.Blueprints.Single().Problem);
            });
        }

        [Fact]
        public void Window_hears_about_the_change()
        {
            string? changed = null;
            Language.Current.PropertyChanged += (_, e) => changed = e.PropertyName;

            Language.Current.Texts = Find("pl");

            Assert.Equal(nameof(Language.Texts), changed);
        }

        private static Texts Find(string code) => Language.All.Single(texts => texts.Code == code);

        private async Task RunAsync(Func<MainWindowViewModel, Task> use)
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
            window.UseLanguage(await settings.ReadAsync());
            await window.LoadAsync();
            await use(window);
        }
    }
}
